# Architecture Decisions & Tradeoffs

## Tech Stack Selection

### Backend: ASP.NET Core 9 Web API

| Considered | Chosen | Why |
|------------|--------|-----|
| Node.js + Express | **ASP.NET Core 9** | Strongly typed models prevent data bugs in cost calculations. Built-in DI, EF Core ORM, and OpenAPI support out of the box. Excellent for structured domain models (destinations, costs, visa rules). |
| Python + FastAPI | ASP.NET Core 9 | FastAPI is great for ML/AI workloads but TravelBuddy is a CRUD + calculation app. C# gives compile-time safety for decimal arithmetic (important for budgets). |
| Java + Spring Boot | ASP.NET Core 9 | Comparable capabilities but heavier ceremony. ASP.NET minimal APIs + controllers give flexibility without boilerplate. |

**Key reasons for .NET**:

- `decimal` type for money (no floating-point rounding errors in budget calculations)
- EF Core `HasData()` for declarative seed data that's version-controlled
- Single `dotnet run` to start — no separate database server needed
- Strong enum support for `Region`, `TravelMode`, `BudgetLevel`, `AccommodationType`

### Database: SQLite

| Considered | Chosen | Why |
|------------|--------|-----|
| PostgreSQL | **SQLite** | Zero config. No Docker/server needed. `dotnet run` and it works. Perfect for a prototype where data is mostly read-only seed data. |
| SQL Server | SQLite | Heavy install for a travel companion app. SQLite is portable — the `.db` file can even ship with a mobile app later. |
| MongoDB | SQLite | Our data is relational (destination → costs, destination → travel options, destination → accommodation). Document DB would denormalize unnecessarily. |

**Tradeoff acknowledged**: SQLite has limited concurrent write support. If TravelBuddy grows to handle user-generated reviews or bookings, migrate to PostgreSQL. The EF Core abstraction makes this a config change, not a rewrite.

### UI: Single-Page HTML (Vanilla JS)

| Considered | Chosen | Why |
|------------|--------|-----|
| React / Next.js | **Vanilla HTML + JS** | Zero build step. No `npm install`, no webpack, no node_modules. The UI is a single file served via `UseStaticFiles()`. Any developer can read it immediately. |
| Blazor WASM | Vanilla HTML + JS | Blazor adds 2-5MB download for WASM runtime. Overkill for what is essentially a data browser with filters. |
| Razor Pages (SSR) | Vanilla HTML + JS | SSR adds complexity for what is a client-side filtering/browsing app. The API-first approach means the UI is decoupled — can be replaced with React/Flutter later. |
| Separate SPA project | Embedded in wwwroot | One project, one `dotnet run`, one port. No CORS config, no proxy setup, no separate dev server. |

**Why this is the right call for now**:

- ~800 lines of HTML/CSS/JS serves the entire UI
- No dependencies to audit, update, or break
- Loads instantly — no JS bundle to download and parse
- Tamil text rendering works natively in all browsers
- Easy for contributors to modify without learning a framework

**When to upgrade**: If the UI needs client-side routing, complex state management, or offline support, move to React/Vue with the existing API unchanged.

---

## Why Seed Data Instead of Live/Direct Data?

This is the most important architectural decision. Here's the full reasoning:

### Why NOT fetch live data directly?

| Approach | Problem |
|----------|---------|
| **Scrape travel sites** (MakeMyTrip, RedBus, IRCTC) | Violates Terms of Service. Scraping is legally risky, breaks frequently when sites change HTML, and can get IP-banned. |
| **Use official APIs** (Google Flights, Skyscanner) | Requires API keys, paid plans, rate limits. Google Flights API doesn't exist publicly. Skyscanner affiliate API has strict approval. IRCTC has no public API. |
| **Real-time price feeds** | No standardized API exists for Indian bus/train/cab fares. Ola/Uber don't offer public pricing APIs. |
| **Crowdsourced data** | Needs a critical mass of users first. Cold-start problem — app is useless until enough people contribute. |

### Why seed data IS the right choice (for now)

1. **Immediate value**: App works on first run with useful, curated data. A novice traveler from Chennai gets actionable information without waiting for API integrations.

2. **Curated quality**: Every entry is hand-verified with realistic ranges, not a single point estimate. A ₹200-600 bus fare range is more honest than showing "₹347" from an API that might be stale in an hour.

3. **Offline-capable**: The SQLite database works without internet. Future mobile app can ship with the `.db` file.

4. **Version controlled**: Seed data changes are Git commits with diffs. You can see exactly what changed, when, and why. Live API data is a black box.

5. **No API key management**: Zero secrets to manage, no billing surprises, no rate limit errors.

### The honest tradeoff

| Seed Data (Current) | Live Data (Future) |
|---------------------|--------------------|
| ✅ Works offline | ❌ Requires internet |
| ✅ No API costs | ❌ API subscription costs |
| ✅ Predictable, curated | ✅ Real-time accuracy |
| ❌ Goes stale over time | ✅ Always current |
| ❌ Manual updates needed | ✅ Auto-updates |
| ✅ Fast (local DB query) | ❌ Slower (network round-trip) |

### Roadmap to live data

The architecture supports a gradual migration:

1. **Phase 1 (current)**: Seed data with `LastRevisedDate` for transparency
2. **Phase 2**: Admin UI to update prices without code changes
3. **Phase 3**: Integrate APIs where available (Google Maps for distances, currency exchange rates)
4. **Phase 4**: Community contributions with moderation

---

## How Are Travel Costs Calculated?

### Bus Fares

**Method**: Based on official government bus fare charts, NOT per-km calculation.

| Source | How Fares Work |
|--------|----------------|
| **TNSTC/SETC** (Tamil Nadu) | Fixed route-based fares published by Transport Department. Ordinary: ~₹1.2/km, Express: ~₹1.5/km, Volvo AC: ~₹3-4/km |
| **KSRTC** (Kerala/Karnataka) | Similar route-based fare structure. Sleeper buses charge premium. |
| **Private operators** (RedBus) | Market-rate pricing. Varies by operator, demand, and time of booking. We use the typical range. |

**Example calculation — Chennai to Pondicherry (150 km)**:

```
Ordinary bus:  150 km × ₹1.3/km  ≈ ₹200 (matches SETC fare)
Volvo AC:      150 km × ₹3.5/km  ≈ ₹525 (matches SETC Volvo fare ~₹500-600)
Seed data:     ₹200 – ₹600 (covers ordinary to Volvo range)
```

**Why a range, not a fixed number**: Bus fares vary by:

- Type (ordinary / express / deluxe / Volvo AC / sleeper)
- Operator (government vs private)
- Booking time (walk-up vs advance)
- Season (Pongal, Diwali = higher private bus rates)

### Cab Fares (Ola/Uber/Self-drive)

**Method**: Based on Ola/Uber fare estimator logic + fuel cost for self-drive.

**Ola/Uber intercity pricing model**:

```
Base fare + (per-km rate × distance) + driver allowance + tolls
```

| Component | Typical Rate |
|-----------|-------------|
| Base fare | ₹300-500 |
| Per km (sedan) | ₹12-15/km |
| Per km (SUV) | ₹16-20/km |
| Driver allowance | ₹200-300 (overnight trips) |
| Tolls | Route-specific (NH tolls ₹50-200) |
| Surge pricing | 1.0x – 2.0x (peak/holiday) |

**Example — Chennai to Pondicherry (150 km)**:

```
Base:     ₹400
Per km:   150 × ₹14  = ₹2,100
Tolls:    ~₹100
Driver:   ₹200
Subtotal: ₹2,800
Range with surge: ₹3,000 – ₹4,500
Seed data: ₹3,000 – ₹4,500 ✓
```

**Self-drive car (Zoomcar/Revv)**:

```
Rental:   ₹1,500 – ₹3,000/day (hatchback to SUV)
Fuel:     distance × 2 (round trip if applicable) ÷ 15 km/l × ₹100/l
Example:  300 km round trip ÷ 15 = 20 liters × ₹100 = ₹2,000 fuel
Total:    ₹3,500 – ₹5,000/day all-in
```

**Rented scooty/bike**:

```
Scooty:   ₹400-700/day (Bounce, Vogo, Royal Brothers)
Bike:     ₹800-2,500/day (Royal Enfield from Royal Brothers)
Fuel:     Much lower — 40-50 km/l for scooty, 30-35 km/l for bike
```

### Train Fares

**Method**: Directly from IRCTC published fare tables.

| Class | Rate | Example (Chennai-Jaipur, 1800 km) |
|-------|------|------------------------------------|
| Sleeper (SL) | ~₹0.55/km | ₹990 → ~₹1,000 |
| 3rd AC (3A) | ~₹1.1/km | ₹1,980 → ~₹2,000 |
| 2nd AC (2A) | ~₹1.6/km | ₹2,880 → ~₹3,000 |
| 1st AC (1A) | ~₹2.7/km | ₹4,860 → ~₹5,000 |

Seed data uses SL as min and 2A/1A as max to cover the practical range.

### Flight Fares

**Method**: Based on Google Flights / Skyscanner historical averages.

- Domestic: ₹3,000-12,000 (booked 30-60 days ahead, economy)
- International: ₹10,000-35,000 (budget carriers, 1-stop typically cheaper)
- We use the "book 2-3 months ahead" sweet spot, not last-minute prices

---

## How Reliable Are Stay Options & Zostel Data?

### Reliability Assessment

| Data Point | Reliability | Source | Risk |
|------------|-------------|--------|------|
| **Zostel exists at location** | ⭐⭐⭐⭐ High | zostel.com official listings | Zostels rarely close, but new ones open. Check zostel.com for latest list. |
| **Zostel price range** | ⭐⭐⭐ Medium | Zostel.com pricing page | Prices change seasonally. Peak season (Dec-Jan) can be 30-50% higher. Seed data uses non-peak averages. |
| **Zostel amenities** | ⭐⭐⭐⭐ High | Listed on Zostel.com | Amenities are stable. New ones may be added. |
| **Budget hotel names** | ⭐⭐ Low-Medium | Representative, not specific | OYO/FabHotel properties change frequently. We list "OYO near X" as a category, not a specific property. |
| **Budget hotel prices** | ⭐⭐⭐ Medium | OYO/Goibibo median rates | Dynamic pricing means actual rates vary ±30%. Our range accounts for this. |
| **Mid-range hotel names** | ⭐⭐⭐⭐ High | Established properties | Hotels like "Chariot Beach Resort Mahabalipuram" have been operating for years. |
| **Luxury hotel names** | ⭐⭐⭐⭐⭐ Very High | Taj, ITC, Marriott chains | These properties are stable landmarks. |
| **Homestay options** | ⭐⭐ Low-Medium | Airbnb, local tourism | Specific homestays change frequently. We describe the category, not exact addresses. |

### What We DON'T Provide (and Why)

| Missing Data | Reason |
|-------------|--------|
| **Exact street addresses** | Addresses change, properties close/rebrand. A Google Maps link would go stale. Instead we give area/locality ("near Laxman Jhula", "Othavadai Street"). |
| **Phone numbers** | Numbers change. Linking to booking platforms is more reliable than a phone number that may be disconnected. |
| **Real-time availability** | Would require API integration with each booking platform. Out of scope for seed data. |
| **User reviews/ratings** | No user base yet to generate reviews. Linking to booking platforms lets users check reviews there. |

### Zostel-Specific Notes

Zostel locations in seed data were verified against [zostel.com/zostels](https://www.zostel.com/zostels/) as of April 2025:

| Destination | Zostel Available? | Notes |
|-------------|-------------------|-------|
| Chennai | ✅ Yes | Zostel Chennai in Nungambakkam |
| Pondicherry | ✅ Yes | Zostel Pondicherry in White Town area |
| Munnar | ✅ Yes | Zostel Munnar with mountain views |
| Hampi | ✅ Yes | Zostel Hampi near river, very popular |
| Gokarna | ✅ Yes | Zostel Gokarna on the beach |
| Kodaikanal | ✅ Yes | Zostel Kodaikanal near lake |
| Manali | ✅ Yes | Zostel + Zostel Plus (premium) |
| Jaipur | ✅ Yes | Zostel Jaipur near Hawa Mahal |
| Rishikesh | ✅ Yes | Zostel Rishikesh with Ganga view |
| Mahabalipuram | ❌ No Zostel | Budget guesthouses listed instead |
| Ooty | ❌ No Zostel | Budget hotels listed instead |
| Yelagiri | ❌ No Zostel | Budget hotels listed instead |

For destinations without Zostel, we list equivalent budget hostels or guesthouses.

### How to Verify / Update Stay Data

1. Visit [zostel.com](https://www.zostel.com/) → check if location still listed
2. Check [booking.com](https://www.booking.com/) → verify hotel names and price ranges
3. Check [hostelworld.com](https://www.hostelworld.com/) → for hostel alternatives
4. Update `SeedData.cs` → `SeedAccommodationOptions()` method
5. Set `LastRevisedDate` to the verification date
6. Delete `travelbuddy.db` and restart the app

---

## Summary of Known Limitations

| Limitation | Impact | Mitigation |
|-----------|--------|------------|
| Seed data goes stale | Prices may be 10-20% off after 6 months | `LastRevisedDate` shown in UI; periodic updates |
| No real-time booking | Users must go to external sites to book | Booking platform names provided for each option |
| Bus/cab costs are ranges, not exact | User may pay more or less | Wide ranges (min-max) account for variability |
| Budget hotel names are generic | Specific OYO property may not exist | Listed as category ("OYO near X") not specific property |
| No user-generated content | No reviews, ratings, or tips from other travelers | Planned for Phase 2 |
| Single origin city (Chennai) | Travel costs only from Chennai | Adding Bangalore, Coimbatore, Madurai in future |

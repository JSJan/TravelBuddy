# Seed Data Documentation

## Overview

TravelBuddy ships with pre-loaded seed data so the app is immediately useful on first run. The database is seeded via EF Core's `HasData()` method in `SeedData.cs`, which inserts rows during `EnsureCreated()`.

---

## Data Sources & Validity

### Destinations (24 places)

| Region | Count | Sources |
|--------|-------|---------|
| Chennai | 4 | Tamil Nadu Tourism (tamilnadutourism.tn.gov.in), Chennai Corporation portal |
| Around Chennai | 4 | ASI (asi.nic.in) for Mahabalipuram, Puducherry Tourism |
| South India | 6 | Kerala Tourism (keralatourism.org), Karnataka Tourism (karnatakatourism.org), TN Tourism |
| North India | 5 | Himachal Tourism (himachaltourism.gov.in), Rajasthan Tourism, UP Tourism |
| International | 5 | Official tourism boards of respective countries |

**Coordinates**: Sourced from Google Maps / OpenStreetMap. Accurate to ~100m.

**Best Months**: Cross-referenced from India Meteorological Department (IMD) seasonal data, travel blogs (Lonely Planet, Tripadvisor), and official tourism board advisories.

**Tamil Translations**: Written for a native Tamil speaker audience. Place names use commonly accepted Tamil transliterations (e.g., மாமல்லபுரம் for Mahabalipuram). Descriptions are natural Tamil, not machine-translated.

---

### Cost Estimates

**⚠️ Costs are approximate and subject to inflation.**

Every cost estimate includes a `LastRevisedDate` field indicating when prices were last verified. The app applies an annual inflation adjustment (configurable) to flag stale prices.

| Data Point | Source | Notes |
|------------|--------|-------|
| Accommodation per night | Booking.com, Zostel.com, OYO, MakeMyTrip | Median prices across 3-star / hostel / budget |
| Food per day | Zomato/Swiggy averages for the city | ₹100-150/meal budget, ₹300-500 mid, ₹800+ luxury |
| Local transport per day | Ola/Uber/Rapido fare estimates, local bus rates | Includes auto/bus/metro as applicable |
| Entry fees | ASI official fee lists, state tourism portals | Indian national rates used (foreigner rates differ) |

**Baseline date**: April 2025. Estimated annual inflation rate for travel in India: ~6-8%.

**Budget Levels Explained**:
- **Budget**: Zostels/hostels, street food, public transport, shared rooms
- **Mid**: 3-star hotels, restaurants, mix of cab + public transport
- **Luxury**: 4-5 star hotels, fine dining, private cab throughout

---

### Accommodation Options

Fine-grained accommodation data per destination covering:

| Type | Description | Typical Price Range (INR/night) |
|------|-------------|--------------------------------|
| **Zostel / Hostel** | Backpacker-friendly dormitory or private rooms. Booking: zostel.com, hostelworld.com | ₹400 - ₹1,200 |
| **Budget Hotel** | Basic clean rooms, typically OYO / FabHotel. Booking: OYO app, Goibibo | ₹800 - ₹2,000 |
| **Mid-Range Hotel** | 3-star with AC, breakfast, Wi-Fi. Booking: MakeMyTrip, Booking.com | ₹2,000 - ₹5,000 |
| **Luxury Hotel** | 4-5 star, pool, spa, premium amenities. Booking: Taj, ITC, Marriott | ₹5,000 - ₹25,000+ |
| **Homestay** | Local family stay, authentic food included. Booking: Airbnb, local tourism boards | ₹600 - ₹3,000 |
| **Resort** | Full-service destination stay. Booking: direct or MakeMyTrip | ₹4,000 - ₹30,000+ |

**Sources**: Zostel.com pricing pages, OYO/Goibibo listed rates, Booking.com median rates, MakeMyTrip rate cards. Prices represent non-peak season averages.

---

### Travel Options

All travel costs are calculated **from Chennai** as the origin city (primary user base).

| Mode | Source | Notes |
|------|--------|-------|
| **Bus** | TNSTC/SETC/KSRTC official fare charts, RedBus | Government bus = cheapest, Volvo/sleeper = 2-3x |
| **Train** | IRCTC fare calculator (irctc.co.in) | Sleeper class (SL) to 3AC to 2AC range |
| **Cab (Ola/Uber)** | Ola/Uber fare estimator | Surge pricing can increase 1.5-2x during peak |
| **Self-Drive Car** | Zoomcar, Revv rental rates | Includes fuel estimate based on distance |
| **Rented Scooty/Bike** | Bounce, Vogo, Royal Brothers | Per-day rental, ideal for local sightseeing |
| **Shared Cab** | BlaBlaCar, IntrCity SmartBus | Carpool pricing, 40-60% of solo cab |
| **Auto Rickshaw** | Meter rates + Ola Auto/Uber Auto | For local city transport only |
| **Flight** | Google Flights, Skyscanner, IndiGo/SpiceJet | Booked 30-60 days ahead, economy class |
| **Metro** | Chennai Metro official fares | ₹10-70 per trip within Chennai |

---

### Visa Information

| Country | Source | Last Verified |
|---------|--------|---------------|
| Singapore | VFS Global India, MFA Singapore | April 2025 |
| Sri Lanka | ETA portal (eta.gov.lk) | April 2025 |
| Indonesia | Indonesian Embassy Delhi | April 2025 |
| UAE | GDRFA Dubai, VFS Global | April 2025 |
| Thailand | Royal Thai Embassy New Delhi | April 2025 |

**⚠️ Visa rules change frequently.** Always verify with the official embassy website before applying. The `LastRevisedDate` field on each record indicates when data was last confirmed.

---

## How Seed Data is Loaded

```
Program.cs                        → calls EnsureCreated()
  └── TravelBuddyDbContext.cs     → OnModelCreating()
        └── SeedData.Seed()       → inserts all data via HasData()
              ├── SeedDestinations()
              ├── SeedAccommodationOptions()
              ├── SeedCostEstimates()
              ├── SeedTravelOptions()
              └── SeedVisaInfos()
```

1. `Program.cs` calls `db.Database.EnsureCreated()` on startup
2. EF Core runs `OnModelCreating()` which calls `SeedData.Seed()`
3. `HasData()` generates `INSERT` statements only if the table is empty (first run)
4. Data lives in `travelbuddy.db` (SQLite file) after first run
5. To re-seed: delete `travelbuddy.db` and restart the app

---

## Handling Inflation & Stale Prices

Every `CostEstimate`, `AccommodationOption`, and `TravelOption` record has a `LastRevisedDate` property.

**Strategy**:
- Seed data uses April 2025 as baseline
- The API response includes `lastRevisedDate` so the UI can show a "prices last updated" notice
- Contributors should update prices periodically and bump the date
- Future: integrate live pricing APIs (IRCTC, Skyscanner) to auto-update

**How to update prices**:
1. Edit `SeedData.cs` with new prices and set `LastRevisedDate` to today
2. Delete `travelbuddy.db`
3. Run `dotnet run` — fresh database with updated prices

---

## Adding New Destinations

Add entries in `SeedData.cs` following this pattern:

```csharp
new Destination {
    Id = <next_id>,
    Name = "Place Name",
    NameTamil = "தமிழ் பெயர்",
    Description = "English description",
    DescriptionTamil = "தமிழ் விளக்கம்",
    Region = Region.SouthIndia,
    State = "State",
    Country = "India",
    Latitude = 0.0,
    Longitude = 0.0,
    BestMonths = "Month to Month",
    Category = "Beach|Mountain|Temple|Heritage|Urban|Offbeat",
    IsOffbeat = false
}
```

Then add corresponding `AccommodationOption`, `CostEstimate`, and `TravelOption` records.

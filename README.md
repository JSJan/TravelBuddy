# TravelBuddy

A travel companion API built for novice travellers — especially native Tamil speakers — who want to explore destinations within Chennai, across India, and internationally.

## Features

- **Destination Explorer** — Browse 24+ curated destinations across 5 regions
  - Within Chennai
  - Within and around Chennai
  - South India
  - North India
  - International
- **Tamil Language Support** — All destination names, descriptions, and visa documents available in Tamil (தமிழ்)
- **Budget Calculator** — Calculate total trip costs for Budget / Mid / Luxury tiers
- **Best Month Finder** — Know which month is ideal for each destination
- **Travel Options** — Flight, train, bus, and cab options from Chennai with real price ranges
- **Offbeat Destinations** — Discover hidden gems and unexplored areas
- **Visa Guide** — Requirements, costs, and processing times for international trips
- **Categories** — Beach, Mountain, Temple, Heritage, Urban, Offbeat

## Tech Stack

| Layer        | Technology                     |
|--------------|--------------------------------|
| Framework    | ASP.NET Core 9 Web API         |
| Database     | SQLite (via EF Core)           |
| ORM          | Entity Framework Core 9        |
| UI           | Vanilla HTML/CSS/JS (embedded) |
| API Docs     | OpenAPI (Swagger)              |

## API Endpoints

| Method | Endpoint                          | Description                                      |
|--------|-----------------------------------|--------------------------------------------------|
| GET    | `/api/destinations`               | List all destinations (filter by region, category, offbeat) |
| GET    | `/api/destinations/{id}`          | Full details with costs and travel options        |
| GET    | `/api/destinations/by-month/{1-12}` | Destinations ideal for a specific month         |
| POST   | `/api/budget/calculate`           | Calculate total trip budget                       |
| GET    | `/api/visa`                       | All visa information                              |
| GET    | `/api/visa/{country}`             | Visa info for a specific country                  |

### Query Parameters for `/api/destinations`

| Parameter    | Type    | Values                                                  |
|-------------|---------|----------------------------------------------------------|
| `region`     | enum    | `Chennai`, `AroundChennai`, `SouthIndia`, `NorthIndia`, `International` |
| `category`   | string  | `Beach`, `Mountain`, `Temple`, `Heritage`, `Urban`, `Offbeat` |
| `offbeatOnly`| bool    | `true` / `false`                                         |

### Budget Calculator Request Body

```json
{
  "destinationId": 6,
  "numberOfDays": 3,
  "numberOfPeople": 2,
  "budgetLevel": "Mid"
}
```

## Quick Start

```bash
cd src/TravelBuddy.Api
dotnet run
```

Then open `http://localhost:5145` in your browser for the UI, or use the API directly.

See [LOCALSETUP.md](LOCALSETUP.md) for detailed setup instructions.

## Project Structure

```
TravelBuddy/
├── src/TravelBuddy.Api/
│   ├── Controllers/          # API endpoints
│   │   ├── DestinationsController.cs
│   │   ├── BudgetController.cs
│   │   └── VisaController.cs
│   ├── Data/
│   │   ├── TravelBuddyDbContext.cs  # EF Core context
│   │   └── SeedData.cs             # All seed data
│   ├── Models/
│   │   ├── Destination.cs
│   │   ├── CostEstimate.cs
│   │   ├── TravelOption.cs
│   │   ├── VisaInfo.cs
│   │   └── Dto/Dtos.cs
│   ├── Services/
│   │   ├── DestinationService.cs
│   │   ├── BudgetService.cs
│   │   └── VisaService.cs
│   ├── wwwroot/
│   │   └── index.html         # Embedded UI
│   └── Program.cs
├── Prompt/
│   └── prompt.md
├── README.md
├── LOCALSETUP.md
├── CONTRIBUTING.md
├── CHANGELOG.md
└── TravelBuddy.sln
```

## How Seed Data Works

See the dedicated section in [CONTRIBUTING.md](CONTRIBUTING.md#seed-data) for full details.

**Short version:** Seed data is defined in [`src/TravelBuddy.Api/Data/SeedData.cs`](src/TravelBuddy.Api/Data/SeedData.cs) using EF Core's `HasData()` method. It is applied automatically via `Database.EnsureCreated()` in `Program.cs` on every startup. No manual migration or SQL scripts needed.

## License

This project is for learning and personal use.

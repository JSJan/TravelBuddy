# Local Setup

Step-by-step guide to run TravelBuddy on your machine.

## Prerequisites

| Tool       | Minimum Version | Check command          |
|------------|----------------|------------------------|
| .NET SDK   | 9.0            | `dotnet --version`     |
| Git        | any            | `git --version`        |

No other dependencies are required. The database (SQLite) is file-based and created automatically.

## Steps

### 1. Clone the repository

```bash
git clone https://github.com/janani/TravelBuddy.git
cd TravelBuddy
```

### 2. Restore packages

```bash
dotnet restore
```

### 3. Build

```bash
dotnet build
```

### 4. Run the API

```bash
cd src/TravelBuddy.Api
dotnet run
```

The API will start at:
- **HTTP:** `http://localhost:5145`
- **HTTPS:** `https://localhost:7145`

### 5. Open the UI

Navigate to `http://localhost:5145` in your browser. The embedded dashboard lets you:

- Browse destinations by region and category
- View destination details with costs and travel options
- Calculate trip budgets
- Check visa requirements

### 6. Try the API directly

```bash
# Get all destinations
curl http://localhost:5145/api/destinations

# Filter by region
curl "http://localhost:5145/api/destinations?region=Chennai"

# Filter offbeat places in South India
curl "http://localhost:5145/api/destinations?region=SouthIndia&offbeatOnly=true"

# Get destination details
curl http://localhost:5145/api/destinations/6

# Best places to visit in December (month 12)
curl http://localhost:5145/api/destinations/by-month/12

# Calculate budget
curl -X POST http://localhost:5145/api/budget/calculate \
  -H "Content-Type: application/json" \
  -d '{"destinationId": 6, "numberOfDays": 3, "numberOfPeople": 2, "budgetLevel": "Mid"}'

# Get visa info
curl http://localhost:5145/api/visa
curl http://localhost:5145/api/visa/Singapore
```

### 7. OpenAPI docs (development mode)

When running in Development, OpenAPI spec is at:

```
http://localhost:5145/openapi/v1.json
```

## Database

- **Engine:** SQLite (file-based)
- **Location:** `src/TravelBuddy.Api/travelbuddy.db` (created on first run)
- **Seeding:** Automatic on startup via `Database.EnsureCreated()`

### Reset the database

Delete the file and restart:

```bash
rm src/TravelBuddy.Api/travelbuddy.db
dotnet run --project src/TravelBuddy.Api
```

## Troubleshooting

| Problem                          | Solution                                                    |
|----------------------------------|-------------------------------------------------------------|
| `dotnet` not found               | Install .NET 9 SDK from https://dotnet.microsoft.com        |
| Port 5145 in use                 | Change port in `Properties/launchSettings.json`             |
| Database not created             | Ensure you run from `src/TravelBuddy.Api/` directory        |
| Seed data not appearing          | Delete `travelbuddy.db` and restart                         |

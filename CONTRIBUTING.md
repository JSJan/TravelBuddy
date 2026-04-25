# Contributing to TravelBuddy

Thank you for your interest in contributing! This guide covers how to add new data and features.

## Getting Started

1. Fork and clone the repo
2. Follow [LOCALSETUP.md](LOCALSETUP.md) to get running
3. Create a feature branch: `git checkout -b feature/your-feature`
4. Make changes, test locally
5. Submit a pull request

## Seed Data

All seed data lives in a single file: [`src/TravelBuddy.Api/Data/SeedData.cs`](src/TravelBuddy.Api/Data/SeedData.cs)

### How seed data works

TravelBuddy uses **EF Core's `HasData()` method** to define seed data declaratively. Here's the flow:

```
SeedData.cs (defines data)
    ↓
TravelBuddyDbContext.OnModelCreating() (calls SeedData.Seed())
    ↓
Program.cs → Database.EnsureCreated() (applies on startup)
    ↓
SQLite database file (travelbuddy.db) is created with all data
```

1. **`SeedData.cs`** contains four methods:
   - `SeedDestinations()` — All travel destinations with Tamil translations
   - `SeedCostEstimates()` — Budget/Mid/Luxury cost breakdowns per destination
   - `SeedTravelOptions()` — Travel modes (flight, train, bus, cab) from Chennai
   - `SeedVisaInfos()` — Visa requirements for international destinations

2. **`TravelBuddyDbContext.OnModelCreating()`** calls `SeedData.Seed(modelBuilder)` during model creation

3. **`Program.cs`** calls `db.Database.EnsureCreated()` at startup, which creates the database and inserts all seed data if the database doesn't exist

### Adding a new destination

Add a new entry in `SeedDestinations()`. **Every record needs a unique `Id`:**

```csharp
new Destination
{
    Id = 25,                    // Next available ID
    Name = "Coorg",
    NameTamil = "கூர்க்",
    Description = "Scotland of India with coffee plantations and misty hills.",
    DescriptionTamil = "காபி தோட்டங்கள் மற்றும் மூடுபனி மலைகளுடன் இந்தியாவின் ஸ்காட்லாந்து.",
    Region = Region.SouthIndia,
    State = "Karnataka",
    Country = "India",
    Latitude = 12.3375,
    Longitude = 75.8069,
    BestMonths = "October to March",
    Category = "Mountain",       // Beach, Mountain, Temple, Heritage, Urban, Offbeat
    IsOffbeat = false
}
```

### Adding cost estimates

Add entries in `SeedCostEstimates()` referencing the destination ID:

```csharp
new CostEstimate
{
    Id = id++,                              // Auto-incremented in the method
    DestinationId = 25,                     // Links to Coorg
    BudgetLevel = BudgetLevel.Budget,       // Budget, Mid, or Luxury
    AccommodationPerNight = 1200,
    FoodPerDay = 500,
    LocalTransportPerDay = 600,
    EntryFeesTotal = 300,
    SuggestedDays = 3,
    Currency = "INR"
}
```

### Adding travel options

Add entries in `SeedTravelOptions()`:

```csharp
new TravelOption
{
    Id = id++,
    DestinationId = 25,
    Mode = TravelMode.Bus,                  // Flight, Train, Bus, Cab, Auto, Metro
    FromCity = "Chennai",
    EstimatedCostMin = 800,
    EstimatedCostMax = 1500,
    EstimatedDuration = "8 hours",
    BookingTip = "KSRTC buses from CMBT via Mysore",
    IsBudgetFriendly = true
}
```

### Adding visa info (international destinations)

Add entries in `SeedVisaInfos()`:

```csharp
new VisaInfo
{
    Id = 6,
    Country = "Malaysia",
    CountryTamil = "மலேசியா",
    VisaType = "eVisa / Visa on Arrival",
    EstimatedCostINR = 2000,
    ProcessingTime = "2-3 working days",
    RequiredDocuments = "Passport, Photo, Bank statement, Return ticket",
    RequiredDocumentsTamil = "கடவுச்சீட்டு, புகைப்படம், வங்கி அறிக்கை, திரும்ப டிக்கெட்",
    IsVisaOnArrival = true,
    IsVisaFree = false,
    EmbassyUrl = "https://www.kln.gov.my/",
    Notes = "Large Tamil-speaking community in Malaysia."
}
```

### After adding seed data

```bash
# Delete the existing database to force recreation
rm src/TravelBuddy.Api/travelbuddy.db

# Run the app — database will be recreated with new data
dotnet run --project src/TravelBuddy.Api
```

> **Important:** `EnsureCreated()` only creates the database if it doesn't exist. You must delete the old `.db` file to apply seed data changes.

## Adding Tamil Translations

All user-facing text should have Tamil equivalents. Properties with Tamil translations:

- `Destination.NameTamil` / `DescriptionTamil`
- `VisaInfo.CountryTamil` / `RequiredDocumentsTamil`

If you're not fluent in Tamil, add English text and mark the PR with a `needs-tamil-review` label.

## Code Style

- Follow standard C# conventions
- Use `record` types for DTOs
- Keep controllers thin — business logic goes in Services
- Use async/await for all database operations

## Regions

| Enum Value      | Description                        |
|-----------------|------------------------------------|
| `Chennai`       | Within Chennai city limits          |
| `AroundChennai` | 50-200 km from Chennai             |
| `SouthIndia`    | Tamil Nadu (outside Chennai), Kerala, Karnataka, Andhra Pradesh, Telangana |
| `NorthIndia`    | All states north of the Vindhyas   |
| `International` | Outside India                       |

## Categories

`Beach`, `Mountain`, `Temple`, `Heritage`, `Urban`, `Offbeat`

A destination can only have one primary category. Use `IsOffbeat = true` to additionally flag hidden gems.

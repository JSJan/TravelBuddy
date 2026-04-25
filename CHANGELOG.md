# Changelog

All notable changes to TravelBuddy will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [0.1.0] - 2026-04-18

### Added

- **Project scaffold** — ASP.NET Core 9 Web API with EF Core + SQLite
- **Destination Explorer API**
  - Browse destinations by region: Chennai, Around Chennai, South India, North India, International
  - Filter by category (Beach, Mountain, Temple, Heritage, Urban, Offbeat)
  - Filter for offbeat/unexplored destinations
  - Best month recommendations (GET `/api/destinations/by-month/{month}`)
- **Budget Calculator API**
  - Calculate trip costs for Budget / Mid / Luxury tiers
  - Supports number of days and people
  - Returns accommodation, food, transport, and entry fee breakdowns
- **Travel Options**
  - Flight, train, bus, cab options from Chennai
  - Real estimated price ranges and duration
  - Budget-friendly flags and booking tips
- **Visa Guide API**
  - 5 countries: Singapore, Sri Lanka, Indonesia (Bali), UAE (Dubai), Thailand
  - Required documents, costs, processing time
  - Visa-on-arrival and visa-free flags
- **Tamil Language Support**
  - All destination names and descriptions in Tamil (தமிழ்)
  - Visa document requirements in Tamil
- **Seed Data** — 24 curated destinations with cost estimates, travel options, and visa info
- **Embedded UI** — Single-page dashboard to browse destinations, calculate budgets, and view visa info
- **Documentation** — README, LOCALSETUP, CONTRIBUTING, CHANGELOG

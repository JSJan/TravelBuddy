using Microsoft.EntityFrameworkCore;
using TravelBuddy.Api.Data;
using TravelBuddy.Api.Models;
using TravelBuddy.Api.Models.Dto;

namespace TravelBuddy.Api.Services;

public class DestinationService
{
    private readonly TravelBuddyDbContext _db;

    public DestinationService(TravelBuddyDbContext db) => _db = db;

    public async Task<List<DestinationSummaryDto>> GetAllAsync(Region? region = null, string? category = null, bool? offbeatOnly = null)
    {
        var query = _db.Destinations.AsQueryable();

        if (region.HasValue)
            query = query.Where(d => d.Region == region.Value);

        if (!string.IsNullOrEmpty(category))
            query = query.Where(d => d.Category == category);

        if (offbeatOnly == true)
            query = query.Where(d => d.IsOffbeat);

        return await query.Select(d => new DestinationSummaryDto(
            d.Id, d.Name, d.NameTamil, d.Description, d.DescriptionTamil,
            d.Region.ToString(), d.State, d.Country, d.BestMonths,
            d.Category, d.IsOffbeat, d.ImageUrl
        )).ToListAsync();
    }

    public async Task<DestinationDetailDto?> GetByIdAsync(int id)
    {
        return await _db.Destinations
            .Include(d => d.CostEstimates)
            .Include(d => d.TravelOptions)
            .Include(d => d.AccommodationOptions)
            .Include(d => d.Links)
            .Include(d => d.Itinerary)
            .Where(d => d.Id == id)
            .Select(d => new DestinationDetailDto(
                d.Id, d.Name, d.NameTamil, d.Description, d.DescriptionTamil,
                d.Region.ToString(), d.State, d.Country, d.Latitude, d.Longitude,
                d.BestMonths, d.Category, d.IsOffbeat, d.ImageUrl,
                d.CostEstimates.Select(c => new CostEstimateDto(
                    c.BudgetLevel.ToString(), c.AccommodationPerNight, c.FoodPerDay,
                    c.LocalTransportPerDay, c.EntryFeesTotal, c.SuggestedDays, c.Currency,
                    (c.AccommodationPerNight + c.FoodPerDay + c.LocalTransportPerDay) * c.SuggestedDays + c.EntryFeesTotal,
                    c.LastRevisedDate,
                    c.Notes
                )).ToList(),
                d.TravelOptions.Select(t => new TravelOptionDto(
                    t.Mode.ToString(), t.FromCity, t.EstimatedCostMin, t.EstimatedCostMax,
                    t.EstimatedDuration, t.BookingTip, t.IsBudgetFriendly, t.LastRevisedDate
                )).ToList(),
                d.AccommodationOptions.Select(a => new AccommodationOptionDto(
                    a.Type.ToString(), a.Name, a.PricePerNightMin, a.PricePerNightMax,
                    a.BookingPlatform, a.BookingUrl, a.Amenities, a.IsBudgetFriendly,
                    a.LastRevisedDate, a.Notes
                )).ToList(),
                d.Links.Select(l => new DestinationLinkDto(
                    l.Type.ToString(), l.Title, l.Url, l.Description
                )).ToList(),
                d.Itinerary.OrderBy(i => i.DayNumber).Select(i => new ItineraryDayDto(
                    i.DayNumber, i.Title, i.Description, i.Activities, i.MealTip, i.EstimatedCostPerPerson
                )).ToList()
            )).FirstOrDefaultAsync();
    }

    public async Task<List<DestinationSummaryDto>> GetByMonthAsync(int month)
    {
        var monthName = new DateTime(2025, month, 1).ToString("MMMM");

        return await _db.Destinations
            .Where(d => d.BestMonths.Contains(monthName))
            .Select(d => new DestinationSummaryDto(
                d.Id, d.Name, d.NameTamil, d.Description, d.DescriptionTamil,
                d.Region.ToString(), d.State, d.Country, d.BestMonths,
                d.Category, d.IsOffbeat, d.ImageUrl
            )).ToListAsync();
    }
}

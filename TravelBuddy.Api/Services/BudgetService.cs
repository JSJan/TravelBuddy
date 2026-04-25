using Microsoft.EntityFrameworkCore;
using TravelBuddy.Api.Data;
using TravelBuddy.Api.Models;
using TravelBuddy.Api.Models.Dto;

namespace TravelBuddy.Api.Services;

public class BudgetService
{
    private readonly TravelBuddyDbContext _db;

    public BudgetService(TravelBuddyDbContext db) => _db = db;

    public async Task<TripBudgetResponse?> CalculateAsync(TripBudgetRequest request)
    {
        if (!Enum.TryParse<BudgetLevel>(request.BudgetLevel, true, out var level))
            return null;

        var destination = await _db.Destinations
            .Include(d => d.CostEstimates)
            .Include(d => d.TravelOptions)
            .FirstOrDefaultAsync(d => d.Id == request.DestinationId);

        if (destination is null)
            return null;

        var estimate = destination.CostEstimates.FirstOrDefault(c => c.BudgetLevel == level);
        if (estimate is null)
            return null;

        var days = request.NumberOfDays > 0 ? request.NumberOfDays : estimate.SuggestedDays;
        var people = request.NumberOfPeople > 0 ? request.NumberOfPeople : 1;

        var accommodation = estimate.AccommodationPerNight * days;
        var food = estimate.FoodPerDay * days * people;
        var transport = estimate.LocalTransportPerDay * days;
        var entry = estimate.EntryFeesTotal * people;
        var total = accommodation + food + transport + entry;

        var travelOptions = destination.TravelOptions.Select(t => new TravelOptionDto(
            t.Mode.ToString(), t.FromCity, t.EstimatedCostMin, t.EstimatedCostMax,
            t.EstimatedDuration, t.BookingTip, t.IsBudgetFriendly, t.LastRevisedDate
        )).ToList();

        return new TripBudgetResponse(
            destination.Name, level.ToString(), days, people,
            accommodation, food, transport, entry, total,
            estimate.Currency, travelOptions
        );
    }
}

namespace TravelBuddy.Api.Models;

public class CostEstimate
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
    public required BudgetLevel BudgetLevel { get; set; }
    public decimal AccommodationPerNight { get; set; }
    public decimal FoodPerDay { get; set; }
    public decimal LocalTransportPerDay { get; set; }
    public decimal EntryFeesTotal { get; set; }
    public int SuggestedDays { get; set; }
    public required string Currency { get; set; }
    public DateOnly LastRevisedDate { get; set; }
    public string? Notes { get; set; }
}

public enum BudgetLevel
{
    Budget,
    Mid,
    Luxury
}

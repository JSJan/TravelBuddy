namespace TravelBuddy.Api.Models;

public class AccommodationOption
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
    public required AccommodationType Type { get; set; }
    public required string Name { get; set; }
    public decimal PricePerNightMin { get; set; }
    public decimal PricePerNightMax { get; set; }
    public required string BookingPlatform { get; set; }
    public string? BookingUrl { get; set; }
    public string? Amenities { get; set; }
    public bool IsBudgetFriendly { get; set; }
    public DateOnly LastRevisedDate { get; set; }
    public string? Notes { get; set; }
}

public enum AccommodationType
{
    Zostel,
    BudgetHotel,
    MidRangeHotel,
    LuxuryHotel,
    Homestay,
    Resort
}

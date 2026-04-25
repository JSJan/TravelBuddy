namespace TravelBuddy.Api.Models;

public class TravelOption
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
    public required TravelMode Mode { get; set; }
    public required string FromCity { get; set; }
    public decimal EstimatedCostMin { get; set; }
    public decimal EstimatedCostMax { get; set; }
    public required string EstimatedDuration { get; set; }
    public string? BookingTip { get; set; }
    public bool IsBudgetFriendly { get; set; }
    public DateOnly LastRevisedDate { get; set; }
}

public enum TravelMode
{
    Flight,
    Train,
    Bus,
    Cab,
    SharedCab,
    Auto,
    Metro,
    RentedScooty,
    RentedBike,
    SelfDriveCar
}

using System.ComponentModel.DataAnnotations;

namespace TravelBuddy.Api.Models;

public class ItineraryDay
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
    public int DayNumber { get; set; }

    [Required] public string Title { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    public string? Activities { get; set; }
    public string? MealTip { get; set; }
    public decimal EstimatedCostPerPerson { get; set; }
}

namespace TravelBuddy.Api.Models;

public class Destination
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string NameTamil { get; set; }
    public required string Description { get; set; }
    public required string DescriptionTamil { get; set; }
    public required Region Region { get; set; }
    public required string State { get; set; }
    public required string Country { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public required string BestMonths { get; set; }
    public required string Category { get; set; } // Beach, Mountain, Temple, Heritage, Urban, Offbeat
    public bool IsOffbeat { get; set; }
    public string? ImageUrl { get; set; }

    public ICollection<CostEstimate> CostEstimates { get; set; } = [];
    public ICollection<TravelOption> TravelOptions { get; set; } = [];
    public ICollection<AccommodationOption> AccommodationOptions { get; set; } = [];
    public ICollection<DestinationLink> Links { get; set; } = [];
    public ICollection<ItineraryDay> Itinerary { get; set; } = [];
}

public enum Region
{
    Chennai,
    AroundChennai,
    SouthIndia,
    NorthIndia,
    International
}

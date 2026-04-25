namespace TravelBuddy.Api.Models;

public class DestinationLink
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;
    public required LinkType Type { get; set; }
    public required string Title { get; set; }
    public required string Url { get; set; }
    public string? Description { get; set; }
}

public enum LinkType
{
    InstagramHashtag,
    InstagramAccount,
    YouTubeSearch,
    YouTubeChannel,
    YouTubeVideo,
    BookingLink,
    ReviewSite,
    OfficialSite,
    GoogleMaps
}

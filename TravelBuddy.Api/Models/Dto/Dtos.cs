namespace TravelBuddy.Api.Models.Dto;

public record DestinationSummaryDto(
    int Id,
    string Name,
    string NameTamil,
    string Description,
    string DescriptionTamil,
    string Region,
    string State,
    string Country,
    string BestMonths,
    string Category,
    bool IsOffbeat,
    string? ImageUrl
);

public record DestinationDetailDto(
    int Id,
    string Name,
    string NameTamil,
    string Description,
    string DescriptionTamil,
    string Region,
    string State,
    string Country,
    double Latitude,
    double Longitude,
    string BestMonths,
    string Category,
    bool IsOffbeat,
    string? ImageUrl,
    List<CostEstimateDto> CostEstimates,
    List<TravelOptionDto> TravelOptions,
    List<AccommodationOptionDto> AccommodationOptions,
    List<DestinationLinkDto> Links,
    List<ItineraryDayDto> Itinerary
);

public record ItineraryDayDto(
    int DayNumber,
    string Title,
    string Description,
    string? Activities,
    string? MealTip,
    decimal EstimatedCostPerPerson
);

public record CostEstimateDto(
    string BudgetLevel,
    decimal AccommodationPerNight,
    decimal FoodPerDay,
    decimal LocalTransportPerDay,
    decimal EntryFeesTotal,
    int SuggestedDays,
    string Currency,
    decimal TotalEstimate,
    DateOnly LastRevisedDate,
    string? Notes
);

public record TravelOptionDto(
    string Mode,
    string FromCity,
    decimal EstimatedCostMin,
    decimal EstimatedCostMax,
    string EstimatedDuration,
    string? BookingTip,
    bool IsBudgetFriendly,
    DateOnly LastRevisedDate
);

public record AccommodationOptionDto(
    string Type,
    string Name,
    decimal PricePerNightMin,
    decimal PricePerNightMax,
    string BookingPlatform,
    string? BookingUrl,
    string? Amenities,
    bool IsBudgetFriendly,
    DateOnly LastRevisedDate,
    string? Notes
);

public record TripBudgetRequest(
    int DestinationId,
    int NumberOfDays,
    int NumberOfPeople,
    string BudgetLevel
);

public record TripBudgetResponse(
    string DestinationName,
    string BudgetLevel,
    int NumberOfDays,
    int NumberOfPeople,
    decimal AccommodationTotal,
    decimal FoodTotal,
    decimal LocalTransportTotal,
    decimal EntryFeesTotal,
    decimal GrandTotal,
    string Currency,
    List<TravelOptionDto> TravelOptions
);

public record VisaInfoDto(
    string Country,
    string CountryTamil,
    string VisaType,
    decimal EstimatedCostINR,
    string ProcessingTime,
    string RequiredDocuments,
    string RequiredDocumentsTamil,
    bool IsVisaOnArrival,
    bool IsVisaFree,
    string? EmbassyUrl,
    string? Notes
);

public record DestinationLinkDto(
    string Type,
    string Title,
    string Url,
    string? Description
);

// AI Discovery DTOs
public record AiDiscoverRequest(
    string? Query,
    string? Region,
    string? TravelStyle,
    int? BudgetPerDayINR,
    int? Month
);

public record AiDestinationSuggestion(
    string Name,
    string Country,
    string WhyVisit,
    string BestMonths,
    string Category,
    string EstimatedBudgetPerDay,
    string[] TopAttractions,
    AiSocialLinks SocialLinks
);

public record AiSocialLinks(
    string InstagramHashtag,
    string YouTubeSearch,
    string GoogleMapsSearch,
    string BookingSearch,
    string TripAdvisorSearch
);

public record AiDiscoverResponse(
    string Query,
    List<AiDestinationSuggestion> Suggestions,
    string Disclaimer
);

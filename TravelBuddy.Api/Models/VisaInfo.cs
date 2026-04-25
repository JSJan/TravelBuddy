namespace TravelBuddy.Api.Models;

public class VisaInfo
{
    public int Id { get; set; }
    public required string Country { get; set; }
    public required string CountryTamil { get; set; }
    public required string VisaType { get; set; }
    public decimal EstimatedCostINR { get; set; }
    public required string ProcessingTime { get; set; }
    public required string RequiredDocuments { get; set; }
    public required string RequiredDocumentsTamil { get; set; }
    public bool IsVisaOnArrival { get; set; }
    public bool IsVisaFree { get; set; }
    public string? EmbassyUrl { get; set; }
    public string? Notes { get; set; }
}

using Microsoft.EntityFrameworkCore;
using TravelBuddy.Api.Data;
using TravelBuddy.Api.Models.Dto;

namespace TravelBuddy.Api.Services;

public class VisaService
{
    private readonly TravelBuddyDbContext _db;

    public VisaService(TravelBuddyDbContext db) => _db = db;

    public async Task<List<VisaInfoDto>> GetAllAsync()
    {
        return await _db.VisaInfos.Select(v => new VisaInfoDto(
            v.Country, v.CountryTamil, v.VisaType, v.EstimatedCostINR,
            v.ProcessingTime, v.RequiredDocuments, v.RequiredDocumentsTamil,
            v.IsVisaOnArrival, v.IsVisaFree, v.EmbassyUrl, v.Notes
        )).ToListAsync();
    }

    public async Task<VisaInfoDto?> GetByCountryAsync(string country)
    {
        return await _db.VisaInfos
            .Where(v => v.Country.Contains(country))
            .Select(v => new VisaInfoDto(
                v.Country, v.CountryTamil, v.VisaType, v.EstimatedCostINR,
                v.ProcessingTime, v.RequiredDocuments, v.RequiredDocumentsTamil,
                v.IsVisaOnArrival, v.IsVisaFree, v.EmbassyUrl, v.Notes
            )).FirstOrDefaultAsync();
    }
}

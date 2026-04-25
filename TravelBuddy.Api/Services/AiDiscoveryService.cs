using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TravelBuddy.Api.Models.Dto;

namespace TravelBuddy.Api.Services;

public class AiDiscoveryService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<AiDiscoveryService> _logger;

    public AiDiscoveryService(HttpClient http, IConfiguration config, ILogger<AiDiscoveryService> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    public async Task<AiDiscoverResponse> DiscoverAsync(AiDiscoverRequest request)
    {
        var apiKey = _config["OpenAI:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
            apiKey = Environment.GetEnvironmentVariable("GITHUB_TOKEN");

        var model = _config["OpenAI:Model"] ?? "gpt-4o-mini";
        var baseUrl = _config["OpenAI:BaseUrl"] ?? "https://models.inference.ai.azure.com";

        if (string.IsNullOrEmpty(apiKey))
        {
            return GetFallbackResponse(request);
        }

        var prompt = BuildPrompt(request);

        try
        {
            var requestBody = new
            {
                model,
                messages = new[]
                {
                    new { role = "system", content = GetSystemPrompt() },
                    new { role = "user", content = prompt }
                },
                temperature = 0.7,
                max_tokens = 3000
            };

            var json = JsonSerializer.Serialize(requestBody);
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var response = await _http.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonDocument.Parse(responseJson);
            var content = result.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            return ParseAiResponse(content, request.Query ?? "travel discovery");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "AI API call failed, using fallback response");
            return GetFallbackResponse(request);
        }
    }

    private static string GetSystemPrompt() => """
        You are a travel expert AI for TravelBuddy, a travel app popular with Tamil-speaking travelers from Chennai, India.
        
        When asked about destinations, respond with EXACTLY this JSON format (no markdown, no backticks):
        [
          {
            "name": "Place Name",
            "country": "Country",
            "whyVisit": "2-3 sentence description of why this place is special",
            "bestMonths": "Month to Month",
            "category": "Beach|Mountain|Temple|Heritage|Urban|Offbeat|Adventure",
            "estimatedBudgetPerDay": "₹X,XXX - ₹X,XXX per person",
            "topAttractions": ["Attraction 1", "Attraction 2", "Attraction 3"]
          }
        ]
        
        Rules:
        - Suggest 5-8 destinations per query
        - Include a mix of popular and offbeat places
        - Budget estimates in INR for an Indian traveler
        - Be specific about attractions, not generic
        - Consider seasonal weather and festivals
        """;

    private static string BuildPrompt(AiDiscoverRequest request)
    {
        var parts = new List<string>();

        if (!string.IsNullOrEmpty(request.Query))
            parts.Add($"User query: {request.Query}");

        if (!string.IsNullOrEmpty(request.Region))
            parts.Add($"Region preference: {request.Region}");

        if (!string.IsNullOrEmpty(request.TravelStyle))
            parts.Add($"Travel style: {request.TravelStyle}");

        if (request.BudgetPerDayINR.HasValue)
            parts.Add($"Budget: ₹{request.BudgetPerDayINR} per day per person");

        if (request.Month.HasValue)
        {
            var monthName = new DateTime(2025, request.Month.Value, 1).ToString("MMMM");
            parts.Add($"Travel month: {monthName}");
        }

        return parts.Count > 0
            ? string.Join(". ", parts) + ". Suggest the best destinations."
            : "Suggest the best tourist destinations for a first-time traveler from Chennai, India.";
    }

    private static AiDiscoverResponse ParseAiResponse(string content, string query)
    {
        // Strip markdown code fences if present
        content = content.Trim();
        if (content.StartsWith("```"))
        {
            var firstNewline = content.IndexOf('\n');
            if (firstNewline > 0) content = content[(firstNewline + 1)..];
            if (content.EndsWith("```")) content = content[..^3];
            content = content.Trim();
        }

        try
        {
            var items = JsonSerializer.Deserialize<List<AiRawSuggestion>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? [];

            var suggestions = items.Select(item => new AiDestinationSuggestion(
                item.Name ?? "Unknown",
                item.Country ?? "Unknown",
                item.WhyVisit ?? "",
                item.BestMonths ?? "",
                item.Category ?? "Urban",
                item.EstimatedBudgetPerDay ?? "",
                item.TopAttractions ?? [],
                GenerateSocialLinks(item.Name ?? "", item.Country ?? "")
            )).ToList();

            return new AiDiscoverResponse(query, suggestions,
                "AI-generated suggestions. Prices are estimates — verify before booking.");
        }
        catch
        {
            return new AiDiscoverResponse(query, [],
                "Could not parse AI response. Try rephrasing your query.");
        }
    }

    private static AiSocialLinks GenerateSocialLinks(string name, string country)
    {
        var searchName = Uri.EscapeDataString(name);
        var searchNameCountry = Uri.EscapeDataString($"{name} {country}");
        var hashTag = name.Replace(" ", "").Replace("'", "");

        return new AiSocialLinks(
            InstagramHashtag: $"https://www.instagram.com/explore/tags/{Uri.EscapeDataString(hashTag.ToLowerInvariant())}/",
            YouTubeSearch: $"https://www.youtube.com/results?search_query={searchNameCountry}+travel+guide",
            GoogleMapsSearch: $"https://www.google.com/maps/search/{searchNameCountry}",
            BookingSearch: $"https://www.booking.com/searchresults.html?ss={searchNameCountry}",
            TripAdvisorSearch: $"https://www.tripadvisor.com/Search?q={searchNameCountry}"
        );
    }

    private static AiDiscoverResponse GetFallbackResponse(AiDiscoverRequest request)
    {
        var suggestions = GetFallbackSuggestions(request.Region, request.TravelStyle);
        var query = request.Query ?? "travel discovery";
        return new AiDiscoverResponse(query, suggestions,
            "Showing curated suggestions (AI not configured). Set OpenAI:ApiKey in appsettings.json for AI-powered discovery.");
    }

    private static List<AiDestinationSuggestion> GetFallbackSuggestions(string? region, string? style)
    {
        var all = new List<(string Name, string Country, string Why, string Months, string Cat, string Budget, string[] Attractions)>
        {
            ("Kyoto", "Japan", "Ancient temples, stunning bamboo groves, and the most beautiful cherry blossoms in the world. A perfect blend of tradition and serenity.", "March to May, October to November", "Heritage", "₹8,000 - ₹15,000", new[] { "Fushimi Inari Shrine", "Arashiyama Bamboo Grove", "Kinkaku-ji Golden Pavilion" }),
            ("Santorini", "Greece", "Iconic white-washed buildings overlooking the Aegean Sea with legendary sunsets and volcanic beaches.", "April to October", "Beach", "₹10,000 - ₹20,000", new[] { "Oia Sunset Point", "Red Beach", "Ancient Akrotiri" }),
            ("Cappadocia", "Turkey", "Surreal fairy-chimney landscapes, underground cities, and magical hot air balloon rides at sunrise.", "April to June, September to November", "Offbeat", "₹5,000 - ₹12,000", new[] { "Hot Air Balloon Ride", "Göreme Open Air Museum", "Derinkuyu Underground City" }),
            ("Banff", "Canada", "Turquoise lakes surrounded by Rocky Mountain peaks, perfect for hiking and wildlife spotting.", "June to September", "Mountain", "₹12,000 - ₹20,000", new[] { "Lake Louise", "Moraine Lake", "Banff Gondola" }),
            ("Petra", "Jordan", "The ancient Rose City carved into pink sandstone cliffs, one of the New Seven Wonders of the World.", "March to May, September to November", "Heritage", "₹6,000 - ₹12,000", new[] { "The Treasury", "The Monastery", "Siq Canyon Walk" }),
            ("Hallstatt", "Austria", "A fairytale lakeside village in the Alps with crystal-clear waters and 7,000 years of salt mining history.", "May to September", "Offbeat", "₹10,000 - ₹18,000", new[] { "Hallstatt Skywalk", "Salt Mine Tour", "Lake Hallstatt Boat Ride" }),
            ("Chefchaouen", "Morocco", "The enchanting Blue City tucked in the Rif Mountains with vibrant blue-washed streets and Moroccan cuisine.", "March to June", "Offbeat", "₹3,000 - ₹7,000", new[] { "The Blue Medina", "Ras El Maa Waterfall", "Spanish Mosque Viewpoint" }),
            ("Queenstown", "New Zealand", "Adventure capital of the world set on a stunning lake surrounded by snow-capped mountains.", "December to February", "Adventure", "₹12,000 - ₹22,000", new[] { "Bungee Jumping at Kawarau Bridge", "Milford Sound", "Skyline Gondola & Luge" }),
            ("Hoi An", "Vietnam", "A charming ancient town with lantern-lit streets, incredible street food, and beautiful beaches nearby.", "February to May", "Heritage", "₹2,000 - ₹5,000", new[] { "Ancient Town Lantern Festival", "My Son Ruins", "An Bang Beach" }),
            ("Reykjavik", "Iceland", "Gateway to Northern Lights, geysers, waterfalls, and the famous Blue Lagoon geothermal spa.", "September to March (Aurora), June to August (Midnight Sun)", "Adventure", "₹15,000 - ₹25,000", new[] { "Blue Lagoon", "Golden Circle Route", "Northern Lights" }),
            ("Jaisalmer", "India", "The Golden City of Rajasthan with a living desert fort, camel safaris, and stunning sand dunes.", "October to March", "Heritage", "₹2,000 - ₹5,000", new[] { "Jaisalmer Fort", "Sam Sand Dunes", "Patwon Ki Haveli" }),
            ("Meghalaya", "India", "India's Scotland — living root bridges, cleanest village in Asia, and breathtaking waterfalls.", "October to May", "Offbeat", "₹2,500 - ₹5,000", new[] { "Living Root Bridges", "Dawki River", "Mawlynnong Village" }),
            ("Lakshadweep", "India", "India's hidden tropical paradise with crystal-clear lagoons, coral reefs, and pristine beaches.", "October to May", "Beach", "₹5,000 - ₹15,000", new[] { "Agatti Island", "Bangaram Atoll", "Glass-bottom Boat Ride" }),
            ("Ziro Valley", "India", "A hidden gem in Arunachal Pradesh with rice paddies, Apatani tribal culture, and a famous music festival.", "March to October", "Offbeat", "₹2,000 - ₹4,000", new[] { "Ziro Music Festival", "Talley Valley Wildlife Sanctuary", "Apatani Tribal Villages" }),
            ("Coorg", "India", "Scotland of India with coffee plantations, misty hills, and adventure activities in Karnataka.", "October to March", "Mountain", "₹2,500 - ₹6,000", new[] { "Abbey Falls", "Raja's Seat", "Dubare Elephant Camp" }),
        };

        var filtered = all.AsEnumerable();

        if (!string.IsNullOrEmpty(region))
        {
            if (region.Contains("India", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(x => x.Country == "India");
            else if (region.Contains("Asia", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(x => x.Country is "Japan" or "Vietnam" or "India");
            else if (region.Contains("Europe", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(x => x.Country is "Greece" or "Turkey" or "Austria" or "Iceland");
        }

        if (!string.IsNullOrEmpty(style))
        {
            filtered = filtered.Where(x => x.Cat.Contains(style, StringComparison.OrdinalIgnoreCase));
        }

        var result = filtered.Take(8).ToList();
        if (result.Count == 0) result = all.Take(6).ToList();

        return result.Select(x => new AiDestinationSuggestion(
            x.Name, x.Country, x.Why, x.Months, x.Cat, x.Budget, x.Attractions,
            GenerateSocialLinks(x.Name, x.Country)
        )).ToList();
    }

    private class AiRawSuggestion
    {
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? WhyVisit { get; set; }
        public string? BestMonths { get; set; }
        public string? Category { get; set; }
        public string? EstimatedBudgetPerDay { get; set; }
        public string[]? TopAttractions { get; set; }
    }
}

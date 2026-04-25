using Microsoft.EntityFrameworkCore;
using TravelBuddy.Api.Models;

namespace TravelBuddy.Api.Data;

public static class SeedData
{
    private static readonly DateOnly Baseline = new(2025, 4, 1);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedDestinations(modelBuilder);
        SeedAccommodationOptions(modelBuilder);
        SeedCostEstimates(modelBuilder);
        SeedTravelOptions(modelBuilder);
        SeedVisaInfos(modelBuilder);
        SeedDestinationLinks(modelBuilder);
        SeedItineraryDays(modelBuilder);
    }

    private static void SeedDestinations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Destination>().HasData(
            // Within Chennai
            new Destination { Id = 1, Name = "Marina Beach", NameTamil = "மெரீனா கடற்கரை", Description = "One of the longest urban beaches in the world, stretching 13 km along the Bay of Bengal.", DescriptionTamil = "வங்காள விரிகுடாவில் 13 கி.மீ. நீண்ட உலகின் மிக நீளமான நகர கடற்கரைகளில் ஒன்று.", Region = Region.Chennai, State = "Tamil Nadu", Country = "India", Latitude = 13.0500, Longitude = 80.2824, BestMonths = "November to February", Category = "Beach", IsOffbeat = false },
            new Destination { Id = 2, Name = "Kapaleeshwarar Temple", NameTamil = "கபாலீஸ்வரர் கோயில்", Description = "Historic Shiva temple in Mylapore built in Dravidian architecture style.", DescriptionTamil = "மயிலாப்பூரில் திராவிட கட்டிடக்கலையில் கட்டப்பட்ட வரலாற்று சிவன் கோயில்.", Region = Region.Chennai, State = "Tamil Nadu", Country = "India", Latitude = 13.0339, Longitude = 80.2695, BestMonths = "October to March", Category = "Temple", IsOffbeat = false },
            new Destination { Id = 3, Name = "DakshinaChitra", NameTamil = "தக்ஷிணசித்ரா", Description = "A living museum of art, architecture, and crafts of South India.", DescriptionTamil = "தென்னிந்தியாவின் கலை, கட்டிடக்கலை மற்றும் கைவினைப்பொருட்களின் உயிருள்ள அருங்காட்சியகம்.", Region = Region.Chennai, State = "Tamil Nadu", Country = "India", Latitude = 12.8173, Longitude = 80.2252, BestMonths = "October to March", Category = "Heritage", IsOffbeat = true },
            new Destination { Id = 4, Name = "Guindy National Park", NameTamil = "கிண்டி தேசிய பூங்கா", Description = "One of the smallest national parks located right inside the city with deer, snakes, and birds.", DescriptionTamil = "நகரத்திற்குள்ளேயே மான், பாம்பு மற்றும் பறவைகளுடன் மிகச்சிறிய தேசிய பூங்காக்களில் ஒன்று.", Region = Region.Chennai, State = "Tamil Nadu", Country = "India", Latitude = 13.0067, Longitude = 80.2206, BestMonths = "November to February", Category = "Offbeat", IsOffbeat = true },

            // Around Chennai
            new Destination { Id = 5, Name = "Mahabalipuram", NameTamil = "மாமல்லபுரம்", Description = "UNESCO World Heritage site with ancient rock-cut temples and Shore Temple.", DescriptionTamil = "பண்டைய பாறை வெட்டப்பட்ட கோயில்கள் மற்றும் கடற்கரை கோயிலுடன் யுனெஸ்கோ உலக பாரம்பரிய தளம்.", Region = Region.AroundChennai, State = "Tamil Nadu", Country = "India", Latitude = 12.6172, Longitude = 80.1927, BestMonths = "October to March", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 6, Name = "Pondicherry", NameTamil = "புதுச்சேரி", Description = "French colonial charm with vibrant cafes, Auroville, and serene beaches.", DescriptionTamil = "பிரெஞ்சு காலனித்துவ அழகு, உயிரோட்டமான கஃபேக்கள், அரோவில் மற்றும் அமைதியான கடற்கரைகள்.", Region = Region.AroundChennai, State = "Puducherry", Country = "India", Latitude = 11.9416, Longitude = 79.8083, BestMonths = "October to March", Category = "Beach", IsOffbeat = false },
            new Destination { Id = 7, Name = "Yelagiri Hills", NameTamil = "ஏலகிரி மலைகள்", Description = "A lesser-known hill station perfect for trekking and nature walks.", DescriptionTamil = "நடைபயணம் மற்றும் இயற்கை நடைக்கு ஏற்ற குறைவாக அறியப்பட்ட மலை நிலையம்.", Region = Region.AroundChennai, State = "Tamil Nadu", Country = "India", Latitude = 12.5830, Longitude = 78.6349, BestMonths = "September to February", Category = "Mountain", IsOffbeat = true },
            new Destination { Id = 8, Name = "Pulicat Lake", NameTamil = "புலிக்காட் ஏரி", Description = "India's second largest brackish water lagoon, a flamingo paradise in winter.", DescriptionTamil = "இந்தியாவின் இரண்டாவது பெரிய உப்பு நீர் கடல்நீர் ஏரி, குளிர்காலத்தில் பூநாரைகளின் சொர்க்கம்.", Region = Region.AroundChennai, State = "Tamil Nadu", Country = "India", Latitude = 13.4167, Longitude = 80.3167, BestMonths = "November to February", Category = "Offbeat", IsOffbeat = true },

            // South India
            new Destination { Id = 9, Name = "Munnar", NameTamil = "மூணார்", Description = "Lush tea plantations, misty hills, and cool climate in the Western Ghats.", DescriptionTamil = "மேற்குத் தொடர்ச்சி மலையில் பசுமையான தேயிலை தோட்டங்கள், மூடுபனி மலைகள் மற்றும் குளிர்ந்த காலநிலை.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 10.0889, Longitude = 77.0595, BestMonths = "September to March", Category = "Mountain", IsOffbeat = false },
            new Destination { Id = 10, Name = "Hampi", NameTamil = "ஹம்பி", Description = "UNESCO site with stunning ruins of the Vijayanagara Empire.", DescriptionTamil = "விஜயநகர பேரரசின் அற்புதமான இடிபாடுகளுடன் யுனெஸ்கோ தளம்.", Region = Region.SouthIndia, State = "Karnataka", Country = "India", Latitude = 15.3350, Longitude = 76.4600, BestMonths = "October to February", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 11, Name = "Alleppey Backwaters", NameTamil = "ஆலப்புழா பின்நீர்", Description = "Serene houseboat rides through Kerala's famous network of canals and lagoons.", DescriptionTamil = "கேரளாவின் புகழ்பெற்ற கால்வாய்கள் மற்றும் ஏரிகளின் வலையமைப்பு வழியாக அமைதியான படகு சவாரிகள்.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 9.4981, Longitude = 76.3388, BestMonths = "August to March", Category = "Offbeat", IsOffbeat = false },
            new Destination { Id = 12, Name = "Gokarna", NameTamil = "கோகர்ணா", Description = "Pristine beaches and a laid-back alternative to crowded Goa.", DescriptionTamil = "தூய்மையான கடற்கரைகள் மற்றும் நெரிசலான கோவாவுக்கு ஒரு நிதானமான மாற்று.", Region = Region.SouthIndia, State = "Karnataka", Country = "India", Latitude = 14.5479, Longitude = 74.3188, BestMonths = "October to March", Category = "Beach", IsOffbeat = true },
            new Destination { Id = 13, Name = "Ooty", NameTamil = "ஊட்டி", Description = "Queen of Hill Stations with toy train, botanical gardens, and pleasant weather.", DescriptionTamil = "பொம்மை ரயில், தாவரவியல் பூங்கா மற்றும் இனிமையான வானிலையுடன் மலை நிலையங்களின் ராணி.", Region = Region.SouthIndia, State = "Tamil Nadu", Country = "India", Latitude = 11.4102, Longitude = 76.6950, BestMonths = "October to June", Category = "Mountain", IsOffbeat = false },
            new Destination { Id = 14, Name = "Kodaikanal", NameTamil = "கொடைக்கானல்", Description = "Princess of Hill Stations known for its star-shaped lake and verdant forests.", DescriptionTamil = "நட்சத்திர வடிவ ஏரி மற்றும் பசுமையான காடுகளுக்கு பெயர்பெற்ற மலை நிலையங்களின் இளவரசி.", Region = Region.SouthIndia, State = "Tamil Nadu", Country = "India", Latitude = 10.2381, Longitude = 77.4892, BestMonths = "October to June", Category = "Mountain", IsOffbeat = false },

            // North India
            new Destination { Id = 15, Name = "Manali", NameTamil = "மணாலி", Description = "Adventure hub with snow-capped peaks, river rafting, and Rohtang Pass.", DescriptionTamil = "பனி மூடிய சிகரங்கள், ஆற்று படகு சவாரி மற்றும் ரோத்தாங் கணவாய் கொண்ட சாகச மையம்.", Region = Region.NorthIndia, State = "Himachal Pradesh", Country = "India", Latitude = 32.2396, Longitude = 77.1887, BestMonths = "October to June", Category = "Mountain", IsOffbeat = false },
            new Destination { Id = 16, Name = "Jaipur", NameTamil = "ஜெய்ப்பூர்", Description = "The Pink City with magnificent forts, palaces, and vibrant bazaars.", DescriptionTamil = "அற்புதமான கோட்டைகள், அரண்மனைகள் மற்றும் உயிரோட்டமான சந்தைகள் கொண்ட இளஞ்சிவப்பு நகரம்.", Region = Region.NorthIndia, State = "Rajasthan", Country = "India", Latitude = 26.9124, Longitude = 75.7873, BestMonths = "October to March", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 17, Name = "Varanasi", NameTamil = "வாரணாசி", Description = "One of the oldest living cities, sacred ghats, and the mesmerizing Ganga Aarti.", DescriptionTamil = "உலகின் பழமையான நகரங்களில் ஒன்று, புனித படித்துறைகள் மற்றும் கங்கா ஆரத்தி.", Region = Region.NorthIndia, State = "Uttar Pradesh", Country = "India", Latitude = 25.3176, Longitude = 83.0064, BestMonths = "October to March", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 18, Name = "Spiti Valley", NameTamil = "ஸ்பிதி பள்ளத்தாக்கு", Description = "A cold desert mountain valley with ancient monasteries and surreal landscapes.", DescriptionTamil = "பண்டைய மடங்கள் மற்றும் கனவு போன்ற நிலப்பரப்புகளுடன் குளிர் பாலைவன மலை பள்ளத்தாக்கு.", Region = Region.NorthIndia, State = "Himachal Pradesh", Country = "India", Latitude = 32.2460, Longitude = 78.0349, BestMonths = "June to September", Category = "Mountain", IsOffbeat = true },
            new Destination { Id = 19, Name = "Rishikesh", NameTamil = "ரிஷிகேஷ்", Description = "Yoga capital of the world with adventure sports like bungee jumping and rafting.", DescriptionTamil = "பஞ்சி ஜம்பிங் மற்றும் ராப்டிங் போன்ற சாகச விளையாட்டுகளுடன் உலகின் யோகா தலைநகரம்.", Region = Region.NorthIndia, State = "Uttarakhand", Country = "India", Latitude = 30.0869, Longitude = 78.2676, BestMonths = "September to November, February to May", Category = "Mountain", IsOffbeat = false },

            // International
            new Destination { Id = 20, Name = "Singapore", NameTamil = "சிங்கப்பூர்", Description = "A vibrant city-state with Gardens by the Bay, Sentosa, and amazing street food. Tamil is an official language!", DescriptionTamil = "கார்டன்ஸ் பை தி பே, சென்டோசா மற்றும் அற்புதமான தெரு உணவுகள் கொண்ட உயிரோட்டமான நகர-மாநிலம். தமிழ் ஒரு அதிகாரப்பூர்வ மொழி!", Region = Region.International, State = "", Country = "Singapore", Latitude = 1.3521, Longitude = 103.8198, BestMonths = "February to April", Category = "Urban", IsOffbeat = false },
            new Destination { Id = 21, Name = "Sri Lanka", NameTamil = "இலங்கை", Description = "Nearby island nation with ancient temples, tea country, and beautiful beaches. Tamil widely spoken.", DescriptionTamil = "பண்டைய கோயில்கள், தேயிலை நாடு மற்றும் அழகான கடற்கரைகள் கொண்ட அருகிலுள்ள தீவு நாடு. தமிழ் பரவலாக பேசப்படுகிறது.", Region = Region.International, State = "", Country = "Sri Lanka", Latitude = 7.8731, Longitude = 80.7718, BestMonths = "December to March", Category = "Beach", IsOffbeat = false },
            new Destination { Id = 22, Name = "Bali", NameTamil = "பாலி", Description = "Indonesian island paradise with rice terraces, temples, and world-class surfing.", DescriptionTamil = "நெல் வயல்கள், கோயில்கள் மற்றும் உலகத் தரம் வாய்ந்த சர்ஃபிங் கொண்ட இந்தோனேசிய தீவு சொர்க்கம்.", Region = Region.International, State = "", Country = "Indonesia", Latitude = -8.3405, Longitude = 115.0920, BestMonths = "April to October", Category = "Beach", IsOffbeat = false },
            new Destination { Id = 23, Name = "Dubai", NameTamil = "துபாய்", Description = "Futuristic skyline, desert safaris, and luxury shopping in the UAE.", DescriptionTamil = "எதிர்கால வான்வரி, பாலைவன சஃபாரிகள் மற்றும் ஐக்கிய அரபு எமிரேட்ஸில் ஆடம்பர ஷாப்பிங்.", Region = Region.International, State = "", Country = "UAE", Latitude = 25.2048, Longitude = 55.2708, BestMonths = "November to March", Category = "Urban", IsOffbeat = false },
            new Destination { Id = 24, Name = "Thailand", NameTamil = "தாய்லாந்து", Description = "Temples, tropical beaches, and incredible street food at budget-friendly prices.", DescriptionTamil = "கோயில்கள், வெப்பமண்டல கடற்கரைகள் மற்றும் குறைந்த விலையில் நம்பமுடியாத தெரு உணவுகள்.", Region = Region.International, State = "", Country = "Thailand", Latitude = 15.8700, Longitude = 100.9925, BestMonths = "November to February", Category = "Beach", IsOffbeat = false },

            // Kerala destinations
            new Destination { Id = 25, Name = "Wayanad", NameTamil = "வயநாடு", Description = "Misty hills, wildlife sanctuaries, ancient caves, and spice plantations in Kerala's green paradise.", DescriptionTamil = "கேரளாவின் பசுமை சொர்க்கத்தில் மூடுபனி மலைகள், வனவிலங்கு சரணாலயங்கள், பண்டைய குகைகள் மற்றும் மசாலா தோட்டங்கள்.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 11.6854, Longitude = 76.1320, BestMonths = "October to May", Category = "Mountain", IsOffbeat = true, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4e/Edakkal_Caves_view.jpg/1280px-Edakkal_Caves_view.jpg" },
            new Destination { Id = 26, Name = "Thekkady (Periyar)", NameTamil = "தேக்கடி (பெரியாறு)", Description = "Famous for Periyar Wildlife Sanctuary with elephants, boat rides, and spice garden tours.", DescriptionTamil = "யானைகள், படகு சவாரிகள் மற்றும் மசாலா தோட்ட சுற்றுலாவுடன் பெரியாறு வனவிலங்கு சரணாலயத்திற்கு புகழ்பெற்றது.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 9.6000, Longitude = 77.1667, BestMonths = "September to March", Category = "Offbeat", IsOffbeat = false },
            new Destination { Id = 27, Name = "Kochi", NameTamil = "கொச்சி", Description = "Queen of the Arabian Sea — Chinese fishing nets, Fort Kochi, spice markets, and vibrant arts scene.", DescriptionTamil = "அரேபிய கடலின் ராணி — சீன மீன்பிடி வலைகள், கோட்டை கொச்சி, மசாலா சந்தைகள் மற்றும் உயிரோட்டமான கலை காட்சி.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 9.9312, Longitude = 76.2673, BestMonths = "October to March", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 28, Name = "Varkala", NameTamil = "வர்கலா", Description = "Stunning cliff beach with mineral water springs, Ayurvedic spas, and laid-back hippie vibes.", DescriptionTamil = "கனிம நீர் ஊற்றுகள், ஆயுர்வேத ஸ்பாக்கள் மற்றும் நிதானமான ஹிப்பி சூழலுடன் அற்புதமான குன்று கடற்கரை.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 8.7379, Longitude = 76.7163, BestMonths = "October to March", Category = "Beach", IsOffbeat = true, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/b/ba/Varkala_Beach.jpg/1280px-Varkala_Beach.jpg" },

            // Tamil Nadu / Kanyakumari & hill stations
            new Destination { Id = 29, Name = "Kanyakumari", NameTamil = "கன்னியாகுமரி", Description = "Where three oceans meet — the southernmost tip of India with spectacular sunrise and sunset over the sea.", DescriptionTamil = "மூன்று கடல்கள் சந்திக்கும் இடம் — கடலின் மீது அற்புதமான சூரிய உதயம் மற்றும் சூரிய அஸ்தமனத்துடன் இந்தியாவின் தென்கோடி முனை.", Region = Region.SouthIndia, State = "Tamil Nadu", Country = "India", Latitude = 8.0883, Longitude = 77.5385, BestMonths = "October to March", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 30, Name = "Coonoor", NameTamil = "குன்னூர்", Description = "Quieter alternative to Ooty with tea estates, Sim's Park, and the famous Nilgiri Mountain Railway.", DescriptionTamil = "தேயிலை தோட்டங்கள், சிம்ஸ் பூங்கா மற்றும் புகழ்பெற்ற நீலகிரி மலை ரயில்வேயுடன் ஊட்டிக்கு அமைதியான மாற்று.", Region = Region.SouthIndia, State = "Tamil Nadu", Country = "India", Latitude = 11.3530, Longitude = 76.7959, BestMonths = "October to March", Category = "Mountain", IsOffbeat = true },
            new Destination { Id = 31, Name = "Coorg (Kodagu)", NameTamil = "குர்க் (கொடகு)", Description = "Scotland of India — coffee plantations, misty waterfalls, and adventure trails in Karnataka.", DescriptionTamil = "இந்தியாவின் ஸ்காட்லாந்து — காபி தோட்டங்கள், மூடுபனி நீர்வீழ்ச்சிகள் மற்றும் கர்நாடகாவில் சாகச பாதைகள்.", Region = Region.SouthIndia, State = "Karnataka", Country = "India", Latitude = 12.3375, Longitude = 75.8069, BestMonths = "October to March", Category = "Mountain", IsOffbeat = false },

            // Sri Lanka sub-destinations
            new Destination { Id = 32, Name = "Ella, Sri Lanka", NameTamil = "எல்லா, இலங்கை", Description = "Scenic hill country town famous for Nine Arches Bridge, tea plantations, and Little Adam's Peak.", DescriptionTamil = "ஒன்பது வளைவு பாலம், தேயிலை தோட்டங்கள் மற்றும் லிட்டில் ஆடம்ஸ் பீக்கிற்கு புகழ்பெற்ற எழில் மலைநாட்டு நகரம்.", Region = Region.International, State = "", Country = "Sri Lanka", Latitude = 6.8667, Longitude = 81.0466, BestMonths = "January to March", Category = "Mountain", IsOffbeat = true },
            new Destination { Id = 33, Name = "Sigiriya, Sri Lanka", NameTamil = "சிகிரியா, இலங்கை", Description = "Ancient rock fortress rising 200m — one of Sri Lanka's most iconic UNESCO World Heritage Sites.", DescriptionTamil = "200 மீ உயரம் உயரும் பண்டைய பாறை கோட்டை — இலங்கையின் மிக சின்னமான யுனெஸ்கோ உலக பாரம்பரிய தளங்களில் ஒன்று.", Region = Region.International, State = "", Country = "Sri Lanka", Latitude = 7.9570, Longitude = 80.7603, BestMonths = "January to April", Category = "Heritage", IsOffbeat = false },

            // Nepal
            new Destination { Id = 34, Name = "Kathmandu", NameTamil = "காத்மாண்டு", Description = "Ancient temples, bustling markets, and gateway to Everest. A spiritual and cultural capital.", DescriptionTamil = "பண்டைய கோயில்கள், பரபரப்பான சந்தைகள் மற்றும் எவரெஸ்ட் நுழைவாயில். ஆன்மீக மற்றும் கலாச்சார தலைநகரம்.", Region = Region.International, State = "", Country = "Nepal", Latitude = 27.7172, Longitude = 85.3240, BestMonths = "October to December, March to May", Category = "Heritage", IsOffbeat = false },
            new Destination { Id = 35, Name = "Pokhara", NameTamil = "பொக்காரா", Description = "Lakeside paradise with Annapurna mountain views, paragliding, and serene Phewa Lake.", DescriptionTamil = "அன்னபூர்ணா மலை காட்சிகள், பாராகிளைடிங் மற்றும் அமைதியான பேவா ஏரியுடன் ஏரிக்கரை சொர்க்கம்.", Region = Region.International, State = "", Country = "Nepal", Latitude = 28.2096, Longitude = 83.9856, BestMonths = "October to December, March to May", Category = "Mountain", IsOffbeat = false },

            // Canada
            new Destination { Id = 36, Name = "Toronto", NameTamil = "டொரொண்டோ", Description = "Canada's largest city — CN Tower, Niagara Falls day trips, diverse food scene, and vibrant Tamil community.", DescriptionTamil = "கனடாவின் மிகப்பெரிய நகரம் — CN கோபுரம், நயாகரா நீர்வீழ்ச்சி, பல்வேறு உணவு காட்சி மற்றும் உயிரோட்டமான தமிழ் சமூகம்.", Region = Region.International, State = "Ontario", Country = "Canada", Latitude = 43.6532, Longitude = -79.3832, BestMonths = "May to October", Category = "Urban", IsOffbeat = false },
            new Destination { Id = 37, Name = "Vancouver", NameTamil = "வான்கூவர்", Description = "Mountains meet ocean — Stanley Park, ski-to-sea lifestyle, and one of the world's most livable cities.", DescriptionTamil = "மலைகள் கடலை சந்திக்கும் — ஸ்டான்லி பூங்கா, ஸ்கீ-டு-கடல் வாழ்க்கை முறை மற்றும் உலகின் மிக வாழ்வதற்கு ஏற்ற நகரங்களில் ஒன்று.", Region = Region.International, State = "British Columbia", Country = "Canada", Latitude = 49.2827, Longitude = -123.1207, BestMonths = "June to September", Category = "Urban", IsOffbeat = false },

            // Netherlands
            new Destination { Id = 38, Name = "Amsterdam", NameTamil = "ஆம்ஸ்டர்டாம்", Description = "Canal-lined city with world-class museums, cycling culture, tulip gardens, and vibrant nightlife.", DescriptionTamil = "உலகத் தரம் வாய்ந்த அருங்காட்சியகங்கள், சைக்கிள் கலாச்சாரம், துலிப் தோட்டங்கள் மற்றும் உயிரோட்டமான இரவு வாழ்க்கையுடன் கால்வாய் வரிசையான நகரம்.", Region = Region.International, State = "", Country = "Netherlands", Latitude = 52.3676, Longitude = 4.9041, BestMonths = "April to September", Category = "Urban", IsOffbeat = false },

            // Hill station offbeat
            new Destination { Id = 39, Name = "Vagamon", NameTamil = "வாகமன்", Description = "Hidden gem hill station in Kerala with rolling meadows, pine forests, and paragliding spots.", DescriptionTamil = "உருளும் புல்வெளிகள், பைன் காடுகள் மற்றும் பாராகிளைடிங் இடங்களுடன் கேரளாவில் மறைந்திருக்கும் மலை நிலையம்.", Region = Region.SouthIndia, State = "Kerala", Country = "India", Latitude = 9.6862, Longitude = 76.9046, BestMonths = "September to May", Category = "Mountain", IsOffbeat = true }
        );
    }

    private static void SeedAccommodationOptions(ModelBuilder modelBuilder)
    {
        var id = 1;
        modelBuilder.Entity<AccommodationOption>().HasData(
            // === Chennai (for Marina Beach, temples, etc.) ===
            new AccommodationOption { Id = id++, DestinationId = 1, Type = AccommodationType.Zostel, Name = "Zostel Chennai", PricePerNightMin = 500, PricePerNightMax = 900, BookingPlatform = "Zostel.com", Amenities = "AC dorm, Wi-Fi, locker, common kitchen", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 1, Type = AccommodationType.BudgetHotel, Name = "OYO/FabHotel near T.Nagar", PricePerNightMin = 800, PricePerNightMax = 1500, BookingPlatform = "OYO, Goibibo", Amenities = "AC, Wi-Fi, TV", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 1, Type = AccommodationType.MidRangeHotel, Name = "GRT Grand / Ibis Chennai", PricePerNightMin = 3000, PricePerNightMax = 5000, BookingPlatform = "MakeMyTrip, Booking.com", Amenities = "AC, breakfast, pool, Wi-Fi, gym", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 1, Type = AccommodationType.LuxuryHotel, Name = "ITC Grand Chola / Taj Connemara", PricePerNightMin = 8000, PricePerNightMax = 25000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "5-star, spa, multiple restaurants, pool, heritage", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Mahabalipuram ===
            new AccommodationOption { Id = id++, DestinationId = 5, Type = AccommodationType.BudgetHotel, Name = "Guesthouses on Othavadai Street", PricePerNightMin = 600, PricePerNightMax = 1200, BookingPlatform = "Walk-in, Goibibo", Amenities = "Fan/AC, near beach", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 5, Type = AccommodationType.MidRangeHotel, Name = "Chariot Beach Resort", PricePerNightMin = 3000, PricePerNightMax = 6000, BookingPlatform = "MakeMyTrip, Booking.com", Amenities = "Beach-facing, pool, restaurant, AC", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 5, Type = AccommodationType.LuxuryHotel, Name = "Radisson Blu / InterContinental", PricePerNightMin = 7000, PricePerNightMax = 15000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "5-star, beachfront, spa, pool, multiple dining", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 5, Type = AccommodationType.Homestay, Name = "Local fisherman homestays", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Airbnb, local contacts", Amenities = "Home-cooked seafood, authentic experience", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Pondicherry ===
            new AccommodationOption { Id = id++, DestinationId = 6, Type = AccommodationType.Zostel, Name = "Zostel Pondicherry", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Zostel.com, Hostelworld", Amenities = "Dorm/private, rooftop, common area, cycle rental", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 6, Type = AccommodationType.BudgetHotel, Name = "OYO White Town area", PricePerNightMin = 1000, PricePerNightMax = 2000, BookingPlatform = "OYO, Goibibo", Amenities = "AC, walking distance to promenade", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 6, Type = AccommodationType.MidRangeHotel, Name = "La Villa / Hotel de L'Orient", PricePerNightMin = 3000, PricePerNightMax = 6000, BookingPlatform = "Booking.com", Amenities = "Heritage French villa, courtyard, breakfast, Wi-Fi", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 6, Type = AccommodationType.LuxuryHotel, Name = "Palais de Mahe / Le Pondy", PricePerNightMin = 7000, PricePerNightMax = 15000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "Pool, spa, heritage property, fine dining", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 6, Type = AccommodationType.Homestay, Name = "Auroville guesthouses", PricePerNightMin = 800, PricePerNightMax = 2500, BookingPlatform = "auroville.org, Airbnb", Amenities = "Eco-stay, organic food, community feel", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Munnar ===
            new AccommodationOption { Id = id++, DestinationId = 9, Type = AccommodationType.Zostel, Name = "Zostel Munnar", PricePerNightMin = 600, PricePerNightMax = 1200, BookingPlatform = "Zostel.com", Amenities = "Mountain views, dorm/private, bonfire, common area", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 9, Type = AccommodationType.BudgetHotel, Name = "OYO/Budget hotels in town", PricePerNightMin = 1000, PricePerNightMax = 2000, BookingPlatform = "OYO, Goibibo", Amenities = "Basic AC/non-AC, hot water", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 9, Type = AccommodationType.Homestay, Name = "Tea estate homestays", PricePerNightMin = 1200, PricePerNightMax = 3000, BookingPlatform = "Airbnb, local tourism", Amenities = "Tea garden views, home-cooked Kerala food, nature walks", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 9, Type = AccommodationType.Resort, Name = "Tea County / Spice Tree", PricePerNightMin = 5000, PricePerNightMax = 15000, BookingPlatform = "MakeMyTrip, Direct", Amenities = "Valley view, spa, plantation tour, bonfire", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Hampi ===
            new AccommodationOption { Id = id++, DestinationId = 10, Type = AccommodationType.Zostel, Name = "Zostel Hampi", PricePerNightMin = 400, PricePerNightMax = 800, BookingPlatform = "Zostel.com", Amenities = "Riverside, hammocks, common area, bicycle rental", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 10, Type = AccommodationType.BudgetHotel, Name = "Guesthouses in Hampi Bazaar", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Walk-in, Goibibo", Amenities = "Basic rooms near ruins", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 10, Type = AccommodationType.Homestay, Name = "Virupapur Gaddi homestays", PricePerNightMin = 400, PricePerNightMax = 1200, BookingPlatform = "Airbnb, walk-in", Amenities = "River crossing experience, paddy field views, peaceful", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 10, Type = AccommodationType.Resort, Name = "Evolve Back Hampi", PricePerNightMin = 15000, PricePerNightMax = 35000, BookingPlatform = "Direct", Amenities = "Luxury heritage resort, pool, spa, guided tours", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Gokarna ===
            new AccommodationOption { Id = id++, DestinationId = 12, Type = AccommodationType.Zostel, Name = "Zostel Gokarna", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Zostel.com", Amenities = "Beach-side dorms, hammocks, cafe, sunset views", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 12, Type = AccommodationType.BudgetHotel, Name = "Beach shacks on Kudle/Om Beach", PricePerNightMin = 400, PricePerNightMax = 1000, BookingPlatform = "Walk-in", Amenities = "Basic huts/tents right on the beach", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 12, Type = AccommodationType.MidRangeHotel, Name = "SwaSwara / Kahani Paradise", PricePerNightMin = 3000, PricePerNightMax = 8000, BookingPlatform = "Booking.com", Amenities = "Yoga retreat, organic food, sea view", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Ooty ===
            new AccommodationOption { Id = id++, DestinationId = 13, Type = AccommodationType.BudgetHotel, Name = "OYO near Botanical Garden", PricePerNightMin = 1000, PricePerNightMax = 2000, BookingPlatform = "OYO, Goibibo", Amenities = "Hot water, TV, near attractions", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 13, Type = AccommodationType.Homestay, Name = "Tea estate bungalows", PricePerNightMin = 1500, PricePerNightMax = 4000, BookingPlatform = "Airbnb, TTDC", Amenities = "Colonial bungalow, fireplace, garden, home-cooked food", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 13, Type = AccommodationType.Resort, Name = "Sterling Ooty / Club Mahindra", PricePerNightMin = 5000, PricePerNightMax = 12000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "Valley view, spa, kids play area, multi-cuisine restaurant", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Kodaikanal ===
            new AccommodationOption { Id = id++, DestinationId = 14, Type = AccommodationType.Zostel, Name = "Zostel Kodaikanal", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Zostel.com", Amenities = "Mountain views, bonfire, dorm/private rooms", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 14, Type = AccommodationType.BudgetHotel, Name = "Hotels near lake", PricePerNightMin = 1000, PricePerNightMax = 2000, BookingPlatform = "OYO, Goibibo", Amenities = "Walking distance to lake, hot water", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 14, Type = AccommodationType.Resort, Name = "The Carlton / GRT Nature Trails", PricePerNightMin = 5000, PricePerNightMax = 15000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "Lake view, fireplace, spa, guided treks", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Manali ===
            new AccommodationOption { Id = id++, DestinationId = 15, Type = AccommodationType.Zostel, Name = "Zostel Manali / Zostel Plus", PricePerNightMin = 500, PricePerNightMax = 1500, BookingPlatform = "Zostel.com", Amenities = "River-facing, bonfire, cafe, mountain views", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 15, Type = AccommodationType.BudgetHotel, Name = "Old Manali guesthouses", PricePerNightMin = 800, PricePerNightMax = 1800, BookingPlatform = "Walk-in, Goibibo", Amenities = "River view, cafe culture, backpacker vibe", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 15, Type = AccommodationType.MidRangeHotel, Name = "Johnson Lodge / Apple Country", PricePerNightMin = 3000, PricePerNightMax = 6000, BookingPlatform = "MakeMyTrip, Booking.com", Amenities = "Valley view, heater, restaurant, apple orchard", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 15, Type = AccommodationType.LuxuryHotel, Name = "Span Resort / Manu Allaya", PricePerNightMin = 8000, PricePerNightMax = 20000, BookingPlatform = "Direct", Amenities = "Spa, riverside, premium dining, mountain facing", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Jaipur ===
            new AccommodationOption { Id = id++, DestinationId = 16, Type = AccommodationType.Zostel, Name = "Zostel Jaipur / Moustache", PricePerNightMin = 400, PricePerNightMax = 900, BookingPlatform = "Zostel.com, Hostelworld", Amenities = "Rooftop, Hawa Mahal view, common area, cultural events", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 16, Type = AccommodationType.BudgetHotel, Name = "OYO near MI Road", PricePerNightMin = 800, PricePerNightMax = 1500, BookingPlatform = "OYO, Goibibo", Amenities = "AC, near markets, Wi-Fi", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 16, Type = AccommodationType.Homestay, Name = "Haveli homestays in Old City", PricePerNightMin = 1500, PricePerNightMax = 4000, BookingPlatform = "Airbnb", Amenities = "Traditional Rajasthani haveli, home-cooked dal-baati", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 16, Type = AccommodationType.LuxuryHotel, Name = "Rambagh Palace / Jai Mahal", PricePerNightMin = 15000, PricePerNightMax = 50000, BookingPlatform = "Direct, Taj", Amenities = "Palace hotel, royal heritage, spa, gardens, fine dining", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Rishikesh ===
            new AccommodationOption { Id = id++, DestinationId = 19, Type = AccommodationType.Zostel, Name = "Zostel Rishikesh", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Zostel.com", Amenities = "Ganga views, yoga, meditation room, cafe", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 19, Type = AccommodationType.BudgetHotel, Name = "Ashram stays near Laxman Jhula", PricePerNightMin = 300, PricePerNightMax = 800, BookingPlatform = "Walk-in", Amenities = "Simple rooms, yoga classes included, vegetarian meals", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 19, Type = AccommodationType.MidRangeHotel, Name = "Hotel Ganga Kinare", PricePerNightMin = 3000, PricePerNightMax = 6000, BookingPlatform = "MakeMyTrip", Amenities = "Ganga-facing rooms, yoga terrace, Ayurvedic spa", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Singapore ===
            new AccommodationOption { Id = id++, DestinationId = 20, Type = AccommodationType.Zostel, Name = "Hostels in Little India / Chinatown", PricePerNightMin = 2500, PricePerNightMax = 4000, BookingPlatform = "Hostelworld, Booking.com", Amenities = "Dorm, near MRT, Tamil food nearby!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 20, Type = AccommodationType.MidRangeHotel, Name = "Hotel 81 / Fragrance Hotel", PricePerNightMin = 5000, PricePerNightMax = 8000, BookingPlatform = "Booking.com, Agoda", Amenities = "AC, clean, near MRT, compact rooms", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 20, Type = AccommodationType.LuxuryHotel, Name = "Marina Bay Sands", PricePerNightMin = 25000, PricePerNightMax = 60000, BookingPlatform = "Direct", Amenities = "Infinity pool, sky park, casino, iconic views", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Bali ===
            new AccommodationOption { Id = id++, DestinationId = 22, Type = AccommodationType.Zostel, Name = "Hostels in Kuta / Ubud", PricePerNightMin = 500, PricePerNightMax = 1500, BookingPlatform = "Hostelworld, Booking.com", Amenities = "Pool, social atmosphere, breakfast included", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 22, Type = AccommodationType.Homestay, Name = "Ubud rice terrace homestays", PricePerNightMin = 1000, PricePerNightMax = 3000, BookingPlatform = "Airbnb", Amenities = "Authentic Balinese home, breakfast, rice paddy views", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 22, Type = AccommodationType.Resort, Name = "Viceroy Bali / Four Seasons", PricePerNightMin = 15000, PricePerNightMax = 50000, BookingPlatform = "Direct", Amenities = "Private pool villa, valley views, world-class spa", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Thailand ===
            new AccommodationOption { Id = id++, DestinationId = 24, Type = AccommodationType.Zostel, Name = "Hostels in Khao San Road / Chiang Mai", PricePerNightMin = 400, PricePerNightMax = 1000, BookingPlatform = "Hostelworld, Agoda", Amenities = "Dorm, social area, walking street nearby", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 24, Type = AccommodationType.BudgetHotel, Name = "Budget hotels via Agoda", PricePerNightMin = 800, PricePerNightMax = 2000, BookingPlatform = "Agoda, Booking.com", Amenities = "AC, pool in some, near BTS/markets", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 24, Type = AccommodationType.Resort, Name = "Beach resorts in Phuket/Krabi", PricePerNightMin = 4000, PricePerNightMax = 15000, BookingPlatform = "Agoda, Direct", Amenities = "Beachfront, pool, spa, island hopping packages", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Wayanad ===
            new AccommodationOption { Id = id++, DestinationId = 25, Type = AccommodationType.Zostel, Name = "Zostel Wayanad", PricePerNightMin = 600, PricePerNightMax = 1200, BookingPlatform = "Zostel.com", BookingUrl = "https://www.zostel.com/zostel/wayanad/", Amenities = "Dorm, common area, nature trails nearby", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 25, Type = AccommodationType.Homestay, Name = "Wayanad spice plantation homestays", PricePerNightMin = 1200, PricePerNightMax = 3000, BookingPlatform = "Airbnb, Booking.com", Amenities = "Home-cooked Kerala food, spice garden tours", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 25, Type = AccommodationType.Resort, Name = "Vythiri Resort / Edakkal Hermitage", PricePerNightMin = 6000, PricePerNightMax = 15000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "Treehouse, pool, Ayurvedic spa, rainforest views", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Thekkady ===
            new AccommodationOption { Id = id++, DestinationId = 26, Type = AccommodationType.Homestay, Name = "Thekkady spice garden homestays", PricePerNightMin = 800, PricePerNightMax = 2000, BookingPlatform = "Airbnb, Booking.com", Amenities = "Spice garden, home-cooked meals, quiet setting", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 26, Type = AccommodationType.MidRangeHotel, Name = "Greenwoods / Cardamom County", PricePerNightMin = 3500, PricePerNightMax = 7000, BookingPlatform = "MakeMyTrip, Goibibo", Amenities = "Pool, nature walks, spice tours, Periyar views", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Kochi ===
            new AccommodationOption { Id = id++, DestinationId = 27, Type = AccommodationType.Zostel, Name = "Zostel Kochi", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Zostel.com", BookingUrl = "https://www.zostel.com/zostel/kochi/", Amenities = "Dorm, Fort Kochi location, cycling distance to nets", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 27, Type = AccommodationType.Homestay, Name = "Fort Kochi heritage homestays", PricePerNightMin = 1500, PricePerNightMax = 3500, BookingPlatform = "Airbnb", Amenities = "Colonial heritage homes, breakfast, art galleries nearby", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 27, Type = AccommodationType.LuxuryHotel, Name = "Brunton Boatyard / Taj Malabar", PricePerNightMin = 8000, PricePerNightMax = 20000, BookingPlatform = "Direct, MakeMyTrip", Amenities = "Harbour views, heritage property, pool, restaurant", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Varkala ===
            new AccommodationOption { Id = id++, DestinationId = 28, Type = AccommodationType.Zostel, Name = "Zostel Varkala", PricePerNightMin = 500, PricePerNightMax = 1000, BookingPlatform = "Zostel.com", BookingUrl = "https://www.zostel.com/zostel/varkala/", Amenities = "Cliff-top location, sea views, social area", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 28, Type = AccommodationType.Homestay, Name = "Cliff-side homestays", PricePerNightMin = 800, PricePerNightMax = 2000, BookingPlatform = "Airbnb, Booking.com", Amenities = "Ocean views, home-cooked Kerala meals", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 28, Type = AccommodationType.Resort, Name = "Taj Green Cove / Hindustan Beach", PricePerNightMin = 6000, PricePerNightMax = 15000, BookingPlatform = "Direct", Amenities = "Cliffside, pool, Ayurvedic spa, yoga sessions", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Kanyakumari ===
            new AccommodationOption { Id = id++, DestinationId = 29, Type = AccommodationType.BudgetHotel, Name = "Hotel Maadhini / Tamil Nadu Tourism", PricePerNightMin = 600, PricePerNightMax = 1500, BookingPlatform = "Goibibo, Direct", Amenities = "Sea view rooms, close to temple, clean", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 29, Type = AccommodationType.MidRangeHotel, Name = "Sparsa Resort / Hotel Sea View", PricePerNightMin = 2500, PricePerNightMax = 5000, BookingPlatform = "MakeMyTrip", Amenities = "Sea-facing, restaurant, sunrise/sunset views", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Coonoor ===
            new AccommodationOption { Id = id++, DestinationId = 30, Type = AccommodationType.Homestay, Name = "Tea estate homestays", PricePerNightMin = 1000, PricePerNightMax = 2500, BookingPlatform = "Airbnb", Amenities = "Tea garden views, home-cooked meals, quiet", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 30, Type = AccommodationType.MidRangeHotel, Name = "Gateway Coonoor / Wallwood Garden", PricePerNightMin = 4000, PricePerNightMax = 10000, BookingPlatform = "MakeMyTrip, Direct", Amenities = "Colonial-era heritage, valley views, fireplace", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Coorg ===
            new AccommodationOption { Id = id++, DestinationId = 31, Type = AccommodationType.Zostel, Name = "Zostel Coorg", PricePerNightMin = 600, PricePerNightMax = 1200, BookingPlatform = "Zostel.com", BookingUrl = "https://www.zostel.com/zostel/coorg/", Amenities = "Coffee estate setting, dorm, bonfire, treks", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 31, Type = AccommodationType.Homestay, Name = "Coffee plantation homestays", PricePerNightMin = 1500, PricePerNightMax = 3500, BookingPlatform = "Airbnb, Booking.com", Amenities = "Fresh coffee, Kodava food, plantation walks", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 31, Type = AccommodationType.Resort, Name = "Tamara Coorg / Orange County", PricePerNightMin = 10000, PricePerNightMax = 25000, BookingPlatform = "Direct", Amenities = "Luxury plantation resort, spa, infinity pool", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Ella Sri Lanka ===
            new AccommodationOption { Id = id++, DestinationId = 32, Type = AccommodationType.Zostel, Name = "Hostels in Ella", PricePerNightMin = 600, PricePerNightMax = 1200, BookingPlatform = "Hostelworld, Booking.com", Amenities = "Social vibes, mountain views, breakfast", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 32, Type = AccommodationType.Homestay, Name = "Ella village homestays", PricePerNightMin = 1000, PricePerNightMax = 2500, BookingPlatform = "Airbnb", Amenities = "Sri Lankan breakfast, tea views, quiet", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Sigiriya Sri Lanka ===
            new AccommodationOption { Id = id++, DestinationId = 33, Type = AccommodationType.BudgetHotel, Name = "Guesthouses near Sigiriya", PricePerNightMin = 1000, PricePerNightMax = 2500, BookingPlatform = "Booking.com", Amenities = "Near rock fortress, local food, garden", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 33, Type = AccommodationType.Resort, Name = "Jetwing Vil Uyana / Water Garden", PricePerNightMin = 8000, PricePerNightMax = 20000, BookingPlatform = "Direct", Amenities = "Wetland resort, lake cabins, Sigiriya rock views", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Kathmandu ===
            new AccommodationOption { Id = id++, DestinationId = 34, Type = AccommodationType.Zostel, Name = "Hostels in Thamel", PricePerNightMin = 400, PricePerNightMax = 1000, BookingPlatform = "Hostelworld", Amenities = "Thamel location, rooftop, trekking info desk", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 34, Type = AccommodationType.BudgetHotel, Name = "Hotel Manang / Kathmandu Guest House", PricePerNightMin = 1200, PricePerNightMax = 3000, BookingPlatform = "Booking.com, Agoda", Amenities = "Central Thamel, restaurant, travel desk", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Pokhara ===
            new AccommodationOption { Id = id++, DestinationId = 35, Type = AccommodationType.Zostel, Name = "Hostels on Lakeside", PricePerNightMin = 400, PricePerNightMax = 800, BookingPlatform = "Hostelworld", Amenities = "Lake views, rooftop, social scene", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 35, Type = AccommodationType.Homestay, Name = "Lakeside homestays", PricePerNightMin = 800, PricePerNightMax = 2000, BookingPlatform = "Airbnb", Amenities = "Phewa Lake views, Nepali meals, quiet", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 35, Type = AccommodationType.Resort, Name = "Tiger Mountain Pokhara Lodge", PricePerNightMin = 12000, PricePerNightMax = 25000, BookingPlatform = "Direct", Amenities = "Annapurna views, luxury lodge, guided treks", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Toronto ===
            new AccommodationOption { Id = id++, DestinationId = 36, Type = AccommodationType.Zostel, Name = "HI Toronto / Planet Traveler", PricePerNightMin = 3000, PricePerNightMax = 5000, BookingPlatform = "Hostelworld", Amenities = "Downtown, Kensington Market nearby, kitchen", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 36, Type = AccommodationType.MidRangeHotel, Name = "Hotels near Dundas Square", PricePerNightMin = 8000, PricePerNightMax = 15000, BookingPlatform = "Booking.com", Amenities = "Downtown, near CN Tower, transit accessible", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Vancouver ===
            new AccommodationOption { Id = id++, DestinationId = 37, Type = AccommodationType.Zostel, Name = "HI Vancouver / Samesun", PricePerNightMin = 3000, PricePerNightMax = 5000, BookingPlatform = "Hostelworld", Amenities = "Gastown/Downtown, near SkyTrain, kitchen", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 37, Type = AccommodationType.MidRangeHotel, Name = "Hotels near Stanley Park", PricePerNightMin = 8000, PricePerNightMax = 16000, BookingPlatform = "Booking.com", Amenities = "Mountain + ocean views, near Stanley Park", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Amsterdam ===
            new AccommodationOption { Id = id++, DestinationId = 38, Type = AccommodationType.Zostel, Name = "Flying Pig / ClinkNOORD", PricePerNightMin = 3000, PricePerNightMax = 5000, BookingPlatform = "Hostelworld", Amenities = "Canal area, social, bar, bike rental", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 38, Type = AccommodationType.MidRangeHotel, Name = "Hotels near Dam Square", PricePerNightMin = 8000, PricePerNightMax = 18000, BookingPlatform = "Booking.com", Amenities = "Central, canal views, near museums", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Vagamon ===
            new AccommodationOption { Id = id++, DestinationId = 39, Type = AccommodationType.Homestay, Name = "Vagamon meadow homestays", PricePerNightMin = 800, PricePerNightMax = 2000, BookingPlatform = "Airbnb", Amenities = "Meadow views, home-cooked Kerala food, quiet", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new AccommodationOption { Id = id++, DestinationId = 39, Type = AccommodationType.Resort, Name = "Vagamon Heights / Fog Resort", PricePerNightMin = 4000, PricePerNightMax = 10000, BookingPlatform = "MakeMyTrip, Direct", Amenities = "Valley views, campfire, adventure activities", IsBudgetFriendly = false, LastRevisedDate = Baseline }
        );
    }

    private static void SeedCostEstimates(ModelBuilder modelBuilder)
    {
        var id = 1;
        modelBuilder.Entity<CostEstimate>().HasData(
            // Marina Beach - Chennai
            new CostEstimate { Id = id++, DestinationId = 1, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 300, LocalTransportPerDay = 200, EntryFeesTotal = 0, SuggestedDays = 1, Currency = "INR", LastRevisedDate = Baseline },

            // Kapaleeshwarar Temple
            new CostEstimate { Id = id++, DestinationId = 2, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 250, LocalTransportPerDay = 150, EntryFeesTotal = 0, SuggestedDays = 1, Currency = "INR", LastRevisedDate = Baseline },

            // DakshinaChitra
            new CostEstimate { Id = id++, DestinationId = 3, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 0, FoodPerDay = 300, LocalTransportPerDay = 200, EntryFeesTotal = 120, SuggestedDays = 1, Currency = "INR", LastRevisedDate = Baseline },

            // Guindy National Park
            new CostEstimate { Id = id++, DestinationId = 4, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 0, FoodPerDay = 200, LocalTransportPerDay = 100, EntryFeesTotal = 35, SuggestedDays = 1, Currency = "INR", LastRevisedDate = Baseline },

            // Mahabalipuram
            new CostEstimate { Id = id++, DestinationId = 5, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1000, FoodPerDay = 500, LocalTransportPerDay = 300, EntryFeesTotal = 40, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 5, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 40, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 5, BudgetLevel = BudgetLevel.Luxury, AccommodationPerNight = 8000, FoodPerDay = 2000, LocalTransportPerDay = 1500, EntryFeesTotal = 40, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },

            // Pondicherry
            new CostEstimate { Id = id++, DestinationId = 6, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1200, FoodPerDay = 600, LocalTransportPerDay = 400, EntryFeesTotal = 100, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 6, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3500, FoodPerDay = 1500, LocalTransportPerDay = 800, EntryFeesTotal = 100, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 6, BudgetLevel = BudgetLevel.Luxury, AccommodationPerNight = 8000, FoodPerDay = 3000, LocalTransportPerDay = 1500, EntryFeesTotal = 100, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Yelagiri
            new CostEstimate { Id = id++, DestinationId = 7, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1000, FoodPerDay = 400, LocalTransportPerDay = 300, EntryFeesTotal = 50, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 7, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 800, LocalTransportPerDay = 600, EntryFeesTotal = 50, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },

            // Pulicat Lake
            new CostEstimate { Id = id++, DestinationId = 8, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 0, FoodPerDay = 300, LocalTransportPerDay = 400, EntryFeesTotal = 0, SuggestedDays = 1, Currency = "INR", LastRevisedDate = Baseline },

            // Munnar
            new CostEstimate { Id = id++, DestinationId = 9, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1500, FoodPerDay = 600, LocalTransportPerDay = 500, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 9, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 4000, FoodPerDay = 1200, LocalTransportPerDay = 1000, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 9, BudgetLevel = BudgetLevel.Luxury, AccommodationPerNight = 10000, FoodPerDay = 2500, LocalTransportPerDay = 2000, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Hampi
            new CostEstimate { Id = id++, DestinationId = 10, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 400, LocalTransportPerDay = 300, EntryFeesTotal = 50, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 10, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 800, LocalTransportPerDay = 600, EntryFeesTotal = 50, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Alleppey
            new CostEstimate { Id = id++, DestinationId = 11, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1500, FoodPerDay = 600, LocalTransportPerDay = 400, EntryFeesTotal = 0, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 11, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 6000, FoodPerDay = 1200, LocalTransportPerDay = 800, EntryFeesTotal = 0, SuggestedDays = 2, Currency = "INR", Notes = "Houseboat stay: ₹6,000-8,000 for full day with meals", LastRevisedDate = Baseline },

            // Gokarna
            new CostEstimate { Id = id++, DestinationId = 12, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 600, FoodPerDay = 400, LocalTransportPerDay = 200, EntryFeesTotal = 0, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 12, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 1000, LocalTransportPerDay = 500, EntryFeesTotal = 0, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Ooty
            new CostEstimate { Id = id++, DestinationId = 13, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1200, FoodPerDay = 500, LocalTransportPerDay = 400, EntryFeesTotal = 300, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 13, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3500, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 300, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Kodaikanal
            new CostEstimate { Id = id++, DestinationId = 14, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1200, FoodPerDay = 500, LocalTransportPerDay = 400, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 14, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3500, FoodPerDay = 1200, LocalTransportPerDay = 800, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Manali
            new CostEstimate { Id = id++, DestinationId = 15, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1500, FoodPerDay = 700, LocalTransportPerDay = 500, EntryFeesTotal = 500, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 15, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 4000, FoodPerDay = 1500, LocalTransportPerDay = 1200, EntryFeesTotal = 500, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 15, BudgetLevel = BudgetLevel.Luxury, AccommodationPerNight = 12000, FoodPerDay = 3000, LocalTransportPerDay = 2500, EntryFeesTotal = 500, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },

            // Jaipur
            new CostEstimate { Id = id++, DestinationId = 16, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1000, FoodPerDay = 500, LocalTransportPerDay = 400, EntryFeesTotal = 1000, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 16, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3500, FoodPerDay = 1200, LocalTransportPerDay = 1000, EntryFeesTotal = 1000, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 16, BudgetLevel = BudgetLevel.Luxury, AccommodationPerNight = 10000, FoodPerDay = 2500, LocalTransportPerDay = 2000, EntryFeesTotal = 1000, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Varanasi
            new CostEstimate { Id = id++, DestinationId = 17, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 400, LocalTransportPerDay = 300, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 17, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 200, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Spiti Valley
            new CostEstimate { Id = id++, DestinationId = 18, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1000, FoodPerDay = 600, LocalTransportPerDay = 500, EntryFeesTotal = 100, SuggestedDays = 7, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 18, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1200, LocalTransportPerDay = 1500, EntryFeesTotal = 100, SuggestedDays = 7, Currency = "INR", LastRevisedDate = Baseline },

            // Rishikesh
            new CostEstimate { Id = id++, DestinationId = 19, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 400, LocalTransportPerDay = 200, EntryFeesTotal = 3500, SuggestedDays = 3, Currency = "INR", Notes = "Entry fees include rafting ₹1500 + bungee ₹2000", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 19, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1000, LocalTransportPerDay = 600, EntryFeesTotal = 3500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Singapore
            new CostEstimate { Id = id++, DestinationId = 20, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 4000, FoodPerDay = 2000, LocalTransportPerDay = 800, EntryFeesTotal = 5000, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 20, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 10000, FoodPerDay = 4000, LocalTransportPerDay = 1500, EntryFeesTotal = 8000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Sri Lanka
            new CostEstimate { Id = id++, DestinationId = 21, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1500, FoodPerDay = 800, LocalTransportPerDay = 600, EntryFeesTotal = 3000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 21, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 4000, FoodPerDay = 1500, LocalTransportPerDay = 1200, EntryFeesTotal = 3000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Bali
            new CostEstimate { Id = id++, DestinationId = 22, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 2000, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 2000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 22, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 5000, FoodPerDay = 2500, LocalTransportPerDay = 1500, EntryFeesTotal = 3000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Dubai
            new CostEstimate { Id = id++, DestinationId = 23, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 5000, FoodPerDay = 2500, LocalTransportPerDay = 1000, EntryFeesTotal = 8000, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 23, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 12000, FoodPerDay = 5000, LocalTransportPerDay = 2000, EntryFeesTotal = 12000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Thailand
            new CostEstimate { Id = id++, DestinationId = 24, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1500, FoodPerDay = 800, LocalTransportPerDay = 500, EntryFeesTotal = 2000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 24, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 4000, FoodPerDay = 2000, LocalTransportPerDay = 1200, EntryFeesTotal = 3000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Wayanad
            new CostEstimate { Id = id++, DestinationId = 25, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 500, LocalTransportPerDay = 400, EntryFeesTotal = 500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 25, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1000, LocalTransportPerDay = 1000, EntryFeesTotal = 500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Thekkady
            new CostEstimate { Id = id++, DestinationId = 26, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 900, FoodPerDay = 500, LocalTransportPerDay = 300, EntryFeesTotal = 600, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 26, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3500, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 1200, SuggestedDays = 2, Currency = "INR", Notes = "Periyar boat ride ₹300-600", LastRevisedDate = Baseline },

            // Kochi
            new CostEstimate { Id = id++, DestinationId = 27, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 500, LocalTransportPerDay = 300, EntryFeesTotal = 300, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 27, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1200, LocalTransportPerDay = 800, EntryFeesTotal = 500, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },

            // Varkala
            new CostEstimate { Id = id++, DestinationId = 28, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 700, FoodPerDay = 500, LocalTransportPerDay = 200, EntryFeesTotal = 0, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 28, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 1000, LocalTransportPerDay = 500, EntryFeesTotal = 0, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Kanyakumari
            new CostEstimate { Id = id++, DestinationId = 29, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 600, FoodPerDay = 400, LocalTransportPerDay = 200, EntryFeesTotal = 200, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 29, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 800, LocalTransportPerDay = 600, EntryFeesTotal = 200, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },

            // Coonoor
            new CostEstimate { Id = id++, DestinationId = 30, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 400, LocalTransportPerDay = 300, EntryFeesTotal = 200, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 30, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 200, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },

            // Coorg
            new CostEstimate { Id = id++, DestinationId = 31, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1000, FoodPerDay = 500, LocalTransportPerDay = 500, EntryFeesTotal = 500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 31, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 4000, FoodPerDay = 1200, LocalTransportPerDay = 1000, EntryFeesTotal = 500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Ella Sri Lanka
            new CostEstimate { Id = id++, DestinationId = 32, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1000, FoodPerDay = 600, LocalTransportPerDay = 300, EntryFeesTotal = 500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 32, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1200, LocalTransportPerDay = 800, EntryFeesTotal = 500, SuggestedDays = 3, Currency = "INR", LastRevisedDate = Baseline },

            // Sigiriya Sri Lanka
            new CostEstimate { Id = id++, DestinationId = 33, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 1200, FoodPerDay = 600, LocalTransportPerDay = 500, EntryFeesTotal = 2500, SuggestedDays = 2, Currency = "INR", Notes = "Sigiriya Rock entry ~$30 USD", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 33, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 4000, FoodPerDay = 1500, LocalTransportPerDay = 1200, EntryFeesTotal = 2500, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },

            // Kathmandu
            new CostEstimate { Id = id++, DestinationId = 34, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 800, FoodPerDay = 500, LocalTransportPerDay = 300, EntryFeesTotal = 1500, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 34, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 3000, FoodPerDay = 1200, LocalTransportPerDay = 800, EntryFeesTotal = 2000, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },

            // Pokhara
            new CostEstimate { Id = id++, DestinationId = 35, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 700, FoodPerDay = 500, LocalTransportPerDay = 300, EntryFeesTotal = 5000, SuggestedDays = 4, Currency = "INR", Notes = "Paragliding ~₹4000-5000", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 35, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 1000, LocalTransportPerDay = 800, EntryFeesTotal = 6000, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },

            // Toronto
            new CostEstimate { Id = id++, DestinationId = 36, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 6000, FoodPerDay = 3000, LocalTransportPerDay = 1000, EntryFeesTotal = 5000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 36, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 15000, FoodPerDay = 5000, LocalTransportPerDay = 2000, EntryFeesTotal = 8000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Vancouver
            new CostEstimate { Id = id++, DestinationId = 37, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 6000, FoodPerDay = 3000, LocalTransportPerDay = 1000, EntryFeesTotal = 4000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 37, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 15000, FoodPerDay = 5000, LocalTransportPerDay = 2000, EntryFeesTotal = 6000, SuggestedDays = 5, Currency = "INR", LastRevisedDate = Baseline },

            // Amsterdam
            new CostEstimate { Id = id++, DestinationId = 38, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 5000, FoodPerDay = 2500, LocalTransportPerDay = 800, EntryFeesTotal = 4000, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 38, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 12000, FoodPerDay = 4000, LocalTransportPerDay = 1500, EntryFeesTotal = 6000, SuggestedDays = 4, Currency = "INR", LastRevisedDate = Baseline },

            // Vagamon
            new CostEstimate { Id = id++, DestinationId = 39, BudgetLevel = BudgetLevel.Budget, AccommodationPerNight = 700, FoodPerDay = 400, LocalTransportPerDay = 300, EntryFeesTotal = 200, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline },
            new CostEstimate { Id = id++, DestinationId = 39, BudgetLevel = BudgetLevel.Mid, AccommodationPerNight = 2500, FoodPerDay = 800, LocalTransportPerDay = 600, EntryFeesTotal = 200, SuggestedDays = 2, Currency = "INR", LastRevisedDate = Baseline }
        );
    }

    private static void SeedTravelOptions(ModelBuilder modelBuilder)
    {
        var id = 1;
        modelBuilder.Entity<TravelOption>().HasData(
            // === Mahabalipuram from Chennai (60 km) ===
            new TravelOption { Id = id++, DestinationId = 5, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 50, EstimatedCostMax = 150, EstimatedDuration = "2 hours", BookingTip = "Take ECR route buses from Thiruvanmiyur. Bus 119B from T.Nagar", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 5, Mode = TravelMode.Cab, FromCity = "Chennai", EstimatedCostMin = 1200, EstimatedCostMax = 1800, EstimatedDuration = "1.5 hours", BookingTip = "Book via Ola/Uber. Round trip cab ~₹2500-3500", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 5, Mode = TravelMode.SharedCab, FromCity = "Chennai", EstimatedCostMin = 300, EstimatedCostMax = 500, EstimatedDuration = "2 hours", BookingTip = "BlaBlaCar rides available on weekends. Share autos from Thiruvanmiyur", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 5, Mode = TravelMode.RentedScooty, FromCity = "Chennai", EstimatedCostMin = 400, EstimatedCostMax = 700, EstimatedDuration = "2 hours", BookingTip = "Rent from Bounce/Vogo in Chennai. ₹400-700/day. ECR ride is scenic!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 5, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 1500, EstimatedCostMax = 2500, EstimatedDuration = "1.5 hours", BookingTip = "Zoomcar from ₹1500/day + fuel (~₹400). ECR is a beautiful coastal drive", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Pondicherry from Chennai (150 km) ===
            new TravelOption { Id = id++, DestinationId = 6, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 200, EstimatedCostMax = 600, EstimatedDuration = "3.5 hours", BookingTip = "SETC/PRTC from CMBT. Volvo AC ₹500-600, ordinary ₹200", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 6, Mode = TravelMode.Cab, FromCity = "Chennai", EstimatedCostMin = 3000, EstimatedCostMax = 4500, EstimatedDuration = "3 hours", BookingTip = "Ola Outstation/Uber Intercity. ECR route is scenic but 30 min longer", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 6, Mode = TravelMode.SharedCab, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 800, EstimatedDuration = "3.5 hours", BookingTip = "BlaBlaCar ₹500-800/seat. IntrCity SmartBus also available", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 6, Mode = TravelMode.RentedScooty, FromCity = "Chennai", EstimatedCostMin = 400, EstimatedCostMax = 700, EstimatedDuration = "4 hours", BookingTip = "Rent in Chennai ₹400-700/day + fuel ₹300. Or rent in Pondy: Royal Brothers near bus stand", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 6, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 1500, EstimatedCostMax = 3000, EstimatedDuration = "3 hours", BookingTip = "Zoomcar ₹1500-3000/day + fuel ₹800. NH32 is fastest, ECR is scenic", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 6, Mode = TravelMode.RentedBike, FromCity = "Chennai", EstimatedCostMin = 800, EstimatedCostMax = 1500, EstimatedDuration = "3.5 hours", BookingTip = "Royal Brothers: Royal Enfield ₹800-1500/day. Great coastal ride via ECR!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Yelagiri from Chennai (230 km) ===
            new TravelOption { Id = id++, DestinationId = 7, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 200, EstimatedCostMax = 400, EstimatedDuration = "4.5 hours", BookingTip = "SETC bus to Jolarpettai, then local bus. Or direct private buses on weekends", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 7, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 100, EstimatedCostMax = 500, EstimatedDuration = "3.5 hours to Jolarpettai + 1 hour bus", BookingTip = "Train to Jolarpettai (SL ₹100, 3AC ₹500), then bus/auto up the hill", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 7, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 1500, EstimatedCostMax = 2500, EstimatedDuration = "4 hours", BookingTip = "Zoomcar ₹1500/day + fuel ₹1200. 14 hairpin bends - drive carefully!", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 7, Mode = TravelMode.RentedBike, FromCity = "Chennai", EstimatedCostMin = 800, EstimatedCostMax = 1500, EstimatedDuration = "4.5 hours", BookingTip = "Royal Brothers for bike rental. The ghat road is thrilling on a bike!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Pulicat Lake from Chennai (60 km) ===
            new TravelOption { Id = id++, DestinationId = 8, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 40, EstimatedCostMax = 80, EstimatedDuration = "2 hours", BookingTip = "Bus from Broadway to Pulicat. Frequency is low - check timings", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 8, Mode = TravelMode.Cab, FromCity = "Chennai", EstimatedCostMin = 1200, EstimatedCostMax = 1800, EstimatedDuration = "1.5 hours", BookingTip = "Book round trip cab as autos are scarce at Pulicat", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 8, Mode = TravelMode.RentedScooty, FromCity = "Chennai", EstimatedCostMin = 400, EstimatedCostMax = 700, EstimatedDuration = "1.5 hours", BookingTip = "Bounce/Vogo rental + fuel ₹200. Nice morning ride!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Munnar from Chennai (580 km) ===
            new TravelOption { Id = id++, DestinationId = 9, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 600, EstimatedCostMax = 1200, EstimatedDuration = "12 hours", BookingTip = "Overnight KSRTC bus via Madurai. Or bus to Aluva + local bus to Munnar", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 9, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 400, EstimatedCostMax = 1800, EstimatedDuration = "10 hours to Aluva + 4 hours bus", BookingTip = "Train to Ernakulam/Aluva (SL ₹400, 3AC ₹1000, 2AC ₹1800), then KSRTC bus to Munnar ₹200", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 9, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 2000, EstimatedCostMax = 3500, EstimatedDuration = "10 hours", BookingTip = "Zoomcar ₹2000-3500/day + fuel ₹3000. Beautiful ghat road from Theni side", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 9, Mode = TravelMode.Cab, FromCity = "Chennai", EstimatedCostMin = 8000, EstimatedCostMax = 12000, EstimatedDuration = "10 hours", BookingTip = "Ola Outstation one-way. Comfortable for families with kids", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 9, Mode = TravelMode.RentedScooty, FromCity = "Munnar (local)", EstimatedCostMin = 500, EstimatedCostMax = 800, EstimatedDuration = "Full day", BookingTip = "Rent locally in Munnar town. Best way to explore tea gardens and viewpoints!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Hampi from Chennai (370 km) ===
            new TravelOption { Id = id++, DestinationId = 10, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 2000, EstimatedDuration = "10 hours to Hospet", BookingTip = "Hampi Express overnight train (SL ₹500, 3AC ₹1200, 2AC ₹2000). Hospet to Hampi auto ₹150", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 10, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 700, EstimatedCostMax = 1500, EstimatedDuration = "9 hours", BookingTip = "Overnight KSRTC sleeper bus. RedBus has private operators too", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 10, Mode = TravelMode.RentedScooty, FromCity = "Hampi (local)", EstimatedCostMin = 300, EstimatedCostMax = 500, EstimatedDuration = "Full day", BookingTip = "Rent in Hampi Bazaar or Virupapur Gaddi side. Best way to see ruins!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 10, Mode = TravelMode.RentedBike, FromCity = "Hampi (local)", EstimatedCostMin = 500, EstimatedCostMax = 800, EstimatedDuration = "Full day", BookingTip = "Royal Enfield rentals on Virupapur side. Cover all ruins in a day!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Alleppey from Chennai (690 km) ===
            new TravelOption { Id = id++, DestinationId = 11, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 2000, EstimatedDuration = "12 hours", BookingTip = "Alleppey Express direct train. SL ₹500, 2AC ₹2000. Book 2 months ahead!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 11, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 3000, EstimatedCostMax = 8000, EstimatedDuration = "1.5 hours to Kochi + 2 hours taxi", BookingTip = "Fly to Kochi, then cab/bus to Alleppey. IndiGo cheapest", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 11, Mode = TravelMode.Auto, FromCity = "Alleppey (local)", EstimatedCostMin = 100, EstimatedCostMax = 300, EstimatedDuration = "Per trip", BookingTip = "Auto from station to boat jetty ₹100-150. Negotiate before boarding!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Gokarna from Chennai (700 km) ===
            new TravelOption { Id = id++, DestinationId = 12, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 1800, EstimatedDuration = "12 hours to Gokarna Road", BookingTip = "Train to Gokarna Road station, then auto ₹200 to town/beach", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 12, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 800, EstimatedCostMax = 1500, EstimatedDuration = "14 hours", BookingTip = "Overnight bus via Hubli. VRL/SRS operators on RedBus", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 12, Mode = TravelMode.RentedScooty, FromCity = "Gokarna (local)", EstimatedCostMin = 400, EstimatedCostMax = 600, EstimatedDuration = "Full day", BookingTip = "Rent at Gokarna beach road shops. Essential for beach hopping!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Ooty from Chennai (560 km) ===
            new TravelOption { Id = id++, DestinationId = 13, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 1200, EstimatedDuration = "10 hours", BookingTip = "TNSTC overnight bus from CMBT. Or bus to Coimbatore + toy train!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 13, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 350, EstimatedCostMax = 1500, EstimatedDuration = "8 hours to Mettupalayam + 5 hours toy train", BookingTip = "Nilgiri Express to Mettupalayam, then UNESCO Toy Train to Ooty. Book toy train months ahead!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 13, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 2000, EstimatedCostMax = 3000, EstimatedDuration = "9 hours", BookingTip = "Zoomcar + fuel ₹2500. 36 hairpin bends from Mettupalayam - scenic but tiring", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 13, Mode = TravelMode.RentedScooty, FromCity = "Ooty (local)", EstimatedCostMin = 500, EstimatedCostMax = 800, EstimatedDuration = "Full day", BookingTip = "Rent near bus stand. Great for Pykara, Avalanche, and Doddabetta trips", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Kodaikanal from Chennai (530 km) ===
            new TravelOption { Id = id++, DestinationId = 14, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 1000, EstimatedDuration = "10 hours", BookingTip = "SETC overnight bus from CMBT. Or bus to Dindigul + local bus up the hill", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 14, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 300, EstimatedCostMax = 1200, EstimatedDuration = "8 hours to Kodai Road + 3 hours bus", BookingTip = "Train to Kodai Road station (SL ₹300, 3AC ₹800). Then bus/shared taxi up the ghat", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 14, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 2000, EstimatedCostMax = 3000, EstimatedDuration = "9 hours", BookingTip = "Zoomcar + fuel ₹2200. Beautiful drive through Dindigul ghat section", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 14, Mode = TravelMode.RentedScooty, FromCity = "Kodaikanal (local)", EstimatedCostMin = 400, EstimatedCostMax = 700, EstimatedDuration = "Full day", BookingTip = "Rent near bus stand or lake. Perfect for visiting viewpoints and waterfalls", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Manali from Chennai (2700 km) ===
            new TravelOption { Id = id++, DestinationId = 15, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 5000, EstimatedCostMax = 12000, EstimatedDuration = "3 hours to Delhi + 12 hours bus", BookingTip = "Fly to Delhi/Chandigarh, then Volvo bus to Manali. HRTC or private operators", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 15, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 1500, EstimatedCostMax = 4000, EstimatedDuration = "33 hours to Delhi + 12 hours bus", BookingTip = "GT Express/Rajdhani to Delhi (SL ₹1500, 2AC ₹4000). Then Volvo to Manali ₹1000-1500", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 15, Mode = TravelMode.RentedScooty, FromCity = "Manali (local)", EstimatedCostMin = 600, EstimatedCostMax = 1000, EstimatedDuration = "Full day", BookingTip = "Rent Activa/Scooty in Mall Road area. ₹600-1000/day. Great for Solang, Old Manali", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 15, Mode = TravelMode.RentedBike, FromCity = "Manali (local)", EstimatedCostMin = 1200, EstimatedCostMax = 2500, EstimatedDuration = "Full day", BookingTip = "Royal Enfield ₹1200-2500/day. Essential for Rohtang/Spiti trips!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Jaipur from Chennai (1800 km) ===
            new TravelOption { Id = id++, DestinationId = 16, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 4000, EstimatedCostMax = 10000, EstimatedDuration = "2.5 hours", BookingTip = "Direct flights: IndiGo, SpiceJet. Book 2-3 months ahead for ₹4000-5000", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 16, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 1000, EstimatedCostMax = 3500, EstimatedDuration = "24 hours", BookingTip = "Jaipur Express (SL ₹1000, 3AC ₹2000, 2AC ₹3500). Carry food for the journey", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 16, Mode = TravelMode.Auto, FromCity = "Jaipur (local)", EstimatedCostMin = 50, EstimatedCostMax = 200, EstimatedDuration = "Per trip", BookingTip = "Auto-rickshaws available everywhere. Use meter or negotiate. Ola Auto also works", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 16, Mode = TravelMode.RentedScooty, FromCity = "Jaipur (local)", EstimatedCostMin = 400, EstimatedCostMax = 700, EstimatedDuration = "Full day", BookingTip = "Rent near MI Road. Great for exploring bazaars and forts at your own pace", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Varanasi from Chennai (1700 km) ===
            new TravelOption { Id = id++, DestinationId = 17, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 4000, EstimatedCostMax = 9000, EstimatedDuration = "2.5 hours", BookingTip = "Direct flights by IndiGo. Book early for budget fares", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 17, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 800, EstimatedCostMax = 3000, EstimatedDuration = "24-28 hours", BookingTip = "Chennai-Varanasi Express. SL ₹800, 3AC ₹1800. Long but scenic ride", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 17, Mode = TravelMode.Auto, FromCity = "Varanasi (local)", EstimatedCostMin = 30, EstimatedCostMax = 150, EstimatedDuration = "Per trip", BookingTip = "E-rickshaws ₹30-50/trip. Auto to ghats ₹100-150. Negotiate firmly!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Spiti Valley from Chennai (2800 km) ===
            new TravelOption { Id = id++, DestinationId = 18, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 5000, EstimatedCostMax = 12000, EstimatedDuration = "3 hours to Delhi + 24 hours bus", BookingTip = "Fly to Delhi/Chandigarh. Then HRTC bus to Manali, then shared cab to Spiti", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 18, Mode = TravelMode.SharedCab, FromCity = "Manali (to Spiti)", EstimatedCostMin = 2000, EstimatedCostMax = 4000, EstimatedDuration = "10-12 hours", BookingTip = "Shared taxis from Manali to Kaza ₹2000-4000/person. Leaves early morning", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 18, Mode = TravelMode.RentedBike, FromCity = "Manali (to Spiti)", EstimatedCostMin = 1500, EstimatedCostMax = 3000, EstimatedDuration = "2 days ride", BookingTip = "Royal Enfield rental from Manali. ₹1500-3000/day. One of India's best road trips!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Rishikesh from Chennai (2200 km) ===
            new TravelOption { Id = id++, DestinationId = 19, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 4500, EstimatedCostMax = 10000, EstimatedDuration = "3 hours to Delhi + 6 hours bus/train", BookingTip = "Fly to Dehradun (nearest airport) or Delhi. Then bus/train to Rishikesh", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 19, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 1000, EstimatedCostMax = 3500, EstimatedDuration = "30+ hours", BookingTip = "Train to Haridwar (SL ₹1000, 2AC ₹3500). Then bus/auto to Rishikesh ₹50", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 19, Mode = TravelMode.RentedScooty, FromCity = "Rishikesh (local)", EstimatedCostMin = 400, EstimatedCostMax = 700, EstimatedDuration = "Full day", BookingTip = "Rent near Laxman Jhula. ₹400-700/day. Great for exploring ashrams and cafes", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Singapore from Chennai ===
            new TravelOption { Id = id++, DestinationId = 20, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 12000, EstimatedCostMax = 25000, EstimatedDuration = "4 hours direct", BookingTip = "Scoot, IndiGo, SilkAir have direct flights. Book during sales for ₹12000!", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 20, Mode = TravelMode.Metro, FromCity = "Singapore (local)", EstimatedCostMin = 60, EstimatedCostMax = 200, EstimatedDuration = "Per trip", BookingTip = "Get EZ-Link card at airport. MRT covers everywhere. ₹60-200 per trip", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Sri Lanka from Chennai ===
            new TravelOption { Id = id++, DestinationId = 21, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 6000, EstimatedCostMax = 15000, EstimatedDuration = "1.5 hours to Colombo", BookingTip = "SriLankan Airlines, IndiGo direct flights. Very affordable if booked early", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 21, Mode = TravelMode.Train, FromCity = "Colombo (local)", EstimatedCostMin = 100, EstimatedCostMax = 500, EstimatedDuration = "Varies", BookingTip = "Sri Lanka Railways is cheap and scenic. Kandy-Ella route is world-famous!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 21, Mode = TravelMode.RentedScooty, FromCity = "Sri Lanka (local)", EstimatedCostMin = 800, EstimatedCostMax = 1500, EstimatedDuration = "Full day", BookingTip = "Rent in Colombo/Galle area. International license required. ₹800-1500/day", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Bali from Chennai ===
            new TravelOption { Id = id++, DestinationId = 22, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 15000, EstimatedCostMax = 35000, EstimatedDuration = "8-10 hours (1 stop)", BookingTip = "Via KL/Singapore. AirAsia, Scoot offer deals. Book 3 months ahead", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 22, Mode = TravelMode.RentedScooty, FromCity = "Bali (local)", EstimatedCostMin = 300, EstimatedCostMax = 600, EstimatedDuration = "Full day", BookingTip = "Rent at ₹300-600/day (very cheap!). Best way to explore Bali. International license needed", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 22, Mode = TravelMode.Cab, FromCity = "Bali (local)", EstimatedCostMin = 500, EstimatedCostMax = 2000, EstimatedDuration = "Per trip", BookingTip = "Grab app works in Bali. Or hire private driver ₹2000-3000/full day", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Dubai from Chennai ===
            new TravelOption { Id = id++, DestinationId = 23, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 10000, EstimatedCostMax = 25000, EstimatedDuration = "4 hours direct", BookingTip = "Emirates, IndiGo, Air India Express. Frequent direct flights", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 23, Mode = TravelMode.Metro, FromCity = "Dubai (local)", EstimatedCostMin = 80, EstimatedCostMax = 300, EstimatedDuration = "Per trip", BookingTip = "Dubai Metro covers major attractions. Get Nol card. Very efficient!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 23, Mode = TravelMode.Cab, FromCity = "Dubai (local)", EstimatedCostMin = 300, EstimatedCostMax = 1500, EstimatedDuration = "Per trip", BookingTip = "Careem/Uber available. Taxis are metered and reliable. Desert safari ₹3000-5000", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Thailand from Chennai ===
            new TravelOption { Id = id++, DestinationId = 24, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 10000, EstimatedCostMax = 22000, EstimatedDuration = "4-5 hours", BookingTip = "Direct to Bangkok: Thai Smile, IndiGo. Via KL: AirAsia is cheapest", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 24, Mode = TravelMode.RentedScooty, FromCity = "Thailand (local)", EstimatedCostMin = 250, EstimatedCostMax = 500, EstimatedDuration = "Full day", BookingTip = "Rent in Chiang Mai or islands. ₹250-500/day. Very popular with backpackers", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 24, Mode = TravelMode.Train, FromCity = "Bangkok (local)", EstimatedCostMin = 200, EstimatedCostMax = 1000, EstimatedDuration = "Varies", BookingTip = "Thai Railways overnight train Bangkok-Chiang Mai ₹600-1000. Scenic!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 24, Mode = TravelMode.Cab, FromCity = "Bangkok (local)", EstimatedCostMin = 100, EstimatedCostMax = 500, EstimatedDuration = "Per trip", BookingTip = "Grab app is the go-to. Tuk-tuks for short trips ₹100-200. BTS Skytrain for longer routes", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Wayanad from Chennai ===
            new TravelOption { Id = id++, DestinationId = 25, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 800, EstimatedCostMax = 1500, EstimatedDuration = "10-12 hours", BookingTip = "KSRTC or private buses via Mysore/Kozhikode. Overnight buses available", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 25, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai", EstimatedCostMin = 2500, EstimatedCostMax = 4000, EstimatedDuration = "8-9 hours via Mysore", BookingTip = "Zoomcar/Revv ₹2500-4000/day. Beautiful drive through Bandipur forest", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Thekkady from Chennai ===
            new TravelOption { Id = id++, DestinationId = 26, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 700, EstimatedCostMax = 1200, EstimatedDuration = "12-14 hours", BookingTip = "Bus to Madurai/Kottayam, then local bus to Thekkady", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 26, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 2000, EstimatedDuration = "10 hours to Kottayam + 4 hours bus", BookingTip = "Train to Kottayam, then bus to Thekkady", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Kochi from Chennai ===
            new TravelOption { Id = id++, DestinationId = 27, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 2500, EstimatedCostMax = 6000, EstimatedDuration = "1.5 hours", BookingTip = "IndiGo, Air India direct flights. Book 2-3 weeks ahead for best fares", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 27, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 2500, EstimatedDuration = "11-12 hours", BookingTip = "Chennai-Ernakulam Express. SL ₹500, 2AC ₹2500", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 27, Mode = TravelMode.Metro, FromCity = "Kochi (local)", EstimatedCostMin = 20, EstimatedCostMax = 60, EstimatedDuration = "Per trip", BookingTip = "Kochi Metro runs Aluva-Pettah. Ferry from Fort Kochi ₹6!", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Varkala from Chennai ===
            new TravelOption { Id = id++, DestinationId = 28, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 600, EstimatedCostMax = 2800, EstimatedDuration = "14-16 hours", BookingTip = "Train to Varkala Sivagiri station. Direct trains available", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 28, Mode = TravelMode.RentedScooty, FromCity = "Varkala (local)", EstimatedCostMin = 300, EstimatedCostMax = 500, EstimatedDuration = "Full day", BookingTip = "Rent near cliff area. Great for exploring nearby beaches", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Kanyakumari from Chennai ===
            new TravelOption { Id = id++, DestinationId = 29, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 400, EstimatedCostMax = 2000, EstimatedDuration = "12-14 hours", BookingTip = "Kanyakumari Express direct from Chennai Egmore", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 29, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 600, EstimatedCostMax = 1200, EstimatedDuration = "14-16 hours", BookingTip = "SETC/TNSTC buses. Overnight sleeper recommended", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Coonoor from Chennai ===
            new TravelOption { Id = id++, DestinationId = 30, Mode = TravelMode.Train, FromCity = "Chennai", EstimatedCostMin = 300, EstimatedCostMax = 1500, EstimatedDuration = "7 hours to Mettupalayam + 5 hours toy train", BookingTip = "Nilgiri Mountain Railway from Mettupalayam is a must-do!", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 30, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 500, EstimatedCostMax = 1000, EstimatedDuration = "10-12 hours", BookingTip = "SETC to Coonoor or Ooty bus + local to Coonoor", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Coorg from Chennai ===
            new TravelOption { Id = id++, DestinationId = 31, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 800, EstimatedCostMax = 1500, EstimatedDuration = "10-12 hours via Mysore", BookingTip = "Bus to Mysore, then KSRTC to Madikeri", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 31, Mode = TravelMode.SelfDriveCar, FromCity = "Chennai/Bangalore", EstimatedCostMin = 2500, EstimatedCostMax = 4000, EstimatedDuration = "6-7 hours from Bangalore", BookingTip = "Zoomcar from Bangalore. Own vehicle is best for Coorg exploration", IsBudgetFriendly = false, LastRevisedDate = Baseline },

            // === Ella Sri Lanka ===
            new TravelOption { Id = id++, DestinationId = 32, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 6000, EstimatedCostMax = 15000, EstimatedDuration = "1.5 hours to Colombo", BookingTip = "Fly to Colombo, then scenic train to Ella (7 hours from Kandy)", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 32, Mode = TravelMode.Train, FromCity = "Kandy to Ella", EstimatedCostMin = 100, EstimatedCostMax = 500, EstimatedDuration = "7 hours", BookingTip = "One of the most scenic train rides in the world! Book 1st class ₹500", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Sigiriya Sri Lanka ===
            new TravelOption { Id = id++, DestinationId = 33, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 6000, EstimatedCostMax = 15000, EstimatedDuration = "1.5 hours to Colombo", BookingTip = "Fly to Colombo, then bus/car to Sigiriya (5 hours)", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 33, Mode = TravelMode.Bus, FromCity = "Colombo to Sigiriya", EstimatedCostMin = 200, EstimatedCostMax = 500, EstimatedDuration = "5 hours", BookingTip = "Bus from Colombo via Dambulla. Or hire car ₹3000/day", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Kathmandu ===
            new TravelOption { Id = id++, DestinationId = 34, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 8000, EstimatedCostMax = 18000, EstimatedDuration = "3-4 hours (1 stop via Delhi)", BookingTip = "IndiGo/AirIndia via Delhi. Direct flights from Delhi ₹5000-8000", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 34, Mode = TravelMode.Cab, FromCity = "Kathmandu (local)", EstimatedCostMin = 100, EstimatedCostMax = 500, EstimatedDuration = "Per trip", BookingTip = "Taxis are cheap. Negotiate! Thamel to Patan ₹200-300", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Pokhara ===
            new TravelOption { Id = id++, DestinationId = 35, Mode = TravelMode.Flight, FromCity = "Kathmandu", EstimatedCostMin = 3000, EstimatedCostMax = 6000, EstimatedDuration = "30 minutes", BookingTip = "Yeti/Buddha Air. Mountain views from the plane!", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 35, Mode = TravelMode.Bus, FromCity = "Kathmandu", EstimatedCostMin = 400, EstimatedCostMax = 1000, EstimatedDuration = "7-8 hours", BookingTip = "Tourist buses from Kathmandu. Scenic but winding road", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Toronto ===
            new TravelOption { Id = id++, DestinationId = 36, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 50000, EstimatedCostMax = 100000, EstimatedDuration = "18-22 hours (1-2 stops)", BookingTip = "Air Canada, Emirates, Etihad. Via Dubai/London. Book 3 months ahead", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 36, Mode = TravelMode.Metro, FromCity = "Toronto (local)", EstimatedCostMin = 250, EstimatedCostMax = 500, EstimatedDuration = "Per trip", BookingTip = "TTC subway + streetcar covers the city. Get PRESTO card", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Vancouver ===
            new TravelOption { Id = id++, DestinationId = 37, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 55000, EstimatedCostMax = 110000, EstimatedDuration = "20-24 hours (1-2 stops)", BookingTip = "Air Canada via Toronto, or Cathay Pacific via Hong Kong", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 37, Mode = TravelMode.Metro, FromCity = "Vancouver (local)", EstimatedCostMin = 250, EstimatedCostMax = 500, EstimatedDuration = "Per trip", BookingTip = "SkyTrain + SeaBus covers metro area. Get Compass Card", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Amsterdam ===
            new TravelOption { Id = id++, DestinationId = 38, Mode = TravelMode.Flight, FromCity = "Chennai", EstimatedCostMin = 35000, EstimatedCostMax = 75000, EstimatedDuration = "12-15 hours (1 stop)", BookingTip = "KLM via Amsterdam, Emirates via Dubai. KLM direct from Delhi", IsBudgetFriendly = false, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 38, Mode = TravelMode.RentedBike, FromCity = "Amsterdam (local)", EstimatedCostMin = 500, EstimatedCostMax = 1000, EstimatedDuration = "Full day", BookingTip = "Rent a bike! It's THE Amsterdam experience. MacBike/Swapfiets popular", IsBudgetFriendly = true, LastRevisedDate = Baseline },

            // === Vagamon ===
            new TravelOption { Id = id++, DestinationId = 39, Mode = TravelMode.Bus, FromCity = "Chennai", EstimatedCostMin = 700, EstimatedCostMax = 1200, EstimatedDuration = "13-15 hours via Kottayam", BookingTip = "Bus to Kottayam, then local bus to Vagamon", IsBudgetFriendly = true, LastRevisedDate = Baseline },
            new TravelOption { Id = id++, DestinationId = 39, Mode = TravelMode.SelfDriveCar, FromCity = "Kochi/Kottayam", EstimatedCostMin = 2000, EstimatedCostMax = 3000, EstimatedDuration = "3-4 hours from Kochi", BookingTip = "Scenic drive through rubber plantations", IsBudgetFriendly = false, LastRevisedDate = Baseline }
        );
    }

    private static void SeedVisaInfos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VisaInfo>().HasData(
            new VisaInfo { Id = 1, Country = "Singapore", CountryTamil = "சிங்கப்பூர்", VisaType = "Tourist Visa", EstimatedCostINR = 2500, ProcessingTime = "3-5 working days", RequiredDocuments = "Passport (6 months validity), Photo, Bank statement (3 months), Flight tickets, Hotel booking, Cover letter", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி), புகைப்படம், வங்கி அறிக்கை (3 மாதம்), விமான டிக்கெட்டுகள், ஹோட்டல் முன்பதிவு, கவர் லெட்டர்", IsVisaOnArrival = false, IsVisaFree = false, EmbassyUrl = "https://www.mfa.gov.sg/", Notes = "Apply through VFS Global. Tamil is an official language in Singapore!" },
            new VisaInfo { Id = 2, Country = "Sri Lanka", CountryTamil = "இலங்கை", VisaType = "ETA (Electronic Travel Authorization)", EstimatedCostINR = 2500, ProcessingTime = "1-2 working days", RequiredDocuments = "Passport (6 months validity), Return ticket, Hotel booking", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி), திரும்ப டிக்கெட், ஹோட்டல் முன்பதிவு", IsVisaOnArrival = true, IsVisaFree = false, EmbassyUrl = "https://www.eta.gov.lk/", Notes = "ETA can be obtained online. Tamil widely spoken in northern and eastern provinces." },
            new VisaInfo { Id = 3, Country = "Indonesia (Bali)", CountryTamil = "இந்தோனேசியா (பாலி)", VisaType = "Visa on Arrival", EstimatedCostINR = 3000, ProcessingTime = "On arrival", RequiredDocuments = "Passport (6 months validity), Return ticket, USD 500 equivalent cash", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி), திரும்ப டிக்கெட், 500 அமெரிக்க டாலருக்கு சமமான பணம்", IsVisaOnArrival = true, IsVisaFree = false, EmbassyUrl = "https://www.kemlu.go.id/", Notes = "30-day visa on arrival. Extendable once for another 30 days." },
            new VisaInfo { Id = 4, Country = "UAE (Dubai)", CountryTamil = "ஐக்கிய அரபு எமிரேட்ஸ் (துபாய்)", VisaType = "Tourist Visa", EstimatedCostINR = 5000, ProcessingTime = "3-5 working days", RequiredDocuments = "Passport (6 months validity), Photo, Bank statement (3 months), Flight tickets, Hotel booking", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி), புகைப்படம், வங்கி அறிக்கை (3 மாதம்), விமான டிக்கெட்டுகள், ஹோட்டல் முன்பதிவு", IsVisaOnArrival = false, IsVisaFree = false, EmbassyUrl = "https://www.government.ae/", Notes = "Apply through airlines or travel agencies. Large Tamil community in Dubai." },
            new VisaInfo { Id = 5, Country = "Thailand", CountryTamil = "தாய்லாந்து", VisaType = "Visa on Arrival / Visa Exemption", EstimatedCostINR = 1700, ProcessingTime = "On arrival (15-30 mins)", RequiredDocuments = "Passport (6 months validity), Return ticket within 15 days, Hotel booking, 10000 THB equivalent cash, Passport photo", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி), 15 நாட்களுக்குள் திரும்ப டிக்கெட், ஹோட்டல் முன்பதிவு, 10000 THB சமமான பணம், கடவுச்சீட்டு புகைப்படம்", IsVisaOnArrival = true, IsVisaFree = false, EmbassyUrl = "https://www.thaiembassy.com/", Notes = "Visa on arrival for 15 days. For longer stays, apply for tourist visa at embassy." },
            new VisaInfo { Id = 6, Country = "Nepal", CountryTamil = "நேபாளம்", VisaType = "Visa on Arrival (Free for Indians)", EstimatedCostINR = 0, ProcessingTime = "On arrival (10-15 mins)", RequiredDocuments = "Indian Passport OR Voter ID/Aadhaar, 2 passport-size photos", RequiredDocumentsTamil = "இந்திய கடவுச்சீட்டு அல்லது வாக்காளர் அடையாள அட்டை/ஆதார், 2 கடவுச்சீட்டு அளவு புகைப்படங்கள்", IsVisaOnArrival = true, IsVisaFree = true, EmbassyUrl = "https://www.immigration.gov.np/", Notes = "Indians do NOT need a visa! Just carry passport or valid photo ID. Can stay indefinitely. INR accepted widely." },
            new VisaInfo { Id = 7, Country = "Canada", CountryTamil = "கனடா", VisaType = "Temporary Resident Visa (Tourist)", EstimatedCostINR = 8500, ProcessingTime = "30-60 working days", RequiredDocuments = "Passport (6 months validity), Photo, Bank statement (6 months), ITR (3 years), Employment letter, Travel itinerary, Hotel booking, Cover letter, Biometrics", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி), புகைப்படம், வங்கி அறிக்கை (6 மாதம்), வருமான வரி (3 ஆண்டுகள்), வேலை கடிதம், பயண திட்டம், ஹோட்டல் முன்பதிவு, கவர் லெட்டர், பயோமெட்ரிக்ஸ்", IsVisaOnArrival = false, IsVisaFree = false, EmbassyUrl = "https://www.canada.ca/en/immigration-refugees-citizenship/services/visit-canada.html", Notes = "Apply online via IRCC portal. Biometrics at VFS. Strong financials required. Large Tamil diaspora in Toronto (Scarborough)!" },
            new VisaInfo { Id = 8, Country = "Netherlands", CountryTamil = "நெதர்லாந்து", VisaType = "Schengen Visa (Short Stay)", EstimatedCostINR = 7000, ProcessingTime = "15-30 working days", RequiredDocuments = "Passport (6 months validity, 2 blank pages), Photo, Bank statement (3 months), ITR (2 years), Employment letter, Travel insurance (€30,000 coverage), Flight tickets, Hotel booking, Cover letter, Biometrics", RequiredDocumentsTamil = "கடவுச்சீட்டு (6 மாத செல்லுபடி, 2 காலி பக்கங்கள்), புகைப்படம், வங்கி அறிக்கை (3 மாதம்), வருமான வரி (2 ஆண்டுகள்), வேலை கடிதம், பயண காப்பீடு (€30,000), விமான டிக்கெட்டுகள், ஹோட்டல் முன்பதிவு, கவர் லெட்டர், பயோமெட்ரிக்ஸ்", IsVisaOnArrival = false, IsVisaFree = false, EmbassyUrl = "https://www.netherlandsworldwide.nl/visa-the-netherlands", Notes = "Schengen visa valid for 26 European countries. Apply via VFS Global Chennai. Travel insurance mandatory." }
        );
    }

    private static void SeedDestinationLinks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DestinationLink>().HasData(
            // 1 - Marina Beach
            new DestinationLink { Id = 1, DestinationId = 1, Type = LinkType.InstagramHashtag, Title = "#MarinaBeach", Url = "https://www.instagram.com/explore/tags/marinabeach/", Description = "Photos & reels from Marina Beach" },
            new DestinationLink { Id = 2, DestinationId = 1, Type = LinkType.YouTubeSearch, Title = "Marina Beach Travel Guide", Url = "https://www.youtube.com/results?search_query=marina+beach+chennai+travel+guide", Description = "Travel vlogs and guides" },
            new DestinationLink { Id = 3, DestinationId = 1, Type = LinkType.GoogleMaps, Title = "Marina Beach on Maps", Url = "https://www.google.com/maps/search/Marina+Beach+Chennai", Description = "Location & nearby attractions" },

            // 2 - Kapaleeshwarar Temple
            new DestinationLink { Id = 4, DestinationId = 2, Type = LinkType.InstagramHashtag, Title = "#KapaleeshwararTemple", Url = "https://www.instagram.com/explore/tags/kapaleeshwarartemple/", Description = "Temple architecture & festival photos" },
            new DestinationLink { Id = 5, DestinationId = 2, Type = LinkType.YouTubeSearch, Title = "Kapaleeshwarar Temple Tour", Url = "https://www.youtube.com/results?search_query=kapaleeshwarar+temple+mylapore+guide", Description = "Virtual temple tour videos" },
            new DestinationLink { Id = 6, DestinationId = 2, Type = LinkType.GoogleMaps, Title = "Kapaleeshwarar Temple on Maps", Url = "https://www.google.com/maps/search/Kapaleeshwarar+Temple+Chennai", Description = "Location & directions" },

            // 3 - DakshinaChitra
            new DestinationLink { Id = 7, DestinationId = 3, Type = LinkType.OfficialSite, Title = "DakshinaChitra Official Site", Url = "https://www.dakshinachitra.net/", Description = "Timings, tickets & exhibits" },
            new DestinationLink { Id = 8, DestinationId = 3, Type = LinkType.YouTubeSearch, Title = "DakshinaChitra Museum Tour", Url = "https://www.youtube.com/results?search_query=dakshinachitra+museum+chennai", Description = "Museum walkthrough videos" },

            // 4 - Guindy National Park
            new DestinationLink { Id = 9, DestinationId = 4, Type = LinkType.YouTubeSearch, Title = "Guindy National Park Visit", Url = "https://www.youtube.com/results?search_query=guindy+national+park+chennai", Description = "Wildlife and park tour videos" },
            new DestinationLink { Id = 10, DestinationId = 4, Type = LinkType.GoogleMaps, Title = "Guindy National Park on Maps", Url = "https://www.google.com/maps/search/Guindy+National+Park+Chennai", Description = "Location & entry points" },

            // 5 - Mahabalipuram
            new DestinationLink { Id = 11, DestinationId = 5, Type = LinkType.InstagramHashtag, Title = "#Mahabalipuram", Url = "https://www.instagram.com/explore/tags/mahabalipuram/", Description = "UNESCO heritage photos & reels" },
            new DestinationLink { Id = 12, DestinationId = 5, Type = LinkType.YouTubeSearch, Title = "Mahabalipuram Travel Guide", Url = "https://www.youtube.com/results?search_query=mahabalipuram+travel+guide+2024", Description = "Complete travel guides" },
            new DestinationLink { Id = 13, DestinationId = 5, Type = LinkType.BookingLink, Title = "Hotels in Mahabalipuram", Url = "https://www.booking.com/searchresults.html?ss=Mahabalipuram", Description = "Book accommodation" },
            new DestinationLink { Id = 14, DestinationId = 5, Type = LinkType.ReviewSite, Title = "Mahabalipuram on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Mahabalipuram", Description = "Traveler reviews & ratings" },

            // 6 - Pondicherry
            new DestinationLink { Id = 15, DestinationId = 6, Type = LinkType.InstagramHashtag, Title = "#Pondicherry", Url = "https://www.instagram.com/explore/tags/pondicherry/", Description = "French Quarter & beach vibes" },
            new DestinationLink { Id = 16, DestinationId = 6, Type = LinkType.YouTubeSearch, Title = "Pondicherry Travel Guide", Url = "https://www.youtube.com/results?search_query=pondicherry+travel+guide+tamil", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 17, DestinationId = 6, Type = LinkType.BookingLink, Title = "Hotels in Pondicherry", Url = "https://www.booking.com/searchresults.html?ss=Pondicherry+India", Description = "Book accommodation" },
            new DestinationLink { Id = 18, DestinationId = 6, Type = LinkType.ReviewSite, Title = "Pondicherry on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Pondicherry", Description = "Reviews & restaurant tips" },

            // 7 - Yelagiri Hills
            new DestinationLink { Id = 19, DestinationId = 7, Type = LinkType.InstagramHashtag, Title = "#YelagiriHills", Url = "https://www.instagram.com/explore/tags/yelagirihills/", Description = "Hidden hill station views" },
            new DestinationLink { Id = 20, DestinationId = 7, Type = LinkType.YouTubeSearch, Title = "Yelagiri Hills Weekend Trip", Url = "https://www.youtube.com/results?search_query=yelagiri+hills+weekend+trip+from+chennai", Description = "Weekend trip guides" },

            // 8 - Pulicat Lake
            new DestinationLink { Id = 21, DestinationId = 8, Type = LinkType.YouTubeSearch, Title = "Pulicat Lake Flamingos", Url = "https://www.youtube.com/results?search_query=pulicat+lake+flamingo+bird+watching", Description = "Flamingo spotting videos" },
            new DestinationLink { Id = 22, DestinationId = 8, Type = LinkType.InstagramHashtag, Title = "#PulicatLake", Url = "https://www.instagram.com/explore/tags/pulicatlake/", Description = "Bird photography & lagoon views" },

            // 9 - Munnar
            new DestinationLink { Id = 23, DestinationId = 9, Type = LinkType.InstagramHashtag, Title = "#Munnar", Url = "https://www.instagram.com/explore/tags/munnar/", Description = "Tea plantation & misty hill views" },
            new DestinationLink { Id = 24, DestinationId = 9, Type = LinkType.YouTubeSearch, Title = "Munnar Travel Guide", Url = "https://www.youtube.com/results?search_query=munnar+travel+guide+budget+tamil", Description = "Budget travel guides in Tamil" },
            new DestinationLink { Id = 25, DestinationId = 9, Type = LinkType.BookingLink, Title = "Hotels in Munnar", Url = "https://www.booking.com/searchresults.html?ss=Munnar+Kerala", Description = "Book tea-garden resorts" },
            new DestinationLink { Id = 26, DestinationId = 9, Type = LinkType.ReviewSite, Title = "Munnar on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Munnar", Description = "Best things to do in Munnar" },

            // 10 - Hampi
            new DestinationLink { Id = 27, DestinationId = 10, Type = LinkType.InstagramHashtag, Title = "#Hampi", Url = "https://www.instagram.com/explore/tags/hampi/", Description = "Ruins, boulders & sunset spots" },
            new DestinationLink { Id = 28, DestinationId = 10, Type = LinkType.YouTubeSearch, Title = "Hampi Complete Guide", Url = "https://www.youtube.com/results?search_query=hampi+travel+guide+complete+2024", Description = "Full exploration guides" },
            new DestinationLink { Id = 29, DestinationId = 10, Type = LinkType.BookingLink, Title = "Stay in Hampi", Url = "https://www.booking.com/searchresults.html?ss=Hampi+Karnataka", Description = "Hostels & guesthouses" },

            // 11 - Alleppey Backwaters
            new DestinationLink { Id = 30, DestinationId = 11, Type = LinkType.InstagramHashtag, Title = "#AlleppeyBackwaters", Url = "https://www.instagram.com/explore/tags/alleppeybackwaters/", Description = "Houseboat & backwater photos" },
            new DestinationLink { Id = 31, DestinationId = 11, Type = LinkType.YouTubeSearch, Title = "Alleppey Houseboat Experience", Url = "https://www.youtube.com/results?search_query=alleppey+houseboat+experience+kerala", Description = "Houseboat tour videos" },
            new DestinationLink { Id = 32, DestinationId = 11, Type = LinkType.BookingLink, Title = "Alleppey Houseboats", Url = "https://www.booking.com/searchresults.html?ss=Alleppey+Kerala", Description = "Book houseboats & stays" },

            // 12 - Gokarna
            new DestinationLink { Id = 33, DestinationId = 12, Type = LinkType.InstagramHashtag, Title = "#Gokarna", Url = "https://www.instagram.com/explore/tags/gokarna/", Description = "Beach trek & cafe life" },
            new DestinationLink { Id = 34, DestinationId = 12, Type = LinkType.YouTubeSearch, Title = "Gokarna Beach Trek Guide", Url = "https://www.youtube.com/results?search_query=gokarna+beach+trek+budget+travel", Description = "Beach hopping & trek vlogs" },
            new DestinationLink { Id = 35, DestinationId = 12, Type = LinkType.BookingLink, Title = "Stay in Gokarna", Url = "https://www.booking.com/searchresults.html?ss=Gokarna+Karnataka", Description = "Beach huts & hostels" },

            // 13 - Ooty
            new DestinationLink { Id = 36, DestinationId = 13, Type = LinkType.InstagramHashtag, Title = "#Ooty", Url = "https://www.instagram.com/explore/tags/ooty/", Description = "Toy train & garden photos" },
            new DestinationLink { Id = 37, DestinationId = 13, Type = LinkType.YouTubeSearch, Title = "Ooty Travel Guide Tamil", Url = "https://www.youtube.com/results?search_query=ooty+travel+guide+tamil+budget", Description = "Tamil budget guides" },
            new DestinationLink { Id = 38, DestinationId = 13, Type = LinkType.BookingLink, Title = "Hotels in Ooty", Url = "https://www.booking.com/searchresults.html?ss=Ooty+Tamil+Nadu", Description = "Hill station stays" },
            new DestinationLink { Id = 39, DestinationId = 13, Type = LinkType.ReviewSite, Title = "Ooty on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Ooty", Description = "Top attractions & reviews" },

            // 14 - Kodaikanal
            new DestinationLink { Id = 40, DestinationId = 14, Type = LinkType.InstagramHashtag, Title = "#Kodaikanal", Url = "https://www.instagram.com/explore/tags/kodaikanal/", Description = "Lake, forests & misty views" },
            new DestinationLink { Id = 41, DestinationId = 14, Type = LinkType.YouTubeSearch, Title = "Kodaikanal Travel Guide", Url = "https://www.youtube.com/results?search_query=kodaikanal+travel+guide+places+to+visit", Description = "All places to visit" },
            new DestinationLink { Id = 42, DestinationId = 14, Type = LinkType.BookingLink, Title = "Hotels in Kodaikanal", Url = "https://www.booking.com/searchresults.html?ss=Kodaikanal+Tamil+Nadu", Description = "Lake-view & forest stays" },

            // 15 - Manali
            new DestinationLink { Id = 43, DestinationId = 15, Type = LinkType.InstagramHashtag, Title = "#Manali", Url = "https://www.instagram.com/explore/tags/manali/", Description = "Snow, adventure & mountain life" },
            new DestinationLink { Id = 44, DestinationId = 15, Type = LinkType.YouTubeSearch, Title = "Manali Travel Guide", Url = "https://www.youtube.com/results?search_query=manali+travel+guide+budget+2024", Description = "Budget adventure guides" },
            new DestinationLink { Id = 45, DestinationId = 15, Type = LinkType.BookingLink, Title = "Hotels in Manali", Url = "https://www.booking.com/searchresults.html?ss=Manali+Himachal+Pradesh", Description = "Mountain stays & resorts" },
            new DestinationLink { Id = 46, DestinationId = 15, Type = LinkType.ReviewSite, Title = "Manali on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Manali", Description = "Adventure activity reviews" },

            // 16 - Jaipur
            new DestinationLink { Id = 47, DestinationId = 16, Type = LinkType.InstagramHashtag, Title = "#Jaipur", Url = "https://www.instagram.com/explore/tags/jaipur/", Description = "Pink City forts & palaces" },
            new DestinationLink { Id = 48, DestinationId = 16, Type = LinkType.YouTubeSearch, Title = "Jaipur Travel Guide", Url = "https://www.youtube.com/results?search_query=jaipur+travel+guide+all+places+budget", Description = "Fort & palace tour guides" },
            new DestinationLink { Id = 49, DestinationId = 16, Type = LinkType.BookingLink, Title = "Hotels in Jaipur", Url = "https://www.booking.com/searchresults.html?ss=Jaipur+Rajasthan", Description = "Heritage hotels & hostels" },
            new DestinationLink { Id = 50, DestinationId = 16, Type = LinkType.ReviewSite, Title = "Jaipur on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Jaipur", Description = "Top experiences & food" },

            // 17 - Varanasi
            new DestinationLink { Id = 51, DestinationId = 17, Type = LinkType.InstagramHashtag, Title = "#Varanasi", Url = "https://www.instagram.com/explore/tags/varanasi/", Description = "Ghats, Ganga Aarti & spiritual vibes" },
            new DestinationLink { Id = 52, DestinationId = 17, Type = LinkType.YouTubeSearch, Title = "Varanasi Travel Guide", Url = "https://www.youtube.com/results?search_query=varanasi+ganga+aarti+travel+guide", Description = "Ganga Aarti & ghat walks" },
            new DestinationLink { Id = 53, DestinationId = 17, Type = LinkType.BookingLink, Title = "Hotels in Varanasi", Url = "https://www.booking.com/searchresults.html?ss=Varanasi+Uttar+Pradesh", Description = "Ghat-view stays" },

            // 18 - Spiti Valley
            new DestinationLink { Id = 54, DestinationId = 18, Type = LinkType.InstagramHashtag, Title = "#SpitiValley", Url = "https://www.instagram.com/explore/tags/spitivalley/", Description = "Cold desert & monastery photos" },
            new DestinationLink { Id = 55, DestinationId = 18, Type = LinkType.YouTubeSearch, Title = "Spiti Valley Road Trip", Url = "https://www.youtube.com/results?search_query=spiti+valley+road+trip+complete+guide", Description = "Road trip & monastery vlogs" },
            new DestinationLink { Id = 56, DestinationId = 18, Type = LinkType.BookingLink, Title = "Stay in Spiti", Url = "https://www.booking.com/searchresults.html?ss=Spiti+Valley+Himachal+Pradesh", Description = "Homestays & guesthouses" },

            // 19 - Rishikesh
            new DestinationLink { Id = 57, DestinationId = 19, Type = LinkType.InstagramHashtag, Title = "#Rishikesh", Url = "https://www.instagram.com/explore/tags/rishikesh/", Description = "Adventure, yoga & river views" },
            new DestinationLink { Id = 58, DestinationId = 19, Type = LinkType.YouTubeSearch, Title = "Rishikesh Adventure Guide", Url = "https://www.youtube.com/results?search_query=rishikesh+bungee+rafting+travel+guide", Description = "Bungee jumping & rafting vlogs" },
            new DestinationLink { Id = 59, DestinationId = 19, Type = LinkType.BookingLink, Title = "Stay in Rishikesh", Url = "https://www.booking.com/searchresults.html?ss=Rishikesh+Uttarakhand", Description = "Riverside camps & hostels" },

            // 20 - Singapore
            new DestinationLink { Id = 60, DestinationId = 20, Type = LinkType.InstagramHashtag, Title = "#Singapore", Url = "https://www.instagram.com/explore/tags/singapore/", Description = "Gardens, food & city skyline" },
            new DestinationLink { Id = 61, DestinationId = 20, Type = LinkType.YouTubeSearch, Title = "Singapore Travel Guide", Url = "https://www.youtube.com/results?search_query=singapore+travel+guide+from+india+budget", Description = "Budget India-to-Singapore guides" },
            new DestinationLink { Id = 62, DestinationId = 20, Type = LinkType.BookingLink, Title = "Hotels in Singapore", Url = "https://www.booking.com/searchresults.html?ss=Singapore", Description = "Book accommodation" },
            new DestinationLink { Id = 63, DestinationId = 20, Type = LinkType.OfficialSite, Title = "Visit Singapore Official", Url = "https://www.visitsingapore.com/", Description = "Official tourism portal" },
            new DestinationLink { Id = 64, DestinationId = 20, Type = LinkType.ReviewSite, Title = "Singapore on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Singapore", Description = "Top things to do" },

            // 21 - Sri Lanka
            new DestinationLink { Id = 65, DestinationId = 21, Type = LinkType.InstagramHashtag, Title = "#SriLanka", Url = "https://www.instagram.com/explore/tags/srilanka/", Description = "Beaches, temples & tea trails" },
            new DestinationLink { Id = 66, DestinationId = 21, Type = LinkType.YouTubeSearch, Title = "Sri Lanka Travel Guide", Url = "https://www.youtube.com/results?search_query=sri+lanka+travel+guide+from+india+tamil", Description = "Tamil travel guides to Sri Lanka" },
            new DestinationLink { Id = 67, DestinationId = 21, Type = LinkType.BookingLink, Title = "Hotels in Sri Lanka", Url = "https://www.booking.com/searchresults.html?ss=Sri+Lanka", Description = "Book accommodation" },
            new DestinationLink { Id = 68, DestinationId = 21, Type = LinkType.ReviewSite, Title = "Sri Lanka on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Sri+Lanka", Description = "Top destinations & reviews" },

            // 22 - Bali
            new DestinationLink { Id = 69, DestinationId = 22, Type = LinkType.InstagramHashtag, Title = "#Bali", Url = "https://www.instagram.com/explore/tags/bali/", Description = "Rice terraces, temples & sunsets" },
            new DestinationLink { Id = 70, DestinationId = 22, Type = LinkType.YouTubeSearch, Title = "Bali Travel Guide", Url = "https://www.youtube.com/results?search_query=bali+travel+guide+from+india+budget+2024", Description = "India-to-Bali budget travel" },
            new DestinationLink { Id = 71, DestinationId = 22, Type = LinkType.BookingLink, Title = "Hotels in Bali", Url = "https://www.booking.com/searchresults.html?ss=Bali+Indonesia", Description = "Villas & beach resorts" },
            new DestinationLink { Id = 72, DestinationId = 22, Type = LinkType.ReviewSite, Title = "Bali on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Bali", Description = "Best Bali experiences" },

            // 23 - Dubai
            new DestinationLink { Id = 73, DestinationId = 23, Type = LinkType.InstagramHashtag, Title = "#Dubai", Url = "https://www.instagram.com/explore/tags/dubai/", Description = "Skyline, desert & luxury" },
            new DestinationLink { Id = 74, DestinationId = 23, Type = LinkType.YouTubeSearch, Title = "Dubai Travel Guide", Url = "https://www.youtube.com/results?search_query=dubai+travel+guide+from+india+budget+2024", Description = "Budget Dubai trip plans" },
            new DestinationLink { Id = 75, DestinationId = 23, Type = LinkType.BookingLink, Title = "Hotels in Dubai", Url = "https://www.booking.com/searchresults.html?ss=Dubai+UAE", Description = "Book accommodation" },
            new DestinationLink { Id = 76, DestinationId = 23, Type = LinkType.OfficialSite, Title = "Visit Dubai Official", Url = "https://www.visitdubai.com/", Description = "Official tourism portal" },
            new DestinationLink { Id = 77, DestinationId = 23, Type = LinkType.ReviewSite, Title = "Dubai on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Dubai", Description = "Top attractions & reviews" },

            // 24 - Thailand
            new DestinationLink { Id = 78, DestinationId = 24, Type = LinkType.InstagramHashtag, Title = "#Thailand", Url = "https://www.instagram.com/explore/tags/thailand/", Description = "Temples, beaches & street food" },
            new DestinationLink { Id = 79, DestinationId = 24, Type = LinkType.YouTubeSearch, Title = "Thailand Travel Guide", Url = "https://www.youtube.com/results?search_query=thailand+travel+guide+from+india+budget+tamil", Description = "Tamil guides to Thailand" },
            new DestinationLink { Id = 80, DestinationId = 24, Type = LinkType.BookingLink, Title = "Hotels in Thailand", Url = "https://www.booking.com/searchresults.html?ss=Thailand", Description = "Book accommodation" },
            new DestinationLink { Id = 81, DestinationId = 24, Type = LinkType.OfficialSite, Title = "Tourism Authority of Thailand", Url = "https://www.tourismthailand.org/", Description = "Official tourism portal" },
            new DestinationLink { Id = 82, DestinationId = 24, Type = LinkType.ReviewSite, Title = "Thailand on TripAdvisor", Url = "https://www.tripadvisor.com/Search?q=Thailand", Description = "Island & temple reviews" },

            // === Wayanad (25) ===
            new DestinationLink { Id = 83, DestinationId = 25, Type = LinkType.InstagramHashtag, Title = "#Wayanad", Url = "https://www.instagram.com/explore/tags/wayanad/", Description = "Misty mountains & wildlife" },
            new DestinationLink { Id = 84, DestinationId = 25, Type = LinkType.YouTubeSearch, Title = "Wayanad Travel Guide Tamil", Url = "https://www.youtube.com/results?search_query=wayanad+travel+guide+tamil+budget", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 85, DestinationId = 25, Type = LinkType.BookingLink, Title = "Zostel Wayanad", Url = "https://www.zostel.com/zostel/wayanad/", Description = "Book Zostel rooms" },
            new DestinationLink { Id = 86, DestinationId = 25, Type = LinkType.GoogleMaps, Title = "Wayanad on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+wayanad+kerala", Description = "Nearby hotels & restaurants" },

            // === Thekkady (26) ===
            new DestinationLink { Id = 87, DestinationId = 26, Type = LinkType.InstagramHashtag, Title = "#Thekkady", Url = "https://www.instagram.com/explore/tags/thekkady/", Description = "Periyar wildlife & spice gardens" },
            new DestinationLink { Id = 88, DestinationId = 26, Type = LinkType.YouTubeSearch, Title = "Thekkady Travel Tamil", Url = "https://www.youtube.com/results?search_query=thekkady+periyar+travel+guide+tamil", Description = "Wildlife safari videos" },
            new DestinationLink { Id = 89, DestinationId = 26, Type = LinkType.BookingLink, Title = "Hotels in Thekkady", Url = "https://www.booking.com/searchresults.html?ss=Thekkady", Description = "Book accommodation" },
            new DestinationLink { Id = 90, DestinationId = 26, Type = LinkType.GoogleMaps, Title = "Thekkady on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+thekkady+kerala", Description = "Nearby hotels & restaurants" },

            // === Kochi (27) ===
            new DestinationLink { Id = 91, DestinationId = 27, Type = LinkType.InstagramHashtag, Title = "#FortKochi", Url = "https://www.instagram.com/explore/tags/fortkochi/", Description = "Chinese nets & street art" },
            new DestinationLink { Id = 92, DestinationId = 27, Type = LinkType.YouTubeSearch, Title = "Kochi Travel Guide Tamil", Url = "https://www.youtube.com/results?search_query=kochi+fort+kochi+travel+guide+tamil", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 93, DestinationId = 27, Type = LinkType.BookingLink, Title = "Zostel Kochi", Url = "https://www.zostel.com/zostel/kochi/", Description = "Book Zostel rooms" },
            new DestinationLink { Id = 94, DestinationId = 27, Type = LinkType.GoogleMaps, Title = "Kochi on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+fort+kochi", Description = "Nearby hotels & restaurants" },

            // === Varkala (28) ===
            new DestinationLink { Id = 95, DestinationId = 28, Type = LinkType.InstagramHashtag, Title = "#VarkalaCliff", Url = "https://www.instagram.com/explore/tags/varkalacliff/", Description = "Cliff beaches & sunset views" },
            new DestinationLink { Id = 96, DestinationId = 28, Type = LinkType.YouTubeSearch, Title = "Varkala Travel Tamil", Url = "https://www.youtube.com/results?search_query=varkala+beach+travel+guide+tamil", Description = "Cliff beach vlogs" },
            new DestinationLink { Id = 97, DestinationId = 28, Type = LinkType.BookingLink, Title = "Zostel Varkala", Url = "https://www.zostel.com/zostel/varkala/", Description = "Book Zostel rooms" },
            new DestinationLink { Id = 98, DestinationId = 28, Type = LinkType.GoogleMaps, Title = "Varkala on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+varkala+kerala", Description = "Nearby hotels & restaurants" },

            // === Kanyakumari (29) ===
            new DestinationLink { Id = 99, DestinationId = 29, Type = LinkType.InstagramHashtag, Title = "#Kanyakumari", Url = "https://www.instagram.com/explore/tags/kanyakumari/", Description = "Sunrise, sunset & Vivekananda Rock" },
            new DestinationLink { Id = 100, DestinationId = 29, Type = LinkType.YouTubeSearch, Title = "Kanyakumari Travel Tamil", Url = "https://www.youtube.com/results?search_query=kanyakumari+travel+guide+tamil", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 101, DestinationId = 29, Type = LinkType.BookingLink, Title = "Hotels in Kanyakumari", Url = "https://www.booking.com/searchresults.html?ss=Kanyakumari", Description = "Book accommodation" },
            new DestinationLink { Id = 102, DestinationId = 29, Type = LinkType.OfficialSite, Title = "TN Tourism - Kanyakumari", Url = "https://www.tamilnadutourism.tn.gov.in/destinations/kanyakumari", Description = "Official tourism info" },

            // === Coonoor (30) ===
            new DestinationLink { Id = 103, DestinationId = 30, Type = LinkType.InstagramHashtag, Title = "#Coonoor", Url = "https://www.instagram.com/explore/tags/coonoor/", Description = "Tea estates & toy train" },
            new DestinationLink { Id = 104, DestinationId = 30, Type = LinkType.YouTubeSearch, Title = "Coonoor Travel Tamil", Url = "https://www.youtube.com/results?search_query=coonoor+nilgiris+travel+tamil", Description = "Hidden Nilgiris gem" },
            new DestinationLink { Id = 105, DestinationId = 30, Type = LinkType.BookingLink, Title = "Hotels in Coonoor", Url = "https://www.booking.com/searchresults.html?ss=Coonoor", Description = "Book accommodation" },
            new DestinationLink { Id = 106, DestinationId = 30, Type = LinkType.GoogleMaps, Title = "Coonoor on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+coonoor+nilgiris", Description = "Nearby hotels & restaurants" },

            // === Coorg (31) ===
            new DestinationLink { Id = 107, DestinationId = 31, Type = LinkType.InstagramHashtag, Title = "#Coorg", Url = "https://www.instagram.com/explore/tags/coorg/", Description = "Coffee estates & misty hills" },
            new DestinationLink { Id = 108, DestinationId = 31, Type = LinkType.YouTubeSearch, Title = "Coorg Travel Guide Tamil", Url = "https://www.youtube.com/results?search_query=coorg+kodagu+travel+guide+tamil", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 109, DestinationId = 31, Type = LinkType.BookingLink, Title = "Zostel Coorg", Url = "https://www.zostel.com/zostel/coorg/", Description = "Book Zostel rooms" },
            new DestinationLink { Id = 110, DestinationId = 31, Type = LinkType.GoogleMaps, Title = "Coorg on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+coorg+madikeri", Description = "Nearby hotels & restaurants" },

            // === Ella Sri Lanka (32) ===
            new DestinationLink { Id = 111, DestinationId = 32, Type = LinkType.InstagramHashtag, Title = "#EllaSriLanka", Url = "https://www.instagram.com/explore/tags/ellasrilanka/", Description = "Nine Arches Bridge & tea trails" },
            new DestinationLink { Id = 112, DestinationId = 32, Type = LinkType.YouTubeSearch, Title = "Ella Sri Lanka Travel", Url = "https://www.youtube.com/results?search_query=ella+sri+lanka+travel+guide+tamil", Description = "Scenic train ride videos" },
            new DestinationLink { Id = 113, DestinationId = 32, Type = LinkType.BookingLink, Title = "Hotels in Ella", Url = "https://www.booking.com/searchresults.html?ss=Ella+Sri+Lanka", Description = "Book accommodation" },
            new DestinationLink { Id = 114, DestinationId = 32, Type = LinkType.GoogleMaps, Title = "Ella on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+ella+sri+lanka", Description = "Nearby hotels & restaurants" },

            // === Sigiriya Sri Lanka (33) ===
            new DestinationLink { Id = 115, DestinationId = 33, Type = LinkType.InstagramHashtag, Title = "#Sigiriya", Url = "https://www.instagram.com/explore/tags/sigiriya/", Description = "Lion Rock & ancient frescoes" },
            new DestinationLink { Id = 116, DestinationId = 33, Type = LinkType.YouTubeSearch, Title = "Sigiriya Travel Guide", Url = "https://www.youtube.com/results?search_query=sigiriya+sri+lanka+travel+guide+tamil", Description = "Rock fortress videos" },
            new DestinationLink { Id = 117, DestinationId = 33, Type = LinkType.BookingLink, Title = "Hotels near Sigiriya", Url = "https://www.booking.com/searchresults.html?ss=Sigiriya+Sri+Lanka", Description = "Book accommodation" },
            new DestinationLink { Id = 118, DestinationId = 33, Type = LinkType.OfficialSite, Title = "Sri Lanka Tourism", Url = "https://www.srilanka.travel/", Description = "Official tourism portal" },

            // === Kathmandu (34) ===
            new DestinationLink { Id = 119, DestinationId = 34, Type = LinkType.InstagramHashtag, Title = "#Kathmandu", Url = "https://www.instagram.com/explore/tags/kathmandu/", Description = "Temples, stupas & Thamel" },
            new DestinationLink { Id = 120, DestinationId = 34, Type = LinkType.YouTubeSearch, Title = "Kathmandu Travel Tamil", Url = "https://www.youtube.com/results?search_query=kathmandu+nepal+travel+guide+tamil", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 121, DestinationId = 34, Type = LinkType.BookingLink, Title = "Hotels in Kathmandu", Url = "https://www.booking.com/searchresults.html?ss=Kathmandu", Description = "Book accommodation" },
            new DestinationLink { Id = 122, DestinationId = 34, Type = LinkType.GoogleMaps, Title = "Kathmandu on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+thamel+kathmandu", Description = "Nearby hotels & restaurants" },

            // === Pokhara (35) ===
            new DestinationLink { Id = 123, DestinationId = 35, Type = LinkType.InstagramHashtag, Title = "#Pokhara", Url = "https://www.instagram.com/explore/tags/pokhara/", Description = "Phewa Lake & Annapurna views" },
            new DestinationLink { Id = 124, DestinationId = 35, Type = LinkType.YouTubeSearch, Title = "Pokhara Travel Guide", Url = "https://www.youtube.com/results?search_query=pokhara+nepal+travel+guide+tamil", Description = "Lakeside & paragliding" },
            new DestinationLink { Id = 125, DestinationId = 35, Type = LinkType.BookingLink, Title = "Hotels in Pokhara", Url = "https://www.booking.com/searchresults.html?ss=Pokhara", Description = "Book accommodation" },
            new DestinationLink { Id = 126, DestinationId = 35, Type = LinkType.GoogleMaps, Title = "Pokhara on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+lakeside+pokhara", Description = "Nearby hotels & restaurants" },

            // === Toronto (36) ===
            new DestinationLink { Id = 127, DestinationId = 36, Type = LinkType.InstagramHashtag, Title = "#Toronto", Url = "https://www.instagram.com/explore/tags/toronto/", Description = "CN Tower & diverse food scene" },
            new DestinationLink { Id = 128, DestinationId = 36, Type = LinkType.YouTubeSearch, Title = "Toronto Travel Guide Tamil", Url = "https://www.youtube.com/results?search_query=toronto+canada+travel+guide+tamil", Description = "Tamil Canadian vlogs" },
            new DestinationLink { Id = 129, DestinationId = 36, Type = LinkType.BookingLink, Title = "Hotels in Toronto", Url = "https://www.booking.com/searchresults.html?ss=Toronto", Description = "Book accommodation" },
            new DestinationLink { Id = 130, DestinationId = 36, Type = LinkType.GoogleMaps, Title = "Tamil Restaurants Toronto", Url = "https://www.google.com/maps/search/tamil+restaurants+scarborough+toronto", Description = "Tamil food in Scarborough!" },

            // === Vancouver (37) ===
            new DestinationLink { Id = 131, DestinationId = 37, Type = LinkType.InstagramHashtag, Title = "#Vancouver", Url = "https://www.instagram.com/explore/tags/vancouver/", Description = "Mountains meet ocean" },
            new DestinationLink { Id = 132, DestinationId = 37, Type = LinkType.YouTubeSearch, Title = "Vancouver Travel Guide", Url = "https://www.youtube.com/results?search_query=vancouver+canada+travel+guide+tamil", Description = "Nature & city vlogs" },
            new DestinationLink { Id = 133, DestinationId = 37, Type = LinkType.BookingLink, Title = "Hotels in Vancouver", Url = "https://www.booking.com/searchresults.html?ss=Vancouver", Description = "Book accommodation" },
            new DestinationLink { Id = 134, DestinationId = 37, Type = LinkType.GoogleMaps, Title = "Vancouver on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+downtown+vancouver", Description = "Nearby hotels & restaurants" },

            // === Amsterdam (38) ===
            new DestinationLink { Id = 135, DestinationId = 38, Type = LinkType.InstagramHashtag, Title = "#Amsterdam", Url = "https://www.instagram.com/explore/tags/amsterdam/", Description = "Canals, bikes & tulips" },
            new DestinationLink { Id = 136, DestinationId = 38, Type = LinkType.YouTubeSearch, Title = "Amsterdam Travel Tamil", Url = "https://www.youtube.com/results?search_query=amsterdam+netherlands+travel+guide+tamil", Description = "Tamil travel vlogs" },
            new DestinationLink { Id = 137, DestinationId = 38, Type = LinkType.BookingLink, Title = "Hotels in Amsterdam", Url = "https://www.booking.com/searchresults.html?ss=Amsterdam", Description = "Book accommodation" },
            new DestinationLink { Id = 138, DestinationId = 38, Type = LinkType.OfficialSite, Title = "I amsterdam", Url = "https://www.iamsterdam.com/en", Description = "Official city portal" },

            // === Vagamon (39) ===
            new DestinationLink { Id = 139, DestinationId = 39, Type = LinkType.InstagramHashtag, Title = "#Vagamon", Url = "https://www.instagram.com/explore/tags/vagamon/", Description = "Meadows & paragliding" },
            new DestinationLink { Id = 140, DestinationId = 39, Type = LinkType.YouTubeSearch, Title = "Vagamon Travel Tamil", Url = "https://www.youtube.com/results?search_query=vagamon+kerala+travel+guide+tamil", Description = "Hidden Kerala gem" },
            new DestinationLink { Id = 141, DestinationId = 39, Type = LinkType.BookingLink, Title = "Hotels in Vagamon", Url = "https://www.booking.com/searchresults.html?ss=Vagamon", Description = "Book accommodation" },
            new DestinationLink { Id = 142, DestinationId = 39, Type = LinkType.GoogleMaps, Title = "Vagamon on Maps", Url = "https://www.google.com/maps/search/restaurants+hotels+vagamon+kerala", Description = "Nearby hotels & restaurants" }
        );
    }

    private static void SeedItineraryDays(ModelBuilder modelBuilder)
    {
        var id = 1;
        modelBuilder.Entity<ItineraryDay>().HasData(
            // === Pondicherry (6) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 6, DayNumber = 1, Title = "French Quarter & Beach", Description = "Explore the charming French Quarter (White Town) with its colonial architecture. Walk along the Promenade Beach and visit the iconic Gandhi statue.", Activities = "Promenade Beach sunrise, French Quarter walk, Aurobindo Ashram, Café des Arts for breakfast, Notre Dame des Anges Church", MealTip = "Try filter coffee & croissants at Baker Street. Lunch at Villa Shanti for fusion food. Dinner at Le Dupleix.", EstimatedCostPerPerson = 1500 },
            new ItineraryDay { Id = id++, DestinationId = 6, DayNumber = 2, Title = "Auroville & Paradise Beach", Description = "Visit the Matrimandir at Auroville (book in advance!), then head to Paradise Beach by boat.", Activities = "Auroville Matrimandir (morning slot), Auroville handicraft shops, Paradise Beach by boat from Chunnambar, Serenity Beach", MealTip = "Lunch at Auroville cafeterias (Tanto or Solar Kitchen). Evening seafood at Le Club on the beach.", EstimatedCostPerPerson = 1200 },
            new ItineraryDay { Id = id++, DestinationId = 6, DayNumber = 3, Title = "Heritage & Shopping", Description = "Visit Pondicherry Museum, browse the bustling bazaars, and pick up souvenirs from the French Quarter.", Activities = "Pondicherry Museum, Bharathi Park, MG Road shopping (auroville perfumes, pottery), Rock Beach evening", MealTip = "Breakfast at Indian Kaffe Express. Lunch at Surguru (Tamil meals). Pick up Auroville chocolates as gifts!", EstimatedCostPerPerson = 1000 },

            // === Munnar (9) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 9, DayNumber = 1, Title = "Tea Gardens & Viewpoints", Description = "Drive through endless tea estates. Visit the Tata Tea Museum and enjoy panoramic views from Photo Point.", Activities = "Tata Tea Museum (₹150), Pothamedu Viewpoint, Photo Point, Attukad Waterfalls en route", MealTip = "Try fresh tea at the museum shop. Lunch at Saravana Bhavan Munnar. Evening hot pakoras at any local stall.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 9, DayNumber = 2, Title = "Eravikulam & Top Station", Description = "Spot the endangered Nilgiri Tahr at Eravikulam National Park. Then drive to Top Station for breathtaking valley views.", Activities = "Eravikulam National Park (₹125, opens 7 AM, go early!), Mattupetty Dam, Echo Point, Top Station sunset", MealTip = "Pack snacks for the park. Lunch at Rapsy Restaurant. Try Kerala parotta & beef/chicken fry for dinner.", EstimatedCostPerPerson = 1200 },
            new ItineraryDay { Id = id++, DestinationId = 9, DayNumber = 3, Title = "Spice Gardens & Departure", Description = "Visit a spice plantation to learn about cardamom, pepper, and cinnamon. Shop for fresh spices before leaving.", Activities = "Spice garden tour (₹300), Blossom Park, Munnar town market for spice shopping, Chinnar Wildlife Sanctuary (optional)", MealTip = "Buy fresh cardamom, pepper & homemade chocolate as gifts. Lunch at SN Restaurant before departure.", EstimatedCostPerPerson = 1000 },

            // === Ooty (13) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 13, DayNumber = 1, Title = "Nilgiri Mountain Railway & Lake", Description = "Take the UNESCO heritage toy train from Mettupalayam. Boating on Ooty Lake and Botanical Gardens.", Activities = "Nilgiri Mountain Railway (book 2 months ahead!), Ooty Lake boating (₹30-300), Botanical Gardens (₹50), Thread Garden", MealTip = "Famous Ooty varkey (flaky biscuit) from local bakeries. Try hot chocolate at any hilltop café. Dinner at Adyar Ananda Bhavan.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 13, DayNumber = 2, Title = "Doddabetta & Tea Factory", Description = "Visit the highest peak in the Nilgiris (2,637m). Stop at a tea factory and the Rose Garden.", Activities = "Doddabetta Peak (₹30, go early for clear views), Tea Factory & Tea Museum, Rose Garden (₹30), Wax World", MealTip = "Buy Ooty homemade chocolates from the market. Try mushroom biryani — Ooty specialty! Get eucalyptus oil as souvenir.", EstimatedCostPerPerson = 700 },

            // === Gokarna (12) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 12, DayNumber = 1, Title = "Om Beach & Kudle Beach", Description = "Start with the iconic Om Beach shaped like the ॐ symbol. Relax at Kudle Beach with its laid-back vibes.", Activities = "Om Beach (trek or boat), Kudle Beach (swimming & sunbathing), Half Moon Beach trek (40 min), Paradise Beach", MealTip = "Fresh fish thali at Om Beach shacks. Try Namaste Café for sunset views & food. Budget-friendly beach shack meals ₹150-300.", EstimatedCostPerPerson = 1000 },
            new ItineraryDay { Id = id++, DestinationId = 12, DayNumber = 2, Title = "Mahabaleshwar Temple & Town", Description = "Visit the ancient Mahabaleshwar Temple (Atmalinga) and explore the small temple town. Beach trek in the afternoon.", Activities = "Mahabaleshwar Temple (7th century, free), Mirjan Fort (₹25, 20 km), Koti Tirtha (temple tank), Gokarna town walk", MealTip = "Try local Uttara Karnataka meals (jolada rotti & ennegayi). Fresh coconut water on the beach. Simple veg meals ₹100-150.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 12, DayNumber = 3, Title = "Beach Trek & Departure", Description = "Do the famous Gokarna beach trek connecting all 5 beaches. A perfect way to end the trip.", Activities = "Gokarna Beach Trek: Town Beach → Kudle → Om → Half Moon → Paradise (3-4 hours one way). Boat back ₹150", MealTip = "Carry water & snacks for the trek. Lunch at Paradise Beach shack. Try Solitude Farm café (organic, unique!).", EstimatedCostPerPerson = 600 },

            // === Jaipur (16) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 16, DayNumber = 1, Title = "Forts & Palaces", Description = "The magnificent Amber Fort, then City Palace and Hawa Mahal — the iconic pink city landmarks.", Activities = "Amber Fort (₹500, elephant ride optional, go by 9 AM), Jal Mahal photo stop, City Palace (₹500), Hawa Mahal (₹200), Nahargarh Fort sunset", MealTip = "Try dal baati churma at LMB (Laxmi Mishthan Bhandar). Lassi at Lassiwala near MI Road. Dinner at Chokhi Dhani (₹1200 — full Rajasthani experience!).", EstimatedCostPerPerson = 2500 },
            new ItineraryDay { Id = id++, DestinationId = 16, DayNumber = 2, Title = "Markets & Local Culture", Description = "Explore Jaipur's vibrant bazaars and handicraft shops. Visit Jantar Mantar observatory.", Activities = "Jantar Mantar (₹200, UNESCO site), Johari Bazaar (jewelry), Bapu Bazaar (textiles), Albert Hall Museum (₹150), Birla Mandir (evening)", MealTip = "Try pyaaz kachori at Rawat Mishthan. Shopping: block-print fabrics, jootis (shoes), gemstones. Bargain hard!", EstimatedCostPerPerson = 1500 },

            // === Manali (15) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 15, DayNumber = 1, Title = "Old Manali & Hadimba Temple", Description = "Explore the hippie vibes of Old Manali, visit the ancient Hadimba Temple set in cedar forests.", Activities = "Hadimba Temple, Old Manali cafés & street shopping, Manu Temple, Mall Road evening walk, Vashisht Hot Springs", MealTip = "Try momos & thukpa at any Old Manali café. Johnson's Café for continental. Drifter's Café for live music.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 15, DayNumber = 2, Title = "Solang Valley & Rohtang", Description = "Adventure day! Solang Valley for activities, or Rohtang Pass if open (May-Oct, permit needed).", Activities = "Solang Valley (paragliding ₹1500, zorbing ₹500, skiing in winter), Rohtang Pass (₹500 permit, check availability), Atal Tunnel (if Rohtang closed)", MealTip = "Carry packed lunch/snacks for Rohtang. Hot maggi at mountain dhaba is a tradition! Siddu (local bread) with ghee for dinner.", EstimatedCostPerPerson = 2500 },
            new ItineraryDay { Id = id++, DestinationId = 15, DayNumber = 3, Title = "Kasol & Manikaran", Description = "Day trip to the beautiful Parvati Valley — Kasol (Mini Israel) and Manikaran Sahib hot springs.", Activities = "Drive to Kasol (1.5 hours), Kasol riverside walk & Israeli cafés, Manikaran Sahib Gurudwara & hot springs, Chalal Trek (easy, 30 min)", MealTip = "Israeli food at Jim Morrison Café Kasol. Free langar at Manikaran Sahib Gurudwara. Try Himachali trout fish.", EstimatedCostPerPerson = 1200 },

            // === Alleppey (11) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 11, DayNumber = 1, Title = "Houseboat on Backwaters", Description = "The quintessential Kerala experience — overnight houseboat cruise through the palm-fringed backwaters.", Activities = "Board houseboat at noon, backwater cruise through canals & villages, toddy shop visit, sunset on the lake, night on houseboat", MealTip = "Houseboat includes fresh Kerala meals cooked onboard — karimeen (pearl spot fish), avial, appam & stew. Try toddy (palm wine)!", EstimatedCostPerPerson = 4000 },
            new ItineraryDay { Id = id++, DestinationId = 11, DayNumber = 2, Title = "Beach & Coir Village", Description = "Alappuzha Beach and the coir-making villages. See the lighthouse and local cottage industries.", Activities = "Alappuzha Beach & Lighthouse (₹25), Coir village visit (see rope-making), Krishnapuram Palace, Marari Beach (quieter alternative)", MealTip = "Kerala fish curry meals at any local hotel (restaurant). Try puttu & kadala curry for breakfast. Banana chips as takeaway!", EstimatedCostPerPerson = 1000 },

            // === Wayanad (25) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 25, DayNumber = 1, Title = "Caves & Waterfalls", Description = "Explore the prehistoric Edakkal Caves with 3000-year-old petroglyphs. Visit Soochipara and Meenmutty waterfalls.", Activities = "Edakkal Caves (₹80, trek 1 km uphill), Soochipara Falls (₹30, swimming allowed), Banasura Sagar Dam (India's largest earth dam)", MealTip = "Try Wayanad's famous bamboo biryani at any local restaurant. Kerala puttu-kadala for breakfast. Buy fresh spices & coffee.", EstimatedCostPerPerson = 1000 },
            new ItineraryDay { Id = id++, DestinationId = 25, DayNumber = 2, Title = "Wildlife & Tea Estates", Description = "Muthanga Wildlife Sanctuary for elephants and spotted deer. Drive through lush tea and coffee estates.", Activities = "Muthanga Wildlife Sanctuary (₹300, morning safari), Phantom Rock viewpoint, Thirunelly Temple, Kuruva Island (bamboo raft)", MealTip = "Try Malabar biryani for lunch. Karimeen fry at any Kerala restaurant. Buy Wayanad organic coffee beans.", EstimatedCostPerPerson = 1200 },

            // === Kochi (27) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 27, DayNumber = 1, Title = "Fort Kochi Heritage Walk", Description = "Walk through 500 years of history — Chinese fishing nets, Dutch Palace, Jewish Synagogue, and street art.", Activities = "Chinese Fishing Nets (sunrise), St. Francis Church (Vasco da Gama buried here), Dutch Palace (₹5), Jewish Synagogue (₹5), Kochi Street Art", MealTip = "Breakfast at Kashi Art Café. Fish curry meals at Fort House. Try Malabar parotta & chicken at Kayees Biryani.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 27, DayNumber = 2, Title = "Marine Drive & Backwaters", Description = "Stroll along Marine Drive, visit Lulu Mall (India's largest), and take a sunset backwater cruise.", Activities = "Marine Drive walk, Lulu Mall, Hill Palace Museum (₹25), Cherai Beach, Sunset backwater cruise from Marine Drive (₹300)", MealTip = "Try thali meals at Paragon. Malabar fish biryani at Rahmath. Buy Kerala kasavu sarees from MG Road.", EstimatedCostPerPerson = 1000 },

            // === Kanyakumari (29) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 29, DayNumber = 1, Title = "Sunrise & Vivekananda Rock", Description = "Witness the spectacular sunrise where 3 oceans meet. Ferry to Vivekananda Rock Memorial and Thiruvalluvar Statue.", Activities = "Sunrise Point (go by 5:30 AM!), Ferry to Vivekananda Rock Memorial (₹50) & Thiruvalluvar Statue, Kanyakumari Temple (evening)", MealTip = "Try the local fish curry at Hotel Saravana. Fresh fruit juice on Beach Road. Buy shell handicrafts.", EstimatedCostPerPerson = 600 },
            new ItineraryDay { Id = id++, DestinationId = 29, DayNumber = 2, Title = "Padmanabhapuram & Sunset", Description = "Visit the magnificent wooden Padmanabhapuram Palace and catch the equally famous sunset at land's end.", Activities = "Padmanabhapuram Palace (₹50, 30 km away, closed Mon), Mathur Aqueduct (optional), Sunset Point at Kanyakumari beach", MealTip = "Try kothu parotta & chettinad chicken. Buy Kanyakumari special multi-fruit jam and spices.", EstimatedCostPerPerson = 500 },

            // === Ella Sri Lanka (32) — 2 Days ===
            new ItineraryDay { Id = id++, DestinationId = 32, DayNumber = 1, Title = "Nine Arches Bridge & Little Adam's Peak", Description = "See the iconic Nine Arches Bridge with a train passing over it. Hike Little Adam's Peak for valley views.", Activities = "Nine Arches Bridge (train passes at 9:15 AM & 3:45 PM), Little Adam's Peak trek (1 hour easy hike), Ravana Falls", MealTip = "Try Sri Lankan hoppers & string hoppers for breakfast. Ella Flower Garden Café for lunch. Chill Bar for sunset views.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 32, DayNumber = 2, Title = "Tea Factory & Train Ride", Description = "Visit a working tea factory, then take the world-famous scenic train ride from Ella to Kandy.", Activities = "Dambatenne Tea Factory (₹250), Lipton's Seat viewpoint (tuk-tuk ₹1500 return), Ella-Kandy train (book 1st class ₹500)", MealTip = "Try kottu roti — Sri Lanka's signature dish. Buy Ceylon tea directly from factory. Pack snacks for the train.", EstimatedCostPerPerson = 1200 },

            // === Kathmandu (34) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 34, DayNumber = 1, Title = "Durbar Square & Thamel", Description = "Explore Kathmandu Durbar Square (UNESCO), then dive into the vibrant backpacker hub of Thamel.", Activities = "Kathmandu Durbar Square (₹700 for foreigners, free for Indians!), Swayambhunath (Monkey Temple, sunset), Thamel evening walk & shopping", MealTip = "Try momos everywhere! Dal bhat at any local joint (unlimited refills). Thamel has great cafés. Try Newari cuisine — choila & bara.", EstimatedCostPerPerson = 800 },
            new ItineraryDay { Id = id++, DestinationId = 34, DayNumber = 2, Title = "Pashupatinath & Boudhanath", Description = "Visit the sacred Pashupatinath Temple and the massive Boudhanath Stupa — two UNESCO World Heritage sites.", Activities = "Pashupatinath Temple (₹700 foreigners, free Indians), Boudhanath Stupa, Patan Durbar Square (₹700/free), Garden of Dreams", MealTip = "Try sel roti (Nepali ring bread) near temples. Lunch at Bhojan Griha for traditional Newari feast. INR widely accepted!", EstimatedCostPerPerson = 600 },
            new ItineraryDay { Id = id++, DestinationId = 34, DayNumber = 3, Title = "Nagarkot & Bhaktapur", Description = "Sunrise over the Himalayas from Nagarkot, then explore the medieval city of Bhaktapur.", Activities = "Nagarkot sunrise (leave 4 AM, Himalayan panorama with Everest on clear days!), Bhaktapur Durbar Square (₹1200/free), pottery square", MealTip = "Try juju dhau (king curd) in Bhaktapur — famous! Buy Thangka paintings and pashmina shawls. Bhaktapur is a food paradise.", EstimatedCostPerPerson = 1000 },

            // === Amsterdam (38) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 38, DayNumber = 1, Title = "Canals & Museums", Description = "Explore Amsterdam's iconic canals by boat and visit the world-renowned Rijksmuseum.", Activities = "Canal cruise (€15), Rijksmuseum (€22.50, book online!), Dam Square, Royal Palace exterior, Vondelpark walk", MealTip = "Try stroopwafel (warm from street stall!). Indonesian rijsttafel for lunch (Dutch-Indonesian fusion). FEBO for automat snacks.", EstimatedCostPerPerson = 6000 },
            new ItineraryDay { Id = id++, DestinationId = 38, DayNumber = 2, Title = "Anne Frank & Jordaan", Description = "Visit the Anne Frank House (book weeks ahead!) and explore the charming Jordaan neighborhood.", Activities = "Anne Frank House (€16, book 6 weeks ahead online only!), Jordaan walk, Westerkerk, Albert Cuyp Market, Heineken Experience (€23)", MealTip = "Try Dutch pancakes (pannenkoeken) at The Pancake Bakery. Cheese tasting at Henri Willig. Apple pie at Winkel 43.", EstimatedCostPerPerson = 5500 },
            new ItineraryDay { Id = id++, DestinationId = 38, DayNumber = 3, Title = "Day Trip: Zaanse Schans Windmills", Description = "Visit the iconic Dutch windmills, wooden shoe workshops, and cheese farms just 20 minutes from Amsterdam.", Activities = "Zaanse Schans windmills (free entry, individual mills €5), clog workshop, cheese farm, Volendam fishing village", MealTip = "Try kibbeling (fried fish) at Volendam harbour. Buy Gouda cheese and stroopwafels as gifts. Herring from a street stall!", EstimatedCostPerPerson = 4000 },

            // === Toronto (36) — 3 Days ===
            new ItineraryDay { Id = id++, DestinationId = 36, DayNumber = 1, Title = "CN Tower & Downtown", Description = "Visit Toronto's iconic CN Tower and explore the vibrant downtown core.", Activities = "CN Tower (CAD 43, glass floor!), Ripley's Aquarium, St. Lawrence Market (Sat morning), Distillery District walk", MealTip = "Try poutine (fries + cheese curds + gravy)! Sri Lankan/Tamil food at Scarborough restaurants. Kensington Market for global food.", EstimatedCostPerPerson = 5000 },
            new ItineraryDay { Id = id++, DestinationId = 36, DayNumber = 2, Title = "Niagara Falls Day Trip", Description = "Day trip to the magnificent Niagara Falls — one of the world's most famous waterfalls.", Activities = "Drive/bus to Niagara Falls (2 hours), Hornblower cruise (CAD 30), Journey Behind the Falls, Clifton Hill entertainment", MealTip = "Pack lunch or eat at Niagara restaurants (tourist pricing). Tim Hortons for budget coffee & donuts. Buy maple syrup!", EstimatedCostPerPerson = 6000 },
            new ItineraryDay { Id = id++, DestinationId = 36, DayNumber = 3, Title = "Scarborough & Tamil Toronto", Description = "Explore Scarborough — home to one of the largest Tamil communities outside South Asia!", Activities = "Scarborough Bluffs Park, Tamil shops on Markham Road, Hindu temples, Toronto Islands ferry (CAD 9)", MealTip = "AMAZING Tamil food in Scarborough! Try Jaffna-style crab curry, kothu roti, string hoppers. Saravanaa Bhavan also here!", EstimatedCostPerPerson = 3000 }
        );
    }
}

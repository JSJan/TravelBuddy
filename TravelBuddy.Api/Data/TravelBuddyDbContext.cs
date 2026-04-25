using Microsoft.EntityFrameworkCore;
using TravelBuddy.Api.Models;

namespace TravelBuddy.Api.Data;

public class TravelBuddyDbContext : DbContext
{
    public TravelBuddyDbContext(DbContextOptions<TravelBuddyDbContext> options) : base(options) { }

    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<CostEstimate> CostEstimates => Set<CostEstimate>();
    public DbSet<TravelOption> TravelOptions => Set<TravelOption>();
    public DbSet<AccommodationOption> AccommodationOptions => Set<AccommodationOption>();
    public DbSet<DestinationLink> DestinationLinks => Set<DestinationLink>();
    public DbSet<VisaInfo> VisaInfos => Set<VisaInfo>();
    public DbSet<ItineraryDay> ItineraryDays => Set<ItineraryDay>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Destination>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.Region).HasConversion<string>();
            e.HasMany(d => d.CostEstimates).WithOne(c => c.Destination).HasForeignKey(c => c.DestinationId);
            e.HasMany(d => d.TravelOptions).WithOne(t => t.Destination).HasForeignKey(t => t.DestinationId);
            e.HasMany(d => d.AccommodationOptions).WithOne(a => a.Destination).HasForeignKey(a => a.DestinationId);
            e.HasMany(d => d.Links).WithOne(l => l.Destination).HasForeignKey(l => l.DestinationId);
            e.HasMany(d => d.Itinerary).WithOne(i => i.Destination).HasForeignKey(i => i.DestinationId);
        });

        modelBuilder.Entity<CostEstimate>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.BudgetLevel).HasConversion<string>();
            e.Property(c => c.AccommodationPerNight).HasColumnType("decimal(10,2)");
            e.Property(c => c.FoodPerDay).HasColumnType("decimal(10,2)");
            e.Property(c => c.LocalTransportPerDay).HasColumnType("decimal(10,2)");
            e.Property(c => c.EntryFeesTotal).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<TravelOption>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Mode).HasConversion<string>();
            e.Property(t => t.EstimatedCostMin).HasColumnType("decimal(10,2)");
            e.Property(t => t.EstimatedCostMax).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<AccommodationOption>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Type).HasConversion<string>();
            e.Property(a => a.PricePerNightMin).HasColumnType("decimal(10,2)");
            e.Property(a => a.PricePerNightMax).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<DestinationLink>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.Type).HasConversion<string>();
        });

        modelBuilder.Entity<ItineraryDay>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.EstimatedCostPerPerson).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<VisaInfo>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.EstimatedCostINR).HasColumnType("decimal(10,2)");
        });

        SeedData.Seed(modelBuilder);
    }
}

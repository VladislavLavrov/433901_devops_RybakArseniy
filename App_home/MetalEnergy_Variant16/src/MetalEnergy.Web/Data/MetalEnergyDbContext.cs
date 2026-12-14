using MetalEnergy.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MetalEnergy.Web.Data;

public sealed class MetalEnergyDbContext(DbContextOptions<MetalEnergyDbContext> options)
    : DbContext(options)
{
    public DbSet<EnergyCalculation> Calculations => Set<EnergyCalculation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<EnergyCalculation>();
        entity.ToTable("EnergyCalculations");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.CreatedAt).HasColumnType("datetime(6)").IsRequired();
        entity.Property(x => x.ChargeMassKg).HasPrecision(18, 3).IsRequired();
        entity.Property(x => x.InitialTempC).HasPrecision(8, 2).IsRequired();
        entity.Property(x => x.FinalTempC).HasPrecision(8, 2).IsRequired();
        entity.Property(x => x.FuelConsumptionM3).HasPrecision(18, 3).IsRequired();
        entity.Property(x => x.FuelHeatingValueMjM3).HasPrecision(10, 3).IsRequired();
        entity.Property(x => x.HeatingDurationHours).HasPrecision(10, 2).IsRequired();
        entity.Property(x => x.MetalHeatMj).HasPrecision(18, 3).IsRequired();
        entity.Property(x => x.FuelEnergyMj).HasPrecision(18, 3).IsRequired();
        entity.Property(x => x.SpecificEnergyMjPerTon).HasPrecision(18, 3).IsRequired();
        entity.Property(x => x.EfficiencyPercent).HasPrecision(8, 3).IsRequired();
        entity.Property(x => x.EstimatedLossMj).HasPrecision(18, 3).IsRequired();
        entity.HasIndex(x => x.CreatedAt);
    }
}

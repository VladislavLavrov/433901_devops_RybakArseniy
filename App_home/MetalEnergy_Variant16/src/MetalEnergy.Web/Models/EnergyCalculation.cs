namespace MetalEnergy.Web.Models;

public sealed class EnergyCalculation
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal ChargeMassKg { get; set; }
    public decimal InitialTempC { get; set; }
    public decimal FinalTempC { get; set; }
    public decimal FuelConsumptionM3 { get; set; }
    public decimal FuelHeatingValueMjM3 { get; set; }
    public decimal HeatingDurationHours { get; set; }
    public decimal MetalHeatMj { get; set; }
    public decimal FuelEnergyMj { get; set; }
    public decimal SpecificEnergyMjPerTon { get; set; }
    public decimal EfficiencyPercent { get; set; }
    public decimal EstimatedLossMj { get; set; }
}

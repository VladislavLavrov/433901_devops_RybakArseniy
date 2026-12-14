namespace MetalEnergy.Web.Models;

public sealed class CalculationRequest
{
    public decimal ChargeMassKg { get; set; }
    public decimal InitialTempC { get; set; }
    public decimal FinalTempC { get; set; }
    public decimal FuelConsumptionM3 { get; set; }
    public decimal FuelHeatingValueMjM3 { get; set; }
    public decimal HeatingDurationHours { get; set; }
}

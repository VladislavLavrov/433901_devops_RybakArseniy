using MetalEnergy.Web.Models;
using MetalEnergy.Web.Services;
using Xunit;

namespace MetalEnergy.Tests;

public sealed class EnergyCalculatorTests
{
    private static CalculationRequest ValidRequest() => new()
    {
        ChargeMassKg = 1000m, InitialTempC = 20m, FinalTempC = 820m,
        FuelConsumptionM3 = 100m, FuelHeatingValueMjM3 = 10m, HeatingDurationHours = 2.5m
    };

    [Fact]
    public void Calculate_ValidInput_ReturnsExpectedEnergyMetrics()
    {
        var result = EnergyCalculator.Calculate(ValidRequest());
        Assert.Equal(368m, result.MetalHeatMj);
        Assert.Equal(1000m, result.FuelEnergyMj);
        Assert.Equal(1000m, result.SpecificEnergyMjPerTon);
        Assert.Equal(36.8m, result.EfficiencyPercent);
        Assert.Equal(632m, result.EstimatedLossMj);
    }

    [Fact]
    public void Validate_FinalTemperatureNotHigher_ReturnsFieldError()
    {
        var request = ValidRequest();
        request.FinalTempC = request.InitialTempC;
        var errors = EnergyCalculator.Validate(request);
        Assert.Contains(nameof(CalculationRequest.FinalTempC), errors.Keys);
    }

    [Fact]
    public void Validate_FuelEnergyLowerThanUsefulHeat_ReturnsFieldError()
    {
        var request = ValidRequest();
        request.FuelConsumptionM3 = 1m;
        var errors = EnergyCalculator.Validate(request);
        Assert.Contains(nameof(CalculationRequest.FuelConsumptionM3), errors.Keys);
    }
}

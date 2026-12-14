using MetalEnergy.Web.Models;

namespace MetalEnergy.Web.Services;

public static class EnergyCalculator
{
    // Упрощённая постоянная теплоёмкости стали, кДж/(кг·°C).
    public const decimal SteelSpecificHeatKjPerKgC = 0.46m;

    public static Dictionary<string, string[]> Validate(CalculationRequest request)
    {
        var errors = new Dictionary<string, List<string>>();
        void Add(string field, string message)
        {
            if (!errors.TryGetValue(field, out var messages))
            {
                messages = [];
                errors[field] = messages;
            }
            messages.Add(message);
        }

        if (request.ChargeMassKg <= 0)
            Add(nameof(request.ChargeMassKg), "Масса металла должна быть больше нуля.");
        if (request.FinalTempC <= request.InitialTempC)
            Add(nameof(request.FinalTempC), "Конечная температура должна быть выше начальной.");
        if (request.FuelConsumptionM3 <= 0)
            Add(nameof(request.FuelConsumptionM3), "Расход топлива должен быть больше нуля.");
        if (request.FuelHeatingValueMjM3 <= 0)
            Add(nameof(request.FuelHeatingValueMjM3), "Теплота сгорания топлива должна быть больше нуля.");
        if (request.HeatingDurationHours <= 0)
            Add(nameof(request.HeatingDurationHours), "Продолжительность нагрева должна быть больше нуля.");

        if (errors.Count == 0)
        {
            var usefulHeat = request.ChargeMassKg * SteelSpecificHeatKjPerKgC
                * (request.FinalTempC - request.InitialTempC) / 1000m;
            var fuelEnergy = request.FuelConsumptionM3 * request.FuelHeatingValueMjM3;
            if (usefulHeat > fuelEnergy)
                Add(nameof(request.FuelConsumptionM3),
                    "Энергии топлива недостаточно для заданного нагрева. Проверьте исходные данные.");
        }

        return errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
    }

    public static EnergyCalculation Calculate(CalculationRequest request)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors.Values.SelectMany(value => value)), nameof(request));

        var usefulHeat = request.ChargeMassKg * SteelSpecificHeatKjPerKgC
            * (request.FinalTempC - request.InitialTempC) / 1000m;
        var fuelEnergy = request.FuelConsumptionM3 * request.FuelHeatingValueMjM3;
        var specificEnergy = fuelEnergy / (request.ChargeMassKg / 1000m);
        var efficiency = usefulHeat / fuelEnergy * 100m;
        var estimatedLoss = fuelEnergy - usefulHeat;

        return new EnergyCalculation
        {
            CreatedAt = DateTime.UtcNow,
            ChargeMassKg = request.ChargeMassKg,
            InitialTempC = request.InitialTempC,
            FinalTempC = request.FinalTempC,
            FuelConsumptionM3 = request.FuelConsumptionM3,
            FuelHeatingValueMjM3 = request.FuelHeatingValueMjM3,
            HeatingDurationHours = request.HeatingDurationHours,
            MetalHeatMj = Round3(usefulHeat),
            FuelEnergyMj = Round3(fuelEnergy),
            SpecificEnergyMjPerTon = Round3(specificEnergy),
            EfficiencyPercent = Round3(efficiency),
            EstimatedLossMj = Round3(estimatedLoss)
        };
    }

    private static decimal Round3(decimal value) =>
        decimal.Round(value, 3, MidpointRounding.AwayFromZero);
}

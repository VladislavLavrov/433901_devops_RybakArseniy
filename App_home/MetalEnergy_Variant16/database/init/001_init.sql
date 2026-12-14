CREATE DATABASE IF NOT EXISTS metalenergy
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE metalenergy;

CREATE TABLE IF NOT EXISTS EnergyCalculations (
  Id INT NOT NULL AUTO_INCREMENT,
  CreatedAt DATETIME(6) NOT NULL,
  ChargeMassKg DECIMAL(18,3) NOT NULL,
  InitialTempC DECIMAL(8,2) NOT NULL,
  FinalTempC DECIMAL(8,2) NOT NULL,
  FuelConsumptionM3 DECIMAL(18,3) NOT NULL,
  FuelHeatingValueMjM3 DECIMAL(10,3) NOT NULL,
  HeatingDurationHours DECIMAL(10,2) NOT NULL,
  MetalHeatMj DECIMAL(18,3) NOT NULL,
  FuelEnergyMj DECIMAL(18,3) NOT NULL,
  SpecificEnergyMjPerTon DECIMAL(18,3) NOT NULL,
  EfficiencyPercent DECIMAL(8,3) NOT NULL,
  EstimatedLossMj DECIMAL(18,3) NOT NULL,
  PRIMARY KEY (Id),
  INDEX IX_EnergyCalculations_CreatedAt (CreatedAt)
) ENGINE=InnoDB;

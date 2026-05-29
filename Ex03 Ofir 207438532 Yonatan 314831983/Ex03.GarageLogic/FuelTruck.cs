using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class FuelTruck : Vehicle
    {
        private bool m_IsCooledCargo;
        private float m_CargoVolume;
        private FuelSystem m_FuelSystem;

        public FuelTruck(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
            m_FuelSystem = new FuelSystem(eFuelType.Soler, 125f);
        }

        public override void Refuel(float i_AmountToAdd, eFuelType i_FuelType)
        {
            m_FuelSystem.Refuel(i_AmountToAdd, i_FuelType);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100f;
        }

        public override List<string> GetAdditionalPropertyKeys()
        {
            List<string> keys = new List<string>();

            keys.Add("IsRefrigerated");
            keys.Add("CargoVolume");

            return keys;
        }

        public override List<VehiclePropertyPrompt> GetAdditionalPropertyPrompts()
        {
            List<VehiclePropertyPrompt> prompts = new List<VehiclePropertyPrompt>();

            prompts.Add(new VehiclePropertyPrompt("IsCooledCargo", "Is cargo cooled? (true/false): "));
            prompts.Add(new VehiclePropertyPrompt("CargoVolume", "Enter total cargo capacity volume: "));

            return prompts;
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            float energyPercent = float.Parse(i_Properties["CurrentEnergy"]);

            m_IsCooledCargo = bool.Parse(i_Properties["IsRefrigerated"]);
            m_CargoVolume = float.Parse(i_Properties["CargoVolume"]);

            if (energyPercent < 0 || energyPercent > 100)
            {
                throw new ValueRangeException(0, 100);
            }

            m_EnergyPercentageRemaining = energyPercent;
            m_FuelSystem.CurrentFuelAmount = (m_FuelSystem.MaxFuelAmount * energyPercent) / 100f;

            for (int i = 1; i <= 14; i++)
            {
                m_Wheels.Add(new Wheel(
                    i_Properties["WheelManufacturer"],
                    float.Parse(i_Properties["WheelPressure"]),
                    28f));
            }
        }

        public override List<string> GetVehicleDetailsLines()
        {
            List<string> lines = new List<string>();

            lines.Add(string.Format("Fuel Type: {0}", m_FuelSystem.FuelType));
            lines.Add(
                string.Format(
                    "Fuel Status: {0:F2}/{1:F2} Liters",
                    m_FuelSystem.CurrentFuelAmount,
                    m_FuelSystem.MaxFuelAmount));
            lines.Add(string.Format("Is Refrigerated Cargo: {0}", m_IsCooledCargo));
            lines.Add(string.Format("Cargo Volume: {0:F2}", m_CargoVolume));

            return lines;
        }

        public FuelSystem Fuel
        {
            get
            {
                return m_FuelSystem;
            }
        }

        public bool IsRefrigerated
        {
            get
            {
                return m_IsCooledCargo;
            }
        }

        public float CargoVolume
        {
            get
            {
                return m_CargoVolume;
            }
        }
    }
}

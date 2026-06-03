using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class FuelMotorcycle : Motorcycle
    {
        private FuelSystem m_FuelSystem;

        public FuelMotorcycle(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
            m_FuelSystem = new FuelSystem(eFuelType.Octan98, 5.6f);
        }

        public override void Refuel(float i_AmountToAdd, eFuelType i_FuelType)
        {
            m_FuelSystem.Refuel(i_AmountToAdd, i_FuelType);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100f;
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            float energyPercent = float.Parse(i_Properties["CurrentEnergy"]);

            SetMotorcycleProperties(i_Properties);
            setEnergyPercent(energyPercent);
            m_FuelSystem.CurrentFuelAmount = (m_FuelSystem.MaxFuelAmount * energyPercent) / 100f;
            AddMotorcycleWheels(i_Properties);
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
            lines.AddRange(GetMotorcycleDetailLines());

            return lines;
        }

        public FuelSystem Fuel
        {
            get
            {
                return m_FuelSystem;
            }
        }

        public eLicenseType License
        {
            get
            {
                return m_LicenseType;
            }
        }

        public int EngineVolume
        {
            get
            {
                return m_EngineVolume;
            }
        }

        private void setEnergyPercent(float i_EnergyPercent)
        {
            if (i_EnergyPercent < 0 || i_EnergyPercent > 100)
            {
                throw new ValueRangeException(0, 100);
            }

            m_EnergyPercentageRemaining = i_EnergyPercent;
        }
    }
}

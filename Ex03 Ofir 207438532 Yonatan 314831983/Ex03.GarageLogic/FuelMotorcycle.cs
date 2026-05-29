using System;
using System.Collections.Generic;


namespace Ex03.GarageLogic
{
    public class FuelMotorcycle : Vehicle
    {
        private eLicenseType m_LicenseType;
        private int m_EngineVolume;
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

            m_LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), i_Properties["LicenseType"]);
            m_EngineVolume = int.Parse(i_Properties["EngineVolume"]);

            if (energyPercent < 0 || energyPercent > 100)
            {
                throw new ValueRangeException(0, 100);
            }

            m_EnergyPercentageRemaining = energyPercent;
            m_FuelSystem.CurrentFuelAmount = (m_FuelSystem.MaxFuelAmount * energyPercent) / 100f;

            for (int i = 1; i <= 2; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 30f));
            }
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
    }
}

using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class ElectricMotorcycle : Vehicle
    {
        private eLicenseType m_LicenseType;
        private int m_EngineVolume;
        private ElectricSystem m_ElectricSystem;

        public ElectricMotorcycle(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
            m_ElectricSystem = new ElectricSystem(3.0f);
        }

        public override void Charge(float i_HoursToCharge)
        {
            m_ElectricSystem.ChargeBattery(i_HoursToCharge);
            m_EnergyPercentageRemaining = (m_ElectricSystem.RemainingBatteryHours / m_ElectricSystem.MaxBatteryHours) * 100f;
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
            m_ElectricSystem.RemainingBatteryHours = (m_ElectricSystem.MaxBatteryHours * energyPercent) / 100f;

            for (int i = 1; i <= 2; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 30f));
            }
        }
        public ElectricSystem Electric
        {
            get
            {
                return m_ElectricSystem;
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

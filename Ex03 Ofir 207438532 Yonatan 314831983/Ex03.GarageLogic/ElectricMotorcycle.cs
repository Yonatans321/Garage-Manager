using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class ElectricMotorcycle : Motorcycle
    {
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

            setMotorcycleProperties(i_Properties);
            setEnergyPercent(energyPercent);
            m_ElectricSystem.RemainingBatteryHours = (m_ElectricSystem.MaxBatteryHours * energyPercent) / 100f;
            addMotorcycleWheels(i_Properties);
        }

        public override List<string> GetVehicleDetailsLines()
        {
            List<string> lines = new List<string>();

            lines.Add(
                string.Format(
                    "Battery Status: {0:F2}/{1:F2} Hours",
                    m_ElectricSystem.RemainingBatteryHours,
                    m_ElectricSystem.MaxBatteryHours));
            lines.AddRange(getMotorcycleDetailLines());

            return lines;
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

using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class ElectricCar : Car
    {
        private ElectricSystem m_ElectricSystem;

        public ElectricCar(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
            m_ElectricSystem = new ElectricSystem(4.6f);
        }

        public override void Charge(float i_HoursToCharge)
        {
            m_ElectricSystem.ChargeBattery(i_HoursToCharge);
            m_EnergyPercentageRemaining = (m_ElectricSystem.RemainingBatteryHours / m_ElectricSystem.MaxBatteryHours) * 100f;
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            float energyPercent = float.Parse(i_Properties["CurrentEnergy"]);

            setCarProperties(i_Properties);
            setEnergyPercent(energyPercent);
            m_ElectricSystem.RemainingBatteryHours = (m_ElectricSystem.MaxBatteryHours * energyPercent) / 100f;
            addCarWheels(i_Properties);
        }

        public override List<string> GetVehicleDetailsLines()
        {
            List<string> lines = new List<string>();

            lines.Add(
                string.Format(
                    "Battery Status: {0:F2}/{1:F2} Hours",
                    m_ElectricSystem.RemainingBatteryHours,
                    m_ElectricSystem.MaxBatteryHours));
            lines.AddRange(getCarDetailLines());

            return lines;
        }

        public ElectricSystem Electric
        {
            get
            {
                return m_ElectricSystem;
            }
        }

        public eCarColor Color
        {
            get
            {
                return m_Color;
            }
        }

        public int DoorsCount
        {
            get
            {
                return m_DoorsCount;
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

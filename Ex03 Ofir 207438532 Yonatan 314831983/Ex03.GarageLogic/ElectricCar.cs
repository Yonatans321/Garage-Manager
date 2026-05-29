using System;
using System.Collections.Generic;


namespace Ex03.GarageLogic
{
    public class ElectricCar : Vehicle
    {
        private eCarColor m_Color;
        private int m_DoorsCount;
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

            m_Color = (eCarColor)Enum.Parse(typeof(eCarColor), i_Properties["Color"]);
            m_DoorsCount = int.Parse(i_Properties["DoorsCount"]);

            if (m_DoorsCount != 2 && m_DoorsCount != 3 && m_DoorsCount != 4 && m_DoorsCount != 5)
            {
                throw new ArgumentException("Invalid number of doors");
            }

            if (energyPercent < 0 || energyPercent > 100)
            {
                throw new ValueRangeException(0, 100);
            }

            m_EnergyPercentageRemaining = energyPercent;
            m_ElectricSystem.RemainingBatteryHours = (m_ElectricSystem.MaxBatteryHours * energyPercent) / 100f;

            for (int i = 1; i <= 5; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 31f));
            }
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
    }
}

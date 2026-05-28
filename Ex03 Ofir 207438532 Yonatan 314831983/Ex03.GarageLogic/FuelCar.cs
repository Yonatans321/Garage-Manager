using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class FuelCar : Vehicle
    {
        private eCarColor m_Color;
        private int m_DoorsCount;
        private FuelSystem m_FuelSystem;

        public FuelCar(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
            m_FuelSystem = new FuelSystem(eFuelType.Octan95, 51f);
        }
        public override void Refuel(float i_AmountToAdd, eFuelType i_FuelType)
        {
            m_FuelSystem.Refuel(i_AmountToAdd, i_FuelType);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100f;
        }
        
        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            m_Color = (eCarColor)Enum.Parse(typeof(eCarColor), i_Properties["Color"]);
            m_DoorsCount = int.Parse(i_Properties["DoorsCount"]);
            m_FuelSystem.CurrentFuelAmount = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100f;

            for (int i = 1; i <= 5; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 31f));
            }
        }
        public FuelSystem Fuel
        {
            get
            {
                return m_FuelSystem;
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

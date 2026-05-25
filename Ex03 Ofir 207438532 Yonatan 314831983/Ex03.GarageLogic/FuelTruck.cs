using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    public class FuelTruck : Vehicle
    {
        private bool m_IsRefrigerated;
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
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {

            m_IsRefrigerated = bool.Parse(i_Properties["IsRefrigerated"]);
            m_CargoVolume = float.Parse(i_Properties["CargoVolume"]);
            m_FuelSystem.CurrentFuelAmount = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100;

            for (int i = 1; i <= 14; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]),
                    28f));
            }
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
                return m_IsRefrigerated;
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

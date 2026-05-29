using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public abstract class Vehicle
    {
        private string m_ModelName;
        private string m_LicenseNumber;
        protected float m_EnergyPercentageRemaining;
        protected List<Wheel> m_Wheels;

        public Vehicle(string i_LicenseNumber, string i_ModelName)
        {
            m_ModelName = i_ModelName;
            m_LicenseNumber = i_LicenseNumber;
            m_Wheels = new List<Wheel>();
        }

        public abstract void SetSpecificProperties(Dictionary<string, string> i_Properties);

        public abstract List<string> GetAdditionalPropertyKeys();

        public abstract List<VehiclePropertyPrompt> GetAdditionalPropertyPrompts();

        public abstract List<string> GetVehicleDetailsLines();

        public string LicenseNumber
        {
            get
            {
                return m_LicenseNumber;
            }
        }

        public string ModelName
        {
            get
            {
                return m_ModelName;
            }
        }

        public float EnergyPercentageRemaining
        {
            get
            {
                return m_EnergyPercentageRemaining;
            }
        }

        public List<Wheel> Wheels
        {
            get
            {
                return m_Wheels;
            }
        }

        public void InflateWheelsToMax()
        {
            foreach (Wheel wheel in m_Wheels)
            {
                float airToAdd = wheel.MaxAirPressure - wheel.CurrentAirPressure;
                wheel.Inflate(airToAdd);
            }
        }

        public virtual void Refuel(float i_Amount, eFuelType i_FuelType)
        {
            throw new ArgumentException("This vehicle does not support fuel.");
        }

        public virtual void Charge(float i_HoursToCharge)
        {
            throw new ArgumentException("This vehicle does not support electricity.");
        }

    }
}
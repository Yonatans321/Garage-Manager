using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class Wheel
    {
        private string m_ManufacturerName;
        private float m_CurrentAirPressure;
        private float m_MaxAirPressure;

        public Wheel(string i_ManufacturerName, float i_CurrentAirPressure, float i_MaxAirPressure)
        {
            m_ManufacturerName = i_ManufacturerName;
            m_MaxAirPressure = i_MaxAirPressure;

            if (i_CurrentAirPressure <= i_MaxAirPressure && i_CurrentAirPressure >= 0)
            {
                m_CurrentAirPressure = i_CurrentAirPressure;
            }
            else
            {
                throw new ValueRangeException(0, i_MaxAirPressure, "Air pressure exceeds maximum limits.");
            }
        }

        public void Inflate(float i_AirVolumeToAdd)
        {
            if (m_CurrentAirPressure + i_AirVolumeToAdd <= m_MaxAirPressure && i_AirVolumeToAdd >= 0)
            {
                m_CurrentAirPressure += i_AirVolumeToAdd;
            }
            else
            {
                throw new ValueRangeException(0, m_MaxAirPressure - m_CurrentAirPressure, "Cannot inflate over the maximum allowed pressure.");
            }
        }

        public float CurrentAirPressure { get { return m_CurrentAirPressure; } }
        public float MaxAirPressure { get { return m_MaxAirPressure; } }
        public string ManufacturerName { get { return m_ManufacturerName; } }
    }

    public abstract class Vehicle
    {
        private string m_ModelName;
        private string m_LicenseNumber;
        protected float m_EnergyPercentageRemaining;
        protected List<Wheel> m_Wheels;

        public Vehicle(string i_ModelName, string i_LicenseNumber)
        {
            m_ModelName = i_ModelName;
            m_LicenseNumber = i_LicenseNumber;
            m_Wheels = new List<Wheel>();
        }

        public abstract void SetSpecificProperties(Dictionary<string, string> i_Properties);

        public string LicenseNumber { get { return m_LicenseNumber; } }
        public string ModelName { get { return m_ModelName; } }
        public float EnergyPercentageRemaining { get { return m_EnergyPercentageRemaining; } }
        public List<Wheel> Wheels { get { return m_Wheels; } }

        public void InflateWheelsToMax()
        {
            foreach (Wheel wheel in m_Wheels)
            {
                wheel.Inflate(wheel.MaxAirPressure - wheel.CurrentAirPressure);
            }
        }
    }
}
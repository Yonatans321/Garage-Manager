using System;

namespace Ex03.GarageLogic
{
    public class ElectricSystem
    {
        private float m_RemainingBatteryHours;
        private float m_MaxBatteryHours;

        public ElectricSystem(float i_MaxBatteryHours)
        {
            m_MaxBatteryHours = i_MaxBatteryHours;
        }

        public void ChargeBattery(float i_HoursToCharge)
        {
            if (i_HoursToCharge < 0)
            {
                throw new ArgumentException("Cannot charge a negative amount of time.");
            }

            if (m_RemainingBatteryHours + i_HoursToCharge <= m_MaxBatteryHours)
            {
                m_RemainingBatteryHours += i_HoursToCharge;
            }
            else
            {
                throw new ValueRangeException(0, m_MaxBatteryHours - m_RemainingBatteryHours, "Battery capacity exceeded.");
            }
        }

        public float RemainingBatteryHours
        {
            get { return m_RemainingBatteryHours; }
            set { m_RemainingBatteryHours = value; } 
        }

        public float MaxBatteryHours { get { return m_MaxBatteryHours; } }
    }
}
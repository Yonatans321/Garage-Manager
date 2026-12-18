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
                throw new ArgumentException("Cannot charge a negative amount of time");
            }
            
            if (m_RemainingBatteryHours + i_HoursToCharge <= m_MaxBatteryHours)
            {
                m_RemainingBatteryHours += i_HoursToCharge;
            }
            else
            {
                float maxHoursToCharge = (m_MaxBatteryHours - m_RemainingBatteryHours) * 60f;
                throw new ValueRangeException(0, maxHoursToCharge);
            }
        }

        public float RemainingBatteryHours
        {
            get
            {
                return m_RemainingBatteryHours;
            }
            set
            {
                m_RemainingBatteryHours = value;
            } 
        }

        public float MaxBatteryHours
        {
            get
            {
                return m_MaxBatteryHours;
            }
        }
    }
}
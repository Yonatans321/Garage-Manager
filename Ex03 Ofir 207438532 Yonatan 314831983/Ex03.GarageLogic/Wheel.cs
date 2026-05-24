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
                    throw new ValueRangeException(0, i_MaxAirPressure, "Air pressure is over the maximum limit");
                }
            }

            public void Inflate(float i_AirVolumeToAdd)
            {
                if (i_AirVolumeToAdd < 0)
                {
                    throw new ArgumentException("Cannot inflate a negative amount of air");
                }

                if (m_CurrentAirPressure + i_AirVolumeToAdd <= m_MaxAirPressure)
                {
                    m_CurrentAirPressure += i_AirVolumeToAdd;
                }
                else
                {
                    throw new ValueRangeException(0, m_MaxAirPressure - m_CurrentAirPressure, "Cannot inflate over the maximum pressure");
                }
            }

            public float CurrentAirPressure
            {
                get
                {
                    return m_CurrentAirPressure;
                }
            }

            public float MaxAirPressure
            {
                get
                {
                    return m_MaxAirPressure;
                }
            }
            public string ManufacturerName
            {
                get
                {
                    return m_ManufacturerName;
                }
            }
        }
}



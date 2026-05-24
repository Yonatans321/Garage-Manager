using System;

namespace Ex03.GarageLogic
{
    public class FuelSystem
    {
        private eFuelType m_FuelType;
        private float m_CurrentFuelAmount;
        private float m_MaxFuelAmount;

        public FuelSystem(eFuelType i_FuelType, float i_MaxFuelAmount)
        {
            m_FuelType = i_FuelType;
            m_MaxFuelAmount = i_MaxFuelAmount;
        }

        public void Refuel(float i_AmountToAdd, eFuelType i_FuelType)
        {
            if (i_FuelType != m_FuelType)
            {
                throw new ArgumentException($"Incorrect fuel type. Expected {m_FuelType}, but got {i_FuelType}.");
            }

            if (i_AmountToAdd < 0)
            {
                throw new ArgumentException("Cannot add a negative amount of fuel.");
            }

            if (m_CurrentFuelAmount + i_AmountToAdd <= m_MaxFuelAmount)
            {
                m_CurrentFuelAmount += i_AmountToAdd;
            }
            else
            {
                throw new ValueRangeException(0, m_MaxFuelAmount - m_CurrentFuelAmount, "Fuel tank overflow.");
            }
        }

        public float CurrentFuelAmount
        {
            get { return m_CurrentFuelAmount; }
            set { m_CurrentFuelAmount = value; } // נדרש כדי לאתחל את הרכב מהקובץ
        }

        public float MaxFuelAmount { get { return m_MaxFuelAmount; } }
        public eFuelType FuelType { get { return m_FuelType; } }
    }
}
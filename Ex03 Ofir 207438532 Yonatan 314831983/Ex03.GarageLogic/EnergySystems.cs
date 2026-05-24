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
                throw new ArgumentException("Incorrect fuel type for this vehicle.");
            }

            if (m_CurrentFuelAmount + i_AmountToAdd <= m_MaxFuelAmount && i_AmountToAdd >= 0)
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
            set { m_CurrentFuelAmount = value; }
        }
        public float MaxFuelAmount { get { return m_MaxFuelAmount; } }
        public eFuelType FuelType { get { return m_FuelType; } }
    }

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
            if (m_RemainingBatteryHours + i_HoursToCharge <= m_MaxBatteryHours && i_HoursToCharge >= 0)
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
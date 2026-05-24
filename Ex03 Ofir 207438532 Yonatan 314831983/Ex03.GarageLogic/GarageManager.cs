using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class GarageRecord
    {
        private string m_OwnerName;
        private string m_OwnerPhone;
        private eVehicleStatus m_Status;
        private Vehicle m_Vehicle;

        public GarageRecord(string i_OwnerName, string i_OwnerPhone, Vehicle i_Vehicle)
        {
            m_OwnerName = i_OwnerName;
            m_OwnerPhone = i_OwnerPhone;
            m_Vehicle = i_Vehicle;
            m_Status = eVehicleStatus.InRepair;
        }

        public eVehicleStatus Status { get { return m_Status; } set { m_Status = value; } }
        public Vehicle Vehicle { get { return m_Vehicle; } }
        public string OwnerName { get { return m_OwnerName; } }
        public string OwnerPhone { get { return m_OwnerPhone; } }
    }

    public class GarageManager
    {
        private Dictionary<string, GarageRecord> m_Records;

        public GarageManager()
        {
            m_Records = new Dictionary<string, GarageRecord>();
        }

        public Dictionary<string, GarageRecord> Records { get { return m_Records; } }

        public bool IsVehicleInGarage(string i_LicenseNumber)
        {
            bool exists = m_Records.ContainsKey(i_LicenseNumber);
            return exists;
        }

        public void ChangeVehicleStatus(string i_LicenseNumber, eVehicleStatus i_NewStatus)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found in garage.");
            }
            m_Records[i_LicenseNumber].Status = i_NewStatus;
        }

        public void AddNewVehicleRecord(string i_OwnerName, string i_OwnerPhone, Vehicle i_Vehicle)
        {
            m_Records.Add(i_Vehicle.LicenseNumber, new GarageRecord(i_OwnerName, i_OwnerPhone, i_Vehicle));
        }

        public List<string> GetLicenseNumbers(eVehicleStatus? i_FilterStatus)
        {
            List<string> result = new List<string>();
            foreach (KeyValuePair<string, GarageRecord> entry in m_Records)
            {
                if (i_FilterStatus == null || entry.Value.Status == i_FilterStatus.Value)
                {
                    result.Add(entry.Key);
                }
            }
            return result;
        }

        public void InflateVehicleWheelsToMax(string i_LicenseNumber)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found.");
            }
            m_Records[i_LicenseNumber].Vehicle.InflateWheelsToMax();
        }

        public void RefuelVehicle(string i_LicenseNumber, eFuelType i_FuelType, float i_Amount)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found.");
            }

            Vehicle vehicle = m_Records[i_LicenseNumber].Vehicle;
            if (vehicle is FuelCar) { ((FuelCar)vehicle).Fuel.Refuel(i_Amount, i_FuelType); }
            else if (vehicle is FuelMotorcycle) { ((FuelMotorcycle)vehicle).Fuel.Refuel(i_Amount, i_FuelType); }
            else if (vehicle is Truck) { ((Truck)vehicle).Fuel.Refuel(i_Amount, i_FuelType); }
            else { throw new ArgumentException("Vehicle is not a fuel-based vehicle."); }
        }

        public void ChargeVehicle(string i_LicenseNumber, float i_Minutes)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found.");
            }

            Vehicle vehicle = m_Records[i_LicenseNumber].Vehicle;
            float hours = i_Minutes / 60f;

            if (vehicle is ElectricCar) { ((ElectricCar)vehicle).Electric.ChargeBattery(hours); }
            else if (vehicle is ElectricMotorcycle) { ((ElectricMotorcycle)vehicle).Electric.ChargeBattery(hours); }
            else { throw new ArgumentException("Vehicle is not electric."); }
        }
    }
}
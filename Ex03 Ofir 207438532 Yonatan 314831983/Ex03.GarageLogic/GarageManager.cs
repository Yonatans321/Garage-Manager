using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class GarageManager
    {
        private Dictionary<string, GarageRecord> m_Records;

        public GarageManager()
        {
            m_Records = new Dictionary<string, GarageRecord>();
        }

        public Dictionary<string, GarageRecord> Records
        {
            get
            {
                return m_Records;
            }
        }

        public bool IsVehicleInGarage(string i_LicenseNumber)
        {
            return m_Records.ContainsKey(i_LicenseNumber);
        }

        public GarageRecord GetGarageRecord(string i_LicenseNumber)
        {
            GarageRecord record = null;

            if (m_Records.ContainsKey(i_LicenseNumber))
            {
                record = m_Records[i_LicenseNumber];
            }

            return record;
        }

        public void ChangeVehicleStatus(string i_LicenseNumber, eVehicleStatus i_NewStatus)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found in garage"); 
            }

            m_Records[i_LicenseNumber].Status = i_NewStatus;
        }

        public void AddNewVehicleRecord(string i_OwnerName, string i_OwnerPhone, Vehicle i_Vehicle)
        {
            m_Records.Add(i_Vehicle.LicenseNumber, new GarageRecord(i_OwnerName, i_OwnerPhone, i_Vehicle));
        }

        public List<string> GetAllLicenseNumbers()
        {
            List<string> allLicenseNumbers = new List<string>();

            foreach (string licenseNumber in m_Records.Keys)
            {
                allLicenseNumbers.Add(licenseNumber);
            }

            return allLicenseNumbers;
        }

        public List<string> GetLicenseNumbersByStatus(eVehicleStatus i_FilterStatus)
        {
            List<string> filteredLicenseNumbers = new List<string>();

            foreach (KeyValuePair<string, GarageRecord> entry in m_Records)
            {
                if (entry.Value.Status == i_FilterStatus)
                {
                    filteredLicenseNumbers.Add(entry.Key);
                }
            }

            return filteredLicenseNumbers;
        }

        public void InflateVehicleWheelsToMax(string i_LicenseNumber)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found in garage"); 
            }

            m_Records[i_LicenseNumber].Vehicle.InflateWheelsToMax();
        }

        public void RefuelVehicle(string i_LicenseNumber, eFuelType i_FuelType, float i_AmountOfFuel)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found in garage"); 
            }
           
            m_Records[i_LicenseNumber].Vehicle.Refuel(i_AmountOfFuel, i_FuelType);
        }

        public void ChargeVehicle(string i_LicenseNumber, float i_MinutesToCharge)
        {
            if (!IsVehicleInGarage(i_LicenseNumber))
            {
                throw new ArgumentException("Vehicle not found in garage");
            }

            float hoursToCharge = i_MinutesToCharge / 60f;
            m_Records[i_LicenseNumber].Vehicle.Charge(hoursToCharge);
        }
    }
}
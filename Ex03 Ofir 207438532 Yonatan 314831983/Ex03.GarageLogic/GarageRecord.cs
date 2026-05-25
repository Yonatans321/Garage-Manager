using System;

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

        public eVehicleStatus Status
        {
            get
            {
                return m_Status;
            }
            set
            {
                m_Status = value;
            }
        }

        public Vehicle Vehicle
        {
            get
            {
                return m_Vehicle;
            }
        }

        public string OwnerName
        {
            get
            {
                return m_OwnerName;
            }
        }
        public string OwnerPhone
        {
            get
            {
                return m_OwnerPhone;
            }
        }
    }
}
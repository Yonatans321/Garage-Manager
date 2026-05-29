using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public abstract class Motorcycle : Vehicle
    {
        protected eLicenseType m_LicenseType;
        protected int m_EngineVolume;

        public Motorcycle(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
        }

        public override List<string> GetAdditionalPropertyKeys()
        {
            List<string> keys = new List<string>();

            keys.Add("LicenseType");
            keys.Add("EngineVolume");

            return keys;
        }

        public override List<VehiclePropertyPrompt> GetAdditionalPropertyPrompts()
        {
            List<VehiclePropertyPrompt> prompts = new List<VehiclePropertyPrompt>();

            prompts.Add(new VehiclePropertyPrompt("LicenseType", "Enter license type (A, A2, B1, AB): "));
            prompts.Add(new VehiclePropertyPrompt("EngineVolume", "Enter engine total volume (cc): "));

            return prompts;
        }

        protected void setMotorcycleProperties(Dictionary<string, string> i_Properties)
        {
            m_LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), i_Properties["LicenseType"]);
            m_EngineVolume = int.Parse(i_Properties["EngineVolume"]);
        }

        protected void addMotorcycleWheels(Dictionary<string, string> i_Properties)
        {
            for (int i = 1; i <= 2; i++)
            {
                m_Wheels.Add(new Wheel(
                    i_Properties["WheelManufacturer"],
                    float.Parse(i_Properties["WheelPressure"]),
                    30f));
            }
        }

        protected List<string> getMotorcycleDetailLines()
        {
            List<string> lines = new List<string>();

            lines.Add(string.Format("License Type: {0}", m_LicenseType));
            lines.Add(string.Format("Engine Volume: {0} cc", m_EngineVolume));

            return lines;
        }

        public eLicenseType License
        {
            get
            {
                return m_LicenseType;
            }
        }

        public int EngineVolume
        {
            get
            {
                return m_EngineVolume;
            }
        }
    }
}

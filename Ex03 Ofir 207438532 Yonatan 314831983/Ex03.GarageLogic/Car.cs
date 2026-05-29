using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public abstract class Car : Vehicle
    {
        protected eCarColor m_Color;
        protected int m_DoorsCount;

        public Car(string i_LicenseNumber, string i_ModelName)
            : base(i_LicenseNumber, i_ModelName)
        {
        }

        public override List<string> GetAdditionalPropertyKeys()
        {
            List<string> keys = new List<string>();

            keys.Add("Color");
            keys.Add("DoorsCount");

            return keys;
        }

        public override List<VehiclePropertyPrompt> GetAdditionalPropertyPrompts()
        {
            List<VehiclePropertyPrompt> prompts = new List<VehiclePropertyPrompt>();

            prompts.Add(new VehiclePropertyPrompt("Color", "Enter color (Red, Yellow, Black, Silver): "));
            prompts.Add(new VehiclePropertyPrompt("DoorsCount", "Enter total number of doors: "));

            return prompts;
        }

        protected void setCarProperties(Dictionary<string, string> i_Properties)
        {
            m_Color = (eCarColor)Enum.Parse(typeof(eCarColor), i_Properties["Color"]);
            m_DoorsCount = int.Parse(i_Properties["DoorsCount"]);

            if (m_DoorsCount != 2 && m_DoorsCount != 3 && m_DoorsCount != 4 && m_DoorsCount != 5)
            {
                throw new ArgumentException("Invalid number of doors");
            }
        }

        protected void addCarWheels(Dictionary<string, string> i_Properties)
        {
            for (int i = 1; i <= 5; i++)
            {
                m_Wheels.Add(new Wheel(
                    i_Properties["WheelManufacturer"],
                    float.Parse(i_Properties["WheelPressure"]),
                    31f));
            }
        }

        protected List<string> getCarDetailLines()
        {
            List<string> lines = new List<string>();

            lines.Add(string.Format("Car Color: {0}", m_Color));
            lines.Add(string.Format("Doors Count: {0}", m_DoorsCount));

            return lines;
        }

        public eCarColor Color
        {
            get
            {
                return m_Color;
            }
        }

        public int DoorsCount
        {
            get
            {
                return m_DoorsCount;
            }
        }
    }
}

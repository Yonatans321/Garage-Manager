using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public abstract class Car : Vehicle
    {

        protected eCarColor m_Color;
        protected eNumOfDoors m_DoorsCount;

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

        protected void SetCarProperties(Dictionary<string, string> i_Properties)
        {
            m_Color = (eCarColor)Enum.Parse(typeof(eCarColor), i_Properties["Color"], true);
            m_DoorsCount = (eNumOfDoors)Enum.Parse(typeof(eNumOfDoors), i_Properties["DoorsCount"]);

            if (m_DoorsCount < eNumOfDoors.Two || m_DoorsCount > eNumOfDoors.Five)
            {
                throw new ArgumentException("Invalid number of doors");
            }
        }

        protected void AddCarWheels(Dictionary<string, string> i_Properties)
        {
            for (int i = 1; i <= 5; i++)
            {
                m_Wheels.Add(new Wheel(
                    i_Properties["WheelManufacturer"],
                    float.Parse(i_Properties["WheelPressure"]),
                    31f));
            }
        }

        protected List<string> GetCarDetailLines()
        {
            List<string> lines = new List<string>();

            lines.Add(string.Format("Car Color: {0}", m_Color));
            lines.Add(string.Format("Doors Count: {0}", m_DoorsCount));

            return lines;
        }

    }
}

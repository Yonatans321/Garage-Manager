using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    // === CARS ===
    public class FuelCar : Vehicle
    {
        private eCarColor m_Color;
        private int m_DoorsCount;
        private FuelSystem m_FuelSystem;

        public FuelCar(string i_ModelName, string i_LicenseNumber) : base(i_ModelName, i_LicenseNumber)
        {
            m_FuelSystem = new FuelSystem(eFuelType.Octan95, 51f);
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            m_Color = (eCarColor)Enum.Parse(typeof(eCarColor), i_Properties["Color"]);
            m_DoorsCount = int.Parse(i_Properties["DoorsCount"]);
            m_FuelSystem.CurrentFuelAmount = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100;

            for (int i = 0; i < 5; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 31f));
            }
        }

        public FuelSystem Fuel { get { return m_FuelSystem; } }
        public eCarColor Color { get { return m_Color; } }
        public int DoorsCount { get { return m_DoorsCount; } }
    }

    public class ElectricCar : Vehicle
    {
        private eCarColor m_Color;
        private int m_DoorsCount;
        private ElectricSystem m_ElectricSystem;

        public ElectricCar(string i_ModelName, string i_LicenseNumber) : base(i_ModelName, i_LicenseNumber)
        {
            m_ElectricSystem = new ElectricSystem(4.6f);
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            m_Color = (eCarColor)Enum.Parse(typeof(eCarColor), i_Properties["Color"]);
            m_DoorsCount = int.Parse(i_Properties["DoorsCount"]);
            m_ElectricSystem.RemainingBatteryHours = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_ElectricSystem.RemainingBatteryHours / m_ElectricSystem.MaxBatteryHours) * 100;

            for (int i = 0; i < 5; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 31f));
            }
        }

        public ElectricSystem Electric { get { return m_ElectricSystem; } }
        public eCarColor Color { get { return m_Color; } }
        public int DoorsCount { get { return m_DoorsCount; } }
    }

    // === MOTORCYCLES ===
    public class FuelMotorcycle : Vehicle
    {
        private eLicenseType m_LicenseType;
        private int m_EngineVolume;
        private FuelSystem m_FuelSystem;

        public FuelMotorcycle(string i_ModelName, string i_LicenseNumber) : base(i_ModelName, i_LicenseNumber)
        {
            m_FuelSystem = new FuelSystem(eFuelType.Octan98, 5.6f);
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            m_LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), i_Properties["LicenseType"]);
            m_EngineVolume = int.Parse(i_Properties["EngineVolume"]);
            m_FuelSystem.CurrentFuelAmount = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100;

            for (int i = 0; i < 2; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 30f));
            }
        }

        public FuelSystem Fuel { get { return m_FuelSystem; } }
        public eLicenseType License { get { return m_LicenseType; } }
        public int EngineVolume { get { return m_EngineVolume; } }
    }

    public class ElectricMotorcycle : Vehicle
    {
        private eLicenseType m_LicenseType;
        private int m_EngineVolume;
        private ElectricSystem m_ElectricSystem;

        public ElectricMotorcycle(string i_ModelName, string i_LicenseNumber) : base(i_ModelName, i_LicenseNumber)
        {
            m_ElectricSystem = new ElectricSystem(3.0f);
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            m_LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), i_Properties["LicenseType"]);
            m_EngineVolume = int.Parse(i_Properties["EngineVolume"]);
            m_ElectricSystem.RemainingBatteryHours = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_ElectricSystem.RemainingBatteryHours / m_ElectricSystem.MaxBatteryHours) * 100;

            for (int i = 0; i < 2; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 30f));
            }
        }

        public ElectricSystem Electric { get { return m_ElectricSystem; } }
        public eLicenseType License { get { return m_LicenseType; } }
        public int EngineVolume { get { return m_EngineVolume; } }
    }

    // === TRUCK ===
    public class Truck : Vehicle
    {
        private bool m_IsCooledCargo;
        private float m_CargoVolume;
        private FuelSystem m_FuelSystem;

        public Truck(string i_ModelName, string i_LicenseNumber) : base(i_ModelName, i_LicenseNumber)
        {
            m_FuelSystem = new FuelSystem(eFuelType.Soler, 125f);
        }

        public override void SetSpecificProperties(Dictionary<string, string> i_Properties)
        {
            m_IsCooledCargo = bool.Parse(i_Properties["IsCooledCargo"]);
            m_CargoVolume = float.Parse(i_Properties["CargoVolume"]);
            m_FuelSystem.CurrentFuelAmount = float.Parse(i_Properties["CurrentEnergy"]);
            m_EnergyPercentageRemaining = (m_FuelSystem.CurrentFuelAmount / m_FuelSystem.MaxFuelAmount) * 100;

            for (int i = 0; i < 14; i++)
            {
                m_Wheels.Add(new Wheel(i_Properties["WheelManufacturer"], float.Parse(i_Properties["WheelPressure"]), 28f));
            }
        }

        public FuelSystem Fuel { get { return m_FuelSystem; } }
        public bool IsCooledCargo { get { return m_IsCooledCargo; } }
        public float CargoVolume { get { return m_CargoVolume; } }
    }
}
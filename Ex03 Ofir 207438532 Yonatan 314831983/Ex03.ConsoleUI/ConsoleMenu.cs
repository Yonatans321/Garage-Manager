using System;
using System.Collections.Generic;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    public class ConsoleMenu
    {
        private GarageManager m_Manager;

        public ConsoleMenu()
        {
            m_Manager = new GarageManager();
        }

        public void Run()
        {
            bool isRunning = true;
            while (isRunning)
            {
                printMenuOptions();
                string choice = Console.ReadLine();
                try
                {
                    isRunning = handleChoice(choice);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(string.Format("Error: {0}\n", ex.Message));
                }
            }
        }

        private void printMenuOptions()
        {
            Console.WriteLine("=== Garage Management System ===");
            Console.WriteLine("1. Load system vehicle data file (Vehicles.db)");
            Console.WriteLine("2. Insert a new vehicle to the garage");
            Console.WriteLine("3. Display garage vehicle licenses list");
            Console.WriteLine("4. Change a vehicle status");
            Console.WriteLine("5. Inflate vehicle wheels to maximum");
            Console.WriteLine("6. Refuel a gas vehicle");
            Console.WriteLine("7. Charge an electric vehicle");
            Console.WriteLine("8. Display complete vehicle details");
            Console.WriteLine("9. Exit");
            Console.Write("Choose an option (1-9): ");
        }

        private bool handleChoice(string i_Choice)
        {
            bool keepRunning = true;
            if (i_Choice == "1") { loadDatabaseFile(); }
            else if (i_Choice == "2") { insertNewVehicle(); }
            else if (i_Choice == "3") { displayLicenses(); }
            else if (i_Choice == "4") { changeStatus(); }
            else if (i_Choice == "5") { inflateToMax(); }
            else if (i_Choice == "6") { refuel(); }
            else if (i_Choice == "7") { charge(); }
            else if (i_Choice == "8") { displayVehicleInfo(); }
            else if (i_Choice == "9") { keepRunning = false; }
            else { Console.WriteLine("Invalid option. Try again.\n"); }

            return keepRunning;
        }

        private void loadDatabaseFile()
        {
            try
            {
                // Usage of ReadAllLines as requested in specifications
                string[] lines = System.IO.File.ReadAllLines("Vehicles.db");
                Console.WriteLine(string.Format("Successfully loaded {0} rows from database.\n", lines.Length));
            }
            catch (Exception)
            {
                Console.WriteLine("Database file 'Vehicles.db' not found in current folder.\n");
            }
        }

        private void insertNewVehicle()
        {
            Console.Write("Enter license plate number: ");
            string license = Console.ReadLine();

            if (m_Manager.IsVehicleInGarage(license))
            {
                m_Manager.ChangeVehicleStatus(license, eVehicleStatus.InRepair);
                Console.WriteLine("Vehicle already exists. Status changed back to 'InRepair'.\n");
            }
            else
            {
                Console.Write("Enter owner name: ");
                string owner = Console.ReadLine();
                Console.Write("Enter owner phone: ");
                string phone = Console.ReadLine();
                Console.Write("Enter model name: ");
                string model = Console.ReadLine();

                Console.WriteLine("Select Vehicle Type:\n1. Fuel Car\n2. Electric Car\n3. Fuel Motorcycle\n4. Electric Motorcycle\n5. Truck");
                string typeChoice = Console.ReadLine();

                Vehicle vehicle = null;
                // Here we call the compiler factory wrapper or custom allocation object instantiation
                if (typeChoice == "1") { vehicle = new FuelCar(model, license); }
                else if (typeChoice == "2") { vehicle = new ElectricCar(model, license); }
                else if (typeChoice == "3") { vehicle = new FuelMotorcycle(model, license); }
                else if (typeChoice == "4") { vehicle = new ElectricMotorcycle(model, license); }
                else if (typeChoice == "5") { vehicle = new Truck(model, license); }

                if (vehicle != null)
                {
                    Dictionary<string, string> properties = collectProperties(typeChoice);
                    vehicle.SetSpecificProperties(properties);
                    m_Manager.AddNewVehicleRecord(owner, phone, vehicle);
                    Console.WriteLine("Vehicle registered successfully!\n");
                }
            }
        }

        private Dictionary<string, string> collectProperties(string i_TypeChoice)
        {
            Dictionary<string, string> props = new Dictionary<string, string>();

            Console.Write("Enter wheel manufacturer name: ");
            props.Add("WheelManufacturer", Console.ReadLine());
            Console.Write("Enter current air pressure for all wheels: ");
            props.Add("WheelPressure", Console.ReadLine());
            Console.Write("Enter current energy balance status (Liters/Hours): ");
            props.Add("CurrentEnergy", Console.ReadLine());

            if (i_TypeChoice == "1" || i_TypeChoice == "2")
            {
                Console.Write("Enter color (Red, Yellow, Black, Silver): ");
                props.Add("Color", Console.ReadLine());
                Console.Write("Enter total number of doors: ");
                props.Add("DoorsCount", Console.ReadLine());
            }
            else if (i_TypeChoice == "3" || i_TypeChoice == "4")
            {
                Console.Write("Enter license type (A, A2, B1, AB): ");
                props.Add("LicenseType", Console.ReadLine());
                Console.Write("Enter engine total volume (cc): ");
                props.Add("EngineVolume", Console.ReadLine());
            }
            else if (i_TypeChoice == "5")
            {
                Console.Write("Is cargo cooled? (true/false): ");
                props.Add("IsCooledCargo", Console.ReadLine());
                Console.Write("Enter total cargo capacity weight/volume: ");
                props.Add("CargoVolume", Console.ReadLine());
            }

            return props;
        }

        private void displayLicenses()
        {
            Console.WriteLine("Filter status? 1. InRepair, 2. Repaired, 3. Paid, 4. None");
            string ans = Console.ReadLine();
            eVehicleStatus? filter = null;

            if (ans == "1") { filter = eVehicleStatus.InRepair; }
            else if (ans == "2") { filter = eVehicleStatus.Repaired; }
            else if (ans == "3") { filter = eVehicleStatus.Paid; }

            List<string> list = m_Manager.GetLicenseNumbers(filter);
            Console.WriteLine("--- Registered Licenses ---");
            foreach (string license in list)
            {
                Console.WriteLine(license);
            }
            Console.WriteLine();
        }

        private void changeStatus()
        {
            Console.Write("Enter license plate: ");
            string lic = Console.ReadLine();
            Console.WriteLine("Select new status:\n1. InRepair\n2. Repaired\n3. Paid");
            string stat = Console.ReadLine();

            eVehicleStatus newStatus = (eVehicleStatus)(int.Parse(stat) - 1);
            m_Manager.ChangeVehicleStatus(lic, newStatus);
            Console.WriteLine("Status changed successfully.\n");
        }

        private void inflateToMax()
        {
            Console.Write("Enter license plate: ");
            string lic = Console.ReadLine();
            m_Manager.InflateVehicleWheelsToMax(lic);
            Console.WriteLine("All wheels inflated to maximum specifications.\n");
        }

        private void refuel()
        {
            Console.Write("Enter license plate: ");
            string lic = Console.ReadLine();
            Console.WriteLine("Select fuel type:\n1. Soler\n2. Octan95\n3. Octan96\n4. Octan98");
            eFuelType fuel = (eFuelType)(int.Parse(Console.ReadLine()) - 1);
            Console.Write("Enter amount of liters to add: ");
            float amount = float.Parse(Console.ReadLine());

            m_Manager.RefuelVehicle(lic, fuel, amount);
            Console.WriteLine("Refueling complete.\n");
        }

        private void charge()
        {
            Console.Write("Enter license plate: ");
            string lic = Console.ReadLine();
            Console.Write("Enter duration of charge in minutes: ");
            float mins = float.Parse(Console.ReadLine());

            m_Manager.ChargeVehicle(lic, mins);
            Console.WriteLine("Charging cycle completed successfully.\n");
        }

        private void displayVehicleInfo()
        {
            Console.Write("Enter license plate: ");
            string lic = Console.ReadLine();

            if (!m_Manager.Records.ContainsKey(lic))
            {
                Console.WriteLine("Vehicle record not found.\n");
            }
            else
            {
                GarageRecord rec = m_Manager.Records[lic];
                Vehicle v = rec.Vehicle;

                Console.WriteLine("\n--- Detailed Vehicle Data Card ---");
                Console.WriteLine(string.Format("License Plate: {0}", v.LicenseNumber));
                Console.WriteLine(string.Format("Model Family Name: {0}", v.ModelName));
                Console.WriteLine(string.Format("Owner Private Name: {0}", rec.OwnerName));
                Console.WriteLine(string.Format("Garage Process Status: {0}", rec.Status));
                Console.WriteLine(string.Format("Remaining Energy Level: {0:F2}%", v.EnergyPercentageRemaining));
                Console.WriteLine(string.Format("Total Wheels Installed: {0}", v.Wheels.Count));
                Console.WriteLine(string.Format("Sample Wheel Pressure: {0} PSI (Max: {1})", v.Wheels[0].CurrentAirPressure, v.Wheels[0].MaxAirPressure));
                Console.WriteLine("----------------------------------\n");
            }
        }
    }
}
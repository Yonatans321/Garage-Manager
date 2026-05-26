using Ex03.GarageLogic;
using System;
using System.Collections.Generic;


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
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void printMenuOptions()
        {
            Console.WriteLine("Garage Management System");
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
            if (i_Choice == "1")
            {
                loadDatabaseFile();
            }
            else if (i_Choice == "2")
            {
                insertNewVehicle();
            }
            else if (i_Choice == "3")
            {
                displayLicenses();
            }
            else if (i_Choice == "4")
            {
                changeStatus();
            }
            else if (i_Choice == "5")
            {
                inflateToMax();
            }
            else if (i_Choice == "6")
            {
                refuel();
            }
            else if (i_Choice == "7")
            {
                charge();
            }
            else if (i_Choice == "8")
            {
                displayVehicleInfo();
            }
            else if (i_Choice == "9")
            {
                keepRunning = false;
            }
            else { Console.WriteLine("Invalid option Try again"); }

            return keepRunning;
        }

        private void loadDatabaseFile()
        {
            try
            {
                DatabaseLoader.LoadVehiclesFromFile("VehiclesDB.txt", m_Manager);
                Console.WriteLine("Database Successfully loaded");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void insertNewVehicle()
        {
            Console.Write("Enter license plate number: ");
            string licensePlateNumber = Console.ReadLine();

            if (m_Manager.IsVehicleInGarage(licensePlateNumber))
            {
                m_Manager.ChangeVehicleStatus(licensePlateNumber, eVehicleStatus.InRepair);
                Console.WriteLine("Vehicle already exists");
            }
            else
            {
                Console.Write("Enter owner name: ");
                string ownerName = Console.ReadLine();

                Console.Write("Enter owner phone: ");
                string phoneOfOwner = Console.ReadLine();

                Console.Write("Enter model name: ");
                string modelOfVehicle = Console.ReadLine();

                Console.WriteLine("Select Vehicle Type:\n1. Fuel Car\n2. Electric Car\n3. Fuel Motorcycle\n4. Electric Motorcycle\n5. Truck");
                string typeChoice = Console.ReadLine();

                string vehicleTypeString = string.Empty;

                if (typeChoice == "1")
                {
                    vehicleTypeString = "FuelCar";
                }
                else if (typeChoice == "2")
                {
                    vehicleTypeString = "ElectricCar";
                }
                else if (typeChoice == "3")
                {
                    vehicleTypeString = "FuelMotorcycle";
                }
                else if (typeChoice == "4")
                {
                    vehicleTypeString = "ElectricMotorcycle";
                }
                else if (typeChoice == "5")
                {
                    vehicleTypeString = "FuelTruck";
                }

                Vehicle vehicle = VehicleCreator.CreateVehicle(vehicleTypeString, licensePlateNumber, modelOfVehicle);

                if (vehicle != null)
                {
                    Dictionary<string, string> properties = collectProperties(typeChoice);
                    vehicle.SetSpecificProperties(properties);
                    m_Manager.AddNewVehicleRecord(ownerName, phoneOfOwner, vehicle);

                    Console.WriteLine("Vehicle registered successfully");
                }
                else
                {
                    Console.WriteLine("Invalid vehicle type selected");
                }
            }
        }

        private Dictionary<string, string> collectProperties(string i_TypeChoice)
        {
            Dictionary<string, string> vehicleInfo = new Dictionary<string, string>();

            Console.Write("Enter wheel manufacturer name: ");
            vehicleInfo.Add("WheelManufacturer", Console.ReadLine());

            Console.Write("Enter current air pressure for all wheels: ");
            vehicleInfo.Add("WheelPressure", Console.ReadLine());

            Console.Write("Enter current energy balance status (Liters/Hours): ");
            vehicleInfo.Add("CurrentEnergy", Console.ReadLine());

            if (i_TypeChoice == "1" || i_TypeChoice == "2")
            {
                Console.Write("Enter color (Red, Yellow, Black, Silver): ");
                vehicleInfo.Add("Color", Console.ReadLine());

                Console.Write("Enter total number of doors: ");
                vehicleInfo.Add("DoorsCount", Console.ReadLine());
            }
            else if (i_TypeChoice == "3" || i_TypeChoice == "4")
            {
                Console.Write("Enter license type (A, A2, B1, AB): ");
                vehicleInfo.Add("LicenseType", Console.ReadLine());

                Console.Write("Enter engine total volume (cc): ");
                vehicleInfo.Add("EngineVolume", Console.ReadLine());
            }
            else if (i_TypeChoice == "5")
            {
                Console.Write("Is cargo cooled? (true/false): ");
                vehicleInfo.Add("IsCooledCargo", Console.ReadLine());

                Console.Write("Enter total cargo capacity volume: ");
                vehicleInfo.Add("CargoVolume", Console.ReadLine());
            }

            return vehicleInfo;
        }

        private void displayLicenses()
        {
            Console.WriteLine("Filter status? 1. InRepair, 2. Repaired, 3. Paid, 4. None");
            string answerFromUser = Console.ReadLine();

            List<string> listOfLicensePlates;

            if (answerFromUser == "1")
            {
                listOfLicensePlates = m_Manager.GetLicenseNumbersByStatus(eVehicleStatus.InRepair);
            }
            else if (answerFromUser == "2")
            {
                listOfLicensePlates = m_Manager.GetLicenseNumbersByStatus(eVehicleStatus.Repaired);
            }
            else if (answerFromUser == "3")
            {
                listOfLicensePlates = m_Manager.GetLicenseNumbersByStatus(eVehicleStatus.Paid);
            }
            else
            {
                listOfLicensePlates = m_Manager.GetAllLicenseNumbers();
            }

            Console.WriteLine("Registered Licenses");

            foreach (string license in listOfLicensePlates)
            {
                Console.WriteLine(license);
            }
            Console.WriteLine();
        }

        private void changeStatus()
        {
            Console.Write("Enter license plate: ");
            string licensePlateNumber = Console.ReadLine();

            Console.WriteLine("DEBUG: Keys in system: " + string.Join(", ", m_Manager.Records.Keys));

            Console.WriteLine("Select new status:\n1. InRepair\n2. Repaired\n3. Paid");
            string statusChoiceFromUser = Console.ReadLine();

            eVehicleStatus newVehicleStatus = eVehicleStatus.InRepair;

            if (statusChoiceFromUser == "1")
            {
                newVehicleStatus = eVehicleStatus.InRepair;
            }
            else if (statusChoiceFromUser == "2")
            {
                newVehicleStatus = eVehicleStatus.Repaired;
            }
            else if (statusChoiceFromUser == "3")
            {
                newVehicleStatus = eVehicleStatus.Paid;
            }
            else
            {
                Console.WriteLine("Invalid status choice");
                return;
            }
            m_Manager.ChangeVehicleStatus(licensePlateNumber, newVehicleStatus);
            Console.WriteLine("Status changed successfully");
        }

        private void inflateToMax()
        {
            Console.Write("Enter license plate: ");
            string licensePlateNumber = Console.ReadLine();

            m_Manager.InflateVehicleWheelsToMax(licensePlateNumber);

            Console.WriteLine("All wheels inflated to maximum specifications");
        }

        private void refuel()
        {
            Console.Write("Enter license plate: ");
            string licensePlateNumber = Console.ReadLine();

            Console.WriteLine("Select fuel type:\n1. Soler\n2. Octan95\n3. Octan96\n4. Octan98");
            string fuelChoiceFromUser = Console.ReadLine();

            eFuelType selectedFuelType = eFuelType.Soler;

            if (fuelChoiceFromUser == "1")
            {
                selectedFuelType = eFuelType.Soler;
            }
            else if (fuelChoiceFromUser == "2")
            {
                selectedFuelType = eFuelType.Octan95;
            }
            else if (fuelChoiceFromUser == "3")
            {
                selectedFuelType = eFuelType.Octan96;
            }
            else if (fuelChoiceFromUser == "4")
            {
                selectedFuelType = eFuelType.Octan98;
            }
            else
            {
                Console.WriteLine("Invalid fuel type selection");
                return;
            }

            Console.Write("Enter amount of liters to add: ");
            string amountInput = Console.ReadLine();
            float amountOfLitersToAdd = float.Parse(amountInput);

            m_Manager.RefuelVehicle(licensePlateNumber, selectedFuelType, amountOfLitersToAdd);

            Console.WriteLine("Refueling complete");
        }

        private void charge()
        {
            Console.Write("Enter license plate: ");
            string licensePlateNumber = Console.ReadLine();

            Console.Write("Enter duration of charge in minutes: ");
            string minutesInput = Console.ReadLine();

            float chargeDurationInMinutes = float.Parse(minutesInput);

            m_Manager.ChargeVehicle(licensePlateNumber, chargeDurationInMinutes);

            Console.WriteLine("Charging cycle completed successfully");
        }

        private void displayVehicleInfo()
        {
            Console.Write("Enter license plate: ");
            string licensePlateNumber = Console.ReadLine();

            if (!m_Manager.Records.ContainsKey(licensePlateNumber))
            {
                Console.WriteLine("Vehicle record not found");
            }
            else
            {
                GarageRecord garageRecord = m_Manager.Records[licensePlateNumber];
                Vehicle vehicle = garageRecord.Vehicle;

                Console.WriteLine("Detailed Vehicle Data Card");
                Console.WriteLine($"License Plate: {vehicle.LicenseNumber}");
                Console.WriteLine($"Model Family Name: {vehicle.ModelName}");
                Console.WriteLine($"Owner Private Name: {garageRecord.OwnerName}");
                Console.WriteLine($"Garage Process Status: {garageRecord.Status}");
                Console.WriteLine($"Remaining Energy Level: {vehicle.EnergyPercentageRemaining:F2}%");
                Console.WriteLine($"Total Wheels Installed: {vehicle.Wheels.Count}");
                Console.WriteLine($"Sample Wheel Pressure: {vehicle.Wheels[0].CurrentAirPressure} PSI (Max: {vehicle.Wheels[0].MaxAirPressure})");
            }
        }
    }
}
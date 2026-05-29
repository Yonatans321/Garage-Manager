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
                string userChoice = Console.ReadLine();

                try
                {
                    isRunning = handleChoice(userChoice);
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
            else
            {
                Console.WriteLine("Invalid option. Try again.");
            }

            return keepRunning;
        }

        private void loadDatabaseFile()
        {
            try
            {
                DatabaseLoader.LoadVehiclesFromFile("VehiclesDB.txt", m_Manager);
                Console.WriteLine("Database loaded successfully");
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
                Console.WriteLine("Vehicle already exists in the garage");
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

            Console.Write("Enter energy percentage (0-100): ");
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

            Console.WriteLine("Charging complete");
        }

        private void displayVehicleInfo()
        {
            Console.Write("Enter license plate: ");
            string licensePlateNumber = Console.ReadLine();
            bool isVehicleFound = m_Manager.Records.ContainsKey(licensePlateNumber);

            if (isVehicleFound)
            {
                GarageRecord garageRecord = m_Manager.Records[licensePlateNumber];
                Vehicle vehicle = garageRecord.Vehicle;
                int wheelNumber = 1;

                Console.WriteLine("Vehicle Details");
                Console.WriteLine(string.Format("License Plate: {0}", vehicle.LicenseNumber));
                Console.WriteLine(string.Format("Model Name: {0}", vehicle.ModelName));
                Console.WriteLine(string.Format("Owner Name: {0}", garageRecord.OwnerName));
                Console.WriteLine(string.Format("Owner Phone: {0}", garageRecord.OwnerPhone));
                Console.WriteLine(string.Format("Garage Status: {0}", garageRecord.Status));
                Console.WriteLine(string.Format("Remaining Energy Level: {0:F2}%", vehicle.EnergyPercentageRemaining));

                Console.WriteLine("Wheels:");
                foreach (Wheel wheel in vehicle.Wheels)
                {
                    Console.WriteLine(
                        string.Format(
                            "  Wheel #{0}: Manufacturer={1}, CurrentPressure={2:F2}, MaxPressure={3:F2}",
                            wheelNumber,
                            wheel.ManufacturerName,
                            wheel.CurrentAirPressure,
                            wheel.MaxAirPressure));
                    wheelNumber++;
                }

                if (vehicle is FuelCar)
                {
                    FuelCar fuelCar = (FuelCar)vehicle;

                    Console.WriteLine(string.Format("Fuel Type: {0}", fuelCar.Fuel.FuelType));
                    Console.WriteLine(
                        string.Format(
                            "Fuel Status: {0:F2}/{1:F2} Liters",
                            fuelCar.Fuel.CurrentFuelAmount,
                            fuelCar.Fuel.MaxFuelAmount));
                    Console.WriteLine(string.Format("Car Color: {0}", fuelCar.Color));
                    Console.WriteLine(string.Format("Doors Count: {0}", fuelCar.DoorsCount));
                }
                else if (vehicle is ElectricCar)
                {
                    ElectricCar electricCar = (ElectricCar)vehicle;

                    Console.WriteLine(
                        string.Format(
                            "Battery Status: {0:F2}/{1:F2} Hours",
                            electricCar.Electric.RemainingBatteryHours,
                            electricCar.Electric.MaxBatteryHours));
                    Console.WriteLine(string.Format("Car Color: {0}", electricCar.Color));
                    Console.WriteLine(string.Format("Doors Count: {0}", electricCar.DoorsCount));
                }
                else if (vehicle is FuelMotorcycle)
                {
                    FuelMotorcycle fuelMotorcycle = (FuelMotorcycle)vehicle;

                    Console.WriteLine(string.Format("Fuel Type: {0}", fuelMotorcycle.Fuel.FuelType));
                    Console.WriteLine(
                        string.Format(
                            "Fuel Status: {0:F2}/{1:F2} Liters",
                            fuelMotorcycle.Fuel.CurrentFuelAmount,
                            fuelMotorcycle.Fuel.MaxFuelAmount));
                    Console.WriteLine(string.Format("License Type: {0}", fuelMotorcycle.License));
                    Console.WriteLine(string.Format("Engine Volume: {0} cc", fuelMotorcycle.EngineVolume));
                }
                else if (vehicle is ElectricMotorcycle)
                {
                    ElectricMotorcycle electricMotorcycle = (ElectricMotorcycle)vehicle;

                    Console.WriteLine(
                        string.Format(
                            "Battery Status: {0:F2}/{1:F2} Hours",
                            electricMotorcycle.Electric.RemainingBatteryHours,
                            electricMotorcycle.Electric.MaxBatteryHours));
                    Console.WriteLine(string.Format("License Type: {0}", electricMotorcycle.License));
                    Console.WriteLine(string.Format("Engine Volume: {0} cc", electricMotorcycle.EngineVolume));
                }
                else if (vehicle is FuelTruck)
                {
                    FuelTruck fuelTruck = (FuelTruck)vehicle;

                    Console.WriteLine(string.Format("Fuel Type: {0}", fuelTruck.Fuel.FuelType));
                    Console.WriteLine(
                        string.Format(
                            "Fuel Status: {0:F2}/{1:F2} Liters",
                            fuelTruck.Fuel.CurrentFuelAmount,
                            fuelTruck.Fuel.MaxFuelAmount));
                    Console.WriteLine(string.Format("Is Refrigerated Cargo: {0}", fuelTruck.IsRefrigerated));
                    Console.WriteLine(string.Format("Cargo Volume: {0:F2}", fuelTruck.CargoVolume));
                }
            }
            else
            {
                Console.WriteLine("Vehicle record not found");
            }
        }
    }
}
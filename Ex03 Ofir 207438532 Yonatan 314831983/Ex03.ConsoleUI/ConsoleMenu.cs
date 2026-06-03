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
                Console.WriteLine();

                try
                {
                    isRunning = handleChoice(userChoice);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Invalid input format");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.WriteLine();
               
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

                string vehicleTypeString = chooseVehicleType();

                Vehicle vehicle = VehicleCreator.CreateVehicle(vehicleTypeString, licensePlateNumber, modelOfVehicle);

                if (vehicle != null)
                {
                    Dictionary<string, string> properties = collectProperties(vehicle);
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

        private string chooseVehicleType()
        {
            List<string> supportedTypes = VehicleCreator.SupportedTypes;
            string vehicleTypeString = string.Empty;

            Console.WriteLine("Select Vehicle Type:");
            for (int i = 0; i < supportedTypes.Count; i++)
            {
                Console.WriteLine(string.Format("{0}. {1}", i + 1, supportedTypes[i]));
            }

            Console.Write("Your choice: ");
            string typeChoice = Console.ReadLine();

            if (int.TryParse(typeChoice, out int o_TypeIndex) && o_TypeIndex >= 1 && o_TypeIndex <= supportedTypes.Count)
            {
                vehicleTypeString = supportedTypes[o_TypeIndex - 1];
            }

            return vehicleTypeString;
        }

        private Dictionary<string, string> collectProperties(Vehicle i_Vehicle)
        {
            Dictionary<string, string> vehicleInfo = new Dictionary<string, string>();

            Console.Write("Enter wheel manufacturer name: ");
            vehicleInfo.Add("WheelManufacturer", Console.ReadLine());

            Console.Write("Enter current air pressure for all wheels: ");
            vehicleInfo.Add("WheelPressure", Console.ReadLine());

            Console.Write("Enter energy percentage (0-100): ");
            vehicleInfo.Add("CurrentEnergy", Console.ReadLine());

            foreach (VehiclePropertyPrompt propertyPrompt in i_Vehicle.GetAdditionalPropertyPrompts())
            {
                Console.Write(propertyPrompt.Prompt);
                vehicleInfo.Add(propertyPrompt.Key, Console.ReadLine());
            }

            return vehicleInfo;
        }

        private void displayLicenses()
        {
            Console.WriteLine("Filter status: 1. InRepair, 2. Repaired, 3. Paid, 4. None");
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

            Console.WriteLine("Select new status:");
            Console.WriteLine("1. InRepair");
            Console.WriteLine("2. Repaired");
            Console.WriteLine("3. Paid");
            string statusChoiceFromUser = Console.ReadLine();

            eVehicleStatus newVehicleStatus = eVehicleStatus.InRepair;
            bool isValidStatus = true;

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
                isValidStatus = false;
            }

            if (isValidStatus)
            {
                m_Manager.ChangeVehicleStatus(licensePlateNumber, newVehicleStatus);
                Console.WriteLine("Status changed successfully");
            }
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

            Console.WriteLine("Select fuel type:");
            Console.WriteLine("1. Soler");
            Console.WriteLine("2. Octan95");
            Console.WriteLine("3. Octan96");
            Console.WriteLine("4. Octan98");
            string fuelChoiceFromUser = Console.ReadLine();

            eFuelType selectedFuelType = eFuelType.Soler;
            bool isValidFuelChoice = true;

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
                isValidFuelChoice = false;
            }

            if (isValidFuelChoice)
            {
                Console.Write("Enter amount of liters to add: ");
                string amountInput = Console.ReadLine();
                float amountOfLitersToAdd = float.Parse(amountInput);

                m_Manager.RefuelVehicle(licensePlateNumber, selectedFuelType, amountOfLitersToAdd);

                Console.WriteLine("Refueling complete");
            }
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
            GarageRecord garageRecord = m_Manager.GetGarageRecord(licensePlateNumber);

            if (garageRecord != null)
            {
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

                foreach (string detailLine in vehicle.GetVehicleDetailsLines())
                {
                    Console.WriteLine(detailLine);
                }
            }
            else
            {
                Console.WriteLine("Vehicle record not found");
            }
        }
    }
}
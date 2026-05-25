using System;
using System.Collections.Generic;
using System.IO;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    public class DatabaseLoader
    {
        public static void LoadVehiclesFromFile(string i_FilePath, GarageManager i_GarageManager)
        {
            try
            {
                string[] lines = File.ReadAllLines(i_FilePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("*"))
                    {
                        break;
                    }

                    string[] data = line.Split(',');
                    string vehicleType = data[0];
                    string licensePlate = data[1];
                    string modelName = data[2];
                    string energyPercentage = data[3];
                    string wheelManufacturer = data[4];
                    string currAirPressure = data[5];
                    string ownerName = data[6];
                    string ownerPhone = data[7];

                    Vehicle newVehicle = VehicleCreator.CreateVehicle(vehicleType, licensePlate, modelName);

                    if (newVehicle != null)
                    {
                        Dictionary<string, string> properties = new Dictionary<string, string>();

                        properties.Add("CurrentEnergy", energyPercentage);
                        properties.Add("WheelManufacturer", wheelManufacturer);
                        properties.Add("WheelPressure", currAirPressure);

                        if (vehicleType == "FuelCar" || vehicleType == "ElectricCar")
                        {
                            properties.Add("Color", data[8]);
                            properties.Add("DoorsCount", data[9]);
                        }

                        else if (vehicleType == "FuelMotorcycle" || vehicleType == "ElectricMotorcycle")
                        {
                            properties.Add("LicenseType", data[8]);
                            properties.Add("EngineVolume", data[9]);
                        }

                        else if (vehicleType == "FuelTruck")
                        {
                            properties.Add("IsCooledCargo", data[8]);
                            properties.Add("CargoVolume", data[9]);
                        }

                        newVehicle.SetSpecificProperties(properties);
                        i_GarageManager.AddNewVehicleRecord(ownerName, ownerPhone, newVehicle);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading vehicles from file: " + ex.Message);
            }
        
        }
    }
}

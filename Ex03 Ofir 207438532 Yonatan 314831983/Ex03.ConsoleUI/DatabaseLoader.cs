using System;
using System.Collections.Generic;
using System.IO;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    public class DatabaseLoader
    {
        private const int k_FirstAdditionalFieldIndex = 8;

        public static void LoadVehiclesFromFile(string i_FilePath, GarageManager i_GarageManager)
        {
            string[] lines = File.ReadAllLines(i_FilePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (line.StartsWith("*"))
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
                    Dictionary<string, string> properties = buildPropertiesFromFileLine(newVehicle, data, energyPercentage, wheelManufacturer, currAirPressure);

                    newVehicle.SetSpecificProperties(properties);

                    if (i_GarageManager.IsVehicleInGarage(licensePlate))
                    {
                        i_GarageManager.ChangeVehicleStatus(licensePlate, eVehicleStatus.InRepair);
                    }
                    else
                    {
                        i_GarageManager.AddNewVehicleRecord(ownerName, ownerPhone, newVehicle);
                    }
                }
            }
        }

        private static Dictionary<string, string> buildPropertiesFromFileLine(
            Vehicle i_Vehicle,
            string[] i_Data,
            string i_EnergyPercentage,
            string i_WheelManufacturer,
            string i_CurrAirPressure)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>();

            properties.Add("CurrentEnergy", i_EnergyPercentage);
            properties.Add("WheelManufacturer", i_WheelManufacturer);
            properties.Add("WheelPressure", i_CurrAirPressure);

            List<string> additionalKeys = i_Vehicle.GetAdditionalPropertyKeys();

            for (int i = 0; i < additionalKeys.Count; i++)
            {
                properties.Add(additionalKeys[i], i_Data[k_FirstAdditionalFieldIndex + i]);
            }

            return properties;
        }
    }
}

using CourierService.Application.DTOs;
using CourierService.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Console.Services
{
    public class ConsoleInputService
    {
        public (DeliveryInputDto input, int selectedOption) ReadInput()
        {
            try
            {
                DisplayHeader();
                var selectedOption = ShowMenuAndGetSelection();
                System.Console.WriteLine("\nEnter base delivery cost and number of packages:");
                System.Console.Write("> ");
                var firstLine = System.Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(firstLine))
                    throw new InvalidOperationException("Invalid input for base cost and package count.");

                var firstLineParts = firstLine.Split(' ');
                if (firstLineParts.Length != 2)
                    throw new InvalidOperationException("First line must contain exactly 2 values: base cost and number of packages.");

                var baseDeliveryCost = decimal.Parse(firstLineParts[0]);
                var numberOfPackages = int.Parse(firstLineParts[1]);

                if (baseDeliveryCost < 0)
                    throw new InvalidOperationException("Base delivery cost cannot be negative.");

                if (numberOfPackages <= 0)
                    throw new InvalidOperationException("Number of packages must be greater than zero.");

                // Read package details
                var packages = new List<PackageInputDto>();
                System.Console.WriteLine($"\nEnter {numberOfPackages} package details (PackageID Weight Distance OfferCode):");

                for (int i = 0; i < numberOfPackages; i++)
                {
                    System.Console.Write($"Package {i + 1}: ");
                    var packageLine = System.Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(packageLine))
                        throw new InvalidOperationException($"Invalid input for package {i + 1}.");

                    var packageParts = packageLine.Split(' ');
                    if (packageParts.Length < 3)
                        throw new InvalidOperationException($"Package {i + 1} must have at least 3 values: ID, weight, and distance.");

                    var packageId = packageParts[0];
                    var weight = decimal.Parse(packageParts[1]);
                    var distance = decimal.Parse(packageParts[2]);
                    var offerCode = packageParts.Length > 3 ? packageParts[3] : null;

                    if (weight <= 0)
                        throw new InvalidOperationException($"Package {packageId} weight must be greater than zero.");

                    if (distance <= 0)
                        throw new InvalidOperationException($"Package {packageId} distance must be greater than zero.");
                    if (string.IsNullOrEmpty(offerCode) || offerCode.Equals("NA", StringComparison.OrdinalIgnoreCase))
                        offerCode = null;

                    packages.Add(new PackageInputDto(packageId, weight, distance, offerCode));
                }

                int numberOfVehicles = 0;
                decimal maxSpeed = 0;
                decimal maxWeight = 0;
                if (selectedOption == (int)InputOptions.DeliveryTimeEstimation)
                {
                    System.Console.WriteLine("\nEnter vehicle information (numberOfVehicles maxSpeed maxWeight):");
                    System.Console.Write("> ");
                    var vehicleLine = System.Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(vehicleLine))
                        throw new InvalidOperationException("Invalid input for vehicle information.");

                    var vehicleParts = vehicleLine.Split(' ');
                    if (vehicleParts.Length != 3)
                        throw new InvalidOperationException("Vehicle line must contain exactly 3 values: number of vehicles, max speed, and max weight.");

                    numberOfVehicles = int.Parse(vehicleParts[0]);
                    maxSpeed = decimal.Parse(vehicleParts[1]);
                    maxWeight = decimal.Parse(vehicleParts[2]);

                    if (numberOfVehicles <= 0)
                        throw new InvalidOperationException("Number of vehicles must be greater than zero.");

                    if (maxSpeed <= 0)
                        throw new InvalidOperationException("Max speed must be greater than zero.");

                    if (maxWeight <= 0)
                        throw new InvalidOperationException("Max weight must be greater than zero.");
                }

                var input = new DeliveryInputDto(baseDeliveryCost, numberOfPackages, packages, numberOfVehicles, maxSpeed, maxWeight);
                return (input, selectedOption);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            {
                throw new InvalidOperationException("Invalid number format in input. Please ensure all numeric values are valid.", ex);
            }
        }

        private int ShowMenuAndGetSelection()
        {
            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine("Select Challenge Option:");
            System.Console.ResetColor();
            System.Console.WriteLine("  1 Total Delivery Cost");
            System.Console.WriteLine("  2 Delivery Time Estimation");
            System.Console.WriteLine();

            while (true)
            {
                System.Console.Write("Enter your choice (1 or 2): ");
                var input = Int32.Parse(System.Console.ReadLine()?.Trim() ?? "");

                if (input == (int)InputOptions.TotalDeliveryCost)
                {
                    System.Console.ForegroundColor = ConsoleColor.Green;
                    System.Console.WriteLine("Selected: Total Delivery Cost");
                    System.Console.ResetColor();
                    return 1;
                }
                else if (input == (int)InputOptions.DeliveryTimeEstimation)
                {
                    System.Console.ForegroundColor = ConsoleColor.Green;
                    System.Console.WriteLine("Selected: Delivery Time Estimation");
                    System.Console.ResetColor();
                    return 2;
                }
                else
                {
                    System.Console.ForegroundColor = ConsoleColor.Red;
                    System.Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                    System.Console.ResetColor();
                }
            }
        }

        private void DisplayHeader()
        {
            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine("Kiki's Courier Service");
            System.Console.ResetColor();
            System.Console.WriteLine("Available Offer Codes:");
            System.Console.WriteLine("  OFR001: 10% off (< 200km, 70-200kg)");
            System.Console.WriteLine("  OFR002: 7% off (50-150km, 100-250kg)");
            System.Console.WriteLine("  OFR003: 5% off (50-250km, 10-150kg)");
            System.Console.WriteLine();
        }
    }
}

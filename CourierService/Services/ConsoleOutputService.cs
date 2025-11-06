using CourierService.Application.DTOs;
using CourierService.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Console.Services
{
    public class ConsoleOutputService
    {
        public void DisplayDeliveryResults(DeliveryResultDto result, InputOptions option)
        {
            System.Console.WriteLine();
            System.Console.ForegroundColor = ConsoleColor.Blue;
            System.Console.WriteLine("RESULTS:");
            System.Console.ResetColor();

            foreach (var package in result.Packages)
            {
                if(option == InputOptions.TotalDeliveryCost)
                {
                    System.Console.WriteLine($"{package.Id} {package.Discount} {package.TotalCost}");
                }
                else
                {
                    System.Console.WriteLine($"{package.Id} {package.Discount} {package.TotalCost} {package.DeliveryTime:F2}");
                }
                
            }
            System.Console.WriteLine();
        }

        public void DisplayError(string errorMessage)
        {
            System.Console.WriteLine();
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"Error: {errorMessage}");
            System.Console.ResetColor();
        }

        public bool AskForContinuation()
        {
            System.Console.WriteLine();
            System.Console.WriteLine(new string('-', 50));
            System.Console.ForegroundColor = ConsoleColor.Magenta;
            System.Console.WriteLine("What would you like to do next?");
            System.Console.ResetColor();
            System.Console.WriteLine("  1️  Try Again (Calculate another delivery)");
            System.Console.WriteLine("  2️  Exit");
            System.Console.WriteLine();

            while (true)
            {
                System.Console.Write("Enter your choice (1 or 2): ");
                var input = int.Parse(System.Console.ReadLine()?.Trim()??"");

                if (input == (int)InputOptions.TotalDeliveryCost)
                {
                    System.Console.ForegroundColor = ConsoleColor.Green;
                    System.Console.WriteLine("Starting fresh calculation...");
                    System.Console.ResetColor();
                    System.Console.WriteLine();
                    return true;
                }
                else if (input == (int)InputOptions.DeliveryTimeEstimation)
                {
                    DisplayThankYou();
                    return false;
                }
                else
                {
                    System.Console.ForegroundColor = ConsoleColor.Red;
                    System.Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                    System.Console.ResetColor();
                }
            }
        }

        public void DisplayThankYou()
        {
            System.Console.WriteLine();
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine("Thank you for using our Courier Service!");
            System.Console.ResetColor();
            System.Console.WriteLine();
            System.Console.WriteLine("Press Enter to exit...");
        }
    }
}

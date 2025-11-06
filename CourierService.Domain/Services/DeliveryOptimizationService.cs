using CourierService.Domain.Entities;
using CourierService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Services
{
    public class DeliveryOptimizationService : IDeliveryOptimizationService
    {
        public List<Delivery> OptimizeDeliveries(List<Package> packages, List<Vehicle> vehicles)
        {
            var deliveries = new List<Delivery>();
            var remainingPackages = new List<Package>(packages);
            foreach (var vehicle in vehicles)
            {
                vehicle.SetNextAvailableTime(0);
            }

            while (remainingPackages.Count > 0)
            {
                var availableVehicle = vehicles.OrderBy(v => v.NextAvailableTime).First();
                var packageCombination = FindOptimalPackageCombination(remainingPackages, availableVehicle.MaxWeight);

                if (packageCombination.Count == 0)
                {
                    break;
                }
                var delivery = new Delivery(availableVehicle.Id, availableVehicle.NextAvailableTime);

                foreach (var package in packageCombination)
                {
                    delivery.AddPackage(package);
                    remainingPackages.Remove(package);
                }
                var completionTime = delivery.CalculateCompletionTime(availableVehicle);
                availableVehicle.SetNextAvailableTime(completionTime);

                deliveries.Add(delivery);
            }

            return deliveries;
        }

        private List<Package> FindOptimalPackageCombination(List<Package> availablePackages, decimal maxWeight)
        {
            var allValidCombinations = new List<List<Package>>();

            GenerateAllCombinations(availablePackages, new List<Package>(), maxWeight, allValidCombinations, 0);

            if (!allValidCombinations.Any())
                return new List<Package>();
            var bestCombination = allValidCombinations
                .OrderByDescending(combo => combo.Count)
                .ThenByDescending(combo => combo.Sum(p => p.Weight))
                .ThenBy(combo => combo.Max(p => p.Distance))
                .First();

            return bestCombination;
        }

        private void GenerateAllCombinations(
            List<Package> availablePackages,
            List<Package> currentCombination,
            decimal maxWeight,
            List<List<Package>> allCombinations,
            int startIndex)
        {
            var currentWeight = currentCombination.Sum(p => p.Weight);

            if (currentCombination.Count > 0 && currentWeight <= maxWeight)
            {
                allCombinations.Add(currentCombination);
            }

            for (int i = startIndex; i < availablePackages.Count; i++)
            {
                var package = availablePackages[i];

                if (currentWeight + package.Weight <= maxWeight)
                {
                    currentCombination.Add(package);
                    GenerateAllCombinations(availablePackages, currentCombination, maxWeight, allCombinations, i + 1);
                    currentCombination.RemoveAt(currentCombination.Count - 1);
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Entities
{
    public class Delivery
    {
        public int VehicleId { get; private set; }
        public List<Package> Packages { get; private set; }
        public double StartTime { get; private set; }
        public decimal TotalWeight { get; private set; }
        public decimal MaxDistance { get; private set; }

        public Delivery(int vehicleId, double startTime)
        {
            VehicleId = vehicleId;
            StartTime = startTime;
            Packages = new List<Package>();
            TotalWeight = 0;
            MaxDistance = 0;
        }

        public bool CanAddPackage(Package package, decimal maxCapacity)
        {
            return TotalWeight + package.Weight <= maxCapacity;
        }

        public void AddPackage(Package package)
        {
            if (package == null)
                throw new ArgumentNullException(nameof(package));

            Packages.Add(package);
            TotalWeight += package.Weight;

            if (package.Distance > MaxDistance)
                MaxDistance = package.Distance;
        }

        public double CalculateCompletionTime(Vehicle vehicle)
        {
            if (!Packages.Any())
                return StartTime;

            foreach (var package in Packages)
            {
                var deliveryTime = StartTime + (double)(package.Distance / vehicle.MaxSpeed);
                var truncatedTime = Math.Floor(deliveryTime * 100) / 100;
                package.SetDeliveryTime(truncatedTime);
            }

            // Vehicle return time is based on the farthest destination (longest round trip)
            var maxDistance = Packages.Max(p => p.Distance);

            // Calculate one-way travel time and truncate it first
            var oneWayTime = (double)(maxDistance / vehicle.MaxSpeed);
            var truncatedOneWayTime = Math.Floor(oneWayTime * 100) / 100;

            // Then calculate return time using the truncated value
            var returnTime = StartTime + 2 * truncatedOneWayTime;

            return Math.Floor(returnTime * 100) / 100;
        }
    }
}

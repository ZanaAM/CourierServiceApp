using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Entities
{
    public class Vehicle
    {
        public int Id { get; private set; }
        public decimal MaxSpeed { get; private set; }
        public decimal MaxWeight { get; private set; }
        public double NextAvailableTime { get; private set; }

        public Vehicle(int id, decimal maxSpeed, decimal maxWeight)
        {
            if (id <= 0)
                throw new ArgumentException("Vehicle ID must be greater than zero.", nameof(id));

            if (maxSpeed <= 0)
                throw new ArgumentException("Max speed must be greater than zero.", nameof(maxSpeed));

            if (maxWeight <= 0)
                throw new ArgumentException("Max weight must be greater than zero.", nameof(maxWeight));

            Id = id;
            MaxSpeed = maxSpeed;
            MaxWeight = maxWeight;
            NextAvailableTime = 0;
        }

        public void SetNextAvailableTime(double time)
        {
            if (time < 0)
                throw new ArgumentException("Time cannot be negative.", nameof(time));

            NextAvailableTime = time;
        }

        public double CalculateDeliveryTime(decimal distance)
        {
            return (double)(distance / MaxSpeed);
        }

        public double CalculateTotalTripTime(decimal totalDistance)
        {
            return (double)(totalDistance * 2 / MaxSpeed);
        }
    }
}

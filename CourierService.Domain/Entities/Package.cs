using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Entities
{
    public class Package
    {
        public string Id { get; private set; }
        public decimal Weight { get; private set; }
        public decimal Distance { get; private set; }
        public string? OfferCode { get; private set; }
        public decimal TotalCost { get; private set; }
        public decimal Discount { get; private set; }
        public double DeliveryTime { get; private set; }

        public Package(string id, decimal weight, decimal distance, string? offerCode = null)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Package ID cannot be null or empty.", nameof(id));

            if (weight <= 0)
                throw new ArgumentException("Package weight must be greater than zero.", nameof(weight));

            if (distance <= 0)
                throw new ArgumentException("Package distance must be greater than zero.", nameof(distance));

            Id = id;
            Weight = weight;
            Distance = distance;
            OfferCode = string.IsNullOrWhiteSpace(offerCode) ? null : offerCode;
            TotalCost = 0;
            Discount = 0;
            DeliveryTime = 0;
        }

        public void SetCostDetails(decimal totalCost, decimal discount)
        {
            TotalCost = totalCost;
            Discount = discount;
        }

        public void SetDeliveryTime(double deliveryTime)
        {
            if (deliveryTime < 0)
                throw new ArgumentException("Delivery time cannot be negative.", nameof(deliveryTime));

            DeliveryTime = deliveryTime;
        }
    }
}

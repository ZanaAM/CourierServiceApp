using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Entities
{
    public class OfferCode
    {
        public string Code { get; private set; }
        public decimal DiscountPercentage { get; private set; }
        public decimal MinDistance { get; private set; }
        public decimal MaxDistance { get; private set; }
        public decimal MinWeight { get; private set; }
        public decimal MaxWeight { get; private set; }
        private OfferCode()
        {
            Code = string.Empty;
        }

        public OfferCode(string code, decimal discountPercentage, decimal minDistance, decimal maxDistance, decimal minWeight, decimal maxWeight)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Offer code cannot be null or empty.", nameof(code));

            if (discountPercentage < 0 || discountPercentage > 100)
                throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(discountPercentage));

            if (minDistance < 0 || maxDistance < 0 || minDistance > maxDistance)
                throw new ArgumentException("Distance range is invalid.", nameof(minDistance));

            if (minWeight < 0 || maxWeight < 0 || minWeight > maxWeight)
                throw new ArgumentException("Weight range is invalid.", nameof(minWeight));

            Code = code;
            DiscountPercentage = discountPercentage;
            MinDistance = minDistance;
            MaxDistance = maxDistance;
            MinWeight = minWeight;
            MaxWeight = maxWeight;
        }

        public bool IsApplicable(decimal weight, decimal distance)
        {
            return weight >= MinWeight && weight <= MaxWeight &&
                   distance >= MinDistance && distance <= MaxDistance;
        }

        public decimal CalculateDiscount(decimal totalCost)
        {
            return Math.Round(totalCost * (DiscountPercentage / 100), 2);
        }
    }
}

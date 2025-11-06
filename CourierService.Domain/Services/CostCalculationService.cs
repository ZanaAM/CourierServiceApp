using CourierService.Domain.Entities;
using CourierService.Domain.Interfaces;

namespace CourierService.Domain.Services
{
    public class CostCalculationService : ICostCalculationService
    {
        public decimal CalculateBaseCost(Package package, decimal baseDeliveryCost)
        {
            return baseDeliveryCost + (package.Weight * 10) + (package.Distance * 5);
        }

        public (decimal totalCost, decimal discount) CalculateTotalCostWithDiscount(Package package, decimal baseCost, OfferCode? offerCode)
        {
            decimal discount = 0;

            if (offerCode != null && offerCode.IsApplicable(package.Weight, package.Distance))
            {
                discount = offerCode.CalculateDiscount(baseCost);
            }

            decimal totalCost = baseCost - discount;
            return (Math.Round(totalCost, 2), Math.Round(discount, 2));
        }
    }
}

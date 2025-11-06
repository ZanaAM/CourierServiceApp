using CourierService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Interfaces
{
    public interface ICostCalculationService
    {
        decimal CalculateBaseCost(Package package, decimal baseDeliveryCost);
        (decimal totalCost, decimal discount) CalculateTotalCostWithDiscount(Package package, decimal baseCost, OfferCode? offerCode);

    }
}

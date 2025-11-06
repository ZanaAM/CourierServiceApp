using CourierService.Application.DTOs;
using CourierService.Application.Interfaces;
using CourierService.Domain.Entities;
using CourierService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Application.Handlers
{
    public class CalculateCostHandler : ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto>
    {
        private readonly ICostCalculationService _costCalculationService;
        private readonly IOfferCodeRepository _offerCodeRepository;
        public CalculateCostHandler(ICostCalculationService costCalculationService,
                                    IOfferCodeRepository offerCodeRepository)
        {
            _costCalculationService = costCalculationService ?? throw new ArgumentNullException(nameof(costCalculationService));
            _offerCodeRepository = offerCodeRepository ?? throw new ArgumentNullException(nameof(offerCodeRepository));
        }

        public async Task<DeliveryResultDto> HandleAsync(DeliveryInputDto request)
        {
            var packages = new List<Package>();

            foreach (var packageDto in request.Packages)
            {
                var package = new Package(packageDto.Id, packageDto.Weight, packageDto.Distance, packageDto.OfferCode);

                // Calculate base cost
                var baseCost = _costCalculationService.CalculateBaseCost(package, request.BaseDeliveryCost);

                // Get offer code if applicable
                OfferCode? offerCode = null;
                if (!string.IsNullOrEmpty(packageDto.OfferCode))
                {
                    offerCode = await _offerCodeRepository.GetByCodeAsync(packageDto.OfferCode);
                }

                // Calculate total cost with discount
                var (totalCost, discount) = _costCalculationService.CalculateTotalCostWithDiscount(package, baseCost, offerCode);
                package.SetCostDetails(totalCost, discount);

                packages.Add(package);
            }

            var result = packages.Select(p => new PackageResultDto(p.Id, p.Discount, p.TotalCost)).ToList();
            return new DeliveryResultDto(result);
        }
    }
}

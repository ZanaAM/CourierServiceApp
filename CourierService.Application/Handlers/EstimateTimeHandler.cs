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
    public class EstimateTimeHandler
    : IEstimateTimeHandler<DeliveryInputDto, DeliveryResultDto>
    {
        private readonly IDeliveryOptimizationService _deliveryOptimizationService;
        private readonly ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto> _calculateCostHandler;
            
        public EstimateTimeHandler(IDeliveryOptimizationService deliveryOptimizationService,
                                   ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto> calculateCostHandler)
        {
            _deliveryOptimizationService = deliveryOptimizationService ?? throw new ArgumentNullException(nameof(deliveryOptimizationService));
            _calculateCostHandler = calculateCostHandler ?? throw new ArgumentNullException(nameof(calculateCostHandler));
        }
        public async Task<DeliveryResultDto> HandleAsync(DeliveryInputDto request)
        {
            // First calculate costs
            var costResult = await _calculateCostHandler.HandleAsync(request);

            // Create packages with cost information
            var packages = new List<Package>();
            for (int i = 0; i < request.Packages.Count; i++)
            {
                var packageDto = request.Packages[i];
                var package = new Package(packageDto.Id, packageDto.Weight, packageDto.Distance, packageDto.OfferCode);
                var costInfo = costResult.Packages.First(p => p.Id == packageDto.Id);
                package.SetCostDetails(costInfo.TotalCost, costInfo.Discount);
                packages.Add(package);
            }

            // Create vehicles
            var vehicles = new List<Vehicle>();
            for (int i = 1; i <= request.NumberOfVehicles; i++)
            {
                vehicles.Add(new Vehicle(i, request.MaxSpeed, request.MaxWeight));
            }

            // Optimize deliveries
            var deliveries = _deliveryOptimizationService.OptimizeDeliveries(packages, vehicles);

            // Create result with delivery times
            var result = packages.Select(p => new PackageResultDto(p.Id, p.Discount, p.TotalCost, p.DeliveryTime)).ToList();
            return new DeliveryResultDto(result);
        }
    }
}

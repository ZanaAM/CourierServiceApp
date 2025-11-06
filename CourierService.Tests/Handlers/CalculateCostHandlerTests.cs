using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FluentAssertions;
using CourierService.Application.DTOs;
using CourierService.Application.Handlers;
using CourierService.Domain.Interfaces;
using CourierService.Domain.Entities;
using CourierService.Application.Interfaces;
using System.Collections.Generic;

namespace CourierService.Tests.Handlers
{
    public class CalculateCostHandlerTests
    {
        [Fact]
        public async Task HandleAsync_Calculates_Discount_And_Total_Per_Package()
        {
            // Arrange
            var costSvc = new Mock<ICostCalculationService>();
            var offerRepo = new Mock<IOfferCodeRepository>();

            var handler = new CalculateCostHandler(costSvc.Object, offerRepo.Object);

            var input = new DeliveryInputDto(100, 2,new List<PackageInputDto>{
                    new PackageInputDto ("PKG1",5,5,"OFR001" ),
                    new PackageInputDto ("PKG2",15,10, null )},70,200);

            // Mock base cost + discount flow
            costSvc.Setup(s => s.CalculateBaseCost(It.IsAny<Package>(), 100m))
                   .Returns(150m);

            offerRepo.Setup(r => r.GetByCodeAsync("OFR001"))
                     .ReturnsAsync(new OfferCode("OFR001", 10, 10, 200,10,10)); 

            costSvc.Setup(s => s.CalculateTotalCostWithDiscount(It.IsAny<Package>(), 150m, It.IsAny<OfferCode>()))
                   .Returns((Package p, decimal baseCost, OfferCode oc) => (baseCost - 10m, 10m));

            // Act
            var result = await handler.HandleAsync(input);

            // Assert
            result.Should().NotBeNull();
            result.Packages.Should().HaveCount(2);
            result.Packages[0].Id.Should().Be("PKG1");
            result.Packages[0].TotalCost.Should().Be(140m);
            result.Packages[0].Discount.Should().Be(10m);
        }
    }
}

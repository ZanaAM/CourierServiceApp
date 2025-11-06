using CourierService.Application.DTOs;
using CourierService.Application.Handlers;
using CourierService.Application.Interfaces;
using CourierService.Domain.Entities;
using CourierService.Domain.Interfaces;
using FluentAssertions;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace CourierService.Tests.Handlers
{
    public class EstimateTimeHandlerTests
    {
        [Fact]
        public async Task HandleAsync_Computes_Cost_Then_Assigns_Delivery_Times()
        {
            // Arrange
            var deliveryOpt = new Mock<IDeliveryOptimizationService>();
            var costHandler = new Mock<ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto>>();

            // Pretend cost handler returns totals
            var costResult = new DeliveryResultDto(new List<PackageResultDto> {
                new PackageResultDto("PKG1", 10, 140, 0),
                new PackageResultDto("PKG2", 0, 150, 0)
            });
            costHandler.Setup(h => h.HandleAsync(It.IsAny<DeliveryInputDto>()))
                       .ReturnsAsync(costResult);

            var handler = new EstimateTimeHandler(deliveryOpt.Object, costHandler.Object);

            var input = new DeliveryInputDto(100,2, new List<PackageInputDto>
                                                        {
                                                           new PackageInputDto ("PKG1", 5, 5, "OFR001" ),
                                                           new PackageInputDto ("PKG2", 15, 10, null )
                                                           
                                                         },
                                             2,70,200);
            deliveryOpt.Setup(d => d.OptimizeDeliveries((List<Package>)It.IsAny<IList<Package>>(), (List<Vehicle>)It.IsAny<IList<Vehicle>>()))
                .Callback<IList<Package>, IList<Vehicle>>((pkgs, vehs) =>
                {
                    // simulate delivery time output
                    foreach (var p in pkgs) { p.SetDeliveryTime((double)(p.Distance / 70)); }
                })
                .Returns(new List<Delivery>());

                // Act
                var result = await handler.HandleAsync(input);

            // Assert
            result.Packages.Should().HaveCount(2);
            result.Packages.All(p => p.DeliveryTime > 0).Should().BeTrue();
        }
    }
}

using CourierService.Application.DTOs;
using CourierService.Application.Handlers;
using CourierService.Application.Interfaces;
using CourierService.Domain.Interfaces;
using CourierService.Domain.Services;
using CourierService.Inrfrastructure.Data;
using CourierService.Inrfrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Inrfrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<CourierDbContext>(options =>
                options.UseInMemoryDatabase("CourierServiceDb"));
            services.AddScoped<IOfferCodeRepository, OfferCodeRepository>();
            services.AddScoped<ICostCalculationService, CostCalculationService>();
            services.AddScoped<IDeliveryOptimizationService, DeliveryOptimizationService>();
            services.AddScoped<ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto>, CalculateCostHandler>();
            services.AddScoped<IEstimateTimeHandler<DeliveryInputDto, DeliveryResultDto>, EstimateTimeHandler>();
            services.AddScoped<ICalculationHandlerFactory, CalculationHandlerFactory>();

            return services;
        }
    }
}

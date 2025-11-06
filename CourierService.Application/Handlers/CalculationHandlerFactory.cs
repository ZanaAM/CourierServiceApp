using CourierService.Application.DTOs;
using CourierService.Application.Enums;
using CourierService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Application.Handlers
{
    public class CalculationHandlerFactory : ICalculationHandlerFactory
    {
        private readonly ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto> _costHandler;
        private readonly IEstimateTimeHandler<DeliveryInputDto, DeliveryResultDto> _timeHandler;

        public CalculationHandlerFactory(
           ICalculateCostHandler<DeliveryInputDto, DeliveryResultDto> costHandler,
           IEstimateTimeHandler<DeliveryInputDto, DeliveryResultDto> timeHandler)
        {
            _costHandler = costHandler;
            _timeHandler = timeHandler;
        }

        public ICalculateHandler<DeliveryInputDto, DeliveryResultDto> GetHandler(InputOptions option)
            => option switch
            {
                InputOptions.TotalDeliveryCost => _costHandler,
                InputOptions.DeliveryTimeEstimation => _timeHandler,
                _ => throw new ArgumentOutOfRangeException(nameof(option))
            };
    }



}

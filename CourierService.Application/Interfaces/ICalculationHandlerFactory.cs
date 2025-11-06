using CourierService.Application.DTOs;
using CourierService.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Application.Interfaces
{
    public interface ICalculationHandlerFactory
    {
        ICalculateHandler<DeliveryInputDto, DeliveryResultDto> GetHandler(InputOptions option);
    }
}

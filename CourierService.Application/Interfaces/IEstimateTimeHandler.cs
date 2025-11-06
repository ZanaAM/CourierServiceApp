using CourierService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Application.Interfaces
{
    public interface IEstimateTimeHandler<in TRequest, TResponse> :ICalculateHandler<TRequest, TResponse>   
    {
    }
}

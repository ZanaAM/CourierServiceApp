using CourierService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Domain.Interfaces
{
    public interface IDeliveryOptimizationService
    {
        List<Delivery> OptimizeDeliveries(List<Package> packages, List<Vehicle> vehicles);
    }
}

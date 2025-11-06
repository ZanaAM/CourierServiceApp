using CourierService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Application.Interfaces
{
    public interface IOfferCodeRepository
    {
        Task<OfferCode?> GetByCodeAsync(string code);
        Task<List<OfferCode>> GetAllAsync();
        Task AddAsync(OfferCode offerCode);
    }
}

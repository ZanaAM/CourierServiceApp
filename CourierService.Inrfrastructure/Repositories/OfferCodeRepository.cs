using CourierService.Application.Interfaces;
using CourierService.Domain.Entities;
using CourierService.Inrfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Inrfrastructure.Repositories
{
    public class OfferCodeRepository : IOfferCodeRepository
    {
        private readonly CourierDbContext _context;

        public OfferCodeRepository(CourierDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<OfferCode?> GetByCodeAsync(string code)
        {
            return await _context.OfferCodes.FirstOrDefaultAsync(o => o.Code == code);
        }

        public async Task<List<OfferCode>> GetAllAsync()
        {
            return await _context.OfferCodes.ToListAsync();
        }

        public async Task AddAsync(OfferCode offerCode)
        {
            if (offerCode == null)
                throw new ArgumentNullException(nameof(offerCode));

            await _context.OfferCodes.AddAsync(offerCode);
            await _context.SaveChangesAsync();
        }
    }
}

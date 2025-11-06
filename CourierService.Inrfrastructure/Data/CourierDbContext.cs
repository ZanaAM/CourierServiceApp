using CourierService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CourierService.Inrfrastructure.Data
{
    public class CourierDbContext : DbContext
    {
        public CourierDbContext(DbContextOptions<CourierDbContext> options) : base(options)
        {
        }

        public DbSet<OfferCode> OfferCodes { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<OfferCode>(entity =>
            {
                entity.HasKey(e => e.Code);
                entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
                entity.Property(e => e.DiscountPercentage).HasPrecision(5, 2);
                entity.Property(e => e.MinDistance).HasPrecision(10, 2);
                entity.Property(e => e.MaxDistance).HasPrecision(10, 2);
                entity.Property(e => e.MinWeight).HasPrecision(10, 2);
                entity.Property(e => e.MaxWeight).HasPrecision(10, 2);
            });
            modelBuilder.Entity<OfferCode>().HasData(
                new { Code = "OFR001", DiscountPercentage = 10m, MinDistance = 0m, MaxDistance = 199.99m, MinWeight = 70m, MaxWeight = 200m },
                new { Code = "OFR002", DiscountPercentage = 7m, MinDistance = 50m, MaxDistance = 150m, MinWeight = 100m, MaxWeight = 250m },
                new { Code = "OFR003", DiscountPercentage = 5m, MinDistance = 50m, MaxDistance = 250m, MinWeight = 10m, MaxWeight = 150m }
            );
        }
    }
}

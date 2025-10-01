using AutoDealer.Data.Configuration;
using AutoDealer.Data.Migrations;
using AutoDealer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Data
{
    public class DealerDbContext : DbContext
    {
        public DbSet<Brand> Brand { get; set; }
        public DbSet<Car> Car { get; set; }
        public DbSet<Color> Color { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<Trim> Trim { get; set; }

        public DealerDbContext(DbContextOptions<DealerDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new BrandConfiguration());
            builder.ApplyConfiguration(new CarConfiguration());
            builder.ApplyConfiguration(new ColorConfiguration());
            builder.ApplyConfiguration(new ModelConfiguration());
            builder.ApplyConfiguration(new OrderConfiguration());
            builder.ApplyConfiguration(new TrimConfiguration());
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=dealer.db");
        }

        public async Task SeedDataAsync()
        {
            using var loggerFactory = LoggerFactory.Create(builder =>
                builder.SetMinimumLevel(LogLevel.Information));

            var seeder = new Seed(this, loggerFactory.CreateLogger<Seed>());
            await seeder.SeedAsync();
        }
    }
}

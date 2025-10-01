using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Data.Migrations
{
    using AutoDealer.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class Seed
    {
        private readonly DealerDbContext _context;
        private readonly ILogger<Seed> _logger;
        private readonly Random _random = new Random();

        public Seed(DealerDbContext context, ILogger<Seed> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                _logger.LogInformation("Starting database seeding...");

                // Очистка существующих данных (опционально)
                await ClearExistingData();

                // Создание брендов
                var brands = await SeedBrands();

                // Создание моделей для каждого бренда
                var models = await SeedModels(brands);

                // Создание цветов
                var colors = await SeedColors();

                // Создание комплектаций
                var trims = await SeedTrims();

                // Создание автомобилей
                var cars = await SeedCars(models, colors, trims);

                // Создание заказов
                await SeedOrders(cars);

                await _context.SaveChangesAsync();
                _logger.LogInformation("Database seeding completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database.");
                throw;
            }
        }

        private async Task ClearExistingData()
        {
            _context.Order.RemoveRange(_context.Order);
            _context.Car.RemoveRange(_context.Car);
            _context.Trim.RemoveRange(_context.Trim);
            _context.Color.RemoveRange(_context.Color);
            _context.Models.RemoveRange(_context.Models);
            _context.Brand.RemoveRange(_context.Brand);

            await _context.SaveChangesAsync();
        }

        private async Task<List<Brand>> SeedBrands()
        {
            var brands = new List<Brand>
        {
            new Brand { Name = "BMW" },
            new Brand { Name = "Audi" },
            new Brand { Name = "Renault" },
            new Brand { Name = "Volkswagen" },
            new Brand { Name = "Mercedes-Benz" },
            new Brand { Name = "Volvo" },
            new Brand { Name = "Peugeot" },
            new Brand { Name = "Citroën" },
            new Brand { Name = "Opel" },
            new Brand { Name = "Fiat" },
            new Brand { Name = "Skoda" },
            new Brand { Name = "Seat" }
        };

            await _context.Brand.AddRangeAsync(brands);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created {Count} brands", brands.Count);
            return brands;
        }

        private async Task<List<Model>> SeedModels(List<Brand> brands)
        {
            var modelsData = new Dictionary<string, List<string>>
            {
                ["BMW"] = new List<string> { "3 Series", "5 Series", "7 Series", "X1", "X3", "X5", "X7", "Z4", "i4", "iX" },
                ["Audi"] = new List<string> { "A3", "A4", "A6", "A8", "Q3", "Q5", "Q7", "Q8", "e-tron", "TT" },
                ["Renault"] = new List<string> { "Clio", "Megane", "Captur", "Kadjar", "Talisman", "Koleos", "Zoe", "Twizy" },
                ["Volkswagen"] = new List<string> { "Golf", "Passat", "Tiguan", "Touareg", "Polo", "Arteon", "ID.3", "ID.4" },
                ["Mercedes-Benz"] = new List<string> { "C-Class", "E-Class", "S-Class", "GLC", "GLE", "GLA", "A-Class", "CLA" },
                ["Volvo"] = new List<string> { "S60", "S90", "XC40", "XC60", "XC90", "V60", "V90" },
                ["Peugeot"] = new List<string> { "208", "308", "508", "2008", "3008", "5008", "Partner" },
                ["Citroën"] = new List<string> { "C3", "C4", "C5", "Berlingo", "C3 Aircross", "C5 Aircross" },
                ["Opel"] = new List<string> { "Corsa", "Astra", "Insignia", "Mokka", "Crossland", "Grandland" },
                ["Fiat"] = new List<string> { "500", "Panda", "Tipo", "500X", "500L", "Ducato" },
                ["Skoda"] = new List<string> { "Octavia", "Superb", "Kodiaq", "Karoq", "Fabia", "Enyaq" },
                ["Seat"] = new List<string> { "Leon", "Ibiza", "Arona", "Ateca", "Tarraco", "Cupra" }
            };

            var models = new List<Model>();
            foreach (var brand in brands)
            {
                if (modelsData.ContainsKey(brand.Name))
                {
                    foreach (var modelName in modelsData[brand.Name])
                    {
                        models.Add(new Model
                        {
                            Name = modelName,
                            BrandId = brand.Id,
                            Brand = brand
                        });
                    }
                }
            }

            await _context.Models.AddRangeAsync(models);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created {Count} models", models.Count);
            return models;
        }

        private async Task<List<Color>> SeedColors()
        {
            var colors = new List<Color>
        {
            new Color { Name = "Black" },
            new Color { Name = "White" },
            new Color { Name = "Silver" },
            new Color { Name = "Gray" },
            new Color { Name = "Red" },
            new Color { Name = "Blue" },
            new Color { Name = "Green" },
            new Color { Name = "Yellow" },
            new Color { Name = "Orange" },
            new Color { Name = "Brown" },
            new Color { Name = "Beige" },
            new Color { Name = "Purple" }
        };

            await _context.Color.AddRangeAsync(colors);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created {Count} colors", colors.Count);
            return colors;
        }

        private async Task<List<Trim>> SeedTrims()
        {
            var trims = new List<Trim>
        {
            new Trim { Name = "Base" },
            new Trim { Name = "Comfort" },
            new Trim { Name = "Sport" },
            new Trim { Name = "Luxury" },
            new Trim { Name = "Premium" },
            new Trim { Name = "Executive" },
            new Trim { Name = "Business" },
            new Trim { Name = "Elite" }
        };

            await _context.Trim.AddRangeAsync(trims);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created {Count} trims", trims.Count);
            return trims;
        }

        private async Task<List<Car>> SeedCars(List<Model> models, List<Color> colors, List<Trim> trims)
        {
            // Создаем примерно 2000 автомобилей для 10000+ заказов
            var cars = new List<Car>();
            int carCount = 2000;

            for (int i = 0; i < carCount; i++)
            {
                var model = models[_random.Next(models.Count)];
                var color = colors[_random.Next(colors.Count)];
                var trim = trims[_random.Next(trims.Count)];

                cars.Add(new Car
                {
                    ModelId = model.Id,
                    Model = model,
                    ColorId = color.Id,
                    Color = color,
                    TrimId = trim.Id,
                    Trim = trim
                });
            }

            await _context.Car.AddRangeAsync(cars);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created {Count} cars", cars.Count);
            return cars;
        }

        private async Task SeedOrders(List<Car> cars)
        {
            var orders = new List<Order>();
            var startDate = new DateTime(DateTime.Now.Year - 5, 1, 1);
            var endDate = DateTime.Now;

            // Генерируем 10000+ заказов
            int orderCount = 10000 + _random.Next(1000);

            for (int i = 0; i < orderCount; i++)
            {
                var car = cars[_random.Next(cars.Count)];
                var orderDate = GetRandomDate(startDate, endDate);

                // Цена зависит от бренда и комплектации
                var basePrice = GetBasePrice(car.Model.Brand.Name);
                var trimMultiplier = GetTrimMultiplier(car.Trim.Name);
                var price = basePrice * trimMultiplier * (decimal)(0.8 + _random.NextDouble() * 0.4); // ±20% вариация

                orders.Add(new Order
                {
                    OrderNumber = $"ORD{orderDate:yyyyMMdd}-{i + 1:00000}",
                    OrderDate = orderDate,
                    CustomerName = GenerateCustomerName(),
                    Price = Math.Round(price, 2),
                    CarId = car.Id,
                    Car = car
                });

                // Сохраняем партиями для оптимизации производительности
                if (orders.Count >= 1000)
                {
                    await _context.Order.AddRangeAsync(orders);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Created {Count} orders so far...", i + 1);
                    orders.Clear();
                }
            }

            // Сохраняем оставшиеся заказы
            if (orders.Any())
            {
                await _context.Order.AddRangeAsync(orders);
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Created total {Count} orders", orderCount);
        }

        private DateTime GetRandomDate(DateTime start, DateTime end)
        {
            int range = (end - start).Days;
            return start.AddDays(_random.Next(range))
                        .AddHours(_random.Next(24))
                        .AddMinutes(_random.Next(60))
                        .AddSeconds(_random.Next(60));
        }

        private decimal GetBasePrice(string brand)
        {
            return brand switch
            {
                "BMW" or "Mercedes-Benz" or "Audi" => 40000 + _random.Next(20000),
                "Volvo" => 35000 + _random.Next(15000),
                "Volkswagen" => 25000 + _random.Next(10000),
                "Peugeot" or "Citroën" or "Opel" => 20000 + _random.Next(8000),
                "Renault" or "Fiat" or "Skoda" or "Seat" => 15000 + _random.Next(7000),
                _ => 20000 + _random.Next(10000)
            };
        }

        private decimal GetTrimMultiplier(string trim)
        {
            return trim switch
            {
                "Base" => 1.0m,
                "Comfort" => 1.1m,
                "Sport" => 1.2m,
                "Business" => 1.3m,
                "Luxury" => 1.4m,
                "Premium" => 1.5m,
                "Executive" => 1.6m,
                "Elite" => 1.7m,
                _ => 1.0m
            };
        }

        private string GenerateCustomerName()
        {
            var firstNames = new[] { "John", "Jane", "Michael", "Sarah", "David", "Emma", "Robert", "Maria", "Paul", "Anna", "Mark", "Julia" };
            var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez" };

            return $"{firstNames[_random.Next(firstNames.Length)]} {lastNames[_random.Next(lastNames.Length)]}";
        }
    }
}

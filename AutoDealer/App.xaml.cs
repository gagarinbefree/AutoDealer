using AutoDealer.Data;
using AutoDealer.Data.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace AutoDealer
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ConfigureServices();
        }

        private void ConfigureServices()
        {
            var serviceCollection = new ServiceCollection();

            // Register your DbContext
            serviceCollection.AddDbContext<DealerDbContext>(options =>
                options.UseSqlite("Data Source=dealer.db")); // Or UseSqlite, etc.

            serviceCollection.AddTransient<Seed>();

            // Register other services (e.g., ViewModels, Repositories)
            // serviceCollection.AddTransient<YourViewModel>();
            // serviceCollection.AddScoped<IYourRepository, YourRepository>();

            ServiceProvider = serviceCollection.BuildServiceProvider();
        }
    }
}

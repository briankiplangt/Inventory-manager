using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Windows;
using InventoryManager.Data;
using InventoryManager.Services;
using InventoryManager.ViewModels;

namespace InventoryManager
{
    public partial class App : Application
    {
        private IHost? _host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            // Build configuration
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var configuration = builder.Build();

            // Build host with dependency injection
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Configuration
                    services.AddSingleton<IConfiguration>(configuration);

                    // Add logging
                    services.AddLogging();

                    // Database - SQLite (file-based, no installation needed)
                    services.AddDbContext<InventoryDbContext>(options =>
                        options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

                    // Services
                    services.AddScoped<IAuthenticationService, AuthenticationService>();
                    services.AddScoped<IProductService, ProductService>();
                    services.AddScoped<ISupplierService, SupplierService>();
                    services.AddScoped<ICategoryService, CategoryService>();
                    services.AddScoped<IUserService, UserService>();
                    services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
                    services.AddScoped<ISaleService, SaleService>();

                    // ViewModels
                    services.AddTransient<LoginViewModel>();
                    services.AddTransient<MainViewModel>();
                    services.AddTransient<DashboardViewModel>(provider => 
                        new DashboardViewModel(
                            provider.GetRequiredService<IProductService>(),
                            provider.GetRequiredService<InventoryDbContext>()));
                    services.AddTransient<ProductsViewModel>(provider => 
                        new ProductsViewModel(provider.GetRequiredService<IProductService>()));
                    services.AddTransient<AddEditProductViewModel>(provider =>
                        new AddEditProductViewModel(
                            provider.GetRequiredService<IProductService>(),
                            provider.GetRequiredService<ICategoryService>(),
                            provider.GetRequiredService<ISupplierService>()));
                    services.AddTransient<SuppliersViewModel>(provider =>
                        new SuppliersViewModel(provider.GetRequiredService<ISupplierService>()));
                    services.AddTransient<AddEditSupplierViewModel>(provider =>
                        new AddEditSupplierViewModel(provider.GetRequiredService<ISupplierService>()));
                    services.AddTransient<PurchaseOrdersViewModel>(provider =>
                        new PurchaseOrdersViewModel(
                            provider.GetRequiredService<IPurchaseOrderService>(),
                            provider.GetRequiredService<ISupplierService>()));
                    services.AddTransient<SalesViewModel>(provider =>
                        new SalesViewModel(provider.GetRequiredService<ISaleService>()));
                    services.AddTransient<ReportsViewModel>();
                    services.AddTransient<SettingsViewModel>();
                    services.AddTransient<UsersViewModel>(provider =>
                        new UsersViewModel(provider.GetRequiredService<IUserService>()));
                    services.AddTransient<InventoryViewModel>(provider =>
                        new InventoryViewModel(provider.GetRequiredService<IProductService>()));

                    // Windows (will be created when you design them)
                    // services.AddTransient<LoginWindow>();
                    // services.AddTransient<MainWindow>();
                })
                .Build();

            // Ensure database is created
            await EnsureDatabaseCreatedAsync();

            base.OnStartup(e);

            // Show login window
            ShowLoginWindow();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }

            base.OnExit(e);
        }

        private async Task EnsureDatabaseCreatedAsync()
        {
            try
            {
                using var scope = _host!.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
                
                // Apply any pending migrations or create database if it doesn't exist
                if (context.Database.GetPendingMigrations().Any())
                {
                    await context.Database.MigrateAsync();
                }
                else
                {
                    await context.Database.EnsureCreatedAsync();
                }
                
                // Seed data using the seeder service
                var seeder = new DatabaseSeederService(context);
                await seeder.SeedAsync();

                // Quick verification
                var userCount = await context.Users.CountAsync();
                var productCount = await context.Products.CountAsync();
                
                MessageBox.Show($"Database initialized successfully!\n\nUsers: {userCount}\nProducts: {productCount}\n\nLogin with:\nadmin / admin123", 
                    "Database Ready", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        private void ShowLoginWindow()
        {
            try
            {
                // Show LoginWindow from Views folder
                var loginWindow = new Views.LoginWindow();
                loginWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to show login window: {ex.Message}", "Application Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        public static T GetService<T>() where T : class
        {
            if (((App)Current)._host?.Services == null)
                throw new InvalidOperationException("Services not initialized");

            return ((App)Current)._host.Services.GetRequiredService<T>();
        }
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows;
using DentaLuxApp.Services;
using DentaLuxApp.Helpers;
using DentaLuxApp.Views;

namespace DentaLuxApp
{
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = builder.Build();

            string connectionString = configuration.GetConnectionString("Default");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Строка подключения не найдена в appsettings.json");

            string keyBase64 = configuration["Security:DiagnosisKeyBase64"];
            if (string.IsNullOrEmpty(keyBase64))
                throw new InvalidOperationException("Ключ шифрования не найден в appsettings.json");

            byte[] diagnosisKey = Convert.FromBase64String(keyBase64);

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddSingleton(diagnosisKey);

            services.AddScoped<DentalDbService>(sp =>
                new DentalDbService(connectionString));

            services.AddScoped<AuditService>();
            services.AddTransient<CryptoHelper>();
            services.AddTransient<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
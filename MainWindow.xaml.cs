using DentaLuxApp.Helpers;
using DentaLuxApp.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace DentaLuxApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly IServiceProvider _services;

        public MainWindow(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        private void OpenToothChart_Click(object sender, RoutedEventArgs e)
        {
            var db = _services.GetRequiredService<DentalDbService>();
            var chart = new UserControls.ToothChart(db, 1);
            var win = new Window { Content = chart, Title = "Зубная формула", Width = 500, Height = 400 };
            win.ShowDialog();
        }

        private void OpenMedicalCard_Click(object sender, RoutedEventArgs e)
        {
            var db = _services.GetRequiredService<DentalDbService>();
            var audit = _services.GetRequiredService<AuditService>();
            var crypto = _services.GetRequiredService<CryptoHelper>();
            var win = new MedicalCardWindow(db, audit, crypto, userId: 1, cardId: 1);
            win.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
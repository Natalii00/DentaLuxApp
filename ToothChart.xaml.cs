using System.Windows;
using System.Windows.Controls;
using DentaLuxApp.Services;

namespace DentaLuxApp.UserControls
{
    public partial class ToothChart : UserControl
    {
        private readonly DentalDbService _db;
        private int _cardId;

        public ToothChart(DentalDbService db, int cardId)
        {
            InitializeComponent();
            _db = db; _cardId = cardId;
        }

        private void ToothButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string toothCode)
            {
                MessageBox.Show($"Выбран зуб: {toothCode}");
            }
        }
    }
}
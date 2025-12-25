using MasterPaul.Classes;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MasterPaul.Pages
{
    public partial class HistoryPage : Page
    {
        public HistoryPage(int partnerId)
        {
            InitializeComponent();
            LoadHistory(partnerId);
        }

        private void LoadHistory(int id)
        {
            using (var context = new PartnerDBEntities())
            {
                var data = context.PartnerProducts
                    .Where(p => p.PartnerID == id)
                    .Select(p => new {
                        ProductName = p.Products.ProductName,
                        Quantity = p.Quantity,
                        SaleDate = p.SaleDate
                    })
                    .ToList();
                HistoryGrid.ItemsSource = data;
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void BtnTestMaterial_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MaterialCalculationPage());
        }
    }
}
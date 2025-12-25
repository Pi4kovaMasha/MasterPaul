using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MasterPaul.Pages
{
    public partial class PartnersPage : Page
    {
        public PartnersPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                using (var context = new PartnerDBEntities())
                {
                    var partnersList = context.Partners.ToList();
                    var displayList = new List<PartnerView>();

                    foreach (var p in partnersList)
                    {
                        long totalSales = 0;
                        if (p.PartnerProducts != null)
                            totalSales = p.PartnerProducts.Sum(x => x.Quantity);

                        int discount = 0;
                        if (totalSales >= 10000 && totalSales < 50000) discount = 5;
                        else if (totalSales >= 50000 && totalSales < 300000) discount = 10;
                        else if (totalSales >= 300000) discount = 15;

                        string directorFullName = $"{p.DirectorSurname} {p.DirectorName} {p.DirectorPatronymic}".Trim();

                        displayList.Add(new PartnerView
                        {
                            ID = p.ID,
                            PartnerType = p.PartnerTypes.TypeName,
                            PartnerName = p.PartnerName,
                            Director = directorFullName,
                            Phone = p.Phone,
                            Rating = p.Rating ?? 0,
                            Discount = discount
                        });
                    }
                    PartnersList.ItemsSource = displayList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPartnerPage(null));
        }

        private void PartnersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (PartnersList.SelectedItem is PartnerView selected)
            {
                NavigationService.Navigate(new AddEditPartnerPage(selected.ID));
            }
        }
    }

    public class PartnerView
    {
        public int ID { get; set; }
        public string PartnerType { get; set; }
        public string PartnerName { get; set; }
        public string Director { get; set; }
        public string Phone { get; set; }
        public int Rating { get; set; }
        public int Discount { get; set; }
        public string DisplayTypeAndName => $"{PartnerType} | {PartnerName}";
    }
}
using System.Windows;
using MasterPaul.Pages;

namespace MasterPaul
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new PartnersPage());
        }
    }
}
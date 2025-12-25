using MasterPaul.Classes;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace MasterPaul.Pages
{
    public partial class MaterialCalculationPage : Page
    {
        public MaterialCalculationPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new PartnerDBEntities())
                {
                    CmbProductType.ItemsSource = context.ProductTypes.ToList();
                    CmbMaterialType.ItemsSource = context.MaterialTypes.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbProductType.SelectedValue == null) throw new Exception("Выберите тип продукции");
                if (CmbMaterialType.SelectedValue == null) throw new Exception("Выберите тип материала");

                if (string.IsNullOrWhiteSpace(TxtCount.Text) ||
                    string.IsNullOrWhiteSpace(TxtParam1.Text) ||
                    string.IsNullOrWhiteSpace(TxtParam2.Text))
                {
                    throw new Exception("Заполните все числовые поля");
                }

                if (!int.TryParse(TxtCount.Text, out int count)) throw new Exception("Количество должно быть целым числом");

                double param1 = Convert.ToDouble(TxtParam1.Text.Replace(".", ","));
                double param2 = Convert.ToDouble(TxtParam2.Text.Replace(".", ","));

                int prodTypeId = (int)CmbProductType.SelectedValue;
                int matTypeId = (int)CmbMaterialType.SelectedValue;

                var calculator = new MaterialCalculator();
                int result = calculator.CalculateMaterial(prodTypeId, matTypeId, count, param1, param2);

                if (result == -1)
                {
                    MessageBox.Show("Ошибка расчета (возможно некорректные параметры)");
                    TxtResult.Text = "Ошибка";
                }
                else
                {
                    TxtResult.Text = result.ToString() + " шт";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnlyInt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
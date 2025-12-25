using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MasterPaul.Pages
{
    public partial class AddEditPartnerPage : Page
    {
        private int? _partnerId = null;
        private Partners _currentPartner = null;

        public AddEditPartnerPage(int? partnerId)
        {
            InitializeComponent();
            _partnerId = partnerId;
            LoadTypes();

            if (_partnerId.HasValue)
            {
                LoadData();
                BtnHistory.Visibility = Visibility.Visible;
                TitleText.Text = "Редактирование партнера";
            }
            else
            {
                _currentPartner = new Partners();
                BtnHistory.Visibility = Visibility.Collapsed;
                TitleText.Text = "Добавление партнера";
            }
        }

        private void LoadTypes()
        {
            using (var context = new PartnerDBEntities())
            {
                CmbType.ItemsSource = context.PartnerTypes.ToList();
            }
        }

        private void LoadData()
        {
            using (var context = new PartnerDBEntities())
            {
                _currentPartner = context.Partners.Find(_partnerId);
                if (_currentPartner != null)
                {
                    TxtName.Text = _currentPartner.PartnerName;
                    TxtRating.Text = _currentPartner.Rating.ToString();
                    TxtAddress.Text = _currentPartner.Address;
                    TxtDirector.Text = $"{_currentPartner.DirectorSurname} {_currentPartner.DirectorName} {_currentPartner.DirectorPatronymic}".Trim();
                    TxtPhone.Text = _currentPartner.Phone;
                    TxtEmail.Text = _currentPartner.Email;
                    CmbType.SelectedValue = _currentPartner.PartnerTypeID;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtName.Text)) throw new Exception("Введите название");
                if (string.IsNullOrWhiteSpace(TxtDirector.Text)) throw new Exception("Введите ФИО");
                if (!int.TryParse(TxtRating.Text, out int rating) || rating < 0) throw new Exception("Рейтинг: положительное число");

                using (var context = new PartnerDBEntities())
                {
                    if (_partnerId.HasValue)
                        _currentPartner = context.Partners.Find(_partnerId);
                    else
                        _currentPartner = new Partners();

                    _currentPartner.PartnerName = TxtName.Text;
                    _currentPartner.Rating = rating;
                    _currentPartner.Address = TxtAddress.Text;
                    _currentPartner.Phone = TxtPhone.Text;
                    _currentPartner.Email = TxtEmail.Text;
                    _currentPartner.PartnerTypeID = (int)CmbType.SelectedValue;

                    string[] fio = TxtDirector.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    _currentPartner.DirectorSurname = fio[0];
                    _currentPartner.DirectorName = fio.Length > 1 ? fio[1] : "";
                    _currentPartner.DirectorPatronymic = fio.Length > 2 ? fio[2] : null;

                    if (!_partnerId.HasValue)
                        context.Partners.Add(_currentPartner);

                    context.SaveChanges();
                }

                MessageBox.Show("Данные сохранены!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HistoryPage(_partnerId.Value));
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
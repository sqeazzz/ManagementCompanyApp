using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ManagementCompanyApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для PartnersPage.xaml
    /// </summary>
    public partial class PartnersPage : Page
    {
        public PartnersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    var partners = db.FlatOwner
                        .Include("Owner")
                        .Include("Flat")
                        .Include("Flat.House")
                        .Select(fo => new
                        {
                            OwnerFullName = fo.Owner.FullName,
                            Phone = fo.Owner.Phone,
                            FlatNumber = fo.Flat.FlatNumber,
                            Address = fo.Flat.House.Address
                        })
                        .ToList();

                    PartnersList.ItemsSource = partners;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки партнёров: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OpenRequests_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RequestsPage());
        }
    }
}

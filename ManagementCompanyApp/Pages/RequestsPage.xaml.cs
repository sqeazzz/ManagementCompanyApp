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
    /// Логика взаимодействия для RequestsPage.xaml
    /// </summary>
    public partial class RequestsPage : Page
    {
        public RequestsPage()
        {
            InitializeComponent();
            LoadData();

           
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }




        private void LoadData()
        {
            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    var items = db.Request
                        .Include("Flat")
                        .Include("Flat.House")
                        .Include("Employee")
                        .Include("RequestStatus")
                        .Select(r => new
                        {
                            r.RequestId,
                            Address = r.Flat.House.Address,
                            FlatNumber = r.Flat.FlatNumber,
                            r.ApplicantName,
                            r.ApplicantPhone,
                            StatusName = r.RequestStatus.Name,
                            EmployeeName = r.Employee != null ? r.Employee.FullName : "",
                            r.CreatedAt
                        })
                        .OrderByDescending(x => x.CreatedAt)
                        .ToList();

                    RequestsList.ItemsSource = items;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить список заявок.\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new EditRequestPage(null));
        }

        

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            dynamic selected = RequestsList.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите заявку для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int requestId = selected.RequestId;

            var confirm = MessageBox.Show(
                "Вы уверены, что хотите удалить выбранную заявку?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    var entity = db.Request.Find(requestId);
                    if (entity == null)
                    {
                        MessageBox.Show("Заявка не найдена в базе данных.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    db.Request.Remove(entity);
                    db.SaveChanges();
                }

                LoadData();
                MessageBox.Show("Заявка удалена.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось удалить заявку.\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void History_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new HistoryPage());
        }

        private void RequestsList_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (RequestsList.SelectedItem != null)
            {
                dynamic selected = RequestsList.SelectedItem;
                int requestId = selected.RequestId;
                NavigationService?.Navigate(new EditRequestPage(requestId));
            }
        }



        
    }
}


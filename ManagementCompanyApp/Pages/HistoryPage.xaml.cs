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
    /// Логика взаимодействия для HistoryPage.xaml
    /// </summary>
    public partial class HistoryPage : Page
    {
        public HistoryPage()
        {
            InitializeComponent();
            LoadFilters();
            LoadHistory();
        }

        private void LoadFilters()
        {
            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    var employees = db.Employee
                        .OrderBy(e => e.FullName)
                        .ToList();
                    employees.Insert(0, new Employee { EmployeeId = 0, FullName = "Все сотрудники" });
                    EmployeeComboBox.ItemsSource = employees;
                    EmployeeComboBox.SelectedIndex = 0;

                    var houses = db.House
                        .OrderBy(h => h.Address)
                        .ToList();
                    houses.Insert(0, new House { HouseId = 0, Address = "Все адреса" });
                    HouseComboBox.ItemsSource = houses;
                    HouseComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить фильтры.", ex);
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                int employeeId = (EmployeeComboBox.SelectedValue is int eId) ? eId : 0;
                int houseId = (HouseComboBox.SelectedValue is int hId) ? hId : 0;

                using (var db = new ManagementCompanyDBEntities())
                {
                    var query = db.Request
                        .Include("Flat.House")
                        .Include("Employee")
                        .Include("RequestStatus")
                        .AsQueryable();

                    if (employeeId != 0)
                    {
                        query = query.Where(r => r.EmployeeId == employeeId);
                    }

                    if (houseId != 0)
                    {
                        query = query.Where(r => r.Flat.HouseId == houseId);
                    }

                    HistoryDataGrid.ItemsSource = query
                        .Select(r => new
                        {
                            r.RequestId,
                            Address = r.Flat.House.Address,
                            FlatNumber = r.Flat.FlatNumber,
                            r.ApplicantName,
                            r.ApplicantPhone,
                            r.ProblemDescription,
                            Status = r.RequestStatus.Name,
                            Employee = r.Employee != null ? r.Employee.FullName : "",
                            r.CreatedAt,
                            r.UpdatedAt
                        })
                        .OrderByDescending(x => x.CreatedAt)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить историю заявок.", ex);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private static void ShowError(string text, Exception ex)
        {
            MessageBox.Show($"{text}\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}


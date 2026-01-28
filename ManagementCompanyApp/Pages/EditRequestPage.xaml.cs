using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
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
using System.Xml.Linq;

namespace ManagementCompanyApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditRequestPage.xaml
    /// </summary>
    public partial class EditRequestPage : Page
    {
        private readonly int? requestId;

        public EditRequestPage(int? requestId = null)
        {
            InitializeComponent();
            this.requestId = requestId;

            Title = requestId.HasValue ? "Редактирование заявки" : "Добавление заявки";

            LoadDictionaries();

            if (requestId.HasValue)
            {
                LoadRequest(requestId.Value);
            }
        }

        private void LoadDictionaries()
        {
            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    HouseComboBox.ItemsSource = db.House
                        .OrderBy(h => h.Address)
                        .ToList();

                    EmployeeComboBox.ItemsSource = db.Employee
                        .OrderBy(e => e.FullName)
                        .ToList();

                    StatusComboBox.ItemsSource = db.RequestStatus
                        .OrderBy(s => s.Name)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить справочники (дома/сотрудники/статусы).", ex);
            }
        }

        private void LoadRequest(int id)
        {
            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    var request = db.Request.Find(id);
                    if (request == null)
                    {
                        ShowInfo("Заявка не найдена.");
                        NavigationService?.GoBack();
                        return;
                    }

                    ApplicantNameTextBox.Text = request.ApplicantName;
                    ApplicantPhoneTextBox.Text = request.ApplicantPhone;
                    ProblemDescriptionTextBox.Text = request.ProblemDescription;

                    EmployeeComboBox.SelectedValue = request.EmployeeId;
                    StatusComboBox.SelectedValue = request.RequestStatusId;

                    var flat = db.Flat.Find(request.FlatId);
                    if (flat != null)
                    {
                        HouseComboBox.SelectedValue = flat.HouseId;
                        FlatNumberTextBox.Text = flat.FlatNumber.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить данные заявки.", ex);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (HouseComboBox.SelectedValue == null)
            {
                ShowInfo("Выберите дом (адрес).");
                return;
            }

            if (!int.TryParse(FlatNumberTextBox.Text?.Trim(), out int flatNumber) || flatNumber <= 0)
            {
                ShowInfo("Введите корректный номер квартиры (целое число больше 0).");
                return;
            }

            string applicantName = ApplicantNameTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(applicantName))
            {
                ShowInfo("Введите ФИО заявителя.");
                return;
            }

            string problem = ProblemDescriptionTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(problem))
            {
                ShowInfo("Введите описание проблемы.");
                return;
            }

            if (StatusComboBox.SelectedValue == null)
            {
                ShowInfo("Выберите статус заявки.");
                return;
            }

            int houseId = (int)HouseComboBox.SelectedValue;
            int statusId = (int)StatusComboBox.SelectedValue;
            int? employeeId = EmployeeComboBox.SelectedValue as int?;

            try
            {
                using (var db = new ManagementCompanyDBEntities())
                {
                    var flat = db.Flat.FirstOrDefault(f => f.HouseId == houseId && f.FlatNumber == flatNumber);
                    if (flat == null)
                    {
                        ShowInfo("Квартира не найдена в выбранном доме. Проверь номер квартиры.");
                        return;
                    }

                    Request request;

                    if (requestId.HasValue)
                    {
                        request = db.Request.Find(requestId.Value);
                        if (request == null)
                        {
                            ShowInfo("Заявка не найдена (возможно, была удалена).");
                            return;
                        }
                        request.UpdatedAt = DateTime.Now;
                    }
                    else
                    {
                        request = new Request
                        {
                            CreatedAt = DateTime.Now
                        };
                        db.Request.Add(request);
                    }

                    request.FlatId = flat.FlatId;
                    request.ApplicantName = applicantName;
                    request.ApplicantPhone = ApplicantPhoneTextBox.Text?.Trim();
                    request.ProblemDescription = problem;
                    request.EmployeeId = employeeId;
                    request.RequestStatusId = statusId;

                    db.SaveChanges();
                }

                ShowInfo("Сохранено.");
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось сохранить заявку.", ex);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void HouseComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private static void ShowError(string text, Exception ex)
        {
            MessageBox.Show($"{text}\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

}


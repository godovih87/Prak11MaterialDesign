using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class RegistrationPage : Page
    {
        private readonly MainWindow _main;
        public Doctor doctor;

        public RegistrationPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            DataContext = _main.CurrentDoctor;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (Pass1.Password != Pass2.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            int newId = _main.GetNextId("D", 5);
            if (newId == -1)
            {
                MessageBox.Show("Ошибка генерации ID");
                return;
            }

            doctor = new Doctor
            {
                Id = newId,
                LastName = LastNameBox.Text,
                Name = NameBox.Text,
                MiddleName = MiddleNameBox.Text,
                Specialisation = SpecBox.Text,
                Password = Pass1.Password
            };

            if (_main.SaveToFile(doctor, newId, "D"))
            {
                MessageBox.Show($"Регистрация успешна! Ваш ID: {newId}");
                _main.UpdateSystemInfo();
                NavigationService.Navigate(new LoginPage(_main));
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

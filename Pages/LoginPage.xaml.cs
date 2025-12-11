using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class LoginPage : Page
    {
        public readonly MainWindow _main;
        public Doctor current;
        public LoginPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            current = _main.CurrentDoctor;
            DataContext = current;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string id = IdBox.Text;
            string password = PasswordBox.Password;

            if (!int.TryParse(id, out int doctorId))
            {
                MessageBox.Show("ID должен быть числом");
                return;
            }

            var doctor = _main.LoadFromFile<Doctor>(doctorId, "D");
            if (doctor == null)
            {
                MessageBox.Show("Пользователь не найден");
                return;
            }

            if (doctor.Password == password)
            {
                _main.CurrentDoctor = doctor;
                MessageBox.Show($"Добро пожаловать, {doctor.LastName}!");
                NavigationService.Navigate(new MainPage(_main));
            }
            else
            {
                MessageBox.Show("Неверный пароль");
            }
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            _main.Navigate(new RegistrationPage(_main));
        }
    }
}

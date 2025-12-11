using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class CreatePatientPage : Page
    {
        public readonly MainWindow _main;
        public Patient current;
        public Patient patient = new Patient();
        public CreatePatientPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            current = _main.CurrentPatient;
            DataContext = current;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(BirthdayBox.Text))
            {
                MessageBox.Show("Фамилия, имя и дата рождения обязательны!");
                return;
            }

            if (!DateTime.TryParseExact(BirthdayBox.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out _))
            {
                MessageBox.Show("Неверный формат даты! Используйте дд.мм.гггг");
                return;
            }

            int newId = _main.GetNextId("P", 7);
            patient = new Patient
            {
                Id = newId,
                LastName = LastNameBox.Text,
                Name = NameBox.Text,
                MiddleName = MiddleNameBox.Text,
                Birthday = BirthdayBox.Text,
                PhoneNumber = PhoneBox.Text

            };

            if (_main.SaveToFile(patient, newId, "P"))
            {
                MessageBox.Show($"Пациент создан! ID: {newId}");
                _main.UpdateSystemInfo();
                _main.Navigate(new MainPage(_main));
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage(_main));
        }
    }
}

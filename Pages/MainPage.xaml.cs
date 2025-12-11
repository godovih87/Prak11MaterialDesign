using System.Collections.ObjectModel;
using System.DirectoryServices.ActiveDirectory;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class MainPage : Page
    {

        public ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();
        public Patient SelectedPatient { get; set; }

        private const string DataPath = "Data";
        public readonly MainWindow _main;
        public Doctor CurrentDoctor { get; set; }
        public MainPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            CurrentDoctor = main.CurrentDoctor;
            DataContext = this;
            LoadPatients();
        }
        private void LoadPatients()
        {
            if (!Directory.Exists(DataPath)) return;

            var files = Directory.GetFiles(DataPath, "P_*.json");
            foreach (var file in files)
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var p = JsonSerializer.Deserialize<Patient>(json);
                    if (p != null)
                        Patients.Add(p);
                }
                catch (Exception ex)
                {
                }
            }
        }

        private void CreatePatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatientPage(_main));
        }

        private void Appointment_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента!");
                return;
            }
            NavigationService.Navigate(new AppointmentPage(_main, SelectedPatient, _main.CurrentDoctor));
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента для редактирования!");
                return;
            }
            NavigationService.Navigate(new EditPatientPage(SelectedPatient));
        }
    }
}

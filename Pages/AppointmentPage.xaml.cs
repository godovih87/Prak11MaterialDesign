using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class AppointmentPage : Page
    {
        public readonly MainWindow _main;
        public Patient CurrentPatient { get; set; }
        public Doctor CurrentDoctor { get; set; }
        private const string DataPath = "Data";
        public Appointment newest { get; set; } = new Appointment();

        public AppointmentPage(MainWindow main, Patient patient, Doctor doctor)
        {
            InitializeComponent();
            _main = main;
            CurrentPatient = patient;
            CurrentDoctor = doctor;
            DataContext = this;
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DiagnosisBox.Text))
            {
                MessageBox.Show("Введите диагноз!");
                return;
            }

            newest = new Appointment
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorId = CurrentDoctor.Id,
                DoctorFullName = $"{CurrentDoctor.LastName} {CurrentDoctor.Name} {CurrentDoctor.MiddleName}",
                Diagnosis = DiagnosisBox.Text,
                Recomendations = RecomendBox.Text
            };

            CurrentPatient.AppointmentStories.Add(newest);
            SaveToFile(CurrentPatient);

            MessageBox.Show("Приём сохранён!");
            DiagnosisBox.Clear();
            RecomendBox.Clear();
        }

        private void SaveToFile(Patient p)
        {
            string filePath = Path.Combine(DataPath, $"P_{p.Id}.json");
            var json = JsonSerializer.Serialize(p, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(CurrentPatient));
        }

        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class EditPatientPage : Page
    {

        public Patient CurrentPatient { get; set; }
        private const string DataPath = "Data";


        public EditPatientPage(Patient patient)
        {
            InitializeComponent();

            CurrentPatient = patient;
            DataContext = this;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string filePath = Path.Combine(DataPath, $"P_{CurrentPatient.Id}.json");
            var json = JsonSerializer.Serialize(CurrentPatient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
            MessageBox.Show("Данные пациента сохранены!");
            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}

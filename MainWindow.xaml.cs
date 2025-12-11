using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private const string DataPath = "Data";

        public Doctor CurrentDoctor { get; set; } = new Doctor();

        public Patient CurrentPatient { get; set; } = new Patient();
        public Appointment appointment { get; set; } = new Appointment();

        private int _userCount;
        public int UserCount
        {
            get => _userCount;
            set { _userCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalFileCount)); }
        }

        private int _patientCount;
        public int PatientCount
        {
            get => _patientCount;
            set { _patientCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalFileCount)); }
        }

        public int TotalFileCount => UserCount + PatientCount;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            ThemeHelper.ApplySaved();
            if (!Directory.Exists(DataPath))
                Directory.CreateDirectory(DataPath);

            UpdateSystemInfo();

            MainFrame.Navigate(new Pages.LoginPage(this));
        }
        private void ChangeThemeButton_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }
        public void Navigate(System.Windows.Controls.Page page)
        {
            MainFrame.Navigate(page);
        }
        public void UpdateSystemInfo()
        {
            try
            {
                UserCount = Directory.GetFiles(DataPath, "D_*.json").Length;
                PatientCount = Directory.GetFiles(DataPath, "P_*.json").Length;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статистики: {ex.Message}");
            }
        }
        public bool SaveToFile<T>(T obj, int id, string prefix)
        {
            string filePath = Path.Combine(DataPath, $"{prefix}_{id}.json");
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(obj, options);
                File.WriteAllText(filePath, json);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка записи файла {filePath}: {ex.Message}");
                return false;
            }
        }
        public T LoadFromFile<T>(int id, string prefix) where T : new()
        {
            string filePath = Path.Combine(DataPath, $"{prefix}_{id}.json");
            if (!File.Exists(filePath)) return default;

            try
            {
                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<T>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла {filePath}: {ex.Message}");
                return default;
            }
        }
        public int GetNextId(string prefix, int idLength)
        {
            try
            {
                var files = Directory.GetFiles(DataPath, $"{prefix}_*.json");
                if (files.Length == 0)
                    return (int)Math.Pow(10, idLength - 1);

                var lastId = files
                    .Select(f => Path.GetFileNameWithoutExtension(f).Split('_').Last())
                    .Where(idStr => Regex.IsMatch(idStr, $"^\\d{{{idLength}}}$"))
                    .Select(idStr => int.TryParse(idStr, out var id) ? id : 0)
                    .Max();

                return lastId + 1;
            }
            catch
            {
                return -1;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}

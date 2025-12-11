using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace WpfApp1.Models
{
    public class Patient : INotifyPropertyChanged
    {
        private int _id;
        private string _name = "Нет данных";
        private string _lastName = "Нет данных";
        private string _middleName = "Нет данных";
        private string _birthday = "01.01.1950";
        private string _phoneNumber = "Нет данных";
        private ObservableCollection<Appointment> _appointmentStories = new();

        public int Id { get => _id; set { if (_id == value) return; _id = value; OnPropertyChanged(); } }
        public string Name { get => _name; set { if (_name == value) return; _name = value; OnPropertyChanged(); } }
        public string LastName { get => _lastName; set { if (_lastName == value) return; _lastName = value; OnPropertyChanged(); } }
        public string MiddleName { get => _middleName; set { if (_middleName == value) return; _middleName = value; OnPropertyChanged(); } }
        public string Birthday 
        { 
            get => _birthday;
            set 
            { 
                if (_birthday == value) 
                    return; 
                _birthday = value; 
                OnPropertyChanged(); 
            } 
        }
        public string PhoneNumber { get => _phoneNumber; set { if (_phoneNumber == value) return; _phoneNumber = value; OnPropertyChanged(); } }

        public ObservableCollection<Appointment> AppointmentStories
        {
            get => _appointmentStories;
            set { if (_appointmentStories == value) return; _appointmentStories = value; OnPropertyChanged(); }
        }

        public string DaysSinceLastAppointment
        {
            get
            {
                if (AppointmentStories == null || AppointmentStories.Count == 0)
                    return "Первый прием в клинике";

                var last = AppointmentStories
                    .Select(a =>
                    {
                        if (DateTime.TryParse(a.Date, out var date))
                            return date;
                        return DateTime.MinValue;
                    })
                    .Where(d => d > DateTime.MinValue)
                    .Max();
                if (last == DateTime.MinValue)
                    return "Первый прием в клинике";

                var days = (DateTime.Now.Date - last.Date).Days;

                return days == 0
                    ? "Сегодня"
                    : $"Прошло {days} дн.";
            }
        }

        public string AgeStatus
        {
            get
            {
                if (DateTime.TryParseExact(_birthday, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate))
                {
                    var today = DateTime.Today;
                    var age = today.Year - birthDate.Year;
                    if (birthDate.Date > today.AddYears(-age)) age--;
                    var status = age >= 18 ? "Совершеннолетний" : "Несовершеннолетний";
                    return $"Количество лет ({age}) \n({status})";
                }
                return "Количество лет (неизвестно) \n (неизвестно)";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));


    }
}
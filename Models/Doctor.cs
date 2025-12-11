using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp1.Models
{
    public class Doctor : INotifyPropertyChanged
    {
        private int _id;
        private string _name = "Не авторизован";
        private string _lastName = "Гость";
        private string _middleName = "";
        private string _specialisation = "Нет данных";
        private string _password = "";

        public int Id { get => _id; set { if (_id == value) return; _id = value; OnPropertyChanged(); } }
        public string Name { get => _name; set { if (_name == value) return; _name = value; OnPropertyChanged(); } }
        public string LastName { get => _lastName; set { if (_lastName == value) return; _lastName = value; OnPropertyChanged(); } }
        public string MiddleName { get => _middleName; set { if (_middleName == value) return; _middleName = value; OnPropertyChanged(); } }
        public string Specialisation { get => _specialisation; set { if (_specialisation == value) return; _specialisation = value; OnPropertyChanged(); } }
        public string Password { get => _password; set { if (_password == value) return; _password = value; OnPropertyChanged(); } }

        public void Clear()
        {
            Id = 0;
            Name = "Не авторизован";
            LastName = "Гость";
            MiddleName = "";
            Specialisation = "Нет данных";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        
    }
}
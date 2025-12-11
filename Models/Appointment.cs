using System;

namespace WpfApp1.Models
{
    public class Appointment
    {
        public string Date { get; set; } = DateTime.Now.ToString("dd.MM.yyyy");
        public int DoctorId { get; set; }
        public string DoctorFullName { get; set; } = "";
        public string Diagnosis { get; set; } = "Заполните";
        public string Recomendations { get; set; } = "Заполните";
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace WpfApp1.Converters
{
    class AgeConverter:IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            const int AdulthoodAge = 18;
            bool result = DateTime.TryParse((string?)value, out DateTime birthDate);
      
            if (!result)
            {
                return "Некорректная дата";
            }

            DateTime today = DateTime.Today;

            
            if (birthDate > today)
            {
                return "Дата рождения в будущем";
            }

            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            int actualAdulthoodAge = AdulthoodAge;
            if (parameter != null && int.TryParse(parameter.ToString(), out int paramAge))
            {
                actualAdulthoodAge = paramAge;
            }

            bool isAdult = age >= actualAdulthoodAge;
            string status = isAdult ? "Совершеннолетний" : "Несовершеннолетний";

            return $"Возраст: {age} ({status})";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
          
            throw new NotImplementedException();
        }
    }
}

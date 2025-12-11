using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace WpfApp1.Converters
{
    class PhoneNumberConverterI : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return string.Empty;

            string digits = new string(value.ToString().Where(char.IsDigit).ToArray());

            if (digits.Length != 11 || digits[0] != '8')
                return value.ToString();

            return $"{digits[0]} ({digits.Substring(1, 3)}) {digits.Substring(4, 3)} {digits.Substring(7, 2)} {digits.Substring(9, 2)}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            return new string(value.ToString().Where(char.IsDigit).ToArray());
        }

    }
}

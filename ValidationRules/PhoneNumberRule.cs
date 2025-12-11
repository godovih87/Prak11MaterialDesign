using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp1.ValidationRules
{
    public class PhoneNumberRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Телефон обязателен для заполнения");
            }

            if (!long.TryParse(input, out long PhoneNumber))
            {
                return new ValidationResult(false, "Телефон должен содержать только цифры");
            }

            string digits = PhoneNumber.ToString();
            if (digits.Length < 11)
            {
                return new ValidationResult(false, "Номер телефона должен содержать не менее 11 цифр");
            }

            if (digits.StartsWith('7'))
            {
                return new ValidationResult(false, "Номер телефона должен начинаться с 8");
            }

            return ValidationResult.ValidResult;
        }
    }
}

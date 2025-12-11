using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp1.ValidationRules
{
    public class LettersOnlyRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Поле обязательно для заполнения");
            }

            if (!Regex.IsMatch(input, @"^[а-яА-ЯёЁ\s]+$"))
            {
                return new ValidationResult(false, "Поле должно содержать только русские буквы");
            }

            if (input.Length < 2)
            {
                return new ValidationResult(false, "Поле должно содержать минимум 2 символа");
            }

            return ValidationResult.ValidResult;
        }
    }
}

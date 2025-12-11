using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp1
{
    public static class ThemeHelper
    {
        private static readonly string ThemeFile = "theme.txt";

        public static void ApplySaved()
        {
            string theme = File.Exists(ThemeFile) ? File.ReadAllText(ThemeFile) : "Light";
            Apply(theme);
        }

        public static void Toggle()
        {
            string current = File.Exists(ThemeFile) ? File.ReadAllText(ThemeFile) : "Light";
            string newTheme = current == "Light" ? "Dark" : "Light";
            Apply(newTheme);
            File.WriteAllText(ThemeFile, newTheme);
        }

        public static void Apply(string theme)
        {
            var appResources = Application.Current.Resources.MergedDictionaries;

            
            var existingColors = appResources.FirstOrDefault(d => d.Source != null &&
                (d.Source.OriginalString.Contains("ColorsDark.xaml") || d.Source.OriginalString.Contains("ColorsLight.xaml")));
            if (existingColors != null) appResources.Remove(existingColors);

            
            string themePath = theme == "Dark" ? "Styles/Theme/ColorsDark.xaml" : "Styles/Theme/ColorsLight.xaml";
            appResources.Add(new ResourceDictionary { Source = new Uri(themePath, UriKind.Relative) });

            
            foreach (Window window in Application.Current.Windows)
            {
                var windowResources = window.Resources.MergedDictionaries;
                var existingWindowColors = windowResources.FirstOrDefault(d => d.Source != null &&
                    (d.Source.OriginalString.Contains("ColorsDark.xaml") || d.Source.OriginalString.Contains("ColorsLight.xaml")));
                if (existingWindowColors != null) windowResources.Remove(existingWindowColors);
                windowResources.Add(new ResourceDictionary { Source = new Uri(themePath, UriKind.Relative) });
            }
        }
    }
}
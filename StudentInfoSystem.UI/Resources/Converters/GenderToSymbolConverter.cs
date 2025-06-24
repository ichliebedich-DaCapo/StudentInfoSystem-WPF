using System;
using System.Globalization;
using System.Windows.Data;
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.UI.Resources.Converters
{
    public class GenderToSymbolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Gender gender)
            {
                return gender switch
                {
                    Gender.Male => "👨",
                    Gender.Female => "👩",
                    _ => "👤"
                };
            }
            return "👤";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
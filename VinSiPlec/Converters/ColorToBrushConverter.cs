using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinSiPlec.Converters
{
    public class ColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is string colorName)
            {
                return colorName.ToLower() switch
                {
                    "rosu" => Colors.Crimson,
                    "alb" => Colors.Gold,
                    "roze" => Colors.Pink,
                    _ => Colors.Gray
                };
            }
            return Colors.Gray;
        }
        public object ConvertBack(object value,Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

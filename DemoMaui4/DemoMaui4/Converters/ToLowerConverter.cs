using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoMaui4.Converters
{
    public class ToLowerConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return null;
            
          if(value is string text){
                return text.ToUpper();
           
          }
           return value.ToString();
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // throw new NotImplementedException();

            if (value == null) return null;

            if (value is string text)
            {
                return text.ToLower();

            }
            return value.ToString();
        }
    }
}

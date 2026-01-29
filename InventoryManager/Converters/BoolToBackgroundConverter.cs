using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace InventoryManager.Converters
{
    public class BoolToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isLowStock && isLowStock)
            {
                return new SolidColorBrush(Color.FromRgb(255, 235, 238)); // Light red background
            }
            return new SolidColorBrush(Color.FromRgb(250, 250, 250)); // Light gray background
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
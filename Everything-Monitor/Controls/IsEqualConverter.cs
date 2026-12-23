using System.Globalization;
using System.Windows.Data;

namespace EverythingMonitor.Controls;

/// <summary>Lets radio buttons choose one value of an enum.</summary>
internal sealed class IsEqualConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => Equals(value, parameter);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value is true ? parameter : Binding.DoNothing;
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CBoard.Windows.App.Views;

internal sealed class PillRadius : IValueConverter
{
	public static readonly PillRadius Instance = new PillRadius();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return new CornerRadius((value is double num) ? (num / 2.0) : 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}

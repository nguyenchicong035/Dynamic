using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace CBoard.Windows.App.Views;

internal sealed class AnyTrue : IMultiValueConverter
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<object, bool> A;

		internal bool A(object P_0)
		{
			if (P_0 is bool)
			{
				return (bool)P_0;
			}
			return false;
		}
	}

	public static readonly AnyTrue Instance = new AnyTrue();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return values.Any((object P_0) => P_0 is bool && (bool)P_0);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}

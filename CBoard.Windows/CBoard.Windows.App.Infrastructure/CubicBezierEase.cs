using System.Windows;
using System.Windows.Media.Animation;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Infrastructure;

public sealed class CubicBezierEase : EasingFunctionBase
{
	public static readonly DependencyProperty X1Property = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMD(), typeof(double), typeof(CubicBezierEase));

	public static readonly DependencyProperty Y1Property = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMd(), typeof(double), typeof(CubicBezierEase));

	public static readonly DependencyProperty X2Property = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aME(), typeof(double), typeof(CubicBezierEase), new PropertyMetadata(1.0));

	public static readonly DependencyProperty Y2Property = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMe(), typeof(double), typeof(CubicBezierEase), new PropertyMetadata(1.0));

	public double X1
	{
		get
		{
			return (double)GetValue(X1Property);
		}
		set
		{
			SetValue(X1Property, value);
		}
	}

	public double Y1
	{
		get
		{
			return (double)GetValue(Y1Property);
		}
		set
		{
			SetValue(Y1Property, value);
		}
	}

	public double X2
	{
		get
		{
			return (double)GetValue(X2Property);
		}
		set
		{
			SetValue(X2Property, value);
		}
	}

	public double Y2
	{
		get
		{
			return (double)GetValue(Y2Property);
		}
		set
		{
			SetValue(Y2Property, value);
		}
	}

	public CubicBezierEase()
	{
		base.EasingMode = EasingMode.EaseIn;
	}

	public CubicBezierEase(double x1, double y1, double x2, double y2)
		: this()
	{
		X1 = x1;
		Y1 = y1;
		X2 = x2;
		Y2 = y2;
	}

	protected override double EaseInCore(double normalizedTime)
	{
		return A(X1, Y1, X2, Y2, normalizedTime);
	}

	internal static double A(double P_0, double P_1, double P_2, double P_3, double P_4)
	{
		if (P_4 <= 0.0)
		{
			return 0.0;
		}
		if (P_4 >= 1.0)
		{
			return 1.0;
		}
		double num = 0.0;
		double num2 = 1.0;
		double num3 = P_4;
		for (int i = 0; i < 30; i++)
		{
			num3 = (num + num2) / 2.0;
			if (A(P_0, P_2, num3) < P_4)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return A(P_1, P_3, num3);
	}

	private static double A(double P_0, double P_1, double P_2)
	{
		double num = 1.0 - P_2;
		return 3.0 * P_0 * num * num * P_2 + 3.0 * P_1 * num * P_2 * P_2 + P_2 * P_2 * P_2;
	}

	protected override Freezable CreateInstanceCore()
	{
		return new CubicBezierEase();
	}
}

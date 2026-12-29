using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Views;

internal sealed class ShadowBorder : Border
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<(Color, double Opacity, double Radius, double Blur), Brush[]> A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct a
	{
		public (Color Color, double Opacity, double Radius, double Blur) A;
	}

	public static readonly DependencyProperty A = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dv(), Colors.Black);

	public static readonly DependencyProperty a = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DW(), 0.0);

	public static readonly DependencyProperty B = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dw(), 0.0);

	public static readonly DependencyProperty b = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DX(), 0.0);

	private static readonly ConcurrentDictionary<(Color, double Opacity, double Radius, double Blur), Brush[]> m_A = new ConcurrentDictionary<(Color, double, double, double), Brush[]>();

	public Color ShadowColor
	{
		get
		{
			return (Color)GetValue(ShadowBorder.A);
		}
		set
		{
			SetValue(ShadowBorder.A, color);
		}
	}

	public double ShadowBlur
	{
		get
		{
			return (double)GetValue(ShadowBorder.a);
		}
		set
		{
			SetValue(ShadowBorder.a, num);
		}
	}

	public double ShadowDepth
	{
		get
		{
			return (double)GetValue(B);
		}
		set
		{
			SetValue(B, num);
		}
	}

	public double ShadowOpacity
	{
		get
		{
			return (double)GetValue(b);
		}
		set
		{
			SetValue(b, num);
		}
	}

	protected override void OnRender(DrawingContext dc)
	{
		A(dc);
		base.OnRender(dc);
	}

	protected override HitTestResult? HitTestCore(PointHitTestParameters hitTestParameters)
	{
		if (!new Rect(base.RenderSize).Contains(hitTestParameters.HitPoint))
		{
			return null;
		}
		return base.HitTestCore(hitTestParameters);
	}

	private static DependencyProperty A<T>(string P_0, T P_1)
	{
		return DependencyProperty.Register(P_0, typeof(T), typeof(ShadowBorder), new FrameworkPropertyMetadata(P_1, FrameworkPropertyMetadataOptions.AffectsRender));
	}

	private void A(DrawingContext P_0)
	{
		double width = base.RenderSize.Width;
		double height = base.RenderSize.Height;
		double num = width;
		double shadowBlur = ShadowBlur;
		if (ShadowOpacity <= 0.0 || shadowBlur <= 0.0 || num <= 0.0 || height <= 0.0)
		{
			return;
		}
		double num2 = Math.Min(base.CornerRadius.TopLeft, Math.Min(num, height) / 2.0);
		Brush[] orAdd = ShadowBorder.m_A.GetOrAdd((ShadowColor, ShadowOpacity, num2, shadowBlur), A);
		double num3 = num2 + shadowBlur;
		double[] array = new double[3]
		{
			0.0 - shadowBlur,
			num2,
			num - num2
		};
		double[] array2 = new double[3]
		{
			0.0 - shadowBlur + ShadowDepth,
			num2 + ShadowDepth,
			height - num2 + ShadowDepth
		};
		double[] array3 = new double[3]
		{
			num3,
			num - 2.0 * num2,
			num3
		};
		double[] array4 = new double[3]
		{
			num3,
			height - 2.0 * num2,
			num3
		};
		int num4 = 0;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (i != 1 || j != 1)
				{
					Brush brush = orAdd[num4++];
					if (array3[j] > 0.0 && array4[i] > 0.0)
					{
						P_0.DrawRectangle(brush, null, new Rect(array[j], array2[i], array3[j], array4[i]));
					}
				}
			}
		}
	}

	private static Brush[] A((Color Color, double Opacity, double Radius, double Blur) shadow)
	{
		a a = default(a);
		a.A = shadow;
		double num = a.A.Blur / 3.0;
		GradientStopCollection gradientStopCollection = new GradientStopCollection();
		for (double num2 = Math.Max(0.0 - a.A.Radius, 0.0 - a.A.Blur); num2 < a.A.Blur; num2 += num / 2.0)
		{
			gradientStopCollection.Add(A(num2, A(num2 / num), ref a));
		}
		gradientStopCollection.Add(A(a.A.Blur, 0.0, ref a));
		Brush[] array = new Brush[8];
		int num3 = 0;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (i != 1 || j != 1)
				{
					Point point = new Point((j == 0) ? 1 : 0, (i == 0) ? 1 : 0);
					Brush brush = ((i != 1 && j != 1) ? ((GradientBrush)new RadialGradientBrush(gradientStopCollection)
					{
						Center = point,
						GradientOrigin = point,
						RadiusX = 1.0,
						RadiusY = 1.0
					}) : ((GradientBrush)new LinearGradientBrush(gradientStopCollection, point, (j == 1) ? new Point(point.X, 1.0 - point.Y) : new Point(1.0 - point.X, point.Y))));
					brush.Freeze();
					array[num3++] = brush;
				}
			}
		}
		return array;
	}

	private static double A(double P_0)
	{
		double num = 1.0 / (1.0 + 0.2316419 * Math.Abs(P_0));
		double num2 = Math.Exp((0.0 - P_0) * P_0 / 2.0) / Math.Sqrt(Math.PI * 2.0) * num * (0.31938153 + num * (-0.356563782 + num * (1.781477937 + num * (-1.821255978 + num * 1.330274429))));
		if (!(P_0 >= 0.0))
		{
			return 1.0 - num2;
		}
		return num2;
	}

	[CompilerGenerated]
	internal static GradientStop A(double P_0, double P_1, ref a P_2)
	{
		return new GradientStop(Color.FromArgb((byte)Math.Round((double)(int)P_2.A.Color.A * P_2.A.Opacity * P_1), P_2.A.Color.R, P_2.A.Color.G, P_2.A.Color.B), (P_2.A.Radius + P_0) / (P_2.A.Radius + P_2.A.Blur));
	}
}

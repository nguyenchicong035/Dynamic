using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using b;

namespace CBoard.Windows.App.Island;

internal sealed class StickerStage : Canvas
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<double, int, (double v, int i)> A;

		public static Func<(double, double), int, ((double, double) v, int i)> A;

		public static Func<double, int, (double v, int i)> a;

		public static Func<(double, double), int, ((double, double) v, int i)> a;

		public static Func<double, int, (double v, int i)> B;

		public static Func<(double, double), int, ((double, double) v, int i)> B;

		public static Func<(double, double, double), int, ((double, double, double) v, int i)> A;

		public static Func<(double, string), int, ((double, string) v, int i)> A;

		public static Func<(double Ms, double Value), (double Ms, double Value, IEasingFunction)> A;

		internal (double v, int i) A(double P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal ((double, double) v, int i) A((double, double) P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal (double v, int i) a(double P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal ((double, double) v, int i) a((double, double) P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal (double v, int i) B(double P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal ((double, double) v, int i) B((double, double) P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal ((double, double, double) v, int i) A((double, double, double) P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal ((double, string) v, int i) A((double, string) P_0, int P_1)
		{
			return (v: P_0, i: P_1);
		}

		internal (double Ms, double Value, IEasingFunction) A((double Ms, double Value) f)
		{
			return (Ms: f.Ms, Value: f.Value, null);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public DispatcherTimer A;

		public StickerStage A;

		public int A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Stop();
			if (this.A.m_A == this.A)
			{
				this.A.Children.Clear();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct B
	{
		public TranslateTransform A;

		public double A;

		public RotateTransform A;

		public ScaleTransform A;
	}

	[CompilerGenerated]
	private sealed class b
	{
		public Point A;

		public Canvas A;

		public double A;

		public double a;

		internal void A(FrameworkElement P_0, double P_1, double P_2, Action<FrameworkElement, TranslateTransform, ScaleTransform, RotateTransform, double, double> P_3)
		{
			C c = new C();
			c.A = this;
			c.A = P_0;
			TranslateTransform translateTransform = new TranslateTransform();
			ScaleTransform scaleTransform = new ScaleTransform(0.0, 0.0);
			RotateTransform rotateTransform = new RotateTransform();
			c.A.RenderTransformOrigin = new Point(0.5, 0.5);
			c.A.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)scaleTransform,
					(Transform)rotateTransform,
					(Transform)translateTransform
				}
			};
			c.A.Opacity = 0.0;
			c.A.Loaded += c.A;
			this.A.Children.Add(c.A);
			P_3(c.A, translateTransform, scaleTransform, rotateTransform, this.A + P_1, P_2);
		}

		internal void A(FrameworkElement P_0, double P_1, double P_2, double P_3)
		{
			A(P_0, P_2, P_3, new c
			{
				A = this,
				A = P_1
			}.A);
		}

		internal void A(FrameworkElement P_0, double P_1, double P_2, double P_3, double P_4)
		{
			A(P_0, P_3, P_4, new D
			{
				A = this,
				A = P_1,
				a = P_2
			}.A);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public FrameworkElement A;

		public b A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			Canvas.SetLeft(this.A, this.A.A.X - this.A.ActualWidth / 2.0);
			Canvas.SetTop(this.A, this.A.A.Y - this.A.ActualHeight / 2.0);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public double A;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (20.0, 1.0), (100.0, 0.0)));
			P_1.BeginAnimation(TranslateTransform.XProperty, a(P_4, P_5, (0.0, 0.0), (20.0, this.A * 0.3 * this.A.a), (100.0, this.A * this.A.a)));
			P_1.BeginAnimation(TranslateTransform.YProperty, a(P_4, P_5, (0.0, 0.0), (20.0, -14.0 * this.A.a), (100.0, -62.0 * this.A.a)));
			P_2.BeginAnimation(ScaleTransform.ScaleXProperty, a(P_4, P_5, (0.0, 0.4), (20.0, 1.0), (100.0, 1.05)));
			P_2.BeginAnimation(ScaleTransform.ScaleYProperty, a(P_4, P_5, (0.0, 0.4), (20.0, 1.0), (100.0, 1.05)));
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public double A;

		public double a;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			P_1.X = this.A * this.A.a;
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (25.0, 1.0), (70.0, 1.0), (100.0, 0.0)));
			P_1.BeginAnimation(TranslateTransform.YProperty, a(P_4, P_5, (0.0, a * this.A.a), (70.0, a * this.A.a), (100.0, (a - 8.0) * this.A.a)));
			P_2.BeginAnimation(ScaleTransform.ScaleXProperty, a(P_4, P_5, (0.0, 0.0), (25.0, 1.15), (70.0, 1.0), (100.0, 0.9)));
			P_2.BeginAnimation(ScaleTransform.ScaleYProperty, a(P_4, P_5, (0.0, 0.0), (25.0, 1.15), (70.0, 1.0), (100.0, 0.9)));
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public double A;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			P_1.X = this.A * this.A.a;
			double scaleX = (P_2.ScaleY = 1.0);
			P_2.ScaleX = scaleX;
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (20.0, 1.0), (100.0, 0.0)));
			P_1.BeginAnimation(TranslateTransform.YProperty, a(P_4, P_5, (0.0, 0.0), (100.0, 30.0 * this.A.a)));
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public double A;

		public double a;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			P_1.X = this.A * this.A.a;
			double scaleX = (P_2.ScaleY = 1.0);
			P_2.ScaleX = scaleX;
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (20.0, 1.0), (100.0, 0.0)));
			P_1.BeginAnimation(TranslateTransform.YProperty, a(P_4, P_5, (0.0, a * this.A.a), (100.0, (a + 30.0) * this.A.a)));
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public double A;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (30.0, 0.9), (100.0, 0.0)));
			P_1.BeginAnimation(TranslateTransform.XProperty, a(P_4, P_5, (0.0, this.A * this.A.a), (100.0, this.A * 1.6 * this.A.a)));
			P_1.BeginAnimation(TranslateTransform.YProperty, a(P_4, P_5, (0.0, -46.0 * this.A.a), (100.0, -64.0 * this.A.a)));
			P_2.BeginAnimation(ScaleTransform.ScaleXProperty, a(P_4, P_5, (0.0, 0.4), (100.0, 1.4)));
			P_2.BeginAnimation(ScaleTransform.ScaleYProperty, a(P_4, P_5, (0.0, 0.4), (100.0, 1.4)));
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public double A;

		public double a;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			P_1.X = this.A * this.A.a;
			P_1.Y = a * this.A.a;
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (50.0, 1.0), (100.0, 0.0)));
			P_2.BeginAnimation(ScaleTransform.ScaleXProperty, a(P_4, P_5, (0.0, 0.0), (50.0, 1.0), (100.0, 0.0)));
			P_2.BeginAnimation(ScaleTransform.ScaleYProperty, a(P_4, P_5, (0.0, 0.0), (50.0, 1.0), (100.0, 0.0)));
			P_3.BeginAnimation(RotateTransform.AngleProperty, a(P_4, P_5, (0.0, 0.0), (50.0, 45.0), (100.0, 0.0)));
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public double A;

		public double a;

		public double B;

		public b A;

		internal void A(FrameworkElement P_0, TranslateTransform P_1, ScaleTransform P_2, RotateTransform P_3, double P_4, double P_5)
		{
			double scaleX = (P_2.ScaleY = 1.0);
			P_2.ScaleX = scaleX;
			P_0.BeginAnimation(UIElement.OpacityProperty, a(P_4, P_5, (0.0, 0.0), (12.0, 1.0), (100.0, 0.0)));
			P_1.BeginAnimation(TranslateTransform.XProperty, a(P_4, P_5, (0.0, 0.0), (100.0, this.A * this.A.a)));
			P_1.BeginAnimation(TranslateTransform.YProperty, a(P_4, P_5, (0.0, 0.0), (100.0, a * this.A.a)));
			P_3.BeginAnimation(RotateTransform.AngleProperty, a(P_4, P_5, (0.0, 0.0), (100.0, B)));
		}
	}

	private const double m_A = 132.0;

	private const double m_a = 110.0;

	private const double m_B = 96.0;

	private const double m_b = 84.0;

	private const double m_C = 420.0;

	private const double m_c = 300.0;

	private const double m_D = 2100.0;

	private const double m_d = 580.0;

	private static readonly Color m_A = Color.FromRgb(byte.MaxValue, 92, 138);

	private static readonly Color m_a = Color.FromRgb(byte.MaxValue, 214, 10);

	private static readonly Color m_B = Color.FromRgb(100, 181, byte.MaxValue);

	private static readonly Color m_b = Color.FromRgb(161, 161, 170);

	private static readonly Color m_C = Color.FromRgb(byte.MaxValue, 159, 10);

	private static readonly Color m_c = Color.FromRgb(127, 166, 245);

	private static readonly Color[] m_A = new Color[6]
	{
		StickerStage.m_A,
		StickerStage.m_a,
		StickerStage.m_c,
		Color.FromRgb(48, 209, 88),
		StickerStage.m_C,
		Color.FromRgb(192, 132, 252)
	};

	private int m_A;

	public StickerStage()
	{
		base.IsHitTestVisible = false;
		base.ClipToBounds = false;
		base.Width = 348.0;
		base.Height = 172.0;
	}

	public void A(N P_0, TimeSpan P_1, bool P_2)
	{
		int A = ++this.m_A;
		base.Children.Clear();
		bool burst = P_0.Burst;
		double num = (burst ? 96.0 : 132.0);
		int num2 = P_0.Pets.Count + ((P_0.More > 0) ? 1 : 0);
		double num3 = (base.Width - ((double)num2 * num + (double)((num2 - 1) * 2))) / 2.0;
		double num4 = Math.Max(620.0, Math.Min(2520.0, P_1.TotalMilliseconds - 580.0));
		for (int i = 0; i < P_0.Pets.Count; i++)
		{
			FrameworkElement element = this.A(P_0.Pets[i], burst, P_2 || burst, i * 120, num4);
			Canvas.SetLeft(element, num3 + (double)i * (num + 2.0));
			Canvas.SetTop(element, 0.0);
			base.Children.Add(element);
		}
		if (P_0.More > 0)
		{
			Border border = StickerStage.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI() + P_0.More, (m?)null, 34.0);
			Canvas.SetLeft(border, num3 + (double)P_0.Pets.Count * (num + 2.0) + 6.0);
			Canvas.SetTop(border, num / 2.0 - 17.0);
			base.Children.Add(border);
			StickerStage.A(border, 500.0, num4);
		}
		DispatcherTimer A2 = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(num4 + 580.0 + 50.0)
		};
		A2.Tick += delegate
		{
			A2.Stop();
			if (this.m_A == A)
			{
				base.Children.Clear();
			}
		};
		A2.Start();
	}

	public void A()
	{
		this.m_A++;
		base.Children.Clear();
	}

	private FrameworkElement A(m P_0, bool P_1, bool P_2, double P_3, double P_4)
	{
		double num = (P_1 ? 96.0 : 132.0);
		Image image = new Image
		{
			Source = h.A(P_0.Pet, P_0.Face),
			Height = (P_1 ? 84.0 : 110.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Bottom,
			RenderTransformOrigin = new Point(0.5, 1.0),
			Effect = new DropShadowEffect
			{
				Color = Colors.Black,
				BlurRadius = 18.0,
				ShadowDepth = 14.0,
				Direction = 270.0,
				Opacity = 0.35,
				RenderingBias = RenderingBias.Performance
			}
		};
		Canvas canvas = new Canvas
		{
			IsHitTestVisible = false
		};
		Grid element = new Grid
		{
			Width = num,
			Height = num,
			Children = 
			{
				(UIElement)image,
				(UIElement)canvas
			}
		};
		StackPanel stackPanel = new StackPanel
		{
			Children = { (UIElement)element }
		};
		if (P_2)
		{
			stackPanel.Children.Add(A(P_0.From.Name, P_0, 26.0));
		}
		ScaleTransform scaleTransform = new ScaleTransform(1.0, 1.0);
		TranslateTransform translateTransform = new TranslateTransform();
		stackPanel.RenderTransformOrigin = new Point(0.5, 0.0);
		stackPanel.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)scaleTransform,
				(Transform)translateTransform
			}
		};
		if (!Motion.Enabled)
		{
			stackPanel.Opacity = 0.0;
			stackPanel.BeginAnimation(UIElement.OpacityProperty, A(P_4));
			image.Effect = null;
			return stackPanel;
		}
		stackPanel.Opacity = 0.0;
		stackPanel.BeginAnimation(UIElement.OpacityProperty, A(P_4, P_3, 200.0, 580.0));
		translateTransform.BeginAnimation(TranslateTransform.YProperty, A(P_3, P_4 + 580.0, (Ms: 0.0, Value: -48.0), (Ms: 420.0, Value: 0.0, Ease: Motion.SpringIsland), (Ms: P_4 - P_3, Value: 0.0), (Ms: P_4 - P_3 + 580.0, Value: -48.0, Ease: Motion.EaseOut)));
		DoubleAnimationUsingKeyFrames animation = A(P_3, P_4 + 580.0, (Ms: 0.0, Value: 0.2), (Ms: 420.0, Value: 1.0, Ease: Motion.SpringIsland), (Ms: P_4 - P_3, Value: 1.0), (Ms: P_4 - P_3 + 580.0, Value: 0.2, Ease: Motion.EaseOut));
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		A(P_0.Face, image, P_3 + 300.0);
		A(P_0.Face, canvas, num, P_3, P_1 ? 0.75 : 1.0);
		return stackPanel;
	}

	private static void A(string P_0, Image P_1, double P_2)
	{
		B b = default(B);
		b.A = P_2;
		b.A = new RotateTransform();
		b.A = new ScaleTransform(1.0, 1.0);
		b.A = new TranslateTransform();
		P_1.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)b.A,
				(Transform)b.A,
				(Transform)b.A
			}
		};
		if (P_0 == null)
		{
			return;
		}
		switch (P_0.Length)
		{
		case 4:
			switch (P_0[0])
			{
			case 'l':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bF())
				{
					A(new(double, double)[6]
					{
						(0.0, 0.0),
						(14.0, -10.0),
						(28.0, 0.0),
						(42.0, -10.0),
						(56.0, 0.0),
						(100.0, 0.0)
					}, ref b);
					B(new(double, double)[6]
					{
						(0.0, 1.0),
						(14.0, 1.04),
						(28.0, 1.0),
						(42.0, 1.04),
						(56.0, 1.0),
						(100.0, 1.0)
					}, ref b);
				}
				break;
			case 'p':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiM())
				{
					B(new(double, double)[5]
					{
						(0.0, 1.0),
						(16.0, 1.13),
						(26.0, 0.97),
						(34.0, 1.0),
						(100.0, 1.0)
					}, ref b);
					a(new(double, double)[7]
					{
						(0.0, 0.0),
						(34.0, 0.0),
						(46.0, -9.0),
						(56.0, 9.0),
						(66.0, -7.0),
						(76.0, 0.0),
						(100.0, 0.0)
					}, ref b);
				}
				break;
			}
			break;
		case 5:
			switch (P_0[0])
			{
			case 'l':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiL())
				{
					a(new(double, double)[11]
					{
						(0.0, 0.0),
						(6.0, -7.0),
						(12.0, 7.0),
						(18.0, -7.0),
						(24.0, 7.0),
						(30.0, -6.0),
						(36.0, 6.0),
						(42.0, -5.0),
						(48.0, 4.0),
						(56.0, 0.0),
						(100.0, 0.0)
					}, ref b);
					A(new(double, double)[8]
					{
						(0.0, 0.0),
						(6.0, -2.0),
						(12.0, 0.0),
						(18.0, -2.0),
						(24.0, 0.0),
						(30.0, -2.0),
						(36.0, 0.0),
						(100.0, 0.0)
					}, ref b);
				}
				break;
			case 'c':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiE())
				{
					A(new(double, double)[6]
					{
						(0.0, 0.0),
						(12.0, -16.0),
						(24.0, 0.0),
						(36.0, -16.0),
						(48.0, 0.0),
						(100.0, 0.0)
					}, ref b);
					a(new(double, double)[6]
					{
						(0.0, 0.0),
						(12.0, -6.0),
						(24.0, 4.0),
						(36.0, 6.0),
						(48.0, 0.0),
						(100.0, 0.0)
					}, ref b);
				}
				break;
			case 'w':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiC())
				{
					A(new(double, double)[8]
					{
						(0.0, 0.0),
						(13.0, -8.0),
						(26.0, 0.0),
						(40.0, 0.0),
						(62.0, 0.0),
						(74.0, 0.0),
						(86.0, -6.0),
						(100.0, 0.0)
					}, ref b);
					B(new(double, double)[4]
					{
						(0.0, 1.0),
						(13.0, 1.03),
						(26.0, 1.0),
						(100.0, 1.0)
					}, ref b);
					a(new(double, double)[5]
					{
						(0.0, 0.0),
						(40.0, -7.0),
						(62.0, -7.0),
						(74.0, 0.0),
						(100.0, 0.0)
					}, ref b);
				}
				break;
			}
			break;
		case 6:
			switch (P_0[1])
			{
			case 't':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiN())
				{
					a(new(double, double)[5]
					{
						(0.0, 0.0),
						(25.0, -8.0),
						(50.0, 8.0),
						(75.0, -4.0),
						(100.0, 0.0)
					}, ref b);
					B(new(double, double)[5]
					{
						(0.0, 1.0),
						(25.0, 1.0),
						(50.0, 1.03),
						(75.0, 1.0),
						(100.0, 1.0)
					}, ref b);
				}
				break;
			case 'l':
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiD())
				{
					a(new(double, double)[4]
					{
						(0.0, 0.0),
						(30.0, -4.0),
						(70.0, 4.0),
						(100.0, 0.0)
					}, ref b);
				}
				break;
			}
			break;
		case 3:
			if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ail())
			{
				A(new(double, double)[4]
				{
					(0.0, 0.0),
					(18.0, 5.0),
					(78.0, 5.0),
					(100.0, 0.0)
				}, ref b);
				StickerStage.b(new(double, double)[4]
				{
					(0.0, 1.0),
					(18.0, 1.03),
					(78.0, 1.03),
					(100.0, 1.0)
				}, ref b);
				C(new(double, double)[4]
				{
					(0.0, 1.0),
					(18.0, 0.94),
					(78.0, 0.94),
					(100.0, 1.0)
				}, ref b);
				a(new(double, double)[5]
				{
					(0.0, 0.0),
					(18.0, 0.0),
					(48.0, -2.0),
					(78.0, 0.0),
					(100.0, 0.0)
				}, ref b);
			}
			break;
		case 9:
			if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aim())
			{
				A(new(double, double)[6]
				{
					(0.0, 0.0),
					(7.0, -22.0),
					(20.0, 0.0),
					(30.0, -6.0),
					(40.0, 0.0),
					(100.0, 0.0)
				}, ref b);
				StickerStage.b(new(double, double)[5]
				{
					(0.0, 1.0),
					(7.0, 0.96),
					(20.0, 1.06),
					(40.0, 1.0),
					(100.0, 1.0)
				}, ref b);
				C(new(double, double)[5]
				{
					(0.0, 1.0),
					(7.0, 1.08),
					(20.0, 0.94),
					(40.0, 1.0),
					(100.0, 1.0)
				}, ref b);
			}
			break;
		case 7:
		case 8:
			break;
		}
	}

	private static void A(string P_0, Canvas P_1, double P_2, double P_3, double P_4)
	{
		b b = new b();
		b.A = P_1;
		b.A = P_3;
		b.a = P_4;
		b.A = new Point(P_2 / 2.0, P_2 * 0.4);
		if (P_0 == null)
		{
			return;
		}
		switch (P_0.Length)
		{
		case 4:
			switch (P_0[0])
			{
			case 'l':
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bF()))
				{
					break;
				}
				{
					foreach (var (num3, num4) in new double[4] { -26.0, 22.0, -6.0, 30.0 }.Select((double item14, int item15) => (v: item14, i: item15)))
					{
						b.A(StickerStage.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJs(), StickerStage.m_A, 18.0), num3, 500 + num4 * 220, 1300.0);
					}
					break;
				}
			case 'p':
			{
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiM()))
				{
					break;
				}
				using IEnumerator<(double, int)> enumerator2 = new double[2] { -44.0, 44.0 }.Select((double item14, int item15) => (v: item14, i: item15)).GetEnumerator();
				while (enumerator2.MoveNext())
				{
					b A9 = b;
					var (A10, num2) = enumerator2.Current;
					A9.A(StickerStage.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJt(), StickerStage.m_b, 14.0), 500 + num2 * 220, 800.0, delegate(FrameworkElement frameworkElement, TranslateTransform translateTransform, ScaleTransform scaleTransform, RotateTransform rotateTransform, double num5, double num6)
					{
						frameworkElement.BeginAnimation(UIElement.OpacityProperty, StickerStage.a(num5, num6, (0.0, 0.0), (30.0, 0.9), (100.0, 0.0)));
						translateTransform.BeginAnimation(TranslateTransform.XProperty, StickerStage.a(num5, num6, (0.0, A10 * A9.a), (100.0, A10 * 1.6 * A9.a)));
						translateTransform.BeginAnimation(TranslateTransform.YProperty, StickerStage.a(num5, num6, (0.0, -46.0 * A9.a), (100.0, -64.0 * A9.a)));
						scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, StickerStage.a(num5, num6, (0.0, 0.4), (100.0, 1.4)));
						scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, StickerStage.a(num5, num6, (0.0, 0.4), (100.0, 1.4)));
					});
				}
				break;
			}
			}
			break;
		case 5:
			switch (P_0[0])
			{
			case 'l':
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiL()))
				{
					break;
				}
				{
					foreach (var item14 in new(double, double)[3]
					{
						(-50.0, -20.0),
						(48.0, -36.0),
						(-40.0, -56.0)
					}.Select(((double, double) item14, int item15) => (v: item14, i: item15)))
					{
						(double, double) item3 = item14.v;
						double item4 = item3.Item1;
						double item5 = item3.Item2;
						int item6 = item14.i;
						b.A(StickerStage.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJT(), StickerStage.m_a, 12.0, FontWeights.ExtraBold), item4, item5, 500 + item6 * 220, 900.0);
					}
					break;
				}
			case 'w':
			{
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiC()))
				{
					break;
				}
				using IEnumerator<(double, int)> enumerator2 = new double[3] { -10.0, 8.0, -2.0 }.Select((double item14, int item15) => (v: item14, i: item15)).GetEnumerator();
				while (enumerator2.MoveNext())
				{
					b A3 = b;
					var (A4, num) = enumerator2.Current;
					A3.A(StickerStage.a(), 630 + num * 200, 900.0, delegate(FrameworkElement frameworkElement, TranslateTransform translateTransform, ScaleTransform scaleTransform, RotateTransform rotateTransform, double num6, double num7)
					{
						translateTransform.X = A4 * A3.a;
						double scaleX = (scaleTransform.ScaleY = 1.0);
						scaleTransform.ScaleX = scaleX;
						frameworkElement.BeginAnimation(UIElement.OpacityProperty, StickerStage.a(num6, num7, (0.0, 0.0), (20.0, 1.0), (100.0, 0.0)));
						translateTransform.BeginAnimation(TranslateTransform.YProperty, StickerStage.a(num6, num7, (0.0, 0.0), (100.0, 30.0 * A3.a)));
					});
				}
				break;
			}
			case 'c':
			{
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiE()))
				{
					break;
				}
				using IEnumerator<((double, double, double), int)> enumerator = new(double, double, double)[6]
				{
					(-58.0, -18.0, -160.0),
					(-76.0, -34.0, -90.0),
					(-94.0, -50.0, -20.0),
					(58.0, -18.0, 50.0),
					(76.0, -34.0, 120.0),
					(94.0, -50.0, 190.0)
				}.Select(((double, double, double) item14, int item15) => (v: item14, i: item15)).GetEnumerator();
				while (enumerator.MoveNext())
				{
					b A = b;
					((double, double, double), int) current = enumerator.Current;
					(double, double, double) item = current.Item1;
					double A2 = item.Item1;
					double a = item.Item2;
					double B = item.Item3;
					int item2 = current.Item2;
					Rectangle rectangle = new Rectangle
					{
						Width = 7.0,
						Height = 10.0,
						RadiusX = 2.0,
						RadiusY = 2.0,
						Fill = new SolidColorBrush(StickerStage.m_A[item2])
					};
					A.A(rectangle, 500 + item2 % 3 * 60, 1200.0, delegate(FrameworkElement frameworkElement, TranslateTransform translateTransform, ScaleTransform scaleTransform, RotateTransform rotateTransform, double num6, double num7)
					{
						double scaleX = (scaleTransform.ScaleY = 1.0);
						scaleTransform.ScaleX = scaleX;
						frameworkElement.BeginAnimation(UIElement.OpacityProperty, StickerStage.a(num6, num7, (0.0, 0.0), (12.0, 1.0), (100.0, 0.0)));
						translateTransform.BeginAnimation(TranslateTransform.XProperty, StickerStage.a(num6, num7, (0.0, 0.0), (100.0, A2 * A.a)));
						translateTransform.BeginAnimation(TranslateTransform.YProperty, StickerStage.a(num6, num7, (0.0, 0.0), (100.0, a * A.a)));
						rotateTransform.BeginAnimation(RotateTransform.AngleProperty, StickerStage.a(num6, num7, (0.0, 0.0), (100.0, B)));
					});
				}
				break;
			}
			}
			break;
		case 6:
			switch (P_0[1])
			{
			case 't':
			{
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiN()))
				{
					break;
				}
				using IEnumerator<((double, double), int)> enumerator3 = new(double, double)[5]
				{
					(-52.0, -50.0),
					(50.0, -40.0),
					(-36.0, -80.0),
					(40.0, -82.0),
					(0.0, -96.0)
				}.Select(((double, double) item14, int item15) => (v: item14, i: item15)).GetEnumerator();
				while (enumerator3.MoveNext())
				{
					b A7 = b;
					((double, double), int) current5 = enumerator3.Current;
					(double, double) item7 = current5.Item1;
					double A8 = item7.Item1;
					double a3 = item7.Item2;
					int item13 = current5.Item2;
					A7.A(StickerStage.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJU(), StickerStage.m_a, 15.0), 500 + item13 * 220, 1000.0, delegate(FrameworkElement frameworkElement, TranslateTransform translateTransform, ScaleTransform scaleTransform, RotateTransform rotateTransform, double num5, double num6)
					{
						translateTransform.X = A8 * A7.a;
						translateTransform.Y = a3 * A7.a;
						frameworkElement.BeginAnimation(UIElement.OpacityProperty, StickerStage.a(num5, num6, (0.0, 0.0), (50.0, 1.0), (100.0, 0.0)));
						scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, StickerStage.a(num5, num6, (0.0, 0.0), (50.0, 1.0), (100.0, 0.0)));
						scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, StickerStage.a(num5, num6, (0.0, 0.0), (50.0, 1.0), (100.0, 0.0)));
						rotateTransform.BeginAnimation(RotateTransform.AngleProperty, StickerStage.a(num5, num6, (0.0, 0.0), (50.0, 45.0), (100.0, 0.0)));
					});
				}
				break;
			}
			case 'l':
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiD()))
				{
					break;
				}
				{
					foreach (var item15 in new(double, string)[3]
					{
						(18.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJu()),
						(30.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJu()),
						(42.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJV())
					}.Select(((double, string) item14, int item15) => (v: item14, i: item15)))
					{
						(double, string) item9 = item15.v;
						double item10 = item9.Item1;
						string item11 = item9.Item2;
						int item12 = item15.i;
						b.A(StickerStage.A(item11, StickerStage.m_c, 14.0, FontWeights.ExtraBold), item10, 500 + item12 * 220, 1500.0);
					}
					break;
				}
			}
			break;
		case 3:
		{
			if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ail()))
			{
				break;
			}
			using IEnumerator<((double, double), int)> enumerator3 = new(double, double)[4]
			{
				(-16.0, -8.0),
				(14.0, -8.0),
				(-16.0, 6.0),
				(14.0, 6.0)
			}.Select(((double, double) item14, int item15) => (v: item14, i: item15)).GetEnumerator();
			while (enumerator3.MoveNext())
			{
				b A5 = b;
				((double, double), int) current3 = enumerator3.Current;
				(double, double) item7 = current3.Item1;
				double A6 = item7.Item1;
				double a2 = item7.Item2;
				int item8 = current3.Item2;
				A5.A(StickerStage.a(), 500 + item8 * 450, 900.0, delegate(FrameworkElement frameworkElement, TranslateTransform translateTransform, ScaleTransform scaleTransform, RotateTransform rotateTransform, double num6, double num7)
				{
					translateTransform.X = A6 * A5.a;
					double scaleX = (scaleTransform.ScaleY = 1.0);
					scaleTransform.ScaleX = scaleX;
					frameworkElement.BeginAnimation(UIElement.OpacityProperty, StickerStage.a(num6, num7, (0.0, 0.0), (20.0, 1.0), (100.0, 0.0)));
					translateTransform.BeginAnimation(TranslateTransform.YProperty, StickerStage.a(num6, num7, (0.0, a2 * A5.a), (100.0, (a2 + 30.0) * A5.a)));
				});
			}
			break;
		}
		case 9:
			if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aim())
			{
				b.A(StickerStage.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bc(), StickerStage.m_C, 26.0, FontWeights.Black), 46.0, -64.0, 500.0, 700.0);
			}
			break;
		case 7:
		case 8:
			break;
		}
	}

	private static Border A(string P_0, m? show, double P_2)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		if ((object)show != null)
		{
			stackPanel.Children.Add(new AvatarView
			{
				Avatar = show.From.Avatar,
				NameText = show.From.Name,
				Seed = show.From.Uid,
				Size = P_2 - 8.0,
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
			});
		}
		TextBlock textBlock = new TextBlock
		{
			Text = P_0,
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		stackPanel.Children.Add(textBlock);
		if ((object)show != null && show.Count > 1)
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CJ() + show.Count,
				FontSize = 12.0,
				FontWeight = FontWeights.ExtraBold,
				Foreground = new SolidColorBrush(StickerStage.m_C),
				Margin = new Thickness(5.0, 0.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		Border border = new Border();
		border.Height = P_2;
		border.MinWidth = P_2;
		border.Padding = new Thickness(((object)show == null) ? 9 : 4, 0.0, 10.0, 0.0);
		border.CornerRadius = new CornerRadius(P_2 / 2.0);
		border.HorizontalAlignment = HorizontalAlignment.Center;
		border.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		border.Child = stackPanel;
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
		return border;
	}

	private static void A(FrameworkElement P_0, double P_1, double P_2)
	{
		P_0.Opacity = 0.0;
		P_0.BeginAnimation(UIElement.OpacityProperty, A(P_2, P_1, 200.0, 580.0));
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0, double P_1 = 0.0, double P_2 = 370.0, double P_3 = 370.0)
	{
		return new DoubleAnimationUsingKeyFrames
		{
			Duration = Motion.Ms(P_0 + P_3),
			KeyFrames = 
			{
				(DoubleKeyFrame)new DiscreteDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.Zero)),
				(DoubleKeyFrame)new DiscreteDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(P_1))),
				(DoubleKeyFrame)new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(P_1 + P_2))),
				(DoubleKeyFrame)new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(Math.Max(P_0, P_1 + P_2)))),
				(DoubleKeyFrame)new LinearDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(P_0 + P_3)))
			}
		};
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0, double P_1, params (double Ms, double Value, IEasingFunction? Ease)[] frames)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
		{
			BeginTime = TimeSpan.FromMilliseconds(P_0),
			FillBehavior = FillBehavior.HoldEnd
		};
		for (int i = 0; i < frames.Length; i++)
		{
			var (value, value2, easingFunction) = frames[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value2, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(value)), easingFunction));
		}
		return doubleAnimationUsingKeyFrames;
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0, double P_1, params (double Ms, double Value)[] frames)
	{
		return A(P_0, P_1, frames.Select(((double Ms, double Value) f) => ((double Ms, double Value, IEasingFunction))(Ms: f.Ms, Value: f.Value, null)).ToArray());
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0, double P_1, (double Ms, double Value) a, (double Ms, double Value, IEasingFunction Ease) b, (double Ms, double Value) c, (double Ms, double Value, IEasingFunction Ease) d)
	{
		return A(P_0, P_1, (a.Ms, a.Value, null), (b.Ms, b.Value, b.Ease), (c.Ms, c.Value, null), (d.Ms, d.Value, d.Ease));
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0, params (double Pct, double Value)[] frames)
	{
		return a(P_0, 2100.0, frames);
	}

	private static DoubleAnimationUsingKeyFrames a(double P_0, double P_1, params (double Pct, double Value)[] frames)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
		{
			BeginTime = TimeSpan.FromMilliseconds(P_0),
			FillBehavior = FillBehavior.HoldEnd
		};
		SineEase easingFunction = new SineEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		for (int i = 0; i < frames.Length; i++)
		{
			var (num, value) = frames[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(P_1 * num / 100.0)), easingFunction));
		}
		return doubleAnimationUsingKeyFrames;
	}

	private static TextBlock A(string P_0, Color P_1, double P_2, FontWeight? P_3 = null)
	{
		return new TextBlock
		{
			Text = P_0,
			FontSize = P_2,
			FontWeight = (P_3 ?? FontWeights.Bold),
			Foreground = new SolidColorBrush(P_1),
			FontFamily = new FontFamily(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJv())
		};
	}

	private static Path a()
	{
		return new Path
		{
			Width = 9.0,
			Height = 13.0,
			Stretch = Stretch.Fill,
			Fill = new SolidColorBrush(StickerStage.m_B),
			Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJW())
		};
	}

	[CompilerGenerated]
	internal static void A(params (double Pct, double V)[] k, ref B P_1)
	{
		P_1.A.BeginAnimation(TranslateTransform.YProperty, A(P_1.A, k));
	}

	[CompilerGenerated]
	internal static void a(params (double Pct, double V)[] k, ref B P_1)
	{
		P_1.A.BeginAnimation(RotateTransform.AngleProperty, A(P_1.A, k));
	}

	[CompilerGenerated]
	internal static void B(params (double Pct, double V)[] k, ref B P_1)
	{
		P_1.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(P_1.A, k));
		P_1.A.BeginAnimation(ScaleTransform.ScaleYProperty, A(P_1.A, k));
	}

	[CompilerGenerated]
	internal static void b(params (double Pct, double V)[] k, ref B P_1)
	{
		P_1.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(P_1.A, k));
	}

	[CompilerGenerated]
	internal static void C(params (double Pct, double V)[] k, ref B P_1)
	{
		P_1.A.BeginAnimation(ScaleTransform.ScaleYProperty, A(P_1.A, k));
	}
}

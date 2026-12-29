using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.App.Infrastructure;
using b;

namespace B
{
	internal interface Q
	{
		p A();

		void a();

		void B();

		void b();

		void C();
	}
	internal sealed class q
	{
		private enum Phase
		{
			Hidden,
			Emerge,
			Grow,
			Open,
			Shrink,
			Return,
			Merge
		}

		public const double A = 16.0;

		private const double m_a = 4.0;

		private const double m_B = 12.0;

		public const double b = 16.0;

		private const double m_C = 24.0;

		private const double m_c = 26.0;

		private const double m_D = 20.0;

		private const double m_d = 10.0;

		private const double m_E = 0.25;

		private static readonly Duration m_A = new Duration(TimeSpan.FromMilliseconds(350L));

		private const double m_e = 0.42;

		private const double m_F = 0.5;

		private const double f = 0.2;

		private const double G = 0.42;

		private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(700L);

		private readonly Window m_A;

		private readonly Border m_A;

		private readonly DropShadowEffect m_A;

		private readonly FrameworkElement m_A;

		private readonly double g;

		private readonly Q m_A;

		private readonly double H;

		private readonly global::b.F m_A = new global::b.F();

		private readonly Stopwatch m_A = Stopwatch.StartNew();

		private readonly DispatcherTimer m_A;

		private Phase m_A;

		private TimeSpan m_a;

		private bool m_A;

		private bool m_a;

		private double h;

		private bool m_B;

		private double I = 1.0;

		private double i;

		private bool m_b;

		private bool m_C = true;

		private Point m_A;

		private double J;

		[CompilerGenerated]
		private Action? m_A;

		public bool IsOpen => this.m_A != Phase.Hidden;

		public bool IsFormed => this.m_A == Phase.Open;

		public bool IsClosing
		{
			get
			{
				Phase phase = this.m_A;
				if ((uint)(phase - 4) <= 2u)
				{
					return true;
				}
				return false;
			}
		}

		public bool IsOpening
		{
			get
			{
				Phase phase = this.m_A;
				if ((uint)(phase - 1) <= 1u)
				{
					return true;
				}
				return false;
			}
		}

		private Point IslandEdge => new Point(this.m_A.Width / 2.0, 4.0);

		private double HalfFlat => this.m_A.A().HalfFlat / I;

		public event Action? Formed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public q(Window window, Canvas stage, Border blob, DropShadowEffect shadow, FrameworkElement card, Q host, double minCardHeight = 160.0)
		{
			this.m_A = window;
			this.m_A = blob;
			this.m_A = shadow;
			this.m_A = card;
			g = card.Width;
			this.m_A = host;
			H = (i = minCardHeight);
			stage.Children.Insert(0, this.m_A.Element);
			window.Width = g + 32.0;
			Canvas.SetLeft(card, 16.0);
			Canvas.SetTop(card, 16.0);
			this.m_A = new DispatcherTimer(q.m_A, DispatcherPriority.Normal, delegate
			{
				this.m_A.Stop();
				this.m_C = false;
			}, window.Dispatcher);
			this.m_A.Stop();
		}

		public void A(bool P_0 = true)
		{
			new WindowInteropHelper(this.m_A).EnsureHandle();
			CompositionTarget compositionTarget = PresentationSource.FromVisual(this.m_A)?.CompositionTarget;
			if (compositionTarget != null)
			{
				I = Math.Max(0.5, compositionTarget.TransformToDevice.M11);
			}
			this.m_a = false;
			this.m_B = false;
			this.m_C = true;
			A(Phase.Emerge);
			if (!Motion.Enabled)
			{
				A(Phase.Grow);
				this.m_a -= TimeSpan.FromSeconds(0.5);
			}
			D();
			b();
			A(IslandEdge, 0.0, 0.0);
			this.m_A.Show();
			if (P_0)
			{
				this.m_A.Activate();
			}
			d();
		}

		public void A()
		{
			if (this.m_A != Phase.Hidden && !IsClosing)
			{
				this.m_A.Stop();
				this.m_B = false;
				if (!Motion.Enabled)
				{
					a();
					return;
				}
				this.m_A.BeginAnimation(DropShadowEffect.OpacityProperty, null);
				this.m_A.Opacity = 0.0;
				A(Phase.Shrink);
				d();
			}
		}

		public void a()
		{
			if (this.m_A != Phase.Hidden)
			{
				this.m_A = Phase.Hidden;
				E();
				this.m_A.Stop();
				this.m_C = true;
				this.m_A.A();
				this.m_A.Hide();
				this.m_A.C();
			}
		}

		public void B()
		{
			this.m_A.Stop();
			this.m_C = false;
		}

		public void b()
		{
			if (this.m_A != Phase.Hidden && this.m_C)
			{
				Point point = C();
				this.m_A.Left = point.X;
				this.m_A.Top = point.Y;
			}
		}

		private Point C()
		{
			p p2 = this.m_A.A();
			return new Point(p2.BottomCenter.X / I - this.m_A.Width / 2.0, p2.BottomCenter.Y / I - 4.0);
		}

		public void c()
		{
			if (this.m_b || this.m_A == Phase.Hidden)
			{
				return;
			}
			this.m_b = true;
			this.m_A.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				this.m_b = false;
				if (this.m_A != Phase.Hidden)
				{
					D();
				}
			});
		}

		private void D()
		{
			this.m_A.Height = double.NaN;
			this.m_A.Measure(new Size(g, double.PositiveInfinity));
			double val = Math.Ceiling(this.m_A.DesiredSize.Height);
			Rect rect = global::b.f.A(this.m_A.A().BottomCenter);
			double val2 = (this.m_C ? (rect.Bottom / I - (C().Y + 16.0) - 12.0) : (rect.Height / I - 16.0 - 26.0 - 12.0));
			i = Math.Max(H, Math.Min(val, val2));
			this.m_A.Height = i;
			this.m_A.Height = 16.0 + i + 26.0;
			if (this.m_A == Phase.Open)
			{
				A(g, i, 24.0);
			}
		}

		private void A(Phase P_0)
		{
			this.m_A = P_0;
			this.m_a = this.m_A.Elapsed;
		}

		private void d()
		{
			if (!this.m_A)
			{
				this.m_A = true;
				CompositionTarget.Rendering += OnFrame;
			}
		}

		private void E()
		{
			if (this.m_A)
			{
				this.m_A = false;
				CompositionTarget.Rendering -= OnFrame;
			}
		}

		public void e()
		{
			E();
		}

		private void OnFrame(object? sender, EventArgs e)
		{
			double totalSeconds = (this.m_A.Elapsed - this.m_a).TotalSeconds;
			b();
			switch (this.m_A)
			{
			case Phase.Emerge:
				A(totalSeconds);
				break;
			case Phase.Grow:
				a(totalSeconds);
				break;
			case Phase.Shrink:
				B(totalSeconds);
				break;
			case Phase.Return:
				b(totalSeconds);
				break;
			case Phase.Merge:
				C(totalSeconds);
				break;
			default:
				E();
				break;
			}
		}

		private void A(double P_0)
		{
			double num = Math.Min(1.0, P_0 / 0.42);
			Point islandEdge = IslandEdge;
			double num2 = ((num < 0.6) ? (1.3 * c(num / 0.6)) : (1.3 - 0.3 * D((num - 0.6) / 0.4)));
			double num3 = 32.0 * num2;
			double num4 = c(num / 0.35);
			Point point = new Point(islandEdge.X, islandEdge.Y + num3);
			double num5 = 0.0;
			double num8;
			if (!this.m_a)
			{
				double num6 = num3 - 20.0 * num4;
				double num7 = Math.Clamp(num6 / 10.0, 0.0, 1.0);
				num8 = 1.0 + 0.3 * num7;
				num5 = 1.0 - c(num7);
				if (num > 0.2 && num6 > 10.0)
				{
					this.m_a = true;
					h = P_0;
					this.m_A.a();
				}
			}
			else
			{
				num8 = 1.0 + 0.3 * Math.Exp((0.0 - (P_0 - h)) * 9.0);
			}
			double num9 = 20.0 * num4 / Math.Sqrt(num8);
			double num10 = 20.0 * num4 * num8;
			bool flag = !this.m_a && num4 > 0.04 && this.m_A.A(new Point(0.0, 0.0), 0.0, 1.0, point, num9, num10, islandEdge, new Vector(0.0, 1.0), HalfFlat, num5, 20.0, 4.0);
			A(flag, num5);
			A(point, num9, num10);
			if (num >= 1.0)
			{
				A(Phase.Grow);
			}
		}

		private void a(double P_0)
		{
			double num = Math.Min(1.0, P_0 / 0.5);
			double num2 = c(num / 0.85) + 0.035 * Math.Sin(Math.PI * Math.Clamp((num - 0.55) / 0.45, 0.0, 1.0));
			double num3 = c((num - 0.12) / 0.88);
			double num4 = a(40.0, g, num2);
			double num5 = a(40.0, i, num3);
			double num6 = a(20.0, 24.0, c(num));
			A(false, 0.0);
			this.m_A.Opacity = 0.0;
			A(num4, num5, num6);
			this.m_A.Opacity = c((num - 0.45) / 0.55);
			if (num >= 1.0)
			{
				A(Phase.Open);
				E();
				this.m_A.Start();
				this.m_A.b();
				A(g, i, 24.0);
				this.m_A.Opacity = 1.0;
				this.m_A.BeginAnimation(DropShadowEffect.OpacityProperty, new DoubleAnimation(0.0, 0.25, q.m_A));
				this.m_A?.Invoke();
			}
		}

		private void B(double P_0)
		{
			double num = Math.Min(1.0, P_0 / 0.2);
			this.m_A.Opacity = 0.0;
			double num2 = c(num);
			this.m_A.Opacity = 1.0 - c(num / 0.5);
			A(a(g, 40.0, num2), a(i, 40.0, num2), a(24.0, 20.0, num2));
			if (!(num < 1.0))
			{
				this.m_A = new Point(this.m_A.Left, this.m_A.Top);
				double length = (C() - this.m_A).Length;
				if (length < 2.0)
				{
					this.m_C = true;
					A(Phase.Merge);
				}
				else
				{
					this.m_C = false;
					J = 0.28 + Math.Min(0.32, length / 2500.0);
					A(Phase.Return);
				}
			}
		}

		private void b(double P_0)
		{
			double num = Math.Min(1.0, P_0 / J);
			Point point = C();
			Point point2 = new Point(point.X, point.Y + Math.Max(30.0, 0.4 * (this.m_A.Y - point.Y)));
			double num2 = 0.75 * c(num) + 0.25 * num;
			double num3 = 1.0 - num2;
			this.m_A.Left = num3 * num3 * this.m_A.X + 2.0 * num3 * num2 * point2.X + num2 * num2 * point.X;
			this.m_A.Top = num3 * num3 * this.m_A.Y + 2.0 * num3 * num2 * point2.Y + num2 * num2 * point.Y;
			double num4 = Math.Sin(Math.PI * num);
			Point islandEdge = IslandEdge;
			A(false, 0.0);
			A(new Point(islandEdge.X, islandEdge.Y + 12.0 + 20.0), 20.0 / (1.0 + 0.18 * num4), 20.0 * (1.0 + 0.3 * num4));
			if (num >= 1.0)
			{
				this.m_C = true;
				b();
				A(Phase.Merge);
			}
		}

		private void C(double P_0)
		{
			double num = Math.Min(1.0, P_0 / 0.42);
			Point islandEdge = IslandEdge;
			double num2 = 20.0;
			double num3 = 1.0 + 0.1 * Math.Sin(Math.PI * Math.Min(1.0, num / 0.8));
			double num4 = 1.0 - 0.95 * c((num - 0.4) / 0.45);
			double num5 = num3 * num4;
			double num6 = num4 / Math.Sqrt(num3);
			double num7 = num2 * num5;
			double num8 = ((num < 0.55) ? (12.0 * (1.0 - 0.6 * c(num / 0.55))) : (4.800000000000001 + (0.0 - 0.3 * num2 - num7 - 4.800000000000001) * c((num - 0.55) / 0.4)));
			Point point = new Point(islandEdge.X, islandEdge.Y + num7 + num8);
			double num9 = c(num / 0.7);
			bool flag = this.m_A.A(new Point(0.0, 0.0), 0.0, 1.0, point, num2 * num6, num7, islandEdge, new Vector(0.0, 1.0), HalfFlat, num9, num2, 4.0);
			A(flag, num9);
			A(point, num2 * num6, num7);
			if (!this.m_B)
			{
				this.m_B = true;
				this.m_A.B();
			}
			if (num >= 1.0)
			{
				this.m_A = Phase.Hidden;
				E();
				this.m_A.A();
				this.m_A.Hide();
				this.m_A.C();
			}
		}

		private void A(bool P_0, double P_1)
		{
			if (!P_0)
			{
				this.m_A.A();
			}
			this.m_A.Opacity = 0.25 * (1.0 - (P_0 ? Math.Min(1.0, P_1 * 3.0) : 0.0));
		}

		private void A(Point P_0, double P_1, double P_2)
		{
			P_1 = Math.Max(0.0, P_1);
			P_2 = Math.Max(0.0, P_2);
			this.m_A.Width = 2.0 * P_1;
			this.m_A.Height = 2.0 * P_2;
			this.m_A.CornerRadius = new CornerRadius(Math.Min(P_1, P_2));
			Canvas.SetLeft(this.m_A, P_0.X - P_1);
			Canvas.SetTop(this.m_A, P_0.Y - P_2);
			this.m_A.Opacity = 0.0;
		}

		private void A(double P_0, double P_1, double P_2)
		{
			P_0 = Math.Max(0.0, P_0);
			P_1 = Math.Max(0.0, P_1);
			P_2 = Math.Min(P_2, Math.Min(P_0, P_1) / 2.0);
			double num = (this.m_A.Width - P_0) / 2.0;
			this.m_A.Width = P_0;
			this.m_A.Height = P_1;
			this.m_A.CornerRadius = new CornerRadius(P_2);
			Canvas.SetLeft(this.m_A, num);
			Canvas.SetTop(this.m_A, 16.0);
			this.m_A.Clip = new RectangleGeometry(new Rect(num - 16.0, 0.0, P_0, P_1), P_2, P_2);
		}

		private static double a(double P_0, double P_1, double P_2)
		{
			return P_0 + (P_1 - P_0) * P_2;
		}

		private static double c(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			return P_0 * P_0 * (3.0 - 2.0 * P_0);
		}

		private static double D(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			return 1.0 - (1.0 - P_0) * (1.0 - P_0);
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			this.m_A.Stop();
			this.m_C = false;
		}

		[CompilerGenerated]
		private void F()
		{
			this.m_b = false;
			if (this.m_A != Phase.Hidden)
			{
				D();
			}
		}
	}
}
namespace b
{
	internal static class Q
	{
		public static readonly TimeSpan A = TimeSpan.FromMilliseconds(120L);

		public static readonly TimeSpan a = TimeSpan.FromSeconds(4L);

		public static readonly TimeSpan B = TimeSpan.FromSeconds(2L);

		public static p A(IReadOnlyList<global::B.f> P_0, TimeSpan P_1, TimeSpan P_2)
		{
			if (P_0.Count == 0)
			{
				return p.A;
			}
			TimeSpan timeSpan = P_1 + Q.A;
			int num = global::B.G.A(P_0, timeSpan);
			if (num < 0)
			{
				return A(timeSpan, TimeSpan.Zero, P_0[0].At);
			}
			global::B.f f2 = P_0[num];
			TimeSpan? timeSpan2 = ((num + 1 < P_0.Count) ? new TimeSpan?(P_0[num + 1].At) : ((TimeSpan?)null));
			if (!string.IsNullOrWhiteSpace(f2.Text))
			{
				return new p(f2.Text.Trim(), -1, f2.At, timeSpan2 ?? ((P_2 > f2.At) ? P_2 : (f2.At + a)));
			}
			if (!timeSpan2.HasValue)
			{
				if (!(timeSpan - f2.At < B))
				{
					return p.A;
				}
				return new p(null, 0, f2.At, f2.At + B);
			}
			if (timeSpan2.Value - f2.At > a)
			{
				return A(timeSpan, f2.At, timeSpan2.Value);
			}
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (!string.IsNullOrWhiteSpace(P_0[num2].Text))
				{
					return new p(P_0[num2].Text.Trim(), -1, P_0[num2].At, timeSpan2.Value);
				}
			}
			return p.A;
		}

		private static p A(TimeSpan P_0, TimeSpan P_1, TimeSpan P_2)
		{
			if (P_2 - P_1 <= a)
			{
				return p.A;
			}
			double num = (P_0 - P_1).TotalSeconds / (P_2 - P_1).TotalSeconds;
			return new p(null, Math.Clamp((int)Math.Floor(num * 4.0), 0, 3), P_1, P_2);
		}

		public static (string First, string Second) A(string P_0)
		{
			int num = P_0.Length / 2;
			int num2 = -1;
			for (int num3 = 0; num3 <= num; num3++)
			{
				if (num - num3 > 0 && P_0[num - num3] == ' ')
				{
					num2 = num - num3;
					break;
				}
				if (num + num3 < P_0.Length && P_0[num + num3] == ' ')
				{
					num2 = num + num3;
					break;
				}
			}
			if (num2 >= 0)
			{
				return (First: P_0.Substring(0, num2).TrimEnd() + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajp(), Second: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajQ() + P_0.Substring(num2 + 1).TrimStart());
			}
			return (First: P_0.Substring(0, num) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS(), Second: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS() + P_0.Substring(num));
		}
	}
	internal sealed class q
	{
		[CompilerGenerated]
		private sealed class A
		{
			public int A;

			public q A;

			internal void A(DrawingContext P_0)
			{
				P_0.DrawRoundedRectangle(q.A(q.A((this.A == 0) ? this.A.m_a : this.A.m_B), 1.0), null, new Rect(0.0, 0.0, 140.0, 9.0), 4.5, 4.5);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public double A;

			public LinearGradientBrush A;

			internal void A(DrawingContext P_0)
			{
				P_0.DrawRectangle(this.A, null, new Rect(0.0, 0.0, this.A, 2.0));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct B
		{
			public double A;

			public double a;

			public double B;
		}

		public const double A = 37.0;

		private const double m_a = 35.4;

		private const double m_B = 140.0;

		private const double m_b = 110.0;

		private const double C = 250.0;

		private const double c = 3.0;

		private const double D = 2.0;

		private const double d = 9.0;

		private const double E = 10.0;

		private const double e = 16.0;

		private static readonly Color m_A = Colors.White;

		private Color m_a = Color.FromRgb(220, 230, byte.MaxValue);

		private Color m_B = Color.FromRgb(127, 166, 245);

		private double F;

		private double f;

		private double G;

		private double g;

		private double H;

		private BitmapSource?[] m_A = new BitmapSource[2];

		private BitmapSource? m_A;

		private (double W, double C, Color A, Color B) m_A;

		private double h = 1.0;

		private double I;

		private int m_A = 1;

		private double i = 1.0;

		private double J = 4.0;

		private bool m_A;

		private double j;

		private double K;

		private bool m_a;

		[CompilerGenerated]
		private bool m_B;

		public double Scale
		{
			get
			{
				return h;
			}
			set
			{
				if (num > 0.0 && Math.Abs(num - h) > 0.001)
				{
					h = num;
					this.m_A = new BitmapSource[2];
					this.m_A = null;
				}
			}
		}

		public bool Settled
		{
			[CompilerGenerated]
			get
			{
				return this.m_B;
			}
			[CompilerGenerated]
			private set
			{
				this.m_B = flag;
			}
		}

		public void A(Color P_0, Color P_1)
		{
			if (!(B(P_0) < 0.12) || !(B(P_1) < 0.12))
			{
				Color color = b(P_0);
				Color color2 = b(P_1);
				this.m_a = color;
				this.m_B = color2;
			}
			else
			{
				Color color2 = Color.FromRgb(220, 230, byte.MaxValue);
				Color color = Color.FromRgb(127, 166, 245);
				this.m_a = color2;
				this.m_B = color;
			}
			this.m_A = new BitmapSource[2];
			this.m_A = null;
		}

		public bool A(double P_0, global::B.I P_1, bool P_2, bool P_3)
		{
			K += P_0;
			if (!P_2)
			{
				j = Math.Min(1.0, j + P_0 / 0.6);
				if (this.m_a)
				{
					Settled = true;
					return false;
				}
				this.m_a = j >= 1.0;
			}
			else
			{
				j = Math.Max(0.0, j - P_0 / 0.6);
				this.m_a = false;
				Settled = false;
			}
			F += P_0;
			bool flag = P_2 && !P_3;
			f += ((flag ? P_1.Bass : 0.0) - f) * (1.0 - Math.Exp((0.0 - P_0) / 0.1));
			G += ((flag ? P_1.Level : 0.5) - G) * (1.0 - Math.Exp((0.0 - P_0) / 0.1));
			g = Math.Max(g * Math.Exp((0.0 - P_0) / 0.25), (flag && !this.m_A) ? P_1.Beat : 0.0);
			H = Math.Max(H * Math.Exp((0.0 - P_0) / 0.2), (flag && !this.m_A && P_1.Beat >= 0.8) ? 1 : 0);
			if (flag && !this.m_A && P_1.Beat >= 0.8 && F >= J)
			{
				this.m_A = -this.m_A;
				J = F + 4.0 + 6.0 * Random.Shared.NextDouble();
			}
			i += ((double)this.m_A - i) * (1.0 - Math.Exp((0.0 - P_0) / 0.15));
			I = ((I - i * A(P_3) * (1.0 - j) * P_0) % 500.0 + 500.0) % 500.0;
			if (K < 1.0 / (double)(P_3 ? 15 : 30) && (!this.m_a || Settled))
			{
				return false;
			}
			K = 0.0;
			return true;
		}

		private double A(bool P_0)
		{
			if (!P_0)
			{
				return 60.0 + 1000.0 * f * f + 300.0 * g;
			}
			return 40.0;
		}

		public Drawing A(double P_0, double P_1, double P_2, (double Left, double Right)? lyrics, bool P_4, bool P_5)
		{
			this.m_A = P_5;
			double num = (P_5 ? 0.35 : 1.0);
			double num2 = (P_4 ? 0.6 : (0.55 + 0.45 * f + 0.2 * g));
			double num3 = (P_4 ? 0.45 : (0.35 + 0.65 * f));
			double num4 = 0.55 + 0.45 * G;
			num2 = (num2 + (0.5 - num2) * j) * num;
			num3 = (num3 + (0.3 - num3) * j) * num;
			num4 *= num;
			DrawingGroup drawingGroup = new DrawingGroup();
			using (DrawingContext drawingContext = drawingGroup.Open())
			{
				if (P_0 > 0.0 && P_1 > 0.0 && P_1 < P_0)
				{
					Color color = A(this.m_a, q.m_A, 0.35 * H);
					Color color2 = A(this.m_B, q.m_A, 0.35 * H);
					Color color3 = color;
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush
					{
						MappingMode = BrushMappingMode.Absolute,
						StartPoint = new Point(0.0, 0.0),
						EndPoint = new Point(P_0, 0.0),
						GradientStops = 
						{
							new GradientStop(a(color3, num4), 0.0),
							new GradientStop(a(color2, num4), P_1 / P_0),
							new GradientStop(a(color3, num4), 1.0)
						}
					};
					linearGradientBrush.Freeze();
					BitmapSource bitmapSource = A(P_0, P_1);
					if (bitmapSource != null)
					{
						drawingContext.DrawRectangle(A(bitmapSource, 0.5 * num4), null, new Rect(-16.0, 18.4, bitmapSource.Width, bitmapSource.Height));
					}
					drawingContext.DrawRectangle(linearGradientBrush, null, new Rect(0.0, 34.4, P_0, 2.0));
					BitmapSource bitmapSource2 = A(0);
					Size size = ((bitmapSource2 != null) ? new Size(bitmapSource2.Width, bitmapSource2.Height) : default(Size));
					Brush[] array = new Brush[2];
					BitmapSource bitmapSource3 = A(0);
					array[0] = ((bitmapSource3 != null) ? A(bitmapSource3, num3) : null);
					BitmapSource bitmapSource4 = A(1);
					array[1] = ((bitmapSource4 != null) ? A(bitmapSource4, num3) : null);
					Brush[] array2 = array;
					int[] array3 = new int[2] { -1, 1 };
					foreach (int num6 in array3)
					{
						double num7 = ((num6 < 0) ? P_1 : (P_0 - P_1));
						bool flag = num6 < 0 == i >= 0.0;
						Brush[] array4 = new Brush[2]
						{
							A(this.m_a, num2, flag),
							A(this.m_B, num2, flag)
						};
						drawingContext.PushClip(new RectangleGeometry(new Rect((num6 < 0) ? 0.0 : P_1, 0.0, num7, 37.0)));
						for (int num8 = (int)Math.Floor((0.0 - I - 140.0 - 16.0) / 250.0); I + (double)num8 * 250.0 < num7 + 16.0; num8++)
						{
							double num9 = I + (double)num8 * 250.0;
							double num10 = ((num6 > 0) ? (P_1 + num9) : (P_1 - num9 - 140.0));
							int num11 = (num8 % 2 + 2) % 2;
							Brush brush = array2[num11];
							if (brush != null)
							{
								drawingContext.DrawRectangle(brush, null, new Rect(new Point(num10 - 16.0, 14.899999999999999), size));
							}
							drawingContext.DrawRoundedRectangle(array4[num11], null, new Rect(num10, 33.9, 140.0, 3.0), 1.5, 1.5);
						}
						drawingContext.Pop();
					}
				}
			}
			RenderOptions.SetBitmapScalingMode(drawingGroup, BitmapScalingMode.NearestNeighbor);
			drawingGroup.Freeze();
			return drawingGroup;
		}

		private static Brush A(Color P_0, double P_1, bool P_2)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush
			{
				StartPoint = new Point((!P_2) ? 1 : 0, 0.5),
				EndPoint = new Point(P_2 ? 1 : 0, 0.5)
			};
			double[] array = new double[7] { 0.0, 0.2, 0.4, 0.6, 0.8, 0.9, 1.0 };
			foreach (double offset in array)
			{
				linearGradientBrush.GradientStops.Add(new GradientStop(a(A(P_0, q.m_A, Math.Pow(offset, 3.0) * 0.85), P_1 * Math.Pow(offset, 1.4)), offset));
			}
			linearGradientBrush.Freeze();
			return linearGradientBrush;
		}

		private static Brush A(BitmapSource P_0, double P_1)
		{
			ImageBrush imageBrush = new ImageBrush(P_0);
			imageBrush.Opacity = Math.Clamp(P_1, 0.0, 1.0);
			imageBrush.Freeze();
			return imageBrush;
		}

		private BitmapSource? A(int P_0)
		{
			BitmapSource[] array = this.m_A;
			int num = P_0;
			return array[num] ?? (array[num] = A(140.0, 9.0, h, delegate(DrawingContext drawingContext)
			{
				drawingContext.DrawRoundedRectangle(A(A((P_0 == 0) ? this.m_a : this.m_B), 1.0), null, new Rect(0.0, 0.0, 140.0, 9.0), 4.5, 4.5);
			}));
		}

		private BitmapSource? A(double P_0, double P_1)
		{
			if (this.m_A != null)
			{
				(double, double, Color, Color) tuple = this.m_A;
				double num = P_0;
				Color color = this.m_a;
				Color color2 = this.m_B;
				if (tuple.Item1 == num && tuple.Item2 == P_1 && !(tuple.Item3 != color) && !(tuple.Item4 != color2))
				{
					goto IL_0171;
				}
			}
			LinearGradientBrush A = new LinearGradientBrush
			{
				MappingMode = BrushMappingMode.Absolute,
				StartPoint = new Point(0.0, 0.0),
				EndPoint = new Point(P_0, 0.0),
				GradientStops = 
				{
					new GradientStop(q.A(this.m_a), 0.0),
					new GradientStop(q.A(this.m_B), P_1 / P_0),
					new GradientStop(q.A(this.m_a), 1.0)
				}
			};
			A.Freeze();
			this.m_A = q.A(P_0, 2.0, h, delegate(DrawingContext drawingContext)
			{
				drawingContext.DrawRectangle(A, null, new Rect(0.0, 0.0, P_0, 2.0));
			});
			this.m_A = (W: P_0, C: P_1, A: this.m_a, B: this.m_B);
			goto IL_0171;
			IL_0171:
			return this.m_A;
		}

		private static BitmapSource? A(double P_0, double P_1, double P_2, Action<DrawingContext> P_3)
		{
			try
			{
				DrawingVisual drawingVisual = new DrawingVisual
				{
					Effect = new BlurEffect
					{
						Radius = 10.0,
						KernelType = KernelType.Gaussian
					}
				};
				using (DrawingContext drawingContext = drawingVisual.RenderOpen())
				{
					drawingContext.PushTransform(new TranslateTransform(16.0, 16.0));
					P_3(drawingContext);
					drawingContext.Pop();
				}
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)Math.Ceiling((P_0 + 32.0) * P_2), (int)Math.Ceiling((16.0 + P_1 / 2.0 + 1.6000000000000014) * P_2), 96.0 * P_2, 96.0 * P_2, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(drawingVisual);
				renderTargetBitmap.Freeze();
				return renderTargetBitmap;
			}
			catch (Exception)
			{
				return null;
			}
		}

		private static Color A(Color P_0)
		{
			return Color.FromRgb((byte)Math.Min(255.0, (double)(int)P_0.R * 1.5), (byte)Math.Min(255.0, (double)(int)P_0.G * 1.5), (byte)Math.Min(255.0, (double)(int)P_0.B * 1.5));
		}

		private static Brush A(Color P_0, double P_1)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(a(P_0, P_1));
			solidColorBrush.Freeze();
			return solidColorBrush;
		}

		private static Color a(Color P_0, double P_1)
		{
			return Color.FromArgb((byte)Math.Round(255.0 * Math.Clamp(P_1, 0.0, 1.0)), P_0.R, P_0.G, P_0.B);
		}

		private static Color A(Color P_0, Color P_1, double P_2)
		{
			return Color.FromRgb((byte)Math.Round((double)(int)P_0.R + (double)(P_1.R - P_0.R) * P_2), (byte)Math.Round((double)(int)P_0.G + (double)(P_1.G - P_0.G) * P_2), (byte)Math.Round((double)(int)P_0.B + (double)(P_1.B - P_0.B) * P_2));
		}

		private static (double H, double S, double L) a(Color P_0)
		{
			double num = (double)(int)P_0.R / 255.0;
			double num2 = (double)(int)P_0.G / 255.0;
			double num3 = (double)(int)P_0.B / 255.0;
			double num4 = Math.Max(num, Math.Max(num2, num3));
			double num5 = Math.Min(num, Math.Min(num2, num3));
			double num6 = (num4 + num5) / 2.0;
			if (num4 == num5)
			{
				return (H: 0.0, S: 0.0, L: num6);
			}
			double num7 = num4 - num5;
			double item = ((num6 > 0.5) ? (num7 / (2.0 - num4 - num5)) : (num7 / (num4 + num5)));
			return (H: ((num4 == num) ? ((num2 - num3) / num7 + (double)((num2 < num3) ? 6 : 0)) : ((num4 == num2) ? ((num3 - num) / num7 + 2.0) : ((num - num2) / num7 + 4.0))) * 60.0, S: item, L: num6);
		}

		private static Color A(double P_0, double P_1, double P_2)
		{
			B b2 = default(B);
			b2.A = P_0;
			b2.a = P_1;
			b2.B = P_2;
			return Color.FromRgb((byte)Math.Round(A(0.0, ref b2)), (byte)Math.Round(A(8.0, ref b2)), (byte)Math.Round(A(4.0, ref b2)));
		}

		private static double B(Color P_0)
		{
			return a(P_0).S;
		}

		private static Color b(Color P_0)
		{
			var (num, val, val2) = a(P_0);
			return A(num, Math.Max(val, 0.72), Math.Min(0.72, Math.Max(0.62, val2)));
		}

		[CompilerGenerated]
		internal static double A(double P_0, ref B P_1)
		{
			double num = (P_0 + P_1.A / 30.0) % 12.0;
			double num2 = P_1.a * Math.Min(P_1.B, 1.0 - P_1.B);
			return 255.0 * (P_1.B - num2 * Math.Max(-1.0, Math.Min(num - 3.0, Math.Min(9.0 - num, 1.0))));
		}
	}
}

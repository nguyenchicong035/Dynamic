using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;

namespace B
{
	internal sealed class R
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<(double X, double S), double> A;

			internal double A((double X, double S) q)
			{
				return q.X;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct a
		{
			public List<(double X, double Y)> A;

			public double A;
		}

		[CompilerGenerated]
		private sealed class B
		{
			public List<(double X, double Y)> A;

			public double A;

			internal (double X, double Y) A(int P_0)
			{
				return this.A[Math.Min(this.A.Count - 1, (int)Math.Round((double)P_0 * this.A))];
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct b
		{
			public char A;

			public double A;

			public double a;

			public double B;
		}

		[CompilerGenerated]
		private sealed class C
		{
			public double A;

			public R A;

			public double a;

			public Func<(double T, double S), (double X, double S)> A;

			public Func<(double X, double S), bool> A;

			internal (double X, double S) A((double T, double S) b)
			{
				return (X: this.A - (this.A.m_C - b.T) * 110.0, S: b.S);
			}

			internal bool a((double X, double S) q)
			{
				return q.X > this.a - 14.0;
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public double A;

			internal bool A((double T, double S) x)
			{
				return this.A - x.T >= 8.0;
			}
		}

		private static readonly Dictionary<string, (double Attack, double Decay)> m_A = new Dictionary<string, (double, double)>
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF()] = (0.03, 0.18),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC()] = (0.08, 0.6),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf()] = (0.0, 0.2),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE()] = (0.03, 0.28),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()] = (0.02, 0.42),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc()] = (0.12, 0.9),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()] = (0.01, 0.3),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe()] = (0.12, 0.6),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD()] = (0.02, 0.35),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd()] = (0.01, 0.45),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG()] = (0.02, 0.3)
		};

		private static readonly System.Windows.Media.Color m_A = System.Windows.Media.Color.FromRgb(127, 166, 245);

		private static readonly System.Windows.Media.Color m_a = System.Windows.Media.Color.FromRgb(127, 184, byte.MaxValue);

		private static readonly System.Windows.Media.Color m_B = System.Windows.Media.Color.FromRgb(242, 248, byte.MaxValue);

		private static readonly System.Windows.Media.Color m_b = System.Windows.Media.Color.FromRgb(byte.MaxValue, 92, 122);

		private const double m_A = 110.0;

		private readonly List<(Shape Shape, double Scale)> m_A = new List<(Shape, double)>();

		private readonly List<Shape> m_A = new List<Shape>();

		private readonly List<Shape> m_a = new List<Shape>();

		private readonly List<Shape> m_B = new List<Shape>();

		private readonly List<Canvas> m_A = new List<Canvas>();

		private readonly List<(double T, double S)> m_A = new List<(double, double)>();

		private readonly Dictionary<int, double> m_A = new Dictionary<int, double>();

		private string m_A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();

		private (System.Windows.Media.Color A, System.Windows.Media.Color B) m_A = (A: R.m_A, B: System.Windows.Media.Color.FromRgb(181, 140, byte.MaxValue));

		private string m_a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();

		private double m_a;

		private double m_B;

		private double m_b;

		private bool m_A;

		private System.Windows.Controls.Image? m_A;

		private Border? m_A;

		private Path? m_A;

		private Canvas? m_A;

		private Ellipse? m_A;

		private Ellipse? m_a;

		private Canvas? m_a;

		private TranslateTransform? m_A;

		private TranslateTransform? m_a;

		private Path? m_a;

		private Ellipse? m_B;

		private readonly RectangleGeometry m_A = new RectangleGeometry();

		private readonly RectangleGeometry m_a = new RectangleGeometry();

		private readonly SolidColorBrush m_A = new SolidColorBrush(R.m_A);

		private readonly SolidColorBrush m_a = new SolidColorBrush(System.Windows.Media.Color.FromArgb(102, R.m_A.R, R.m_A.G, R.m_A.B));

		private readonly SolidColorBrush m_B = new SolidColorBrush(R.m_A);

		private readonly System.Windows.Media.Pen m_A;

		private readonly GeometryDrawing m_A = new GeometryDrawing(null, new System.Windows.Media.Pen(new SolidColorBrush(System.Windows.Media.Color.FromArgb(89, R.m_b.R, R.m_b.G, R.m_b.B)), 4.0)
		{
			LineJoin = PenLineJoin.Round,
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round
		}, Geometry.Empty);

		private readonly GeometryDrawing m_a = new GeometryDrawing(null, new System.Windows.Media.Pen(new SolidColorBrush(R.m_b), 1.4)
		{
			LineJoin = PenLineJoin.Round
		}, Geometry.Empty);

		private readonly TranslateTransform m_B = new TranslateTransform();

		private double m_C;

		private double m_c;

		private double m_D = 1.0;

		private double m_d;

		private double E;

		private double e;

		private bool m_a;

		private readonly double[] m_A = new double[4];

		private int m_A;

		private int m_a;

		private double F;

		private double f;

		private double G;

		private double g = 9.0;

		private double H;

		private double h = double.NaN;

		private int m_B;

		private int m_b = -1;

		private double I;

		private double i;

		private double J;

		private double j;

		private double K;

		private double k;

		private int m_C;

		[CompilerGenerated]
		private readonly Canvas m_B = new Canvas
		{
			IsHitTestVisible = false
		};

		[CompilerGenerated]
		private readonly Canvas m_b = new Canvas
		{
			IsHitTestVisible = false
		};

		[CompilerGenerated]
		private double L;

		private double l = 1.0;

		private bool m_B;

		private double M;

		private double m;

		private double N;

		private bool m_b;

		public Canvas Outer
		{
			[CompilerGenerated]
			get
			{
				return this.m_B;
			}
		}

		public Canvas Inner
		{
			[CompilerGenerated]
			get
			{
				return this.m_b;
			}
		}

		public double Visible
		{
			[CompilerGenerated]
			get
			{
				return L;
			}
			[CompilerGenerated]
			set
			{
				L = num;
			}
		}

		public string Theme
		{
			get
			{
				return this.m_A;
			}
			set
			{
				if (this.m_A != text)
				{
					this.m_A = text;
					this.m_a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
				}
			}
		}

		public (System.Windows.Media.Color A, System.Windows.Media.Color B) Tones
		{
			get
			{
				return this.m_A;
			}
			set
			{
				(System.Windows.Media.Color, System.Windows.Media.Color) tuple = this.m_A;
				(System.Windows.Media.Color, System.Windows.Media.Color) tuple2 = value;
				if (tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2)
				{
					this.m_A = value;
					this.m_a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
				}
			}
		}

		public bool Animates
		{
			get
			{
				if (this.m_A != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl())
				{
					return R.m_A.ContainsKey(this.m_A);
				}
				return false;
			}
		}

		public bool Settled
		{
			get
			{
				if (this.m_c < 0.004)
				{
					return this.m_D < 0.004;
				}
				return false;
			}
		}

		public R()
		{
			this.m_A = new System.Windows.Media.Pen(this.m_B, 4.0);
		}

		public bool A(double P_0)
		{
			l += P_0;
			if (this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb() && !this.m_b && (double.IsNaN(h) || this.m_C - h > 0.4))
			{
				if (this.m_B)
				{
					return false;
				}
				this.m_B = true;
				return true;
			}
			this.m_B = false;
			string text = this.m_A;
			int num = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()) ? 60 : ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd())) ? 30 : 20));
			int num2 = num;
			if (l < 1.0 / (double)num2 - 0.002)
			{
				return false;
			}
			l = 0.0;
			return true;
		}

		public void A()
		{
			this.m_c = 0.0;
			this.m_D = 1.0;
			this.m_d = 0.0;
			E = (e = 0.0);
			this.m_A.Clear();
		}

		public void A(double P_0, double P_1, double P_2, bool P_3)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 6, invariantCulture);
			handler.AppendFormatted(this.m_A);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
			handler.AppendFormatted(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
			handler.AppendFormatted(P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
			handler.AppendFormatted(P_2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
			handler.AppendFormatted(P_3);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
			handler.AppendFormatted(this.m_A);
			string text = string.Create(invariantCulture, ref handler);
			if (text == this.m_a)
			{
				return;
			}
			this.m_a = text;
			bool flag = P_3;
			this.m_a = P_0;
			this.m_B = P_1;
			this.m_b = P_2;
			this.m_A = flag;
			Outer.Children.Clear();
			Inner.Children.Clear();
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_a.Clear();
			this.m_B.Clear();
			this.m_A.Clear();
			this.m_A = null;
			this.m_A = null;
			this.m_A = (this.m_a = null);
			this.m_A = (this.m_a = null);
			this.m_B = null;
			Outer.Clip = (P_3 ? new RectangleGeometry(new Rect(-60.0, 0.0, P_0 + 120.0, P_1 + 60.0)) : null);
			Inner.Clip = a(P_0, P_1, P_2, P_3);
			(System.Windows.Media.Color A, System.Windows.Media.Color B) tuple = this.m_A;
			System.Windows.Media.Color item = tuple.A;
			System.Windows.Media.Color item2 = tuple.B;
			string text2 = this.m_A;
			if (text2 == null)
			{
				return;
			}
			switch (text2.Length)
			{
			case 7:
				switch (text2[0])
				{
				case 'b':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC())
					{
						this.m_A = A(14.0, 5.0, item);
					}
					break;
				case 'm':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD())
					{
						b(item, item2);
					}
					break;
				}
				break;
			case 4:
				switch (text2[0])
				{
				case 'n':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR())
					{
						this.m_A = A(12.0, 3.0, item);
						A(item, item2);
					}
					break;
				case 'd':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE())
					{
						A(Outer, new Rect(-16.0, -16.0, P_0 + 32.0, P_1 + 32.0), new GeometryDrawing(this.m_a, null, this.m_a), new GeometryDrawing(null, new System.Windows.Media.Pen(this.m_A, 2.0), this.m_A));
						A(Inner, new Rect(-10.0, -10.0, P_0 + 20.0, P_1 + 20.0), new GeometryDrawing(null, this.m_A, a(P_0, P_1, P_2, P_3)));
					}
					break;
				case 'b':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb())
					{
						this.m_A = A(10.0, 2.0, R.m_a);
						B();
					}
					break;
				case 'w':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe())
					{
						C();
					}
					break;
				}
				break;
			case 5:
				switch (text2[0])
				{
				case 'r':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf())
					{
						b();
					}
					break;
				case 's':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd())
					{
						c();
					}
					break;
				case 'p':
					if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG())
					{
						A(Inner, new Rect(0.0, P_1 - 20.0, P_0, 20.0), this.m_A, this.m_a);
						this.m_B = new Ellipse
						{
							Width = 4.0,
							Height = 4.0,
							Fill = A(new SolidColorBrush(R.m_b)),
							RenderTransform = this.m_B
						};
						Canvas.SetLeft(this.m_B, P_0 - P_2 - 4.0 - 2.0);
						Canvas.SetTop(this.m_B, P_1 - 5.0 - 2.0);
						Inner.Children.Add(this.m_B);
					}
					break;
				case 'q':
					break;
				}
				break;
			case 2:
				if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF())
				{
					a(item, item2);
				}
				break;
			case 6:
				if (text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc())
				{
					B(item, item2);
				}
				break;
			case 3:
				break;
			}
		}

		public void A(double P_0, I P_1, bool P_2)
		{
			double A = (this.m_C += P_0);
			double num = (P_2 ? P_1.Level : 0.0);
			double num2 = (P_2 ? P_1.Bass : 0.0);
			double num3 = (P_2 ? P_1.Mid : 0.0);
			double num4 = (P_2 ? P_1.Treble : 0.0);
			double num5 = (P_2 ? P_1.Beat : 0.0);
			bool fake = P_1.Fake;
			this.m_c += ((double)(P_2 ? 1 : 0) - this.m_c) * Math.Min(1.0, P_0 / (P_2 ? 0.1 : 0.2));
			this.m_d = (P_2 ? 0.0 : (this.m_d + P_0));
			this.m_D += ((double)((!(this.m_d > 10.0)) ? 1 : 0) - this.m_D) * Math.Min(1.0, P_0 / 0.13);
			if (R.m_A.TryGetValue(this.m_A, out (double, double) value))
			{
				double num6 = (fake ? Math.Min(num5, 0.55) : num5);
				if (num6 > 0.0)
				{
					e = Math.Max(num6, E);
					this.m_a = true;
				}
				if (this.m_a)
				{
					E = ((value.Item1 > 0.0) ? Math.Min(e, E + P_0 / value.Item1 * e) : e);
					this.m_a = E < e;
				}
				else
				{
					E *= Math.Exp((0.0 - P_0) / (value.Item2 / 3.0));
				}
			}
			double[] array = new double[4]
			{
				num2,
				(num2 + num3) / 2.0,
				num3,
				num4
			};
			for (int num7 = 0; num7 < 4; num7++)
			{
				double val = Math.Min(1.0, array[num7] * (fake ? 0.6 : 1.0) + 0.06 * Math.Sin(A * (double)(7 + num7 * 3)));
				this.m_A[num7] = Math.Max(val, this.m_A[num7] * Math.Exp((0.0 - P_0) / 0.06));
			}
			F += P_0;
			if (F >= 1.0 / 30.0)
			{
				int num8 = (int)Math.Min(10.0, Math.Floor(num * (double)(fake ? 6 : 11) * this.m_c));
				if (num8 >= this.m_A)
				{
					this.m_A = num8;
				}
				else if ((f += F) >= 0.05)
				{
					this.m_A = Math.Max(num8, this.m_A - 1);
					f = 0.0;
				}
				if (this.m_A >= this.m_a)
				{
					this.m_a = this.m_A;
					G = 0.4;
				}
				else if ((G -= F) <= 0.0)
				{
					this.m_a = Math.Max(this.m_A, this.m_a - 1);
					G = 0.08;
				}
				F = 0.0;
			}
			g = ((num5 >= 0.5 && !fake) ? 0.0 : (g + P_0));
			H = ((num5 >= 0.8 && !fake) ? 0.06 : (H - P_0));
			if (num5 >= 0.6 && !fake)
			{
				h = A;
				this.m_B++;
				int num9 = (this.m_A ? 3 : 4);
				this.m_b = this.m_B % num9;
			}
			I += P_0 / 16.0 * (1.0 + num3) * this.m_c;
			k += P_0 * this.m_c * (fake ? 0.08 : (0.1 + 0.25 * num));
			i += P_0 * (22.0 + 20.0 * num) * this.m_c * (fake ? 0.6 : 1.0);
			J += P_0 * (30.0 + 24.0 * num) * this.m_c * (fake ? 0.6 : 1.0);
			double num10 = num * (fake ? 0.6 : 1.0);
			j += (num10 - j) * Math.Min(1.0, P_0 / ((num10 > j) ? 0.12 : 0.2));
			K += P_0 * this.m_c * (fake ? 5.5 : ((13.0 + 36.0 * num) * (1.0 + 1.5 * ((this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD()) ? E : 0.0))));
			if (num5 >= 0.3)
			{
				this.m_C++;
				for (int num11 = 0; num11 < 5; num11++)
				{
					if (this.m_A.Count <= 0)
					{
						break;
					}
					this.m_A[(this.m_C * 7 + num11 * 5) % this.m_A.Count] = (fake ? 0.5 : Math.Min(1.0, num5));
				}
			}
			foreach (int item in this.m_A.Keys.ToList())
			{
				this.m_A[item] *= Math.Exp((0.0 - P_0) / 0.15);
			}
			if (num5 >= 0.2)
			{
				if (this.m_A.Count != 0)
				{
					double num12 = A;
					List<(double T, double S)> list = this.m_A;
					if (!(num12 - list[list.Count - 1].T > 0.25))
					{
						goto IL_07b2;
					}
				}
				this.m_A.Add((A, (fake ? 0.5 : Math.Min(1.0, num5)) * this.m_c));
			}
			goto IL_07b2;
			IL_07b2:
			this.m_A.RemoveAll(((double T, double S) tuple) => A - tuple.T >= 8.0);
			M = num;
			m = num2;
			N = num4;
			this.m_b = fake;
		}

		public void A(bool P_0 = false)
		{
			a();
			double num = this.m_c;
			double num2 = this.m_D;
			double num3 = M * num;
			double num4 = E * num;
			string text = this.m_A;
			if (text == null)
			{
				return;
			}
			switch (text.Length)
			{
			case 7:
				switch (text[0])
				{
				case 'b':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC() && this.m_A != null)
					{
						this.m_A.Opacity = (P_0 ? 0.22 : ((0.16 + 0.48 * num4 + 0.16 * num3) * num + 0.12 * num2 * (1.0 - num)));
						A(this.m_A, P_0 ? 1.0 : (1.0 + 0.006 * num4));
					}
					break;
				case 'm':
				{
					if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD()))
					{
						break;
					}
					int count = this.m_A.Count;
					double num13 = ((count > 0) ? (K % (double)count) : 0.0);
					for (int num14 = 0; num14 < count; num14++)
					{
						double num15 = 0.0;
						double[] array = new double[2]
						{
							num13,
							(num13 + (double)count / 2.0) % (double)count
						};
						foreach (double num17 in array)
						{
							double num18 = ((num17 - (double)num14) % (double)count + (double)count) % (double)count;
							double num19 = (((double)num14 - num17) % (double)count + (double)count) % (double)count;
							num15 = Math.Max(num15, (num19 < 1.2) ? (1.0 - num19 / 1.2) : Math.Exp((0.0 - num18) / 4.5));
						}
						double num20 = Math.Min(1.0, num15 * num + (this.m_b ? 0.0 : (0.4 * E * num)));
						Shape item = this.m_A[num14].Shape;
						item.Opacity = (P_0 ? 0.35 : (0.2 + 0.8 * num20 * num + 0.12 * num2 * (1.0 - num)));
						A(item, P_0 ? 1.0 : (0.75 + 0.6 * num20));
					}
					break;
				}
				}
				break;
			case 4:
				switch (text[0])
				{
				case 'n':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR() && this.m_A != null && this.m_A != null && this.m_A != null)
					{
						double num10 = (0.55 + 0.45 * num3) * num + 0.35 * num2 * (1.0 - num);
						this.m_A.Opacity = (P_0 ? 0.7 : num10);
						this.m_A.Opacity = (P_0 ? 0.0 : Math.Min(1.0, num10 * ((H > 0.0) ? 1.5 : 1.0)));
						this.m_A.StrokeDashOffset = (0.0 - k) * D() / 1.5;
						this.m_A.Opacity = (P_0 ? 0.0 : ((0.3 + 0.3 * num3 + 0.4 * num4) * num));
					}
					break;
				case 'd':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE())
					{
						double num9 = Math.Min(1.0, g / 0.42);
						A(this.m_A, num9 * 12.0);
						this.m_A.Opacity = (P_0 ? 0.0 : ((1.0 - num9) * 0.8 * num));
						A(this.m_a, num4 * 4.0);
						this.m_a.Opacity = (P_0 ? 0.0 : (num4 * 0.55 * num));
						this.m_A.Thickness = 2.0 * (2.0 + 6.0 * m * num);
						this.m_B.Opacity = (P_0 ? 0.0 : (0.22 * m * num));
					}
					break;
				case 'b':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb() && this.m_A != null)
					{
						double num11 = (double.IsNaN(h) ? 0.0 : c(this.m_C - h));
						this.m_A.Opacity = (P_0 ? 0.0 : ((this.m_b ? Math.Min(0.3, E) : num11) * num * 0.7));
						for (int num12 = 0; num12 < this.m_A.Count; num12++)
						{
							this.m_A[num12].Opacity = ((!P_0 && !this.m_b && num12 == this.m_b) ? (num11 * num) : 0.0);
						}
					}
					break;
				case 'w':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe() && this.m_a != null && this.m_A != null && this.m_a != null && this.m_a != null)
					{
						this.m_A.X = 0.0 - i % 90.0;
						this.m_a.X = J % 70.0 - 70.0;
						((ScaleTransform)this.m_a.RenderTransform).ScaleY = 0.35 + 0.65 * j * num;
						this.m_a.Opacity = ((!P_0) ? 1 : 0);
						this.m_a.Opacity = 0.5 + 0.5 * num4;
					}
					break;
				}
				break;
			case 5:
				switch (text[0])
				{
				case 'r':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf())
					{
						for (int num23 = 0; num23 < this.m_B.Count; num23++)
						{
							int num24 = num23 % 10;
							bool flag = this.m_a > 0 && num24 == this.m_a - 1 && num24 >= this.m_A;
							this.m_B[num23].Opacity = (P_0 ? 0.0 : ((num24 < this.m_A || flag) ? 1.0 : (0.14 * num)));
							this.m_B[num23].Fill = (flag ? System.Windows.Media.Brushes.White : ((System.Windows.Media.Brush)this.m_B[num23].Tag));
						}
					}
					break;
				case 's':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd())
					{
						for (int num25 = 0; num25 < this.m_A.Count; num25++)
						{
							double valueOrDefault = this.m_A.GetValueOrDefault(num25);
							double num26 = 0.5 + 0.5 * Math.Sin(this.m_C * (2.0 + (double)(num25 % 5) * 0.7) * (0.6 + N) + (double)num25 * 2.1);
							this.m_A[num25].Opacity = (P_0 ? 0.0 : Math.Min(1.0, (0.3 + 0.5 * num26 * (0.4 + 0.6 * M) + valueOrDefault) * num));
							A(this.m_A[num25], 0.7 + 0.25 * num26 + 0.9 * valueOrDefault);
						}
					}
					break;
				case 'p':
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG() && this.m_B != null)
					{
						Geometry geometry = (P_0 ? Geometry.Empty : Geometry.Parse(d()));
						GeometryDrawing geometryDrawing = this.m_a;
						Geometry geometry2 = (this.m_A.Geometry = geometry);
						geometryDrawing.Geometry = geometry2;
						(double T, double S) obj;
						if (this.m_A.Count <= 0)
						{
							obj = (-9.0, 0.0);
						}
						else
						{
							List<(double T, double S)> list = this.m_A;
							obj = list[list.Count - 1];
						}
						(double, double) tuple = obj;
						double num21 = this.m_C - tuple.Item1;
						double num22 = ((num21 < 0.06) ? (9.0 * tuple.Item2 * num21 / 0.06) : ((num21 < 0.12) ? (9.0 * tuple.Item2 * (1.0 - (num21 - 0.06) / 0.06)) : 0.0));
						this.m_B.Y = 0.0 - num22;
						this.m_B.Opacity = (P_0 ? 0.0 : num);
					}
					break;
				case 'q':
					break;
				}
				break;
			case 2:
				if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF())
				{
					for (int num7 = 0; num7 < this.m_a.Count; num7++)
					{
						double num8 = this.m_A[num7] * num;
						((ScaleTransform)this.m_a[num7].RenderTransform).ScaleX = 0.25 + 0.75 * num8;
						this.m_a[num7].Opacity = (P_0 ? 0.0 : ((0.3 + 0.7 * num8) * num));
					}
				}
				break;
			case 6:
				if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc() && this.m_A != null && this.m_A != null && this.m_a != null)
				{
					double num5 = I % 1.0;
					double num6 = ((I % 2.0 < 1.0) ? (I % 1.0) : (1.0 - I % 1.0));
					A(this.m_A, this.m_A ? 0.0 : (num5 * this.m_a), this.m_A ? ((0.2 + 0.7 * num6) * this.m_B) : 0.0);
					A(this.m_a, (1.0 - num5) * this.m_a, this.m_B);
					this.m_A.Opacity = (P_0 ? 0.0 : ((0.55 + 0.3 * num3 + 0.3 * num4) * num));
				}
				break;
			case 3:
				break;
			}
		}

		public void a()
		{
			if (Math.Abs(Outer.Opacity - Visible) > 0.001)
			{
				Canvas outer = Outer;
				double opacity = (Inner.Opacity = Visible);
				outer.Opacity = opacity;
			}
		}

		private System.Windows.Controls.Image A(double P_0, double P_1, System.Windows.Media.Color P_2)
		{
			double num = P_1 + P_0 * 1.5;
			Border border = new Border
			{
				Width = this.m_a + 2.0 * P_1,
				Height = this.m_B + 2.0 * P_1,
				CornerRadius = a(this.m_b + P_1),
				Background = new SolidColorBrush(P_2),
				Effect = new BlurEffect
				{
					Radius = P_0,
					KernelType = KernelType.Gaussian
				},
				Margin = new Thickness(num - P_1)
			};
			System.Windows.Size size = new System.Windows.Size(this.m_a + 2.0 * num, this.m_B + 2.0 * num);
			border.Measure(size);
			border.Arrange(new Rect(size));
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height), 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(border);
			renderTargetBitmap.Freeze();
			System.Windows.Controls.Image image = new System.Windows.Controls.Image
			{
				Source = renderTargetBitmap,
				Width = size.Width,
				Height = size.Height,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				RenderTransform = new ScaleTransform()
			};
			Canvas.SetLeft(image, 0.0 - num);
			Canvas.SetTop(image, 0.0 - num);
			Outer.Children.Add(image);
			return image;
		}

		private void A(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1)
		{
			this.m_A = new Border
			{
				Width = this.m_a,
				Height = this.m_B,
				CornerRadius = a(this.m_b),
				BorderThickness = new Thickness(1.5),
				BorderBrush = A(new LinearGradientBrush(new GradientStopCollection
				{
					new GradientStop(P_0, 0.0),
					new GradientStop(P_1, 0.5),
					new GradientStop(P_0, 1.0)
				}, 0.0))
			};
			double num = D();
			this.m_A = new Path
			{
				Data = a(this.m_a - 1.5, this.m_B - 1.5, Math.Max(0.0, this.m_b - 0.75), this.m_A),
				Stroke = A(new LinearGradientBrush(new GradientStopCollection
				{
					new GradientStop(Colors.White, 0.0),
					new GradientStop(P_1, 1.0)
				}, 0.0)),
				StrokeThickness = 1.5,
				StrokeDashArray = new DoubleCollection
				{
					num * 0.06 / 1.5,
					num * 0.44 / 1.5
				},
				StrokeDashCap = PenLineCap.Round
			};
			Canvas.SetLeft(this.m_A, 0.75);
			Canvas.SetTop(this.m_A, 0.75);
			Inner.Children.Add(this.m_A);
			Inner.Children.Add(this.m_A);
		}

		private void B()
		{
			string text = (this.m_A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFH() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFg());
			for (int num = 0; num < text.Length; num++)
			{
				(string Main, string Twigs) tuple = A(text[num], 11 + num * 7);
				string item = tuple.Main;
				string item2 = tuple.Twigs;
				Canvas canvas = new Canvas
				{
					Opacity = 0.0
				};
				canvas.Children.Add(A(item, R.m_a, 5.0, 0.35));
				canvas.Children.Add(A(item, R.m_B, 1.5, 1.0));
				canvas.Children.Add(A(item2, R.m_a, 2.5, 0.3));
				canvas.Children.Add(A(item2, R.m_B, 0.8, 0.9));
				Inner.Children.Add(canvas);
				this.m_A.Add(canvas);
			}
		}

		private void a(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1)
		{
			double num = (this.m_a - 2.0 * this.m_b - 24.0) / 4.0;
			System.Windows.Media.Color[] array = new System.Windows.Media.Color[4]
			{
				P_0,
				A(P_0, P_1, 1.0 / 3.0),
				A(P_0, P_1, 2.0 / 3.0),
				P_1
			};
			for (int num2 = 0; num2 < 4; num2++)
			{
				System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
				{
					Width = num,
					Height = 3.0,
					RadiusX = 1.5,
					RadiusY = 1.5,
					Fill = A(new SolidColorBrush(array[num2])),
					RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
					RenderTransform = new ScaleTransform()
				};
				Canvas.SetLeft(rectangle, this.m_b + (double)num2 * (num + 8.0));
				Canvas.SetTop(rectangle, this.m_B - 7.0);
				Inner.Children.Add(rectangle);
				this.m_a.Add(rectangle);
			}
		}

		private void b()
		{
			double num = this.m_a / 2.0;
			for (int num2 = 0; num2 < 2; num2++)
			{
				for (int num3 = 0; num3 < 10; num3++)
				{
					SolidColorBrush solidColorBrush = A(new SolidColorBrush(A(num3)));
					System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
					{
						Width = 12.0,
						Height = 4.0,
						RadiusX = 1.0,
						RadiusY = 1.0,
						Fill = solidColorBrush,
						Tag = solidColorBrush
					};
					Canvas.SetLeft(rectangle, (num2 == 0) ? (num - 7.0 - (double)((num3 + 1) * 14) + 2.0) : (num + 7.0 + (double)(num3 * 14)));
					Canvas.SetTop(rectangle, this.m_B - 9.0);
					Inner.Children.Add(rectangle);
					this.m_B.Add(rectangle);
				}
			}
		}

		private void B(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1)
		{
			this.m_A = A(P_0);
			this.m_a = A(P_1);
			this.m_A = new Canvas
			{
				Clip = A(new CombinedGeometry(GeometryCombineMode.Exclude, a(this.m_a, this.m_B, this.m_b, this.m_A), A(a(this.m_a - 20.0, this.m_B - 20.0, Math.Max(0.0, this.m_b - 10.0), this.m_A), 10.0, 10.0))),
				Children = 
				{
					(UIElement)this.m_A,
					(UIElement)this.m_a
				}
			};
			Inner.Children.Add(this.m_A);
		}

		private void C()
		{
			this.m_A = new TranslateTransform();
			this.m_a = new TranslateTransform();
			Path element = new Path
			{
				Data = Geometry.Parse(B(90.0, 3.5, this.m_B - 9.0, true)),
				Fill = A(new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, 30, 90, 138))),
				RenderTransform = this.m_A
			};
			Path element2 = new Path
			{
				Data = Geometry.Parse(B(70.0, 3.0, this.m_B - 6.0, true)),
				Fill = A(new SolidColorBrush(System.Windows.Media.Color.FromArgb(153, 46, 134, 193))),
				RenderTransform = this.m_a
			};
			this.m_a = new Path
			{
				Data = Geometry.Parse(B(70.0, 3.0, this.m_B - 6.0, false)),
				Stroke = A(new SolidColorBrush(System.Windows.Media.Color.FromRgb(143, 211, byte.MaxValue))),
				StrokeThickness = 1.2,
				RenderTransform = this.m_a
			};
			this.m_a = new Canvas
			{
				Width = this.m_a,
				Height = this.m_B,
				RenderTransformOrigin = new System.Windows.Point(0.5, 1.0),
				RenderTransform = new ScaleTransform(),
				Children = 
				{
					(UIElement)element,
					(UIElement)element2,
					(UIElement)this.m_a
				}
			};
			Inner.Children.Add(this.m_a);
		}

		private void b(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1)
		{
			List<(double, double)> list = A(B(4.0), 16.0, !this.m_A);
			for (int num = 0; num < list.Count; num++)
			{
				System.Windows.Media.Color color = A(P_0, P_1, 0.5 - 0.5 * Math.Cos((double)num / (double)list.Count * 2.0 * Math.PI));
				Ellipse ellipse = new Ellipse
				{
					Width = 3.6,
					Height = 3.6,
					Fill = A(new SolidColorBrush(color)),
					RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
					RenderTransform = new ScaleTransform()
				};
				Canvas.SetLeft(ellipse, list[num].Item1 - 1.8);
				Canvas.SetTop(ellipse, list[num].Item2 - 1.8);
				Inner.Children.Add(ellipse);
				this.m_A.Add((ellipse, 1.0));
			}
		}

		private void c()
		{
			List<(double X, double Y)> list = B(6.0);
			List<(double, double)> list2 = A(list, (double)list.Count / 28.0, true);
			for (int num = 0; num < list2.Count; num++)
			{
				var (num2, num3) = list2[num];
				if (!(num2 > this.m_a - 190.0) || !(num3 < 14.0))
				{
					double num4 = 1.8 + b(num + 3) * 2.2;
					double num5 = num2 + (b(num) - 0.5) * 3.0;
					double num6 = num3 + (b(num + 9) - 0.5) * 3.0;
					Path path = new Path
					{
						Data = Geometry.Parse(A(num5, num6, num4)),
						Fill = System.Windows.Media.Brushes.White,
						RenderTransform = new ScaleTransform(1.0, 1.0, num5, num6)
					};
					Inner.Children.Add(path);
					this.m_A.Add(path);
				}
			}
		}

		private static Geometry a(double P_0, double P_1, double P_2, bool P_3)
		{
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(0.0, 0.0, Math.Max(0.0, P_0), Math.Max(0.0, P_1)), P_2, P_2);
			Geometry obj = (P_3 ? ((Geometry)new CombinedGeometry(GeometryCombineMode.Union, rectangleGeometry, new RectangleGeometry(new Rect(0.0, 0.0, Math.Max(0.0, P_0), Math.Max(0.0, P_1) / 2.0)))) : ((Geometry)rectangleGeometry));
			obj.Freeze();
			return obj;
		}

		private static Geometry A(Geometry P_0, double P_1, double P_2)
		{
			Geometry geometry = P_0.Clone();
			geometry.Transform = new TranslateTransform(P_1, P_2);
			return geometry;
		}

		private CornerRadius a(double P_0)
		{
			if (!this.m_A)
			{
				return new CornerRadius(P_0);
			}
			return new CornerRadius(0.0, 0.0, P_0, P_0);
		}

		private double D()
		{
			if (!this.m_A)
			{
				return 2.0 * (this.m_a + this.m_B) - 8.0 * this.m_b + Math.PI * 2.0 * this.m_b;
			}
			return 2.0 * this.m_B + this.m_a - 4.0 * this.m_b + Math.PI * this.m_b;
		}

		private List<(double X, double Y)> B(double P_0)
		{
			a a2 = default(a);
			a2.A = new List<(double, double)>();
			double num = this.m_a;
			double num2 = this.m_B;
			double num3 = this.m_b;
			a2.A = Math.Max(0.0, num3 - P_0);
			if (this.m_A)
			{
				A(num - P_0, 0.0, num - P_0, num2 - num3, ref a2);
				a(num - num3, num2 - num3, 0.0, Math.PI / 2.0, ref a2);
				A(num - num3, num2 - P_0, num3, num2 - P_0, ref a2);
				a(num3, num2 - num3, Math.PI / 2.0, Math.PI, ref a2);
				A(P_0, num2 - num3, P_0, 0.0, ref a2);
			}
			else
			{
				A(num3, P_0, num - num3, P_0, ref a2);
				a(num - num3, num3, -Math.PI / 2.0, 0.0, ref a2);
				A(num - P_0, num3, num - P_0, num2 - num3, ref a2);
				a(num - num3, num2 - num3, 0.0, Math.PI / 2.0, ref a2);
				A(num - num3, num2 - P_0, num3, num2 - P_0, ref a2);
				a(num3, num2 - num3, Math.PI / 2.0, Math.PI, ref a2);
				A(P_0, num2 - num3, P_0, num3, ref a2);
				a(num3, num3, Math.PI, 4.71238898038469, ref a2);
			}
			return a2.A;
		}

		private static List<(double X, double Y)> A(List<(double X, double Y)> pts, double P_1, bool P_2)
		{
			int num = Math.Max(4, (int)Math.Round((double)pts.Count / P_1));
			double A = (double)pts.Count / (double)(P_2 ? num : (num - 1));
			return (from num2 in Enumerable.Range(0, num)
				select pts[Math.Min(pts.Count - 1, (int)Math.Round((double)num2 * A))]).ToList();
		}

		private static double b(double P_0)
		{
			double num = Math.Sin(P_0 * 127.1 + 311.7) * 43758.5453;
			return num - Math.Floor(num);
		}

		private static string C(double P_0)
		{
			return (Math.Round(P_0 * 10.0) / 10.0).ToString(CultureInfo.InvariantCulture);
		}

		private static string A(double P_0, double P_1, double P_2)
		{
			double num = P_2 * 0.28;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 16);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFh());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1 - P_2));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0 + num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1 - num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0 + P_2));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0 + num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1 + num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1 + P_2));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0 - num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1 + num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0 - P_2));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_0 - num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(C(P_1 - num));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFi());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		private (string Main, string Twigs) A(char P_0, int P_1)
		{
			b b2 = default(b);
			b2.A = P_0;
			b2.B = this.m_a;
			b2.a = this.m_B;
			double num = this.m_b;
			char c2 = b2.A;
			bool flag = ((c2 == 'b' || c2 == 't') ? true : false);
			double num2 = (flag ? Math.Min(220.0, b2.B - 2.0 * num - 20.0) : Math.Min(160.0, b2.a - 2.0 * num - 10.0));
			double num3 = (flag ? b2.B : b2.a);
			b2.A = num + 10.0 + b(P_1) * Math.Max(0.0, num3 - 2.0 * num - 20.0 - num2);
			double num4 = 0.0;
			double num5 = 3.0;
			int num6 = 0;
			(double, double) tuple = A(0.0, num5, ref b2);
			StringBuilder stringBuilder = new StringBuilder(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFh() + C(tuple.Item1) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG() + C(tuple.Item2));
			StringBuilder stringBuilder2 = new StringBuilder();
			while (num4 < num2)
			{
				num6++;
				num4 += 6.0 + b(P_1 * 7 + num6) * 10.0;
				num5 = Math.Max(0.5, Math.Min(7.5, num5 + (b(P_1 * 3 + num6) - 0.5) * 6.0));
				(double, double) tuple2 = A(Math.Min(num4, num2), num5, ref b2);
				StringBuilder stringBuilder3 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder3;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder3);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(tuple2.Item1));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(tuple2.Item2));
				stringBuilder4.Append(ref handler);
				if (num6 % 3 == 1)
				{
					(double, double) tuple3 = A(Math.Min(num4, num2) + 5.0 + b(num6 + P_1) * 6.0, Math.Max(0.5, Math.Min(7.5, num5 + (double)((b(num6 * 5) > 0.5) ? 3 : (-3)))), ref b2);
					stringBuilder3 = stringBuilder2;
					StringBuilder stringBuilder5 = stringBuilder3;
					handler = new StringBuilder.AppendInterpolatedStringHandler(6, 4, stringBuilder3);
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFJ());
					handler.AppendFormatted(C(tuple2.Item1));
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
					handler.AppendFormatted(C(tuple2.Item2));
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
					handler.AppendFormatted(C(tuple3.Item1));
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
					handler.AppendFormatted(C(tuple3.Item2));
					stringBuilder5.Append(ref handler);
				}
			}
			return (Main: stringBuilder.ToString(), Twigs: (stringBuilder2.Length > 0) ? stringBuilder2.ToString() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFj());
		}

		private static double c(double P_0)
		{
			if (!(P_0 < 0.0))
			{
				if (!(P_0 < 0.06))
				{
					if (!(P_0 < 0.1))
					{
						if (!(P_0 < 0.16))
						{
							if (!(P_0 < 0.38))
							{
								return 0.0;
							}
							return 1.0 - (P_0 - 0.16) / 0.22;
						}
						return 1.0;
					}
					return 0.15;
				}
				return 1.0;
			}
			return 0.0;
		}

		private string B(double P_0, double P_1, double P_2, bool P_3)
		{
			StringBuilder stringBuilder = new StringBuilder(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFh() + C(0.0 - P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG() + C(P_2));
			StringBuilder stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler;
			for (double num = 0.0 - P_0; num <= this.m_a + P_0; num += 4.0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(P_2 - P_1 * Math.Sin(num / P_0 * 2.0 * Math.PI)));
				stringBuilder3.Append(ref handler);
			}
			if (!P_3)
			{
				return stringBuilder.ToString();
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 4, stringBuilder2);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			handler.AppendFormatted(C(this.m_a + P_0));
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			handler.AppendFormatted(C(this.m_B + 2.0));
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
			handler.AppendFormatted(C(0.0 - P_0));
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			handler.AppendFormatted(C(this.m_B + 2.0));
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFi());
			return stringBuilder4.Append(ref handler).ToString();
		}

		private string d()
		{
			double a2 = this.m_b + 6.0;
			double A = this.m_a - this.m_b - 4.0;
			double num = this.m_B - 5.0;
			StringBuilder stringBuilder = new StringBuilder(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFh() + C(a2) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG() + C(num));
			double num2 = a2;
			foreach (var (num3, num4) in from tuple2 in this.m_A
				select (X: A - (this.m_C - tuple2.T) * 110.0, S: tuple2.S) into tuple2
				where tuple2.X > a2 - 14.0
				orderby tuple2.X
				select tuple2)
			{
				StringBuilder stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler;
				if (num3 - 6.0 > num2)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
					handler.AppendFormatted(C(num3 - 6.0));
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
					handler.AppendFormatted(C(num));
					stringBuilder3.Append(ref handler);
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 12, stringBuilder2);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num3 - 4.0));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num + 1.5));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num3 - 1.0));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num - 9.0 * num4));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num3 + 2.0));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num + 2.5));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num3 + 5.0));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num3 + 8.0));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num - 2.0 * num4));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(num3 + 11.0));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num));
				stringBuilder4.Append(ref handler);
				num2 = num3 + 11.0;
			}
			if (num2 < A)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI());
				handler.AppendFormatted(C(A));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
				handler.AppendFormatted(C(num));
				stringBuilder5.Append(ref handler);
			}
			return stringBuilder.ToString();
		}

		private Path A(string P_0, System.Windows.Media.Color P_1, double P_2, double P_3)
		{
			return new Path
			{
				Data = Geometry.Parse(P_0),
				Stroke = A(new SolidColorBrush(P_1)),
				StrokeThickness = P_2,
				Opacity = P_3,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
		}

		private void A(RectangleGeometry P_0, double P_1)
		{
			P_0.Rect = new Rect(0.0 - P_1, 0.0 - P_1, this.m_a + 2.0 * P_1, this.m_B + 2.0 * P_1);
			double radiusX = (P_0.RadiusY = this.m_b + P_1);
			P_0.RadiusX = radiusX;
		}

		private static void A(Canvas P_0, Rect P_1, params Drawing[] parts)
		{
			DrawingGroup drawingGroup = new DrawingGroup
			{
				Children = { (Drawing)new GeometryDrawing(System.Windows.Media.Brushes.Transparent, null, new RectangleGeometry(P_1)) }
			};
			foreach (Drawing value in parts)
			{
				drawingGroup.Children.Add(value);
			}
			System.Windows.Controls.Image element = new System.Windows.Controls.Image
			{
				Source = new DrawingImage(drawingGroup),
				Width = P_1.Width,
				Height = P_1.Height,
				Stretch = Stretch.Fill
			};
			Canvas.SetLeft(element, P_1.X);
			Canvas.SetTop(element, P_1.Y);
			P_0.Children.Add(element);
		}

		private static void A(UIElement P_0, double P_1)
		{
			ScaleTransform obj = (ScaleTransform)P_0.RenderTransform;
			double scaleX = (obj.ScaleY = P_1);
			obj.ScaleX = scaleX;
		}

		private static void A(FrameworkElement P_0, double P_1, double P_2)
		{
			TranslateTransform obj = (TranslateTransform)P_0.RenderTransform;
			obj.X = P_1 - P_0.Width / 2.0;
			obj.Y = P_2 - P_0.Height / 2.0;
		}

		private static System.Windows.Media.Color A(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1, double P_2)
		{
			return System.Windows.Media.Color.FromRgb((byte)Math.Round((double)(int)P_0.R + (double)(P_1.R - P_0.R) * P_2), (byte)Math.Round((double)(int)P_0.G + (double)(P_1.G - P_0.G) * P_2), (byte)Math.Round((double)(int)P_0.B + (double)(P_1.B - P_0.B) * P_2));
		}

		private static T A<T>(T P_0) where T : Freezable
		{
			P_0.Freeze();
			return P_0;
		}

		[CompilerGenerated]
		internal static System.Windows.Media.Color A(int P_0)
		{
			if (P_0 >= 6)
			{
				if (P_0 >= 8)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 69, 58);
				}
				return System.Windows.Media.Color.FromRgb(byte.MaxValue, 176, 32);
			}
			return System.Windows.Media.Color.FromRgb(48, 209, 88);
		}

		[CompilerGenerated]
		internal static Ellipse A(System.Windows.Media.Color P_0)
		{
			return new Ellipse
			{
				Width = 480.0,
				Height = 140.0,
				RenderTransform = new TranslateTransform(),
				Fill = A(new RadialGradientBrush(new GradientStopCollection
				{
					new GradientStop(P_0, 0.0),
					new GradientStop(System.Windows.Media.Color.FromArgb(0, P_0.R, P_0.G, P_0.B), 0.7)
				}))
			};
		}

		[CompilerGenerated]
		internal static void A(double P_0, double P_1, double P_2, double P_3, ref a P_4)
		{
			double num = Math.Sqrt((P_2 - P_0) * (P_2 - P_0) + (P_3 - P_1) * (P_3 - P_1));
			for (double num2 = 0.0; num2 < num; num2 += 1.0)
			{
				P_4.A.Add((P_0 + (P_2 - P_0) * num2 / num, P_1 + (P_3 - P_1) * num2 / num));
			}
		}

		[CompilerGenerated]
		internal static void a(double P_0, double P_1, double P_2, double P_3, ref a P_4)
		{
			double num = Math.Abs(P_3 - P_2) * P_4.A;
			for (double num2 = 0.0; num2 < num; num2 += 1.0)
			{
				double num3 = P_2 + (P_3 - P_2) * num2 / num;
				P_4.A.Add((P_0 + Math.Cos(num3) * P_4.A, P_1 + Math.Sin(num3) * P_4.A));
			}
		}

		[CompilerGenerated]
		internal static (double X, double Y) A(double P_0, double P_1, ref b P_2)
		{
			return P_2.A switch
			{
				'b' => (X: P_2.A + P_0, Y: P_2.a - 2.0 - P_1), 
				't' => (X: P_2.A + P_0, Y: 2.0 + P_1), 
				'l' => (X: 2.0 + P_1, Y: P_2.A + P_0), 
				_ => (X: P_2.B - 2.0 - P_1, Y: P_2.A + P_0), 
			};
		}
	}
	internal sealed class r(string Id, string Name, System.Windows.Media.Brush Color, string Count) : IEquatable<r>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly System.Windows.Media.Brush m_A;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(r);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public System.Windows.Media.Brush Color
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = brush;
			}
		}

		public string Count
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = text;
			}
		}

		public r(string Id, string Name, System.Windows.Media.Brush Color, string Count)
		{
			this.m_A = Id;
			a = Name;
			this.m_A = Color;
			B = Count;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFm());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Em());
			P_0.Append(Color);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ev());
			P_0.Append((object?)Count);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(r? P_0, r? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(r? P_0, r? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<System.Windows.Media.Brush>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as r);
		}

		[CompilerGenerated]
		public bool Equals(r? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<System.Windows.Media.Brush>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public r A()
		{
			return new r(this);
		}

		[CompilerGenerated]
		private r(r original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out System.Windows.Media.Brush P_2, out string P_3)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Color;
			P_3 = Count;
		}
	}
}
namespace b
{
	internal sealed class R : Window
	{
		private static readonly TimeSpan m_A = TimeSpan.FromSeconds(3L);

		private static readonly Duration m_A = TimeSpan.FromMilliseconds(320L);

		private static readonly Duration m_a = TimeSpan.FromMilliseconds(220L);

		private const double m_A = 8.0;

		private const double m_a = 14.0;

		private readonly Func<G> m_A;

		private readonly Border m_A;

		private readonly TextBlock m_A;

		private readonly TranslateTransform m_A = new TranslateTransform();

		private readonly DispatcherTimer m_A;

		private double SlideFrom => this.m_A.ActualHeight + 8.0;

		public R(Func<G> anchor)
		{
			this.m_A = anchor;
			base.WindowStyle = WindowStyle.None;
			base.AllowsTransparency = true;
			base.Background = System.Windows.Media.Brushes.Transparent;
			base.Topmost = true;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.ResizeMode = ResizeMode.NoResize;
			base.SizeToContent = SizeToContent.WidthAndHeight;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			base.IsHitTestVisible = false;
			Path path = new Path
			{
				Data = global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajq()),
				Width = 15.0,
				Height = 15.0,
				Stretch = Stretch.Uniform,
				Margin = new Thickness(0.0, 0.0, 9.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			path.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb());
			this.m_A = new TextBlock
			{
				TextWrapping = TextWrapping.Wrap,
				MaxWidth = 320.0,
				FontSize = 12.5,
				VerticalAlignment = VerticalAlignment.Center
			};
			this.m_A.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			this.m_A = new Border
			{
				CornerRadius = new CornerRadius(14.0),
				Padding = new Thickness(14.0, 10.0, 16.0, 10.0),
				Margin = new Thickness(14.0, 8.0, 14.0, 14.0),
				Effect = new DropShadowEffect
				{
					BlurRadius = 12.0,
					ShadowDepth = 2.0,
					Opacity = 0.3
				},
				RenderTransform = this.m_A,
				Child = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Children = 
					{
						(UIElement)path,
						(UIElement)this.m_A
					}
				}
			};
			this.m_A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			base.Content = this.m_A;
			this.m_A = new DispatcherTimer(DispatcherPriority.Normal, base.Dispatcher)
			{
				Interval = R.m_A
			};
			this.m_A.Tick += delegate
			{
				this.m_A.Stop();
				A();
			};
			base.SourceInitialized += delegate
			{
				f.A(new WindowInteropHelper(this).Handle, true, false);
			};
		}

		public void A(string P_0)
		{
			bool num = !base.IsVisible || this.m_A.Opacity < 1.0;
			this.m_A.Text = P_0;
			if (!base.IsVisible)
			{
				this.m_A.Opacity = 0.0;
				Show();
			}
			UpdateLayout();
			nint num2 = f.A(this);
			Rect bounds = this.m_A().Bounds;
			if (f.A(num2, out var size))
			{
				f.A(num2, new System.Windows.Point(bounds.Left + bounds.Width / 2.0, bounds.Top + size.Height / 2.0), true);
			}
			if (num)
			{
				CubicEase easingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				};
				this.m_A.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0.0 - SlideFrom, 0.0, R.m_A)
				{
					EasingFunction = easingFunction
				});
				this.m_A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, R.m_A)
				{
					EasingFunction = easingFunction
				});
			}
			this.m_A.Stop();
			this.m_A.Start();
		}

		private void A()
		{
			CubicEase easingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseIn
			};
			this.m_A.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0.0 - SlideFrom, R.m_a)
			{
				EasingFunction = easingFunction
			});
			DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, R.m_a)
			{
				EasingFunction = easingFunction
			};
			doubleAnimation.Completed += delegate
			{
				if (!this.m_A.IsEnabled)
				{
					Hide();
				}
			};
			this.m_A.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			this.m_A.Stop();
			A();
		}

		[CompilerGenerated]
		private void a(object? _, EventArgs P_1)
		{
			f.A(new WindowInteropHelper(this).Handle, true, false);
		}

		[CompilerGenerated]
		private void B(object? _, EventArgs P_1)
		{
			if (!this.m_A.IsEnabled)
			{
				Hide();
			}
		}
	}
	internal sealed class r : IDisposable
	{
		private struct A
		{
			public int A;

			public int a;

			public int B;

			public int b;

			public static A A(System.Drawing.Rectangle P_0)
			{
				return new A
				{
					A = P_0.Left,
					a = P_0.Top,
					B = P_0.Right,
					b = P_0.Bottom
				};
			}

			public readonly System.Drawing.Rectangle A()
			{
				return System.Drawing.Rectangle.FromLTRB(this.A, a, B, b);
			}
		}

		private struct a
		{
			public int A;

			public nint A;

			public uint A;

			public uint a;

			public A A;

			public nint a;
		}

		private const uint m_A = 0u;

		private const uint m_a = 1u;

		private const uint m_B = 2u;

		private const uint b = 3u;

		private const uint C = 1u;

		private const int m_A = 1;

		private static readonly uint c = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajr());

		private readonly HwndSource m_A;

		private readonly uint D = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajR());

		private readonly nint m_A;

		private bool m_A;

		private System.Drawing.Rectangle? m_A;

		[CompilerGenerated]
		private System.Drawing.Rectangle? m_a;

		[CompilerGenerated]
		private Action? m_A;

		private const uint d = 20u;

		public System.Drawing.Rectangle? Reserved
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			private set
			{
				this.m_a = rectangle;
			}
		}

		public event Action? Changed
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

		public r()
		{
			this.m_A = new HwndSource(new HwndSourceParameters(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajR())
			{
				WindowStyle = int.MinValue,
				ExtendedWindowStyle = 134217856,
				Width = 0,
				Height = 0
			});
			this.m_A.AddHook(A);
			this.m_A = this.m_A.Handle;
			AppDomain.CurrentDomain.ProcessExit += OnProcessEnd;
			AppDomain.CurrentDomain.UnhandledException += OnProcessEnd;
		}

		public void A(System.Drawing.Rectangle P_0, int P_1)
		{
			System.Drawing.Rectangle rectangle = new System.Drawing.Rectangle(P_0.X, P_0.Y, P_0.Width, P_1);
			System.Drawing.Rectangle? rectangle2 = this.m_A;
			System.Drawing.Rectangle rectangle3 = rectangle;
			if (!rectangle2.HasValue || !(rectangle2.GetValueOrDefault() == rectangle3) || !this.m_A)
			{
				this.m_A = rectangle;
				a();
			}
		}

		public void A()
		{
			this.m_A = null;
			Reserved = null;
			if (this.m_A)
			{
				this.m_A = false;
				a a2 = B();
				A(1u, ref a2);
			}
		}

		public void Dispose()
		{
			AppDomain.CurrentDomain.ProcessExit -= OnProcessEnd;
			AppDomain.CurrentDomain.UnhandledException -= OnProcessEnd;
			A();
			this.m_A.Dispose();
		}

		private void a()
		{
			System.Drawing.Rectangle? rectangle = this.m_A;
			if (!rectangle.HasValue)
			{
				return;
			}
			System.Drawing.Rectangle valueOrDefault = rectangle.GetValueOrDefault();
			a a2 = B();
			if (!this.m_A)
			{
				this.m_A = A(0u, ref a2) != UIntPtr.Zero;
				if (!this.m_A)
				{
					return;
				}
			}
			a2.a = 1u;
			a2.A = r.A.A(valueOrDefault);
			A(2u, ref a2);
			System.Drawing.Rectangle rectangle2 = new System.Drawing.Rectangle(a2.A.A, a2.A.a, a2.A.B - a2.A.A, valueOrDefault.Height);
			System.Drawing.Rectangle value = rectangle2;
			rectangle = Reserved;
			if (!(value == rectangle))
			{
				a2.A = r.A.A(rectangle2);
				A(3u, ref a2);
				Reserved = a2.A.A();
				A(this.m_A, IntPtr.Zero, Reserved.Value.X, Reserved.Value.Y, Reserved.Value.Width, Reserved.Value.Height, 20u);
				this.m_A?.Invoke();
			}
		}

		private nint A(nint P_0, int P_1, nint P_2, nint P_3, ref bool P_4)
		{
			if (P_1 == D && ((IntPtr)P_2).ToInt32() == 1)
			{
				a();
			}
			else if (P_1 == c)
			{
				this.m_A = false;
				Reserved = null;
				a();
			}
			return IntPtr.Zero;
		}

		private void OnProcessEnd(object? sender, EventArgs e)
		{
			A();
		}

		private a B()
		{
			return new a
			{
				A = Marshal.SizeOf<a>(),
				A = this.m_A,
				A = D
			};
		}

		[DllImport("shell32.dll", EntryPoint = "SHAppBarMessage")]
		private static extern nuint A(uint P_0, ref a P_1);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterWindowMessage")]
		private static extern uint A(string P_0);

		[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
		private static extern bool A(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Recording;
using CBoard.Windows.App.Views;
using b;

namespace A
{
	internal static class J
	{
		private static readonly ResourceDictionary m_A = new ResourceDictionary
		{
			Source = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.al(), UriKind.Relative)
		};

		public static Geometry A(string P_0)
		{
			return (Geometry)((Geometry)global::A.J.m_A[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aL() + P_0]).GetAsFrozen();
		}
	}
	internal sealed class j(string Icon, string Title, string Description, Version Since, Version? Updated = null, string Changes = "") : IEquatable<global::A.j>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly Version m_A;

		[CompilerGenerated]
		private readonly Version? a;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(global::A.j);
			}
		}

		public string Icon
		{
			[CompilerGenerated]
			get
			{
				return this.Icon;
			}
			[CompilerGenerated]
			init
			{
				this.Icon = text;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public string Description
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

		public Version Since
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = version;
			}
		}

		public Version? Updated
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = version;
			}
		}

		public string Changes
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = text;
			}
		}

		public IReadOnlyList<string> ChangeList => Changes.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		public j(string Icon, string Title, string Description, Version Since, Version? Updated = null, string Changes = "")
		{
			this.m_A = Icon;
			this.a = Title;
			B = Description;
			this.m_A = Since;
			a = Updated;
			b = Changes;
			base._002Ector();
		}

		public FeatureBadge A(Version P_0)
		{
			if (!A(Since, P_0))
			{
				if ((object)Updated == null || !A(Updated, P_0))
				{
					return FeatureBadge.None;
				}
				return FeatureBadge.Updated;
			}
			return FeatureBadge.New;
		}

		private static bool A(Version P_0, Version P_1)
		{
			if (P_0.Major == P_1.Major)
			{
				return P_0.Minor == P_1.Minor;
			}
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bg());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bh());
			P_0.Append((object?)Icon);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BI());
			P_0.Append((object?)Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bi());
			P_0.Append((object?)Description);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BJ());
			P_0.Append(Since);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bj());
			P_0.Append(Updated);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BK());
			P_0.Append((object?)Changes);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bk());
			P_0.Append(ChangeList);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(global::A.j? P_0, global::A.j? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(global::A.j? P_0, global::A.j? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Icon)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<Version>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Version>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as global::A.j);
		}

		[CompilerGenerated]
		public bool Equals(global::A.j? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Icon, other.Icon) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<Version>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Version>.Default.Equals(a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public global::A.j A()
		{
			return new global::A.j(this);
		}

		[CompilerGenerated]
		private j(global::A.j original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			a = original.a;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out Version P_3, out Version? Updated, out string P_5)
		{
			P_0 = Icon;
			P_1 = Title;
			P_2 = Description;
			P_3 = Since;
			Updated = this.Updated;
			P_5 = Changes;
		}
	}
}
namespace a
{
	internal sealed class J
	{
		[CompilerGenerated]
		private sealed class A
		{
			public global::a.J A;

			public FrameEdges A;

			public FrameworkElement A;

			internal void A(object P_0, MouseButtonEventArgs P_1)
			{
				this.A.m_A = this.A;
				this.A.m_a = this.A.m_A;
				P_1.Handled = global::b.f.A(out this.A.m_A) && this.A.CaptureMouse();
			}

			internal void A(object P_0, MouseEventArgs P_1)
			{
				if (this.A.IsMouseCaptured && global::b.f.A(out Point point))
				{
					Int32Rect int32Rect = global::a.J.A(this.A.m_a, this.A.m_A, (int)(point.X - this.A.m_A.X), (int)(point.Y - this.A.m_A.Y));
					if (int32Rect != this.A.m_A)
					{
						this.A.m_A = int32Rect;
						this.A.a();
						this.A.m_A?.Invoke(int32Rect);
					}
				}
			}

			internal void a(object P_0, MouseButtonEventArgs P_1)
			{
				this.A.ReleaseMouseCapture();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct a
		{
			public global::a.J A;

			public int A;

			public int a;
		}

		private const int m_A = 16;

		private const double m_A = 2.0;

		private const double m_a = 10.0;

		private const double B = 44.0;

		private const double b = 18.0;

		private readonly Window m_A;

		private readonly Window m_a;

		private readonly Canvas m_A = new Canvas();

		private readonly Dictionary<FrameEdges, FrameworkElement> m_A = new Dictionary<FrameEdges, FrameworkElement>();

		private readonly Border m_A;

		private readonly double C;

		private Int32Rect m_A;

		private FrameEdges m_A;

		private Point m_A;

		private Int32Rect m_a;

		[CompilerGenerated]
		private Action<Int32Rect>? m_A;

		public Int32Rect Area => this.m_A;

		public event Action<Int32Rect>? AreaChanged
		{
			[CompilerGenerated]
			add
			{
				Action<Int32Rect> action = this.m_A;
				Action<Int32Rect> action2;
				do
				{
					action2 = action;
					Action<Int32Rect> value2 = (Action<Int32Rect>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Int32Rect> action = this.m_A;
				Action<Int32Rect> action2;
				do
				{
					action2 = action;
					Action<Int32Rect> value2 = (Action<Int32Rect>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public J(Int32Rect area)
		{
			this.m_A = area;
			Brush brush = (Brush)Application.Current.FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam());
			this.m_A = A(new Border
			{
				BorderBrush = brush,
				BorderThickness = new Thickness(2.0)
			});
			this.m_a = A(this.m_A);
			global::b.f.A(global::b.f.A(this.m_A), true, false);
			global::b.f.A(global::b.f.A(this.m_a), false, false);
			C = VisualTreeHelper.GetDpi(this.m_a).DpiScaleX;
			FrameEdges[] array = new FrameEdges[8]
			{
				FrameEdges.Left | FrameEdges.Top,
				FrameEdges.Top | FrameEdges.Right,
				FrameEdges.Left | FrameEdges.Bottom,
				FrameEdges.Right | FrameEdges.Bottom,
				FrameEdges.Left,
				FrameEdges.Right,
				FrameEdges.Top,
				FrameEdges.Bottom
			};
			foreach (FrameEdges frameEdges in array)
			{
				Rectangle rectangle = new Rectangle
				{
					Width = 10.0,
					Height = 10.0,
					Fill = Brushes.White,
					Stroke = brush,
					StrokeThickness = 1.5,
					Cursor = A(frameEdges)
				};
				A(rectangle, frameEdges);
				this.m_A[frameEdges] = rectangle;
				this.m_A.Children.Add(rectangle);
			}
			this.m_A = new Border
			{
				Width = 44.0,
				Height = 18.0,
				CornerRadius = new CornerRadius(9.0),
				Background = brush,
				Cursor = Cursors.SizeAll,
				Child = new TextBlock
				{
					Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaN(),
					FontFamily = new FontFamily(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aan()),
					FontSize = 12.0,
					Foreground = Brushes.White,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				}
			};
			AutomationProperties.SetName(this.m_A, global::a.A.Rec_MoveArea);
			A(this.m_A, FrameEdges.None);
			this.m_A.Children.Add(this.m_A);
			this.m_A.Show();
			this.m_a.Show();
			a();
		}

		public void A()
		{
			this.m_a.Close();
			this.m_A.Close();
		}

		public static Int32Rect A(Int32Rect P_0, FrameEdges P_1, int P_2, int P_3)
		{
			if (P_1 == FrameEdges.None)
			{
				return new Int32Rect(P_0.X + P_2, P_0.Y + P_3, P_0.Width, P_0.Height);
			}
			int num = P_0.X;
			int num2 = P_0.Y;
			int num3 = P_0.X + P_0.Width;
			int num4 = P_0.Y + P_0.Height;
			if (P_1.HasFlag(FrameEdges.Left))
			{
				num = Math.Min(num + P_2, num3 - 16);
			}
			if (P_1.HasFlag(FrameEdges.Right))
			{
				num3 = Math.Max(num3 + P_2, num + 16);
			}
			if (P_1.HasFlag(FrameEdges.Top))
			{
				num2 = Math.Min(num2 + P_3, num4 - 16);
			}
			if (P_1.HasFlag(FrameEdges.Bottom))
			{
				num4 = Math.Max(num4 + P_3, num2 + 16);
			}
			return new Int32Rect(num, num2, num3 - num, num4 - num2);
		}

		private static Window A(UIElement P_0)
		{
			return new Window
			{
				WindowStyle = WindowStyle.None,
				AllowsTransparency = true,
				Background = Brushes.Transparent,
				ResizeMode = ResizeMode.NoResize,
				ShowInTaskbar = false,
				ShowActivated = false,
				Topmost = true,
				Content = P_0
			};
		}

		private static Cursor A(FrameEdges P_0)
		{
			switch (P_0)
			{
			case FrameEdges.Left:
			case FrameEdges.Right:
				return Cursors.SizeWE;
			case FrameEdges.Top:
			case FrameEdges.Bottom:
				return Cursors.SizeNS;
			case FrameEdges.Left | FrameEdges.Top:
			case FrameEdges.Right | FrameEdges.Bottom:
				return Cursors.SizeNWSE;
			default:
				return Cursors.SizeNESW;
			}
		}

		private void A(FrameworkElement P_0, FrameEdges P_1)
		{
			P_0.MouseLeftButtonDown += delegate(object obj, MouseButtonEventArgs e2)
			{
				this.m_A = P_1;
				this.m_a = this.m_A;
				e2.Handled = global::b.f.A(out this.m_A) && P_0.CaptureMouse();
			};
			P_0.MouseMove += delegate
			{
				if (P_0.IsMouseCaptured && global::b.f.A(out Point point))
				{
					Int32Rect int32Rect = A(this.m_a, this.m_A, (int)(point.X - this.m_A.X), (int)(point.Y - this.m_A.Y));
					if (int32Rect != this.m_A)
					{
						this.m_A = int32Rect;
						a();
						this.m_A?.Invoke(int32Rect);
					}
				}
			};
			P_0.MouseLeftButtonUp += delegate
			{
				P_0.ReleaseMouseCapture();
			};
		}

		private void a()
		{
			a a2 = default(a);
			a2.A = this;
			int num = A(2.0, ref a2);
			int num2 = A(10.0, ref a2);
			int num3 = A(18.0, ref a2);
			Int32Rect int32Rect = this.m_A;
			A(this.m_A, int32Rect.X - num, int32Rect.Y - num, int32Rect.Width + 2 * num, int32Rect.Height + 2 * num);
			bool flag = int32Rect.Y - num - num3 >= global::A.X.A(77);
			int num4 = num + num2;
			int num5 = num + (flag ? Math.Max(num2, num3) : num2);
			int num6 = num + (flag ? num2 : Math.Max(num2, num3));
			a2.A = int32Rect.X - num4;
			a2.a = int32Rect.Y - num5;
			int num7 = int32Rect.X + int32Rect.Width;
			int num8 = int32Rect.Y + int32Rect.Height;
			A(this.m_a, a2.A, a2.a, int32Rect.Width + 2 * num4, int32Rect.Height + num5 + num6);
			int num9 = int32Rect.X - num - num2;
			int num10 = int32Rect.Y - num - num2;
			int num11 = num7 + num;
			int num12 = num8 + num;
			int num13 = int32Rect.X + int32Rect.Width / 2 - num2 / 2;
			int num14 = int32Rect.Y + int32Rect.Height / 2 - num2 / 2;
			A(this.m_A[FrameEdges.Left | FrameEdges.Top], num9, num10, ref a2);
			A(this.m_A[FrameEdges.Top | FrameEdges.Right], num11, num10, ref a2);
			A(this.m_A[FrameEdges.Left | FrameEdges.Bottom], num9, num12, ref a2);
			A(this.m_A[FrameEdges.Right | FrameEdges.Bottom], num11, num12, ref a2);
			A(this.m_A[FrameEdges.Left], num9, num14, ref a2);
			A(this.m_A[FrameEdges.Right], num11, num14, ref a2);
			A(this.m_A[FrameEdges.Top], num13, num10, ref a2);
			A(this.m_A[FrameEdges.Bottom], num13, num12, ref a2);
			this.m_A[FrameEdges.Top].Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
			this.m_A[FrameEdges.Bottom].Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			A(this.m_A, int32Rect.X + int32Rect.Width / 2 - A(44.0, ref a2) / 2, flag ? (int32Rect.Y - num - num3) : (num8 + num), ref a2);
		}

		private static void A(Window P_0, int P_1, int P_2, int P_3, int P_4)
		{
			global::A.X.A(global::b.f.A(P_0), global::A.X.A, P_1, P_2, P_3, P_4, 16u);
		}

		[CompilerGenerated]
		private int A(double P_0, ref a P_1)
		{
			return (int)Math.Round(P_0 * C);
		}

		[CompilerGenerated]
		private void A(FrameworkElement P_0, int P_1, int P_2, ref a P_3)
		{
			Canvas.SetLeft(P_0, (double)(P_1 - P_3.A) / C);
			Canvas.SetTop(P_0, (double)(P_2 - P_3.a) / C);
		}
	}
	internal sealed class j(Int32Rect Area, int FramesPerSecond, bool IncludeCursor, string OutputFolder, H? Audio = null, bool HighlightCursor = false) : IEquatable<global::a.j>
	{
		[CompilerGenerated]
		private readonly Int32Rect m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly H? m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(global::a.j);
			}
		}

		public Int32Rect Area
		{
			[CompilerGenerated]
			get
			{
				return this.Area;
			}
			[CompilerGenerated]
			init
			{
				this.Area = int32Rect;
			}
		}

		public int FramesPerSecond
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public bool IncludeCursor
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public string OutputFolder
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = text;
			}
		}

		public H? Audio
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = h2;
			}
		}

		public bool HighlightCursor
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = flag;
			}
		}

		public j(Int32Rect Area, int FramesPerSecond, bool IncludeCursor, string OutputFolder, H? Audio = null, bool HighlightCursor = false)
		{
			this.m_A = Area;
			this.m_A = FramesPerSecond;
			this.m_A = IncludeCursor;
			this.m_A = OutputFolder;
			this.m_A = Audio;
			a = HighlightCursor;
			base._002Ector();
		}

		public static Int32Rect A(Int32Rect P_0)
		{
			return new Int32Rect(P_0.X, P_0.Y, P_0.Width & -2, P_0.Height & -2);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaO());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaE());
			P_0.Append(Area.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aae());
			P_0.Append(FramesPerSecond.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaF());
			P_0.Append(IncludeCursor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aao());
			P_0.Append((object?)OutputFolder);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaP());
			P_0.Append(Audio);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaI());
			P_0.Append(HighlightCursor.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(global::a.j? P_0, global::a.j? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(global::a.j? P_0, global::a.j? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Int32Rect>.Default.GetHashCode(this.Area)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<H>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as global::a.j);
		}

		[CompilerGenerated]
		public bool Equals(global::a.j? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Int32Rect>.Default.Equals(this.Area, other.Area) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<H>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public global::a.j A()
		{
			return new global::a.j(this);
		}

		[CompilerGenerated]
		private j(global::a.j original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out Int32Rect P_0, out int P_1, out bool P_2, out string P_3, out H? Audio, out bool P_5)
		{
			P_0 = Area;
			P_1 = FramesPerSecond;
			P_2 = IncludeCursor;
			P_3 = OutputFolder;
			Audio = this.Audio;
			P_5 = HighlightCursor;
		}
	}
}

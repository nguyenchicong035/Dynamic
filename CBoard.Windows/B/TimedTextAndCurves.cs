using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Island;

namespace B
{
	internal interface F
	{
		void A();

		void A(bool P_0);
	}
	internal sealed class f(TimeSpan At, string Text) : IEquatable<f>
	{
		[CompilerGenerated]
		private readonly TimeSpan m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(f);
			}
		}

		public TimeSpan At
		{
			[CompilerGenerated]
			get
			{
				return this.At;
			}
			[CompilerGenerated]
			init
			{
				this.At = timeSpan;
			}
		}

		public string Text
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

		public f(TimeSpan At, string Text)
		{
			this.m_A = At;
			this.m_A = Text;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEb());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAw());
			P_0.Append(At.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EO());
			P_0.Append((object?)Text);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(f? P_0, f? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(f? P_0, f? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.At)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as f);
		}

		[CompilerGenerated]
		public bool Equals(f? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<TimeSpan>.Default.Equals(this.At, other.At))
				{
					return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public f A()
		{
			return new f(this);
		}

		[CompilerGenerated]
		private f(f original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out TimeSpan P_0, out string P_1)
		{
			P_0 = At;
			P_1 = Text;
		}
	}
}
namespace b
{
	internal sealed class F
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct A
		{
			public System.Windows.Point A;

			public Vector A;

			public Vector a;

			public double A;

			public System.Windows.Point a;

			public double a;
		}

		private readonly PathFigure m_A = new PathFigure
		{
			IsClosed = true
		};

		private readonly BezierSegment m_A = new BezierSegment();

		private readonly BezierSegment a = new BezierSegment();

		private readonly LineSegment m_A = new LineSegment();

		private readonly BezierSegment B = new BezierSegment();

		private readonly BezierSegment b = new BezierSegment();

		[CompilerGenerated]
		private readonly Path m_A;

		public Path Element
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public F()
		{
			this.m_A.Segments.Add(this.m_A);
			this.m_A.Segments.Add(a);
			this.m_A.Segments.Add(this.m_A);
			this.m_A.Segments.Add(B);
			this.m_A.Segments.Add(b);
			this.m_A = new Path
			{
				Data = new PathGeometry
				{
					Figures = { this.m_A }
				},
				Visibility = Visibility.Collapsed
			};
			Element.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
		}

		public void A()
		{
			Element.Visibility = Visibility.Collapsed;
		}

		public bool A(System.Windows.Point P_0, double P_1, double P_2, System.Windows.Point P_3, double P_4, double P_5, System.Windows.Point P_6, Vector P_7, double P_8, double P_9, double P_10, double P_11)
		{
			A a2 = default(A);
			a2.A = P_6;
			a2.a = P_7;
			a2.A = P_1;
			a2.a = P_0;
			a2.a = P_2;
			a2.A = new Vector(0.0 - a2.a.Y, a2.a.X);
			Vector vector = P_3 - a2.A;
			double num = vector.X * a2.A.X + vector.Y * a2.A.Y;
			double num2 = vector.X * a2.a.X + vector.Y * a2.a.Y;
			double num3 = (35.0 + 40.0 * P_9) * Math.PI / 180.0;
			double num4 = Math.Sin(num3);
			double num5 = Math.Cos(num3);
			double num6 = P_4 * num4;
			double num7 = num2 - P_5 * num5;
			double num8 = 0.0 - P_11;
			double num9 = num7 - num8;
			if (P_5 < 0.5 * a2.a || num9 < 2.0 * a2.a)
			{
				A();
				return false;
			}
			double val = Math.Min(0.8 * num6, (0.08 + 0.52 * P_9) * P_10);
			val = Math.Max(val, 0.5 * a2.a);
			double num10 = (0.05 + 0.95 * P_9) * 0.9 * P_10;
			double num11 = Math.Min(Math.Max(P_8, val + a2.a), val + num10);
			double num12 = num8 + 0.45 * num9;
			Vector vector2 = new Vector((0.0 - P_4) * num5, (0.0 - P_5) * num4);
			vector2.Normalize();
			double num13 = 0.4 * Math.Sqrt((num6 - val) * (num6 - val) + (num7 - num12) * (num7 - num12));
			double num14 = 0.4 * (num12 - num8);
			double num15 = 0.4 * (num7 - num12);
			double num16 = 0.5 * (num11 - val);
			this.m_A.StartPoint = A(0.0 - num11, num8, ref a2);
			this.m_A.Point1 = A(0.0 - num11 + num16, num8, ref a2);
			this.m_A.Point2 = A(0.0 - val, num12 - num14, ref a2);
			this.m_A.Point3 = A(0.0 - val, num12, ref a2);
			a.Point1 = A(0.0 - val, num12 + num15, ref a2);
			a.Point2 = A(num - num6 - vector2.X * num13, num7 + vector2.Y * num13, ref a2);
			a.Point3 = A(num - num6, num7, ref a2);
			this.m_A.Point = A(num + num6, num7, ref a2);
			B.Point1 = A(num + num6 + vector2.X * num13, num7 + vector2.Y * num13, ref a2);
			B.Point2 = A(val, num12 + num15, ref a2);
			B.Point3 = A(val, num12, ref a2);
			b.Point1 = A(val, num12 - num14, ref a2);
			b.Point2 = A(num11 - num16, num8, ref a2);
			b.Point3 = A(num11, num8, ref a2);
			Element.Visibility = Visibility.Visible;
			return true;
		}

		[CompilerGenerated]
		internal static System.Windows.Point A(double P_0, double P_1, ref A P_2)
		{
			System.Windows.Point point = P_2.A + P_2.A * P_0 + P_2.a * P_1;
			return new System.Windows.Point(P_2.A / 2.0 + (point.X - P_2.a.X) / P_2.a, P_2.A / 2.0 + (point.Y - P_2.a.Y) / P_2.a);
		}
	}
	internal static class f
	{
		private struct A
		{
			public int A;

			public int a;
		}

		private struct a
		{
			public int A;

			public int a;

			public int B;

			public int b;
		}

		private delegate bool B(nint P_0, nint P_1);

		[ComImport]
		[Guid("aa509086-5ca9-4c25-8f95-589d3c07b48a")]
		private class b
		{
		}

		[ComImport]
		[Guid("a5cd92ff-29be-454c-8d04-d82879fb3f1b")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		private interface C
		{
			[PreserveSig]
			int A(nint P_0, [MarshalAs(UnmanagedType.Bool)] out bool P_1);
		}

		[CompilerGenerated]
		private sealed class c
		{
			public nint A;

			public bool A;

			internal bool A(nint P_0, nint P_1)
			{
				if (P_0 == this.A)
				{
					return false;
				}
				a(P_0, 14, out var num, 4);
				this.A = global::b.f.A(F(P_0), num != 0, ((IntPtr)global::b.f.A(P_0, -20)).ToInt64());
				return !this.A;
			}
		}

		private const int m_A = -20;

		private const long m_A = 8L;

		private const long m_a = 32L;

		private const long m_B = 128L;

		private const long m_b = 134217728L;

		private const uint m_A = 17u;

		private const int m_a = 13;

		private const uint m_a = 1u;

		private const uint m_B = 2u;

		private const uint m_b = 4u;

		private const uint m_C = 16u;

		private const uint m_c = 8u;

		private const uint m_D = 256u;

		private const uint m_d = 1024u;

		private static readonly nint m_A = new IntPtr(-1);

		private static C? m_A;

		private const uint m_E = 0u;

		private const uint m_e = 2u;

		private const int m_B = 9;

		private const int m_b = 14;

		private const uint m_F = 2u;

		private const long m_C = 524288L;

		private const uint f = 2u;

		public static void A(nint P_0, bool P_1 = true, bool P_2 = false)
		{
			long num = ((IntPtr)A(P_0, -20)).ToInt64();
			A(P_0, -20, new IntPtr(num | 0x80 | (P_2 ? 0 : 134217728) | (P_1 ? 32 : 0)));
			a(P_0, 17u);
		}

		public static void A(nint P_0, bool P_1)
		{
			a(P_0, P_1 ? 17u : 0u);
		}

		public static void A(Popup P_0, bool P_1)
		{
			UIElement child = P_0.Child;
			if (child != null && PresentationSource.FromVisual(child) is HwndSource hwndSource)
			{
				A(hwndSource.Handle, P_1);
			}
		}

		public static List<nint> A()
		{
			List<nint> list = new List<nint>();
			foreach (Window window in System.Windows.Application.Current.Windows)
			{
				nint handle = new WindowInteropHelper(window).Handle;
				bool flag = handle == IntPtr.Zero || !window.IsVisible || (((IntPtr)A(handle, -20)).ToInt64() & 0x80) == 0;
				bool flag2;
				if (!flag)
				{
					if (window is IslandWindow islandWindow)
					{
						if (islandWindow.ShowInCapture)
						{
							goto IL_0094;
						}
					}
					else if (window is S { ShowInCapture: not false })
					{
						goto IL_0094;
					}
					flag2 = false;
					goto IL_009c;
				}
				goto IL_00a0;
				IL_00a0:
				if (!flag && a(handle, true))
				{
					list.Add(handle);
				}
				continue;
				IL_009c:
				flag = flag2;
				goto IL_00a0;
				IL_0094:
				flag2 = true;
				goto IL_009c;
			}
			if (list.Count > 0)
			{
				D();
			}
			return list;
		}

		public static void A(List<nint> P_0)
		{
			foreach (nint item in P_0)
			{
				a(item, false);
			}
		}

		private static bool a(nint P_0, bool P_1)
		{
			int num = (P_1 ? 1 : 0);
			return A(P_0, 13, ref num, 4) == 0;
		}

		public static void B(nint P_0, bool P_1)
		{
			long num = ((IntPtr)A(P_0, -20)).ToInt64();
			num = (P_1 ? (num | 0x20) : (num & -33));
			A(P_0, -20, new IntPtr(num));
		}

		public static void b(nint P_0, bool P_1)
		{
			long num = ((IntPtr)A(P_0, -20)).ToInt64();
			num = (P_1 ? (num & -134217729) : (num | 0x8000000));
			A(P_0, -20, new IntPtr(num));
		}

		public static bool A(out System.Windows.Point P_0)
		{
			if (A(out A a2))
			{
				P_0 = new System.Windows.Point(a2.A, a2.a);
				return true;
			}
			P_0 = default(System.Windows.Point);
			return false;
		}

		public static bool a()
		{
			if ((A(1) & 0x8000) == 0)
			{
				return (A(2) & 0x8000) != 0;
			}
			return true;
		}

		public static bool A(nint P_0, out System.Windows.Size P_1)
		{
			if (A(P_0, out a a2))
			{
				P_1 = new System.Windows.Size(a2.B - a2.A, a2.b - a2.a);
				return true;
			}
			P_1 = default(System.Windows.Size);
			return false;
		}

		public static void A(nint P_0, System.Windows.Point P_1, bool P_2)
		{
			if (A(P_0, out System.Windows.Size size))
			{
				int num = (int)Math.Round(P_1.X - size.Width / 2.0);
				int num2 = (int)Math.Round(P_1.Y - size.Height / 2.0);
				if (P_2 || !A(P_0, out a a2) || a2.A != num || a2.a != num2)
				{
					A(P_0, P_2 ? global::b.f.m_A : IntPtr.Zero, num, num2, 0, 0, (uint)(0x519 | ((!P_2) ? 4 : 0)));
				}
			}
		}

		public static void A(nint P_0, nint P_1)
		{
			System.Drawing.Rectangle bounds = Screen.FromHandle(P_1).Bounds;
			A(P_0, IntPtr.Zero, bounds.X, bounds.Y, bounds.Width, bounds.Height, 20u);
		}

		public static void A(nint P_0)
		{
			A(P_0, global::b.f.m_A, 0, 0, 0, 0, 19u);
		}

		public static void a(nint P_0)
		{
			bool A = false;
			global::b.f.A(delegate(nint num, nint num3)
			{
				if (num == P_0)
				{
					return false;
				}
				a(num, 14, out var num2, 4);
				A = global::b.f.A(F(num), num2 != 0, ((IntPtr)global::b.f.A(num, -20)).ToInt64());
				return !A;
			}, IntPtr.Zero);
			if (A)
			{
				global::b.f.A(P_0);
			}
		}

		internal static bool A(bool P_0, bool P_1, long P_2)
		{
			if (P_0 && !P_1)
			{
				return (P_2 & 8) == 0;
			}
			return false;
		}

		public static bool B(nint P_0)
		{
			try
			{
				if (global::b.f.m_A == null)
				{
					global::b.f.m_A = (C)new b();
				}
				bool flag;
				return global::b.f.m_A.A(P_0, out flag) != 0 || flag;
			}
			catch (Exception ex) when (((ex is COMException || ex is InvalidCastException) ? 1 : 0) != 0)
			{
				global::b.f.m_A = null;
				return true;
			}
		}

		public static nint B()
		{
			return c();
		}

		public static void b(nint P_0)
		{
			d(P_0);
		}

		public static bool b()
		{
			if (A(c(), out int num) != 0)
			{
				return num == Environment.ProcessId;
			}
			return false;
		}

		public static bool C(nint P_0)
		{
			nint num = A(c(), 0u);
			if (num != IntPtr.Zero)
			{
				return num == A(P_0, 2u);
			}
			return false;
		}

		public static Rect A(System.Windows.Point P_0)
		{
			System.Drawing.Rectangle workingArea = Screen.FromPoint(new System.Drawing.Point((int)P_0.X, (int)P_0.Y)).WorkingArea;
			return new Rect(workingArea.X, workingArea.Y, workingArea.Width, workingArea.Height);
		}

		public static bool A(out Rect P_0)
		{
			P_0 = default(Rect);
			nint num = c();
			if (num == IntPtr.Zero || A(num, out int num2) == 0 || num2 == Environment.ProcessId)
			{
				return false;
			}
			a(num, 14, out var num3, 4);
			long num4 = ((IntPtr)A(num, -20)).ToInt64();
			bool flag = !A(F(num) && !A(num, num4), num3 != 0, E(num), num4);
			if (!flag)
			{
				string text = D(num);
				bool flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIv() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIW() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIw() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIX()) ? true : false);
				flag = flag2;
			}
			if (flag || !c(num))
			{
				return false;
			}
			if (A(num, 9, out var a2, Marshal.SizeOf<a>()) != 0 && !A(num, out a2))
			{
				return false;
			}
			P_0 = new Rect(a2.A, a2.a, Math.Max(0, a2.B - a2.A), Math.Max(0, a2.b - a2.a));
			return true;
		}

		internal static bool A(bool P_0, bool P_1, bool P_2, long P_3)
		{
			if (P_0 && !P_1 && !P_2)
			{
				return (P_3 & 0x20) == 0;
			}
			return false;
		}

		internal static bool? A(bool P_0, bool P_1, string P_2)
		{
			if (P_0)
			{
				return true;
			}
			bool flag = P_1;
			if (flag)
			{
				bool flag2 = ((P_2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIv() || P_2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIW()) ? true : false);
				flag = flag2;
			}
			return flag ? new bool?(false) : ((bool?)null);
		}

		private static bool c(nint P_0)
		{
			nint num = e(IntPtr.Zero);
			int num2 = 0;
			while (num != IntPtr.Zero && num2 < 5000)
			{
				bool flag = F(num);
				bool? flag2 = A(num == P_0, flag, flag ? D(num) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
				if (flag2.HasValue)
				{
					return flag2 == true;
				}
				num2++;
				num = B(num, 2u);
			}
			return false;
		}

		private static bool A(nint P_0, long P_1)
		{
			if ((P_1 & 0x80000) != 0L && A(P_0, out var _, out var b2, out var num2) && (num2 & 2) != 0)
			{
				return b2 == 0;
			}
			return false;
		}

		private static string D(nint P_0)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			A(P_0, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}

		public static bool C()
		{
			if (!a())
			{
				return false;
			}
			nint num = IntPtr.Zero;
			while ((num = A(IntPtr.Zero, num, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIx(), null)) != IntPtr.Zero)
			{
				if (F(num))
				{
					return true;
				}
			}
			return false;
		}

		public static nint A(Window P_0)
		{
			return new WindowInteropHelper(P_0).EnsureHandle();
		}

		public static bool a(System.Windows.Point P_0)
		{
			nint num = A(new A
			{
				A = (int)P_0.X,
				a = (int)P_0.Y
			});
			if (num != IntPtr.Zero && A(num, out int num2) != 0)
			{
				return num2 == Environment.ProcessId;
			}
			return false;
		}

		[DllImport("user32.dll", EntryPoint = "GetCursorPos")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(out A P_0);

		[DllImport("user32.dll", EntryPoint = "WindowFromPoint")]
		private static extern nint A(A P_0);

		[DllImport("user32.dll", EntryPoint = "MonitorFromWindow")]
		private static extern nint A(nint P_0, uint P_1);

		[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
		private static extern nint c();

		[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool d(nint P_0);

		[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
		private static extern short A(int P_0);

		[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
		private static extern uint A(nint P_0, out int P_1);

		[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, out a P_1);

		[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

		[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
		private static extern nint A(nint P_0, int P_1);

		[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
		private static extern nint A(nint P_0, int P_1, nint P_2);

		[DllImport("user32.dll", EntryPoint = "SetWindowDisplayAffinity")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool a(nint P_0, uint P_1);

		[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
		private static extern int A(nint P_0, int P_1, ref int P_2, int P_3);

		[DllImport("dwmapi.dll", EntryPoint = "DwmFlush")]
		private static extern int D();

		[DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
		private static extern int A(nint P_0, int P_1, out a P_2, int P_3);

		[DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
		private static extern int a(nint P_0, int P_1, out int P_2, int P_3);

		[DllImport("user32.dll", EntryPoint = "EnumWindows")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(B P_0, nint P_1);

		[DllImport("user32.dll", EntryPoint = "IsIconic")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool E(nint P_0);

		[DllImport("user32.dll", EntryPoint = "GetTopWindow")]
		private static extern nint e(nint P_0);

		[DllImport("user32.dll", EntryPoint = "GetWindow")]
		private static extern nint B(nint P_0, uint P_1);

		[DllImport("user32.dll", EntryPoint = "GetLayeredWindowAttributes")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, out uint P_1, out byte P_2, out uint P_3);

		[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool F(nint P_0);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassName")]
		private static extern int A(nint P_0, StringBuilder P_1, int P_2);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindowEx")]
		private static extern nint A(nint P_0, nint P_1, string P_2, string? title);
	}
}

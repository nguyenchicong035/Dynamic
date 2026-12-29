using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using Microsoft.Win32;
using b;

namespace A
{
	internal static class Z
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<y, Y> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<y, bool> A;

			public static Func<(System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real), bool> A;

			public static Func<(System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real), y> A;

			public static Func<(nint Handle, System.Drawing.Rectangle Real), (System.Drawing.Rectangle, System.Drawing.Rectangle Real)> A;

			public static Func<(System.Drawing.Rectangle, System.Drawing.Rectangle Real), bool> a;

			internal bool A(y P_0)
			{
				if (P_0.App.Width > 0 && P_0.App.Height > 0 && P_0.Real.Width > 0)
				{
					return P_0.Real.Height <= 0;
				}
				return true;
			}

			internal bool A((System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real) d)
			{
				return d.Bounds.Size == d.Real.Size;
			}

			internal y a((System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real) d)
			{
				return new y(d.Bounds, d.Real);
			}

			internal (System.Drawing.Rectangle, System.Drawing.Rectangle Real) A((nint Handle, System.Drawing.Rectangle Real) m)
			{
				return (Z.A(m.Handle).GetValueOrDefault(), Real: m.Real);
			}

			internal bool B((System.Drawing.Rectangle, System.Drawing.Rectangle Real) d)
			{
				return !d.Item1.IsEmpty;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public System.Drawing.Point A;

			internal int A((System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real) d)
			{
				return (!d.Bounds.Contains(this.A)) ? 1 : 0;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public System.Drawing.Point A;

			public System.Drawing.Rectangle A;

			public System.Drawing.Rectangle a;

			internal bool A((System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real) d)
			{
				return d.Bounds.Contains(this.A);
			}

			internal int A(int P_0)
			{
				return this.A.X + (int)Math.Round((double)(P_0 - this.a.X) * (double)this.A.Width / (double)this.a.Width);
			}

			internal int a(int P_0)
			{
				return this.A.Y + (int)Math.Round((double)(P_0 - this.a.Y) * (double)this.A.Height / (double)this.a.Height);
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public List<(nint Handle, System.Drawing.Rectangle Real)> A;

			internal bool A(nint P_0, nint P_1, nint P_2, nint P_3)
			{
				System.Drawing.Rectangle? rectangle = Z.A(P_0);
				if (rectangle.HasValue)
				{
					System.Drawing.Rectangle valueOrDefault = rectangle.GetValueOrDefault();
					this.A.Add((P_0, valueOrDefault));
				}
				return true;
			}
		}

		public static IReadOnlyList<Y> A()
		{
			System.Drawing.Rectangle rectangle = new System.Drawing.Rectangle(X.A(76), X.A(77), X.A(78), X.A(79));
			IReadOnlyList<y> source = A(a(), rectangle, System.Windows.Forms.Cursor.Position);
			if (source.Any((y P_0) => P_0.App.Width <= 0 || P_0.App.Height <= 0 || P_0.Real.Width <= 0 || P_0.Real.Height <= 0))
			{
				throw new InvalidOperationException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eG());
			}
			List<nint> list = f.A();
			nint num = X.B(X.a);
			try
			{
				return source.Select(A).ToList();
			}
			finally
			{
				X.B(num);
				f.A(list);
			}
		}

		private static Y A(y P_0)
		{
			int num = P_0.Real.X;
			int num2 = P_0.Real.Y;
			int width = P_0.Real.Width;
			int height = P_0.Real.Height;
			int num3 = width;
			int num4 = num2;
			int num5 = num;
			using Bitmap bitmap = new Bitmap(num3, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				nint num6 = X.A(IntPtr.Zero);
				nint hdc = graphics.GetHdc();
				try
				{
					if (!X.A(hdc, 0, 0, num3, height, num6, num5, num4, 1087111200u))
					{
						throw new Win32Exception();
					}
				}
				finally
				{
					graphics.ReleaseHdc(hdc);
					X.A(IntPtr.Zero, num6);
				}
			}
			BitmapData bitmapData = bitmap.LockBits(new System.Drawing.Rectangle(0, 0, num3, height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
			try
			{
				BitmapSource bitmapSource = BitmapSource.Create(num3, height, 96.0, 96.0, PixelFormats.Bgr32, null, bitmapData.Scan0, Math.Abs(bitmapData.Stride) * height, Math.Abs(bitmapData.Stride));
				bitmapSource.Freeze();
				return new Y(bitmapSource, new Int32Rect(P_0.App.X, P_0.App.Y, P_0.App.Width, P_0.App.Height));
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
		}

		internal static IReadOnlyList<y> A(IReadOnlyList<(System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real)> displays, System.Drawing.Rectangle P_1, System.Drawing.Point P_2)
		{
			if (displays.All(((System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real) tuple) => tuple.Bounds.Size == tuple.Real.Size))
			{
				return new global::A.f<y>(new y(P_1, P_1));
			}
			return (from tuple in displays
				orderby (!tuple.Bounds.Contains(P_2)) ? 1 : 0
				select new y(tuple.Bounds, tuple.Real)).ToList();
		}

		internal static Int32Rect A(Int32Rect P_0, IReadOnlyList<(System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real)> displays)
		{
			b CS_0024_003C_003E8__locals8 = new b();
			CS_0024_003C_003E8__locals8.A = new System.Drawing.Point(P_0.X + P_0.Width / 2, P_0.Y + P_0.Height / 2);
			(System.Drawing.Rectangle, System.Drawing.Rectangle) tuple = displays.FirstOrDefault(((System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real) tuple4) => tuple4.Bounds.Contains(CS_0024_003C_003E8__locals8.A));
			var (rectangle, _) = tuple;
			if (rectangle.Width <= 0)
			{
				return P_0;
			}
			(System.Drawing.Rectangle, System.Drawing.Rectangle) tuple3 = tuple;
			CS_0024_003C_003E8__locals8.a = tuple3.Item1;
			CS_0024_003C_003E8__locals8.A = tuple3.Item2;
			int num = CS_0024_003C_003E8__locals8.A(P_0.X);
			int num2 = CS_0024_003C_003E8__locals8.a(P_0.Y);
			return new Int32Rect(num, num2, CS_0024_003C_003E8__locals8.A(P_0.X + P_0.Width) - num, CS_0024_003C_003E8__locals8.a(P_0.Y + P_0.Height) - num2);
		}

		internal static List<(System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Real)> a()
		{
			List<(nint Handle, System.Drawing.Rectangle Real)> A = new List<(nint, System.Drawing.Rectangle)>();
			nint num = X.B(X.a);
			try
			{
				X.A(IntPtr.Zero, IntPtr.Zero, delegate(nint P_0, nint P_1, nint P_2, nint P_3)
				{
					System.Drawing.Rectangle? rectangle = Z.A(P_0);
					if (rectangle.HasValue)
					{
						System.Drawing.Rectangle valueOrDefault = rectangle.GetValueOrDefault();
						A.Add((P_0, valueOrDefault));
					}
					return true;
				}, IntPtr.Zero);
			}
			finally
			{
				X.B(num);
			}
			return (from tuple in A
				select (Z.A(tuple.Handle).GetValueOrDefault(), Real: tuple.Real) into tuple
				where !tuple.Item1.IsEmpty
				select tuple).ToList();
		}

		[CompilerGenerated]
		internal static System.Drawing.Rectangle? A(nint P_0)
		{
			X.B b2 = new X.B
			{
				A = Marshal.SizeOf<X.B>()
			};
			if (!X.A(P_0, ref b2))
			{
				return null;
			}
			return System.Drawing.Rectangle.FromLTRB(b2.a, b2.B, b2.b, b2.C);
		}
	}
	internal readonly struct z : IEquatable<z>
	{
		[CompilerGenerated]
		private readonly uint m_A;

		[CompilerGenerated]
		private readonly uint m_a;

		public const uint B = 1u;

		public const uint b = 2u;

		public const uint C = 4u;

		public const uint c = 16384u;

		public const uint D = 44u;

		public uint Modifiers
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

		public uint VirtualKey
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			init
			{
				this.m_a = num;
			}
		}

		public static z Default => new z(0u, 44u);

		public static z RecordingDefault => new z(3u, 82u);

		public bool IsValid
		{
			get
			{
				if (A(VirtualKey))
				{
					if (Modifiers == 0)
					{
						return a(VirtualKey);
					}
					return true;
				}
				return false;
			}
		}

		public string Label
		{
			get
			{
				List<string> list = new List<string>(4);
				if ((Modifiers & 2) != 0)
				{
					list.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eg());
				}
				if ((Modifiers & 1) != 0)
				{
					list.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eH());
				}
				if ((Modifiers & 4) != 0)
				{
					list.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eh());
				}
				list.Add(B(VirtualKey));
				return string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI(), list);
			}
		}

		public z(uint Modifiers, uint VirtualKey)
		{
			this.m_A = Modifiers;
			this.m_a = VirtualKey;
		}

		public static z? A(Key P_0, ModifierKeys P_1)
		{
			uint num = (uint)KeyInterop.VirtualKeyFromKey(P_0);
			uint modifiers = (uint)(P_1.HasFlag(ModifierKeys.Control) ? 2 : 0) | (P_1.HasFlag(ModifierKeys.Alt) ? 1u : 0u) | (uint)(P_1.HasFlag(ModifierKeys.Shift) ? 4 : 0);
			z value = new z(modifiers, num);
			if (!A(num))
			{
				return null;
			}
			return value;
		}

		private static bool A(uint P_0)
		{
			bool flag;
			switch (P_0)
			{
			case 0u:
			case 16u:
			case 17u:
			case 18u:
			case 27u:
			case 91u:
			case 92u:
			case 160u:
			case 161u:
			case 162u:
			case 163u:
			case 164u:
			case 165u:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return !flag;
		}

		private static bool a(uint P_0)
		{
			if (P_0 != 44)
			{
				if (P_0 >= 112)
				{
					return P_0 <= 135;
				}
				return false;
			}
			return true;
		}

		private static string B(uint P_0)
		{
			switch (P_0)
			{
			case 44u:
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CO();
			case 48u:
			case 49u:
			case 50u:
			case 51u:
			case 52u:
			case 53u:
			case 54u:
			case 55u:
			case 56u:
			case 57u:
				return ((char)P_0).ToString();
			case 65u:
			case 66u:
			case 67u:
			case 68u:
			case 69u:
			case 70u:
			case 71u:
			case 72u:
			case 73u:
			case 74u:
			case 75u:
			case 76u:
			case 77u:
			case 78u:
			case 79u:
			case 80u:
			case 81u:
			case 82u:
			case 83u:
			case 84u:
			case 85u:
			case 86u:
			case 87u:
			case 88u:
			case 89u:
			case 90u:
				return ((char)P_0).ToString();
			case 112u:
			case 113u:
			case 114u:
			case 115u:
			case 116u:
			case 117u:
			case 118u:
			case 119u:
			case 120u:
			case 121u:
			case 122u:
			case 123u:
			case 124u:
			case 125u:
			case 126u:
			case 127u:
			case 128u:
			case 129u:
			case 130u:
			case 131u:
			case 132u:
			case 133u:
			case 134u:
			case 135u:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ei());
				defaultInterpolatedStringHandler.AppendFormatted(P_0 - 111);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			default:
				return KeyInterop.KeyFromVirtualKey((int)P_0).ToString();
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eJ());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ej());
			P_0.Append(Modifiers.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eK());
			P_0.Append(VirtualKey.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ek());
			P_0.Append(IsValid.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eL());
			P_0.Append((object?)Label);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(z P_0, z P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(z P_0, z P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.m_a);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is z)
			{
				return Equals((z)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(z other)
		{
			if (EqualityComparer<uint>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<uint>.Default.Equals(this.m_a, other.m_a);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out uint P_0, out uint P_1)
		{
			P_0 = Modifiers;
			P_1 = VirtualKey;
		}
	}
}
namespace a
{
	internal static class Z
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<string, string> A;

			internal string A(string P_0)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQo() + P_0;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public StackPanel A;

			public Border A;

			public Action<int> A;

			internal void A(System.Windows.Controls.RadioButton P_0, bool P_1)
			{
				if (P_0.IsLoaded)
				{
					double to = P_0.TranslatePoint(default(System.Windows.Point), this.A).X;
					this.A.Width = P_0.ActualWidth;
					TranslateTransform obj = (TranslateTransform)this.A.RenderTransform;
					obj.BeginAnimation(TranslateTransform.XProperty, P_1 ? Motion.To(to, 450.0, Motion.SpringIsland) : null);
					obj.X = to;
				}
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public System.Windows.Controls.RadioButton A;

			public int A;

			public a A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A.A(this.A, true);
				this.A.A(this.A);
			}

			internal void a(object P_0, RoutedEventArgs P_1)
			{
				if (this.A.IsChecked == true)
				{
					this.A.A(this.A, false);
				}
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public Action A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A();
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public string A;

			internal bool A(ZipArchiveEntry P_0)
			{
				if (P_0.FullName.StartsWith(this.A, StringComparison.OrdinalIgnoreCase) && !P_0.FullName.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqH()))
				{
					return P_0.FullName.EndsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqh(), StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public Action A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A();
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public RotateTransform A;

			internal void A()
			{
				this.A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(Motion.Enabled ? 0.8 : 2.4))
				{
					RepeatBehavior = RepeatBehavior.Forever
				}));
			}

			internal void a()
			{
				this.A.BeginAnimation(RotateTransform.AngleProperty, null);
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public string A;

			public Action<string> A;

			internal bool A(u P_0)
			{
				return P_0.Id == this.A;
			}

			internal void A()
			{
				this.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public Action<string?> A;

			public Window A;

			public string A;

			internal void A()
			{
				this.A(a(this.A) ?? this.A);
			}

			internal void A(int P_0)
			{
				this.A((P_0 == 0) ? null : (a(this.A) ?? this.A));
			}
		}

		private static readonly Dictionary<string, string> m_A = new Dictionary<string, string>
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDH(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDh(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abP()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDI(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abu()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDi(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abV()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDJ(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abq()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDj(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abR()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDK(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBk()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDk(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBL()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDL(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaV()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDl(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDM()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDm(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCz()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDN(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acA()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDn(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aca()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDO(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acc()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDo(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acD()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDP(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acd()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDp(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acE()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDQ(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ace()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDq(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acF()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDR(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acb()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDr(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acC()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDS(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abb()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDs(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBg()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDT(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acB()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDt(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDU()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCc(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDu()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDV(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBj()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDv(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dr()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bz(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aau()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCd(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCK()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDW(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acx()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDw(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abZ()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDX(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abz()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDx(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCw()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDY(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acy()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDy()
		};

		internal static TextBlock A(string P_0, double P_1 = 13.0, string P_2 = "Muted", FontWeight? P_3 = null)
		{
			TextBlock textBlock = new TextBlock();
			textBlock.Text = P_0;
			textBlock.FontSize = P_1;
			textBlock.FontWeight = P_3 ?? FontWeights.Normal;
			textBlock.TextWrapping = TextWrapping.Wrap;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, P_2);
			return textBlock;
		}

		internal static System.Windows.Controls.Button A(string P_0, Action P_1, string P_2 = "Secondary", bool P_3 = false)
		{
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Content = P_0,
				Margin = new Thickness(4.0, 0.0, 0.0, 0.0)
			};
			button.SetResourceReference(FrameworkElement.StyleProperty, P_2);
			if (P_3)
			{
				button.Height = 30.0;
				button.Padding = new Thickness(12.0, 0.0, 12.0, 0.0);
				button.FontSize = 12.5;
			}
			AutomationProperties.SetName(button, P_0);
			button.Click += delegate
			{
				P_1();
			};
			return button;
		}

		internal static System.Windows.Controls.Button A(string P_0, Action P_1, string P_2, double P_3 = 14.0, double P_4 = 2.2)
		{
			Border border = A(P_0, P_3, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), P_3, P_4);
			border.Background = System.Windows.Media.Brushes.Transparent;
			border.Margin = new Thickness(0.0);
			System.Windows.Controls.Button button = new System.Windows.Controls.Button();
			button.Content = border;
			button.Margin = new Thickness(4.0, 0.0, 0.0, 0.0);
			button.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDa());
			AutomationProperties.SetName(button, P_2);
			button.Click += delegate
			{
				P_1();
			};
			return button;
		}

		internal static Border A(string P_0, string P_1, double P_2, double P_3, double P_4 = 5.0)
		{
			Border border = A(P_0, P_2, P_1, P_2, P_3);
			border.Background = System.Windows.Media.Brushes.Transparent;
			border.Margin = new Thickness(0.0, 0.0, P_4, 0.0);
			border.VerticalAlignment = VerticalAlignment.Center;
			return border;
		}

		internal static StackPanel a(string P_0, string P_1, double P_2 = 15.0, double P_3 = 2.2, double P_4 = 7.0)
		{
			Border border = A(P_0, P_2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), P_2, P_3);
			border.Background = System.Windows.Media.Brushes.Transparent;
			border.Margin = new Thickness(0.0, 0.0, P_4, 0.0);
			border.Child.ClearValue(Shape.StrokeProperty);
			((System.Windows.Shapes.Path)border.Child).SetBinding(Shape.StrokeProperty, new System.Windows.Data.Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
			{
				RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(System.Windows.Controls.Button), 1)
			});
			return new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal,
				Children = 
				{
					(UIElement)border,
					(UIElement)new TextBlock
					{
						Text = P_1,
						VerticalAlignment = VerticalAlignment.Center
					}
				}
			};
		}

		internal static FrameworkElement A(string P_0, double P_1)
		{
			System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
			path.Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDB());
			path.Width = P_1;
			path.Height = P_1;
			path.Stretch = Stretch.Uniform;
			path.StrokeThickness = 1.8 * P_1 / 24.0;
			path.StrokeStartLineCap = PenLineCap.Round;
			path.StrokeEndLineCap = PenLineCap.Round;
			path.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
			path.VerticalAlignment = VerticalAlignment.Center;
			path.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
			path.SetResourceReference(Shape.StrokeProperty, P_0);
			RotateTransform A = new RotateTransform();
			path.RenderTransform = A;
			Motion.WhileVisible(path, delegate
			{
				A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(Motion.Enabled ? 0.8 : 2.4))
				{
					RepeatBehavior = RepeatBehavior.Forever
				}));
			}, delegate
			{
				A.BeginAnimation(RotateTransform.AngleProperty, null);
			});
			return path;
		}

		internal static ContentControl A(UIElement P_0)
		{
			ContentControl contentControl = new ContentControl();
			contentControl.Content = P_0;
			contentControl.Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
			contentControl.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDb());
			return contentControl;
		}

		internal static Border A(string P_0, Action<string> P_1)
		{
			string A = V.B(P_0);
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(16.0, 10.0, 16.0, 10.0)
			};
			if (A != null)
			{
				u u2 = V.All.First((u u3) => u3.Id == A);
				System.Windows.Controls.Button element = Z.A(global::a.A.A(global::a.A.Tools_OpenTool, u2.Name), delegate
				{
					P_1(A);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
				DockPanel.SetDock(element, Dock.Right);
				dockPanel.Children.Add(element);
			}
			dockPanel.Children.Add(Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aau(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR(), 15.0, 2.2, 8.0));
			dockPanel.Children.Add(Z.A(global::a.A.A((A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()) ? global::a.A.Tools_RejectedPicture : ((A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr()) ? global::a.A.Tools_RejectedPdf : ((A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ()) ? global::a.A.Tools_RejectedOffice : global::a.A.Tools_RejectedOther)), System.IO.Path.GetFileName(P_0)), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR(), null));
			Border border = new Border();
			border.Child = dockPanel;
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ());
			return border;
		}

		internal static ContentControl A(Window? P_0, string? P_1, Action<string?> change, string? P_3 = null, bool P_4 = false)
		{
			return A((UIElement)a(P_0, P_1, change, P_3, P_4));
		}

		internal static DockPanel a(Window? P_0, string? P_1, Action<string?> change, string? P_3 = null, bool P_4 = false)
		{
			UIElement uIElement = (P_4 ? ((UIElement)A(global::a.A.Tools_ChooseFolder, delegate
			{
				change(a(P_0) ?? P_1);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), false)) : ((UIElement)A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDC() + Guid.NewGuid(), new string[2]
			{
				global::a.A.Tools_NextTo,
				global::a.A.Tools_ChooseFolder
			}, (P_1 != null) ? 1 : 0, delegate(int num)
			{
				change((num == 0) ? null : (a(P_0) ?? P_1));
			})));
			return A(global::a.A.Tools_SaveTo, P_1 ?? P_3 ?? global::a.A.Tools_SaveExplanation, uIElement);
		}

		internal static Border A(string P_0)
		{
			var (text, text2) = V.b(P_0);
			return new Border
			{
				Width = 36.0,
				Height = 36.0,
				CornerRadius = new CornerRadius(10.0),
				Margin = new Thickness(0.0, 0.0, 12.0, 0.0),
				Background = (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(text2),
				Child = new TextBlock
				{
					Text = text,
					Foreground = System.Windows.Media.Brushes.White,
					FontSize = 10.5,
					FontWeight = FontWeights.ExtraBold,
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				}
			};
		}

		internal static Border A(string P_0, double P_1 = 36.0, string P_2 = "Ink", double P_3 = 20.0, double P_4 = 1.8)
		{
			System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
			{
				Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDc() + Z.m_A[P_0]),
				Width = P_3,
				Height = P_3,
				Stretch = Stretch.Uniform,
				StrokeThickness = P_4 * P_3 / 24.0,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			path.SetResourceReference(Shape.StrokeProperty, P_2);
			Border border = new Border();
			border.Width = P_1;
			border.Height = P_1;
			border.CornerRadius = new CornerRadius((P_1 == 48.0) ? 14 : 10);
			border.Child = path;
			border.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			return border;
		}

		internal static DockPanel A(string P_0, string P_1, UIElement P_2)
		{
			return A(P_0, (P_1.Length == 0) ? null : A(P_1, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null), P_2);
		}

		internal static DockPanel A(string P_0, UIElement? description, UIElement P_2)
		{
			DockPanel obj = new DockPanel
			{
				Margin = new Thickness(20.0, 14.0, 20.0, 14.0)
			};
			DockPanel.SetDock(P_2, Dock.Right);
			obj.Children.Add(P_2);
			StackPanel stackPanel = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 20.0, 0.0)
			};
			stackPanel.Children.Add(A(P_0, 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
			if (description != null)
			{
				stackPanel.Children.Add(description);
			}
			obj.Children.Add(stackPanel);
			return obj;
		}

		internal static Border A(string P_0, string[] P_1, int P_2, Action<int> P_3)
		{
			StackPanel A = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			Grid grid = new Grid();
			Border A2 = new Border
			{
				CornerRadius = new CornerRadius(15.0),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
				RenderTransform = new TranslateTransform()
			};
			A2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
			grid.Children.Add(A2);
			grid.Children.Add(A);
			for (int num = 0; num < P_1.Length; num++)
			{
				int A3 = num;
				System.Windows.Controls.RadioButton A4 = new System.Windows.Controls.RadioButton
				{
					Content = P_1[num],
					GroupName = P_0,
					IsChecked = (num == P_2),
					Height = 30.0,
					MinWidth = 76.0,
					Padding = new Thickness(12.0, 0.0, 12.0, 0.0)
				};
				A4.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDD());
				AutomationProperties.SetName(A4, P_1[num]);
				a a2;
				A4.Checked += delegate
				{
					a2.A(A4, true);
					P_3(A3);
				};
				A4.Loaded += delegate
				{
					if (A4.IsChecked == true)
					{
						a2.A(A4, false);
					}
				};
				A.Children.Add(A4);
			}
			Border border = new Border();
			border.CornerRadius = new CornerRadius(18.0);
			border.Padding = new Thickness(3.0);
			border.Child = grid;
			border.VerticalAlignment = VerticalAlignment.Center;
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			return border;
		}

		internal static string[] A(Window? owner)
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Multiselect = true,
				Filter = global::a.A.Tools_Formats + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf() + string.Join(';', V.A.Select((string P_0) => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQo() + P_0))
			};
			if (openFileDialog.ShowDialog(owner) != true)
			{
				return Array.Empty<string>();
			}
			return openFileDialog.FileNames;
		}

		internal static string? a(Window? P_0)
		{
			OpenFolderDialog openFolderDialog = new OpenFolderDialog
			{
				Title = global::a.A.Tools_ChooseFolder
			};
			if (openFolderDialog.ShowDialog(P_0) != true)
			{
				return null;
			}
			return openFolderDialog.FolderName;
		}

		internal static void A(string P_0, bool P_1 = false)
		{
			try
			{
				Process.Start(P_1 ? new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dc())
				{
					ArgumentList = 
					{
						_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDd(),
						P_0
					},
					UseShellExecute = true
				} : new ProcessStartInfo(P_0)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				ConfirmDialog.A(System.Windows.Application.Current?.MainWindow, global::a.A.Tools_Title, global::a.A.Tools_ActionFailed);
			}
		}

		internal static string A(long P_0)
		{
			if (P_0 < 1048576)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted(Math.Max(1.0, (double)P_0 / 1024.0), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN());
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDE());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((double)P_0 / 1048576.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDF());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}

		internal static string a(string P_0)
		{
			try
			{
				return A(new FileInfo(P_0).Length);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			}
		}

		internal static string B(string P_0)
		{
			string text = a(P_0);
			string text2 = System.IO.Path.GetExtension(P_0).ToLowerInvariant();
			var (A, text3, text4) = ((!(text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acr()) && !(text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acs()) && !(text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDf())) ? ((!(text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaT()) && !(text2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acQ())) ? (null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()) : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDg(), global::a.A.Tools_SheetCountOne, global::a.A.Tools_SheetCount)) : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDG(), global::a.A.Tools_SlideCountOne, global::a.A.Tools_SlideCount));
			if (A == null || text.Length == 0)
			{
				return text;
			}
			try
			{
				using ZipArchive zipArchive = ZipFile.OpenRead(P_0);
				int num = zipArchive.Entries.Count((ZipArchiveEntry zipArchiveEntry) => zipArchiveEntry.FullName.StartsWith(A, StringComparison.OrdinalIgnoreCase) && !zipArchiveEntry.FullName.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqH()) && zipArchiveEntry.FullName.EndsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqh(), StringComparison.OrdinalIgnoreCase));
				text2 = ((num == 0) ? text : (text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + ((num == 1) ? text3 : global::a.A.A(text4, num))));
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException) ? 1 : 0) != 0)
			{
				text2 = text;
			}
			return text2;
		}

		internal static void A(FrameworkElement P_0, double P_1 = 0.0, double P_2 = 12.0, double P_3 = 500.0, double P_4 = 0.0, IEasingFunction? ease = null)
		{
			IEasingFunction easingFunction = ease ?? Motion.EaseOut;
			P_0.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(Motion.Enabled ? P_3 : 200.0))
			{
				EasingFunction = easingFunction,
				BeginTime = TimeSpan.FromMilliseconds(Motion.Enabled ? P_4 : 0.0)
			});
			if (Motion.Enabled)
			{
				TranslateTransform translateTransform = (TranslateTransform)(P_0.RenderTransform = new TranslateTransform());
				translateTransform.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(P_1, 0.0, P_3, easingFunction, P_4));
				translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(P_2, 0.0, P_3, easingFunction, P_4));
			}
		}
	}
	internal sealed class z(Action toggled) : ToggleButton()
	{
		[CompilerGenerated]
		private Action A = toggled;

		protected override void OnToggle()
		{
			toggled();
		}
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using a;

namespace B
{
	internal sealed class E : INotifyPropertyChanged
	{
		private bool A;

		[CompilerGenerated]
		private PropertyChangedEventHandler? A;

		[CompilerGenerated]
		private string A = string.Empty;

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = text;
			}
		}

		public bool Done
		{
			get
			{
				return this.A;
			}
			set
			{
				this.A = flag;
				this.A?.Invoke(this, new PropertyChangedEventArgs(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adq()));
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				PropertyChangedEventHandler propertyChangedEventHandler = this.A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref this.A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				PropertyChangedEventHandler propertyChangedEventHandler = this.A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref this.A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
		}
	}
	internal sealed class e(global::C.V Image, bool Picked) : IEquatable<e>
	{
		[CompilerGenerated]
		private readonly global::C.V m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(e);
			}
		}

		public global::C.V Image
		{
			[CompilerGenerated]
			get
			{
				return this.Image;
			}
			[CompilerGenerated]
			init
			{
				this.Image = v2;
			}
		}

		public bool Picked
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

		public ImageSource? Thumbnail => Image.Thumbnail;

		public string Size
		{
			get
			{
				IFormatProvider currentCulture = CultureInfo.CurrentCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 2, currentCulture);
				handler.AppendFormatted(Image.PixelWidth);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET());
				handler.AppendFormatted(Image.PixelHeight);
				return string.Create(currentCulture, ref handler);
			}
		}

		public string CopyTip => global::a.A.Detail_CopyImage;

		public string RemoveTip => global::a.A.Detail_Remove;

		public e(global::C.V Image, bool Picked)
		{
			this.m_A = Image;
			this.m_A = Picked;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adR());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ed());
			P_0.Append(Image);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adr());
			P_0.Append(Picked.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adS());
			P_0.Append(Thumbnail);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ads());
			P_0.Append((object?)Size);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adT());
			P_0.Append((object?)CopyTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adt());
			P_0.Append((object?)RemoveTip);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(e? P_0, e? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(e? P_0, e? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<global::C.V>.Default.GetHashCode(this.Image)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as e);
		}

		[CompilerGenerated]
		public bool Equals(e? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<global::C.V>.Default.Equals(this.Image, other.Image))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public e A()
		{
			return new e(this);
		}

		[CompilerGenerated]
		private e(e original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out global::C.V P_0, out bool P_1)
		{
			P_0 = Image;
			P_1 = Picked;
		}
	}
}
namespace b
{
	internal static class E
	{
		public const string A = "skin";

		public const string a = "cover";

		public static readonly IReadOnlyList<string> A = new e<string>(new string[5]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC()
		});

		public static (Color A, Color B) A(string? source, global::B.v? skin, (Color A, Color B) cover)
		{
			if ((object)skin == null || !(source != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.br()))
			{
				return cover;
			}
			return skin.Neon;
		}

		public static string? A((Color A, Color B)? tones)
		{
			if (tones.HasValue)
			{
				(Color, Color) valueOrDefault = tones.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item2);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return null;
		}

		public static (Color A, Color B)? A(string? saved)
		{
			string[] array = saved?.Split(' ');
			try
			{
				(Color, Color)? result;
				if (array != null && array.Length == 2)
				{
					string value = array[0];
					string value2 = array[1];
					result = ((Color)ColorConverter.ConvertFromString(value), (Color)ColorConverter.ConvertFromString(value2));
				}
				else
				{
					result = null;
				}
				return result;
			}
			catch (FormatException)
			{
				return null;
			}
		}
	}
	internal static class e
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<(double Weight, double R, double G, double B), int, ((double Weight, double R, double G, double B) b, int i)> A;

			public static Func<((double Weight, double R, double G, double B) b, int i), bool> A;

			public static Func<((double Weight, double R, double G, double B) b, int i), double> A;

			internal ((double Weight, double R, double G, double B) b, int i) A((double Weight, double R, double G, double B) b, int P_1)
			{
				return (b: b, i: P_1);
			}

			internal bool A(((double Weight, double R, double G, double B) b, int i) x)
			{
				return x.b.Weight > 0.5;
			}

			internal double a(((double Weight, double R, double G, double B) b, int i) x)
			{
				return x.b.Weight;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public List<((double Weight, double R, double G, double B) b, int i)> A;

			internal bool A(((double Weight, double R, double G, double B) b, int i) x)
			{
				return Math.Min(Math.Abs(x.i - this.A[0].i), 12 - Math.Abs(x.i - this.A[0].i)) >= 2;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct B
		{
			public double A;

			public double a;
		}

		public static (Color A, Color B) A(BitmapSource? cover, d palette)
		{
			return a(cover, palette) ?? (palette.Sky, palette.Accent);
		}

		public static (Color A, Color B)? a(BitmapSource? cover, d palette)
		{
			if (cover == null || cover.PixelWidth == 0)
			{
				return null;
			}
			try
			{
				FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(new TransformedBitmap(cover, new ScaleTransform(24.0 / (double)cover.PixelWidth, 24.0 / (double)cover.PixelHeight)), PixelFormats.Bgra32, null, 0.0);
				int num = formatConvertedBitmap.PixelWidth * 4;
				byte[] array = new byte[num * formatConvertedBitmap.PixelHeight];
				formatConvertedBitmap.CopyPixels(array, num, 0);
				(double, double, double, double)[] array2 = new(double, double, double, double)[12];
				for (int num2 = 0; num2 < array.Length; num2 += 4)
				{
					var (num3, num4, num5) = e.A(array[num2 + 2], array[num2 + 1], array[num2]);
					if (!(num4 < 0.15) && !(num5 < 0.1) && !(num5 > 0.92))
					{
						ref(double, double, double, double) reference = ref array2[(int)(num3 / 30.0) % 12];
						reference.Item1 += num4;
						reference.Item2 += (double)(int)array[num2 + 2] * num4;
						reference.Item3 += (double)(int)array[num2 + 1] * num4;
						reference.Item4 += (double)(int)array[num2] * num4;
					}
				}
				List<((double Weight, double R, double G, double B) b, int i)> A = (from tuple3 in array2.Select(((double Weight, double R, double G, double B) item2, int P_1) => (b: item2, i: P_1))
					where tuple3.b.Weight > 0.5
					orderby tuple3.b.Weight descending
					select tuple3).ToList();
				if (A.Count == 0)
				{
					return null;
				}
				Color item = e.A(A[0].b);
				((double, double, double, double), int) tuple2 = A.Skip(1).FirstOrDefault((((double Weight, double R, double G, double B) b, int i) tuple3) => Math.Min(Math.Abs(tuple3.i - A[0].i), 12 - Math.Abs(tuple3.i - A[0].i)) >= 2);
				return (item, (tuple2.Item1.Item1 > 0.0) ? e.A(tuple2.Item1) : palette.Accent);
			}
			catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				return null;
			}
		}

		private static (double H, double S, double L) A(byte P_0, byte P_1, byte P_2)
		{
			double num = (double)(int)P_0 / 255.0;
			double num2 = (double)(int)P_1 / 255.0;
			double num3 = (double)(int)P_2 / 255.0;
			double num4 = Math.Max(num, Math.Max(num2, num3));
			double num5 = Math.Min(num, Math.Min(num2, num3));
			double num6 = (num4 + num5) / 2.0;
			double num7 = num4 - num5;
			if (num7 < 1E-06)
			{
				return (H: 0.0, S: 0.0, L: num6);
			}
			double item = ((num6 > 0.5) ? (num7 / (2.0 - num4 - num5)) : (num7 / (num4 + num5)));
			return (H: ((num4 == num) ? ((num2 - num3) / num7 + (double)((num2 < num3) ? 6 : 0)) : ((num4 == num2) ? ((num3 - num) / num7 + 2.0) : ((num - num2) / num7 + 4.0))) * 60.0, S: item, L: num6);
		}

		internal static Color A(Color P_0)
		{
			(double H, double S, double L) tuple = A(P_0.R, P_0.G, P_0.B);
			double item = tuple.H;
			double item2 = tuple.S;
			double item3 = tuple.L;
			item3 = Math.Clamp(item3, 0.45, 0.75);
			B b2 = default(B);
			b2.a = ((item3 < 0.5) ? (item3 * (1.0 + item2)) : (item3 + item2 - item3 * item2));
			b2.A = 2.0 * item3 - b2.a;
			double num = item / 360.0;
			return Color.FromRgb((byte)Math.Round(A(num + 1.0 / 3.0, ref b2) * 255.0), (byte)Math.Round(A(num, ref b2) * 255.0), (byte)Math.Round(A(num - 1.0 / 3.0, ref b2) * 255.0));
		}

		[CompilerGenerated]
		internal static Color A((double Weight, double R, double G, double B) b)
		{
			return A(Color.FromRgb((byte)(b.R / b.Weight), (byte)(b.G / b.Weight), (byte)(b.B / b.Weight)));
		}

		[CompilerGenerated]
		internal static double A(double P_0, ref B P_1)
		{
			P_0 = (P_0 + 1.0) % 1.0;
			if (!(P_0 < 1.0 / 6.0))
			{
				if (!(P_0 < 0.5))
				{
					if (!(P_0 < 2.0 / 3.0))
					{
						return P_1.A;
					}
					return P_1.A + (P_1.a - P_1.A) * (2.0 / 3.0 - P_0) * 6.0;
				}
				return P_1.a;
			}
			return P_1.A + (P_1.a - P_1.A) * 6.0 * P_0;
		}
	}
}

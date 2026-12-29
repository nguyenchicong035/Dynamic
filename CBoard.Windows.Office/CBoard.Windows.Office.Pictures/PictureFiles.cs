using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace CBoard.Windows.Office.Pictures;

public static class PictureFiles
{
	private sealed class A(byte[] Bgra, int Width, int Height, double DpiX, double DpiY) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly byte[] m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public byte[] Bgra
		{
			[CompilerGenerated]
			get
			{
				return this.Bgra;
			}
			[CompilerGenerated]
			init
			{
				this.Bgra = array;
			}
		}

		public int Width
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

		public int Height
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = num;
			}
		}

		public double DpiX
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

		public double DpiY
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public A(byte[] Bgra, int Width, int Height, double DpiX, double DpiY)
		{
			this.m_A = Bgra;
			this.m_A = Width;
			this.a = Height;
			this.m_A = DpiX;
			a = DpiY;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HC());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DA());
			P_0.Append(Bgra);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Da());
			P_0.Append(Width.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cZ());
			P_0.Append(Height.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hc());
			P_0.Append(DpiX.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HD());
			P_0.Append(DpiY.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Bgra)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(this.Bgra, other.Bgra) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.a, other.a) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<double>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out byte[] P_0, out int P_1, out int P_2, out double P_3, out double P_4)
		{
			P_0 = Bgra;
			P_1 = Width;
			P_2 = Height;
			P_3 = DpiX;
			P_4 = DpiY;
		}
	}

	public static (int Quality, int LongSide) Rule(PdfCompressionLevel level)
	{
		return level switch
		{
			PdfCompressionLevel.Light => (Quality: 85, LongSide: 0), 
			PdfCompressionLevel.Medium => (Quality: 75, LongSide: 2560), 
			PdfCompressionLevel.Strong => (Quality: 60, LongSide: 1600), 
			_ => throw new OfficeException(OfficeErrorKind.Unsupported), 
		};
	}

	public static (int Width, int Height) Scaled(int width, int height, int longSide)
	{
		double num = ((longSide > 0) ? Math.Min(1.0, (double)longSide / (double)Math.Max(width, height)) : 1.0);
		return (Width: (int)Math.Max(1.0, Math.Round((double)width * num)), Height: (int)Math.Max(1.0, Math.Round((double)height * num)));
	}

	public static bool IsAlready(string path, PictureFormat format)
	{
		string text = Path.GetExtension(path).ToLowerInvariant();
		if (format == PictureFormat.Png)
		{
			return text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF();
		}
		return (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cG()) ? true : false;
	}

	public static string ConvertedName(string input, PictureFormat format)
	{
		return Path.GetFileNameWithoutExtension(input) + ((format == PictureFormat.Jpg) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF());
	}

	public static string CompressedName(string input, string suffix)
	{
		string text = Path.GetExtension(input).ToLowerInvariant();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(input);
		bool flag = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cG() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF()) ? true : false);
		return fileNameWithoutExtension + suffix + (flag ? text : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf());
	}

	public static async Task ConvertAsync(string input, string output, PictureFormat format, CancellationToken token = default(CancellationToken), Action<double>? progress = null)
	{
		if (!Enum.IsDefined(format))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, input);
		}
		A a = await A(input, 0, token).ConfigureAwait(continueOnCapturedContext: false);
		progress?.Invoke(0.5);
		await A(output, a, format == PictureFormat.Jpg, 0.9f, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<CompressResult> CompressAsync(string input, string output, PdfCompressionLevel level, CancellationToken token = default(CancellationToken), Action<double>? progress = null)
	{
		(int, int) tuple = Rule(level);
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		A a = await A(input, item2, token).ConfigureAwait(continueOnCapturedContext: false);
		progress?.Invoke(0.5);
		await A(output, a, !Path.GetExtension(output).Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF(), StringComparison.OrdinalIgnoreCase), (float)item / 100f, token).ConfigureAwait(continueOnCapturedContext: false);
		return new CompressResult(new FileInfo(input).Length, new FileInfo(output).Length, KeptOriginal: false, HadSignatures: false);
	}

	private static async Task<A> A(string P_0, int P_1, CancellationToken P_2)
	{
		string text = Path.GetExtension(P_0).ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length != 4)
			{
				if (length == 5)
				{
					char c = text[1];
					if ((uint)c <= 106u)
					{
						if (c != 'h')
						{
							if (c == 'j' && text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cG())
							{
								goto IL_014d;
							}
						}
						else if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cH())
						{
							goto IL_014d;
						}
					}
					else if (c != 't')
					{
						if (c == 'w' && text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cg())
						{
							goto IL_014d;
						}
					}
					else if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HF())
					{
						goto IL_014d;
					}
				}
			}
			else
			{
				char c = text[1];
				if ((uint)c <= 103u)
				{
					if (c != 'b')
					{
						if (c == 'g' && text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.He())
						{
							goto IL_014d;
						}
					}
					else if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hd())
					{
						goto IL_014d;
					}
				}
				else if (c != 'j')
				{
					if (c != 'p')
					{
						if (c == 't' && text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HE())
						{
							goto IL_014d;
						}
					}
					else if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF())
					{
						goto IL_014d;
					}
				}
				else if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf())
				{
					goto IL_014d;
				}
			}
		}
		bool flag = false;
		goto IL_0153;
		IL_014d:
		flag = true;
		goto IL_0153;
		IL_0153:
		if (!flag)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_0);
		}
		OfficeException ex2 = default(OfficeException);
		try
		{
			using FileStream stream = File.OpenRead(P_0);
			using IRandomAccessStream stream2 = stream.AsRandomAccessStream();
			BitmapDecoder bitmapDecoder = await BitmapDecoder.CreateAsync(stream2).AsTask(P_2).ConfigureAwait(continueOnCapturedContext: false);
			(int Width, int Height) tuple = Scaled((int)bitmapDecoder.PixelWidth, (int)bitmapDecoder.PixelHeight, P_1);
			int item = tuple.Width;
			int item2 = tuple.Height;
			BitmapTransform bitmapTransform = new BitmapTransform
			{
				ScaledWidth = (uint)item,
				ScaledHeight = (uint)item2,
				InterpolationMode = BitmapInterpolationMode.Fant
			};
			PixelDataProvider obj = await bitmapDecoder.GetPixelDataAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Straight, bitmapTransform, ExifOrientationMode.RespectExifOrientation, ColorManagementMode.ColorManageToSRgb).AsTask(P_2).ConfigureAwait(continueOnCapturedContext: false);
			bool num = bitmapDecoder.OrientedPixelWidth != bitmapDecoder.PixelWidth;
			uint height;
			uint width;
			if (!num)
			{
				uint scaledWidth = bitmapTransform.ScaledWidth;
				uint scaledHeight = bitmapTransform.ScaledHeight;
				height = scaledHeight;
				width = scaledWidth;
			}
			else
			{
				uint scaledHeight2 = bitmapTransform.ScaledHeight;
				uint scaledHeight = bitmapTransform.ScaledWidth;
				height = scaledHeight;
				width = scaledHeight2;
			}
			double num2;
			double num3;
			if (!num)
			{
				double dpiX = bitmapDecoder.DpiX;
				double dpiY = bitmapDecoder.DpiY;
				num2 = dpiY;
				num3 = dpiX;
			}
			else
			{
				double dpiY2 = bitmapDecoder.DpiY;
				double dpiY = bitmapDecoder.DpiX;
				num2 = dpiY;
				num3 = dpiY2;
			}
			return new A(obj.DetachPixelData(), (int)width, (int)height, (num3 > 0.0) ? num3 : 96.0, (num2 > 0.0) ? num2 : 96.0);
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			ex2 = A(ex, P_0);
			return ex2 != null;
		}).Invoke())
		{
			throw ex2;
		}
	}

	private static async Task A(string P_0, A P_1, bool P_2, float P_3, CancellationToken P_4)
	{
		await using FileStream fileStream = new FileStream(P_0, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
		await d.A(fileStream, P_1.Bgra, P_1.Width, P_1.Height, P_1.DpiX, P_1.DpiY, P_2, !P_2, P_4, P_3).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static OfficeException? A(Exception P_0, string P_1)
	{
		string text = Path.GetExtension(P_1).ToLowerInvariant();
		bool flag = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cg() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cH()) ? true : false);
		bool flag2 = flag;
		if (flag2)
		{
			int hResult = P_0.HResult;
			bool flag3 = ((hResult == -2003292336 || hResult == -2003292277) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			return new OfficeException(OfficeErrorKind.EngineMissing, P_1, P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ch());
		}
		flag2 = ((P_0 is InvalidDataException || P_0 is EndOfStreamException) ? true : false);
		flag = flag2;
		if (!flag)
		{
			int hResult = P_0.HResult;
			bool flag3 = ((hResult == -2003292409 || hResult == -2003292336 || (uint)(hResult - -2003292320) <= 1u) ? true : false);
			flag = flag3;
		}
		if (flag)
		{
			return new OfficeException(OfficeErrorKind.Damaged, P_1, P_0);
		}
		return null;
	}
}

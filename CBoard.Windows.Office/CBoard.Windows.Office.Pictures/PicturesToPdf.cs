using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace CBoard.Windows.Office.Pictures;

public static class PicturesToPdf
{
	private sealed class A(XImage Image, Stream? Encoded, int Orientation, double Width, double Height) : IDisposable, IEquatable<A>
	{
		[CompilerGenerated]
		private readonly XImage m_A;

		[CompilerGenerated]
		private readonly Stream? m_A;

		[CompilerGenerated]
		private readonly int m_A;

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

		public XImage Image
		{
			[CompilerGenerated]
			get
			{
				return this.Image;
			}
			[CompilerGenerated]
			init
			{
				this.Image = xImage;
			}
		}

		public Stream? Encoded
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = stream;
			}
		}

		public int Orientation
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

		public double Width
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

		public double Height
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

		public A(XImage Image, Stream? Encoded, int Orientation, double Width, double Height)
		{
			this.m_A = Image;
			this.m_A = Encoded;
			this.m_A = Orientation;
			this.m_A = Width;
			a = Height;
			base._002Ector();
		}

		public void Dispose()
		{
			Image.Dispose();
			Encoded?.Dispose();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hf());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HG());
			P_0.Append(Image);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hg());
			P_0.Append(Encoded);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cJ());
			P_0.Append(Orientation.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Da());
			P_0.Append(Width.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cZ());
			P_0.Append(Height.ToString());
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<XImage>.Default.GetHashCode(this.Image)) * -1521134295 + EqualityComparer<Stream>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<XImage>.Default.Equals(this.Image, other.Image) && EqualityComparer<Stream>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A))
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
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out XImage P_0, out Stream? Encoded, out int P_2, out double P_3, out double P_4)
		{
			P_0 = Image;
			Encoded = this.Encoded;
			P_2 = Orientation;
			P_3 = Width;
			P_4 = Height;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<int, bool> A;

		public static Func<string, bool> A;

		internal bool A(int P_0)
		{
			bool flag;
			switch (P_0)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return !flag;
		}

		internal bool A(string P_0)
		{
			return P_0 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HH();
		}
	}

	public static async Task ConvertAsync(IReadOnlyList<string> inputs, string output, PicturesToPdfOptions? options = null, Action<double>? progress = null, CancellationToken token = default(CancellationToken))
	{
		if ((object)options == null)
		{
			options = new PicturesToPdfOptions();
		}
		if (inputs.Count == 0 || !Enum.IsDefined(options.PageSize) || !Enum.IsDefined(options.Orientation) || !Enum.IsDefined(options.Margin))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		IReadOnlyList<int> rotations = options.Rotations;
		if (rotations != null && (rotations.Count != inputs.Count || rotations.Any(delegate(int P_0)
		{
			bool flag2;
			switch (P_0)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			return !flag2;
		})))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		using PdfDocument pdfDocument = new PdfDocument();
		progress?.Invoke(0.0);
		for (int num = 0; num < inputs.Count; num++)
		{
			token.ThrowIfCancellationRequested();
			using A a = await A(inputs[num], token).ConfigureAwait(continueOnCapturedContext: false);
			int num2 = options.Rotations?[num] ?? 0;
			bool flag = ((num2 == 90 || num2 == 270) ? true : false);
			double num3 = (flag ? a.Height : a.Width);
			flag = ((num2 == 90 || num2 == 270) ? true : false);
			double num4 = (flag ? a.Width : a.Height);
			PdfPage pdfPage = pdfDocument.AddPage();
			double num5 = num3;
			double num6 = num4;
			double num7 = 0.0;
			if (options.PageSize != PicturePageSize.FitPicture)
			{
				bool num8 = options.Orientation == PictureOrientation.Landscape || (options.Orientation == PictureOrientation.Auto && num5 > num6);
				if (options.PageSize != PicturePageSize.A4)
				{
					double num9 = 792.0;
					num6 = num9;
					num5 = 612.0;
				}
				else
				{
					double num9 = 841.8897637795276;
					num6 = num9;
					num5 = 595.2755905511812;
				}
				if (num8)
				{
					double num10 = num6;
					num6 = num5;
					num5 = num10;
				}
				num7 = options.Margin switch
				{
					PictureMargin.Small => 28.34645669291339, 
					PictureMargin.Large => 56.69291338582678, 
					_ => 0.0, 
				};
			}
			pdfPage.Width = XUnit.FromPoint(num5);
			pdfPage.Height = XUnit.FromPoint(num6);
			double num11 = Math.Min((num5 - 2.0 * num7) / num3, (num6 - 2.0 * num7) / num4);
			double num12 = a.Width * num11;
			double num13 = a.Height * num11;
			using (XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage))
			{
				xGraphics.TranslateTransform(num5 / 2.0, num6 / 2.0);
				xGraphics.RotateTransform(num2);
				var (num14, num15, num16, num17, num18, num19) = a.Orientation switch
				{
					2 => (-1, 0, 0, 1, 1, 0), 
					3 => (-1, 0, 0, -1, 1, 1), 
					4 => (1, 0, 0, -1, 0, 1), 
					5 => (0, 1, 1, 0, 0, 0), 
					6 => (0, 1, -1, 0, 1, 0), 
					7 => (0, -1, -1, 0, 1, 1), 
					8 => (0, -1, 1, 0, 0, 1), 
					_ => (1, 0, 0, 1, 0, 0), 
				};
				xGraphics.MultiplyTransform(new XMatrix((double)num14 * num12, (double)num15 * num13, (double)num16 * num12, (double)num17 * num13, (0.0 - num12) / 2.0 + (double)num18 * num12, (0.0 - num13) / 2.0 + (double)num19 * num13));
				xGraphics.DrawImage(a.Image, 0.0, 0.0, 1.0, 1.0);
			}
			progress?.Invoke(((double)num + 1.0) / (double)inputs.Count);
		}
		token.ThrowIfCancellationRequested();
		pdfDocument.Save(output);
		token.ThrowIfCancellationRequested();
	}

	private static async Task<A> A(string P_0, CancellationToken P_1)
	{
		string text = Path.GetExtension(P_0).ToLowerInvariant();
		string text2 = text;
		if (text2 != null)
		{
			int length = text2.Length;
			if (length != 4)
			{
				if (length == 5)
				{
					char c = text2[1];
					if ((uint)c <= 106u)
					{
						if (c != 'h')
						{
							if (c == 'j' && text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cG())
							{
								goto IL_0159;
							}
						}
						else if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cH())
						{
							goto IL_0159;
						}
					}
					else if (c != 't')
					{
						if (c == 'w' && text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cg())
						{
							goto IL_0159;
						}
					}
					else if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HF())
					{
						goto IL_0159;
					}
				}
			}
			else
			{
				char c = text2[1];
				if ((uint)c <= 103u)
				{
					if (c != 'b')
					{
						if (c == 'g' && text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.He())
						{
							goto IL_0159;
						}
					}
					else if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hd())
					{
						goto IL_0159;
					}
				}
				else if (c != 'j')
				{
					if (c != 'p')
					{
						if (c == 't' && text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HE())
						{
							goto IL_0159;
						}
					}
					else if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF())
					{
						goto IL_0159;
					}
				}
				else if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf())
				{
					goto IL_0159;
				}
			}
		}
		bool flag = false;
		goto IL_015f;
		IL_0159:
		flag = true;
		goto IL_015f;
		IL_015f:
		if (!flag)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_0);
		}
		OfficeException ex3 = default(OfficeException);
		try
		{
			using FileStream stream = File.OpenRead(P_0);
			using IRandomAccessStream stream2 = stream.AsRandomAccessStream();
			BitmapDecoder bitmapDecoder = await BitmapDecoder.CreateAsync(stream2).AsTask(P_1).ConfigureAwait(continueOnCapturedContext: false);
			int num = await A(bitmapDecoder, P_1).ConfigureAwait(continueOnCapturedContext: false);
			bool flag2 = num >= 5 && num <= 8;
			(double, double) tuple = await A(bitmapDecoder, P_0, text, P_1).ConfigureAwait(continueOnCapturedContext: false);
			double num2 = tuple.Item1;
			double num3 = tuple.Item2;
			text2 = text;
			if ((!(text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cg()) && !(text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cH())) || 1 == 0)
			{
				try
				{
					XImage xImage = XImage.FromFile(P_0);
					double num4 = (double)(xImage.PixelWidth * 72) / num2;
					double num5 = (double)(xImage.PixelHeight * 72) / num3;
					return new A(xImage, null, num, flag2 ? num5 : num4, flag2 ? num4 : num5);
				}
				catch (Exception ex) when (((ex is InvalidOperationException || ex is NotSupportedException || ex is InvalidDataException) ? 1 : 0) != 0)
				{
				}
			}
			PixelDataProvider pixelDataProvider = await bitmapDecoder.GetPixelDataAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Straight, new BitmapTransform(), ExifOrientationMode.RespectExifOrientation, ColorManagementMode.ColorManageToSRgb).AsTask(P_1).ConfigureAwait(continueOnCapturedContext: false);
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				int orientedPixelWidth = (int)bitmapDecoder.OrientedPixelWidth;
				int orientedPixelHeight = (int)bitmapDecoder.OrientedPixelHeight;
				if (flag2)
				{
					double num6 = num3;
					num3 = num2;
					num2 = num6;
				}
				text2 = text;
				bool flag3 = ((text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cg() || text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cH()) ? true : false);
				bool flag4 = flag3;
				await d.A(memoryStream, pixelDataProvider.DetachPixelData(), orientedPixelWidth, orientedPixelHeight, num2, num3, flag4, true, P_1).ConfigureAwait(continueOnCapturedContext: false);
				memoryStream.Position = 0L;
				return new A(XImage.FromStream(memoryStream), memoryStream, 1, (double)(orientedPixelWidth * 72) / num2, (double)(orientedPixelHeight * 72) / num3);
			}
			catch
			{
				memoryStream.Dispose();
				throw;
			}
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			ex3 = PictureFiles.A(ex2, P_0);
			return ex3 != null;
		}).Invoke())
		{
			throw ex3;
		}
	}

	private static double A(double P_0)
	{
		if (!double.IsFinite(P_0) || !(P_0 > 0.0))
		{
			return 72.0;
		}
		return P_0;
	}

	private static async Task<(double x, double y)> A(BitmapDecoder P_0, string P_1, string P_2, CancellationToken P_3)
	{
		if (P_2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.He())
		{
			return (x: 72.0, y: 72.0);
		}
		if ((P_2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF() || P_2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hd()) ? true : false)
		{
			using (FileStream fileStream = File.OpenRead(P_1))
			{
				byte[] array = new byte[9];
				if (P_2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hd())
				{
					fileStream.Position = 14L;
					fileStream.ReadExactly(array.AsSpan(0, 4));
					if (BinaryPrimitives.ReadUInt32LittleEndian(array) < 40)
					{
						return (x: 72.0, y: 72.0);
					}
					fileStream.Position = 38L;
					fileStream.ReadExactly(array.AsSpan(0, 8));
					return (x: A((double)BinaryPrimitives.ReadInt32LittleEndian(array) * 0.0254), y: A((double)BinaryPrimitives.ReadInt32LittleEndian(array.AsSpan(4)) * 0.0254));
				}
				fileStream.Position = 8L;
				while (fileStream.Position < fileStream.Length)
				{
					P_3.ThrowIfCancellationRequested();
					fileStream.ReadExactly(array.AsSpan(0, 8));
					uint num = BinaryPrimitives.ReadUInt32BigEndian(array);
					if (((ReadOnlySpan<byte>)array.AsSpan(4, 4)).SequenceEqual("pHYs"u8) && num == 9)
					{
						fileStream.ReadExactly(array);
						return (array[8] == 1) ? (x: A((double)BinaryPrimitives.ReadUInt32BigEndian(array) * 0.0254), y: A((double)BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(4)) * 0.0254)) : (x: 72.0, y: 72.0);
					}
					if (((ReadOnlySpan<byte>)array.AsSpan(4, 4)).SequenceEqual("IDAT"u8))
					{
						break;
					}
					fileStream.Seek((long)num + 4L, SeekOrigin.Current);
				}
				return (x: 72.0, y: 72.0);
			}
		}
		try
		{
			BitmapPropertySet bitmapPropertySet = await P_0.BitmapProperties.GetPropertiesAsync(new B<string>(new string[5]
			{
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HI(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hi(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HH(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HJ(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hj()
			})).AsTask(P_3).ConfigureAwait(continueOnCapturedContext: false);
			bool flag = bitmapPropertySet.Keys.Any((string text) => text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HH());
			if (!flag)
			{
				BitmapTypedValue value;
				bool flag2 = bitmapPropertySet.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HH(), out value);
				if (flag2)
				{
					int num2 = Convert.ToInt32(value.Value);
					bool flag3 = (uint)(num2 - 1) <= 1u;
					flag2 = flag3;
				}
				flag = flag2;
			}
			return flag ? (x: A(P_0.DpiX), y: A(P_0.DpiY)) : (x: 72.0, y: 72.0);
		}
		catch (Exception ex) when (ex.HResult == -2003292287)
		{
			return (x: 72.0, y: 72.0);
		}
	}

	private static async Task<int> A(BitmapDecoder P_0, CancellationToken P_1)
	{
		try
		{
			BitmapTypedValue value;
			return (!(await P_0.BitmapProperties.GetPropertiesAsync(new b<string>(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hh())).AsTask(P_1).ConfigureAwait(continueOnCapturedContext: false)).TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hh(), out value)) ? 1 : Convert.ToInt32(value.Value);
		}
		catch (Exception ex) when (ex.HResult == -2003292287)
		{
			return 1;
		}
	}
}

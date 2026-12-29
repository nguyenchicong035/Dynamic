using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Share;
using CBoard.Windows.Office.Pdf;

namespace A
{
	internal sealed class Q(byte[] Bytes, string ContentType) : IEquatable<Q>
	{
		[CompilerGenerated]
		private readonly byte[] m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Q);
			}
		}

		public byte[] Bytes
		{
			[CompilerGenerated]
			get
			{
				return this.Bytes;
			}
			[CompilerGenerated]
			init
			{
				this.Bytes = array;
			}
		}

		public string ContentType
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

		public Q(byte[] Bytes, string ContentType)
		{
			this.m_A = Bytes;
			this.m_A = ContentType;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dt());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dQ());
			P_0.Append(Bytes);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dU());
			P_0.Append((object?)ContentType);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Q? P_0, Q? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Q? P_0, Q? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Bytes)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Q);
		}

		[CompilerGenerated]
		public bool Equals(Q? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(this.Bytes, other.Bytes))
				{
					return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Q A()
		{
			return new Q(this);
		}

		[CompilerGenerated]
		private Q(Q original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out byte[] P_0, out string P_1)
		{
			P_0 = Bytes;
			P_1 = ContentType;
		}
	}
	internal static class q
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct A
		{
			public int A;
		}

		public const int A = 3840;

		private const int m_a = 85;

		private const long m_A = 200000000L;

		private const long m_a = 268435456L;

		private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EC(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ec(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ed(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ee(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ef(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EG(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eg(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EH(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eh(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EI()
		};

		public static bool A(string P_0)
		{
			return q.m_A.Contains(Path.GetExtension(P_0));
		}

		public static (Q? Image, UploadFailure Failure) a(string P_0)
		{
			return A(P_0, e.ImageBytes, 3840);
		}

		internal static (Q? Image, UploadFailure Failure) A(string P_0, int P_1, int P_2)
		{
			byte[] array;
			try
			{
				if (new FileInfo(P_0).Length > 268435456)
				{
					return (Image: null, Failure: UploadFailure.TooLarge);
				}
				array = File.ReadAllBytes(P_0);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is ArgumentException || ex is NotSupportedException) ? 1 : 0) != 0)
			{
				return (Image: null, Failure: UploadFailure.Unreadable);
			}
			string text = A(array);
			if (text != null && array.Length <= P_1)
			{
				return (Image: new Q(array, text), Failure: UploadFailure.None);
			}
			if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.du())
			{
				return (Image: null, Failure: UploadFailure.TooLarge);
			}
			try
			{
				BitmapFrame bitmapFrame = BitmapDecoder.Create(new MemoryStream(array), BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0];
				if ((long)bitmapFrame.PixelWidth * (long)bitmapFrame.PixelHeight > 200000000)
				{
					return (Image: null, Failure: UploadFailure.TooLarge);
				}
				return A(A(bitmapFrame), text == null && !B(array), P_1, P_2);
			}
			catch (OutOfMemoryException)
			{
				return (Image: null, Failure: UploadFailure.TooLarge);
			}
			catch (Exception ex3) when (((ex3 is NotSupportedException || ex3 is FileFormatException || ex3 is InvalidOperationException || ex3 is ArgumentException || ex3 is IOException || ex3 is COMException) ? 1 : 0) != 0)
			{
				return (Image: null, Failure: UploadFailure.Unreadable);
			}
		}

		public static (BitmapSource? Picture, bool NeedsHeif) B(string P_0)
		{
			byte[] array;
			try
			{
				if (new FileInfo(P_0).Length > 268435456)
				{
					return (Picture: null, NeedsHeif: false);
				}
				array = File.ReadAllBytes(P_0);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is ArgumentException || ex is NotSupportedException) ? 1 : 0) != 0)
			{
				return (Picture: null, NeedsHeif: false);
			}
			try
			{
				BitmapFrame bitmapFrame = BitmapDecoder.Create(new MemoryStream(array), BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0];
				if ((long)bitmapFrame.PixelWidth * (long)bitmapFrame.PixelHeight > 200000000)
				{
					return (Picture: null, NeedsHeif: false);
				}
				BitmapSource bitmapSource = A(bitmapFrame);
				int num = (bitmapSource.PixelWidth * bitmapSource.Format.BitsPerPixel + 7) / 8;
				byte[] pixels = new byte[(long)num * (long)bitmapSource.PixelHeight];
				bitmapSource.CopyPixels(pixels, num, 0);
				BitmapSource bitmapSource2 = BitmapSource.Create(bitmapSource.PixelWidth, bitmapSource.PixelHeight, 96.0, 96.0, bitmapSource.Format, bitmapSource.Palette, pixels, num);
				bitmapSource2.Freeze();
				return (Picture: bitmapSource2, NeedsHeif: false);
			}
			catch (OutOfMemoryException)
			{
				return (Picture: null, NeedsHeif: false);
			}
			catch (Exception ex3) when (((ex3 is NotSupportedException || ex3 is FileFormatException || ex3 is InvalidOperationException || ex3 is ArgumentException || ex3 is IOException || ex3 is COMException) ? 1 : 0) != 0)
			{
				return (Picture: null, NeedsHeif: B(array));
			}
		}

		public static (Q? Image, UploadFailure Failure) A(BitmapSource P_0)
		{
			try
			{
				return A(P_0, true, e.ImageBytes, 3840);
			}
			catch (OutOfMemoryException)
			{
				return (Image: null, Failure: UploadFailure.TooLarge);
			}
		}

		private static (Q? Image, UploadFailure Failure) A(BitmapSource P_0, bool P_1, int P_2, int P_3)
		{
			A a2 = default(A);
			a2.A = P_2;
			if (P_1)
			{
				byte[] array = A(A(new PngBitmapEncoder(), P_0), ref a2);
				if (array != null)
				{
					return (Image: new Q(array, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dV()), Failure: UploadFailure.None);
				}
			}
			BitmapSource bitmapSource = (A(P_0.Format) ? OnWhite(P_0) : P_0);
			byte[] array2 = A(a(bitmapSource), ref a2);
			if (array2 != null)
			{
				return (Image: new Q(array2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dv()), Failure: UploadFailure.None);
			}
			int num = Math.Max(bitmapSource.PixelWidth, bitmapSource.PixelHeight);
			if (num > P_3)
			{
				double num2 = (double)P_3 / (double)num;
				byte[] array3 = A(a(new TransformedBitmap(bitmapSource, new ScaleTransform(num2, num2))), ref a2);
				if (array3 != null)
				{
					return (Image: new Q(array3, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dv()), Failure: UploadFailure.None);
				}
			}
			return (Image: null, Failure: UploadFailure.TooLarge);
		}

		private static byte[] a(BitmapSource P_0)
		{
			return A(new JpegBitmapEncoder
			{
				QualityLevel = 85
			}, P_0);
		}

		private static byte[] A(BitmapEncoder P_0, BitmapSource P_1)
		{
			P_0.Frames.Add(BitmapFrame.Create(P_1));
			using MemoryStream memoryStream = new MemoryStream();
			P_0.Save(memoryStream);
			return memoryStream.ToArray();
		}

		internal static string? A(ReadOnlySpan<byte> P_0)
		{
			if (P_0.StartsWith(new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 }))
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dV();
			}
			if (P_0.StartsWith(new byte[3] { 255, 216, 255 }))
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dv();
			}
			if (P_0.StartsWith("GIF87a"u8) || P_0.StartsWith("GIF89a"u8))
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.du();
			}
			if (P_0.Length >= 12 && P_0.StartsWith("RIFF"u8) && P_0.Slice(8, 4).SequenceEqual("WEBP"u8))
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dW();
			}
			string text = a(P_0);
			if ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dw()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dX())) || 1 == 0)
			{
				return null;
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dx();
		}

		private static string? a(ReadOnlySpan<byte> P_0)
		{
			if (P_0.Length < 12 || !P_0.Slice(4, 4).SequenceEqual("ftyp"u8))
			{
				return null;
			}
			return Encoding.ASCII.GetString(P_0.Slice(8, 4));
		}

		private static bool B(ReadOnlySpan<byte> P_0)
		{
			string text = a(P_0);
			if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dY() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dy() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dZ() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dz() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EA() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ea())
			{
				return true;
			}
			return false;
		}

		private static BitmapSource A(BitmapFrame P_0)
		{
			int num;
			try
			{
				num = ((!(P_0.Metadata is BitmapMetadata bitmapMetadata) || !(bitmapMetadata.GetQuery(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EB()) is ushort num2)) ? 1 : num2);
			}
			catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException || ex is COMException) ? 1 : 0) != 0)
			{
				num = 1;
			}
			int num3 = num switch
			{
				3 => 180, 
				6 => 90, 
				8 => 270, 
				_ => 0, 
			};
			if (num3 != 0)
			{
				return new TransformedBitmap(P_0, new RotateTransform(num3));
			}
			return P_0;
		}

		private static bool A(PixelFormat P_0)
		{
			if (!(P_0 == PixelFormats.Bgra32) && !(P_0 == PixelFormats.Pbgra32) && !(P_0 == PixelFormats.Rgba64) && !(P_0 == PixelFormats.Prgba64) && !(P_0 == PixelFormats.Rgba128Float))
			{
				return P_0 == PixelFormats.Prgba128Float;
			}
			return true;
		}

		private static BitmapSource OnWhite(BitmapSource image)
		{
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0.0);
			int num = formatConvertedBitmap.PixelWidth * 4;
			byte[] array = new byte[num * formatConvertedBitmap.PixelHeight];
			formatConvertedBitmap.CopyPixels(array, num, 0);
			for (int num2 = 0; num2 < array.Length; num2 += 4)
			{
				byte b2 = array[num2 + 3];
				for (int num3 = 0; num3 < 3; num3++)
				{
					array[num2 + num3] = (byte)((array[num2 + num3] * b2 + 255 * (255 - b2)) / 255);
				}
				array[num2 + 3] = byte.MaxValue;
			}
			BitmapSource bitmapSource = BitmapSource.Create(formatConvertedBitmap.PixelWidth, formatConvertedBitmap.PixelHeight, 96.0, 96.0, PixelFormats.Bgr32, null, array, num);
			bitmapSource.Freeze();
			return bitmapSource;
		}

		[CompilerGenerated]
		internal static byte[]? A(byte[] P_0, ref A P_1)
		{
			if (P_0.Length > P_1.A)
			{
				return null;
			}
			return P_0;
		}
	}
}
namespace a
{
	internal readonly struct Q : IEquatable<Q>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly double m_A;

		public int Page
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

		public double Dpi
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

		public Q(int Page, double Dpi)
		{
			this.m_A = Page;
			this.m_A = Dpi;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aay());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaZ());
			P_0.Append(Page.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaz());
			P_0.Append(Dpi.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Q P_0, Q P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Q P_0, Q P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Q)
			{
				return Equals((Q)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Q other)
		{
			if (EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<double>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out int P_0, out double P_1)
		{
			P_0 = Page;
			P_1 = Dpi;
		}
	}
	internal sealed class q(Func<int, double, CancellationToken, RenderedPage> render, long pixelBudget = 16000000L)
	{
		[CompilerGenerated]
		private sealed class A
		{
			public CancellationToken A;

			public q A;

			public Q A;

			internal BitmapSource A()
			{
				this.A.ThrowIfCancellationRequested();
				RenderedPage renderedPage = this.A.render(this.A.Page, this.A.Dpi, this.A);
				this.A.ThrowIfCancellationRequested();
				for (int num = 0; num < renderedPage.Bgra.Length; num += 4)
				{
					if (renderedPage.Bgra[num] == byte.MaxValue && renderedPage.Bgra[num + 1] == byte.MaxValue && renderedPage.Bgra[num + 2] == byte.MaxValue)
					{
						renderedPage.Bgra[num + 3] = 0;
					}
				}
				BitmapSource bitmapSource = BitmapSource.Create(renderedPage.Width, renderedPage.Height, 96.0, 96.0, PixelFormats.Bgra32, null, renderedPage.Bgra, renderedPage.Stride);
				bitmapSource.Freeze();
				return bitmapSource;
			}
		}

		[CompilerGenerated]
		private Func<int, double, CancellationToken, RenderedPage> m_A = render;

		[CompilerGenerated]
		private long m_A = pixelBudget;

		internal const long a = 12000000L;

		private readonly SemaphoreSlim m_A = new SemaphoreSlim(1);

		private readonly Dictionary<Q, (BitmapSource Bitmap, LinkedListNode<Q> Node)> m_A = new Dictionary<Q, (BitmapSource, LinkedListNode<Q>)>();

		private readonly LinkedList<Q> m_A = new LinkedList<Q>();

		[CompilerGenerated]
		private long B;

		internal long Pixels
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			private set
			{
				B = num;
			}
		}

		internal int Count => this.m_A.Count;

		internal static Q A(int P_0, SizeF P_1, double P_2)
		{
			double val = 72.0 * Math.Sqrt(12000000.0 / ((double)P_1.Width * (double)P_1.Height));
			double num = Math.Min(P_2, val);
			return new Q(P_0, (num < 0.1) ? num : (Math.Floor(num * 10.0) / 10.0));
		}

		internal async Task<BitmapSource> A(Q P_0, CancellationToken P_1)
		{
			await this.m_A.WaitAsync(P_1).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				P_1.ThrowIfCancellationRequested();
				if (this.m_A.TryGetValue(P_0, out (BitmapSource, LinkedListNode<Q>) value))
				{
					this.m_A.Remove(value.Item2);
					this.m_A.AddLast(value.Item2);
					return value.Item1;
				}
				BitmapSource bitmapSource = await Task.Run(delegate
				{
					P_1.ThrowIfCancellationRequested();
					RenderedPage renderedPage = this.render(P_0.Page, P_0.Dpi, P_1);
					P_1.ThrowIfCancellationRequested();
					for (int num2 = 0; num2 < renderedPage.Bgra.Length; num2 += 4)
					{
						if (renderedPage.Bgra[num2] == byte.MaxValue && renderedPage.Bgra[num2 + 1] == byte.MaxValue && renderedPage.Bgra[num2 + 2] == byte.MaxValue)
						{
							renderedPage.Bgra[num2 + 3] = 0;
						}
					}
					BitmapSource bitmapSource2 = BitmapSource.Create(renderedPage.Width, renderedPage.Height, 96.0, 96.0, PixelFormats.Bgra32, null, renderedPage.Bgra, renderedPage.Stride);
					bitmapSource2.Freeze();
					return bitmapSource2;
				}, P_1).ConfigureAwait(continueOnCapturedContext: false);
				P_1.ThrowIfCancellationRequested();
				long num = (long)bitmapSource.PixelWidth * (long)bitmapSource.PixelHeight;
				while (true)
				{
					LinkedListNode<Q> first = this.m_A.First;
					if (first == null || Pixels + num <= this.pixelBudget)
					{
						break;
					}
					BitmapSource item = this.m_A[first.Value].Bitmap;
					Pixels -= (long)item.PixelWidth * (long)item.PixelHeight;
					this.m_A.Remove(first.Value);
					this.m_A.RemoveFirst();
				}
				if (num <= this.pixelBudget)
				{
					this.m_A.Add(P_0, (bitmapSource, this.m_A.AddLast(P_0)));
					Pixels += num;
				}
				return bitmapSource;
			}
			finally
			{
				this.m_A.Release();
			}
		}
	}
}

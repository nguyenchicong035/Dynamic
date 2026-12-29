using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace C;

internal static class T
{
	public enum AvatarTrouble
	{
		None,
		Unreadable,
		Moving,
		NeedsHeif
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<Color, bool> A;

		internal bool A(Color P_0)
		{
			return P_0.A < byte.MaxValue;
		}
	}

	public const int A = 10485760;

	public const int a = 168;

	public const int B = 256;

	public const int b = 65536;

	public static bool A(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length >= 3 && P_0[0] == byte.MaxValue && P_0[1] == 216 && P_0[2] == byte.MaxValue)
		{
			return true;
		}
		if (P_0.Length >= 8 && P_0[0] == 137 && A(P_0, 1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOM()))
		{
			uint num2;
			for (int num = 8; num + 8 <= P_0.Length; num += (int)(12 + num2))
			{
				num2 = (uint)((P_0[num] << 24) | (P_0[num + 1] << 16) | (P_0[num + 2] << 8) | P_0[num + 3]);
				if (A(P_0, num + 4, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOm()))
				{
					return false;
				}
				if (A(P_0, num + 4, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aON()) || num2 > int.MaxValue - num - 12)
				{
					break;
				}
			}
			return true;
		}
		if (A(P_0, 0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOn()) && A(P_0, 8, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOO()))
		{
			if (A(P_0, 12, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOo()) && P_0.Length > 20)
			{
				return (P_0[20] & 2) == 0;
			}
			return true;
		}
		if (A(P_0, 4, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOP()))
		{
			if (!A(P_0, 8, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dY()) && !A(P_0, 8, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dy()) && !A(P_0, 8, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOp()) && !A(P_0, 8, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOQ()))
			{
				return A(P_0, 8, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EA());
			}
			return true;
		}
		return false;
	}

	public static BitmapSource? A(byte[] P_0, int? P_1 = null)
	{
		int num = a(P_0);
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			switch (P_1)
			{
			case 5:
			case 6:
			case 7:
			case 8:
			{
				int decodePixelHeight;
				bitmapImage.DecodePixelHeight = decodePixelHeight;
				break;
			}
			default:
				if (P_1.HasValue)
				{
					int valueOrDefault = P_1.GetValueOrDefault();
					bitmapImage.DecodePixelWidth = valueOrDefault;
				}
				break;
			}
			bitmapImage.StreamSource = new MemoryStream(P_0, writable: false);
			bitmapImage.EndInit();
			BitmapSource bitmapSource = A(bitmapImage, num);
			if (P_1.HasValue)
			{
				bitmapSource = new WriteableBitmap(bitmapSource);
			}
			bitmapSource.Freeze();
			return bitmapSource;
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is FileFormatException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public static byte[]? A(BitmapSource? P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		double num = 168.0 / (double)Math.Min(P_0.PixelWidth, P_0.PixelHeight);
		BitmapSource source = ((num < 1.0) ? new TransformedBitmap(P_0, new ScaleTransform(num, num)) : P_0);
		int[] array = new int[2] { 70, 45 };
		foreach (int qualityLevel in array)
		{
			JpegBitmapEncoder jpegBitmapEncoder = new JpegBitmapEncoder
			{
				QualityLevel = qualityLevel
			};
			jpegBitmapEncoder.Frames.Add(BitmapFrame.Create(source));
			using MemoryStream memoryStream = new MemoryStream();
			jpegBitmapEncoder.Save(memoryStream);
			if (memoryStream.Length <= 32768)
			{
				return memoryStream.ToArray();
			}
		}
		return null;
	}

	public static void A()
	{
		try
		{
			Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOq())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
	}

	public static (BitmapSource? Picture, AvatarTrouble Trouble) A(byte[] P_0)
	{
		if (!A((ReadOnlySpan<byte>)P_0))
		{
			return (Picture: null, Trouble: (!a((ReadOnlySpan<byte>)P_0)) ? AvatarTrouble.Unreadable : AvatarTrouble.Moving);
		}
		BitmapSource bitmapSource = A(P_0, null);
		if (bitmapSource == null)
		{
			return (Picture: null, Trouble: (!((ReadOnlySpan<byte>)P_0.AsSpan(4)).StartsWith("ftyp"u8)) ? AvatarTrouble.Unreadable : AvatarTrouble.NeedsHeif);
		}
		return (Picture: bitmapSource, Trouble: AvatarTrouble.None);
	}

	private static bool a(ReadOnlySpan<byte> P_0)
	{
		if (!P_0.StartsWith("GIF8"u8) && (P_0.Length < 1 || P_0[0] != 137 || !P_0.Slice(1).StartsWith("PNG"u8)) && (!P_0.StartsWith("RIFF"u8) || P_0.Length <= 12 || !P_0.Slice(8).StartsWith("WEBP"u8)))
		{
			if (P_0.Length > 12)
			{
				return P_0.Slice(4).StartsWith("ftyp"u8);
			}
			return false;
		}
		return true;
	}

	public static bool B(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length < 1 || P_0[0] != 137 || !P_0.Slice(1).StartsWith("PNG"u8))
		{
			if (P_0.StartsWith("RIFF"u8) && P_0.Length > 12)
			{
				return P_0.Slice(8).StartsWith("WEBP"u8);
			}
			return false;
		}
		return true;
	}

	public static bool a(BitmapSource P_0)
	{
		if (!(P_0.Format == PixelFormats.Bgra32) && !(P_0.Format == PixelFormats.Pbgra32) && !(P_0.Format == PixelFormats.Rgba64) && !(P_0.Format == PixelFormats.Prgba64) && !(P_0.Format == PixelFormats.Rgba128Float) && !(P_0.Format == PixelFormats.Prgba128Float))
		{
			return P_0.Palette?.Colors.Any((Color color) => color.A < byte.MaxValue) ?? false;
		}
		return true;
	}

	public static byte[]? A(BitmapSource P_0, r P_1, bool P_2)
	{
		try
		{
			return a(P_0, P_1, P_2);
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is FileFormatException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static byte[]? a(BitmapSource P_0, r P_1, bool P_2)
	{
		BitmapSource source = ((P_1.Turn % 4 == 0) ? P_0 : new TransformedBitmap(P_0, new RotateTransform(P_1.Turn % 4 * 90)));
		(int X, int Y, int Side) tuple = P_1.A(P_0.PixelWidth, P_0.PixelHeight);
		int item = tuple.X;
		int item2 = tuple.Y;
		int item3 = tuple.Side;
		BitmapSource source2 = new CroppedBitmap(source, new Int32Rect(item, item2, item3, item3));
		if (item3 > 256)
		{
			source2 = new TransformedBitmap(source2, new ScaleTransform(256.0 / (double)item3, 256.0 / (double)item3));
		}
		BitmapEncoder[] array = ((!P_2) ? Array.Empty<BitmapEncoder>() : new BitmapEncoder[1]
		{
			new PngBitmapEncoder()
		});
		int num = 0;
		BitmapEncoder[] array2 = new BitmapEncoder[3 + array.Length];
		ReadOnlySpan<BitmapEncoder> readOnlySpan = new ReadOnlySpan<BitmapEncoder>(array);
		readOnlySpan.CopyTo(new Span<BitmapEncoder>(array2).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		array2[num] = new JpegBitmapEncoder
		{
			QualityLevel = 88
		};
		num++;
		array2[num] = new JpegBitmapEncoder
		{
			QualityLevel = 75
		};
		num++;
		array2[num] = new JpegBitmapEncoder
		{
			QualityLevel = 60
		};
		array2 = array2;
		foreach (BitmapEncoder bitmapEncoder in array2)
		{
			bitmapEncoder.Frames.Add(BitmapFrame.Create(source2));
			using MemoryStream memoryStream = new MemoryStream();
			bitmapEncoder.Save(memoryStream);
			if (memoryStream.Length <= 65536)
			{
				return memoryStream.ToArray();
			}
		}
		return null;
	}

	private static int a(byte[] P_0)
	{
		if (P_0 == null || P_0.Length < 3 || P_0[0] != byte.MaxValue || P_0[1] != 216 || P_0[2] != byte.MaxValue)
		{
			return 1;
		}
		try
		{
			return A(BitmapFrame.Create(new MemoryStream(P_0, writable: false), BitmapCreateOptions.DelayCreation, BitmapCacheOption.None));
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is FileFormatException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException) ? 1 : 0) != 0)
		{
			return 1;
		}
	}

	internal static int A(BitmapFrame P_0)
	{
		try
		{
			return (!(P_0.Metadata is BitmapMetadata bitmapMetadata) || !bitmapMetadata.ContainsQuery(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOR()) || !(bitmapMetadata.GetQuery(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOR()) is ushort num)) ? 1 : num;
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException || ex is COMException) ? 1 : 0) != 0)
		{
			return 1;
		}
	}

	internal static BitmapSource A(BitmapSource P_0, int P_1)
	{
		var (flag, num) = P_1 switch
		{
			2 => (true, 0), 
			3 => (false, 180), 
			4 => (true, 180), 
			5 => (true, 270), 
			6 => (false, 90), 
			7 => (true, 90), 
			8 => (false, 270), 
			_ => (false, 0), 
		};
		if (!flag && num == 0)
		{
			return P_0;
		}
		TransformGroup transformGroup = new TransformGroup();
		if (flag)
		{
			transformGroup.Children.Add(new ScaleTransform(-1.0, 1.0));
		}
		if (num != 0)
		{
			transformGroup.Children.Add(new RotateTransform(num));
		}
		return new TransformedBitmap(P_0, transformGroup);
	}

	public static byte[]? B(byte[] P_0)
	{
		if (P_0.Length <= 10485760)
		{
			return P_0;
		}
		BitmapSource bitmapSource = A(P_0, null);
		if (bitmapSource == null)
		{
			return null;
		}
		double num = 1.0;
		int num2 = 92;
		for (int num3 = 0; num3 < 12; num3++)
		{
			BitmapSource source = ((num < 1.0) ? new TransformedBitmap(bitmapSource, new ScaleTransform(num, num)) : bitmapSource);
			JpegBitmapEncoder jpegBitmapEncoder = new JpegBitmapEncoder
			{
				QualityLevel = num2
			};
			jpegBitmapEncoder.Frames.Add(BitmapFrame.Create(source));
			using MemoryStream memoryStream = new MemoryStream();
			jpegBitmapEncoder.Save(memoryStream);
			if (memoryStream.Length <= 10485760)
			{
				return memoryStream.ToArray();
			}
			if (num2 > 76)
			{
				num2 -= 8;
			}
			else
			{
				num *= 0.85;
			}
		}
		return null;
	}

	[CompilerGenerated]
	internal static bool A(ReadOnlySpan<byte> P_0, int P_1, string text)
	{
		if (P_0.Length < P_1 + text.Length)
		{
			return false;
		}
		for (int num = 0; num < text.Length; num++)
		{
			if (P_0[P_1 + num] != text[num])
			{
				return false;
			}
		}
		return true;
	}
}
internal sealed class t(bool QuickTime, double Seconds, string Codec, int Width, int Height, int Rotation) : IEquatable<t>
{
	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly double m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly int B;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(t);
		}
	}

	public bool QuickTime
	{
		[CompilerGenerated]
		get
		{
			return this.QuickTime;
		}
		[CompilerGenerated]
		init
		{
			this.QuickTime = flag;
		}
	}

	public double Seconds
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

	public string Codec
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
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = num;
		}
	}

	public int Rotation
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = num;
		}
	}

	public string Label => (QuickTime ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOS() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOr()) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + ((Codec == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dZ()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOT() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOs());

	public t(bool QuickTime, double Seconds, string Codec, int Width, int Height, int Rotation)
	{
		this.m_A = QuickTime;
		this.m_A = Seconds;
		this.m_A = Codec;
		this.m_A = Width;
		a = Height;
		B = Rotation;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOt());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOU());
		P_0.Append(QuickTime.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afw());
		P_0.Append(Seconds.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOu());
		P_0.Append((object?)Codec);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adA());
		P_0.Append(Width.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ada());
		P_0.Append(Height.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOV());
		P_0.Append(Rotation.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eL());
		P_0.Append((object?)Label);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(t? P_0, t? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(t? P_0, t? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.QuickTime)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(B);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as t);
	}

	[CompilerGenerated]
	public bool Equals(t? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.QuickTime, other.QuickTime) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a))
			{
				return EqualityComparer<int>.Default.Equals(B, other.B);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public t A()
	{
		return new t(this);
	}

	[CompilerGenerated]
	private t(t original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
	}

	[CompilerGenerated]
	public void A(out bool P_0, out double P_1, out string P_2, out int P_3, out int P_4, out int P_5)
	{
		P_0 = QuickTime;
		P_1 = Seconds;
		P_2 = Codec;
		P_3 = Width;
		P_4 = Height;
		P_5 = Rotation;
	}
}

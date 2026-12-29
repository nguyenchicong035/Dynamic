using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Friends;
using Windows.Graphics.Imaging;
using Windows.Media.Editing;
using Windows.Media.MediaProperties;
using Windows.Media.Transcoding;
using Windows.Storage;
using c;

namespace C;

internal static class U
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct A
	{
		public byte[] A;
	}

	[CompilerGenerated]
	private sealed class a
	{
		public IProgress<double> A;

		internal void A(double P_0)
		{
			this.A?.Report(P_0 / 100.0);
		}
	}

	public const long A = 52428800L;

	public const double A = 40.0;

	private const int m_A = 8388608;

	private static readonly Dictionary<string, string> m_A = new Dictionary<string, string>
	{
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoB()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aob(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoC()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aob(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoc()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dZ(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoD()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dZ(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aod()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dZ(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoE()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dZ()
	};

	public static bool A(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length >= 12 && P_0.Slice(4, 4).SequenceEqual("ftyp"u8))
		{
			return !global::C.T.A(P_0);
		}
		return false;
	}

	public static VideoCheck A(t? P_0, long P_1)
	{
		if ((object)P_0 != null)
		{
			if (!(P_0.Seconds > 40.5))
			{
				if (P_1 <= 52428800)
				{
					return VideoCheck.Ok;
				}
				return VideoCheck.Compress;
			}
			return VideoCheck.TooLong;
		}
		return VideoCheck.Bad;
	}

	public static t? A(Stream P_0)
	{
		try
		{
			long length = P_0.Length;
			byte[] array = A(P_0, 0L, 16);
			if (array.Length < 12 || !((ReadOnlySpan<byte>)array.AsSpan(4, 4)).SequenceEqual("ftyp"u8))
			{
				return null;
			}
			byte[] array2 = null;
			(string, long, long) valueOrDefault;
			for (long num = 0L; num < length; num += valueOrDefault.Item3)
			{
				if (array2 != null)
				{
					break;
				}
				(string, long, long)? tuple = A(A(P_0, num, 16), 0, length - num);
				if (tuple.HasValue)
				{
					valueOrDefault = tuple.GetValueOrDefault();
					if (valueOrDefault.Item1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOv())
					{
						array2 = ((valueOrDefault.Item3 - valueOrDefault.Item2 > 8388608) ? null : A(P_0, num + valueOrDefault.Item2, (int)(valueOrDefault.Item3 - valueOrDefault.Item2)));
						if (array2 == null)
						{
							return null;
						}
					}
					continue;
				}
				return null;
			}
			return (array2 == null) ? null : A(array2, a(array, 8) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOW());
		}
		catch (IOException)
		{
			return null;
		}
	}

	private static t? A(byte[] P_0, bool P_1)
	{
		(int, int)? tuple = A(P_0, 0, P_0.Length, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOw());
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item2 - valueOrDefault.Item1 >= 32)
			{
				bool flag = P_0[valueOrDefault.Item1] == 1;
				uint num = A(P_0, valueOrDefault.Item1 + (flag ? 20 : 12));
				double num2 = (flag ? ((double)A(P_0, valueOrDefault.Item1 + 24) * 4294967296.0 + (double)A(P_0, valueOrDefault.Item1 + 28)) : ((double)A(P_0, valueOrDefault.Item1 + 16)));
				if (num == 0)
				{
					return null;
				}
				int num3 = 0;
				while (num3 < P_0.Length)
				{
					(string, long, long)? tuple2 = A(P_0, num3, P_0.Length);
					(string, long, long) valueOrDefault2;
					(int, int)? obj;
					if (tuple2.HasValue)
					{
						valueOrDefault2 = tuple2.GetValueOrDefault();
						num3 = (int)valueOrDefault2.Item3;
						if (valueOrDefault2.Item1 != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOX())
						{
							continue;
						}
						tuple = A(P_0, (int)valueOrDefault2.Item2, (int)valueOrDefault2.Item3, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOx());
						if (!tuple.HasValue)
						{
							continue;
						}
						(int, int) valueOrDefault3 = tuple.GetValueOrDefault();
						tuple = A(P_0, valueOrDefault3.Item1, valueOrDefault3.Item2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOY());
						if (!tuple.HasValue)
						{
							continue;
						}
						(int, int) valueOrDefault4 = tuple.GetValueOrDefault();
						if (valueOrDefault4.Item2 - valueOrDefault4.Item1 < 12 || a(P_0, valueOrDefault4.Item1 + 8) != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOy())
						{
							continue;
						}
						tuple = A(P_0, valueOrDefault3.Item1, valueOrDefault3.Item2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOZ());
						if (tuple.HasValue)
						{
							(int, int) valueOrDefault5 = tuple.GetValueOrDefault();
							tuple = A(P_0, valueOrDefault5.Item1, valueOrDefault5.Item2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOz());
							if (tuple.HasValue)
							{
								(int, int) valueOrDefault6 = tuple.GetValueOrDefault();
								obj = A(P_0, valueOrDefault6.Item1, valueOrDefault6.Item2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoA());
								goto IL_0204;
							}
						}
						obj = null;
						goto IL_0204;
					}
					return null;
					IL_0204:
					(int, int)? tuple3 = obj;
					if (tuple3.HasValue)
					{
						(int, int) valueOrDefault7 = tuple3.GetValueOrDefault();
						if (valueOrDefault7.Item2 - valueOrDefault7.Item1 >= 16 && U.m_A.TryGetValue(a(P_0, valueOrDefault7.Item1 + 12), out string value))
						{
							tuple = A(P_0, (int)valueOrDefault2.Item2, (int)valueOrDefault2.Item3, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoa());
							int width;
							int height;
							int rotation;
							if (tuple.HasValue)
							{
								(int, int) valueOrDefault8 = tuple.GetValueOrDefault();
								(width, height, rotation) = A(P_0, valueOrDefault8);
							}
							else
							{
								width = 0;
								height = 0;
								rotation = 0;
							}
							return new t(P_1, num2 / (double)num, value, width, height, rotation);
						}
					}
					return null;
				}
				return null;
			}
		}
		return null;
	}

	private static (int Width, int Height, int Rotation) A(byte[] b, (int Start, int End) tkhd)
	{
		A a2 = default(A);
		a2.A = b;
		int num = tkhd.Start + ((a2.A[tkhd.Start] == 1) ? 52 : 40);
		if (num + 44 > tkhd.End)
		{
			return (Width: 0, Height: 0, Rotation: 0);
		}
		int num2 = A(num, ref a2);
		int num3 = A(num + 4, ref a2);
		int num4 = A(num + 12, ref a2);
		int num5 = num3;
		int num6 = num2;
		int item = ((num6 == 0 && num5 > 0 && num4 < 0) ? 90 : ((num6 < 0 && num5 == 0) ? 180 : ((num6 == 0 && num5 < 0 && num4 > 0) ? 270 : 0)));
		return (Width: (int)(A(a2.A, num + 36) >> 16), Height: (int)(A(a2.A, num + 40) >> 16), Rotation: item);
	}

	public static async Task<bool> A(string P_0, string P_1, t P_2, IProgress<double>? progress, CancellationToken P_4)
	{
		try
		{
			StorageFile source = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(P_0));
			Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(P_1)));
			File.WriteAllBytes(P_1, default(ReadOnlySpan<byte>));
			StorageFile destination = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(P_1));
			MediaEncodingProfile mediaEncodingProfile = MediaEncodingProfile.CreateMp4(VideoEncodingQuality.HD720p);
			if (P_2.Width > 0 && P_2.Height > 0)
			{
				double num = 720.0 / (double)Math.Min(P_2.Width, P_2.Height);
				mediaEncodingProfile.Video.Width = (uint)Math.Min(P_2.Width, A((double)P_2.Width * num));
				mediaEncodingProfile.Video.Height = (uint)Math.Min(P_2.Height, A((double)P_2.Height * num));
			}
			PrepareTranscodeResult prepareTranscodeResult = await new MediaTranscoder
			{
				HardwareAccelerationEnabled = true
			}.PrepareFileTranscodeAsync(source, destination, mediaEncodingProfile);
			if (!prepareTranscodeResult.CanTranscode)
			{
				return false;
			}
			await prepareTranscodeResult.TranscodeAsync().AsTask(P_4, new Progress<double>(delegate(double num2)
			{
				progress?.Report(num2 / 100.0);
			}));
			return true;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is COMException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	public static async Task<BitmapSource?> A(string P_0, int P_1)
	{
		_ = 2;
		try
		{
			MediaComposition mediaComposition = new MediaComposition();
			IList<MediaClip> clips = mediaComposition.Clips;
			clips.Add(await MediaClip.CreateFromFileAsync(await StorageFile.GetFileFromPathAsync(Path.GetFullPath(P_0))));
			using ImageStream windowsruntimeStream = await mediaComposition.GetThumbnailAsync(TimeSpan.Zero, 0, P_1, VideoFramePrecision.NearestFrame);
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.StreamSource = windowsruntimeStream.AsStreamForRead();
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is COMException || ex is InvalidOperationException || ex is NotSupportedException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static int A(double P_0)
	{
		return (int)Math.Round(P_0 / 2.0) * 2;
	}

	private static byte[] A(Stream P_0, long P_1, int P_2)
	{
		P_0.Position = P_1;
		byte[] array = new byte[(int)Math.Max(0L, Math.Min(P_2, P_0.Length - P_1))];
		P_0.ReadExactly(array);
		return array;
	}

	private static (string Type, long Start, long Next)? A(byte[] P_0, int P_1, long P_2)
	{
		if (P_1 + 8 > P_0.Length)
		{
			return null;
		}
		long num = A(P_0, P_1);
		int num2 = 8;
		switch (num)
		{
		case 1L:
			if (P_1 + 16 > P_0.Length)
			{
				return null;
			}
			num = (long)(((ulong)A(P_0, P_1 + 8) << 32) | A(P_0, P_1 + 12));
			num2 = 16;
			break;
		case 0L:
			num = P_2 - P_1;
			break;
		}
		if (num >= num2 && P_1 + num <= P_2)
		{
			return (a(P_0, P_1 + 4), P_1 + num2, P_1 + num);
		}
		return null;
	}

	private static (int Start, int End)? A(byte[] P_0, int P_1, int P_2, string P_3)
	{
		int num = P_1;
		while (num < P_2)
		{
			(string, long, long)? tuple = A(P_0, num, P_2);
			if (tuple.HasValue)
			{
				(string, long, long) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 == P_3)
				{
					return ((int)valueOrDefault.Item2, (int)valueOrDefault.Item3);
				}
				num = (int)valueOrDefault.Item3;
				continue;
			}
			return null;
		}
		return null;
	}

	private static uint A(byte[] P_0, int P_1)
	{
		return (uint)((P_0[P_1] << 24) | (P_0[P_1 + 1] << 16) | (P_0[P_1 + 2] << 8) | P_0[P_1 + 3]);
	}

	private static string a(byte[] P_0, int P_1)
	{
		return Encoding.ASCII.GetString(P_0, P_1, 4);
	}

	[CompilerGenerated]
	internal static int A(int P_0, ref A P_1)
	{
		return (int)A(P_1.A, P_0);
	}
}
internal static class u
{
	public const long A = 33554432L;

	private const int m_A = 640;

	private const int m_a = 15;

	public static string A(v P_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (P_0.HasText)
		{
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoe()).Append(a(P_0.Text)).Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoF());
		}
		foreach (V item3 in B(P_0))
		{
			(int Width, int Height) tuple = A(item3);
			int item = tuple.Width;
			int item2 = tuple.Height;
			StringBuilder stringBuilder2 = stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aof()).Append(Convert.ToBase64String(item3.Png));
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2, invariantCulture);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoG());
			handler.AppendFormatted(item);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aog());
			handler.AppendFormatted(item2);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoH());
			stringBuilder2.Append(invariantCulture, ref handler);
		}
		foreach (string file in P_0.Files)
		{
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoh()).Append(WebUtility.HtmlEncode(B(file))).Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoI())
				.Append(WebUtility.HtmlEncode(Path.GetFileName(file.TrimEnd('\\', '/'))))
				.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoi());
		}
		return stringBuilder.ToString();
	}

	public static string A(string P_0)
	{
		Encoding uTF = Encoding.UTF8;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoJ();
		InlineArray4<object> buffer = default(InlineArray4<object>);
		global::c.g.a<InlineArray4<object>, object>(ref buffer, 0) = 0;
		global::c.g.a<InlineArray4<object>, object>(ref buffer, 1) = 0;
		global::c.g.a<InlineArray4<object>, object>(ref buffer, 2) = 0;
		global::c.g.a<InlineArray4<object>, object>(ref buffer, 3) = 0;
		int byteCount = uTF.GetByteCount(string.Format(invariantCulture, format, global::c.g.A<InlineArray4<object>, object>(in buffer, 4)));
		int num = byteCount + Encoding.UTF8.GetByteCount(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoj());
		int num2 = num + Encoding.UTF8.GetByteCount(P_0);
		int num3 = num2 + Encoding.UTF8.GetByteCount(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoK());
		CultureInfo invariantCulture2 = CultureInfo.InvariantCulture;
		string format2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoJ();
		InlineArray4<object> buffer2 = default(InlineArray4<object>);
		global::c.g.a<InlineArray4<object>, object>(ref buffer2, 0) = byteCount;
		global::c.g.a<InlineArray4<object>, object>(ref buffer2, 1) = num3;
		global::c.g.a<InlineArray4<object>, object>(ref buffer2, 2) = num;
		global::c.g.a<InlineArray4<object>, object>(ref buffer2, 3) = num2;
		return string.Format(invariantCulture2, format2, global::c.g.A<InlineArray4<object>, object>(in buffer2, 4)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoj() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoK();
	}

	public static string a(v P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aok());
		if (P_0.HasText)
		{
			A(stringBuilder, P_0.Text);
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoL());
		}
		foreach (V item3 in B(P_0))
		{
			(int Width, int Height) tuple = A(item3);
			int item = tuple.Width;
			int item2 = tuple.Height;
			StringBuilder stringBuilder2 = stringBuilder;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2, invariantCulture);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aol());
			handler.AppendFormatted(item3.PixelWidth);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoM());
			handler.AppendFormatted(item3.PixelHeight);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aom());
			handler.AppendFormatted(item * 15);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoN());
			handler.AppendFormatted(item2 * 15);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
			stringBuilder2.Append(invariantCulture, ref handler);
			stringBuilder.Append(Convert.ToHexString(item3.Png));
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aon());
		}
		foreach (string file in P_0.Files)
		{
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoO());
			A(stringBuilder, B(file));
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoo());
			A(stringBuilder, Path.GetFileName(file.TrimEnd('\\', '/')));
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoP());
		}
		return stringBuilder.Append('}').ToString();
	}

	private static IEnumerable<V> B(v P_0)
	{
		long num = 0L;
		foreach (V image in P_0.Images)
		{
			num += image.Png.Length;
			if (num <= 33554432)
			{
				yield return image;
				continue;
			}
			yield break;
		}
	}

	private static (int Width, int Height) A(V image)
	{
		int num = Math.Max(1, image.PixelWidth);
		int num2 = Math.Max(1, image.PixelHeight);
		if (num <= 640)
		{
			return (Width: num, Height: num2);
		}
		return (Width: 640, Height: Math.Max(1, (int)Math.Round((double)num2 * (640.0 / (double)num))));
	}

	private static string a(string P_0)
	{
		return WebUtility.HtmlEncode(P_0).Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFl(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq()).Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aop(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq())
			.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoQ());
	}

	private static string B(string P_0)
	{
		try
		{
			return new Uri(P_0).AbsoluteUri;
		}
		catch (UriFormatException)
		{
			return P_0;
		}
	}

	private static void A(StringBuilder P_0, string P_1)
	{
		string text = P_1.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFl(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq()).Replace('\r', '\n');
		foreach (char c2 in text)
		{
			if (c2 < ' ')
			{
				switch (c2)
				{
				case '\n':
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoL());
					break;
				case '\t':
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoS());
					break;
				}
			}
			else if (c2 <= '~')
			{
				switch (c2)
				{
				case '\\':
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoq());
					break;
				case '{':
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoR());
					break;
				case '}':
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aor());
					break;
				default:
					P_0.Append(c2);
					break;
				}
			}
			else
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, P_0, invariantCulture);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aos());
				handler.AppendFormatted((short)c2);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aX());
				P_0.Append(invariantCulture, ref handler);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Storage;

namespace C;

internal static class W
{
	public const int A = 96;

	public const int a = 12582912;

	public static V? A(BitmapSource P_0)
	{
		try
		{
			if (P_0.PixelWidth <= 0 || P_0.PixelHeight <= 0 || (long)P_0.PixelWidth * (long)P_0.PixelHeight > 25000000)
			{
				return null;
			}
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(P_0));
			using MemoryStream memoryStream = new MemoryStream();
			pngBitmapEncoder.Save(memoryStream);
			return (memoryStream.Length > 12582912) ? null : A(memoryStream.ToArray());
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException || ex is OutOfMemoryException || ex is COMException || ex is ExternalException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public static V? A(byte[] P_0)
	{
		try
		{
			BitmapFrame bitmapFrame = BitmapDecoder.Create(new MemoryStream(P_0), BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0];
			if (bitmapFrame.CanFreeze)
			{
				bitmapFrame.Freeze();
			}
			return new V(P_0, B(bitmapFrame), bitmapFrame.PixelWidth, bitmapFrame.PixelHeight);
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException || ex is FileFormatException || ex is OutOfMemoryException || ex is COMException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public static V? A(string P_0)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(P_0);
			if (!fileInfo.Exists || fileInfo.Length > 25165824)
			{
				return null;
			}
			return A(BitmapDecoder.Create(new MemoryStream(File.ReadAllBytes(P_0)), BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0]);
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException || ex is FileFormatException || ex is UnauthorizedAccessException || ex is OutOfMemoryException || ex is COMException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public static BitmapSource? a(BitmapSource P_0)
	{
		try
		{
			if ((long)P_0.PixelWidth * (long)P_0.PixelHeight > 25000000)
			{
				return null;
			}
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(P_0, PixelFormats.Bgra32, null, 0.0);
			int num = formatConvertedBitmap.PixelWidth * 4;
			byte[] array = new byte[num * formatConvertedBitmap.PixelHeight];
			formatConvertedBitmap.CopyPixels(array, num, 0);
			bool flag = true;
			for (int num2 = 3; num2 < array.Length && flag; num2 += 4)
			{
				flag = array[num2] == 0;
			}
			if (flag)
			{
				for (int num3 = 3; num3 < array.Length; num3 += 4)
				{
					array[num3] = byte.MaxValue;
				}
			}
			BitmapSource bitmapSource = BitmapSource.Create(formatConvertedBitmap.PixelWidth, formatConvertedBitmap.PixelHeight, 96.0, 96.0, PixelFormats.Bgra32, null, array, num);
			bitmapSource.Freeze();
			return bitmapSource;
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is NotSupportedException || ex is ArgumentException || ex is ExternalException || ex is OutOfMemoryException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public static bool a(string P_0)
	{
		string text = Path.GetExtension(P_0).ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length != 4)
			{
				if (length == 5)
				{
					char c2 = text[1];
					if (c2 != 'j')
					{
						if (c2 != 't')
						{
							if (c2 == 'w' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED())
							{
								goto IL_00fa;
							}
						}
						else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eg())
						{
							goto IL_00fa;
						}
					}
					else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb())
					{
						goto IL_00fa;
					}
				}
			}
			else
			{
				char c2 = text[1];
				if ((uint)c2 <= 103u)
				{
					if (c2 != 'b')
					{
						if (c2 == 'g' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ec())
						{
							goto IL_00fa;
						}
					}
					else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EF())
					{
						goto IL_00fa;
					}
				}
				else if (c2 != 'j')
				{
					if (c2 != 'p')
					{
						if (c2 == 't' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EG())
						{
							goto IL_00fa;
						}
					}
					else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW())
					{
						goto IL_00fa;
					}
				}
				else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr())
				{
					goto IL_00fa;
				}
			}
		}
		return false;
		IL_00fa:
		return true;
	}

	public static BitmapSource a(byte[] P_0)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = new MemoryStream(P_0);
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	public static BitmapSource B(BitmapSource P_0)
	{
		double num = Math.Min(1.0, 96.0 / (double)P_0.PixelHeight);
		WriteableBitmap writeableBitmap = new WriteableBitmap(new TransformedBitmap(P_0, new ScaleTransform(num, num)));
		writeableBitmap.Freeze();
		return writeableBitmap;
	}
}
internal sealed class w
{
	private sealed class A
	{
		[CompilerGenerated]
		private int A;

		[CompilerGenerated]
		private DateTimeOffset A;

		[CompilerGenerated]
		private string? A;

		[CompilerGenerated]
		private bool A;

		[CompilerGenerated]
		private string? a;

		[CompilerGenerated]
		private string? B;

		[CompilerGenerated]
		private List<string>? A;

		[CompilerGenerated]
		private List<a>? A;

		[CompilerGenerated]
		private string? b;

		[CompilerGenerated]
		private DateTimeOffset? A;

		[JsonPropertyName("v")]
		public int Version
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = num;
			}
		}

		[JsonPropertyName("savedAt")]
		public DateTimeOffset SavedAt
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = dateTimeOffset;
			}
		}

		[JsonPropertyName("sourceApp")]
		public string? SourceApp
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = text;
			}
		}

		[JsonPropertyName("pinned")]
		public bool Pinned
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = flag;
			}
		}

		[JsonPropertyName("folderId")]
		public string? FolderId
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			set
			{
				a = text;
			}
		}

		[JsonPropertyName("text")]
		public string? Text
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			set
			{
				B = text;
			}
		}

		[JsonPropertyName("files")]
		public List<string>? Files
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = value;
			}
		}

		[JsonPropertyName("images")]
		public List<a>? Images
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = value;
			}
		}

		[JsonPropertyName("link")]
		public string? Link
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			set
			{
				b = text;
			}
		}

		[JsonPropertyName("linkExpiresAt")]
		public DateTimeOffset? LinkExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = dateTimeOffset;
			}
		}
	}

	private sealed class a
	{
		[CompilerGenerated]
		private byte[]? A;

		[CompilerGenerated]
		private int A;

		[CompilerGenerated]
		private int a;

		[JsonPropertyName("png")]
		public byte[]? Png
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = array;
			}
		}

		[JsonPropertyName("w")]
		public int Width
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = num;
			}
		}

		[JsonPropertyName("h")]
		public int Height
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			set
			{
				a = num;
			}
		}
	}

	[CompilerGenerated]
	private static class B
	{
		public static Func<char, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Func<V, a> A;

		public static Func<a, bool> A;

		public static Func<a, V> A;

		public static Func<string, bool> A;

		internal a A(V P_0)
		{
			return new a
			{
				Png = P_0.Png,
				Width = P_0.PixelWidth,
				Height = P_0.PixelHeight
			};
		}

		internal bool A(a P_0)
		{
			byte[] png = P_0.Png;
			if (png != null)
			{
				return png.Length > 0;
			}
			return false;
		}

		internal V a(a P_0)
		{
			return W.A(P_0.Png);
		}

		internal bool A(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}
	}

	[CompilerGenerated]
	private ICompanionLog m_A;

	public const string A = "bundles";

	private const string m_a = ".bundle";

	private const string m_B = "clipboard-bundle";

	private const int m_A = 1;

	private readonly object m_A;

	[CompilerGenerated]
	private readonly string m_b;

	public string Directory
	{
		[CompilerGenerated]
		get
		{
			return this.m_b;
		}
	}

	public w(string directory, ICompanionLog log)
	{
		this.m_A = log;
		this.m_A = new object();
		this.m_b = directory;
		base._002Ector();
	}

	public IReadOnlyList<x> A()
	{
		lock (this.m_A)
		{
			if (!System.IO.Directory.Exists(Directory))
			{
				return Array.Empty<x>();
			}
			List<x> list = new List<x>();
			foreach (string item in System.IO.Directory.EnumerateFiles(Directory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoX()))
			{
				try
				{
					A a2 = JsonSerializer.Deserialize<A>(DpapiProtector.Unprotect(File.ReadAllBytes(item), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aox()));
					if (a2 != null)
					{
						x x2 = A(a2, Path.GetFileNameWithoutExtension(item));
						if ((object)x2 != null)
						{
							list.Add(x2);
						}
					}
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLl(), ex);
				}
			}
			return list;
		}
	}

	public void A(x P_0)
	{
		string bundleId = P_0.BundleId;
		if (bundleId == null || !B(bundleId))
		{
			return;
		}
		byte[] bytes = DpapiProtector.Protect(JsonSerializer.SerializeToUtf8Bytes(new A
		{
			Version = 1,
			SavedAt = P_0.CopiedAt,
			SourceApp = P_0.SourceApp,
			Pinned = P_0.Pinned,
			FolderId = P_0.FolderId,
			Text = (P_0.Text ?? string.Empty),
			Files = (P_0.Files?.ToList() ?? new List<string>()),
			Images = (P_0.Images?.Select((V v2) => new a
			{
				Png = v2.Png,
				Width = v2.PixelWidth,
				Height = v2.PixelHeight
			}).ToList() ?? new List<a>()),
			Link = P_0.Link?.Url.AbsoluteUri,
			LinkExpiresAt = P_0.Link?.ExpiresAt
		}), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aox());
		lock (this.m_A)
		{
			System.IO.Directory.CreateDirectory(Directory);
			string text = a(bundleId);
			string text2 = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP();
			File.WriteAllBytes(text2, bytes);
			File.Move(text2, text, overwrite: true);
		}
	}

	public void A(string P_0)
	{
		if (!B(P_0))
		{
			return;
		}
		lock (this.m_A)
		{
			string path = a(P_0);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
	}

	private string a(string P_0)
	{
		return Path.Combine(Directory, P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoY());
	}

	private static bool B(string P_0)
	{
		if (P_0.Length == 32)
		{
			return P_0.All(Uri.IsHexDigit);
		}
		return false;
	}

	private static x? A(A P_0, string P_1)
	{
		if (!B(P_1))
		{
			return null;
		}
		List<V> list = (from a2 in (P_0.Images ?? new List<a>()).Where(delegate(a a2)
			{
				byte[] png = a2.Png;
				return png != null && png.Length > 0;
			})
			select W.A(a2.Png)).OfType<V>().ToList();
		v v2 = new v(P_0.Text ?? string.Empty, list, P_0.Files?.Where((string value) => !string.IsNullOrWhiteSpace(value)).ToList() ?? new List<string>());
		if (v2.IsEmpty)
		{
			return null;
		}
		x obj = new x
		{
			Id = 0L,
			Kind = ClipboardKind.Bundle,
			Hash = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoy() + P_1,
			CopiedAt = P_0.SavedAt,
			SourceApp = P_0.SourceApp,
			Text = v2.Text,
			Files = v2.Files,
			Images = list,
			Thumbnail = list.FirstOrDefault()?.Thumbnail,
			PixelWidth = (list.FirstOrDefault()?.PixelWidth ?? 0),
			PixelHeight = (list.FirstOrDefault()?.PixelHeight ?? 0),
			Pinned = P_0.Pinned,
			FolderId = P_0.FolderId,
			BundleId = P_1
		};
		object link;
		if (Uri.TryCreate(P_0.Link, UriKind.Absolute, out Uri result))
		{
			DateTimeOffset? linkExpiresAt = P_0.LinkExpiresAt;
			if (linkExpiresAt.HasValue)
			{
				link = new Y(ExpiresAt: linkExpiresAt.GetValueOrDefault(), Url: result);
				goto IL_01c4;
			}
		}
		link = null;
		goto IL_01c4;
		IL_01c4:
		obj.Link = (Y?)link;
		return obj;
	}
}

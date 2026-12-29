using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Storage;

public sealed class LocalFiles(string rootDirectory)
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<char, bool> A;
	}

	public const string PairingFileName = "pairing.bin";

	public const string DeviceKeyFileName = "device-key.bin";

	public const string DedupeFileName = "dedupe.json";

	public const string SettingsFileName = "settings.json";

	public const string LanPairingFileName = "lan-pairing.bin";

	public const string LanDedupeFileName = "lan-dedupe.json";

	[CompilerGenerated]
	private readonly string m_A = rootDirectory;

	[CompilerGenerated]
	private static readonly string? a = A(Environment.GetEnvironmentVariable(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aT()));

	public string RootDirectory
	{
		[CompilerGenerated]
		get
		{
			return this.rootDirectory;
		}
	}

	public static string? Profile
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
	}

	internal static string? A(string? P_0)
	{
		if (P_0 != null)
		{
			int length = P_0.Length;
			if (length > 0 && length <= 16 && P_0.All(char.IsAsciiLetterOrDigit))
			{
				return P_0.ToLowerInvariant();
			}
		}
		return null;
	}

	public static LocalFiles ForCurrentUser()
	{
		return new LocalFiles(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aR(), (Profile == null) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aS() : (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ar() + Profile)));
	}

	public string PathFor(string fileName)
	{
		return Path.Combine(RootDirectory, fileName);
	}

	public byte[]? ReadAllBytesOrNull(string fileName)
	{
		string path = PathFor(fileName);
		if (!File.Exists(path))
		{
			return null;
		}
		return File.ReadAllBytes(path);
	}

	public void WriteAllBytesAtomic(string fileName, byte[] data)
	{
		Directory.CreateDirectory(RootDirectory);
		string text = PathFor(fileName);
		string text2 = text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.@as();
		File.WriteAllBytes(text2, data);
		File.Move(text2, text, overwrite: true);
	}

	public void Delete(string fileName)
	{
		string path = PathFor(fileName);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}
}

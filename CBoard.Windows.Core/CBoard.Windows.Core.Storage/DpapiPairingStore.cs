using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Handoff;

namespace CBoard.Windows.Core.Storage;

public sealed class DpapiPairingStore(LocalFiles files, ICompanionLog log) : IPairingStore
{
	[CompilerGenerated]
	private LocalFiles A = files;

	[CompilerGenerated]
	private ICompanionLog A = log;

	private const string A = "pairing-v1";

	public PairingState? Load()
	{
		byte[] array = this.files.ReadAllBytesOrNull(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kj());
		if (array == null)
		{
			return null;
		}
		byte[] array2 = null;
		try
		{
			array2 = DpapiProtector.Unprotect(array, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KK());
			return JsonSerializer.Deserialize<PairingState>(array2);
		}
		catch (Exception ex) when (((ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
		{
			this.log.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kk(), ex);
			return null;
		}
		finally
		{
			if (array2 != null)
			{
				CryptographicOperations.ZeroMemory(array2);
			}
		}
	}

	public void Save(PairingState state)
	{
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(state);
		try
		{
			this.files.WriteAllBytesAtomic(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kj(), DpapiProtector.Protect(array, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KK()));
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public void Delete()
	{
		this.files.Delete(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kj());
	}
}

using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Diagnostics;

namespace CBoard.Windows.Core.Storage;

public sealed class DpapiDeviceKeyStore(LocalFiles files, ICompanionLog log) : IDeviceKeyStore
{
	[CompilerGenerated]
	private LocalFiles A = files;

	[CompilerGenerated]
	private ICompanionLog A = log;

	private const string A = "device-key-v1";

	public ECDiffieHellman GetOrCreate()
	{
		byte[] array = this.files.ReadAllBytesOrNull(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KL());
		if (array != null)
		{
			byte[] array2 = null;
			try
			{
				array2 = DpapiProtector.Unprotect(array, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kl());
				return P256Keys.ImportPrivateKeyPkcs8(array2);
			}
			catch (CryptographicException exception)
			{
				this.log.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KM(), exception);
			}
			finally
			{
				if (array2 != null)
				{
					CryptographicOperations.ZeroMemory(array2);
				}
			}
		}
		ECDiffieHellman eCDiffieHellman = P256Keys.Generate();
		byte[] array3 = P256Keys.ExportPrivateKeyPkcs8(eCDiffieHellman);
		try
		{
			this.files.WriteAllBytesAtomic(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KL(), DpapiProtector.Protect(array3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kl()));
			return eCDiffieHellman;
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array3);
		}
	}

	public void Delete()
	{
		this.files.Delete(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KL());
	}
}

using System;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Storage;

public static class DpapiProtector
{
	public static byte[] Protect(ReadOnlySpan<byte> data, string purpose)
	{
		return ProtectedData.Protect(data.ToArray(), A(purpose), DataProtectionScope.CurrentUser);
	}

	public static byte[] Unprotect(byte[] blob, string purpose)
	{
		return ProtectedData.Unprotect(blob, A(purpose), DataProtectionScope.CurrentUser);
	}

	private static byte[] A(string P_0)
	{
		return Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aq() + P_0);
	}
}

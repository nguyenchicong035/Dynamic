using System;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Lan;

public static class LanCrypto
{
	public static byte[] DeriveAuthKey(ReadOnlySpan<byte> contentKey)
	{
		if (contentKey.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fa());
		}
		return HKDF.Expand(HashAlgorithmName.SHA256, contentKey.ToArray(), 32, Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FB()));
	}

	public static byte[] AcceptedMac(ReadOnlySpan<byte> authKey, string pairId, string senderDeviceId)
	{
		return A(authKey, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fb(), pairId, senderDeviceId);
	}

	public static byte[] ServerMac(ReadOnlySpan<byte> authKey, string pairId, ReadOnlySpan<byte> clientNonce, ReadOnlySpan<byte> serverNonce)
	{
		return A(authKey, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FC(), pairId, Base64Url.Encode(clientNonce), Base64Url.Encode(serverNonce));
	}

	public static byte[] ClientMac(ReadOnlySpan<byte> authKey, string pairId, ReadOnlySpan<byte> clientNonce, ReadOnlySpan<byte> serverNonce)
	{
		return A(authKey, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fc(), pairId, Base64Url.Encode(clientNonce), Base64Url.Encode(serverNonce));
	}

	public static bool Equal(ReadOnlySpan<byte> expected, ReadOnlySpan<byte> actual)
	{
		if (expected.Length == actual.Length)
		{
			return CryptographicOperations.FixedTimeEquals(expected, actual);
		}
		return false;
	}

	public static string BonjourInstanceName(string pairId)
	{
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FD() + Base64Url.Encode(SHA256.HashData(Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fd() + pairId))).Substring(0, 12);
	}

	public static byte[] RandomNonce()
	{
		return RandomNumberGenerator.GetBytes(32);
	}

	private static byte[] A(ReadOnlySpan<byte> authKey, params string[] lines)
	{
		return HMACSHA256.HashData(authKey, Encoding.UTF8.GetBytes(string.Join('\n', lines)));
	}
}

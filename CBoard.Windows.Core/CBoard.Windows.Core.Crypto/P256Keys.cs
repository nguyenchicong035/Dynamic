using System;
using System.Security.Cryptography;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Crypto;

public static class P256Keys
{
	private const int m_A = 32;

	public static ECDiffieHellman Generate()
	{
		return ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
	}

	public static byte[] ExportPublicKeyX963(ECDiffieHellman key)
	{
		ECParameters eCParameters = key.ExportParameters(includePrivateParameters: false);
		byte[] array = eCParameters.Q.X ?? throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ka());
		byte[] array2 = eCParameters.Q.Y ?? throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KB());
		if (array.Length != 32 || array2.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kb());
		}
		byte[] array3 = new byte[65];
		array3[0] = 4;
		array.CopyTo(array3, 1);
		array2.CopyTo(array3, 33);
		return array3;
	}

	public static ECDiffieHellman ImportPublicKeyX963(ReadOnlySpan<byte> x963)
	{
		return A(A(x963, null));
	}

	public static ECDiffieHellman ImportPrivateKeyRaw(ReadOnlySpan<byte> scalar, ReadOnlySpan<byte> publicX963)
	{
		if (scalar.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KC());
		}
		return A(A(publicX963, scalar.ToArray()));
	}

	private static ECDiffieHellman A(ECParameters P_0)
	{
		try
		{
			return ECDiffieHellman.Create(P_0);
		}
		catch (PlatformNotSupportedException inner)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kc(), inner);
		}
	}

	public static byte[] ExportPrivateKeyPkcs8(ECDiffieHellman key)
	{
		return key.ExportPkcs8PrivateKey();
	}

	public static ECDiffieHellman ImportPrivateKeyPkcs8(ReadOnlySpan<byte> pkcs8)
	{
		ECDiffieHellman eCDiffieHellman = ECDiffieHellman.Create();
		try
		{
			eCDiffieHellman.ImportPkcs8PrivateKey(pkcs8, out var _);
			if (eCDiffieHellman.KeySize != 256)
			{
				throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KD());
			}
			return eCDiffieHellman;
		}
		catch
		{
			eCDiffieHellman.Dispose();
			throw;
		}
	}

	private static ECParameters A(ReadOnlySpan<byte> P_0, byte[]? privateScalar)
	{
		if (P_0.Length != 65 || P_0[0] != 4)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kd());
		}
		ECParameters result = new ECParameters
		{
			Curve = ECCurve.NamedCurves.nistP256,
			Q = new ECPoint
			{
				X = P_0.Slice(1, 32).ToArray(),
				Y = P_0.Slice(33, 32).ToArray()
			},
			D = privateScalar
		};
		result.Validate();
		return result;
	}
}

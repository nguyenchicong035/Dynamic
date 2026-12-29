using System;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Crypto;

public static class PairingCrypto
{
	public static byte[] GeneratePairingKey()
	{
		return RandomNumberGenerator.GetBytes(32);
	}

	public static byte[] DeriveContentKey(ECDiffieHellman localPrivateKey, ReadOnlySpan<byte> peerPublicKeyX963, string pairId, ReadOnlySpan<byte> pairingKey)
	{
		byte[] array = DeriveRawSharedSecret(localPrivateKey, peerPublicKeyX963);
		try
		{
			return HKDF.DeriveKey(HashAlgorithmName.SHA256, array, 32, BuildSalt(pairId, pairingKey), Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KE()));
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public static byte[] DeriveRawSharedSecret(ECDiffieHellman localPrivateKey, ReadOnlySpan<byte> peerPublicKeyX963)
	{
		using ECDiffieHellman eCDiffieHellman = P256Keys.ImportPublicKeyX963(peerPublicKeyX963);
		using ECDiffieHellmanPublicKey otherPartyPublicKey = eCDiffieHellman.PublicKey;
		return localPrivateKey.DeriveRawSecretAgreement(otherPartyPublicKey);
	}

	public static byte[] BuildSalt(string pairId, ReadOnlySpan<byte> pairingKey)
	{
		A(pairingKey);
		byte[] bytes = Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ke() + pairId + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GN());
		byte[] array = new byte[bytes.Length + pairingKey.Length];
		bytes.CopyTo(array, 0);
		pairingKey.CopyTo(array.AsSpan(bytes.Length));
		try
		{
			return SHA256.HashData(array);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public static byte[] BuildProofTranscript(string pairId, string senderDeviceId, ReadOnlySpan<byte> receiverPublicKeyX963, ReadOnlySpan<byte> senderPublicKeyX963)
	{
		return Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KF() + pairId + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo() + senderDeviceId + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo() + Base64Url.Encode(receiverPublicKeyX963) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo() + Base64Url.Encode(senderPublicKeyX963));
	}

	public static byte[] ComputeKeyProof(ReadOnlySpan<byte> pairingKey, ReadOnlySpan<byte> transcript)
	{
		A(pairingKey);
		return HMACSHA256.HashData(pairingKey, transcript);
	}

	public static bool VerifyKeyProof(ReadOnlySpan<byte> pairingKey, ReadOnlySpan<byte> transcript, ReadOnlySpan<byte> proof)
	{
		if (proof.Length != 32)
		{
			return false;
		}
		return CryptographicOperations.FixedTimeEquals(ComputeKeyProof(pairingKey, transcript), proof);
	}

	private static void A(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kf());
		}
	}
}

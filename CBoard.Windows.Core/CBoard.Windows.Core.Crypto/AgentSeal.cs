using System;
using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Crypto;

public static class AgentSeal
{
	public static byte[] SayKey(ECDiffieHellman privateKey, string peerPub, string id)
	{
		using ECDiffieHellman eCDiffieHellman = P256Keys.ImportPublicKeyX963(Base64Url.Decode(peerPub, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Db(), 65));
		byte[] array = privateKey.DeriveRawSecretAgreement(eCDiffieHellman.PublicKey);
		try
		{
			return HKDF.DeriveKey(HashAlgorithmName.SHA256, array, 32, Base64Url.Decode(id, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd(), 16), Encoding.UTF8.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jw()));
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public static string OpenSay(ECDiffieHellman pcKey, string phonePub, string pc, string id, AgentAnswerCiphertext enc)
	{
		byte[] array = SayKey(pcKey, phonePub, id);
		try
		{
			return OpenAnswer(array, pc + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo() + id, enc);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public static string Fingerprint(string pub)
	{
		byte[] array = Base64Url.Decode(pub, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Db(), 65);
		using (P256Keys.ImportPublicKeyX963(array))
		{
			string text = (BinaryPrimitives.ReadUInt32BigEndian(SHA256.HashData(array)) % 1000000).ToString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jX(), CultureInfo.InvariantCulture);
			return text.Substring(0, 3) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + text.Substring(3);
		}
	}

	public static AgentCiphertext Seal(string phonePub, string id, string plaintextJson, out byte[] key)
	{
		using ECDiffieHellman eCDiffieHellman = P256Keys.Generate();
		key = DeriveKey(eCDiffieHellman, phonePub, id, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jx());
		AgentAnswerCiphertext agentAnswerCiphertext = Encrypt(key, id, plaintextJson);
		return new AgentCiphertext(Base64Url.Encode(P256Keys.ExportPublicKeyX963(eCDiffieHellman)), agentAnswerCiphertext.Iv, agentAnswerCiphertext.Ct);
	}

	public static AgentCiphertext Seal(string phonePub, string id, string plaintextJson)
	{
		byte[] key;
		AgentCiphertext result = Seal(phonePub, id, plaintextJson, out key);
		CryptographicOperations.ZeroMemory(key);
		return result;
	}

	public static AgentCiphertext Seal(string phonePub, string id, string plaintextJson, string info, string aad)
	{
		using ECDiffieHellman eCDiffieHellman = P256Keys.Generate();
		byte[] array = DeriveKey(eCDiffieHellman, phonePub, id, info);
		try
		{
			AgentAnswerCiphertext agentAnswerCiphertext = Encrypt(array, aad, plaintextJson);
			return new AgentCiphertext(Base64Url.Encode(P256Keys.ExportPublicKeyX963(eCDiffieHellman)), agentAnswerCiphertext.Iv, agentAnswerCiphertext.Ct);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public static byte[] DeriveKey(ECDiffieHellman privateKey, string peerPub, string id, string info = "ciiboard-agent v1")
	{
		using ECDiffieHellman eCDiffieHellman = P256Keys.ImportPublicKeyX963(Base64Url.Decode(peerPub, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Db(), 65));
		byte[] array = privateKey.DeriveRawSecretAgreement(eCDiffieHellman.PublicKey);
		try
		{
			return HKDF.DeriveKey(HashAlgorithmName.SHA256, array, 32, Encoding.UTF8.GetBytes(id), Encoding.UTF8.GetBytes(info));
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}

	public static AgentAnswerCiphertext Encrypt(ReadOnlySpan<byte> key, string id, string plaintextJson)
	{
		return Encrypt(key, id, plaintextJson, RandomNumberGenerator.GetBytes(12));
	}

	public static AgentAnswerCiphertext Encrypt(ReadOnlySpan<byte> key, string id, string plaintextJson, ReadOnlySpan<byte> iv)
	{
		if (key.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jY());
		}
		if (iv.Length != 12)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jy());
		}
		byte[] bytes = Encoding.UTF8.GetBytes(plaintextJson);
		byte[] array = new byte[bytes.Length + 16];
		try
		{
			using AesGcm aesGcm = new AesGcm(key, 16);
			aesGcm.Encrypt(iv, bytes, array.AsSpan(0, bytes.Length), array.AsSpan(bytes.Length), Encoding.UTF8.GetBytes(id));
			return new AgentAnswerCiphertext(Base64Url.Encode(iv), Base64Url.Encode(array));
		}
		finally
		{
			CryptographicOperations.ZeroMemory(bytes);
		}
	}

	public static string OpenAnswer(ReadOnlySpan<byte> key, string req, AgentAnswerCiphertext enc)
	{
		if (key.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jY());
		}
		byte[] array = Base64Url.Decode(enc.Iv, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Be(), 12);
		byte[] array2 = Base64Url.Decode(enc.Ct, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BF());
		if (array2.Length < 16)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jZ());
		}
		byte[] array3 = new byte[array2.Length - 16];
		try
		{
			using AesGcm aesGcm = new AesGcm(key, 16);
			aesGcm.Decrypt(array, array2.AsSpan(0, array3.Length), array2.AsSpan(array3.Length), array3, Encoding.UTF8.GetBytes(req));
			return Encoding.UTF8.GetString(array3);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array3);
		}
	}
}

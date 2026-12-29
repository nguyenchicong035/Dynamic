using System;
using System.Security.Cryptography;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Crypto;

public static class MessageCrypto
{
	public static byte[] Decrypt(ReadOnlySpan<byte> contentKey, ClipboardEnvelope envelope)
	{
		A(contentKey);
		if (envelope.Nonce.Length != 12)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jz());
		}
		if (envelope.Ciphertext.Length < 16)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KA());
		}
		int num = envelope.Ciphertext.Length - 16;
		Span<byte> span = envelope.Ciphertext.AsSpan(0, num);
		Span<byte> span2 = envelope.Ciphertext.AsSpan(num);
		byte[] array = new byte[num];
		using AesGcm aesGcm = new AesGcm(contentKey, 16);
		aesGcm.Decrypt(envelope.Nonce, span, span2, array, envelope.BuildAssociatedData());
		return array;
	}

	public static ClipboardEnvelope Encrypt(ReadOnlySpan<byte> contentKey, string pairId, string messageId, string senderDeviceId, long createdAtMs, long expiresAtMs, ReadOnlySpan<byte> plaintext, byte[]? nonce = null)
	{
		A(contentKey);
		if (nonce == null)
		{
			nonce = RandomNumberGenerator.GetBytes(12);
		}
		if (nonce.Length != 12)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jz());
		}
		byte[] array = ClipboardEnvelope.BuildAssociatedData(1, pairId, messageId, senderDeviceId, createdAtMs, expiresAtMs);
		byte[] array2 = new byte[plaintext.Length + 16];
		using AesGcm aesGcm = new AesGcm(contentKey, 16);
		aesGcm.Encrypt(nonce, plaintext, array2.AsSpan(0, plaintext.Length), array2.AsSpan(plaintext.Length), array);
		return new ClipboardEnvelope(1, pairId, messageId, senderDeviceId, createdAtMs, expiresAtMs, nonce, array2);
	}

	private static void A(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length != 32)
		{
			throw new CryptographicException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fa());
		}
	}
}

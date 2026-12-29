using System;
using System.Buffers.Text;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Protocol;

public static class Base64Url
{
	public static string Encode(ReadOnlySpan<byte> data)
	{
		return System.Buffers.Text.Base64Url.EncodeToString(data);
	}

	public static byte[] Decode(string? value, string fieldName)
	{
		if (string.IsNullOrEmpty(value) || value.Contains('=') || !System.Buffers.Text.Base64Url.IsValid(value.AsSpan()))
		{
			throw new ProtocolException(fieldName + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EN());
		}
		return System.Buffers.Text.Base64Url.DecodeFromChars(value.AsSpan());
	}

	public static byte[] Decode(string? value, string fieldName, int expectedLength)
	{
		byte[] array = Decode(value, fieldName);
		if (array.Length != expectedLength)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendFormatted(fieldName);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.En());
			defaultInterpolatedStringHandler.AppendFormatted(expectedLength);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EO());
			throw new ProtocolException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return array;
	}
}

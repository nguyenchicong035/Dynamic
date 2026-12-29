using System;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Protocol;

public static class ClipboardPlaintext
{
	private static readonly UTF8Encoding m_A = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	public static byte[] Serialize(string text)
	{
		A(text);
		using MemoryStream memoryStream = new MemoryStream();
		JsonWriterOptions options = new JsonWriterOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream, options))
		{
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EX());
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), text);
			utf8JsonWriter.WriteEndObject();
		}
		return memoryStream.ToArray();
	}

	public static string Parse(ReadOnlySpan<byte> plaintext)
	{
		if (plaintext.Length > 393472)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ex());
		}
		if (!Utf8.IsValid(plaintext))
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EY());
		}
		using JsonDocument jsonDocument = k.A(plaintext);
		JsonElement rootElement = jsonDocument.RootElement;
		string text = k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		if (text != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EX())
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ey() + text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF());
		}
		string text2 = k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
		A(text2);
		return text2;
	}

	private static void A(string P_0)
	{
		int byteCount;
		try
		{
			byteCount = ClipboardPlaintext.m_A.GetByteCount(P_0);
		}
		catch (EncoderFallbackException)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EZ());
		}
		if (byteCount > 65536)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ez());
		}
	}
}

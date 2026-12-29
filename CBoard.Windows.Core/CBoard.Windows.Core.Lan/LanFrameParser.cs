using System;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;
using a;

namespace CBoard.Windows.Core.Lan;

public static class LanFrameParser
{
	public static LanClientFrame Parse(string json)
	{
		return Parse(Encoding.UTF8.GetBytes(json));
	}

	public static LanClientFrame Parse(ReadOnlySpan<byte> utf8Json)
	{
		if (utf8Json.Length > 524288)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eT());
		}
		using JsonDocument jsonDocument = k.A(utf8Json);
		JsonElement rootElement = jsonDocument.RootElement;
		string text = k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		if (text != null)
		{
			switch (text.Length)
			{
			case 4:
				switch (text[0])
				{
				case 'a':
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eU()))
					{
						break;
					}
					return new AuthFrame(Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eZ()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eZ(), 32));
				case 'p':
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eu()))
					{
						break;
					}
					return new PingFrame();
				}
				break;
			case 3:
				switch (text[0])
				{
				case 'a':
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eC()))
					{
						break;
					}
					return A(rootElement);
				case 'b':
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ev()))
					{
						break;
					}
					return new ByeFrame();
				}
				break;
			case 10:
			{
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.et()))
				{
					break;
				}
				JsonElement value;
				return new PairClaimFrame(k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER()), k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ew()), k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ES()), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eX()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eX(), 65), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ex()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ex(), 32), (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eY(), out value) && value.ValueKind == JsonValueKind.String) ? DisplayNames.Sanitize(value.GetString() ?? string.Empty) : string.Empty);
			}
			case 5:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bJ()))
				{
					break;
				}
				return new HelloFrame(k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER()), k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ES()), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ey()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ey(), 32));
			case 7:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV()))
				{
					break;
				}
				return new MessageFrameFromPhone(ClipboardEnvelope.FromJson(k.B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ez())));
			case 8:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eW()))
				{
					break;
				}
				return new UnpairedFrame();
			}
		}
		return new UnknownLanFrame(text);
	}

	private static AckFromPhone A(JsonElement P_0)
	{
		string text = k.A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA());
		if ((!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eD()) && !(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ec())) || 1 == 0)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FA());
		}
		JsonElement value;
		string reason = ((P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eF(), out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
		return new AckFromPhone(k.b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Er()), text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eD(), reason);
	}
}

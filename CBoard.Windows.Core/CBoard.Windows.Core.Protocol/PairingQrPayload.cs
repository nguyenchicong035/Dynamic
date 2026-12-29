using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Lan;
using a;

namespace CBoard.Windows.Core.Protocol;

public sealed class PairingQrPayload(string Origin, string PairId, string ClaimSecret, byte[] PairingKey, byte[] ReceiverPublicKey, DateTimeOffset ExpiresAt) : IPairingCode, IEquatable<PairingQrPayload>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly byte[] a;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PairingQrPayload);
		}
	}

	public string Origin
	{
		[CompilerGenerated]
		get
		{
			return this.Origin;
		}
		[CompilerGenerated]
		init
		{
			this.Origin = value;
		}
	}

	public string PairId
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public string ClaimSecret
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = value;
		}
	}

	public byte[] PairingKey
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public byte[] ReceiverPublicKey
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public DateTimeOffset ExpiresAt
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public PairingQrPayload(string Origin, string PairId, string ClaimSecret, byte[] PairingKey, byte[] ReceiverPublicKey, DateTimeOffset ExpiresAt)
	{
		this.m_A = Origin;
		this.a = PairId;
		B = ClaimSecret;
		this.m_A = PairingKey;
		a = ReceiverPublicKey;
		this.m_A = ExpiresAt;
		base._002Ector();
	}

	public string ToJson()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream))
		{
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP(), 1);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mU(), Origin);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER(), PairId);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ew(), ClaimSecret);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mu(), Base64Url.Encode(PairingKey));
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mV(), Base64Url.Encode(ReceiverPublicKey));
			utf8JsonWriter.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co(), ExpiresAt.ToUnixTimeSeconds());
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static PairingQrPayload FromJson(string json)
	{
		using JsonDocument jsonDocument = k.A(Encoding.UTF8.GetBytes(json));
		JsonElement rootElement = jsonDocument.RootElement;
		long num = k.a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP());
		if (num != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mv());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF());
			throw new ProtocolException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return new PairingQrPayload(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mU()), k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER()), k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ew()), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mu()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mu(), 32), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mV()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mV(), 65), DateTimeOffset.FromUnixTimeSeconds(k.a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co())));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mW());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
		if (A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool A(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mw());
		P_0.Append((object?)Origin);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Et());
		P_0.Append((object?)PairId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mX());
		P_0.Append((object?)ClaimSecret);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mx());
		P_0.Append(PairingKey);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mY());
		P_0.Append(ReceiverPublicKey);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		P_0.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PairingQrPayload? left, PairingQrPayload? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PairingQrPayload? left, PairingQrPayload? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Origin)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PairingQrPayload);
	}

	[CompilerGenerated]
	public bool Equals(PairingQrPayload? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Origin, other.Origin) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<byte[]>.Default.Equals(a, other.a))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PairingQrPayload(PairingQrPayload original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Origin, out string PairId, out string ClaimSecret, out byte[] PairingKey, out byte[] ReceiverPublicKey, out DateTimeOffset ExpiresAt)
	{
		Origin = this.Origin;
		PairId = this.PairId;
		ClaimSecret = this.ClaimSecret;
		PairingKey = this.PairingKey;
		ReceiverPublicKey = this.ReceiverPublicKey;
		ExpiresAt = this.ExpiresAt;
	}
}

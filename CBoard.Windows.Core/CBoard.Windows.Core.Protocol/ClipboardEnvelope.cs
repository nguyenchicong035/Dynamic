using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Protocol;

public sealed class ClipboardEnvelope(int Version, string PairId, string MessageId, string SenderDeviceId, long CreatedAtMs, long ExpiresAtMs, byte[] Nonce, byte[] Ciphertext) : IEquatable<ClipboardEnvelope>
{
	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly long a;

	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly byte[] a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ClipboardEnvelope);
		}
	}

	public int Version
	{
		[CompilerGenerated]
		get
		{
			return this.Version;
		}
		[CompilerGenerated]
		init
		{
			this.Version = value;
		}
	}

	public string PairId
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

	public string MessageId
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

	public string SenderDeviceId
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

	public long CreatedAtMs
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

	public long ExpiresAtMs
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

	public byte[] Nonce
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

	public byte[] Ciphertext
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

	public ClipboardEnvelope(int Version, string PairId, string MessageId, string SenderDeviceId, long CreatedAtMs, long ExpiresAtMs, byte[] Nonce, byte[] Ciphertext)
	{
		this.m_A = Version;
		this.m_A = PairId;
		this.a = MessageId;
		B = SenderDeviceId;
		this.m_A = CreatedAtMs;
		this.a = ExpiresAtMs;
		this.m_A = Nonce;
		a = Ciphertext;
		base._002Ector();
	}

	public byte[] BuildAssociatedData()
	{
		return BuildAssociatedData(Version, PairId, MessageId, SenderDeviceId, CreatedAtMs, ExpiresAtMs);
	}

	public static byte[] BuildAssociatedData(int version, string pairId, string messageId, string senderDeviceId, long createdAtMs, long expiresAtMs)
	{
		Encoding uTF = Encoding.UTF8;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 6, invariantCulture);
		handler.AppendFormatted(version);
		handler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo());
		handler.AppendFormatted(pairId);
		handler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo());
		handler.AppendFormatted(messageId);
		handler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo());
		handler.AppendFormatted(senderDeviceId);
		handler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo());
		handler.AppendFormatted(createdAtMs);
		handler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo());
		handler.AppendFormatted(expiresAtMs);
		return uTF.GetBytes(string.Create(invariantCulture, ref handler));
	}

	public static ClipboardEnvelope FromJson(JsonElement obj)
	{
		long num = k.a(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP());
		if (num != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ep());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF());
			throw new ProtocolException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		byte[] array = Base64Url.Decode(k.A(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EQ()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EQ());
		if (array.Length < 16 || array.Length > 393488)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eq());
		}
		return new ClipboardEnvelope((int)num, k.b(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER()), k.b(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Er()), k.b(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ES()), k.a(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DC()), k.a(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co()), Base64Url.Decode(k.A(obj, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CA()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CA(), 12), array);
	}

	public void WriteJson(Utf8JsonWriter writer)
	{
		writer.WriteStartObject();
		writer.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP(), Version);
		writer.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER(), PairId);
		writer.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Er(), MessageId);
		writer.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ES(), SenderDeviceId);
		writer.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DC(), CreatedAtMs);
		writer.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co(), ExpiresAtMs);
		writer.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CA(), Base64Url.Encode(Nonce));
		writer.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EQ(), Base64Url.Encode(Ciphertext));
		writer.WriteEndObject();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Es());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ET());
		P_0.Append(Version.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Et());
		P_0.Append((object?)PairId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EU());
		P_0.Append((object?)MessageId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eu());
		P_0.Append((object?)SenderDeviceId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EV());
		P_0.Append(CreatedAtMs.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ev());
		P_0.Append(ExpiresAtMs.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EW());
		P_0.Append(Nonce);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ew());
		P_0.Append(Ciphertext);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ClipboardEnvelope? left, ClipboardEnvelope? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ClipboardEnvelope? left, ClipboardEnvelope? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ClipboardEnvelope);
	}

	[CompilerGenerated]
	public bool Equals(ClipboardEnvelope? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Version, other.Version) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(this.a, other.a) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<byte[]>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ClipboardEnvelope(ClipboardEnvelope original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Version, out string PairId, out string MessageId, out string SenderDeviceId, out long CreatedAtMs, out long ExpiresAtMs, out byte[] Nonce, out byte[] Ciphertext)
	{
		Version = this.Version;
		PairId = this.PairId;
		MessageId = this.MessageId;
		SenderDeviceId = this.SenderDeviceId;
		CreatedAtMs = this.CreatedAtMs;
		ExpiresAtMs = this.ExpiresAtMs;
		Nonce = this.Nonce;
		Ciphertext = this.Ciphertext;
	}
}

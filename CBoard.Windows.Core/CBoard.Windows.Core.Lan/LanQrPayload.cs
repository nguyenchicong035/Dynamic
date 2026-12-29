using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;
using a;

namespace CBoard.Windows.Core.Lan;

public sealed class LanQrPayload(string PairId, string ReceiverDeviceId, IReadOnlyList<string> Hosts, string HostName, int Port, string ClaimSecret, byte[] PairingKey, byte[] ReceiverPublicKey, string DisplayName, DateTimeOffset ExpiresAt) : IPairingCode, IEquatable<LanQrPayload>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<JsonElement, string> A;

		internal string A(JsonElement P_0)
		{
			if (P_0.ValueKind != JsonValueKind.String)
			{
				throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.os());
			}
			return P_0.GetString();
		}
	}

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> m_A;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly byte[] a;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LanQrPayload);
		}
	}

	public string PairId
	{
		[CompilerGenerated]
		get
		{
			return this.PairId;
		}
		[CompilerGenerated]
		init
		{
			this.PairId = value;
		}
	}

	public string ReceiverDeviceId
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

	public IReadOnlyList<string> Hosts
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

	public string HostName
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

	public int Port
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

	public string ClaimSecret
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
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

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		init
		{
			C = value;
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

	public LanQrPayload(string PairId, string ReceiverDeviceId, IReadOnlyList<string> Hosts, string HostName, int Port, string ClaimSecret, byte[] PairingKey, byte[] ReceiverPublicKey, string DisplayName, DateTimeOffset ExpiresAt)
	{
		this.m_A = PairId;
		this.a = ReceiverDeviceId;
		this.m_A = Hosts;
		B = HostName;
		this.m_A = Port;
		b = ClaimSecret;
		this.m_A = PairingKey;
		a = ReceiverPublicKey;
		C = DisplayName;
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
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nu(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NV());
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER(), PairId);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nv(), ReceiverDeviceId);
			utf8JsonWriter.WriteStartArray(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NW());
			foreach (string host in Hosts)
			{
				utf8JsonWriter.WriteStringValue(host);
			}
			utf8JsonWriter.WriteEndArray();
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nw(), HostName);
			utf8JsonWriter.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NX(), Port);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ew(), ClaimSecret);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mu(), Base64Url.Encode(PairingKey));
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mV(), Base64Url.Encode(ReceiverPublicKey));
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nx(), DisplayName);
			utf8JsonWriter.WriteNumber(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co(), ExpiresAt.ToUnixTimeSeconds());
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static LanQrPayload FromJson(string json)
	{
		using JsonDocument jsonDocument = k.A(Encoding.UTF8.GetBytes(json));
		JsonElement rootElement = jsonDocument.RootElement;
		if (k.a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP()) != 1 || k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nu()) != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NV())
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NY());
		}
		if (!rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NW(), out var value) || value.ValueKind != JsonValueKind.Array)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ny());
		}
		List<string> list = value.EnumerateArray().Select(delegate(JsonElement P_0)
		{
			if (P_0.ValueKind != JsonValueKind.String)
			{
				throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.os());
			}
			return P_0.GetString();
		}).ToList();
		long num = k.a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NX());
		int count = list.Count;
		bool flag = ((count < 1 || count > 4) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = ((num < 1 || num > 65535) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NZ());
		}
		return new LanQrPayload(k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ER()), k.b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nv()), list, k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nw()), (int)num, k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ew()), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mu()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mu(), 32), Base64Url.Decode(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mV()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mV(), 65), DisplayNames.Sanitize(k.A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nx())), DateTimeOffset.FromUnixTimeSeconds(k.a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co())));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nz());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fe());
		P_0.Append((object?)PairId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FF());
		P_0.Append((object?)ReceiverDeviceId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nA());
		P_0.Append(Hosts);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eL());
		P_0.Append((object?)HostName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NB());
		P_0.Append(Port.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mX());
		P_0.Append((object?)ClaimSecret);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mx());
		P_0.Append(PairingKey);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mY());
		P_0.Append(ReceiverPublicKey);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lt());
		P_0.Append((object?)DisplayName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		P_0.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LanQrPayload? left, LanQrPayload? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LanQrPayload? left, LanQrPayload? right)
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
		return (((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.PairId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LanQrPayload);
	}

	[CompilerGenerated]
	public bool Equals(LanQrPayload? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.PairId, other.PairId) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<byte[]>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(C, other.C))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private LanQrPayload(LanQrPayload original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		B = original.B;
		this.m_A = original.m_A;
		b = original.b;
		this.m_A = original.m_A;
		a = original.a;
		C = original.C;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string PairId, out string ReceiverDeviceId, out IReadOnlyList<string> Hosts, out string HostName, out int Port, out string ClaimSecret, out byte[] PairingKey, out byte[] ReceiverPublicKey, out string DisplayName, out DateTimeOffset ExpiresAt)
	{
		PairId = this.PairId;
		ReceiverDeviceId = this.ReceiverDeviceId;
		Hosts = this.Hosts;
		HostName = this.HostName;
		Port = this.Port;
		ClaimSecret = this.ClaimSecret;
		PairingKey = this.PairingKey;
		ReceiverPublicKey = this.ReceiverPublicKey;
		DisplayName = this.DisplayName;
		ExpiresAt = this.ExpiresAt;
	}
}

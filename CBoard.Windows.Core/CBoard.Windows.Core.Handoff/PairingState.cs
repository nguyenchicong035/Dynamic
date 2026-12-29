using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Handoff;

public sealed class PairingState(string RelayOrigin, string PairId, string ReceiverCredential, string SenderDeviceId, byte[] SenderPublicKey, string SenderDisplayName, byte[] ContentKey, DateTimeOffset PairedAt) : IEquatable<PairingState>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly string C;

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
			return typeof(PairingState);
		}
	}

	public string RelayOrigin
	{
		[CompilerGenerated]
		get
		{
			return this.RelayOrigin;
		}
		[CompilerGenerated]
		init
		{
			this.RelayOrigin = value;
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

	public string ReceiverCredential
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

	public string SenderDeviceId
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

	public byte[] SenderPublicKey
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

	public string SenderDisplayName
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

	public byte[] ContentKey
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

	public DateTimeOffset PairedAt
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

	public PairingState(string RelayOrigin, string PairId, string ReceiverCredential, string SenderDeviceId, byte[] SenderPublicKey, string SenderDisplayName, byte[] ContentKey, DateTimeOffset PairedAt)
	{
		this.m_A = RelayOrigin;
		this.a = PairId;
		B = ReceiverCredential;
		b = SenderDeviceId;
		this.m_A = SenderPublicKey;
		C = SenderDisplayName;
		a = ContentKey;
		this.m_A = PairedAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jr());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jS());
		P_0.Append((object?)RelayOrigin);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Et());
		P_0.Append((object?)PairId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.js());
		P_0.Append((object?)ReceiverCredential);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eu());
		P_0.Append((object?)SenderDeviceId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jT());
		P_0.Append(SenderPublicKey);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ff());
		P_0.Append((object?)SenderDisplayName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FG());
		P_0.Append(ContentKey);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fg());
		P_0.Append(PairedAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PairingState? left, PairingState? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PairingState? left, PairingState? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.RelayOrigin)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PairingState);
	}

	[CompilerGenerated]
	public bool Equals(PairingState? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.RelayOrigin, other.RelayOrigin) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<byte[]>.Default.Equals(a, other.a))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PairingState(PairingState original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		b = original.b;
		this.m_A = original.m_A;
		C = original.C;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string RelayOrigin, out string PairId, out string ReceiverCredential, out string SenderDeviceId, out byte[] SenderPublicKey, out string SenderDisplayName, out byte[] ContentKey, out DateTimeOffset PairedAt)
	{
		RelayOrigin = this.RelayOrigin;
		PairId = this.PairId;
		ReceiverCredential = this.ReceiverCredential;
		SenderDeviceId = this.SenderDeviceId;
		SenderPublicKey = this.SenderPublicKey;
		SenderDisplayName = this.SenderDisplayName;
		ContentKey = this.ContentKey;
		PairedAt = this.PairedAt;
	}
}

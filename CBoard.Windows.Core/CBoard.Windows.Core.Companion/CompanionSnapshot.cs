using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Lan;

namespace CBoard.Windows.Core.Companion;

public sealed class CompanionSnapshot(CompanionMode Mode, ConnectionStatus Connection, string? PairedDeviceName, IPairingCode? PendingQr, PairingFailure? LastPairingFailure, bool LastHandoffFailed) : IEquatable<CompanionSnapshot>
{
	[CompilerGenerated]
	private readonly CompanionMode m_A;

	[CompilerGenerated]
	private readonly ConnectionStatus m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly IPairingCode? m_A;

	[CompilerGenerated]
	private readonly PairingFailure? m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CompanionSnapshot);
		}
	}

	public CompanionMode Mode
	{
		[CompilerGenerated]
		get
		{
			return this.Mode;
		}
		[CompilerGenerated]
		init
		{
			this.Mode = value;
		}
	}

	public ConnectionStatus Connection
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

	public string? PairedDeviceName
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

	public IPairingCode? PendingQr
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

	public PairingFailure? LastPairingFailure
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

	public bool LastHandoffFailed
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

	public CompanionSnapshot(CompanionMode Mode, ConnectionStatus Connection, string? PairedDeviceName, IPairingCode? PendingQr, PairingFailure? LastPairingFailure, bool LastHandoffFailed)
	{
		this.m_A = Mode;
		this.m_A = Connection;
		this.m_A = PairedDeviceName;
		this.m_A = PendingQr;
		this.m_A = LastPairingFailure;
		this.m_A = LastHandoffFailed;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KG());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kg());
		P_0.Append(Mode.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KH());
		P_0.Append(Connection.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kh());
		P_0.Append((object?)PairedDeviceName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KI());
		P_0.Append(PendingQr);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ki());
		P_0.Append(LastPairingFailure.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KJ());
		P_0.Append(LastHandoffFailed.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CompanionSnapshot? left, CompanionSnapshot? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CompanionSnapshot? left, CompanionSnapshot? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<CompanionMode>.Default.GetHashCode(this.Mode)) * -1521134295 + EqualityComparer<ConnectionStatus>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IPairingCode>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PairingFailure?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CompanionSnapshot);
	}

	[CompilerGenerated]
	public bool Equals(CompanionSnapshot? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<CompanionMode>.Default.Equals(this.Mode, other.Mode) && EqualityComparer<ConnectionStatus>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IPairingCode>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<PairingFailure?>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CompanionSnapshot(CompanionSnapshot original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out CompanionMode Mode, out ConnectionStatus Connection, out string? PairedDeviceName, out IPairingCode? PendingQr, out PairingFailure? LastPairingFailure, out bool LastHandoffFailed)
	{
		Mode = this.Mode;
		Connection = this.Connection;
		PairedDeviceName = this.PairedDeviceName;
		PendingQr = this.PendingQr;
		LastPairingFailure = this.LastPairingFailure;
		LastHandoffFailed = this.LastHandoffFailed;
	}
}

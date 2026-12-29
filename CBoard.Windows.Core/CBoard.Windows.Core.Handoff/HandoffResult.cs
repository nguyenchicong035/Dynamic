using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Handoff;

public sealed class HandoffResult(HandoffOutcome Outcome, AckFrame? Ack, DiscardReason? Reason = null) : IEquatable<HandoffResult>
{
	[CompilerGenerated]
	private readonly HandoffOutcome m_A;

	[CompilerGenerated]
	private readonly AckFrame? m_A;

	[CompilerGenerated]
	private readonly DiscardReason? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HandoffResult);
		}
	}

	public HandoffOutcome Outcome
	{
		[CompilerGenerated]
		get
		{
			return this.Outcome;
		}
		[CompilerGenerated]
		init
		{
			this.Outcome = value;
		}
	}

	public AckFrame? Ack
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

	public DiscardReason? Reason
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

	public HandoffResult(HandoffOutcome Outcome, AckFrame? Ack, DiscardReason? Reason = null)
	{
		this.m_A = Outcome;
		this.m_A = Ack;
		this.m_A = Reason;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jQ());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jq());
		P_0.Append(Outcome.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jR());
		P_0.Append(Ack);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eg());
		P_0.Append(Reason.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HandoffResult? left, HandoffResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HandoffResult? left, HandoffResult? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<HandoffOutcome>.Default.GetHashCode(this.Outcome)) * -1521134295 + EqualityComparer<AckFrame>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DiscardReason?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HandoffResult);
	}

	[CompilerGenerated]
	public bool Equals(HandoffResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<HandoffOutcome>.Default.Equals(this.Outcome, other.Outcome) && EqualityComparer<AckFrame>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<DiscardReason?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private HandoffResult(HandoffResult original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out HandoffOutcome Outcome, out AckFrame? Ack, out DiscardReason? Reason)
	{
		Outcome = this.Outcome;
		Ack = this.Ack;
		Reason = this.Reason;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Protocol;

public sealed class MessageFrame(long ReceivedAtMs, long ServerNowMs, ClipboardEnvelope Envelope) : IEquatable<MessageFrame>
{
	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly long a;

	[CompilerGenerated]
	private readonly ClipboardEnvelope m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MessageFrame);
		}
	}

	public long ReceivedAtMs
	{
		[CompilerGenerated]
		get
		{
			return this.ReceivedAtMs;
		}
		[CompilerGenerated]
		init
		{
			this.ReceivedAtMs = value;
		}
	}

	public long ServerNowMs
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

	public ClipboardEnvelope Envelope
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

	public MessageFrame(long ReceivedAtMs, long ServerNowMs, ClipboardEnvelope Envelope)
	{
		this.m_A = ReceivedAtMs;
		a = ServerNowMs;
		this.m_A = Envelope;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eA());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ea());
		P_0.Append(ReceivedAtMs.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eB());
		P_0.Append(ServerNowMs.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eb());
		P_0.Append(Envelope);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MessageFrame? left, MessageFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MessageFrame? left, MessageFrame? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.ReceivedAtMs)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<ClipboardEnvelope>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MessageFrame);
	}

	[CompilerGenerated]
	public bool Equals(MessageFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.ReceivedAtMs, other.ReceivedAtMs) && EqualityComparer<long>.Default.Equals(a, other.a))
			{
				return EqualityComparer<ClipboardEnvelope>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MessageFrame(MessageFrame original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out long ReceivedAtMs, out long ServerNowMs, out ClipboardEnvelope Envelope)
	{
		ReceivedAtMs = this.ReceivedAtMs;
		ServerNowMs = this.ServerNowMs;
		Envelope = this.Envelope;
	}
}

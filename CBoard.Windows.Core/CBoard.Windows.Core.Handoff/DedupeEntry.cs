using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Handoff;

public sealed class DedupeEntry(string MessageId, DateTimeOffset AppliedAt) : IEquatable<DedupeEntry>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(DedupeEntry);
		}
	}

	public string MessageId
	{
		[CompilerGenerated]
		get
		{
			return this.MessageId;
		}
		[CompilerGenerated]
		init
		{
			this.MessageId = value;
		}
	}

	public DateTimeOffset AppliedAt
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

	public DedupeEntry(string MessageId, DateTimeOffset AppliedAt)
	{
		this.m_A = MessageId;
		this.m_A = AppliedAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jn());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eG());
		P_0.Append((object?)MessageId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jO());
		P_0.Append(AppliedAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DedupeEntry? left, DedupeEntry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(DedupeEntry? left, DedupeEntry? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.MessageId)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as DedupeEntry);
	}

	[CompilerGenerated]
	public bool Equals(DedupeEntry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.MessageId, other.MessageId))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private DedupeEntry(DedupeEntry original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string MessageId, out DateTimeOffset AppliedAt)
	{
		MessageId = this.MessageId;
		AppliedAt = this.AppliedAt;
	}
}

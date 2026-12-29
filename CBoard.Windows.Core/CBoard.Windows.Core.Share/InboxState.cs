using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class InboxState(DateTimeOffset ExpiresAt, int Pending, IReadOnlyList<InboxBatch> Batches, string PendingFrom = "") : IEquatable<InboxState>
{
	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<InboxBatch> m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(InboxState);
		}
	}

	public DateTimeOffset ExpiresAt
	{
		[CompilerGenerated]
		get
		{
			return this.ExpiresAt;
		}
		[CompilerGenerated]
		init
		{
			this.ExpiresAt = value;
		}
	}

	public int Pending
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

	public IReadOnlyList<InboxBatch> Batches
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

	public string PendingFrom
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

	public InboxState(DateTimeOffset ExpiresAt, int Pending, IReadOnlyList<InboxBatch> Batches, string PendingFrom = "")
	{
		this.m_A = ExpiresAt;
		this.m_A = Pending;
		this.m_A = Batches;
		this.m_A = PendingFrom;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DI());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Di());
		P_0.Append(ExpiresAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DJ());
		P_0.Append(Pending.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dj());
		P_0.Append(Batches);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DK());
		P_0.Append((object?)PendingFrom);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(InboxState? left, InboxState? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(InboxState? left, InboxState? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.ExpiresAt)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<InboxBatch>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as InboxState);
	}

	[CompilerGenerated]
	public bool Equals(InboxState? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DateTimeOffset>.Default.Equals(this.ExpiresAt, other.ExpiresAt) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<InboxBatch>>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private InboxState(InboxState original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out DateTimeOffset ExpiresAt, out int Pending, out IReadOnlyList<InboxBatch> Batches, out string PendingFrom)
	{
		ExpiresAt = this.ExpiresAt;
		Pending = this.Pending;
		Batches = this.Batches;
		PendingFrom = this.PendingFrom;
	}
}

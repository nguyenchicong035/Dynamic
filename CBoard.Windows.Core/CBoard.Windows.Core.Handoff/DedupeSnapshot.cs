using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Handoff;

public sealed class DedupeSnapshot(long LastAppliedCreatedAtMs, IReadOnlyList<DedupeEntry> Entries) : IEquatable<DedupeSnapshot>
{
	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<DedupeEntry> m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(DedupeSnapshot);
		}
	}

	public long LastAppliedCreatedAtMs
	{
		[CompilerGenerated]
		get
		{
			return this.LastAppliedCreatedAtMs;
		}
		[CompilerGenerated]
		init
		{
			this.LastAppliedCreatedAtMs = value;
		}
	}

	public IReadOnlyList<DedupeEntry> Entries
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

	public DedupeSnapshot(long LastAppliedCreatedAtMs, IReadOnlyList<DedupeEntry> Entries)
	{
		this.m_A = LastAppliedCreatedAtMs;
		this.m_A = Entries;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jo());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jP());
		P_0.Append(LastAppliedCreatedAtMs.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jp());
		P_0.Append(Entries);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DedupeSnapshot? left, DedupeSnapshot? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(DedupeSnapshot? left, DedupeSnapshot? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.LastAppliedCreatedAtMs)) * -1521134295 + EqualityComparer<IReadOnlyList<DedupeEntry>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as DedupeSnapshot);
	}

	[CompilerGenerated]
	public bool Equals(DedupeSnapshot? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.LastAppliedCreatedAtMs, other.LastAppliedCreatedAtMs))
			{
				return EqualityComparer<IReadOnlyList<DedupeEntry>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private DedupeSnapshot(DedupeSnapshot original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out long LastAppliedCreatedAtMs, out IReadOnlyList<DedupeEntry> Entries)
	{
		LastAppliedCreatedAtMs = this.LastAppliedCreatedAtMs;
		Entries = this.Entries;
	}
}

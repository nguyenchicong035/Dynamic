using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class ToolUses(bool Premium, DateTimeOffset ResetsAt, IReadOnlyCollection<string> UsedUp) : IEquatable<ToolUses>
{
	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly IReadOnlyCollection<string> m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ToolUses);
		}
	}

	public bool Premium
	{
		[CompilerGenerated]
		get
		{
			return this.Premium;
		}
		[CompilerGenerated]
		init
		{
			this.Premium = value;
		}
	}

	public DateTimeOffset ResetsAt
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

	public IReadOnlyCollection<string> UsedUp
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

	public ToolUses(bool Premium, DateTimeOffset ResetsAt, IReadOnlyCollection<string> UsedUp)
	{
		this.m_A = Premium;
		this.m_A = ResetsAt;
		this.m_A = UsedUp;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DP());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dp());
		P_0.Append(Premium.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DQ());
		P_0.Append(ResetsAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dq());
		P_0.Append(UsedUp);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ToolUses? left, ToolUses? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ToolUses? left, ToolUses? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Premium)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyCollection<string>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ToolUses);
	}

	[CompilerGenerated]
	public bool Equals(ToolUses? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.Premium, other.Premium) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyCollection<string>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ToolUses(ToolUses original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Premium, out DateTimeOffset ResetsAt, out IReadOnlyCollection<string> UsedUp)
	{
		Premium = this.Premium;
		ResetsAt = this.ResetsAt;
		UsedUp = this.UsedUp;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class UsageWindow(double LeftPercent, DateTimeOffset ResetsAt) : IEquatable<UsageWindow>
{
	[CompilerGenerated]
	private readonly double m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(UsageWindow);
		}
	}

	public double LeftPercent
	{
		[CompilerGenerated]
		get
		{
			return this.LeftPercent;
		}
		[CompilerGenerated]
		init
		{
			this.LeftPercent = value;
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

	public UsageWindow(double LeftPercent, DateTimeOffset ResetsAt)
	{
		this.m_A = LeftPercent;
		this.m_A = ResetsAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ha());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hB());
		P_0.Append(LeftPercent.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DQ());
		P_0.Append(ResetsAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(UsageWindow? left, UsageWindow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(UsageWindow? left, UsageWindow? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.LeftPercent)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as UsageWindow);
	}

	[CompilerGenerated]
	public bool Equals(UsageWindow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(this.LeftPercent, other.LeftPercent))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private UsageWindow(UsageWindow original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out double LeftPercent, out DateTimeOffset ResetsAt)
	{
		LeftPercent = this.LeftPercent;
		ResetsAt = this.ResetsAt;
	}
}

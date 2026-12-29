using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentUsage(string Agent, UsageWindow? FiveHour, UsageWindow? Week) : IEquatable<AgentUsage>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly UsageWindow? m_A;

	[CompilerGenerated]
	private readonly UsageWindow? a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentUsage);
		}
	}

	public string Agent
	{
		[CompilerGenerated]
		get
		{
			return this.Agent;
		}
		[CompilerGenerated]
		init
		{
			this.Agent = value;
		}
	}

	public UsageWindow? FiveHour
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

	public UsageWindow? Week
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

	public AgentUsage(string Agent, UsageWindow? FiveHour, UsageWindow? Week)
	{
		this.m_A = Agent;
		this.m_A = FiveHour;
		a = Week;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hb());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fO());
		P_0.Append((object?)Agent);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hC());
		P_0.Append(FiveHour);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hc());
		P_0.Append(Week);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentUsage? left, AgentUsage? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentUsage? left, AgentUsage? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Agent)) * -1521134295 + EqualityComparer<UsageWindow>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<UsageWindow>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentUsage);
	}

	[CompilerGenerated]
	public bool Equals(AgentUsage? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Agent, other.Agent) && EqualityComparer<UsageWindow>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<UsageWindow>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentUsage(AgentUsage original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Agent, out UsageWindow? FiveHour, out UsageWindow? Week)
	{
		Agent = this.Agent;
		FiveHour = this.FiveHour;
		Week = this.Week;
	}
}

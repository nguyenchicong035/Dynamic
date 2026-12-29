using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentSession(string Id, string Agent, string ProjectName, string? Entrypoint, long HostWindow, string? HostProcess, AgentSessionState State, DateTimeOffset UpdatedAt) : IEquatable<AgentSession>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly AgentSessionState m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset a;

	[CompilerGenerated]
	private readonly PhoneAgentInfo? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentSession);
		}
	}

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return this.Id;
		}
		[CompilerGenerated]
		init
		{
			this.Id = value;
		}
	}

	public string Agent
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

	public string ProjectName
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

	public string? Entrypoint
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

	public long HostWindow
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

	public string? HostProcess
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

	public AgentSessionState State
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

	public DateTimeOffset UpdatedAt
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

	public DateTimeOffset StateSince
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

	public PhoneAgentInfo? Phone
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

	public AgentSession(string Id, string Agent, string ProjectName, string? Entrypoint, long HostWindow, string? HostProcess, AgentSessionState State, DateTimeOffset UpdatedAt)
	{
		this.m_A = Id;
		this.a = Agent;
		B = ProjectName;
		b = Entrypoint;
		this.m_A = HostWindow;
		C = HostProcess;
		this.m_A = State;
		this.m_A = UpdatedAt;
		a = UpdatedAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gp());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bv());
		P_0.Append((object?)Id);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GQ());
		P_0.Append((object?)Agent);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gq());
		P_0.Append((object?)ProjectName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GR());
		P_0.Append((object?)Entrypoint);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gr());
		P_0.Append(HostWindow.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GS());
		P_0.Append((object?)HostProcess);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gs());
		P_0.Append(State.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GT());
		P_0.Append(UpdatedAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gt());
		P_0.Append(StateSince.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GU());
		P_0.Append(Phone);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentSession? left, AgentSession? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentSession? left, AgentSession? right)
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
		return (((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<AgentSessionState>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<PhoneAgentInfo>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentSession);
	}

	[CompilerGenerated]
	public bool Equals(AgentSession? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<AgentSessionState>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(a, other.a))
			{
				return EqualityComparer<PhoneAgentInfo>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentSession(AgentSession original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		b = original.b;
		this.m_A = original.m_A;
		C = original.C;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Agent, out string ProjectName, out string? Entrypoint, out long HostWindow, out string? HostProcess, out AgentSessionState State, out DateTimeOffset UpdatedAt)
	{
		Id = this.Id;
		Agent = this.Agent;
		ProjectName = this.ProjectName;
		Entrypoint = this.Entrypoint;
		HostWindow = this.HostWindow;
		HostProcess = this.HostProcess;
		State = this.State;
		UpdatedAt = this.UpdatedAt;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class IslandSnapshot(IReadOnlyList<AgentSession> Sessions, IReadOnlyList<PendingPermission> Pending) : IEquatable<IslandSnapshot>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<AgentSession, bool> A;

		internal bool A(AgentSession P_0)
		{
			AgentSessionState state = P_0.State;
			if ((uint)(state - 2) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private readonly IReadOnlyList<AgentSession> m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<PendingPermission> m_A;

	public static readonly IslandSnapshot Empty = new IslandSnapshot(Array.Empty<AgentSession>(), Array.Empty<PendingPermission>());

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(IslandSnapshot);
		}
	}

	public IReadOnlyList<AgentSession> Sessions
	{
		[CompilerGenerated]
		get
		{
			return this.Sessions;
		}
		[CompilerGenerated]
		init
		{
			this.Sessions = value;
		}
	}

	public IReadOnlyList<PendingPermission> Pending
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

	public bool HasAttention
	{
		get
		{
			if (Pending.Count <= 0)
			{
				return Sessions.Any(delegate(AgentSession P_0)
				{
					AgentSessionState state = P_0.State;
					return (uint)(state - 2) <= 1u;
				});
			}
			return true;
		}
	}

	public IslandSnapshot(IReadOnlyList<AgentSession> Sessions, IReadOnlyList<PendingPermission> Pending)
	{
		this.m_A = Sessions;
		this.m_A = Pending;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gb());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gC());
		P_0.Append(Sessions);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DJ());
		P_0.Append(Pending);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gc());
		P_0.Append(HasAttention.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(IslandSnapshot? left, IslandSnapshot? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IslandSnapshot? left, IslandSnapshot? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<AgentSession>>.Default.GetHashCode(this.Sessions)) * -1521134295 + EqualityComparer<IReadOnlyList<PendingPermission>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IslandSnapshot);
	}

	[CompilerGenerated]
	public bool Equals(IslandSnapshot? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<AgentSession>>.Default.Equals(this.Sessions, other.Sessions))
			{
				return EqualityComparer<IReadOnlyList<PendingPermission>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IslandSnapshot(IslandSnapshot original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<AgentSession> Sessions, out IReadOnlyList<PendingPermission> Pending)
	{
		Sessions = this.Sessions;
		Pending = this.Pending;
	}
}

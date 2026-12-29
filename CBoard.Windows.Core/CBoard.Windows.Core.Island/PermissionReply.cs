using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class PermissionReply(PermissionDecision Decision, string? Answers = null) : IEquatable<PermissionReply>
{
	[CompilerGenerated]
	private readonly PermissionDecision m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PermissionReply);
		}
	}

	public PermissionDecision Decision
	{
		[CompilerGenerated]
		get
		{
			return this.Decision;
		}
		[CompilerGenerated]
		init
		{
			this.Decision = value;
		}
	}

	public string? Answers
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

	public PermissionReply(PermissionDecision Decision, string? Answers = null)
	{
		this.m_A = Decision;
		this.m_A = Answers;
		base._002Ector();
	}

	public static implicit operator PermissionReply(PermissionDecision decision)
	{
		return new PermissionReply(decision);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ja());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JB());
		P_0.Append(Decision.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jb());
		P_0.Append((object?)Answers);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PermissionReply? left, PermissionReply? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PermissionReply? left, PermissionReply? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PermissionDecision>.Default.GetHashCode(this.Decision)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PermissionReply);
	}

	[CompilerGenerated]
	public bool Equals(PermissionReply? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<PermissionDecision>.Default.Equals(this.Decision, other.Decision))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PermissionReply(PermissionReply original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out PermissionDecision Decision, out string? Answers)
	{
		Decision = this.Decision;
		Answers = this.Answers;
	}
}

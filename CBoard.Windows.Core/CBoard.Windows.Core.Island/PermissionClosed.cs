using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class PermissionClosed(PendingPermission Request, string By, string? Sref, PermissionDecision? Decision = null, bool Answered = false) : IEquatable<PermissionClosed>
{
	[CompilerGenerated]
	private readonly PendingPermission m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly PermissionDecision? m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PermissionClosed);
		}
	}

	public PendingPermission Request
	{
		[CompilerGenerated]
		get
		{
			return this.Request;
		}
		[CompilerGenerated]
		init
		{
			this.Request = value;
		}
	}

	public string By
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

	public string? Sref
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

	public PermissionDecision? Decision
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

	public bool Answered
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

	public PermissionClosed(PendingPermission Request, string By, string? Sref, PermissionDecision? Decision = null, bool Answered = false)
	{
		this.m_A = Request;
		this.m_A = By;
		a = Sref;
		this.m_A = Decision;
		this.m_A = Answered;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gy());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GZ());
		P_0.Append(Request);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gz());
		P_0.Append((object?)By);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gA());
		P_0.Append((object?)Sref);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ga());
		P_0.Append(Decision.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gB());
		P_0.Append(Answered.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PermissionClosed? left, PermissionClosed? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PermissionClosed? left, PermissionClosed? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PendingPermission>.Default.GetHashCode(this.Request)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<PermissionDecision?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PermissionClosed);
	}

	[CompilerGenerated]
	public bool Equals(PermissionClosed? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<PendingPermission>.Default.Equals(this.Request, other.Request) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<PermissionDecision?>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PermissionClosed(PermissionClosed original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out PendingPermission Request, out string By, out string? Sref, out PermissionDecision? Decision, out bool Answered)
	{
		Request = this.Request;
		By = this.By;
		Sref = this.Sref;
		Decision = this.Decision;
		Answered = this.Answered;
	}
}

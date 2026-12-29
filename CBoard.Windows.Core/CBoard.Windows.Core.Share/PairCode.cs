using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class PairCode(Uri Link, DateTimeOffset ExpiresAt) : IEquatable<PairCode>
{
	[CompilerGenerated]
	private readonly Uri m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PairCode);
		}
	}

	public Uri Link
	{
		[CompilerGenerated]
		get
		{
			return this.Link;
		}
		[CompilerGenerated]
		init
		{
			this.Link = value;
		}
	}

	public DateTimeOffset ExpiresAt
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

	public PairCode(Uri Link, DateTimeOffset ExpiresAt)
	{
		this.m_A = Link;
		this.m_A = ExpiresAt;
		base._002Ector();
	}

	public static Uri LinkFor(string uid, string secret, string pcName)
	{
		return new Uri(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dr() + Uri.EscapeDataString(uid) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DS() + Uri.EscapeDataString(secret) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ds() + Uri.EscapeDataString(pcName));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DT());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dt());
		P_0.Append(Link);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		P_0.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PairCode? left, PairCode? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PairCode? left, PairCode? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(this.Link)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PairCode);
	}

	[CompilerGenerated]
	public bool Equals(PairCode? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Uri>.Default.Equals(this.Link, other.Link))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PairCode(PairCode original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out Uri Link, out DateTimeOffset ExpiresAt)
	{
		Link = this.Link;
		ExpiresAt = this.ExpiresAt;
	}
}

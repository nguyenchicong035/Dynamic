using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public sealed class PinCheck(string? Token, string? Error, int? Left = null, DateTimeOffset? Until = null, bool Counted = false) : IEquatable<PinCheck>
{
	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly int? m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PinCheck);
		}
	}

	public string? Token
	{
		[CompilerGenerated]
		get
		{
			return this.Token;
		}
		[CompilerGenerated]
		init
		{
			this.Token = value;
		}
	}

	public string? Error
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

	public int? Left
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

	public DateTimeOffset? Until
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

	public bool Counted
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

	public PinCheck(string? Token, string? Error, int? Left = null, DateTimeOffset? Until = null, bool Counted = false)
	{
		this.m_A = Token;
		a = Error;
		this.m_A = Left;
		this.m_A = Until;
		this.m_A = Counted;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dl());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dM());
		P_0.Append((object?)Token);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dm());
		P_0.Append((object?)Error);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dN());
		P_0.Append(Left.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dn());
		P_0.Append(Until.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dO());
		P_0.Append(Counted.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PinCheck? left, PinCheck? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PinCheck? left, PinCheck? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Token)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PinCheck);
	}

	[CompilerGenerated]
	public bool Equals(PinCheck? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Token, other.Token) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PinCheck(PinCheck original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string? Token, out string? Error, out int? Left, out DateTimeOffset? Until, out bool Counted)
	{
		Token = this.Token;
		Error = this.Error;
		Left = this.Left;
		Until = this.Until;
		Counted = this.Counted;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Crypto;

public sealed class AgentCiphertext(string Epk, string Iv, string Ct) : IEquatable<AgentCiphertext>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentCiphertext);
		}
	}

	[JsonPropertyName("epk")]
	public string Epk
	{
		[CompilerGenerated]
		get
		{
			return this.Epk;
		}
		[CompilerGenerated]
		init
		{
			this.Epk = value;
		}
	}

	[JsonPropertyName("iv")]
	public string Iv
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

	[JsonPropertyName("ct")]
	public string Ct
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

	public AgentCiphertext(string Epk, string Iv, string Ct)
	{
		this.m_A = Epk;
		a = Iv;
		B = Ct;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jt());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jU());
		P_0.Append((object?)Epk);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ju());
		P_0.Append((object?)Iv);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jV());
		P_0.Append((object?)Ct);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentCiphertext? left, AgentCiphertext? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentCiphertext? left, AgentCiphertext? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Epk)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentCiphertext);
	}

	[CompilerGenerated]
	public bool Equals(AgentCiphertext? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Epk, other.Epk) && EqualityComparer<string>.Default.Equals(a, other.a))
			{
				return EqualityComparer<string>.Default.Equals(B, other.B);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentCiphertext(AgentCiphertext original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Epk, out string Iv, out string Ct)
	{
		Epk = this.Epk;
		Iv = this.Iv;
		Ct = this.Ct;
	}
}

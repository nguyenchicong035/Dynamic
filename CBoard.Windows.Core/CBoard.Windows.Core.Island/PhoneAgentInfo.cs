using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class PhoneAgentInfo(string Sref, string Kind, string Root, string Rel, string? End = null, int? Code = null) : IEquatable<PhoneAgentInfo>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly int? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PhoneAgentInfo);
		}
	}

	public string Sref
	{
		[CompilerGenerated]
		get
		{
			return this.Sref;
		}
		[CompilerGenerated]
		init
		{
			this.Sref = value;
		}
	}

	public string Kind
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

	public string Root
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

	public string Rel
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

	public string? End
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

	public int? Code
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

	public PhoneAgentInfo(string Sref, string Kind, string Root, string Rel, string? End = null, int? Code = null)
	{
		this.m_A = Sref;
		a = Kind;
		B = Root;
		b = Rel;
		C = End;
		this.m_A = Code;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jG());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cq());
		P_0.Append((object?)Sref);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cR());
		P_0.Append((object?)Kind);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jg());
		P_0.Append((object?)Root);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jH());
		P_0.Append((object?)Rel);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jh());
		P_0.Append((object?)End);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jI());
		P_0.Append(Code.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PhoneAgentInfo? left, PhoneAgentInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PhoneAgentInfo? left, PhoneAgentInfo? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sref)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PhoneAgentInfo);
	}

	[CompilerGenerated]
	public bool Equals(PhoneAgentInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Sref, other.Sref) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C))
			{
				return EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PhoneAgentInfo(PhoneAgentInfo original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
		C = original.C;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Sref, out string Kind, out string Root, out string Rel, out string? End, out int? Code)
	{
		Sref = this.Sref;
		Kind = this.Kind;
		Root = this.Root;
		Rel = this.Rel;
		End = this.End;
		Code = this.Code;
	}
}

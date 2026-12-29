using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class RemoteSessionInfo(string Sref, string Kind, string Browser, string Email, DateTimeOffset CreatedAt, DateTimeOffset LastAt, bool Approved, string? Pub = null) : IEquatable<RemoteSessionInfo>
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
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset a;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RemoteSessionInfo);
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
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public string Browser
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

	public string Email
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

	public DateTimeOffset CreatedAt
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

	public DateTimeOffset LastAt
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

	public bool Approved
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

	public string? Pub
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

	public RemoteSessionInfo(string Sref, string Kind, string Browser, string Email, DateTimeOffset CreatedAt, DateTimeOffset LastAt, bool Approved, string? Pub = null)
	{
		this.m_A = Sref;
		this.a = Kind;
		B = Browser;
		b = Email;
		this.m_A = CreatedAt;
		a = LastAt;
		this.m_A = Approved;
		C = Pub;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cQ());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cr());
		P_0.Append((object?)Browser);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cS());
		P_0.Append((object?)Email);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cs());
		P_0.Append(CreatedAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cd());
		P_0.Append(LastAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cT());
		P_0.Append(Approved.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ct());
		P_0.Append((object?)Pub);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RemoteSessionInfo? left, RemoteSessionInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RemoteSessionInfo? left, RemoteSessionInfo? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sref)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RemoteSessionInfo);
	}

	[CompilerGenerated]
	public bool Equals(RemoteSessionInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Sref, other.Sref) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(C, other.C);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RemoteSessionInfo(RemoteSessionInfo original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		b = original.b;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		C = original.C;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Sref, out string Kind, out string Browser, out string Email, out DateTimeOffset CreatedAt, out DateTimeOffset LastAt, out bool Approved, out string? Pub)
	{
		Sref = this.Sref;
		Kind = this.Kind;
		Browser = this.Browser;
		Email = this.Email;
		CreatedAt = this.CreatedAt;
		LastAt = this.LastAt;
		Approved = this.Approved;
		Pub = this.Pub;
	}
}

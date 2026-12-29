using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class SentFile(string Code, Uri Url, string Name, DateTimeOffset ExpiresAt, string? Text = null) : IEquatable<SentFile>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly Uri m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SentFile);
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return this.Code;
		}
		[CompilerGenerated]
		init
		{
			this.Code = value;
		}
	}

	public Uri Url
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

	public string Name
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

	public string? Text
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

	public SentFile(string Code, Uri Url, string Name, DateTimeOffset ExpiresAt, string? Text = null)
	{
		this.m_A = Code;
		this.m_A = Url;
		a = Name;
		this.m_A = ExpiresAt;
		B = Text;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dc());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
		P_0.Append((object?)Code);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DD());
		P_0.Append(Url);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		P_0.Append((object?)Name);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		P_0.Append(ExpiresAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bw());
		P_0.Append((object?)Text);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SentFile? left, SentFile? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SentFile? left, SentFile? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code)) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SentFile);
	}

	[CompilerGenerated]
	public bool Equals(SentFile? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Code, other.Code) && EqualityComparer<Uri>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(B, other.B);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SentFile(SentFile original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		B = original.B;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Code, out Uri Url, out string Name, out DateTimeOffset ExpiresAt, out string? Text)
	{
		Code = this.Code;
		Url = this.Url;
		Name = this.Name;
		ExpiresAt = this.ExpiresAt;
		Text = this.Text;
	}
}

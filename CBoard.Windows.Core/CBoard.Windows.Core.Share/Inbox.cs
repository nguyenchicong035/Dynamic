using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class Inbox(string Id, Uri Url, DateTimeOffset ExpiresAt) : IEquatable<Inbox>
{
	[CompilerGenerated]
	private readonly string m_A;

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
			return typeof(Inbox);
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

	public Inbox(string Id, Uri Url, DateTimeOffset ExpiresAt)
	{
		this.m_A = Id;
		this.m_A = Url;
		this.m_A = ExpiresAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DG());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DD());
		P_0.Append(Url);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		P_0.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Inbox? left, Inbox? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(Inbox? left, Inbox? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as Inbox);
	}

	[CompilerGenerated]
	public bool Equals(Inbox? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<Uri>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private Inbox(Inbox original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out Uri Url, out DateTimeOffset ExpiresAt)
	{
		Id = this.Id;
		Url = this.Url;
		ExpiresAt = this.ExpiresAt;
	}
}

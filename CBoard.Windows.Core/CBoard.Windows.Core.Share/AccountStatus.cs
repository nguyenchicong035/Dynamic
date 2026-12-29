using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class AccountStatus(string? Email, bool SignedIn, bool Premium, DateTimeOffset? PeriodEnd, string? DeviceToken, DateTimeOffset? DeviceTokenExpiresAt, string? Name = null, string? Avatar = null, string? FriendCode = null, bool ShowInvite = true, string? Uid = null) : IEquatable<AccountStatus>
{
	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly bool a;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly DateTimeOffset? a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly bool B;

	[CompilerGenerated]
	private readonly string? c;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AccountStatus);
		}
	}

	public string? Email
	{
		[CompilerGenerated]
		get
		{
			return this.Email;
		}
		[CompilerGenerated]
		init
		{
			this.Email = value;
		}
	}

	public bool SignedIn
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

	public bool Premium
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

	public DateTimeOffset? PeriodEnd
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

	public string? DeviceToken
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

	public DateTimeOffset? DeviceTokenExpiresAt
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

	public string? Name
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
		[CompilerGenerated]
		init
		{
			this.B = value;
		}
	}

	public string? Avatar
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

	public string? FriendCode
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

	public bool ShowInvite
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

	public string? Uid
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
		[CompilerGenerated]
		init
		{
			c = value;
		}
	}

	public AccountStatus(string? Email, bool SignedIn, bool Premium, DateTimeOffset? PeriodEnd, string? DeviceToken, DateTimeOffset? DeviceTokenExpiresAt, string? Name = null, string? Avatar = null, string? FriendCode = null, bool ShowInvite = true, string? Uid = null)
	{
		this.m_A = Email;
		this.m_A = SignedIn;
		this.a = Premium;
		this.m_A = PeriodEnd;
		this.a = DeviceToken;
		a = DeviceTokenExpiresAt;
		this.B = Name;
		b = Avatar;
		C = FriendCode;
		B = ShowInvite;
		c = Uid;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dk());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DL());
		P_0.Append((object?)Email);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dl());
		P_0.Append(SignedIn.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DM());
		P_0.Append(Premium.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dm());
		P_0.Append(PeriodEnd.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DN());
		P_0.Append((object?)DeviceToken);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dn());
		P_0.Append(DeviceTokenExpiresAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		P_0.Append((object?)Name);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bn());
		P_0.Append((object?)Avatar);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DO());
		P_0.Append((object?)FriendCode);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Do());
		P_0.Append(ShowInvite.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BW());
		P_0.Append((object?)Uid);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AccountStatus? left, AccountStatus? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AccountStatus? left, AccountStatus? right)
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
		return ((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Email)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AccountStatus);
	}

	[CompilerGenerated]
	public bool Equals(AccountStatus? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Email, other.Email) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<DateTimeOffset?>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<bool>.Default.Equals(B, other.B))
			{
				return EqualityComparer<string>.Default.Equals(c, other.c);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AccountStatus(AccountStatus original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		this.a = original.a;
		a = original.a;
		this.B = original.B;
		b = original.b;
		C = original.C;
		B = original.B;
		c = original.c;
	}

	[CompilerGenerated]
	public void Deconstruct(out string? Email, out bool SignedIn, out bool Premium, out DateTimeOffset? PeriodEnd, out string? DeviceToken, out DateTimeOffset? DeviceTokenExpiresAt, out string? Name, out string? Avatar, out string? FriendCode, out bool ShowInvite, out string? Uid)
	{
		Email = this.Email;
		SignedIn = this.SignedIn;
		Premium = this.Premium;
		PeriodEnd = this.PeriodEnd;
		DeviceToken = this.DeviceToken;
		DeviceTokenExpiresAt = this.DeviceTokenExpiresAt;
		Name = this.Name;
		Avatar = this.Avatar;
		FriendCode = this.FriendCode;
		ShowInvite = this.ShowInvite;
		Uid = this.Uid;
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record RemoteApproval : FriendsMessage
{
	public string Sref
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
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

	public DateTimeOffset At
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
		[CompilerGenerated]
		init
		{
			A = value;
		}
	}

	public DateTimeOffset ExpiresAt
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly DateTimeOffset A;

	[CompilerGenerated]
	private readonly DateTimeOffset a;

	[CompilerGenerated]
	private readonly string? C;

	public RemoteApproval(string Sref, string Kind, string Browser, string Email, DateTimeOffset At, DateTimeOffset ExpiresAt, string? Pub = null)
	{
		this.A = Sref;
		this.a = Kind;
		B = Browser;
		b = Email;
		A = At;
		a = ExpiresAt;
		C = Pub;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lH());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		if (base.PrintMembers(builder))
		{
			builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iH());
		}
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cq());
		builder.Append((object?)Sref);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cR());
		builder.Append((object?)Kind);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cr());
		builder.Append((object?)Browser);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cS());
		builder.Append((object?)Email);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BU());
		builder.Append(At.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		builder.Append(ExpiresAt.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ct());
		builder.Append((object?)Pub);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Sref, out string Kind, out string Browser, out string Email, out DateTimeOffset At, out DateTimeOffset ExpiresAt, out string? Pub)
	{
		Sref = this.Sref;
		Kind = this.Kind;
		Browser = this.Browser;
		Email = this.Email;
		At = this.At;
		ExpiresAt = this.ExpiresAt;
		Pub = this.Pub;
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record FriendFileOffer : FriendsMessage
{
	public string From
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

	public string Code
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

	public string Name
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

	public long Size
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

	public DateTimeOffset ExpiresAt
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

	public bool IsText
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly long A;

	[CompilerGenerated]
	private readonly DateTimeOffset A;

	[CompilerGenerated]
	private readonly bool A;

	public FriendFileOffer(string From, string Code, string Name, long Size, DateTimeOffset ExpiresAt, bool IsText = false)
	{
		this.A = From;
		a = Code;
		B = Name;
		this.A = Size;
		this.A = ExpiresAt;
		A = IsText;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kH());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kE());
		builder.Append((object?)From);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jI());
		builder.Append((object?)Code);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		builder.Append((object?)Name);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DF());
		builder.Append(Size.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
		builder.Append(ExpiresAt.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Df());
		builder.Append(IsText.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string From, out string Code, out string Name, out long Size, out DateTimeOffset ExpiresAt, out bool IsText)
	{
		From = this.From;
		Code = this.Code;
		Name = this.Name;
		Size = this.Size;
		ExpiresAt = this.ExpiresAt;
		IsText = this.IsText;
	}
}

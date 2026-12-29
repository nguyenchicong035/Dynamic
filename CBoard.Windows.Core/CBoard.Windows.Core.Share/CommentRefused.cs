using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record CommentRefused : FriendsMessage
{
	public string Code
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

	public string? Uid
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

	public string? Nonce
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly string? B;

	public CommentRefused(string Code, string? Uid, string? Nonce)
	{
		A = Code;
		a = Uid;
		B = Nonce;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kD());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
		builder.Append((object?)Code);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BW());
		builder.Append((object?)Uid);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EW());
		builder.Append((object?)Nonce);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Code, out string? Uid, out string? Nonce)
	{
		Code = this.Code;
		Uid = this.Uid;
		Nonce = this.Nonce;
	}
}

using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record CommentAdded : FriendsMessage
{
	public string Uid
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

	public StoryComment Comment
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

	public string? Nonce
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

	public bool Mine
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
	private readonly StoryComment A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly bool A;

	public CommentAdded(string Uid, StoryComment Comment, string? Nonce = null, bool Mine = false)
	{
		this.A = Uid;
		this.A = Comment;
		a = Nonce;
		A = Mine;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kB());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bm());
		builder.Append((object?)Uid);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kb());
		builder.Append(Comment);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EW());
		builder.Append((object?)Nonce);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kC());
		builder.Append(Mine.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out StoryComment Comment, out string? Nonce, out bool Mine)
	{
		Uid = this.Uid;
		Comment = this.Comment;
		Nonce = this.Nonce;
		Mine = this.Mine;
	}
}

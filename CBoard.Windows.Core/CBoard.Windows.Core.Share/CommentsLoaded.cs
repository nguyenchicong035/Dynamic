using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record CommentsLoaded : FriendsMessage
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

	public bool Gone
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

	public IReadOnlyList<StoryComment> Comments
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
	private readonly bool A;

	[CompilerGenerated]
	private readonly IReadOnlyList<StoryComment> A;

	public CommentsLoaded(string Uid, bool Gone, IReadOnlyList<StoryComment> Comments)
	{
		this.A = Uid;
		this.A = Gone;
		A = Comments;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kA());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ka());
		builder.Append(Gone.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kx());
		builder.Append(Comments);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out bool Gone, out IReadOnlyList<StoryComment> Comments)
	{
		Uid = this.Uid;
		Gone = this.Gone;
		Comments = this.Comments;
	}
}

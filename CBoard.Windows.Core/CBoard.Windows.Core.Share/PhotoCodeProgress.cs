using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record PhotoCodeProgress : FriendsMessage
{
	public string State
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

	public int? Progress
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

	public bool Video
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
	private readonly int? A;

	[CompilerGenerated]
	private readonly bool A;

	public PhotoCodeProgress(string State, int? Progress, bool Video = false)
	{
		this.A = State;
		this.A = Progress;
		A = Video;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kG());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CQ());
		builder.Append((object?)State);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kg());
		builder.Append(Progress.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bp());
		builder.Append(Video.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string State, out int? Progress, out bool Video)
	{
		State = this.State;
		Progress = this.Progress;
		Video = this.Video;
	}
}

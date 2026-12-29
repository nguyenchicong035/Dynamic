using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record GardenStateReceived : FriendsMessage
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

	public long Rev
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

	public string? Garden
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

	public IReadOnlyList<string> Acked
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
	private readonly long A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> A;

	public GardenStateReceived(string Uid, long Rev, string? Garden, IReadOnlyList<string> Acked)
	{
		this.A = Uid;
		this.A = Rev;
		a = Garden;
		A = Acked;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kp());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kQ());
		builder.Append(Rev.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BQ());
		builder.Append((object?)Garden);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kq());
		builder.Append(Acked);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out long Rev, out string? Garden, out IReadOnlyList<string> Acked)
	{
		Uid = this.Uid;
		Rev = this.Rev;
		Garden = this.Garden;
		Acked = this.Acked;
	}
}

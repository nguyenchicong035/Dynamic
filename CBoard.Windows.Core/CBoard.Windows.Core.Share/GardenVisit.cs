using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record GardenVisit : FriendsMessage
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

	public GardenSnapshot? Garden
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

	public DateTimeOffset? At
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

	public bool Off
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

	public DateTimeOffset? NudgedAt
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly GardenSnapshot? A;

	[CompilerGenerated]
	private readonly DateTimeOffset? A;

	[CompilerGenerated]
	private readonly bool A;

	[CompilerGenerated]
	private readonly DateTimeOffset? a;

	public GardenVisit(string Uid, GardenSnapshot? Garden, DateTimeOffset? At, bool Off, DateTimeOffset? NudgedAt)
	{
		this.A = Uid;
		this.A = Garden;
		this.A = At;
		A = Off;
		a = NudgedAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kN());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BQ());
		builder.Append(Garden);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BU());
		builder.Append(At.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kn());
		builder.Append(Off.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kO());
		builder.Append(NudgedAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out GardenSnapshot? Garden, out DateTimeOffset? At, out bool Off, out DateTimeOffset? NudgedAt)
	{
		Uid = this.Uid;
		Garden = this.Garden;
		At = this.At;
		Off = this.Off;
		NudgedAt = this.NudgedAt;
	}
}

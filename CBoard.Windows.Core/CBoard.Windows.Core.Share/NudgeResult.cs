using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record NudgeResult : FriendsMessage
{
	public string To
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

	public bool Sent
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

	public bool? Seen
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

	public DateTimeOffset Next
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
	private readonly bool A;

	[CompilerGenerated]
	private readonly bool? A;

	[CompilerGenerated]
	private readonly DateTimeOffset A;

	[CompilerGenerated]
	private readonly DateTimeOffset a;

	public NudgeResult(string To, bool Sent, bool? Seen, DateTimeOffset At, DateTimeOffset Next)
	{
		this.A = To;
		this.A = Sent;
		this.A = Seen;
		A = At;
		a = Next;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ko());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kj());
		builder.Append((object?)To);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kP());
		builder.Append(Sent.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kK());
		builder.Append(Seen.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BU());
		builder.Append(At.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dw());
		builder.Append(Next.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string To, out bool Sent, out bool? Seen, out DateTimeOffset At, out DateTimeOffset Next)
	{
		To = this.To;
		Sent = this.Sent;
		Seen = this.Seen;
		At = this.At;
		Next = this.Next;
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record NudgeReceived : FriendsMessage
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

	public string Pet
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly DateTimeOffset A;

	public NudgeReceived(string From, string Pet, DateTimeOffset At)
	{
		this.A = From;
		a = Pet;
		A = At;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kl());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kM());
		builder.Append((object?)Pet);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BU());
		builder.Append(At.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string From, out string Pet, out DateTimeOffset At)
	{
		From = this.From;
		Pet = this.Pet;
		At = this.At;
	}
}

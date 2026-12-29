using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record AgentHistoryAsk : FriendsMessage
{
	public string Sref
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

	public string? Before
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

	public string? Agent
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

	public AgentHistoryAsk(string Sref, string? Before, string? Agent)
	{
		A = Sref;
		a = Before;
		B = Agent;
		base._002Ector();
	}

	public override string ToString()
	{
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KR();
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kp());
		builder.Append((object?)Before);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GQ());
		builder.Append((object?)Agent);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Sref, out string? Before, out string? Agent)
	{
		Sref = this.Sref;
		Before = this.Before;
		Agent = this.Agent;
	}
}

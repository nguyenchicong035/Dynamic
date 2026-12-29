using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record AgentChatAsk : FriendsMessage
{
	public string Ref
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

	public string Sref
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public string? Before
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

	public bool Watch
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

	public bool History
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
	private readonly string a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly bool A;

	[CompilerGenerated]
	private readonly bool a;

	public AgentChatAsk(string Ref, string Sref, string? Before, bool Watch, bool History = false)
	{
		this.A = Ref;
		this.a = Sref;
		B = Before;
		A = Watch;
		a = History;
		base._002Ector();
	}

	public override string ToString()
	{
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ko();
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		if (base.PrintMembers(builder))
		{
			builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iH());
		}
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KP());
		builder.Append((object?)Ref);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gA());
		builder.Append((object?)Sref);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kp());
		builder.Append((object?)Before);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KQ());
		builder.Append(Watch.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kq());
		builder.Append(History.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Ref, out string Sref, out string? Before, out bool Watch, out bool History)
	{
		Ref = this.Ref;
		Sref = this.Sref;
		Before = this.Before;
		Watch = this.Watch;
		History = this.History;
	}
}

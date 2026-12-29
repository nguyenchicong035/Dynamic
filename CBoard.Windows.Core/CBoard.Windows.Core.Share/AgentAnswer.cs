using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Crypto;

namespace CBoard.Windows.Core.Share;

public sealed record AgentAnswer : FriendsMessage
{
	public string Req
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
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public AgentAnswerCiphertext Enc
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
	private readonly AgentAnswerCiphertext A;

	public AgentAnswer(string Req, string Sref, AgentAnswerCiphertext Enc)
	{
		this.A = Req;
		a = Sref;
		A = Enc;
		base._002Ector();
	}

	public override string ToString()
	{
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KN();
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		if (base.PrintMembers(builder))
		{
			builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iH());
		}
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kn());
		builder.Append((object?)Req);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gA());
		builder.Append((object?)Sref);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KO());
		builder.Append(Enc);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Req, out string Sref, out AgentAnswerCiphertext Enc)
	{
		Req = this.Req;
		Sref = this.Sref;
		Enc = this.Enc;
	}
}

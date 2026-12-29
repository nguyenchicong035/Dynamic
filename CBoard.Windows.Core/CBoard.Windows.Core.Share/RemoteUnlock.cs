using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record RemoteUnlock : FriendsMessage
{
	public string Req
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

	public string Pin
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
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	public RemoteUnlock(string Req, string Sref, string Pin)
	{
		A = Req;
		a = Sref;
		B = Pin;
		base._002Ector();
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lj());
		defaultInterpolatedStringHandler.AppendFormatted(Req);
		defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gA());
		defaultInterpolatedStringHandler.AppendFormatted(Sref);
		defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lK());
		return defaultInterpolatedStringHandler.ToStringAndClear();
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lk());
		builder.Append((object?)Pin);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Req, out string Sref, out string Pin)
	{
		Req = this.Req;
		Sref = this.Sref;
		Pin = this.Pin;
	}
}

using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Lan;

public sealed record HelloFrame : LanClientFrame
{
	public string PairId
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

	public string SenderDeviceId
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

	public byte[] ClientNonce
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
	private readonly byte[] A;

	public HelloFrame(string PairId, string SenderDeviceId, byte[] ClientNonce)
	{
		this.A = PairId;
		a = SenderDeviceId;
		A = ClientNonce;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nj());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fe());
		builder.Append((object?)PairId);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eu());
		builder.Append((object?)SenderDeviceId);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NK());
		builder.Append(ClientNonce);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string PairId, out string SenderDeviceId, out byte[] ClientNonce)
	{
		PairId = this.PairId;
		SenderDeviceId = this.SenderDeviceId;
		ClientNonce = this.ClientNonce;
	}
}

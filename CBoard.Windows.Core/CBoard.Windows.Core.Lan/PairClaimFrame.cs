using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Lan;

public sealed record PairClaimFrame : LanClientFrame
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

	public string ClaimSecret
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

	public string SenderDeviceId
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

	public byte[] SenderPublicKey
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

	public byte[] SenderKeyProof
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

	public string SenderDisplayName
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
		}
	}

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly byte[] A;

	[CompilerGenerated]
	private readonly byte[] a;

	[CompilerGenerated]
	private readonly string b;

	public PairClaimFrame(string PairId, string ClaimSecret, string SenderDeviceId, byte[] SenderPublicKey, byte[] SenderKeyProof, string SenderDisplayName)
	{
		this.A = PairId;
		this.a = ClaimSecret;
		B = SenderDeviceId;
		A = SenderPublicKey;
		a = SenderKeyProof;
		b = SenderDisplayName;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ni());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mX());
		builder.Append((object?)ClaimSecret);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eu());
		builder.Append((object?)SenderDeviceId);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jT());
		builder.Append(SenderPublicKey);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NJ());
		builder.Append(SenderKeyProof);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ff());
		builder.Append((object?)SenderDisplayName);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string PairId, out string ClaimSecret, out string SenderDeviceId, out byte[] SenderPublicKey, out byte[] SenderKeyProof, out string SenderDisplayName)
	{
		PairId = this.PairId;
		ClaimSecret = this.ClaimSecret;
		SenderDeviceId = this.SenderDeviceId;
		SenderPublicKey = this.SenderPublicKey;
		SenderKeyProof = this.SenderKeyProof;
		SenderDisplayName = this.SenderDisplayName;
	}
}

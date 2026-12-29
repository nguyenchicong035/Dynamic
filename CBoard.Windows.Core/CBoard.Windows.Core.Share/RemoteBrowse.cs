using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record RemoteBrowse : FriendsMessage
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

	public string Token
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

	public string Root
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

	public string Path
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		init
		{
			C = value;
		}
	}

	public string After
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
		[CompilerGenerated]
		init
		{
			c = value;
		}
	}

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private readonly string c;

	public RemoteBrowse(string Req, string Sref, string Token, string Root, string Path, string After)
	{
		A = Req;
		a = Sref;
		B = Token;
		b = Root;
		C = Path;
		c = After;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lL());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kn());
		builder.Append((object?)Req);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gA());
		builder.Append((object?)Sref);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ll());
		builder.Append((object?)Token);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jg());
		builder.Append((object?)Root);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dr());
		builder.Append((object?)Path);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lM());
		builder.Append((object?)After);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Req, out string Sref, out string Token, out string Root, out string Path, out string After)
	{
		Req = this.Req;
		Sref = this.Sref;
		Token = this.Token;
		Root = this.Root;
		Path = this.Path;
		After = this.After;
	}
}

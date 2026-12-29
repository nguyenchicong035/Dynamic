using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record RoomHello : RoomMessage
{
	public DateTimeOffset Now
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

	public TimeSpan Burn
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

	public string Name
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

	public string Admin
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

	public string Me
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

	public IReadOnlyList<IncensePerson> People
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

	public IReadOnlyList<IncenseStick> Sticks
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
	private readonly DateTimeOffset A;

	[CompilerGenerated]
	private readonly TimeSpan A;

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly IReadOnlyList<IncensePerson> A;

	[CompilerGenerated]
	private readonly IReadOnlyList<IncenseStick> A;

	public RoomHello(DateTimeOffset Now, TimeSpan Burn, string Name, string Admin, string Me, IReadOnlyList<IncensePerson> People, IReadOnlyList<IncenseStick> Sticks)
	{
		this.A = Now;
		this.A = Burn;
		this.A = Name;
		a = Admin;
		B = Me;
		this.A = People;
		A = Sticks;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LR());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lr());
		builder.Append(Now.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ca());
		builder.Append(Burn.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		builder.Append((object?)Name);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CX());
		builder.Append((object?)Admin);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LS());
		builder.Append((object?)Me);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cx());
		builder.Append(People);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cD());
		builder.Append(Sticks);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out DateTimeOffset Now, out TimeSpan Burn, out string Name, out string Admin, out string Me, out IReadOnlyList<IncensePerson> People, out IReadOnlyList<IncenseStick> Sticks)
	{
		Now = this.Now;
		Burn = this.Burn;
		Name = this.Name;
		Admin = this.Admin;
		Me = this.Me;
		People = this.People;
		Sticks = this.Sticks;
	}
}

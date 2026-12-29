using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record RoomLit : RoomMessage
{
	public IncenseStick Stick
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

	public IncensePerson Person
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
	private readonly IncenseStick A;

	[CompilerGenerated]
	private readonly IncensePerson A;

	public RoomLit(IncenseStick Stick, IncensePerson Person)
	{
		this.A = Stick;
		A = Person;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ls());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LT());
		builder.Append(Stick);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lt());
		builder.Append(Person);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out IncenseStick Stick, out IncensePerson Person)
	{
		Stick = this.Stick;
		Person = this.Person;
	}
}

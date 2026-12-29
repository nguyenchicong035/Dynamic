using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class Y<A, a>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	public A type => this.A;

	public a code => this.A;

	[DebuggerHidden]
	public Y(A type, a code)
	{
		this.A = type;
		this.A = code;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Y<A, a> y2 = value as Y<A, a>;
		if (this != y2)
		{
			if (y2 != null && EqualityComparer<A>.Default.Equals(this.A, y2.A))
			{
				return EqualityComparer<a>.Default.Equals(this.A, y2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-951110829 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Y();
		object[] array = new object[2];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		return string.Format(null, format, array);
	}
}
[CompilerGenerated]
internal sealed class y<A, a>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	public A type => this.A;

	public a state => this.A;

	[DebuggerHidden]
	public y(A type, a state)
	{
		this.A = type;
		this.A = state;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		y<A, a> y2 = value as y<A, a>;
		if (this != y2)
		{
			if (y2 != null && EqualityComparer<A>.Default.Equals(this.A, y2.A))
			{
				return EqualityComparer<a>.Default.Equals(this.A, y2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (604078209 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.y();
		object[] array = new object[2];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		return string.Format(null, format, array);
	}
}

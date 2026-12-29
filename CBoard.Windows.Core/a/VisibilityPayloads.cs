using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class Z<A, a>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	public A type => this.A;

	public a show => this.A;

	[DebuggerHidden]
	public Z(A type, a show)
	{
		this.A = type;
		this.A = show;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Z<A, a> z2 = value as Z<A, a>;
		if (this != z2)
		{
			if (z2 != null && EqualityComparer<A>.Default.Equals(this.A, z2.A))
			{
				return EqualityComparer<a>.Default.Equals(this.A, z2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-204232193 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Z();
		object[] array = new object[2];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		return string.Format(null, format, array);
	}
}
[CompilerGenerated]
internal sealed class z<A>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	public A type => this.A;

	[DebuggerHidden]
	public z(A type)
	{
		this.A = type;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		z<A> z2 = value as z<A>;
		if (this != z2)
		{
			if (z2 != null)
			{
				return EqualityComparer<A>.Default.Equals(this.A, z2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -21465348 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.z();
		object[] array = new object[1];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		return string.Format(null, format, array);
	}
}

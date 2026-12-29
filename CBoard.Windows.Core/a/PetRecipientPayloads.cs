using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class U<A, a>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	public A type => this.A;

	public a uid => this.A;

	[DebuggerHidden]
	public U(A type, a uid)
	{
		this.A = type;
		this.A = uid;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		U<A, a> u2 = value as U<A, a>;
		if (this != u2)
		{
			if (u2 != null && EqualityComparer<A>.Default.Equals(this.A, u2.A))
			{
				return EqualityComparer<a>.Default.Equals(this.A, u2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (383188380 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.U();
		object[] array = new object[2];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		return string.Format(null, format, array);
	}
}
[CompilerGenerated]
internal sealed class u<A, a, B>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	public A type => this.A;

	public a to => this.A;

	public B pet => this.A;

	[DebuggerHidden]
	public u(A type, a to, B pet)
	{
		this.A = type;
		this.A = to;
		this.A = pet;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		u<A, a, B> u2 = value as u<A, a, B>;
		if (this != u2)
		{
			if (u2 != null && EqualityComparer<A>.Default.Equals(this.A, u2.A) && EqualityComparer<a>.Default.Equals(this.A, u2.A))
			{
				return EqualityComparer<B>.Default.Equals(this.A, u2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-664226544 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.u();
		object[] array = new object[3];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		B val3 = this.A;
		array[2] = ((val3 != null) ? val3.ToString() : null);
		return string.Format(null, format, array);
	}
}

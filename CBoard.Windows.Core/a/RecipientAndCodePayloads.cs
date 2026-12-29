using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class X<A, a, B>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	public A type => this.A;

	public a uid => this.A;

	public B id => this.A;

	[DebuggerHidden]
	public X(A type, a uid, B id)
	{
		this.A = type;
		this.A = uid;
		this.A = id;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		X<A, a, B> x2 = value as X<A, a, B>;
		if (this != x2)
		{
			if (x2 != null && EqualityComparer<A>.Default.Equals(this.A, x2.A) && EqualityComparer<a>.Default.Equals(this.A, x2.A))
			{
				return EqualityComparer<B>.Default.Equals(this.A, x2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-254990889 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.X();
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
[CompilerGenerated]
internal sealed class x<A, a, B>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	public A type => this.A;

	public a to => this.A;

	public B code => this.A;

	[DebuggerHidden]
	public x(A type, a to, B code)
	{
		this.A = type;
		this.A = to;
		this.A = code;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		x<A, a, B> x2 = value as x<A, a, B>;
		if (this != x2)
		{
			if (x2 != null && EqualityComparer<A>.Default.Equals(this.A, x2.A) && EqualityComparer<a>.Default.Equals(this.A, x2.A))
			{
				return EqualityComparer<B>.Default.Equals(this.A, x2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-1749483898 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.x();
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

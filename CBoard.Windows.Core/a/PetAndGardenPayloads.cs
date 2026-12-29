using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class T<A, a, B, b>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly b A;

	public A type => this.A;

	public a to => this.A;

	public B pet => this.A;

	public b face => this.A;

	[DebuggerHidden]
	public T(A type, a to, B pet, b face)
	{
		this.A = type;
		this.A = to;
		this.A = pet;
		this.A = face;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		T<A, a, B, b> t2 = value as T<A, a, B, b>;
		if (this != t2)
		{
			if (t2 != null && EqualityComparer<A>.Default.Equals(this.A, t2.A) && EqualityComparer<a>.Default.Equals(this.A, t2.A) && EqualityComparer<B>.Default.Equals(this.A, t2.A))
			{
				return EqualityComparer<b>.Default.Equals(this.A, t2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1057796201 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.T();
		object[] array = new object[4];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		B val3 = this.A;
		array[2] = ((val3 != null) ? val3.ToString() : null);
		b val4 = this.A;
		array[3] = ((val4 != null) ? val4.ToString() : null);
		return string.Format(null, format, array);
	}
}
[CompilerGenerated]
internal sealed class t<A, a, B>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	public A type => this.A;

	public a garden => this.A;

	public B off => this.A;

	[DebuggerHidden]
	public t(A type, a garden, B off)
	{
		this.A = type;
		this.A = garden;
		this.A = off;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		t<A, a, B> t2 = value as t<A, a, B>;
		if (this != t2)
		{
			if (t2 != null && EqualityComparer<A>.Default.Equals(this.A, t2.A) && EqualityComparer<a>.Default.Equals(this.A, t2.A))
			{
				return EqualityComparer<B>.Default.Equals(this.A, t2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((1549034008 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.t();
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

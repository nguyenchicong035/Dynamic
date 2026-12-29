using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class W<A, a, B, b, C>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly b A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly C A;

	public A type => this.A;

	public a day => this.A;

	public B device => this.A;

	public b claim => this.A;

	public C ops => this.A;

	[DebuggerHidden]
	public W(A type, a day, B device, b claim, C ops)
	{
		this.A = type;
		this.A = day;
		this.A = device;
		this.A = claim;
		this.A = ops;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		W<A, a, B, b, C> w2 = value as W<A, a, B, b, C>;
		if (this != w2)
		{
			if (w2 != null && EqualityComparer<A>.Default.Equals(this.A, w2.A) && EqualityComparer<a>.Default.Equals(this.A, w2.A) && EqualityComparer<B>.Default.Equals(this.A, w2.A) && EqualityComparer<b>.Default.Equals(this.A, w2.A))
			{
				return EqualityComparer<C>.Default.Equals(this.A, w2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((1205545942 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.W();
		object[] array = new object[5];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		B val3 = this.A;
		array[2] = ((val3 != null) ? val3.ToString() : null);
		b val4 = this.A;
		array[3] = ((val4 != null) ? val4.ToString() : null);
		C val5 = this.A;
		array[4] = ((val5 != null) ? val5.ToString() : null);
		return string.Format(null, format, array);
	}
}
[CompilerGenerated]
internal sealed class w<A, a, B, b>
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

	public a uid => this.A;

	public B text => this.A;

	public b nonce => this.A;

	[DebuggerHidden]
	public w(A type, a uid, B text, b nonce)
	{
		this.A = type;
		this.A = uid;
		this.A = text;
		this.A = nonce;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		w<A, a, B, b> w2 = value as w<A, a, B, b>;
		if (this != w2)
		{
			if (w2 != null && EqualityComparer<A>.Default.Equals(this.A, w2.A) && EqualityComparer<a>.Default.Equals(this.A, w2.A) && EqualityComparer<B>.Default.Equals(this.A, w2.A))
			{
				return EqualityComparer<b>.Default.Equals(this.A, w2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1810798008 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.w();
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

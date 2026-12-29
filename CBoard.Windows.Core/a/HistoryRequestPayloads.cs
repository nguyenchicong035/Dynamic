using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class Q<A, a, B>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	public A type => this.A;

	public a req => this.A;

	public B by => this.A;

	[DebuggerHidden]
	public Q(A type, a req, B by)
	{
		this.A = type;
		this.A = req;
		this.A = by;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Q<A, a, B> q2 = value as Q<A, a, B>;
		if (this != q2)
		{
			if (q2 != null && EqualityComparer<A>.Default.Equals(this.A, q2.A) && EqualityComparer<a>.Default.Equals(this.A, q2.A))
			{
				return EqualityComparer<B>.Default.Equals(this.A, q2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((1337077533 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Q();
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
internal sealed class q<A, a, B, b, C, c>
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

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly c A;

	public A type => this.A;

	public a sref => this.A;

	public B @ref => this.A;

	public b id => this.A;

	public C enc => this.A;

	public c history => this.A;

	[DebuggerHidden]
	public q(A type, a sref, B @ref, b id, C enc, c history)
	{
		this.A = type;
		this.A = sref;
		this.A = @ref;
		this.A = id;
		this.A = enc;
		this.A = history;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		q<A, a, B, b, C, c> q2 = value as q<A, a, B, b, C, c>;
		if (this != q2)
		{
			if (q2 != null && EqualityComparer<A>.Default.Equals(this.A, q2.A) && EqualityComparer<a>.Default.Equals(this.A, q2.A) && EqualityComparer<B>.Default.Equals(this.A, q2.A) && EqualityComparer<b>.Default.Equals(this.A, q2.A) && EqualityComparer<C>.Default.Equals(this.A, q2.A))
			{
				return EqualityComparer<c>.Default.Equals(this.A, q2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((((1801623186 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<c>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.q();
		object[] array = new object[6];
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
		c val6 = this.A;
		array[5] = ((val6 != null) ? val6.ToString() : null);
		return string.Format(null, format, array);
	}
}

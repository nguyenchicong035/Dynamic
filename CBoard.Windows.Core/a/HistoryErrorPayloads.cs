using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class R<A, a, B, b, C>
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

	public a sref => this.A;

	public B @ref => this.A;

	public b id => this.A;

	public C enc => this.A;

	[DebuggerHidden]
	public R(A type, a sref, B @ref, b id, C enc)
	{
		this.A = type;
		this.A = sref;
		this.A = @ref;
		this.A = id;
		this.A = enc;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		R<A, a, B, b, C> r2 = value as R<A, a, B, b, C>;
		if (this != r2)
		{
			if (r2 != null && EqualityComparer<A>.Default.Equals(this.A, r2.A) && EqualityComparer<a>.Default.Equals(this.A, r2.A) && EqualityComparer<B>.Default.Equals(this.A, r2.A) && EqualityComparer<b>.Default.Equals(this.A, r2.A))
			{
				return EqualityComparer<C>.Default.Equals(this.A, r2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((-902542408 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.R();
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
internal sealed class r<A, a, B, b, C>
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

	public a sref => this.A;

	public B @ref => this.A;

	public b error => this.A;

	public C history => this.A;

	[DebuggerHidden]
	public r(A type, a sref, B @ref, b error, C history)
	{
		this.A = type;
		this.A = sref;
		this.A = @ref;
		this.A = error;
		this.A = history;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		r<A, a, B, b, C> r2 = value as r<A, a, B, b, C>;
		if (this != r2)
		{
			if (r2 != null && EqualityComparer<A>.Default.Equals(this.A, r2.A) && EqualityComparer<a>.Default.Equals(this.A, r2.A) && EqualityComparer<B>.Default.Equals(this.A, r2.A) && EqualityComparer<b>.Default.Equals(this.A, r2.A))
			{
				return EqualityComparer<C>.Default.Equals(this.A, r2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((-984779191 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.r();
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

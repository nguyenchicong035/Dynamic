using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class S<A, a, B, b>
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

	public a sref => this.A;

	public B @ref => this.A;

	public b error => this.A;

	[DebuggerHidden]
	public S(A type, a sref, B @ref, b error)
	{
		this.A = type;
		this.A = sref;
		this.A = @ref;
		this.A = error;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		S<A, a, B, b> s2 = value as S<A, a, B, b>;
		if (this != s2)
		{
			if (s2 != null && EqualityComparer<A>.Default.Equals(this.A, s2.A) && EqualityComparer<a>.Default.Equals(this.A, s2.A) && EqualityComparer<B>.Default.Equals(this.A, s2.A))
			{
				return EqualityComparer<b>.Default.Equals(this.A, s2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1548118633 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.S();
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
internal sealed class s<A, a, B, b>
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

	public a sref => this.A;

	public B id => this.A;

	public b enc => this.A;

	[DebuggerHidden]
	public s(A type, a sref, B id, b enc)
	{
		this.A = type;
		this.A = sref;
		this.A = id;
		this.A = enc;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		s<A, a, B, b> s2 = value as s<A, a, B, b>;
		if (this != s2)
		{
			if (s2 != null && EqualityComparer<A>.Default.Equals(this.A, s2.A) && EqualityComparer<a>.Default.Equals(this.A, s2.A) && EqualityComparer<B>.Default.Equals(this.A, s2.A))
			{
				return EqualityComparer<b>.Default.Equals(this.A, s2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((1415240475 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.s();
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

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A;

[CompilerGenerated]
internal sealed class V<A, a, B, b, C>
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

	public A plots => this.A;

	public a current => this.A;

	public B today => this.A;

	public b since => this.A;

	public C ground => this.A;

	[DebuggerHidden]
	public V(A plots, a current, B today, b since, C ground)
	{
		this.A = plots;
		this.A = current;
		this.A = today;
		this.A = since;
		this.A = ground;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		V<A, a, B, b, C> v2 = value as V<A, a, B, b, C>;
		if (this != v2)
		{
			if (v2 != null && EqualityComparer<A>.Default.Equals(this.A, v2.A) && EqualityComparer<a>.Default.Equals(this.A, v2.A) && EqualityComparer<B>.Default.Equals(this.A, v2.A) && EqualityComparer<b>.Default.Equals(this.A, v2.A))
			{
				return EqualityComparer<C>.Default.Equals(this.A, v2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((2058820141 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.V();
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
internal sealed class v<A, a, B, b>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly B A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly b A;

	public A state => this.A;

	public a stage => this.A;

	public B wilt => this.A;

	public b species => this.A;

	[DebuggerHidden]
	public v(A state, a stage, B wilt, b species)
	{
		this.A = state;
		this.A = stage;
		this.A = wilt;
		this.A = species;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		v<A, a, B, b> v2 = value as v<A, a, B, b>;
		if (this != v2)
		{
			if (v2 != null && EqualityComparer<A>.Default.Equals(this.A, v2.A) && EqualityComparer<a>.Default.Equals(this.A, v2.A) && EqualityComparer<B>.Default.Equals(this.A, v2.A))
			{
				return EqualityComparer<b>.Default.Equals(this.A, v2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((1118924229 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.v();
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

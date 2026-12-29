using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace A;

[CompilerGenerated]
internal sealed class A<A, a>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly A m_A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly a m_A;

	public A type => this.A;

	public a value => this.A;

	[DebuggerHidden]
	public A(A type, a value)
	{
		this.A = type;
		this.A = value;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		A<A, a> a2 = value as A<A, a>;
		if (this != a2)
		{
			if (a2 != null && EqualityComparer<A>.Default.Equals(this.A, a2.A))
			{
				return EqualityComparer<a>.Default.Equals(this.A, a2.A);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (1399164541 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.A();
		object[] array = new object[2];
		A val = this.A;
		array[0] = ((val != null) ? val.ToString() : null);
		a val2 = this.A;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		return string.Format(null, format, array);
	}
}
[CompilerGenerated]
internal delegate void a<A, a, B, b, C, c, D, d, E, e, F, f, G, g, H, h, I>(A P_0, a P_1, B P_2, b P_3, C P_4, c P_5, D P_6, d P_7, E P_8, e P_9, F P_10, f P_11, G P_12, g P_13, H P_14, h P_15, I P_16);

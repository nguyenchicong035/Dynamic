using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class D<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A command => this.A;

		public a cwd => this.A;

		[DebuggerHidden]
		public D(A command, a cwd)
		{
			this.A = command;
			this.A = cwd;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			D<A, a> d2 = value as D<A, a>;
			if (this != d2)
			{
				if (d2 != null && EqualityComparer<A>.Default.Equals(this.A, d2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, d2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-1722471651 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.D();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class d<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A id => this.A;

		public a method => this.A;

		public B @params => this.A;

		[DebuggerHidden]
		public d(A id, a method, B @params)
		{
			this.A = id;
			this.A = method;
			this.A = @params;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			d<A, a, B> d2 = value as d<A, a, B>;
			if (this != d2)
			{
				if (d2 != null && EqualityComparer<A>.Default.Equals(this.A, d2.A) && EqualityComparer<a>.Default.Equals(this.A, d2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, d2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((1113836024 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.d();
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
}
namespace a
{
	[CompilerGenerated]
	internal sealed class D<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A type => this.A;

		public a id => this.A;

		public B name => this.A;

		[DebuggerHidden]
		public D(A type, a id, B name)
		{
			this.A = type;
			this.A = id;
			this.A = name;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			D<A, a, B> d2 = value as D<A, a, B>;
			if (this != d2)
			{
				if (d2 != null && EqualityComparer<A>.Default.Equals(this.A, d2.A) && EqualityComparer<a>.Default.Equals(this.A, d2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, d2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((1549721512 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aD();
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
	internal sealed class d<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A parts => this.A;

		[DebuggerHidden]
		public d(A parts)
		{
			this.A = parts;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			d<A> d2 = value as d<A>;
			if (this != d2)
			{
				if (d2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, d2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return 1420239816 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ad();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}

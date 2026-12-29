using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class B<A, a, B, b, C>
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

		public A project => this.A;

		public a host => this.A;

		public B tool => this.A;

		public b input => this.A;

		public C truncated => this.A;

		[DebuggerHidden]
		public B(A project, a host, B tool, b input, C truncated)
		{
			this.A = project;
			this.A = host;
			this.A = tool;
			this.A = input;
			this.A = truncated;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			B<A, a, B, b, C> b2 = value as B<A, a, B, b, C>;
			if (this != b2)
			{
				if (b2 != null && EqualityComparer<A>.Default.Equals(this.A, b2.A) && EqualityComparer<a>.Default.Equals(this.A, b2.A) && EqualityComparer<B>.Default.Equals(this.A, b2.A) && EqualityComparer<b>.Default.Equals(this.A, b2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, b2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((-747545869 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.B();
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
	internal sealed class b<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A questions => this.A;

		[DebuggerHidden]
		public b(A questions)
		{
			this.A = questions;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			b<A> b2 = value as b<A>;
			if (this != b2)
			{
				if (b2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, b2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return -1120936355 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.b();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	[CompilerGenerated]
	internal sealed class B<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A type => this.A;

		public a all => this.A;

		[DebuggerHidden]
		public B(A type, a all)
		{
			this.A = type;
			this.A = all;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			B<A, a> b2 = value as B<A, a>;
			if (this != b2)
			{
				if (b2 != null && EqualityComparer<A>.Default.Equals(this.A, b2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, b2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-1351412721 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aB();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class b<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A type => this.A;

		public a sref => this.A;

		[DebuggerHidden]
		public b(A type, a sref)
		{
			this.A = type;
			this.A = sref;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			b<A, a> b2 = value as b<A, a>;
			if (this != b2)
			{
				if (b2 != null && EqualityComparer<A>.Default.Equals(this.A, b2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, b2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (766646 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ab();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}

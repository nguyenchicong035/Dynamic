using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class F<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A id => this.A;

		public a result => this.A;

		[DebuggerHidden]
		public F(A id, a result)
		{
			this.A = id;
			this.A = result;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			F<A, a> f2 = value as F<A, a>;
			if (this != f2)
			{
				if (f2 != null && EqualityComparer<A>.Default.Equals(this.A, f2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, f2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (528317146 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.F();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class f<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A decision => this.A;

		[DebuggerHidden]
		public f(A decision)
		{
			this.A = decision;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			f<A> f2 = value as f<A>;
			if (this != f2)
			{
				if (f2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, f2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return -2008754858 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.f();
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
	internal sealed class F<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A sticker => this.A;

		[DebuggerHidden]
		public F(A sticker)
		{
			this.A = sticker;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			F<A> f2 = value as F<A>;
			if (this != f2)
			{
				if (f2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, f2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return 638616811 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aF();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class f<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A pet => this.A;

		public a face => this.A;

		[DebuggerHidden]
		public f(A pet, a face)
		{
			this.A = pet;
			this.A = face;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			f<A, a> f2 = value as f<A, a>;
			if (this != f2)
			{
				if (f2 != null && EqualityComparer<A>.Default.Equals(this.A, f2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, f2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-1869057872 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.af();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}

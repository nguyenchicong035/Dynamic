using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class C<A, a, B, b>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly b A;

		public A question => this.A;

		public a header => this.A;

		public B options => this.A;

		public b multiSelect => this.A;

		[DebuggerHidden]
		public C(A question, a header, B options, b multiSelect)
		{
			this.A = question;
			this.A = header;
			this.A = options;
			this.A = multiSelect;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			C<A, a, B, b> c2 = value as C<A, a, B, b>;
			if (this != c2)
			{
				if (c2 != null && EqualityComparer<A>.Default.Equals(this.A, c2.A) && EqualityComparer<a>.Default.Equals(this.A, c2.A) && EqualityComparer<B>.Default.Equals(this.A, c2.A))
				{
					return EqualityComparer<b>.Default.Equals(this.A, c2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((1730673372 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.C();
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
	internal sealed class c<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A label => this.A;

		[DebuggerHidden]
		public c(A label)
		{
			this.A = label;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			c<A> c2 = value as c<A>;
			if (this != c2)
			{
				if (c2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, c2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return 1981618828 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.c();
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
	internal sealed class C<A, a, B, b, C>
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

		public a id => this.A;

		public B name => this.A;

		public b remote => this.A;

		public C roots => this.A;

		[DebuggerHidden]
		public C(A type, a id, B name, b remote, C roots)
		{
			this.A = type;
			this.A = id;
			this.A = name;
			this.A = remote;
			this.A = roots;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			C<A, a, B, b, C> c2 = value as C<A, a, B, b, C>;
			if (this != c2)
			{
				if (c2 != null && EqualityComparer<A>.Default.Equals(this.A, c2.A) && EqualityComparer<a>.Default.Equals(this.A, c2.A) && EqualityComparer<B>.Default.Equals(this.A, c2.A) && EqualityComparer<b>.Default.Equals(this.A, c2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, c2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((2071907955 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aC();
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
	internal sealed class c<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A id => this.A;

		public a name => this.A;

		public B drive => this.A;

		[DebuggerHidden]
		public c(A id, a name, B drive)
		{
			this.A = id;
			this.A = name;
			this.A = drive;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			c<A, a, B> c2 = value as c<A, a, B>;
			if (this != c2)
			{
				if (c2 != null && EqualityComparer<A>.Default.Equals(this.A, c2.A) && EqualityComparer<a>.Default.Equals(this.A, c2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, c2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((1102166562 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ac();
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

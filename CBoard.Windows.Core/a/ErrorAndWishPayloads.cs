using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class G<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A id => this.A;

		public a error => this.A;

		[DebuggerHidden]
		public G(A id, a error)
		{
			this.A = id;
			this.A = error;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			G<A, a> g2 = value as G<A, a>;
			if (this != g2)
			{
				if (g2 != null && EqualityComparer<A>.Default.Equals(this.A, g2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, g2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (1484864303 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.G();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class g<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A code => this.A;

		public a message => this.A;

		[DebuggerHidden]
		public g(A code, a message)
		{
			this.A = code;
			this.A = message;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			g<A, a> g2 = value as g<A, a>;
			if (this != g2)
			{
				if (g2 != null && EqualityComparer<A>.Default.Equals(this.A, g2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, g2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (364575686 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.g();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	[CompilerGenerated]
	internal sealed class G<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A code => this.A;

		[DebuggerHidden]
		public G(A code)
		{
			this.A = code;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			G<A> g2 = value as G<A>;
			if (this != g2)
			{
				if (g2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, g2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return -828999433 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aG();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class g<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A wish => this.A;

		[DebuggerHidden]
		public g(A wish)
		{
			this.A = wish;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			g<A> g2 = value as g<A>;
			if (this != g2)
			{
				if (g2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, g2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return -1933746763 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ag();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}

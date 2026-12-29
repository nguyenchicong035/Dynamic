using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class E<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A clientInfo => this.A;

		[DebuggerHidden]
		public E(A clientInfo)
		{
			this.A = clientInfo;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			E<A> e2 = value as E<A>;
			if (this != e2)
			{
				if (e2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, e2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return 1631969209 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.E();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class e<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A name => this.A;

		public a version => this.A;

		[DebuggerHidden]
		public e(A name, a version)
		{
			this.A = name;
			this.A = version;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			e<A, a> e2 = value as e<A, a>;
			if (this != e2)
			{
				if (e2 != null && EqualityComparer<A>.Default.Equals(this.A, e2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, e2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-1522259445 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.e();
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
	internal sealed class E<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A name => this.A;

		[DebuggerHidden]
		public E(A name)
		{
			this.A = name;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			E<A> e2 = value as E<A>;
			if (this != e2)
			{
				if (e2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, e2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return 1648537049 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aE();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class e<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A showInvite => this.A;

		[DebuggerHidden]
		public e(A showInvite)
		{
			this.A = showInvite;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			e<A> e2 = value as e<A>;
			if (this != e2)
			{
				if (e2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, e2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return -1014495304 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ae();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using Microsoft.Win32.SafeHandles;

namespace A
{
	[CompilerGenerated]
	internal sealed class O<A, a, B, b>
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

		public b error => this.A;

		[DebuggerHidden]
		public O(A type, a sref, B id, b error)
		{
			this.A = type;
			this.A = sref;
			this.A = id;
			this.A = error;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			O<A, a, B, b> o2 = value as O<A, a, B, b>;
			if (this != o2)
			{
				if (o2 != null && EqualityComparer<A>.Default.Equals(this.A, o2.A) && EqualityComparer<a>.Default.Equals(this.A, o2.A) && EqualityComparer<B>.Default.Equals(this.A, o2.A))
				{
					return EqualityComparer<b>.Default.Equals(this.A, o2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((-1899826107 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.O();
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
	internal sealed class o<A, a, B, b, C>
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

		public B id => this.A;

		public b error => this.A;

		public C @ref => this.A;

		[DebuggerHidden]
		public o(A type, a sref, B id, b error, C @ref)
		{
			this.A = type;
			this.A = sref;
			this.A = id;
			this.A = error;
			this.A = @ref;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			o<A, a, B, b, C> o2 = value as o<A, a, B, b, C>;
			if (this != o2)
			{
				if (o2 != null && EqualityComparer<A>.Default.Equals(this.A, o2.A) && EqualityComparer<a>.Default.Equals(this.A, o2.A) && EqualityComparer<B>.Default.Equals(this.A, o2.A) && EqualityComparer<b>.Default.Equals(this.A, o2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, o2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((1647764202 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.o();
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
}
namespace a
{
	internal static class O
	{
		public const int A = 4096;

		[DllImport("kernel32.dll", EntryPoint = "GetNamedPipeServerProcessId", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(SafePipeHandle P_0, out uint P_1);

		[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
		public static extern nint A(int P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1, int P_2);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "QueryFullProcessImageName", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1, StringBuilder P_2, ref int P_3);

		[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0);
	}
	internal static class o
	{
		public static readonly UTF8Encoding A = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
	}
}

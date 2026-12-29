using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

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

		public A type => this.A;

		public a req => this.A;

		public B error => this.A;

		public b left => this.A;

		public C until => this.A;

		[DebuggerHidden]
		public B(A type, a req, B error, b left, C until)
		{
			this.A = type;
			this.A = req;
			this.A = error;
			this.A = left;
			this.A = until;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			global::A.B<A, a, B, b, C> b2 = value as global::A.B<A, a, B, b, C>;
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
			return ((((460157967 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.B();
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
	internal sealed class b<A, a, B, b, C>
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

		public a req => this.A;

		public B items => this.A;

		public b total => this.A;

		public C next => this.A;

		[DebuggerHidden]
		public b(A type, a req, B items, b total, C next)
		{
			this.A = type;
			this.A = req;
			this.A = items;
			this.A = total;
			this.A = next;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			b<A, a, B, b, C> b2 = value as b<A, a, B, b, C>;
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
			return ((((-1936979089 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.b();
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
	internal static class B
	{
		private struct A
		{
			public byte A;

			public byte a;

			public byte B;

			public byte b;

			public int A;

			public int a;
		}

		private static Guid m_A = new Guid(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAl());

		private static Guid m_a = new Guid(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAM());

		private const int m_A = 20;

		public static a A()
		{
			bool flag = OnAc();
			return new a(flag, a(), A(B.m_A, B.m_a, flag));
		}

		public static bool OnAc()
		{
			if (A(out var a2))
			{
				return a2.A != 0;
			}
			return true;
		}

		private static bool a()
		{
			nint num = Marshal.AllocHGlobal(256);
			try
			{
				return A(num) && Marshal.ReadByte(num, 20) != 0;
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}

		private static uint A(Guid P_0, Guid P_1, bool P_2)
		{
			if (A(IntPtr.Zero, out var num) != 0)
			{
				return 0u;
			}
			try
			{
				Guid guid = Marshal.PtrToStructure<Guid>(num);
				uint num2;
				return ((P_2 ? A(IntPtr.Zero, ref guid, ref P_0, ref P_1, out num2) : a(IntPtr.Zero, ref guid, ref P_0, ref P_1, out num2)) == 0) ? num2 : 0u;
			}
			finally
			{
				a(num);
			}
		}

		[DllImport("kernel32.dll", EntryPoint = "GetSystemPowerStatus")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(out A P_0);

		[DllImport("powrprof.dll", EntryPoint = "GetPwrCapabilities")]
		[return: MarshalAs(UnmanagedType.U1)]
		private static extern bool A(nint P_0);

		[DllImport("powrprof.dll", EntryPoint = "PowerGetActiveScheme")]
		private static extern uint A(nint P_0, out nint P_1);

		[DllImport("powrprof.dll", EntryPoint = "PowerReadACValueIndex")]
		private static extern uint A(nint P_0, ref Guid P_1, ref Guid P_2, ref Guid P_3, out uint P_4);

		[DllImport("powrprof.dll", EntryPoint = "PowerReadDCValueIndex")]
		private static extern uint a(nint P_0, ref Guid P_1, ref Guid P_2, ref Guid P_3, out uint P_4);

		[DllImport("kernel32.dll", EntryPoint = "LocalFree")]
		private static extern nint a(nint P_0);
	}
	internal sealed class b : IDisposable
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct A
		{
			public uint A;

			public uint a;

			[MarshalAs(UnmanagedType.LPWStr)]
			public string A;
		}

		private const int m_A = 1;

		private const int m_a = 3;

		private const uint m_A = 1u;

		private nint m_A;

		public void A(bool P_0)
		{
			if (P_0 == (this.m_A != IntPtr.Zero))
			{
				return;
			}
			if (!P_0)
			{
				A();
				return;
			}
			A a2 = new A
			{
				A = 0u,
				a = 1u,
				A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAm()
			};
			nint num = A(ref a2);
			if (num != IntPtr.Zero && num != new IntPtr(-1))
			{
				A(num, 1);
				A(num, 3);
				this.m_A = num;
			}
		}

		public void Dispose()
		{
			A();
		}

		private void A()
		{
			if (this.m_A != IntPtr.Zero)
			{
				a(this.m_A, 1);
				a(this.m_A, 3);
				A(this.m_A);
				this.m_A = IntPtr.Zero;
			}
		}

		[DllImport("kernel32.dll", EntryPoint = "PowerCreateRequest", SetLastError = true)]
		private static extern nint A(ref A P_0);

		[DllImport("kernel32.dll", EntryPoint = "PowerSetRequest", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, int P_1);

		[DllImport("kernel32.dll", EntryPoint = "PowerClearRequest", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool a(nint P_0, int P_1);

		[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0);
	}
}

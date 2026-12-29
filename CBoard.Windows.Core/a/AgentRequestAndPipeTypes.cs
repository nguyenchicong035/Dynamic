using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using Microsoft.Win32.SafeHandles;

namespace A
{
	[CompilerGenerated]
	internal sealed class P<A, a, B, b, C, c, D, d, E>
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

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly c A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly D A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly d A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly E A;

		public A type => this.A;

		public a req => this.A;

		public B @ref => this.A;

		public b agent => this.A;

		public C kind => this.A;

		public c expiresAt => this.A;

		public D away => this.A;

		public d enc => this.A;

		public E pre => this.A;

		[DebuggerHidden]
		public P(A type, a req, B @ref, b agent, C kind, c expiresAt, D away, d enc, E pre)
		{
			this.A = type;
			this.A = req;
			this.A = @ref;
			this.A = agent;
			this.A = kind;
			this.A = expiresAt;
			this.A = away;
			this.A = enc;
			this.A = pre;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			P<A, a, B, b, C, c, D, d, E> p2 = value as P<A, a, B, b, C, c, D, d, E>;
			if (this != p2)
			{
				if (p2 != null && EqualityComparer<A>.Default.Equals(this.A, p2.A) && EqualityComparer<a>.Default.Equals(this.A, p2.A) && EqualityComparer<B>.Default.Equals(this.A, p2.A) && EqualityComparer<b>.Default.Equals(this.A, p2.A) && EqualityComparer<C>.Default.Equals(this.A, p2.A) && EqualityComparer<c>.Default.Equals(this.A, p2.A) && EqualityComparer<D>.Default.Equals(this.A, p2.A) && EqualityComparer<d>.Default.Equals(this.A, p2.A))
				{
					return EqualityComparer<E>.Default.Equals(this.A, p2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((((((-2066017552 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<c>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<D>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<d>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<E>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.P();
			object[] array = new object[9];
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
			c val6 = this.A;
			array[5] = ((val6 != null) ? val6.ToString() : null);
			D val7 = this.A;
			array[6] = ((val7 != null) ? val7.ToString() : null);
			d val8 = this.A;
			array[7] = ((val8 != null) ? val8.ToString() : null);
			E val9 = this.A;
			array[8] = ((val9 != null) ? val9.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class p<A, a, B, b>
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

		public a req => this.A;

		public B by => this.A;

		public b sref => this.A;

		[DebuggerHidden]
		public p(A type, a req, B by, b sref)
		{
			this.A = type;
			this.A = req;
			this.A = by;
			this.A = sref;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			p<A, a, B, b> p2 = value as p<A, a, B, b>;
			if (this != p2)
			{
				if (p2 != null && EqualityComparer<A>.Default.Equals(this.A, p2.A) && EqualityComparer<a>.Default.Equals(this.A, p2.A) && EqualityComparer<B>.Default.Equals(this.A, p2.A))
				{
					return EqualityComparer<b>.Default.Equals(this.A, p2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((1243751679 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.p();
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
}
namespace a
{
	internal sealed class P : IDisposable
	{
		private struct A
		{
			internal long A;

			internal long a;

			internal uint A;

			internal nuint A;

			internal nuint a;

			internal uint a;

			internal nuint B;

			internal uint B;

			internal uint b;
		}

		private struct a
		{
			internal A A;

			internal ulong A;

			internal ulong a;

			internal ulong B;

			internal ulong b;

			internal ulong C;

			internal ulong c;

			internal nuint A;

			internal nuint a;

			internal nuint B;

			internal nuint b;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct B
		{
			internal int A;

			internal string? A;

			internal string? a;

			internal string? B;

			internal uint A;

			internal uint a;

			internal uint B;

			internal uint b;

			internal uint C;

			internal uint c;

			internal uint D;

			internal uint d;

			internal ushort A;

			internal ushort a;

			internal nint A;

			internal nint a;

			internal nint B;

			internal nint b;
		}

		private struct b
		{
			internal nint A;

			internal nint a;

			internal uint A;

			internal uint a;
		}

		[CompilerGenerated]
		private static class C
		{
			public static Func<string, string> A;
		}

		private readonly SafeFileHandle m_A;

		[CompilerGenerated]
		private readonly Process m_A;

		[CompilerGenerated]
		private readonly StreamWriter m_A;

		[CompilerGenerated]
		private readonly StreamReader m_A;

		private readonly StreamReader m_a;

		[CompilerGenerated]
		private readonly string m_A;

		private bool m_A;

		public Process Process
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public StreamWriter Input
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public StreamReader Output
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public string Directory
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		private P(SafeFileHandle job, Process process, StreamWriter input, StreamReader output, StreamReader error, string directory)
		{
			this.m_A = job;
			this.m_A = process;
			this.m_A = input;
			this.m_A = output;
			this.m_a = error;
			this.m_A = directory;
			A();
		}

		private async Task A()
		{
			char[] array = new char[4096];
			try
			{
				while (await this.m_a.ReadAsync(array).ConfigureAwait(continueOnCapturedContext: false) > 0)
				{
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is ObjectDisposedException) ? 1 : 0) != 0)
			{
			}
		}

		internal static (string Exe, string Command) A(string P_0, IReadOnlyList<string> P_1)
		{
			if (P_0.EndsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jE(), StringComparison.OrdinalIgnoreCase))
			{
				if (P_0.IndexOfAny(new char[5] { '%', '!', '"', '\r', '\n' }) >= 0)
				{
					throw new ArgumentException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.je());
				}
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jF());
				return (Exe: text, Command: A(text) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jf() + A(P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF(), P_1) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fV());
			}
			return (Exe: P_0, Command: A(P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF(), P_1.Select(A)));
		}

		internal static P A(string P_0, IReadOnlyList<string> P_1, string P_2)
		{
			SafeFileHandle safeFileHandle = A(IntPtr.Zero, null);
			AnonymousPipeServerStream anonymousPipeServerStream = new AnonymousPipeServerStream(PipeDirection.Out, HandleInheritability.Inheritable);
			AnonymousPipeServerStream anonymousPipeServerStream2 = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable);
			AnonymousPipeServerStream anonymousPipeServerStream3 = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable);
			SafeFileHandle safeFileHandle2 = null;
			try
			{
				if (safeFileHandle.IsInvalid)
				{
					throw new Win32Exception();
				}
				a a2 = new a
				{
					A = new A
					{
						A = 8192u
					}
				};
				if (!A(safeFileHandle, 9, ref a2, Marshal.SizeOf<a>()))
				{
					throw new Win32Exception();
				}
				B b2 = new B
				{
					A = Marshal.SizeOf<B>(),
					d = 257u,
					A = 0,
					a = anonymousPipeServerStream.ClientSafePipeHandle.DangerousGetHandle(),
					B = anonymousPipeServerStream2.ClientSafePipeHandle.DangerousGetHandle(),
					b = anonymousPipeServerStream3.ClientSafePipeHandle.DangerousGetHandle()
				};
				(string, string) tuple = A(P_0, P_1);
				if (!A(tuple.Item1, new StringBuilder(tuple.Item2), IntPtr.Zero, IntPtr.Zero, true, 134217732u, IntPtr.Zero, P_2, ref b2, out var b3))
				{
					throw new Win32Exception();
				}
				safeFileHandle2 = new SafeFileHandle(b3.A, ownsHandle: true);
				using SafeFileHandle safeFileHandle3 = new SafeFileHandle(b3.a, ownsHandle: true);
				anonymousPipeServerStream.DisposeLocalCopyOfClientHandle();
				anonymousPipeServerStream2.DisposeLocalCopyOfClientHandle();
				anonymousPipeServerStream3.DisposeLocalCopyOfClientHandle();
				if (!A(safeFileHandle, safeFileHandle2))
				{
					throw new Win32Exception();
				}
				Process processById = System.Diagnostics.Process.GetProcessById(checked((int)b3.A));
				_ = processById.Handle;
				if (A(safeFileHandle3) == uint.MaxValue)
				{
					processById.Dispose();
					throw new Win32Exception();
				}
				return new P(safeFileHandle, processById, new StreamWriter(anonymousPipeServerStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)), new StreamReader(anonymousPipeServerStream2, Encoding.UTF8), new StreamReader(anonymousPipeServerStream3, Encoding.UTF8), P_2);
			}
			catch
			{
				if (safeFileHandle2 != null)
				{
					a(safeFileHandle2, 1u);
				}
				safeFileHandle.Dispose();
				anonymousPipeServerStream.Dispose();
				anonymousPipeServerStream2.Dispose();
				anonymousPipeServerStream3.Dispose();
				throw;
			}
			finally
			{
				safeFileHandle2?.Dispose();
			}
		}

		public void a()
		{
			if (!this.m_A.IsClosed)
			{
				A(this.m_A, 1u);
			}
		}

		public void Dispose()
		{
			if (!this.m_A)
			{
				this.m_A = true;
				a();
				this.m_A.Dispose();
				Input.Dispose();
				Output.Dispose();
				this.m_a.Dispose();
				Process.Dispose();
			}
		}

		internal static string A(string P_0)
		{
			StringBuilder stringBuilder = new StringBuilder(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fV());
			int num = 0;
			foreach (char c2 in P_0)
			{
				if (c2 == '\\')
				{
					num++;
					continue;
				}
				stringBuilder.Append('\\', (c2 == '"') ? (num * 2 + 1) : num).Append(c2);
				num = 0;
			}
			return stringBuilder.Append('\\', num * 2).Append('"').ToString();
		}

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateJobObject", SetLastError = true)]
		private static extern SafeFileHandle A(nint P_0, string? name);

		[DllImport("kernel32.dll", EntryPoint = "SetInformationJobObject", SetLastError = true)]
		private static extern bool A(SafeFileHandle P_0, int P_1, ref a P_2, int P_3);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateProcessW", SetLastError = true)]
		private static extern bool A(string P_0, StringBuilder P_1, nint P_2, nint P_3, bool P_4, uint P_5, nint P_6, string? directory, ref B P_8, out b P_9);

		[DllImport("kernel32.dll", EntryPoint = "AssignProcessToJobObject", SetLastError = true)]
		private static extern bool A(SafeFileHandle P_0, SafeFileHandle P_1);

		[DllImport("kernel32.dll", EntryPoint = "ResumeThread", SetLastError = true)]
		private static extern uint A(SafeFileHandle P_0);

		[DllImport("kernel32.dll", EntryPoint = "TerminateJobObject", SetLastError = true)]
		private static extern bool A(SafeFileHandle P_0, uint P_1);

		[DllImport("kernel32.dll", EntryPoint = "TerminateProcess", SetLastError = true)]
		private static extern bool a(SafeFileHandle P_0, uint P_1);
	}
	[CompilerGenerated]
	internal sealed class p
	{
		[StructLayout(LayoutKind.Explicit, Pack = 2, Size = 4)]
		internal struct A
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 5)]
		internal struct a
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 10)]
		internal struct B
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 16)]
		internal struct b
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 28)]
		internal struct C
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
		internal struct c
		{
		}

		internal static readonly short A/* Not supported: data(0A 00) */;

		internal static readonly A A/* Not supported: data(2F 00 5C 00) */;

		internal static readonly C A/* Not supported: data(00 00 00 00 FA FF FF FF 06 00 00 00 F4 FF FF FF 0C 00 00 00 EE FF FF FF 12 00 00 00) */;

		internal static readonly c A/* Not supported: data(FA FF FF FF 06 00 00 00 F4 FF FF FF 0C 00 00 00 EE FF FF FF 12 00 00 00 E8 FF FF FF 18 00 00 00) */;

		internal static readonly B A/* Not supported: data(25 00 21 00 22 00 0D 00 0A 00) */;

		internal static readonly b A/* Not supported: data(5C 00 3A 00 2A 00 3F 00 22 00 3C 00 3E 00 7C 00) */;

		internal static readonly c a/* Not supported: data(FD FF FF FF 03 00 00 00 F7 FF FF FF 09 00 00 00 F0 FF FF FF 10 00 00 00 E8 FF FF FF 18 00 00 00) */;

		internal static readonly a A/* Not supported: data(70 69 6E 67 00) */;

		internal static readonly a a/* Not supported: data(0D 0A 0D 0A 00) */;

		internal static ReadOnlySpan<a> A<A, a>(in A buffer, int P_1)
		{
			return MemoryMarshal.CreateReadOnlySpan(in Unsafe.As<A, a>(ref Unsafe.AsRef(in buffer)), P_1);
		}

		internal static ref a a<A, a>(ref A P_0, int P_1)
		{
			return ref Unsafe.Add(ref Unsafe.As<A, a>(ref P_0), P_1);
		}
	}
}

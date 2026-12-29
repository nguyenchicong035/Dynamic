using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public static class HostLocator
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct A
	{
		public uint A;

		public uint a;

		public uint B;

		public nint A;

		public uint b;

		public uint C;

		public uint c;

		public int A;

		public uint D;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string A;
	}

	private const int m_A = 10;

	private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ir(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iS(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.@is(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iT(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.it(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iU(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iu()
	};

	private const uint m_A = 2u;

	private static readonly nint m_A = new IntPtr(-1);

	public static HostContext Find()
	{
		string environmentVariable = Environment.GetEnvironmentVariable(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iR());
		try
		{
			Dictionary<int, int> dictionary = A();
			int num = Environment.ProcessId;
			int value;
			for (int i = 0; i < 10 && dictionary.TryGetValue(num, out value) && value > 4; i++)
			{
				num = value;
				using Process process = Process.GetProcessById(num);
				if (HostLocator.m_A.Contains(process.ProcessName))
				{
					break;
				}
				nint mainWindowHandle = process.MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					return new HostContext(environmentVariable, ((IntPtr)mainWindowHandle).ToInt64(), process.ProcessName);
				}
				continue;
			}
		}
		catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
		{
		}
		return new HostContext(environmentVariable, 0L, null);
	}

	private static Dictionary<int, int> A()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		nint num = A(2u, 0u);
		if (num == HostLocator.m_A)
		{
			return dictionary;
		}
		try
		{
			A a = new A
			{
				A = (uint)Marshal.SizeOf<A>()
			};
			if (A(num, ref a))
			{
				do
				{
					dictionary[(int)a.B] = (int)a.c;
				}
				while (HostLocator.a(num, ref a));
			}
		}
		finally
		{
			A(num);
		}
		return dictionary;
	}

	[DllImport("kernel32.dll", EntryPoint = "CreateToolhelp32Snapshot", SetLastError = true)]
	private static extern nint A(uint P_0, uint P_1);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "Process32FirstW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool A(nint P_0, ref A P_1);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "Process32NextW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool a(nint P_0, ref A P_1);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool A(nint P_0);
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using PdfSharp.Fonts;

namespace A;

internal sealed class J : IFontResolver, IFontResolverMarker
{
	internal const string A = "Be Vietnam Pro";

	private const string a = "BeVietnamPro-SemiBold.ttf";

	private static readonly string B = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

	private static readonly object m_A = new object();

	internal static void A()
	{
		lock (J.m_A)
		{
			if (GlobalFontSettings.FontResolver == null)
			{
				GlobalFontSettings.FontResolver = new J();
			}
		}
	}

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		if (familyName.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dz(), StringComparison.OrdinalIgnoreCase))
		{
			return new FontResolverInfo(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ep());
		}
		string text = (isBold ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eQ() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d()) + (isItalic ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eq() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d());
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eR());
		string[] array = ((text.Length != 0) ? new string[1] { familyName + text } : new string[2]
		{
			familyName,
			familyName + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.er()
		});
		foreach (string text2 in array)
		{
			string[] array2 = new string[2]
			{
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eS(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.es()
			};
			foreach (string text3 in array2)
			{
				if (registryKey?.GetValue(text2 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dB() + text3 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eM()) is string path)
				{
					string fullPath = Path.GetFullPath(Path.Combine(B, path));
					if (string.Equals(Path.GetDirectoryName(fullPath), Path.TrimEndingDirectorySeparator(B), StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
					{
						return new FontResolverInfo(Path.GetFileName(fullPath));
					}
				}
			}
		}
		return null;
	}

	public byte[] GetFont(string faceName)
	{
		if (faceName == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ep())
		{
			using (Stream stream = typeof(J).Assembly.GetManifestResourceStream(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eT()) ?? throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.et()))
			{
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
		}
		if (Path.GetFileName(faceName) != faceName)
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eU(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eu());
		}
		return File.ReadAllBytes(Path.Combine(B, faceName));
	}
}
internal static class j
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

	private struct B
	{
		internal long A;

		internal long a;

		internal long B;

		internal long b;

		internal uint A;

		internal uint a;

		internal uint B;

		internal uint b;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct b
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

	private struct C
	{
		internal nint A;

		internal nint a;

		internal uint A;

		internal uint a;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class c
	{
		public static readonly c A = new c();

		public static Func<string, bool> A;

		internal bool A(string P_0)
		{
			return P_0.StartsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EY(), StringComparison.Ordinal);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public nint A;

		internal int A(int P_0)
		{
			return checked((int)Marshal.ReadIntPtr(this.A, 8 + P_0 * IntPtr.Size));
		}
	}

	internal static async Task A(ProcessStartInfo P_0, CancellationToken P_1)
	{
		P_1.ThrowIfCancellationRequested();
		string text = P_0.ArgumentList.FirstOrDefault((string text3) => text3.StartsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EY(), StringComparison.Ordinal));
		string text2 = ((text == null) ? null : new Uri(text.Substring(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EY().Length)).LocalPath);
		using SafeFileHandle safeFileHandle = A(IntPtr.Zero, null);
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
		b b2 = new b
		{
			A = Marshal.SizeOf<b>(),
			d = 1u,
			A = 0
		};
		StringBuilder stringBuilder = new StringBuilder(A(P_0.FileName));
		foreach (string argument in P_0.ArgumentList)
		{
			stringBuilder.Append(' ').Append(A(argument));
		}
		if (!A(P_0.FileName, stringBuilder, IntPtr.Zero, IntPtr.Zero, false, 134217732u, IntPtr.Zero, null, ref b2, out var c2))
		{
			throw new Win32Exception();
		}
		using SafeFileHandle safeFileHandle2 = new SafeFileHandle(c2.A, ownsHandle: true);
		using SafeFileHandle safeFileHandle3 = new SafeFileHandle(c2.a, ownsHandle: true);
		Dictionary<int, Process> dictionary = new Dictionary<int, Process>();
		try
		{
			if (!A(safeFileHandle, safeFileHandle2))
			{
				throw new Win32Exception();
			}
			if (B(safeFileHandle3) == uint.MaxValue)
			{
				throw new Win32Exception();
			}
			while (A(safeFileHandle) != 0)
			{
				if (OfficeRecovery.Processes != null && text2 != null)
				{
					int[] array = a(safeFileHandle);
					foreach (int num2 in array)
					{
						if (dictionary.ContainsKey(num2))
						{
							continue;
						}
						Process process = null;
						try
						{
							process = Process.GetProcessById(num2);
							_ = process.Handle;
							if (string.Equals(Path.GetFileName(process.MainModule?.FileName), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EX(), StringComparison.OrdinalIgnoreCase))
							{
								OfficeRecovery.A(process, text2);
								dictionary.Add(num2, process);
								process = null;
							}
						}
						catch (ArgumentException)
						{
						}
						catch (InvalidOperationException)
						{
						}
						catch (Exception ex3) when (((ex3 is Win32Exception || ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
						{
							OfficeTelemetry.Failure(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO(), OfficeErrors.Classify(ex3));
						}
						finally
						{
							process?.Dispose();
						}
					}
				}
				await Task.Delay(25, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			P_1.ThrowIfCancellationRequested();
		}
		finally
		{
			try
			{
				if (A(safeFileHandle) != 0 || B(safeFileHandle2, 0u) == 258)
				{
					OfficeTelemetry.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO());
				}
			}
			catch (Win32Exception)
			{
				OfficeTelemetry.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO());
			}
			A(safeFileHandle, 1u);
			a(safeFileHandle2, 1u);
			B(safeFileHandle2, 5000u);
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (A(safeFileHandle) != 0 && stopwatch.Elapsed < TimeSpan.FromSeconds(5L))
			{
				await Task.Delay(10).ConfigureAwait(continueOnCapturedContext: false);
			}
			foreach (Process value in dictionary.Values)
			{
				if (value.HasExited)
				{
					OfficeRecovery.Processes?.A(value);
				}
				value.Dispose();
			}
		}
	}

	private static uint A(SafeFileHandle P_0)
	{
		if (!A(P_0, 1, out var b2, Marshal.SizeOf<B>(), IntPtr.Zero))
		{
			throw new Win32Exception();
		}
		return b2.B;
	}

	private static int[] a(SafeFileHandle P_0)
	{
		nint A = Marshal.AllocHGlobal(4096);
		try
		{
			if (!j.A(P_0, 3, A, 4096, IntPtr.Zero))
			{
				throw new Win32Exception();
			}
			int count = Marshal.ReadInt32(A, 4);
			return (from num in Enumerable.Range(0, count)
				select checked((int)Marshal.ReadIntPtr(A, 8 + num * IntPtr.Size))).ToArray();
		}
		finally
		{
			Marshal.FreeHGlobal(A);
		}
	}

	internal static string A(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fg());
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

	[DllImport("kernel32.dll", EntryPoint = "QueryInformationJobObject", SetLastError = true)]
	private static extern bool A(SafeFileHandle P_0, int P_1, out B P_2, int P_3, nint P_4);

	[DllImport("kernel32.dll", EntryPoint = "QueryInformationJobObject", SetLastError = true)]
	private static extern bool A(SafeFileHandle P_0, int P_1, nint P_2, int P_3, nint P_4);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateProcessW", SetLastError = true)]
	private static extern bool A(string P_0, StringBuilder P_1, nint P_2, nint P_3, bool P_4, uint P_5, nint P_6, string? directory, ref b P_8, out C P_9);

	[DllImport("kernel32.dll", EntryPoint = "AssignProcessToJobObject", SetLastError = true)]
	private static extern bool A(SafeFileHandle P_0, SafeFileHandle P_1);

	[DllImport("kernel32.dll", EntryPoint = "ResumeThread", SetLastError = true)]
	private static extern uint B(SafeFileHandle P_0);

	[DllImport("kernel32.dll", EntryPoint = "TerminateJobObject", SetLastError = true)]
	private static extern bool A(SafeFileHandle P_0, uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "TerminateProcess", SetLastError = true)]
	private static extern bool a(SafeFileHandle P_0, uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject")]
	private static extern uint B(SafeFileHandle P_0, uint P_1);
}

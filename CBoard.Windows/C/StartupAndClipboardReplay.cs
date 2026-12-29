using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Clipboard;
using Microsoft.Win32;

namespace C
{
	internal static class C
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<B, (B Release, Version Version)> A;

			public static Func<(B Release, Version Version), Version> A;

			public static Func<(B Release, Version Version), B> A;

			internal (B Release, Version Version) A(B P_0)
			{
				Version result;
				return (Release: P_0, Version: Version.TryParse(P_0.Version, out result) ? C.A(result) : null);
			}

			internal Version A((B Release, Version Version) r)
			{
				return r.Version;
			}

			internal B a((B Release, Version Version) r)
			{
				return r.Release;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public Version A;

			public Version a;

			internal bool A((B Release, Version Version) r)
			{
				if ((object)r.Version != null && r.Version > C.A(this.A) && r.Version <= C.A(a))
				{
					return r.Release.Items.Count > 0;
				}
				return false;
			}
		}

		internal static Action? A(b P_0, bool P_1, Action P_2)
		{
			if (P_1)
			{
				return null;
			}
			if (!(P_0 is b.A))
			{
				return P_2;
			}
			P_2();
			return null;
		}

		public static b A(bool P_0, string? lastSeenVersion, Version P_2, IReadOnlyList<B> P_3)
		{
			if (!P_0)
			{
				return new b.a();
			}
			if (!Version.TryParse(lastSeenVersion, out Version A) || C.A(A) >= C.A(P_2))
			{
				return new b.A();
			}
			Version result;
			List<B> list = (from b2 in P_3
				select (Release: b2, Version: Version.TryParse(b2.Version, out result) ? C.A(result) : null) into tuple
				where (object)tuple.Version != null && tuple.Version > C.A(A) && tuple.Version <= C.A(P_2) && tuple.Release.Items.Count > 0
				orderby tuple.Version descending
				select tuple.Release).ToList();
			if (list.Count > 0 && list[0].Slides)
			{
				int num = 1;
				List<B> list2 = new List<B>(num);
				CollectionsMarshal.SetCount(list2, num);
				CollectionsMarshal.AsSpan(list2)[0] = list[0];
				list = list2;
			}
			if (list.Count != 0)
			{
				return new b.B(list, C.A(A));
			}
			return new b.A();
		}

		public static IReadOnlyList<B> A()
		{
			IReadOnlyList<B> readOnlyList2;
			try
			{
				string environmentVariable = Environment.GetEnvironmentVariable(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMi());
				using Stream stream = (File.Exists(environmentVariable) ? File.OpenRead(environmentVariable) : typeof(C).Assembly.GetManifestResourceStream(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMJ()));
				IReadOnlyList<B> readOnlyList;
				if (stream != null)
				{
					readOnlyList = A(stream);
				}
				else
				{
					readOnlyList2 = Array.Empty<B>();
					readOnlyList = readOnlyList2;
				}
				readOnlyList2 = readOnlyList;
			}
			catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				readOnlyList2 = Array.Empty<B>();
			}
			return readOnlyList2;
		}

		internal static IReadOnlyList<B> A(Stream P_0)
		{
			return JsonSerializer.Deserialize<List<B>>(P_0) ?? new List<B>();
		}

		private static Version A(Version P_0)
		{
			return new Version(P_0.Major, P_0.Minor, Math.Max(0, P_0.Build));
		}
	}
	internal sealed class c(RegistryKey root, string executablePath)
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, string> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string, bool> A;

			internal bool A(string P_0)
			{
				if (!P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asR(), StringComparison.Ordinal))
				{
					return global::C.c.A(P_0);
				}
				return false;
			}
		}

		[CompilerGenerated]
		private RegistryKey m_A = root;

		[CompilerGenerated]
		private string m_A = executablePath;

		internal const string a = "Ciiboard.PdfDocument";

		private const string m_B = "Ciiboard";

		private const string m_b = "Software\\Classes\\";

		private const string C = "Software\\Ciiboard\\Capabilities";

		private const string c = "Software\\RegisteredApplications";

		internal string Command => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx() + this.executablePath + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMj();

		public static c A()
		{
			return new c(Registry.CurrentUser, Environment.ProcessPath ?? throw new InvalidOperationException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKv()));
		}

		public bool a()
		{
			using (RegistryKey registryKey = this.root.OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMK()))
			{
				using RegistryKey registryKey2 = this.root.OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMk());
				if (registryKey?.GetValue(null) as string == Command && registryKey2?.GetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY()) is string)
				{
					return false;
				}
			}
			using (RegistryKey registryKey3 = this.root.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aML()))
			{
				registryKey3.SetValue(null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMl());
				using (RegistryKey registryKey4 = registryKey3.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMM()))
				{
					registryKey4.SetValue(null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx() + this.executablePath + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMm());
				}
				using (RegistryKey registryKey5 = registryKey3.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMN()))
				{
					registryKey5.SetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMn(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY());
				}
				using RegistryKey registryKey6 = registryKey3.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMO());
				registryKey6.SetValue(null, Command);
			}
			using (RegistryKey registryKey7 = this.root.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMo()))
			{
				registryKey7.SetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMP(), Array.Empty<byte>(), RegistryValueKind.None);
			}
			using (RegistryKey registryKey8 = this.root.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMp()))
			{
				registryKey8.SetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMn(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY());
				registryKey8.SetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMQ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMq());
				using RegistryKey registryKey9 = registryKey8.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMR());
				registryKey9.SetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMP());
			}
			using (RegistryKey registryKey10 = this.root.CreateSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMk()))
			{
				registryKey10.SetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMp());
			}
			b();
			return true;
		}

		public void B()
		{
			this.root.DeleteSubKeyTree(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aML(), throwOnMissingSubKey: false);
			using (RegistryKey registryKey = this.root.OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMo(), writable: true))
			{
				registryKey?.DeleteValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMP(), throwOnMissingValue: false);
			}
			this.root.DeleteSubKeyTree(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMp(), throwOnMissingSubKey: false);
			using (RegistryKey registryKey2 = this.root.OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMr()))
			{
				if (registryKey2 != null && registryKey2.SubKeyCount == 0 && registryKey2.ValueCount == 0)
				{
					this.root.DeleteSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMr(), throwOnMissingSubKey: false);
				}
			}
			using (RegistryKey registryKey3 = this.root.OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMk(), writable: true))
			{
				registryKey3?.DeleteValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY(), throwOnMissingValue: false);
			}
			b();
		}

		internal static string[] A(IEnumerable<string> P_0)
		{
			return P_0.Where((string text) => !text.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asR(), StringComparison.Ordinal) && A(text)).Select(Path.GetFullPath).ToArray();
		}

		internal static bool A(string P_0)
		{
			if (Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase))
			{
				return File.Exists(P_0);
			}
			return false;
		}

		private static void b()
		{
			A(134217728, 0u, IntPtr.Zero, IntPtr.Zero);
		}

		[DllImport("shell32.dll", EntryPoint = "SHChangeNotify")]
		private static extern void A(int P_0, uint P_1, nint P_2, nint P_3);
	}
}
namespace c
{
	internal sealed class C
	{
		private enum State
		{
			Idle,
			Holding,
			Fired
		}

		public static readonly TimeSpan A = TimeSpan.FromMilliseconds(500L);

		public static readonly TimeSpan a = TimeSpan.FromMilliseconds(500L);

		public const int A = 6;

		private State m_A;

		private int a;

		private int B;

		[CompilerGenerated]
		private PressButton m_A;

		public PressButton Button
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = pressButton;
			}
		}

		public static bool A(PressButton P_0, bool P_1)
		{
			return P_0 == PressButton.Middle || P_1;
		}

		public b A(PressButton P_0, bool P_1, int P_2, int P_3)
		{
			if (this.m_A == State.Holding)
			{
				this.m_A = State.Idle;
				return new b(Swallow: false, Replay.Down);
			}
			if (this.m_A == State.Fired || !P_1)
			{
				return new b(Swallow: false);
			}
			this.m_A = State.Holding;
			Button = P_0;
			a = P_2;
			B = P_3;
			return new b(Swallow: true, Replay.None, (P_0 == PressButton.Middle) ? C.A : C.a);
		}

		public b A(int P_0, int P_1)
		{
			if (this.m_A == State.Holding && (Math.Abs(P_0 - a) > 6 || Math.Abs(P_1 - B) > 6))
			{
				this.m_A = State.Idle;
				return new b(Swallow: false, Replay.Down);
			}
			return new b(Swallow: false);
		}

		public b A(PressButton P_0)
		{
			if (P_0 != Button || this.m_A == State.Idle)
			{
				return new b(Swallow: false);
			}
			Replay replay = ((this.m_A == State.Holding) ? Replay.Click : Replay.None);
			this.m_A = State.Idle;
			return new b(Swallow: true, replay);
		}

		public bool A()
		{
			if (this.m_A != State.Holding)
			{
				return false;
			}
			this.m_A = State.Fired;
			return true;
		}
	}
	internal sealed class c : IDisposable
	{
		private delegate nint A(int P_0, nint P_1, nint P_2);

		private struct a
		{
			public int A;

			public int a;
		}

		private struct B
		{
			public int A;

			public int a;

			public uint A;

			public uint a;

			public uint B;

			public nint A;
		}

		private struct b
		{
			public nint A;

			public int A;

			public nuint A;

			public nint a;

			public uint A;

			public a A;
		}

		private const int m_A = 14;

		private const int m_a = 275;

		private const int m_B = 18;

		private const int m_b = 32769;

		private const int C = 513;

		private const int m_c = 514;

		private const int D = 519;

		private const int d = 520;

		private const int E = 512;

		private const uint m_A = 1u;

		private const int e = 17;

		private static readonly bool m_A = Environment.IsPrivilegedProcess;

		private readonly Dispatcher m_A;

		private readonly C m_A = new C();

		private readonly Thread m_A;

		private readonly ManualResetEventSlim m_A = new ManualResetEventSlim();

		private A? m_A;

		private uint m_a;

		private nuint m_A;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action? m_a;

		public event Action? Fired
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? Pressed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public c(Dispatcher dispatcher)
		{
			this.m_A = dispatcher;
			this.m_A = new Thread(A)
			{
				IsBackground = true,
				Name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPm()
			};
			this.m_A.Start();
			this.m_A.Wait();
		}

		public void Dispose()
		{
			A(this.m_a, 18, IntPtr.Zero, IntPtr.Zero);
			this.m_A.Join(TimeSpan.FromSeconds(2L));
			this.m_A.Dispose();
		}

		private void A()
		{
			a(new IntPtr(-4));
			this.m_a = a();
			A(out var _, IntPtr.Zero, 0u, 0u, 0u);
			this.m_A = OnHook;
			nint num = A(14, this.m_A, A(null), 0u);
			this.m_A.Set();
			b b3;
			while (A(out b3, IntPtr.Zero, 0u, 0u) > 0)
			{
				if (b3.A == 275 && b3.A == this.m_A)
				{
					A(IntPtr.Zero, this.m_A);
					this.m_A = UIntPtr.Zero;
					if (this.m_A.A())
					{
						this.m_A.BeginInvoke((Action)delegate
						{
							this.m_A?.Invoke();
						});
					}
				}
				else if (b3.A == 32769)
				{
					global::c.d.A((PressButton)((UIntPtr)b3.A).ToUInt32(), b3.a != IntPtr.Zero);
				}
			}
			if (num != IntPtr.Zero)
			{
				A(num);
			}
		}

		private nint OnHook(int code, nint wParam, nint lParam)
		{
			if (code >= 0)
			{
				B b2 = Marshal.PtrToStructure<B>(lParam);
				if ((b2.a & 1) == 0 && A(((IntPtr)wParam).ToInt32(), b2))
				{
					return new IntPtr(1);
				}
			}
			return A(IntPtr.Zero, code, wParam, lParam);
		}

		private bool A(int P_0, B P_1)
		{
			int num;
			global::c.b b2;
			PressButton pressButton;
			bool flag;
			switch (P_0)
			{
			case 513:
				num = 0;
				goto IL_0041;
			case 519:
				num = 1;
				goto IL_0041;
			case 514:
			case 520:
				b2 = this.m_A.A((P_0 == 520) ? PressButton.Middle : PressButton.Left);
				break;
			case 512:
				b2 = this.m_A.A(P_1.A, P_1.a);
				break;
			default:
				{
					return false;
				}
				IL_0041:
				pressButton = (PressButton)num;
				this.m_A.BeginInvoke((Action)delegate
				{
					this.m_a?.Invoke();
				});
				flag = global::c.C.A(pressButton, (A(17) & 0x8000) != 0) && A(P_1.A, P_1.a);
				b2 = this.m_A.A(pressButton, flag, P_1.A, P_1.a);
				break;
			}
			TimeSpan? wait = b2.Wait;
			if (wait.HasValue)
			{
				TimeSpan valueOrDefault = wait.GetValueOrDefault();
				this.m_A = A(IntPtr.Zero, this.m_A, (uint)valueOrDefault.TotalMilliseconds, IntPtr.Zero);
			}
			if (b2.Replay != Replay.None)
			{
				A(this.m_a, 32769, new IntPtr((int)this.m_A.Button), new IntPtr((b2.Replay == Replay.Click) ? 1 : 0));
			}
			return b2.Swallow;
		}

		private static bool A(int P_0, int P_1)
		{
			nint num = A(new a
			{
				A = P_0,
				a = P_1
			});
			if (num == IntPtr.Zero)
			{
				return false;
			}
			A(num, out var num2);
			if (num2 != Environment.ProcessId)
			{
				if (!global::c.c.m_A)
				{
					return !A(num2);
				}
				return true;
			}
			return false;
		}

		private static bool A(uint P_0)
		{
			nint num = A(4096u, false, P_0);
			if (num == IntPtr.Zero)
			{
				return true;
			}
			try
			{
				if (!A(num, 8u, out var num2))
				{
					return true;
				}
				try
				{
					int num3;
					int num4;
					return !A(num2, 20, out num3, 4, out num4) || num3 != 0;
				}
				finally
				{
					B(num2);
				}
			}
			finally
			{
				B(num);
			}
		}

		[DllImport("user32.dll", EntryPoint = "SetWindowsHookEx", SetLastError = true)]
		private static extern nint A(int P_0, A P_1, nint P_2, uint P_3);

		[DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0);

		[DllImport("user32.dll", EntryPoint = "CallNextHookEx")]
		private static extern nint A(nint P_0, int P_1, nint P_2, nint P_3);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandle")]
		private static extern nint A(string? P_0);

		[DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadId")]
		private static extern uint a();

		[DllImport("user32.dll", EntryPoint = "GetMessage")]
		private static extern int A(out b P_0, nint P_1, uint P_2, uint P_3);

		[DllImport("user32.dll", EntryPoint = "PeekMessage")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(out b P_0, nint P_1, uint P_2, uint P_3, uint P_4);

		[DllImport("user32.dll", EntryPoint = "PostThreadMessage")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(uint P_0, int P_1, nint P_2, nint P_3);

		[DllImport("user32.dll", EntryPoint = "SetTimer")]
		private static extern nuint A(nint P_0, nuint P_1, uint P_2, nint P_3);

		[DllImport("user32.dll", EntryPoint = "KillTimer")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, nuint P_1);

		[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
		private static extern short A(int P_0);

		[DllImport("user32.dll", EntryPoint = "WindowFromPoint")]
		private static extern nint A(a P_0);

		[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
		private static extern uint A(nint P_0, out uint P_1);

		[DllImport("user32.dll", EntryPoint = "SetThreadDpiAwarenessContext")]
		private static extern nint a(nint P_0);

		[DllImport("kernel32.dll", EntryPoint = "OpenProcess")]
		private static extern nint A(uint P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1, uint P_2);

		[DllImport("advapi32.dll", EntryPoint = "OpenProcessToken")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, uint P_1, out nint P_2);

		[DllImport("advapi32.dll", EntryPoint = "GetTokenInformation")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, int P_1, out int P_2, int P_3, out int P_4);

		[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool B(nint P_0);

		[CompilerGenerated]
		private void B()
		{
			this.m_A?.Invoke();
		}

		[CompilerGenerated]
		private void b()
		{
			this.m_a?.Invoke();
		}
	}
}

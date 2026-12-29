using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Island;

namespace B
{
	internal sealed class L(string Id, string Name, BluetoothDeviceKind Kind, int Percent, bool Connected, bool Approximate = false) : IEquatable<L>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly BluetoothDeviceKind m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		public const int a = 20;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(L);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public BluetoothDeviceKind Kind
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = bluetoothDeviceKind;
			}
		}

		public int Percent
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public bool Connected
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public bool Approximate
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = flag;
			}
		}

		public bool Low => Percent < 20;

		public L(string Id, string Name, BluetoothDeviceKind Kind, int Percent, bool Connected, bool Approximate = false)
		{
			this.m_A = Id;
			this.a = Name;
			this.m_A = Kind;
			this.m_A = Percent;
			this.m_A = Connected;
			this.a = Approximate;
			base._002Ector();
		}

		public static BluetoothDeviceKind A(string? P_0)
		{
			if (P_0 == null)
			{
				return BluetoothDeviceKind.Other;
			}
			if (P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aek(), StringComparison.OrdinalIgnoreCase) || P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeL(), StringComparison.OrdinalIgnoreCase) || P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ael(), StringComparison.OrdinalIgnoreCase))
			{
				return BluetoothDeviceKind.Headphones;
			}
			if (P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeM(), StringComparison.OrdinalIgnoreCase))
			{
				return BluetoothDeviceKind.Speaker;
			}
			if (P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aem(), StringComparison.OrdinalIgnoreCase))
			{
				return BluetoothDeviceKind.Keyboard;
			}
			if (P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeN(), StringComparison.OrdinalIgnoreCase) || P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aen(), StringComparison.OrdinalIgnoreCase) || P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeO(), StringComparison.OrdinalIgnoreCase))
			{
				return BluetoothDeviceKind.Mouse;
			}
			if (P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeo(), StringComparison.OrdinalIgnoreCase))
			{
				return BluetoothDeviceKind.Gamepad;
			}
			return BluetoothDeviceKind.Other;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeP());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aep());
			P_0.Append(Kind.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAo());
			P_0.Append(Percent.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeQ());
			P_0.Append(Connected.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeq());
			P_0.Append(Approximate.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeR());
			P_0.Append(Low.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(L? P_0, L? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(L? P_0, L? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<BluetoothDeviceKind>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as L);
		}

		[CompilerGenerated]
		public bool Equals(L? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<BluetoothDeviceKind>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(this.a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public L A()
		{
			return new L(this);
		}

		[CompilerGenerated]
		private L(L original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out BluetoothDeviceKind P_2, out int P_3, out bool P_4, out bool P_5)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Kind;
			P_3 = Percent;
			P_4 = Connected;
			P_5 = Approximate;
		}
	}
	internal sealed class l
	{
		private readonly HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal);

		public List<L> A(IEnumerable<L> P_0)
		{
			List<L> list = new List<L>();
			foreach (L item in P_0)
			{
				if (!item.Low)
				{
					this.m_A.Remove(item.Id);
				}
				else if (item.Connected && this.m_A.Add(item.Id))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}
}
namespace b
{
	internal static class L
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<FileInfo, DateTime> A;

			internal DateTime A(FileInfo P_0)
			{
				return P_0.LastWriteTimeUtc;
			}
		}

		public static string? A(string sessionId, string? P_1 = null)
		{
			string path = Path.Combine(P_1 ?? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJF(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJf());
			try
			{
				if (!Directory.Exists(path))
				{
					return null;
				}
				foreach (FileInfo item in from fileInfo in new DirectoryInfo(path).EnumerateFiles(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJG(), SearchOption.AllDirectories)
					orderby fileInfo.LastWriteTimeUtc descending
					select fileInfo)
				{
					string text = File.ReadAllText(item.FullName);
					if (!text.Contains(sessionId, StringComparison.Ordinal))
					{
						continue;
					}
					using JsonDocument jsonDocument = JsonDocument.Parse(text);
					JsonElement rootElement = jsonDocument.RootElement;
					if (rootElement.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJg(), out var value) && value.GetString() == sessionId && rootElement.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJH(), out var value2) && value2.ValueKind == JsonValueKind.String)
					{
						return value2.GetString();
					}
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
			{
			}
			return null;
		}

		public static string? a(string sessionId, string? P_1 = null)
		{
			string text = P_1 ?? Environment.GetEnvironmentVariable(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJh());
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJI());
			}
			try
			{
				string path = Path.Combine(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJi());
				if (!File.Exists(path))
				{
					return null;
				}
				string result = null;
				foreach (string item in File.ReadLines(path, Encoding.UTF8))
				{
					if (!item.Contains(sessionId, StringComparison.Ordinal))
					{
						continue;
					}
					using JsonDocument jsonDocument = JsonDocument.Parse(item);
					if (jsonDocument.RootElement.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJJ(), out var value) && value.GetString() == sessionId && jsonDocument.RootElement.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJj(), out var value2) && value2.ValueKind == JsonValueKind.String)
					{
						result = value2.GetString();
					}
				}
				return result;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
			{
				return null;
			}
		}
	}
	internal sealed class l
	{
		private delegate bool A(nint P_0, nint P_1);

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			public long A;

			internal bool A((long Handle, string Title) w)
			{
				return w.Title.Contains(this.A, StringComparison.OrdinalIgnoreCase);
			}

			internal bool a((long Handle, string Title) w)
			{
				if (w.Handle == this.A)
				{
					return A(w);
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public l A;

			public long A;

			public string A;

			public AgentSession A;

			internal void A()
			{
				this.A.A(this.A, this.A, this.A.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm());
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public uint A;

			public List<(long, string)> A;

			internal bool A(nint P_0, nint P_1)
			{
				if (l.A(P_0) && l.A(P_0, 4u) == IntPtr.Zero && l.A(P_0, out uint num) != 0 && num == this.A)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					l.A(P_0, stringBuilder, stringBuilder.Capacity);
					if (stringBuilder.Length > 0)
					{
						this.A.Add((((IntPtr)P_0).ToInt64(), stringBuilder.ToString()));
					}
				}
				return true;
			}
		}

		private const int m_A = 9;

		private const int m_a = 8;

		private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(400L);

		private readonly ICompanionLog m_A;

		private const uint m_A = 4u;

		public l(ICompanionLog log)
		{
			this.m_A = log;
		}

		public static long A(IReadOnlyList<(long Handle, string Title)> candidates, string P_1, long P_2)
		{
			a CS_0024_003C_003E8__locals9 = new a();
			CS_0024_003C_003E8__locals9.A = P_1;
			CS_0024_003C_003E8__locals9.A = P_2;
			if (string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals9.A))
			{
				return CS_0024_003C_003E8__locals9.A;
			}
			if (candidates.Any<(long, string)>(((long Handle, string Title) tuple2) => tuple2.Handle == CS_0024_003C_003E8__locals9.A && CS_0024_003C_003E8__locals9.A(tuple2)))
			{
				return CS_0024_003C_003E8__locals9.A;
			}
			(long, string) tuple = candidates.FirstOrDefault(((long Handle, string Title) tuple2) => tuple2.Title.Contains(CS_0024_003C_003E8__locals9.A, StringComparison.OrdinalIgnoreCase));
			if (tuple.Item1 == 0L)
			{
				return CS_0024_003C_003E8__locals9.A;
			}
			return tuple.Item1;
		}

		public void A(AgentSession P_0)
		{
			long A = b(P_0);
			if (A != 0L && a(new IntPtr(A)))
			{
				nint num = new IntPtr(A);
				if (B(num))
				{
					l.A(num, 9);
				}
				if (b(num))
				{
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJK());
				}
			}
			string A2 = a(P_0);
			if (A != 0L && A2 != null)
			{
				Task.Run(delegate
				{
					this.A(A, A2, P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm());
				});
			}
		}

		private static string? a(AgentSession P_0)
		{
			if (B(P_0))
			{
				return L.A(P_0.Id);
			}
			if (!(P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()) || !string.Equals(P_0.HostProcess, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJk(), StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return L.a(P_0.Id);
		}

		private static bool B(AgentSession P_0)
		{
			if (P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm())
			{
				if (!(P_0.Entrypoint == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJL()))
				{
					return string.Equals(P_0.HostProcess, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm(), StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			return false;
		}

		private static long b(AgentSession P_0)
		{
			if (P_0.HostWindow == 0L || !a(new IntPtr(P_0.HostWindow)))
			{
				if (P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
				{
					Process[] processesByName = Process.GetProcessesByName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJl());
					foreach (Process process in processesByName)
					{
						using (process)
						{
							try
							{
								if (process.MainWindowHandle != IntPtr.Zero)
								{
									return ((IntPtr)process.MainWindowHandle).ToInt64();
								}
							}
							catch (Exception ex) when (((ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
							{
							}
						}
					}
				}
				return 0L;
			}
			if (P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
			{
				return P_0.HostWindow;
			}
			l.A(new IntPtr(P_0.HostWindow), out var A);
			List<(long, string)> A2 = new List<(long, string)>();
			l.A(delegate(nint num2, nint num4)
			{
				if (l.A(num2) && l.A(num2, 4u) == IntPtr.Zero && l.A(num2, out var num3) != 0 && num3 == A)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					l.A(num2, stringBuilder, stringBuilder.Capacity);
					if (stringBuilder.Length > 0)
					{
						A2.Add((((IntPtr)num2).ToInt64(), stringBuilder.ToString()));
					}
				}
				return true;
			}, IntPtr.Zero);
			return l.A(A2, P_0.ProjectName, P_0.HostWindow);
		}

		private void A(long P_0, string P_1, bool P_2)
		{
			try
			{
				PropertyCondition condition = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button);
				bool flag = false;
				for (int num = 0; num < 8; num++)
				{
					AutomationElement automationElement = AutomationElement.FromHandle(new IntPtr(P_0));
					foreach (AutomationElement item in automationElement.FindAll(TreeScope.Descendants, condition))
					{
						if (k.A(item.Current.Name, P_1) && A(item))
						{
							this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJM());
							return;
						}
					}
					if (P_2 && !flag && num >= 2)
					{
						flag = true;
						AutomationElement automationElement3 = automationElement.FindFirst(TreeScope.Descendants, new AndCondition(new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.RadioButton), new PropertyCondition(AutomationElement.NameProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afi())));
						if ((object)automationElement3 != null && automationElement3.TryGetCurrentPattern(SelectionItemPattern.Pattern, out var patternObject))
						{
							((SelectionItemPattern)patternObject).Select();
						}
					}
					Thread.Sleep(l.m_A);
				}
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJm());
			}
			catch (Exception ex) when (((ex is ElementNotAvailableException || ex is InvalidOperationException || ex is COMException || ex is Win32Exception) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJN(), ex);
			}
		}

		private static bool A(AutomationElement P_0)
		{
			if (P_0.TryGetCurrentPattern(InvokePattern.Pattern, out var patternObject))
			{
				((InvokePattern)patternObject).Invoke();
				return true;
			}
			return false;
		}

		[DllImport("user32.dll", EntryPoint = "EnumWindows")]
		private static extern bool A(A P_0, nint P_1);

		[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0);

		[DllImport("user32.dll", EntryPoint = "GetWindow")]
		private static extern nint A(nint P_0, uint P_1);

		[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
		private static extern uint A(nint P_0, out uint P_1);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowText")]
		private static extern int A(nint P_0, StringBuilder P_1, int P_2);

		[DllImport("user32.dll", EntryPoint = "IsWindow")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool a(nint P_0);

		[DllImport("user32.dll", EntryPoint = "IsIconic")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool B(nint P_0);

		[DllImport("user32.dll", EntryPoint = "ShowWindow")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0, int P_1);

		[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool b(nint P_0);
	}
}

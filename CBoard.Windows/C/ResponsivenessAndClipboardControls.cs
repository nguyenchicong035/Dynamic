using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.App.Island;
using b;

namespace C
{
	internal sealed class D
	{
		internal static readonly TimeSpan A = TimeSpan.FromSeconds(30L);

		private int m_A;

		private int a;

		private double m_A;

		[CompilerGenerated]
		private int B;

		private string m_A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();

		private string a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();

		[CompilerGenerated]
		private TimeSpan a;

		[CompilerGenerated]
		private double a;

		public int CpuMinutes
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			private set
			{
				B = num;
			}
		}

		public TimeSpan MaxLatency
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			private set
			{
				this.a = timeSpan;
			}
		}

		public double MaxCpuMinute
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			private set
			{
				a = num;
			}
		}

		public void A(TimeSpan P_0, string P_1 = "")
		{
			if (!(P_0 >= D.A))
			{
				if (P_0.TotalMilliseconds >= 250.0)
				{
					this.m_A++;
				}
				if (P_0.TotalMilliseconds >= 1000.0)
				{
					this.a++;
				}
				if (P_0 > MaxLatency)
				{
					MaxLatency = P_0;
					this.m_A = P_1;
				}
			}
		}

		public void A(double P_0, string P_1)
		{
			this.m_A += P_0;
			CpuMinutes++;
			if (CpuMinutes == 1 || P_0 > MaxCpuMinute)
			{
				MaxCpuMinute = P_0;
				this.a = P_1;
			}
		}

		public d A()
		{
			d result = new d(this.m_A, this.a, MaxLatency, this.m_A, (CpuMinutes == 0) ? 0.0 : (this.m_A / (double)CpuMinutes), MaxCpuMinute, this.a);
			int num = (CpuMinutes = 0);
			this.m_A = (this.a = num);
			double num3 = (MaxCpuMinute = 0.0);
			this.m_A = num3;
			MaxLatency = TimeSpan.Zero;
			this.m_A = (this.a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			return result;
		}
	}
	internal sealed class d(int Stalls250, int Stalls1000, TimeSpan MaxLatency, string MaxLatencyContext, double CpuAverage, double MaxCpuMinute, string MaxCpuContext) : IEquatable<d>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly TimeSpan m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(d);
			}
		}

		public int Stalls250
		{
			[CompilerGenerated]
			get
			{
				return this.Stalls250;
			}
			[CompilerGenerated]
			init
			{
				this.Stalls250 = num;
			}
		}

		public int Stalls1000
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = num;
			}
		}

		public TimeSpan MaxLatency
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = timeSpan;
			}
		}

		public string MaxLatencyContext
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = text;
			}
		}

		public double CpuAverage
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

		public double MaxCpuMinute
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = num;
			}
		}

		public string MaxCpuContext
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public d(int Stalls250, int Stalls1000, TimeSpan MaxLatency, string MaxLatencyContext, double CpuAverage, double MaxCpuMinute, string MaxCpuContext)
		{
			this.m_A = Stalls250;
			this.a = Stalls1000;
			this.m_A = MaxLatency;
			this.m_A = MaxLatencyContext;
			this.m_A = CpuAverage;
			this.a = MaxCpuMinute;
			a = MaxCpuContext;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMS());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMs());
			P_0.Append(Stalls250.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMT());
			P_0.Append(Stalls1000.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMt());
			P_0.Append(MaxLatency.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMU());
			P_0.Append((object?)MaxLatencyContext);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMu());
			P_0.Append(CpuAverage.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMV());
			P_0.Append(MaxCpuMinute.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMv());
			P_0.Append((object?)MaxCpuContext);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(d? P_0, d? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(d? P_0, d? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Stalls250)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as d);
		}

		[CompilerGenerated]
		public bool Equals(d? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Stalls250, other.Stalls250) && EqualityComparer<int>.Default.Equals(this.a, other.a) && EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public d A()
		{
			return new d(this);
		}

		[CompilerGenerated]
		private d(d original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out int P_0, out int P_1, out TimeSpan P_2, out string P_3, out double P_4, out double P_5, out string P_6)
		{
			P_0 = Stalls250;
			P_1 = Stalls1000;
			P_2 = MaxLatency;
			P_3 = MaxLatencyContext;
			P_4 = CpuAverage;
			P_5 = MaxCpuMinute;
			P_6 = MaxCpuContext;
		}
	}
}
namespace c
{
	internal sealed class D : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<global::C.x, bool> A;

			public static Func<global::C.x, bool> a;

			public static Func<global::C.x, bool> B;

			internal bool A(global::C.x P_0)
			{
				return !string.IsNullOrWhiteSpace(P_0.Text);
			}

			internal bool a(global::C.x P_0)
			{
				return P_0.Pinned;
			}

			internal bool B(global::C.x P_0)
			{
				return !P_0.Pinned;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public Point A;

			public bool A;

			internal bool A()
			{
				return D.A(this.A).GetValueOrDefault(this.A);
			}
		}

		public const int A = 10;

		private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(800L);

		private readonly global::C.y m_A;

		private readonly global::C.Z m_A;

		private readonly c m_A;

		private readonly QuickPasteWindow m_A = new QuickPasteWindow();

		private Point m_A;

		private Task<bool> m_A = Task.FromResult(result: false);

		public D(global::C.y history, global::C.Z monitor, Dispatcher dispatcher)
		{
			this.m_A = history;
			this.m_A = monitor;
			this.m_A.Picked += OnPicked;
			this.m_A = new c(dispatcher);
			this.m_A.Fired += OnFired;
			this.m_A.Pressed += OnPressed;
		}

		public static IReadOnlyList<global::C.x> A(IReadOnlyList<global::C.x> P_0)
		{
			List<global::C.x> source = P_0.Where((global::C.x x) => !string.IsNullOrWhiteSpace(x.Text)).ToList();
			return source.Where((global::C.x x) => x.Pinned).Concat(source.Where((global::C.x x) => !x.Pinned).Take(10)).ToList();
		}

		public void Dispose()
		{
			this.m_A.Dispose();
			this.m_A.Close();
		}

		private void OnFired()
		{
			if (global::b.f.A(out Point A))
			{
				this.m_A = A;
				bool A2 = d.A();
				this.m_A = Task.Run(() => D.A(A).GetValueOrDefault(A2));
				this.m_A.A(D.A(this.m_A.Items), A);
			}
		}

		private void OnPressed()
		{
			if (this.m_A.IsOpen && !this.m_A.A())
			{
				this.m_A.a();
			}
		}

		private async void OnPicked(global::C.x entry)
		{
			this.m_A.B();
			global::C.x x = entry.A();
			x.Kind = ClipboardKind.Text;
			if (global::c.B.a(x, TimeProvider.System))
			{
				bool flag;
				try
				{
					flag = await this.m_A.WaitAsync(D.m_A).ConfigureAwait(continueOnCapturedContext: true);
				}
				catch (TimeoutException)
				{
					flag = false;
				}
				if (flag && global::b.f.A(out Point point))
				{
					d.A(this.m_A, point);
					await Task.Delay(60).ConfigureAwait(continueOnCapturedContext: true);
					d.a();
				}
			}
		}

		private static bool? A(Point P_0)
		{
			try
			{
				AutomationElement automationElement = AutomationElement.FromPoint(P_0);
				int num = 0;
				while ((object)automationElement != null && num < 4)
				{
					ControlType controlType = automationElement.Current.ControlType;
					if (controlType == ControlType.Edit || controlType == ControlType.Document)
					{
						if (!automationElement.Current.IsEnabled || !automationElement.Current.IsKeyboardFocusable)
						{
							return false;
						}
						object patternObject;
						return automationElement.TryGetCurrentPattern(ValuePattern.Pattern, out patternObject) ? new bool?(!((ValuePattern)patternObject).Current.IsReadOnly) : ((controlType == ControlType.Edit) ? new bool?(true) : ((bool?)null));
					}
					automationElement = TreeWalker.ControlViewWalker.GetParent(automationElement);
					num++;
				}
			}
			catch (Exception ex) when (((ex is ElementNotAvailableException || ex is COMException || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
			}
			return null;
		}
	}
	internal static class d
	{
		private struct A
		{
			public uint A;

			public a A;
		}

		[StructLayout(LayoutKind.Explicit)]
		private struct a
		{
			[FieldOffset(0)]
			public B A;

			[FieldOffset(0)]
			public b A;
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
			public ushort A;

			public ushort a;

			public uint A;

			public uint a;

			public nint A;
		}

		private struct C
		{
			public int A;

			public int a;

			public nint A;

			public int B;

			public int b;
		}

		private const uint m_A = 0u;

		private const uint m_a = 1u;

		private const uint m_B = 1u;

		private const uint m_b = 2u;

		private const uint m_C = 4u;

		private const uint c = 32u;

		private const uint D = 64u;

		private const uint d = 16384u;

		private const uint E = 32768u;

		private const uint e = 2u;

		private const ushort m_A = 17;

		private const ushort m_a = 86;

		private const int m_A = 32513;

		private const int m_a = 1;

		public static bool A()
		{
			C c2 = new C
			{
				A = Marshal.SizeOf<C>()
			};
			if (A(ref c2) && (c2.a & 1) != 0)
			{
				return c2.A == A(IntPtr.Zero, 32513);
			}
			return false;
		}

		public static void A(PressButton P_0, bool P_1)
		{
			uint num;
			uint num2;
			if (P_0 != PressButton.Middle)
			{
				num = 2u;
				num2 = 4u;
			}
			else
			{
				num = 32u;
				num2 = 64u;
			}
			A((!P_1) ? new A[1] { A(num) } : new A[2]
			{
				A(num),
				A(num2)
			});
		}

		public static void A(Point P_0, Point P_1)
		{
			A(new A[4]
			{
				A(P_0),
				A(2u),
				A(4u),
				A(P_1)
			});
		}

		public static void a()
		{
			A(new A[4]
			{
				A(17, 0u),
				A(86, 0u),
				A(86, 2u),
				A(17, 2u)
			});
		}

		private static A A(uint P_0)
		{
			return new A
			{
				A = 0u,
				A = new a
				{
					A = new B
					{
						a = P_0
					}
				}
			};
		}

		private static A A(Point P_0)
		{
			int num = A(76);
			int num2 = A(77);
			int num3 = Math.Max(2, A(78));
			int num4 = Math.Max(2, A(79));
			B b2 = new B
			{
				A = (int)Math.Round((P_0.X - (double)num) * 65535.0 / (double)(num3 - 1)),
				a = (int)Math.Round((P_0.Y - (double)num2) * 65535.0 / (double)(num4 - 1)),
				a = 49153u
			};
			return new A
			{
				A = 0u,
				A = new a
				{
					A = b2
				}
			};
		}

		private static A A(ushort P_0, uint P_1)
		{
			return new A
			{
				A = 1u,
				A = new a
				{
					A = new b
					{
						A = P_0,
						A = P_1
					}
				}
			};
		}

		private static void A(A[] P_0)
		{
			A((uint)P_0.Length, P_0, Marshal.SizeOf<A>());
		}

		[DllImport("user32.dll", EntryPoint = "GetCursorInfo")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(ref C P_0);

		[DllImport("user32.dll", EntryPoint = "LoadCursor")]
		private static extern nint A(nint P_0, int P_1);

		[DllImport("user32.dll", EntryPoint = "SendInput", SetLastError = true)]
		private static extern uint A(uint P_0, A[] P_1, int P_2);

		[DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
		private static extern int A(int P_0);
	}
}

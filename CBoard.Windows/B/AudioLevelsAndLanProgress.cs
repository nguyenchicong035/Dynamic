using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Island;
using CBoard.Windows.Core.Lan;
using NAudio.Dsp;
using a;

namespace B
{
	internal readonly struct I : IEquatable<I>
	{
		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly double B;

		[CompilerGenerated]
		private readonly double b;

		[CompilerGenerated]
		private readonly double C;

		[CompilerGenerated]
		private readonly bool m_A;

		public double Level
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

		public double Bass
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public double Mid
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = num;
			}
		}

		public double Treble
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = num;
			}
		}

		public double Beat
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = num;
			}
		}

		public bool Fake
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

		public I(double Level, double Bass, double Mid, double Treble, double Beat, bool Fake)
		{
			this.m_A = Level;
			a = Bass;
			B = Mid;
			b = Treble;
			C = Beat;
			this.m_A = Fake;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEY());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEy());
			P_0.Append(Level.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEZ());
			P_0.Append(Bass.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEz());
			P_0.Append(Mid.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeA());
			P_0.Append(Treble.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aea());
			P_0.Append(Beat.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeB());
			P_0.Append(Fake.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(I P_0, I P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(I P_0, I P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<double>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is I)
			{
				return Equals((I)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(I other)
		{
			if (EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(a, other.a) && EqualityComparer<double>.Default.Equals(B, other.B) && EqualityComparer<double>.Default.Equals(b, other.b) && EqualityComparer<double>.Default.Equals(C, other.C))
			{
				return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out double P_0, out double P_1, out double P_2, out double P_3, out double P_4, out bool P_5)
		{
			P_0 = Level;
			P_1 = Bass;
			P_2 = Mid;
			P_3 = Treble;
			P_4 = Beat;
			P_5 = Fake;
		}
	}
	internal sealed class i
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			internal float A(int P_0)
			{
				return (float)(0.5 - 0.5 * Math.Cos(Math.PI * 2.0 * (double)P_0 / 2047.0));
			}
		}

		public const int A = 48000;

		public const double A = 1.5;

		private const int a = 2048;

		private const int B = 11;

		private const int b = 8;

		private const int C = 170;

		private const double a = 16.0;

		private const double B = 2.0;

		private const double b = 1.5;

		private const double C = 0.12;

		private const double c = 1.0;

		private const double D = 0.4;

		private const double d = 0.05;

		private static readonly double[] m_A = new double[3] { 1.0, 0.8, 0.6 };

		private const double E = 0.0001;

		private static readonly float[] m_A = (from P_0 in Enumerable.Range(0, 2048)
			select (float)(0.5 - 0.5 * Math.Cos(Math.PI * 2.0 * (double)P_0 / 2047.0))).ToArray();

		private readonly float[] a = new float[2048];

		private readonly Complex[] m_A = new Complex[2048];

		private readonly float[] B = new float[1025];

		private readonly double[] a = new double[4]
		{
			double.NaN,
			double.NaN,
			double.NaN,
			double.NaN
		};

		private readonly double[] B = new double[3];

		private readonly double[] b = new double[4];

		private readonly double[] C = new double[4];

		private readonly double[] c = new double[3];

		private int c;

		private double e;

		private double F;

		private double f;

		private double G;

		private double g;

		private double H;

		private double h;

		private double I = 1.0;

		[CompilerGenerated]
		private double i;

		public double SilentFor
		{
			[CompilerGenerated]
			get
			{
				return i;
			}
			[CompilerGenerated]
			private set
			{
				i = num;
			}
		}

		public bool Silent => SilentFor >= 1.5;

		public I A(ReadOnlySpan<float> P_0, double P_1)
		{
			int num = P_0.Length / 2;
			double num2 = 0.0;
			for (int num3 = 0; num3 < num; num3++)
			{
				float num4 = (P_0[2 * num3] + P_0[2 * num3 + 1]) * 0.5f;
				num2 += (double)(num4 * num4);
				this.a[c] = num4;
				c = (c + 1) % 2048;
			}
			double num5 = Math.Sqrt(num2 / (double)Math.Max(1, num));
			bool flag = num == 0 || num5 < 0.0001;
			SilentFor = (flag ? (SilentFor + P_1) : 0.0);
			I += P_1;
			if (flag)
			{
				for (int num6 = 0; num6 < b.Length; num6++)
				{
					A(ref b[num6], 0.0, P_1);
				}
				A(0.0, 0.0);
				return new I(b[0], b[1], b[2], b[3], 0.0, Fake: false);
			}
			for (int num7 = 0; num7 < 2048; num7++)
			{
				this.m_A[num7].X = this.a[(c + num7) % 2048] * global::B.i.m_A[num7];
				this.m_A[num7].Y = 0f;
			}
			FastFourierTransform.FFT(forward: true, 11, this.m_A);
			double[] array = new double[3];
			double[] array2 = new double[3];
			for (int num8 = 1; num8 <= 1024; num8++)
			{
				int num9 = ((num8 > 8) ? ((num8 <= 170) ? 1 : 2) : 0);
				double num10 = Math.Sqrt(this.m_A[num8].X * this.m_A[num8].X + this.m_A[num8].Y * this.m_A[num8].Y);
				array[num9] += num10 * num10;
				float num11 = (float)Math.Log(1.0 + 1000.0 * num10);
				array2[num9] += Math.Max(0f, num11 - this.B[num8]);
				this.B[num8] = num11;
			}
			double num12 = Math.Log(1.0 + 1000000.0 * array[0]);
			array2[0] = Math.Max(0.0, num12 - e) * 8.0;
			e = num12;
			double num13 = 0.0;
			double[] array3 = new double[4];
			int[] array4 = new int[3] { 8, 162, 854 };
			for (int num14 = 0; num14 < 3; num14++)
			{
				double num15 = array2[num14] / (double)array4[num14];
				double num16 = B[num14];
				double num17 = ((num16 > 0.0) ? (num15 / Math.Max(num16, 0.05)) : 1.0);
				num13 += global::B.i.m_A[num14] * num17;
				double num18 = Math.Max(this.c[num14], 0.05);
				array3[num14 + 1] = Math.Clamp((num17 - 1.0 - num18) / (3.0 * num18), 0.0, 1.0);
				this.c[num14] += (Math.Abs(num17 - 1.0) - this.c[num14]) * Math.Min(1.0, P_1 / 1.0);
				B[num14] = ((num16 > 0.0) ? (num16 + (num15 - num16) * Math.Min(1.0, P_1 / 2.0)) : num15);
			}
			double num19 = (array3[0] = A(num13, P_1));
			for (int num20 = 0; num20 < array3.Length; num20++)
			{
				double val = Math.Max(array3[num20], num19 * ((num20 == 0) ? 1.0 : global::B.i.m_A[num20 - 1]));
				C[num20] = Math.Max(val, C[num20] * Math.Exp((0.0 - P_1) / 0.12));
			}
			double[] array5 = new double[4]
			{
				20.0 * Math.Log10(num5),
				A(array[0]),
				A(array[1]),
				A(array[2])
			};
			for (int num21 = 0; num21 < array5.Length; num21++)
			{
				double num22 = (double.IsNaN(a[num21]) ? array5[num21] : Math.Max(array5[num21], a[num21] - 2.0 * P_1));
				a[num21] = num22;
				double num23 = Math.Clamp((array5[num21] - (num22 - 16.0)) / 16.0, 0.0, 1.0);
				A(ref b[num21], 0.4 * num23 + 0.6 * C[num21], P_1);
			}
			return new I(b[0], b[1], b[2], b[3], num19, Fake: false);
		}

		private double A(double P_0, double P_1 = 0.0)
		{
			double result = 0.0;
			double num = H - f;
			F += P_1;
			if (F >= 1.0 && H > h && H >= P_0 && num > 1.5 * Math.Max(G, 0.05) && I >= 0.12)
			{
				g = Math.Max(g, num);
				result = Math.Clamp(num / Math.Min(g, 4.0 * Math.Max(G, 0.05)), 0.05, 1.0);
				I = 0.0;
			}
			g *= Math.Exp((0.0 - P_1) / 4.0);
			double num2 = Math.Min(1.0, P_1 / 1.0);
			double num3 = Math.Min(P_0, f + 4.0 * Math.Max(G, 0.05));
			G += (Math.Abs(num3 - f) - G) * num2;
			f += (num3 - f) * num2;
			double num4 = H;
			h = num4;
			H = P_0;
			return result;
		}

		private static double A(double P_0)
		{
			return 10.0 * Math.Log10(P_0 + 1E-12);
		}

		private static void A(ref double P_0, double P_1, double P_2)
		{
			double num = ((P_1 > P_0) ? 0.03 : 0.12);
			P_0 += (P_1 - P_0) * (1.0 - Math.Exp((0.0 - P_2) / num));
		}
	}
}
namespace b
{
	internal static class I
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<AgentSession, bool> A;

			public static Func<AgentSession, bool> a;

			public static Func<AgentSession, bool> B;

			public static Func<AgentSession, string> A;

			public static Func<AgentSession, AgentSessionState> A;

			internal bool A(AgentSession P_0)
			{
				return P_0.State == AgentSessionState.NeedsApproval;
			}

			internal bool a(AgentSession P_0)
			{
				return P_0.State == AgentSessionState.NeedsInput;
			}

			internal bool B(AgentSession P_0)
			{
				return P_0.State == AgentSessionState.Working;
			}

			internal string b(AgentSession P_0)
			{
				return P_0.Id;
			}

			internal AgentSessionState C(AgentSession P_0)
			{
				return P_0.State;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public DateTimeOffset A;

			internal bool A(AgentSession P_0)
			{
				if (P_0.State == AgentSessionState.Done)
				{
					return this.A - P_0.UpdatedAt < I.A;
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public Dictionary<string, AgentSessionState> A;

			internal bool A(AgentSession P_0)
			{
				if (P_0.State == AgentSessionState.Done && this.A.TryGetValue(P_0.Id, out var value))
				{
					return value != AgentSessionState.Done;
				}
				return false;
			}
		}

		public static readonly TimeSpan A = TimeSpan.FromSeconds(8L);

		public static PetMood A(IslandSnapshot P_0, DateTimeOffset P_1, bool P_2 = false)
		{
			if (P_0.Pending.Count > 0 || P_0.Sessions.Any((AgentSession agentSession) => agentSession.State == AgentSessionState.NeedsApproval))
			{
				return PetMood.NeedsApproval;
			}
			if (P_0.Sessions.Any((AgentSession agentSession) => agentSession.State == AgentSessionState.NeedsInput))
			{
				return PetMood.NeedsInput;
			}
			if (P_0.Sessions.Any((AgentSession agentSession) => agentSession.State == AgentSessionState.Working))
			{
				return PetMood.Working;
			}
			if (P_0.Sessions.Any((AgentSession agentSession) => agentSession.State == AgentSessionState.Done && P_1 - agentSession.UpdatedAt < I.A))
			{
				return PetMood.Happy;
			}
			if (!P_2)
			{
				return PetMood.Sleeping;
			}
			return PetMood.Listening;
		}

		public static bool A(IslandSnapshot P_0, IslandSnapshot P_1)
		{
			Dictionary<string, AgentSessionState> A = P_0.Sessions.ToDictionary<AgentSession, string, AgentSessionState>((AgentSession agentSession) => agentSession.Id, (AgentSession agentSession) => agentSession.State, StringComparer.Ordinal);
			AgentSessionState value;
			return P_1.Sessions.Any((AgentSession agentSession) => agentSession.State == AgentSessionState.Done && A.TryGetValue(agentSession.Id, out value) && value != AgentSessionState.Done);
		}
	}
	internal sealed class i(LanFile file, long offset) : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private LanFile m_A = file;

		[CompilerGenerated]
		private long m_A = offset;

		private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ee(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ec(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ed()
		};

		private static readonly Brush m_A = A(15902298, 13193323);

		private static readonly Brush m_a = A(9338096, 5200853);

		private static readonly Brush B = A(15026253);

		private static readonly Brush b = A(5991296);

		private bool m_A;

		private long m_a;

		[CompilerGenerated]
		private PropertyChangedEventHandler? m_A;

		public string Name => this.file.Name;

		public string Ext
		{
			get
			{
				string extension = Path.GetExtension(this.file.Name);
				if (extension != null)
				{
					int length = extension.Length;
					if (length > 1 && length <= 5)
					{
						return extension.Substring(1).ToUpperInvariant();
					}
				}
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aff();
			}
		}

		public Brush Tile
		{
			get
			{
				string extension = Path.GetExtension(this.file.Name);
				if (i.m_A.Contains(extension))
				{
					return i.m_A;
				}
				string text = extension;
				if (global::A.o.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiO() + text))
				{
					return i.m_a;
				}
				if (extension.Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase))
				{
					return B;
				}
				return b;
			}
		}

		private bool Done
		{
			get
			{
				if (this.m_a >= this.file.Size)
				{
					return this.m_A;
				}
				return false;
			}
		}

		public string Meta
		{
			get
			{
				if (this.m_A && !Done)
				{
					if (this.m_a <= 0)
					{
						return global::a.A.Phone_FileWaiting;
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendFormatted(this.m_a * 100 / Math.Max(this.file.Size, 1L));
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				return global::C.e.A(this.file.Size);
			}
		}

		public double Progress
		{
			get
			{
				if (this.file.Size != 0L)
				{
					return Math.Clamp((double)this.m_a / (double)this.file.Size, 0.0, 1.0);
				}
				return 1.0;
			}
		}

		public Visibility BarVisibility
		{
			get
			{
				if (!this.m_A || Done)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility TickVisibility
		{
			get
			{
				if (!Done)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public double RowOpacity
		{
			get
			{
				if (!this.m_A || this.m_a != 0L || this.file.Size <= 0)
				{
					return 1.0;
				}
				return 0.45;
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				PropertyChangedEventHandler propertyChangedEventHandler = this.m_A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref this.m_A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				PropertyChangedEventHandler propertyChangedEventHandler = this.m_A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref this.m_A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
		}

		public void A(long P_0)
		{
			this.m_A = true;
			this.m_a = Math.Clamp(P_0 - this.offset, 0L, this.file.Size);
			string[] array = new string[5]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aio(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiP(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aip(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiQ(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afJ()
			};
			foreach (string propertyName in array)
			{
				this.m_A?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		private static Brush A(int P_0, int P_1)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(a(P_0), a(P_1), 45.0);
			linearGradientBrush.Freeze();
			return linearGradientBrush;
		}

		private static Brush A(int P_0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(a(P_0));
			solidColorBrush.Freeze();
			return solidColorBrush;
		}

		private static Color a(int P_0)
		{
			return Color.FromRgb((byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0);
		}
	}
}

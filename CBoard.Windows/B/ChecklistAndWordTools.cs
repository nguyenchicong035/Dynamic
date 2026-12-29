using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.App.Views;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Word;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using a;

namespace B
{
	internal static class C
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, bool> A;

			public static Func<string, bool> a;
		}

		[CompilerGenerated]
		private sealed class a
		{
			public double A;

			public double a;

			internal bool A((string, double, double) P_0)
			{
				if (Math.Abs(this.A - P_0.Item2) < 0.5)
				{
					return Math.Abs(a - P_0.Item3) < 0.5;
				}
				return false;
			}
		}

		internal static bool A(string P_0)
		{
			string text = System.IO.Path.GetExtension(P_0).ToLowerInvariant();
			if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBW() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acm() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aco() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acP())
			{
				return true;
			}
			return false;
		}

		internal static bool a(string P_0)
		{
			if (A(P_0))
			{
				return !System.IO.Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBW(), StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		internal static b? B(string P_0)
		{
			if (a(P_0))
			{
				return null;
			}
			using (FileStream fileStream = File.OpenRead(P_0))
			{
				Span<byte> span = stackalloc byte[8];
				if (fileStream.Read(span) == 8 && ((ReadOnlySpan<byte>)span).SequenceEqual((ReadOnlySpan<byte>)new byte[8] { 208, 207, 17, 224, 161, 177, 26, 225 }))
				{
					throw new OfficeException(OfficeErrorKind.PasswordRequired, P_0);
				}
			}
			try
			{
				using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(P_0, isEditable: false);
				PageSize pageSize = (wordprocessingDocument.MainDocumentPart?.Document?.Body ?? throw new InvalidDataException()).Descendants<SectionProperties>().FirstOrDefault()?.GetFirstChild<PageSize>();
				uint? num = pageSize?.Width?.Value;
				if (!num.HasValue || num.GetValueOrDefault() == 0 || (pageSize.Height?.Value ?? 0) == 0)
				{
					return null;
				}
				return new b((double)pageSize.Width.Value * 25.4 / 1440.0, (double)pageSize.Height.Value * 25.4 / 1440.0, pageSize.Orient?.Value == PageOrientationValues.Landscape || pageSize.Width.Value > pageSize.Height.Value);
			}
			catch (Exception ex) when (((ex is OpenXmlPackageException || ex is FileFormatException) ? 1 : 0) != 0)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, P_0, ex);
			}
		}

		internal static string A(b? page)
		{
			if ((object)page == null)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			}
			double A = Math.Min(page.Width, page.Height);
			double a2 = Math.Max(page.Width, page.Height);
			string text = new(string, double, double)[5]
			{
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBP(), 210.0, 297.0),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBp(), 215.9, 279.4),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adG(), 297.0, 420.0),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adg(), 148.0, 210.0),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adH(), 215.9, 355.6)
			}.FirstOrDefault(((string, double, double) P_0) => Math.Abs(A - P_0.Item2) < 0.5 && Math.Abs(a2 - P_0.Item3) < 0.5).Item1;
			if (text == null)
			{
				text = page.Width.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe(), global::a.A.Culture ?? CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET() + page.Height.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe(), global::a.A.Culture ?? CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adh();
			}
			return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + (page.Landscape ? global::a.A.Tools_Landscape : global::a.A.Tools_Portrait).ToLower(global::a.A.Culture ?? CultureInfo.CurrentCulture);
		}

		internal static string A(WordMergeMode P_0)
		{
			if (P_0 != WordMergeMode.NewSection)
			{
				return global::a.A.Tools_WordPageHint;
			}
			return global::a.A.Tools_WordSectionHint;
		}

		internal static string b(string? first)
		{
			return System.IO.Path.GetFileNameWithoutExtension(first ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS()) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adI();
		}

		internal static bool C(string P_0)
		{
			if (!string.IsNullOrWhiteSpace(P_0) && P_0.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) < 0 && P_0.EndsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBW(), StringComparison.OrdinalIgnoreCase))
			{
				return !string.IsNullOrWhiteSpace(System.IO.Path.GetFileNameWithoutExtension(P_0));
			}
			return false;
		}

		internal static string? A(IEnumerable<string> P_0, bool P_1)
		{
			if (!P_1)
			{
				string text = P_0.FirstOrDefault(a);
				if (text != null)
				{
					return global::a.A.A(global::a.A.Tools_WordOldFormat, System.IO.Path.GetFileName(text));
				}
			}
			return null;
		}

		internal static bool A(IReadOnlyList<string> P_0, bool P_1)
		{
			if (P_0.Count >= 2 && P_0.All(A))
			{
				return A((IEnumerable<string>)P_0, P_1) == null;
			}
			return false;
		}
	}
	internal sealed class c(string Text, bool Done) : IEquatable<c>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(c);
			}
		}

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return this.Text;
			}
			[CompilerGenerated]
			init
			{
				this.Text = text;
			}
		}

		public bool Done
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

		public c(string Text, bool Done)
		{
			this.m_A = Text;
			this.m_A = Done;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adi());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ew());
			P_0.Append((object?)Text);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAP());
			P_0.Append(Done.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(c? P_0, c? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(c? P_0, c? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Text)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as c);
		}

		[CompilerGenerated]
		public bool Equals(c? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Text, other.Text))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public c A()
		{
			return new c(this);
		}

		[CompilerGenerated]
		private c(c original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out bool P_1)
		{
			P_0 = Text;
			P_1 = Done;
		}
	}
}
namespace b
{
	internal sealed class C
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<System.Windows.Media.Color, SolidColorBrush> A;

			internal SolidColorBrush A(System.Windows.Media.Color P_0)
			{
				return global::b.C.A(new SolidColorBrush(P_0));
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public global::b.C A;

			public double A;

			internal (double, double) A((double Start, double Strength) s)
			{
				return ((this.A.m_a - s.Start) / 0.9, s.Strength * this.A);
			}

			internal (double At, double) a((double At, double Strength) b)
			{
				return (At: b.At, b.Strength * this.A);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public double A;

			public double a;

			public double B;

			public double b;

			public double C;

			public Func<double, Point> A;

			public Func<double, Point> a;

			public Func<double, Point> B;

			public Func<double, Point> b;

			public Func<double, Point> C;

			public Func<double, Point> c;

			public Func<double, Point> D;

			public Func<double, Point> d;

			internal Point A(double P_0, double P_1, double P_2, double P_3)
			{
				return new Point(P_0 + this.A * Math.Cos(P_2 + P_3 * Math.PI / 2.0), P_1 + this.A * Math.Sin(P_2 + P_3 * Math.PI / 2.0));
			}

			internal Point A(double P_0)
			{
				return new Point(this.A + P_0 * this.a, 0.0);
			}

			internal Point a(double P_0)
			{
				return A(this.B - this.A, this.A, -Math.PI / 2.0, P_0);
			}

			internal Point B(double P_0)
			{
				return new Point(this.B, this.A + P_0 * this.b);
			}

			internal Point b(double P_0)
			{
				return A(this.B - this.A, this.C - this.A, 0.0, P_0);
			}

			internal Point C(double P_0)
			{
				return new Point(this.B - this.A - P_0 * this.a, this.C);
			}

			internal Point c(double P_0)
			{
				return A(this.A, this.C - this.A, Math.PI / 2.0, P_0);
			}

			internal Point D(double P_0)
			{
				return new Point(0.0, this.C - this.A - P_0 * this.b);
			}

			internal Point d(double P_0)
			{
				return A(this.A, this.A, Math.PI, P_0);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct b
		{
			public int A;

			public double A;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct C
		{
			public StreamGeometryContext A;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct c
		{
			public double A;

			public double a;
		}

		private static readonly Dictionary<string, (double Attack, double Decay)> m_A = new Dictionary<string, (double, double)>
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl()] = (0.03, 0.2),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF()] = (0.03, 0.18),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC()] = (0.08, 0.6),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf()] = (0.0, 0.2),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE()] = (0.03, 0.28),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()] = (0.02, 0.42),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc()] = (0.12, 0.9),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()] = (0.01, 0.3),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe()] = (0.12, 0.6),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD()] = (0.02, 0.35),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd()] = (0.01, 0.45),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG()] = (0.02, 0.3)
		};

		private static readonly HashSet<string> m_A = new HashSet<string>
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd()
		};

		private const double m_A = 110.0;

		private static readonly double[] m_A = new double[4] { 0.5, 0.8, 0.6, 0.35 };

		private static readonly System.Windows.Media.Color[] m_A = new System.Windows.Media.Color[8]
		{
			A(3199320),
			A(3199320),
			A(3199320),
			A(3199320),
			A(3199320),
			A(16756768),
			A(16756768),
			A(16729402)
		};

		private readonly global::b.b m_A;

		private readonly double[] m_a = new double[4];

		private readonly List<(double Start, double Strength)> m_A = new List<(double, double)>();

		private string m_A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR();

		private d m_A = global::b.d.A;

		private (System.Windows.Media.Color A, System.Windows.Media.Color B) m_A = (A: Colors.MediumPurple, B: Colors.Orange);

		private global::B.I m_A;

		private double m_a;

		private double m_B;

		private double m_b;

		private double m_C;

		private double m_c;

		private double D;

		private bool m_A;

		private int m_A;

		private int m_a = -1;

		private int m_B = -1;

		private int m_b = -2;

		private double d;

		private double E;

		private double e;

		private double F = 9.0;

		private double f;

		private double G = -9.0;

		private double g = -9.0;

		private double H;

		private double h = 1.0;

		private int m_C = 1;

		private int m_c;

		private bool m_a = true;

		private bool m_B;

		private double I;

		private double i = 12.4;

		private Size m_A;

		private readonly double[] m_B = new double[18];

		private int D;

		private readonly List<(double At, double Strength)> m_a = new List<(double, double)>();

		[CompilerGenerated]
		private Action<double>? m_A;

		private bool m_b = true;

		private Brush[] m_A = global::b.C.m_A.Select((System.Windows.Media.Color P_0) => A(new SolidColorBrush(P_0))).ToArray();

		private Brush m_A = Brushes.White;

		private Brush m_a = Brushes.Transparent;

		private Brush m_B = Brushes.Transparent;

		private Brush m_b = Brushes.Transparent;

		public string Theme
		{
			get
			{
				return this.m_A;
			}
			set
			{
				string text = global::b.D.A(text2)?.Id ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR();
				if (text != this.m_A)
				{
					this.m_A = text;
					this.m_a = true;
				}
			}
		}

		public d Palette
		{
			get
			{
				return this.m_A;
			}
			set
			{
				if (d2 != this.m_A)
				{
					this.m_A = d2;
					this.m_a = true;
				}
			}
		}

		public (System.Windows.Media.Color A, System.Windows.Media.Color B) Cover
		{
			get
			{
				return this.m_A;
			}
			set
			{
				(System.Windows.Media.Color, System.Windows.Media.Color) tuple = value;
				(System.Windows.Media.Color, System.Windows.Media.Color) tuple2 = this.m_A;
				if (tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2)
				{
					this.m_A = value;
					this.m_a = true;
				}
			}
		}

		public bool Animates => this.m_A != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();

		public bool Settled
		{
			get
			{
				if (!this.m_B)
				{
					return this.m_B < 0.004;
				}
				return false;
			}
		}

		public event Action<double>? PetBeat
		{
			[CompilerGenerated]
			add
			{
				Action<double> action = this.m_A;
				Action<double> action2;
				do
				{
					action2 = action;
					Action<double> value2 = (Action<double>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<double> action = this.m_A;
				Action<double> action2;
				do
				{
					action2 = action;
					Action<double> value2 = (Action<double>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public C(global::b.b parts)
		{
			this.m_A = parts;
		}

		public void A(double P_0)
		{
			this.m_B = 0.0;
			this.m_b = 0.0;
			this.m_B = true;
			this.m_C = P_0;
			this.m_c = 0.0;
			this.m_A = false;
			Array.Clear(this.m_a);
			this.m_A.Clear();
			this.m_A = 0;
			this.m_a = -1;
			H = 0.0;
			F = 9.0;
			f = 0.0;
			g = -9.0;
			Array.Clear(this.m_B);
			this.m_a.Clear();
		}

		public void A(double P_0, global::B.I P_1, bool P_2, bool P_3 = false)
		{
			this.m_a += P_0;
			h += P_0;
			this.m_C -= P_0;
			this.m_B = P_2 && !P_3;
			this.m_b = ((this.m_B && this.m_C <= 0.0) ? 1.0 : (this.m_B ? this.m_B : 0.0));
			double num = ((this.m_b > this.m_B) ? 0.1 : (P_3 ? 0.04 : 0.2));
			this.m_B += (this.m_b - this.m_B) * Math.Min(1.0, P_0 / num);
			if (this.m_b == 0.0 || this.m_C > 0.0)
			{
				global::B.I i2 = P_1;
				i2.Beat = 0.0;
				P_1 = i2;
			}
			this.m_A = P_1;
			bool fake = P_1.Fake;
			(double Attack, double Decay) tuple = global::b.C.m_A[this.m_A];
			double item = tuple.Attack;
			double item2 = tuple.Decay;
			double num2 = (fake ? Math.Min(P_1.Beat, 0.55) : P_1.Beat);
			if (num2 > 0.0)
			{
				this.D = Math.Max(num2, this.m_c);
				this.m_A = true;
			}
			if (this.m_A)
			{
				this.m_c = ((item > 0.0) ? Math.Min(this.D, this.m_c + P_0 / item * this.D) : this.D);
				this.m_A = this.m_c < this.D;
			}
			else
			{
				this.m_c *= Math.Exp((0.0 - P_0) / (item2 / 3.0));
			}
			double[] array = new double[4]
			{
				P_1.Bass,
				(P_1.Bass + P_1.Mid) / 2.0,
				P_1.Mid,
				P_1.Treble
			};
			for (int num3 = 0; num3 < this.m_a.Length; num3++)
			{
				double val = Math.Clamp(array[num3] * (fake ? 0.6 : 1.0) + 0.06 * Math.Sin(this.m_a * (double)(7 + num3 * 3)), 0.0, 1.0);
				this.m_a[num3] = Math.Max(val, this.m_a[num3] * Math.Exp((0.0 - P_0) / 0.06));
			}
			E += P_0;
			if (E >= 1.0 / 30.0)
			{
				int num4 = Math.Min(8, (int)Math.Floor(P_1.Level * 9.0 * this.m_B));
				if (num4 >= this.m_A)
				{
					this.m_A = num4;
				}
				else if ((e += E) >= 0.05)
				{
					this.m_A = Math.Max(num4, this.m_A - 1);
					e = 0.0;
				}
				if (this.m_A >= this.m_a)
				{
					this.m_a = this.m_A;
					d = 0.4;
				}
				else if ((d -= E) <= 0.0)
				{
					this.m_a = Math.Max(this.m_A, this.m_a - 1);
					d = 0.08;
				}
				E = 0.0;
			}
			F = ((P_1.Beat >= 0.5 && !fake) ? 0.0 : (F + P_0));
			f = ((P_1.Beat >= 0.8 && !fake) ? 0.06 : (f - P_0));
			if (P_1.Beat >= 0.6 && !fake)
			{
				g = this.m_a;
				this.m_C = this.m_C % 997 + 1;
				this.m_b = true;
			}
			if (P_1.Beat >= 0.3)
			{
				if (this.m_a - G > 0.32)
				{
					G = this.m_a;
					this.m_A?.Invoke(Math.Min(1.0, P_1.Beat));
				}
				this.m_c++;
				if (!fake || this.m_c % 2 == 1)
				{
					this.m_A.Add((this.m_a, fake ? 0.5 : Math.Min(1.0, P_1.Beat)));
				}
				D++;
				for (int num5 = 0; num5 < 4; num5++)
				{
					this.m_B[(D * 7 + num5 * 5) % this.m_B.Length] = (fake ? 0.5 : Math.Min(1.0, P_1.Beat));
				}
			}
			for (int num6 = 0; num6 < this.m_B.Length; num6++)
			{
				this.m_B[num6] *= Math.Exp((0.0 - P_0) / 0.15);
			}
			if (P_1.Beat >= 0.2)
			{
				if (this.m_a.Count != 0)
				{
					double num7 = this.m_a;
					List<(double At, double Strength)> list = this.m_a;
					if (!(num7 - list[list.Count - 1].At > 0.25))
					{
						goto IL_066c;
					}
				}
				this.m_a.Add((this.m_a, fake ? 0.5 : Math.Min(1.0, P_1.Beat)));
			}
			goto IL_066c;
			IL_066c:
			this.m_a.RemoveAll(((double At, double Strength) tuple2) => this.m_a - tuple2.At >= 3.672727272727273);
			i = (i + P_0 * 60.0 * this.m_B * (fake ? 0.09 : ((0.22 + 0.6 * P_1.Level) * (1.0 + 1.5 * this.m_c)))) % 60.0;
			this.m_A.RemoveAll(((double Start, double Strength) tuple2) => this.m_a - tuple2.Start >= 0.9);
			double num8 = P_1.Level * (fake ? 0.6 : 1.0);
			H += (num8 - H) * Math.Min(1.0, P_0 / ((num8 > H) ? 0.12 : 0.2));
			I = (I + P_0 * this.m_B * (0.12 + 2.4 * P_1.Bass * P_1.Bass * (fake ? 0.4 : 1.0))) % 1.0;
		}

		public void A(Size P_0, CornerRadius P_1, Size P_2, bool P_3 = false)
		{
			if (!P_3 && global::b.C.m_A.Contains(this.m_A) && h < 1.0 / 31.0 && !Settled)
			{
				return;
			}
			h = 0.0;
			if (this.m_a)
			{
				a();
				this.m_a = false;
				this.m_B = -1;
				this.m_b = -2;
			}
			double A = this.m_B;
			double num = this.m_A.Level * A;
			double num2 = this.m_A.Bass * A;
			double num3 = this.m_c * A;
			double width = P_0.Width;
			double height = P_0.Height;
			double num4 = width;
			global::b.b b2 = this.m_A;
			global::b.C.A(b2.BgCopy, num4, height, P_1, 0.0);
			ShadowBorder bgFill = b2.BgFill;
			CornerRadius cornerRadius = (b2.BgTint.CornerRadius = P_1);
			bgFill.CornerRadius = cornerRadius;
			string text = this.m_A;
			double num5 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC()) ? (1.0 + (num * 0.025 + num3 * 0.015) * A) : ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE())) ? 1.0 : (1.0 + 0.05 * num3 * A)));
			double num6 = num5;
			ScaleTransform obj = (ScaleTransform)b2.BgCopy.RenderTransform;
			num5 = (obj.ScaleY = num6);
			obj.ScaleX = num5;
			double num8 = ((this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()) ? b(this.m_a - g) : 0.0);
			text = this.m_A;
			num5 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE()) ? (num2 * 0.14 * A) : ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb())) ? 0.0 : ((num8 * 0.6 + (this.m_A.Fake ? (Math.Min(0.3, this.m_c) * A * 0.4) : 0.0)) * A)));
			double num9 = num5;
			System.Windows.Controls.Border bgTint = b2.BgTint;
			num5 = (b2.InnerTint.Opacity = num9);
			bgTint.Opacity = num5;
			double width2 = P_2.Width;
			double height2 = P_2.Height;
			double num11 = width2;
			b2.InnerTint.Width = num11;
			b2.InnerTint.Height = height2;
			text = this.m_A;
			if (text != null)
			{
				switch (text.Length)
				{
				case 7:
					switch (text[0])
					{
					case 'b':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC())
						{
							this.A(num4, height, P_1, 4.0 + 8.0 * num3, 1.0 + 3.0 * num3, (0.18 + 0.5 * num3 + 0.15 * num) * A);
							ScaleTransform obj2 = (ScaleTransform)b2.Dot.RenderTransform;
							num5 = (obj2.ScaleY = 1.0 + num * 0.8 * A);
							obj2.ScaleX = num5;
							b2.Dot.Opacity = 0.55 + 0.45 * num;
						}
						break;
					case 'm':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD())
						{
							this.A(num11, height2);
							a(A);
						}
						break;
					}
					break;
				case 4:
					switch (text[0])
					{
					case 'n':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR())
						{
							this.A(num4, height, P_1, 4.0 + 6.0 * num + 4.0 * num3, 0.0, (0.3 + 0.5 * num3) * A);
							global::b.C.A(b2.Tube, num4, height, P_1, 1.0);
							b2.Tube.Opacity = (0.55 + 0.45 * num) * (0.35 + 0.65 * A);
							b2.Tube.BorderBrush = ((f > 0.0) ? this.m_b : this.m_B);
							this.A(num4 + 2.0, height + 2.0, global::b.C.A(P_1, 1.0), num2, A);
						}
						break;
					case 'b':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb())
						{
							this.A(num4, height, P_1, 10.0, 0.0, num8 * 0.5 * A);
							if (this.m_b)
							{
								(Geometry Main, Geometry Twigs) tuple3 = global::b.C.A(this.m_C, num11, height2);
								Geometry item3 = tuple3.Main;
								Geometry item4 = tuple3.Twigs;
								System.Windows.Shapes.Path boltGlow = b2.BoltGlow;
								Geometry data = (b2.BoltCore.Data = item3);
								boltGlow.Data = data;
								System.Windows.Shapes.Path twigGlow = b2.TwigGlow;
								data = (b2.TwigCore.Data = item4);
								twigGlow.Data = data;
								this.m_b = false;
							}
							b2.Bolt.Opacity = num8 * A;
						}
						break;
					case 'd':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE())
						{
							double num16 = Math.Min(1.0, F / 0.42);
							global::b.C.A(b2.Ring, num4, height, P_1, num16 * 14.0);
							b2.Ring.Opacity = (1.0 - num16) * 0.8 * A;
						}
						break;
					case 'w':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe())
						{
							var (data2, data3, data4) = global::b.C.A(this.m_a, H * A, this.m_A.Select(((double Start, double Strength) tuple4) => ((this.m_a - tuple4.Start) / 0.9, tuple4.Strength * A)), num11, height2);
							b2.WaveBack.Data = data2;
							b2.WaveFront.Data = data3;
							b2.WaveCrest.Data = data4;
						}
						break;
					}
					break;
				case 5:
					switch (text[0])
					{
					case 'r':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf())
						{
							this.A();
						}
						break;
					case 's':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd())
						{
							this.A(num11, height2);
							a(num, A);
						}
						break;
					case 'p':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG())
						{
							(Geometry Line, double PenY) tuple = global::b.C.A(this.m_a, this.m_a.Select(((double At, double Strength) tuple4) => (At: tuple4.At, tuple4.Strength * A)), num11);
							Geometry item = tuple.Line;
							double item2 = tuple.PenY;
							System.Windows.Shapes.Path heartGlow = b2.HeartGlow;
							Geometry data = (b2.HeartLine.Data = item);
							heartGlow.Data = data;
							Canvas.SetLeft(b2.HeartPen, num11 - 10.0);
							Canvas.SetTop(b2.HeartPen, item2 - 2.0);
							b2.Heart.Opacity = 0.35 + 0.65 * A;
							b2.Heart.Width = num11;
							b2.Heart.Height = height2;
						}
						break;
					}
					break;
				case 6:
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc())
					{
						double num12 = (this.m_a / 8.0 + this.m_A.Mid * 0.04) % 2.0;
						double num13 = ((num12 < 1.0) ? num12 : (2.0 - num12));
						double num14 = num11 / 360.0;
						Canvas.SetLeft(b2.Aurora1, (-40.0 + num13 * 240.0) * num14);
						Canvas.SetLeft(b2.Aurora2, (200.0 - num13 * 220.0) * num14);
						Ellipse aurora = b2.Aurora1;
						num5 = (b2.Aurora2.Opacity = Math.Min(1.0, (0.5 + 0.3 * num + 0.25 * num3) * A * this.m_A.AuroraK));
						aurora.Opacity = num5;
					}
					break;
				}
			}
			if (this.m_A != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl() && this.m_A != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf() && b2.Eq.Visibility == Visibility.Visible)
			{
				for (int num18 = 0; num18 < b2.Bars.Length; num18++)
				{
					((ScaleTransform)b2.Bars[num18].RenderTransform).ScaleY = 0.22 + 0.78 * this.m_a[num18] * A;
				}
			}
			b2.Inner.Width = num11;
			b2.Inner.Height = height2;
		}

		private void A(double P_0, double P_1, CornerRadius P_2, double P_3, double P_4)
		{
			double num = 0.24 + 0.12 * P_3;
			double num2 = Math.Max(P_2.TopRight, P_2.BottomRight);
			for (int num3 = 0; num3 < this.m_A.Bands.Length; num3++)
			{
				double num4 = I + (double)num3 * 0.5;
				Point[] array = new Point[15];
				for (int num5 = 0; num5 <= 14; num5++)
				{
					Point point = A(num4 + num * (double)num5 / 14.0, P_0, P_1, num2);
					array[num5] = new Point(point.X - 1.0, point.Y - 1.0);
				}
				for (int num6 = 0; num6 < 14; num6++)
				{
					LineGeometry obj = (LineGeometry)this.m_A.BandSegments[num3][num6].Data;
					obj.StartPoint = array[num6];
					obj.EndPoint = array[num6 + 1];
				}
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(array[0], isFilled: false, isClosed: false);
					streamGeometryContext.PolyLineTo(array.Skip(1).ToList(), isStroked: true, isSmoothJoin: true);
				}
				streamGeometry.Freeze();
				this.m_A.BandGlows[num3].Data = streamGeometry;
				this.m_A.BandGlows[num3].Opacity = 0.35 + 0.65 * P_3;
				this.m_A.Bands[num3].Opacity = (0.55 + 0.45 * P_3) * P_4;
			}
		}

		private void a(double P_0)
		{
			global::b.b b2 = this.m_A;
			double marqueeOff = this.m_A.MarqueeOff;
			double num = (this.m_A.Fake ? 0.0 : (0.4 * this.m_c * P_0));
			for (int num2 = 0; num2 < b2.Bulbs.Length; num2++)
			{
				double num3 = Math.Min(1.0, A(num2, i) * P_0 + num);
				b2.Bulbs[num2].Opacity = marqueeOff + (1.0 - marqueeOff) * num3;
				ScaleTransform obj = (ScaleTransform)b2.Bulbs[num2].RenderTransform;
				double scaleX = (obj.ScaleY = 0.75 + 0.6 * num3);
				obj.ScaleX = scaleX;
			}
		}

		private void A(double P_0, double P_1)
		{
			if (!(this.m_A == new Size(P_0, P_1)))
			{
				this.m_A = new Size(P_0, P_1);
				global::b.b b2 = this.m_A;
				for (int num = 0; num < b2.Bulbs.Length; num++)
				{
					Point point = A((double)num / (double)b2.Bulbs.Length, P_0 - 6.0, P_1 - 6.0, 16.0);
					Canvas.SetLeft(b2.Bulbs[num], point.X + 3.0 - 1.6);
					Canvas.SetTop(b2.Bulbs[num], point.Y + 3.0 - 1.6);
				}
				for (int num2 = 0; num2 < b2.Stars.Length; num2++)
				{
					Canvas.SetLeft(b2.Stars[num2], global::b.b.A[num2].X * P_0 / 360.0);
				}
			}
		}

		internal static double A(int P_0, double P_1)
		{
			double num = 0.0;
			double[] array = new double[2]
			{
				P_1,
				P_1 + 30.0
			};
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				double num3 = ((array[num2] - (double)P_0) % 60.0 + 60.0) % 60.0;
				num = Math.Max(num, Math.Max(Math.Exp((0.0 - num3) / 4.5), Math.Max(0.0, 1.0 - (60.0 - num3) / 1.2)));
			}
			return num;
		}

		private void a(double P_0, double P_1)
		{
			for (int num = 0; num < this.m_A.Stars.Length; num++)
			{
				System.Windows.Shapes.Path obj = this.m_A.Stars[num];
				double num2 = 0.5 + 0.5 * Math.Sin(this.m_a * (2.0 + (double)(num % 5) * 0.7) * (0.6 + this.m_A.Treble) + (double)num * 2.1);
				double num3 = this.m_B[num];
				obj.Opacity = Math.Min(1.0, (0.15 + 0.45 * num2 * (0.4 + 0.6 * P_0)) * (0.3 + 0.7 * P_1) + num3);
				ScaleTransform obj2 = (ScaleTransform)obj.RenderTransform;
				double scaleX = (obj2.ScaleY = 0.7 + 0.25 * num2 + 0.9 * num3);
				obj2.ScaleX = scaleX;
			}
		}

		internal static (Geometry Line, double PenY) A(double P_0, IEnumerable<(double At, double Strength)> beats, double P_2)
		{
			List<(double, double)> list = beats.ToList();
			double num = P_2 - 8.0;
			List<Point> list2 = new List<Point>();
			double num2 = 30.0;
			for (double num3 = 36.0; num3 <= num + 0.01; num3 += 2.0)
			{
				double num4 = P_0 - (num - num3) / 110.0;
				num2 = 30.0;
				foreach (var item3 in list)
				{
					double item = item3.Item1;
					double item2 = item3.Item2;
					num2 += B(num4 - item) * item2;
				}
				list2.Add(new Point(num3, num2));
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(list2[0], isFilled: false, isClosed: false);
				streamGeometryContext.PolyLineTo(list2.Skip(1).ToList(), isStroked: true, isSmoothJoin: true);
			}
			streamGeometry.Freeze();
			return (Line: streamGeometry, PenY: num2);
		}

		internal static double B(double P_0)
		{
			if (!(P_0 < 0.0))
			{
				if (!(P_0 < 0.025))
				{
					if (!(P_0 < 0.055))
					{
						if (!(P_0 < 0.085))
						{
							if (!(P_0 < 0.11))
							{
								if (P_0 > 0.2 && P_0 < 0.36)
								{
									return -2.5 * Math.Sin(Math.PI * (P_0 - 0.2) / 0.16);
								}
								return 0.0;
							}
							return 4.0 - 4.0 * (P_0 - 0.085) / 0.025;
						}
						return -11.0 + 15.0 * (P_0 - 0.055) / 0.03;
					}
					return 2.0 - 13.0 * (P_0 - 0.025) / 0.03;
				}
				return 2.0 * P_0 / 0.025;
			}
			return 0.0;
		}

		internal static Point A(double P_0, double P_1, double P_2, double P_3)
		{
			B CS_0024_003C_003E8__locals49 = new B();
			CS_0024_003C_003E8__locals49.A = P_3;
			CS_0024_003C_003E8__locals49.B = P_1;
			CS_0024_003C_003E8__locals49.C = P_2;
			CS_0024_003C_003E8__locals49.A = Math.Min(CS_0024_003C_003E8__locals49.A, Math.Min(CS_0024_003C_003E8__locals49.B, CS_0024_003C_003E8__locals49.C) / 2.0);
			CS_0024_003C_003E8__locals49.a = CS_0024_003C_003E8__locals49.B - 2.0 * CS_0024_003C_003E8__locals49.A;
			CS_0024_003C_003E8__locals49.b = CS_0024_003C_003E8__locals49.C - 2.0 * CS_0024_003C_003E8__locals49.A;
			double num = Math.PI * CS_0024_003C_003E8__locals49.A / 2.0;
			double num2 = (P_0 - Math.Floor(P_0)) * (2.0 * CS_0024_003C_003E8__locals49.a + 2.0 * CS_0024_003C_003E8__locals49.b + 4.0 * num);
			(double, Func<double, Point>)[] array = new(double, Func<double, Point>)[8]
			{
				(CS_0024_003C_003E8__locals49.a, (double num5) => new Point(CS_0024_003C_003E8__locals49.A + num5 * CS_0024_003C_003E8__locals49.a, 0.0)),
				(num, (double num5) => CS_0024_003C_003E8__locals49.A(CS_0024_003C_003E8__locals49.B - CS_0024_003C_003E8__locals49.A, CS_0024_003C_003E8__locals49.A, -Math.PI / 2.0, num5)),
				(CS_0024_003C_003E8__locals49.b, (double num5) => new Point(CS_0024_003C_003E8__locals49.B, CS_0024_003C_003E8__locals49.A + num5 * CS_0024_003C_003E8__locals49.b)),
				(num, (double num5) => CS_0024_003C_003E8__locals49.A(CS_0024_003C_003E8__locals49.B - CS_0024_003C_003E8__locals49.A, CS_0024_003C_003E8__locals49.C - CS_0024_003C_003E8__locals49.A, 0.0, num5)),
				(CS_0024_003C_003E8__locals49.a, (double num5) => new Point(CS_0024_003C_003E8__locals49.B - CS_0024_003C_003E8__locals49.A - num5 * CS_0024_003C_003E8__locals49.a, CS_0024_003C_003E8__locals49.C)),
				(num, (double num5) => CS_0024_003C_003E8__locals49.A(CS_0024_003C_003E8__locals49.A, CS_0024_003C_003E8__locals49.C - CS_0024_003C_003E8__locals49.A, Math.PI / 2.0, num5)),
				(CS_0024_003C_003E8__locals49.b, (double num5) => new Point(0.0, CS_0024_003C_003E8__locals49.C - CS_0024_003C_003E8__locals49.A - num5 * CS_0024_003C_003E8__locals49.b)),
				(num, (double num5) => CS_0024_003C_003E8__locals49.A(CS_0024_003C_003E8__locals49.A, CS_0024_003C_003E8__locals49.A, Math.PI, num5))
			};
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				var (num4, func) = array[num3];
				if (num2 <= num4 || (num4 <= 0.0 && num2 <= 0.0))
				{
					return func((num4 > 0.0) ? (num2 / num4) : 0.0);
				}
				num2 -= num4;
			}
			return new Point(CS_0024_003C_003E8__locals49.A, 0.0);
		}

		private static void A(FrameworkElement P_0, double P_1, double P_2, CornerRadius P_3, double P_4)
		{
			Canvas.SetLeft(P_0, 0.0 - P_4);
			Canvas.SetTop(P_0, 0.0 - P_4);
			P_0.Width = P_1 + 2.0 * P_4;
			P_0.Height = P_2 + 2.0 * P_4;
			if (P_0 is System.Windows.Controls.Border border)
			{
				border.CornerRadius = A(P_3, P_4);
			}
		}

		private static CornerRadius A(CornerRadius P_0, double P_1)
		{
			return new CornerRadius((P_0.TopLeft > 0.0) ? (P_0.TopLeft + P_1) : 0.0, (P_0.TopRight > 0.0) ? (P_0.TopRight + P_1) : 0.0, (P_0.BottomRight > 0.0) ? (P_0.BottomRight + P_1) : 0.0, (P_0.BottomLeft > 0.0) ? (P_0.BottomLeft + P_1) : 0.0);
		}

		private void A(double P_0, double P_1, CornerRadius P_2, double P_3, double P_4, double P_5)
		{
			A(this.m_A.Glow, P_0, P_1, P_2, P_4);
			((BlurEffect)this.m_A.Glow.Effect).Radius = P_3 * 1.5;
			this.m_A.Glow.Opacity = Math.Clamp(P_5, 0.0, 1.0);
		}

		private void A()
		{
			if (this.m_A != this.m_B || this.m_a != this.m_b)
			{
				this.m_B = this.m_A;
				this.m_b = this.m_a;
				for (int num = 0; num < this.m_A.Cells.Length; num++)
				{
					this.m_A.Cells[num].Fill = ((num < this.m_A) ? this.m_A[num] : ((num == this.m_a - 1 && this.m_a > this.m_A) ? this.m_A : this.m_a));
				}
			}
		}

		private void a()
		{
			global::b.b b2 = this.m_A;
			string text = this.m_A;
			d d2 = this.m_A;
			SolidColorBrush solidColorBrush = A(new SolidColorBrush(d2.Sky));
			b2.BgFill.Background = A(new SolidColorBrush(d2.Bg));
			System.Windows.Media.Color color = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()) ? d2.BoltBg : d2.Sky);
			System.Windows.Controls.Border bgTint = b2.BgTint;
			Brush background = (b2.InnerTint.Background = A(new SolidColorBrush(color)));
			bgTint.Background = background;
			System.Windows.Controls.Border bgTint2 = b2.BgTint;
			double opacity = (b2.InnerTint.Opacity = 0.0);
			bgTint2.Opacity = opacity;
			System.Windows.Controls.Border glow = b2.Glow;
			bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()) ? true : false);
			glow.Visibility = A(flag);
			glow = b2.Glow;
			System.Windows.Media.Color color2 = ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC())) ? ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb())) ? d2.Sky : d2.BoltGlow) : this.m_A.A);
			glow.Background = A(new SolidColorBrush(color2));
			b2.Glow.Opacity = 0.0;
			b2.Ring.Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE());
			b2.Ring.BorderBrush = solidColorBrush;
			b2.Ring.Opacity = 0.0;
			b2.Tube.Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR());
			for (int num2 = 0; num2 < b2.Bands.Length; num2++)
			{
				System.Windows.Media.Color color3 = ((num2 == 0) ? this.m_A.A : this.m_A.B);
				b2.Bands[num2].Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR());
				b2.BandGlows[num2].Stroke = A(new SolidColorBrush(a(color3)));
				for (int num3 = 0; num3 < 14; num3++)
				{
					double num4 = ((double)num3 + 1.0) / 14.0;
					double num5 = Math.Pow(num4, 3.0) * 0.85;
					System.Windows.Shapes.Path obj = b2.BandSegments[num2][num3];
					obj.Stroke = A(new SolidColorBrush(System.Windows.Media.Color.FromRgb((byte)((double)(int)color3.R + (double)(255 - color3.R) * num5), (byte)((double)(int)color3.G + (double)(255 - color3.G) * num5), (byte)((double)(int)color3.B + (double)(255 - color3.B) * num5))));
					obj.Opacity = Math.Pow(num4, 1.4);
				}
			}
			this.m_B = A(new LinearGradientBrush(this.m_A.A, this.m_A.B, 0.0));
			this.m_b = A(new LinearGradientBrush(a(this.m_A.A), a(this.m_A.B), 0.0));
			bool flag2 = text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc();
			Ellipse aurora = b2.Aurora1;
			Visibility visibility = (b2.Aurora2.Visibility = A(flag2));
			aurora.Visibility = visibility;
			b2.Aurora1.Fill = A(this.m_A.A);
			b2.Aurora2.Fill = A(this.m_A.B);
			Canvas.SetTop(b2.Aurora1, -26.0);
			Canvas.SetTop(b2.Aurora2, -26.0);
			bool flag3 = text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe();
			System.Windows.Shapes.Path waveBack = b2.WaveBack;
			System.Windows.Shapes.Path waveFront = b2.WaveFront;
			Visibility visibility3 = (b2.WaveCrest.Visibility = A(flag3));
			visibility = (waveFront.Visibility = visibility3);
			waveBack.Visibility = visibility;
			b2.WaveBack.Fill = A(new SolidColorBrush(d2.WaveBack));
			b2.WaveFront.Fill = A(new SolidColorBrush(d2.WaveFront));
			b2.WaveCrest.Stroke = A(new SolidColorBrush(d2.WaveCrest));
			bool flag4 = text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb();
			SolidColorBrush solidColorBrush2 = A(new SolidColorBrush(d2.BoltGlow));
			SolidColorBrush solidColorBrush3 = A(new SolidColorBrush(d2.BoltCore));
			System.Windows.Shapes.Path boltGlow = b2.BoltGlow;
			background = (b2.TwigGlow.Stroke = solidColorBrush2);
			boltGlow.Stroke = background;
			System.Windows.Shapes.Path boltCore = b2.BoltCore;
			background = (b2.TwigCore.Stroke = solidColorBrush3);
			boltCore.Stroke = background;
			b2.Bolt.Visibility = A(flag4);
			b2.Bolt.Opacity = 0.0;
			this.m_b = true;
			b2.Marquee.Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD());
			((DropShadowEffect)b2.Marquee.Effect).Color = this.m_A.A;
			for (int num6 = 0; num6 < b2.Bulbs.Length; num6++)
			{
				double num7 = 0.5 + 0.5 * Math.Cos(Math.PI * 2.0 * (double)num6 / (double)b2.Bulbs.Length);
				b2.Bulbs[num6].Fill = A(new SolidColorBrush(A(this.m_A.A, this.m_A.B, num7)));
			}
			b2.Sparkle.Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd());
			((DropShadowEffect)b2.Sparkle.Effect).Color = d2.SparkGlow;
			SolidColorBrush fill = A(new SolidColorBrush(d2.Spark));
			System.Windows.Shapes.Path[] stars = b2.Stars;
			for (int num8 = 0; num8 < stars.Length; num8++)
			{
				stars[num8].Fill = fill;
			}
			bool flag5 = text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG();
			b2.Heart.Visibility = A(flag5);
			b2.HeartGlow.Stroke = A(new SolidColorBrush(d2.HeartGlow));
			b2.HeartLine.Stroke = A(new SolidColorBrush(d2.Heart));
			b2.HeartPen.Fill = A(new SolidColorBrush(d2.Heart));
			StackPanel eq = b2.Eq;
			flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG()) ? true : false);
			eq.Visibility = A(!flag);
			b2.Vu.Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf());
			b2.Dot.Visibility = A(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC());
			b2.Dot.Fill = solidColorBrush;
			this.m_a = A(new SolidColorBrush(d2.Fill2));
			this.m_A = A(new SolidColorBrush(d2.Peak));
			background = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl()) ? A(new SolidColorBrush(d2.Light ? System.Windows.Media.Color.FromRgb(91, 107, 128) : System.Windows.Media.Color.FromRgb(161, 161, 170))) : ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD())) ? ((Brush)((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()) ? (d2.Light ? solidColorBrush3 : solidColorBrush2) : ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd())) ? solidColorBrush : A(new SolidColorBrush(d2.Light ? d2.Spark : d2.SparkGlow))))) : ((Brush)A(new LinearGradientBrush(this.m_A.A, this.m_A.B, new Point(0.5, 1.0), new Point(0.5, 0.0))))));
			Brush brush4 = background;
			for (int num9 = 0; num9 < b2.Bars.Length; num9++)
			{
				b2.Bars[num9].Fill = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF()) ? A(new SolidColorBrush(A(this.m_A.B, this.m_A.A, (double)num9 / ((double)b2.Bars.Length - 1.0)))) : brush4);
				((ScaleTransform)b2.Bars[num9].RenderTransform).ScaleY = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl()) ? global::b.C.m_A[num9] : 0.22);
			}
			DropShadowEffect effect = ((flag4 || flag2 || flag5) ? new DropShadowEffect
			{
				Color = d2.Bg,
				ShadowDepth = 0.0,
				BlurRadius = 7.0,
				Opacity = 1.0,
				RenderingBias = RenderingBias.Performance
			} : null);
			if (b2.Title != null)
			{
				b2.Title.Effect = effect;
			}
			if (b2.Artist != null)
			{
				b2.Artist.Effect = effect;
				if (flag2)
				{
					b2.Artist.Foreground = A(new SolidColorBrush(d2.Light ? System.Windows.Media.Color.FromArgb(204, 11, 28, 49) : System.Windows.Media.Color.FromArgb(204, 244, 244, 245)));
				}
				else
				{
					b2.Artist.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
				}
			}
		}

		private static Brush A(System.Windows.Media.Color P_0)
		{
			return A(new RadialGradientBrush(P_0, System.Windows.Media.Color.FromArgb(0, P_0.R, P_0.G, P_0.B)));
		}

		private static Visibility A(bool P_0)
		{
			if (!P_0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}

		private static System.Windows.Media.Color A(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1, double P_2)
		{
			return System.Windows.Media.Color.FromRgb((byte)Math.Round((double)(int)P_0.R * P_2 + (double)(int)P_1.R * (1.0 - P_2)), (byte)Math.Round((double)(int)P_0.G * P_2 + (double)(int)P_1.G * (1.0 - P_2)), (byte)Math.Round((double)(int)P_0.B * P_2 + (double)(int)P_1.B * (1.0 - P_2)));
		}

		private static System.Windows.Media.Color A(int P_0)
		{
			return System.Windows.Media.Color.FromRgb((byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0);
		}

		private static System.Windows.Media.Color a(System.Windows.Media.Color P_0)
		{
			return System.Windows.Media.Color.FromRgb((byte)Math.Min(255.0, (double)(int)P_0.R * 1.5), (byte)Math.Min(255.0, (double)(int)P_0.G * 1.5), (byte)Math.Min(255.0, (double)(int)P_0.B * 1.5));
		}

		private static T A<T>(T P_0) where T : Freezable
		{
			P_0.Freeze();
			return P_0;
		}

		internal static double b(double P_0)
		{
			if (!(P_0 < 0.0))
			{
				if (!(P_0 < 0.06))
				{
					if (!(P_0 < 0.1))
					{
						if (!(P_0 < 0.16))
						{
							return Math.Max(0.0, 0.9 * (1.0 - (P_0 - 0.16) / 0.22));
						}
						return 0.9;
					}
					return 0.15;
				}
				return 1.0;
			}
			return 0.0;
		}

		private static double A(int P_0, int P_1)
		{
			double num = Math.Sin((double)P_0 * 91.7 + (double)P_1 * 47.3) * 43758.5453;
			return num - Math.Floor(num);
		}

		internal static (Geometry Main, Geometry Twigs) A(int P_0, double P_1, double P_2)
		{
			b b2 = default(b);
			b2.A = P_0;
			b2.A = P_2;
			double max = b2.A - 3.0;
			double num = 4.0 + A(1, b2.A) * 14.0;
			double num2 = 8.0 + A(2, b2.A) * (b2.A - 16.0);
			double num3 = b2.A - num2;
			int item = 3;
			List<Point> list = new List<Point>
			{
				new Point(num, num2)
			};
			List<(double, double, int)> list2 = new List<(double, double, int)>();
			while (num < P_1 - 10.0)
			{
				num += 3.0 + A(item++, b2.A) * 11.0;
				if (A(item++, b2.A) > 0.8)
				{
					num3 = 5.0 + A(item++, b2.A) * (b2.A - 10.0);
				}
				bool flag = A(item++, b2.A) > 0.78;
				num2 = Math.Clamp(num2 + (num3 - num2) * 0.25 + (A(item++, b2.A) - 0.5) * (double)(flag ? 16 : 5), 3.0, max);
				list.Add(new Point(num, num2));
				if (list2.Count < 2 && num > (double)(80 + list2.Count * 130) && A(item++, b2.A) > 0.6)
				{
					list2.Add((num, num2, item));
				}
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(list[0], isFilled: false, isClosed: false);
				streamGeometryContext.PolyLineTo(list.Skip(1).ToList(), isStroked: true, isSmoothJoin: true);
				foreach (var item5 in list2)
				{
					double item2 = item5.Item1;
					double item3 = item5.Item2;
					int item4 = item5.Item3;
					int num4 = ((!(item3 > b2.A / 2.0)) ? 1 : (-1));
					double num5 = item2;
					double num6 = item3;
					streamGeometryContext.BeginFigure(new Point(num5, num6), isFilled: false, isClosed: false);
					for (int num7 = 0; num7 < 4; num7++)
					{
						num5 += 4.0 + A(item4 + num7 * 3, b2.A) * 7.0;
						num6 = Math.Clamp(num6 + (double)num4 * (2.0 + A(item4 + num7 * 3 + 1, b2.A) * 5.0), 2.0, b2.A - 2.0);
						streamGeometryContext.LineTo(new Point(num5, num6), isStroked: true, isSmoothJoin: true);
					}
				}
			}
			StreamGeometry streamGeometry2 = new StreamGeometry();
			C c2 = default(C);
			c2.A = streamGeometry2.Open();
			try
			{
				int num8 = 0;
				for (int num9 = 2; num9 < list.Count; num9++)
				{
					if (num8 >= 13)
					{
						break;
					}
					if (!(A(200 + num9, b2.A) > 0.32))
					{
						Point point = list[num9];
						int num10 = ((A(300 + num9, b2.A) > 0.5) ? 1 : (-1));
						if (point.Y + (double)(num10 * 8) > b2.A - 2.0 || point.Y + (double)(num10 * 8) < 2.0)
						{
							num10 = -num10;
						}
						Point point2 = A(point, num10, 2 + (int)Math.Floor(A(400 + num9, b2.A) * 3.0), 500 + num9 * 11, ref b2, ref c2);
						num8++;
						if (A(600 + num9, b2.A) > 0.6)
						{
							A(point2, (!(point2.Y > b2.A / 2.0)) ? 1 : (-1), 2, 700 + num9 * 13, ref b2, ref c2);
						}
					}
				}
			}
			finally
			{
				if (c2.A != null)
				{
					((IDisposable)c2.A).Dispose();
				}
			}
			streamGeometry.Freeze();
			streamGeometry2.Freeze();
			return (Main: streamGeometry, Twigs: streamGeometry2);
		}

		internal static (Geometry Back, Geometry Front, Geometry Crest) A(double P_0, double P_1, IEnumerable<(double At, double Strength)> swells, double P_3, double P_4)
		{
			c c2 = default(c);
			c2.A = P_3;
			c2.a = P_4;
			List<(double, double)> list = swells.ToList();
			List<Point> list2 = new List<Point>();
			List<Point> list3 = new List<Point>();
			for (double num = 0.0; num <= c2.A + 0.1; num += 4.0)
			{
				double num2 = 0.0;
				foreach (var item3 in list)
				{
					double item = item3.Item1;
					double item2 = item3.Item2;
					double num3 = -30.0 + item * (c2.A + 60.0);
					num2 += 7.0 * item2 * (1.0 - item * 0.6) * Math.Exp(0.0 - Math.Pow((num - num3) / 28.0, 2.0));
				}
				list2.Add(new Point(num, Math.Max(6.0, c2.a - 13.0 - (1.5 + 4.0 * P_1) * Math.Sin(num / 90.0 * 2.0 * Math.PI - P_0 * 2.2) - num2 * 0.6)));
				list3.Add(new Point(num, Math.Max(6.0, c2.a - 10.0 - (1.0 + 3.0 * P_1) * Math.Sin(num / 70.0 * 2.0 * Math.PI + P_0 * 2.9 + 1.3) - num2)));
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(list3[0], isFilled: false, isClosed: false);
				streamGeometryContext.PolyLineTo(list3.Skip(1).ToList(), isStroked: true, isSmoothJoin: true);
			}
			streamGeometry.Freeze();
			return (Back: A(list2, ref c2), Front: A(list3, ref c2), Crest: streamGeometry);
		}

		[CompilerGenerated]
		private bool A((double At, double Strength) b)
		{
			return this.m_a - b.At >= 3.672727272727273;
		}

		[CompilerGenerated]
		private bool a((double Start, double Strength) s)
		{
			return this.m_a - s.Start >= 0.9;
		}

		[CompilerGenerated]
		internal static Point A(Point P_0, int P_1, int P_2, int P_3, ref b P_4, ref C P_5)
		{
			int num = ((A(P_3 + 99, P_4.A) > 0.3) ? 1 : (-1));
			double num2 = P_0.X;
			double num3 = P_0.Y;
			double num4 = num2;
			P_5.A.BeginFigure(P_0, isFilled: false, isClosed: false);
			for (int num5 = 0; num5 < P_2; num5++)
			{
				num4 += (double)num * (3.0 + A(P_3 + num5, P_4.A) * 5.0);
				num3 = Math.Clamp(num3 + (double)P_1 * (1.0 + A(P_3 + num5 + 7, P_4.A) * 4.0) * ((A(P_3 + num5 + 3, P_4.A) > 0.2) ? 1.0 : (-0.5)), 1.0, P_4.A - 1.0);
				P_5.A.LineTo(new Point(num4, num3), isStroked: true, isSmoothJoin: true);
			}
			return new Point(num4, num3);
		}

		[CompilerGenerated]
		internal static Geometry A(List<Point> P_0, ref c P_1)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(P_0[0], isFilled: true, isClosed: true);
				streamGeometryContext.PolyLineTo(P_0.Skip(1).Append(new Point(P_1.A, P_1.a)).Append(new Point(0.0, P_1.a))
					.ToList(), isStroked: false, isSmoothJoin: true);
			}
			streamGeometry.Freeze();
			return streamGeometry;
		}
	}
	internal sealed class c(string Id, Func<string> Name) : IEquatable<c>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly Func<string> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(c);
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

		public Func<string> Name
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = func;
			}
		}

		public c(string Id, Func<string> Name)
		{
			this.m_A = Id;
			this.m_A = Name;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bq());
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
			P_0.Append(Name);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(c? P_0, c? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(c? P_0, c? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<Func<string>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as c);
		}

		[CompilerGenerated]
		public bool Equals(c? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id))
				{
					return EqualityComparer<Func<string>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public c A()
		{
			return new c(this);
		}

		[CompilerGenerated]
		private c(c original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out Func<string> P_1)
		{
			P_0 = Id;
			P_1 = Name;
		}
	}
}

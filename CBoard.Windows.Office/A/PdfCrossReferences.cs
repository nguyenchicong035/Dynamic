using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Signatures;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Filters;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace A;

internal sealed class D(byte[] data, int position)
{
	private sealed class A(int Start, int End, string Text, Dictionary<string, A>? Dictionary = null, List<A>? Array = null) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly Dictionary<string, A>? m_A;

		[CompilerGenerated]
		private readonly List<A>? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public int Start
		{
			[CompilerGenerated]
			get
			{
				return this.Start;
			}
			[CompilerGenerated]
			init
			{
				this.Start = num;
			}
		}

		public int End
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

		public string Text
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

		public Dictionary<string, A>? Dictionary
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = value;
			}
		}

		public List<A>? Array
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = value;
			}
		}

		public A(int Start, int End, string Text, Dictionary<string, A>? Dictionary = null, List<A>? Array = null)
		{
			this.m_A = Start;
			a = End;
			this.m_A = Text;
			this.m_A = Dictionary;
			this.m_A = Array;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gt());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dn());
			P_0.Append(Start.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gU());
			P_0.Append(End.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DO());
			P_0.Append((object?)Text);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Go());
			P_0.Append(Dictionary);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gu());
			P_0.Append(Array);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Start)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Dictionary<string, global::A.D.A>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<List<global::A.D.A>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Start, other.Start) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Dictionary<string, global::A.D.A>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<List<global::A.D.A>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out int P_0, out int P_1, out string P_2, out Dictionary<string, A>? Dictionary, out List<A>? Array)
		{
			P_0 = Start;
			P_1 = End;
			P_2 = Text;
			Dictionary = this.Dictionary;
			Array = this.Array;
		}
	}

	internal sealed class a(int Type, long First, int Second) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly int m_a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public int Type
		{
			[CompilerGenerated]
			get
			{
				return this.Type;
			}
			[CompilerGenerated]
			init
			{
				this.Type = num;
			}
		}

		public long First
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

		public int Second
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = num;
			}
		}

		public a(int Type, long First, int Second)
		{
			this.m_A = Type;
			this.m_A = First;
			m_a = Second;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gV());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gv());
			P_0.Append(Type.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gW());
			P_0.Append(First.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gw());
			P_0.Append(Second.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(a? P_0, a? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(a? P_0, a? P_1)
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
			return ((EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Type)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(m_a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as a);
		}

		[CompilerGenerated]
		public bool Equals(a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Type, other.Type) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<int>.Default.Equals(m_a, other.m_a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public a A()
		{
			return new a(this);
		}

		[CompilerGenerated]
		private a(a original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			m_a = original.m_a;
		}

		[CompilerGenerated]
		public void A(out int P_0, out long P_1, out int P_2)
		{
			P_0 = Type;
			P_1 = First;
			P_2 = Second;
		}
	}

	internal sealed class B(int Offset, int End, int Previous, int Hybrid, IReadOnlyDictionary<string, string> Dictionary, IReadOnlyDictionary<int, a> Entries) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly int m_B;

		[CompilerGenerated]
		private readonly int b;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, string> m_A;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<int, a> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		public int Offset
		{
			[CompilerGenerated]
			get
			{
				return this.Offset;
			}
			[CompilerGenerated]
			init
			{
				this.Offset = num;
			}
		}

		public int End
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

		public int Previous
		{
			[CompilerGenerated]
			get
			{
				return m_B;
			}
			[CompilerGenerated]
			init
			{
				m_B = num;
			}
		}

		public int Hybrid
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

		public IReadOnlyDictionary<string, string> Dictionary
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = readOnlyDictionary;
			}
		}

		public IReadOnlyDictionary<int, a> Entries
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = readOnlyDictionary;
			}
		}

		public B(int Offset, int End, int Previous, int Hybrid, IReadOnlyDictionary<string, string> Dictionary, IReadOnlyDictionary<int, a> Entries)
		{
			this.m_A = Offset;
			a = End;
			m_B = Previous;
			b = Hybrid;
			this.m_A = Dictionary;
			this.m_A = Entries;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gX());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gx());
			P_0.Append(Offset.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gU());
			P_0.Append(End.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gY());
			P_0.Append(Previous.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gy());
			P_0.Append(Hybrid.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Go());
			P_0.Append(Dictionary);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gZ());
			P_0.Append(Entries);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(B? P_0, B? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(B? P_0, B? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Offset)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(m_B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<int, global::A.D.a>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as B);
		}

		[CompilerGenerated]
		public bool Equals(B? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Offset, other.Offset) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<int>.Default.Equals(m_B, other.m_B) && EqualityComparer<int>.Default.Equals(b, other.b) && EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<IReadOnlyDictionary<int, global::A.D.a>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public B A()
		{
			return new B(this);
		}

		[CompilerGenerated]
		private B(B original)
		{
			this.m_A = original.m_A;
			a = original.a;
			m_B = original.m_B;
			b = original.b;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out int P_0, out int P_1, out int P_2, out int P_3, out IReadOnlyDictionary<string, string> P_4, out IReadOnlyDictionary<int, a> P_5)
		{
			P_0 = Offset;
			P_1 = End;
			P_2 = Previous;
			P_3 = Hybrid;
			P_4 = Dictionary;
			P_5 = Entries;
		}
	}

	[CompilerGenerated]
	private static class b
	{
		public static Func<A, int> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class C
	{
		public static readonly C A = new C();

		public static Func<int, bool> A;

		public static Func<KeyValuePair<string, A>, string> A;

		public static Func<byte, bool> A;

		public static Func<A, int> A;

		internal bool A(int P_0)
		{
			return P_0 > 8;
		}

		internal string A(KeyValuePair<string, A> P_0)
		{
			return P_0.Key;
		}

		internal bool A(byte P_0)
		{
			return !global::A.D.A(P_0);
		}

		internal int A(A P_0)
		{
			if (!int.TryParse(P_0.Text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
			{
				return -1;
			}
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public int[] A;

		public byte[] A;

		public byte[] a;

		internal bool A(A P_0)
		{
			return global::A.D.A(P_0, this.A, this.A, this.a);
		}

		internal bool a(A P_0)
		{
			return global::A.D.A(P_0, this.A, this.A, this.a);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public Dictionary<string, A> A;

		public byte[] A;

		internal int A(string P_0)
		{
			if (!this.A.TryGetValue(P_0, out A value))
			{
				return 0;
			}
			if (!int.TryParse(value.Text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result) || result < 0 || result >= this.A.Length)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gz());
			}
			return result;
		}

		internal string A(KeyValuePair<string, A> P_0)
		{
			return Encoding.Latin1.GetString(this.A, P_0.Value.Start, P_0.Value.End - P_0.Value.Start);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct d
	{
		public int A;

		public byte[] A;
	}

	[CompilerGenerated]
	private byte[] m_A = data;

	private int m_A = position;

	internal static B A(byte[] P_0, int P_1)
	{
		D CS_0024_003C_003E8__locals19 = new D();
		CS_0024_003C_003E8__locals19.A = P_0;
		if (P_1 <= 0 || P_1 >= CS_0024_003C_003E8__locals19.A.Length)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bJ());
		}
		global::A.D d2 = new global::A.D(CS_0024_003C_003E8__locals19.A, P_1);
		A a2 = d2.A(0);
		int result = -1;
		Dictionary<int, a> dictionary = new Dictionary<int, a>();
		if (a2.Text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bj())
		{
			while ((a2 = d2.A(0)).Text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bM())
			{
				int num = A(a2);
				int num2 = A(d2.A(0));
				if ((long)num + (long)num2 > CS_0024_003C_003E8__locals19.A.Length)
				{
					throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bK());
				}
				for (int m = 0; m < num2; m++)
				{
					int num3 = A(d2.A(0));
					int second = A(d2.A(0));
					string text = d2.A(0).Text;
					if ((!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bk()) && !(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bL())) || 1 == 0)
					{
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bl());
					}
					dictionary.Add(num + m, new a((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bk()) ? 1 : 0, num3, second));
				}
			}
		}
		else
		{
			if (!int.TryParse(a2.Text, CultureInfo.InvariantCulture, out result) || result <= 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bm());
			}
			d2.A(0);
			if (d2.A(0).Text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bN())
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bm());
			}
		}
		CS_0024_003C_003E8__locals19.A = d2.A(0).Dictionary ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bn());
		if (result >= 0)
		{
			if (!CS_0024_003C_003E8__locals19.A.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bh(), out A value) || value.Text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bO() || !CS_0024_003C_003E8__locals19.A.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo(), out A value2) || !int.TryParse(value2.Text, CultureInfo.InvariantCulture, out var result2) || result2 < 0 || d2.A(0).Text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bP())
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bp());
			}
			if (d2.a() == 13)
			{
				d2.position++;
			}
			if (d2.B() != 10)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bQ());
			}
			if ((long)d2.position + (long)result2 > CS_0024_003C_003E8__locals19.A.Length)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bq());
			}
			d d3 = default(d);
			d3.A = CS_0024_003C_003E8__locals19.A.AsSpan(d2.position, result2).ToArray();
			d2.position += result2;
			if (CS_0024_003C_003E8__locals19.A.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR(), out A value3))
			{
				d3.A = Filtering.Decode(d3.A, a(value3), CS_0024_003C_003E8__locals19.A.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.br(), out A value4) ? a(value4) : null) ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bS());
			}
			int[] array = CS_0024_003C_003E8__locals19.A[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bs()].Array?.Select(A).ToArray();
			if (array == null || array.Length != 3 || array.Any((int num7) => num7 > 8) || array.Sum() == 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bT());
			}
			A value5;
			int[] array2 = ((!CS_0024_003C_003E8__locals19.A.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bt(), out value5)) ? new int[2]
			{
				0,
				A(CS_0024_003C_003E8__locals19.A[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bU()])
			} : value5.Array?.Select(A).ToArray());
			if (array2 == null || array2.Length % 2 != 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bu());
			}
			d3.A = 0;
			for (int num4 = 0; num4 < array2.Length; num4 += 2)
			{
				if ((long)array2[num4] + (long)array2[num4 + 1] > CS_0024_003C_003E8__locals19.A.Length)
				{
					throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bV());
				}
				for (int num5 = 0; num5 < array2[num4 + 1]; num5++)
				{
					int num6;
					long first;
					int second2;
					checked
					{
						num6 = (int)A(array[0], 1L, ref d3);
						first = A(array[1], 0L, ref d3);
						second2 = (int)A(array[2], 0L, ref d3);
						if ((num6 < 0 || num6 > 2) ? true : false)
						{
							throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bv());
						}
					}
					dictionary.Add(array2[num4] + num5, new a(num6, first, second2));
				}
			}
		}
		return new B(P_1, d2.position, CS_0024_003C_003E8__locals19.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bW()), CS_0024_003C_003E8__locals19.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bw()), CS_0024_003C_003E8__locals19.A.ToDictionary<KeyValuePair<string, A>, string, string>((KeyValuePair<string, A> keyValuePair) => keyValuePair.Key, (KeyValuePair<string, A> keyValuePair) => Encoding.Latin1.GetString(CS_0024_003C_003E8__locals19.A, keyValuePair.Value.Start, keyValuePair.Value.End - keyValuePair.Value.Start)), dictionary);
	}

	private static int A(A P_0)
	{
		if (!int.TryParse(P_0.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 0)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bX());
		}
		return result;
	}

	private static PdfItem a(A P_0)
	{
		List<A> array = P_0.Array;
		if (array != null)
		{
			PdfArray pdfArray = new PdfArray();
			{
				foreach (A item in array)
				{
					pdfArray.Elements.Add(a(item));
				}
				return pdfArray;
			}
		}
		Dictionary<string, A> dictionary = P_0.Dictionary;
		if (dictionary != null)
		{
			PdfDictionary pdfDictionary = new PdfDictionary();
			{
				foreach (var (key, a3) in dictionary)
				{
					pdfDictionary.Elements[key] = a(a3);
				}
				return pdfDictionary;
			}
		}
		if (!(P_0.Text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bx()))
		{
			if (!P_0.Text.StartsWith('/'))
			{
				return new PdfInteger(A(P_0));
			}
			return new PdfName(P_0.Text);
		}
		return PdfNull.Value;
	}

	internal static byte[] A(byte[] P_0, int[] P_1)
	{
		if (P_1.Length != 4 || P_1[1] < 0 || P_1[2] > P_0.Length || (long)P_1[2] - (long)P_1[1] < 2 || P_0[P_1[1]] != 60 || P_0[P_1[2] - 1] != 62)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bY());
		}
		byte[] bytes = (from b2 in P_0.AsSpan(P_1[1] + 1, P_1[2] - P_1[1] - 2).ToArray()
			where !A(b2)
			select b2).ToArray();
		return Convert.FromHexString(Encoding.ASCII.GetString(bytes));
	}

	internal static int A(byte[] P_0, long P_1, int[] P_2, byte[] P_3)
	{
		if (P_2.Length != 4)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.by());
		}
		if (P_2[0] != 0)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bZ());
		}
		if (P_2[1] <= 0 || P_2[3] < 0)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bz());
		}
		if (P_2[2] <= P_2[1])
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CA());
		}
		if ((long)P_2[2] + (long)P_2[3] > P_0.Length)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ca());
		}
		if (P_1 <= 0 || P_1 >= P_2[1])
		{
			foreach (Match item in Regex.Matches(Encoding.Latin1.GetString(P_0, 0, P_2[1]), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CB(), RegexOptions.CultureInvariant).Reverse())
			{
				if (item.Index != 0)
				{
					try
					{
						return A(P_0, item.Index, P_2, P_3);
					}
					catch (Exception ex) when (PdfSignatureInspector.A(ex))
					{
					}
				}
			}
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cb());
		}
		checked
		{
			global::A.D obj = new global::A.D(P_0, (int)P_1);
			obj.A(0);
			obj.A(0);
			if (obj.A(0).Text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bN())
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CC());
			}
			if (!A(obj.A(0), P_2, P_3, P_0))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cc());
			}
			return P_2[2] + P_2[3];
		}
	}

	private static bool A(A P_0, int[] P_1, byte[] P_2, byte[] P_3)
	{
		Dictionary<string, A> dictionary = P_0.Dictionary;
		if (dictionary != null)
		{
			if (dictionary.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aQ(), out var value) && dictionary.TryGetValue(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM(), out var value2))
			{
				List<A> array = value.Array;
				if (array != null && array.Count == 4 && value2.Start == P_1[1] && value2.End == P_1[2] && value2.Text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CD() && array.Select((A a2) => (!int.TryParse(a2.Text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result)) ? (-1) : result).SequenceEqual(P_1))
				{
					return ((ReadOnlySpan<byte>)A(P_3, P_1).AsSpan()).SequenceEqual((ReadOnlySpan<byte>)P_2);
				}
			}
			return dictionary.Values.Any((A a2) => A(a2, P_1, P_2, P_3));
		}
		return P_0.Array?.Any((A a2) => A(a2, P_1, P_2, P_3)) ?? false;
	}

	private A A(int P_0)
	{
		if (P_0 > 64)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cd());
		}
		A();
		int num = this.position;
		byte b2 = B();
		if (b2 == 60 && a() == 60)
		{
			this.position++;
			Dictionary<string, A> dictionary = new Dictionary<string, A>(StringComparer.Ordinal);
			A a2;
			do
			{
				A();
				if (a() == 62)
				{
					this.position++;
					if (B() != 62)
					{
						throw new InvalidDataException();
					}
					return new A(num, this.position, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CE(), dictionary);
				}
				a2 = A(P_0 + 1);
			}
			while (a2.Text.StartsWith('/') && dictionary.TryAdd(a2.Text, A(P_0 + 1)));
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ce());
		}
		if (b2 == 91)
		{
			List<A> list = new List<A>();
			while (true)
			{
				A();
				if (a() == 93)
				{
					break;
				}
				list.Add(A(P_0 + 1));
			}
			this.position++;
			return new A(num, this.position, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CF(), null, list);
		}
		if (b2 == 40)
		{
			int num2 = 1;
			while (num2 > 0)
			{
				switch (B())
				{
				case 92:
					B();
					break;
				case 40:
					num2++;
					break;
				case 41:
					num2--;
					break;
				}
			}
			return new A(num, this.position, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cf());
		}
		if (b2 == 60)
		{
			byte b3;
			do
			{
				b3 = B();
				if (b3 == 62)
				{
					return new A(num, this.position, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CD());
				}
			}
			while (A(b3) || char.IsAsciiHexDigit((char)b3));
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CG());
		}
		bool flag;
		switch (b2)
		{
		case 41:
		case 62:
		case 93:
		case 123:
		case 125:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			throw new InvalidDataException();
		}
		while (this.position < this.data.Length && !a(a()))
		{
			this.position++;
		}
		string text = Encoding.Latin1.GetString(this.data, num, this.position - num);
		if (b2 == 47)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int m = 0; m < text.Length; m++)
			{
				if (text[m] == '#')
				{
					if (m + 2 >= text.Length)
					{
						throw new InvalidDataException();
					}
					stringBuilder.Append((char)byte.Parse(text.AsSpan(m + 1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
					m += 2;
				}
				else
				{
					stringBuilder.Append(text[m]);
				}
			}
			text = stringBuilder.ToString();
		}
		if (int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var _) && P_0 > 0)
		{
			int num3 = this.position;
			A();
			while (this.position < this.data.Length && char.IsAsciiDigit((char)a()))
			{
				this.position++;
			}
			if (this.position > num3 && this.position < this.data.Length && a(a()))
			{
				A();
				if (this.position < this.data.Length && a() == 82 && (this.position + 1 == this.data.Length || a(this.data[this.position + 1])))
				{
					this.position++;
					return new A(num, this.position, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cg());
				}
			}
			this.position = num3;
		}
		return new A(num, this.position, text);
	}

	internal static HashSet<string>? A(byte[] P_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		global::A.D d2 = new global::A.D(P_0, 0);
		try
		{
			while (d2.position < P_0.Length)
			{
				d2.A();
				if (d2.position == P_0.Length)
				{
					break;
				}
				A a2 = d2.A(0);
				if (a2.Text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CH())
				{
					return null;
				}
				if (a2.Text.StartsWith('/'))
				{
					hashSet.Add(a2.Text);
				}
			}
			return hashSet;
		}
		catch (Exception ex) when (PdfSignatureInspector.A(ex))
		{
			return null;
		}
	}

	private void A()
	{
		while (this.position < this.data.Length)
		{
			if (A(a()))
			{
				this.position++;
				continue;
			}
			if (a() != 37)
			{
				break;
			}
			while (true)
			{
				bool flag = this.position < this.data.Length;
				if (flag)
				{
					byte b2 = a();
					bool flag2 = ((b2 == 10 || b2 == 13) ? true : false);
					flag = !flag2;
				}
				if (!flag)
				{
					break;
				}
				this.position++;
			}
		}
	}

	internal static bool A(byte P_0)
	{
		switch (P_0)
		{
		case 0:
		case 9:
		case 10:
		case 12:
		case 13:
		case 32:
			return true;
		default:
			return false;
		}
	}

	private static bool a(byte P_0)
	{
		bool flag = A(P_0);
		if (!flag)
		{
			bool flag2;
			switch (P_0)
			{
			case 37:
			case 40:
			case 41:
			case 47:
			case 60:
			case 62:
			case 91:
			case 93:
			case 123:
			case 125:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	private byte a()
	{
		if (this.position >= this.data.Length)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ch());
		}
		return this.data[this.position];
	}

	private byte B()
	{
		byte result = a();
		this.position++;
		return result;
	}

	[CompilerGenerated]
	internal static long A(int P_0, long P_1, ref d P_2)
	{
		if (P_0 == 0)
		{
			return P_1;
		}
		if (P_2.A + P_0 > P_2.A.Length)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CI());
		}
		long num = 0L;
		for (int m = 0; m < P_0; m++)
		{
			num = checked(num * 256 + P_2.A[P_2.A++]);
		}
		return num;
	}
}
internal static class d
{
	internal static async Task A(Stream P_0, byte[] P_1, int P_2, int P_3, double P_4, double P_5, bool P_6, bool P_7, CancellationToken P_8, float P_9 = 0.9f)
	{
		IRandomAccessStream stream = P_0.AsRandomAccessStream();
		if (P_6)
		{
			for (int m = 0; m < P_1.Length; m += 4)
			{
				byte b2 = P_1[m + 3];
				for (int n = 0; n < 3; n++)
				{
					P_1[m + n] = (byte)((P_1[m + n] * b2 + 255 * (255 - b2) + 127) / 255);
				}
				P_1[m + 3] = byte.MaxValue;
			}
		}
		BitmapPropertySet bitmapPropertySet = new BitmapPropertySet();
		if (P_6)
		{
			bitmapPropertySet.Add(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hb(), new BitmapTypedValue(P_9, PropertyType.Single));
		}
		BitmapEncoder obj = await BitmapEncoder.CreateAsync(P_6 ? BitmapEncoder.JpegEncoderId : BitmapEncoder.PngEncoderId, stream, bitmapPropertySet).AsTask(P_8).ConfigureAwait(continueOnCapturedContext: false);
		obj.SetPixelData(BitmapPixelFormat.Bgra8, (P_7 && !P_6) ? BitmapAlphaMode.Straight : BitmapAlphaMode.Ignore, (uint)P_2, (uint)P_3, P_4, P_5, P_1);
		await obj.FlushAsync().AsTask(P_8).ConfigureAwait(continueOnCapturedContext: false);
	}
}

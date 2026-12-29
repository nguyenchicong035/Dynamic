using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class L<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A threadId => this.A;

		public a turnId => this.A;

		[DebuggerHidden]
		public L(A threadId, a turnId)
		{
			this.A = threadId;
			this.A = turnId;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			L<A, a> l2 = value as L<A, a>;
			if (this != l2)
			{
				if (l2 != null && EqualityComparer<A>.Default.Equals(this.A, l2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, l2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-1653572419 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.L();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class l<A, a, B, b, C>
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

		public a state => this.A;

		public B sessions => this.A;

		public b start => this.A;

		public C history => this.A;

		[DebuggerHidden]
		public l(A type, a state, B sessions, b start, C history)
		{
			this.A = type;
			this.A = state;
			this.A = sessions;
			this.A = start;
			this.A = history;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			l<A, a, B, b, C> l2 = value as l<A, a, B, b, C>;
			if (this != l2)
			{
				if (l2 != null && EqualityComparer<A>.Default.Equals(this.A, l2.A) && EqualityComparer<a>.Default.Equals(this.A, l2.A) && EqualityComparer<B>.Default.Equals(this.A, l2.A) && EqualityComparer<b>.Default.Equals(this.A, l2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, l2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((-356904104 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.l();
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
	internal static class L
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<string, bool> A;

			public static Func<string, bool> a;

			internal bool A(string P_0)
			{
				return P_0.Length > 0;
			}

			internal bool a(string P_0)
			{
				return P_0.Trim().Equals(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nC(), StringComparison.OrdinalIgnoreCase);
			}
		}

		public const int A = 8192;

		private const string m_A = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

		public static readonly byte[] A = Encoding.ASCII.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FN());

		public static string A(string P_0)
		{
			return Convert.ToBase64String(SHA1.HashData(Encoding.ASCII.GetBytes(P_0 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FH())));
		}

		public static bool A(string P_0, out string P_1)
		{
			P_1 = string.Empty;
			string[] array = P_0.Split(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.au());
			if (array.Length < 2)
			{
				return false;
			}
			string[] array2 = array[0].Split(' ');
			if (array2.Length != 3 || array2[0] != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fh() || array2[2] != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FI())
			{
				return false;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in array.Skip(1).TakeWhile((string text) => text.Length > 0))
			{
				int num = item.IndexOf(':', StringComparison.Ordinal);
				if (num <= 0)
				{
					return false;
				}
				dictionary.TryAdd(item.Substring(0, num).Trim(), item.Substring(num + 1).Trim());
			}
			if (dictionary.ContainsKey(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fi()) || !dictionary.TryGetValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FJ(), out var value) || !value.Equals(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fj(), StringComparison.OrdinalIgnoreCase) || !dictionary.TryGetValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FK(), out var value2) || !value2.Split(',').Any((string text) => text.Trim().Equals(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nC(), StringComparison.OrdinalIgnoreCase)) || !dictionary.TryGetValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fk(), out var value3) || value3 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FL() || !dictionary.TryGetValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fl(), out var value4))
			{
				return false;
			}
			try
			{
				if (Convert.FromBase64String(value4).Length != 16)
				{
					return false;
				}
			}
			catch (FormatException)
			{
				return false;
			}
			P_1 = value4;
			return true;
		}

		public static byte[] a(string P_0)
		{
			return Encoding.ASCII.GetBytes(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FM() + A(P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fm());
		}
	}
	internal static class l
	{
		private static readonly long m_A = DateTimeOffset.MinValue.ToUnixTimeSeconds();

		private static readonly long m_a = DateTimeOffset.MaxValue.ToUnixTimeSeconds();

		public static DateTimeOffset? A(long P_0)
		{
			if (P_0 < l.m_A || P_0 > l.m_a)
			{
				return null;
			}
			return DateTimeOffset.FromUnixTimeSeconds(P_0);
		}

		public static DateTimeOffset? a(long P_0)
		{
			if (P_0 / 1000 < l.m_A || P_0 / 1000 > l.m_a)
			{
				return null;
			}
			return DateTimeOffset.FromUnixTimeMilliseconds(P_0);
		}
	}
}

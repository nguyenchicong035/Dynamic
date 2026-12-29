using System;
using System.Buffers;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class J<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A type => this.A;

		public a text => this.A;

		[DebuggerHidden]
		public J(A type, a text)
		{
			this.A = type;
			this.A = text;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			J<A, a> j2 = value as J<A, a>;
			if (this != j2)
			{
				if (j2 != null && EqualityComparer<A>.Default.Equals(this.A, j2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, j2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (973962929 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.J();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class j<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A threadId => this.A;

		public a input => this.A;

		[DebuggerHidden]
		public j(A threadId, a input)
		{
			this.A = threadId;
			this.A = input;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			j<A, a> j2 = value as j<A, a>;
			if (this != j2)
			{
				if (j2 != null && EqualityComparer<A>.Default.Equals(this.A, j2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, j2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (655989961 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.j();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal sealed class J : Regex
	{
		private sealed class A : RegexRunnerFactory
		{
			private sealed class A : RegexRunner
			{
				protected override void Scan(ReadOnlySpan<char> inputSpan)
				{
					while (A(inputSpan) && !a(inputSpan) && runtextpos != inputSpan.Length)
					{
						runtextpos++;
						if (j.A)
						{
							CheckTimeout();
						}
					}
				}

				private bool A(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					if (num <= P_0.Length - 12)
					{
						int num2 = P_0.Slice(num).IndexOfAny(j.a);
						if (num2 >= 0)
						{
							runtextpos = num + num2;
							return true;
						}
					}
					runtextpos = P_0.Length;
					return false;
				}

				private bool a(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					int start = num;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					ReadOnlySpan<char> span = P_0.Slice(num);
					if ((uint)span.Length < 6u || !span.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aQ().AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						A(0);
						return false;
					}
					num += 6;
					span = P_0.Slice(num);
					num2 = num;
					char ch;
					if ((uint)span.Length < 6u || (((ch = span[0]) < '\u0080') ? (!char.IsAsciiLetterOrDigit(ch)) : (!RegexRunner.CharInClass(ch, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oE()))) || (((ch = span[1]) < '\u0080') ? (!char.IsAsciiLetterOrDigit(ch)) : (!RegexRunner.CharInClass(ch, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oE()))) || (((ch = span[2]) < '\u0080') ? (!char.IsAsciiLetterOrDigit(ch)) : (!RegexRunner.CharInClass(ch, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oE()))) || (((ch = span[3]) < '\u0080') ? (!char.IsAsciiLetterOrDigit(ch)) : (!RegexRunner.CharInClass(ch, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oE()))) || (((ch = span[4]) < '\u0080') ? (!char.IsAsciiLetterOrDigit(ch)) : (!RegexRunner.CharInClass(ch, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oE()))) || (((ch = span[5]) < '\u0080') ? (!char.IsAsciiLetterOrDigit(ch)) : (!RegexRunner.CharInClass(ch, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oE()))))
					{
						A(0);
						return false;
					}
					num += 6;
					span = P_0.Slice(num);
					Capture(1, num2, num);
					int num7 = num6;
					int num8 = num;
					if (!span.IsEmpty && !((ch = span[0]) != '#' && ch != '/' && ch != '?'))
					{
						num++;
						span = P_0.Slice(num);
					}
					else
					{
						num = num8;
						span = P_0.Slice(num);
						num4 = num;
						int num9;
						for (num9 = 0; (uint)num9 < (uint)span.Length && char.IsWhiteSpace(span[num9]); num9++)
						{
						}
						span = span.Slice(num9);
						num += num9;
						num5 = num;
						while (true)
						{
							num3 = Crawlpos();
							if (num >= P_0.Length - 1 && ((uint)num >= (uint)P_0.Length || P_0[num] == '\n'))
							{
								break;
							}
							A(num3);
							if (j.A)
							{
								CheckTimeout();
							}
							if (num4 >= num5)
							{
								A(0);
								return false;
							}
							num = --num5;
							span = P_0.Slice(num);
						}
					}
					num6 = num7;
					runtextpos = num;
					Capture(0, start, num);
					return true;
				}

				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[CompilerGenerated]
				private void A(int P_0)
				{
					while (Crawlpos() > P_0)
					{
						Uncapture();
					}
				}
			}

			protected override RegexRunner CreateInstance()
			{
				return new A();
			}
		}

		internal static readonly J A = new J();

		private J()
		{
			pattern = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aI();
			roptions = RegexOptions.IgnoreCase;
			Regex.ValidateMatchTimeout(j.A);
			internalMatchTimeout = j.A;
			factory = new A();
			capsize = 2;
		}
	}
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal static class j
	{
		internal static readonly TimeSpan A = ((AppContext.GetData(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ai()) is TimeSpan timeSpan) ? timeSpan : Regex.InfiniteMatchTimeout);

		internal static readonly bool A = j.A != Regex.InfiniteMatchTimeout;

		internal static readonly SearchValues<string> A;

		internal static readonly SearchValues<string> a;

		static j()
		{
			InlineArray14<string> buffer = default(InlineArray14<string>);
			p.a<InlineArray14<string>, string>(ref buffer, 0) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aJ();
			p.a<InlineArray14<string>, string>(ref buffer, 1) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aj();
			p.a<InlineArray14<string>, string>(ref buffer, 2) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aK();
			p.a<InlineArray14<string>, string>(ref buffer, 3) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ak();
			p.a<InlineArray14<string>, string>(ref buffer, 4) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aL();
			p.a<InlineArray14<string>, string>(ref buffer, 5) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.al();
			p.a<InlineArray14<string>, string>(ref buffer, 6) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aM();
			p.a<InlineArray14<string>, string>(ref buffer, 7) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.am();
			p.a<InlineArray14<string>, string>(ref buffer, 8) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aN();
			p.a<InlineArray14<string>, string>(ref buffer, 9) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.an();
			p.a<InlineArray14<string>, string>(ref buffer, 10) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aO();
			p.a<InlineArray14<string>, string>(ref buffer, 11) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ao();
			p.a<InlineArray14<string>, string>(ref buffer, 12) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aP();
			p.a<InlineArray14<string>, string>(ref buffer, 13) = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ap();
			A = SearchValues.Create(p.A<InlineArray14<string>, string>(in buffer, 14), StringComparison.OrdinalIgnoreCase);
			string reference = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aQ();
			a = SearchValues.Create(new ReadOnlySpan<string>(in reference), StringComparison.OrdinalIgnoreCase);
		}
	}
}

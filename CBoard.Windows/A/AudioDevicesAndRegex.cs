using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;

namespace A
{
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal sealed class G : Regex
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
						if (global::A.I.A)
						{
							CheckTimeout();
						}
					}
				}

				private bool A(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					if (num <= P_0.Length - 2)
					{
						ReadOnlySpan<char> span = P_0.Slice(num);
						int num2 = span.IndexOfAny(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTI().AsSpan());
						if (num2 >= 0)
						{
							int num3 = num2 - 1;
							while ((uint)num3 < (uint)span.Length && char.IsWhiteSpace(span[num3]))
							{
								num3--;
							}
							runtextpos = num + num3 + 1;
							runtrackpos = num + num2;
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
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					num = runtrackpos;
					readOnlySpan = P_0.Slice(num);
					if (runtextpos < num)
					{
						runtextpos = num;
					}
					char c2;
					if (readOnlySpan.IsEmpty || (((c2 = readOnlySpan[0]) < '\u0080') ? ((_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTJ()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0) : (!RegexRunner.CharInClass(c2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTi()))))
					{
						return false;
					}
					int num2 = readOnlySpan.Slice(1).IndexOfAny(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTj().AsSpan());
					if (num2 < 0)
					{
						num2 = readOnlySpan.Length - 1;
					}
					readOnlySpan = readOnlySpan.Slice(num2);
					num += num2;
					if ((uint)readOnlySpan.Length < 2u || (((c2 = readOnlySpan[1]) < '\u0080') ? ((_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTk()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0) : (!RegexRunner.CharInClass(c2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTK()))))
					{
						return false;
					}
					Capture(0, start, runtextpos = num + 2);
					return true;
				}
			}

			protected override RegexRunner CreateInstance()
			{
				return new A();
			}
		}

		internal static readonly global::A.G A = new global::A.G();

		private G()
		{
			pattern = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.e();
			roptions = RegexOptions.None;
			Regex.ValidateMatchTimeout(global::A.I.A);
			internalMatchTimeout = global::A.I.A;
			factory = new A();
			capsize = 1;
		}
	}
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal sealed class g : Regex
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
						if (global::A.I.A)
						{
							CheckTimeout();
						}
					}
				}

				private bool A(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					if (num <= P_0.Length - 4)
					{
						int num2 = P_0.Slice(num).A();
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
					ReadOnlySpan<char> span = P_0.Slice(num);
					int num6;
					for (num6 = 0; (uint)num6 < (uint)span.Length && char.IsWhiteSpace(span[num6]); num6++)
					{
					}
					span = span.Slice(num6);
					num += num6;
					if (runtextpos < num)
					{
						runtextpos = num;
					}
					num2 = num;
					if (span.IsEmpty)
					{
						A(0);
						return false;
					}
					switch (span[0])
					{
					case '-':
					{
						int num7;
						for (num7 = 1; (uint)num7 < (uint)span.Length && char.IsWhiteSpace(span[num7]); num7++)
						{
						}
						span = span.Slice(num7);
						num += num7;
						if ((uint)span.Length < 5u || !span.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTL().AsSpan(), StringComparison.OrdinalIgnoreCase))
						{
							A(0);
							return false;
						}
						num += 5;
						span = P_0.Slice(num);
						break;
					}
					case 'V':
					case 'v':
						if ((uint)span.Length < 4u || !span.Slice(1).StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTl().AsSpan(), StringComparison.OrdinalIgnoreCase))
						{
							A(0);
							return false;
						}
						num += 4;
						span = P_0.Slice(num);
						break;
					case 'O':
					case 'o':
						if ((uint)span.Length < 8u || !span.Slice(1).StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTM().AsSpan(), StringComparison.OrdinalIgnoreCase))
						{
							A(0);
							return false;
						}
						num += 8;
						span = P_0.Slice(num);
						break;
					default:
						A(0);
						return false;
					}
					Capture(1, num2, num);
					num4 = num;
					int num8;
					for (num8 = 0; (uint)num8 < (uint)span.Length && char.IsWhiteSpace(span[num8]); num8++)
					{
					}
					span = span.Slice(num8);
					num += num8;
					num5 = num;
					while (true)
					{
						num3 = Crawlpos();
						if (num >= P_0.Length - 1 && ((uint)num >= (uint)P_0.Length || P_0[num] == '\n'))
						{
							break;
						}
						A(num3);
						if (global::A.I.A)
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

		internal static readonly global::A.g A = new global::A.g();

		private g()
		{
			pattern = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.F();
			roptions = RegexOptions.IgnoreCase;
			Regex.ValidateMatchTimeout(global::A.I.A);
			internalMatchTimeout = global::A.I.A;
			factory = new A();
			capsize = 2;
		}
	}
}
namespace a
{
	internal sealed class G : IDisposable
	{
		private readonly object m_A = new object();

		private readonly Int32Rect m_A;

		private readonly bool m_A;

		private readonly f? m_A;

		private Int32Rect m_a;

		private readonly Bitmap m_A;

		private readonly Graphics m_A;

		public int Width => this.m_A.Width;

		public int Height => this.m_A.Height;

		public int ByteCount => Width * Height * 4;

		public Int32Rect Source
		{
			get
			{
				lock (this.m_A)
				{
					return this.m_a;
				}
			}
			set
			{
				if (int32Rect.Width <= 0 || int32Rect.Height <= 0)
				{
					return;
				}
				lock (this.m_A)
				{
					this.m_a = int32Rect;
				}
			}
		}

		public G(Int32Rect area, bool cursor, bool highlight = false)
		{
			if (area.Width <= 0 || area.Height <= 0)
			{
				throw new ArgumentException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAy(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAZ());
			}
			this.m_A = area;
			this.m_a = area;
			this.m_A = cursor;
			this.m_A = new Bitmap(area.Width, area.Height, PixelFormat.Format32bppArgb);
			this.m_A = Graphics.FromImage(this.m_A);
			try
			{
				this.m_A = ((cursor && highlight) ? new f() : null);
			}
			catch
			{
				Dispose();
				throw;
			}
		}

		public void A(bool P_0)
		{
			f f2 = this.m_A;
			if (f2 != null)
			{
				f2.Active = !P_0;
			}
		}

		public static Int32Rect A(int P_0, int P_1, int P_2, int P_3)
		{
			double num = Math.Min((double)P_0 / (double)P_2, (double)P_1 / (double)P_3);
			int num2 = Math.Clamp((int)Math.Round((double)P_2 * num), 1, P_0);
			int num3 = Math.Clamp((int)Math.Round((double)P_3 * num), 1, P_1);
			return new Int32Rect((P_0 - num2) / 2, (P_1 - num3) / 2, num2, num3);
		}

		public void A(byte[] P_0)
		{
			if (P_0.Length < ByteCount)
			{
				throw new ArgumentException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAz(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaA());
			}
			nint num = global::A.X.B(global::A.X.a);
			try
			{
				a(P_0);
			}
			finally
			{
				global::A.X.B(num);
			}
		}

		private void a(byte[] P_0)
		{
			Int32Rect source = Source;
			bool flag = source.Width == Width && source.Height == Height;
			Int32Rect int32Rect = (flag ? new Int32Rect(0, 0, Width, Height) : A(Width, Height, source.Width, source.Height));
			if (!flag)
			{
				this.m_A.Clear(Color.Black);
			}
			nint num = global::A.X.A(IntPtr.Zero);
			nint hdc = this.m_A.GetHdc();
			try
			{
				if (!(flag ? global::A.X.A(hdc, 0, 0, Width, Height, num, source.X, source.Y, 1087111200u) : A(hdc, int32Rect, num, source)))
				{
					throw new Win32Exception();
				}
			}
			finally
			{
				this.m_A.ReleaseHdc(hdc);
				global::A.X.A(IntPtr.Zero, num);
			}
			if (this.m_A)
			{
				A(source, int32Rect);
			}
			BitmapData bitmapData = this.m_A.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			try
			{
				int num2 = Width * 4;
				for (int num3 = 0; num3 < Height; num3++)
				{
					Marshal.Copy(bitmapData.Scan0 + num3 * bitmapData.Stride, P_0, (Height - 1 - num3) * num2, num2);
				}
			}
			finally
			{
				this.m_A.UnlockBits(bitmapData);
			}
		}

		public void Dispose()
		{
			this.m_A?.Dispose();
			this.m_A.Dispose();
			this.m_A.Dispose();
		}

		private static bool A(nint P_0, Int32Rect P_1, nint P_2, Int32Rect P_3)
		{
			global::A.X.a(P_0, 4);
			global::A.X.A(P_0, 0, 0, IntPtr.Zero);
			return global::A.X.A(P_0, P_1.X, P_1.Y, P_1.Width, P_1.Height, P_2, P_3.X, P_3.Y, P_3.Width, P_3.Height, 1087111200u);
		}

		private void A(Int32Rect P_0, Int32Rect P_1)
		{
			global::A.X.A a2 = new global::A.X.A
			{
				A = Marshal.SizeOf<global::A.X.A>()
			};
			if (!global::A.X.A(ref a2) || (a2.a & 1) == 0 || a2.B < P_0.X || a2.B >= (long)P_0.X + (long)P_0.Width || a2.b < P_0.Y || a2.b >= (long)P_0.Y + (long)P_0.Height || !global::A.X.A(a2.A, out var a3))
			{
				return;
			}
			try
			{
				int num = P_1.X + (int)Math.Round((double)(a2.B - P_0.X) * (double)P_1.Width / (double)P_0.Width);
				int num2 = P_1.Y + (int)Math.Round((double)(a2.b - P_0.Y) * (double)P_1.Height / (double)P_0.Height);
				f f2 = this.m_A;
				if (f2 != null)
				{
					this.m_A.SetClip(new Rectangle(P_1.X, P_1.Y, P_1.Width, P_1.Height));
					try
					{
						f2.A(this.m_A, num, num2);
					}
					finally
					{
						this.m_A.ResetClip();
					}
				}
				nint hdc = this.m_A.GetHdc();
				try
				{
					global::A.X.A(hdc, num - a3.A, num2 - a3.a, a2.A, 0, 0, 0u, IntPtr.Zero, 3u);
				}
				finally
				{
					this.m_A.ReleaseHdc(hdc);
				}
			}
			finally
			{
				global::A.X.a(a3.A);
				if (a3.a != IntPtr.Zero)
				{
					global::A.X.a(a3.a);
				}
			}
		}
	}
	internal sealed class g(string Id, string Name, bool IsDefault) : IEquatable<g>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(g);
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
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public bool IsDefault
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

		public g(string Id, string Name, bool IsDefault)
		{
			this.m_A = Id;
			a = Name;
			this.m_A = IsDefault;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaa());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaB());
			P_0.Append(IsDefault.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(g? P_0, g? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(g? P_0, g? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as g);
		}

		[CompilerGenerated]
		public bool Equals(g? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public g A()
		{
			return new g(this);
		}

		[CompilerGenerated]
		private g(g original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out bool P_2)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = IsDefault;
		}
	}
}

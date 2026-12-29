using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Core.Share;

namespace A
{
	[CompilerGenerated]
	internal sealed class C<A, a, B, b, C>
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

		public A name => this.A;

		public a dir => this.A;

		public B size => this.A;

		public b modified => this.A;

		public C count => this.A;

		[DebuggerHidden]
		public C(A name, a dir, B size, b modified, C count)
		{
			this.A = name;
			this.A = dir;
			this.A = size;
			this.A = modified;
			this.A = count;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			C<A, a, B, b, C> c2 = value as C<A, a, B, b, C>;
			if (this != c2)
			{
				if (c2 != null && EqualityComparer<A>.Default.Equals(this.A, c2.A) && EqualityComparer<a>.Default.Equals(this.A, c2.A) && EqualityComparer<B>.Default.Equals(this.A, c2.A) && EqualityComparer<b>.Default.Equals(this.A, c2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, c2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((320417511 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.C();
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
	[CompilerGenerated]
	internal sealed class c<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A type => this.A;

		public a req => this.A;

		public B position => this.A;

		[DebuggerHidden]
		public c(A type, a req, B position)
		{
			this.A = type;
			this.A = req;
			this.A = position;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			c<A, a, B> c2 = value as c<A, a, B>;
			if (this != c2)
			{
				if (c2 != null && EqualityComparer<A>.Default.Equals(this.A, c2.A) && EqualityComparer<a>.Default.Equals(this.A, c2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, c2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((1550739379 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.c();
			object[] array = new object[3];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	internal interface C
	{
		Task A(object P_0);

		Task A(IReadOnlyList<RemoteShareRoot>? roots);

		Task A(string P_0, bool P_1);

		Task A(string? sref);

		Task A();
	}
	internal sealed class c(string Req, string Phone, string Name, bool Zipping, int Percent, int Waiting, bool Done, string? Error) : IEquatable<c>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(c);
			}
		}

		public string Req
		{
			[CompilerGenerated]
			get
			{
				return this.Req;
			}
			[CompilerGenerated]
			init
			{
				this.Req = text;
			}
		}

		public string Phone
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

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = text;
			}
		}

		public bool Zipping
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

		public int Waiting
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

		public bool Done
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = flag;
			}
		}

		public string? Error
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = text;
			}
		}

		public c(string Req, string Phone, string Name, bool Zipping, int Percent, int Waiting, bool Done, string? Error)
		{
			this.m_A = Req;
			this.a = Phone;
			B = Name;
			this.m_A = Zipping;
			this.m_A = Percent;
			this.a = Waiting;
			a = Done;
			b = Error;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAN());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAn());
			P_0.Append((object?)Req);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Er());
			P_0.Append((object?)Phone);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAO());
			P_0.Append(Zipping.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAo());
			P_0.Append(Percent.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cD());
			P_0.Append(Waiting.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAP());
			P_0.Append(Done.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cJ());
			P_0.Append((object?)Error);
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Req)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Req, other.Req) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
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
			this.a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out bool P_3, out int P_4, out int P_5, out bool P_6, out string? Error)
		{
			P_0 = Req;
			P_1 = Phone;
			P_2 = Name;
			P_3 = Zipping;
			P_4 = Percent;
			P_5 = Waiting;
			P_6 = Done;
			Error = this.Error;
		}
	}
}

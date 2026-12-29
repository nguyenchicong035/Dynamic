using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.Core.Remote;
using CBoard.Windows.Core.Share;
using c;

namespace A
{
	[CompilerGenerated]
	internal sealed class D<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A type => this.A;

		public a req => this.A;

		public B code => this.A;

		[DebuggerHidden]
		public D(A type, a req, B code)
		{
			this.A = type;
			this.A = req;
			this.A = code;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			D<A, a, B> d2 = value as D<A, a, B>;
			if (this != d2)
			{
				if (d2 != null && EqualityComparer<A>.Default.Equals(this.A, d2.A) && EqualityComparer<a>.Default.Equals(this.A, d2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, d2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((665415785 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.D();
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
	[CompilerGenerated]
	internal sealed class d<A, a, B, b>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly b A;

		public A type => this.A;

		public a req => this.A;

		public B error => this.A;

		public b limit => this.A;

		[DebuggerHidden]
		public d(A type, a req, B error, b limit)
		{
			this.A = type;
			this.A = req;
			this.A = error;
			this.A = limit;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			d<A, a, B, b> d2 = value as d<A, a, B, b>;
			if (this != d2)
			{
				if (d2 != null && EqualityComparer<A>.Default.Equals(this.A, d2.A) && EqualityComparer<a>.Default.Equals(this.A, d2.A) && EqualityComparer<B>.Default.Equals(this.A, d2.A))
				{
					return EqualityComparer<b>.Default.Equals(this.A, d2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((-1512451159 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.d();
			object[] array = new object[4];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			b val4 = this.A;
			array[3] = ((val4 != null) ? val4.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	internal sealed class D(string Phone, string Browser, int Tries, DateTimeOffset? LockedUntil, bool TurnedOff) : IEquatable<D>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(D);
			}
		}

		public string Phone
		{
			[CompilerGenerated]
			get
			{
				return this.Phone;
			}
			[CompilerGenerated]
			init
			{
				this.Phone = text;
			}
		}

		public string Browser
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

		public int Tries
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

		public DateTimeOffset? LockedUntil
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public bool TurnedOff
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

		public D(string Phone, string Browser, int Tries, DateTimeOffset? LockedUntil, bool TurnedOff)
		{
			this.m_A = Phone;
			a = Browser;
			this.m_A = Tries;
			this.m_A = LockedUntil;
			this.m_A = TurnedOff;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAp());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAQ());
			P_0.Append((object?)Phone);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAq());
			P_0.Append((object?)Browser);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAR());
			P_0.Append(Tries.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAr());
			P_0.Append(LockedUntil.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAS());
			P_0.Append(TurnedOff.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(D? P_0, D? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(D? P_0, D? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Phone)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as D);
		}

		[CompilerGenerated]
		public bool Equals(D? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Phone, other.Phone) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public D A()
		{
			return new D(this);
		}

		[CompilerGenerated]
		private D(D original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out int P_2, out DateTimeOffset? P_3, out bool P_4)
		{
			P_0 = Phone;
			P_1 = Browser;
			P_2 = Tries;
			P_3 = LockedUntil;
			P_4 = TurnedOff;
		}
	}
	internal sealed class d
	{
		private sealed class A(string Req, string Sref, string Root, string Path) : IEquatable<A>
		{
			[CompilerGenerated]
			private readonly string m_A;

			[CompilerGenerated]
			private readonly string a;

			[CompilerGenerated]
			private readonly string B;

			[CompilerGenerated]
			private readonly string b;

			[CompilerGenerated]
			private readonly CancellationTokenSource m_A;

			[CompilerGenerated]
			private bool m_A;

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return typeof(A);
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

			public string Sref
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

			public string Root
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

			public string Path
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

			public CancellationTokenSource Cancel
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public bool Ended
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
				[CompilerGenerated]
				set
				{
					this.m_A = flag;
				}
			}

			public A(string Req, string Sref, string Root, string Path)
			{
				this.m_A = Req;
				a = Sref;
				B = Root;
				b = Path;
				this.m_A = new CancellationTokenSource();
				base._002Ector();
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQr());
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
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQS());
				P_0.Append((object?)Sref);
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQs());
				P_0.Append((object?)Root);
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPP());
				P_0.Append((object?)Path);
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaK());
				P_0.Append(Cancel);
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQT());
				P_0.Append(Ended.ToString());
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
				return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Req)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<CancellationTokenSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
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
					if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Req, other.Req) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<CancellationTokenSource>.Default.Equals(this.m_A, other.m_A))
					{
						return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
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
				B = original.B;
				b = original.b;
				this.m_A = original.m_A;
				this.m_A = original.m_A;
			}

			[CompilerGenerated]
			public void A(out string P_0, out string P_1, out string P_2, out string P_3)
			{
				P_0 = Req;
				P_1 = Sref;
				P_2 = Root;
				P_3 = Path;
			}
		}

		private sealed class a(Action<double> report) : IProgress<double>
		{
			[CompilerGenerated]
			private Action<double> A = report;

			public void Report(double value)
			{
				report(value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class B
		{
			public static readonly B A = new B();

			public static Func<RemoteRoot, RemoteShareRoot> A;

			public static Func<RemoteEntry, C<string, bool, long, long, int?>> A;

			public static Func<byte, char> A;

			internal RemoteShareRoot A(RemoteRoot P_0)
			{
				return new RemoteShareRoot(P_0.Id, c(P_0.Path), P_0.IsDrive);
			}

			internal C<string, bool, long, long, int?> A(RemoteEntry P_0)
			{
				return new C<string, bool, long, long, int?>(P_0.Name, P_0.Dir, P_0.Size, P_0.Modified, P_0.Count);
			}

			internal char A(byte P_0)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQt()[P_0 % _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQt().Length];
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public RemotePinState A;

			public global::a.d A;

			internal void A()
			{
				this.A.m_A.Pin = this.A;
				this.A.m_A();
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public string A;

			internal bool A(RemoteRoot P_0)
			{
				return string.Equals(Path.GetFullPath(P_0.Path), this.A, StringComparison.OrdinalIgnoreCase);
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public string A;

			internal bool A(RemoteRoot P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public RemoteCancel A;

			internal bool A(A P_0)
			{
				return P_0.Req == this.A.Req;
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public global::a.d A;

			public RemoteUnlock A;

			internal PinCheck A()
			{
				return this.A.Pin.Check(this.A.Pin, this.A.Sref, this.A.m_A.GetUtcNow());
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public RemoteRoots A;

			public RemoteBrowse A;

			internal RemoteResult<RemoteListing> A()
			{
				return this.A.List(this.A.Root, this.A.Path, this.A.After);
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public A A;

			internal bool A(RemoteRoot P_0)
			{
				return P_0.Id == this.A.Root;
			}
		}

		[CompilerGenerated]
		private sealed class F
		{
			public RemoteRoots A;

			public long A;

			public e A;

			internal RemoteResult<RemoteFolder> A()
			{
				return this.A.Walk(this.A.A.Root, this.A.A.Path, this.A, this.A.A.Cancel.Token);
			}
		}

		[CompilerGenerated]
		private sealed class f
		{
			public global::a.d A;

			public A A;

			public string A;

			public string a;

			public bool A;

			public int A;

			internal void A(double P_0)
			{
				G g2 = new G
				{
					A = this,
					A = P_0
				};
				this.A.A(g2.A);
			}
		}

		[CompilerGenerated]
		private sealed class G
		{
			public double A;

			public f A;

			internal void A()
			{
				if (!this.A.A.Ended)
				{
					int num = (int)Math.Clamp(this.A * 100.0, 0.0, 100.0);
					this.A.A.A(this.A.A, this.A.A, this.A.a, this.A.A, num);
					if (num / 10 != this.A.A)
					{
						this.A.A = num / 10;
						this.A.A.m_A.A(new E<string, string, string, int>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQU(), this.A.A.Req, this.A.A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQu() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acx(), num));
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class g
		{
			public string A;

			internal bool A(A P_0)
			{
				if (this.A != null)
				{
					return P_0.Sref == this.A;
				}
				return true;
			}
		}

		[CompilerGenerated]
		private sealed class H
		{
			public string A;

			internal bool A(RemoteSessionInfo P_0)
			{
				return P_0.Sref == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class h
		{
			public string A;

			internal bool A(RemoteRoot P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class I
		{
			public global::a.d A;

			public global::a.e A;

			internal void A()
			{
				this.A.m_A.Log.Insert(0, this.A);
				if (this.A.m_A.Log.Count > 50)
				{
					this.A.m_A.Log.RemoveRange(50, this.A.m_A.Log.Count - 50);
				}
				this.A.m_A();
				this.A.m_a?.Invoke();
			}
		}

		[CompilerGenerated]
		private sealed class i
		{
			public Action A;

			internal void A(object? P_0)
			{
				this.A();
			}
		}

		public const int A = 50;

		public const int a = 5;

		private readonly global::a.E m_A;

		private readonly Action m_A;

		private readonly global::a.C m_A;

		private readonly Func<string, IProgress<double>, CancellationToken, Task<string>> m_A;

		private readonly Func<long> m_A;

		private readonly string m_A;

		private readonly TimeProvider m_A;

		private readonly SynchronizationContext? m_A;

		private readonly List<A> m_A = new List<A>();

		private RemoteRoots m_A;

		private A? m_A;

		[CompilerGenerated]
		private readonly RemotePin m_A;

		[CompilerGenerated]
		private IReadOnlyList<RemoteSessionInfo> m_A = Array.Empty<RemoteSessionInfo>();

		[CompilerGenerated]
		private Action? m_a;

		[CompilerGenerated]
		private Action<RemoteApproval>? m_A;

		[CompilerGenerated]
		private Action<string, bool>? m_A;

		[CompilerGenerated]
		private Action<global::a.c>? m_A;

		[CompilerGenerated]
		private Action<global::a.D>? m_A;

		public RemotePin Pin
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public global::a.E Settings => this.m_A;

		public bool Enabled
		{
			get
			{
				if (this.m_A.Enabled && Pin.IsSet)
				{
					return !Pin.State.Disabled;
				}
				return false;
			}
		}

		public IReadOnlyList<RemoteSessionInfo> Sessions
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = readOnlyList;
			}
		}

		public IReadOnlyList<RemoteShareRoot>? ShareRoots
		{
			get
			{
				if (!Enabled)
				{
					return null;
				}
				return this.m_A.Roots.Select((RemoteRoot P_0) => new RemoteShareRoot(P_0.Id, c(P_0.Path), P_0.IsDrive)).ToList();
			}
		}

		public event Action? Changed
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

		public event Action<RemoteApproval>? ApprovalAsked
		{
			[CompilerGenerated]
			add
			{
				Action<RemoteApproval> action = this.m_A;
				Action<RemoteApproval> action2;
				do
				{
					action2 = action;
					Action<RemoteApproval> value2 = (Action<RemoteApproval>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<RemoteApproval> action = this.m_A;
				Action<RemoteApproval> action2;
				do
				{
					action2 = action;
					Action<RemoteApproval> value2 = (Action<RemoteApproval>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string, bool>? ApprovalClosed
		{
			[CompilerGenerated]
			add
			{
				Action<string, bool> action = this.m_A;
				Action<string, bool> action2;
				do
				{
					action2 = action;
					Action<string, bool> value2 = (Action<string, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, bool> action = this.m_A;
				Action<string, bool> action2;
				do
				{
					action2 = action;
					Action<string, bool> value2 = (Action<string, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<global::a.c>? Download
		{
			[CompilerGenerated]
			add
			{
				Action<global::a.c> action = this.m_A;
				Action<global::a.c> action2;
				do
				{
					action2 = action;
					Action<global::a.c> value2 = (Action<global::a.c>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<global::a.c> action = this.m_A;
				Action<global::a.c> action2;
				do
				{
					action2 = action;
					Action<global::a.c> value2 = (Action<global::a.c>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<global::a.D>? PinAlert
		{
			[CompilerGenerated]
			add
			{
				Action<global::a.D> action = this.m_A;
				Action<global::a.D> action2;
				do
				{
					action2 = action;
					Action<global::a.D> value2 = (Action<global::a.D>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<global::a.D> action = this.m_A;
				Action<global::a.D> action2;
				do
				{
					action2 = action;
					Action<global::a.D> value2 = (Action<global::a.D>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public d(global::a.E settings, Action save, global::a.C link, Func<string, IProgress<double>, CancellationToken, Task<string>> upload, Func<long> limit, string ownData, TimeProvider time, int? iterations = null)
		{
			this.m_A = settings;
			this.m_A = save;
			this.m_A = link;
			this.m_A = upload;
			this.m_A = limit;
			this.m_A = ownData;
			this.m_A = time;
			this.m_A = SynchronizationContext.Current;
			this.m_A = new RemoteRoots(settings.Roots, ownData);
			Action<RemotePinState> save2 = delegate(RemotePinState P_0)
			{
				A(delegate
				{
					this.m_A.Pin = P_0;
					this.m_A();
				});
			};
			this.m_A = ((!iterations.HasValue) ? new RemotePin(settings.Pin, save2) : new RemotePin(iterations: iterations.GetValueOrDefault(), state: settings.Pin, save: save2));
		}

		internal RemoteResult<string> A(string P_0, string P_1, string P_2, string P_3)
		{
			if (!Enabled)
			{
				return RemoteResult<string>.Fail(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAs());
			}
			if (!Pin.Validate(P_1, P_0, this.m_A.GetUtcNow()))
			{
				return RemoteResult<string>.Fail(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAT());
			}
			RemoteResult<string> result = this.m_A.Resolve(P_2, P_3);
			string error = result.Error;
			if (error == null)
			{
				return result;
			}
			string error2 = ((error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAt()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAt() : ((!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAU())) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAu() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAU()));
			return RemoteResult<string>.Fail(error2);
		}

		public void A(string P_0)
		{
			Pin.Set(P_0, this.m_A.GetUtcNow());
			this.m_A.Pin = Pin.State;
			this.m_A.Enabled = true;
			B();
		}

		public void A()
		{
			this.m_A.Enabled = false;
			Pin.DropAll();
			D(null);
			B();
		}

		public void a(string P_0)
		{
			Pin.Set(P_0, this.m_A.GetUtcNow());
			this.m_A.Pin = Pin.State;
			B();
		}

		public RemoteRoot B(string P_0)
		{
			string A = Path.GetFullPath(P_0);
			RemoteRoot remoteRoot = this.m_A.Roots.FirstOrDefault((RemoteRoot remoteRoot3) => string.Equals(Path.GetFullPath(remoteRoot3.Path), A, StringComparison.OrdinalIgnoreCase));
			if ((object)remoteRoot != null)
			{
				return remoteRoot;
			}
			RemoteRoot remoteRoot2 = new RemoteRoot(b(), A);
			this.m_A.Roots.Add(remoteRoot2);
			B();
			return remoteRoot2;
		}

		public void b(string P_0)
		{
			this.m_A.Roots.RemoveAll((RemoteRoot remoteRoot) => remoteRoot.Id == P_0);
			B();
		}

		public void A(bool P_0)
		{
			this.m_A.KeepAwake = P_0;
			B();
		}

		public Task C(string? sref)
		{
			if (sref == null)
			{
				Pin.DropAll();
			}
			else
			{
				Pin.Revoke(sref);
			}
			D(sref);
			return this.m_A.A(sref);
		}

		public Task A(string P_0, bool P_1)
		{
			return this.m_A.A(P_0, P_1);
		}

		public Task a()
		{
			return this.m_A.A();
		}

		public static string c(string P_0)
		{
			if (!RemoteRoots.IsDriveRoot(P_0))
			{
				return Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(P_0)));
			}
			return Path.GetPathRoot(Path.GetFullPath(P_0));
		}

		public Task A(FriendsMessage P_0)
		{
			if (!(P_0 is FriendsHello friendsHello))
			{
				if (!(P_0 is RemoteApproval remoteApproval))
				{
					if (!(P_0 is RemoteApprovalClosed remoteApprovalClosed))
					{
						if (!(P_0 is RemoteSessions remoteSessions))
						{
							if (!(P_0 is RemoteRevoked remoteRevoked))
							{
								if (!(P_0 is RemoteUnlock remoteUnlock))
								{
									if (!(P_0 is RemoteBrowse remoteBrowse))
									{
										if (!(P_0 is RemoteFetch remoteFetch))
										{
											RemoteCancel A = P_0 as RemoteCancel;
											if ((object)A != null)
											{
												if (this.m_A?.Req == A.Req)
												{
													this.m_A.Cancel.Cancel();
												}
												else
												{
													this.m_A.RemoveAll((A a2) => a2.Req == A.Req);
												}
												return Task.CompletedTask;
											}
											return Task.CompletedTask;
										}
										return this.A(remoteFetch);
									}
									return this.A(remoteBrowse);
								}
								return this.A(remoteUnlock);
							}
							Pin.Revoke(remoteRevoked.Sref);
							D(remoteRevoked.Sref);
							return Task.CompletedTask;
						}
						Sessions = remoteSessions.Sessions;
						this.m_a?.Invoke();
						return Task.CompletedTask;
					}
					this.m_A?.Invoke(remoteApprovalClosed.Sref, remoteApprovalClosed.Allowed);
					return Task.CompletedTask;
				}
				this.A(remoteApproval);
				return Task.CompletedTask;
			}
			foreach (RemoteApproval item in friendsHello.Approvals ?? Array.Empty<RemoteApproval>())
			{
				this.A(item);
			}
			InlineArray2<Task> buffer = default(InlineArray2<Task>);
			global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 0) = this.m_A.A(ShareRoots);
			global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 1) = this.m_A.A();
			return Task.WhenAll(global::c.g.A<InlineArray2<Task>, Task>(in buffer, 2));
		}

		private void A(RemoteApproval P_0)
		{
			if (Enabled && P_0.ExpiresAt > this.m_A.GetUtcNow())
			{
				this.m_A?.Invoke(P_0);
			}
		}

		private async Task A(RemoteUnlock P_0)
		{
			if (!Enabled)
			{
				await this.m_A.A(new A<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQy(), P_0.Req, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAV()));
				return;
			}
			PinCheck pinCheck = await Task.Run(() => Pin.Check(P_0.Pin, P_0.Sref, this.m_A.GetUtcNow()));
			string token = pinCheck.Token;
			if (token != null)
			{
				await this.m_A.A(new a<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQZ(), P_0.Req, token));
				return;
			}
			await this.m_A.A(new global::A.B<string, string, string, int?, long?>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQy(), P_0.Req, pinCheck.Error, pinCheck.Left, pinCheck.Until?.ToUnixTimeMilliseconds()));
			if (pinCheck.Counted)
			{
				var (text, browser) = d(P_0.Sref);
				A(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CB(), null);
				bool flag = pinCheck.Error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAV();
				this.m_A?.Invoke(new global::a.D(text, browser, 5 - pinCheck.Left.GetValueOrDefault(), pinCheck.Until, flag));
				if (flag)
				{
					A(B);
				}
			}
		}

		private async Task A(RemoteBrowse P_0)
		{
			string text = this.A(P_0.Token, P_0.Sref);
			if (text != null)
			{
				await this.m_A.A(new A<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQV(), P_0.Req, text));
				return;
			}
			RemoteRoots A = this.m_A;
			RemoteResult<RemoteListing> remoteResult = await Task.Run(() => A.List(P_0.Root, P_0.Path, P_0.After));
			RemoteListing value = remoteResult.Value;
			if ((object)value == null)
			{
				await this.m_A.A(new A<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQV(), P_0.Req, remoteResult.Error));
				return;
			}
			if (P_0.After.Length == 0)
			{
				this.A(d(P_0.Sref).Phone, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CC(), a(P_0.Root, P_0.Path));
			}
			await this.m_A.A(new b<string, string, IEnumerable<C<string, bool, long, long, int?>>, int, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQV(), P_0.Req, value.Items.Select((RemoteEntry remoteEntry) => new C<string, bool, long, long, int?>(remoteEntry.Name, remoteEntry.Dir, remoteEntry.Size, remoteEntry.Modified, remoteEntry.Count)), value.Total, value.Next));
		}

		private async Task A(RemoteFetch P_0)
		{
			string text = A(P_0.Token, P_0.Sref) ?? ((this.m_A.Count >= 5) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ao() : null);
			if (text != null)
			{
				await this.m_A.A(new A<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQv(), P_0.Req, text));
				return;
			}
			A a2 = new A(P_0.Req, P_0.Sref, P_0.Root, P_0.Path);
			this.m_A.Add(a2);
			if ((object)this.m_A != null)
			{
				await this.m_A.A(new c<string, string, int>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQW(), a2.Req, this.m_A.Count));
				return;
			}
			while (this.m_A.Count > 0)
			{
				this.m_A = this.m_A[0];
				this.m_A.RemoveAt(0);
				for (int num = 0; num < this.m_A.Count; num++)
				{
					await this.m_A.A(new c<string, string, int>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQW(), this.m_A[num].Req, num + 1));
				}
				try
				{
					await A(this.m_A);
				}
				finally
				{
					this.m_A.Cancel.Dispose();
					this.m_A = null;
				}
			}
		}

		private async Task A(A P_0)
		{
			string item = d(P_0.Sref).Phone;
			RemoteRoots A = this.m_A;
			long A2 = this.m_A();
			string text = ((P_0.Path.Length == 0) ? c(this.m_A.Roots.FirstOrDefault((RemoteRoot remoteRoot) => remoteRoot.Id == P_0.Root)?.Path ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()) : P_0.Path.Split('/')[^1]);
			string text2 = null;
			try
			{
				P_0.Cancel.Token.ThrowIfCancellationRequested();
				RemoteResult<string> remoteResult = A.Resolve(P_0.Root, P_0.Path);
				string value = remoteResult.Value;
				if (value == null)
				{
					await this.A(P_0, item, text, remoteResult.Error, null);
					return;
				}
				string text3 = value;
				if (Directory.Exists(value))
				{
					text += _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ds();
					this.A(P_0, item, text, true, 0);
					RemoteResult<RemoteFolder> remoteResult2 = await Task.Run(() => A.Walk(P_0.Root, P_0.Path, A2, P_0.Cancel.Token), P_0.Cancel.Token);
					RemoteFolder value2 = remoteResult2.Value;
					if ((object)value2 == null)
					{
						await this.A(P_0, item, text, remoteResult2.Error, (remoteResult2.Error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQw()) ? new long?(A2) : ((long?)null));
						return;
					}
					text2 = await p.A(value2.FullPath, value2.Bytes, this.A(P_0, item, text, true), P_0.Cancel.Token, A.IsVisible);
					text3 = text2;
				}
				if (new FileInfo(text3).Length > A2)
				{
					await this.A(P_0, item, text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQw(), A2);
					return;
				}
				P_0.Cancel.Token.ThrowIfCancellationRequested();
				this.A(item, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cb(), a(P_0.Root, P_0.Path));
				this.A(P_0, item, text, false, 0);
				string code = await this.m_A(text3, this.A(P_0, item, text, false), P_0.Cancel.Token);
				P_0.Ended = true;
				await this.m_A.A(new D<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQX(), P_0.Req, code));
				this.m_A?.Invoke(new global::a.c(P_0.Req, item, text, Zipping: false, 100, this.m_A.Count, Done: true, null));
			}
			catch (OperationCanceledException) when (P_0.Cancel.IsCancellationRequested)
			{
				P_0.Ended = true;
				this.m_A?.Invoke(new global::a.c(P_0.Req, item, text, Zipping: false, 0, this.m_A.Count, Done: true, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQx()));
			}
			catch (ShareException ex2) when (ex2.StatusCode == HttpStatusCode.RequestEntityTooLarge)
			{
				await this.A(P_0, item, text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQw(), A2);
			}
			catch (ShareException ex3) when (ex3.StatusCode == HttpStatusCode.TooManyRequests)
			{
				await this.A(P_0, item, text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK(), null);
			}
			catch (Exception ex4) when (((ex4 is IOException || ex4 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				await this.A(P_0, item, text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQY(), null);
			}
			catch (Exception ex5) when (((ex5 is ShareException || ex5 is HttpRequestException || ex5 is TaskCanceledException) ? 1 : 0) != 0)
			{
				await this.A(P_0, item, text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aef(), null);
			}
			finally
			{
				if (text2 != null)
				{
					p.a(text2);
				}
			}
		}

		private async Task A(A P_0, string P_1, string P_2, string P_3, long? P_4)
		{
			P_0.Ended = true;
			await this.m_A.A((!P_4.HasValue) ? ((object)new A<string, string, string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQv(), P_0.Req, P_3)) : ((object)new d<string, string, string, long>(limit: P_4.GetValueOrDefault(), type: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQv(), req: P_0.Req, error: P_3)));
			this.m_A?.Invoke(new global::a.c(P_0.Req, P_1, P_2, Zipping: false, 0, this.m_A.Count, Done: true, P_3));
		}

		private IProgress<double> A(A P_0, string P_1, string P_2, bool P_3)
		{
			int A = -1;
			object obj;
			return new a(delegate(double num)
			{
				G g2 = new G();
				g2.A = (f)obj;
				g2.A = num;
				this.A(g2.A);
			});
		}

		private void A(A P_0, string P_1, string P_2, bool P_3, int P_4)
		{
			this.m_A?.Invoke(new global::a.c(P_0.Req, P_1, P_2, P_3, P_4, this.m_A.Count, Done: false, null));
		}

		private void D(string? P_0)
		{
			this.m_A.RemoveAll((A a3) => P_0 == null || a3.Sref == P_0);
			A a2 = this.m_A;
			if ((object)a2 != null && (P_0 == null || a2.Sref == P_0))
			{
				a2.Cancel.Cancel();
			}
		}

		private string? A(string P_0, string P_1)
		{
			if (!Enabled)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAV();
			}
			if (!Pin.Validate(P_0, P_1, this.m_A.GetUtcNow()))
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAT();
			}
			return null;
		}

		private (string Phone, string Browser) d(string P_0)
		{
			RemoteSessionInfo remoteSessionInfo = Sessions.FirstOrDefault((RemoteSessionInfo remoteSessionInfo2) => remoteSessionInfo2.Sref == P_0);
			if ((object)remoteSessionInfo == null)
			{
				return (Phone: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), Browser: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			}
			return (Phone: remoteSessionInfo.Kind, Browser: remoteSessionInfo.Browser);
		}

		private string a(string P_0, string P_1)
		{
			RemoteRoot remoteRoot = this.m_A.Roots.FirstOrDefault((RemoteRoot remoteRoot2) => remoteRoot2.Id == P_0);
			string text = (((object)remoteRoot == null) ? P_0 : c(remoteRoot.Path));
			if (P_1.Length != 0)
			{
				return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAv() + P_1;
			}
			return text;
		}

		private void A(string P_0, string P_1, string? item)
		{
			global::a.e A = new global::a.e(this.m_A.GetUtcNow(), P_0, P_1, item);
			this.A(delegate
			{
				this.m_A.Log.Insert(0, A);
				if (this.m_A.Log.Count > 50)
				{
					this.m_A.Log.RemoveRange(50, this.m_A.Log.Count - 50);
				}
				this.m_A();
				this.m_a?.Invoke();
			});
		}

		private void B()
		{
			this.m_A = new RemoteRoots(this.m_A.Roots, this.m_A);
			this.m_A();
			this.m_A.A(ShareRoots);
			this.m_a?.Invoke();
		}

		private void A(Action P_0)
		{
			if (this.m_A == null || SynchronizationContext.Current == this.m_A)
			{
				P_0();
				return;
			}
			this.m_A.Post(delegate
			{
				P_0();
			}, null);
		}

		private static string b()
		{
			return string.Concat(from P_0 in RandomNumberGenerator.GetBytes(10)
				select _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQt()[P_0 % _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQt().Length]);
		}

		[CompilerGenerated]
		private void A(RemotePinState P_0)
		{
			A(delegate
			{
				this.m_A.Pin = P_0;
				this.m_A();
			});
		}
	}
}

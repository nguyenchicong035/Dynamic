using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Core.Remote;

namespace A
{
	[CompilerGenerated]
	internal sealed class E<A, a, B, b>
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

		public B phase => this.A;

		public b pct => this.A;

		[DebuggerHidden]
		public E(A type, a req, B phase, b pct)
		{
			this.A = type;
			this.A = req;
			this.A = phase;
			this.A = pct;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			E<A, a, B, b> e2 = value as E<A, a, B, b>;
			if (this != e2)
			{
				if (e2 != null && EqualityComparer<A>.Default.Equals(this.A, e2.A) && EqualityComparer<a>.Default.Equals(this.A, e2.A) && EqualityComparer<B>.Default.Equals(this.A, e2.A))
				{
					return EqualityComparer<b>.Default.Equals(this.A, e2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((-1635278896 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.E();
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
	[CompilerGenerated]
	internal sealed class e<A> : IEnumerable, ICollection, IList, IEnumerable<A>, IReadOnlyCollection<A>, IReadOnlyList<A>, ICollection<A>, IList<A>
	{
		[CompilerGenerated]
		private readonly A[] m_A;

		int ICollection.Count => this.A.Length;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => this;

		object? IList.this[int P_0]
		{
			get
			{
				return this.A[P_0];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		bool IList.IsFixedSize => true;

		bool IList.IsReadOnly => true;

		int IReadOnlyCollection<A>.Count => this.A.Length;

		A IReadOnlyList<A>.this[int P_0] => this.A[P_0];

		int ICollection<A>.Count => this.A.Length;

		bool ICollection<A>.IsReadOnly => true;

		A IList<A>.this[int P_0]
		{
			get
			{
				return this.A[P_0];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public e(A[] items)
		{
			this.A = items;
		}

		private IEnumerator A()
		{
			return ((IEnumerable)this.A).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			return this.A();
		}

		private void A(Array array, int P_1)
		{
			((ICollection)this.A).CopyTo(array, P_1);
		}

		void ICollection.CopyTo(Array array, int P_1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			this.A(array, P_1);
		}

		private int A(object? value)
		{
			throw new NotSupportedException();
		}

		int IList.Add(object? value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			return this.A(value);
		}

		private void a()
		{
			throw new NotSupportedException();
		}

		void IList.Clear()
		{
			//ILSpy generated this explicit interface implementation from .override directive in a
			this.a();
		}

		private bool a(object? value)
		{
			return ((IList)this.A).Contains(value);
		}

		bool IList.Contains(object? value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in a
			return this.a(value);
		}

		private int B(object? value)
		{
			return ((IList)this.A).IndexOf(value);
		}

		int IList.IndexOf(object? value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in B
			return this.B(value);
		}

		private void A(int P_0, object? value)
		{
			throw new NotSupportedException();
		}

		void IList.Insert(int P_0, object? value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			this.A(P_0, value);
		}

		private void b(object? value)
		{
			throw new NotSupportedException();
		}

		void IList.Remove(object? value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in b
			this.b(value);
		}

		private void A(int P_0)
		{
			throw new NotSupportedException();
		}

		void IList.RemoveAt(int P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			this.A(P_0);
		}

		private IEnumerator<A> B()
		{
			return ((IEnumerable<A>)this.A).GetEnumerator();
		}

		IEnumerator<A> IEnumerable<A>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in B
			return this.B();
		}

		private void A(A P_0)
		{
			throw new NotSupportedException();
		}

		void ICollection<A>.Add(A P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			this.A(P_0);
		}

		private void b()
		{
			throw new NotSupportedException();
		}

		void ICollection<A>.Clear()
		{
			//ILSpy generated this explicit interface implementation from .override directive in b
			this.b();
		}

		private bool a(A P_0)
		{
			return ((ICollection<A>)this.A).Contains(P_0);
		}

		bool ICollection<A>.Contains(A P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in a
			return this.a(P_0);
		}

		private void A(A[] array, int P_1)
		{
			((ICollection<A>)this.A).CopyTo(array, P_1);
		}

		void ICollection<A>.CopyTo(A[] array, int P_1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			this.A(array, P_1);
		}

		private bool B(A P_0)
		{
			throw new NotSupportedException();
		}

		bool ICollection<A>.Remove(A P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in B
			return this.B(P_0);
		}

		private int b(A P_0)
		{
			return ((IList<A>)this.A).IndexOf(P_0);
		}

		int IList<A>.IndexOf(A P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in b
			return this.b(P_0);
		}

		private void A(int P_0, A P_1)
		{
			throw new NotSupportedException();
		}

		void IList<A>.Insert(int P_0, A P_1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			this.A(P_0, P_1);
		}

		private void a(int P_0)
		{
			throw new NotSupportedException();
		}

		void IList<A>.RemoveAt(int P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in a
			this.a(P_0);
		}
	}
}
namespace a
{
	internal sealed class E
	{
		[CompilerGenerated]
		private bool A;

		[CompilerGenerated]
		private List<RemoteRoot> A = new List<RemoteRoot>();

		[CompilerGenerated]
		private RemotePinState A = new RemotePinState();

		[CompilerGenerated]
		private bool a;

		[CompilerGenerated]
		private List<e> A = new List<e>();

		public bool Enabled
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = flag;
			}
		}

		public List<RemoteRoot> Roots
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = list;
			}
		}

		public RemotePinState Pin
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = remotePinState;
			}
		}

		public bool KeepAwake
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			set
			{
				a = flag;
			}
		}

		public List<e> Log
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = list;
			}
		}
	}
	internal sealed class e(DateTimeOffset At, string Phone, string What, string? Item) : IEquatable<e>
	{
		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(e);
			}
		}

		public DateTimeOffset At
		{
			[CompilerGenerated]
			get
			{
				return this.At;
			}
			[CompilerGenerated]
			init
			{
				this.At = dateTimeOffset;
			}
		}

		public string Phone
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

		public string What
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

		public string? Item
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

		public e(DateTimeOffset At, string Phone, string What, string? Item)
		{
			this.m_A = At;
			this.m_A = Phone;
			a = What;
			B = Item;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAW());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAw());
			P_0.Append(At.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Er());
			P_0.Append((object?)Phone);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAX());
			P_0.Append((object?)What);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAx());
			P_0.Append((object?)Item);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(e? P_0, e? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(e? P_0, e? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.At)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as e);
		}

		[CompilerGenerated]
		public bool Equals(e? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DateTimeOffset>.Default.Equals(this.At, other.At) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public e A()
		{
			return new e(this);
		}

		[CompilerGenerated]
		private e(e original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out DateTimeOffset P_0, out string P_1, out string P_2, out string? Item)
		{
			P_0 = At;
			P_1 = Phone;
			P_2 = What;
			Item = this.Item;
		}
	}
}

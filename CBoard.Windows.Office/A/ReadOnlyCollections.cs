using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace A;

[CompilerGenerated]
internal sealed class B<A> : IEnumerable, ICollection, IList, IEnumerable<A>, IReadOnlyCollection<A>, IReadOnlyList<A>, ICollection<A>, IList<A>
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

	public B(A[] items)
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
[CompilerGenerated]
internal sealed class b<A> : IEnumerable, ICollection, IList, IEnumerable<A>, IReadOnlyCollection<A>, IReadOnlyList<A>, ICollection<A>, IList<A>
{
	private sealed class A : IDisposable, IEnumerator, IEnumerator<A>
	{
		[CompilerGenerated]
		private readonly A m_A;

		[CompilerGenerated]
		private bool m_A;

		object IEnumerator.Current => this.A;

		A IEnumerator<A>.Current => this.A;

		public A(A item)
		{
			this.A = item;
		}

		private bool A()
		{
			if (!this.A)
			{
				return this.A = true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in A
			return this.A();
		}

		private void a()
		{
			this.A = false;
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in a
			this.a();
		}

		private void B()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in B
			this.B();
		}
	}

	[CompilerGenerated]
	private readonly A m_A;

	int ICollection.Count => 1;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	object? IList.this[int P_0]
	{
		get
		{
			if (P_0 != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return this.A;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	bool IList.IsFixedSize => true;

	bool IList.IsReadOnly => true;

	int IReadOnlyCollection<A>.Count => 1;

	A IReadOnlyList<A>.this[int P_0]
	{
		get
		{
			if (P_0 != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return this.A;
		}
	}

	int ICollection<A>.Count => 1;

	bool ICollection<A>.IsReadOnly => true;

	A IList<A>.this[int P_0]
	{
		get
		{
			if (P_0 != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return this.A;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public b(A item)
	{
		this.A = item;
	}

	private IEnumerator A()
	{
		return new b<A>.A(this.A);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		return this.A();
	}

	private void A(Array array, int P_1)
	{
		array.SetValue(this.A, P_1);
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
		return EqualityComparer<A>.Default.Equals(this.A, (A)value);
	}

	bool IList.Contains(object? value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		return this.a(value);
	}

	private int B(object? value)
	{
		if (!EqualityComparer<A>.Default.Equals(this.A, (A)value))
		{
			return -1;
		}
		return 0;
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
		return new b<A>.A(this.A);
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
		return EqualityComparer<A>.Default.Equals(this.A, P_0);
	}

	bool ICollection<A>.Contains(A P_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		return this.a(P_0);
	}

	private void A(A[] array, int P_1)
	{
		array[P_1] = this.A;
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
		if (!EqualityComparer<A>.Default.Equals(this.A, P_0))
		{
			return -1;
		}
		return 0;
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

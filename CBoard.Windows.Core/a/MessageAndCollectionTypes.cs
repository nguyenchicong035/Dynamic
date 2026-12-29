using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace A
{
	[CompilerGenerated]
	internal sealed class I<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A type => this.A;

		public a message => this.A;

		[DebuggerHidden]
		public I(A type, a message)
		{
			this.A = type;
			this.A = message;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			I<A, a> i2 = value as I<A, a>;
			if (this != i2)
			{
				if (i2 != null && EqualityComparer<A>.Default.Equals(this.A, i2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, i2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-1523756141 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.I();
			object[] array = new object[2];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class i<A, a>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		public A role => this.A;

		public a content => this.A;

		[DebuggerHidden]
		public i(A role, a content)
		{
			this.A = role;
			this.A = content;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			i<A, a> i2 = value as i<A, a>;
			if (this != i2)
			{
				if (i2 != null && EqualityComparer<A>.Default.Equals(this.A, i2.A))
				{
					return EqualityComparer<a>.Default.Equals(this.A, i2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (-227567443 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.i();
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
	[CompilerGenerated]
	internal sealed class I<A> : IEnumerable, ICollection, IList, IEnumerable<A>, IReadOnlyCollection<A>, IReadOnlyList<A>, ICollection<A>, IList<A>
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

		public I(A item)
		{
			this.A = item;
		}

		private IEnumerator A()
		{
			return new I<A>.A(this.A);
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
			return new I<A>.A(this.A);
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
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal sealed class i : Regex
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
					if (num <= P_0.Length - 3)
					{
						int num2 = P_0.Slice(num).IndexOfAny(j.A);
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
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					int num2 = num;
					if (!readOnlySpan.IsEmpty && (readOnlySpan[0] | 0x20) == 118 && (uint)readOnlySpan.Length >= 2u)
					{
						char c2 = readOnlySpan[1];
						if ((uint)c2 <= 77u)
						{
							if (c2 == 'E')
							{
								goto IL_0083;
							}
							if (c2 == 'I')
							{
								goto IL_00f7;
							}
							if (c2 == 'M')
							{
								goto IL_00c1;
							}
						}
						else
						{
							if (c2 == 'e')
							{
								goto IL_0083;
							}
							if (c2 == 'i')
							{
								goto IL_00f7;
							}
							if (c2 == 'm')
							{
								goto IL_00c1;
							}
						}
					}
					goto IL_012f;
					IL_00c1:
					if ((uint)readOnlySpan.Length < 6u || !readOnlySpan.Slice(2).StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oB().AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_012f;
					}
					num += 6;
					readOnlySpan = P_0.Slice(num);
					goto IL_0418;
					IL_012f:
					num = num2;
					readOnlySpan = P_0.Slice(num);
					if ((uint)readOnlySpan.Length >= 7u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ak().AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						num += 7;
						readOnlySpan = P_0.Slice(num);
					}
					else
					{
						num = num2;
						readOnlySpan = P_0.Slice(num);
						if ((uint)readOnlySpan.Length >= 3u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aL().AsSpan(), StringComparison.OrdinalIgnoreCase))
						{
							num += 3;
							readOnlySpan = P_0.Slice(num);
						}
						else
						{
							num = num2;
							readOnlySpan = P_0.Slice(num);
							char c3;
							if ((uint)readOnlySpan.Length >= 6u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.al().AsSpan(), StringComparison.OrdinalIgnoreCase) && !(((c3 = readOnlySpan[3]) | 0x20) != 107 && c3 != 'K') && readOnlySpan.Slice(4).StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oC().AsSpan(), StringComparison.OrdinalIgnoreCase))
							{
								num += 6;
								readOnlySpan = P_0.Slice(num);
							}
							else
							{
								num = num2;
								readOnlySpan = P_0.Slice(num);
								if ((uint)readOnlySpan.Length >= 9u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oc().AsSpan(), StringComparison.OrdinalIgnoreCase))
								{
									num += 9;
									readOnlySpan = P_0.Slice(num);
								}
								else
								{
									num = num2;
									readOnlySpan = P_0.Slice(num);
									if ((uint)readOnlySpan.Length >= 8u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.am().AsSpan(), StringComparison.OrdinalIgnoreCase))
									{
										num += 8;
										readOnlySpan = P_0.Slice(num);
									}
									else
									{
										num = num2;
										readOnlySpan = P_0.Slice(num);
										if ((uint)readOnlySpan.Length >= 9u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oD().AsSpan(), StringComparison.OrdinalIgnoreCase))
										{
											num += 9;
											readOnlySpan = P_0.Slice(num);
										}
										else
										{
											num = num2;
											readOnlySpan = P_0.Slice(num);
											if ((uint)readOnlySpan.Length >= 4u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.an().AsSpan(), StringComparison.OrdinalIgnoreCase))
											{
												num += 4;
												readOnlySpan = P_0.Slice(num);
											}
											else
											{
												num = num2;
												readOnlySpan = P_0.Slice(num);
												if ((uint)readOnlySpan.Length >= 7u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aO().AsSpan(), StringComparison.OrdinalIgnoreCase))
												{
													num += 7;
													readOnlySpan = P_0.Slice(num);
												}
												else
												{
													num = num2;
													readOnlySpan = P_0.Slice(num);
													if ((uint)readOnlySpan.Length >= 9u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.od().AsSpan(), StringComparison.OrdinalIgnoreCase))
													{
														num += 9;
														readOnlySpan = P_0.Slice(num);
													}
													else
													{
														num = num2;
														readOnlySpan = P_0.Slice(num);
														if ((uint)readOnlySpan.Length >= 8u && readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aP().AsSpan(), StringComparison.OrdinalIgnoreCase) && !(((c3 = readOnlySpan[7]) | 0x20) != 107 && c3 != 'K'))
														{
															num += 8;
															readOnlySpan = P_0.Slice(num);
														}
														else
														{
															num = num2;
															readOnlySpan = P_0.Slice(num);
															if ((uint)readOnlySpan.Length < 7u || !readOnlySpan.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ap().AsSpan(), StringComparison.OrdinalIgnoreCase))
															{
																return false;
															}
															num += 7;
															readOnlySpan = P_0.Slice(num);
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					goto IL_0418;
					IL_0083:
					if ((uint)readOnlySpan.Length < 9u || !readOnlySpan.Slice(2).StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oa().AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_012f;
					}
					num += 9;
					readOnlySpan = P_0.Slice(num);
					goto IL_0418;
					IL_0418:
					runtextpos = num;
					Capture(0, start, num);
					return true;
					IL_00f7:
					if ((uint)readOnlySpan.Length < 10u || !readOnlySpan.Slice(2).StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ob().AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_012f;
					}
					num += 10;
					readOnlySpan = P_0.Slice(num);
					goto IL_0418;
				}
			}

			protected override RegexRunner CreateInstance()
			{
				return new A();
			}
		}

		internal static readonly i A = new i();

		private i()
		{
			pattern = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ah();
			roptions = RegexOptions.IgnoreCase;
			Regex.ValidateMatchTimeout(j.A);
			internalMatchTimeout = j.A;
			factory = new A();
			capsize = 1;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wave;

namespace A
{
	[CompilerGenerated]
	internal sealed class F<A> : IEnumerable, ICollection, IList, IEnumerable<A>, IReadOnlyCollection<A>, IReadOnlyList<A>, ICollection<A>, IList<A>
	{
		[CompilerGenerated]
		private readonly List<A> m_A;

		int ICollection.Count => this.A.Count;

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

		int IReadOnlyCollection<A>.Count => this.A.Count;

		A IReadOnlyList<A>.this[int P_0] => this.A[P_0];

		int ICollection<A>.Count => this.A.Count;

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

		public F(List<A> items)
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
			return this.A.Contains(P_0);
		}

		bool ICollection<A>.Contains(A P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in a
			return this.a(P_0);
		}

		private void A(A[] array, int P_1)
		{
			this.A.CopyTo(array, P_1);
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
			return this.A.IndexOf(P_0);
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
	internal sealed class f<A> : IEnumerable, ICollection, IList, IEnumerable<A>, IReadOnlyCollection<A>, IReadOnlyList<A>, ICollection<A>, IList<A>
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

		public f(A item)
		{
			this.A = item;
		}

		private IEnumerator A()
		{
			return new global::A.f<A>.A(this.A);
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
			return new global::A.f<A>.A(this.A);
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
}
namespace a
{
	internal sealed class F : IDisposable
	{
		private static class A
		{
			private struct A
			{
				public int A;

				public uint A;

				public int a;
			}

			[StructLayout(LayoutKind.Explicit)]
			private struct a
			{
				[FieldOffset(0)]
				public ushort A;

				[FieldOffset(8)]
				public int A;

				[FieldOffset(16)]
				public nint A;
			}

			[ComImport]
			[Guid("41D949AB-9862-444A-80F6-C261334DA5EB")]
			[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
			private interface B
			{
				void A(b P_0);
			}

			[ComImport]
			[Guid("72A22D78-CDE4-431D-B8CC-843A71199B6D")]
			[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
			private interface b
			{
				void A(out int P_0, [MarshalAs(UnmanagedType.IUnknown)] out object? P_1);
			}

			[ComImport]
			[Guid("94EA2B94-E9CC-49E0-C0FF-EE64CA8F5B90")]
			[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
			private interface C
			{
			}

			private sealed class c : B, C
			{
				[CompilerGenerated]
				private readonly ManualResetEventSlim m_A = new ManualResetEventSlim(initialState: false);

				[CompilerGenerated]
				private object? m_A;

				[CompilerGenerated]
				private int m_A;

				public ManualResetEventSlim Done
				{
					[CompilerGenerated]
					get
					{
						return this.m_A;
					}
				}

				public object? Result
				{
					[CompilerGenerated]
					get
					{
						return this.m_A;
					}
					[CompilerGenerated]
					private set
					{
						this.m_A = obj;
					}
				}

				public int HResult
				{
					[CompilerGenerated]
					get
					{
						return this.m_A;
					}
					[CompilerGenerated]
					private set
					{
						this.m_A = num;
					}
				}

				public void A(b P_0)
				{
					P_0.A(out int num, out object obj);
					int hResult = num;
					object result = ((num == 0) ? obj : null);
					HResult = hResult;
					Result = result;
					Done.Set();
				}
			}

			private const string m_A = "VAD\\Process_Loopback";

			private const int m_A = 1;

			private const int m_a = 1;

			private const ushort m_A = 65;

			public static AudioClient A()
			{
				A structure = new A
				{
					A = 1,
					A = (uint)Environment.ProcessId,
					a = 1
				};
				nint num = Marshal.AllocHGlobal(Marshal.SizeOf<A>());
				nint num2 = Marshal.AllocHGlobal(Marshal.SizeOf<a>());
				try
				{
					Marshal.StructureToPtr(structure, num, fDeleteOld: false);
					Marshal.StructureToPtr(new a
					{
						A = 65,
						A = Marshal.SizeOf<A>(),
						A = num
					}, num2, fDeleteOld: false);
					c c2 = new c();
					A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQz(), typeof(IAudioClient).GUID, num2, c2, out b _);
					if (!c2.Done.Wait(TimeSpan.FromSeconds(5L)))
					{
						throw new InvalidOperationException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqA());
					}
					return new AudioClient((IAudioClient)(c2.Result ?? throw Marshal.GetExceptionForHR(c2.HResult)));
				}
				finally
				{
					Marshal.FreeHGlobal(num2);
					Marshal.FreeHGlobal(num);
				}
			}

			[DllImport("Mmdevapi.dll", EntryPoint = "ActivateAudioInterfaceAsync", ExactSpelling = true, PreserveSig = false)]
			private static extern void A([MarshalAs(UnmanagedType.LPWStr)] string P_0, [MarshalAs(UnmanagedType.LPStruct)] Guid P_1, nint P_2, B P_3, out b P_4);
		}

		[CompilerGenerated]
		private static class a
		{
			public static Func<AudioClient> A;
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			internal AudioClient A()
			{
				return B(this.A).AudioClient;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			internal AudioClient A()
			{
				return B(this.A).AudioClient;
			}
		}

		public const int A = 48000;

		public const int a = 2;

		private const int m_B = 96000;

		private const int m_b = 9600;

		private static readonly WaveFormat m_A = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);

		private readonly float[] m_A = new float[96000];

		private readonly Lock m_A = new Lock();

		private readonly TaskCompletionSource m_A = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		private readonly Func<AudioClient> m_A;

		private readonly AudioClientStreamFlags m_A;

		private float[] m_a = new float[1920];

		private int C;

		private int c;

		private float m_A;

		[CompilerGenerated]
		private int D;

		[CompilerGenerated]
		private int d;

		private volatile bool m_A;

		[CompilerGenerated]
		private Action? m_A;

		public int Packets
		{
			[CompilerGenerated]
			get
			{
				return D;
			}
			[CompilerGenerated]
			private set
			{
				D = num;
			}
		}

		public int SilentPackets
		{
			[CompilerGenerated]
			get
			{
				return d;
			}
			[CompilerGenerated]
			private set
			{
				d = num;
			}
		}

		public event Action? Failed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		private F(Func<AudioClient> open, AudioClientStreamFlags flags)
		{
			this.m_A = open;
			this.m_A = flags;
			Thread thread = new Thread(B);
			thread.IsBackground = true;
			thread.Name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAY();
			thread.Start();
		}

		public static async Task<F> A(string P_0)
		{
			F f2 = new F(() => B(P_0).AudioClient, AudioClientStreamFlags.None);
			await f2.m_A.Task.ConfigureAwait(continueOnCapturedContext: false);
			return f2;
		}

		public static async Task<F> a(string? speakerId)
		{
			if (speakerId != null)
			{
				F f2 = new F(() => B(speakerId).AudioClient, AudioClientStreamFlags.Loopback);
				try
				{
					await f2.m_A.Task.ConfigureAwait(continueOnCapturedContext: false);
					return f2;
				}
				catch (Exception ex) when (A(ex))
				{
				}
			}
			F f3 = new F(F.A.A, AudioClientStreamFlags.Loopback);
			await f3.m_A.Task.ConfigureAwait(continueOnCapturedContext: false);
			return f3;
		}

		public static bool A(Exception P_0)
		{
			if (P_0 is COMException || P_0 is UnauthorizedAccessException || P_0 is ArgumentException || P_0 is InvalidOperationException || P_0 is InvalidCastException || P_0 is NotImplementedException || P_0 is IOException)
			{
				return true;
			}
			return false;
		}

		public float A()
		{
			using (this.m_A.EnterScope())
			{
				float result = this.m_A;
				this.m_A = 0f;
				return result;
			}
		}

		public void A(Span<float> P_0)
		{
			using (this.m_A.EnterScope())
			{
				if (this.c > P_0.Length + 9600)
				{
					int num = this.c - P_0.Length - 9600;
					this.C = (this.C + num) % 96000;
					this.c -= num;
				}
				int num2 = Math.Min(this.c, P_0.Length);
				for (int num3 = 0; num3 < num2; num3++)
				{
					P_0[num3] += this.m_A[(this.C + num3) % 96000];
				}
				this.C = (this.C + num2) % 96000;
				this.c -= num2;
			}
		}

		public int a(Span<float> P_0)
		{
			using (this.m_A.EnterScope())
			{
				int num = Math.Min(this.c, P_0.Length);
				for (int num2 = 0; num2 < num; num2++)
				{
					P_0[num2] = this.m_A[(this.C + num2) % 96000];
				}
				this.C = (this.C + num) % 96000;
				this.c -= num;
				return num;
			}
		}

		public void a()
		{
			using (this.m_A.EnterScope())
			{
				this.c = 0;
			}
		}

		public void Dispose()
		{
			this.m_A = true;
		}

		private static MMDevice B(string P_0)
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			return mMDeviceEnumerator.GetDevice(P_0);
		}

		private void B()
		{
			AudioClient audioClient = null;
			try
			{
				audioClient = this.m_A();
				audioClient.Initialize(AudioClientShareMode.Shared, (AudioClientStreamFlags)((uint)this.m_A | 0x80000000u | 0x8000000), 2000000L, 0L, F.m_A, Guid.Empty);
				AudioCaptureClient audioCaptureClient = audioClient.AudioCaptureClient;
				audioClient.Start();
				this.m_A.TrySetResult();
				while (!this.m_A)
				{
					Thread.Sleep(5);
					while (!this.m_A && audioCaptureClient.GetNextPacketSize() > 0)
					{
						int numFramesToRead;
						AudioClientBufferFlags bufferFlags;
						nint buffer = audioCaptureClient.GetBuffer(out numFramesToRead, out bufferFlags);
						Packets++;
						SilentPackets += (((bufferFlags & AudioClientBufferFlags.Silent) != 0) ? 1 : 0);
						A(buffer, numFramesToRead, (bufferFlags & AudioClientBufferFlags.Silent) != 0);
						audioCaptureClient.ReleaseBuffer(numFramesToRead);
					}
				}
				audioClient.Stop();
			}
			catch (Exception ex) when (A(ex))
			{
				if (!this.m_A.TrySetException(ex))
				{
					this.m_A?.Invoke();
				}
			}
			finally
			{
				audioClient?.Dispose();
			}
		}

		private void A(nint P_0, int P_1, bool P_2)
		{
			int num = P_1 * 2;
			if (this.m_a.Length < num)
			{
				this.m_a = new float[num];
			}
			if (P_2)
			{
				Array.Clear(this.m_a, 0, num);
			}
			else
			{
				Marshal.Copy(P_0, this.m_a, 0, num);
			}
			using (this.m_A.EnterScope())
			{
				for (int num2 = 0; num2 < num; num2++)
				{
					float num3 = this.m_a[num2];
					this.m_A = Math.Max(this.m_A, Math.Abs(num3));
					if (this.c == 96000)
					{
						this.C = (this.C + 1) % 96000;
						this.c--;
					}
					this.m_A[(this.C + this.c) % 96000] = num3;
					this.c++;
				}
			}
		}
	}
	internal sealed class f : IDisposable
	{
		private delegate nint A(int P_0, nint P_1, nint P_2);

		private readonly A m_A;

		private nint m_A;

		private long m_A = -1L;

		private volatile bool m_A = true;

		public bool Active
		{
			set
			{
				this.m_A = false;
				Interlocked.Exchange(ref this.m_A, -1L);
				this.m_A = flag;
			}
		}

		public f()
		{
			this.m_A = OnMouse;
			this.m_A = A(14, this.m_A, A(null), 0u);
			if (this.m_A == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
		}

		public void A(Graphics P_0, int P_1, int P_2)
		{
			long num = Interlocked.Read(in this.m_A);
			A(P_0, P_1, P_2, (num < 0) ? (-1) : (Environment.TickCount64 - num));
		}

		internal static void A(Graphics P_0, int P_1, int P_2, long P_3)
		{
			float num = ((P_3 >= 0 && P_3 < 350) ? ((float)Math.Sin(Math.PI * (double)P_3 / 350.0)) : 0f);
			float num2 = 22f + 8f * num;
			using SolidBrush brush = new SolidBrush(Color.FromArgb(35 + (int)(35f * num), 255, 214, 10));
			using Pen pen = new Pen(Color.FromArgb(200, 255, 214, 10), 2f + num);
			SmoothingMode smoothingMode = P_0.SmoothingMode;
			P_0.SmoothingMode = SmoothingMode.AntiAlias;
			P_0.FillEllipse(brush, (float)P_1 - num2, (float)P_2 - num2, num2 * 2f, num2 * 2f);
			P_0.DrawEllipse(pen, (float)P_1 - num2, (float)P_2 - num2, num2 * 2f, num2 * 2f);
			P_0.SmoothingMode = smoothingMode;
		}

		public void Dispose()
		{
			nint num = Interlocked.Exchange(ref this.m_A, IntPtr.Zero);
			if (num != IntPtr.Zero)
			{
				A(num);
			}
			GC.KeepAlive(this.m_A);
		}

		private nint OnMouse(int code, nint wParam, nint lParam)
		{
			bool flag = code >= 0 && this.m_A;
			if (flag)
			{
				bool flag2;
				switch (((IntPtr)wParam).ToInt32())
				{
				case 513:
				case 516:
				case 519:
				case 523:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				Interlocked.Exchange(ref this.m_A, Environment.TickCount64);
			}
			return A(IntPtr.Zero, code, wParam, lParam);
		}

		[DllImport("user32.dll", EntryPoint = "SetWindowsHookEx", SetLastError = true)]
		private static extern nint A(int P_0, A P_1, nint P_2, uint P_3);

		[DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0);

		[DllImport("user32.dll", EntryPoint = "CallNextHookEx")]
		private static extern nint A(nint P_0, int P_1, nint P_2, nint P_3);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandle")]
		private static extern nint A(string? P_0);
	}
}

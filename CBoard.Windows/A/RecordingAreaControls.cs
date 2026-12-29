using System;
using System.Buffers;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using CBoard.Windows.App.Island;
using CBoard.Windows.App.Recording;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.Core.Diagnostics;
using Sentry.CompilerServices;

namespace A
{
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal static class I
	{
		internal static readonly TimeSpan A = ((AppContext.GetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.h()) is TimeSpan timeSpan) ? timeSpan : Regex.InfiniteMatchTimeout);

		internal static readonly bool A = global::A.I.A != Regex.InfiniteMatchTimeout;

		internal static readonly SearchValues<char> A = SearchValues.Create(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.I().AsSpan());

		internal static readonly SearchValues<char> a = SearchValues.Create(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.i().AsSpan());

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int A(this ReadOnlySpan<char> P_0)
		{
			int num = P_0.IndexOfAnyExcept(global::A.I.A);
			if ((uint)num < (uint)P_0.Length)
			{
				if (char.IsAscii(P_0[num]))
				{
					return num;
				}
				do
				{
					char c2;
					if (((c2 = P_0[num]) < '\u0080') ? ((byte)(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.H()[(int)c2 >> 4] & (1 << (c2 & 0xF))) != 0) : RegexRunner.CharInClass(c2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.g()))
					{
						return num;
					}
					num++;
				}
				while ((uint)num < (uint)P_0.Length);
			}
			return -1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void A(ref int[] P_0, ref int P_1, int P_2, int P_3)
		{
			int[] array = P_0;
			int num = P_1;
			if ((uint)(num + 1) < (uint)array.Length)
			{
				array[num] = P_2;
				array[num + 1] = P_3;
				P_1 += 2;
			}
			else
			{
				a(ref P_0, ref P_1, P_2, P_3);
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal static void a(ref int[] P_0, ref int P_1, int P_2, int P_3)
		{
			Array.Resize(ref P_0, (P_1 + 1) * 2);
			A(ref P_0, ref P_1, P_2, P_3);
		}
	}
	[GeneratedCode("Sentry.Compiler.Extensions", "6.10.0.0")]
	internal static class i
	{
		[ModuleInitializer]
		internal static void A()
		{
			BuildProperties.Initialize(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.J(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.K(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.k(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.L(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.l(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.M()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.m(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.N(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.n(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.O(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.o(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.P(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.p(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Q(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.q(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.R()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.r(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.S(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.s()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.T(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.t()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.U(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.u()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.V(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.v()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.W(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.w()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.X(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.x()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Y(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.y(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Z(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.z(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aA(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aa()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aB(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ab()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aC(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.u()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ac(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aD(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ad(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aE(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ae(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.u()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aF(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.af()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aG(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ag()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aH(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ah(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				},
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aI(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()
				}
			});
		}
	}
}
namespace a
{
	internal sealed class I(RecordingArea Area, Action<RecordingArea> PickArea, Action Start, Action Cancel, bool IncludeCursor, bool HighlightCursor, Action<bool> SetHighlightCursor) : IEquatable<I>
	{
		[CompilerGenerated]
		private readonly RecordingArea m_A;

		[CompilerGenerated]
		private readonly Action<RecordingArea> m_A;

		[CompilerGenerated]
		private readonly Action m_A;

		[CompilerGenerated]
		private readonly Action a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly Action<bool> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(I);
			}
		}

		public RecordingArea Area
		{
			[CompilerGenerated]
			get
			{
				return this.Area;
			}
			[CompilerGenerated]
			init
			{
				this.Area = recordingArea;
			}
		}

		public Action<RecordingArea> PickArea
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public Action Start
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public Action Cancel
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = action;
			}
		}

		public bool IncludeCursor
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

		public bool HighlightCursor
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

		public Action<bool> SetHighlightCursor
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public I(RecordingArea Area, Action<RecordingArea> PickArea, Action Start, Action Cancel, bool IncludeCursor, bool HighlightCursor, Action<bool> SetHighlightCursor)
		{
			this.m_A = Area;
			this.m_A = PickArea;
			this.m_A = Start;
			this.a = Cancel;
			this.m_A = IncludeCursor;
			a = HighlightCursor;
			this.m_A = SetHighlightCursor;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aai());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaE());
			P_0.Append(Area.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaJ());
			P_0.Append(PickArea);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaj());
			P_0.Append(Start);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaK());
			P_0.Append(Cancel);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaF());
			P_0.Append(IncludeCursor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaI());
			P_0.Append(HighlightCursor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aak());
			P_0.Append(SetHighlightCursor);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(I? P_0, I? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(I? P_0, I? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<RecordingArea>.Default.GetHashCode(this.Area)) * -1521134295 + EqualityComparer<Action<RecordingArea>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<Action<bool>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as I);
		}

		[CompilerGenerated]
		public bool Equals(I? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<RecordingArea>.Default.Equals(this.Area, other.Area) && EqualityComparer<Action<RecordingArea>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Action>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Action>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(a, other.a))
				{
					return EqualityComparer<Action<bool>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public I A()
		{
			return new I(this);
		}

		[CompilerGenerated]
		private I(I original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out RecordingArea P_0, out Action<RecordingArea> P_1, out Action P_2, out Action P_3, out bool P_4, out bool P_5, out Action<bool> P_6)
		{
			P_0 = Area;
			P_1 = PickArea;
			P_2 = Start;
			P_3 = Cancel;
			P_4 = IncludeCursor;
			P_5 = HighlightCursor;
			P_6 = SetHighlightCursor;
		}
	}
	internal sealed class i : IAsyncDisposable
	{
		[CompilerGenerated]
		private sealed class A
		{
			public global::A.W A;

			public TaskCompletionSource<Int32Rect?> A;

			public Action<Int32Rect?> A;

			internal CaptureOverlayWindow A(global::A.Y P_0)
			{
				return new CaptureOverlayWindow(P_0, null, this.A, delegate(Int32Rect? result)
				{
					this.A.TrySetResult(result);
				});
			}

			internal void A(Int32Rect? P_0)
			{
				this.A.TrySetResult(P_0);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public global::a.K A;

			public global::a.i A;

			internal TimeSpan A()
			{
				return this.A.Elapsed;
			}

			internal void a()
			{
				this.A.c();
			}
		}

		public static readonly TimeSpan A = TimeSpan.FromSeconds(3L);

		private readonly global::A.w m_A = new global::A.w();

		private readonly ICompanionLog m_A;

		private readonly Func<h> m_A;

		private readonly Action<h> m_A;

		private readonly Action<string, string> m_A;

		private readonly Action<global::B.z> m_A;

		private RecordingPhase m_A;

		private bool m_A;

		private CancellationTokenSource? m_A;

		private global::a.K? m_A;

		private global::a.J? m_A;

		private H? m_A;

		private RecordingArea m_A;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action<string>? m_A;

		public RecordingPhase Phase => this.m_A;

		public bool IsBusy
		{
			get
			{
				if (this.m_A == RecordingPhase.None)
				{
					return this.m_A;
				}
				return true;
			}
		}

		public static string DefaultFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY());

		public event Action? Changed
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

		public event Action<string>? Saved
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_A;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_A;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public i(ICompanionLog log, Func<h> settings, Action<h> save, Action<string, string> notify, Action<global::B.z> publish)
		{
			this.m_A = log;
			this.m_A = settings;
			this.m_A = save;
			this.m_A = notify;
			this.m_A = publish;
			this.m_A.Pressed += A;
		}

		public bool A(bool P_0, global::A.z P_1)
		{
			if (!P_0)
			{
				this.m_A.A();
				return true;
			}
			bool num = this.m_A.A(P_1);
			if (!num)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaL());
			}
			return num;
		}

		public void A()
		{
			switch (this.m_A)
			{
			case RecordingPhase.None:
				a();
				break;
			case RecordingPhase.Setup:
				c();
				break;
			case RecordingPhase.Countdown:
				d();
				break;
			case RecordingPhase.Recording:
				E();
				break;
			}
		}

		public void a()
		{
			if (!IsBusy)
			{
				h h2 = this.m_A();
				this.m_A = h2.Area;
				this.m_A = new H(h2.Microphone, h2.MicrophoneDevice, h2.SystemAudio, h2.SpeakerDevice);
				this.m_A.Changed += OnAudioChanged;
				A(RecordingPhase.Setup);
			}
		}

		public void B()
		{
			if (this.m_A == RecordingPhase.Setup)
			{
				f();
				A(RecordingPhase.None);
			}
		}

		private void A(RecordingArea P_0)
		{
			if (this.m_A == RecordingPhase.Setup && P_0 != this.m_A)
			{
				this.m_A = P_0;
				C();
				A((DateTimeOffset?)null);
			}
		}

		private void OnAudioChanged()
		{
			C();
			A((DateTimeOffset?)null);
		}

		public void b()
		{
			if (this.m_A == RecordingPhase.Setup)
			{
				A((DateTimeOffset?)null);
			}
		}

		private void A(bool P_0)
		{
			if (this.m_A == RecordingPhase.Setup)
			{
				Action<h> action = this.m_A;
				h obj = this.m_A().A();
				obj.HighlightCursor = P_0;
				action(obj);
				A((DateTimeOffset?)null);
			}
		}

		private void C()
		{
			H h2 = this.m_A;
			if (h2 != null)
			{
				h h3 = this.m_A();
				Action<h> action = this.m_A;
				h obj = h3.A();
				obj.Area = this.m_A;
				obj.Microphone = h2.MicWanted;
				obj.MicrophoneDevice = h2.Mic?.Id ?? h3.MicrophoneDevice;
				obj.SystemAudio = h2.SystemOn;
				obj.SpeakerDevice = h2.Speaker?.Id ?? h3.SpeakerDevice;
				action(obj);
			}
		}

		private async Task c()
		{
			if (this.m_A != RecordingPhase.Setup)
			{
				return;
			}
			h h2 = this.m_A();
			Int32Rect int32Rect2;
			if (this.m_A == RecordingArea.Region)
			{
				this.m_A = true;
				A(RecordingPhase.None);
				try
				{
					Int32Rect? int32Rect = await F();
					if (!int32Rect.HasValue)
					{
						f();
						return;
					}
					Int32Rect valueOrDefault = int32Rect.GetValueOrDefault();
					int32Rect2 = valueOrDefault;
				}
				finally
				{
					this.m_A = false;
					this.m_A?.Invoke();
				}
			}
			else
			{
				int32Rect2 = new Int32Rect(0, 0, global::A.X.A(0), global::A.X.A(1));
			}
			if ((int32Rect2.Width & -2) < 16 || (int32Rect2.Height & -2) < 16)
			{
				f();
				A(RecordingPhase.None);
				this.m_A(global::a.A.Rec_FailedTitle, global::a.A.Rec_TooSmall);
				return;
			}
			if (this.m_A == RecordingArea.Region)
			{
				(this.m_A = new global::a.J(int32Rect2)).AreaChanged += delegate(Int32Rect P_0)
				{
					this.m_A?.A(P_0);
				};
			}
			if (!(await e()))
			{
				f();
				return;
			}
			global::a.K k2 = new global::a.K(new global::a.j(this.m_A?.Area ?? int32Rect2, h2.FramesPerSecond, h2.IncludeCursor, h2.Folder, this.m_A, h2.HighlightCursor));
			try
			{
				await k2.A();
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException || ex is Win32Exception || ex is COMException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLn(), ex);
				await k2.DisposeAsync();
				f();
				A(RecordingPhase.None);
				this.m_A(global::a.A.Rec_FailedTitle, global::a.A.Rec_StartFailed);
				return;
			}
			this.m_A = k2;
			global::a.J j2 = this.m_A;
			if (j2 != null)
			{
				k2.A(j2.Area);
			}
			A(RecordingPhase.Recording);
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLO());
			A(k2);
		}

		public void D()
		{
			if (this.m_A != RecordingPhase.Recording)
			{
				return;
			}
			global::a.K k2 = this.m_A;
			if (k2 != null)
			{
				if (k2.IsPaused)
				{
					k2.B();
				}
				else
				{
					k2.a();
				}
				A((DateTimeOffset?)null);
			}
		}

		public void d()
		{
			this.m_A?.Cancel();
		}

		public async Task E()
		{
			if (this.m_A != RecordingPhase.Recording)
			{
				return;
			}
			global::a.K k2 = this.m_A;
			if (k2 == null)
			{
				return;
			}
			this.m_A = null;
			H h2 = G();
			A(RecordingPhase.None);
			try
			{
				string text = await k2.b();
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLo());
				this.m_A(global::a.A.Rec_SavedTitle, Path.GetFileName(text));
				this.m_A?.Invoke(text);
				A(text);
			}
			catch (Exception ex) when (((ex is IOException || ex is InvalidOperationException || ex is TimeoutException || ex is COMException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLP(), ex);
				this.m_A(global::a.A.Rec_FailedTitle, global::a.A.Rec_StopFailed);
			}
			finally
			{
				await k2.DisposeAsync();
				h2?.Dispose();
			}
		}

		private void A(string P_0)
		{
			try
			{
				Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dc(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dD() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx())
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aal(), ex);
			}
		}

		public async ValueTask DisposeAsync()
		{
			B();
			d();
			if (this.m_A == RecordingPhase.Recording)
			{
				await E();
			}
			this.m_A.Dispose();
		}

		private async Task<bool> e()
		{
			CancellationTokenSource cancellationTokenSource = (this.m_A = new CancellationTokenSource());
			A(RecordingPhase.Countdown, DateTimeOffset.UtcNow + global::a.i.A);
			try
			{
				await Task.Delay(global::a.i.A, cancellationTokenSource.Token);
				return true;
			}
			catch (OperationCanceledException)
			{
				A(RecordingPhase.None);
				return false;
			}
			finally
			{
				this.m_A = null;
				cancellationTokenSource.Dispose();
			}
		}

		private async Task A(global::a.K P_0)
		{
			try
			{
				await P_0.Completion;
			}
			catch (Exception ex) when (((ex is IOException || ex is InvalidOperationException || ex is COMException) ? 1 : 0) != 0)
			{
				if (this.m_A == P_0)
				{
					this.m_A = null;
					H h2 = G();
					A(RecordingPhase.None);
					this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLp(), ex);
					this.m_A(global::a.A.Rec_FailedTitle, global::a.A.Rec_StopFailed);
					await P_0.DisposeAsync();
					h2?.Dispose();
				}
			}
		}

		private Task<Int32Rect?> F()
		{
			TaskCompletionSource<Int32Rect?> A = new TaskCompletionSource<Int32Rect?>();
			IReadOnlyList<global::A.Y> readOnlyList;
			try
			{
				readOnlyList = global::A.Z.A();
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException || ex is ArgumentException || ex is OutOfMemoryException || ex is ExternalException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaM(), ex);
				this.m_A(global::a.A.Rec_FailedTitle, global::a.A.Shot_CaptureFailed);
				A.SetResult(null);
				return A.Task;
			}
			global::A.W A2 = new global::A.W();
			CaptureOverlayWindow.A(readOnlyList, (global::A.Y P_0) => new CaptureOverlayWindow(P_0, null, A2, delegate(Int32Rect? result)
			{
				A.TrySetResult(result);
			}));
			return A.Task;
		}

		private void f()
		{
			G()?.Dispose();
		}

		private H? G()
		{
			H h2 = this.m_A;
			if (h2 != null)
			{
				h2.Changed -= OnAudioChanged;
				this.m_A = null;
			}
			return h2;
		}

		private void A(RecordingPhase P_0, DateTimeOffset? P_1 = null)
		{
			this.m_A = P_0;
			if (P_0 == RecordingPhase.None)
			{
				this.m_A?.A();
				this.m_A = null;
			}
			A(P_1);
			this.m_A?.Invoke();
		}

		private void A(DateTimeOffset? P_0 = null)
		{
			global::a.K A = this.m_A;
			h h2 = this.m_A();
			Action<global::B.z> action = this.m_A;
			RecordingPhase phase = this.m_A;
			DateTimeOffset countdownEnds = P_0 ?? DateTimeOffset.MinValue;
			Func<TimeSpan> elapsed = ((A == null) ? null : ((Func<TimeSpan>)(() => A.Elapsed)));
			bool paused = A?.IsPaused ?? false;
			RecordingPhase recordingPhase = this.m_A;
			bool flag = ((recordingPhase == RecordingPhase.Setup || recordingPhase == RecordingPhase.Recording) ? true : false);
			action(new global::B.z(phase, countdownEnds, global::a.i.A, elapsed, paused, flag ? this.m_A : null, (this.m_A == RecordingPhase.Setup) ? new I(this.m_A, this.A, delegate
			{
				c();
			}, B, h2.IncludeCursor, h2.HighlightCursor, this.A) : null));
		}

		[CompilerGenerated]
		private void A(Int32Rect P_0)
		{
			this.m_A?.A(P_0);
		}
	}
}

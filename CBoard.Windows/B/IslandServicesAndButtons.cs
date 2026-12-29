using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Island;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Share;
using a;
using b;
using c;

namespace B
{
	internal sealed class U : IAsyncDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<AgentSession, bool> A;

			public static Func<AgentSession, string> A;

			public static Func<L, string> A;

			public static Func<string, string> A;

			public static Func<string, string> a;

			public static Func<string, string> B;

			internal bool A(AgentSession P_0)
			{
				return !f(P_0.Agent);
			}

			internal string a(AgentSession P_0)
			{
				return P_0.Id;
			}

			internal string A(L P_0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afr());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Percent);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Connected ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqX());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}

			internal string A(string P_0)
			{
				return global::A.o.A(global::A.o.A(), P_0);
			}

			internal string a(string P_0)
			{
				return global::A.o.A(global::A.o.A(), P_0);
			}

			internal string B(string P_0)
			{
				return global::A.o.A(global::A.o.A(), P_0);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public global::C.x A;

			internal void A(global::C.w P_0)
			{
				P_0.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			internal void A(global::C.w P_0)
			{
				P_0.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public Action<global::C.w> A;

			public U A;

			public Action A;

			internal void A(Task P_0)
			{
				try
				{
					this.A(this.A.m_A);
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
				{
					this.A.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLm(), ex);
					this.A.m_A.BeginInvoke((Action)delegate
					{
						this.A.m_A?.R();
					});
				}
			}

			internal void A()
			{
				this.A.m_A?.R();
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public LanFileOffer A;

			public U A;

			internal void A()
			{
				this.A.m_A?.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public LanFileOffer A;

			public U A;

			internal void A()
			{
				this.A.m_A?.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public string A;

			public U A;

			internal void A()
			{
				this.A.m_A?.V(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public LanFileOffer A;

			public U A;

			internal void A()
			{
				this.A.m_A?.A(this.A);
			}
		}

		private readonly IReadOnlyDictionary<string, AgentHookInstaller> m_A;

		private readonly ICompanionLog m_A;

		private readonly global::b.l m_A;

		private readonly Dispatcher m_A;

		private readonly AgentSessionTracker m_A = new AgentSessionTracker(TimeProvider.System);

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action<string>? m_A;

		private readonly DispatcherTimer m_A;

		private readonly DispatcherTimer m_a;

		private readonly HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal);

		private IslandPipeServer? m_A;

		private AntigravityInteractionWatcher? m_A;

		private readonly global::C.y m_A = new global::C.y();

		private readonly global::C.w m_A;

		private Task m_A = Task.CompletedTask;

		private global::B.H? m_A;

		private O? m_A;

		private readonly l m_A = new l();

		private bool m_A = true;

		private HashSet<string> m_a = new HashSet<string>(StringComparer.Ordinal);

		private IReadOnlyList<L> m_A = Array.Empty<L>();

		private LanFileService? m_A;

		private InboxWatcher? m_A;

		private bool m_a = true;

		private string? m_A;

		private global::C.Z? m_A;

		private global::c.D? m_A;

		private bool m_B = true;

		private IslandWindow? m_A;

		[CompilerGenerated]
		private Action<string>? m_a;

		[CompilerGenerated]
		private Action<string>? m_B;

		private global::C.S? m_A;

		private global::C.s? m_A;

		[CompilerGenerated]
		private Action<string, string>? m_A;

		[CompilerGenerated]
		private Action<string>? m_b;

		[CompilerGenerated]
		private Action? m_a;

		[CompilerGenerated]
		private Action? m_B;

		[CompilerGenerated]
		private Action? m_b;

		[CompilerGenerated]
		private Action<bool>? m_A;

		[CompilerGenerated]
		private Action? m_C;

		[CompilerGenerated]
		private Action<string, string>? m_a;

		[CompilerGenerated]
		private Action<string>? m_C;

		[CompilerGenerated]
		private Action<string, bool?>? m_A;

		[CompilerGenerated]
		private Action? m_c;

		[CompilerGenerated]
		private Action<BitmapSource, Action<BitmapSource>>? m_A;

		private bool m_b;

		private bool m_C = true;

		private bool m_c;

		private string m_a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR();

		private string m_B = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();

		private string m_b = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afL();

		private BitmapSource? m_A;

		[CompilerGenerated]
		private Action<BitmapSource>? m_A;

		private Uri? m_A;

		private bool m_D;

		private string? m_C;

		[CompilerGenerated]
		private Action<string>? m_c;

		private double m_A = IslandWindow.E(85);

		private bool m_d = true;

		private bool m_E = true;

		private bool m_e = true;

		private bool m_F = true;

		private z m_A;

		private string? m_c;

		private int? m_A;

		private readonly global::B.d m_A;

		private readonly global::c.G m_A;

		[CompilerGenerated]
		private readonly global::C.R m_A;

		[CompilerGenerated]
		private Action<string>? m_D;

		[CompilerGenerated]
		private Action<string, string>? m_B;

		[CompilerGenerated]
		private Action<string>? m_d;

		[CompilerGenerated]
		private Action? m_D;

		private ShareClient? m_A;

		[CompilerGenerated]
		private Action? m_d;

		[CompilerGenerated]
		private Action? m_E;

		[CompilerGenerated]
		private Func<string?, IReadOnlyList<string>?, bool, bool>? m_A;

		[CompilerGenerated]
		private Action? m_e;

		[CompilerGenerated]
		private Action? m_F;

		[CompilerGenerated]
		private Action? m_f;

		[CompilerGenerated]
		private Action? m_G;

		[CompilerGenerated]
		private Action? m_g;

		[CompilerGenerated]
		private Action? m_H;

		[CompilerGenerated]
		private Action? m_h;

		private bool m_f;

		private (string? Screenshot, string? Record) m_A;

		private bool m_G = true;

		private bool m_g;

		private bool m_H = true;

		private bool m_h;

		[CompilerGenerated]
		private readonly M m_A;

		[CompilerGenerated]
		private Action? m_I;

		private const uint m_A = 3u;

		internal AgentSessionTracker AgentTracker => this.m_A;

		internal bool AgentsEnabled => this.m_A.Count > 0;

		public global::C.s? Photos
		{
			get
			{
				return this.m_A;
			}
			set
			{
				this.m_A = photos;
				IslandWindow islandWindow = this.m_A;
				if (islandWindow != null)
				{
					islandWindow.Photos = photos;
				}
			}
		}

		public bool CaptureSignedIn => this.m_A?.CaptureSignedIn ?? true;

		public Action<BitmapSource, Action<BitmapSource>>? PictureEditor
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = value;
			}
		}

		internal IslandWindow? Window => this.m_A;

		public global::C.R Garden
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public bool IsMusicRunning => this.m_A != null;

		public bool IsOpen => this.m_A?.IsOpen ?? false;

		public bool IsClipboardRunning => this.m_A != null;

		public M Batteries
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public event Action? AgentsChanged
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

		public event Action<string>? PhoneAgentStopRequested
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

		public event Action<string>? GardenVisitRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_a;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_a;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string>? NudgeRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_B;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_B;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string, string>? StickerSendRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string, string> action = this.m_A;
				Action<string, string> action2;
				do
				{
					action2 = action;
					Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, string> action = this.m_A;
				Action<string, string> action2;
				do
				{
					action2 = action;
					Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string>? StatusRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_b;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_b;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? FriendsSettingsRequested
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

		public event Action? AccountRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_B;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_B;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? InviteRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<bool>? FriendsWatched
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.m_A;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.m_A;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? StatusesSeen
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string, string>? FriendFileSendRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string, string> action = this.m_a;
				Action<string, string> action2;
				do
				{
					action2 = action;
					Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, string> action = this.m_a;
				Action<string, string> action2;
				do
				{
					action2 = action;
					Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string>? PhoneFileSendRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_C;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_C;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string, bool?>? RemoteApprovalAnswered
		{
			[CompilerGenerated]
			add
			{
				Action<string, bool?> action = this.m_A;
				Action<string, bool?> action2;
				do
				{
					action2 = action;
					Action<string, bool?> value2 = (Action<string, bool?>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, bool?> action = this.m_A;
				Action<string, bool?> action2;
				do
				{
					action2 = action;
					Action<string, bool?> value2 = (Action<string, bool?>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? RemoteSettingsRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_c;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_c;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<BitmapSource>? ArtworkChanged
		{
			[CompilerGenerated]
			add
			{
				Action<BitmapSource> action = this.m_A;
				Action<BitmapSource> action2;
				do
				{
					action2 = action;
					Action<BitmapSource> value2 = (Action<BitmapSource>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<BitmapSource> action = this.m_A;
				Action<BitmapSource> action2;
				do
				{
					action2 = action;
					Action<BitmapSource> value2 = (Action<BitmapSource>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string>? ScreenChosen
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_c;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_c;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string>? FolderCreateRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_D;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_D;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string, string>? FolderRenameRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string, string> action = this.m_B;
				Action<string, string> action2;
				do
				{
					action2 = action;
					Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, string> action = this.m_B;
				Action<string, string> action2;
				do
				{
					action2 = action;
					Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string>? FolderDeleteRequested
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_d;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_d;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? PremiumRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_D;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_D;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? ScreenshotRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_d;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_d;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? SettingsRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_E;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_E, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_E;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_E, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Func<string?, IReadOnlyList<string>?, bool, bool>? ToolsRequested
		{
			[CompilerGenerated]
			add
			{
				Func<string, IReadOnlyList<string>, bool, bool> func = this.m_A;
				Func<string, IReadOnlyList<string>, bool, bool> func2;
				do
				{
					func2 = func;
					Func<string, IReadOnlyList<string>, bool, bool> value2 = (Func<string, IReadOnlyList<string>, bool, bool>)Delegate.Combine(func2, value);
					func = Interlocked.CompareExchange(ref this.m_A, value2, func2);
				}
				while ((object)func != func2);
			}
			[CompilerGenerated]
			remove
			{
				Func<string, IReadOnlyList<string>, bool, bool> func = this.m_A;
				Func<string, IReadOnlyList<string>, bool, bool> func2;
				do
				{
					func2 = func;
					Func<string, IReadOnlyList<string>, bool, bool> value2 = (Func<string, IReadOnlyList<string>, bool, bool>)Delegate.Remove(func2, value);
					func = Interlocked.CompareExchange(ref this.m_A, value2, func2);
				}
				while ((object)func != func2);
			}
		}

		public event Action? ToolsWindowRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_e;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_e, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_e;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_e, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? RecordRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_F;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_F, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_F;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_F, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? RecordingStopRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_f;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_f, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_f;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_f, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? RecordingPauseToggled
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_G;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_G, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_G;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_G, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? CountdownCancelled
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_g;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_g, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_g;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_g, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? UpdateRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_H;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_H, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_H;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_H, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? UpdateDismissed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_h;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_h, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_h;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_h, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? BatterySettingsRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_I;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_I, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_I;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_I, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public void A(PendingPermission P_0, string P_1, string P_2, PermissionReply P_3)
		{
			this.m_A?.A(P_0, P_1, P_2, P_3);
		}

		public void A(ToastKind P_0, string P_1, string? detail)
		{
			this.m_A?.A(P_0, P_1, detail);
		}

		public void A(bool P_0)
		{
			this.m_A?.e(P_0);
		}

		public void A(global::b.M P_0, string P_1, string P_2, int P_3 = 1)
		{
			this.m_A?.A(P_0, P_1, P_2, P_3);
		}

		public void A(global::b.M P_0, string P_1)
		{
			this.m_A?.A(P_0, P_1);
		}

		public void A(GardenVisit P_0)
		{
			this.m_A?.A(P_0);
		}

		public void OnNudgeAnswer(FriendsMessage message)
		{
			this.m_A?.OnNudgeAnswer(message);
		}

		public void OnComments(FriendsMessage message)
		{
			this.m_A?.OnComments(message);
		}

		public void a(bool P_0)
		{
			this.m_A?.M(P_0);
		}

		public void A(string P_0)
		{
			this.m_A?.r(P_0);
		}

		public void A(global::C.S? P_0)
		{
			this.m_A = P_0;
			this.m_A?.A(P_0);
		}

		public void OnPhotoCode(PhotoCodeProgress progress)
		{
			this.m_A?.OnPhotoCode(progress);
		}

		public void OnFriendsAnswer(FriendsMessage message)
		{
			this.m_A?.OnFriendsAnswer(message);
		}

		public void A(RemoteApproval P_0)
		{
			this.m_A?.A(P_0);
		}

		public void A(string P_0, bool P_1, string P_2)
		{
			this.m_A?.A(P_0, P_1, P_2);
		}

		public void A(global::a.c P_0)
		{
			this.m_A?.A(P_0);
		}

		public void A(global::a.D P_0)
		{
			this.m_A?.A(P_0);
		}

		public void a(string? P_0)
		{
			this.m_A = P_0;
			LanFileService lanFileService = this.m_A;
			if (lanFileService != null)
			{
				lanFileService.Avatar = P_0;
			}
		}

		public void A(LanFileOffer P_0)
		{
			this.m_A?.A(P_0);
		}

		public IReadOnlyList<global::A.v> A()
		{
			return this.m_A?.h() ?? Array.Empty<global::A.v>();
		}

		public void A(string P_0, IReadOnlyList<global::A.v> P_1)
		{
			IslandWindow islandWindow = this.m_A;
			if (islandWindow != null)
			{
				islandWindow.A(P_0, P_1);
			}
			else
			{
				IslandWindow.c(P_0);
			}
		}

		public bool B(string P_0)
		{
			IslandWindow? islandWindow = this.m_A;
			if (islandWindow != null && islandWindow.u(P_0))
			{
				return true;
			}
			IslandWindow.c(P_0);
			return false;
		}

		public void b(string? P_0)
		{
			this.m_C = P_0;
			if (this.m_A != null)
			{
				this.m_A.ScreenName = P_0;
			}
		}

		public int C(string P_0)
		{
			return this.m_A.a(P_0) + this.m_A.B(P_0);
		}

		public U(IReadOnlyDictionary<string, AgentHookInstaller> installers, global::C.w bundles, global::B.d notes, global::c.G bookmarks, global::C.R garden, ICompanionLog log, Dispatcher dispatcher)
		{
			this.m_A = garden;
			garden.A();
			this.m_A = installers;
			this.m_A = bundles;
			this.m_A = notes;
			notes.A();
			this.m_A = bookmarks;
			bookmarks.A();
			this.m_A = log;
			this.m_A.SavedChanged += delegate(global::C.x P_0)
			{
				A(delegate(global::C.w w2)
				{
					w2.A(P_0);
				});
			};
			this.m_A.SavedRemoved += delegate(string P_0)
			{
				A(delegate(global::C.w w2)
				{
					w2.A(P_0);
				});
			};
			this.m_A = new global::b.l(log);
			this.m_A = dispatcher;
			this.m_A = new M(dispatcher, log);
			Batteries.Changed += OnBatteriesChanged;
			this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(400L), DispatcherPriority.Background, delegate
			{
				I();
			}, dispatcher);
			this.m_a = new DispatcherTimer(TimeSpan.FromMinutes(1L), DispatcherPriority.Background, delegate
			{
				this.m_A.PruneNow();
			}, dispatcher);
			this.m_A.Changed += delegate
			{
				this.m_A.BeginInvoke((Action)delegate
				{
					I();
					this.m_A?.A(this.m_A.Snapshot);
					this.m_A?.Invoke();
				});
			};
		}

		public void c(string P_0)
		{
			this.m_A?.E(P_0);
		}

		public void A(ShareClient? P_0)
		{
			this.m_A = P_0;
			if (this.m_A != null)
			{
				this.m_A.Share = P_0;
			}
		}

		public void a()
		{
			this.m_A?.Cz();
		}

		public void A(string? P_0, int? P_1 = null, bool P_2 = false)
		{
			this.m_c = P_0;
			this.m_A = P_1;
			this.m_f = P_2;
			this.m_A?.A(P_0, P_1, P_2);
		}

		public bool B()
		{
			if (this.m_b && this.m_A != null)
			{
				return this.m_A.aC();
			}
			return false;
		}

		public void B(bool P_0)
		{
			this.m_F = P_0;
			if (this.m_A != null)
			{
				this.m_A.RecordButtonEnabled = P_0;
			}
		}

		public void A(z P_0)
		{
			this.m_A = P_0;
			H();
			this.m_A?.A(P_0);
		}

		public void A(IEnumerable<global::C.X> P_0)
		{
			List<global::C.X> list = P_0.ToList();
			this.m_A.A(list);
			this.m_A.A(list);
		}

		public void b(bool P_0)
		{
			this.m_e = P_0;
			if (this.m_A != null)
			{
				this.m_A.ScreenshotButtonEnabled = P_0;
			}
		}

		public void A(string? P_0, string? P_1)
		{
			this.m_A = (Screenshot: P_0, Record: P_1);
			this.m_A?.b(P_0, P_1);
		}

		public void C(bool P_0)
		{
			this.m_G = P_0;
			if (this.m_A != null)
			{
				this.m_A.StripLyricsEnabled = P_0;
			}
		}

		public void c(bool P_0)
		{
			this.m_D = P_0;
			if (this.m_A != null)
			{
				this.m_A.Notch = P_0;
			}
			J();
		}

		public void A(int P_0)
		{
			this.m_A = IslandWindow.E(P_0);
			if (this.m_A != null)
			{
				this.m_A.Scale = this.m_A;
			}
		}

		public void b()
		{
			this.m_A?.aM();
		}

		public void C()
		{
			this.m_A?.am();
		}

		public void A(bool P_0, Uri? P_1)
		{
			this.m_c = P_0;
			this.m_A = P_1;
			if (this.m_A != null)
			{
				this.m_A.ShareOrigin = P_1;
				this.m_A.IncenseEnabled = P_0;
			}
		}

		public void D(bool P_0)
		{
			this.m_C = P_0;
			if (this.m_A != null)
			{
				this.m_A.PetEnabled = P_0;
			}
		}

		public void d(bool P_0)
		{
			this.m_g = P_0;
			if (this.m_A != null)
			{
				this.m_A.YieldEnabled = P_0;
			}
		}

		public void E(bool P_0)
		{
			this.m_H = P_0;
			if (this.m_A != null)
			{
				this.m_A.TopBarEnabled = P_0;
			}
			J();
		}

		public void e(bool P_0)
		{
			this.m_h = P_0;
			if (this.m_A != null)
			{
				this.m_A.ShowInCapture = P_0;
			}
		}

		public void F(bool P_0)
		{
			this.m_d = P_0;
			if (this.m_A != null)
			{
				this.m_A.PetRoamEnabled = P_0;
			}
		}

		public void D(string P_0)
		{
			this.m_a = P_0;
			if (this.m_A != null)
			{
				this.m_A.MusicTheme = P_0;
			}
		}

		public void d(string P_0)
		{
			this.m_b = P_0;
			if (this.m_A != null)
			{
				this.m_A.MusicColorSource = P_0;
			}
		}

		public void E(string P_0)
		{
			this.m_B = P_0;
			if (this.m_A != null)
			{
				this.m_A.Skin = P_0;
			}
		}

		public void f(bool P_0)
		{
			this.m_E = P_0;
			if (this.m_A != null)
			{
				this.m_A.PetMusicEnabled = P_0;
			}
		}

		public void G(bool P_0)
		{
			this.m_a = P_0;
			LanFileService lanFileService = this.m_A;
			if (lanFileService != null)
			{
				lanFileService.Receiving = P_0;
			}
		}

		public void g(bool P_0)
		{
			this.m_B = P_0;
			c();
		}

		private void c()
		{
			if (this.m_B)
			{
				global::C.Z z2 = this.m_A;
				if (z2 != null)
				{
					if (this.m_A == null)
					{
						this.m_A = new global::c.D(this.m_A, z2, this.m_A);
					}
					return;
				}
			}
			global::c.D d2 = this.m_A;
			if (d2 != null)
			{
				this.m_A = null;
				d2.Dispose();
			}
		}

		public void D()
		{
			if (!IsClipboardRunning)
			{
				global::C.Z z2 = new global::C.Z(this.m_A, this.m_A, this.m_A, TimeProvider.System);
				z2.A();
				if (z2.IsRunning)
				{
					this.m_A = z2;
					c();
					global::c.B.A(TimeProvider.System, true);
					H();
					this.m_A?.A(this.m_A, z2);
					A(z2);
				}
			}
		}

		private async Task A(global::C.Z P_0)
		{
			IReadOnlyList<global::C.x> readOnlyList;
			try
			{
				readOnlyList = await this.m_A.ContinueWith((Task _) => this.m_A.A(), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).ConfigureAwait(continueOnCapturedContext: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLM(), ex);
				return;
			}
			if (this.m_A == P_0)
			{
				this.m_A.A(readOnlyList);
			}
		}

		private void A(Action<global::C.w> P_0)
		{
			this.m_A = this.m_A.ContinueWith(delegate
			{
				try
				{
					P_0(this.m_A);
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLm(), ex);
					this.m_A.BeginInvoke((Action)delegate
					{
						this.m_A?.R();
					});
				}
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
		}

		public void d()
		{
			global::C.Z z2 = this.m_A;
			if (z2 != null)
			{
				this.m_A = null;
				c();
				this.m_A?.I();
				z2.Dispose();
				this.m_A.B();
				global::c.B.A(TimeProvider.System, true);
				H();
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afl());
			}
		}

		public bool e(string P_0)
		{
			return this.m_A.Contains(P_0);
		}

		public static IReadOnlyDictionary<string, AgentHookInstaller> E()
		{
			string hookExecutable = Path.Combine(AppContext.BaseDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afM());
			return new Dictionary<string, AgentHookInstaller>
			{
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm()] = new AgentHookInstaller(HookTarget.Claude(), hookExecutable, TimeProvider.System),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()] = new AgentHookInstaller(HookTarget.Codex(), hookExecutable, TimeProvider.System),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()] = new AgentHookInstaller(HookTarget.Antigravity(), hookExecutable, TimeProvider.System)
			};
		}

		public string? F(string P_0)
		{
			if (this.m_A.Contains(P_0))
			{
				return null;
			}
			AgentHookInstaller agentHookInstaller = this.m_A[P_0];
			try
			{
				if (agentHookInstaller.GetState() != HookInstallState.Installed)
				{
					agentHookInstaller.Install();
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afn());
				}
			}
			catch (HookInstallException exception)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afO(), exception);
				return global::a.A.A(global::a.A.Island_Error_SettingsUnreadable, agentHookInstaller.Target.SettingsPath);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afo(), ex);
				return global::a.A.Island_Error_Generic;
			}
			if (this.m_A == null)
			{
				IslandPipeServer islandPipeServer = new IslandPipeServer(IslandProtocol.PipeName(), this.m_A, this.m_A);
				try
				{
					islandPipeServer.Start();
				}
				catch (IOException exception2)
				{
					this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afP(), exception2);
					return global::a.A.Island_Error_PipeInUse;
				}
				this.m_A = islandPipeServer;
			}
			this.m_A.Add(P_0);
			if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
			{
				this.m_A = new AntigravityInteractionWatcher(this.m_A, new AntigravityFileLabels(global::a.A.Island_Antigravity_OutsideWorkspace, global::a.A.Island_Antigravity_Gitignored, global::a.A.Island_Antigravity_Directory, global::a.A.Island_Antigravity_File), this.m_A);
				this.m_A.Start();
			}
			this.m_A?.Invoke();
			this.m_a.Start();
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afp());
			H();
			return null;
		}

		public async Task<string?> A(string P_0, bool P_1)
		{
			this.m_A.Remove(P_0);
			if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
			{
				await G().ConfigureAwait(continueOnCapturedContext: true);
			}
			if (this.m_A.Count == 0)
			{
				await g().ConfigureAwait(continueOnCapturedContext: true);
			}
			H();
			this.m_A?.Invoke();
			if (!P_1)
			{
				return null;
			}
			AgentHookInstaller agentHookInstaller = this.m_A[P_0];
			try
			{
				agentHookInstaller.Uninstall();
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqx());
				return null;
			}
			catch (HookInstallException exception)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afO(), exception);
				return global::a.A.A(global::a.A.Island_Error_SettingsUnreadable, agentHookInstaller.Target.SettingsPath);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afN() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqY(), ex);
				return global::a.A.Island_Error_Generic;
			}
		}

		public async Task e()
		{
			if (IsMusicRunning)
			{
				return;
			}
			global::B.H h2 = new global::B.H(this.m_A, this.m_A);
			h2.Changed += delegate(global::B.g? P_0)
			{
				this.m_A?.a(P_0);
				BitmapSource bitmapSource = P_0?.Artwork;
				if (bitmapSource != null && bitmapSource != this.m_A)
				{
					this.m_A = bitmapSource;
					this.m_A?.Invoke(bitmapSource);
				}
			};
			this.m_A = h2;
			H();
			await h2.A().ConfigureAwait(continueOnCapturedContext: true);
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLV());
		}

		public Task F()
		{
			return this.m_A?.a() ?? Task.CompletedTask;
		}

		public async Task f()
		{
			global::B.H h2 = this.m_A;
			if (h2 != null)
			{
				this.m_A = null;
				await h2.DisposeAsync().ConfigureAwait(continueOnCapturedContext: true);
				this.m_A?.a((global::B.g?)null);
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLv());
			}
			H();
		}

		public async ValueTask DisposeAsync()
		{
			this.m_A.Clear();
			await G().ConfigureAwait(continueOnCapturedContext: true);
			await g().ConfigureAwait(continueOnCapturedContext: true);
			await f().ConfigureAwait(continueOnCapturedContext: true);
			d();
			try
			{
				await this.m_A.WaitAsync(TimeSpan.FromSeconds(5L)).ConfigureAwait(continueOnCapturedContext: true);
			}
			catch (TimeoutException exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLN(), exception);
			}
			this.m_A?.Dispose();
			this.m_A = null;
			Batteries.Dispose();
			LanFileService lanFileService = this.m_A;
			if (lanFileService != null)
			{
				this.m_A = null;
				await lanFileService.DisposeAsync().ConfigureAwait(continueOnCapturedContext: true);
			}
			InboxWatcher inboxWatcher = this.m_A;
			if (inboxWatcher != null)
			{
				this.m_A = null;
				await inboxWatcher.DisposeAsync().ConfigureAwait(continueOnCapturedContext: true);
			}
			this.m_A?.Close();
			this.m_A = null;
		}

		private async Task G()
		{
			AntigravityInteractionWatcher antigravityInteractionWatcher = this.m_A;
			if (antigravityInteractionWatcher != null)
			{
				this.m_A = null;
				await antigravityInteractionWatcher.DisposeAsync().ConfigureAwait(continueOnCapturedContext: true);
			}
		}

		private async Task g()
		{
			this.m_A.Stop();
			this.m_a.Stop();
			this.m_A.ReleaseAll();
			IslandPipeServer islandPipeServer = this.m_A;
			if (islandPipeServer != null)
			{
				this.m_A = null;
				await islandPipeServer.DisposeAsync().ConfigureAwait(continueOnCapturedContext: true);
				this.m_A?.A(IslandSnapshot.Empty);
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLW());
			}
		}

		private void H()
		{
			if (!this.m_b)
			{
				if (this.m_A == null)
				{
					this.m_A = k();
				}
				i();
				j();
				this.m_A.A(this.m_A);
				this.m_A.A(this.m_A);
				this.m_A.A(Garden);
				global::C.Z z2 = this.m_A;
				if (z2 != null)
				{
					this.m_A.A(this.m_A, z2);
				}
				this.m_A.A(this.m_A.Snapshot);
				this.m_A.a(this.m_A?.Current);
				this.m_A.A(this.m_A);
				this.m_A.A(this.m_c, this.m_A, this.m_f);
				this.m_A.ca();
				this.m_b = true;
			}
		}

		public void h()
		{
			H();
		}

		internal static bool f(string P_0)
		{
			if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm()))
			{
				if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()))
				{
					if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
					{
						return false;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		private void I()
		{
			IslandSnapshot snapshot = this.m_A.Snapshot;
			if (snapshot.Pending.Count == 0)
			{
				this.m_A.Stop();
				return;
			}
			this.m_A.Start();
			HashSet<string> hashSet = (from P_0 in snapshot.Sessions
				where !f(P_0.Agent)
				select P_0.Id).ToHashSet();
			long num = ((IntPtr)A(L(), 3u)).ToInt64();
			foreach (PendingPermission item in snapshot.Pending)
			{
				if (item.HostWindow != 0L && !hashSet.Contains(item.SessionId) && ((IntPtr)A(new IntPtr(item.HostWindow), 3u)).ToInt64() == num)
				{
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afQ());
					this.m_A.Resolve(item.RequestId, PermissionDecision.AskInAgent);
				}
			}
		}

		private void i()
		{
			if (this.m_A == null)
			{
				O o2 = new O(this.m_A, this.m_A);
				o2.Changed += delegate(N P_0)
				{
					this.m_A?.A(P_0);
				};
				this.m_A = o2;
				o2.A();
				Batteries.A();
			}
		}

		public void A(bool P_0, IEnumerable<string> P_1)
		{
			this.m_A = P_0;
			this.m_a = new HashSet<string>(P_1, StringComparer.Ordinal);
			J();
		}

		private void OnBatteriesChanged()
		{
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afq() + string.Join(' ', Batteries.Devices.Select(delegate(L P_0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afr());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Percent);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Connected ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqX());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			})));
			J();
		}

		private void J()
		{
			IReadOnlyList<L> readOnlyList = ((this.m_A && IslandWindow.a(this.m_D, this.m_H)) ? Batteries.Devices.Where((L P_0) => P_0.Connected && !this.m_a.Contains(P_0.Id)).ToList() : new List<L>());
			if (!readOnlyList.SequenceEqual(this.m_A))
			{
				this.m_A = readOnlyList;
				this.m_A?.A(readOnlyList);
			}
			foreach (L item in this.m_A.A(readOnlyList))
			{
				ICompanionLog companionLog = this.m_A;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afR());
				defaultInterpolatedStringHandler.AppendFormatted(item.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afr());
				defaultInterpolatedStringHandler.AppendFormatted(item.Percent);
				companionLog.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				this.m_A?.A(item);
			}
		}

		private void j()
		{
			if (this.m_A != null)
			{
				return;
			}
			IslandWindow islandWindow = this.m_A;
			if (islandWindow == null)
			{
				return;
			}
			LanFileService lanFileService = new LanFileService(Environment.MachineName, (string P_0) => global::A.o.A(global::A.o.A(), P_0), this.m_A)
			{
				Receiving = this.m_a,
				Avatar = this.m_A
			};
			lanFileService.PeersChanged += delegate
			{
				this.m_A.BeginInvoke((Action)delegate
				{
					this.m_A?.Bo();
				});
			};
			lanFileService.OfferReceived += delegate(LanFileOffer P_0)
			{
				this.m_A.BeginInvoke((Action)delegate
				{
					this.m_A?.A(P_0);
				});
			};
			try
			{
				lanFileService.Start();
			}
			catch (Exception ex) when (((ex is SocketException || ex is CryptographicException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afS(), ex);
				lanFileService.DisposeAsync();
				return;
			}
			this.m_A = lanFileService;
			islandWindow.LanFiles = lanFileService;
		}

		private async Task<Inbox> K()
		{
			InboxWatcher inboxWatcher = this.m_A;
			if (inboxWatcher != null && inboxWatcher.Inbox.ExpiresAt - DateTimeOffset.UtcNow > TimeSpan.FromMinutes(1L))
			{
				return inboxWatcher.Inbox;
			}
			ShareClient shareClient = this.m_A ?? throw new ShareException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apT());
			Inbox inbox = await shareClient.OpenInboxAsync(Environment.MachineName, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: true);
			InboxWatcher inboxWatcher2 = new InboxWatcher(shareClient, inbox, (string P_0) => global::A.o.A(global::A.o.A(), P_0), global::a.A.Inbox_SomeDevice, this.m_A);
			inboxWatcher2.OfferReceived += delegate(LanFileOffer P_0)
			{
				this.m_A.BeginInvoke((Action)delegate
				{
					this.m_A?.A(P_0);
				});
			};
			inboxWatcher2.Uploading += delegate(string? P_0)
			{
				this.m_A.BeginInvoke((Action)delegate
				{
					this.m_A?.V(P_0);
				});
			};
			inboxWatcher2.Start();
			this.m_A = inboxWatcher2;
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqy());
			return inbox;
		}

		public void G(string P_0)
		{
			ShareClient shareClient = this.m_A;
			if (shareClient == null)
			{
				return;
			}
			Inbox inbox = new Inbox(P_0, new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afs()), DateTimeOffset.UtcNow);
			InboxWatcher inboxWatcher = new InboxWatcher(shareClient, inbox, (string text) => global::A.o.A(global::A.o.A(), text), global::a.A.Inbox_SomeDevice, this.m_A, once: true);
			inboxWatcher.OfferReceived += delegate(LanFileOffer lanFileOffer)
			{
				this.m_A.BeginInvoke((Action)delegate
				{
					this.m_A?.A(lanFileOffer);
				});
			};
			inboxWatcher.Start();
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afT());
		}

		private IslandWindow k()
		{
			IslandWindow obj = new IslandWindow
			{
				Notch = this.m_D,
				TopBarEnabled = this.m_H,
				YieldEnabled = this.m_g,
				ShowInCapture = this.m_h,
				Scale = this.m_A,
				ScreenName = this.m_C,
				PetEnabled = this.m_C,
				PetRoamEnabled = this.m_d,
				PetMusicEnabled = this.m_E,
				ScreenshotButtonEnabled = this.m_e,
				RecordButtonEnabled = this.m_F,
				Share = this.m_A,
				PictureEditor = delegate(BitmapSource P_0, Action<BitmapSource> P_1)
				{
					PictureEditor?.Invoke(P_0, P_1);
				},
				OpenInbox = K,
				ShareOrigin = this.m_A,
				IncenseEnabled = this.m_c,
				MusicTheme = this.m_a,
				MusicColorSource = this.m_b,
				Skin = this.m_B,
				Log = this.m_A
			};
			obj.b(this.m_A.Screenshot, this.m_A.Record);
			obj.StripLyricsEnabled = this.m_G;
			obj.ScreenChosen += delegate(string P_0)
			{
				if (P_0 != this.m_C)
				{
					this.m_C = P_0;
					this.m_c?.Invoke(P_0);
				}
			};
			obj.UpdateRequested += delegate
			{
				this.m_H?.Invoke();
			};
			obj.UpdateDismissed += delegate
			{
				this.m_h?.Invoke();
			};
			obj.DecisionMade += delegate(string P_0, PermissionReply P_1)
			{
				ICompanionLog companionLog = this.m_A;
				if ((object)P_1 == null)
				{
					goto IL_003a;
				}
				string eventCode;
				if (P_1.Answers == null)
				{
					PermissionDecision decision = P_1.Decision;
					if (decision != PermissionDecision.Allow)
					{
						if (decision != PermissionDecision.Deny)
						{
							goto IL_003a;
						}
						eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afu();
					}
					else
					{
						eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afU();
					}
				}
				else
				{
					eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aft();
				}
				goto IL_0040;
				IL_003a:
				eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afV();
				goto IL_0040;
				IL_0040:
				companionLog.Info(eventCode);
				this.m_A.Resolve(P_0, P_1);
			};
			obj.FolderCreateRequested += delegate(string P_0)
			{
				this.m_D?.Invoke(P_0);
			};
			obj.FolderRenameRequested += delegate(string P_0, string P_1)
			{
				this.m_B?.Invoke(P_0, P_1);
			};
			obj.FolderDeleteRequested += delegate(string P_0)
			{
				this.m_d?.Invoke(P_0);
			};
			obj.PremiumRequested += delegate
			{
				this.m_D?.Invoke();
			};
			obj.A(this.m_A);
			obj.Photos = this.m_A;
			obj.StickerSendRequested += delegate(string P_0, string P_1)
			{
				this.m_A?.Invoke(P_0, P_1);
			};
			obj.StatusRequested += delegate(string P_0)
			{
				this.m_b?.Invoke(P_0);
			};
			obj.FriendsSettingsRequested += delegate
			{
				this.m_a?.Invoke();
			};
			obj.AccountRequested += delegate
			{
				this.m_B?.Invoke();
			};
			obj.InviteRequested += delegate
			{
				this.m_b?.Invoke();
			};
			obj.FriendsWatched += delegate(bool P_0)
			{
				this.m_A?.Invoke(P_0);
			};
			obj.StatusesSeen += delegate
			{
				this.m_C?.Invoke();
			};
			obj.GardenVisitRequested += delegate(string P_0)
			{
				this.m_a?.Invoke(P_0);
			};
			obj.NudgeRequested += delegate(string P_0)
			{
				this.m_B?.Invoke(P_0);
			};
			obj.FriendFileSendRequested += delegate(string P_0, string P_1)
			{
				this.m_a?.Invoke(P_0, P_1);
			};
			obj.PhoneFileSendRequested += delegate(string P_0)
			{
				this.m_C?.Invoke(P_0);
			};
			obj.RemoteApprovalAnswered += delegate(string P_0, bool? P_1)
			{
				this.m_A?.Invoke(P_0, P_1);
			};
			obj.RemoteSettingsRequested += delegate
			{
				this.m_c?.Invoke();
			};
			obj.ScreenshotRequested += delegate
			{
				this.m_d?.Invoke();
			};
			obj.ToolsRequested += (string? P_0, IReadOnlyList<string>? files, bool P_2) => this.m_A?.Invoke(P_0, files, P_2) ?? true;
			obj.ToolsWindowRequested += delegate
			{
				this.m_e?.Invoke();
			};
			obj.SettingsRequested += delegate
			{
				this.m_E?.Invoke();
			};
			obj.BatterySettingsRequested += delegate
			{
				this.m_I?.Invoke();
			};
			obj.A(this.m_A);
			obj.ActivityCompleted += this.m_A.Info;
			obj.RecordRequested += delegate
			{
				this.m_F?.Invoke();
			};
			obj.RecordingStopRequested += delegate
			{
				this.m_f?.Invoke();
			};
			obj.RecordingPauseToggled += delegate
			{
				this.m_G?.Invoke();
			};
			obj.CountdownCancelled += delegate
			{
				this.m_g?.Invoke();
			};
			obj.SessionActivated += this.m_A.A;
			obj.SessionDismissed += delegate(string P_0)
			{
				this.m_A.RemoveSession(P_0);
			};
			obj.PhoneAgentStopRequested += delegate(string P_0)
			{
				this.m_A?.Invoke(P_0);
			};
			obj.MediaCommandRequested += delegate(MediaCommand P_0)
			{
				switch (P_0)
				{
				case MediaCommand.Previous:
					_ = this.m_A?.C() ?? Task.CompletedTask;
					break;
				case MediaCommand.Next:
					_ = this.m_A?.b() ?? Task.CompletedTask;
					break;
				default:
					_ = this.m_A?.B() ?? Task.CompletedTask;
					break;
				}
			};
			return obj;
		}

		[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
		private static extern nint L();

		[DllImport("user32.dll", EntryPoint = "GetAncestor")]
		private static extern nint A(nint P_0, uint P_1);

		[CompilerGenerated]
		private void A(global::C.x P_0)
		{
			A(delegate(global::C.w w2)
			{
				w2.A(P_0);
			});
		}

		[CompilerGenerated]
		private void g(string P_0)
		{
			A(delegate(global::C.w w2)
			{
				w2.A(P_0);
			});
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			I();
		}

		[CompilerGenerated]
		private void a(object? _, EventArgs P_1)
		{
			this.m_A.PruneNow();
		}

		[CompilerGenerated]
		private void A(IslandSnapshot P_0)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				I();
				this.m_A?.A(this.m_A.Snapshot);
				this.m_A?.Invoke();
			});
		}

		[CompilerGenerated]
		private void l()
		{
			I();
			this.m_A?.A(this.m_A.Snapshot);
			this.m_A?.Invoke();
		}

		[CompilerGenerated]
		private IReadOnlyList<global::C.x> A(Task _)
		{
			return this.m_A.A();
		}

		[CompilerGenerated]
		private void A(global::B.g? P_0)
		{
			this.m_A?.a(P_0);
			BitmapSource bitmapSource = P_0?.Artwork;
			if (bitmapSource != null && bitmapSource != this.m_A)
			{
				this.m_A = bitmapSource;
				this.m_A?.Invoke(bitmapSource);
			}
		}

		[CompilerGenerated]
		private void A(N P_0)
		{
			this.m_A?.A(P_0);
		}

		[CompilerGenerated]
		private bool A(L P_0)
		{
			if (P_0.Connected)
			{
				return !this.m_a.Contains(P_0.Id);
			}
			return false;
		}

		[CompilerGenerated]
		private void M()
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				this.m_A?.Bo();
			});
		}

		[CompilerGenerated]
		private void m()
		{
			this.m_A?.Bo();
		}

		[CompilerGenerated]
		private void a(LanFileOffer P_0)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				this.m_A?.A(P_0);
			});
		}

		[CompilerGenerated]
		private void B(LanFileOffer P_0)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				this.m_A?.A(P_0);
			});
		}

		[CompilerGenerated]
		private void H(string? P_0)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				this.m_A?.V(P_0);
			});
		}

		[CompilerGenerated]
		private void b(LanFileOffer P_0)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				this.m_A?.A(P_0);
			});
		}

		[CompilerGenerated]
		private void A(BitmapSource P_0, Action<BitmapSource> P_1)
		{
			PictureEditor?.Invoke(P_0, P_1);
		}

		[CompilerGenerated]
		private void h(string P_0)
		{
			if (P_0 != this.m_C)
			{
				this.m_C = P_0;
				this.m_c?.Invoke(P_0);
			}
		}

		[CompilerGenerated]
		private void N()
		{
			this.m_H?.Invoke();
		}

		[CompilerGenerated]
		private void n()
		{
			this.m_h?.Invoke();
		}

		[CompilerGenerated]
		private void A(string P_0, PermissionReply P_1)
		{
			ICompanionLog companionLog = this.m_A;
			if ((object)P_1 == null)
			{
				goto IL_003a;
			}
			string eventCode;
			if (P_1.Answers == null)
			{
				PermissionDecision decision = P_1.Decision;
				if (decision != PermissionDecision.Allow)
				{
					if (decision != PermissionDecision.Deny)
					{
						goto IL_003a;
					}
					eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afu();
				}
				else
				{
					eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afU();
				}
			}
			else
			{
				eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aft();
			}
			goto IL_0040;
			IL_003a:
			eventCode = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afV();
			goto IL_0040;
			IL_0040:
			companionLog.Info(eventCode);
			this.m_A.Resolve(P_0, P_1);
		}

		[CompilerGenerated]
		private void I(string P_0)
		{
			this.m_D?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void a(string P_0, string P_1)
		{
			this.m_B?.Invoke(P_0, P_1);
		}

		[CompilerGenerated]
		private void i(string P_0)
		{
			this.m_d?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void O()
		{
			this.m_D?.Invoke();
		}

		[CompilerGenerated]
		private void B(string P_0, string P_1)
		{
			this.m_A?.Invoke(P_0, P_1);
		}

		[CompilerGenerated]
		private void J(string P_0)
		{
			this.m_b?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void o()
		{
			this.m_a?.Invoke();
		}

		[CompilerGenerated]
		private void P()
		{
			this.m_B?.Invoke();
		}

		[CompilerGenerated]
		private void p()
		{
			this.m_b?.Invoke();
		}

		[CompilerGenerated]
		private void H(bool P_0)
		{
			this.m_A?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void Q()
		{
			this.m_C?.Invoke();
		}

		[CompilerGenerated]
		private void j(string P_0)
		{
			this.m_a?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void K(string P_0)
		{
			this.m_B?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void b(string P_0, string P_1)
		{
			this.m_a?.Invoke(P_0, P_1);
		}

		[CompilerGenerated]
		private void k(string P_0)
		{
			this.m_C?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void A(string P_0, bool? P_1)
		{
			this.m_A?.Invoke(P_0, P_1);
		}

		[CompilerGenerated]
		private void q()
		{
			this.m_c?.Invoke();
		}

		[CompilerGenerated]
		private void R()
		{
			this.m_d?.Invoke();
		}

		[CompilerGenerated]
		private bool A(string? P_0, IReadOnlyList<string>? files, bool P_2)
		{
			return this.m_A?.Invoke(P_0, files, P_2) ?? true;
		}

		[CompilerGenerated]
		private void r()
		{
			this.m_e?.Invoke();
		}

		[CompilerGenerated]
		private void S()
		{
			this.m_E?.Invoke();
		}

		[CompilerGenerated]
		private void s()
		{
			this.m_I?.Invoke();
		}

		[CompilerGenerated]
		private void T()
		{
			this.m_F?.Invoke();
		}

		[CompilerGenerated]
		private void t()
		{
			this.m_f?.Invoke();
		}

		[CompilerGenerated]
		private void U()
		{
			this.m_G?.Invoke();
		}

		[CompilerGenerated]
		private void u()
		{
			this.m_g?.Invoke();
		}

		[CompilerGenerated]
		private void L(string P_0)
		{
			this.m_A.RemoveSession(P_0);
		}

		[CompilerGenerated]
		private void l(string P_0)
		{
			this.m_A?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void A(MediaCommand P_0)
		{
			switch (P_0)
			{
			case MediaCommand.Previous:
				_ = this.m_A?.C() ?? Task.CompletedTask;
				break;
			case MediaCommand.Next:
				_ = this.m_A?.b() ?? Task.CompletedTask;
				break;
			default:
				_ = this.m_A?.B() ?? Task.CompletedTask;
				break;
			}
		}
	}
	internal static class u
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<AgentSession, bool> A;

			public static Func<AgentSession, bool> a;

			public static Func<AgentSession, bool> B;

			public static Func<AgentSession, bool> b;

			internal bool A(AgentSession P_0)
			{
				AgentSessionState state = P_0.State;
				if ((uint)(state - 2) <= 1u)
				{
					return true;
				}
				return false;
			}

			internal bool a(AgentSession P_0)
			{
				if (P_0.State != AgentSessionState.Working)
				{
					PhoneAgentInfo phone = P_0.Phone;
					if ((object)phone != null)
					{
						return phone.End == null;
					}
					return false;
				}
				return true;
			}

			internal bool B(AgentSession P_0)
			{
				AgentSessionState state = P_0.State;
				if ((uint)(state - 2) <= 1u)
				{
					return true;
				}
				return false;
			}

			internal bool b(AgentSession P_0)
			{
				if (P_0.State != AgentSessionState.Working)
				{
					PhoneAgentInfo phone = P_0.Phone;
					if ((object)phone != null)
					{
						return phone.End == null;
					}
					return false;
				}
				return true;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public DateTimeOffset A;

			internal bool A(AgentSession P_0)
			{
				if (P_0.State == AgentSessionState.Done)
				{
					return this.A - P_0.UpdatedAt < u.a;
				}
				return false;
			}
		}

		public static readonly TimeSpan A = TimeSpan.FromSeconds(30L);

		public static readonly TimeSpan a = TimeSpan.FromSeconds(5L);

		public static IslandMode A(IslandSnapshot P_0, g? music, bool P_2, bool P_3, DateTimeOffset P_4, bool P_5 = false, RecordingPhase P_6 = RecordingPhase.None, bool P_7 = false, bool P_8 = false, bool P_9 = false, bool P_10 = false, bool P_11 = false, bool P_12 = false, bool P_13 = false, bool P_14 = false, bool P_15 = false)
		{
			if (P_3 && P_6 == RecordingPhase.None)
			{
				return IslandMode.Hidden;
			}
			if (P_8)
			{
				return IslandMode.Upload;
			}
			if (P_0.Pending.Count > 0)
			{
				if (!(P_0.Pending[0].ToolName == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afv()))
				{
					return IslandMode.Permission;
				}
				return IslandMode.Question;
			}
			switch (P_6)
			{
			case RecordingPhase.Setup:
				return IslandMode.RecordSetup;
			case RecordingPhase.Countdown:
				return IslandMode.Countdown;
			default:
				return IslandMode.Recording;
			case RecordingPhase.None:
			{
				if (P_10)
				{
					return IslandMode.Note;
				}
				if (P_11)
				{
					return IslandMode.Hub;
				}
				if (P_15)
				{
					return IslandMode.Water;
				}
				bool flag = P_0.Sessions.Count > 0 || (object)music != null || P_5 || P_9 || P_7 || P_14;
				if (P_2 && flag)
				{
					return IslandMode.Expanded;
				}
				if (P_13)
				{
					return IslandMode.Sticker;
				}
				if (P_12)
				{
					return IslandMode.Toast;
				}
				if (P_0.Sessions.Any(delegate(AgentSession agentSession)
				{
					AgentSessionState state = agentSession.State;
					return (uint)(state - 2) <= 1u;
				}))
				{
					return IslandMode.Sessions;
				}
				bool flag2 = A(music, P_4);
				if (!flag2 && P_0.Sessions.Any(delegate(AgentSession agentSession)
				{
					if (agentSession.State != AgentSessionState.Working)
					{
						PhoneAgentInfo phone = agentSession.Phone;
						if ((object)phone != null)
						{
							return phone.End == null;
						}
						return false;
					}
					return true;
				}))
				{
					return IslandMode.Sessions;
				}
				if (P_0.Sessions.Any((AgentSession agentSession) => agentSession.State == AgentSessionState.Done && P_4 - agentSession.UpdatedAt < u.a))
				{
					return IslandMode.Sessions;
				}
				if (flag2)
				{
					return IslandMode.Music;
				}
				return IslandMode.Bar;
			}
			}
		}

		public static IslandWindow.IslandView A(IslandSnapshot P_0, g? music, DateTimeOffset P_2)
		{
			if (P_0.Sessions.Any(delegate(AgentSession agentSession)
			{
				AgentSessionState state = agentSession.State;
				return (uint)(state - 2) <= 1u;
			}))
			{
				return IslandWindow.IslandView.Needs;
			}
			if (A(music, P_2) || !P_0.Sessions.Any(delegate(AgentSession agentSession)
			{
				if (agentSession.State != AgentSessionState.Working)
				{
					PhoneAgentInfo phone = agentSession.Phone;
					if ((object)phone != null)
					{
						return phone.End == null;
					}
					return false;
				}
				return true;
			}))
			{
				return IslandWindow.IslandView.Done;
			}
			return IslandWindow.IslandView.Working;
		}

		public static bool A(g? P_0, DateTimeOffset P_1)
		{
			if ((object)P_0 == null || !P_0.IsPlaying)
			{
				if ((object)P_0 != null)
				{
					DateTimeOffset? pausedAt = P_0.PausedAt;
					if (pausedAt.HasValue)
					{
						DateTimeOffset valueOrDefault = pausedAt.GetValueOrDefault();
						return P_1 - valueOrDefault < u.A;
					}
				}
				return false;
			}
			return true;
		}
	}
}
namespace b
{
	internal sealed class U : StackPanel
	{
		private sealed class A : FrameworkElementAutomationPeer
		{
			public A(U group)
				: base(group)
			{
			}

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.Group;
			}
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}
	}
	internal sealed class u : Button
	{
		private sealed class A : ButtonAutomationPeer
		{
			public A(u row)
				: base(row)
			{
			}

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.MenuItem;
			}
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.Core.Share;
using a;
using b;

namespace J;

internal sealed class p : global::C.s, global::a.C
{
	private struct A
	{
		public uint A;

		public uint a;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<FriendInfo, DateTimeOffset?> A;

		public static Func<FriendInfo, string> A;

		internal DateTimeOffset? A(FriendInfo P_0)
		{
			return P_0.StatusAt;
		}

		internal string a(FriendInfo P_0)
		{
			return P_0.Uid;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public Dispatcher A;

		public p A;

		internal void A(FriendsMessage P_0)
		{
			b b = new b
			{
				A = this,
				A = P_0
			};
			this.A.BeginInvoke(new Action(b.A));
		}

		internal void A(bool P_0)
		{
			C c = new C
			{
				A = this,
				A = P_0
			};
			this.A.BeginInvoke(new Action(c.A));
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.F();
		}

		internal void a(object? _, EventArgs P_1)
		{
			this.A.m_A.AskActiveAsync();
		}

		internal void B(object? _, EventArgs P_1)
		{
			this.A.C();
			this.A.a(DateTimeOffset.UtcNow);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public FriendsMessage A;

		public B A;

		internal void A()
		{
			this.A.A.OnMessage(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public bool A;

		public B A;

		internal void A()
		{
			p obj = this.A.A;
			global::C.S s = this.A.A.State.A();
			s.Connected = this.A;
			obj.A(s);
			if (this.A && this.A.A.m_A && this.A.A.m_A != false)
			{
				this.A.A.m_A.AskActiveAsync();
			}
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public FriendGardenChanged A;

		public StatusChanged A;

		public CommentAdded A;

		public CommentRemoved A;

		public StoryOpened A;

		public FriendRemoved A;

		public StatusChanged a;

		internal FriendInfo A(FriendInfo P_0)
		{
			if (!(P_0.Uid == this.A.Uid))
			{
				return P_0;
			}
			FriendInfo friendInfo = P_0._003CClone_003E_0024();
			friendInfo.Garden = this.A.Garden;
			return friendInfo;
		}

		internal bool A(StoryOpened P_0)
		{
			DateTimeOffset at = P_0.At;
			DateTimeOffset? statusAt = this.A.StatusAt;
			return at >= statusAt;
		}

		internal bool A(StoryComment P_0)
		{
			DateTimeOffset at = P_0.At;
			DateTimeOffset? statusAt = this.A.StatusAt;
			return at >= statusAt;
		}

		internal bool a(StoryComment P_0)
		{
			return P_0.Id == this.A.Comment.Id;
		}

		internal bool B(StoryComment P_0)
		{
			return P_0.Id == this.A.Id;
		}

		internal bool b(StoryComment P_0)
		{
			return P_0.Id != this.A.Id;
		}

		internal bool a(StoryOpened P_0)
		{
			return P_0.Uid == this.A.Uid;
		}

		internal bool a(FriendInfo P_0)
		{
			return P_0.Uid != this.A.Uid;
		}

		internal bool B(StoryOpened P_0)
		{
			return P_0.Uid != this.A.Uid;
		}

		internal bool C(StoryComment P_0)
		{
			return P_0.Uid != this.A.Uid;
		}

		internal FriendInfo B(FriendInfo P_0)
		{
			if (!(P_0.Uid == this.a.Uid))
			{
				return P_0;
			}
			FriendInfo friendInfo = P_0._003CClone_003E_0024();
			friendInfo.Status = this.a.Status;
			friendInfo.StatusAt = this.a.StatusAt;
			friendInfo.Photo = this.a.Photo;
			friendInfo.Video = this.a.Video;
			return friendInfo;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public FriendInfo A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A.Uid;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public DateTimeOffset A;

		internal bool A(DateTimeOffset? P_0)
		{
			if (P_0.HasValue)
			{
				DateTimeOffset valueOrDefault = P_0.GetValueOrDefault();
				return this.A - valueOrDefault >= p.m_c;
			}
			return false;
		}

		internal bool A(FriendInfo P_0)
		{
			return A(P_0.StatusAt);
		}

		internal FriendInfo a(FriendInfo P_0)
		{
			if (!A(P_0.StatusAt))
			{
				return P_0;
			}
			FriendInfo friendInfo = P_0._003CClone_003E_0024();
			friendInfo.Status = null;
			friendInfo.StatusAt = null;
			friendInfo.Photo = false;
			friendInfo.Video = false;
			return friendInfo;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public global::C.S A;

		public p A;

		internal bool A(FriendInfo P_0)
		{
			if (P_0.HasStatus)
			{
				DateTimeOffset? statusAt = P_0.StatusAt;
				if (statusAt.HasValue)
				{
					DateTimeOffset valueOrDefault = statusAt.GetValueOrDefault();
					if (!this.A.a(P_0.Uid))
					{
						return valueOrDefault.ToUnixTimeMilliseconds() > this.A.m_A.StatusSeen.GetValueOrDefault(P_0.Uid);
					}
				}
			}
			return false;
		}
	}

	private static readonly TimeSpan m_A = TimeSpan.FromMinutes(5L);

	private static readonly TimeSpan m_a = TimeSpan.FromMinutes(5L);

	internal static readonly TimeSpan B = TimeSpan.FromMinutes(10L);

	internal static readonly TimeSpan b = TimeSpan.FromHours(1);

	internal static readonly TimeSpan C = TimeSpan.FromMinutes(10L);

	private static readonly TimeSpan m_c = TimeSpan.FromHours(24);

	private readonly ShareClient m_A;

	private readonly FriendsClient m_A;

	private readonly global::b.w m_A;

	private readonly Action m_A;

	private readonly DispatcherTimer m_A;

	private readonly DispatcherTimer m_a;

	private readonly DispatcherTimer m_B;

	private readonly HashSet<string> m_A = new HashSet<string>();

	private readonly Dictionary<string, (GardenVisit Visit, DateTimeOffset At)> m_A = new Dictionary<string, (GardenVisit, DateTimeOffset)>();

	private bool m_A;

	private bool? m_A;

	private string? m_A;

	private bool m_a;

	private DateTimeOffset m_A;

	[CompilerGenerated]
	private global::C.S m_A;

	[CompilerGenerated]
	private Func<(GardenSnapshot? Garden, bool Off)>? m_A;

	[CompilerGenerated]
	private Action<global::C.S>? m_A;

	[CompilerGenerated]
	private Action<FriendsMessage>? m_A;

	[CompilerGenerated]
	private Action<bool>? m_A;

	[CompilerGenerated]
	private Action<string>? m_A;

	public global::C.S State
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = s;
		}
	}

	public Func<(GardenSnapshot? Garden, bool Off)>? GardenSource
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

	public bool CommentedOnce => this.m_A.CommentedOnce;

	public event Action<global::C.S>? Changed
	{
		[CompilerGenerated]
		add
		{
			Action<global::C.S> action = this.m_A;
			Action<global::C.S> action2;
			do
			{
				action2 = action;
				Action<global::C.S> value2 = (Action<global::C.S>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<global::C.S> action = this.m_A;
			Action<global::C.S> action2;
			do
			{
				action2 = action;
				Action<global::C.S> value2 = (Action<global::C.S>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<FriendsMessage>? Received
	{
		[CompilerGenerated]
		add
		{
			Action<FriendsMessage> action = this.m_A;
			Action<FriendsMessage> action2;
			do
			{
				action2 = action;
				Action<FriendsMessage> value2 = (Action<FriendsMessage>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<FriendsMessage> action = this.m_A;
			Action<FriendsMessage> action2;
			do
			{
				action2 = action;
				Action<FriendsMessage> value2 = (Action<FriendsMessage>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool>? AwayChanged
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

	public event Action<string>? Muted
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

	public p(ShareClient share, Uri shareOrigin, global::b.w settings, Action save, Dispatcher dispatcher)
	{
		p A = this;
		State = new global::C.S(SignedIn: false, Connected: false, null, ShowInvite: true, ShowActive: true, Premium: false, null, null, settings.MutedFriends.ToHashSet());
		this.m_A = share;
		this.m_A = settings;
		this.m_A = save;
		this.m_A = new FriendsClient(share, shareOrigin, TimeProvider.System)
		{
			Device = (global::C.F.DeviceId, Environment.MachineName)
		};
		B CS_0024_003C_003E8__locals1;
		this.m_A.Received += delegate(FriendsMessage P_0)
		{
			b b = new b();
			b.A = CS_0024_003C_003E8__locals1;
			b.A = P_0;
			dispatcher.BeginInvoke(new Action(b.A));
		};
		this.m_A.ConnectionChanged += delegate(bool P_0)
		{
			C c = new C();
			c.A = CS_0024_003C_003E8__locals1;
			c.A = P_0;
			dispatcher.BeginInvoke(new Action(c.A));
		};
		this.m_A = new DispatcherTimer(TimeSpan.FromSeconds(5L), DispatcherPriority.Background, delegate
		{
			A.F();
		}, dispatcher);
		this.m_a = new DispatcherTimer(p.m_a, DispatcherPriority.Background, delegate
		{
			A.m_A.AskActiveAsync();
		}, dispatcher);
		this.m_B = new DispatcherTimer(TimeSpan.FromMinutes(1L), DispatcherPriority.Background, delegate
		{
			A.C();
			A.a(DateTimeOffset.UtcNow);
		}, dispatcher);
	}

	public void A(bool P_0)
	{
		if (P_0 != State.SignedIn)
		{
			if (P_0)
			{
				this.m_A.Start();
				this.m_A.Start();
				this.m_B.Start();
				F();
				global::C.S s = State.A();
				s.SignedIn = true;
				A(s);
			}
			else
			{
				this.m_A.StopAsync();
				this.m_A.Stop();
				this.m_B.Stop();
				this.m_A = null;
				this.m_A = null;
				this.m_a = false;
				this.m_A.Clear();
				this.m_A?.Invoke(obj: false);
				A(new global::C.S(SignedIn: false, Connected: false, null, ShowInvite: true, ShowActive: true, Premium: false, null, null, State.Muted));
			}
		}
	}

	public void B(string? P_0)
	{
		global::C.S s = State.A();
		s.MyAvatar = P_0;
		A(s);
	}

	public void A(AccountStatus P_0)
	{
		global::C.S s = State.A();
		s.Code = P_0.FriendCode;
		s.ShowInvite = P_0.ShowInvite;
		s.Premium = P_0.Premium;
		s.MyUid = P_0.Uid;
		s.MyName = P_0.Name;
		s.MyAvatar = P_0.Avatar;
		A(s);
	}

	public void a(string P_0, bool P_1)
	{
		bool flag = this.m_A;
		if (P_1)
		{
			this.m_A.Add(P_0);
		}
		else
		{
			this.m_A.Remove(P_0);
		}
		this.m_A = this.m_A.Count > 0;
		if (this.m_A != flag)
		{
			a(this.m_A);
		}
	}

	private void a(bool P_0)
	{
		bool flag = this.m_A && this.m_A != false;
		if (flag && P_0)
		{
			this.m_A.AskActiveAsync();
		}
		this.m_a.IsEnabled = flag;
	}

	public void B()
	{
		if (State.SignedIn)
		{
			this.m_A = false;
			this.m_A.SetActiveAsync(active: false);
			a(false);
		}
	}

	public async Task a()
	{
		await this.m_A.StopAsync();
		if (State.SignedIn)
		{
			this.m_A.Start();
		}
	}

	public async Task<string> b()
	{
		string text = await this.m_A.RotateFriendCodeAsync(CancellationToken.None);
		p obj = this;
		global::C.S s = State.A();
		s.Code = text;
		obj.A(s);
		return text;
	}

	public Task A(string P_0, string P_1)
	{
		return this.m_A.SendStickerAsync(P_0, f(), P_1);
	}

	public Task b(string P_0)
	{
		return this.m_A.SetStatusAsync(P_0);
	}

	public Task a(string P_0)
	{
		return this.m_A.AskCommentsAsync(P_0);
	}

	public Task A(string P_0, string P_1, string P_2)
	{
		return this.m_A.CommentAsync(P_0, P_1, P_2);
	}

	public Task A(string P_0, long P_1)
	{
		return this.m_A.UncommentAsync(P_0, P_1);
	}

	public Task C(string P_0)
	{
		return this.m_A.NudgeAsync(P_0, f());
	}

	public GardenVisit? A(string P_0, DateTimeOffset P_1)
	{
		if (this.m_A.TryGetValue(P_0, out (GardenVisit, DateTimeOffset) value) && P_1 - value.Item2 < p.C)
		{
			return value.Item1;
		}
		this.m_A.VisitAsync(P_0);
		return null;
	}

	public void C()
	{
		A(DateTimeOffset.UtcNow);
	}

	internal bool A(DateTimeOffset P_0)
	{
		if (State.SignedIn)
		{
			Func<(GardenSnapshot, bool)> gardenSource = GardenSource;
			if (gardenSource != null)
			{
				(GardenSnapshot, bool) tuple = gardenSource();
				GardenSnapshot item = tuple.Item1;
				bool item2 = tuple.Item2;
				string text = JsonSerializer.Serialize(FriendsClient.GardenJson(item)) + (item2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTH() : string.Empty);
				bool flag = (object)item != null && this.m_a && P_0 - this.m_A < p.B;
				if ((text == this.m_A) ? (P_0 - this.m_A < p.b) : flag)
				{
					return false;
				}
				this.m_A = text;
				this.m_a = (object)item != null;
				this.m_A = P_0;
				this.m_A.SendGardenAsync(item, item2);
				return true;
			}
		}
		return false;
	}

	public Task A(string P_0, string P_1, object? claim, object P_3)
	{
		return this.m_A.SendGardenSyncAsync(P_0, P_1, claim, P_3);
	}

	public Task a(string P_0, string P_1)
	{
		return this.m_A.SendFileAsync(P_0, P_1);
	}

	public Task c(string P_0)
	{
		return this.m_A.SendToPhoneAsync(P_0);
	}

	public Task A(object P_0)
	{
		return this.m_A.SendRemoteAsync(P_0);
	}

	public Task A(IReadOnlyList<RemoteShareRoot>? roots)
	{
		this.m_A.RemoteRoots = roots;
		return this.m_A.SendDeviceAsync();
	}

	public Task A(string P_0, bool P_1)
	{
		return this.m_A.ApproveAsync(P_0, P_1);
	}

	public Task A(string? sref)
	{
		return this.m_A.RevokeAsync(sref);
	}

	public Task A()
	{
		return this.m_A.AskSessionsAsync();
	}

	public Task B(bool P_0)
	{
		return this.m_A.SetLockedAsync(P_0);
	}

	public Task A(byte[] P_0, byte[]? thumb, IProgress<double>? progress, bool P_3 = false)
	{
		return this.m_A.PostPhotoAsync(P_0, progress, CancellationToken.None, thumb, P_3);
	}

	public Task<PhotoCode> c()
	{
		return this.m_A.CreatePhotoCodeAsync(CancellationToken.None);
	}

	public Task<PairCode> D()
	{
		return this.m_A.CreatePairCodeAsync(Environment.MachineName, CancellationToken.None);
	}

	public Task<byte[]?> D(string P_0)
	{
		return this.m_A.OpenPhotoAsync(P_0, CancellationToken.None);
	}

	public async Task A(string P_0, byte[]? thumb, IProgress<double>? progress, bool P_3 = false)
	{
		await using FileStream fileStream = File.OpenRead(P_0);
		await this.m_A.PostVideoAsync(fileStream, fileStream.Length, progress, CancellationToken.None, thumb, P_3);
	}

	public async Task<bool> B(string P_0, string P_1)
	{
		bool result;
		await using (FileStream destination = File.Create(P_1))
		{
			result = await this.m_A.SaveVideoAsync(P_0, destination, CancellationToken.None);
		}
		return result;
	}

	private Task a(byte[] P_0, byte[]? thumb, IProgress<double>? progress, bool P_3)
	{
		return A(P_0, thumb, progress, P_3);
	}

	Task global::C.s.A(byte[] P_0, byte[]? thumb, IProgress<double>? progress, bool P_3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		return this.a(P_0, thumb, progress, P_3);
	}

	private Task<bool> d()
	{
		return this.m_A.UndoHeldStoryAsync(CancellationToken.None);
	}

	Task<bool> global::C.s.b()
	{
		//ILSpy generated this explicit interface implementation from .override directive in d
		return this.d();
	}

	private Task a(string P_0, byte[]? thumb, IProgress<double>? progress, bool P_3)
	{
		return A(P_0, thumb, progress, P_3);
	}

	Task global::C.s.A(string P_0, byte[]? thumb, IProgress<double>? progress, bool P_3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		return this.a(P_0, thumb, progress, P_3);
	}

	private Task<MediaThumb?> d(string P_0)
	{
		return this.m_A.OpenThumbAsync(P_0, CancellationToken.None);
	}

	Task<MediaThumb?> global::C.s.b(string P_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in d
		return this.d(P_0);
	}

	private Task<bool> b(string P_0, string P_1)
	{
		return B(P_0, P_1);
	}

	Task<bool> global::C.s.A(string P_0, string P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in b
		return this.b(P_0, P_1);
	}

	private Task<PhotoCode> E()
	{
		return c();
	}

	Task<PhotoCode> global::C.s.B()
	{
		//ILSpy generated this explicit interface implementation from .override directive in E
		return this.E();
	}

	private Task<byte[]?> E(string P_0)
	{
		return D(P_0);
	}

	Task<byte[]?> global::C.s.B(string P_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in E
		return this.E(P_0);
	}

	public Task<FriendInvite> e(string? face)
	{
		return this.m_A.CreateInviteAsync((face == null) ? null : f(), face, CancellationToken.None);
	}

	public async Task<FriendInfo> F(string P_0)
	{
		FriendInfo friendInfo = await this.m_A.RedeemFriendCodeAsync(P_0, CancellationToken.None);
		A(friendInfo);
		return friendInfo;
	}

	public async Task f(string P_0)
	{
		await this.m_A.RemoveFriendAsync(P_0, CancellationToken.None);
		p obj = this;
		global::C.S s = State.A();
		s.Friends = State.List.Where((FriendInfo friendInfo) => friendInfo.Uid != P_0).ToList();
		obj.A(s);
	}

	public void B(string P_0, bool P_1)
	{
		this.m_A.MutedFriends.Remove(P_0);
		if (P_1)
		{
			this.m_A.MutedFriends.Add(P_0);
		}
		this.m_A();
		global::C.S s = State.A();
		s.Muted = this.m_A.MutedFriends.ToHashSet();
		A(s);
		if (P_1)
		{
			this.m_A?.Invoke(P_0);
		}
	}

	public async Task b(bool P_0)
	{
		p obj = this;
		global::C.S s = State.A();
		s.ShowInvite = P_0;
		obj.A(s);
		await this.m_A.SetShowInviteAsync(P_0, CancellationToken.None);
	}

	public async Task C(bool P_0)
	{
		p obj = this;
		global::C.S s = State.A();
		s.ShowActive = P_0;
		s.Active = (P_0 ? State.Active : null);
		obj.A(s);
		await this.m_A.SetShowActiveAsync(P_0);
		if (P_0 && this.m_A)
		{
			await this.m_A.AskActiveAsync();
		}
	}

	internal void OnMessage(FriendsMessage message)
	{
		if (!State.SignedIn)
		{
			return;
		}
		if (message is CommentAdded { Mine: not false } && !this.m_A.CommentedOnce)
		{
			this.m_A.CommentedOnce = true;
			this.m_A();
		}
		if (!(message is FriendsHello friendsHello))
		{
			if (!(message is PhoneSeen phoneSeen))
			{
				if (!(message is PhonePaired phonePaired))
				{
					if (!(message is FriendGardenChanged friendGardenChanged))
					{
						if (!(message is GardenVisit gardenVisit))
						{
							if (!(message is NudgeResult nudgeResult))
							{
								if (!(message is StatusChanged statusChanged))
								{
									if (!(message is CommentAdded commentAdded2))
									{
										if (!(message is CommentRemoved commentRemoved))
										{
											if (!(message is StoryOpened storyOpened))
											{
												if (!(message is FriendChanged friendChanged))
												{
													if (!(message is FriendRemoved friendRemoved))
													{
														if (message is ActiveFriends activeFriends)
														{
															ActiveFriends activeFriends2 = activeFriends;
															global::C.S s = State.A();
															s.Active = activeFriends2.Uids.ToHashSet();
															this.A(s);
														}
													}
													else
													{
														FriendRemoved A = friendRemoved;
														global::C.S s2 = State.A();
														s2.Friends = State.List.Where((FriendInfo P_0) => P_0.Uid != A.Uid).ToList();
														s2.MyOpeners = State.MyOpeners?.Where((StoryOpened P_0) => P_0.Uid != A.Uid).ToList();
														s2.MyComments = State.MyComments?.Where((StoryComment P_0) => P_0.Uid != A.Uid).ToList();
														this.A(s2);
													}
												}
												else
												{
													FriendChanged friendChanged2 = friendChanged;
													this.A(friendChanged2.Friend);
												}
											}
											else
											{
												StoryOpened A2 = storyOpened;
												IReadOnlyList<StoryOpened>? myOpeners = State.MyOpeners;
												if (myOpeners == null || !myOpeners.Any((StoryOpened P_0) => P_0.Uid == A2.Uid))
												{
													global::C.S s3 = State.A();
													global::C.S s4 = s3;
													StoryOpened storyOpened2 = A2;
													IReadOnlyList<StoryOpened> readOnlyList = State.MyOpeners ?? Array.Empty<StoryOpened>();
													int num = 0;
													StoryOpened[] array = new StoryOpened[1 + readOnlyList.Count];
													array[num] = storyOpened2;
													num++;
													foreach (StoryOpened item in readOnlyList)
													{
														array[num] = item;
														num++;
													}
													s4.MyOpeners = new e<StoryOpened>(array);
													this.A(s3);
												}
											}
										}
										else
										{
											CommentRemoved A3 = commentRemoved;
											if (A3.Uid == State.MyUid)
											{
												IReadOnlyList<StoryComment>? myComments = State.MyComments;
												if (myComments != null && myComments.Any((StoryComment P_0) => P_0.Id == A3.Id))
												{
													global::C.S s5 = State.A();
													s5.MyComments = State.MyComments.Where((StoryComment P_0) => P_0.Id != A3.Id).ToList();
													this.A(s5);
												}
											}
										}
									}
									else
									{
										CommentAdded A4 = commentAdded2;
										if (A4.Uid == State.MyUid)
										{
											IReadOnlyList<StoryComment>? myComments2 = State.MyComments;
											if (myComments2 == null || !myComments2.Any((StoryComment P_0) => P_0.Id == A4.Comment.Id))
											{
												global::C.S s4 = State.A();
												global::C.S s3 = s4;
												IReadOnlyList<StoryComment> readOnlyList2 = State.MyComments ?? Array.Empty<StoryComment>();
												int num = 0;
												StoryComment[] array2 = new StoryComment[1 + readOnlyList2.Count];
												foreach (StoryComment item2 in readOnlyList2)
												{
													array2[num] = item2;
													num++;
												}
												array2[num] = A4.Comment;
												s3.MyComments = new e<StoryComment>(array2);
												this.A(s4);
											}
										}
									}
								}
								else
								{
									StatusChanged A5 = statusChanged;
									if (A5.Uid == State.MyUid)
									{
										global::C.S s6 = State.A();
										s6.MyStatus = A5.Status;
										s6.MyPhoto = A5.Photo;
										s6.MyStatusAt = A5.StatusAt;
										s6.MyVideo = A5.Video;
										s6.MyOpeners = State.MyOpeners?.Where(delegate(StoryOpened P_0)
										{
											DateTimeOffset at = P_0.At;
											DateTimeOffset? statusAt = A5.StatusAt;
											return at >= statusAt;
										}).ToList();
										s6.MyComments = State.MyComments?.Where(delegate(StoryComment P_0)
										{
											DateTimeOffset at = P_0.At;
											DateTimeOffset? statusAt = A5.StatusAt;
											return at >= statusAt;
										}).ToList();
										this.A(s6);
									}
									else
									{
										StatusChanged a = statusChanged;
										global::C.S s7 = State.A();
										s7.Friends = State.List.Select(delegate(FriendInfo P_0)
										{
											if (P_0.Uid == a.Uid)
											{
												FriendInfo friendInfo = P_0._003CClone_003E_0024();
												friendInfo.Status = a.Status;
												friendInfo.StatusAt = a.StatusAt;
												friendInfo.Photo = a.Photo;
												friendInfo.Video = a.Video;
												return friendInfo;
											}
											return P_0;
										}).ToList();
										this.A(s7);
									}
								}
							}
							else
							{
								NudgeResult nudgeResult2 = nudgeResult;
								if (this.m_A.TryGetValue(nudgeResult2.To, out (GardenVisit, DateTimeOffset) value))
								{
									this.m_A[nudgeResult2.To] = (value.Item1 with
									{
										NudgedAt = nudgeResult2.At
									}, value.Item2);
								}
							}
						}
						else
						{
							GardenVisit gardenVisit2 = gardenVisit;
							this.m_A[gardenVisit2.Uid] = (gardenVisit2, DateTimeOffset.UtcNow);
						}
					}
					else
					{
						FriendGardenChanged A6 = friendGardenChanged;
						global::C.S s8 = State.A();
						s8.Friends = State.List.Select(delegate(FriendInfo P_0)
						{
							if (P_0.Uid == A6.Uid)
							{
								FriendInfo friendInfo = P_0._003CClone_003E_0024();
								friendInfo.Garden = A6.Garden;
								return friendInfo;
							}
							return P_0;
						}).ToList();
						this.A(s8);
						this.m_A.Remove(A6.Uid);
					}
				}
				else
				{
					PhonePaired phonePaired2 = phonePaired;
					global::C.S s9 = State.A();
					s9.Phone = true;
					string kind = phonePaired2.Kind;
					s9.PhoneName = ((kind != null && kind.Length > 0) ? kind : State.PhoneName);
					s9.PairedAt = DateTimeOffset.UtcNow;
					this.A(s9);
				}
			}
			else
			{
				PhoneSeen phoneSeen2 = phoneSeen;
				global::C.S s10 = State.A();
				s10.Phone = true;
				s10.PhoneName = phoneSeen2.Name;
				this.A(s10);
			}
		}
		else
		{
			FriendsHello friendsHello2 = friendsHello;
			global::C.S s11 = State.A();
			s11.Friends = friendsHello2.Friends;
			s11.ShowActive = friendsHello2.ShowActive;
			s11.MyStatus = friendsHello2.Status;
			s11.MyPhoto = friendsHello2.Photo;
			s11.MyStatusAt = friendsHello2.StatusAt;
			s11.MyVideo = friendsHello2.Video;
			s11.MyOpeners = friendsHello2.Openers;
			s11.MyComments = friendsHello2.Comments;
			s11.Phone = friendsHello2.Phone;
			s11.PhoneName = friendsHello2.PhoneName;
			this.A(s11);
			this.m_A = null;
			this.m_a = false;
			C();
		}
		this.m_A?.Invoke(message);
	}

	private void A(FriendInfo P_0)
	{
		List<FriendInfo> list = State.List.ToList();
		int num = list.FindIndex((FriendInfo friendInfo) => friendInfo.Uid == P_0.Uid);
		if (num >= 0)
		{
			list[num] = P_0;
		}
		else
		{
			list.Add(P_0);
		}
		global::C.S s = State.A();
		s.Friends = list;
		A(s);
	}

	private void A(global::C.S P_0)
	{
		global::C.S s = P_0.A();
		s.Unseen = a(P_0);
		State = s;
		this.m_A?.Invoke(State);
	}

	public void e()
	{
		IReadOnlyList<string> unseen = State.Unseen;
		if (unseen == null || unseen.Count <= 0)
		{
			return;
		}
		foreach (FriendInfo item in State.List)
		{
			DateTimeOffset? statusAt = item.StatusAt;
			if (statusAt.HasValue)
			{
				DateTimeOffset valueOrDefault = statusAt.GetValueOrDefault();
				this.m_A.StatusSeen[item.Uid] = valueOrDefault.ToUnixTimeMilliseconds();
			}
		}
		this.m_A();
		A(State);
	}

	internal void a(DateTimeOffset P_0)
	{
		E CS_0024_003C_003E8__locals4 = new E();
		CS_0024_003C_003E8__locals4.A = P_0;
		global::C.S s = State;
		if (CS_0024_003C_003E8__locals4.A(s.MyStatusAt))
		{
			global::C.S s2 = s.A();
			s2.MyStatus = null;
			s2.MyStatusAt = null;
			s2.MyPhoto = false;
			s2.MyVideo = false;
			s2.MyOpeners = null;
			s2.MyComments = null;
			s = s2;
		}
		if (s.List.Any((FriendInfo friendInfo) => CS_0024_003C_003E8__locals4.A(friendInfo.StatusAt)))
		{
			global::C.S s3 = s.A();
			s3.Friends = s.List.Select(delegate(FriendInfo friendInfo)
			{
				if (CS_0024_003C_003E8__locals4.A(friendInfo.StatusAt))
				{
					FriendInfo friendInfo2 = friendInfo._003CClone_003E_0024();
					friendInfo2.Status = null;
					friendInfo2.StatusAt = null;
					friendInfo2.Photo = false;
					friendInfo2.Video = false;
					return friendInfo2;
				}
				return friendInfo;
			}).ToList();
			s = s3;
		}
		if ((object)s != State)
		{
			A(s);
		}
	}

	private IReadOnlyList<string> a(global::C.S P_0)
	{
		return (from friendInfo in P_0.List.Where(delegate(FriendInfo friendInfo)
			{
				if (friendInfo.HasStatus)
				{
					DateTimeOffset? statusAt = friendInfo.StatusAt;
					if (statusAt.HasValue)
					{
						DateTimeOffset valueOrDefault = statusAt.GetValueOrDefault();
						if (!P_0.a(friendInfo.Uid))
						{
							return valueOrDefault.ToUnixTimeMilliseconds() > this.m_A.StatusSeen.GetValueOrDefault(friendInfo.Uid);
						}
					}
				}
				return false;
			})
			orderby friendInfo.StatusAt descending
			select friendInfo.Uid).ToList();
	}

	private void F()
	{
		bool flag = G() < p.m_A;
		if (this.m_A != flag)
		{
			this.m_A = flag;
			this.m_A.SetActiveAsync(flag);
			a(flag);
			this.m_A?.Invoke(!flag);
		}
	}

	private string f()
	{
		if (!global::C.e.A(this.m_A.PetId))
		{
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be();
		}
		return this.m_A.PetId;
	}

	internal static TimeSpan G()
	{
		A a = new A
		{
			A = (uint)Marshal.SizeOf<A>()
		};
		if (!A(ref a))
		{
			return TimeSpan.Zero;
		}
		return TimeSpan.FromMilliseconds((uint)(Environment.TickCount - (int)a.a));
	}

	[DllImport("user32.dll", EntryPoint = "GetLastInputInfo")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool A(ref A P_0);
}

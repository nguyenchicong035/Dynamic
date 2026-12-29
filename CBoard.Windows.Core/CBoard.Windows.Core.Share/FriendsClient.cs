using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using A;
using a;

namespace CBoard.Windows.Core.Share;

public sealed class FriendsClient(ShareClient share, Uri shareOrigin, TimeProvider time) : IAsyncDisposable
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<JsonElement, FriendSticker> A;

		public static Func<JsonElement, FriendInfo> A;

		public static Func<JsonElement, FriendFileOffer> A;

		public static Func<JsonElement, StoryOpened> A;

		public static Func<JsonElement, StoryComment> A;

		public static Func<JsonElement, RemoteApproval> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<GardenPlotView, v<string, int, int, string>> A;

		public static Func<RemoteShareRoot, c<string, string, bool>> A;

		public static Func<JsonElement, bool> A;

		public static Func<JsonElement, IEnumerable<(string From, FriendSticker Sticker)>> A;

		public static Func<(string From, FriendSticker Sticker), bool> A;

		public static Func<(string From, FriendSticker Sticker), string> A;

		public static Func<IGrouping<string, (string From, FriendSticker Sticker)>, string> A;

		public static Func<(string From, FriendSticker Sticker), FriendSticker> A;

		public static Func<IGrouping<string, (string From, FriendSticker Sticker)>, IReadOnlyList<FriendSticker>> A;

		public static Func<(string From, FriendSticker Sticker), bool> a;

		public static Func<(string From, FriendSticker Sticker), NudgeReceived> A;

		public static Func<JsonElement, string> A;

		public static Func<JsonElement, bool> a;

		public static Func<JsonElement, string> a;

		public static Func<JsonElement, GardenPlotView> A;

		public static Func<GardenPlotView, bool> A;

		internal v<string, int, int, string> A(GardenPlotView P_0)
		{
			return new v<string, int, int, string>(P_0.State, P_0.Stage, P_0.Wilt, P_0.Species);
		}

		internal c<string, string, bool> A(RemoteShareRoot P_0)
		{
			return new c<string, string, bool>(P_0.Id, P_0.Name, P_0.Drive);
		}

		internal bool A(JsonElement P_0)
		{
			return FriendsClient.b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca()) != null;
		}

		internal IEnumerable<(string From, FriendSticker Sticker)> a(JsonElement P_0)
		{
			B b = new B
			{
				A = P_0
			};
			return FriendsClient.c(b.A, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kt()).Select(FriendsClient.c).OfType<FriendSticker>()
				.Select(b.A);
		}

		internal bool A((string From, FriendSticker Sticker) w)
		{
			return w.Sticker.Face != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CB();
		}

		internal string a((string From, FriendSticker Sticker) w)
		{
			return w.From;
		}

		internal string A(IGrouping<string, (string From, FriendSticker Sticker)> g)
		{
			return g.Key;
		}

		internal IReadOnlyList<FriendSticker> a(IGrouping<string, (string From, FriendSticker Sticker)> g)
		{
			return g.Select(((string From, FriendSticker Sticker) w) => w.Sticker).ToList();
		}

		internal FriendSticker B((string From, FriendSticker Sticker) w)
		{
			return w.Sticker;
		}

		internal bool b((string From, FriendSticker Sticker) w)
		{
			return w.Sticker.Face == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CB();
		}

		internal NudgeReceived C((string From, FriendSticker Sticker) w)
		{
			return new NudgeReceived(w.From, w.Sticker.Pet, w.Sticker.At);
		}

		internal string B(JsonElement P_0)
		{
			if (P_0.ValueKind != JsonValueKind.String)
			{
				return null;
			}
			return P_0.GetString();
		}

		internal bool b(JsonElement P_0)
		{
			return P_0.ValueKind == JsonValueKind.String;
		}

		internal string C(JsonElement P_0)
		{
			return P_0.GetString();
		}

		internal GardenPlotView c(JsonElement P_0)
		{
			string text = FriendsClient.b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CE());
			if (text != null)
			{
				int? num = FriendsClient.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CI());
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					num = FriendsClient.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kU());
					if (num.HasValue)
					{
						int valueOrDefault2 = num.GetValueOrDefault();
						return new GardenPlotView(text, valueOrDefault, valueOrDefault2, FriendsClient.b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ku()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kV());
					}
				}
			}
			return null;
		}

		internal bool a(GardenPlotView P_0)
		{
			return (object)P_0 != null;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public JsonElement A;

		internal (string From, FriendSticker Sticker) A(FriendSticker P_0)
		{
			return (From: b(this.A, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca()), Sticker: P_0);
		}
	}

	[CompilerGenerated]
	private ShareClient m_A = share;

	[CompilerGenerated]
	private Uri m_A = shareOrigin;

	[CompilerGenerated]
	private TimeProvider m_A = time;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(45L);

	private static readonly TimeSpan m_a = TimeSpan.FromSeconds(1L);

	private static readonly TimeSpan m_B = TimeSpan.FromMinutes(5L);

	private const int m_A = 1048576;

	public const string NudgeFace = "water";

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1, 1);

	private CancellationTokenSource? m_A;

	private Task? m_A;

	private ClientWebSocket? m_A;

	private bool m_A;

	[CompilerGenerated]
	private Action<FriendsMessage>? m_A;

	[CompilerGenerated]
	private Action<bool>? m_A;

	[CompilerGenerated]
	private bool m_a;

	[CompilerGenerated]
	private (string Id, string Name)? m_A;

	[CompilerGenerated]
	private IReadOnlyList<RemoteShareRoot>? m_A;

	[CompilerGenerated]
	private bool m_B;

	[CompilerGenerated]
	private TimeSpan m_b = FriendsClient.m_a;

	public bool Connected
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		private set
		{
			this.m_a = flag;
		}
	}

	public (string Id, string Name)? Device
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

	public IReadOnlyList<RemoteShareRoot>? RemoteRoots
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

	public bool Locked
	{
		[CompilerGenerated]
		get
		{
			return this.m_B;
		}
		[CompilerGenerated]
		private set
		{
			this.m_B = flag;
		}
	}

	internal TimeSpan Backoff
	{
		[CompilerGenerated]
		get
		{
			return this.m_b;
		}
		[CompilerGenerated]
		private set
		{
			this.m_b = timeSpan;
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

	public event Action<bool>? ConnectionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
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
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void Start()
	{
		if (this.m_A == null)
		{
			this.m_A = new CancellationTokenSource();
			this.m_A = Task.Run(() => A(this.m_A.Token));
		}
	}

	public async Task StopAsync()
	{
		CancellationTokenSource cancellationTokenSource = this.m_A;
		if (cancellationTokenSource != null)
		{
			this.m_A = null;
			await cancellationTokenSource.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				await (this.m_A ?? Task.CompletedTask).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			cancellationTokenSource.Dispose();
		}
	}

	public ValueTask DisposeAsync()
	{
		return new ValueTask(StopAsync());
	}

	public Task SendStickerAsync(string to, string pet, string face)
	{
		return A(new T<string, string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BX(), to, pet, face));
	}

	public Task SendGardenAsync(GardenSnapshot? garden, bool off = false)
	{
		return A(new t<string, object, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bx(), GardenJson(garden), off));
	}

	public Task VisitAsync(string uid)
	{
		return A(new U<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BY(), uid));
	}

	public Task NudgeAsync(string to, string pet)
	{
		return A(new u<string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.By(), to, pet));
	}

	public static object? GardenJson(GardenSnapshot? garden)
	{
		if ((object)garden != null)
		{
			return new V<IEnumerable<v<string, int, int, string>>, int, string, string, string>(garden.Plots.Select((GardenPlotView P_0) => new v<string, int, int, string>(P_0.State, P_0.Stage, P_0.Wilt, P_0.Species)), garden.Current, A(garden.Today), garden.Since.ToString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BZ(), CultureInfo.InvariantCulture), garden.Ground);
		}
		return null;
	}

	public Task SendGardenSyncAsync(string day, string device, object? claim, object ops)
	{
		return A(new W<string, string, string, object, object>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bz(), day, device, claim, ops));
	}

	public Task SetStatusAsync(string text)
	{
		return A(new J<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA(), text));
	}

	public Task AskCommentsAsync(string uid)
	{
		return A(new U<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ba(), uid));
	}

	public Task CommentAsync(string uid, string text, string nonce)
	{
		return A(new w<string, string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bB(), uid, text, nonce));
	}

	public Task UncommentAsync(string uid, long id)
	{
		return A(new X<string, string, long>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bb(), uid, id));
	}

	public Task SendFileAsync(string to, string code)
	{
		return A(new x<string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC(), to, code));
	}

	public Task SendToPhoneAsync(string code)
	{
		return A(new Y<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bc(), code));
	}

	public Task SetActiveAsync(bool active)
	{
		this.m_A = active;
		return A(new y<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bD(), active ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bE() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bd()));
	}

	public Task SetShowActiveAsync(bool show)
	{
		return A(new Z<string, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bD(), show));
	}

	public Task AskActiveAsync()
	{
		return A(new z<string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.be()));
	}

	public Task SendDeviceAsync()
	{
		(string, string)? device = Device;
		if (device.HasValue)
		{
			(string, string) valueOrDefault = device.GetValueOrDefault();
			return A(A(valueOrDefault));
		}
		return Task.CompletedTask;
	}

	public Task SetLockedAsync(bool locked)
	{
		Locked = locked;
		return A(new A<string, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bF(), locked));
	}

	public Task SendRemoteAsync(object frame)
	{
		return A(frame);
	}

	public Task ApproveAsync(string sref, bool allow)
	{
		return A(new a<string, string, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bf(), sref, allow));
	}

	public Task RevokeAsync(string? sref)
	{
		if (sref != null)
		{
			return A(new b<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bG(), sref));
		}
		return A(new B<string, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bG(), all: true));
	}

	public Task AskSessionsAsync()
	{
		return A(new z<string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bg()));
	}

	private object A((string Id, string Name) device)
	{
		IReadOnlyList<RemoteShareRoot> remoteRoots = RemoteRoots;
		if (remoteRoots == null)
		{
			return new D<string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bH(), device.Id, device.Name);
		}
		return new C<string, string, string, bool, IEnumerable<c<string, string, bool>>>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bH(), device.Id, device.Name, remote: true, remoteRoots.Select((RemoteShareRoot P_0) => new c<string, string, bool>(P_0.Id, P_0.Name, P_0.Drive)));
	}

	private async Task A(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			bool flag = false;
			try
			{
				flag = await a(P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException) when (P_0.IsCancellationRequested)
			{
				break;
			}
			catch (Exception)
			{
			}
			finally
			{
				A(false);
			}
			TimeSpan delay = (flag ? FriendsClient.m_B : Backoff);
			Backoff = TimeSpan.FromTicks(Math.Min(Backoff.Ticks * 2, FriendsClient.m_B.Ticks));
			try
			{
				await Task.Delay(delay, this.time, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private async Task<bool> a(CancellationToken P_0)
	{
		using ClientWebSocket clientWebSocket = new ClientWebSocket();
		clientWebSocket.Options.CollectHttpResponseDetails = true;
		clientWebSocket.Options.KeepAliveInterval = TimeSpan.Zero;
		ClientWebSocketOptions options = clientWebSocket.Options;
		string text = await this.share.GetTokenAsync(P_0).ConfigureAwait(continueOnCapturedContext: false);
		options.SetRequestHeader(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kv(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kW() + text);
		Uri uri = new UriBuilder(new Uri(this.shareOrigin, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kw()))
		{
			Scheme = ((this.shareOrigin.Scheme == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kX()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kY() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kx())
		}.Uri;
		try
		{
			await clientWebSocket.ConnectAsync(uri, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (WebSocketException)
		{
			switch (clientWebSocket.HttpStatusCode)
			{
			case HttpStatusCode.Unauthorized:
				this.share.ForgetToken();
				throw;
			case HttpStatusCode.Forbidden:
			case HttpStatusCode.TooManyRequests:
				return true;
			default:
				throw;
			}
		}
		this.m_A = clientWebSocket;
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_0);
		Task task = B(cancellationTokenSource.Token);
		try
		{
			await A(clientWebSocket, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			this.m_A = null;
			await cancellationTokenSource.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
			await task.ConfigureAwait(continueOnCapturedContext: false);
		}
		return false;
	}

	private async Task A(ClientWebSocket P_0, CancellationToken P_1)
	{
		byte[] array = new byte[16384];
		using MemoryStream memoryStream = new MemoryStream();
		while (P_0.State == WebSocketState.Open)
		{
			WebSocketReceiveResult webSocketReceiveResult = await P_0.ReceiveAsync(array, P_1).ConfigureAwait(continueOnCapturedContext: false);
			if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
			{
				await P_0.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				break;
			}
			memoryStream.Write(array, 0, webSocketReceiveResult.Count);
			if (memoryStream.Length > 1048576)
			{
				throw new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ky());
			}
			if (!webSocketReceiveResult.EndOfMessage)
			{
				continue;
			}
			string text = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			memoryStream.SetLength(0L);
			FriendsMessage friendsMessage = a(text);
			if ((object)friendsMessage == null)
			{
				continue;
			}
			if (friendsMessage is FriendsHello)
			{
				Backoff = FriendsClient.m_a;
				A(true);
				await A(new y<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bD(), this.m_A ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bE() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bd())).ConfigureAwait(continueOnCapturedContext: false);
				(string, string)? device = Device;
				if (device.HasValue)
				{
					(string, string) valueOrDefault = device.GetValueOrDefault();
					await A(A(valueOrDefault)).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (Locked)
				{
					await A(new A<string, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bF(), locked: true)).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			this.m_A?.Invoke(friendsMessage);
		}
	}

	private async Task B(CancellationToken P_0)
	{
		_ = 1;
		try
		{
			while (true)
			{
				await Task.Delay(FriendsClient.m_A, this.time, P_0).ConfigureAwait(continueOnCapturedContext: false);
				await A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eu()).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private Task A(object P_0)
	{
		return A(JsonSerializer.Serialize(P_0));
	}

	private async Task A(string P_0)
	{
		ClientWebSocket clientWebSocket = this.m_A;
		if (clientWebSocket == null || clientWebSocket.State != WebSocketState.Open)
		{
			return;
		}
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await clientWebSocket.SendAsync(Encoding.UTF8.GetBytes(P_0), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is WebSocketException || ex is ObjectDisposedException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
		finally
		{
			this.m_A.Release();
		}
	}

	private void A(bool P_0)
	{
		if (Connected != P_0)
		{
			Connected = P_0;
			this.m_A?.Invoke(P_0);
		}
	}

	internal static FriendsMessage? a(string P_0)
	{
		if (P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bh())
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			List<(string, FriendSticker)> source = (from jsonElement in FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bI())
				where b(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca()) != null
				select jsonElement).SelectMany(delegate(JsonElement jsonElement)
			{
				B b = new B();
				b.A = jsonElement;
				return FriendsClient.c(b.A, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kt()).Select(FriendsClient.c).OfType<FriendSticker>()
					.Select(b.A);
			}).ToList();
			string text = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
			FriendsMessage result;
			if (text != null)
			{
				switch (text.Length)
				{
				case 5:
					break;
				case 9:
					goto IL_0109;
				case 6:
					goto IL_0147;
				case 8:
					goto IL_018a;
				case 7:
					goto IL_01b4;
				case 11:
					goto IL_01d5;
				case 4:
					goto IL_0213;
				case 12:
					goto IL_0234;
				case 3:
					goto IL_048c;
				default:
					goto IL_0e72;
				}
				switch (text[0])
				{
				case 'h':
					break;
				case 'v':
					goto IL_026b;
				case 'i':
					goto IL_0281;
				case 'e':
					goto IL_0297;
				default:
					goto IL_0e72;
				}
				if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bJ())
				{
					result = new FriendsHello(FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bT()).Select(B).OfType<FriendInfo>()
						.ToList(), (from w in source
						where w.Sticker.Face != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CB()
						group w by w.From).ToDictionary((Func<IGrouping<string, (string, FriendSticker)>, string>)((IGrouping<string, (string From, FriendSticker Sticker)> g) => g.Key), (Func<IGrouping<string, (string, FriendSticker)>, IReadOnlyList<FriendSticker>>)((IGrouping<string, (string From, FriendSticker Sticker)> g) => g.Select(((string From, FriendSticker Sticker) w) => w.Sticker).ToList())), FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bt()).Select(D).OfType<FriendFileOffer>()
						.ToList(), !rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bU(), out var value) || value.ValueKind != JsonValueKind.False, rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA(), out var value2) ? b(value2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA()) : null, rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA(), out value2) ? C(value2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bu()) : ((DateTimeOffset?)null), rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA(), out value2) && B(value2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bV()), rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA(), out value2) && B(value2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bv()), (from w in source
						where w.Sticker.Face == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CB()
						select new NudgeReceived(w.From, w.Sticker.Pet, w.Sticker.At)).ToList(), FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bW()).Select(A).OfType<StoryOpened>()
						.ToList(), FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ba()).Select(a).OfType<StoryComment>()
						.ToList(), B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BG()), b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bw()), FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bX()).Select(K.a).OfType<RemoteApproval>()
						.ToList());
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_01b4:
			char c = text[0];
			if (c != 'c')
			{
				if (c == 's' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BX())
				{
					string text2 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca());
					if (text2 != null)
					{
						FriendSticker friendSticker = FriendsClient.c(rootElement);
						if ((object)friendSticker != null && friendSticker.Face == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CB())
						{
							result = new NudgeReceived(text2, friendSticker.Pet, friendSticker.At);
							goto IL_0e7a;
						}
					}
					string text3 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca());
					if (text3 != null)
					{
						FriendSticker friendSticker2 = FriendsClient.c(rootElement);
						if ((object)friendSticker2 != null)
						{
							result = new StickerReceived(text3, friendSticker2);
							goto IL_0e7a;
						}
					}
				}
			}
			else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bB())
			{
				string text4 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
				if (text4 != null && rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bB(), out var value3))
				{
					StoryComment storyComment = a(value3);
					if ((object)storyComment != null)
					{
						result = new CommentAdded(text4, storyComment);
						goto IL_0e7a;
					}
				}
			}
			goto IL_0e72;
			IL_0384:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bO())
			{
				FriendInfo friendInfo = B(rootElement);
				if ((object)friendInfo != null)
				{
					result = new FriendChanged(friendInfo);
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_08c3:
			string text5 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
			if (text5 != null)
			{
				long? num = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
				if (num.HasValue)
				{
					long valueOrDefault = num.GetValueOrDefault();
					result = new CommentRemoved(text5, valueOrDefault);
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_0147:
			switch (text[0])
			{
			case 'p':
				break;
			case 'o':
				goto IL_032c;
			case 'g':
				goto IL_0342;
			case 'n':
				goto IL_0358;
			case 's':
				goto IL_036e;
			case 'f':
				goto IL_0384;
			default:
				goto IL_0e72;
			}
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bm()))
			{
				goto IL_0e72;
			}
			result = new PhonePaired(b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
			goto IL_0e7a;
			IL_01d5:
			c = text[0];
			if ((uint)c <= 103u)
			{
				if (c != 'a')
				{
					if (c == 'g' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bq())
					{
						string text6 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
						if (text6 != null && rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CG(), out var value4) && value4.ValueKind == JsonValueKind.Number && value4.TryGetInt64(out var value5))
						{
							result = new GardenStateReceived(text6, value5, (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bx(), out var value6) && value6.ValueKind == JsonValueKind.Object) ? value6.GetRawText() : null, (from jsonElement in FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cg())
								where jsonElement.ValueKind == JsonValueKind.String
								select jsonElement.GetString()).ToList());
							goto IL_0e7a;
						}
					}
				}
				else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bR())
				{
					result = AgentFrames.b(rootElement);
					goto IL_0e7a;
				}
			}
			else if (c != 't')
			{
				if (c == 'u' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bp())
				{
					goto IL_08c3;
				}
			}
			else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bQ())
			{
				string text7 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf());
				if (text7 != null)
				{
					result = new PhoneFileSent(text7, B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cd()));
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_048c:
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.be()))
			{
				goto IL_0e72;
			}
			result = new ActiveFriends((from jsonElement in FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bE())
				select (jsonElement.ValueKind != JsonValueKind.String) ? null : jsonElement.GetString()).OfType<string>().ToList());
			goto IL_0e7a;
			IL_026b:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BY())
			{
				string text8 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
				if (text8 != null)
				{
					result = new GardenVisit(text8, C(rootElement), C(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()), B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bb()), C(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CC()));
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_0297:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK())
			{
				string text9 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf());
				if (text9 != null)
				{
					result = new FriendsError(text9, b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cc()));
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_0281:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bj())
			{
				string text10 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
				if (text10 != null)
				{
					string text11 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bH());
					if (text11 != null)
					{
						result = new PhoneInboxReady(text10, text11, b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CF(), out var value7) && value7.ValueKind == JsonValueKind.Number && value7.TryGetInt32(out var value8)) ? value8 : 0);
						goto IL_0e7a;
					}
				}
			}
			goto IL_0e72;
			IL_0213:
			c = text[0];
			if (c != 'f')
			{
				if (c == 's' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.br())
				{
					string text12 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cc());
					if (text12 != null)
					{
						string to = text12;
						JsonElement value9;
						bool flag = rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cd(), out value9);
						if (flag)
						{
							JsonValueKind valueKind = value9.ValueKind;
							bool flag2 = valueKind - 5 <= JsonValueKind.Object;
							flag = flag2;
						}
						result = new Delivered(to, flag ? new bool?(value9.GetBoolean()) : ((bool?)null));
						goto IL_0e7a;
					}
				}
			}
			else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC())
			{
				result = D(rootElement);
				goto IL_0e7a;
			}
			goto IL_0e72;
			IL_0358:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bn())
			{
				string text13 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cc());
				if (text13 != null)
				{
					DateTimeOffset? dateTimeOffset = C(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb());
					if (dateTimeOffset.HasValue)
					{
						DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
						dateTimeOffset = C(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CD());
						if (dateTimeOffset.HasValue)
						{
							DateTimeOffset valueOrDefault3 = dateTimeOffset.GetValueOrDefault();
							string to = text13;
							bool flag2 = B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.br());
							JsonElement value10;
							bool flag = rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cd(), out value10);
							if (flag)
							{
								JsonValueKind valueKind = value10.ValueKind;
								bool flag3 = valueKind - 5 <= JsonValueKind.Object;
								flag = flag3;
							}
							result = new NudgeResult(to, flag2, flag ? new bool?(value10.GetBoolean()) : ((bool?)null), valueOrDefault2, valueOrDefault3);
							goto IL_0e7a;
						}
					}
				}
			}
			goto IL_0e72;
			IL_0e72:
			result = K.A(rootElement);
			goto IL_0e7a;
			IL_0e7a:
			return result;
			IL_036e:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA())
			{
				string text14 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
				if (text14 != null)
				{
					result = new StatusChanged(text14, b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA()), C(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bu()), B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bV()), B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bv()));
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_0234:
			c = text[0];
			if (c != 'a')
			{
				if (c == 'c' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bS())
				{
					string text15 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf());
					if (text15 != null)
					{
						result = new CommentRefused(text15, b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cc()), b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CA()));
						goto IL_0e7a;
					}
				}
			}
			else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bs())
			{
				result = AgentFrames.a(rootElement);
				goto IL_0e7a;
			}
			goto IL_0e72;
			IL_018a:
			c = text[0];
			if (c != 'a')
			{
				if (c != 'c')
				{
					if (c == 'u' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bo())
					{
						string text16 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
						if (text16 != null)
						{
							result = new FriendRemoved(text16);
							goto IL_0e7a;
						}
					}
				}
				else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ba())
				{
					string text17 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
					if (text17 != null)
					{
						result = new CommentsLoaded(text17, B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz()), FriendsClient.c(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ba()).Select(a).OfType<StoryComment>()
							.ToList());
						goto IL_0e7a;
					}
				}
			}
			else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bP())
			{
				result = AgentFrames.A(rootElement);
				goto IL_0e7a;
			}
			goto IL_0e72;
			IL_032c:
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bN()))
			{
				goto IL_0e72;
			}
			result = A(rootElement);
			goto IL_0e7a;
			IL_0342:
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bx())
			{
				string text18 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
				if (text18 != null)
				{
					result = new FriendGardenChanged(text18, b(rootElement));
					goto IL_0e7a;
				}
			}
			goto IL_0e72;
			IL_0109:
			c = text[0];
			if ((uint)c <= 99u)
			{
				if (c != 'a')
				{
					if (c == 'c' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bl())
					{
						string text19 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
						if (text19 != null && rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bB(), out var value11))
						{
							StoryComment storyComment2 = a(value11);
							if ((object)storyComment2 != null)
							{
								result = new CommentAdded(text19, storyComment2, b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CA()), Mine: true);
								goto IL_0e7a;
							}
						}
					}
				}
				else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bM())
				{
					result = AgentFrames.B(rootElement);
					goto IL_0e7a;
				}
			}
			else if (c != 'p')
			{
				if (c == 'u' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bb())
				{
					goto IL_08c3;
				}
			}
			else
			{
				if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bk())
				{
					result = new PhoneSeen(b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
					goto IL_0e7a;
				}
				if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bL())
				{
					string text20 = b(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CE());
					if (text20 != null)
					{
						result = new PhotoCodeProgress(text20, (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ce(), out var value12) && value12.ValueKind == JsonValueKind.Number && value12.TryGetInt32(out var value13)) ? new int?(Math.Clamp(value13, 0, 100)) : ((int?)null), B(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bv()));
						goto IL_0e7a;
					}
				}
			}
			goto IL_0e72;
		}
		catch (Exception ex) when (((ex is JsonException || ex is InvalidOperationException || ex is FormatException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static StoryOpened? A(JsonElement P_0)
	{
		string text = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
		if (text != null)
		{
			DateTimeOffset? dateTimeOffset = C(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb());
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				return new StoryOpened(text, valueOrDefault);
			}
		}
		return null;
	}

	private static StoryComment? a(JsonElement P_0)
	{
		long? num = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
		if (num.HasValue)
		{
			long valueOrDefault = num.GetValueOrDefault();
			string text = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
			if (text != null)
			{
				string text2 = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
				if (text2 != null && text2.Length > 0)
				{
					DateTimeOffset? dateTimeOffset = C(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb());
					if (dateTimeOffset.HasValue)
					{
						DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
						return new StoryComment(valueOrDefault, text, b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()), b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ch()), text2, valueOrDefault2);
					}
				}
			}
		}
		return null;
	}

	private static long? A(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2))
		{
			return null;
		}
		return value2;
	}

	internal static FriendInfo? B(JsonElement P_0)
	{
		string text = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ());
		if (text == null)
		{
			return null;
		}
		return new FriendInfo(text, b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()), b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ch()), b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA()), C(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bu()), B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bV()), B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bv()), b(P_0));
	}

	private static FriendGarden? b(JsonElement P_0)
	{
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bx(), out var value))
		{
			int? num = a(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CI());
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				GardenPace? gardenPace = B(b(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ci()));
				if (gardenPace.HasValue)
				{
					GardenPace valueOrDefault2 = gardenPace.GetValueOrDefault();
					return new FriendGarden(valueOrDefault, valueOrDefault2);
				}
			}
		}
		return null;
	}

	private static GardenSnapshot? C(JsonElement P_0)
	{
		if (P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bx(), out var value))
		{
			int? num = a(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CJ());
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				GardenPace? gardenPace = B(b(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ci()));
				if (gardenPace.HasValue)
				{
					GardenPace valueOrDefault2 = gardenPace.GetValueOrDefault();
					if (DateOnly.TryParseExact(b(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cj()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BZ(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
					{
						List<GardenPlotView> list = c(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CK()).Select(delegate(JsonElement jsonElement)
						{
							string text = b(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CE());
							if (text != null)
							{
								int? num2 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CI());
								if (num2.HasValue)
								{
									int valueOrDefault3 = num2.GetValueOrDefault();
									num2 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kU());
									if (num2.HasValue)
									{
										int valueOrDefault4 = num2.GetValueOrDefault();
										return new GardenPlotView(text, valueOrDefault3, valueOrDefault4, b(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ku()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kV());
									}
								}
							}
							return (GardenPlotView)null;
						}).ToList();
						if (list.Count <= 0 || valueOrDefault >= list.Count || !list.All((GardenPlotView gardenPlotView) => (object)gardenPlotView != null))
						{
							return null;
						}
						return new GardenSnapshot(list, valueOrDefault, valueOrDefault2, result, (b(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ck()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CL()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CL() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cl());
					}
				}
			}
		}
		return null;
	}

	private static GardenPace? B(string? P_0)
	{
		if (!(P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CM()))
		{
			if (!(P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cm()))
			{
				if (P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CN())
				{
					return GardenPace.Goal;
				}
				return null;
			}
			return GardenPace.Thirsty;
		}
		return GardenPace.Ok;
	}

	private static string A(GardenPace P_0)
	{
		return P_0 switch
		{
			GardenPace.Thirsty => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cm(), 
			GardenPace.Goal => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CN(), 
			_ => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CM(), 
		};
	}

	private static int? a(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			return null;
		}
		return value2;
	}

	private static bool B(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	private static FriendSticker? c(JsonElement P_0)
	{
		string text = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cn());
		if (text != null)
		{
			string text2 = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CO());
			if (text2 != null)
			{
				return new FriendSticker(text, text2, C(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()) ?? DateTimeOffset.UtcNow);
			}
		}
		return null;
	}

	private static FriendFileOffer? D(JsonElement P_0)
	{
		string text = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ca());
		if (text != null)
		{
			string text2 = b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf());
			if (text2 != null)
			{
				DateTimeOffset? dateTimeOffset = C(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co());
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
					JsonElement value;
					long value2;
					return new FriendFileOffer(text, text2, b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC(), (P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CP(), out value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out value2)) ? value2 : 0, valueOrDefault, b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
				}
			}
		}
		return null;
	}

	private static string? b(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static DateTimeOffset? C(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2) || value2 < DateTimeOffset.MinValue.ToUnixTimeMilliseconds() || value2 > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())
		{
			return null;
		}
		return DateTimeOffset.FromUnixTimeMilliseconds(value2);
	}

	private static IEnumerable<JsonElement> c(JsonElement P_0, string P_1)
	{
		JsonElement value;
		return (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out value) && value.ValueKind == JsonValueKind.Array) ? value.EnumerateArray() : default(JsonElement.ArrayEnumerator);
	}

	[CompilerGenerated]
	private Task? A()
	{
		return A(this.m_A.Token);
	}
}

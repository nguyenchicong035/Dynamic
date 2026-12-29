using System;
using System.Collections.Generic;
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

namespace CBoard.Windows.Core.Share;

public sealed class IncenseRoomSocket(ShareClient share, Uri shareOrigin, string code, TimeProvider time) : IAsyncDisposable
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<JsonElement, IncensePerson> A;

		public static Func<JsonElement, IncenseStick> A;
	}

	[CompilerGenerated]
	private sealed class a
	{
		public TimeSpan A;

		public Action A;

		internal void A()
		{
			this.A = IncenseRoomSocket.m_a;
		}
	}

	[CompilerGenerated]
	private ShareClient m_A = share;

	[CompilerGenerated]
	private Uri m_A = shareOrigin;

	[CompilerGenerated]
	private string m_A = code;

	[CompilerGenerated]
	private TimeProvider m_A = time;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(45L);

	private static readonly TimeSpan m_a = TimeSpan.FromSeconds(1L);

	private static readonly TimeSpan m_B = TimeSpan.FromMinutes(1L);

	private const int m_A = 1048576;

	private CancellationTokenSource? m_A;

	private Task? m_A;

	[CompilerGenerated]
	private Action<RoomMessage>? m_A;

	[CompilerGenerated]
	private Action<bool>? m_A;

	public event Action<RoomMessage>? Received
	{
		[CompilerGenerated]
		add
		{
			Action<RoomMessage> action = this.m_A;
			Action<RoomMessage> action2;
			do
			{
				action2 = action;
				Action<RoomMessage> value2 = (Action<RoomMessage>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RoomMessage> action = this.m_A;
			Action<RoomMessage> action2;
			do
			{
				action2 = action;
				Action<RoomMessage> value2 = (Action<RoomMessage>)Delegate.Remove(action2, value);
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

	public async ValueTask DisposeAsync()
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

	private async Task A(CancellationToken P_0)
	{
		TimeSpan A = IncenseRoomSocket.m_a;
		HttpStatusCode httpStatusCode = default(HttpStatusCode);
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				using ClientWebSocket clientWebSocket = new ClientWebSocket();
				clientWebSocket.Options.CollectHttpResponseDetails = true;
				clientWebSocket.Options.KeepAliveInterval = TimeSpan.Zero;
				ClientWebSocketOptions options = clientWebSocket.Options;
				string text = await this.share.GetTokenAsync(P_0).ConfigureAwait(continueOnCapturedContext: false);
				options.SetRequestHeader(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kv(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kW() + text);
				Uri uri = new UriBuilder(new Uri(this.shareOrigin, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dB() + Uri.EscapeDataString(this.code) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lw()))
				{
					Scheme = ((this.shareOrigin.Scheme == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kX()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kY() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kx())
				}.Uri;
				try
				{
					await clientWebSocket.ConnectAsync(uri, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (WebSocketException) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					httpStatusCode = clientWebSocket.HttpStatusCode;
					return (((uint)(httpStatusCode - 403) <= 1u || httpStatusCode == HttpStatusCode.Gone) ? 1 : 0) != 0;
				}).Invoke())
				{
					this.m_A?.Invoke((clientWebSocket.HttpStatusCode == HttpStatusCode.Forbidden) ? ((RoomMessage)new RoomKicked()) : ((RoomMessage)new RoomGone()));
					break;
				}
				catch (WebSocketException) when (clientWebSocket.HttpStatusCode == HttpStatusCode.Unauthorized)
				{
					this.share.ForgetToken();
					throw;
				}
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_0);
				Task task = IncenseRoomSocket.A(clientWebSocket, cancellationTokenSource.Token);
				try
				{
					if (await this.A(clientWebSocket, delegate
					{
						A = IncenseRoomSocket.m_a;
					}, P_0).ConfigureAwait(continueOnCapturedContext: false))
					{
						break;
					}
				}
				finally
				{
					await cancellationTokenSource.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
					await task.ConfigureAwait(continueOnCapturedContext: false);
				}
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
				this.m_A?.Invoke(obj: false);
			}
			try
			{
				await Task.Delay(A, this.time, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			A = TimeSpan.FromTicks(Math.Min(A.Ticks * 2, IncenseRoomSocket.m_B.Ticks));
		}
	}

	private async Task<bool> A(ClientWebSocket P_0, Action P_1, CancellationToken P_2)
	{
		byte[] array = new byte[16384];
		using MemoryStream memoryStream = new MemoryStream();
		while (P_0.State == WebSocketState.Open)
		{
			WebSocketReceiveResult webSocketReceiveResult = await P_0.ReceiveAsync(array, P_2).ConfigureAwait(continueOnCapturedContext: false);
			if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
			{
				await P_0.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				bool num = webSocketReceiveResult.CloseStatusDescription == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lv();
				if (num)
				{
					this.m_A?.Invoke(new RoomKicked());
				}
				return num;
			}
			memoryStream.Write(array, 0, webSocketReceiveResult.Count);
			if (memoryStream.Length > 1048576)
			{
				throw new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LW());
			}
			if (!webSocketReceiveResult.EndOfMessage)
			{
				continue;
			}
			string text = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			memoryStream.SetLength(0L);
			RoomMessage roomMessage = A(text);
			if ((object)roomMessage != null)
			{
				if (roomMessage is RoomHello)
				{
					P_1();
					this.m_A?.Invoke(obj: true);
				}
				this.m_A?.Invoke(roomMessage);
				if ((roomMessage is RoomKicked || roomMessage is RoomGone) ? true : false)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static async Task A(ClientWebSocket P_0, CancellationToken P_1)
	{
		_ = 1;
		try
		{
			while (true)
			{
				await Task.Delay(IncenseRoomSocket.m_A, P_1).ConfigureAwait(continueOnCapturedContext: false);
				await P_0.SendAsync("ping"u8.ToArray(), WebSocketMessageType.Text, endOfMessage: true, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (WebSocketException)
		{
		}
	}

	internal static RoomMessage? A(string P_0)
	{
		if (P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bh())
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			string text = rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()).GetString();
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bJ()))
			{
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cG()))
				{
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cg()))
					{
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cH()))
						{
							if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz())
							{
								return new RoomGone();
							}
							return null;
						}
						return new RoomKicked();
					}
					return new RoomRemoved(rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ()).GetString() ?? string.Empty);
				}
				return new RoomLit(a(rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ck())), B(rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cL())));
			}
			return new RoomHello(A(rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ch())), TimeSpan.FromMilliseconds(rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cI()).GetDouble()), rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()).GetString() ?? string.Empty, rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ci()).GetString() ?? string.Empty, rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cJ()).GetString() ?? string.Empty, rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cj()).EnumerateArray().Select(B)
				.ToList(), rootElement.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cK()).EnumerateArray().Select(a)
				.ToList());
		}
		catch (Exception ex) when (((ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException || ex is FormatException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static DateTimeOffset A(JsonElement P_0)
	{
		return DateTimeOffset.FromUnixTimeMilliseconds(P_0.GetInt64());
	}

	private static string? A(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static IncenseStick a(JsonElement P_0)
	{
		return new IncenseStick(P_0.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd()).GetInt64(), P_0.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ()).GetString() ?? string.Empty, A(P_0.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cl())), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cM()));
	}

	private static IncensePerson B(JsonElement P_0)
	{
		return new IncensePerson(P_0.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bZ()).GetString() ?? string.Empty, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ch()), P_0.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cK()).GetInt32(), A(P_0.GetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cm())));
	}

	[CompilerGenerated]
	private Task? A()
	{
		return A(this.m_A.Token);
	}
}

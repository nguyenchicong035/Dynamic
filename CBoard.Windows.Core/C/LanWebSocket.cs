using System;
using System.Buffers;
using System.IO;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Protocol;

namespace C;

internal sealed class T(WebSocket socket) : ILanSocket, IAsyncDisposable
{
	[CompilerGenerated]
	private WebSocket A = socket;

	private static readonly UTF8Encoding A = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	private readonly SemaphoreSlim A = new SemaphoreSlim(1, 1);

	public async Task SendAsync(string json, CancellationToken cancellationToken)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		await this.A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await this.socket.SendAsync(bytes, WebSocketMessageType.Text, endOfMessage: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			this.A.Release();
		}
	}

	public async Task<string?> ReceiveAsync(CancellationToken cancellationToken)
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(8192);
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			WebSocketReceiveResult webSocketReceiveResult;
			do
			{
				webSocketReceiveResult = await this.socket.ReceiveAsync(array, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
				{
					return null;
				}
				if (webSocketReceiveResult.MessageType != WebSocketMessageType.Text)
				{
					throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oT());
				}
				memoryStream.Write(array, 0, webSocketReceiveResult.Count);
				if (memoryStream.Length > 524288)
				{
					throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eT());
				}
			}
			while (!webSocketReceiveResult.EndOfMessage);
			try
			{
				return T.A.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			}
			catch (DecoderFallbackException)
			{
				throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ot());
			}
		}
		catch (WebSocketException)
		{
			return null;
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	public async Task CloseAsync()
	{
		try
		{
			WebSocketState state = this.socket.State;
			if ((state == WebSocketState.Open || state == WebSocketState.CloseReceived) ? true : false)
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(2L));
				await this.socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex) when (((ex is WebSocketException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is IOException) ? 1 : 0) != 0)
		{
		}
	}

	public ValueTask DisposeAsync()
	{
		this.socket.Dispose();
		this.A.Dispose();
		return ValueTask.CompletedTask;
	}
}

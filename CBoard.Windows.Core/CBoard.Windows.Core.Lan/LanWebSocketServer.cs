using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using C;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Protocol;
using a;

namespace CBoard.Windows.Core.Lan;

public sealed class LanWebSocketServer : IAsyncDisposable
{
	[CompilerGenerated]
	private sealed class A
	{
		public TcpClient A;

		public LanWebSocketServer A;

		internal Task? A()
		{
			return this.A.A(this.A);
		}
	}

	private const int m_A = 16;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(5L);

	private readonly TcpListener m_A;

	private readonly Func<ILanSocket, CancellationToken, Task> m_A;

	private readonly ICompanionLog m_A;

	private readonly CancellationTokenSource m_A = new CancellationTokenSource();

	private readonly Task m_A;

	private int a;

	[CompilerGenerated]
	private readonly int B;

	public int Port
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
	}

	private LanWebSocketServer(TcpListener listener, Func<ILanSocket, CancellationToken, Task> onConnection, ICompanionLog log)
	{
		this.m_A = listener;
		this.m_A = onConnection;
		this.m_A = log;
		this.B = ((IPEndPoint)listener.LocalEndpoint).Port;
		this.m_A = Task.Run((Func<Task?>)A);
	}

	public static LanWebSocketServer Start(IPAddress bindAddress, int preferredPort, Func<ILanSocket, CancellationToken, Task> onConnection, ICompanionLog log)
	{
		foreach (int item in new int[2] { preferredPort, 0 }.Distinct())
		{
			TcpListener tcpListener = new TcpListener(bindAddress, item);
			try
			{
				tcpListener.Start(16);
				return new LanWebSocketServer(tcpListener, onConnection, log);
			}
			catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
			{
				tcpListener.Stop();
				log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fn(), ex);
			}
		}
		throw new LanUnavailableException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FO());
	}

	private async Task A()
	{
		while (!this.m_A.IsCancellationRequested)
		{
			TcpClient A;
			try
			{
				A = await this.m_A.AcceptTcpClientAsync(this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2) when (((ex2 is SocketException || ex2 is ObjectDisposedException) ? 1 : 0) != 0)
			{
				if (this.m_A.IsCancellationRequested)
				{
					break;
				}
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nc(), ex2);
				continue;
			}
			if (Interlocked.Increment(ref this.a) > 16)
			{
				Interlocked.Decrement(ref this.a);
				A.Dispose();
			}
			else
			{
				Task.Run(() => this.A(A));
			}
		}
	}

	private async Task A(TcpClient P_0)
	{
		_ = 5;
		try
		{
			using (P_0)
			{
				P_0.NoDelay = true;
				NetworkStream stream = P_0.GetStream();
				string text = await A(stream).ConfigureAwait(continueOnCapturedContext: false);
				if (text == null)
				{
					await stream.WriteAsync(L.A, this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				await stream.WriteAsync(L.a(text), this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
				WebSocket socket = WebSocket.CreateFromStream(stream, new WebSocketCreationOptions
				{
					IsServer = true,
					KeepAliveInterval = TimeSpan.Zero
				});
				await using T t = new T(socket);
				try
				{
					await this.m_A(t, this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					await t.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		catch (Exception ex) when (((ex is OperationCanceledException || ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is ProtocolException || ex is WebSocketException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
		catch (Exception exception)
		{
			this.m_A.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nD(), exception);
		}
		finally
		{
			Interlocked.Decrement(ref this.a);
		}
	}

	private async Task<string?> A(NetworkStream P_0)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.m_A.Token);
		cancellationTokenSource.CancelAfter(LanWebSocketServer.m_A);
		byte[] array = new byte[8192];
		int num = 0;
		try
		{
			while (num < array.Length)
			{
				int num2 = await P_0.ReadAsync(array.AsMemory(num), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (num2 == 0)
				{
					return null;
				}
				num += num2;
				int num3 = ((ReadOnlySpan<byte>)array.AsSpan(0, num)).IndexOf("\r\n\r\n"u8);
				if (num3 >= 0)
				{
					if (num != num3 + 4)
					{
						return null;
					}
					string text;
					return L.A(Encoding.ASCII.GetString(array, 0, num3 + 4), out text) ? text : null;
				}
			}
		}
		catch (OperationCanceledException) when (!this.m_A.IsCancellationRequested)
		{
			return null;
		}
		return null;
	}

	public async ValueTask DisposeAsync()
	{
		await this.m_A.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
		this.m_A.Stop();
		try
		{
			await this.m_A.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		this.m_A.Dispose();
	}
}

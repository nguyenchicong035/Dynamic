using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using a;

namespace CBoard.Windows.Core.Island;

public sealed class IslandPipeServer : IAsyncDisposable
{
	[CompilerGenerated]
	private sealed class A
	{
		public IslandPipeServer A;

		public NamedPipeServerStream A;

		internal Task? A()
		{
			return this.A.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public NamedPipeServerStream A;

		public IslandPipeServer A;

		internal Task? A()
		{
			return this.A.a(this.A);
		}
	}

	private readonly string m_A;

	private readonly IIslandEventSink m_A;

	private readonly ICompanionLog m_A;

	private readonly CancellationTokenSource m_A = new CancellationTokenSource();

	private Task? m_A;

	public IslandPipeServer(string pipeName, IIslandEventSink sink, ICompanionLog log)
	{
		this.m_A = pipeName;
		this.m_A = sink;
		this.m_A = log;
	}

	public void Start()
	{
		NamedPipeServerStream A;
		try
		{
			A = this.A(true);
		}
		catch (UnauthorizedAccessException innerException)
		{
			throw new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iz(), innerException);
		}
		this.m_A = Task.Run(() => this.A(A));
	}

	public async ValueTask DisposeAsync()
	{
		this.m_A.Cancel();
		if (this.m_A != null)
		{
			try
			{
				await this.m_A.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
		}
		this.m_A.Dispose();
	}

	private NamedPipeServerStream A(bool P_0)
	{
		PipeOptions pipeOptions = PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly;
		if (P_0)
		{
			pipeOptions |= PipeOptions.FirstPipeInstance;
		}
		return new NamedPipeServerStream(this.m_A, PipeDirection.InOut, -1, PipeTransmissionMode.Byte, pipeOptions);
	}

	private async Task A(NamedPipeServerStream P_0)
	{
		NamedPipeServerStream namedPipeServerStream = P_0;
		while (!this.m_A.IsCancellationRequested)
		{
			NamedPipeServerStream A = namedPipeServerStream;
			try
			{
				await A.WaitForConnectionAsync(this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				await A.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			catch (IOException exception)
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Of(), exception);
				await A.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
				namedPipeServerStream = this.A(false);
				continue;
			}
			namedPipeServerStream = this.A(false);
			Task.Run(() => a(A));
		}
		await namedPipeServerStream.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task a(NamedPipeServerStream P_0)
	{
		ConfiguredAsyncDisposable I_0 = P_0.ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			_ = 1;
			try
			{
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.m_A.Token);
				cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(5L));
				string text = await n.A(P_0, 524288, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (text == null)
				{
					goto end_IL_0064;
				}
				HookMessage hookMessage = HookMessage.Parse(text);
				if (hookMessage.Kind != HookEventKind.PostToolUse)
				{
					this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OG() + hookMessage.Kind);
				}
				if (hookMessage.Kind != HookEventKind.PermissionRequest)
				{
					this.m_A.OnEvent(hookMessage);
					goto end_IL_0064;
				}
				await A(P_0, hookMessage).ConfigureAwait(continueOnCapturedContext: false);
				goto end_IL_003a;
				end_IL_0064:;
			}
			catch (Exception ex) when (((ex is IOException || ex is OperationCanceledException || ex is IslandProtocolException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Og(), ex);
				goto end_IL_003a;
			}
			catch (Exception exception)
			{
				this.m_A.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OH(), exception);
				goto end_IL_003a;
			}
			end_IL_003a:;
		}
		finally
		{
			IAsyncDisposable asyncDisposable = I_0 as IAsyncDisposable;
			if (asyncDisposable != null)
			{
				await asyncDisposable.DisposeAsync();
			}
		}
	}

	private async Task A(NamedPipeServerStream P_0, HookMessage P_1)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.m_A.Token);
		cancellationTokenSource.CancelAfter(IslandProtocol.PermissionWait);
		Task<int> task = P_0.ReadAsync(new byte[1], cancellationTokenSource.Token).AsTask();
		Task<PermissionReply> task2 = this.m_A.OnPermissionRequest(P_1, cancellationTokenSource.Token);
		if (await Task.WhenAny(task2, task).ConfigureAwait(continueOnCapturedContext: false) != task2)
		{
			cancellationTokenSource.Cancel();
			return;
		}
		PermissionReply reply;
		try
		{
			reply = await task2.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			reply = PermissionDecision.AskInAgent;
		}
		byte[] bytes = o.A.GetBytes(DecisionLine.ToLine(reply));
		await P_0.WriteAsync(bytes, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		await P_0.FlushAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		cancellationTokenSource.Cancel();
	}
}

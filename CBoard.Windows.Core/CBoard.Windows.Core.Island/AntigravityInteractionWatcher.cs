using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using a;

namespace CBoard.Windows.Core.Island;

public sealed class AntigravityInteractionWatcher : IAsyncDisposable
{
	private sealed class A(m step, CancellationTokenSource cancel, Task<PermissionReply>? reply)
	{
		[CompilerGenerated]
		private readonly m A = step;

		[CompilerGenerated]
		private readonly CancellationTokenSource A = cancel;

		[CompilerGenerated]
		private Task<PermissionReply>? A = reply;

		[CompilerGenerated]
		private bool A;

		internal m Step
		{
			[CompilerGenerated]
			get
			{
				return this.step;
			}
		}

		internal CancellationTokenSource Cancel
		{
			[CompilerGenerated]
			get
			{
				return this.cancel;
			}
		}

		internal Task<PermissionReply>? Reply
		{
			[CompilerGenerated]
			get
			{
				return this.reply;
			}
			[CompilerGenerated]
			set
			{
				this.reply = value;
			}
		}

		internal bool HandedBack
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = a;
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<IReadOnlyList<AntigravityUsage.A>> A;

		public static Func<AgentSession, bool> A;

		public static Func<AntigravityUsage.A, int> A;

		public static Func<m, string> A;

		internal IReadOnlyList<AntigravityUsage.A> A()
		{
			return AntigravityUsage.A(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
		}

		internal bool A(AgentSession P_0)
		{
			return P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo();
		}

		internal int A(AntigravityUsage.A P_0)
		{
			return P_0.Port;
		}

		internal string A(m P_0)
		{
			return P_0.Key;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public AntigravityUsage.A A;

		public HashSet<string> A;

		public Func<KeyValuePair<string, A>, bool> A;

		internal bool A(KeyValuePair<string, A> P_0)
		{
			if (P_0.Value.Step.Hub.Port == this.A.Port)
			{
				return !this.A.Contains(P_0.Key);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public string A;

		internal bool A(PendingPermission P_0)
		{
			return P_0.SessionId == this.A;
		}

		internal bool A(A P_0)
		{
			if (P_0.Step.SessionId == this.A)
			{
				if (!P_0.HandedBack)
				{
					return P_0.Step.Kind == null;
				}
				return true;
			}
			return false;
		}
	}

	private readonly AgentSessionTracker m_A;

	private readonly HttpClient m_A;

	private readonly TimeProvider m_A;

	private readonly ICompanionLog m_A;

	private readonly AntigravityFileLabels m_A;

	private readonly Func<IReadOnlyList<AntigravityUsage.A>> m_A;

	private readonly CancellationTokenSource m_A = new CancellationTokenSource();

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1);

	private readonly Dictionary<string, A> m_A = new Dictionary<string, A>();

	private IReadOnlyList<AntigravityUsage.A> m_A = Array.Empty<AntigravityUsage.A>();

	private DateTimeOffset? m_A;

	private Task? m_A;

	public AntigravityInteractionWatcher(AgentSessionTracker tracker, AntigravityFileLabels labels, ICompanionLog log)
		: this(tracker, labels, log, AntigravityUsage.CreateHandler(), TimeProvider.System, () => AntigravityUsage.A(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)))
	{
	}

	internal AntigravityInteractionWatcher(AgentSessionTracker tracker, AntigravityFileLabels labels, ICompanionLog log, HttpMessageHandler handler, TimeProvider time, Func<IReadOnlyList<AntigravityUsage.A>> discover)
	{
		this.m_A = tracker;
		this.m_A = labels;
		this.m_A = log;
		this.m_A = new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(3L)
		};
		this.m_A = time;
		this.m_A = discover;
	}

	public void Start()
	{
		if (this.m_A == null)
		{
			this.m_A = Task.Run((Func<Task?>)A);
		}
	}

	private async Task A()
	{
		_ = 1;
		try
		{
			while (!this.m_A.IsCancellationRequested)
			{
				await a().ConfigureAwait(continueOnCapturedContext: false);
				await Task.Delay(TimeSpan.FromSeconds(1L), this.m_A, this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException) when (this.m_A.IsCancellationRequested)
		{
		}
	}

	internal async Task a()
	{
		await this.m_A.WaitAsync(this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (this.m_A.IsCancellationRequested || (this.m_A.Count == 0 && !this.m_A.Snapshot.Sessions.Any((AgentSession P_0) => P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())))
			{
				return;
			}
			KeyValuePair<string, A>[] array = this.m_A.ToArray();
			foreach (KeyValuePair<string, A> keyValuePair in array)
			{
				keyValuePair.Deconstruct(out var key, out var value);
				string text = key;
				A a = value;
				Task<PermissionReply> reply = a.Reply;
				if (reply == null || !reply.IsCompleted)
				{
					continue;
				}
				if (reply.IsCanceled)
				{
					A(text);
					continue;
				}
				PermissionReply permissionReply = await reply.ConfigureAwait(continueOnCapturedContext: false);
				string text2 = N.A(a.Step, permissionReply);
				a.Reply = null;
				a.HandedBack = permissionReply.Decision == PermissionDecision.AskInAgent || text2 == null;
				if (text2 == null)
				{
					continue;
				}
				try
				{
					using HttpResponseMessage httpResponseMessage = await A(a.Step.Hub, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hM(), text2).ConfigureAwait(continueOnCapturedContext: false);
					if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
					{
						continue;
					}
				}
				catch (Exception ex) when (((ex is HttpRequestException || ex is IOException || ex is OperationCanceledException || ex is FormatException) ? 1 : 0) != 0)
				{
				}
				if (!this.m_A.IsCancellationRequested)
				{
					this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OF());
				}
				A(text);
			}
			if (this.m_A.IsCancellationRequested)
			{
				return;
			}
			DateTimeOffset utcNow = this.m_A.GetUtcNow();
			DateTimeOffset? dateTimeOffset = this.m_A;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset value2 = utcNow;
				dateTimeOffset = this.m_A;
				if (!(value2 - dateTimeOffset >= TimeSpan.FromSeconds(10L)))
				{
					goto IL_0451;
				}
			}
			this.m_A = this.m_A().DistinctBy((AntigravityUsage.A P_0) => P_0.Port).ToArray();
			this.m_A = utcNow;
			goto IL_0451;
			IL_0451:
			foreach (AntigravityUsage.A item in this.m_A)
			{
				if (this.m_A.IsCancellationRequested)
				{
					return;
				}
				try
				{
					using HttpResponseMessage httpResponseMessage2 = await A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hl(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iG()).ConfigureAwait(continueOnCapturedContext: false);
					if (httpResponseMessage2.StatusCode == HttpStatusCode.OK)
					{
						AntigravityUsage.A a2 = item;
						A(a2, N.A(await httpResponseMessage2.Content.ReadAsStringAsync(this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false), item, this.m_A));
					}
				}
				catch (Exception ex2) when (((ex2 is HttpRequestException || ex2 is IOException || ex2 is OperationCanceledException || ex2 is FormatException) ? 1 : 0) != 0)
				{
				}
			}
		}
		finally
		{
			this.m_A.Release();
		}
	}

	private async Task<HttpResponseMessage> A(AntigravityUsage.A P_0, string P_1, string P_2)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, new UriBuilder(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hK(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hk(), P_0.Port, P_1).Uri);
		httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ob());
		httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OC(), P_0.Token);
		httpRequestMessage.Content = new StringContent(P_2, Encoding.UTF8, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OD());
		return await this.m_A.SendAsync(httpRequestMessage, this.m_A.Token).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void A(AntigravityUsage.A P_0, IReadOnlyList<m>? steps)
	{
		if (steps == null || this.m_A.IsCancellationRequested)
		{
			return;
		}
		HashSet<string> A = steps.Select((m m) => m.Key).ToHashSet<string>(StringComparer.Ordinal);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		KeyValuePair<string, A>[] array = this.m_A.Where<KeyValuePair<string, A>>((KeyValuePair<string, A> keyValuePair2) => keyValuePair2.Value.Step.Hub.Port == P_0.Port && !A.Contains(keyValuePair2.Key)).ToArray();
		foreach (KeyValuePair<string, A> keyValuePair in array)
		{
			keyValuePair.Deconstruct(out var key, out var value);
			string text = key;
			A a = value;
			bool num2 = a.HandedBack || a.Step.Kind == null;
			this.A(text);
			hashSet.Add(a.Step.SessionId);
			if (num2)
			{
				this.m_A.OnEvent(AntigravityInteractionWatcher.A(a.Step, HookEventKind.PostToolUse));
			}
		}
		foreach (m step in steps)
		{
			if (!this.m_A.ContainsKey(step.Key))
			{
				CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.m_A.Token);
				Task<PermissionReply> reply = null;
				if (step.Kind != null)
				{
					reply = this.m_A.OnPermissionRequest(AntigravityInteractionWatcher.A(step, HookEventKind.PermissionRequest), cancellationTokenSource.Token);
				}
				else
				{
					this.m_A.OnEvent(AntigravityInteractionWatcher.A(step, HookEventKind.Notification));
				}
				this.m_A.Add(step.Key, new A(step, cancellationTokenSource, reply));
			}
		}
		foreach (string A2 in hashSet)
		{
			if (!this.m_A.Snapshot.Pending.Any((PendingPermission pendingPermission) => pendingPermission.SessionId == A2))
			{
				A a2 = this.m_A.Values.FirstOrDefault((A a3) => a3.Step.SessionId == A2 && (a3.HandedBack || a3.Step.Kind == null));
				if (a2 != null)
				{
					AgentSessionTracker agentSessionTracker = this.m_A;
					HookMessage hookMessage = AntigravityInteractionWatcher.A(a2.Step, HookEventKind.Notification)._003CClone_003E_0024();
					hookMessage.NotificationType = ((a2.Step.Kind == null || a2.Step.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iq() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iQ());
					agentSessionTracker.OnEvent(hookMessage);
				}
			}
		}
	}

	private static HookMessage A(m P_0, HookEventKind P_1)
	{
		return new HookMessage(P_1, P_0.SessionId, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo(), P_0.Cwd, null, 0L, null, null, P_0.ToolName, P_0.ToolInput, P_0.Truncated, (P_1 == HookEventKind.Notification) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iq() : null, null, P_0.ToolInputJson);
	}

	private void A(string P_0)
	{
		if (this.m_A.Remove(P_0, out A value))
		{
			value.Cancel.Cancel();
			value.Cancel.Dispose();
		}
	}

	public async ValueTask DisposeAsync()
	{
		await this.m_A.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (this.m_A != null)
		{
			await this.m_A.ConfigureAwait(continueOnCapturedContext: false);
		}
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			string[] array = this.m_A.Keys.ToArray();
			foreach (string text in array)
			{
				A(text);
			}
		}
		finally
		{
			this.m_A.Release();
		}
		this.m_A.Dispose();
		this.m_A.Dispose();
	}
}

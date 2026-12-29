using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentSessionTracker : IIslandEventSink
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<(PendingPermission Request, TaskCompletionSource<PermissionReply> Completion), string> A;

		public static Func<AgentSession, int> A;

		public static Func<AgentSession, DateTimeOffset> A;

		public static Func<(PendingPermission Request, TaskCompletionSource<PermissionReply> Completion), PendingPermission> A;

		internal string A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.RequestId;
		}

		internal int A(AgentSession P_0)
		{
			return P_0.State switch
			{
				AgentSessionState.NeedsApproval => 0, 
				AgentSessionState.NeedsInput => 1, 
				AgentSessionState.Working => 2, 
				AgentSessionState.Done => 3, 
				_ => 4, 
			};
		}

		internal DateTimeOffset a(AgentSession P_0)
		{
			return P_0.UpdatedAt;
		}

		internal PendingPermission a((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public string A;

		internal bool A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A;
		}

		internal bool a((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public HookMessage A;

		public Func<(PendingPermission Request, TaskCompletionSource<PermissionReply> Completion), bool> A;

		internal bool A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A.SessionId;
		}

		internal bool a((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A.SessionId;
		}

		internal bool B((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A.SessionId;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public HookMessage A;

		public AgentSessionTracker A;

		public PendingPermission A;

		internal bool A(AgentSession P_0)
		{
			if (P_0.Id == this.A.SessionId)
			{
				return P_0.Phone?.End != null;
			}
			return false;
		}

		internal bool A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A.SessionId;
		}

		internal void A()
		{
			this.A.A(this.A.RequestId, null);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public string A;

		internal bool A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.RequestId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal bool A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public string A;

		internal bool A((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p)
		{
			return p.Request.SessionId != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public IReadOnlyList<AgentSession> A;

		public AgentSessionTracker A;

		internal bool A(AgentSession P_0)
		{
			E e = new E
			{
				A = P_0
			};
			return this.A.All(e.A);
		}

		internal AgentSession a(AgentSession P_0)
		{
			if (P_0.Phone?.End == null && this.A.m_A.TryGetValue(P_0.Id, out AgentSession value))
			{
				AgentSession agentSession = value._003CClone_003E_0024();
				agentSession.Phone = P_0.Phone;
				AgentSession agentSession2 = agentSession;
				bool flag = P_0.State == AgentSessionState.Working;
				if (flag)
				{
					AgentSessionState state = value.State;
					bool flag2 = (uint)(state - 2) <= 1u;
					flag = flag2;
				}
				agentSession2.State = (flag ? value.State : P_0.State);
				agentSession.StateSince = P_0.StateSince;
				agentSession.UpdatedAt = ((value.UpdatedAt > P_0.UpdatedAt) ? value.UpdatedAt : P_0.UpdatedAt);
				return agentSession;
			}
			return P_0;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public AgentSession A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id != this.A.Id;
		}
	}

	public static readonly TimeSpan StaleAfter = TimeSpan.FromHours(6);

	public static readonly TimeSpan DoneRetention = TimeSpan.FromMinutes(30L);

	private readonly object m_A = new object();

	private readonly Dictionary<string, AgentSession> m_A = new Dictionary<string, AgentSession>(StringComparer.Ordinal);

	private readonly List<(PendingPermission Request, TaskCompletionSource<PermissionReply> Completion)> m_A = new List<(PendingPermission, TaskCompletionSource<PermissionReply>)>();

	private readonly TimeProvider m_A;

	[CompilerGenerated]
	private Action<IslandSnapshot>? m_A;

	[CompilerGenerated]
	private Action<PermissionClosed>? m_A;

	[CompilerGenerated]
	private Func<IReadOnlyList<AgentSession>>? m_A;

	public Func<IReadOnlyList<AgentSession>>? PhoneSessions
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

	public IslandSnapshot Snapshot
	{
		get
		{
			lock (this.m_A)
			{
				return A();
			}
		}
	}

	public event Action<IslandSnapshot>? Changed
	{
		[CompilerGenerated]
		add
		{
			Action<IslandSnapshot> action = this.m_A;
			Action<IslandSnapshot> action2;
			do
			{
				action2 = action;
				Action<IslandSnapshot> value2 = (Action<IslandSnapshot>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IslandSnapshot> action = this.m_A;
			Action<IslandSnapshot> action2;
			do
			{
				action2 = action;
				Action<IslandSnapshot> value2 = (Action<IslandSnapshot>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<PermissionClosed>? Closed
	{
		[CompilerGenerated]
		add
		{
			Action<PermissionClosed> action = this.m_A;
			Action<PermissionClosed> action2;
			do
			{
				action2 = action;
				Action<PermissionClosed> value2 = (Action<PermissionClosed>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PermissionClosed> action = this.m_A;
			Action<PermissionClosed> action2;
			do
			{
				action2 = action;
				Action<PermissionClosed> value2 = (Action<PermissionClosed>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public AgentSessionTracker(TimeProvider time)
	{
		this.m_A = time;
	}

	public void PhoneChanged()
	{
		B();
	}

	public void PruneNow()
	{
		bool flag;
		lock (this.m_A)
		{
			int count = this.m_A.Count;
			A(this.m_A.GetUtcNow());
			flag = this.m_A.Count != count;
		}
		if (flag)
		{
			B();
		}
	}

	public void RemoveSession(string sessionId)
	{
		List<(PendingPermission, TaskCompletionSource<PermissionReply>)> list;
		lock (this.m_A)
		{
			if (!this.m_A.Remove(sessionId))
			{
				return;
			}
			list = this.m_A.Where<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == sessionId).ToList();
			this.m_A.RemoveAll(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == sessionId);
		}
		foreach (var item in list)
		{
			item.Item2.TrySetResult(PermissionDecision.AskInAgent);
			this.m_A?.Invoke(new PermissionClosed(item.Item1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf(), null));
		}
		B();
	}

	public void OnEvent(HookMessage message)
	{
		List<PendingPermission> list = new List<PendingPermission>();
		lock (this.m_A)
		{
			DateTimeOffset utcNow = this.m_A.GetUtcNow();
			if (message.Kind == HookEventKind.SessionEnd)
			{
				this.m_A.Remove(message.SessionId);
				foreach (var item3 in this.m_A.Where<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == message.SessionId).ToList())
				{
					this.m_A.Remove(item3);
					item3.Item2.TrySetResult(PermissionDecision.AskInAgent);
					list.Add(item3.Item1);
				}
			}
			else
			{
				AgentSession valueOrDefault = this.m_A.GetValueOrDefault(message.SessionId);
				AgentSessionState agentSessionState;
				switch (message.Kind)
				{
				case HookEventKind.SessionStart:
					agentSessionState = AgentSessionState.Idle;
					break;
				case HookEventKind.UserPromptSubmit:
					agentSessionState = AgentSessionState.Working;
					break;
				case HookEventKind.PostToolUse:
				{
					PendingPermission item2 = this.m_A.FirstOrDefault<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == message.SessionId).Item1;
					agentSessionState = (((object)item2 == null) ? AgentSessionState.Working : A(item2.ToolName));
					break;
				}
				case HookEventKind.Stop:
				{
					PendingPermission item = this.m_A.FirstOrDefault<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == message.SessionId).Item1;
					agentSessionState = (((object)item == null) ? AgentSessionState.Done : A(item.ToolName));
					break;
				}
				case HookEventKind.Notification:
				{
					string notificationType = message.NotificationType;
					AgentSessionState agentSessionState2 = ((notificationType == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iQ()) ? AgentSessionState.NeedsApproval : ((!(notificationType == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ns()) && !(notificationType == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iq())) ? ((!(notificationType == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK())) ? (valueOrDefault?.State ?? AgentSessionState.Working) : AgentSessionState.Error) : AgentSessionState.NeedsInput));
					agentSessionState = agentSessionState2;
					break;
				}
				default:
					agentSessionState = valueOrDefault?.State ?? AgentSessionState.Working;
					break;
				}
				AgentSessionState agentSessionState3 = agentSessionState;
				this.m_A[message.SessionId] = A(valueOrDefault, message, agentSessionState3, utcNow);
			}
			A(utcNow);
		}
		foreach (PendingPermission item4 in list)
		{
			this.m_A?.Invoke(new PermissionClosed(item4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf(), null));
		}
		B();
	}

	public Task<PermissionReply> OnPermissionRequest(HookMessage message, CancellationToken cancellationToken)
	{
		TaskCompletionSource<PermissionReply> taskCompletionSource = new TaskCompletionSource<PermissionReply>(TaskCreationOptions.RunContinuationsAsynchronously);
		PendingPermission A;
		lock (this.m_A)
		{
			DateTimeOffset utcNow = this.m_A.GetUtcNow();
			Func<IReadOnlyList<AgentSession>>? phoneSessions = PhoneSessions;
			if (phoneSessions != null && phoneSessions().Any((AgentSession P_0) => P_0.Id == message.SessionId && P_0.Phone?.End != null))
			{
				return Task.FromResult((PermissionReply)PermissionDecision.Deny);
			}
			AgentSession? valueOrDefault = this.m_A.GetValueOrDefault(message.SessionId);
			PendingPermission item = this.m_A.FirstOrDefault<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == message.SessionId).Item1;
			AgentSession agentSession = AgentSessionTracker.A(valueOrDefault, message, AgentSessionTracker.A(item?.ToolName ?? message.ToolName), utcNow);
			this.m_A[message.SessionId] = agentSession;
			A = new PendingPermission(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nT() + Guid.NewGuid().ToString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eP()), message.SessionId, agentSession.ProjectName, message.ToolName ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nt(), message.ToolInput ?? string.Empty, message.ToolInputTruncated, (message.HostWindow != 0L) ? message.HostWindow : agentSession.HostWindow, utcNow, message.ToolInputJson);
			this.m_A.Add((A, taskCompletionSource));
		}
		cancellationToken.Register(delegate
		{
			this.A(A.RequestId, null);
		});
		B();
		return taskCompletionSource.Task;
	}

	public bool Resolve(string requestId, PermissionReply reply, string? phoneSref = null)
	{
		return A(requestId, reply, phoneSref);
	}

	public void ReleaseAll()
	{
		List<string> list;
		lock (this.m_A)
		{
			list = this.m_A.Select<(PendingPermission, TaskCompletionSource<PermissionReply>), string>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.RequestId).ToList();
		}
		foreach (string item in list)
		{
			A(item, PermissionDecision.AskInAgent);
		}
	}

	private bool A(string requestId, PermissionReply? P_1, string? P_2 = null)
	{
		TaskCompletionSource<PermissionReply> item;
		PendingPermission item2;
		lock (this.m_A)
		{
			int num = this.m_A.FindIndex(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.RequestId == requestId);
			if (num < 0)
			{
				return false;
			}
			(PendingPermission, TaskCompletionSource<PermissionReply>) tuple = this.m_A[num];
			this.m_A.RemoveAt(num);
			item = tuple.Item2;
			item2 = tuple.Item1;
			string A = tuple.Item1.SessionId;
			if (this.m_A.TryGetValue(A, out AgentSession value))
			{
				PendingPermission item3 = this.m_A.FirstOrDefault<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId == A).Item1;
				AgentSessionState agentSessionState = (((object)item3 != null) ? AgentSessionTracker.A(item3.ToolName) : (((object)P_1 == null || P_1.Decision != PermissionDecision.AskInAgent || !(value.Agent != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ())) ? AgentSessionState.Working : AgentSessionTracker.A(tuple.Item1.ToolName)));
				Dictionary<string, AgentSession> dictionary = this.m_A;
				string key = A;
				AgentSession agentSession = value._003CClone_003E_0024();
				agentSession.State = agentSessionState;
				agentSession.UpdatedAt = this.m_A.GetUtcNow();
				agentSession.StateSince = ((agentSessionState == value.State) ? value.StateSince : this.m_A.GetUtcNow());
				dictionary[key] = agentSession;
			}
		}
		if ((object)P_1 != null)
		{
			item.TrySetResult(P_1);
		}
		else
		{
			item.TrySetCanceled();
		}
		string text = ((P_2 != null) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BG() : (((object)P_1 != null) ? ((P_1.Decision == PermissionDecision.AskInAgent) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nU()) : ((this.m_A.GetUtcNow() - item2.ReceivedAt >= IslandProtocol.PermissionWait - TimeSpan.FromSeconds(1L)) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ed() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf())));
		this.m_A?.Invoke(new PermissionClosed(item2, text, P_2, P_1?.Decision, P_1?.Answers != null));
		B();
		return true;
	}

	private static AgentSessionState A(string? P_0)
	{
		if (!(P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy()))
		{
			return AgentSessionState.NeedsApproval;
		}
		return AgentSessionState.NeedsInput;
	}

	private static AgentSession A(AgentSession? current, HookMessage P_1, AgentSessionState P_2, DateTimeOffset P_3)
	{
		string sessionId = P_1.SessionId;
		string agent = P_1.Agent;
		string text = a(P_1.Cwd);
		if (text == null)
		{
			string text2 = current?.ProjectName;
			if (text2 == null)
			{
				string agent2 = P_1.Agent;
				string text3 = ((agent2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nu() : ((!(agent2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nv() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nV()));
				text2 = text3;
			}
			text = text2;
		}
		return new AgentSession(sessionId, agent, text, P_1.Entrypoint ?? current?.Entrypoint, (P_1.HostWindow != 0L) ? P_1.HostWindow : (current?.HostWindow ?? 0), P_1.HostProcess ?? current?.HostProcess, P_2, P_3)
		{
			StateSince = (((object)current != null && current.State == P_2) ? current.StateSince : P_3)
		};
	}

	private static string? a(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		string fileName = Path.GetFileName(P_0.TrimEnd('\\', '/'));
		if (!string.IsNullOrEmpty(fileName))
		{
			return fileName;
		}
		return P_0;
	}

	private void A(DateTimeOffset P_0)
	{
		foreach (KeyValuePair<string, AgentSession> item in this.m_A.ToList())
		{
			item.Deconstruct(out var key, out var value);
			string A = key;
			AgentSession agentSession = value;
			TimeSpan timeSpan = ((agentSession.State == AgentSessionState.Done) ? DoneRetention : StaleAfter);
			if (P_0 - agentSession.UpdatedAt > timeSpan && this.m_A.All<(PendingPermission, TaskCompletionSource<PermissionReply>)>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request.SessionId != A))
			{
				this.m_A.Remove(A);
			}
		}
	}

	private IslandSnapshot A()
	{
		return new IslandSnapshot((from P_0 in a()
			orderby P_0.State switch
			{
				AgentSessionState.NeedsApproval => 0, 
				AgentSessionState.NeedsInput => 1, 
				AgentSessionState.Working => 2, 
				AgentSessionState.Done => 3, 
				_ => 4, 
			}, P_0.UpdatedAt descending
			select P_0).ToList(), this.m_A.Select<(PendingPermission, TaskCompletionSource<PermissionReply>), PendingPermission>(((PendingPermission Request, TaskCompletionSource<PermissionReply> Completion) p) => p.Request).ToList());
	}

	private IEnumerable<AgentSession> a()
	{
		IReadOnlyList<AgentSession> A = PhoneSessions?.Invoke() ?? Array.Empty<AgentSession>();
		return this.m_A.Values.Where(delegate(AgentSession P_0)
		{
			E e = new E();
			e.A = P_0;
			return A.All(e.A);
		}).Concat(A.Select(delegate(AgentSession P_0)
		{
			if (P_0.Phone?.End == null && this.m_A.TryGetValue(P_0.Id, out AgentSession value))
			{
				AgentSession agentSession = value._003CClone_003E_0024();
				agentSession.Phone = P_0.Phone;
				AgentSession agentSession2 = agentSession;
				bool flag = P_0.State == AgentSessionState.Working;
				if (flag)
				{
					AgentSessionState state = value.State;
					bool flag2 = (uint)(state - 2) <= 1u;
					flag = flag2;
				}
				agentSession2.State = (flag ? value.State : P_0.State);
				agentSession.StateSince = P_0.StateSince;
				agentSession.UpdatedAt = ((value.UpdatedAt > P_0.UpdatedAt) ? value.UpdatedAt : P_0.UpdatedAt);
				return agentSession;
			}
			return P_0;
		}));
	}

	private void B()
	{
		IslandSnapshot obj;
		lock (this.m_A)
		{
			obj = A();
		}
		this.m_A?.Invoke(obj);
	}
}

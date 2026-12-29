using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Share;

namespace CBoard.Windows.Core.Island;

public sealed class AgentChatService : IDisposable
{
	private sealed class A(DateTimeOffset until, long version)
	{
		public DateTimeOffset A = until;

		public long A = version;

		public List<AgentChatItem> A = new List<AgentChatItem>();

		public long a;
	}

	private sealed class a
	{
		public readonly List<Action<string?>> A = new List<Action<string>>();

		public readonly TaskCompletionSource A = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Action<string> A;

		public static Func<string, string?> A;

		public static Func<bool> A;

		public static Func<a, Task> A;

		public static Func<AgentSession, string> A;

		public static Func<KeyValuePair<string, (string Agent, DateTimeOffset Until)>, DateTimeOffset> A;

		public static Func<(string Agent, DateTimeOffset Until), DateTimeOffset> A;

		public static Func<KeyValuePair<string, (string Agent, DateTimeOffset Until)>, string> A;

		internal void A(string P_0)
		{
		}

		internal string? a(string P_0)
		{
			return null;
		}

		internal bool A()
		{
			return false;
		}

		internal Task A(a P_0)
		{
			return P_0.A.Task;
		}

		internal string A(AgentSession P_0)
		{
			return P_0.Id;
		}

		internal DateTimeOffset A(KeyValuePair<string, (string Agent, DateTimeOffset Until)> p)
		{
			return p.Value.Until;
		}

		internal DateTimeOffset A((string Agent, DateTimeOffset Until) p)
		{
			return p.Until;
		}

		internal string a(KeyValuePair<string, (string Agent, DateTimeOffset Until)> p)
		{
			return p.Key;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public AgentChatService A;

		public Action A;

		internal void A()
		{
			if (Volatile.Read(in this.A.m_B) == 0)
			{
				this.A();
			}
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public bool A;

		public AgentChatService A;
	}

	[CompilerGenerated]
	private sealed class D
	{
		public TaskCompletionSource A;

		internal Task A()
		{
			this.A.SetResult();
			return Task.CompletedTask;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public TaskCompletionSource<Task[]> A;

		public c A;

		internal void A()
		{
			this.A.SetResult(this.A.A ? this.A.A.m_A.Values.Select(AgentChatService.b.A.A).ToArray() : Array.Empty<Task>());
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public AgentChatService A;

		public string A;

		public FileStream A;

		public string a;

		public a A;

		public Func<AgentSession, bool> A;

		internal void A()
		{
			try
			{
				this.A.m_A.Remove(this.A);
				if (Volatile.Read(in this.A.m_B) != 0)
				{
					this.A?.Dispose();
					return;
				}
				bool flag = this.A.m_A.Snapshot.Sessions.Any((AgentSession P_0) => P_0.Id == this.A);
				if (a != null && this.A.A.Count == 0 && flag)
				{
					this.A.m_A[this.A] = this.A.m_A.GetUtcNow() + TimeSpan.FromSeconds(30L);
				}
				else
				{
					this.A.m_A.Remove(this.A);
				}
				if (this.A != null)
				{
					if (flag || this.A.m_A.ContainsKey(this.A))
					{
						this.A.m_A.A(this.A, this.A);
					}
					else
					{
						this.A.Dispose();
					}
				}
				foreach (Action<string> item in this.A.A)
				{
					try
					{
						item(a);
					}
					catch (Exception)
					{
						this.A.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nd());
					}
				}
			}
			finally
			{
				this.A.A.TrySetResult();
			}
		}

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public AgentChatService A;

		public string A;

		public string a;

		public string B;

		internal async Task A()
		{
			F f = new F
			{
				A = this,
				A = this.A.m_A(this.A)
			};
			if (f.A != null && Volatile.Read(in this.A.m_B) == 0)
			{
				f.A = await this.A.m_A.PageAsync(a, B).ConfigureAwait(continueOnCapturedContext: false);
				this.A.A(f.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public string A;

		public JsonObject A;

		public e A;

		internal void A()
		{
			if (!(this.A.A.m_A(this.A.A) != this.A))
			{
				string text = AgentRelay.A(this.A);
				string text2 = Base64Url.Encode(RandomNumberGenerator.GetBytes(16));
				AgentCiphertext enc = AgentSeal.Seal(this.A, text2, text, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nE(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ne() + text2);
				this.A.A.m_A(AgentFrames.HistoryPage(this.A.A, text2, enc));
				this.A.A.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nF() + this.A[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nf()].AsArray().Count + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nG() + AgentChatService.A(text));
			}
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public AgentChatService A;

		public string A;

		public string a;

		public string B;

		public bool A;

		public bool a;

		internal void A()
		{
			this.A.A(this.A, this.a, B, this.A, a);
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public string A;

		public AgentChatService A;

		public string a;

		public string B;

		public string b;

		public bool A;

		public bool a;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A;
		}

		internal void A(string? P_0)
		{
			if (!a || P_0 != null || this.A.m_A.A(this.A))
			{
				this.A.A(this.A, this.a, b, this.A, a, P_0, true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public DateTimeOffset A;

		public G A;

		internal async Task A()
		{
			H h = new H
			{
				A = this,
				A = await this.A.A.m_A.b(this.A.A).ConfigureAwait(continueOnCapturedContext: false)
			};
			this.A.A.A(h.A);
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public AgentHistory.A A;

		public g A;

		internal void A()
		{
			if (!(this.A.A.A.m_A(this.A.A.a) != this.A.A.B))
			{
				if ((object)this.A != null)
				{
					this.A.A.A.A(this.A.A.A, this.A.Agent, this.A.A);
				}
				this.A.A.A.A(this.A.A.A, this.A.A.a, this.A.A.b, this.A.A.A, this.A.A.a, null, true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public (string Sref, string Ref) A;

		public A A;

		public AgentChatService A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A.Ref;
		}

		internal void A(string? P_0)
		{
			if (P_0 != null && this.A.m_A.Remove(this.A) && this.A.m_A(this.A.Sref) != null)
			{
				this.A.m_A(AgentFrames.ChatPage(this.A.Ref, this.A.Sref, P_0));
				this.A.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fp() + P_0);
			}
		}

		internal bool A(AgentChatItem P_0)
		{
			return P_0.Version > this.A.version;
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public bool A;

		public AgentChatService A;

		public Func<(string Sref, string Ref), bool> A;

		public Func<AgentSession, bool> A;

		internal void A()
		{
			if (!this.A)
			{
				this.A.m_A.Clear();
				this.A.m_A.Clear();
				this.A.C();
			}
			else
			{
				foreach (var item in this.A.m_A.Keys.Where<(string, string)>(delegate((string Sref, string Ref) k)
				{
					i i = new i
					{
						A = k
					};
					return this.A.m_A(i.A.Sref) == null || !this.A.m_A.Snapshot.Sessions.Any(i.A);
				}).ToList())
				{
					this.A.m_A.Remove(item);
				}
			}
			this.A.b();
			if (!this.A || !this.A.m_A())
			{
				return;
			}
			DateTimeOffset value;
			foreach (AgentSession item2 in this.A.m_A.Snapshot.Sessions.Where((AgentSession P_0) => P_0.Agent != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo() && !this.A.m_A.A(P_0.Id) && (!this.A.m_A.TryGetValue(P_0.Id, out value) || value <= this.A.m_A.GetUtcNow())))
			{
				this.A.A(item2);
			}
		}

		internal bool A((string Sref, string Ref) k)
		{
			i i = new i
			{
				A = k
			};
			if (this.A.m_A(i.A.Sref) != null)
			{
				return !this.A.m_A.Snapshot.Sessions.Any(i.A);
			}
			return true;
		}

		internal bool A(AgentSession P_0)
		{
			if (P_0.Agent != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo() && !this.A.m_A.A(P_0.Id))
			{
				if (this.A.m_A.TryGetValue(P_0.Id, out var value))
				{
					return value <= this.A.m_A.GetUtcNow();
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public (string Sref, string Ref) A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A.Ref;
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public AgentChatService A;

		public string A;

		public Func<(string Sref, string Ref), bool> A;

		internal void A()
		{
			foreach (var item in this.A.m_A.Keys.Where<(string, string)>(((string Sref, string Ref) k) => k.Sref == this.A).ToList())
			{
				this.A.m_A.Remove(item);
			}
			this.A.b();
		}

		internal bool A((string Sref, string Ref) k)
		{
			return k.Sref == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public HashSet<string> A;

		public Func<string, bool> A;

		internal bool A(string P_0)
		{
			return !this.A.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public AgentChatService A;

		public PermissionClosed A;

		internal void A()
		{
			AgentTranscript a = this.A.m_A;
			PermissionClosed closed = this.A;
			long at = this.A.m_A.GetUtcNow().ToUnixTimeMilliseconds();
			string sref = this.A.Sref;
			a.RecordClosed(closed, at, (sref != null) ? this.A.m_a(sref) : null);
		}
	}

	public const int PlaintextLimit = 65536;

	private readonly Channel<Action> m_A = Channel.CreateUnbounded<Action>(new UnboundedChannelOptions
	{
		SingleReader = true,
		AllowSynchronousContinuations = false
	});

	private readonly Task m_A;

	private readonly Channel<Func<Task>> m_A = Channel.CreateUnbounded<Func<Task>>(new UnboundedChannelOptions
	{
		SingleReader = true
	});

	private readonly Task m_a;

	private readonly AgentHistory m_A;

	private readonly Dictionary<string, (string Agent, DateTimeOffset Until)> m_A = new Dictionary<string, (string, DateTimeOffset)>();

	private ITimer? m_A;

	private readonly AgentSessionTracker m_A;

	private readonly AgentTranscript m_A;

	private readonly Action<object> m_A;

	private readonly Func<string, string?> m_A;

	private readonly Func<string, string?> m_a;

	private readonly Func<bool> m_A;

	private readonly Action<string> m_A;

	private readonly TimeProvider m_A;

	private readonly Dictionary<(string Sref, string Ref), A> m_A = new Dictionary<(string, string), A>();

	private readonly Dictionary<string, a> m_A = new Dictionary<string, a>();

	private readonly Dictionary<string, DateTimeOffset> m_A = new Dictionary<string, DateTimeOffset>();

	private int m_A;

	private int m_a;

	private int m_B;

	[CompilerGenerated]
	private Action? m_A;

	public bool HasWatchers => Volatile.Read(in this.m_A) != 0;

	public event Action? WatchersChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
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
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public AgentChatService(AgentSessionTracker tracker, AgentTranscript transcripts, Action<object> send, Func<string, string?> phoneKey, TimeProvider? time = null, Action<string>? log = null, Func<string, string?>? phoneKind = null, Func<bool>? hasApprovedPhone = null, AgentHistory? history = null)
	{
		this.m_A = tracker;
		this.m_A = transcripts;
		this.m_A = send;
		this.m_A = phoneKey;
		this.m_A = time ?? TimeProvider.System;
		this.m_A = log ?? ((Action<string>)delegate
		{
		});
		this.m_a = phoneKind ?? ((Func<string, string>)((string P_0) => (string?)null));
		this.m_A = hasApprovedPhone ?? ((Func<bool>)(() => false));
		this.m_A = history ?? transcripts.A();
		this.m_A = Task.Run((Func<Task?>)A);
		this.m_a = Task.Run(async delegate
		{
			await foreach (Func<Task> item in this.m_A.Reader.ReadAllAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				try
				{
					await item().ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception)
				{
					this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nd());
				}
			}
		});
		tracker.Closed += A;
	}

	private bool A(Action P_0)
	{
		return this.m_A.Writer.TryWrite(delegate
		{
			if (Volatile.Read(in this.m_B) == 0)
			{
				P_0();
			}
		});
	}

	private async Task A()
	{
		_ = 1;
		try
		{
			await foreach (Action item in this.m_A.Reader.ReadAllAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				try
				{
					item();
				}
				catch (Exception)
				{
					this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nd());
				}
				finally
				{
					a();
				}
			}
		}
		finally
		{
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A?.Dispose();
			this.m_A.Clear();
			this.m_A.Retain(new HashSet<string>());
			a();
		}
	}

	private void a()
	{
		bool hasWatchers = HasWatchers;
		Volatile.Write(ref this.m_A, this.m_A.Count);
		if (hasWatchers != HasWatchers)
		{
			this.m_A?.Invoke();
		}
	}

	internal async Task A(bool P_0 = true)
	{
		if (P_0)
		{
			await this.A(false).ConfigureAwait(continueOnCapturedContext: false);
			TaskCompletionSource A = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			if (!this.m_A.Writer.TryWrite(delegate
			{
				A.SetResult();
				return Task.CompletedTask;
			}))
			{
				await this.m_a.ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				await A.Task.ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		Task[] array;
		do
		{
			TaskCompletionSource<Task[]> A2 = new TaskCompletionSource<Task[]>(TaskCreationOptions.RunContinuationsAsynchronously);
			if (!this.m_A.Writer.TryWrite(delegate
			{
				A2.SetResult(P_0 ? this.m_A.Values.Select(AgentChatService.b.A.A).ToArray() : Array.Empty<Task>());
			}))
			{
				await this.m_A.ConfigureAwait(continueOnCapturedContext: false);
				break;
			}
			array = await A2.Task.ConfigureAwait(continueOnCapturedContext: false);
			await Task.WhenAll(array).ConfigureAwait(continueOnCapturedContext: false);
		}
		while (array.Length != 0);
	}

	private void A(AgentSession P_0, Action<string?>? ask = null)
	{
		A(P_0.Id, P_0.Agent, ask);
	}

	private void A(string P_0, string P_1, Action<string?>? ask = null)
	{
		if (!this.m_A.TryGetValue(P_0, out a value))
		{
			value = (this.m_A[P_0] = new a());
			A(P_0, value, this.m_A.A(P_0, P_1));
		}
		if (ask != null)
		{
			value.A.Add(ask);
		}
	}

	private async Task A(string P_0, a P_1, Task<(FileStream? File, string? Error)> task)
	{
		FileStream A = null;
		string a;
		try
		{
			(A, a) = await task.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			a = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ec();
		}
		if (!this.m_A.Writer.TryWrite(delegate
		{
			try
			{
				this.m_A.Remove(P_0);
				if (Volatile.Read(in this.m_B) != 0)
				{
					A?.Dispose();
					return;
				}
				bool flag = this.m_A.Snapshot.Sessions.Any((AgentSession agentSession) => agentSession.Id == P_0);
				if (a != null && P_1.A.Count == 0 && flag)
				{
					this.m_A[P_0] = this.m_A.GetUtcNow() + TimeSpan.FromSeconds(30L);
				}
				else
				{
					this.m_A.Remove(P_0);
				}
				if (A != null)
				{
					if (flag || this.m_A.ContainsKey(P_0))
					{
						this.m_A.A(P_0, A);
					}
					else
					{
						A.Dispose();
					}
				}
				foreach (Action<string> item in P_1.A)
				{
					try
					{
						item(a);
					}
					catch (Exception)
					{
						this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nd());
					}
				}
			}
			finally
			{
				P_1.A.TrySetResult();
			}
		}))
		{
			A?.Dispose();
			P_1.A.TrySetResult();
		}
	}

	public void AskHistory(string sref, string? before, string? agent)
	{
		e CS_0024_003C_003E8__locals0;
		this.m_A.Writer.TryWrite(async delegate
		{
			F f = new F();
			f.A = CS_0024_003C_003E8__locals0;
			f.A = this.m_A(sref);
			if (f.A != null && Volatile.Read(in this.m_B) == 0)
			{
				f.A = await this.m_A.PageAsync(before, agent).ConfigureAwait(continueOnCapturedContext: false);
				A(f.A);
			}
		});
	}

	public void Ask(string reference, string sref, string? before, bool watch, bool history = false)
	{
		A(delegate
		{
			A(reference, sref, before, watch, history);
		});
	}

	private void A(string P_0, string P_1, string? before, bool P_3, bool P_4, string? openError = null, bool P_6 = false)
	{
		string B = this.m_A(P_1);
		if (B == null)
		{
			return;
		}
		AgentSession agentSession = this.m_A.Snapshot.Sessions.FirstOrDefault((AgentSession agentSession2) => agentSession2.Id == P_0);
		if ((object)agentSession == null && P_4 && !P_6)
		{
			if (!this.m_A.TryGetValue(P_0, out (string, DateTimeOffset) value))
			{
				DateTimeOffset A = this.m_A.GetUtcNow();
				g CS_0024_003C_003E8__locals0;
				this.m_A.Writer.TryWrite(async delegate
				{
					H h = new H();
					h.A = CS_0024_003C_003E8__locals0;
					h.A = await this.m_A.b(P_0).ConfigureAwait(continueOnCapturedContext: false);
					this.A(h.A);
				});
				return;
			}
			this.A(P_0, value.Item1, this.m_A.GetUtcNow());
		}
		object obj = agentSession?.Agent;
		if (obj == null)
		{
			if (P_4 && this.m_A.TryGetValue(P_0, out (string, DateTimeOffset) value2))
			{
				(obj, _) = value2;
			}
			else
			{
				obj = null;
			}
		}
		string text = (string)obj;
		if (text != null && text != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo() && openError == null && !this.m_A.A(P_0))
		{
			this.A(P_0, text, delegate(string? text4)
			{
				if (!P_4 || text4 != null || this.m_A.A(P_0))
				{
					this.A(P_0, P_1, before, P_3, P_4, text4, true);
				}
			});
			return;
		}
		AgentTranscriptResult agentTranscriptResult = ((openError != null) ? new AgentTranscriptResult(Array.Empty<AgentChatItem>(), 0L, openError) : ((text == null) ? new AgentTranscriptResult(Array.Empty<AgentChatItem>(), 0L, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz()) : ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo()) ? new AgentTranscriptResult(Array.Empty<AgentChatItem>(), 0L, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FP()) : this.m_A.Refresh(P_0, text))));
		if (Volatile.Read(in this.m_B) != 0 || this.m_A(P_1) != B)
		{
			return;
		}
		string error = agentTranscriptResult.Error;
		if (error != null)
		{
			this.m_A.Remove((P_1, P_0));
			if ((object)agentSession == null && this.m_A.Remove(P_0))
			{
				C();
				b();
			}
			this.m_A(AgentFrames.ChatPage(P_0, P_1, error, P_4));
			this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fp() + error);
			return;
		}
		int result;
		int num = ((before == null) ? agentTranscriptResult.Items.Count : (int.TryParse(before, NumberStyles.None, CultureInfo.InvariantCulture, out result) ? Math.Clamp(result, 0, agentTranscriptResult.Items.Count) : agentTranscriptResult.Items.Count));
		List<string> list = new List<string>();
		int num2 = 0;
		int num3 = AgentChatService.A(AgentChatService.A(Array.Empty<string>(), agentSession, true));
		while (num > 0 && list.Count < 40)
		{
			string text2 = AgentRelay.A(agentTranscriptResult.Items[num - 1].Json);
			int num4 = AgentChatService.A(text2);
			int num5 = ((num != 1) ? ((num - 1).ToString(CultureInfo.InvariantCulture).Length - 2) : 0);
			if (num3 + num5 + num2 + num4 + list.Count >= 65536)
			{
				break;
			}
			list.Add(text2);
			num2 += num4;
			num--;
		}
		list.Reverse();
		string text3 = AgentChatService.A(list, agentSession, true, (num == 0) ? null : num.ToString(CultureInfo.InvariantCulture));
		if (this.A(P_0, P_1, B, text3, true, P_4) && P_3 && (object)agentSession != null)
		{
			this.m_A[(P_1, P_0)] = new A(this.m_A.GetUtcNow() + TimeSpan.FromSeconds(60L), agentTranscriptResult.Version);
		}
	}

	public void Tick()
	{
		if (HasWatchers && Interlocked.CompareExchange(ref this.m_a, 1, 0) == 0 && !A(delegate
		{
			try
			{
				B();
			}
			finally
			{
				Volatile.Write(ref this.m_a, 0);
			}
		}))
		{
			Volatile.Write(ref this.m_a, 0);
		}
	}

	private void B()
	{
		if (this.m_A.Count == 0)
		{
			return;
		}
		DateTimeOffset utcNow = this.m_A.GetUtcNow();
		Dictionary<string, AgentTranscriptResult> dictionary = new Dictionary<string, AgentTranscriptResult>();
		foreach (KeyValuePair<(string, string), A> item in this.m_A.ToList())
		{
			item.Deconstruct(out var key, out var value);
			(string Sref, string Ref) A = key;
			A A2 = value;
			string text = this.m_A(A.Sref);
			if (A2.until <= utcNow || text == null)
			{
				this.m_A.Remove(A);
				continue;
			}
			AgentSession agentSession = this.m_A.Snapshot.Sessions.FirstOrDefault((AgentSession P_0) => P_0.Id == A.Ref);
			if ((object)agentSession != null && agentSession.Agent != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo() && !this.m_A.A(A.Ref))
			{
				if (this.m_A.ContainsKey(A.Ref))
				{
					continue;
				}
				this.A(agentSession, delegate(string? P_0)
				{
					if (P_0 != null && this.m_A.Remove(A) && this.m_A(A.Sref) != null)
					{
						this.m_A(AgentFrames.ChatPage(A.Ref, A.Sref, P_0));
						this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fp() + P_0);
					}
				});
				continue;
			}
			if (!dictionary.TryGetValue(A.Ref, out var value2))
			{
				value2 = (dictionary[A.Ref] = this.A(agentSession, A.Ref));
			}
			if (Volatile.Read(in this.m_B) != 0 || this.m_A(A.Sref) != text)
			{
				this.m_A.Remove(A);
				continue;
			}
			string error = value2.Error;
			if (error != null)
			{
				this.m_A(AgentFrames.ChatPage(A.Ref, A.Sref, error));
				this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fp() + error);
				this.m_A.Remove(A);
				continue;
			}
			if (A2.A.Count == 0)
			{
				A2.A = value2.Items.Where((AgentChatItem P_0) => P_0.Version > A2.version).ToList();
				A2.a = value2.Version;
			}
			if (A2.A.Count == 0)
			{
				continue;
			}
			List<string> list = new List<string>();
			int num = 0;
			int num2 = AgentChatService.A(AgentChatService.A(Array.Empty<string>(), agentSession));
			foreach (AgentChatItem item2 in A2.A)
			{
				string text2 = AgentRelay.A(item2.Json);
				int num3 = AgentChatService.A(text2);
				if (num2 + num + num3 + list.Count >= 65536)
				{
					break;
				}
				list.Add(text2);
				num += num3;
			}
			if (!this.A(A.Ref, A.Sref, text, AgentChatService.A(list, agentSession), false))
			{
				this.m_A.Remove(A);
				continue;
			}
			A2.A.RemoveRange(0, list.Count);
			if (A2.A.Count == 0)
			{
				A2.version = A2.a;
			}
		}
		b();
	}

	public void Synchronize(bool enabled)
	{
		A(delegate
		{
			if (!enabled)
			{
				this.m_A.Clear();
				this.m_A.Clear();
				C();
			}
			else
			{
				foreach (var item in this.m_A.Keys.Where<(string, string)>(delegate((string Sref, string Ref) k)
				{
					i i = new i();
					i.A = k;
					return this.m_A(i.A.Sref) == null || !this.m_A.Snapshot.Sessions.Any(i.A);
				}).ToList())
				{
					this.m_A.Remove(item);
				}
			}
			b();
			DateTimeOffset value;
			if (enabled && this.m_A())
			{
				foreach (AgentSession item2 in this.m_A.Snapshot.Sessions.Where((AgentSession P_0) => P_0.Agent != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo() && !this.m_A.A(P_0.Id) && (!this.m_A.TryGetValue(P_0.Id, out value) || value <= this.m_A.GetUtcNow())))
				{
					A(item2);
				}
			}
		});
	}

	public void Revoke(string sref)
	{
		A(delegate
		{
			foreach (var item in this.m_A.Keys.Where<(string, string)>(((string Sref, string Ref) k) => k.Sref == sref).ToList())
			{
				this.m_A.Remove(item);
			}
			b();
		});
	}

	private void b()
	{
		HashSet<string> A = this.m_A.Snapshot.Sessions.Select((AgentSession P_0) => P_0.Id).ToHashSet<string>(StringComparer.Ordinal);
		A.UnionWith(this.m_A.Keys);
		this.m_A.Retain(A);
		foreach (string item in this.m_A.Keys.Where((string P_0) => !A.Contains(P_0)).ToList())
		{
			this.m_A.Remove(item);
		}
	}

	private void A(string P_0, string P_1, DateTimeOffset P_2)
	{
		DateTimeOffset dateTimeOffset = P_2 + TimeSpan.FromMinutes(2L);
		if (dateTimeOffset <= this.m_A.GetUtcNow())
		{
			return;
		}
		if (!this.m_A.TryGetValue(P_0, out (string, DateTimeOffset) value) || dateTimeOffset > value.Item2)
		{
			this.m_A[P_0] = (P_1, dateTimeOffset);
		}
		if (this.m_A.Count > 4)
		{
			string key = this.m_A.MinBy<KeyValuePair<string, (string, DateTimeOffset)>, DateTimeOffset>((KeyValuePair<string, (string Agent, DateTimeOffset Until)> p) => p.Value.Until).Key;
			this.m_A.Remove(key);
			b();
		}
		C();
	}

	private void C()
	{
		if (this.m_A.Count == 0)
		{
			this.m_A?.Dispose();
			this.m_A = null;
			return;
		}
		TimeSpan timeSpan = this.m_A.Values.Min<(string, DateTimeOffset), DateTimeOffset>(((string Agent, DateTimeOffset Until) p) => p.Until) - this.m_A.GetUtcNow();
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		if (this.m_A == null)
		{
			this.m_A = this.m_A.CreateTimer(delegate
			{
				A(delegate
				{
					foreach (string item in (from p in this.m_A
						where p.Value.Until <= this.m_A.GetUtcNow()
						select p.Key).ToList())
					{
						this.m_A.Remove(item);
					}
					b();
					C();
				});
			}, null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
		}
		this.m_A.Change(timeSpan, Timeout.InfiniteTimeSpan);
	}

	private AgentTranscriptResult A(AgentSession? session, string P_1)
	{
		if ((object)session != null)
		{
			if (!(session.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo()))
			{
				return this.m_A.Refresh(P_1, session.Agent);
			}
			return new AgentTranscriptResult(Array.Empty<AgentChatItem>(), 0L, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FP());
		}
		return new AgentTranscriptResult(Array.Empty<AgentChatItem>(), 0L, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz());
	}

	private void A(PermissionClosed P_0)
	{
		A(delegate
		{
			AgentTranscript agentTranscript = this.m_A;
			PermissionClosed closed = P_0;
			long at = this.m_A.GetUtcNow().ToUnixTimeMilliseconds();
			string sref = P_0.Sref;
			agentTranscript.RecordClosed(closed, at, (sref != null) ? this.m_a(sref) : null);
		});
	}

	private static string A(IEnumerable<string> P_0, AgentSession? session, bool P_2 = false, string? before = null)
	{
		JsonObject jsonObject = new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FQ()] = (object)session != null && session.State == AgentSessionState.Working };
		if (P_2)
		{
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BI()] = before;
		}
		string text = AgentRelay.A(jsonObject);
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fq() + string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FR(), P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fr() + text.Substring(1);
	}

	private static int A(string P_0)
	{
		return Encoding.UTF8.GetByteCount(P_0);
	}

	private bool A(string P_0, string P_1, string P_2, string P_3, bool P_4, bool P_5 = false)
	{
		if (Volatile.Read(in this.m_B) != 0 || this.m_A(P_1) != P_2)
		{
			return false;
		}
		string text = Base64Url.Encode(RandomNumberGenerator.GetBytes(16));
		AgentCiphertext enc = AgentSeal.Seal(P_2, text, P_3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FS(), P_0 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo() + text);
		this.m_A(P_4 ? AgentFrames.ChatPage(P_0, P_1, text, enc, P_5) : AgentFrames.ChatTurns(P_0, P_1, text, enc));
		if (P_4)
		{
			this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fs() + A(P_3));
		}
		return true;
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref this.m_B, 1) == 0)
		{
			this.m_A.Closed -= A;
			this.m_A.Writer.TryComplete();
			this.m_A.Writer.TryComplete();
		}
	}

	[CompilerGenerated]
	private async Task? c()
	{
		await foreach (Func<Task> item in this.m_A.Reader.ReadAllAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			try
			{
				await item().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
				this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nd());
			}
		}
	}

	[CompilerGenerated]
	private void D()
	{
		try
		{
			B();
		}
		finally
		{
			Volatile.Write(ref this.m_a, 0);
		}
	}

	[CompilerGenerated]
	private void A(object? P_0)
	{
		A(delegate
		{
			foreach (string item in (from p in this.m_A
				where p.Value.Until <= this.m_A.GetUtcNow()
				select p.Key).ToList())
			{
				this.m_A.Remove(item);
			}
			b();
			C();
		});
	}

	[CompilerGenerated]
	private void d()
	{
		foreach (string item in (from p in this.m_A
			where p.Value.Until <= this.m_A.GetUtcNow()
			select p.Key).ToList())
		{
			this.m_A.Remove(item);
		}
		b();
		C();
	}

	[CompilerGenerated]
	private bool A(KeyValuePair<string, (string Agent, DateTimeOffset Until)> p)
	{
		return p.Value.Until <= this.m_A.GetUtcNow();
	}
}

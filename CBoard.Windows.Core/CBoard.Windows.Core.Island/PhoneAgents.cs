using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Remote;
using CBoard.Windows.Core.Share;

namespace CBoard.Windows.Core.Island;

public sealed class PhoneAgents
{
	private sealed class A(IPhoneAgentRunner runner, string path, AgentSession session)
	{
		public readonly IPhoneAgentRunner A = runner;

		public readonly string A = path;

		public AgentSession A = session;

		public bool A;

		public DateTimeOffset? A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<PhoneAgents.A, bool> A;

		public static Func<char, bool> A;

		public static Func<PhoneAgents.A, AgentSession> A;

		public static Func<PhoneAgents.A, bool> a;

		public static Func<PhoneAgents.A, Task> A;

		public static Func<KeyValuePair<string, DateTimeOffset>, string> A;

		internal bool A(PhoneAgents.A P_0)
		{
			DateTimeOffset? dateTimeOffset = P_0.A;
			return !dateTimeOffset.HasValue;
		}

		internal bool A(char P_0)
		{
			if (!char.IsAsciiLetterOrDigit(P_0))
			{
				return P_0 != '-';
			}
			return false;
		}

		internal AgentSession a(PhoneAgents.A P_0)
		{
			return P_0.session;
		}

		internal bool B(PhoneAgents.A P_0)
		{
			DateTimeOffset? dateTimeOffset = P_0.A;
			return !dateTimeOffset.HasValue;
		}

		internal async Task b(PhoneAgents.A P_0)
		{
			await P_0.runner.EndAsync().ConfigureAwait(continueOnCapturedContext: false);
			await P_0.runner.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
		}

		internal string A(KeyValuePair<string, DateTimeOffset> P_0)
		{
			return P_0.Key;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public JsonElement A;

		internal bool A(string P_0)
		{
			if (P_0 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb())
			{
				return PhoneAgents.A(this.A, P_0) == null;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public PhoneAgents A;

		public RemoteResult<string> A;

		public A A;

		public IPhoneAgentRunner A;

		public Action A;

		internal bool A(A P_0)
		{
			return string.Equals(P_0.path, Path.TrimEndingDirectorySeparator(Path.GetFullPath(this.A.Value)), StringComparison.OrdinalIgnoreCase);
		}

		internal void A()
		{
			this.A.A(delegate
			{
				if (this.A != null)
				{
					DateTimeOffset? dateTimeOffset = this.A.A;
					if (!dateTimeOffset.HasValue && this.A.A)
					{
						this.A.A = false;
						A obj = this.A;
						AgentSession agentSession = this.A.session._003CClone_003E_0024();
						agentSession.State = AgentSessionState.Done;
						agentSession.UpdatedAt = this.A.m_A.GetUtcNow();
						agentSession.StateSince = this.A.m_A.GetUtcNow();
						obj.session = agentSession;
						this.A.A();
					}
				}
			});
		}

		internal void a()
		{
			if (this.A != null)
			{
				DateTimeOffset? dateTimeOffset = this.A.A;
				if (!dateTimeOffset.HasValue && this.A.A)
				{
					this.A.A = false;
					A obj = this.A;
					AgentSession agentSession = this.A.session._003CClone_003E_0024();
					agentSession.State = AgentSessionState.Done;
					agentSession.UpdatedAt = this.A.m_A.GetUtcNow();
					agentSession.StateSince = this.A.m_A.GetUtcNow();
					obj.session = agentSession;
					this.A.A();
				}
			}
		}

		internal void A(int P_0)
		{
			C c = new C
			{
				A = this,
				A = P_0
			};
			this.A.A(c.A);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public int A;

		public b A;

		internal void A()
		{
			if (this.A.A != null)
			{
				this.A.A.A(this.A.A, (this.A == 0) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HY() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jM(), this.A);
			}
			this.A.A.DisposeAsync();
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public DateTimeOffset A;

		public Func<KeyValuePair<string, DateTimeOffset>, bool> A;

		public Func<A, bool> A;

		internal bool A(KeyValuePair<string, DateTimeOffset> P_0)
		{
			return this.A - P_0.Value >= TimeSpan.FromMinutes(10L);
		}

		internal bool A(A P_0)
		{
			DateTimeOffset? a = P_0.A;
			if (a.HasValue)
			{
				DateTimeOffset valueOrDefault = a.GetValueOrDefault();
				return this.A - valueOrDefault >= TimeSpan.FromMinutes(10L);
			}
			return false;
		}
	}

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1);

	private readonly Dictionary<string, A> m_A = new Dictionary<string, A>();

	private readonly Dictionary<string, DateTimeOffset> m_A = new Dictionary<string, DateTimeOffset>();

	private readonly ECDiffieHellman m_A;

	private readonly string m_A;

	private readonly Func<string, string?> m_A;

	private readonly Func<string, string?> m_a;

	private readonly Func<bool> m_A;

	private readonly Func<string, string, string, string, RemoteResult<string>> m_A;

	private readonly Func<IReadOnlyList<string>> m_A;

	private readonly Func<IPhoneAgentRunner> m_A;

	private readonly Action<object> m_A;

	private readonly Action<string> m_A;

	private readonly AgentSessionTracker m_A;

	private readonly TimeProvider m_A;

	private IReadOnlyList<AgentSession> m_A = Array.Empty<AgentSession>();

	private bool m_A;

	[CompilerGenerated]
	private readonly TimeSpan m_A = TimeSpan.FromSeconds(10L);

	internal TimeSpan StartTimeout
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = timeSpan;
		}
	}

	public PhoneAgents(ECDiffieHellman key, string pc, AgentSessionTracker tracker, Func<string, string?> phoneKey, Func<string, string?> phoneKind, Func<bool> enabled, Func<string, string, string, string, RemoteResult<string>> folder, Func<IReadOnlyList<string>> installed, Func<IPhoneAgentRunner> runner, Action<object> send, Action<string> log, TimeProvider? time = null)
	{
		this.m_A = key;
		this.m_A = pc;
		this.m_A = tracker;
		this.m_A = phoneKey;
		this.m_a = phoneKind;
		this.m_A = enabled;
		this.m_A = folder;
		this.m_A = installed;
		this.m_A = runner;
		this.m_A = send;
		this.m_A = log;
		this.m_A = time ?? TimeProvider.System;
		tracker.PhoneSessions = () => Volatile.Read(in this.m_A);
	}

	public async Task HandleAsync(AgentSay message)
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		string reference = null;
		string text;
		try
		{
			a();
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OT();
			JsonDocument jsonDocument = null;
			try
			{
				string text2 = this.m_A(message.Sref);
				if (text2 != null && !this.m_A.ContainsKey(message.Id))
				{
					jsonDocument = JsonDocument.Parse(AgentSeal.OpenSay(this.m_A, text2, this.m_A, message.Id, message.Enc));
					this.m_A[message.Id] = this.m_A.GetUtcNow();
				}
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is ProtocolException || ex is JsonException || ex is ArgumentException) ? 1 : 0) != 0)
			{
			}
			using (jsonDocument)
			{
				if (jsonDocument != null && A(jsonDocument.RootElement))
				{
					(text, reference) = await A(message.Sref, jsonDocument.RootElement).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		catch (Exception)
		{
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mo();
		}
		finally
		{
			this.m_A.Release();
		}
		if (text != null)
		{
			this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ot() + text);
		}
		this.m_A(AgentFrames.Said(message.Sref, message.Id, text, reference));
	}

	private bool A(JsonElement P_0)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb(), out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2) || Math.Abs((decimal)value2 - (decimal)this.m_A.GetUtcNow().ToUnixTimeMilliseconds()) > 300000m)
		{
			return false;
		}
		string text = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ji());
		string[] array = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jJ()) ? new string[7]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ji(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cZ(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jk(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy()
		} : ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jj()) ? new string[4]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ji(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()
		} : ((!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jK())) ? Array.Empty<string>() : new string[4]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ji(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jL()
		})));
		string[] array2 = array;
		if (array2.Length == 0 || P_0.EnumerateObject().Count() != array2.Length || array2.Any((string text3) => text3 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb() && A(P_0, text3) == null))
		{
			return false;
		}
		if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jJ()))
		{
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jj()))
			{
				if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jK())
				{
					bool flag = B(P_0);
					if (flag)
					{
						string text2 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jL());
						bool flag2 = ((text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jl() || text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()) ? true : false);
						flag = flag2;
					}
					return flag;
				}
				return false;
			}
			return B(P_0) && a(P_0);
		}
		int length = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cZ()).Length;
		return length > 0 && length <= 200 && A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jk()).Length <= 32767 && A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy()).Length <= 200 && a(P_0);
	}

	private static string? A(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static bool a(JsonElement P_0)
	{
		int? num = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())?.Length;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 1)
			{
				return valueOrDefault <= 8000;
			}
		}
		return false;
	}

	private static bool B(JsonElement P_0)
	{
		int? num = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk())?.Length;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				return valueOrDefault <= 100;
			}
		}
		return false;
	}

	private async Task<(string? Error, string? Ref)> A(string P_0, JsonElement P_1)
	{
		if (PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ji()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jJ())
		{
			if (this.m_A || !this.m_A())
			{
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bb(), Ref: null);
			}
			RemoteResult<string> A = this.m_A(P_0, PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy()), PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cZ()), PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jk()));
			string error = A.Error;
			if (error != null)
			{
				return (Error: error, Ref: null);
			}
			if (A.Value == null || !Directory.Exists(A.Value))
			{
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EA(), Ref: null);
			}
			string text = PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf());
			string text2 = text;
			bool flag = ((text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi() || text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()) ? true : false);
			if (!flag || !this.m_A().Contains(text))
			{
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Op(), Ref: null);
			}
			List<A> list = this.m_A.Values.Where(delegate(A a2)
			{
				DateTimeOffset? dateTimeOffset2 = a2.A;
				return !dateTimeOffset2.HasValue;
			}).ToList();
			if (list.Count >= 3)
			{
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OQ(), Ref: null);
			}
			A a = list.FirstOrDefault((A a2) => string.Equals(a2.path, Path.TrimEndingDirectorySeparator(Path.GetFullPath(A.Value)), StringComparison.OrdinalIgnoreCase));
			if (a != null)
			{
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oq(), Ref: a.session.Id);
			}
			IPhoneAgentRunner A2 = this.m_A();
			A A3 = null;
			A2.TurnCompleted += delegate
			{
				this.A(delegate
				{
					if (A3 != null)
					{
						DateTimeOffset? dateTimeOffset2 = A3.A;
						if (!dateTimeOffset2.HasValue && A3.A)
						{
							A3.A = false;
							A obj4 = A3;
							AgentSession agentSession2 = A3.session._003CClone_003E_0024();
							agentSession2.State = AgentSessionState.Done;
							agentSession2.UpdatedAt = this.m_A.GetUtcNow();
							agentSession2.StateSince = this.m_A.GetUtcNow();
							obj4.session = agentSession2;
							this.A();
						}
					}
				});
			};
			b CS_0024_003C_003E8__locals0;
			A2.Exited += delegate(int num)
			{
				C c = new C();
				c.A = CS_0024_003C_003E8__locals0;
				c.A = num;
				this.A(c.A);
			};
			try
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(StartTimeout);
				string text3 = await A2.StartAsync(text, A.Value, PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()), killOnClose: true, cancellationTokenSource.Token).WaitAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				int length = text3.Length;
				flag = ((length < 1 || length > 100) ? true : false);
				if (flag || text3.Any((char c) => !char.IsAsciiLetterOrDigit(c) && c != '-') || this.m_A.ContainsKey(text3))
				{
					throw new InvalidOperationException();
				}
				DateTimeOffset utcNow = this.m_A.GetUtcNow();
				A3 = new A(A2, Path.TrimEndingDirectorySeparator(Path.GetFullPath(A.Value)), new AgentSession(text3, text, Path.GetFileName(Path.TrimEndingDirectorySeparator(A.Value)), null, 0L, null, AgentSessionState.Working, utcNow)
				{
					Phone = new PhoneAgentInfo(P_0, this.m_a(P_0) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OR(), PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cZ()), PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jk()))
				});
				this.m_A.Add(text3, A3);
				A3.A = true;
				this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Or() + text);
				this.A();
				return (Error: null, Ref: text3);
			}
			catch
			{
				if (A3 != null)
				{
					this.m_A.Remove(A3.session.Id);
				}
				await A2.EndAsync().ConfigureAwait(continueOnCapturedContext: false);
				await A2.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
				this.A();
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mo(), Ref: null);
			}
		}
		string text4 = PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk());
		if (!this.m_A.TryGetValue(text4, out A value) || value.session.Phone.Sref != P_0)
		{
			return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OS(), Ref: null);
		}
		DateTimeOffset? dateTimeOffset = value.A;
		if (dateTimeOffset.HasValue)
		{
			return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Os(), Ref: null);
		}
		if (PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ji()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jj())
		{
			if (value.A)
			{
				return (Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GA(), Ref: null);
			}
			value.A = true;
			try
			{
				await value.runner.SendAsync(PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				value.A = false;
				throw;
			}
			A obj3 = value;
			AgentSession agentSession = value.session._003CClone_003E_0024();
			agentSession.State = AgentSessionState.Working;
			agentSession.UpdatedAt = this.m_A.GetUtcNow();
			agentSession.StateSince = this.m_A.GetUtcNow();
			obj3.session = agentSession;
			this.A();
		}
		else if (!(PhoneAgents.A(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jL()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jl()))
		{
			await this.A(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BG()).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (value.A)
		{
			await value.runner.InterruptAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		return (Error: null, Ref: text4);
	}

	private async Task A(Action P_0)
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			P_0();
		}
		finally
		{
			this.m_A.Release();
		}
	}

	private void A()
	{
		Volatile.Write(ref this.m_A, this.m_A.Values.Select((A P_0) => P_0.session).ToArray());
		this.m_A.PhoneChanged();
	}

	private void A(A P_0, string P_1, int? P_2 = null)
	{
		DateTimeOffset? dateTimeOffset = P_0.A;
		if (!dateTimeOffset.HasValue)
		{
			P_0.A = this.m_A.GetUtcNow();
			P_0.A = false;
			AgentSession agentSession = P_0.session._003CClone_003E_0024();
			agentSession.State = ((P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jM()) ? AgentSessionState.Error : AgentSessionState.Done);
			agentSession.UpdatedAt = P_0.A.Value;
			agentSession.StateSince = P_0.A.Value;
			PhoneAgentInfo phoneAgentInfo = P_0.session.Phone._003CClone_003E_0024();
			phoneAgentInfo.End = P_1;
			phoneAgentInfo.Code = ((P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jM()) ? P_2 : ((int?)null));
			agentSession.Phone = phoneAgentInfo;
			P_0.session = agentSession;
			Action<string> action = this.m_A;
			string text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jm();
			string text2;
			if (!(P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jM()))
			{
				text2 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();
			}
			else
			{
				string text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jN();
				int? num = P_2;
				text2 = text3 + num;
			}
			action(text + P_1 + text2);
			A();
			this.m_A.RemoveSession(P_0.session.Id);
		}
	}

	private async Task A(A P_0, string P_1)
	{
		A(P_0, P_1, null);
		await P_0.runner.EndAsync().ConfigureAwait(continueOnCapturedContext: false);
		await P_0.runner.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task StopOnPcAsync(string reference)
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (this.m_A.TryGetValue(reference, out A value))
			{
				DateTimeOffset? dateTimeOffset = value.A;
				if (!dateTimeOffset.HasValue)
				{
					await A(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nU()).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public async Task QuitAsync(Func<Task> flush)
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			this.m_A = true;
			List<A> list = this.m_A.Values.Where(delegate(A P_0)
			{
				DateTimeOffset? dateTimeOffset = P_0.A;
				return !dateTimeOffset.HasValue;
			}).ToList();
			foreach (A item in list)
			{
				A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OU(), null);
			}
			try
			{
				await flush().WaitAsync(TimeSpan.FromSeconds(1L)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
			await Task.WhenAll(((IEnumerable<A>)list).Select((Func<A, Task>)async delegate(A P_0)
			{
				await P_0.runner.EndAsync().ConfigureAwait(continueOnCapturedContext: false);
				await P_0.runner.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
			})).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public async Task TickAsync()
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			a();
		}
		finally
		{
			this.m_A.Release();
		}
	}

	private void a()
	{
		DateTimeOffset A = this.m_A.GetUtcNow();
		bool flag = false;
		string[] array = (from P_0 in this.m_A
			where A - P_0.Value >= TimeSpan.FromMinutes(10L)
			select P_0.Key).ToArray();
		foreach (string key in array)
		{
			this.m_A.Remove(key);
		}
		A[] array2 = this.m_A.Values.Where(delegate(A P_0)
		{
			DateTimeOffset? dateTimeOffset = P_0.A;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				return A - valueOrDefault >= TimeSpan.FromMinutes(10L);
			}
			return false;
		}).ToArray();
		foreach (A a in array2)
		{
			this.m_A.Remove(a.session.Id);
			flag = true;
			this.m_A.RemoveSession(a.session.Id);
			a.runner.DisposeAsync();
		}
		if (flag)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private IReadOnlyList<AgentSession> B()
	{
		return Volatile.Read(in this.m_A);
	}
}

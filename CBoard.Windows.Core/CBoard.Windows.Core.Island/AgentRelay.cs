using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using A;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Share;
using a;

namespace CBoard.Windows.Core.Island;

public sealed class AgentRelay : IDisposable
{
	private sealed class A(AgentCiphertext Enc, AgentAnswerCiphertext Pre, byte[] Key) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly AgentCiphertext m_A;

		[CompilerGenerated]
		private readonly AgentAnswerCiphertext m_A;

		[CompilerGenerated]
		private readonly byte[] m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public AgentCiphertext Enc
		{
			[CompilerGenerated]
			get
			{
				return this.Enc;
			}
			[CompilerGenerated]
			init
			{
				this.Enc = a;
			}
		}

		public AgentAnswerCiphertext Pre
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public byte[] Key
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public A(AgentCiphertext Enc, AgentAnswerCiphertext Pre, byte[] Key)
		{
			this.m_A = Enc;
			this.m_A = Pre;
			this.m_A = Key;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nn());
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nO());
			P_0.Append(Enc);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.no());
			P_0.Append(Pre);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nP());
			P_0.Append(Key);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<AgentCiphertext>.Default.GetHashCode(this.Enc)) * -1521134295 + EqualityComparer<AgentAnswerCiphertext>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<AgentCiphertext>.Default.Equals(this.Enc, other.Enc) && EqualityComparer<AgentAnswerCiphertext>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out AgentCiphertext P_0, out AgentAnswerCiphertext P_1, out byte[] P_2)
		{
			P_0 = Enc;
			P_1 = Pre;
			P_2 = Key;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<string?> A;

		public static Func<IReadOnlyList<string>> A;

		public static Func<RemoteSessionInfo, bool> A;

		public static Func<RemoteSessionInfo, bool> a;

		public static Func<RemoteSessionInfo, string> A;

		public static Func<Dictionary<string, A>, IEnumerable<A>> A;

		public static Func<AgentSession, bool> A;

		public static Func<KeyValuePair<string, A>, string> A;

		public static Func<KeyValuePair<string, A>, AgentCiphertext> A;

		public static Func<KeyValuePair<string, A>, string> a;

		public static Func<KeyValuePair<string, A>, AgentAnswerCiphertext> A;

		public static Func<JsonObject, bool> A;

		public static Func<JsonNode, string> A;

		public static Func<string, bool> A;

		public static Func<string, bool> a;

		public static Func<string, JsonNode> A;

		public static Func<JsonObject, IEnumerable<(char Sign, string Text)>> A;

		public static Func<(char Sign, string Text), bool> A;

		public static Func<(char Sign, string Text), string> A;

		public static MatchEvaluator A;

		public static Func<string, (char, string line)> A;

		public static Func<string, (char, string line)> a;

		public static Func<KeyValuePair<string, JsonNode>, string> A;

		public static Func<AgentQuestionOption, string> A;

		public static Func<Dictionary<string, A>, IEnumerable<A>> a;

		internal string? A()
		{
			return null;
		}

		internal IReadOnlyList<string> a()
		{
			return Array.Empty<string>();
		}

		internal bool A(RemoteSessionInfo P_0)
		{
			if (!P_0.Approved)
			{
				return P_0.Pub != null;
			}
			return false;
		}

		internal bool a(RemoteSessionInfo P_0)
		{
			if (P_0.Approved)
			{
				return P_0.Pub != null;
			}
			return false;
		}

		internal string B(RemoteSessionInfo P_0)
		{
			return P_0.Sref;
		}

		internal IEnumerable<A> A(Dictionary<string, A> P_0)
		{
			return P_0.Values;
		}

		internal bool A(AgentSession P_0)
		{
			return AgentIds.IsKnown(P_0.Agent);
		}

		internal string A(KeyValuePair<string, A> P_0)
		{
			return P_0.Key;
		}

		internal AgentCiphertext a(KeyValuePair<string, A> P_0)
		{
			return P_0.Value.Enc;
		}

		internal string B(KeyValuePair<string, A> P_0)
		{
			return P_0.Key;
		}

		internal AgentAnswerCiphertext b(KeyValuePair<string, A> P_0)
		{
			return P_0.Value.Pre;
		}

		internal bool A(JsonObject P_0)
		{
			return AgentRelay.A((JsonNode?)P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz()) != null;
		}

		internal string A(JsonNode P_0)
		{
			return AgentRelay.A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.np());
		}

		internal bool A(string P_0)
		{
			return P_0.Length > 0;
		}

		internal bool a(string P_0)
		{
			string text = P_0.Trim().ToLowerInvariant();
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HM() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nQ())
			{
				return true;
			}
			return false;
		}

		internal JsonNode B(string P_0)
		{
			return JsonValue.Create(P_0);
		}

		internal IEnumerable<(char Sign, string Text)> a(JsonObject P_0)
		{
			return AgentRelay.a(AgentRelay.A((JsonNode?)P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nq()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), AgentRelay.A((JsonNode?)P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nR()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
		}

		internal bool A((char Sign, string Text) l)
		{
			return l.Sign != ' ';
		}

		internal string a((char Sign, string Text) l)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(l.Sign);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF());
			defaultInterpolatedStringHandler.AppendFormatted(l.Text);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal string A(Match P_0)
		{
			if (P_0.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nr()].Success)
			{
				InlineArray2<char> buffer = default(InlineArray2<char>);
				p.a<InlineArray2<char>, char>(ref buffer, 0) = (char)Convert.ToInt32(P_0.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nr()].Value, 16);
				p.a<InlineArray2<char>, char>(ref buffer, 1) = (char)Convert.ToInt32(P_0.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nS()].Value, 16);
				return new string(p.A<InlineArray2<char>, char>(in buffer, 2));
			}
			if (!P_0.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf()].Success)
			{
				return P_0.Value;
			}
			char c = (char)Convert.ToInt32(P_0.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf()].Value, 16);
			if (c < ' ' || char.IsSurrogate(c))
			{
				return P_0.Value.ToLowerInvariant();
			}
			return c.ToString();
		}

		internal (char, string line) b(string P_0)
		{
			return ('-', line: P_0);
		}

		internal (char, string line) C(string P_0)
		{
			return ('+', line: P_0);
		}

		internal string A(KeyValuePair<string, JsonNode> P_0)
		{
			return P_0.Key;
		}

		internal string A(AgentQuestionOption P_0)
		{
			return Regex.Escape(P_0.Label);
		}

		internal IEnumerable<A> a(Dictionary<string, A> P_0)
		{
			return P_0.Values;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public IReadOnlyList<RemoteSessionInfo> A;

		public AgentRelay A;

		public Func<string, bool> A;

		public Func<string, bool> a;

		internal bool A(string P_0)
		{
			b b = new b
			{
				A = P_0
			};
			return this.A.All(b.A);
		}

		internal bool a(string P_0)
		{
			C c = new C
			{
				A = P_0
			};
			return this.A.m_A.All(c.A);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public string A;

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Sref != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public string A;

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Sref != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Sref == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public string A;

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Sref == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public string A;

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Sref != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public AgentSession A;

		internal bool A(PendingPermission P_0)
		{
			return P_0.SessionId == this.A.Id;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public PendingPermission A;

		public Dictionary<string, A> A;

		public Func<RemoteSessionInfo, bool> A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A.SessionId;
		}

		internal bool A(PendingPermission P_0)
		{
			return P_0.RequestId == this.A.RequestId;
		}

		internal bool A(RemoteSessionInfo P_0)
		{
			return !this.A.ContainsKey(P_0.Sref);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct F
	{
		public int A;

		public bool A;
	}

	[CompilerGenerated]
	private sealed class f
	{
		public AgentAnswer A;

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Sref == this.A.Sref;
		}

		internal bool A(PendingPermission P_0)
		{
			return P_0.RequestId == this.A.Req;
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public PendingPermission A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A.SessionId;
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public PermissionClosed A;

		internal bool A(PendingPermission P_0)
		{
			return P_0.RequestId != this.A.Request.RequestId;
		}
	}

	private readonly object m_A = new object();

	private readonly AgentSessionTracker m_A;

	private readonly IDictionary<string, string> m_A;

	private readonly Action m_A;

	private readonly Action<object> m_A;

	private readonly Action<string> m_A;

	private readonly Func<AgentSession, string> m_A;

	private readonly TimeProvider m_A;

	private readonly Dictionary<string, RemoteApproval> m_A = new Dictionary<string, RemoteApproval>();

	private readonly Dictionary<string, Dictionary<string, A>> m_A = new Dictionary<string, Dictionary<string, A>>();

	private readonly HashSet<string> m_A = new HashSet<string>();

	private IReadOnlyList<RemoteSessionInfo> m_A = Array.Empty<RemoteSessionInfo>();

	private IslandSnapshot m_A = IslandSnapshot.Empty;

	private bool m_A;

	private bool m_a;

	[CompilerGenerated]
	private Func<string?> m_A = () => (string?)null;

	[CompilerGenerated]
	private Func<IReadOnlyList<string>> m_A = () => Array.Empty<string>();

	[CompilerGenerated]
	private Action<PendingPermission, string, string, PermissionReply>? m_A;

	public Func<string?> PcPublicKey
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

	public Func<IReadOnlyList<string>> StartAgents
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

	public bool HasRequestsAwaitingAway
	{
		get
		{
			lock (this.m_A)
			{
				return this.m_A && this.m_A.Pending.Any((PendingPermission P_0) => !this.m_A.Contains(P_0.RequestId) && P_0.ReceivedAt + IslandProtocol.PermissionWait > this.m_A.GetUtcNow());
			}
		}
	}

	public bool HasApprovedPhone
	{
		get
		{
			lock (this.m_A)
			{
				return this.m_A && this.m_A.Count != 0;
			}
		}
	}

	public event Action<PendingPermission, string, string, PermissionReply>? PhoneAnswered
	{
		[CompilerGenerated]
		add
		{
			Action<PendingPermission, string, string, PermissionReply> action = this.m_A;
			Action<PendingPermission, string, string, PermissionReply> action2;
			do
			{
				action2 = action;
				Action<PendingPermission, string, string, PermissionReply> value2 = (Action<PendingPermission, string, string, PermissionReply>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PendingPermission, string, string, PermissionReply> action = this.m_A;
			Action<PendingPermission, string, string, PermissionReply> action2;
			do
			{
				action2 = action;
				Action<PendingPermission, string, string, PermissionReply> value2 = (Action<PendingPermission, string, string, PermissionReply>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public AgentRelay(AgentSessionTracker tracker, IDictionary<string, string> pins, Action save, Action<object> send, Action<string> log, Func<AgentSession, string> host, TimeProvider? time = null)
	{
		this.m_A = tracker;
		this.m_A = pins;
		this.m_A = save;
		this.m_A = send;
		this.m_A = log;
		this.m_A = host;
		this.m_A = time ?? TimeProvider.System;
		tracker.Closed += A;
	}

	public static bool IsAway(bool locked, TimeSpan idle)
	{
		if (!locked)
		{
			return idle >= TimeSpan.FromSeconds(60L);
		}
		return true;
	}

	public void AwayChanged(bool away)
	{
		lock (this.m_A)
		{
			this.m_a = away;
			if (!this.m_A || !away)
			{
				return;
			}
			foreach (PendingPermission item in this.m_A.Pending.Where((PendingPermission P_0) => this.m_A.ContainsKey(P_0.RequestId) && !this.m_A.Contains(P_0.RequestId)))
			{
				A(item);
			}
		}
	}

	public void Approval(RemoteApproval approval)
	{
		lock (this.m_A)
		{
			this.m_A[approval.Sref] = approval;
		}
	}

	public void ApprovalAnswered(string sref, bool allow)
	{
		lock (this.m_A)
		{
			if (this.m_A.Remove(sref, out RemoteApproval value) && allow && !(value.ExpiresAt <= this.m_A.GetUtcNow()) && value.Pub != null && A(sref, value.Pub, out var flag) && flag)
			{
				this.m_A();
			}
		}
	}

	public void ApprovalClosed(string sref)
	{
		lock (this.m_A)
		{
			this.m_A.Remove(sref);
		}
	}

	private bool A(string P_0, string P_1, out bool P_2)
	{
		P_2 = false;
		if (this.m_A.TryGetValue(P_0, out string value) && value != P_1)
		{
			this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fY());
			return false;
		}
		try
		{
			using (P256Keys.ImportPublicKeyX963(Base64Url.Decode(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Db(), 65)))
			{
				if (this.m_A.ContainsKey(P_0))
				{
					return true;
				}
				this.m_A[P_0] = P_1;
				P_2 = true;
				return true;
			}
		}
		catch (Exception ex) when (((ex is CryptographicException || ex is ProtocolException || ex is ArgumentException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	public void Sessions(IReadOnlyList<RemoteSessionInfo> sessions)
	{
		lock (this.m_A)
		{
			bool flag = false;
			foreach (string item in this.m_A.Keys.Where(delegate(string P_0)
			{
				b b = new b();
				b.A = P_0;
				return sessions.All(b.A);
			}).ToList())
			{
				flag |= this.m_A.Remove(item);
			}
			foreach (RemoteSessionInfo item2 in sessions.Where((RemoteSessionInfo P_0) => !P_0.Approved && P_0.Pub != null))
			{
				if (this.m_A.TryGetValue(item2.Sref, out string value) && value != item2.Pub)
				{
					this.m_A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fY());
				}
			}
			List<RemoteSessionInfo> list = new List<RemoteSessionInfo>();
			foreach (RemoteSessionInfo item3 in sessions.Where((RemoteSessionInfo P_0) => P_0.Approved && P_0.Pub != null).DistinctBy((RemoteSessionInfo P_0) => P_0.Sref))
			{
				if (A(item3.Sref, item3.Pub, out var flag2))
				{
					list.Add(item3);
				}
				flag = flag || flag2;
			}
			if (flag)
			{
				this.m_A();
			}
			this.m_A = list;
			foreach (Dictionary<string, A> value2 in this.m_A.Values)
			{
				foreach (string item4 in value2.Keys.Where(delegate(string P_0)
				{
					C c = new C();
					c.A = P_0;
					return this.m_A.All(c.A);
				}).ToList())
				{
					CryptographicOperations.ZeroMemory(value2[item4].Key);
					value2.Remove(item4);
				}
			}
			PublishSessions();
			if (!this.m_A)
			{
				return;
			}
			foreach (PendingPermission item5 in this.m_A.Pending)
			{
				A(item5);
			}
		}
	}

	public string? PhoneKey(string sref)
	{
		return PhoneKey(sref, whileDisabled: false);
	}

	public string? PhoneKey(string sref, bool whileDisabled)
	{
		lock (this.m_A)
		{
			return (!(this.m_A || whileDisabled)) ? null : this.m_A.FirstOrDefault((RemoteSessionInfo P_0) => P_0.Sref == sref)?.Pub;
		}
	}

	public string? PhoneKind(string sref)
	{
		lock (this.m_A)
		{
			return this.m_A.FirstOrDefault((RemoteSessionInfo P_0) => P_0.Sref == sref)?.Kind;
		}
	}

	public void Revoke(string sref)
	{
		lock (this.m_A)
		{
			if (this.m_A.Remove(sref))
			{
				this.m_A();
			}
			this.m_A = this.m_A.Where((RemoteSessionInfo P_0) => P_0.Sref != sref).ToList();
			this.m_A.Remove(sref);
			foreach (Dictionary<string, A> value2 in this.m_A.Values)
			{
				if (value2.Remove(sref, out var value))
				{
					CryptographicOperations.ZeroMemory(value.Key);
				}
			}
		}
	}

	public void SignOut()
	{
		lock (this.m_A)
		{
			this.m_A = false;
			this.m_A = IslandSnapshot.Empty;
			this.m_A.Clear();
			foreach (A item in this.m_A.Values.SelectMany((Dictionary<string, A> P_0) => P_0.Values))
			{
				CryptographicOperations.ZeroMemory(item.Key);
			}
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A = Array.Empty<RemoteSessionInfo>();
			if (this.m_A.Count != 0)
			{
				this.m_A.Clear();
				this.m_A();
			}
		}
	}

	public void Update(IslandSnapshot snapshot, bool enabled, bool away)
	{
		lock (this.m_A)
		{
			this.m_A = snapshot;
			this.m_A = enabled;
			AwayChanged(away);
			if (!enabled)
			{
				return;
			}
			foreach (PendingPermission item in snapshot.Pending.Where((PendingPermission P_0) => !this.m_A.ContainsKey(P_0.RequestId)))
			{
				A(item);
			}
		}
	}

	public void Reconnect()
	{
		lock (this.m_A)
		{
			PublishSessions();
			if (!this.m_A)
			{
				return;
			}
			foreach (PendingPermission item in this.m_A.Pending)
			{
				A(item);
			}
		}
	}

	public void PublishSessions()
	{
		lock (this.m_A)
		{
			List<AgentSessionFrame> sessions = (this.m_A ? this.m_A.Sessions.Where((AgentSession P_0) => AgentIds.IsKnown(P_0.Agent)).Select(delegate(AgentSession P_0)
			{
				string id = P_0.Id;
				string agent = P_0.Agent;
				string state = State(P_0, this.m_A.Pending);
				long since = P_0.StateSince.ToUnixTimeMilliseconds();
				string id2 = P_0.Id;
				PhoneAgentInfo phone = P_0.Phone;
				return new AgentSessionFrame(id, agent, state, since, A(id2, ((object)phone != null) ? JsonSerializer.Serialize(new A<string, string, string, string, string>(P_0.ProjectName, this.m_A(P_0), phone.Kind, phone.Root, phone.Rel)) : JsonSerializer.Serialize(new a<string, string>(P_0.ProjectName, this.m_A(P_0)))), (!(P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())) ? 1 : 0, P_0.Phone?.Sref, P_0.Phone?.End, P_0.Phone?.Code);
			}).ToList() : new List<AgentSessionFrame>());
			this.m_A(AgentFrames.Sessions(this.m_A, sessions, this.m_A ? PcPublicKey() : null, StartAgents()));
		}
	}

	public static string State(AgentSession session, IReadOnlyList<PendingPermission> pending)
	{
		PendingPermission pendingPermission = pending.FirstOrDefault((PendingPermission P_0) => P_0.SessionId == session.Id);
		if ((object)pendingPermission != null)
		{
			return (pendingPermission.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ();
		}
		return session.State switch
		{
			AgentSessionState.Idle => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bd(), 
			AgentSessionState.Working => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GA(), 
			AgentSessionState.NeedsApproval => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ(), 
			AgentSessionState.NeedsInput => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz(), 
			AgentSessionState.Done => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ga(), 
			AgentSessionState.Error => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK(), 
			_ => throw new ArgumentOutOfRangeException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GB(), session.State, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gb()), 
		};
	}

	private Dictionary<string, AgentCiphertext> A(string P_0, string P_1)
	{
		Dictionary<string, AgentCiphertext> dictionary = new Dictionary<string, AgentCiphertext>();
		foreach (RemoteSessionInfo item in this.m_A)
		{
			dictionary[item.Sref] = AgentSeal.Seal(item.Pub, P_0, P_1);
		}
		return dictionary;
	}

	private void A(PendingPermission P_0)
	{
		if (P_0.ReceivedAt + IslandProtocol.PermissionWait <= this.m_A.GetUtcNow())
		{
			return;
		}
		AgentSession agentSession = this.m_A.Sessions.FirstOrDefault((AgentSession agentSession2) => agentSession2.Id == P_0.SessionId);
		if ((object)agentSession == null || !this.m_A.Snapshot.Pending.Any((PendingPermission pendingPermission) => pendingPermission.RequestId == P_0.RequestId))
		{
			return;
		}
		if (!this.m_A.TryGetValue(P_0.RequestId, out Dictionary<string, A> A))
		{
			this.m_A[P_0.RequestId] = (A = new Dictionary<string, A>());
		}
		bool flag;
		JsonObject jsonObject = AgentRelay.A(P_0.ToolInputJson ?? P_0.ToolInput, out flag);
		if (P_0.ToolInputJson == null && jsonObject.Count == 0 && P_0.ToolInput.Length > 0)
		{
			jsonObject = AgentRelay.A(JsonSerializer.Serialize(new Dictionary<string, string> { [(P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GC()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc()] = P_0.ToolInput }), out flag);
		}
		string plaintextJson = JsonSerializer.Serialize(new B<string, string, string, JsonObject, bool>(P_0.ProjectName, this.m_A(agentSession), P_0.ToolName, jsonObject, flag || P_0.ToolInputTruncated));
		string text = null;
		foreach (RemoteSessionInfo item in this.m_A.Where((RemoteSessionInfo remoteSessionInfo) => !A.ContainsKey(remoteSessionInfo.Sref)))
		{
			if (text == null)
			{
				text = a(P_0);
			}
			byte[] key2;
			AgentCiphertext enc = AgentSeal.Seal(item.Pub, P_0.RequestId, plaintextJson, out key2);
			A[item.Sref] = new A(enc, AgentSeal.Encrypt(key2, P_0.RequestId + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GD(), text), key2);
		}
		this.m_A(AgentFrames.Request(P_0.RequestId, P_0.SessionId, agentSession.Agent, (P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ(), (P_0.ReceivedAt + IslandProtocol.PermissionWait).ToUnixTimeMilliseconds(), this.m_a, A.ToDictionary<KeyValuePair<string, A>, string, AgentCiphertext>((KeyValuePair<string, A> keyValuePair) => keyValuePair.Key, (KeyValuePair<string, A> keyValuePair) => keyValuePair.Value.Enc), A.ToDictionary<KeyValuePair<string, A>, string, AgentAnswerCiphertext>((KeyValuePair<string, A> keyValuePair) => keyValuePair.Key, (KeyValuePair<string, A> keyValuePair) => keyValuePair.Value.Pre)));
		if (this.m_a)
		{
			this.m_A.Add(P_0.RequestId);
		}
	}

	internal static string a(PendingPermission P_0)
	{
		bool flag;
		JsonObject jsonObject = A(P_0.ToolInputJson ?? P_0.ToolInput, out flag);
		if (P_0.ToolInputJson == null && jsonObject.Count == 0 && P_0.ToolInput.Length > 0)
		{
			jsonObject = A(JsonSerializer.Serialize(new Dictionary<string, string> { [(P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GC()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc()] = P_0.ToolInput }), out flag);
		}
		List<JsonObject> list = ((P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy() && jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gd()] is JsonArray source) ? (from jsonObject4 in source.OfType<JsonObject>()
			where A(jsonObject4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz()) != null
			select jsonObject4).ToList() : new List<JsonObject>());
		JsonObject jsonObject2 = new JsonObject
		{
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()] = P_0.ToolName,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()] = null,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ge()] = null,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz()] = null,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GF()] = null,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gf()] = null,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GG()] = false
		};
		if (list.Count > 0)
		{
			JsonObject jsonObject3 = list[0];
			string text = A(jsonObject3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz());
			List<string> list2 = (from text8 in ((jsonObject3[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gg()] as JsonArray) ?? new JsonArray()).Select((JsonNode jsonNode) => A(jsonNode, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.np())).OfType<string>()
				where text8.Length > 0
				select text8).ToList();
			string text2 = A(text, 140);
			bool value = default(bool);
			flag = list.Count != 1 || (jsonObject3[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GH()] is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value);
			if (!flag)
			{
				int count = list2.Count;
				bool flag2 = ((count < 2 || count > 3) ? true : false);
				flag = flag2;
			}
			bool flag3 = flag || list2.Any(delegate(string text9)
			{
				string text8 = text9.Trim().ToLowerInvariant();
				return (text8 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HM() || text8 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nQ()) ? true : false;
			}) || text != text2;
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GF()] = text2;
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gf()] = (flag3 ? null : new JsonArray(((IEnumerable<string>)list2).Select((Func<string, JsonNode>)((string value2) => JsonValue.Create(value2))).ToArray()));
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GG()] = flag3;
		}
		else
		{
			if (P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GC())
			{
				string text3 = A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS());
				if (text3 != null)
				{
					jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()] = A(text3, 300);
					string propertyName = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ge();
					string text4 = A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gh());
					jsonObject2[propertyName] = ((text4 != null) ? A(text4, 80) : null);
					goto IL_052f;
				}
			}
			string key = P_0.ToolName;
			if ((key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GI() || key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gi() || key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GJ()) ? true : false)
			{
				string text5 = A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gj());
				if (text5 != null)
				{
					jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz()] = string.Concat(text5.EnumerateRunes().TakeLast(80));
					List<JsonObject> list3;
					if (!(P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gi()))
					{
						int count = 1;
						list3 = new List<JsonObject>(count);
						CollectionsMarshal.SetCount(list3, count);
						CollectionsMarshal.AsSpan(list3)[0] = jsonObject;
					}
					else
					{
						list3 = ((jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GK()] as JsonArray) ?? new JsonArray()).OfType<JsonObject>().ToList();
					}
					List<JsonObject> source2 = list3;
					IEnumerable<(char, string)> enumerable;
					if (!(P_0.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GJ()))
					{
						enumerable = source2.SelectMany((JsonObject jsonObject4) => a(A(jsonObject4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nq()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(jsonObject4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nR()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY()));
					}
					else
					{
						IEnumerable<(char, string)> enumerable2 = a(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
						enumerable = enumerable2;
					}
					IEnumerable<(char, string)> source3 = enumerable;
					jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()] = A(string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo(), source3.Where<(char, string)>(((char Sign, string Text) l) => l.Sign != ' ').Select<(char, string), string>(delegate((char Sign, string Text) l)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler.AppendFormatted(l.Sign);
						defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF());
						defaultInterpolatedStringHandler.AppendFormatted(l.Text);
						return defaultInterpolatedStringHandler.ToStringAndClear();
					})), 300);
					goto IL_052f;
				}
			}
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()] = A(A(jsonObject), 300);
		}
		goto IL_052f;
		IL_052f:
		string text6 = A(jsonObject2);
		if (Encoding.UTF8.GetByteCount(text6) > 600 && jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gf()] != null)
		{
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gf()] = null;
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GG()] = true;
			text6 = A(jsonObject2);
		}
		string[] array = new string[5]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ge(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GF(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()
		};
		foreach (string propertyName2 in array)
		{
			while (Encoding.UTF8.GetByteCount(text6) > 600)
			{
				string text7 = jsonObject2[propertyName2]?.GetValue<string>();
				if (text7 == null || text7.Length <= 0)
				{
					break;
				}
				jsonObject2[propertyName2] = A(text7, text7.EnumerateRunes().Count() - 1);
				text6 = A(jsonObject2);
			}
		}
		return text6;
	}

	internal static string A(JsonNode P_0)
	{
		return Regex.Replace(P_0.ToJsonString(new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		}), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gk(), delegate(Match match)
		{
			if (match.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nr()].Success)
			{
				InlineArray2<char> buffer = default(InlineArray2<char>);
				p.a<InlineArray2<char>, char>(ref buffer, 0) = (char)Convert.ToInt32(match.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nr()].Value, 16);
				p.a<InlineArray2<char>, char>(ref buffer, 1) = (char)Convert.ToInt32(match.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nS()].Value, 16);
				return new string(p.A<InlineArray2<char>, char>(in buffer, 2));
			}
			if (!match.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf()].Success)
			{
				return match.Value;
			}
			char c = (char)Convert.ToInt32(match.Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf()].Value, 16);
			return (c < ' ' || char.IsSurrogate(c)) ? match.Value.ToLowerInvariant() : c.ToString();
		});
	}

	internal static IReadOnlyList<(char Sign, string Text)> a(string P_0, string P_1)
	{
		string[] array = ((P_0.Length == 0) ? Array.Empty<string>() : P_0.Split('\n'));
		string[] array2 = ((P_1.Length == 0) ? Array.Empty<string>() : P_1.Split('\n'));
		if ((long)array.Length * (long)array2.Length > 4000000)
		{
			return array.Select((string item) => ('-', line: item)).Concat(array2.Select((string item) => ('+', line: item))).ToList();
		}
		int[,] array3 = new int[array.Length + 1, array2.Length + 1];
		for (int num = array.Length - 1; num >= 0; num--)
		{
			for (int num2 = array2.Length - 1; num2 >= 0; num2--)
			{
				array3[num, num2] = ((array[num] == array2[num2]) ? (array3[num + 1, num2 + 1] + 1) : Math.Max(array3[num + 1, num2], array3[num, num2 + 1]));
			}
		}
		List<(char, string)> list = new List<(char, string)>();
		int num3 = 0;
		int num4 = 0;
		while (num3 < array.Length && num4 < array2.Length)
		{
			if (array[num3] == array2[num4])
			{
				list.Add((' ', array[num3++]));
				num4++;
			}
			else if (array3[num3 + 1, num4] >= array3[num3, num4 + 1])
			{
				list.Add(('-', array[num3++]));
			}
			else
			{
				list.Add(('+', array2[num4++]));
			}
		}
		while (num3 < array.Length)
		{
			list.Add(('-', array[num3++]));
		}
		while (num4 < array2.Length)
		{
			list.Add(('+', array2[num4++]));
		}
		return list;
	}

	internal static JsonObject A(string P_0, out bool P_1)
	{
		JsonObject jsonObject;
		try
		{
			jsonObject = (JsonNode.Parse(P_0) as JsonObject) ?? new JsonObject();
		}
		catch (JsonException)
		{
			P_1 = true;
			return new JsonObject();
		}
		F f = default(F);
		f.A = 65536;
		f.A = false;
		A(jsonObject, ref f);
		P_1 = f.A;
		return jsonObject;
	}

	public bool Answer(AgentAnswer answer)
	{
		lock (this.m_A)
		{
			RemoteSessionInfo remoteSessionInfo = this.m_A.FirstOrDefault((RemoteSessionInfo P_0) => P_0.Sref == answer.Sref);
			PendingPermission A = this.m_A.Snapshot.Pending.FirstOrDefault((PendingPermission P_0) => P_0.RequestId == answer.Req);
			if (!this.m_A || (object)remoteSessionInfo == null || (object)A == null || A.ReceivedAt + IslandProtocol.PermissionWait <= this.m_A.GetUtcNow() || !this.m_A.TryGetValue(answer.Req, out Dictionary<string, A> value) || !value.TryGetValue(answer.Sref, out var value2))
			{
				return false;
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(AgentSeal.OpenAnswer(value2.Key, answer.Req, answer.Enc));
				JsonElement rootElement = jsonDocument.RootElement;
				if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GL(), out var value3))
				{
					return false;
				}
				string text = value3.GetString();
				PermissionReply permissionReply = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gl()) ? new PermissionReply(PermissionDecision.Allow) : ((!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GM())) ? null : new PermissionReply(PermissionDecision.Deny)));
				PermissionReply permissionReply2 = permissionReply;
				if ((object)permissionReply2 == null)
				{
					return false;
				}
				if (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gm(), out var value4))
				{
					IReadOnlyList<AgentQuestion> readOnlyList = AgentQuestion.Parse(A.ToolName, A.ToolInputJson ?? A.ToolInput);
					if (permissionReply2.Decision != PermissionDecision.Allow || readOnlyList == null || value4.ValueKind != JsonValueKind.Object || value4.EnumerateObject().Count() != readOnlyList.Count)
					{
						return false;
					}
					foreach (AgentQuestion item in readOnlyList)
					{
						if (item.Options.Count == 0 || !value4.TryGetProperty(item.Question, out var value5) || value5.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(value5.GetString()))
						{
							return false;
						}
						string text2 = string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GN(), item.Options.Select((AgentQuestionOption P_0) => Regex.Escape(P_0.Label)));
						string text3;
						if (!item.MultiSelect)
						{
							text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gn() + text2 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GO();
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gn());
							defaultInterpolatedStringHandler.AppendFormatted(text2);
							defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Go());
							defaultInterpolatedStringHandler.AppendFormatted(text2);
							defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GP());
							text3 = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						string pattern = text3;
						if (!Regex.IsMatch(value5.GetString(), pattern, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100L)))
						{
							return false;
						}
					}
					PermissionReply permissionReply3 = permissionReply2._003CClone_003E_0024();
					permissionReply3.Answers = value4.GetRawText();
					permissionReply2 = permissionReply3;
				}
				else if (A.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy() && permissionReply2.Decision == PermissionDecision.Allow)
				{
					return false;
				}
				if (!this.m_A.Resolve(answer.Req, permissionReply2, answer.Sref))
				{
					return false;
				}
				string arg = this.m_A.Sessions.FirstOrDefault((AgentSession P_0) => P_0.Id == A.SessionId)?.Agent ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi();
				this.m_A?.Invoke(A, arg, remoteSessionInfo.Kind, permissionReply2);
				return true;
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is ProtocolException || ex is JsonException || ex is InvalidOperationException || ex is RegexMatchTimeoutException) ? 1 : 0) != 0)
			{
				return false;
			}
		}
	}

	private void A(PermissionClosed P_0)
	{
		lock (this.m_A)
		{
			if (!this.m_A.Remove(P_0.Request.RequestId, out Dictionary<string, A> value))
			{
				return;
			}
			this.m_A.Remove(P_0.Request.RequestId);
			IslandSnapshot islandSnapshot = this.m_A._003CClone_003E_0024();
			islandSnapshot.Pending = this.m_A.Pending.Where((PendingPermission pendingPermission) => pendingPermission.RequestId != P_0.Request.RequestId).ToList();
			this.m_A = islandSnapshot;
			foreach (A value2 in value.Values)
			{
				CryptographicOperations.ZeroMemory(value2.Key);
			}
			this.m_A(AgentFrames.Closed(P_0.Request.RequestId, P_0.By, P_0.Sref));
		}
	}

	public void Dispose()
	{
		this.m_A.Closed -= A;
		lock (this.m_A)
		{
			foreach (A item in this.m_A.Values.SelectMany((Dictionary<string, A> P_0) => P_0.Values))
			{
				CryptographicOperations.ZeroMemory(item.Key);
			}
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A = Array.Empty<RemoteSessionInfo>();
			this.m_A = IslandSnapshot.Empty;
		}
	}

	[CompilerGenerated]
	private bool B(PendingPermission P_0)
	{
		if (!this.m_A.Contains(P_0.RequestId))
		{
			return P_0.ReceivedAt + IslandProtocol.PermissionWait > this.m_A.GetUtcNow();
		}
		return false;
	}

	[CompilerGenerated]
	private bool b(PendingPermission P_0)
	{
		if (this.m_A.ContainsKey(P_0.RequestId))
		{
			return !this.m_A.Contains(P_0.RequestId);
		}
		return false;
	}

	[CompilerGenerated]
	private bool C(PendingPermission P_0)
	{
		return !this.m_A.ContainsKey(P_0.RequestId);
	}

	[CompilerGenerated]
	private AgentSessionFrame A(AgentSession P_0)
	{
		string id = P_0.Id;
		string agent = P_0.Agent;
		string state = State(P_0, this.m_A.Pending);
		long since = P_0.StateSince.ToUnixTimeMilliseconds();
		string id2 = P_0.Id;
		PhoneAgentInfo phone = P_0.Phone;
		return new AgentSessionFrame(id, agent, state, since, A(id2, ((object)phone != null) ? JsonSerializer.Serialize(new A<string, string, string, string, string>(P_0.ProjectName, this.m_A(P_0), phone.Kind, phone.Root, phone.Rel)) : JsonSerializer.Serialize(new a<string, string>(P_0.ProjectName, this.m_A(P_0)))), (!(P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())) ? 1 : 0, P_0.Phone?.Sref, P_0.Phone?.End, P_0.Phone?.Code);
	}

	[CompilerGenerated]
	internal static string A(string P_0, int P_1)
	{
		return string.Concat(P_0.EnumerateRunes().Take(P_1));
	}

	[CompilerGenerated]
	internal static string? A(JsonNode? P_0, string name)
	{
		if (!(P_0 is JsonObject jsonObject) || !(jsonObject[name] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return null;
		}
		return value;
	}

	[CompilerGenerated]
	internal static void A(JsonNode? P_0, ref F P_1)
	{
		if (P_0 is JsonObject jsonObject)
		{
			{
				foreach (string item in jsonObject.Select<KeyValuePair<string, JsonNode>, string>((KeyValuePair<string, JsonNode> keyValuePair) => keyValuePair.Key).ToList())
				{
					if (jsonObject[item] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
					{
						jsonObject[item] = A(value, ref P_1);
					}
					else
					{
						A(jsonObject[item], ref P_1);
					}
				}
				return;
			}
		}
		if (!(P_0 is JsonArray jsonArray))
		{
			return;
		}
		for (int num = 0; num < jsonArray.Count; num++)
		{
			if (jsonArray[num] is JsonValue jsonValue2 && jsonValue2.TryGetValue<string>(out string value2))
			{
				jsonArray[num] = A(value2, ref P_1);
			}
			else
			{
				A(jsonArray[num], ref P_1);
			}
		}
	}

	[CompilerGenerated]
	internal static string A(string P_0, ref F P_1)
	{
		int byteCount = Encoding.UTF8.GetByteCount(P_0);
		if (byteCount <= P_1.A)
		{
			P_1.A -= byteCount;
			return P_0;
		}
		P_1.A = true;
		int num = 0;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			if (item.Utf8SequenceLength > P_1.A)
			{
				break;
			}
			P_1.A -= item.Utf8SequenceLength;
			num += item.Utf16SequenceLength;
		}
		P_1.A = 0;
		return P_0.Substring(0, num);
	}
}

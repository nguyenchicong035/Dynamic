using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Island;

public sealed class AgentTranscript(string claudeRoot, string codexRoot)
{
	private sealed class A
	{
		public string? A;

		public FileStream? A;

		public long A;

		public long a;

		public long B;

		public int A;

		public readonly MemoryStream A = new MemoryStream();

		public bool A;

		public readonly Dictionary<string, AgentChatItem> A = new Dictionary<string, AgentChatItem>(StringComparer.Ordinal);

		public readonly List<AgentChatItem> A = new List<AgentChatItem>();
	}

	[CompilerGenerated]
	private static class a
	{
		public static Func<string, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<AgentChatItem, bool> A;

		public static Func<AgentChatItem, bool> a;

		public static Func<AgentChatItem, long> A;

		public static Func<AgentChatItem, long> a;

		public static Func<KeyValuePair<string, JsonNode>, bool> A;

		public static Func<KeyValuePair<string, JsonNode>, int> A;

		public static Func<JsonElement, bool> A;

		public static Func<JsonElement, string> A;

		public static Func<JsonElement, bool> a;

		public static Func<JsonElement, bool> B;

		public static Func<string, bool> A;

		internal bool A(AgentChatItem P_0)
		{
			string value = P_0.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gn()].GetValue<string>();
			if (value == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf() || value == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf())
			{
				return true;
			}
			return false;
		}

		internal bool a(AgentChatItem P_0)
		{
			return P_0.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gn()].GetValue<string>() == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf();
		}

		internal long B(AgentChatItem P_0)
		{
			return P_0.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>();
		}

		internal long b(AgentChatItem P_0)
		{
			return P_0.Order;
		}

		internal bool A(KeyValuePair<string, JsonNode> P_0)
		{
			string key = P_0.Key;
			if ((key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH() || key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gu() || key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU()) ? true : false)
			{
				JsonNode value = P_0.Value;
				if (value == null)
				{
					return false;
				}
				return value.GetValue<string>().Length > 0;
			}
			return false;
		}

		internal int a(KeyValuePair<string, JsonNode> P_0)
		{
			return P_0.Value?.GetValue<string>().Length ?? 0;
		}

		internal bool A(JsonElement P_0)
		{
			string text = AgentTranscript.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nW() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nw())
			{
				return true;
			}
			return false;
		}

		internal string a(JsonElement P_0)
		{
			return AgentTranscript.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
		}

		internal bool B(JsonElement P_0)
		{
			string text = AgentTranscript.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
			if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nX() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nx() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nY() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ny() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nZ())
			{
				return true;
			}
			return false;
		}

		internal bool b(JsonElement P_0)
		{
			return AgentTranscript.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nz();
		}

		internal bool A(string P_0)
		{
			return !P_0.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HC(), StringComparison.Ordinal);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public IReadOnlySet<string> A;

		public Func<string, bool> A;

		internal bool A(string P_0)
		{
			return !this.A.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public AgentTranscript A;

		public string A;

		public string a;

		public string B;

		internal (FileStream File, string Error) A()
		{
			return this.A.A(this.A, a, B);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal string A(string P_0)
		{
			return Path.Combine(P_0, this.A + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gm());
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public string A;

		internal IEnumerable<(char Sign, string Text)> A(JsonElement P_0)
		{
			return AgentRelay.a((this.A == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY() : a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nq()), a(P_0, (this.A == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nR()));
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public IEnumerable<(char Sign, string Text)> A;

		public int A;

		public int a;

		internal IEnumerable<string> A()
		{
			foreach (var (c, text) in this.A)
			{
				if (c == '+')
				{
					this.A++;
				}
				if (c == '-')
				{
					a++;
				}
				yield return c + text;
			}
		}
	}

	[CompilerGenerated]
	private string m_A = claudeRoot;

	[CompilerGenerated]
	private string m_a = codexRoot;

	public const int UnreadableLineLimit = 20;

	private readonly Dictionary<string, A> m_A = new Dictionary<string, A>(StringComparer.Ordinal);

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action? m_a;

	internal Action? BeforeOpen
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = action;
		}
	}

	internal Action? BeforeLocate
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		set
		{
			this.m_a = action;
		}
	}

	public static string DefaultClaudeRoot
	{
		get
		{
			string environmentVariable = Environment.GetEnvironmentVariable(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fd());
			if (environmentVariable == null || environmentVariable.Length <= 0)
			{
				return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fE());
			}
			return environmentVariable;
		}
	}

	public AgentTranscript()
		: this(DefaultClaudeRoot, CodexUsage.DefaultHome)
	{
	}

	internal AgentHistory A()
	{
		return new AgentHistory(this.claudeRoot, this.codexRoot);
	}

	internal static (string? Prompt, string? Command, bool HasChat) A(JsonElement P_0, string P_1)
	{
		string text = AgentTranscript.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		bool flag = P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi();
		if (flag)
		{
			bool flag2 = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gG()) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return (Prompt: null, Command: null, HasChat: false);
		}
		flag = P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ();
		if (flag)
		{
			bool flag2 = text != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gg() || AgentTranscript.a(B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FW()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gH();
			if (!flag2)
			{
				string text2 = AgentTranscript.a(B(B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FW()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gh()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
				bool flag3 = ((text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gI() || text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gi()) ? true : false);
				flag2 = !flag3;
			}
			flag = flag2;
		}
		if (flag)
		{
			return (Prompt: null, Command: null, HasChat: false);
		}
		A a = new A();
		try
		{
			if (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi())
			{
				A(a, P_0, 0L);
			}
			else
			{
				B(a, P_0, 0L);
			}
			List<AgentChatItem> list = a.A.Values.Where(delegate(AgentChatItem agentChatItem)
			{
				string value = agentChatItem.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gn()].GetValue<string>();
				return (value == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf() || value == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()) ? true : false;
			}).ToList();
			string text3 = list.FirstOrDefault((AgentChatItem agentChatItem) => agentChatItem.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gn()].GetValue<string>() == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf())?.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()]?.GetValue<string>().Trim();
			string item = null;
			if (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi() && text3 != null)
			{
				JsonElement jsonElement = B(B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc());
				Match match = Regex.Match((jsonElement.ValueKind == JsonValueKind.String) ? jsonElement.GetString().Trim() : text3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gJ());
				if (match.Success)
				{
					item = match.Groups[1].Value;
					text3 = null;
				}
			}
			if ((text3 != null && text3.StartsWith('<')) || (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ() && text3 != null && text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gj(), StringComparison.Ordinal)))
			{
				text3 = null;
			}
			return (Prompt: string.IsNullOrWhiteSpace(text3) ? null : text3, Command: item, HasChat: list.Count != 0);
		}
		finally
		{
			a.A.Dispose();
		}
	}

	public void Retain(IReadOnlySet<string> ids)
	{
		foreach (string item in this.m_A.Keys.Where((string P_0) => !ids.Contains(P_0)).ToList())
		{
			this.m_A[item].A?.Dispose();
			this.m_A[item].A.Dispose();
			this.m_A.Remove(item);
		}
	}

	internal bool A(string P_0)
	{
		if (this.m_A.TryGetValue(P_0, out A value))
		{
			return value.A != null;
		}
		return false;
	}

	internal Task<(FileStream? File, string? Error)> A(string P_0, string P_1)
	{
		string B = a(P_0).A;
		return Task.Run(() => A(P_0, P_1, B));
	}

	private (FileStream? File, string? Error) A(string P_0, string P_1, string? path)
	{
		if (!Regex.IsMatch(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FT(), RegexOptions.CultureInvariant))
		{
			return (File: null, Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz());
		}
		try
		{
			if (path == null)
			{
				path = a(P_0, P_1);
			}
			if (path == null)
			{
				return (File: null, Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz());
			}
			BeforeOpen?.Invoke();
			return (File: new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete), Error: null);
		}
		catch (FileNotFoundException)
		{
			return (File: null, Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz());
		}
		catch (DirectoryNotFoundException)
		{
			return (File: null, Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz());
		}
		catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return (File: null, Error: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ec());
		}
	}

	internal void A(string P_0, FileStream P_1)
	{
		A obj = a(P_0);
		obj.A?.Dispose();
		obj.A = P_1;
		obj.A = P_1.Name;
		A(obj);
	}

	private A a(string P_0)
	{
		if (!this.m_A.TryGetValue(P_0, out A value))
		{
			value = (this.m_A[P_0] = new A());
		}
		return value;
	}

	public void RecordClosed(PermissionClosed closed, long at, string? phone)
	{
		A a = this.a(closed.Request.SessionId);
		string text;
		if (closed.By == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ed())
		{
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ed();
		}
		else
		{
			string text2 = ((!closed.Answered || !(closed.Request.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy())) ? (closed.Decision switch
			{
				PermissionDecision.Allow => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cx(), 
				PermissionDecision.Deny => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gk(), 
				_ => null, 
			}) : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gK());
			text = text2;
		}
		string text3 = text;
		JsonObject jsonObject = A(closed.Request.RequestId, at, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl());
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl()] = closed.Request.RequestId;
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()] = ((closed.Request.ToolName == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ());
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()] = closed.Request.ToolName;
		if (text3 != null)
		{
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gL()] = text3;
		}
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gl()] = ((closed.By == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ed()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf() : closed.By);
		if (closed.By == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BG() && phone != null)
		{
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BG()] = phone;
		}
		long num = ++a.a;
		a.A.Add(new AgentChatItem(jsonObject, num, num));
		if (a.A.Count > 50)
		{
			a.A.RemoveAt(0);
		}
	}

	public AgentTranscriptResult Refresh(string id, string agent)
	{
		if (!Regex.IsMatch(id, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FT(), RegexOptions.CultureInvariant))
		{
			return new AgentTranscriptResult(Array.Empty<AgentChatItem>(), 0L, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz());
		}
		A a = this.a(id);
		try
		{
			if (a.A == null)
			{
				(FileStream, string) tuple = A(id, agent, a.A);
				if (tuple.Item1 == null)
				{
					a.A = null;
					return A(a, tuple.Item2);
				}
				A(id, tuple.Item1);
			}
			if (!File.Exists(a.A))
			{
				throw new FileNotFoundException();
			}
			FileStream fileStream = a.A;
			if (fileStream.Length < a.A)
			{
				A(a);
			}
			fileStream.Position = a.A;
			byte[] array = new byte[8192];
			int num;
			while ((num = fileStream.Read(array)) > 0)
			{
				a.A += num;
				for (int i = 0; i < num; i++)
				{
					if (array[i] == 10)
					{
						a.B++;
						if (a.A)
						{
							a.A++;
						}
						else
						{
							A(a, agent, a.A.GetBuffer().AsSpan(0, (int)a.A.Length));
						}
						a.A.SetLength(0L);
						if (a.A.Capacity > 8192)
						{
							a.A.Capacity = 8192;
						}
						a.A = false;
					}
					else if (!a.A)
					{
						if (a.A.Length == 16777216)
						{
							a.A = true;
							a.A.SetLength(0L);
						}
						else
						{
							a.A.WriteByte(array[i]);
						}
					}
				}
			}
			return A(a, (a.A.Count == 0 && a.A > 20) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ec() : null);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			a.A?.Dispose();
			a.A = null;
			a.A = null;
			bool flag = ((ex is FileNotFoundException || ex is DirectoryNotFoundException) ? true : false);
			return A(a, flag ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bz() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ec());
		}
	}

	private string? a(string P_0, string P_1)
	{
		BeforeLocate?.Invoke();
		if (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi())
		{
			string path = Path.Combine(this.claudeRoot, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fu());
			if (!Directory.Exists(path))
			{
				return null;
			}
			return (from path3 in Directory.EnumerateDirectories(path)
				select Path.Combine(path3, P_0 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gm())).FirstOrDefault(File.Exists);
		}
		if (P_1 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ())
		{
			return null;
		}
		string path2 = Path.Combine(this.codexRoot, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bg());
		if (!Directory.Exists(path2))
		{
			return null;
		}
		foreach (string item in Directory.EnumerateDirectories(path2).OrderDescending<string>(StringComparer.Ordinal))
		{
			foreach (string item2 in Directory.EnumerateDirectories(item).OrderDescending<string>(StringComparer.Ordinal))
			{
				foreach (string item3 in Directory.EnumerateDirectories(item2).OrderDescending<string>(StringComparer.Ordinal))
				{
					string text = Directory.EnumerateFiles(item3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gM() + P_0 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gm()).OrderDescending<string>(StringComparer.Ordinal).FirstOrDefault();
					if (text != null)
					{
						return text;
					}
				}
			}
		}
		return null;
	}

	private static void A(A P_0)
	{
		P_0.A = 0L;
		P_0.B = 0L;
		P_0.A.Clear();
		P_0.A = 0;
		P_0.A.SetLength(0L);
		P_0.A = false;
	}

	private static AgentTranscriptResult A(A P_0, string? error)
	{
		return new AgentTranscriptResult((from agentChatItem in P_0.A.Values.Concat(P_0.A)
			orderby agentChatItem.Json[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>(), agentChatItem.Order
			select agentChatItem).ToList(), P_0.a, error);
	}

	private static string a(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();
		}
		return value.GetString();
	}

	private static JsonElement B(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value))
		{
			return default(JsonElement);
		}
		return value;
	}

	private static IEnumerable<JsonElement> A(JsonElement P_0)
	{
		return (P_0.ValueKind == JsonValueKind.Array) ? P_0.EnumerateArray() : default(JsonElement.ArrayEnumerator);
	}

	private static bool b(JsonElement P_0, string P_1)
	{
		return B(P_0, P_1).ValueKind == JsonValueKind.True;
	}

	private static JsonObject A(string P_0, long P_1, string P_2)
	{
		return new JsonObject
		{
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gN()] = P_0,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()] = P_1,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gn()] = P_2
		};
	}

	private static void A(A P_0, JsonObject P_1)
	{
		A(P_1);
		string value = P_1[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gN()].GetValue<string>();
		if (!P_0.A.TryGetValue(value, out AgentChatItem value2) || !JsonNode.DeepEquals(value2.Json, P_1))
		{
			long num = ++P_0.a;
			P_0.A[value] = new AgentChatItem(P_1, num, value2?.Order ?? num);
		}
	}

	private static void A(A P_0, string P_1, long P_2, string P_3, string? text = null)
	{
		JsonObject jsonObject = A(P_1, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gO());
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gO()] = P_3;
		if (text != null)
		{
			A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), text);
		}
		A(P_0, jsonObject);
	}

	private static void A(A P_0, string P_1, ReadOnlySpan<byte> bytes)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(bytes.ToArray());
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				P_0.A++;
				return;
			}
			string text = a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
			bool flag;
			if (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi())
			{
				if (text != null)
				{
					switch (text.Length)
					{
					case 4:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf()))
						{
							break;
						}
						goto IL_0122;
					case 9:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gG()))
						{
							break;
						}
						goto IL_0122;
					case 6:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.go()))
						{
							break;
						}
						goto IL_0122;
					case 16:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gP()))
						{
							break;
						}
						goto IL_0122;
					case 10:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gp()))
						{
							break;
						}
						goto IL_0122;
					case 15:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gQ()))
						{
							break;
						}
						goto IL_0122;
					case 12:
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FY()))
						{
							break;
						}
						goto IL_0122;
					case 11:
						{
							if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gq()))
							{
								break;
							}
							goto IL_0122;
						}
						IL_0122:
						flag = true;
						goto IL_012a;
					}
				}
				flag = false;
				goto IL_012a;
			}
			flag = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gg() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FX() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gr() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gS() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gs()) ? true : false);
			bool flag2 = flag;
			goto IL_018e;
			IL_018e:
			if (!flag2)
			{
				P_0.A++;
				return;
			}
			DateTimeOffset result;
			long num = (DateTimeOffset.TryParse(a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fb()), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result) ? result.ToUnixTimeMilliseconds() : 0);
			if (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi())
			{
				A(P_0, rootElement, num);
			}
			else
			{
				B(P_0, rootElement, num);
			}
			return;
			IL_012a:
			flag2 = flag || text.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gR(), StringComparison.Ordinal);
			goto IL_018e;
		}
		catch (Exception ex) when (((ex is JsonException || ex is InvalidOperationException || ex is FormatException || ex is OverflowException) ? 1 : 0) != 0)
		{
			P_0.A++;
		}
	}

	private static string A(IEnumerable<string> P_0, JsonObject P_1, string P_2, int P_3 = 8000, int P_4 = int.MaxValue, int P_5 = int.MaxValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		int num2 = 0;
		bool flag = true;
		foreach (string item in P_0)
		{
			string obj = (flag ? item : (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo() + item));
			flag = false;
			foreach (Rune item2 in obj.EnumerateRunes())
			{
				if (stringBuilder.Length + item2.Utf16SequenceLength > P_3 || num2 + item2.Utf8SequenceLength > P_5 || (item2.Value == 10 && num >= P_4))
				{
					P_1[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gT()] = true;
					return stringBuilder.ToString();
				}
				if (item2.Value == 10)
				{
					num++;
				}
				stringBuilder.Append(item2);
				num2 += item2.Utf8SequenceLength;
			}
		}
		return stringBuilder.ToString();
	}

	private static void A(JsonObject P_0, string P_1, string P_2)
	{
		P_0[P_1] = A(new I<string>(P_2), P_0, P_1, (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gt()) ? 300 : 8000, (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU()) ? 40 : ((P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gu()) ? 120 : int.MaxValue), (P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU()) ? 4096 : int.MaxValue);
	}

	private static void A(JsonObject P_0)
	{
		while (Encoding.UTF8.GetByteCount(AgentRelay.A(P_0)) >= 61440)
		{
			KeyValuePair<string, JsonNode> keyValuePair = (from keyValuePair2 in P_0.Where<KeyValuePair<string, JsonNode>>(delegate(KeyValuePair<string, JsonNode> keyValuePair2)
				{
					string key = keyValuePair2.Key;
					if ((key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH() || key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gu() || key == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU()) ? true : false)
					{
						JsonNode value2 = keyValuePair2.Value;
						if (value2 == null)
						{
							return false;
						}
						return value2.GetValue<string>().Length > 0;
					}
					return false;
				})
				orderby keyValuePair2.Value?.GetValue<string>().Length ?? 0 descending
				select keyValuePair2).FirstOrDefault();
			if (keyValuePair.Value == null)
			{
				throw new JsonException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gV());
			}
			string value = keyValuePair.Value.GetValue<string>();
			int num = value.Length / 2;
			if (num > 0 && char.IsHighSurrogate(value[num - 1]))
			{
				num--;
			}
			P_0[keyValuePair.Key] = value.Substring(0, num);
			P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gT()] = true;
		}
	}

	private static IEnumerable<string> a(JsonElement P_0)
	{
		return from jsonElement in A(P_0).Where(delegate(JsonElement jsonElement)
			{
				string text = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
				return (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nW() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nw()) ? true : false;
			})
			select a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
	}

	private static int B(JsonElement P_0)
	{
		return A(P_0).Count(delegate(JsonElement jsonElement)
		{
			string text = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
			return (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nX() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nx() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nY() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ny() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nZ()) ? true : false;
		});
	}

	private static void A(A P_0, JsonElement P_1, long P_2)
	{
		string text = a(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		bool flag = b(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gv());
		if (!flag)
		{
			bool flag2 = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gG() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.go()) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		string text2 = a(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gW());
		if (text2.Length == 0)
		{
			P_0.A++;
			return;
		}
		if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.go())
		{
			if (a(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gw()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gX())
			{
				A(P_0, text2, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gx());
			}
			return;
		}
		JsonElement jsonElement = B(B(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc());
		if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gG())
		{
			int num = 0;
			{
				foreach (JsonElement item in A(jsonElement))
				{
					if (a(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())
					{
						JsonObject jsonObject = A(text2 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gY() + num, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf());
						A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), a(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()));
						A(P_0, jsonObject);
					}
					else if (a(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gy())
					{
						a(P_0, item, P_2);
					}
					num++;
				}
				return;
			}
		}
		if (b(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gZ()) || b(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gz()))
		{
			return;
		}
		if (jsonElement.ValueKind == JsonValueKind.String)
		{
			string text3 = jsonElement.GetString();
			if (text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HA(), StringComparison.Ordinal))
			{
				A(P_0, text2, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ha());
				return;
			}
			Match match = Regex.Match(text3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gJ());
			if (match.Success)
			{
				Match match2 = Regex.Match(text3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HB());
				text3 = match.Groups[1].Value + ((match2.Success && match2.Groups[1].Length > 0) ? (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + match2.Groups[1].Value) : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
			}
			else if (text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hb(), StringComparison.Ordinal) || text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HC(), StringComparison.Ordinal))
			{
				return;
			}
			JsonObject jsonObject2 = A(text2, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf());
			A(jsonObject2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), text3);
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hc()] = 0;
			A(P_0, jsonObject2);
			return;
		}
		foreach (JsonElement item2 in from jsonElement3 in A(jsonElement)
			where a(jsonElement3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nz()
			select jsonElement3)
		{
			if (P_0.A.TryGetValue(a(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HD()), out AgentChatItem value))
			{
				JsonObject jsonObject3 = (JsonObject)value.Json.DeepClone();
				jsonObject3.Remove(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bI());
				jsonObject3[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK()] = b(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hd());
				JsonElement jsonElement2 = B(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc());
				string propertyName = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU();
				IEnumerable<string> enumerable;
				if (jsonElement2.ValueKind != JsonValueKind.String)
				{
					enumerable = a(jsonElement2);
				}
				else
				{
					IEnumerable<string> enumerable2 = new I<string>(jsonElement2.GetString());
					enumerable = enumerable2;
				}
				jsonObject3[propertyName] = A(enumerable, jsonObject3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU(), 8000, 40, 4096);
				A(P_0, jsonObject3);
			}
		}
		List<string> list = (from text4 in a(jsonElement)
			where !text4.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HC(), StringComparison.Ordinal)
			select text4).ToList();
		int num2 = B(jsonElement);
		if (list.Count != 0 || num2 != 0)
		{
			JsonObject jsonObject4 = A(text2, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf());
			jsonObject4[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()] = A(list, jsonObject4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
			jsonObject4[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hc()] = num2;
			A(P_0, jsonObject4);
		}
	}

	private static void a(A P_0, JsonElement P_1, long P_2)
	{
		string text = a(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx());
		JsonElement jsonElement = B(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HE());
		string text2 = a(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
		if (text2.Length == 0)
		{
			return;
		}
		JsonObject jsonObject = AgentTranscript.A(text2, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE());
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()] = text;
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bI()] = true;
		string text3;
		char c;
		if (text != null)
		{
			switch (text.Length)
			{
			case 4:
				break;
			case 9:
				goto IL_00e3;
			case 5:
				goto IL_0103;
			case 10:
				goto IL_01a1;
			case 8:
				goto IL_01f2;
			default:
				goto IL_0240;
			}
			c = text[3];
			if ((uint)c <= 104u)
			{
				if (c != 'b')
				{
					if (c != 'd')
					{
						if (c == 'h' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GC())
						{
							goto IL_0201;
						}
					}
					else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.He())
					{
						text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HJ();
						goto IL_0247;
					}
				}
				else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hf())
				{
					goto IL_0225;
				}
			}
			else if (c != 'k')
			{
				if (c != 'p')
				{
					if (c == 't' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GI())
					{
						goto IL_0213;
					}
				}
				else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HF())
				{
					goto IL_0225;
				}
			}
			else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HG())
			{
				goto IL_0237;
			}
		}
		goto IL_0240;
		IL_0103:
		c = text[0];
		if (c != 'A')
		{
			if (c == 'W' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GJ())
			{
				text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK();
				goto IL_0247;
			}
		}
		else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hh())
		{
			goto IL_0237;
		}
		goto IL_0240;
		IL_036d:
		text3 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gj());
		goto IL_03c0;
		IL_0237:
		text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hl();
		goto IL_0247;
		IL_034e:
		string text4;
		if (!(text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hk()))
		{
			goto IL_03bd;
		}
		text3 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hm());
		goto IL_03c0;
		IL_022e:
		text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HL();
		goto IL_0247;
		IL_02bb:
		c = text4[0];
		if (c != 'e')
		{
			if (c != 'r')
			{
				if (c == 't' && text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hl())
				{
					text3 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gh());
					goto IL_03c0;
				}
			}
			else if (text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HJ())
			{
				goto IL_036d;
			}
		}
		else if (text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hj())
		{
			goto IL_036d;
		}
		goto IL_03bd;
		IL_0201:
		text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hi();
		goto IL_0247;
		IL_01a1:
		if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hg())
		{
			goto IL_0201;
		}
		goto IL_0240;
		IL_0240:
		text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HM();
		goto IL_0247;
		IL_0247:
		string A = text3;
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()] = A;
		JsonObject jsonObject2 = jsonObject;
		text4 = A;
		if (text4 == null)
		{
			goto IL_03bd;
		}
		switch (text4.Length)
		{
		case 3:
			break;
		case 4:
			goto IL_02bb;
		case 5:
			goto IL_033e;
		case 6:
			goto IL_034e;
		default:
			goto IL_03bd;
		}
		c = text4[0];
		if (c != 'r')
		{
			if (c != 'w' || !(text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HL()))
			{
				goto IL_03bd;
			}
			text3 = a(jsonElement, (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HI()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hn() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HN());
		}
		else
		{
			if (!(text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hi()))
			{
				goto IL_03bd;
			}
			text3 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS());
		}
		goto IL_03c0;
		IL_01f2:
		if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HI())
		{
			goto IL_022e;
		}
		goto IL_0240;
		IL_0225:
		text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hk();
		goto IL_0247;
		IL_033e:
		if (text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK())
		{
			goto IL_036d;
		}
		goto IL_03bd;
		IL_03c0:
		AgentTranscript.A(jsonObject2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gt(), text3);
		text3 = A;
		if ((text3 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hj() || text3 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK()) ? true : false)
		{
			d d = new d();
			IEnumerable<JsonElement> enumerable2;
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gi()))
			{
				IEnumerable<JsonElement> enumerable = new I<JsonElement>(jsonElement);
				enumerable2 = enumerable;
			}
			else
			{
				enumerable2 = AgentTranscript.A(B(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GK()));
			}
			IEnumerable<JsonElement> source = enumerable2;
			d.A = source.SelectMany((JsonElement jsonElement2) => AgentRelay.a((A == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY() : a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nq()), a(jsonElement2, (A == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nR())));
			d.A = 0;
			d.a = 0;
			List<string> list = new List<string>();
			foreach (string item in d.A())
			{
				if (list.Count < 120)
				{
					list.Add((item.Length > 8000) ? item.Substring(0, 8000) : item);
				}
				else
				{
					jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gT()] = true;
				}
				if (item.Length > 8000)
				{
					jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gT()] = true;
				}
			}
			AgentTranscript.A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gu(), string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo(), list));
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HO()] = d.A;
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ho()] = d.a;
		}
		AgentTranscript.A(P_0, jsonObject);
		return;
		IL_03bd:
		text3 = text;
		goto IL_03c0;
		IL_00e3:
		c = text[0];
		if (c != 'M')
		{
			if (c == 'W' && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HH())
			{
				goto IL_022e;
			}
		}
		else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gi())
		{
			goto IL_0213;
		}
		goto IL_0240;
		IL_0213:
		text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hj();
		goto IL_0247;
	}

	private static void B(A P_0, JsonElement P_1, long P_2)
	{
		string text = a(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		JsonElement jsonElement = B(P_1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FW());
		string text2 = a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		string text3 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HP() + P_0.B;
		if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gs())
		{
			A(P_0, text3, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gx());
		}
		else
		{
			if (text != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gg())
			{
				return;
			}
			if (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hp())
			{
				A(P_0, text3, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ha());
			}
			else if (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK())
			{
				A(P_0, text3, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK(), a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV()));
			}
			else if ((text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HQ() || text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gs()) ? true : false)
			{
				A(P_0, text3, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gx());
			}
			else
			{
				if (text2 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gH())
				{
					return;
				}
				JsonElement jsonElement2 = B(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gh());
				string text4 = a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
				string text5 = a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
				if (text4.Length == 0)
				{
					text4 = text3;
				}
				if ((text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hq() || text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gs()) ? true : false)
				{
					A(P_0, text4, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gx());
					return;
				}
				if ((text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gI() || text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gi()) ? true : false)
				{
					JsonElement jsonElement3 = B(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc());
					JsonObject jsonObject = A(text4, P_2, (text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gI()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf());
					List<string> list = a(jsonElement3).ToList();
					if (!(text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gI()) || B(jsonElement3) != 0 || list.Count != 1 || !Regex.IsMatch(list[0], _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HR()))
					{
						jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()] = A(list, jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
						if (text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gI())
						{
							jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hc()] = B(jsonElement3);
						}
						A(P_0, jsonObject);
					}
					return;
				}
				if (text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hr())
				{
					JsonElement jsonElement4 = B(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HS());
					if (jsonElement4.ValueKind == JsonValueKind.Object)
					{
						foreach (JsonProperty item in jsonElement4.EnumerateObject())
						{
							A(P_0, text4, item.Name, item.Value, P_2);
						}
						return;
					}
					{
						foreach (JsonElement item2 in A(jsonElement4))
						{
							A(P_0, text4, a(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz()), item2, P_2);
						}
						return;
					}
				}
				if ((!(text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hs()) && !(text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HT()) && !(text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ht()) && !(text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HU())) || 1 == 0)
				{
					return;
				}
				JsonObject jsonObject2 = A(text4, P_2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE());
				jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()] = ((text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hs()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hu() : ((text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HT()) ? a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()) : text5));
				JsonObject jsonObject3 = jsonObject2;
				string text6 = text5;
				string text7 = ((text6 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hs()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hi() : ((text6 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ht()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HJ() : ((!(text6 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HU()) || !a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()).StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HV(), StringComparison.Ordinal)) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HM() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HL())));
				jsonObject3[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()] = text7;
				jsonObject3 = jsonObject2;
				text6 = ((text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hs()) ? ((B(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()).ValueKind == JsonValueKind.Array) ? (A(B(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS())).LastOrDefault().GetString() ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY()) : a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS())) : ((text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HT()) ? (a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hv()) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HW() + a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE())) : ((!(text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ht())) ? ((jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()].GetValue<string>() == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HL()) ? a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HN()) : a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by())) : a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz()))));
				A(jsonObject3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gt(), text6);
				if (text5 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hs())
				{
					JsonElement jsonElement5 = B(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hw());
					A(jsonObject2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gU(), (jsonElement5.ValueKind == JsonValueKind.String) ? jsonElement5.GetString() : a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HX()));
					JsonElement jsonElement6 = B(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hx());
					if (jsonElement6.ValueKind == JsonValueKind.Number && jsonElement6.TryGetInt32(out var value))
					{
						jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HY()] = value;
						jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK()] = value != 0;
					}
				}
				A(P_0, jsonObject2);
			}
		}
	}

	private static void A(A P_0, string P_1, string P_2, JsonElement P_3, long P_4)
	{
		JsonObject jsonObject = A(P_1 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gY() + P_2, P_4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE());
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hr();
		JsonObject jsonObject2 = jsonObject;
		string text = a(P_3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
		bool flag = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HO() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hy()) ? true : false);
		jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()] = (flag ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HK() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hj());
		A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gt(), P_2);
		string text2 = a(P_3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HZ());
		A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gu(), text2);
		int num = 0;
		int num2 = 0;
		using StringReader stringReader = new StringReader(text2);
		while (true)
		{
			string text3 = stringReader.ReadLine();
			if (text3 == null)
			{
				break;
			}
			if (text3.StartsWith('+') && !text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hz(), StringComparison.Ordinal))
			{
				num++;
			}
			if (text3.StartsWith('-') && !text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hA(), StringComparison.Ordinal))
			{
				num2++;
			}
		}
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HO()] = num;
		jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ho()] = num2;
		A(P_0, jsonObject);
	}
}

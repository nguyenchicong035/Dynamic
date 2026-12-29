using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentHookInstaller
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<JsonNode, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<JsonNode, bool> A;

		public static Func<KeyValuePair<string, JsonNode>, string> A;

		internal bool A(JsonNode P_0)
		{
			if (P_0 is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
			{
				return value == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fT();
			}
			return false;
		}

		internal string A(KeyValuePair<string, JsonNode> P_0)
		{
			return P_0.Key;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public List<(string Event, JsonObject Group, JsonObject Handler)> A;

		public JsonObject A;

		public AgentHookInstaller A;

		internal bool A((string Event, int TimeoutSeconds, bool Async) e)
		{
			b b = new b
			{
				A = e
			};
			return this.A.Any(b.A);
		}

		internal bool A((string Event, JsonObject Group, JsonObject Handler) h)
		{
			if (string.Equals(h.Handler[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()]?.GetValue<string>(), this.A[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()]?.GetValue<string>(), StringComparison.OrdinalIgnoreCase))
			{
				if (this.A.m_A.EventMatchers != null && this.A.m_A.EventMatchers.TryGetValue(h.Event, out string value))
				{
					return JsonNode.DeepEquals(h.Group[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fr()], JsonValue.Create(value));
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public (string Event, int TimeoutSeconds, bool Async) A;

		internal bool A((string Event, JsonObject Group, JsonObject Handler) h)
		{
			return h.Event == this.A.Event;
		}
	}

	private static readonly JsonSerializerOptions m_A = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private const string m_A = "ciiboard-island";

	private readonly HookTarget m_A;

	private readonly string m_a;

	private readonly TimeProvider m_A;

	public HookTarget Target => this.m_A;

	public AgentHookInstaller(HookTarget target, string hookExecutable, TimeProvider time)
	{
		this.m_A = target;
		this.m_a = hookExecutable;
		this.m_A = time;
	}

	public HookInstallState GetState()
	{
		JsonObject jsonObject;
		try
		{
			jsonObject = a();
		}
		catch (HookInstallException)
		{
			return HookInstallState.SettingsUnreadable;
		}
		if (this.m_A.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())
		{
			if (jsonObject != null && jsonObject.ContainsKey(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fq()))
			{
				if (!JsonNode.DeepEquals(jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fq()], this.A()))
				{
					return HookInstallState.Outdated;
				}
				return HookInstallState.Installed;
			}
			return HookInstallState.NotInstalled;
		}
		List<(string Event, JsonObject Group, JsonObject Handler)> A = AgentHookInstaller.A(jsonObject).ToList();
		if (A.Count == 0)
		{
			return HookInstallState.NotInstalled;
		}
		JsonObject A2 = this.A(0);
		bool num = this.m_A.Events.All<(string, int, bool)>(delegate((string Event, int TimeoutSeconds, bool Async) e)
		{
			b b = new b();
			b.A = e;
			return A.Any(b.A);
		});
		string value;
		bool flag = A.All(((string Event, JsonObject Group, JsonObject Handler) h) => string.Equals(h.Handler[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()]?.GetValue<string>(), A2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()]?.GetValue<string>(), StringComparison.OrdinalIgnoreCase) && (this.m_A.EventMatchers == null || !this.m_A.EventMatchers.TryGetValue(h.Event, out value) || JsonNode.DeepEquals(h.Group[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fr()], JsonValue.Create(value))));
		if (!(num && flag))
		{
			return HookInstallState.Outdated;
		}
		return HookInstallState.Installed;
	}

	public void Install()
	{
		JsonObject jsonObject = a() ?? new JsonObject();
		if (this.m_A.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())
		{
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fq()] = A();
			B(jsonObject);
			return;
		}
		a(jsonObject);
		JsonObject jsonObject2 = jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] as JsonObject;
		if (jsonObject2 == null)
		{
			jsonObject2 = new JsonObject();
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] = jsonObject2;
		}
		foreach (var @event in this.m_A.Events)
		{
			string item = @event.Event;
			int item2 = @event.TimeoutSeconds;
			bool item3 = @event.Async;
			JsonArray jsonArray = jsonObject2[item] as JsonArray;
			if (jsonArray == null)
			{
				jsonArray = (JsonArray)(jsonObject2[item] = new JsonArray());
			}
			JsonObject jsonObject3 = new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] = new JsonArray { A(item2, item3) } };
			IReadOnlyDictionary<string, string>? eventMatchers = this.m_A.EventMatchers;
			if (eventMatchers != null && eventMatchers.TryGetValue(item, out string value))
			{
				jsonObject3[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fr()] = value;
			}
			jsonArray.Add(jsonObject3);
		}
		B(jsonObject);
	}

	public void Uninstall()
	{
		JsonObject jsonObject = a();
		if (this.m_A.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())
		{
			if (jsonObject != null && jsonObject.Remove(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fq()))
			{
				B(jsonObject);
			}
		}
		else if (jsonObject != null && A(jsonObject).Any())
		{
			a(jsonObject);
			B(jsonObject);
		}
	}

	private JsonObject A()
	{
		JsonObject jsonObject = new JsonObject();
		foreach (var @event in this.m_A.Events)
		{
			string item = @event.Event;
			int item2 = @event.TimeoutSeconds;
			jsonObject[item] = new JsonArray { A(item2) };
		}
		return jsonObject;
	}

	private JsonObject A(int P_0, bool P_1 = false)
	{
		if (this.m_A.ExecForm)
		{
			JsonObject obj = new JsonObject
			{
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS(),
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()] = this.m_a
			};
			string propertyName = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fs();
			JsonNode reference = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fT();
			obj[propertyName] = new JsonArray(new ReadOnlySpan<JsonNode>(in reference));
			obj[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ft()] = P_0;
			JsonObject jsonObject = obj;
			if (P_1)
			{
				jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fU()] = true;
			}
			return jsonObject;
		}
		JsonObject jsonObject2 = new JsonObject();
		jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS();
		jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()] = A(this.m_a, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fT(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fu(), this.m_A.Agent);
		jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ft()] = P_0;
		return jsonObject2;
	}

	internal static string A(string P_0, params string[] arguments)
	{
		string text = (P_0.Contains(' ') ? (A(P_0) ?? P_0) : P_0);
		if (text.Contains(' '))
		{
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fV() + text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fV();
		}
		return text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + string.Join(' ', arguments);
	}

	private static string? A(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		int num = A(P_0, stringBuilder, stringBuilder.Capacity);
		if (num <= 0 || num >= stringBuilder.Capacity)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	private static bool A(JsonNode? P_0)
	{
		if (P_0 is JsonObject jsonObject)
		{
			if (!(jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fs()] is JsonArray source) || !source.Any((JsonNode jsonNode) => jsonNode is JsonValue jsonValue2 && jsonValue2.TryGetValue<string>(out string value2) && value2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fT()))
			{
				if (jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
				{
					return value.Contains(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fT(), StringComparison.Ordinal);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static IEnumerable<(string Event, JsonObject Group, JsonObject Handler)> A(JsonObject? P_0)
	{
		if (!(P_0?[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] is JsonObject jsonObject))
		{
			yield break;
		}
		foreach (var (item, jsonNode2) in jsonObject)
		{
			if (!(jsonNode2 is JsonArray source))
			{
				continue;
			}
			foreach (JsonObject item2 in source.OfType<JsonObject>())
			{
				if (!(item2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] is JsonArray source2))
				{
					continue;
				}
				foreach (JsonNode item3 in source2.Where(A))
				{
					yield return (Event: item, Group: item2, Handler: (JsonObject)item3);
				}
			}
		}
	}

	private static void a(JsonObject P_0)
	{
		if (!(P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (string item in jsonObject.Select<KeyValuePair<string, JsonNode>, string>((KeyValuePair<string, JsonNode> keyValuePair) => keyValuePair.Key).ToList())
		{
			if (!(jsonObject[item] is JsonArray jsonArray))
			{
				continue;
			}
			foreach (JsonObject item2 in jsonArray.OfType<JsonObject>().ToList())
			{
				if (!(item2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR()] is JsonArray jsonArray2))
				{
					continue;
				}
				bool flag = false;
				foreach (JsonNode item3 in jsonArray2.Where(A).ToList())
				{
					jsonArray2.Remove(item3);
					flag = true;
				}
				if (flag && jsonArray2.Count == 0)
				{
					jsonArray.Remove(item2);
				}
			}
			if (jsonArray.Count == 0)
			{
				jsonObject.Remove(item);
			}
		}
		if (jsonObject.Count == 0)
		{
			P_0.Remove(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fR());
		}
	}

	private JsonObject? a()
	{
		if (!File.Exists(this.m_A.SettingsPath))
		{
			return null;
		}
		string text = File.ReadAllText(this.m_A.SettingsPath);
		if (string.IsNullOrWhiteSpace(text))
		{
			return new JsonObject();
		}
		try
		{
			JsonDocumentOptions documentOptions = new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			};
			return (JsonNode.Parse(text, null, documentOptions) as JsonObject) ?? throw new HookInstallException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fv());
		}
		catch (JsonException inner)
		{
			throw new HookInstallException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fW(), inner);
		}
	}

	private void B(JsonObject P_0)
	{
		string settingsPath = this.m_A.SettingsPath;
		Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));
		if (File.Exists(settingsPath))
		{
			string text = this.m_A.GetUtcNow().ToString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fw(), CultureInfo.InvariantCulture);
			File.Copy(settingsPath, settingsPath + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fX() + text, overwrite: true);
		}
		string text2 = settingsPath + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fx();
		File.WriteAllText(text2, P_0.ToJsonString(AgentHookInstaller.m_A) + Environment.NewLine);
		File.Move(text2, settingsPath, overwrite: true);
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetShortPathName", SetLastError = true)]
	private static extern int A(string P_0, StringBuilder P_1, int P_2);
}

using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public static class AgentHookPayload
{
	public static HookMessage? Map(string stdinJson, HostContext host, string agent = "claude")
	{
		JsonObject jsonObject;
		try
		{
			jsonObject = (JsonNode.Parse(stdinJson.TrimStart('\ufeff')) as JsonObject) ?? new JsonObject();
		}
		catch (JsonException)
		{
			return null;
		}
		if (agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())
		{
			return A(jsonObject, host);
		}
		string text = A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jo());
		bool flag = agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ() && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fk() && A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JP()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jp();
		if (flag)
		{
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fh();
		}
		if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fL())
		{
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fI();
		}
		else if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fH())
		{
			text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fg();
		}
		if (!Enum.TryParse<HookEventKind>(text, out var result))
		{
			return null;
		}
		string text2 = A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JQ());
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		string text3 = null;
		string toolInputJson = null;
		bool toolInputTruncated = false;
		if (result == HookEventKind.PermissionRequest)
		{
			JsonNode jsonNode = jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jq()];
			if (jsonNode != null)
			{
				toolInputJson = AgentRelay.A(((jsonNode is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value)) ? new JsonObject { [(A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JP()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GC()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gc()] = value } : jsonNode).ToJsonString(), out toolInputTruncated).ToJsonString(new JsonSerializerOptions
				{
					Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
				});
				text3 = A(jsonNode);
				if (text3.Length > 65536)
				{
					text3 = text3.Substring(0, 65536);
					toolInputTruncated = true;
				}
			}
		}
		return new HookMessage(result, text2, agent, A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw()), host.Entrypoint, host.Window, host.ProcessName, A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JR()), (result == HookEventKind.PermissionRequest) ? A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JP()) : null, text3, toolInputTruncated, flag ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iq() : ((result == HookEventKind.Notification) ? A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jr()) : null), (!flag && result == HookEventKind.Notification) ? A(A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV()), 300) : null, toolInputJson);
	}

	private static HookMessage? A(JsonObject P_0, HostContext P_1)
	{
		string text = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JS());
		string text2 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Js());
		HookEventKind? hookEventKind = ((text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fF()) ? new HookEventKind?(HookEventKind.SessionStart) : ((text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fN()) ? new HookEventKind?(HookEventKind.UserPromptSubmit) : ((!(text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fI())) ? ((HookEventKind?)null) : ((!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JT()) && (text == null || !text.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jt(), StringComparison.Ordinal))) ? new HookEventKind?(HookEventKind.Stop) : new HookEventKind?(HookEventKind.Notification)))));
		HookEventKind? hookEventKind2 = hookEventKind;
		string text3 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JU());
		if (!hookEventKind2.HasValue || string.IsNullOrEmpty(text3))
		{
			return null;
		}
		string text4 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw());
		if (string.IsNullOrWhiteSpace(text4) && P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ju()] is JsonArray { Count: >0 } jsonArray && jsonArray[0] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
		{
			text4 = value;
		}
		return new HookMessage(hookEventKind2.Value, text3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo(), text4, P_1.Entrypoint, P_1.Window, P_1.ProcessName, null, null, null, ToolInputTruncated: false, (hookEventKind2 == HookEventKind.Notification) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK() : null, null);
	}

	private static string A(JsonNode P_0)
	{
		if (P_0 is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value))
		{
			return value;
		}
		if (P_0 is JsonObject { Count: <=2 } jsonObject && jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS()] is JsonValue jsonValue2 && jsonValue2.TryGetValue<string>(out string value2))
		{
			if (!(jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gh()] is JsonValue jsonValue3) || !jsonValue3.TryGetValue<string>(out string value3))
			{
				return value2;
			}
			return value2 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JV() + value3;
		}
		return P_0.ToJsonString(new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		});
	}

	private static string? A(string? P_0, int P_1)
	{
		if (P_0 != null && P_0.Length > P_1)
		{
			return P_0.Substring(0, P_1);
		}
		return P_0;
	}

	private static string? A(JsonObject P_0, string P_1)
	{
		if (!(P_0[P_1] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return null;
		}
		return value;
	}

	public static string? DecisionOutput(PermissionDecision decision)
	{
		if (decision == PermissionDecision.AskInAgent)
		{
			return null;
		}
		return new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jv()] = new JsonObject
		{
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Js()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fG(),
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GL()] = ((decision == PermissionDecision.Allow) ? new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JW()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gl() } : new JsonObject
			{
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JW()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GM(),
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jw()
			})
		} }.ToJsonString();
	}

	public static string? AnswerOutput(string stdinJson, string answersJson)
	{
		try
		{
			if (!(JsonNode.Parse(stdinJson.TrimStart('\ufeff')) is JsonObject jsonObject) || !(jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jq()]?.DeepClone() is JsonObject jsonObject2) || !(JsonNode.Parse(answersJson) is JsonObject value))
			{
				return null;
			}
			jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gm()] = value;
			return new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jv()] = new JsonObject
			{
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Js()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fG(),
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GL()] = new JsonObject
				{
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JW()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gl(),
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JX()] = jsonObject2
				}
			} }.ToJsonString();
		}
		catch (JsonException)
		{
			return null;
		}
	}
}

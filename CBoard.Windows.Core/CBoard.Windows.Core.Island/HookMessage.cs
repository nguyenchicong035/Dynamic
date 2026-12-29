using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class HookMessage(HookEventKind Kind, string SessionId, string Agent, string? Cwd, string? Entrypoint, long HostWindow, string? HostProcess, string? PermissionMode, string? ToolName, string? ToolInput, bool ToolInputTruncated, string? NotificationType, string? NotificationMessage, string? ToolInputJson = null) : IEquatable<HookMessage>
{
	[CompilerGenerated]
	private readonly HookEventKind m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly string? c;

	[CompilerGenerated]
	private readonly string? D;

	[CompilerGenerated]
	private readonly string? d;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly string? E;

	[CompilerGenerated]
	private readonly string? e;

	[CompilerGenerated]
	private readonly string? F;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HookMessage);
		}
	}

	public HookEventKind Kind
	{
		[CompilerGenerated]
		get
		{
			return this.Kind;
		}
		[CompilerGenerated]
		init
		{
			this.Kind = value;
		}
	}

	public string SessionId
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public string Agent
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public string? Cwd
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = value;
		}
	}

	public string? Entrypoint
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
		}
	}

	public long HostWindow
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public string? HostProcess
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		init
		{
			C = value;
		}
	}

	public string? PermissionMode
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
		[CompilerGenerated]
		init
		{
			c = value;
		}
	}

	public string? ToolName
	{
		[CompilerGenerated]
		get
		{
			return D;
		}
		[CompilerGenerated]
		init
		{
			D = value;
		}
	}

	public string? ToolInput
	{
		[CompilerGenerated]
		get
		{
			return d;
		}
		[CompilerGenerated]
		init
		{
			d = value;
		}
	}

	public bool ToolInputTruncated
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public string? NotificationType
	{
		[CompilerGenerated]
		get
		{
			return E;
		}
		[CompilerGenerated]
		init
		{
			E = value;
		}
	}

	public string? NotificationMessage
	{
		[CompilerGenerated]
		get
		{
			return e;
		}
		[CompilerGenerated]
		init
		{
			e = value;
		}
	}

	public string? ToolInputJson
	{
		[CompilerGenerated]
		get
		{
			return F;
		}
		[CompilerGenerated]
		init
		{
			F = value;
		}
	}

	public HookMessage(HookEventKind Kind, string SessionId, string Agent, string? Cwd, string? Entrypoint, long HostWindow, string? HostProcess, string? PermissionMode, string? ToolName, string? ToolInput, bool ToolInputTruncated, string? NotificationType, string? NotificationMessage, string? ToolInputJson = null)
	{
		this.m_A = Kind;
		this.m_A = SessionId;
		a = Agent;
		B = Cwd;
		b = Entrypoint;
		this.m_A = HostWindow;
		C = HostProcess;
		c = PermissionMode;
		D = ToolName;
		d = ToolInput;
		this.m_A = ToolInputTruncated;
		E = NotificationType;
		e = NotificationMessage;
		F = ToolInputJson;
		base._002Ector();
	}

	public string ToJsonLine()
	{
		JsonObject jsonObject = new JsonObject
		{
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP()] = 1,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()] = Kind.ToString(),
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JC()] = SessionId,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()] = Agent,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw()] = Cwd,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jc()] = Entrypoint,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JD()] = HostWindow,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jd()] = HostProcess,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JE()] = PermissionMode,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Je()] = ToolName,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JF()] = ToolInput,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jf()] = ToolInputTruncated,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JG()] = ToolInputJson,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jg()] = NotificationType,
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JH()] = NotificationMessage
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = jsonObject.ToJsonString(options);
		if (ToolInputJson != null && Encoding.UTF8.GetByteCount(text) >= 524288)
		{
			string propertyName = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JF();
			string toolInput = ToolInput;
			jsonObject[propertyName] = ((toolInput != null && toolInput.Length > 4000) ? toolInput.Substring(0, 4000) : ToolInput);
			jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jf()] = true;
			text = jsonObject.ToJsonString(options);
		}
		return text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo();
	}

	public static HookMessage Parse(string line)
	{
		JsonObject jsonObject;
		try
		{
			jsonObject = (JsonNode.Parse(line) as JsonObject) ?? throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jh());
		}
		catch (JsonException ex)
		{
			throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JI() + ex.Message);
		}
		JsonNode? jsonNode = jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EP()];
		if (jsonNode == null || jsonNode.GetValue<int>() != 1)
		{
			throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ji());
		}
		if (!Enum.TryParse<HookEventKind>(A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()), out var result))
		{
			throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JJ());
		}
		string text = A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JC());
		if (string.IsNullOrEmpty(text) || text.Length > 200)
		{
			throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jj());
		}
		return new HookMessage(result, text, A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi(), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw()), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jc()), jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JD()]?.GetValue<long>() ?? 0, A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jd()), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JE()), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Je()), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JF()), jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jf()]?.GetValue<bool>() ?? false, A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jg()), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JH()), A(jsonObject, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JG()));
	}

	private static string? A(JsonObject P_0, string P_1)
	{
		if (!(P_0[P_1] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return null;
		}
		return value;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JK());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jk());
		P_0.Append(Kind.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gv());
		P_0.Append((object?)SessionId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GQ());
		P_0.Append((object?)Agent);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Il());
		P_0.Append((object?)Cwd);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GR());
		P_0.Append((object?)Entrypoint);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gr());
		P_0.Append(HostWindow.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GS());
		P_0.Append((object?)HostProcess);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JL());
		P_0.Append((object?)PermissionMode);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GW());
		P_0.Append((object?)ToolName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gw());
		P_0.Append((object?)ToolInput);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GX());
		P_0.Append(ToolInputTruncated.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jl());
		P_0.Append((object?)NotificationType);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JM());
		P_0.Append((object?)NotificationMessage);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GY());
		P_0.Append((object?)ToolInputJson);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HookMessage? left, HookMessage? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HookMessage? left, HookMessage? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<HookEventKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(e)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(F);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HookMessage);
	}

	[CompilerGenerated]
	public bool Equals(HookMessage? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<HookEventKind>.Default.Equals(this.Kind, other.Kind) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<string>.Default.Equals(c, other.c) && EqualityComparer<string>.Default.Equals(D, other.D) && EqualityComparer<string>.Default.Equals(d, other.d) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(E, other.E) && EqualityComparer<string>.Default.Equals(e, other.e))
			{
				return EqualityComparer<string>.Default.Equals(F, other.F);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private HookMessage(HookMessage original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
		this.m_A = original.m_A;
		C = original.C;
		c = original.c;
		D = original.D;
		d = original.d;
		this.m_A = original.m_A;
		E = original.E;
		e = original.e;
		F = original.F;
	}

	[CompilerGenerated]
	public void Deconstruct(out HookEventKind Kind, out string SessionId, out string Agent, out string? Cwd, out string? Entrypoint, out long HostWindow, out string? HostProcess, out string? PermissionMode, out string? ToolName, out string? ToolInput, out bool ToolInputTruncated, out string? NotificationType, out string? NotificationMessage, out string? ToolInputJson)
	{
		Kind = this.Kind;
		SessionId = this.SessionId;
		Agent = this.Agent;
		Cwd = this.Cwd;
		Entrypoint = this.Entrypoint;
		HostWindow = this.HostWindow;
		HostProcess = this.HostProcess;
		PermissionMode = this.PermissionMode;
		ToolName = this.ToolName;
		ToolInput = this.ToolInput;
		ToolInputTruncated = this.ToolInputTruncated;
		NotificationType = this.NotificationType;
		NotificationMessage = this.NotificationMessage;
		ToolInputJson = this.ToolInputJson;
	}
}

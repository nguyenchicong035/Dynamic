using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Crypto;

namespace CBoard.Windows.Core.Share;

public sealed class AgentSessionFrame(string @ref, string agent, string state, long since, IReadOnlyDictionary<string, AgentCiphertext> enc, int chat = 1, string? from = null, string? end = null, int? code = null) : IEquatable<AgentSessionFrame>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<string, AgentCiphertext> m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly int? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentSessionFrame);
		}
	}

	public string @ref
	{
		[CompilerGenerated]
		get
		{
			return this.@ref;
		}
		[CompilerGenerated]
		init
		{
			this.@ref = value;
		}
	}

	public string agent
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

	public string state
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

	public long since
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

	public IReadOnlyDictionary<string, AgentCiphertext> enc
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

	public int chat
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

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? from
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

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? end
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

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? code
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

	public AgentSessionFrame(string @ref, string agent, string state, long since, IReadOnlyDictionary<string, AgentCiphertext> enc, int chat = 1, string? from = null, string? end = null, int? code = null)
	{
		this.m_A = @ref;
		a = agent;
		B = state;
		this.m_A = since;
		this.m_A = enc;
		this.m_A = chat;
		b = from;
		C = end;
		this.m_A = code;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.av());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aw());
		P_0.Append((object?)@ref);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aX());
		P_0.Append((object?)agent);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ax());
		P_0.Append((object?)state);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aY());
		P_0.Append(since.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ay());
		P_0.Append(enc);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aZ());
		P_0.Append(chat.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.az());
		P_0.Append((object?)from);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BA());
		P_0.Append((object?)end);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ba());
		P_0.Append(code.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentSessionFrame? left, AgentSessionFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentSessionFrame? left, AgentSessionFrame? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.@ref)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, AgentCiphertext>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentSessionFrame);
	}

	[CompilerGenerated]
	public bool Equals(AgentSessionFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.@ref, other.@ref) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyDictionary<string, AgentCiphertext>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C))
			{
				return EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentSessionFrame(AgentSessionFrame original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		b = original.b;
		C = original.C;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string @ref, out string agent, out string state, out long since, out IReadOnlyDictionary<string, AgentCiphertext> enc, out int chat, out string? from, out string? end, out int? code)
	{
		@ref = this.@ref;
		agent = this.agent;
		state = this.state;
		since = this.since;
		enc = this.enc;
		chat = this.chat;
		from = this.from;
		end = this.end;
		code = this.code;
	}
}

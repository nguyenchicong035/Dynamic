using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentChatItem(JsonObject Json, long Version, long Order = 0L) : IEquatable<AgentChatItem>
{
	[CompilerGenerated]
	private readonly JsonObject m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly long a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentChatItem);
		}
	}

	public JsonObject Json
	{
		[CompilerGenerated]
		get
		{
			return this.Json;
		}
		[CompilerGenerated]
		init
		{
			this.Json = value;
		}
	}

	public long Version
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

	public long Order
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

	public AgentChatItem(JsonObject Json, long Version, long Order = 0L)
	{
		this.m_A = Json;
		this.m_A = Version;
		a = Order;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gD());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gd());
		P_0.Append(Json);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gE());
		P_0.Append(Version.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ge());
		P_0.Append(Order.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentChatItem? left, AgentChatItem? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentChatItem? left, AgentChatItem? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<JsonObject>.Default.GetHashCode(this.Json)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentChatItem);
	}

	[CompilerGenerated]
	public bool Equals(AgentChatItem? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<JsonObject>.Default.Equals(this.Json, other.Json) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<long>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentChatItem(AgentChatItem original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out JsonObject Json, out long Version, out long Order)
	{
		Json = this.Json;
		Version = this.Version;
		Order = this.Order;
	}
}

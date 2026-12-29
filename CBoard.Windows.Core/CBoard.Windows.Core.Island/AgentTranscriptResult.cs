using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentTranscriptResult(IReadOnlyList<AgentChatItem> Items, long Version, string? Error) : IEquatable<AgentTranscriptResult>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<AgentChatItem> m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentTranscriptResult);
		}
	}

	public IReadOnlyList<AgentChatItem> Items
	{
		[CompilerGenerated]
		get
		{
			return this.Items;
		}
		[CompilerGenerated]
		init
		{
			this.Items = value;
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

	public string? Error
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

	public AgentTranscriptResult(IReadOnlyList<AgentChatItem> Items, long Version, string? Error)
	{
		this.m_A = Items;
		this.m_A = Version;
		this.m_A = Error;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gF());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dv());
		P_0.Append(Items);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gE());
		P_0.Append(Version.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dm());
		P_0.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentTranscriptResult? left, AgentTranscriptResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentTranscriptResult? left, AgentTranscriptResult? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<AgentChatItem>>.Default.GetHashCode(this.Items)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentTranscriptResult);
	}

	[CompilerGenerated]
	public bool Equals(AgentTranscriptResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<AgentChatItem>>.Default.Equals(this.Items, other.Items) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentTranscriptResult(AgentTranscriptResult original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<AgentChatItem> Items, out long Version, out string? Error)
	{
		Items = this.Items;
		Version = this.Version;
		Error = this.Error;
	}
}

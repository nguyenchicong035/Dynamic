using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentQuestion(string Question, string Header, IReadOnlyList<AgentQuestionOption> Options, bool MultiSelect) : IEquatable<AgentQuestion>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<JsonObject, AgentQuestionOption> A;

		public static Func<AgentQuestionOption, bool> A;

		internal AgentQuestionOption A(JsonObject P_0)
		{
			return new AgentQuestionOption(AgentQuestion.A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.np()) ?? string.Empty, AgentQuestion.A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gh()));
		}

		internal bool A(AgentQuestionOption P_0)
		{
			return P_0.Label.Length > 0;
		}
	}

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly IReadOnlyList<AgentQuestionOption> m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	public const string ToolName = "AskUserQuestion";

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AgentQuestion);
		}
	}

	public string Question
	{
		[CompilerGenerated]
		get
		{
			return this.Question;
		}
		[CompilerGenerated]
		init
		{
			this.Question = value;
		}
	}

	public string Header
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

	public IReadOnlyList<AgentQuestionOption> Options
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

	public bool MultiSelect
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

	public AgentQuestion(string Question, string Header, IReadOnlyList<AgentQuestionOption> Options, bool MultiSelect)
	{
		this.m_A = Question;
		a = Header;
		this.m_A = Options;
		this.m_A = MultiSelect;
		base._002Ector();
	}

	public static IReadOnlyList<AgentQuestion>? Parse(string toolName, string toolInput)
	{
		if (toolName != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy())
		{
			return null;
		}
		try
		{
			if (!(JsonNode.Parse(toolInput) is JsonObject jsonObject) || !(jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gd()] is JsonArray source))
			{
				return null;
			}
			List<AgentQuestion> list = new List<AgentQuestion>();
			bool value = default(bool);
			foreach (JsonObject item in source.OfType<JsonObject>())
			{
				string text = A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz());
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				List<AgentQuestionOption> options = (from P_0 in ((item[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gg()] as JsonArray) ?? new JsonArray()).OfType<JsonObject>()
					select new AgentQuestionOption(A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.np()) ?? string.Empty, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gh())) into P_0
					where P_0.Label.Length > 0
					select P_0).ToList();
				list.Add(new AgentQuestion(text, A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jx()) ?? string.Empty, options, item[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GH()] is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value));
			}
			return (list.Count > 0) ? list : null;
		}
		catch (JsonException)
		{
			return null;
		}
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
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JY());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jy());
		P_0.Append((object?)Question);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JZ());
		P_0.Append((object?)Header);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jz());
		P_0.Append(Options);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jA());
		P_0.Append(MultiSelect.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AgentQuestion? left, AgentQuestion? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AgentQuestion? left, AgentQuestion? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Question)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<IReadOnlyList<AgentQuestionOption>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AgentQuestion);
	}

	[CompilerGenerated]
	public bool Equals(AgentQuestion? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Question, other.Question) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<IReadOnlyList<AgentQuestionOption>>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AgentQuestion(AgentQuestion original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Question, out string Header, out IReadOnlyList<AgentQuestionOption> Options, out bool MultiSelect)
	{
		Question = this.Question;
		Header = this.Header;
		Options = this.Options;
		MultiSelect = this.MultiSelect;
	}
}

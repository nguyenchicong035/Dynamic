using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Island;

public sealed class HookTarget(string Agent, string SettingsPath, IReadOnlyList<(string Event, int TimeoutSeconds, bool Async)> Events, bool ExecForm, IReadOnlyDictionary<string, string>? EventMatchers = null) : IEquatable<HookTarget>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly IReadOnlyList<(string Event, int TimeoutSeconds, bool Async)> m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<string, string>? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HookTarget);
		}
	}

	public string Agent
	{
		[CompilerGenerated]
		get
		{
			return this.Agent;
		}
		[CompilerGenerated]
		init
		{
			this.Agent = value;
		}
	}

	public string SettingsPath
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

	public IReadOnlyList<(string Event, int TimeoutSeconds, bool Async)> Events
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

	public bool ExecForm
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

	public IReadOnlyDictionary<string, string>? EventMatchers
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

	public HookTarget(string Agent, string SettingsPath, IReadOnlyList<(string Event, int TimeoutSeconds, bool Async)> Events, bool ExecForm, IReadOnlyDictionary<string, string>? EventMatchers = null)
	{
		this.m_A = Agent;
		a = SettingsPath;
		this.m_A = Events;
		this.m_A = ExecForm;
		this.m_A = EventMatchers;
		base._002Ector();
	}

	public static HookTarget Claude(string? settingsPath = null)
	{
		return new HookTarget(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi(), settingsPath ?? Path.Combine(A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fd(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fE()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fe()), new h<(string, int, bool)>(new(string, int, bool)[8]
		{
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fF(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ff(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fG(), 600, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fg(), 5, true),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fH(), 5, true),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fh(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fI(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fi(), 2, false)
		}), ExecForm: true);
	}

	public static HookTarget Codex(string? hooksPath = null)
	{
		return new HookTarget(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ(), hooksPath ?? Path.Combine(A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fJ(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fj()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fK()), new h<(string, int, bool)>(new(string, int, bool)[8]
		{
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fF(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ff(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fG(), 600, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fk(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fg(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fI(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fL(), 2, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fi(), 2, false)
		}), ExecForm: false, new Dictionary<string, string>
		{
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fk()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fl(),
			[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fg()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fl()
		});
	}

	public static HookTarget Antigravity(string? hooksPath = null)
	{
		return new HookTarget(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo(), hooksPath ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fM(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fm(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fK()), new h<(string, int, bool)>(new(string, int, bool)[3]
		{
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fF(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fN(), 5, false),
			(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fI(), 5, false)
		}), ExecForm: false);
	}

	private static string A(string P_0, string P_1)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(P_0);
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			return environmentVariable;
		}
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), P_1);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fn());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fO());
		P_0.Append((object?)Agent);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fo());
		P_0.Append((object?)SettingsPath);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fP());
		P_0.Append(Events);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fp());
		P_0.Append(ExecForm.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fQ());
		P_0.Append(EventMatchers);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HookTarget? left, HookTarget? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HookTarget? left, HookTarget? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Agent)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<IReadOnlyList<(string, int, bool)>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HookTarget);
	}

	[CompilerGenerated]
	public bool Equals(HookTarget? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Agent, other.Agent) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<IReadOnlyList<(string, int, bool)>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private HookTarget(HookTarget original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Agent, out string SettingsPath, out IReadOnlyList<(string Event, int TimeoutSeconds, bool Async)> Events, out bool ExecForm, out IReadOnlyDictionary<string, string>? EventMatchers)
	{
		Agent = this.Agent;
		SettingsPath = this.SettingsPath;
		Events = this.Events;
		ExecForm = this.ExecForm;
		EventMatchers = this.EventMatchers;
	}
}

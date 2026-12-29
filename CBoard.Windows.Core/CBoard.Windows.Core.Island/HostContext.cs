using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class HostContext(string? Entrypoint, long Window, string? ProcessName) : IEquatable<HostContext>
{
	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HostContext);
		}
	}

	public string? Entrypoint
	{
		[CompilerGenerated]
		get
		{
			return this.Entrypoint;
		}
		[CompilerGenerated]
		init
		{
			this.Entrypoint = value;
		}
	}

	public long Window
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

	public string? ProcessName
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

	public HostContext(string? Entrypoint, long Window, string? ProcessName)
	{
		this.m_A = Entrypoint;
		this.m_A = Window;
		a = ProcessName;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jC());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jc());
		P_0.Append((object?)Entrypoint);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jD());
		P_0.Append(Window.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jd());
		P_0.Append((object?)ProcessName);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HostContext? left, HostContext? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HostContext? left, HostContext? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Entrypoint)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HostContext);
	}

	[CompilerGenerated]
	public bool Equals(HostContext? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Entrypoint, other.Entrypoint) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private HostContext(HostContext original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string? Entrypoint, out long Window, out string? ProcessName)
	{
		Entrypoint = this.Entrypoint;
		Window = this.Window;
		ProcessName = this.ProcessName;
	}
}

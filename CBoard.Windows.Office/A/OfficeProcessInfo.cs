using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace A;

internal sealed class H(int Pid, long Started, string Image, string CommandLine) : IEquatable<H>
{
	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(H);
		}
	}

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return this.Pid;
		}
		[CompilerGenerated]
		init
		{
			this.Pid = num;
		}
	}

	public long Started
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = num;
		}
	}

	public string Image
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = text;
		}
	}

	public string CommandLine
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = text;
		}
	}

	public H(int Pid, long Started, string Image, string CommandLine)
	{
		this.m_A = Pid;
		this.m_A = Started;
		this.m_A = Image;
		a = CommandLine;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Eo());
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EP());
		P_0.Append(Pid.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ep());
		P_0.Append(Started.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EQ());
		P_0.Append((object?)Image);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Eq());
		P_0.Append((object?)CommandLine);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(H? P_0, H? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(H? P_0, H? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Pid)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as H);
	}

	[CompilerGenerated]
	public bool Equals(H? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Pid, other.Pid) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public H A()
	{
		return new H(this);
	}

	[CompilerGenerated]
	private H(H original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void A(out int P_0, out long P_1, out string P_2, out string P_3)
	{
		P_0 = Pid;
		P_1 = Started;
		P_2 = Image;
		P_3 = CommandLine;
	}
}
internal sealed class h(int OwnerPid, long OwnerStarted, H Process, string? Profile) : IEquatable<h>
{
	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly H m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(h);
		}
	}

	public int OwnerPid
	{
		[CompilerGenerated]
		get
		{
			return this.OwnerPid;
		}
		[CompilerGenerated]
		init
		{
			this.OwnerPid = num;
		}
	}

	public long OwnerStarted
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = num;
		}
	}

	public H Process
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = h2;
		}
	}

	public string? Profile
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = text;
		}
	}

	public h(int OwnerPid, long OwnerStarted, H Process, string? Profile)
	{
		this.m_A = OwnerPid;
		this.m_A = OwnerStarted;
		this.m_A = Process;
		this.m_A = Profile;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ER());
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Er());
		P_0.Append(OwnerPid.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ES());
		P_0.Append(OwnerStarted.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Es());
		P_0.Append(Process);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ET());
		P_0.Append((object?)Profile);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(h? P_0, h? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(h? P_0, h? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.OwnerPid)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<H>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as h);
	}

	[CompilerGenerated]
	public bool Equals(h? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.OwnerPid, other.OwnerPid) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<H>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public h A()
	{
		return new h(this);
	}

	[CompilerGenerated]
	private h(h original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out int P_0, out long P_1, out H P_2, out string? Profile)
	{
		P_0 = OwnerPid;
		P_1 = OwnerStarted;
		P_2 = Process;
		Profile = this.Profile;
	}
}

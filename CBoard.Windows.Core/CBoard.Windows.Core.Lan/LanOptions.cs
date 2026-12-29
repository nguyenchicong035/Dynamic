using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Lan;

public sealed class LanOptions(string DeviceDisplayName, string HostName, int PreferredPort = 47291, IPAddress? BindAddress = null, TimeSpan? DeadAfter = null) : IEquatable<LanOptions>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly IPAddress? m_A;

	[CompilerGenerated]
	private readonly TimeSpan? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LanOptions);
		}
	}

	public string DeviceDisplayName
	{
		[CompilerGenerated]
		get
		{
			return this.DeviceDisplayName;
		}
		[CompilerGenerated]
		init
		{
			this.DeviceDisplayName = value;
		}
	}

	public string HostName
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

	public int PreferredPort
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

	public IPAddress? BindAddress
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

	public TimeSpan? DeadAfter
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

	public LanOptions(string DeviceDisplayName, string HostName, int PreferredPort = 47291, IPAddress? BindAddress = null, TimeSpan? DeadAfter = null)
	{
		this.m_A = DeviceDisplayName;
		a = HostName;
		this.m_A = PreferredPort;
		this.m_A = BindAddress;
		this.m_A = DeadAfter;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eK());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ek());
		P_0.Append((object?)DeviceDisplayName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eL());
		P_0.Append((object?)HostName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.el());
		P_0.Append(PreferredPort.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eM());
		P_0.Append(BindAddress);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.em());
		P_0.Append(DeadAfter.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LanOptions? left, LanOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LanOptions? left, LanOptions? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.DeviceDisplayName)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IPAddress>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LanOptions);
	}

	[CompilerGenerated]
	public bool Equals(LanOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.DeviceDisplayName, other.DeviceDisplayName) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IPAddress>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<TimeSpan?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private LanOptions(LanOptions original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string DeviceDisplayName, out string HostName, out int PreferredPort, out IPAddress? BindAddress, out TimeSpan? DeadAfter)
	{
		DeviceDisplayName = this.DeviceDisplayName;
		HostName = this.HostName;
		PreferredPort = this.PreferredPort;
		BindAddress = this.BindAddress;
		DeadAfter = this.DeadAfter;
	}
}

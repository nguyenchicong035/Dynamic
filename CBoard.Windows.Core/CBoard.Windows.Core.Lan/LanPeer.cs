using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Lan;

public sealed class LanPeer(string Id, string Name, IPEndPoint EndPoint, string? CertHash = null, string? Avatar = null) : IEquatable<LanPeer>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly IPEndPoint m_A;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LanPeer);
		}
	}

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return this.Id;
		}
		[CompilerGenerated]
		init
		{
			this.Id = value;
		}
	}

	public string Name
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

	public IPEndPoint EndPoint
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

	public string? CertHash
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

	public string? Avatar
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

	public LanPeer(string Id, string Name, IPEndPoint EndPoint, string? CertHash = null, string? Avatar = null)
	{
		this.m_A = Id;
		a = Name;
		this.m_A = EndPoint;
		B = CertHash;
		b = Avatar;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eN());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bv());
		P_0.Append((object?)Id);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		P_0.Append((object?)Name);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.en());
		P_0.Append(EndPoint);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eO());
		P_0.Append((object?)CertHash);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bn());
		P_0.Append((object?)Avatar);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LanPeer? left, LanPeer? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LanPeer? left, LanPeer? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<IPEndPoint>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LanPeer);
	}

	[CompilerGenerated]
	public bool Equals(LanPeer? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<IPEndPoint>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(B, other.B))
			{
				return EqualityComparer<string>.Default.Equals(b, other.b);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private LanPeer(LanPeer original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		B = original.B;
		b = original.b;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Name, out IPEndPoint EndPoint, out string? CertHash, out string? Avatar)
	{
		Id = this.Id;
		Name = this.Name;
		EndPoint = this.EndPoint;
		CertHash = this.CertHash;
		Avatar = this.Avatar;
	}
}

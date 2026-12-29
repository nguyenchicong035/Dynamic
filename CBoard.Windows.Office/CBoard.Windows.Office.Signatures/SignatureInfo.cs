using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Signatures;

public sealed class SignatureInfo : IEquatable<SignatureInfo>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private readonly TimeSource m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private readonly string c;

	[CompilerGenerated]
	private readonly string D;

	[CompilerGenerated]
	private readonly string d;

	[CompilerGenerated]
	private readonly string E;

	[CompilerGenerated]
	private readonly SignatureStatus m_A;

	[CompilerGenerated]
	private readonly InvalidReason? m_A;

	[CompilerGenerated]
	private readonly string? e;

	[CompilerGenerated]
	private readonly string? F;

	[CompilerGenerated]
	private readonly bool a;

	[CompilerGenerated]
	private readonly IReadOnlyList<int> m_A;

	[CompilerGenerated]
	private readonly bool B;

	[CompilerGenerated]
	private readonly IReadOnlyList<SignatureCertificate> m_A;

	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<X509ChainStatusFlags> m_A;

	[CompilerGenerated]
	private readonly SignatureArea? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SignatureInfo);
		}
	}

	public string FieldName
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

	public string SignerName
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public string Organization
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
		[CompilerGenerated]
		init
		{
			this.B = value;
		}
	}

	public string Issuer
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

	public DateTimeOffset? SigningTime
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

	public TimeSource TimeSource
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

	public bool TimestampProblem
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

	public string Reason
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

	public string Location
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

	public string ContactInfo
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

	public string SubFilter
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

	public string DigestAlgorithm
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

	public SignatureStatus Status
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

	public InvalidReason? InvalidReason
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

	public string? InvalidDetail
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

	public string? ChangeDetail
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

	public bool LaterChangesUnknown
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

	public IReadOnlyList<int> ChangedPages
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

	public bool CoversWholeRevision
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

	public IReadOnlyList<SignatureCertificate> Certificates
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

	public byte[] LeafCertificate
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

	public IReadOnlyList<X509ChainStatusFlags> ChainStatus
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

	public SignatureArea? Area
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CM());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cm());
		P_0.Append((object?)FieldName);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CN());
		P_0.Append((object?)SignerName);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cn());
		P_0.Append((object?)Organization);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cj());
		P_0.Append((object?)Issuer);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CO());
		P_0.Append(SigningTime.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Co());
		P_0.Append(TimeSource.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CP());
		P_0.Append(TimestampProblem.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cp());
		P_0.Append((object?)Reason);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CQ());
		P_0.Append((object?)Location);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cq());
		P_0.Append((object?)ContactInfo);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CR());
		P_0.Append((object?)SubFilter);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cr());
		P_0.Append((object?)DigestAlgorithm);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CS());
		P_0.Append(Status.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cs());
		P_0.Append(InvalidReason.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CT());
		P_0.Append((object?)InvalidDetail);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ct());
		P_0.Append((object?)ChangeDetail);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CU());
		P_0.Append(LaterChangesUnknown.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cu());
		P_0.Append(ChangedPages);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CV());
		P_0.Append(CoversWholeRevision.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cv());
		P_0.Append(Certificates);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CW());
		P_0.Append(LeafCertificate);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cw());
		P_0.Append(ChainStatus);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CX());
		P_0.Append(Area);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SignatureInfo? left, SignatureInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SignatureInfo? left, SignatureInfo? right)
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
		return ((((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<SignatureStatus>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<CBoard.Windows.Office.Signatures.InvalidReason?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(e)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(F)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<IReadOnlyList<int>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<IReadOnlyList<SignatureCertificate>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<X509ChainStatusFlags>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<SignatureArea>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SignatureInfo);
	}

	[CompilerGenerated]
	public bool Equals(SignatureInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TimeSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<string>.Default.Equals(c, other.c) && EqualityComparer<string>.Default.Equals(D, other.D) && EqualityComparer<string>.Default.Equals(d, other.d) && EqualityComparer<string>.Default.Equals(E, other.E) && EqualityComparer<SignatureStatus>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<CBoard.Windows.Office.Signatures.InvalidReason?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(e, other.e) && EqualityComparer<string>.Default.Equals(F, other.F) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<IReadOnlyList<int>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(B, other.B) && EqualityComparer<IReadOnlyList<SignatureCertificate>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<X509ChainStatusFlags>>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<SignatureArea>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SignatureInfo(SignatureInfo original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		this.B = original.B;
		b = original.b;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		C = original.C;
		c = original.c;
		D = original.D;
		d = original.d;
		E = original.E;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		e = original.e;
		F = original.F;
		a = original.a;
		this.m_A = original.m_A;
		B = original.B;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	public SignatureInfo()
	{
		this.m_A = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		this.a = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		this.B = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		b = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		this.m_A = TimeSource.Claimed;
		C = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		c = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		D = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		d = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		E = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		this.m_A = SignatureStatus.Invalid;
		this.m_A = Array.Empty<int>();
		this.m_A = Array.Empty<SignatureCertificate>();
		this.m_A = Array.Empty<byte>();
		this.m_A = Array.Empty<X509ChainStatusFlags>();
		base._002Ector();
	}
}

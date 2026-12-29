using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Signatures;

public sealed class SignatureCertificate(string Subject, string Issuer, DateTimeOffset NotBefore, DateTimeOffset NotAfter, string SerialNumber, string Thumbprint) : IEquatable<SignatureCertificate>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SignatureCertificate);
		}
	}

	public string Subject
	{
		[CompilerGenerated]
		get
		{
			return this.Subject;
		}
		[CompilerGenerated]
		init
		{
			this.Subject = value;
		}
	}

	public string Issuer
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

	public DateTimeOffset NotBefore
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

	public DateTimeOffset NotAfter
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

	public string SerialNumber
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

	public string Thumbprint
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

	public SignatureCertificate(string Subject, string Issuer, DateTimeOffset NotBefore, DateTimeOffset NotAfter, string SerialNumber, string Thumbprint)
	{
		this.m_A = Subject;
		this.a = Issuer;
		this.m_A = NotBefore;
		a = NotAfter;
		B = SerialNumber;
		b = Thumbprint;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ci());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CJ());
		P_0.Append((object?)Subject);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cj());
		P_0.Append((object?)Issuer);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CK());
		P_0.Append(NotBefore.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ck());
		P_0.Append(NotAfter.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CL());
		P_0.Append((object?)SerialNumber);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cl());
		P_0.Append((object?)Thumbprint);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SignatureCertificate? left, SignatureCertificate? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SignatureCertificate? left, SignatureCertificate? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Subject)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SignatureCertificate);
	}

	[CompilerGenerated]
	public bool Equals(SignatureCertificate? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Subject, other.Subject) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
			{
				return EqualityComparer<string>.Default.Equals(b, other.b);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SignatureCertificate(SignatureCertificate original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Subject, out string Issuer, out DateTimeOffset NotBefore, out DateTimeOffset NotAfter, out string SerialNumber, out string Thumbprint)
	{
		Subject = this.Subject;
		Issuer = this.Issuer;
		NotBefore = this.NotBefore;
		NotAfter = this.NotAfter;
		SerialNumber = this.SerialNumber;
		Thumbprint = this.Thumbprint;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Signatures;

public sealed class SignatureReport(IReadOnlyList<SignatureInfo> Signatures, SignatureStatus Overall) : IEquatable<SignatureReport>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<SignatureInfo> m_A;

	[CompilerGenerated]
	private readonly SignatureStatus m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SignatureReport);
		}
	}

	public IReadOnlyList<SignatureInfo> Signatures
	{
		[CompilerGenerated]
		get
		{
			return this.Signatures;
		}
		[CompilerGenerated]
		init
		{
			this.Signatures = value;
		}
	}

	public SignatureStatus Overall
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

	public SignatureReport(IReadOnlyList<SignatureInfo> Signatures, SignatureStatus Overall)
	{
		this.m_A = Signatures;
		this.m_A = Overall;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CZ());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cz());
		P_0.Append(Signatures);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cA());
		P_0.Append(Overall.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SignatureReport? left, SignatureReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SignatureReport? left, SignatureReport? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<SignatureInfo>>.Default.GetHashCode(this.Signatures)) * -1521134295 + EqualityComparer<SignatureStatus>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SignatureReport);
	}

	[CompilerGenerated]
	public bool Equals(SignatureReport? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<SignatureInfo>>.Default.Equals(this.Signatures, other.Signatures))
			{
				return EqualityComparer<SignatureStatus>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SignatureReport(SignatureReport original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<SignatureInfo> Signatures, out SignatureStatus Overall)
	{
		Signatures = this.Signatures;
		Overall = this.Overall;
	}
}

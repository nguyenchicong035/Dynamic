using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf;

public sealed class CompressResult(long Before, long After, bool KeptOriginal, bool HadSignatures) : IEquatable<CompressResult>
{
	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly long a;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly bool a;

	[CompilerGenerated]
	private readonly PdfCompressionLevel m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CompressResult);
		}
	}

	public long Before
	{
		[CompilerGenerated]
		get
		{
			return this.Before;
		}
		[CompilerGenerated]
		init
		{
			this.Before = value;
		}
	}

	public long After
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

	public bool KeptOriginal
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

	public bool HadSignatures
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

	public PdfCompressionLevel UsedLevel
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

	public CompressResult(long Before, long After, bool KeptOriginal, bool HadSignatures)
	{
		this.m_A = Before;
		this.a = After;
		this.m_A = KeptOriginal;
		a = HadSignatures;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cl());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cM());
		P_0.Append(Before.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cm());
		P_0.Append(After.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cN());
		P_0.Append(KeptOriginal.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cn());
		P_0.Append(HadSignatures.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cO());
		P_0.Append(UsedLevel.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CompressResult? left, CompressResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CompressResult? left, CompressResult? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Before)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<PdfCompressionLevel>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CompressResult);
	}

	[CompilerGenerated]
	public bool Equals(CompressResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.Before, other.Before) && EqualityComparer<long>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(a, other.a))
			{
				return EqualityComparer<PdfCompressionLevel>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CompressResult(CompressResult original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out long Before, out long After, out bool KeptOriginal, out bool HadSignatures)
	{
		Before = this.Before;
		After = this.After;
		KeptOriginal = this.KeptOriginal;
		HadSignatures = this.HadSignatures;
	}
}

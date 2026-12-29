using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office.Pictures;

public sealed class CompressPictureOptions : IEquatable<CompressPictureOptions>
{
	[CompilerGenerated]
	private readonly PdfCompressionLevel m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CompressPictureOptions);
		}
	}

	public PdfCompressionLevel Level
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

	public string Suffix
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
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cD());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cd());
		P_0.Append(Level.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cE());
		P_0.Append((object?)Suffix);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CompressPictureOptions? left, CompressPictureOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CompressPictureOptions? left, CompressPictureOptions? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PdfCompressionLevel>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CompressPictureOptions);
	}

	[CompilerGenerated]
	public bool Equals(CompressPictureOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<PdfCompressionLevel>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CompressPictureOptions(CompressPictureOptions original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	public CompressPictureOptions()
	{
		this.m_A = PdfCompressionLevel.Medium;
		this.m_A = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ce();
		base._002Ector();
	}
}

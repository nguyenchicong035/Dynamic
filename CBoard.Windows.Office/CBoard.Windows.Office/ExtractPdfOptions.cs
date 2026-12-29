using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office;

public sealed class ExtractPdfOptions : IEquatable<ExtractPdfOptions>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly PdfPageEditor? m_A;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ExtractPdfOptions);
		}
	}

	public string Pages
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

	public string? Password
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

	public PdfPageEditor? StagedEditor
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

	public string? OutputName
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.a());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.b());
		P_0.Append((object?)Pages);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.C());
		P_0.Append((object?)Password);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.c());
		P_0.Append(StagedEditor);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.D());
		P_0.Append((object?)OutputName);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ExtractPdfOptions? left, ExtractPdfOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ExtractPdfOptions? left, ExtractPdfOptions? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<PdfPageEditor>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ExtractPdfOptions);
	}

	[CompilerGenerated]
	public bool Equals(ExtractPdfOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<PdfPageEditor>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(B, other.B);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ExtractPdfOptions(ExtractPdfOptions original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		B = original.B;
	}

	public ExtractPdfOptions()
	{
		this.m_A = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		base._002Ector();
	}
}

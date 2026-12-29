using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public sealed class MergeExcelOptions : IEquatable<MergeExcelOptions>
{
	[CompilerGenerated]
	private readonly ExcelMergeMode m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MergeExcelOptions);
		}
	}

	public ExcelMergeMode Mode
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

	public int HeaderRow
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

	public bool SourceColumn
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

	public string SourceColumnTitle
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

	public string? FileName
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FB());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.f());
		P_0.Append(Mode.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fb());
		P_0.Append(HeaderRow.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FC());
		P_0.Append(SourceColumn.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fc());
		P_0.Append((object?)SourceColumnTitle);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.G());
		P_0.Append((object?)FileName);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MergeExcelOptions? left, MergeExcelOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MergeExcelOptions? left, MergeExcelOptions? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<ExcelMergeMode>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MergeExcelOptions);
	}

	[CompilerGenerated]
	public bool Equals(MergeExcelOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<ExcelMergeMode>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MergeExcelOptions(MergeExcelOptions original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	public MergeExcelOptions()
	{
		this.m_A = 1;
		this.m_A = true;
		this.m_A = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FD();
		base._002Ector();
	}
}

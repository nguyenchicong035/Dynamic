using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public sealed class ExcelMergePreview(IReadOnlyList<ExcelPreviewFile> Files, IReadOnlyList<string> SheetNames, IReadOnlyList<string> Headers, IReadOnlyList<SpreadsheetCell[]> Rows, long TotalRows, IReadOnlyList<ExcelMissingColumn> MissingColumns) : IEquatable<ExcelMergePreview>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<ExcelPreviewFile> m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> a;

	[CompilerGenerated]
	private readonly IReadOnlyList<SpreadsheetCell[]> m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<ExcelMissingColumn> m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ExcelMergePreview);
		}
	}

	public IReadOnlyList<ExcelPreviewFile> Files
	{
		[CompilerGenerated]
		get
		{
			return this.Files;
		}
		[CompilerGenerated]
		init
		{
			this.Files = value;
		}
	}

	public IReadOnlyList<string> SheetNames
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

	public IReadOnlyList<string> Headers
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

	public IReadOnlyList<SpreadsheetCell[]> Rows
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

	public long TotalRows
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

	public IReadOnlyList<ExcelMissingColumn> MissingColumns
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

	public ExcelMergePreview(IReadOnlyList<ExcelPreviewFile> Files, IReadOnlyList<string> SheetNames, IReadOnlyList<string> Headers, IReadOnlyList<SpreadsheetCell[]> Rows, long TotalRows, IReadOnlyList<ExcelMissingColumn> MissingColumns)
	{
		this.m_A = Files;
		this.m_A = SheetNames;
		a = Headers;
		this.m_A = Rows;
		this.m_A = TotalRows;
		this.m_A = MissingColumns;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FO());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fo());
		P_0.Append(Files);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FP());
		P_0.Append(SheetNames);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fp());
		P_0.Append(Headers);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FQ());
		P_0.Append(Rows);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fq());
		P_0.Append(TotalRows.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FR());
		P_0.Append(MissingColumns);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ExcelMergePreview? left, ExcelMergePreview? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ExcelMergePreview? left, ExcelMergePreview? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<ExcelPreviewFile>>.Default.GetHashCode(this.Files)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<IReadOnlyList<SpreadsheetCell[]>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<ExcelMissingColumn>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ExcelMergePreview);
	}

	[CompilerGenerated]
	public bool Equals(ExcelMergePreview? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<ExcelPreviewFile>>.Default.Equals(this.Files, other.Files) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(a, other.a) && EqualityComparer<IReadOnlyList<SpreadsheetCell[]>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyList<ExcelMissingColumn>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ExcelMergePreview(ExcelMergePreview original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<ExcelPreviewFile> Files, out IReadOnlyList<string> SheetNames, out IReadOnlyList<string> Headers, out IReadOnlyList<SpreadsheetCell[]> Rows, out long TotalRows, out IReadOnlyList<ExcelMissingColumn> MissingColumns)
	{
		Files = this.Files;
		SheetNames = this.SheetNames;
		Headers = this.Headers;
		Rows = this.Rows;
		TotalRows = this.TotalRows;
		MissingColumns = this.MissingColumns;
	}
}

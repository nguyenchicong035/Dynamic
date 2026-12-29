using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public sealed class ExcelPreviewFile(string Path, int Sheets, string? Encoding) : IEquatable<ExcelPreviewFile>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ExcelPreviewFile);
		}
	}

	public string Path
	{
		[CompilerGenerated]
		get
		{
			return this.Path;
		}
		[CompilerGenerated]
		init
		{
			this.Path = value;
		}
	}

	public int Sheets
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

	public string? Encoding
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

	public ExcelPreviewFile(string Path, int Sheets, string? Encoding)
	{
		this.m_A = Path;
		this.m_A = Sheets;
		a = Encoding;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fk());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FL());
		P_0.Append((object?)Path);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fl());
		P_0.Append(Sheets.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FM());
		P_0.Append((object?)Encoding);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ExcelPreviewFile? left, ExcelPreviewFile? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ExcelPreviewFile? left, ExcelPreviewFile? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ExcelPreviewFile);
	}

	[CompilerGenerated]
	public bool Equals(ExcelPreviewFile? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Path, other.Path) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ExcelPreviewFile(ExcelPreviewFile original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Path, out int Sheets, out string? Encoding)
	{
		Path = this.Path;
		Sheets = this.Sheets;
		Encoding = this.Encoding;
	}
}

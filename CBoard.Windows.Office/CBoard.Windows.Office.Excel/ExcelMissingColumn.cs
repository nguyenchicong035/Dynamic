using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public sealed class ExcelMissingColumn(string File, string Column) : IEquatable<ExcelMissingColumn>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ExcelMissingColumn);
		}
	}

	public string File
	{
		[CompilerGenerated]
		get
		{
			return this.File;
		}
		[CompilerGenerated]
		init
		{
			this.File = value;
		}
	}

	public string Column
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

	public ExcelMissingColumn(string File, string Column)
	{
		this.m_A = File;
		a = Column;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fm());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FN());
		P_0.Append((object?)File);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fn());
		P_0.Append((object?)Column);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ExcelMissingColumn? left, ExcelMissingColumn? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ExcelMissingColumn? left, ExcelMissingColumn? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.File)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ExcelMissingColumn);
	}

	[CompilerGenerated]
	public bool Equals(ExcelMissingColumn? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.File, other.File))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ExcelMissingColumn(ExcelMissingColumn original)
	{
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string File, out string Column)
	{
		File = this.File;
		Column = this.Column;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public readonly struct SpreadsheetCell : IEquatable<SpreadsheetCell>
{
	[CompilerGenerated]
	private readonly object? m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	public object? Value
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

	public string? NumberFormat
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

	public SpreadsheetCell(object? Value, string? NumberFormat = null)
	{
		this.m_A = Value;
		this.m_A = NumberFormat;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fC());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fc());
		P_0.Append(Value);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fD());
		P_0.Append((object?)NumberFormat);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpreadsheetCell left, SpreadsheetCell right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SpreadsheetCell left, SpreadsheetCell right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<object>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is SpreadsheetCell)
		{
			return Equals((SpreadsheetCell)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(SpreadsheetCell other)
	{
		if (EqualityComparer<object>.Default.Equals(this.m_A, other.m_A))
		{
			return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out object? Value, out string? NumberFormat)
	{
		Value = this.Value;
		NumberFormat = this.NumberFormat;
	}
}

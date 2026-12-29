using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public sealed class CsvDialect(Encoding Encoding, char Delimiter) : IEquatable<CsvDialect>
{
	[CompilerGenerated]
	private readonly Encoding m_A;

	[CompilerGenerated]
	private readonly char m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CsvDialect);
		}
	}

	public Encoding Encoding
	{
		[CompilerGenerated]
		get
		{
			return this.Encoding;
		}
		[CompilerGenerated]
		init
		{
			this.Encoding = value;
		}
	}

	public char Delimiter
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

	public CsvDialect(Encoding Encoding, char Delimiter)
	{
		this.m_A = Encoding;
		this.m_A = Delimiter;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eV());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ev());
		P_0.Append(Encoding);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eW());
		P_0.Append(Delimiter.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CsvDialect? left, CsvDialect? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CsvDialect? left, CsvDialect? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<System.Text.Encoding>.Default.GetHashCode(this.Encoding)) * -1521134295 + EqualityComparer<char>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CsvDialect);
	}

	[CompilerGenerated]
	public bool Equals(CsvDialect? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<System.Text.Encoding>.Default.Equals(this.Encoding, other.Encoding))
			{
				return EqualityComparer<char>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CsvDialect(CsvDialect original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out Encoding Encoding, out char Delimiter)
	{
		Encoding = this.Encoding;
		Delimiter = this.Delimiter;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Engines;

public sealed class PdfConvertOptions : IEquatable<PdfConvertOptions>
{
	[CompilerGenerated]
	private readonly ExcelScope m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly PowerPointLayout m_A;

	[CompilerGenerated]
	private readonly TimeSpan m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PdfConvertOptions);
		}
	}

	public ExcelScope ExcelScope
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

	public bool FitAllColumnsOnOnePage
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

	public PowerPointLayout PowerPointLayout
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

	public TimeSpan Timeout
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
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fE());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fe());
		P_0.Append(ExcelScope.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fF());
		P_0.Append(FitAllColumnsOnOnePage.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ff());
		P_0.Append(PowerPointLayout.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fG());
		P_0.Append(Timeout.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PdfConvertOptions? left, PdfConvertOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PdfConvertOptions? left, PdfConvertOptions? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<ExcelScope>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PowerPointLayout>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PdfConvertOptions);
	}

	[CompilerGenerated]
	public bool Equals(PdfConvertOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<ExcelScope>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<PowerPointLayout>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PdfConvertOptions(PdfConvertOptions original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	public PdfConvertOptions()
	{
		this.m_A = TimeSpan.FromSeconds(120L);
		base._002Ector();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf;

public readonly struct PdfTextRect : IEquatable<PdfTextRect>
{
	[CompilerGenerated]
	private readonly double m_A;

	[CompilerGenerated]
	private readonly double a;

	[CompilerGenerated]
	private readonly double B;

	[CompilerGenerated]
	private readonly double b;

	public double X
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

	public double Y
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

	public double Width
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

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
		}
	}

	public PdfTextRect(double X, double Y, double Width, double Height)
	{
		this.m_A = X;
		a = Y;
		B = Width;
		b = Height;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dj());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DK());
		P_0.Append(X.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dk());
		P_0.Append(Y.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Da());
		P_0.Append(Width.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cZ());
		P_0.Append(Height.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PdfTextRect left, PdfTextRect right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PdfTextRect left, PdfTextRect right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<double>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(b);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is PdfTextRect)
		{
			return Equals((PdfTextRect)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(PdfTextRect other)
	{
		if (EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(a, other.a) && EqualityComparer<double>.Default.Equals(B, other.B))
		{
			return EqualityComparer<double>.Default.Equals(b, other.b);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out double X, out double Y, out double Width, out double Height)
	{
		X = this.X;
		Y = this.Y;
		Width = this.Width;
		Height = this.Height;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf;

public readonly struct SizeF : IEquatable<SizeF>
{
	[CompilerGenerated]
	private readonly float m_A;

	[CompilerGenerated]
	private readonly float a;

	public float Width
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

	public float Height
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

	public SizeF(float Width, float Height)
	{
		this.m_A = Width;
		a = Height;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cY());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cy());
		P_0.Append(Width.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cZ());
		P_0.Append(Height.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SizeF left, SizeF right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SizeF left, SizeF right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is SizeF)
		{
			return Equals((SizeF)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(SizeF other)
	{
		if (EqualityComparer<float>.Default.Equals(this.m_A, other.m_A))
		{
			return EqualityComparer<float>.Default.Equals(a, other.a);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out float Width, out float Height)
	{
		Width = this.Width;
		Height = this.Height;
	}
}

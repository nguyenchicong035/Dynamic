using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf;

public sealed class RenderedPage(byte[] Bgra, int Width, int Height, int Stride) : IEquatable<RenderedPage>
{
	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly int B;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RenderedPage);
		}
	}

	public byte[] Bgra
	{
		[CompilerGenerated]
		get
		{
			return this.Bgra;
		}
		[CompilerGenerated]
		init
		{
			this.Bgra = value;
		}
	}

	public int Width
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

	public int Height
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

	public int Stride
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

	public RenderedPage(byte[] Bgra, int Width, int Height, int Stride)
	{
		this.m_A = Bgra;
		this.m_A = Width;
		a = Height;
		B = Stride;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cz());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DA());
		P_0.Append(Bgra);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Da());
		P_0.Append(Width.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cZ());
		P_0.Append(Height.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DB());
		P_0.Append(Stride.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RenderedPage? left, RenderedPage? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RenderedPage? left, RenderedPage? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Bgra)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(B);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RenderedPage);
	}

	[CompilerGenerated]
	public bool Equals(RenderedPage? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(this.Bgra, other.Bgra) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a))
			{
				return EqualityComparer<int>.Default.Equals(B, other.B);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RenderedPage(RenderedPage original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
	}

	[CompilerGenerated]
	public void Deconstruct(out byte[] Bgra, out int Width, out int Height, out int Stride)
	{
		Bgra = this.Bgra;
		Width = this.Width;
		Height = this.Height;
		Stride = this.Stride;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf;

public sealed class PdfTextSelection(int Start, int Count, string Text, IReadOnlyList<PdfTextRect> Rects) : IEquatable<PdfTextSelection>
{
	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<PdfTextRect> m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PdfTextSelection);
		}
	}

	public int Start
	{
		[CompilerGenerated]
		get
		{
			return this.Start;
		}
		[CompilerGenerated]
		init
		{
			this.Start = value;
		}
	}

	public int Count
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

	public string Text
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

	public IReadOnlyList<PdfTextRect> Rects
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

	public PdfTextSelection(int Start, int Count, string Text, IReadOnlyList<PdfTextRect> Rects)
	{
		this.m_A = Start;
		a = Count;
		this.m_A = Text;
		this.m_A = Rects;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DN());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dn());
		P_0.Append(Start.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DM());
		P_0.Append(Count.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DO());
		P_0.Append((object?)Text);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dm());
		P_0.Append(Rects);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PdfTextSelection? left, PdfTextSelection? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PdfTextSelection? left, PdfTextSelection? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Start)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<PdfTextRect>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PdfTextSelection);
	}

	[CompilerGenerated]
	public bool Equals(PdfTextSelection? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Start, other.Start) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyList<PdfTextRect>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PdfTextSelection(PdfTextSelection original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Start, out int Count, out string Text, out IReadOnlyList<PdfTextRect> Rects)
	{
		Start = this.Start;
		Count = this.Count;
		Text = this.Text;
		Rects = this.Rects;
	}
}

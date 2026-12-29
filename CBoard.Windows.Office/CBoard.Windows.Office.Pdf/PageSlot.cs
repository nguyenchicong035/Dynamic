using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Pdf.Annotations;

namespace CBoard.Windows.Office.Pdf;

public sealed class PageSlot(string? Source, int SourceIndex, int Rotation, SizeF Size) : IEquatable<PageSlot>
{
	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly SizeF m_A;

	[CompilerGenerated]
	private readonly int B;

	[CompilerGenerated]
	private readonly PointF m_A;

	[CompilerGenerated]
	private readonly SizeF a;

	[CompilerGenerated]
	private readonly IReadOnlyList<PdfMark> m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<PdfMark> a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PageSlot);
		}
	}

	public string? Source
	{
		[CompilerGenerated]
		get
		{
			return this.Source;
		}
		[CompilerGenerated]
		init
		{
			this.Source = value;
		}
	}

	public int SourceIndex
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

	public int Rotation
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public SizeF Size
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

	public int OriginalRotation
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

	public PointF Origin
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

	public SizeF ViewBox
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public IReadOnlyList<PdfMark> Marks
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

	internal IReadOnlyList<PdfMark> OriginalMarks
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = readOnlyList;
		}
	}

	public PageSlot(string? Source, int SourceIndex, int Rotation, SizeF Size)
	{
		this.m_A = Source;
		this.m_A = SourceIndex;
		this.a = Rotation;
		this.m_A = Size;
		this.a = Size;
		this.m_A = Array.Empty<PdfMark>();
		a = Array.Empty<PdfMark>();
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dp());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DQ());
		P_0.Append((object?)Source);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dq());
		P_0.Append(SourceIndex.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DR());
		P_0.Append(Rotation.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dr());
		P_0.Append(Size.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DS());
		P_0.Append(OriginalRotation.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ds());
		P_0.Append(Origin.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DT());
		P_0.Append(ViewBox.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dt());
		P_0.Append(Marks);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PageSlot? left, PageSlot? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PageSlot? left, PageSlot? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<SizeF>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<PointF>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<SizeF>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<IReadOnlyList<PdfMark>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<PdfMark>>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PageSlot);
	}

	[CompilerGenerated]
	public bool Equals(PageSlot? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Source, other.Source) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.a, other.a) && EqualityComparer<SizeF>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(B, other.B) && EqualityComparer<PointF>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<SizeF>.Default.Equals(this.a, other.a) && EqualityComparer<IReadOnlyList<PdfMark>>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyList<PdfMark>>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PageSlot(PageSlot original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		B = original.B;
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string? Source, out int SourceIndex, out int Rotation, out SizeF Size)
	{
		Source = this.Source;
		SourceIndex = this.SourceIndex;
		Rotation = this.Rotation;
		Size = this.Size;
	}
}

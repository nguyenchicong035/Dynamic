using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf.Annotations;

public sealed record LineMark : PdfMark
{
	public PointF Start
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public PointF End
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

	public bool ArrowEnd
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
		[CompilerGenerated]
		init
		{
			A = value;
		}
	}

	[CompilerGenerated]
	private readonly PointF A;

	[CompilerGenerated]
	private readonly PointF a;

	[CompilerGenerated]
	private readonly bool A;

	public LineMark(PointF Start, PointF End, Color Color, double Width = 2.0, double Opacity = 1.0, bool ArrowEnd = false)
	{
		this.A = Start;
		a = End;
		A = ArrowEnd;
		base._002Ector(Color, Width, Opacity);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hd());
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		if (base.PrintMembers(builder))
		{
			builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ai());
		}
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dn());
		builder.Append(Start.ToString());
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gU());
		builder.Append(End.ToString());
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hE());
		builder.Append(ArrowEnd.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out PointF Start, out PointF End, out Color Color, out double Width, out double Opacity, out bool ArrowEnd)
	{
		Start = this.Start;
		End = this.End;
		Color = base.Color;
		Width = base.Width;
		Opacity = base.Opacity;
		ArrowEnd = this.ArrowEnd;
	}
}

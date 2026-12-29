using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf.Annotations;

public sealed record EllipseMark : PdfMark
{
	public RectF Rect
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
	private readonly RectF A;

	public EllipseMark(RectF Rect, Color Color, double Width = 2.0, double Opacity = 1.0)
	{
		A = Rect;
		base._002Ector(Color, Width, Opacity);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hD());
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
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hc());
		builder.Append(Rect.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out RectF Rect, out Color Color, out double Width, out double Opacity)
	{
		Rect = this.Rect;
		Color = base.Color;
		Width = base.Width;
		Opacity = base.Opacity;
	}
}

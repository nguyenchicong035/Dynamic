using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf.Annotations;

public sealed record TextMark : PdfMark
{
	public RectF Rect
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

	public string Text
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

	public double FontSize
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly double A;

	public TextMark(RectF Rect, string Text, double FontSize, Color Color)
	{
		this.A = Rect;
		this.A = Text;
		A = FontSize;
		base._002Ector(Color, 0.0, 1.0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.he());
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
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DO());
		builder.Append((object?)Text);
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hF());
		builder.Append(FontSize.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out RectF Rect, out string Text, out double FontSize, out Color Color)
	{
		Rect = this.Rect;
		Text = this.Text;
		FontSize = this.FontSize;
		Color = base.Color;
	}
}

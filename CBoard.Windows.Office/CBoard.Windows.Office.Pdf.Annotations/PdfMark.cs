using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf.Annotations;

public abstract record PdfMark
{
	public Color Color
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

	public double Width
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

	public double Opacity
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

	public string Nm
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
	private readonly Color A;

	[CompilerGenerated]
	private readonly double A;

	[CompilerGenerated]
	private readonly double a;

	[CompilerGenerated]
	private readonly string A;

	protected PdfMark(Color Color, double Width, double Opacity)
	{
		this.A = Color;
		this.A = Width;
		a = Opacity;
		A = Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L());
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EH());
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Eh());
		builder.Append(Color.ToString());
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Da());
		builder.Append(Width.ToString());
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EI());
		builder.Append(Opacity.ToString());
		builder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ei());
		builder.Append((object?)Nm);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out Color Color, out double Width, out double Opacity)
	{
		Color = this.Color;
		Width = this.Width;
		Opacity = this.Opacity;
	}
}

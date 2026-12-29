using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pictures;

public sealed class PicturesToPdfOptions : IEquatable<PicturesToPdfOptions>
{
	[CompilerGenerated]
	private readonly PicturePageSize m_A;

	[CompilerGenerated]
	private readonly PictureOrientation m_A;

	[CompilerGenerated]
	private readonly PictureMargin m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<int>? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PicturesToPdfOptions);
		}
	}

	public PicturePageSize PageSize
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

	public PictureOrientation Orientation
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

	public PictureMargin Margin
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

	public IReadOnlyList<int>? Rotations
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
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cI());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ci());
		P_0.Append(PageSize.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cJ());
		P_0.Append(Orientation.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cj());
		P_0.Append(Margin.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cK());
		P_0.Append(Rotations);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PicturesToPdfOptions? left, PicturesToPdfOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PicturesToPdfOptions? left, PicturesToPdfOptions? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PicturePageSize>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PictureOrientation>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PictureMargin>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<int>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PicturesToPdfOptions);
	}

	[CompilerGenerated]
	public bool Equals(PicturesToPdfOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<PicturePageSize>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<PictureOrientation>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<PictureMargin>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyList<int>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PicturesToPdfOptions(PicturesToPdfOptions original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	public PicturesToPdfOptions()
	{
		this.m_A = PictureOrientation.Auto;
		this.m_A = PictureMargin.Small;
		base._002Ector();
	}
}

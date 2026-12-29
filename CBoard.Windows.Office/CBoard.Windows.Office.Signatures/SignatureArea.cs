using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office.Signatures;

public sealed class SignatureArea(int Page, PdfTextRect Rect) : IEquatable<SignatureArea>
{
	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly PdfTextRect m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SignatureArea);
		}
	}

	public int Page
	{
		[CompilerGenerated]
		get
		{
			return this.Page;
		}
		[CompilerGenerated]
		init
		{
			this.Page = value;
		}
	}

	public PdfTextRect Rect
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

	public SignatureArea(int Page, PdfTextRect Rect)
	{
		this.m_A = Page;
		this.m_A = Rect;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cx());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CY());
		P_0.Append(Page.ToString());
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cy());
		P_0.Append(Rect.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SignatureArea? left, SignatureArea? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SignatureArea? left, SignatureArea? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Page)) * -1521134295 + EqualityComparer<PdfTextRect>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SignatureArea);
	}

	[CompilerGenerated]
	public bool Equals(SignatureArea? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Page, other.Page))
			{
				return EqualityComparer<PdfTextRect>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SignatureArea(SignatureArea original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Page, out PdfTextRect Rect)
	{
		Page = this.Page;
		Rect = this.Rect;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pictures;

public sealed class ConvertPictureOptions : IEquatable<ConvertPictureOptions>
{
	[CompilerGenerated]
	private readonly PictureFormat m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ConvertPictureOptions);
		}
	}

	public PictureFormat Format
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
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cC());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cc());
		P_0.Append(Format.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ConvertPictureOptions? left, ConvertPictureOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ConvertPictureOptions? left, ConvertPictureOptions? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PictureFormat>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ConvertPictureOptions);
	}

	[CompilerGenerated]
	public bool Equals(ConvertPictureOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<PictureFormat>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ConvertPictureOptions(ConvertPictureOptions original)
	{
		this.m_A = original.m_A;
	}

	public ConvertPictureOptions()
	{
		this.m_A = PictureFormat.Jpg;
		base._002Ector();
	}
}

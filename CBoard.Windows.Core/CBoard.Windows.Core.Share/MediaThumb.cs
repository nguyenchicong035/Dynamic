using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class MediaThumb(byte[] Image, int? Seconds) : IEquatable<MediaThumb>
{
	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly int? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MediaThumb);
		}
	}

	public byte[] Image
	{
		[CompilerGenerated]
		get
		{
			return this.Image;
		}
		[CompilerGenerated]
		init
		{
			this.Image = value;
		}
	}

	public int? Seconds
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

	public MediaThumb(byte[] Image, int? Seconds)
	{
		this.m_A = Image;
		this.m_A = Seconds;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BR());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Br());
		P_0.Append(Image);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BS());
		P_0.Append(Seconds.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MediaThumb? left, MediaThumb? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MediaThumb? left, MediaThumb? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Image)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MediaThumb);
	}

	[CompilerGenerated]
	public bool Equals(MediaThumb? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(this.Image, other.Image))
			{
				return EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MediaThumb(MediaThumb original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out byte[] Image, out int? Seconds)
	{
		Image = this.Image;
		Seconds = this.Seconds;
	}
}

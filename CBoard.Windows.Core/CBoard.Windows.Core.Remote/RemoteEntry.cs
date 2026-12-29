using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public sealed class RemoteEntry(string Name, bool Dir, long Size, long Modified, int? Count) : IEquatable<RemoteEntry>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly long a;

	[CompilerGenerated]
	private readonly int? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RemoteEntry);
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return this.Name;
		}
		[CompilerGenerated]
		init
		{
			this.Name = value;
		}
	}

	public bool Dir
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

	public long Size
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

	public long Modified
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

	public int? Count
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

	public RemoteEntry(string Name, bool Dir, long Size, long Modified, int? Count)
	{
		this.m_A = Name;
		this.m_A = Dir;
		this.m_A = Size;
		a = Modified;
		this.m_A = Count;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ds());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dT());
		P_0.Append((object?)Name);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dt());
		P_0.Append(Dir.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DF());
		P_0.Append(Size.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dU());
		P_0.Append(Modified.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.du());
		P_0.Append(Count.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RemoteEntry? left, RemoteEntry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RemoteEntry? left, RemoteEntry? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RemoteEntry);
	}

	[CompilerGenerated]
	public bool Equals(RemoteEntry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(a, other.a))
			{
				return EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RemoteEntry(RemoteEntry original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Name, out bool Dir, out long Size, out long Modified, out int? Count)
	{
		Name = this.Name;
		Dir = this.Dir;
		Size = this.Size;
		Modified = this.Modified;
		Count = this.Count;
	}
}

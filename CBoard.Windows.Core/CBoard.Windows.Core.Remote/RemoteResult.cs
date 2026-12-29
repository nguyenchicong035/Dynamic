using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public readonly struct RemoteResult<T> : IEquatable<RemoteResult<T>>
{
	[CompilerGenerated]
	private readonly T? m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	public T? Value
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

	public string? Error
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

	public RemoteResult(T? Value, string? Error)
	{
		this.A = Value;
		this.A = Error;
	}

	public static RemoteResult<T> Fail(string error)
	{
		return new RemoteResult<T>(default(T), error);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dy());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dZ());
		P_0.Append(Value);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dm());
		P_0.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RemoteResult<T> left, RemoteResult<T> right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RemoteResult<T> left, RemoteResult<T> right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<T>.Default.GetHashCode(this.A) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.A);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is RemoteResult<T>)
		{
			return Equals((RemoteResult<T>)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RemoteResult<T> other)
	{
		if (EqualityComparer<T>.Default.Equals(this.A, other.A))
		{
			return EqualityComparer<string>.Default.Equals(this.A, other.A);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out T? Value, out string? Error)
	{
		Value = this.Value;
		Error = this.Error;
	}
}

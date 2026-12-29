using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public sealed class RemoteFolder(string FullPath, string Name, long Bytes, int Files) : IEquatable<RemoteFolder>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RemoteFolder);
		}
	}

	public string FullPath
	{
		[CompilerGenerated]
		get
		{
			return this.FullPath;
		}
		[CompilerGenerated]
		init
		{
			this.FullPath = value;
		}
	}

	public string Name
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

	public long Bytes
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

	public int Files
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

	public RemoteFolder(string FullPath, string Name, long Bytes, int Files)
	{
		this.m_A = FullPath;
		a = Name;
		this.m_A = Bytes;
		this.m_A = Files;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dX());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dx());
		P_0.Append((object?)FullPath);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		P_0.Append((object?)Name);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dY());
		P_0.Append(Bytes.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dh());
		P_0.Append(Files.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RemoteFolder? left, RemoteFolder? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RemoteFolder? left, RemoteFolder? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.FullPath)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RemoteFolder);
	}

	[CompilerGenerated]
	public bool Equals(RemoteFolder? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.FullPath, other.FullPath) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<int>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RemoteFolder(RemoteFolder original)
	{
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string FullPath, out string Name, out long Bytes, out int Files)
	{
		FullPath = this.FullPath;
		Name = this.Name;
		Bytes = this.Bytes;
		Files = this.Files;
	}
}

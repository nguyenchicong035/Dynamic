using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public sealed class RemoteListing(IReadOnlyList<RemoteEntry> Items, int Total, string? Next) : IEquatable<RemoteListing>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<RemoteEntry> m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RemoteListing);
		}
	}

	public IReadOnlyList<RemoteEntry> Items
	{
		[CompilerGenerated]
		get
		{
			return this.Items;
		}
		[CompilerGenerated]
		init
		{
			this.Items = value;
		}
	}

	public int Total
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

	public string? Next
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

	public RemoteListing(IReadOnlyList<RemoteEntry> Items, int Total, string? Next)
	{
		this.m_A = Items;
		this.m_A = Total;
		this.m_A = Next;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dV());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dv());
		P_0.Append(Items);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dW());
		P_0.Append(Total.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dw());
		P_0.Append((object?)Next);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RemoteListing? left, RemoteListing? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RemoteListing? left, RemoteListing? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<RemoteEntry>>.Default.GetHashCode(this.Items)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RemoteListing);
	}

	[CompilerGenerated]
	public bool Equals(RemoteListing? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<RemoteEntry>>.Default.Equals(this.Items, other.Items) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RemoteListing(RemoteListing original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<RemoteEntry> Items, out int Total, out string? Next)
	{
		Items = this.Items;
		Total = this.Total;
		Next = this.Next;
	}
}

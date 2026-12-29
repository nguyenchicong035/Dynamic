using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class FriendGarden(int Stage, GardenPace Today) : IEquatable<FriendGarden>
{
	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly GardenPace m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(FriendGarden);
		}
	}

	public int Stage
	{
		[CompilerGenerated]
		get
		{
			return this.Stage;
		}
		[CompilerGenerated]
		init
		{
			this.Stage = value;
		}
	}

	public GardenPace Today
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

	public FriendGarden(int Stage, GardenPace Today)
	{
		this.m_A = Stage;
		this.m_A = Today;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CV());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cv());
		P_0.Append(Stage.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ct());
		P_0.Append(Today.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FriendGarden? left, FriendGarden? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FriendGarden? left, FriendGarden? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Stage)) * -1521134295 + EqualityComparer<GardenPace>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FriendGarden);
	}

	[CompilerGenerated]
	public bool Equals(FriendGarden? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Stage, other.Stage))
			{
				return EqualityComparer<GardenPace>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private FriendGarden(FriendGarden original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Stage, out GardenPace Today)
	{
		Stage = this.Stage;
		Today = this.Today;
	}
}

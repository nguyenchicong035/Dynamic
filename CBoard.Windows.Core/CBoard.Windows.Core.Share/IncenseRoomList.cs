using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class IncenseRoomList(IReadOnlyList<IncenseRoomRow> Rooms, DateTimeOffset Now, TimeSpan Burn) : IEquatable<IncenseRoomList>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<IncenseRoomRow> m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly TimeSpan m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(IncenseRoomList);
		}
	}

	public IReadOnlyList<IncenseRoomRow> Rooms
	{
		[CompilerGenerated]
		get
		{
			return this.Rooms;
		}
		[CompilerGenerated]
		init
		{
			this.Rooms = value;
		}
	}

	public DateTimeOffset Now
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

	public TimeSpan Burn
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

	public IncenseRoomList(IReadOnlyList<IncenseRoomRow> Rooms, DateTimeOffset Now, TimeSpan Burn)
	{
		this.m_A = Rooms;
		this.m_A = Now;
		this.m_A = Burn;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CZ());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cz());
		P_0.Append(Rooms);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cA());
		P_0.Append(Now.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ca());
		P_0.Append(Burn.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(IncenseRoomList? left, IncenseRoomList? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IncenseRoomList? left, IncenseRoomList? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<IncenseRoomRow>>.Default.GetHashCode(this.Rooms)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IncenseRoomList);
	}

	[CompilerGenerated]
	public bool Equals(IncenseRoomList? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<IncenseRoomRow>>.Default.Equals(this.Rooms, other.Rooms) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IncenseRoomList(IncenseRoomList original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<IncenseRoomRow> Rooms, out DateTimeOffset Now, out TimeSpan Burn)
	{
		Rooms = this.Rooms;
		Now = this.Now;
		Burn = this.Burn;
	}
}

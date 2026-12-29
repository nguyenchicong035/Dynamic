using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class IncenseRoomRow(string Code, string Name, bool Admin, int People, int Burning, DateTimeOffset? MineLitAt) : IEquatable<IncenseRoomRow>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(IncenseRoomRow);
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return this.Code;
		}
		[CompilerGenerated]
		init
		{
			this.Code = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public bool Admin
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

	public int People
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

	public int Burning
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

	public DateTimeOffset? MineLitAt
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

	public IncenseRoomRow(string Code, string Name, bool Admin, int People, int Burning, DateTimeOffset? MineLitAt)
	{
		this.m_A = Code;
		this.a = Name;
		this.m_A = Admin;
		this.m_A = People;
		a = Burning;
		this.m_A = MineLitAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CW());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
		P_0.Append((object?)Code);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
		P_0.Append((object?)Name);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CX());
		P_0.Append(Admin.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cx());
		P_0.Append(People.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CY());
		P_0.Append(Burning.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cy());
		P_0.Append(MineLitAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(IncenseRoomRow? left, IncenseRoomRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IncenseRoomRow? left, IncenseRoomRow? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IncenseRoomRow);
	}

	[CompilerGenerated]
	public bool Equals(IncenseRoomRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Code, other.Code) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a))
			{
				return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IncenseRoomRow(IncenseRoomRow original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Code, out string Name, out bool Admin, out int People, out int Burning, out DateTimeOffset? MineLitAt)
	{
		Code = this.Code;
		Name = this.Name;
		Admin = this.Admin;
		People = this.People;
		Burning = this.Burning;
		MineLitAt = this.MineLitAt;
	}
}

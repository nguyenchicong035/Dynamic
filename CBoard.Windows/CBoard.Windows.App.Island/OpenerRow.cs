using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace CBoard.Windows.App.Island;

public sealed class OpenerRow(string Uid, string Name, string? Initial, string? Avatar, string When, string Spoken) : IEquatable<OpenerRow>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private readonly string c;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(OpenerRow);
		}
	}

	public string Uid
	{
		[CompilerGenerated]
		get
		{
			return this.Uid;
		}
		[CompilerGenerated]
		init
		{
			this.Uid = value;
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

	public string? Initial
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = value;
		}
	}

	public string? Avatar
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
		}
	}

	public string When
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		init
		{
			C = value;
		}
	}

	public string Spoken
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
		[CompilerGenerated]
		init
		{
			c = value;
		}
	}

	public OpenerRow(string Uid, string Name, string? Initial, string? Avatar, string When, string Spoken)
	{
		this.m_A = Uid;
		a = Name;
		B = Initial;
		b = Avatar;
		C = When;
		c = Spoken;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahu());
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahV());
		P_0.Append((object?)Uid);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
		P_0.Append((object?)Name);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahJ());
		P_0.Append((object?)Initial);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
		P_0.Append((object?)Avatar);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahj());
		P_0.Append((object?)When);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aho());
		P_0.Append((object?)Spoken);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(OpenerRow? left, OpenerRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(OpenerRow? left, OpenerRow? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Uid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as OpenerRow);
	}

	[CompilerGenerated]
	public bool Equals(OpenerRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Uid, other.Uid) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C))
			{
				return EqualityComparer<string>.Default.Equals(c, other.c);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private OpenerRow(OpenerRow original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
		C = original.C;
		c = original.c;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string Name, out string? Initial, out string? Avatar, out string When, out string Spoken)
	{
		Uid = this.Uid;
		Name = this.Name;
		Initial = this.Initial;
		Avatar = this.Avatar;
		When = this.When;
		Spoken = this.Spoken;
	}
}

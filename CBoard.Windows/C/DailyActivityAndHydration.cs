using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;

namespace C;

internal sealed class N
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<m, int> A;

		internal int A(m P_0)
		{
			return P_0.Ml;
		}
	}

	[CompilerGenerated]
	private DateOnly m_A;

	[CompilerGenerated]
	private List<m> m_A = new List<m>();

	[CompilerGenerated]
	private int m_A;

	[CompilerGenerated]
	private int a;

	[CompilerGenerated]
	private DateTimeOffset? m_A;

	public DateOnly Day
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = dateOnly;
		}
	}

	public List<m> Cups
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = list;
		}
	}

	public int ActiveSeconds
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = num;
		}
	}

	public int MyActiveSeconds
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		set
		{
			a = num;
		}
	}

	public DateTimeOffset? FirstActive
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = dateTimeOffset;
		}
	}

	public int Ml => Cups.Sum((m P_0) => P_0.Ml);
}
internal sealed class n
{
	[CompilerGenerated]
	private bool m_A = true;

	[CompilerGenerated]
	private bool a = true;

	[CompilerGenerated]
	private int m_A = 2000;

	[CompilerGenerated]
	private int a = 250;

	[CompilerGenerated]
	private int B = 4;

	[CompilerGenerated]
	private int? m_A;

	[CompilerGenerated]
	private bool B = true;

	[CompilerGenerated]
	private string m_A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx();

	public bool Enabled
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = flag;
		}
	}

	public bool Reminders
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		set
		{
			this.a = flag;
		}
	}

	public int GoalMl
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = num;
		}
	}

	public int CupMl
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		set
		{
			a = num;
		}
	}

	public int DayStartHour
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
		[CompilerGenerated]
		set
		{
			this.B = num;
		}
	}

	public int? WeightKg
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = num;
		}
	}

	public bool ShareWithFriends
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		set
		{
			B = flag;
		}
	}

	public string Ground
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = text;
		}
	}

	public n A()
	{
		return (n)MemberwiseClone();
	}
}

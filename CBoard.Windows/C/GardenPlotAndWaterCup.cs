using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Garden;

namespace C;

internal sealed class M
{
	[CompilerGenerated]
	private PlotState A;

	[CompilerGenerated]
	private int A;

	[CompilerGenerated]
	private int a;

	[CompilerGenerated]
	private DateOnly? A;

	[CompilerGenerated]
	private DateOnly? a;

	[CompilerGenerated]
	private string A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck();

	public PlotState State
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = plotState;
		}
	}

	public int Stage
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = num;
		}
	}

	public int Wilt
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		set
		{
			this.a = num;
		}
	}

	public DateOnly? PlantedOn
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = dateOnly;
		}
	}

	public DateOnly? EndedOn
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		set
		{
			a = dateOnly;
		}
	}

	public string Species
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
		[CompilerGenerated]
		set
		{
			A = text;
		}
	}
}
internal sealed class m
{
	[CompilerGenerated]
	private string m_A = A();

	[CompilerGenerated]
	private DateTimeOffset m_A;

	[CompilerGenerated]
	private int m_A;

	public string Id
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

	public DateTimeOffset At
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

	public int Ml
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

	public static string A()
	{
		return Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
	}
}

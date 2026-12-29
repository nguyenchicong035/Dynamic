using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Garden;
using CBoard.Windows.Core.Share;

namespace C;

internal sealed class O
{
	public const int A = 3;

	[CompilerGenerated]
	private int a;

	[CompilerGenerated]
	private bool m_A;

	[CompilerGenerated]
	private n m_A = new n();

	[CompilerGenerated]
	private List<List<M>> m_A = new List<List<M>>();

	[CompilerGenerated]
	private int B;

	[CompilerGenerated]
	private int b;

	[CompilerGenerated]
	private N m_A = new N();

	[CompilerGenerated]
	private GardenReport m_A;

	[CompilerGenerated]
	private DateTimeOffset? m_A;

	[CompilerGenerated]
	private int C;

	[CompilerGenerated]
	private int c;

	[CompilerGenerated]
	private int D;

	[CompilerGenerated]
	private string? m_A;

	[CompilerGenerated]
	private string a = m.A();

	[CompilerGenerated]
	private List<p> m_A = new List<p>();

	public int Version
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

	public bool SetUp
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

	public n Settings
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = n2;
		}
	}

	public List<List<M>> Pages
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

	public int CurrentPage
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		set
		{
			B = num;
		}
	}

	public int CurrentPlot
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		set
		{
			b = num;
		}
	}

	public N Today
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = n2;
		}
	}

	public GardenReport Report
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = gardenReport;
		}
	}

	public DateTimeOffset? LastReminderAt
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

	public int CountedDays
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		set
		{
			C = num;
		}
	}

	public int GoodDays
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
		[CompilerGenerated]
		set
		{
			c = num;
		}
	}

	public int Bursts
	{
		[CompilerGenerated]
		get
		{
			return D;
		}
		[CompilerGenerated]
		set
		{
			D = num;
		}
	}

	public string? Account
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

	public string Device
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		set
		{
			a = text;
		}
	}

	public List<p> Pending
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

	public M? Current
	{
		get
		{
			if (!SetUp || CurrentPage >= Pages.Count || CurrentPlot >= Pages[CurrentPage].Count)
			{
				return null;
			}
			return Pages[CurrentPage][CurrentPlot];
		}
	}

	public void A()
	{
		foreach (List<M> page in Pages)
		{
			while (page.Count < 32)
			{
				page.Add(new M());
			}
		}
		Version = 3;
	}
}
internal static class o
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<List<M>, IEnumerable<M>> A;

		public static Func<M, bool> A;

		public static Func<M, DateOnly?> A;

		public static Func<m, DateTimeOffset> A;

		public static Func<M, bool> a;

		public static Func<M, DateOnly?> a;

		public static Func<int, M> A;

		public static Predicate<M> A;

		internal IEnumerable<M> A(List<M> P_0)
		{
			return P_0;
		}

		internal bool A(M P_0)
		{
			if (P_0.State != PlotState.Empty)
			{
				return P_0.PlantedOn.HasValue;
			}
			return false;
		}

		internal DateOnly? a(M P_0)
		{
			return P_0.PlantedOn;
		}

		internal DateTimeOffset A(m P_0)
		{
			return P_0.At;
		}

		internal bool B(M P_0)
		{
			return P_0.PlantedOn.HasValue;
		}

		internal DateOnly? b(M P_0)
		{
			return P_0.PlantedOn;
		}

		internal M A(int P_0)
		{
			return new M();
		}

		internal bool C(M P_0)
		{
			return P_0.State == PlotState.Empty;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public bool A;

		internal GardenPlotView A(M P_0)
		{
			return new GardenPlotView(P_0.State.ToString().ToLowerInvariant(), Math.Clamp(P_0.Stage, 0, 5), Math.Clamp(P_0.Wilt, 0, 2), a(P_0.Species, this.A));
		}
	}

	public const int A = 32;

	public const int a = 5;

	public const string A = "basic";

	public static readonly string[] A = new string[4]
	{
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNZ(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNY(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNy()
	};

	public const string a = "meadow";

	public const string B = "sunset";

	public const int B = 3;

	public const int b = 3600;

	public const int C = 23;

	public const int c = 22;

	public static readonly TimeSpan A = TimeSpan.FromMinutes(5L);

	public static readonly TimeSpan a = TimeSpan.FromMinutes(45L);

	public static readonly TimeSpan B = TimeSpan.FromMinutes(90L);

	public static readonly TimeSpan b = TimeSpan.FromMinutes(3L);

	public static readonly TimeSpan C = TimeSpan.FromMinutes(1L);

	public static bool A(string P_0)
	{
		if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNY() || P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNy() || P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl())
		{
			return true;
		}
		return false;
	}

	public static bool A(string P_0, bool P_1)
	{
		bool flag = ((ReadOnlySpan<string>)o.A).Contains(P_0);
		if (!flag)
		{
			bool flag2 = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx() || P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			if (!P_1)
			{
				return !A(P_0);
			}
			return true;
		}
		return false;
	}

	public static string a(string P_0, bool P_1)
	{
		if (!((ReadOnlySpan<string>)o.A).Contains(P_0) || (!P_1 && A(P_0)))
		{
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck();
		}
		return P_0;
	}

	public static string B(string P_0, bool P_1)
	{
		if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl() && P_1))
		{
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx();
		}
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl();
	}

	public static DateOnly A(DateTime P_0, int P_1)
	{
		return DateOnly.FromDateTime(P_0.AddHours(-P_1));
	}

	public static DayResult A(int P_0, int P_1)
	{
		if (P_0 < P_1)
		{
			if (P_0 * 2 < P_1)
			{
				return DayResult.Bad;
			}
			return DayResult.Fair;
		}
		return DayResult.Good;
	}

	public static int A(int P_0)
	{
		return Math.Clamp((int)Math.Round((double)(P_0 * 35) / 100.0) * 100, 1000, 5000);
	}

	public static int A(DateTime P_0, int P_1, int P_2)
	{
		DateTime dateTime = A(P_0, P_1).ToDateTime(new TimeOnly(P_1, 0));
		DateTime dateTime2 = dateTime.Date.AddHours(23.0);
		double num = Math.Clamp((P_0 - dateTime) / (dateTime2 - dateTime), 0.0, 1.0);
		return (int)Math.Round((double)P_2 * num);
	}

	public static bool A(int P_0, int P_1, int P_2, int P_3)
	{
		if (P_0 < P_3)
		{
			return P_1 - P_0 >= P_2;
		}
		return false;
	}

	public static void A(O P_0)
	{
		P_0.SetUp = true;
		P_0.Pages.Add(A());
		P_0.CurrentPage = P_0.Pages.Count - 1;
		P_0.CurrentPlot = 0;
	}

	public static bool a(O P_0)
	{
		M current = P_0.Current;
		if (current != null)
		{
			return current.State == PlotState.Empty;
		}
		return false;
	}

	public static bool A(O P_0, string P_1, DateOnly P_2)
	{
		if (!a(P_0) || !((ReadOnlySpan<string>)o.A).Contains(P_1))
		{
			return false;
		}
		A(P_0.Current, P_1, P_2);
		return true;
	}

	public static string B(O P_0)
	{
		return (from m2 in P_0.Pages.SelectMany((List<M> result) => result)
			where m2.State != PlotState.Empty && m2.PlantedOn.HasValue
			select m2).MaxBy((M m2) => m2.PlantedOn)?.Species ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck();
	}

	public static GardenReport A(O P_0, DayResult P_1, DateOnly P_2)
	{
		P_0.CountedDays++;
		if (P_1 == DayResult.Good)
		{
			P_0.GoodDays++;
		}
		M current = P_0.Current;
		if (current == null || current.State != PlotState.Growing)
		{
			return GardenReport.None;
		}
		switch (P_1)
		{
		case DayResult.Good:
			if (current.Wilt > 0)
			{
				current.Wilt--;
				return GardenReport.None;
			}
			current.Stage++;
			if (current.Stage < 5)
			{
				return GardenReport.Grew;
			}
			current.State = PlotState.Bloomed;
			current.EndedOn = P_2;
			c(P_0);
			return GardenReport.Bloomed;
		case DayResult.Bad:
			current.Wilt++;
			if (current.Wilt < 3)
			{
				return GardenReport.Thirsty;
			}
			current.State = PlotState.Stump;
			current.EndedOn = P_2;
			c(P_0);
			return GardenReport.Died;
		default:
			return GardenReport.None;
		}
	}

	public static void b(O P_0)
	{
		bool flag = P_0.CurrentPlot == 0;
		bool flag2;
		if (flag)
		{
			M current = P_0.Current;
			if (current != null)
			{
				PlotState state = current.State;
				if (state == PlotState.Empty || (state == PlotState.Growing && current.Stage == 0))
				{
					flag2 = true;
					goto IL_0033;
				}
			}
			flag2 = false;
			goto IL_0033;
		}
		goto IL_0035;
		IL_0033:
		flag = flag2;
		goto IL_0035;
		IL_0035:
		if (!flag)
		{
			P_0.Pages.Add(A());
			P_0.CurrentPage = P_0.Pages.Count - 1;
			P_0.CurrentPlot = 0;
		}
	}

	public static bool A(O P_0, DateTime P_1, DateTimeOffset P_2, TimeSpan P_3, TimeSpan P_4)
	{
		n settings = P_0.Settings;
		N today = P_0.Today;
		if (!P_0.SetUp || !settings.Enabled || !settings.Reminders || P_3 >= o.A || today.Ml >= settings.GoalMl)
		{
			return false;
		}
		if (P_1.Hour >= 22 || P_1.Hour < settings.DayStartHour)
		{
			return false;
		}
		if (!A(today.Ml, A(P_1, settings.DayStartHour, settings.GoalMl), settings.CupMl, settings.GoalMl))
		{
			return false;
		}
		DateTimeOffset? dateTimeOffset = ((today.Cups.Count > 0) ? new DateTimeOffset?(today.Cups.Max((m m2) => m2.At)) : ((DateTimeOffset?)null));
		DateTimeOffset? dateTimeOffset2 = A(P_0.LastReminderAt, dateTimeOffset);
		if (dateTimeOffset2.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset2.GetValueOrDefault();
			if (P_2 - valueOrDefault < o.a)
			{
				return false;
			}
		}
		if (P_4 >= o.b)
		{
			return true;
		}
		DateTimeOffset dateTimeOffset3 = dateTimeOffset2 ?? today.FirstActive ?? P_2;
		return P_2 - dateTimeOffset3 >= o.B;
	}

	public static GardenPace A(O P_0, DateTime P_1)
	{
		n settings = P_0.Settings;
		int ml = P_0.Today.Ml;
		if (ml < settings.GoalMl)
		{
			if (!A(ml, A(P_1, settings.DayStartHour, settings.GoalMl), settings.CupMl, settings.GoalMl))
			{
				return GardenPace.Ok;
			}
			return GardenPace.Thirsty;
		}
		return GardenPace.Goal;
	}

	public static GardenSnapshot? A(O P_0, DateTime P_1, bool P_2, out bool P_3)
	{
		P_3 = P_0.SetUp && !P_0.Settings.ShareWithFriends;
		if (((!P_0.SetUp || !P_0.Settings.Enabled) | P_3) || P_0.CurrentPage >= P_0.Pages.Count)
		{
			return null;
		}
		return new GardenSnapshot(P_0.Pages[P_0.CurrentPage].Select((M m2) => new GardenPlotView(m2.State.ToString().ToLowerInvariant(), Math.Clamp(m2.Stage, 0, 5), Math.Clamp(m2.Wilt, 0, 2), a(m2.Species, P_2))).ToList(), Since: P_0.Pages[0].Where((M m2) => m2.PlantedOn.HasValue).Min((M m2) => m2.PlantedOn) ?? P_0.Today.Day, Current: P_0.CurrentPlot, Today: A(P_0, P_1), Ground: B(P_0.Settings.Ground, P_2));
	}

	public static bool C(O P_0)
	{
		if (P_0.SetUp && P_0.Settings.Enabled)
		{
			return P_0.Today.Ml < P_0.Settings.GoalMl;
		}
		return false;
	}

	public static int A(M P_0)
	{
		if (P_0.State != PlotState.Growing)
		{
			return 0;
		}
		return 5 - P_0.Stage + P_0.Wilt;
	}

	private static List<M> A()
	{
		return (from P_0 in Enumerable.Range(0, 32)
			select new M()).ToList();
	}

	private static void A(M P_0, string P_1, DateOnly P_2)
	{
		P_0.State = PlotState.Growing;
		P_0.Stage = 0;
		P_0.Wilt = 0;
		P_0.PlantedOn = P_2;
		P_0.EndedOn = null;
		P_0.Species = P_1;
	}

	private static void c(O P_0)
	{
		int num = P_0.Pages[P_0.CurrentPage].FindIndex((M m2) => m2.State == PlotState.Empty);
		if (num < 0)
		{
			P_0.Pages.Add(A());
			P_0.CurrentPage = P_0.Pages.Count - 1;
			num = 0;
		}
		P_0.CurrentPlot = num;
	}

	[CompilerGenerated]
	internal static DateTimeOffset? A(DateTimeOffset? P_0, DateTimeOffset? P_1)
	{
		if (P_0.HasValue)
		{
			if (P_1.HasValue)
			{
				if (!(P_0 > P_1))
				{
					return P_1;
				}
				return P_0;
			}
			return P_0;
		}
		return P_1;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Garden;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Storage;

namespace C;

internal sealed class R(string path, ICompanionLog log)
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<m, DateTimeOffset> A;

		internal DateTimeOffset A(m P_0)
		{
			return P_0.At;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public m A;

		internal bool A(m P_0)
		{
			return P_0.Id == this.A.Id;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public IReadOnlyCollection<string> A;

		internal bool A(p P_0)
		{
			return !this.A.Contains(P_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public p A;

		internal bool A(m P_0)
		{
			return P_0.Id == this.A.CupId;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public m A;

		internal bool A(m P_0)
		{
			return P_0.Id != this.A.Id;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public p A;

		internal bool A(p P_0)
		{
			if (P_0.Op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK())
			{
				DateOnly? day = P_0.Day;
				DateOnly? day2 = this.A.Day;
				if (day.HasValue != day2.HasValue)
				{
					return false;
				}
				if (!day.HasValue)
				{
					return true;
				}
				return day.GetValueOrDefault() == day2.GetValueOrDefault();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private string m_A = path;

	[CompilerGenerated]
	private ICompanionLog m_A = log;

	public const string a = "garden.bin";

	private const string m_B = "garden";

	private const int m_A = 1000;

	private static readonly TimeSpan m_A = TimeSpan.FromMinutes(5L);

	private DateTimeOffset? m_A;

	private DateTimeOffset m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private O m_A = new O();

	[CompilerGenerated]
	private bool m_A;

	public O Data
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = o2;
		}
	}

	public n Settings => Data.Settings;

	public bool Active
	{
		get
		{
			if (Data.SetUp)
			{
				return Settings.Enabled;
			}
			return false;
		}
	}

	public bool Syncing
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

	public bool Tied => Data.Account != null;

	public event Action? Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void A()
	{
		try
		{
			if (!File.Exists(this.path))
			{
				return;
			}
			O o2 = JsonSerializer.Deserialize<O>(DpapiProtector.Unprotect(File.ReadAllBytes(this.path), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anw()));
			if (o2 != null)
			{
				bool num = o2.Version < 3;
				o2.A();
				Data = o2;
				if (num)
				{
					c();
				}
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
		{
			this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anX(), ex);
		}
	}

	public void A(int P_0, int P_1, int? P_2, DateTime P_3)
	{
		Settings.GoalMl = P_0;
		Settings.CupMl = P_1;
		Settings.WeightKg = P_2;
		Settings.Enabled = true;
		a(P_3);
		o.A(Data);
		A(new p
		{
			Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anS(),
			Day = Data.Today.Day,
			GoalMl = P_0,
			CupMl = P_1
		});
		C();
	}

	public bool A(string P_0, DateTime P_1)
	{
		a(P_1);
		if (!o.A(Data, P_0, Data.Today.Day))
		{
			return false;
		}
		A(new p
		{
			Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ans(),
			Day = Data.Today.Day,
			Species = P_0
		});
		C();
		return true;
	}

	public void A(Action<n> P_0)
	{
		P_0(Settings);
		A(new p
		{
			Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ(),
			Settings = Settings.A()
		});
		C();
	}

	public void A(DateTime P_0)
	{
		DateOnly value = o.A(P_0, Settings.DayStartHour);
		o.b(Data);
		A(new p
		{
			Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anT(),
			Day = value
		});
		C();
	}

	public m A(DateTimeOffset P_0)
	{
		a(P_0.LocalDateTime);
		List<m> cups = Data.Today.Cups;
		if (cups.Count > 0 && P_0 - cups.Max((m m3) => m3.At) < o.C)
		{
			Data.Bursts++;
		}
		m m2 = new m
		{
			At = P_0,
			Ml = Settings.CupMl
		};
		cups.Add(m2);
		A(new p
		{
			Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anR(),
			Cup = m2,
			Day = Data.Today.Day
		});
		C();
		return m2;
	}

	public void A(m P_0)
	{
		if (Data.Today.Cups.RemoveAll((m m2) => m2.Id == P_0.Id) > 0)
		{
			A(new p
			{
				Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anr(),
				CupId = P_0.Id
			});
			C();
		}
	}

	public void a(DateTimeOffset P_0)
	{
		Data.LastReminderAt = P_0;
		C();
	}

	public GardenReport a()
	{
		GardenReport report = Data.Report;
		if (report != GardenReport.None)
		{
			Data.Report = GardenReport.None;
			A(new p
			{
				Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anL()
			});
			C();
		}
		return report;
	}

	public void A(DateTimeOffset P_0, TimeSpan P_1)
	{
		bool flag = a(P_0.LocalDateTime);
		DateTimeOffset? dateTimeOffset = this.m_A;
		TimeSpan timeSpan;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			timeSpan = P_0 - valueOrDefault;
		}
		else
		{
			timeSpan = TimeSpan.Zero;
		}
		TimeSpan timeSpan2 = timeSpan;
		this.m_A = P_0;
		if (Active && P_1 < o.A && timeSpan2 > TimeSpan.Zero)
		{
			N today = Data.Today;
			N n2 = today;
			dateTimeOffset = n2.FirstActive;
			DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
			if (!dateTimeOffset.HasValue)
			{
				valueOrDefault2 = P_0;
				DateTimeOffset? firstActive = valueOrDefault2;
				n2.FirstActive = firstActive;
			}
			int num = (int)Math.Min(timeSpan2.TotalSeconds, 60.0);
			today.ActiveSeconds += num;
			today.MyActiveSeconds += num;
			if (P_0 - this.m_A >= R.m_A)
			{
				this.m_A = P_0;
				A(new p
				{
					Op = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK(),
					Day = today.Day,
					Seconds = today.MyActiveSeconds,
					First = today.FirstActive
				});
				C();
				return;
			}
		}
		if (flag)
		{
			C();
		}
	}

	public JsonObject? B()
	{
		if (Tied || !Data.SetUp)
		{
			return null;
		}
		Data.Pending.Clear();
		return Q.A(Data);
	}

	public void A(O? account, string P_1, IReadOnlyCollection<string> P_2, DateTime P_3)
	{
		string account2 = Data.Account;
		if (account2 != null && account2 != P_1)
		{
			Data = new O
			{
				Version = 3
			};
		}
		O data = Data;
		List<p> list = data.Pending.Where((p p2) => !P_2.Contains(p2.Id)).ToList();
		O o2 = account ?? data;
		if (account != null)
		{
			o2.Device = data.Device;
			o2.LastReminderAt = data.LastReminderAt;
			o2.Settings.WeightKg = data.Settings.WeightKg;
			if (o2.Today.Day == data.Today.Day)
			{
				o2.Today.MyActiveSeconds = data.Today.MyActiveSeconds;
			}
			foreach (p item in list)
			{
				A(o2, item);
			}
		}
		o2.Account = P_1;
		o2.Pending = list;
		Data = o2;
		a(P_3);
		C();
	}

	public void b()
	{
		Data = new O
		{
			Version = 3
		};
		this.m_A = null;
		C();
	}

	private static void A(O P_0, p P_1)
	{
		N today = P_0.Today;
		string op = P_1.Op;
		if (op == null)
		{
			return;
		}
		switch (op.Length)
		{
		case 5:
			switch (op[0])
			{
			case 'u':
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anr())
				{
					today.Cups.RemoveAll((m m2) => m2.Id == P_1.CupId);
				}
				break;
			case 's':
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anS() && !P_0.SetUp)
				{
					P_0.Settings.GoalMl = P_1.GoalMl;
					P_0.Settings.CupMl = P_1.CupMl;
					P_0.Settings.Enabled = true;
					o.A(P_0);
				}
				break;
			case 'p':
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ans())
				{
					string species = P_1.Species;
					if (species != null)
					{
						o.A(P_0, species, P_1.Day ?? today.Day);
					}
				}
				break;
			}
			break;
		case 6:
			switch (op[0])
			{
			case 'a':
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK() && P_1.Day == today.Day)
				{
					today.MyActiveSeconds = Math.Max(today.MyActiveSeconds, P_1.Seconds);
				}
				break;
			case 'r':
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anL())
				{
					P_0.Report = GardenReport.None;
				}
				break;
			}
			break;
		case 3:
			if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anR() && P_1.Day == today.Day)
			{
				m A = P_1.Cup;
				if (A != null && today.Cups.All((m m2) => m2.Id != A.Id))
				{
					today.Cups.Add(A);
				}
			}
			break;
		case 8:
			if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ())
			{
				n settings = P_1.Settings;
				if (settings != null)
				{
					int? weightKg = P_0.Settings.WeightKg;
					P_0.Settings = settings.A();
					P_0.Settings.WeightKg = weightKg;
				}
			}
			break;
		case 7:
			if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anT() && P_0.SetUp)
			{
				o.b(P_0);
			}
			break;
		case 4:
			break;
		}
	}

	private void A(p P_0)
	{
		if (!Syncing)
		{
			return;
		}
		List<p> pending = Data.Pending;
		if (P_0.Op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK())
		{
			pending.RemoveAll(delegate(p p2)
			{
				if (p2.Op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK())
				{
					DateOnly? day = p2.Day;
					DateOnly? day2 = P_0.Day;
					if (day.HasValue != day2.HasValue)
					{
						return false;
					}
					if (!day.HasValue)
					{
						return true;
					}
					return day.GetValueOrDefault() == day2.GetValueOrDefault();
				}
				return false;
			});
		}
		pending.Add(P_0);
		if (pending.Count > 1000)
		{
			pending.RemoveRange(0, pending.Count - 1000);
		}
	}

	private bool a(DateTime P_0)
	{
		DateOnly dateOnly = o.A(P_0, Settings.DayStartHour);
		N today = Data.Today;
		if (dateOnly <= today.Day)
		{
			return false;
		}
		if (!Tied && Active && today.ActiveSeconds >= 3600)
		{
			GardenReport gardenReport = o.A(Data, o.A(today.Ml, Settings.GoalMl), today.Day);
			if (gardenReport != GardenReport.None)
			{
				Data.Report = gardenReport;
			}
		}
		Data.Today = new N
		{
			Day = dateOnly
		};
		return true;
	}

	private void C()
	{
		c();
		this.m_A?.Invoke();
	}

	private void c()
	{
		try
		{
			Data.Version = 3;
			byte[] bytes = DpapiProtector.Protect(JsonSerializer.SerializeToUtf8Bytes(Data), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anw());
			Directory.CreateDirectory(Path.GetDirectoryName(this.path));
			string text = this.path + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP();
			File.WriteAllBytes(text, bytes);
			File.Move(text, this.path, overwrite: true);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
		{
			this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anx(), ex);
		}
	}
}
internal readonly struct r : IEquatable<r>
{
	[CompilerGenerated]
	private readonly double m_A;

	[CompilerGenerated]
	private readonly double m_a;

	[CompilerGenerated]
	private readonly double m_B;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private static readonly r m_A = new r(0.5, 0.5, 1.0, 0);

	public const double b = 128.0;

	public const double C = 144.0;

	public const int a = 256;

	public double Cx
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = num;
		}
	}

	public double Cy
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = num;
		}
	}

	public double Zoom
	{
		[CompilerGenerated]
		get
		{
			return this.m_B;
		}
		[CompilerGenerated]
		init
		{
			this.m_B = num;
		}
	}

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = num;
		}
	}

	public static r Start
	{
		[CompilerGenerated]
		get
		{
			return r.m_A;
		}
	}

	private int Degrees => (Turn % 4 + 4) % 4 * 90;

	public r(double Cx, double Cy, double Zoom, int Turn)
	{
		this.m_A = Cx;
		this.m_a = Cy;
		this.m_B = Zoom;
		this.m_A = Turn;
	}

	public (double Width, double Height) A(double P_0, double P_1)
	{
		if (Degrees % 180 != 0)
		{
			return (Width: P_1, Height: P_0);
		}
		return (Width: P_0, Height: P_1);
	}

	public double a(double P_0, double P_1)
	{
		var (val, val2) = A(P_0, P_1);
		return Math.Clamp(Math.Min(val, val2) / 128.0, 1.0, 8.0);
	}

	private static double B(double P_0, double P_1)
	{
		if (!(P_1 >= 0.5))
		{
			return Math.Clamp(P_0, P_1, 1.0 - P_1);
		}
		return 0.5;
	}

	public double b(double P_0, double P_1)
	{
		var (val, val2) = A(P_0, P_1);
		return Math.Min(val, val2) / Zoom;
	}

	public r C(double P_0, double P_1)
	{
		double num = Math.Clamp(Zoom, 1.0, a(P_0, P_1));
		(double Width, double Height) tuple = A(P_0, P_1);
		double item = tuple.Width;
		double item2 = tuple.Height;
		double num2 = Math.Min(item, item2) / num / 2.0;
		r result = this;
		result.Zoom = num;
		result.Cx = B(Cx, num2 / item);
		result.Cy = B(Cy, num2 / item2);
		return result;
	}

	public (double X, double Y, double Width, double Height, double Scale, int Degrees) A(double P_0, double P_1, double P_2, double P_3, bool P_4 = false)
	{
		(double Width, double Height) tuple = A(P_0, P_1);
		double item = tuple.Width;
		double item2 = tuple.Height;
		double num = P_2 / Math.Min(item, item2) * Zoom;
		double num2 = P_2 / 2.0 / (item * num);
		double num3 = P_2 / 2.0 / (item2 * num);
		double num4 = B(Cx, num2);
		double num5 = B(Cy, num3);
		if (P_4)
		{
			num4 += (Cx - num4) * 0.3;
			num5 += (Cy - num5) * 0.3;
		}
		double num6 = P_3 + P_2 / 2.0 + (0.5 - num4) * item * num;
		return new ValueTuple<double, double, double, double, double, int>(item2: P_3 + P_2 / 2.0 + (0.5 - num5) * item2 * num - P_1 * num / 2.0, item1: num6 - P_0 * num / 2.0, item3: P_0 * num, item4: P_1 * num, item5: num, item6: Degrees);
	}

	public r A(double P_0, double P_1, double P_2, double P_3, double P_4)
	{
		(double Width, double Height) tuple = A(P_0, P_1);
		double item = tuple.Width;
		double item2 = tuple.Height;
		double num = P_2 / Math.Min(item, item2) * Zoom;
		r result = this;
		result.Cx = Cx - P_3 / (item * num);
		result.Cy = Cy - P_4 / (item2 * num);
		return result;
	}

	public r A(double P_0, double P_1, double P_2, double P_3, double P_4 = 0.0, double P_5 = 0.0)
	{
		r r2 = C(P_0, P_1);
		P_3 = Math.Clamp(P_3, 1.0, a(P_0, P_1));
		(double Width, double Height) tuple = A(P_0, P_1);
		double item = tuple.Width;
		double item2 = tuple.Height;
		double num = P_2 / Math.Min(item, item2) * r2.Zoom;
		double num2 = num * P_3 / r2.Zoom;
		double num3 = r2.Cx + P_4 / (item * num);
		return new r(Cy: r2.Cy + P_5 / (item2 * num) - P_5 / (item2 * num2), Cx: num3 - P_4 / (item * num2), Zoom: P_3, Turn: Turn).C(P_0, P_1);
	}

	public r A()
	{
		r start = Start;
		start.Turn = (Turn + 1) % 4;
		return start;
	}

	public double c(double P_0, double P_1)
	{
		double num = a(P_0, P_1);
		if (!(num > 1.0))
		{
			return 0.0;
		}
		return Math.Log(Zoom) / Math.Log(num) * 1000.0;
	}

	public static double D(double P_0, double P_1)
	{
		if (!(P_1 > 1.0))
		{
			return 1.0;
		}
		return Math.Pow(P_1, Math.Clamp(P_0, 0.0, 1000.0) / 1000.0);
	}

	public (int X, int Y, int Side) A(int P_0, int P_1)
	{
		r r2 = C(P_0, P_1);
		(double Width, double Height) tuple = A((double)P_0, (double)P_1);
		double item = tuple.Width;
		double item2 = tuple.Height;
		int num = (int)Math.Max(1.0, Math.Round(Math.Min(item, item2) / r2.Zoom));
		int value = (int)Math.Round(r2.Cx * item - (double)num / 2.0);
		return new ValueTuple<int, int, int>(item2: Math.Clamp((int)Math.Round(r2.Cy * item2 - (double)num / 2.0), 0, (int)item2 - num), item1: Math.Clamp(value, 0, (int)item - num), item3: num);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anY());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.any());
		P_0.Append(Cx.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anZ());
		P_0.Append(Cy.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anz());
		P_0.Append(Zoom.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOA());
		P_0.Append(Turn.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(r P_0, r P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(r P_0, r P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<double>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is r)
		{
			return Equals((r)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(r other)
	{
		if (EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_a, other.m_a) && EqualityComparer<double>.Default.Equals(this.m_B, other.m_B))
		{
			return EqualityComparer<int>.Default.Equals(this.m_A, other.m_A);
		}
		return false;
	}

	[CompilerGenerated]
	public void A(out double P_0, out double P_1, out double P_2, out int P_3)
	{
		P_0 = Cx;
		P_1 = Cy;
		P_2 = Zoom;
		P_3 = Turn;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Garden;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Share;

namespace C;

internal static class Q
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<M, JsonNode> A;

		public static Func<List<M>, JsonNode> A;

		public static Func<m, JsonNode> A;

		public static Func<JsonElement, M> A;

		public static Func<JsonElement, List<M>> A;

		public static Func<JsonElement, m> A;

		public static Func<JsonProperty, int> A;

		internal JsonNode A(List<M> P_0)
		{
			return new JsonArray(((IEnumerable<M>)P_0).Select((Func<M, JsonNode>)((M m2) => new JsonObject
			{
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTe()] = m2.State.ToString().ToLowerInvariant(),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTF()] = m2.Stage,
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTf()] = m2.Wilt,
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTG()] = Q.A(m2.PlantedOn),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTg()] = Q.A(m2.EndedOn),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()] = m2.Species
			})).ToArray());
		}

		internal JsonNode A(M P_0)
		{
			return new JsonObject
			{
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTe()] = P_0.State.ToString().ToLowerInvariant(),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTF()] = P_0.Stage,
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTf()] = P_0.Wilt,
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTG()] = Q.A(P_0.PlantedOn),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTg()] = Q.A(P_0.EndedOn),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()] = P_0.Species
			};
		}

		internal JsonNode A(m P_0)
		{
			return Q.A(P_0);
		}

		internal List<M> A(JsonElement P_0)
		{
			return (from jsonElement in P_0.EnumerateArray()
				select new M
				{
					State = B<PlotState>(jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTe())),
					Stage = jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTF()).GetInt32(),
					Wilt = jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTf()).GetInt32(),
					PlantedOn = b(jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTG())),
					EndedOn = b(jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTg())),
					Species = (jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()).GetString() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck())
				}).ToList();
		}

		internal M a(JsonElement P_0)
		{
			return new M
			{
				State = B<PlotState>(P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTe())),
				Stage = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTF()).GetInt32(),
				Wilt = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTf()).GetInt32(),
				PlantedOn = b(P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTG())),
				EndedOn = b(P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTg())),
				Species = (P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()).GetString() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck())
			};
		}

		internal m B(JsonElement P_0)
		{
			return new m
			{
				Id = (P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJJ()).GetString() ?? m.A()),
				At = DateTimeOffset.FromUnixTimeMilliseconds(P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anV()).GetInt64()),
				Ml = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anv()).GetInt32()
			};
		}

		internal int A(JsonProperty P_0)
		{
			return P_0.Value.GetInt32();
		}
	}

	public static JsonObject A(O P_0)
	{
		return new JsonObject
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ang()] = P_0.SetUp,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ()] = A(P_0.Settings),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anH()] = new JsonArray(((IEnumerable<List<M>>)P_0.Pages).Select((Func<List<M>, JsonNode>)((List<M> source) => new JsonArray(((IEnumerable<M>)source).Select((Func<M, JsonNode>)((M m2) => new JsonObject
			{
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTe()] = m2.State.ToString().ToLowerInvariant(),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTF()] = m2.Stage,
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTf()] = m2.Wilt,
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTG()] = A(m2.PlantedOn),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTg()] = A(m2.EndedOn),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()] = m2.Species
			})).ToArray()))).ToArray()),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anh()] = P_0.CurrentPage,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anI()] = P_0.CurrentPlot,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ani()] = new JsonObject
			{
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ()] = A(P_0.Today.Day),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anj()] = new JsonArray(((IEnumerable<m>)P_0.Today.Cups).Select((Func<m, JsonNode>)((m m2) => A(m2))).ToArray()),
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK()] = new JsonObject { [P_0.Device] = P_0.Today.ActiveSeconds },
				[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ank()] = P_0.Today.FirstActive?.ToUnixTimeMilliseconds()
			},
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anL()] = P_0.Report.ToString().ToLowerInvariant(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anl()] = P_0.CountedDays,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anM()] = P_0.GoodDays,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anm()] = P_0.Bursts
		};
	}

	public static O? A(JsonElement P_0)
	{
		try
		{
			return a(P_0);
		}
		catch (Exception ex) when (((ex is KeyNotFoundException || ex is InvalidOperationException || ex is FormatException || ex is OverflowException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static O a(JsonElement P_0)
	{
		JsonElement property = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ());
		JsonElement property2 = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ani());
		JsonElement value;
		return new O
		{
			Version = 3,
			SetUp = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ang()).GetBoolean(),
			Settings = new n
			{
				Enabled = property.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anN()).GetBoolean(),
				Reminders = property.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ann()).GetBoolean(),
				GoalMl = property.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anO()).GetInt32(),
				CupMl = property.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ano()).GetInt32(),
				DayStartHour = property.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anP()).GetInt32(),
				ShareWithFriends = property.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anp()).GetBoolean(),
				Ground = ((property.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anQ(), out value) && value.GetString() == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx())
			},
			Pages = (from jsonElement in P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anH()).EnumerateArray()
				select (from jsonElement2 in jsonElement.EnumerateArray()
					select new M
					{
						State = B<PlotState>(jsonElement2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTe())),
						Stage = jsonElement2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTF()).GetInt32(),
						Wilt = jsonElement2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTf()).GetInt32(),
						PlantedOn = b(jsonElement2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTG())),
						EndedOn = b(jsonElement2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTg())),
						Species = (jsonElement2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()).GetString() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck())
					}).ToList()).ToList(),
			CurrentPage = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anh()).GetInt32(),
			CurrentPlot = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anI()).GetInt32(),
			Today = new N
			{
				Day = b(property2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ())).GetValueOrDefault(),
				Cups = (from jsonElement in property2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anj()).EnumerateArray()
					select new m
					{
						Id = (jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJJ()).GetString() ?? m.A()),
						At = DateTimeOffset.FromUnixTimeMilliseconds(jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anV()).GetInt64()),
						Ml = jsonElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anv()).GetInt32()
					}).ToList(),
				ActiveSeconds = property2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK()).EnumerateObject().Sum((JsonProperty jsonProperty) => jsonProperty.Value.GetInt32()),
				FirstActive = ((property2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ank()).ValueKind == JsonValueKind.Number) ? new DateTimeOffset?(DateTimeOffset.FromUnixTimeMilliseconds(property2.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ank()).GetInt64())) : ((DateTimeOffset?)null))
			},
			Report = B<GardenReport>(P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anL())),
			CountedDays = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anl()).GetInt32(),
			GoodDays = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anM()).GetInt32(),
			Bursts = P_0.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anm()).GetInt32()
		};
	}

	public static JsonObject A(p P_0)
	{
		JsonObject jsonObject = new JsonObject
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJJ()] = P_0.Id,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anq()] = P_0.Op
		};
		string op = P_0.Op;
		if (op != null)
		{
			switch (op.Length)
			{
			case 5:
				switch (op[0])
				{
				case 'u':
					if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anr())
					{
						jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anR()] = P_0.CupId;
					}
					break;
				case 's':
					if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anS())
					{
						jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ()] = A(P_0.Day);
						jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anO()] = P_0.GoalMl;
						jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ano()] = P_0.CupMl;
					}
					break;
				case 'p':
					if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ans())
					{
						jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ()] = A(P_0.Day);
						jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anu()] = P_0.Species;
					}
					break;
				}
				break;
			case 3:
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anR())
				{
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anR()] = A(P_0.Cup);
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ()] = A(P_0.Day);
				}
				break;
			case 6:
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anK())
				{
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ()] = A(P_0.Day);
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ant()] = P_0.Seconds;
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anU()] = P_0.First?.ToUnixTimeMilliseconds();
				}
				break;
			case 8:
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ())
				{
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ()] = A(P_0.Settings);
				}
				break;
			case 7:
				if (op == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anT())
				{
					jsonObject[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anJ()] = A(P_0.Day);
				}
				break;
			}
		}
		return jsonObject;
	}

	private static JsonObject A(n P_0)
	{
		return new JsonObject
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anN()] = P_0.Enabled,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ann()] = P_0.Reminders,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anO()] = P_0.GoalMl,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ano()] = P_0.CupMl,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anP()] = P_0.DayStartHour,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anp()] = P_0.ShareWithFriends,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anQ()] = P_0.Ground
		};
	}

	private static JsonObject A(m P_0)
	{
		return new JsonObject
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJJ()] = P_0.Id,
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anV()] = P_0.At.ToUnixTimeMilliseconds(),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anv()] = P_0.Ml
		};
	}

	private static A B<A>(JsonElement P_0) where A : struct, Enum
	{
		if (!Enum.TryParse<A>(P_0.GetString(), ignoreCase: true, out var result) || !Enum.IsDefined(result))
		{
			return default(A);
		}
		return result;
	}

	private static string? A(DateOnly? P_0)
	{
		return P_0?.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNw(), CultureInfo.InvariantCulture);
	}

	private static DateOnly? b(JsonElement P_0)
	{
		if (P_0.ValueKind != JsonValueKind.String || !DateOnly.TryParseExact(P_0.GetString(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNw(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return null;
		}
		return result;
	}
}
internal sealed class q
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<p, JsonNode> A;

		public static Func<p, string> A;

		internal JsonNode A(p P_0)
		{
			return Q.A(P_0);
		}

		internal string a(p P_0)
		{
			return P_0.Id;
		}
	}

	private readonly R m_A;

	private readonly Func<bool> m_A;

	private readonly Func<string, string, object?, object, Task> m_A;

	private readonly ICompanionLog m_A;

	private readonly HashSet<string> m_A = new HashSet<string>();

	private DateOnly? m_A;

	private long m_A = -1L;

	public q(R garden, Func<bool> connected, Func<string, string, object?, object, Task> send, ICompanionLog log)
	{
		this.m_A = garden;
		this.m_A = connected;
		this.m_A = send;
		this.m_A = log;
		garden.Changed += A;
	}

	public void A(bool P_0)
	{
		this.m_A.Syncing = P_0;
	}

	public void OnMessage(FriendsMessage message)
	{
		if (!(message is FriendsHello))
		{
			if (!(message is GardenStateReceived gardenStateReceived) || gardenStateReceived.Rev < this.m_A)
			{
				return;
			}
			O account = null;
			string garden = gardenStateReceived.Garden;
			if (garden != null)
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(garden);
				if ((account = Q.A(jsonDocument.RootElement)) == null)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anW());
					return;
				}
			}
			this.m_A = gardenStateReceived.Rev;
			this.m_A.ExceptWith(gardenStateReceived.Acked);
			this.m_A.A(account, gardenStateReceived.Uid, gardenStateReceived.Acked.ToHashSet(), DateTime.Now);
		}
		else
		{
			this.m_A.Clear();
			this.m_A = null;
			this.m_A = -1L;
			a();
		}
	}

	private void A()
	{
		if (!this.m_A.Syncing || !this.m_A())
		{
			return;
		}
		O data = this.m_A.Data;
		if (!data.Pending.Any((p P_0) => !this.m_A.Contains(P_0.Id)))
		{
			DateOnly dateOnly = B();
			DateOnly? dateOnly2 = this.m_A;
			if (dateOnly2.HasValue && !(dateOnly != dateOnly2.GetValueOrDefault()) && (this.m_A.Tied || !data.SetUp))
			{
				return;
			}
		}
		a();
	}

	private void a()
	{
		if (this.m_A.Syncing && this.m_A())
		{
			JsonObject arg = this.m_A.B();
			O data = this.m_A.Data;
			JsonArray arg2 = new JsonArray(((IEnumerable<p>)data.Pending).Select((Func<p, JsonNode>)((p P_0) => Q.A(P_0))).ToArray());
			this.m_A.UnionWith(data.Pending.Select((p P_0) => P_0.Id));
			this.m_A = B();
			this.m_A(this.m_A.Value.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNw(), CultureInfo.InvariantCulture), data.Device, arg, arg2);
		}
	}

	private DateOnly B()
	{
		return o.A(DateTime.Now, this.m_A.Settings.DayStartHour);
	}

	[CompilerGenerated]
	private bool A(p P_0)
	{
		return !this.m_A.Contains(P_0.Id);
	}
}

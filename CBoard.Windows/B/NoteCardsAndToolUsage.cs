using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Share;
using a;

namespace B
{
	internal sealed class Z(D? Note, string Title, string Body, string Meta, bool Enabled = true) : IEquatable<Z>
	{
		[CompilerGenerated]
		private readonly D? m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Z);
			}
		}

		public D? Note
		{
			[CompilerGenerated]
			get
			{
				return this.Note;
			}
			[CompilerGenerated]
			init
			{
				this.Note = d2;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = text;
			}
		}

		public string Body
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public string Meta
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = text;
			}
		}

		public bool Enabled
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public bool Locked
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = flag;
			}
		}

		public Visibility CardVisibility
		{
			get
			{
				if ((object)Note != null)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public Visibility NewVisibility
		{
			get
			{
				if ((object)Note != null || Locked)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility LockedVisibility
		{
			get
			{
				if (!Locked)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public string Action => global::a.A.Bm_GetPremium;

		public string AutomationName
		{
			get
			{
				if (!Locked)
				{
					return Title;
				}
				return global::a.A.Note_Full + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Bm_GetPremium;
			}
		}

		public Z(D? Note, string Title, string Body, string Meta, bool Enabled = true)
		{
			this.m_A = Note;
			this.m_A = Title;
			this.a = Body;
			B = Meta;
			this.m_A = Enabled;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahS());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahs());
			P_0.Append(Note);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BI());
			P_0.Append((object?)Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adK());
			P_0.Append((object?)Body);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHM());
			P_0.Append((object?)Meta);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahT());
			P_0.Append(Enabled.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acV());
			P_0.Append(Locked.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aht());
			P_0.Append(CardVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahU());
			P_0.Append(NewVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHt());
			P_0.Append(LockedVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHs());
			P_0.Append((object?)Action);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHm());
			P_0.Append((object?)AutomationName);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Z? P_0, Z? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Z? P_0, Z? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<D>.Default.GetHashCode(this.Note)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Z);
		}

		[CompilerGenerated]
		public bool Equals(Z? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<D>.Default.Equals(this.Note, other.Note) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Z A()
		{
			return new Z(this);
		}

		[CompilerGenerated]
		private Z(Z original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out D? Note, out string P_1, out string P_2, out string P_3, out bool P_4)
		{
			Note = this.Note;
			P_1 = Title;
			P_2 = Body;
			P_3 = Meta;
			P_4 = Enabled;
		}
	}
	internal readonly struct z : IEquatable<z>
	{
		[CompilerGenerated]
		private readonly RecordingPhase m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly TimeSpan m_A;

		[CompilerGenerated]
		private readonly Func<TimeSpan>? m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly global::a.H? m_A;

		[CompilerGenerated]
		private readonly global::a.I? m_A;

		public RecordingPhase Phase
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = recordingPhase;
			}
		}

		public DateTimeOffset CountdownEnds
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public TimeSpan CountdownLength
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = timeSpan;
			}
		}

		public Func<TimeSpan>? Elapsed
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = func;
			}
		}

		public bool Paused
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public global::a.H? Audio
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = h2;
			}
		}

		public global::a.I? Setup
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = i2;
			}
		}

		public z(RecordingPhase Phase, DateTimeOffset CountdownEnds, TimeSpan CountdownLength, Func<TimeSpan>? Elapsed, bool Paused, global::a.H? Audio = null, global::a.I? Setup = null)
		{
			this.m_A = Phase;
			this.m_A = CountdownEnds;
			this.m_A = CountdownLength;
			this.m_A = Elapsed;
			this.m_A = Paused;
			this.m_A = Audio;
			this.m_A = Setup;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahv());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahW());
			P_0.Append(Phase.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahw());
			P_0.Append(CountdownEnds.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahX());
			P_0.Append(CountdownLength.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahx());
			P_0.Append(Elapsed);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahY());
			P_0.Append(Paused.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaP());
			P_0.Append(Audio);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahy());
			P_0.Append(Setup);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(z P_0, z P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(z P_0, z P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<RecordingPhase>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Func<TimeSpan>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<global::a.H>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<global::a.I>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is z)
			{
				return Equals((z)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(z other)
		{
			if (EqualityComparer<RecordingPhase>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Func<TimeSpan>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<global::a.H>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<global::a.I>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out RecordingPhase P_0, out DateTimeOffset P_1, out TimeSpan P_2, out Func<TimeSpan>? P_3, out bool P_4, out global::a.H? P_5, out global::a.I? P_6)
		{
			P_0 = Phase;
			P_1 = CountdownEnds;
			P_2 = CountdownLength;
			P_3 = Elapsed;
			P_4 = Paused;
			P_5 = Audio;
			P_6 = Setup;
		}
	}
}
namespace b
{
	internal static class Z
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, bool> A;
		}

		public static readonly string[] A = new string[6]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()
		};

		private static readonly TimeSpan m_A = TimeSpan.FromSeconds(8L);

		private static Func<CancellationToken, Task<ToolUses>>? m_A;

		private static Func<string, CancellationToken, Task>? m_A;

		private static HashSet<string> m_A = new HashSet<string>();

		private static HashSet<string> m_a = new HashSet<string>();

		private static DateTimeOffset? m_A;

		private static bool m_A;

		private static Task? m_A;

		[CompilerGenerated]
		private static Action? m_A;

		private static DateTimeOffset m_A;

		public static bool Limited => !global::C.e.IsPremium;

		public static bool Offline
		{
			get
			{
				if (Limited)
				{
					return Z.m_A;
				}
				return false;
			}
		}

		public static int Left => Z.A.Length - Z.A.Count(a);

		public static DateTimeOffset? ResetsAt => Z.m_A;

		public static event Action? Changed
		{
			[CompilerGenerated]
			add
			{
				Action action = Z.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref Z.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = Z.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref Z.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public static void A(Func<CancellationToken, Task<ToolUses>> P_0, Func<string, CancellationToken, Task> P_1)
		{
			Z.m_A = P_0;
			Z.m_A = P_1;
		}

		public static bool A(string? P_0)
		{
			if (P_0 != null)
			{
				return Array.IndexOf<string>(Z.A, P_0) >= 0;
			}
			return false;
		}

		public static bool a(string P_0)
		{
			if (Limited && !Z.m_A && b())
			{
				return Z.m_A.Contains(P_0);
			}
			return false;
		}

		public static async Task<ToolAccess> B(string P_0)
		{
			if (!Limited || !A(P_0))
			{
				return ToolAccess.Open;
			}
			await A();
			return Z.m_A ? ToolAccess.Offline : (a(P_0) ? ToolAccess.UsedUp : ToolAccess.Open);
		}

		public static Task A()
		{
			if (!Limited)
			{
				return Task.CompletedTask;
			}
			if (Z.m_A == null)
			{
				Z.m_A = true;
				return Task.CompletedTask;
			}
			Task task = Z.m_A;
			if (task != null && !task.IsCompleted)
			{
				return task;
			}
			return Z.m_A = B();
		}

		public static Task a()
		{
			if (!(DateTimeOffset.UtcNow - Z.m_A < TimeSpan.FromMinutes(1L)) || Z.m_A)
			{
				return A();
			}
			return Task.CompletedTask;
		}

		private static async Task B()
		{
			Z.m_A = DateTimeOffset.UtcNow;
			try
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(Z.m_A);
				ToolUses toolUses = await Z.m_A(cancellationTokenSource.Token);
				DateTimeOffset resetsAt = toolUses.ResetsAt;
				DateTimeOffset? dateTimeOffset = Z.m_A;
				if (resetsAt != dateTimeOffset)
				{
					Z.m_a = new HashSet<string>();
				}
				HashSet<string> hashSet = new HashSet<string>();
				foreach (string item in toolUses.UsedUp)
				{
					hashSet.Add(item);
				}
				foreach (string item2 in Z.m_a)
				{
					hashSet.Add(item2);
				}
				Z.m_A = hashSet;
				Z.m_A = toolUses.ResetsAt;
				Z.m_A = false;
			}
			catch (Exception ex) when (((ex is ShareException || ex is FriendsException || ex is OperationCanceledException || ex is HttpRequestException) ? 1 : 0) != 0)
			{
				Z.m_A = true;
			}
			Z.m_A?.Invoke();
		}

		public static void b(string P_0)
		{
			if (Limited && A(P_0))
			{
				Z.m_A.Add(P_0);
				Z.m_a.Add(P_0);
				Z.m_A?.Invoke();
				if (Z.m_A != null)
				{
					C(P_0);
				}
			}
		}

		private static async Task C(string P_0)
		{
			try
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(Z.m_A);
				await Z.m_A(P_0, cancellationTokenSource.Token);
			}
			catch (Exception ex) when (((ex is ShareException || ex is FriendsException || ex is OperationCanceledException || ex is HttpRequestException) ? 1 : 0) != 0)
			{
			}
		}

		private static bool b()
		{
			DateTimeOffset? dateTimeOffset = Z.m_A;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (!(DateTimeOffset.UtcNow < valueOrDefault))
				{
					Z.m_A = new HashSet<string>();
					Z.m_a = new HashSet<string>();
					Z.m_A = null;
					return false;
				}
			}
			return true;
		}

		public static string A(DateTimeOffset P_0, bool P_1 = false)
		{
			DateTimeOffset dateTimeOffset = (Z.m_A ?? A(P_0)).ToLocalTime();
			TimeSpan timeSpan = dateTimeOffset - P_0;
			if (timeSpan < TimeSpan.FromHours(1))
			{
				return global::a.A.A(global::a.A.Tools_FreeInMinutes, Math.Max(1, (int)Math.Ceiling(timeSpan.TotalMinutes)));
			}
			string text = dateTimeOffset.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMC(), CultureInfo.CurrentCulture);
			if (P_1 || !(dateTimeOffset.Date > P_0.ToLocalTime().Date))
			{
				return global::a.A.A(global::a.A.Tools_FreeAt, text);
			}
			return global::a.A.A(global::a.A.Tools_FreeAtTomorrow, text);
		}

		private static DateTimeOffset A(DateTimeOffset P_0)
		{
			return new DateTimeOffset(P_0.UtcDateTime.Date.AddDays(1.0), TimeSpan.Zero);
		}
	}
	internal static class z
	{
		private static readonly TimeSpan m_A = TimeSpan.FromSeconds(5L);

		private static readonly TimeSpan a = TimeSpan.FromMilliseconds(100L);

		private static bool m_A;

		private static bool a;

		public static async Task A()
		{
			await Task.Delay(z.m_A).ConfigureAwait(continueOnCapturedContext: false);
			GC.Collect(2, GCCollectionMode.Forced, blocking: false);
			await Task.Delay(z.m_A).ConfigureAwait(continueOnCapturedContext: false);
			GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
		}

		public static async Task A(Func<bool> P_0, TimeSpan? P_1 = null)
		{
			if (z.m_A)
			{
				z.a = true;
				return;
			}
			z.m_A = true;
			try
			{
				while (true)
				{
					if (!P_0())
					{
						await Task.Delay(P_1 ?? z.m_A);
						continue;
					}
					z.a = false;
					await A();
					if (!z.a && P_0())
					{
						break;
					}
				}
				RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
				await Task.Delay(z.a);
				new HwndSource(0, 0, 0, 0, 0, string.Empty, IntPtr.Zero).Dispose();
				await Task.Delay(z.a);
			}
			finally
			{
				RenderOptions.ProcessRenderMode = RenderMode.Default;
				z.m_A = false;
			}
		}
	}
}

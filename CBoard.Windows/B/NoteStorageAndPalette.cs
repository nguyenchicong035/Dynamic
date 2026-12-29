using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Storage;
using a;

namespace B
{
	internal sealed class D(string Id, string Title, string? FolderId, string Body, IReadOnlyList<c> Checklist, DateTimeOffset UpdatedAt, DateTimeOffset? RemindAt, TimeSpan? DailyAt = null) : IEquatable<D>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private readonly IReadOnlyList<c> m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private readonly TimeSpan? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(D);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public string? FolderId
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

		public string Body
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = text;
			}
		}

		public IReadOnlyList<c> Checklist
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = readOnlyList;
			}
		}

		public DateTimeOffset UpdatedAt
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

		public DateTimeOffset? RemindAt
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

		public TimeSpan? DailyAt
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

		public D(string Id, string Title, string? FolderId, string Body, IReadOnlyList<c> Checklist, DateTimeOffset UpdatedAt, DateTimeOffset? RemindAt, TimeSpan? DailyAt = null)
		{
			this.m_A = Id;
			a = Title;
			B = FolderId;
			b = Body;
			this.m_A = Checklist;
			this.m_A = UpdatedAt;
			this.m_A = RemindAt;
			this.m_A = DailyAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adJ());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BI());
			P_0.Append((object?)Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adj());
			P_0.Append((object?)FolderId);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adK());
			P_0.Append((object?)Body);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adk());
			P_0.Append(Checklist);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adL());
			P_0.Append(UpdatedAt.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adl());
			P_0.Append(RemindAt.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adM());
			P_0.Append(DailyAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(D? P_0, D? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(D? P_0, D? P_1)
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<IReadOnlyList<c>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as D);
		}

		[CompilerGenerated]
		public bool Equals(D? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<IReadOnlyList<c>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<TimeSpan?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public D A()
		{
			return new D(this);
		}

		[CompilerGenerated]
		private D(D original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			b = original.b;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string? FolderId, out string P_3, out IReadOnlyList<c> P_4, out DateTimeOffset P_5, out DateTimeOffset? P_6, out TimeSpan? P_7)
		{
			P_0 = Id;
			P_1 = Title;
			FolderId = this.FolderId;
			P_3 = Body;
			P_4 = Checklist;
			P_5 = UpdatedAt;
			P_6 = RemindAt;
			P_7 = DailyAt;
		}
	}
	internal sealed class d(string path, ICompanionLog log)
	{
		private sealed class A
		{
			[CompilerGenerated]
			private List<global::B.D>? A;

			public List<global::B.D>? Notes
			{
				[CompilerGenerated]
				get
				{
					return A;
				}
				[CompilerGenerated]
				set
				{
					A = value;
				}
			}
		}

		[CompilerGenerated]
		private static class a
		{
			public static Func<char, bool> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class B
		{
			public static readonly B A = new B();

			public static Func<global::B.D, DateTimeOffset> A;

			public static Func<global::C.X, string> A;

			public static Func<global::B.D, DateTimeOffset?> A;

			internal DateTimeOffset A(global::B.D P_0)
			{
				return P_0.UpdatedAt;
			}

			internal string A(global::C.X P_0)
			{
				return P_0.Id;
			}

			internal DateTimeOffset? a(global::B.D P_0)
			{
				return P_0.RemindAt;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			internal bool A(global::B.D P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public string A;

			internal bool A(global::B.D P_0)
			{
				return P_0.FolderId == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public string A;

			internal bool A(global::B.D P_0)
			{
				return P_0.FolderId == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public global::B.D A;

			internal bool A(global::B.D P_0)
			{
				return P_0.Id == this.A.Id;
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public string A;

			internal bool A(global::B.D P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public HashSet<string> A;

			internal bool A(global::B.D P_0)
			{
				string folderId = P_0.FolderId;
				if (folderId != null)
				{
					return !this.A.Contains(folderId);
				}
				return false;
			}

			internal global::B.D a(global::B.D P_0)
			{
				string folderId = P_0.FolderId;
				if (folderId == null || this.A.Contains(folderId))
				{
					return P_0;
				}
				global::B.D obj = P_0.A();
				obj.FolderId = null;
				return obj;
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public DateTimeOffset A;

			internal bool A(global::B.D P_0)
			{
				return P_0.RemindAt <= this.A;
			}
		}

		[CompilerGenerated]
		private sealed class F
		{
			public string A;

			internal bool A(global::B.D P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private string m_A = path;

		[CompilerGenerated]
		private ICompanionLog m_A = log;

		public const string a = "notes.bin";

		public static readonly TimeSpan A = TimeSpan.FromMinutes(10L);

		public const string B = "note-images";

		private const string m_b = "notes";

		private const string m_C = "note-images";

		private IReadOnlyList<global::C.X> m_A = Array.Empty<global::C.X>();

		private List<global::B.D> m_A = new List<global::B.D>();

		[CompilerGenerated]
		private Action? m_A;

		public IReadOnlyList<global::C.X> Folders => this.m_A;

		public IReadOnlyList<global::B.D> Notes => this.m_A;

		public bool IsFull
		{
			get
			{
				int? maxNotes = global::C.e.MaxNotes;
				if (maxNotes.HasValue)
				{
					int valueOrDefault = maxNotes.GetValueOrDefault();
					return this.m_A.Count >= valueOrDefault;
				}
				return false;
			}
		}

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
				if (File.Exists(this.path))
				{
					A a2 = JsonSerializer.Deserialize<A>(DpapiProtector.Unprotect(File.ReadAllBytes(this.path), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adm()));
					if (a2 != null)
					{
						this.m_A = a2.Notes ?? new List<global::B.D>();
					}
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adN(), ex);
			}
		}

		public global::B.D? A(string P_0)
		{
			return this.m_A.Find((global::B.D d2) => d2.Id == P_0);
		}

		public IEnumerable<global::B.D> a(string? folderId)
		{
			return from P_0 in this.m_A
				where P_0.FolderId == folderId
				orderby P_0.UpdatedAt descending
				select P_0;
		}

		public int B(string? P_0)
		{
			return this.m_A.Count((global::B.D d2) => d2.FolderId == P_0);
		}

		public bool A(global::B.D P_0, IReadOnlyList<byte[]>? images = null)
		{
			int num = this.m_A.FindIndex((global::B.D d2) => d2.Id == P_0.Id);
			if (num >= 0)
			{
				this.m_A[num] = P_0;
			}
			else
			{
				if (IsFull)
				{
					return false;
				}
				this.m_A.Add(P_0);
			}
			if (images != null)
			{
				A(P_0.Id, images);
			}
			a();
			return true;
		}

		public void b(string P_0)
		{
			if (this.m_A.RemoveAll((global::B.D d2) => d2.Id == P_0) > 0)
			{
				A(P_0, Array.Empty<byte[]>());
				a();
			}
		}

		public IReadOnlyList<byte[]> C(string P_0)
		{
			try
			{
				string text = c(P_0);
				return (text != null && File.Exists(text)) ? (JsonSerializer.Deserialize<List<byte[]>>(DpapiProtector.Unprotect(File.ReadAllBytes(text), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adn())) ?? new List<byte[]>()) : new List<byte[]>();
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adO(), ex);
				return Array.Empty<byte[]>();
			}
		}

		private string? c(string P_0)
		{
			if (P_0.Length != 32 || !P_0.All(Uri.IsHexDigit))
			{
				return null;
			}
			return Path.Combine(Path.GetDirectoryName(this.path), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adn(), P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ado());
		}

		private void A(string P_0, IReadOnlyList<byte[]> P_1)
		{
			string text = c(P_0);
			if (text == null)
			{
				return;
			}
			try
			{
				if (P_1.Count == 0)
				{
					if (File.Exists(text))
					{
						File.Delete(text);
					}
				}
				else
				{
					byte[] bytes = DpapiProtector.Protect(JsonSerializer.SerializeToUtf8Bytes(P_1), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adn());
					Directory.CreateDirectory(Path.GetDirectoryName(text));
					string text2 = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP();
					File.WriteAllBytes(text2, bytes);
					File.Move(text2, text, overwrite: true);
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adp(), ex);
			}
		}

		public void A(IEnumerable<global::C.X> P_0)
		{
			this.m_A = P_0.ToList();
			HashSet<string> A = this.m_A.Select((global::C.X x2) => x2.Id).ToHashSet<string>(StringComparer.Ordinal);
			if (this.m_A.Any(delegate(global::B.D d2)
			{
				string folderId = d2.FolderId;
				return folderId != null && !A.Contains(folderId);
			}))
			{
				this.m_A = this.m_A.Select(delegate(global::B.D d2)
				{
					string folderId = d2.FolderId;
					if (folderId != null && !A.Contains(folderId))
					{
						global::B.D obj = d2.A();
						obj.FolderId = null;
						return obj;
					}
					return d2;
				}).ToList();
				a();
			}
			else
			{
				this.m_A?.Invoke();
			}
		}

		public global::B.D? A(DateTimeOffset P_0)
		{
			DateTime date = P_0.ToLocalTime().Date;
			bool flag = false;
			for (int num = 0; num < this.m_A.Count; num++)
			{
				global::B.D d2 = this.m_A[num];
				if ((object)d2 == null)
				{
					continue;
				}
				TimeSpan? dailyAt = d2.DailyAt;
				if (dailyAt.HasValue)
				{
					TimeSpan valueOrDefault = dailyAt.GetValueOrDefault();
					DateTimeOffset? remindAt = d2.RemindAt;
					if (remindAt.HasValue && remindAt.GetValueOrDefault().ToLocalTime().Date < date)
					{
						List<global::B.D> list = this.m_A;
						int index = num;
						global::B.D obj = this.m_A[num].A();
						obj.RemindAt = A(date, valueOrDefault);
						list[index] = obj;
						flag = true;
					}
				}
			}
			if (flag)
			{
				a();
			}
			return this.m_A.Where((global::B.D d3) => d3.RemindAt <= P_0).MinBy((global::B.D d3) => d3.RemindAt);
		}

		public void A(string P_0, DateTimeOffset P_1)
		{
			A(P_0, (DateTimeOffset?)(P_1 + global::B.d.A));
		}

		public void a(string P_0, DateTimeOffset P_1)
		{
			TimeSpan? timeSpan = A(P_0)?.DailyAt;
			DateTimeOffset? obj;
			if (timeSpan.HasValue)
			{
				TimeSpan valueOrDefault = timeSpan.GetValueOrDefault();
				obj = A(valueOrDefault, P_1);
			}
			else
			{
				obj = null;
			}
			A(P_0, obj);
		}

		public static DateTimeOffset A(TimeSpan P_0, DateTimeOffset P_1)
		{
			DateTime date = P_1.ToLocalTime().Date;
			DateTimeOffset dateTimeOffset = A(date, P_0);
			if (!(dateTimeOffset > P_1))
			{
				return A(date.AddDays(1.0), P_0);
			}
			return dateTimeOffset;
		}

		private static DateTimeOffset A(DateTime P_0, TimeSpan P_1)
		{
			return new DateTimeOffset(DateTime.SpecifyKind(P_0 + P_1, DateTimeKind.Local)).ToUniversalTime();
		}

		private void A(string P_0, DateTimeOffset? P_1)
		{
			int num = this.m_A.FindIndex((global::B.D d2) => d2.Id == P_0);
			if (num >= 0)
			{
				List<global::B.D> list = this.m_A;
				global::B.D obj = this.m_A[num].A();
				obj.RemindAt = P_1;
				list[num] = obj;
				a();
			}
		}

		private void a()
		{
			try
			{
				byte[] bytes = DpapiProtector.Protect(JsonSerializer.SerializeToUtf8Bytes(new A
				{
					Notes = this.m_A
				}), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adm());
				Directory.CreateDirectory(Path.GetDirectoryName(this.path));
				string text = this.path + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP();
				File.WriteAllBytes(text, bytes);
				File.Move(text, this.path, overwrite: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adQ(), ex);
			}
			this.m_A?.Invoke();
		}
	}
}
namespace b
{
	internal static class D
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			internal string A()
			{
				return global::a.A.MusicTheme_None;
			}

			internal string a()
			{
				return global::a.A.MusicTheme_Eq;
			}

			internal string B()
			{
				return global::a.A.MusicTheme_Breathe;
			}

			internal string b()
			{
				return global::a.A.MusicTheme_Retro;
			}

			internal string C()
			{
				return global::a.A.MusicTheme_Drop;
			}

			internal string c()
			{
				return global::a.A.MusicTheme_Neon;
			}

			internal string D()
			{
				return global::a.A.MusicTheme_Aurora;
			}

			internal string d()
			{
				return global::a.A.MusicTheme_Bolt;
			}

			internal string E()
			{
				return global::a.A.MusicTheme_Wave;
			}

			internal string e()
			{
				return global::a.A.MusicTheme_Marquee;
			}

			internal string F()
			{
				return global::a.A.MusicTheme_Spark;
			}

			internal string f()
			{
				return global::a.A.MusicTheme_Pulse;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			internal bool A(c P_0)
			{
				return P_0.Id == this.A;
			}
		}

		public const string A = "none";

		public const string a = "neon";

		public static readonly IReadOnlyList<c> A = new e<c>(new c[12]
		{
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl(), () => global::a.A.MusicTheme_None),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF(), () => global::a.A.MusicTheme_Eq),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC(), () => global::a.A.MusicTheme_Breathe),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf(), () => global::a.A.MusicTheme_Retro),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE(), () => global::a.A.MusicTheme_Drop),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR(), () => global::a.A.MusicTheme_Neon),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc(), () => global::a.A.MusicTheme_Aurora),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb(), () => global::a.A.MusicTheme_Bolt),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe(), () => global::a.A.MusicTheme_Wave),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD(), () => global::a.A.MusicTheme_Marquee),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd(), () => global::a.A.MusicTheme_Spark),
			new c(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG(), () => global::a.A.MusicTheme_Pulse)
		});

		public static c? A(string? P_0)
		{
			return D.A.FirstOrDefault((c c2) => c2.Id == P_0);
		}

		public static string a(string? id)
		{
			return A(id)?.Id ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR();
		}

		public static bool A(w P_0)
		{
			if (P_0.MusicThemeNeonApplied)
			{
				return false;
			}
			P_0.MusicThemeNeonApplied = true;
			if (P_0.MusicTheme == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF())
			{
				P_0.MusicTheme = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR();
			}
			return true;
		}
	}
	internal sealed class d(bool Light, Color Bg, Color Fill2) : IEquatable<d>
	{
		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly Color m_A;

		[CompilerGenerated]
		private readonly Color a;

		public static readonly d A = new d(Light: false, Color.FromRgb(17, 17, 20), Color.FromArgb(36, byte.MaxValue, byte.MaxValue, byte.MaxValue));

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(d);
			}
		}

		public bool Light
		{
			[CompilerGenerated]
			get
			{
				return this.Light;
			}
			[CompilerGenerated]
			init
			{
				this.Light = flag;
			}
		}

		public Color Bg
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = color;
			}
		}

		public Color Fill2
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = color;
			}
		}

		public Color Sky
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(127, 166, 245);
				}
				return Color.FromRgb(59, 111, 216);
			}
		}

		public Color Accent
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(61, 111, 232);
				}
				return Color.FromRgb(36, 87, 197);
			}
		}

		public Color BoltCore
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(242, 248, byte.MaxValue);
				}
				return Color.FromRgb(30, 79, 216);
			}
		}

		public Color BoltGlow
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(127, 184, byte.MaxValue);
				}
				return Color.FromRgb(156, 194, byte.MaxValue);
			}
		}

		public Color BoltBg
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(27, 42, 74);
				}
				return Color.FromRgb(232, 240, byte.MaxValue);
			}
		}

		public Color WaveBack
		{
			get
			{
				if (!Light)
				{
					return Color.FromArgb(128, 30, 90, 138);
				}
				return Color.FromArgb(191, 191, 227, byte.MaxValue);
			}
		}

		public Color WaveFront
		{
			get
			{
				if (!Light)
				{
					return Color.FromArgb(140, 46, 134, 193);
				}
				return Color.FromArgb(140, 124, 196, 245);
			}
		}

		public Color WaveCrest
		{
			get
			{
				if (!Light)
				{
					return Color.FromArgb(230, 143, 211, byte.MaxValue);
				}
				return Color.FromArgb(204, 42, 127, 212);
			}
		}

		public Color Peak
		{
			get
			{
				if (!Light)
				{
					return Colors.White;
				}
				return Color.FromRgb(11, 28, 49);
			}
		}

		public double MarqueeOff
		{
			get
			{
				if (!Light)
				{
					return 0.13;
				}
				return 0.24;
			}
		}

		public Color Spark
		{
			get
			{
				if (!Light)
				{
					return Colors.White;
				}
				return Color.FromRgb(183, 121, 31);
			}
		}

		public Color SparkGlow
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(byte.MaxValue, 231, 163);
				}
				return Color.FromRgb(252, 231, 174);
			}
		}

		public Color Heart
		{
			get
			{
				if (!Light)
				{
					return Color.FromRgb(byte.MaxValue, 92, 122);
				}
				return Color.FromRgb(225, 29, 72);
			}
		}

		public Color HeartGlow
		{
			get
			{
				if (!Light)
				{
					return Color.FromArgb(89, byte.MaxValue, 92, 122);
				}
				return Color.FromArgb(51, 225, 29, 72);
			}
		}

		public double AuroraK
		{
			get
			{
				if (!Light)
				{
					return 1.0;
				}
				return 0.8;
			}
		}

		public d(bool Light, Color Bg, Color Fill2)
		{
			this.m_A = Light;
			this.m_A = Bg;
			a = Fill2;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIM());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIm());
			P_0.Append(Light.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIN());
			P_0.Append(Bg.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIn());
			P_0.Append(Fill2.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIO());
			P_0.Append(Sky.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIo());
			P_0.Append(Accent.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIP());
			P_0.Append(BoltCore.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIp());
			P_0.Append(BoltGlow.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIQ());
			P_0.Append(BoltBg.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIq());
			P_0.Append(WaveBack.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIR());
			P_0.Append(WaveFront.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIr());
			P_0.Append(WaveCrest.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIS());
			P_0.Append(Peak.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIs());
			P_0.Append(MarqueeOff.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIT());
			P_0.Append(Spark.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIt());
			P_0.Append(SparkGlow.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIU());
			P_0.Append(Heart.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIu());
			P_0.Append(HeartGlow.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIV());
			P_0.Append(AuroraK.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(d? P_0, d? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(d? P_0, d? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Light)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as d);
		}

		[CompilerGenerated]
		public bool Equals(d? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.Light, other.Light) && EqualityComparer<Color>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<Color>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public d A()
		{
			return new d(this);
		}

		[CompilerGenerated]
		private d(d original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out bool P_0, out Color P_1, out Color P_2)
		{
			P_0 = Light;
			P_1 = Bg;
			P_2 = Fill2;
		}
	}
}

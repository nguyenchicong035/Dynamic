using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class AgentHistory(string claudeRoot, string codexRoot)
{
	internal sealed class A(string Ref, string Agent, string Path, long WriteAt, long Length, long WriteTicks) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly long a;

		[CompilerGenerated]
		private readonly long B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public string Ref
		{
			[CompilerGenerated]
			get
			{
				return this.Ref;
			}
			[CompilerGenerated]
			init
			{
				this.Ref = text;
			}
		}

		public string Agent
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

		public string Path
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = b;
			}
		}

		public long WriteAt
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

		public long Length
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public long WriteTicks
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = b;
			}
		}

		public A(string Ref, string Agent, string Path, long WriteAt, long Length, long WriteTicks)
		{
			this.m_A = Ref;
			this.a = Agent;
			this.B = Path;
			this.m_A = WriteAt;
			a = Length;
			B = WriteTicks;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ng());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KP());
			P_0.Append((object?)Ref);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GQ());
			P_0.Append((object?)Agent);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dr());
			P_0.Append((object?)Path);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nH());
			P_0.Append(WriteAt.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nh());
			P_0.Append(Length.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nI());
			P_0.Append(WriteTicks.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Ref)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Ref, other.Ref) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(a, other.a))
				{
					return EqualityComparer<long>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out long P_3, out long P_4, out long P_5)
		{
			P_0 = Ref;
			P_1 = Agent;
			P_2 = Path;
			P_3 = WriteAt;
			P_4 = Length;
			P_5 = WriteTicks;
		}
	}

	private sealed class a(string? Project, string? Title, long At, long Start, bool Exclude, string? Prompt = null) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? m_a;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly long m_a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public string? Project
		{
			[CompilerGenerated]
			get
			{
				return this.Project;
			}
			[CompilerGenerated]
			init
			{
				this.Project = text;
			}
		}

		public string? Title
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			init
			{
				this.m_a = text;
			}
		}

		public long At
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

		public long Start
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = num;
			}
		}

		public bool Exclude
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

		public string? Prompt
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = b;
			}
		}

		public a(string? Project, string? Title, long At, long Start, bool Exclude, string? Prompt = null)
		{
			this.m_A = Project;
			this.m_a = Title;
			this.m_A = At;
			m_a = Start;
			this.m_A = Exclude;
			B = Prompt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ni());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nJ());
			P_0.Append((object?)Project);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nj());
			P_0.Append((object?)Title);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BU());
			P_0.Append(At.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nK());
			P_0.Append(Start.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nk());
			P_0.Append(Exclude.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nL());
			P_0.Append((object?)Prompt);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(a? P_0, a? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(a? P_0, a? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Project)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as a);
		}

		[CompilerGenerated]
		public bool Equals(a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Project, other.Project) && EqualityComparer<string>.Default.Equals(this.m_a, other.m_a) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(m_a, other.m_a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public a A()
		{
			return new a(this);
		}

		[CompilerGenerated]
		private a(a original)
		{
			this.m_A = original.m_A;
			this.m_a = original.m_a;
			this.m_A = original.m_A;
			m_a = original.m_a;
			this.m_A = original.m_A;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out long P_2, out long P_3, out bool P_4, out string? P_5)
		{
			P_0 = Project;
			P_1 = Title;
			P_2 = At;
			P_3 = Start;
			P_4 = Exclude;
			P_5 = Prompt;
		}
	}

	private sealed class B(long WriteTicks, long Length, a Details) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly long a;

		[CompilerGenerated]
		private readonly a m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		public long WriteTicks
		{
			[CompilerGenerated]
			get
			{
				return this.WriteTicks;
			}
			[CompilerGenerated]
			init
			{
				this.WriteTicks = num;
			}
		}

		public long Length
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public a Details
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public B(long WriteTicks, long Length, a Details)
		{
			this.m_A = WriteTicks;
			a = Length;
			this.m_A = Details;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nl());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nM());
			P_0.Append(WriteTicks.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nh());
			P_0.Append(Length.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nm());
			P_0.Append(Details);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(B? P_0, B? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(B? P_0, B? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.WriteTicks)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<AgentHistory.a>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as B);
		}

		[CompilerGenerated]
		public bool Equals(B? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.WriteTicks, other.WriteTicks) && EqualityComparer<long>.Default.Equals(a, other.a))
				{
					return EqualityComparer<AgentHistory.a>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public B A()
		{
			return new B(this);
		}

		[CompilerGenerated]
		private B(B original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out long P_0, out long P_1, out a P_2)
		{
			P_0 = WriteTicks;
			P_1 = Length;
			P_2 = Details;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Func<JsonObject, long> A;

		public static Func<JsonObject, string> A;

		public static Func<KeyValuePair<string, (DateTimeOffset At, string Name)>, string> A;

		public static Func<KeyValuePair<string, (DateTimeOffset At, string Name)>, string> a;

		internal long A(JsonObject P_0)
		{
			return P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>();
		}

		internal string a(JsonObject P_0)
		{
			return P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()].GetValue<string>();
		}

		internal string A(KeyValuePair<string, (DateTimeOffset At, string Name)> p)
		{
			return p.Key;
		}

		internal string a(KeyValuePair<string, (DateTimeOffset At, string Name)> p)
		{
			return p.Value.Name;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct C
	{
		public List<A> A;
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		public string a;

		public AgentHistory A;

		public Stopwatch A;

		public Dictionary<string, string> A;

		public ConcurrentBag<JsonObject> A;

		internal JsonObject A(JsonArray P_0, string? cursor)
		{
			return new JsonObject
			{
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nf()] = P_0,
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BI()] = cursor,
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.nN()] = new JsonObject
				{
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BI()] = this.A,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()] = a
				}
			};
		}

		internal (List<AgentHistory.A>, Dictionary<string, string>) A()
		{
			return (this.A.B(a), (a == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi()) ? new Dictionary<string, string>() : this.A.a());
		}

		internal async ValueTask A(AgentHistory.A P_0, CancellationToken P_1)
		{
			a a = await this.A.A(P_0, this.A.PageBudget - this.A.Elapsed).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)a != null && !a.Exclude)
			{
				string text = ((P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()) ? this.A.GetValueOrDefault(P_0.Ref) : a.Title);
				this.A.Add(new JsonObject
				{
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()] = P_0.Ref,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()] = P_0.Agent,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oU()] = a.Project,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gt()] = AgentHistory.A(text ?? a.Prompt, 200),
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()] = a.At,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jJ()] = a.Start
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public long A;

		public string A;

		internal bool A(JsonObject P_0)
		{
			if (P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>() >= this.A)
			{
				if (P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>() == this.A)
				{
					return string.CompareOrdinal(P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()].GetValue<string>(), this.A) < 0;
				}
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public AgentHistory A;

		public string A;

		public Func<A, bool> A;

		internal A A()
		{
			return this.A.B().FirstOrDefault((A P_0) => P_0.Ref == this.A);
		}

		internal bool A(A P_0)
		{
			return P_0.Ref == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public AgentHistory A;

		public AgentHistory.A A;

		internal async Task<a>? A()
		{
			await this.A.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			a a = null;
			try
			{
				a = this.A.A(this.A);
				return a;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return null;
			}
			finally
			{
				this.A.m_A.Release();
				lock (this.A.m_A)
				{
					if ((object)a != null)
					{
						this.A.m_A[this.A.Path] = new B(this.A.WriteTicks, this.A.Length, a);
					}
					this.A.m_A.Remove(this.A.Path);
				}
			}
		}
	}

	[CompilerGenerated]
	private string m_A = claudeRoot;

	[CompilerGenerated]
	private string m_a = codexRoot;

	private readonly object m_A = new object();

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(8);

	private readonly Dictionary<string, B> m_A = new Dictionary<string, B>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, Task<a?>> m_A = new Dictionary<string, Task<a>>(StringComparer.OrdinalIgnoreCase);

	private (long At, long Length)? m_A;

	private Dictionary<string, string> m_A = new Dictionary<string, string>();

	[CompilerGenerated]
	private Action<string>? m_A;

	[CompilerGenerated]
	private TimeSpan m_A = TimeSpan.FromSeconds(2L);

	[CompilerGenerated]
	private TimeSpan m_a = TimeSpan.FromSeconds(7L);

	internal const int A = 1048576;

	private const int m_a = 262144;

	internal Action<string>? BeforeOpen
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = value;
		}
	}

	internal TimeSpan DetailWait
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = timeSpan;
		}
	}

	internal TimeSpan PageBudget
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		set
		{
			this.m_a = timeSpan;
		}
	}

	internal Task A()
	{
		lock (this.m_A)
		{
			return Task.WhenAll(this.m_A.Values.ToArray());
		}
	}

	internal static bool A(string P_0)
	{
		return Regex.IsMatch(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FT(), RegexOptions.CultureInvariant);
	}

	internal static bool a(string P_0)
	{
		return Regex.IsMatch(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ft(), RegexOptions.CultureInvariant);
	}

	private static string A(JsonNode P_0)
	{
		return P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>().ToString(CultureInfo.InvariantCulture) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FU() + P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()].GetValue<string>();
	}

	private List<A> B(string? agent = null)
	{
		C c = default(C);
		c.A = new List<A>();
		EnumerationOptions enumerationOptions = new EnumerationOptions
		{
			IgnoreInaccessible = true,
			AttributesToSkip = FileAttributes.ReparsePoint
		};
		if ((agent == null || agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi()) ? true : false)
		{
			string path = Path.Combine(this.claudeRoot, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fu());
			try
			{
				if (Directory.Exists(path))
				{
					string[] directories = Directory.GetDirectories(path, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EC(), enumerationOptions);
					for (int i = 0; i < directories.Length; i++)
					{
						foreach (string item in A(directories[i], _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FV()))
						{
							A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi(), ref c);
						}
					}
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}
		if ((agent == null || agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()) ? true : false)
		{
			foreach (string item2 in A(Path.Combine(this.codexRoot, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bg()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fv(), true))
			{
				A(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ(), ref c);
			}
		}
		return c.A;
	}

	public async Task<JsonObject> PageAsync(string? before, string? agent)
	{
		c CS_0024_003C_003E8__locals25 = new c();
		CS_0024_003C_003E8__locals25.A = before;
		CS_0024_003C_003E8__locals25.a = agent;
		CS_0024_003C_003E8__locals25.A = this;
		CS_0024_003C_003E8__locals25.A = Stopwatch.StartNew();
		(List<A>, Dictionary<string, string>) tuple = await Task.Run(() => (CS_0024_003C_003E8__locals25.A.B(CS_0024_003C_003E8__locals25.a), (CS_0024_003C_003E8__locals25.a == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi()) ? new Dictionary<string, string>() : CS_0024_003C_003E8__locals25.A.a())).ConfigureAwait(continueOnCapturedContext: false);
		List<A> item = tuple.Item1;
		CS_0024_003C_003E8__locals25.A = tuple.Item2;
		CS_0024_003C_003E8__locals25.A = new ConcurrentBag<JsonObject>();
		await Parallel.ForEachAsync(item, new ParallelOptions
		{
			MaxDegreeOfParallelism = 8
		}, async delegate(A P_0, CancellationToken P_1)
		{
			a a = await CS_0024_003C_003E8__locals25.A.A(P_0, CS_0024_003C_003E8__locals25.A.PageBudget - CS_0024_003C_003E8__locals25.A.Elapsed).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)a != null && !a.Exclude)
			{
				string text = ((P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()) ? CS_0024_003C_003E8__locals25.A.GetValueOrDefault(P_0.Ref) : a.Title);
				CS_0024_003C_003E8__locals25.A.Add(new JsonObject
				{
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()] = P_0.Ref,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf()] = P_0.Agent,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oU()] = a.Project,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gt()] = AgentHistory.A(text ?? a.Prompt, 200),
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()] = a.At,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jJ()] = a.Start
				});
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		List<JsonObject> list = CS_0024_003C_003E8__locals25.A.OrderByDescending((JsonObject P_0) => P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>()).ThenByDescending<JsonObject, string>((JsonObject P_0) => P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()].GetValue<string>(), StringComparer.Ordinal).ToList();
		if (CS_0024_003C_003E8__locals25.A != null)
		{
			int num = CS_0024_003C_003E8__locals25.A.IndexOf('_');
			if (!a(CS_0024_003C_003E8__locals25.A) || !long.TryParse(CS_0024_003C_003E8__locals25.A.AsSpan(0, num), out var A))
			{
				return CS_0024_003C_003E8__locals25.A(new JsonArray(), null);
			}
			string A2 = CS_0024_003C_003E8__locals25.A.Substring(num + 1);
			list = list.Where((JsonObject P_0) => P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>() < A || (P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb()].GetValue<long>() == A && string.CompareOrdinal(P_0[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk()].GetValue<string>(), A2) < 0)).ToList();
		}
		JsonArray jsonArray = new JsonArray();
		int num2 = 0;
		foreach (JsonObject item2 in list.Take(50))
		{
			string cursor = ((jsonArray.Count + 1 < list.Count) ? AgentHistory.A(item2) : null);
			int num3 = Encoding.UTF8.GetByteCount(AgentRelay.A(item2)) + ((jsonArray.Count != 0) ? 1 : 0);
			if (Encoding.UTF8.GetByteCount(AgentRelay.A(CS_0024_003C_003E8__locals25.A(new JsonArray(), cursor))) + num2 + num3 >= 65536)
			{
				return CS_0024_003C_003E8__locals25.A(jsonArray, AgentHistory.A(jsonArray[jsonArray.Count - 1]));
			}
			jsonArray.Add(item2);
			num2 += num3;
		}
		object cursor2;
		if (jsonArray.Count >= list.Count)
		{
			cursor2 = null;
		}
		else
		{
			cursor2 = AgentHistory.A(jsonArray[jsonArray.Count - 1]);
		}
		return CS_0024_003C_003E8__locals25.A(jsonArray, (string?)cursor2);
	}

	internal async Task<A?> b(string P_0)
	{
		if (!A(P_0))
		{
			return null;
		}
		A a = await Task.Run(() => B().FirstOrDefault((A a3) => a3.Ref == P_0)).ConfigureAwait(continueOnCapturedContext: false);
		bool flag = (object)a != null;
		if (flag)
		{
			a a2 = await A(a, DetailWait).ConfigureAwait(continueOnCapturedContext: false);
			flag = (object)a2 != null && !a2.Exclude;
		}
		return flag ? a : null;
	}

	private async Task<a?> A(A P_0, TimeSpan P_1)
	{
		Task<a> value2;
		lock (this.m_A)
		{
			if (this.m_A.TryGetValue(P_0.Path, out B value) && value.WriteTicks == P_0.WriteTicks && value.Length == P_0.Length)
			{
				return value.Details;
			}
			if (!this.m_A.TryGetValue(P_0.Path, out value2))
			{
				value2 = Task.Run(async delegate
				{
					await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
					a a = null;
					try
					{
						a = A(P_0);
						return a;
					}
					catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
					{
						return (a)null;
					}
					finally
					{
						this.m_A.Release();
						lock (this.m_A)
						{
							if ((object)a != null)
							{
								this.m_A[P_0.Path] = new B(P_0.WriteTicks, P_0.Length, a);
							}
							this.m_A.Remove(P_0.Path);
						}
					}
				});
				this.m_A[P_0.Path] = value2;
			}
		}
		TimeSpan timeSpan = ((P_1 < DetailWait) ? P_1 : DetailWait);
		try
		{
			return await value2.WaitAsync((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (TimeoutException)
		{
			lock (this.m_A)
			{
				B value3;
				return this.m_A.TryGetValue(P_0.Path, out value3) ? value3.Details : new a(null, null, P_0.WriteAt, P_0.WriteAt, Exclude: false);
			}
		}
	}

	private a A(A P_0)
	{
		BeforeOpen?.Invoke(P_0.Path);
		using FileStream fileStream = new FileStream(P_0.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		long? num = null;
		long num2 = P_0.WriteAt;
		bool flag = false;
		bool flag2 = false;
		foreach (byte[] item in A(fileStream, 1048576))
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(item);
				JsonElement rootElement = jsonDocument.RootElement;
				if (rootElement.ValueKind == JsonValueKind.Object)
				{
					JsonElement jsonElement = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FW());
					long? num3 = num;
					if (!num3.HasValue)
					{
						num = A(rootElement);
					}
					if (text == null)
					{
						text = a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw()) ?? a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw());
					}
					bool flag3 = P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ() && a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FX();
					if (flag3)
					{
						JsonValueKind valueKind = A(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fx()).ValueKind;
						bool flag4 = ((valueKind == JsonValueKind.Undefined || valueKind == JsonValueKind.Null) ? true : false);
						flag3 = !flag4;
					}
					if (flag3)
					{
						flag2 = true;
						break;
					}
					(string, string, bool) tuple = AgentTranscript.A(rootElement, P_0.Agent);
					flag |= tuple.Item3;
					if (text2 == null)
					{
						(text2, _, _) = tuple;
					}
					if (text3 == null)
					{
						text3 = tuple.Item2;
					}
					if (text2 != null)
					{
						break;
					}
				}
			}
			catch (Exception ex) when (((ex is JsonException || ex is InvalidOperationException || ex is FormatException || ex is OverflowException) ? 1 : 0) != 0)
			{
			}
		}
		fileStream.Position = Math.Max(0L, fileStream.Length - 262144);
		bool flag5 = fileStream.Position != 0;
		if (flag5)
		{
			fileStream.Position--;
			flag5 = fileStream.ReadByte() != 10;
		}
		foreach (byte[] item2 in A(fileStream, 262144))
		{
			if (flag5)
			{
				flag5 = false;
				continue;
			}
			try
			{
				using JsonDocument jsonDocument2 = JsonDocument.Parse(item2);
				JsonElement rootElement2 = jsonDocument2.RootElement;
				num2 = A(rootElement2) ?? num2;
				if (P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi() && a(rootElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FY())
				{
					text4 = a(rootElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fy()) ?? text4;
				}
				if (P_0.Agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi() && a(rootElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FZ())
				{
					text5 = a(rootElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fz()) ?? text5;
				}
			}
			catch (JsonException)
			{
			}
		}
		return new a(A(text?.TrimEnd('/', '\\').Split((ReadOnlySpan<char>)new char[2] { '/', '\\' }).LastOrDefault(), 100), A(text4 ?? text5, 200), num2, num ?? num2, flag2 || (fileStream.Length <= 1048576 && !flag), A(text2 ?? text3, 200));
	}

	private Dictionary<string, string> a()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(this.codexRoot, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fA()));
			if (!fileInfo.Exists)
			{
				return new Dictionary<string, string>();
			}
			(long, long) tuple = (fileInfo.LastWriteTimeUtc.Ticks, fileInfo.Length);
			(long, long)? tuple2 = this.m_A;
			(long, long) tuple3 = tuple;
			bool hasValue = tuple2.HasValue;
			if (!hasValue)
			{
				goto IL_009a;
			}
			if (hasValue)
			{
				(long, long) valueOrDefault = tuple2.GetValueOrDefault();
				if (valueOrDefault.Item1 != tuple3.Item1 || valueOrDefault.Item2 != tuple3.Item2)
				{
					goto IL_009a;
				}
			}
			goto IL_01e3;
			IL_01e3:
			return this.m_A;
			IL_009a:
			Dictionary<string, (DateTimeOffset, string)> dictionary = new Dictionary<string, (DateTimeOffset, string)>();
			using (FileStream stream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				using StreamReader streamReader = new StreamReader(stream);
				while (true)
				{
					string text = streamReader.ReadLine();
					if (text == null)
					{
						break;
					}
					try
					{
						using JsonDocument jsonDocument = JsonDocument.Parse(text);
						JsonElement rootElement = jsonDocument.RootElement;
						string text2 = a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
						if (text2 != null)
						{
							string text3 = a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fa());
							if (text3 != null && DateTimeOffset.TryParse(a(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fB()), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result) && (!dictionary.TryGetValue(text2, out var value) || result >= value.Item1))
							{
								dictionary[text2] = (result, text3);
							}
						}
					}
					catch (JsonException)
					{
					}
				}
				this.m_A = dictionary.ToDictionary<KeyValuePair<string, (DateTimeOffset, string)>, string, string>((KeyValuePair<string, (DateTimeOffset At, string Name)> p) => p.Key, (KeyValuePair<string, (DateTimeOffset At, string Name)> p) => p.Value.Name);
				this.m_A = tuple;
			}
			goto IL_01e3;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return new Dictionary<string, string>();
		}
	}

	private static IEnumerable<byte[]> A(FileStream P_0, int P_1)
	{
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[8192];
		int num = P_1;
		while (num > 0)
		{
			int num2 = P_0.Read(array, 0, Math.Min(array.Length, num));
			if (num2 == 0)
			{
				break;
			}
			num -= num2;
			for (int i = 0; i < num2; i++)
			{
				if (array[i] == 10)
				{
					yield return memoryStream.ToArray();
					memoryStream.SetLength(0L);
				}
				else
				{
					memoryStream.WriteByte(array[i]);
				}
			}
		}
	}

	private static JsonElement A(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value))
		{
			return default(JsonElement);
		}
		return value;
	}

	private static string? a(JsonElement P_0, string P_1)
	{
		JsonElement jsonElement = A(P_0, P_1);
		if (jsonElement.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return jsonElement.GetString();
	}

	private static long? A(JsonElement P_0)
	{
		if (!DateTimeOffset.TryParse(a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fb()) ?? a(A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FW()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fb()), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result.ToUnixTimeMilliseconds();
	}

	private static string? A(string? P_0, int P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		P_0 = Regex.Replace(P_0.Trim(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fC(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF());
		if (P_0.Length <= P_1)
		{
			return P_0;
		}
		int num = P_1 - 1;
		if (char.IsHighSurrogate(P_0[num - 1]))
		{
			num--;
		}
		return P_0.Substring(0, num) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fc();
	}

	[CompilerGenerated]
	internal static void A(string P_0, string P_1, ref C P_2)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(P_0);
		string text = ((P_1 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi()) ? fileNameWithoutExtension : Regex.Match(fileNameWithoutExtension, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fD()).Groups[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd()].Value);
		if (!A(text))
		{
			return;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(P_0);
			P_2.A.Add(new A(text, P_1, P_0, new DateTimeOffset(fileInfo.LastWriteTimeUtc).ToUnixTimeMilliseconds(), fileInfo.Length, fileInfo.LastWriteTimeUtc.Ticks));
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}

	[CompilerGenerated]
	internal static IEnumerable<string> A(string P_0, string P_1, bool P_2 = false)
	{
		if (!Directory.Exists(P_0))
		{
			return Array.Empty<string>();
		}
		try
		{
			return Directory.GetFiles(P_0, P_1, new EnumerationOptions
			{
				IgnoreInaccessible = true,
				AttributesToSkip = FileAttributes.ReparsePoint,
				RecurseSubdirectories = P_2
			});
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return Array.Empty<string>();
		}
	}
}

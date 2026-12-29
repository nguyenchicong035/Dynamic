using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Island;

namespace B
{
	internal readonly struct N : IEquatable<N>
	{
		[CompilerGenerated]
		private readonly ConnectivityKind m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		public ConnectivityKind Kind
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = connectivityKind;
			}
		}

		public bool Connected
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

		public N(ConnectivityKind Kind, bool Connected)
		{
			this.m_A = Kind;
			this.m_A = Connected;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeX());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EM());
			P_0.Append(Kind.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeQ());
			P_0.Append(Connected.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(N P_0, N P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(N P_0, N P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<ConnectivityKind>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is N)
			{
				return Equals((N)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(N other)
		{
			if (EqualityComparer<ConnectivityKind>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out ConnectivityKind P_0, out bool P_1)
		{
			P_0 = Kind;
			P_1 = Connected;
		}
	}
	internal sealed class n
	{
		private readonly Dictionary<string, bool> m_A = new Dictionary<string, bool>(StringComparer.Ordinal);

		public bool? A(string P_0, bool P_1)
		{
			bool value;
			bool num = this.m_A.TryGetValue(P_0, out value);
			this.m_A[P_0] = P_1;
			if (!num || value == P_1)
			{
				return null;
			}
			return P_1;
		}

		public void A(string P_0)
		{
			this.m_A.Remove(P_0);
		}

		public bool A()
		{
			bool flag = false;
			foreach (string item in this.m_A.Keys.ToList())
			{
				flag |= this.m_A[item];
				this.m_A[item] = false;
			}
			return flag;
		}
	}
}
namespace b
{
	internal sealed class N(IReadOnlyList<m> Pets, int More, DateTimeOffset Started, int Version) : IEquatable<N>
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<m> m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(N);
			}
		}

		public IReadOnlyList<m> Pets
		{
			[CompilerGenerated]
			get
			{
				return this.Pets;
			}
			[CompilerGenerated]
			init
			{
				this.Pets = readOnlyList;
			}
		}

		public int More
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

		public DateTimeOffset Started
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

		public int Version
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

		public bool Burst => Pets.Count > 1;

		public N(IReadOnlyList<m> Pets, int More, DateTimeOffset Started, int Version)
		{
			this.m_A = Pets;
			this.m_A = More;
			this.m_A = Started;
			a = Version;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJp());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJQ());
			P_0.Append(Pets);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJq());
			P_0.Append(More.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJR());
			P_0.Append(Started.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJr());
			P_0.Append(Version.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJS());
			P_0.Append(Burst.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(N? P_0, N? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(N? P_0, N? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<m>>.Default.GetHashCode(this.Pets)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as N);
		}

		[CompilerGenerated]
		public bool Equals(N? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<m>>.Default.Equals(this.Pets, other.Pets) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<int>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public N A()
		{
			return new N(this);
		}

		[CompilerGenerated]
		private N(N original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out IReadOnlyList<m> P_0, out int P_1, out DateTimeOffset P_2, out int P_3)
		{
			P_0 = Pets;
			P_1 = More;
			P_2 = Started;
			P_3 = Version;
		}
	}
	internal sealed class n
	{
		[CompilerGenerated]
		private sealed class A
		{
			public M A;

			internal bool A(m P_0)
			{
				return P_0.From.Uid == this.A.Uid;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			internal bool A(m P_0)
			{
				return P_0.From.Uid == this.A;
			}
		}

		public static readonly TimeSpan A = TimeSpan.FromSeconds(3.3);

		public static readonly TimeSpan a = TimeSpan.FromSeconds(2.4);

		public static readonly TimeSpan B = TimeSpan.FromSeconds(3.8);

		private const int m_A = 3;

		private const int m_a = 3;

		private readonly List<m> m_A = new List<m>();

		private int B;

		[CompilerGenerated]
		private N? m_A;

		[CompilerGenerated]
		private bool m_A;

		public N? Current
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = n2;
			}
		}

		public IReadOnlyList<m> Waiting => this.m_A;

		public bool Held
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = flag;
			}
		}

		public DateTimeOffset? Ends
		{
			get
			{
				N current = Current;
				if ((object)current != null)
				{
					return current.Started + (current.Burst ? n.B : ((this.m_A.Count > 0) ? n.a : n.A));
				}
				return null;
			}
		}

		public void A(M P_0, string P_1, string P_2, DateTimeOffset P_3, int P_4 = 1)
		{
			if (!Held)
			{
				N current = Current;
				if ((object)current != null && !current.Burst && current.Pets[0].From.Uid == P_0.Uid)
				{
					m m2 = current.Pets[0];
					N obj = current.A();
					m obj2 = m2.A();
					obj2.From = P_0;
					obj2.Pet = P_1;
					obj2.Face = P_2;
					obj2.Count = m2.Count + P_4;
					obj.Pets = new global::A.f<m>(obj2);
					obj.Started = P_3;
					obj.Version = ++B;
					Current = obj;
					return;
				}
			}
			int num = this.m_A.FindIndex((m m3) => m3.From.Uid == P_0.Uid);
			if (num >= 0)
			{
				List<m> list = this.m_A;
				m obj3 = this.m_A[num].A();
				obj3.From = P_0;
				obj3.Pet = P_1;
				obj3.Face = P_2;
				obj3.Count = this.m_A[num].Count + P_4;
				list[num] = obj3;
			}
			else
			{
				this.m_A.Add(new m(P_0, P_1, P_2, P_4));
			}
			A(P_3);
		}

		public void A(bool P_0, DateTimeOffset P_1)
		{
			Held = P_0;
			A(P_1);
		}

		public bool A(DateTimeOffset P_0)
		{
			N current = Current;
			DateTimeOffset? ends = Ends;
			if (ends.HasValue)
			{
				DateTimeOffset valueOrDefault = ends.GetValueOrDefault();
				if (P_0 >= valueOrDefault)
				{
					Current = null;
				}
			}
			if ((object)Current == null && !Held && this.m_A.Count > 0)
			{
				if (this.m_A.Count >= 3 && (object)current != null)
				{
					Current = new N(this.m_A.Take(3).ToList(), (this.m_A.Count - 3 > 0) ? (this.m_A.Count - 3) : 0, P_0, ++B);
					this.m_A.Clear();
				}
				else
				{
					Current = new N(new global::A.f<m>(this.m_A[0]), 0, P_0, ++B);
					this.m_A.RemoveAt(0);
				}
			}
			return (object)current != Current;
		}

		public void A()
		{
			Current = null;
			this.m_A.Clear();
		}

		public void A(string P_0)
		{
			this.m_A.RemoveAll((m m2) => m2.From.Uid == P_0);
		}
	}
}

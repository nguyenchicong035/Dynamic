using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Island;

namespace A
{
	[CompilerGenerated]
	internal sealed class M<A, a, B, b, C, c>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly b A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly C A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly c A;

		public A type => this.A;

		public a state => this.A;

		public B sessions => this.A;

		public b key => this.A;

		public C start => this.A;

		public c history => this.A;

		[DebuggerHidden]
		public M(A type, a state, B sessions, b key, C start, c history)
		{
			this.A = type;
			this.A = state;
			this.A = sessions;
			this.A = key;
			this.A = start;
			this.A = history;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			M<A, a, B, b, C, c> m2 = value as M<A, a, B, b, C, c>;
			if (this != m2)
			{
				if (m2 != null && EqualityComparer<A>.Default.Equals(this.A, m2.A) && EqualityComparer<a>.Default.Equals(this.A, m2.A) && EqualityComparer<B>.Default.Equals(this.A, m2.A) && EqualityComparer<b>.Default.Equals(this.A, m2.A) && EqualityComparer<C>.Default.Equals(this.A, m2.A))
				{
					return EqualityComparer<c>.Default.Equals(this.A, m2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((((-762270081 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<c>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.M();
			object[] array = new object[6];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			b val4 = this.A;
			array[3] = ((val4 != null) ? val4.ToString() : null);
			C val5 = this.A;
			array[4] = ((val5 != null) ? val5.ToString() : null);
			c val6 = this.A;
			array[5] = ((val6 != null) ? val6.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class m<A, a, B, b>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly b A;

		public A type => this.A;

		public a state => this.A;

		public B sessions => this.A;

		public b start => this.A;

		[DebuggerHidden]
		public m(A type, a state, B sessions, b start)
		{
			this.A = type;
			this.A = state;
			this.A = sessions;
			this.A = start;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			m<A, a, B, b> m2 = value as m<A, a, B, b>;
			if (this != m2)
			{
				if (m2 != null && EqualityComparer<A>.Default.Equals(this.A, m2.A) && EqualityComparer<a>.Default.Equals(this.A, m2.A) && EqualityComparer<B>.Default.Equals(this.A, m2.A))
				{
					return EqualityComparer<b>.Default.Equals(this.A, m2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return (((458048782 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.m();
			object[] array = new object[4];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			b val4 = this.A;
			array[3] = ((val4 != null) ? val4.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	internal static class M
	{
		public static bool A(JsonElement P_0, out long P_1)
		{
			P_1 = 0L;
			if (P_0.ValueKind == JsonValueKind.Number)
			{
				return P_0.TryGetInt64(out P_1);
			}
			return false;
		}

		public static bool A(JsonElement P_0, out double P_1)
		{
			P_1 = 0.0;
			if (P_0.ValueKind == JsonValueKind.Number)
			{
				return P_0.TryGetDouble(out P_1);
			}
			return false;
		}
	}
	internal sealed class m(string Key, AntigravityUsage.A Hub, string CascadeId, string TrajectoryId, uint StepIndex, string SessionId, string? Cwd, string? Kind, string ToolName, string ToolInput, bool Truncated, string? ToolInputJson, JsonElement Spec, string Command) : IEquatable<m>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly AntigravityUsage.A m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly uint m_A;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private readonly string? c;

		[CompilerGenerated]
		private readonly string D;

		[CompilerGenerated]
		private readonly string d;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? E;

		[CompilerGenerated]
		private readonly JsonElement m_A;

		[CompilerGenerated]
		private readonly string e;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(m);
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return this.Key;
			}
			[CompilerGenerated]
			init
			{
				this.Key = text;
			}
		}

		public AntigravityUsage.A Hub
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a2;
			}
		}

		public string CascadeId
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

		public string TrajectoryId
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

		public uint StepIndex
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

		public string SessionId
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

		public string? Cwd
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = text;
			}
		}

		public string? Kind
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = text;
			}
		}

		public string ToolName
		{
			[CompilerGenerated]
			get
			{
				return D;
			}
			[CompilerGenerated]
			init
			{
				D = text;
			}
		}

		public string ToolInput
		{
			[CompilerGenerated]
			get
			{
				return d;
			}
			[CompilerGenerated]
			init
			{
				d = text;
			}
		}

		public bool Truncated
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

		public string? ToolInputJson
		{
			[CompilerGenerated]
			get
			{
				return E;
			}
			[CompilerGenerated]
			init
			{
				E = text;
			}
		}

		public JsonElement Spec
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = jsonElement;
			}
		}

		public string Command
		{
			[CompilerGenerated]
			get
			{
				return e;
			}
			[CompilerGenerated]
			init
			{
				e = text;
			}
		}

		public m(string Key, AntigravityUsage.A Hub, string CascadeId, string TrajectoryId, uint StepIndex, string SessionId, string? Cwd, string? Kind, string ToolName, string ToolInput, bool Truncated, string? ToolInputJson, JsonElement Spec, string Command)
		{
			this.m_A = Key;
			this.m_A = Hub;
			a = CascadeId;
			B = TrajectoryId;
			this.m_A = StepIndex;
			b = SessionId;
			C = Cwd;
			c = Kind;
			D = ToolName;
			d = ToolInput;
			this.m_A = Truncated;
			E = ToolInputJson;
			this.m_A = Spec;
			e = Command;
			base._002Ector();
		}

		public override string ToString()
		{
			return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ii();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IJ());
			P_0.Append((object?)Key);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ij());
			P_0.Append(Hub);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IK());
			P_0.Append((object?)CascadeId);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ik());
			P_0.Append((object?)TrajectoryId);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IL());
			P_0.Append(StepIndex.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gv());
			P_0.Append((object?)SessionId);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Il());
			P_0.Append((object?)Cwd);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cR());
			P_0.Append((object?)Kind);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GW());
			P_0.Append((object?)ToolName);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gw());
			P_0.Append((object?)ToolInput);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IM());
			P_0.Append(Truncated.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GY());
			P_0.Append((object?)ToolInputJson);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Im());
			P_0.Append(Spec.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IN());
			P_0.Append((object?)Command);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(m? P_0, m? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(m? P_0, m? P_1)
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
			return (((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Key)) * -1521134295 + EqualityComparer<AntigravityUsage.A>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<JsonElement>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(e);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as m);
		}

		[CompilerGenerated]
		public bool Equals(m? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Key, other.Key) && EqualityComparer<AntigravityUsage.A>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<uint>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<string>.Default.Equals(c, other.c) && EqualityComparer<string>.Default.Equals(D, other.D) && EqualityComparer<string>.Default.Equals(d, other.d) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(E, other.E) && EqualityComparer<JsonElement>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(e, other.e);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public m A()
		{
			return new m(this);
		}

		[CompilerGenerated]
		private m(m original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			b = original.b;
			C = original.C;
			c = original.c;
			D = original.D;
			d = original.d;
			this.m_A = original.m_A;
			E = original.E;
			this.m_A = original.m_A;
			e = original.e;
		}

		[CompilerGenerated]
		public void A(out string P_0, out AntigravityUsage.A P_1, out string P_2, out string P_3, out uint P_4, out string P_5, out string? Cwd, out string? Kind, out string P_8, out string P_9, out bool P_10, out string? ToolInputJson, out JsonElement P_12, out string P_13)
		{
			P_0 = Key;
			P_1 = Hub;
			P_2 = CascadeId;
			P_3 = TrajectoryId;
			P_4 = StepIndex;
			P_5 = SessionId;
			Cwd = this.Cwd;
			Kind = this.Kind;
			P_8 = ToolName;
			P_9 = ToolInput;
			P_10 = Truncated;
			ToolInputJson = this.ToolInputJson;
			P_12 = Spec;
			P_13 = Command;
		}
	}
}

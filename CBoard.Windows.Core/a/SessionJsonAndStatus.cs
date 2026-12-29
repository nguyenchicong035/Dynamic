using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using A;
using CBoard.Windows.Core.Island;

namespace A
{
	[CompilerGenerated]
	internal sealed class N<A, a, B, b, C>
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

		public A type => this.A;

		public a state => this.A;

		public B sessions => this.A;

		public b key => this.A;

		public C start => this.A;

		[DebuggerHidden]
		public N(A type, a state, B sessions, b key, C start)
		{
			this.A = type;
			this.A = state;
			this.A = sessions;
			this.A = key;
			this.A = start;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			N<A, a, B, b, C> n2 = value as N<A, a, B, b, C>;
			if (this != n2)
			{
				if (n2 != null && EqualityComparer<A>.Default.Equals(this.A, n2.A) && EqualityComparer<a>.Default.Equals(this.A, n2.A) && EqualityComparer<B>.Default.Equals(this.A, n2.A) && EqualityComparer<b>.Default.Equals(this.A, n2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, n2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((1986981085 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.N();
			object[] array = new object[5];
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
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class n<A, a, B, b, C>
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

		public A type => this.A;

		public a sref => this.A;

		public B id => this.A;

		public b ok => this.A;

		public C @ref => this.A;

		[DebuggerHidden]
		public n(A type, a sref, B id, b ok, C @ref)
		{
			this.A = type;
			this.A = sref;
			this.A = id;
			this.A = ok;
			this.A = @ref;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			n<A, a, B, b, C> n2 = value as n<A, a, B, b, C>;
			if (this != n2)
			{
				if (n2 != null && EqualityComparer<A>.Default.Equals(this.A, n2.A) && EqualityComparer<a>.Default.Equals(this.A, n2.A) && EqualityComparer<B>.Default.Equals(this.A, n2.A) && EqualityComparer<b>.Default.Equals(this.A, n2.A))
				{
					return EqualityComparer<C>.Default.Equals(this.A, n2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((((-541451896 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<b>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<C>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.n();
			object[] array = new object[5];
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
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	internal static class N
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<JsonElement, string> A;

			public static Func<JsonProperty, bool> A;

			public static Func<JsonElement, c<string>> A;

			public static Func<JsonElement, C<string, string, IEnumerable<c<string>>, bool>> A;

			public static Func<JsonElement, bool> A;

			public static Func<JsonElement, JsonNode> A;

			public static Func<string, bool> A;

			public static Func<string, bool> a;

			internal string A(JsonElement P_0)
			{
				return N.a(N.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Od()));
			}

			internal bool A(JsonProperty P_0)
			{
				string name = P_0.Name;
				if ((!(name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ()) && !(name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iu()) && !(name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is()) && !(name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IU()) && !(name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OE()) && !(name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oe())) || 1 == 0)
				{
					return ((ReadOnlySpan<string>)N.A).Contains(P_0.Name, (IEqualityComparer<string>?)StringComparer.Ordinal);
				}
				return true;
			}

			internal C<string, string, IEnumerable<c<string>>, bool> a(JsonElement P_0)
			{
				return new C<string, string, IEnumerable<c<string>>, bool>(N.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), from jsonElement in N.A(N.A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gg()))
					select new c<string>(N.a(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())), N.B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ig()));
			}

			internal c<string> B(JsonElement P_0)
			{
				return new c<string>(N.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()));
			}

			internal bool b(JsonElement P_0)
			{
				return N.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd()).Length > 0;
			}

			internal JsonNode C(JsonElement P_0)
			{
				return JsonValue.Create(N.a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd()));
			}

			internal bool A(string P_0)
			{
				return P_0.Length > 0;
			}

			internal bool a(string P_0)
			{
				return P_0.Length > 0;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public JsonElement[] A;

			internal JsonElement A(string P_0)
			{
				B b2 = new B
				{
					A = P_0
				};
				return this.A.FirstOrDefault(b2.A);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			internal bool A(JsonElement P_0)
			{
				return a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH()) == this.A;
			}
		}

		internal const string A = "/exa.language_server_pb.LanguageServerService/GetAllCascadeTrajectories";

		internal const string a = "/exa.language_server_pb.LanguageServerService/HandleCascadeUserInteraction";

		internal static readonly string[] A = new string[12]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IV(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ik(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iL(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.il(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iM(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.im(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iN(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.@in(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iO(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.io(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iP(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ip()
		};

		internal static IReadOnlyList<m>? A(string P_0, AntigravityUsage.A P_1, AntigravityFileLabels P_2)
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
				JsonElement jsonElement = A(jsonDocument.RootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.In());
				if (jsonElement.ValueKind == JsonValueKind.Undefined && jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
				{
					return Array.Empty<m>();
				}
				if (jsonElement.ValueKind != JsonValueKind.Object)
				{
					return null;
				}
				List<m> list = new List<m>();
				foreach (JsonProperty item in jsonElement.EnumerateObject())
				{
					JsonElement value = item.Value;
					string text = a(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IO());
					if (item.Name.Length == 0 || text.Length == 0)
					{
						continue;
					}
					JsonElement jsonElement2 = A(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Io());
					string sessionId = a(a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IP()), a(jsonElement2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ip()), item.Name);
					string cwd = (from jsonElement12 in A(A(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IQ()))
						select a(a(jsonElement12, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Od()))).FirstOrDefault();
					foreach (JsonElement item2 in A(A(value, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iq())))
					{
						JsonElement jsonElement3 = A(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IR());
						uint value2 = 0u;
						if (jsonElement3.ValueKind != JsonValueKind.Undefined && (jsonElement3.ValueKind != JsonValueKind.Number || !jsonElement3.TryGetUInt32(out value2)))
						{
							continue;
						}
						JsonElement jsonElement4 = A(item2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ir());
						if (jsonElement4.ValueKind != JsonValueKind.Object)
						{
							continue;
						}
						JsonElement jsonElement5 = A(jsonElement4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IS());
						JsonProperty[] array = ((jsonElement5.ValueKind == JsonValueKind.Object) ? jsonElement5.EnumerateObject().Where(delegate(JsonProperty jsonProperty)
						{
							string name = jsonProperty.Name;
							return ((name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ() || name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iu() || name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is() || name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IU() || name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OE() || name == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oe()) ? true : false) || ((ReadOnlySpan<string>)N.A).Contains(jsonProperty.Name, (IEqualityComparer<string>?)StringComparer.Ordinal);
						}).ToArray() : Array.Empty<JsonProperty>());
						string text2 = ((array.Length == 1) ? array[0].Name : null);
						JsonElement jsonElement6 = ((array.Length == 1) ? array[0].Value : default(JsonElement));
						if ((text2 == null || (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is() && !A(A(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gd())).Any())) && a(jsonElement4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IT())
						{
							text2 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is();
							jsonElement6 = A(jsonElement4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is());
						}
						if (jsonElement6.ValueKind != JsonValueKind.Object)
						{
							text2 = null;
						}
						string text3 = a(jsonElement4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
						string text4 = (text3.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.It(), StringComparison.Ordinal) ? text3.Substring(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.It().Length).ToLowerInvariant() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GE());
						string text5 = text4;
						string text6 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();
						string text7 = null;
						if (!(text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is()))
						{
							if (!(text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IU()))
							{
								if (!(text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ()))
								{
									if (!(text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iu()))
									{
										if (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IV())
										{
											text4 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IV();
											JsonElement jsonElement7 = A(jsonElement4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iB());
											JsonElement jsonElement8 = A(jsonElement7, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ib());
											text5 = A(a(jsonElement7, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iC()) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ic() + a(jsonElement8, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bx()), a(jsonElement8, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iD()));
										}
										else if (text2 != null && ((ReadOnlySpan<string>)N.A).Contains(text2, (IEqualityComparer<string>?)StringComparer.Ordinal))
										{
											JsonElement jsonElement9 = A(jsonElement4, text2);
											text5 = A(text4, a(a(jsonElement9, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Hn()), a(jsonElement9, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IW()), a(jsonElement9, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fS())));
										}
										else
										{
											text2 = null;
										}
									}
									else
									{
										string text8 = a(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iy());
										if (text8.Length == 0)
										{
											text2 = null;
										}
										string text9 = a(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IZ());
										string text10 = ((text9 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iz()) ? P_2.OutsideWorkspace : ((!(text9 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iA())) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY() : P_2.Gitignored));
										string text11 = text10;
										text5 = A(a(text8) ?? text8, text11, B(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ia()) ? P_2.Directory : P_2.File);
									}
								}
								else
								{
									JsonElement jsonElement10 = A(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iw());
									text5 = a(a(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IX()), (a(jsonElement10, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ix()) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + a(jsonElement10, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IY())).Trim());
									text5 = A(text5, a(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eF()));
								}
							}
							else
							{
								text4 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GC();
								JsonElement jsonElement11 = A(jsonElement4, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IU());
								text6 = a(a(jsonElement11, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iv()), a(jsonElement11, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IW()));
								if (text6.Length == 0)
								{
									text2 = null;
								}
								text5 = text6;
								text7 = JsonSerializer.Serialize(new D<string, string>(text6, a(jsonElement11, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fw())));
							}
						}
						else
						{
							text4 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fy();
							text5 = JsonSerializer.Serialize(new b<IEnumerable<C<string, string, IEnumerable<c<string>>, bool>>>(from jsonElement12 in A(A(jsonElement6, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gd()))
								select new C<string, string, IEnumerable<c<string>>, bool>(a(jsonElement12, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), from jsonElement13 in A(A(jsonElement12, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gg()))
									select new c<string>(a(jsonElement13, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())), B(jsonElement12, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ig()))));
							text7 = text5;
							if (AgentQuestion.Parse(text4, text5) == null)
							{
								text2 = null;
							}
						}
						bool flag = text5.Length > 65536 || (text7 != null && text7.Length > 65536);
						if (text7 != null && text2 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is())
						{
							text7 = AgentRelay.A(text7, out var flag2).ToJsonString();
							flag = flag || flag2;
						}
						list.Add(new m(JsonSerializer.Serialize(new object[3] { P_1.Port, item.Name, value2 }), P_1, item.Name, text, value2, sessionId, cwd, text2, text4, A(text5), flag, (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is() && text7 != null) ? A(text7) : text7, (jsonElement6.ValueKind == JsonValueKind.Object) ? jsonElement6.Clone() : default(JsonElement), text6));
					}
				}
				return list;
			}
			catch (JsonException)
			{
				return null;
			}
		}

		internal static string? A(m P_0, PermissionReply P_1)
		{
			if (P_1.Decision == PermissionDecision.AskInAgent || P_0.Kind == null)
			{
				return null;
			}
			bool flag = P_1.Decision == PermissionDecision.Allow;
			string kind = P_0.Kind;
			JsonObject jsonObject;
			if (!(kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fZ()) && !(kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iu()))
			{
				if (!(kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IU()))
				{
					if (kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Is())
					{
						if (!flag)
						{
							jsonObject = new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.@if()] = true };
						}
						else
						{
							JsonElement jsonElement = default(JsonElement);
							try
							{
								using JsonDocument jsonDocument = JsonDocument.Parse(P_1.Answers ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iG());
								jsonElement = jsonDocument.RootElement.Clone();
							}
							catch (JsonException)
							{
								return null;
							}
							JsonArray jsonArray = new JsonArray();
							foreach (JsonElement item in N.A(N.A(P_0.Spec, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gd())))
							{
								string text = a(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz());
								bool flag2 = B(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ig());
								JsonObject jsonObject2 = new JsonObject
								{
									[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fz()] = text,
									[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ig()] = flag2
								};
								JsonElement jsonElement2 = N.A(jsonElement, text);
								if (jsonElement2.ValueKind == JsonValueKind.String)
								{
									string text2 = jsonElement2.GetString();
									object source = (flag2 ? ((object)text2.Split(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iH())) : ((object)new string[1] { text2 }));
									JsonElement[] A = N.A(N.A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gg())).ToArray();
									JsonElement[] source2 = ((IEnumerable<string>)source).Select(delegate(string text3)
									{
										B b2 = new B();
										b2.A = text3;
										return A.FirstOrDefault(b2.A);
									}).ToArray();
									if (source2.All((JsonElement jsonElement3) => a(jsonElement3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd()).Length > 0))
									{
										jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ih()] = new JsonArray(((IEnumerable<JsonElement>)source2).Select((Func<JsonElement, JsonNode>)((JsonElement jsonElement3) => JsonValue.Create(a(jsonElement3, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd())))).ToArray());
									}
									else
									{
										jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iI()] = text2;
									}
								}
								else
								{
									jsonObject2[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ii()] = true;
								}
								jsonArray.Add(jsonObject2);
							}
							jsonObject = new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iJ()] = jsonArray };
						}
					}
					else
					{
						if (!((ReadOnlySpan<string>)N.A).Contains(P_0.Kind, (IEqualityComparer<string>?)StringComparer.Ordinal))
						{
							return null;
						}
						jsonObject = new JsonObject { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ie()] = flag };
					}
				}
				else
				{
					jsonObject = new JsonObject
					{
						[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ie()] = flag,
						[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iv()] = P_0.Command
					};
					if (flag)
					{
						jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iF()] = P_0.Command;
					}
				}
			}
			else
			{
				jsonObject = new JsonObject
				{
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gl()] = flag,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.id()] = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iE()
				};
				if (P_0.Kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iu())
				{
					jsonObject[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iy()] = a(P_0.Spec, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Iy());
				}
			}
			return new JsonObject
			{
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ij()] = P_0.CascadeId,
				[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iK()] = new JsonObject
				{
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IO()] = P_0.TrajectoryId,
					[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IR()] = P_0.StepIndex,
					[P_0.Kind] = jsonObject
				}
			}.ToJsonString();
		}

		private static string A(string P_0)
		{
			return P_0.Substring(0, Math.Min(P_0.Length, 65536));
		}

		private static string A(params string[] parts)
		{
			return string.Join(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo(), parts.Where((string P_0) => P_0.Length > 0));
		}

		private static string a(params string[] parts)
		{
			return parts.FirstOrDefault((string P_0) => P_0.Length > 0) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();
		}

		private static string? a(string P_0)
		{
			if (!Uri.TryCreate(P_0, UriKind.Absolute, out Uri result) || !result.IsFile || result.IsUnc)
			{
				return null;
			}
			return result.LocalPath;
		}

		private static JsonElement A(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value))
			{
				return default(JsonElement);
			}
			return value;
		}

		private static string a(JsonElement P_0, string P_1)
		{
			JsonElement jsonElement = A(P_0, P_1);
			if (jsonElement.ValueKind != JsonValueKind.String)
			{
				return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();
			}
			return jsonElement.GetString();
		}

		private static bool B(JsonElement P_0, string P_1)
		{
			return A(P_0, P_1).ValueKind == JsonValueKind.True;
		}

		private static IEnumerable<JsonElement> A(JsonElement P_0)
		{
			return (P_0.ValueKind == JsonValueKind.Array) ? P_0.EnumerateArray() : default(JsonElement.ArrayEnumerator);
		}
	}
	internal static class n
	{
		public static async Task<string?> A(Stream P_0, int P_1, CancellationToken P_2)
		{
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[4096];
			int num2;
			do
			{
				int num = await P_0.ReadAsync(array, P_2).ConfigureAwait(continueOnCapturedContext: false);
				if (num == 0)
				{
					return null;
				}
				num2 = Array.IndexOf(array, (byte)10, 0, num);
				int num3 = ((num2 >= 0) ? num2 : num);
				if (memoryStream.Length + num3 > P_1)
				{
					throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oh());
				}
				memoryStream.Write(array, 0, num3);
			}
			while (num2 < 0);
			try
			{
				return o.A.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			}
			catch (DecoderFallbackException)
			{
				throw new IslandProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OI());
			}
		}
	}
}

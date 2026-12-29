using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Share;

namespace A
{
	[CompilerGenerated]
	internal sealed class K<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A type => this.A;

		public a request_id => this.A;

		public B request => this.A;

		[DebuggerHidden]
		public K(A type, a request_id, B request)
		{
			this.A = type;
			this.A = request_id;
			this.A = request;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			K<A, a, B> k2 = value as K<A, a, B>;
			if (this != k2)
			{
				if (k2 != null && EqualityComparer<A>.Default.Equals(this.A, k2.A) && EqualityComparer<a>.Default.Equals(this.A, k2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, k2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((1100844686 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.K();
			object[] array = new object[3];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class k<A>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		public A subtype => this.A;

		[DebuggerHidden]
		public k(A subtype)
		{
			this.A = subtype;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			k<A> k2 = value as k<A>;
			if (this != k2)
			{
				if (k2 != null)
				{
					return EqualityComparer<A>.Default.Equals(this.A, k2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return -643395056 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.k();
			object[] array = new object[1];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	internal static class K
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<JsonElement, RemoteSessionInfo> A;
		}

		public static FriendsMessage? A(JsonElement P_0)
		{
			string text = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi());
			if (text != null)
			{
				switch (text.Length)
				{
				case 7:
					switch (text[0])
					{
					case 'a':
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cU()))
						{
							break;
						}
						return a(P_0);
					case 'r':
						if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cu())
						{
							string text3 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
							if (text3 != null)
							{
								return new RemoteRevoked(text3);
							}
						}
						break;
					}
					break;
				case 6:
					switch (text[0])
					{
					case 'u':
					{
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cv()))
						{
							break;
						}
						string text13 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl());
						if (text13 == null)
						{
							break;
						}
						string text14 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
						if (text14 != null)
						{
							string text15 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cY());
							if (text15 != null)
							{
								return new RemoteUnlock(text13, text14, text15);
							}
						}
						break;
					}
					case 'b':
					{
						if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cW()))
						{
							break;
						}
						string text9 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl());
						if (text9 == null)
						{
							break;
						}
						string text10 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
						if (text10 == null)
						{
							break;
						}
						string text11 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy());
						if (text11 != null)
						{
							string text12 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cZ());
							if (text12 != null)
							{
								return new RemoteBrowse(text9, text10, text11, text12, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DA()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
							}
						}
						break;
					}
					}
					break;
				case 14:
					if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cV())
					{
						string text8 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
						if (text8 != null)
						{
							return new RemoteApprovalClosed(text8, a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cx()));
						}
					}
					break;
				case 8:
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bg()))
					{
						break;
					}
					return new RemoteSessions(b(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bg()).Select(B).OfType<RemoteSessionInfo>().ToList());
				case 5:
				{
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cw()))
					{
						break;
					}
					string text4 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl());
					if (text4 == null)
					{
						break;
					}
					string text5 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
					if (text5 == null)
					{
						break;
					}
					string text6 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy());
					if (text6 != null)
					{
						string text7 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cZ());
						if (text7 != null)
						{
							return new RemoteFetch(text4, text5, text6, text7, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cz()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
						}
					}
					break;
				}
				case 11:
					if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cX())
					{
						string text2 = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl());
						if (text2 != null)
						{
							return new RemoteCancel(text2);
						}
					}
					break;
				}
			}
			return null;
		}

		public static RemoteApproval? a(JsonElement P_0)
		{
			string text = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
			if (text != null)
			{
				DateTimeOffset? dateTimeOffset = B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cb());
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
					dateTimeOffset = B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co());
					if (dateTimeOffset.HasValue)
					{
						DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
						return new RemoteApproval(text, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Da()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DB()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), valueOrDefault, valueOrDefault2, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Db()));
					}
				}
			}
			return null;
		}

		private static RemoteSessionInfo? B(JsonElement P_0)
		{
			string text = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD());
			if (text != null)
			{
				DateTimeOffset? dateTimeOffset = B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DC());
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
					dateTimeOffset = B(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cm());
					if (dateTimeOffset.HasValue)
					{
						DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
						return new RemoteSessionInfo(text, A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.by()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Da()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DB()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY(), valueOrDefault, valueOrDefault2, a(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bf()), A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Db()));
					}
				}
			}
			return null;
		}

		private static string? A(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
			{
				return null;
			}
			return value.GetString();
		}

		private static bool a(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value))
			{
				return value.ValueKind == JsonValueKind.True;
			}
			return false;
		}

		private static DateTimeOffset? B(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2) || value2 < 0 || value2 > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())
			{
				return null;
			}
			return DateTimeOffset.FromUnixTimeMilliseconds(value2);
		}

		private static IEnumerable<JsonElement> b(JsonElement P_0, string P_1)
		{
			JsonElement value;
			return (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out value) && value.ValueKind == JsonValueKind.Array) ? value.EnumerateArray() : default(JsonElement.ArrayEnumerator);
		}
	}
	internal static class k
	{
		public static string A(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
			{
				throw new ProtocolException(P_1 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eH());
			}
			try
			{
				return value.GetString();
			}
			catch (InvalidOperationException)
			{
				throw new ProtocolException(P_1 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eh());
			}
		}

		public static long a(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2))
			{
				throw new ProtocolException(P_1 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eI());
			}
			return value2;
		}

		public static JsonElement B(JsonElement P_0, string P_1)
		{
			if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Object)
			{
				throw new ProtocolException(P_1 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ei());
			}
			return value;
		}

		public static string b(JsonElement P_0, string P_1)
		{
			string text = A(P_0, P_1);
			if (!Identifiers.IsValid(text))
			{
				throw new ProtocolException(P_1 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eJ());
			}
			return text;
		}

		public static JsonDocument A(ReadOnlySpan<byte> P_0)
		{
			try
			{
				Utf8JsonReader reader = new Utf8JsonReader(P_0, new JsonReaderOptions
				{
					MaxDepth = 8
				});
				return JsonDocument.ParseValue(ref reader);
			}
			catch (JsonException ex)
			{
				throw new ProtocolException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ej() + ex.Message);
			}
		}
	}
}

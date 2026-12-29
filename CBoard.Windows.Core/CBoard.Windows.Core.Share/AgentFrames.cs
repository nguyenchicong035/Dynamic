using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using A;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Island;

namespace CBoard.Windows.Core.Share;

public static class AgentFrames
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<char, bool> A;

		internal bool A(char P_0)
		{
			if (P_0 >= '0')
			{
				return P_0 <= '9';
			}
			return false;
		}
	}

	public static object Sessions(bool enabled, IReadOnlyList<AgentSessionFrame> sessions, string? key = null, IReadOnlyList<string>? start = null)
	{
		if (!enabled)
		{
			if (key != null)
			{
				return new N<string, string, AgentSessionFrame[], string, IReadOnlyList<string>>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bb(), Array.Empty<AgentSessionFrame>(), key, start ?? Array.Empty<string>());
			}
			return new m<string, string, AgentSessionFrame[], IReadOnlyList<string>>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bb(), Array.Empty<AgentSessionFrame>(), start ?? Array.Empty<string>());
		}
		if (key != null)
		{
			return new M<string, string, IReadOnlyList<AgentSessionFrame>, string, IReadOnlyList<string>, int>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BC(), sessions, key, start ?? Array.Empty<string>(), 1);
		}
		return new l<string, string, IReadOnlyList<AgentSessionFrame>, IReadOnlyList<string>, int>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BC(), sessions, start ?? Array.Empty<string>(), 1);
	}

	public static object Said(string sref, string id, string? error, string? reference)
	{
		if (error != null)
		{
			if (reference != null)
			{
				return new o<string, string, string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bc(), sref, id, error, reference);
			}
			return new O<string, string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bc(), sref, id, error);
		}
		return new n<string, string, string, bool, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bc(), sref, id, ok: true, reference);
	}

	internal static AgentSay? A(JsonElement P_0)
	{
		if (Encoding.UTF8.GetByteCount(P_0.GetRawText()) <= 65536 && P_0.EnumerateObject().Count() == 4 && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD(), out var value) && value.ValueKind == JsonValueKind.String)
		{
			int? num = value.GetString()?.Length;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault > 0 && valueOrDefault <= 200 && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd(), out var value2) && value2.ValueKind == JsonValueKind.String)
				{
					string? text = value2.GetString();
					if (text != null && text.Length == 22 && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BE(), out var value3) && value3.ValueKind == JsonValueKind.Object && value3.EnumerateObject().Count() == 2 && value3.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Be(), out var value4) && value4.ValueKind == JsonValueKind.String)
					{
						string? text2 = value4.GetString();
						if (text2 != null && text2.Length == 16 && value3.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BF(), out var value5) && value5.ValueKind == JsonValueKind.String)
						{
							num = value5.GetString()?.Length;
							if (num.HasValue)
							{
								valueOrDefault = num.GetValueOrDefault();
								if (valueOrDefault >= 22 && valueOrDefault <= 65536)
								{
									return new AgentSay(value.GetString(), value2.GetString(), new AgentAnswerCiphertext(value4.GetString(), value5.GetString()));
								}
							}
						}
					}
				}
			}
		}
		return null;
	}

	public static object Request(string req, string reference, string agent, string kind, long expiresAt, bool away, IReadOnlyDictionary<string, AgentCiphertext> enc, IReadOnlyDictionary<string, AgentAnswerCiphertext> pre)
	{
		return new P<string, string, string, string, string, long, bool, IReadOnlyDictionary<string, AgentCiphertext>, IReadOnlyDictionary<string, AgentAnswerCiphertext>>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf(), req, reference, agent, kind, expiresAt, away, enc, pre);
	}

	public static object Closed(string req, string by, string? sref = null)
	{
		if (!(by == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BG()))
		{
			return new Q<string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bg(), req, by);
		}
		return new p<string, string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bg(), req, by, sref);
	}

	public static object ChatPage(string reference, string sref, string id, AgentCiphertext enc, bool history = false)
	{
		if (!history)
		{
			return new R<string, string, string, string, AgentCiphertext>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BH(), sref, reference, id, enc);
		}
		return new q<string, string, string, string, AgentCiphertext, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BH(), sref, reference, id, enc, history: true);
	}

	public static object ChatPage(string reference, string sref, string error, bool history = false)
	{
		if (!history)
		{
			return new S<string, string, string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BH(), sref, reference, error);
		}
		return new r<string, string, string, string, bool>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BH(), sref, reference, error, history: true);
	}

	public static object HistoryPage(string sref, string id, AgentCiphertext enc)
	{
		return new s<string, string, string, AgentCiphertext>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bh(), sref, id, enc);
	}

	internal static AgentHistoryAsk? a(JsonElement P_0)
	{
		JsonElement value = default(JsonElement);
		int num2;
		JsonElement value2 = default(JsonElement);
		if (P_0.EnumerateObject().Count() == 4 && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD(), out value) && value.ValueKind == JsonValueKind.String)
		{
			int? num = value.GetString()?.Length;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault > 0 && valueOrDefault <= 200)
				{
					num2 = ((!P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BI(), out value2)) ? 1 : 0);
					goto IL_0085;
				}
			}
		}
		num2 = 1;
		goto IL_0085;
		IL_0085:
		bool flag = (byte)num2 != 0;
		if (!flag)
		{
			JsonValueKind valueKind = value2.ValueKind;
			bool flag2 = ((valueKind == JsonValueKind.String || valueKind == JsonValueKind.Null) ? true : false);
			flag = !flag2;
		}
		JsonElement value3 = default(JsonElement);
		bool flag3 = flag || (value2.ValueKind == JsonValueKind.String && !AgentHistory.a(value2.GetString())) || !P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bf(), out value3);
		if (!flag3)
		{
			JsonValueKind valueKind = value3.ValueKind;
			bool flag2 = ((valueKind == JsonValueKind.String || valueKind == JsonValueKind.Null) ? true : false);
			flag3 = !flag2;
		}
		bool flag4 = flag3;
		if (!flag4)
		{
			bool flag2 = value3.ValueKind == JsonValueKind.String;
			if (flag2)
			{
				string text = value3.GetString();
				bool flag5 = ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi() || text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()) ? true : false);
				flag2 = !flag5;
			}
			flag4 = flag2;
		}
		if (flag4)
		{
			return null;
		}
		return new AgentHistoryAsk(value.GetString(), value2.GetString(), value3.GetString());
	}

	public static object ChatTurns(string reference, string sref, string id, AgentCiphertext enc)
	{
		return new R<string, string, string, string, AgentCiphertext>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bj(), sref, reference, id, enc);
	}

	internal static AgentChatAsk? B(JsonElement P_0)
	{
		JsonElement value;
		bool flag = P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BK(), out value);
		JsonElement value2 = default(JsonElement);
		JsonElement value3 = default(JsonElement);
		JsonElement value4 = default(JsonElement);
		bool flag2 = P_0.EnumerateObject().Count() != (flag ? 6 : 5) || (flag && value.ValueKind != JsonValueKind.True) || !P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bk(), out value2) || value2.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(value2.GetString()) || value2.GetString().Length > 100 || !P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD(), out value3) || value3.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(value3.GetString()) || value3.GetString().Length > 200 || !P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BI(), out value4);
		if (!flag2)
		{
			JsonValueKind valueKind = value4.ValueKind;
			bool flag3 = ((valueKind == JsonValueKind.String || valueKind == JsonValueKind.Null) ? true : false);
			flag2 = !flag3;
		}
		bool flag4 = flag2;
		if (!flag4)
		{
			bool flag3 = value4.ValueKind == JsonValueKind.String;
			if (flag3)
			{
				int length = value4.GetString().Length;
				bool flag5 = ((length < 1 || length > 20) ? true : false);
				flag3 = flag5 || !value4.GetString().All((char c) => c >= '0' && c <= '9');
			}
			flag4 = flag3;
		}
		JsonElement value5 = default(JsonElement);
		bool flag6 = flag4 || !P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BL(), out value5);
		if (!flag6)
		{
			JsonValueKind valueKind = value5.ValueKind;
			bool flag3 = valueKind - 5 <= JsonValueKind.Object;
			flag6 = !flag3;
		}
		if (flag6)
		{
			return null;
		}
		return new AgentChatAsk(value2.GetString(), value3.GetString(), value4.GetString(), value5.GetBoolean(), flag);
	}

	internal static AgentAnswer? b(JsonElement P_0)
	{
		if (P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bl(), out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(value.GetString()) && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BD(), out var value2) && value2.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(value2.GetString()) && P_0.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BE(), out var value3) && value3.ValueKind == JsonValueKind.Object && value3.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Be(), out var value4) && value4.ValueKind == JsonValueKind.String)
		{
			string? text = value4.GetString();
			if (text != null && text.Length == 16 && value3.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BF(), out var value5) && value5.ValueKind == JsonValueKind.String)
			{
				int? num = value5.GetString()?.Length;
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					if (valueOrDefault >= 22 && valueOrDefault <= 131072)
					{
						return new AgentAnswer(value.GetString(), value2.GetString(), new AgentAnswerCiphertext(value4.GetString(), value5.GetString()));
					}
				}
			}
		}
		return null;
	}
}

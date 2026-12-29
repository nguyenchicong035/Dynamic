using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Island;

public static class AntigravityUsage
{
	internal sealed class A(int port, string token)
	{
		[CompilerGenerated]
		private readonly int A = port;

		[CompilerGenerated]
		private readonly string A = token;

		internal int Port
		{
			[CompilerGenerated]
			get
			{
				return this.port;
			}
		}

		internal string Token
		{
			[CompilerGenerated]
			get
			{
				return token;
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<HttpRequestMessage, X509Certificate2?, X509Chain?, SslPolicyErrors, bool> A;

		public static Func<FileInfo, DateTime> A;

		public static Func<JsonProperty, JsonElement> A;

		internal bool A(HttpRequestMessage request, X509Certificate2? P_1, X509Chain? P_2, SslPolicyErrors P_3)
		{
			return AntigravityUsage.A(request);
		}

		internal DateTime A(FileInfo P_0)
		{
			return P_0.LastWriteTimeUtc;
		}

		internal JsonElement A(JsonProperty P_0)
		{
			return P_0.Value;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct B
	{
		public DateTimeOffset A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct b
	{
		public UsageWindow A;

		public UsageWindow a;
	}

	private const string m_A = "/exa.language_server_pb.LanguageServerService/GetUserStatus";

	public static HttpClientHandler CreateHandler()
	{
		return new HttpClientHandler
		{
			UseProxy = false,
			AllowAutoRedirect = false,
			ServerCertificateCustomValidationCallback = (HttpRequestMessage request, X509Certificate2? P_1, X509Chain? P_2, SslPolicyErrors P_3) => A(request)
		};
	}

	internal static bool A(HttpRequestMessage P_0)
	{
		Uri requestUri = P_0.RequestUri;
		if ((object)requestUri != null && requestUri.Scheme == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hK() && requestUri.Host == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hk())
		{
			string absolutePath = requestUri.AbsolutePath;
			if (absolutePath == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hL() || absolutePath == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hl() || absolutePath == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hM())
			{
				return true;
			}
		}
		return false;
	}

	public static async Task<AgentUsage?> FetchAsync(HttpClient http, string profile, DateTimeOffset now, CancellationToken cancel = default(CancellationToken))
	{
		AgentUsage agentUsage = default(AgentUsage);
		foreach (A item in A(profile))
		{
			try
			{
				using (HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, new UriBuilder(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hK(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hk(), item.Port, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hL()).Uri))
				{
					httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ob());
					httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OC(), item.Token);
					httpRequestMessage.Content = new StringContent(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oc(), Encoding.UTF8, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OD());
					using HttpResponseMessage httpResponseMessage = await http.SendAsync(httpRequestMessage, cancel).ConfigureAwait(continueOnCapturedContext: false);
					bool flag = httpResponseMessage.StatusCode == HttpStatusCode.OK;
					if (flag)
					{
						agentUsage = A(await httpResponseMessage.Content.ReadAsStringAsync(cancel).ConfigureAwait(continueOnCapturedContext: false), now);
						flag = (object)agentUsage != null;
					}
					if (flag)
					{
						return agentUsage;
					}
				}
				agentUsage = null;
			}
			catch (Exception ex) when (((ex is HttpRequestException || ex is IOException || ex is OperationCanceledException || ex is FormatException) ? 1 : 0) != 0)
			{
			}
		}
		return null;
	}

	internal static IReadOnlyList<A> A(string P_0)
	{
		List<FileInfo> list = new List<FileInfo>();
		string[] array = new string[3]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hm(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hN()
		};
		foreach (string path in array)
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fM(), path, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hn()));
				if (directoryInfo.Exists)
				{
					list.AddRange(directoryInfo.GetFiles(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hO()));
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}
		List<A> list2 = new List<A>();
		foreach (FileInfo item in list.OrderByDescending((FileInfo fileInfo) => fileInfo.LastWriteTimeUtc))
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(item.FullName));
				JsonElement rootElement = jsonDocument.RootElement;
				if (!M.A(A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ho()), out long num) || num <= 0 || num > int.MaxValue || !M.A(A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hP()), out long num2) || num2 <= 0 || num2 > 65535)
				{
					continue;
				}
				JsonElement jsonElement = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hp());
				if (jsonElement.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(jsonElement.GetString()))
				{
					continue;
				}
				using Process process = Process.GetProcessById((int)num);
				if (!process.HasExited)
				{
					list2.Add(new A((int)num2, jsonElement.GetString()));
				}
			}
			catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is JsonException || ex2 is ArgumentException || ex2 is InvalidOperationException || ex2 is Win32Exception) ? 1 : 0) != 0)
			{
			}
		}
		return list2;
	}

	internal static AgentUsage? A(string P_0, DateTimeOffset P_1)
	{
		B b = default(B);
		b.A = P_1;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement jsonElement = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hQ());
			b b2 = default(b);
			b2.a = null;
			b2.A = null;
			A(A(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hq()), ref b, ref b2);
			if ((object)b2.a == null && (object)b2.A == null)
			{
				A(A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hq()), ref b, ref b2);
			}
			if ((object)b2.a == null && (object)b2.A == null)
			{
				foreach (JsonElement item in A(A(A(jsonElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hR()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hr())))
				{
					A(A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hS()), false, ref b, ref b2);
				}
			}
			return ((object)b2.a == null && (object)b2.A == null) ? null : new AgentUsage(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo(), b2.a, b2.A);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static JsonElement A(JsonElement P_0, params string[] names)
	{
		if (P_0.ValueKind == JsonValueKind.Object)
		{
			foreach (string propertyName in names)
			{
				if (P_0.TryGetProperty(propertyName, out var value))
				{
					return value;
				}
			}
		}
		return default(JsonElement);
	}

	private static IEnumerable<JsonElement> A(JsonElement P_0)
	{
		return P_0.ValueKind switch
		{
			JsonValueKind.Array => P_0.EnumerateArray(), 
			JsonValueKind.Object => from jsonProperty in P_0.EnumerateObject()
				select jsonProperty.Value, 
			_ => Array.Empty<JsonElement>(), 
		};
	}

	[CompilerGenerated]
	internal static void A(JsonElement P_0, ref B P_1, ref b P_2)
	{
		foreach (JsonElement item in A(A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hs())))
		{
			foreach (JsonElement item2 in A(A(item, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hT(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ht(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hU(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hu(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hV())))
			{
				A(item2, true, ref P_1, ref P_2);
			}
		}
	}

	[CompilerGenerated]
	internal static void A(JsonElement P_0, bool P_1, ref B P_2, ref b P_3)
	{
		double num;
		bool flag = !M.A(A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hv(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hW(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hw(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hX()), out num) || !double.IsFinite(num);
		if (!flag)
		{
			bool flag2 = ((num < 0.0 || num > 1.0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		JsonElement jsonElement = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hx(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hY(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hy(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hZ());
		if (jsonElement.ValueKind != JsonValueKind.String || !DateTimeOffset.TryParse(jsonElement.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result) || result <= P_2.A)
		{
			return;
		}
		string text = (P_1 ? A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hz(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IA(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ia()).ToString().ToUpperInvariant() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
		bool? flag3;
		if (text != null)
		{
			switch (text.Length)
			{
			case 1:
			{
				char c = text[0];
				if (c == '0')
				{
					goto IL_0271;
				}
				if (c != '1')
				{
					break;
				}
				goto IL_027b;
			}
			case 9:
			{
				char c = text[0];
				if (c != 'F')
				{
					if (c != 'L' || !(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IC()))
					{
						break;
					}
					goto IL_027b;
				}
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ib()))
				{
					break;
				}
				goto IL_0271;
			}
			case 4:
			{
				char c = text[0];
				if (c != 'L')
				{
					if (c != 'W' || !(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IF()))
					{
						break;
					}
				}
				else if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.If()))
				{
					break;
				}
				goto IL_027b;
			}
			case 10:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IB()))
				{
					break;
				}
				goto IL_0271;
			case 15:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ic()))
				{
					break;
				}
				goto IL_0271;
			case 2:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ID()))
				{
					break;
				}
				goto IL_0271;
			case 5:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Id()))
				{
					break;
				}
				goto IL_0271;
			case 6:
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.IE()))
				{
					break;
				}
				goto IL_027b;
			case 12:
				{
					if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ie()))
					{
						break;
					}
					goto IL_027b;
				}
				IL_0271:
				flag3 = false;
				goto IL_02d4;
				IL_027b:
				flag3 = true;
				goto IL_02d4;
			}
		}
		flag3 = ((result - P_2.A <= TimeSpan.FromHours(6)) ? new bool?(false) : ((result - P_2.A >= TimeSpan.FromHours(24)) ? new bool?(true) : ((bool?)null)));
		goto IL_02d4;
		IL_02d4:
		bool? flag4 = flag3;
		if (!flag4.HasValue)
		{
			return;
		}
		UsageWindow usageWindow = new UsageWindow(num * 100.0, result);
		if (flag4.Value)
		{
			if ((object)P_3.A == null || usageWindow.LeftPercent < P_3.A.LeftPercent)
			{
				P_3.A = usageWindow;
			}
		}
		else if ((object)P_3.a == null || usageWindow.LeftPercent < P_3.a.LeftPercent)
		{
			P_3.a = usageWindow;
		}
	}
}

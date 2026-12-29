using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Island;

public static class ClaudeUsage
{
	private static readonly Uri m_A = new Uri(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hj());

	public static string DefaultCredentials
	{
		get
		{
			string environmentVariable = Environment.GetEnvironmentVariable(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fd());
			return Path.Combine((environmentVariable != null && environmentVariable.Length > 0) ? environmentVariable : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fE()), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hg());
		}
	}

	public static async Task<AgentUsage?> FetchAsync(HttpClient http, string credentialsPath, DateTimeOffset now, CancellationToken cancel = default(CancellationToken))
	{
		_ = 2;
		try
		{
			string text = A(await File.ReadAllTextAsync(credentialsPath, cancel).ConfigureAwait(continueOnCapturedContext: false), now);
			if (text == null)
			{
				return null;
			}
			using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, ClaudeUsage.m_A);
			httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MO(), text);
			httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OA(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oa());
			using HttpResponseMessage httpResponseMessage = await http.SendAsync(httpRequestMessage, cancel).ConfigureAwait(continueOnCapturedContext: false);
			return (!httpResponseMessage.IsSuccessStatusCode) ? null : a(await httpResponseMessage.Content.ReadAsStringAsync(cancel).ConfigureAwait(continueOnCapturedContext: false), now);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is HttpRequestException || ex is TaskCanceledException || ex is JsonException || ex is FormatException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	internal static string? A(string P_0, DateTimeOffset P_1)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
		if (!jsonDocument.RootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hH(), out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hh(), out var value2) || value2.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		if (value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Co(), out var value3))
		{
			if (M.A(value3, out long num))
			{
				DateTimeOffset? dateTimeOffset = l.a(num);
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
					if (!(valueOrDefault <= P_1))
					{
						goto IL_0096;
					}
				}
			}
			return null;
		}
		goto IL_0096;
		IL_0096:
		return value2.GetString();
	}

	internal static AgentUsage? a(string P_0, DateTimeOffset P_1)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		UsageWindow usageWindow = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hI(), P_1);
		UsageWindow usageWindow2 = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hi(), P_1);
		return ((object)usageWindow == null && (object)usageWindow2 == null) ? null : new AgentUsage(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi(), usageWindow, usageWindow2);
	}

	private static UsageWindow? A(JsonElement P_0, string P_1, DateTimeOffset P_2)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hJ(), out var value2) || !M.A(value2, out double num) || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hf(), out var value3) || value3.ValueKind != JsonValueKind.String || !DateTimeOffset.TryParse(value3.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result) || result <= P_2)
		{
			return null;
		}
		return new UsageWindow(Math.Clamp(100.0 - num, 0.0, 100.0), result);
	}
}

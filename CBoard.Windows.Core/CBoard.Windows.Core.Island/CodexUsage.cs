using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Island;

public static class CodexUsage
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<string, string> A;

		public static Func<string, IEnumerable<string>> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<string, IEnumerable<string>> A;

		internal IEnumerable<string> A(string P_0)
		{
			return Directory.EnumerateFiles(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fv()).OrderByDescending<string, string>(Path.GetFileName, StringComparer.Ordinal);
		}
	}

	private const int m_A = 32768;

	private const int m_a = 262144;

	private const int B = 12;

	public static string DefaultHome
	{
		get
		{
			string environmentVariable = Environment.GetEnvironmentVariable(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fJ());
			if (environmentVariable == null || environmentVariable.Length <= 0)
			{
				return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fj());
			}
			return environmentVariable;
		}
	}

	public static AgentUsage? Read(string codexHome, DateTimeOffset now)
	{
		IEnumerable<string> enumerable;
		try
		{
			enumerable = A(Path.Combine(codexHome, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bg()));
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return null;
		}
		(DateTimeOffset, AgentUsage)? tuple = null;
		foreach (string item in enumerable)
		{
			try
			{
				(DateTimeOffset, AgentUsage)? tuple2 = A(A(item, 32768), now) ?? A(A(item, 262144), now);
				if (tuple2.HasValue && (!tuple.HasValue || tuple2.Value.Item1 > tuple.Value.Item1))
				{
					tuple = tuple2;
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return tuple?.Item2;
	}

	internal static (DateTimeOffset At, AgentUsage? Usage)? A(string P_0, DateTimeOffset P_1)
	{
		int num = P_0.Length;
		while (num > 0)
		{
			int num2 = P_0.LastIndexOf(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hD(), num - 1, StringComparison.Ordinal);
			if (num2 < 0)
			{
				return null;
			}
			int num3 = P_0.LastIndexOf('\n', num2) + 1;
			int num4 = P_0.IndexOf('\n', num2);
			ReadOnlyMemory<char> json = P_0.AsMemory(num3, ((num4 < 0) ? P_0.Length : num4) - num3);
			num = num3;
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(json);
				JsonElement rootElement = jsonDocument.RootElement;
				if (!rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.FW(), out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hd(), out var value2) || value2.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.fb(), out var value3) || !DateTimeOffset.TryParse(value3.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
				{
					continue;
				}
				UsageWindow usageWindow = null;
				UsageWindow usageWindow2 = null;
				string[] array = new string[2]
				{
					_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hE(),
					_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.he()
				};
				foreach (string text in array)
				{
					(double, UsageWindow)? tuple = A(value2, text, P_1);
					if (tuple.HasValue)
					{
						(double, UsageWindow) valueOrDefault = tuple.GetValueOrDefault();
						if (valueOrDefault.Item1 <= 1440.0)
						{
							usageWindow = valueOrDefault.Item2;
						}
						else
						{
							usageWindow2 = valueOrDefault.Item2;
						}
					}
				}
				return (result, ((object)usageWindow == null && (object)usageWindow2 == null) ? null : new AgentUsage(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ(), usageWindow, usageWindow2));
			}
			catch (JsonException)
			{
			}
			catch (InvalidOperationException)
			{
			}
		}
		return null;
	}

	private static (double Minutes, UsageWindow Window)? A(JsonElement P_0, string P_1, DateTimeOffset P_2)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hF(), out var value2) || !M.A(value2, out double num) || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hf(), out var value3) || !M.A(value3, out long num2) || !value.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.hG(), out var value4) || !M.A(value4, out double item))
		{
			return null;
		}
		DateTimeOffset? dateTimeOffset = l.A(num2);
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			if (valueOrDefault > P_2)
			{
				return (item, new UsageWindow(Math.Clamp(100.0 - num, 0.0, 100.0), valueOrDefault));
			}
		}
		return null;
	}

	private static IEnumerable<string> A(string P_0)
	{
		if (!Directory.Exists(P_0))
		{
			return Array.Empty<string>();
		}
		return a(P_0).SelectMany((string path) => Directory.EnumerateDirectories(path).OrderByDescending<string, string>(Path.GetFileName, StringComparer.Ordinal)).SelectMany((string path) => Directory.EnumerateDirectories(path).OrderByDescending<string, string>(Path.GetFileName, StringComparer.Ordinal)).Take(2)
			.SelectMany((string path) => Directory.EnumerateFiles(path, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fv()).OrderByDescending<string, string>(Path.GetFileName, StringComparer.Ordinal))
			.Take(12)
			.ToList();
	}

	private static string A(string P_0, int P_1)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		fileStream.Seek(Math.Max(0L, fileStream.Length - P_1), SeekOrigin.Begin);
		using StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	[CompilerGenerated]
	internal static IEnumerable<string> a(string P_0)
	{
		return Directory.EnumerateDirectories(P_0).OrderByDescending<string, string>(Path.GetFileName, StringComparer.Ordinal);
	}
}

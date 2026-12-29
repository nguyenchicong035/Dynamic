using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BDE61D37F_002DE228_002D423E_002DA611_002DE1AE0ADE1BFB_007D;
using CBoard.Windows.Core.Island;

namespace A;

[CompilerGenerated]
internal class A
{
	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Action<string> A;

		internal void A(string P_0)
		{
			Console.Error.WriteLine(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.E() + P_0);
		}
	}

	private static async Task<int> A(string[] P_0)
	{
		try
		{
			await a(P_0);
		}
		catch (Exception ex)
		{
			if (Environment.GetEnvironmentVariable(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.B()) == _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.b())
			{
				Console.Error.WriteLine(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.E() + ex);
			}
		}
		return 0;
	}

	[CompilerGenerated]
	internal static async Task a(string[] P_0)
	{
		int num = Array.IndexOf(P_0, _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.A());
		string agent = ((num >= 0 && num + 1 < P_0.Length) ? P_0[num + 1] : _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.a());
		if (!AgentIds.IsKnown(agent))
		{
			return;
		}
		string text = await A(Console.OpenStandardInput(), 2097152);
		if (text == null)
		{
			return;
		}
		Action<string> action = ((Environment.GetEnvironmentVariable(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.B()) == _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.b()) ? ((Action<string>)delegate(string text3)
		{
			Console.Error.WriteLine(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.E() + text3);
		}) : null);
		HookMessage hookMessage = AgentHookPayload.Map(text, HostLocator.Find(), agent);
		if ((object)hookMessage == null)
		{
			if (action != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.C());
				defaultInterpolatedStringHandler.AppendFormatted(text.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.c());
				action(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (action == null)
			{
				return;
			}
			try
			{
				JsonNode.Parse(text.TrimStart('\ufeff'));
				return;
			}
			catch (JsonException ex)
			{
				action(_0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.D() + ex.Message);
				return;
			}
		}
		string expectedServerPath = Path.Combine(AppContext.BaseDirectory, _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676.d());
		PermissionReply permissionReply = IslandHookClient.Send(hookMessage, IslandProtocol.PipeName(), expectedServerPath, IslandProtocol.PermissionWait, CancellationToken.None, action);
		if (hookMessage.Kind == HookEventKind.PermissionRequest && (object)permissionReply != null)
		{
			string answers = permissionReply.Answers;
			string text2 = ((answers != null) ? AgentHookPayload.AnswerOutput(text, answers) : AgentHookPayload.DecisionOutput(permissionReply.Decision));
			if (text2 != null)
			{
				Console.Out.Write(text2);
			}
		}
	}

	[CompilerGenerated]
	internal static async Task<string?> A(Stream P_0, int P_1)
	{
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[16384];
		int num;
		while ((num = await P_0.ReadAsync(array)) > 0)
		{
			if (memoryStream.Length + num > P_1)
			{
				return null;
			}
			memoryStream.Write(array, 0, num);
		}
		return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}
}

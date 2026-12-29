using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;

namespace C;

internal static class H
{
	public const string A = "chinhfyb12/cboard-windows";

	public const string a = "https://github.com/chinhfyb12/cboard-windows";

	public const string B = "https://github.com/chinhfyb12/cboard-windows/releases";

	public const string b = "https://www.ciiboard.com/";

	public const string C = "https://www.ciiboard.com/whats-new";

	public static readonly bool A = false;

	[CompilerGenerated]
	private static readonly Version m_A = typeof(H).Assembly.GetName().Version ?? new Version(1, 0, 0);

	[CompilerGenerated]
	private static readonly string c;

	public static string PremiumUrl => A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNc(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aND()) ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNd();

	public static Version Version
	{
		[CompilerGenerated]
		get
		{
			return H.m_A;
		}
	}

	public static string VersionText
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
	}

	public static string? A(string P_0, string P_1)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(P_0);
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			return environmentVariable.Trim();
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNE())));
			JsonElement value;
			return (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty(P_1, out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	static H()
	{
		AssemblyInformationalVersionAttribute? customAttribute = typeof(H).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
		c = ((customAttribute != null) ? customAttribute.InformationalVersion.Split('+')[0] : null) ?? Version.ToString(3);
	}
}
internal sealed class h(UpdateOutcome Outcome, string? LatestVersion = null) : IEquatable<h>
{
	[CompilerGenerated]
	private readonly UpdateOutcome m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(h);
		}
	}

	public UpdateOutcome Outcome
	{
		[CompilerGenerated]
		get
		{
			return this.Outcome;
		}
		[CompilerGenerated]
		init
		{
			this.Outcome = updateOutcome;
		}
	}

	public string? LatestVersion
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = text;
		}
	}

	public h(UpdateOutcome Outcome, string? LatestVersion = null)
	{
		this.m_A = Outcome;
		this.m_A = LatestVersion;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNe());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNF());
		P_0.Append(Outcome.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNf());
		P_0.Append((object?)LatestVersion);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(h? P_0, h? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(h? P_0, h? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<UpdateOutcome>.Default.GetHashCode(this.Outcome)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as h);
	}

	[CompilerGenerated]
	public bool Equals(h? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<UpdateOutcome>.Default.Equals(this.Outcome, other.Outcome))
			{
				return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public h A()
	{
		return new h(this);
	}

	[CompilerGenerated]
	private h(h original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out UpdateOutcome P_0, out string? P_1)
	{
		P_0 = Outcome;
		P_1 = LatestVersion;
	}
}

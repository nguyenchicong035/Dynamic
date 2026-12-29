using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class StoreLinks(string? Ios, string? Android) : IEquatable<StoreLinks>
{
	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private static readonly StoreLinks m_A = new StoreLinks(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dh(), null);

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(StoreLinks);
		}
	}

	[JsonPropertyName("ios")]
	public string? Ios
	{
		[CompilerGenerated]
		get
		{
			return this.Ios;
		}
		[CompilerGenerated]
		init
		{
			this.Ios = value;
		}
	}

	[JsonPropertyName("android")]
	public string? Android
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public static StoreLinks Default
	{
		[CompilerGenerated]
		get
		{
			return StoreLinks.m_A;
		}
	}

	public StoreLinks(string? Ios, string? Android)
	{
		this.m_A = Ios;
		a = Android;
		base._002Ector();
	}

	public static StoreLinks Apply(StoreLinks last, string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return last;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				return last;
			}
			return new StoreLinks(A(jsonDocument.RootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dE(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.de(), last.Ios), A(jsonDocument.RootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dF(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.df(), last.Android));
		}
		catch (JsonException)
		{
			return last;
		}
	}

	private static string? A(JsonElement P_0, string P_1, string P_2, string? last)
	{
		if (!P_0.TryGetProperty(P_1, out var value))
		{
			return last;
		}
		if (value.ValueKind == JsonValueKind.Null)
		{
			return null;
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return last;
		}
		string uriString;
		try
		{
			uriString = value.GetString();
		}
		catch (InvalidOperationException)
		{
			return last;
		}
		if (Uri.TryCreate(uriString, UriKind.Absolute, out Uri result) && result.Scheme == Uri.UriSchemeHttps && result.Host == P_2 && result.IsDefaultPort && result.UserInfo.Length == 0 && result.AbsoluteUri.Length <= 300)
		{
			return result.AbsoluteUri;
		}
		return last;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dG());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dg());
		P_0.Append((object?)Ios);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dH());
		P_0.Append((object?)Android);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(StoreLinks? left, StoreLinks? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(StoreLinks? left, StoreLinks? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Ios)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as StoreLinks);
	}

	[CompilerGenerated]
	public bool Equals(StoreLinks? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Ios, other.Ios))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private StoreLinks(StoreLinks original)
	{
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void Deconstruct(out string? Ios, out string? Android)
	{
		Ios = this.Ios;
		Android = this.Android;
	}
}

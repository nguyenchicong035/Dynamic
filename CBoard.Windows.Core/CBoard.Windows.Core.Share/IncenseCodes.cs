using System;
using System.CodeDom.Compiler;
using System.Linq;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Share;

public static class IncenseCodes
{
	private const string m_A = "23456789ABCDEFGHJKMNPQRSTVWXYZ";

	[GeneratedRegex("/room/([A-Za-z0-9]{6})(?:[/?#]|\\s*$)", RegexOptions.IgnoreCase)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	private static Regex A()
	{
		return J.A;
	}

	public static string? Parse(string input)
	{
		Match match = A().Match(input);
		string text = (match.Success ? match.Groups[1].Value : input.Replace(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ce(), string.Empty, StringComparison.Ordinal).Replace(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF(), string.Empty, StringComparison.Ordinal).Trim()).ToUpperInvariant();
		if (text.Length != 6 || !text.All(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cf().Contains))
		{
			return null;
		}
		return text;
	}

	public static bool IsLink(string input)
	{
		return A().IsMatch(input);
	}

	public static string Format(string code)
	{
		if (code.Length != 6)
		{
			return code;
		}
		return code.Substring(0, 3) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ce() + code.Substring(3);
	}

	public static string Link(Uri origin, string code)
	{
		return origin.Host + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aQ() + code.Replace(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ce(), string.Empty, StringComparison.Ordinal);
	}
}

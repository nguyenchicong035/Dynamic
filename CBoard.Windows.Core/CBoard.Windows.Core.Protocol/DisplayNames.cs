using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace CBoard.Windows.Core.Protocol;

public static class DisplayNames
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<char, bool> A;

		internal bool A(char P_0)
		{
			return char.GetUnicodeCategory(P_0) != UnicodeCategory.Format;
		}
	}

	public static string WithoutFormatCharacters(string text)
	{
		return string.Concat(text.Where((char P_0) => char.GetUnicodeCategory(P_0) != UnicodeCategory.Format));
	}

	public static string Sanitize(string? name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(name.Length);
		foreach (Rune item in name.EnumerateRunes())
		{
			if (!Rune.IsControl(item) && Rune.GetUnicodeCategory(item) != UnicodeCategory.Format)
			{
				if (stringBuilder.Length + item.Utf16SequenceLength > 64)
				{
					break;
				}
				stringBuilder.Append(item.ToString());
			}
		}
		return stringBuilder.ToString().Trim();
	}
}

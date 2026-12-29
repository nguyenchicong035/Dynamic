using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Jobs;

public static class OutputPath
{
	[CompilerGenerated]
	private sealed class A
	{
		public char[] A;

		internal char A(char P_0)
		{
			if (!((ReadOnlySpan<char>)this.A).Contains(P_0))
			{
				return P_0;
			}
			return '_';
		}
	}

	public static string Next(string folder, string baseName, string extension)
	{
		folder = Path.GetFullPath(folder);
		extension = ((extension.Length == 0 || extension.StartsWith('.')) ? extension : (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as() + extension));
		if (extension.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		char[] A = Path.GetInvalidFileNameChars();
		string text = new string(baseName.Select((char P_0) => (!((ReadOnlySpan<char>)A).Contains(P_0)) ? P_0 : '_').ToArray()).TrimEnd(' ', '.');
		if (text.Length == 0)
		{
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J();
		}
		if (OutputPath.A(text))
		{
			int num = text.IndexOf('.');
			text = ((num < 0) ? (text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J()) : text.Insert(num, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J()));
		}
		long num2 = 0L;
		string text6;
		while (true)
		{
			string text2 = ((num2 == 0L) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d() : (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dB() + num2.ToString(CultureInfo.InvariantCulture) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eM()));
			int num3 = Math.Min(255, 259 - Path.Combine(folder, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J()).Length + 1) - text2.Length - extension.Length;
			if (num3 < 1)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported);
			}
			int num4 = Math.Min(num3, text.Length);
			if (num4 < text.Length && char.IsHighSurrogate(text[num4 - 1]))
			{
				num4--;
			}
			if (num4 == 0)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported);
			}
			string text3 = text.Substring(0, num4).TrimEnd(' ', '.');
			if (OutputPath.A(text3))
			{
				string text5;
				if (num4 >= num3)
				{
					string text4 = text3;
					text5 = text4.Substring(0, text4.Length - 1) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J();
				}
				else
				{
					text5 = text3 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J();
				}
				text3 = text5;
			}
			text6 = Path.Combine(folder, text3 + text2 + extension);
			if (!File.Exists(text6) && !Directory.Exists(text6))
			{
				break;
			}
			num2++;
		}
		return text6;
	}

	private static bool A(string P_0)
	{
		P_0 = P_0.Split('.')[0].TrimEnd(' ', '.');
		if (!P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.em(), StringComparison.OrdinalIgnoreCase) && !P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eN(), StringComparison.OrdinalIgnoreCase) && !P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.en(), StringComparison.OrdinalIgnoreCase) && !P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eO(), StringComparison.OrdinalIgnoreCase))
		{
			if (P_0.Length == 4)
			{
				char c = P_0[3];
				if (c >= '1' && c <= '9')
				{
					if (!P_0.StartsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eo(), StringComparison.OrdinalIgnoreCase))
					{
						return P_0.StartsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eP(), StringComparison.OrdinalIgnoreCase);
					}
					return true;
				}
			}
			return false;
		}
		return true;
	}
}

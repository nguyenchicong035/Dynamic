using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;

namespace CBoard.Windows.Office.Excel;

public static class CsvSniffer
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<char, bool> A;
	}

	private static readonly string[] m_A;

	static CsvSniffer()
	{
		CsvSniffer.m_A = new string[3]
		{
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ew(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eX(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ex()
		};
		Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
	}

	public static CsvDialect Detect(string path, CancellationToken token = default(CancellationToken))
	{
		Encoding encoding = A(path, token);
		using StreamReader streamReader = new StreamReader(path, encoding, detectEncodingFromByteOrderMarks: true);
		int[] array = new int[4];
		char[] array2 = new char[4] { ',', ';', '\t', '|' };
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2 = 0;
		int num3;
		while ((num < 20 || !flag2) && num2 < 65536 && (num3 = streamReader.Read()) >= 0)
		{
			if ((num2 & 0xFFF) == 0)
			{
				token.ThrowIfCancellationRequested();
			}
			if (num3 == 34)
			{
				flag = !flag;
			}
			if (!flag)
			{
				if (num3 == 10)
				{
					num++;
				}
				int num4 = Array.IndexOf(array2, (char)num3);
				if (num4 >= 0)
				{
					array[num4]++;
					flag2 = true;
				}
			}
			num2++;
		}
		return new CsvDialect(encoding, array2[Array.IndexOf(array, array.Max())]);
	}

	private static Encoding A(string P_0, CancellationToken P_1)
	{
		using FileStream fileStream = File.OpenRead(P_0);
		byte[] array = new byte[8192];
		int num = fileStream.Read(array);
		if (num >= 4 && ((ReadOnlySpan<byte>)array.AsSpan(0, 4)).SequenceEqual((ReadOnlySpan<byte>)new byte[4] { 0, 0, 254, 255 }))
		{
			return new UTF32Encoding(bigEndian: true, byteOrderMark: true, throwOnInvalidCharacters: true);
		}
		if (num >= 4 && ((ReadOnlySpan<byte>)array.AsSpan(0, 4)).SequenceEqual((ReadOnlySpan<byte>)new byte[4] { 255, 254, 0, 0 }))
		{
			return new UTF32Encoding(bigEndian: false, byteOrderMark: true, throwOnInvalidCharacters: true);
		}
		if (num >= 2 && array[0] == byte.MaxValue && array[1] == 254)
		{
			return new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true);
		}
		if (num >= 2 && array[0] == 254 && array[1] == byte.MaxValue)
		{
			return new UnicodeEncoding(bigEndian: true, byteOrderMark: true, throwOnInvalidBytes: true);
		}
		Decoder decoder = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetDecoder();
		char[] chars = new char[8192];
		long num2 = 0L;
		long num3 = 0L;
		bool flag = true;
		Encoding encoding = Encoding.GetEncoding(1258);
		Encoding encoding2 = Encoding.GetEncoding(1252);
		while (true)
		{
			P_1.ThrowIfCancellationRequested();
			if (flag)
			{
				try
				{
					decoder.GetChars(array, 0, num, chars, 0, num == 0);
				}
				catch (DecoderFallbackException)
				{
					flag = false;
				}
			}
			num2 += A(encoding.GetString(array, 0, num));
			num3 += A(encoding2.GetString(array, 0, num));
			if (num == 0)
			{
				break;
			}
			num = fileStream.Read(array);
		}
		return flag ? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true) : ((num2 > num3) ? encoding : encoding2);
	}

	private static int A(string P_0)
	{
		int num = 0;
		foreach (char c in P_0)
		{
			if (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eY().Contains(c))
			{
				num += 3;
			}
			bool flag;
			switch (c)
			{
			case '\u0300':
			case '\u0301':
			case '\u0303':
			case '\u0309':
			case '\u0323':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				num += 2;
			}
		}
		return num;
	}

	internal static string[]? A(TextReader P_0, char P_1, CancellationToken P_2)
	{
		if (P_0.Peek() < 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2;
		while ((num2 = P_0.Read()) >= 0)
		{
			if ((num & 0xFFF) == 0)
			{
				P_2.ThrowIfCancellationRequested();
			}
			if (flag)
			{
				if (num2 != 34)
				{
					stringBuilder.Append((char)num2);
				}
				else if (P_0.Peek() == 34)
				{
					P_0.Read();
					stringBuilder.Append('"');
				}
				else
				{
					flag = false;
					flag2 = true;
				}
			}
			else if (num2 == P_1)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				flag2 = false;
			}
			else
			{
				if ((num2 == 10 || num2 == 13) ? true : false)
				{
					if (num2 == 13 && P_0.Peek() == 10)
					{
						P_0.Read();
					}
					list.Add(stringBuilder.ToString());
					return list.ToArray();
				}
				if (num2 == 34 && stringBuilder.Length == 0 && !flag2)
				{
					flag = true;
				}
				else
				{
					if (flag2 || num2 == 34)
					{
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ey());
					}
					stringBuilder.Append((char)num2);
				}
			}
			if (stringBuilder.Length > 32767 || list.Count >= 16384)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, null, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eZ());
			}
			num++;
		}
		if (flag)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ez());
		}
		list.Add(stringBuilder.ToString());
		return list.ToArray();
	}

	internal static SpreadsheetCell a(string P_0)
	{
		string text = P_0.Trim();
		string text2 = text.TrimStart('+', '-');
		int num = text2.Count(char.IsAsciiDigit);
		if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.IsFinite(result))
		{
			if ((text2.Length <= 1 || text2[0] != '0' || !char.IsAsciiDigit(text2[1])) && num <= 15)
			{
				return new SpreadsheetCell(result);
			}
			return new SpreadsheetCell(P_0);
		}
		if (DateTime.TryParseExact(P_0, CsvSniffer.m_A, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
		{
			return new SpreadsheetCell(result2, (P_0.Length == 10) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fa() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FA());
		}
		return new SpreadsheetCell(P_0.Normalize(NormalizationForm.FormC));
	}
}

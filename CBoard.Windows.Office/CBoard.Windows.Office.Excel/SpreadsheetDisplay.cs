using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Excel;

public static class SpreadsheetDisplay
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<string, bool> A;

		public static Func<string, bool> a;

		public static Func<string, bool> B;

		public static Func<string, bool> b;

		public static Func<string, bool> C;

		internal bool A(string P_0)
		{
			if (P_0.StartsWith('[') && P_0.Length > 2)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hP().Contains(P_0[1]);
			}
			return false;
		}

		internal bool a(string P_0)
		{
			return Regex.IsMatch(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hp(), RegexOptions.IgnoreCase);
		}

		internal bool B(string P_0)
		{
			if (!P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FZ(), StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fA(), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}

		internal bool b(string P_0)
		{
			return Regex.IsMatch(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hp(), RegexOptions.IgnoreCase);
		}

		internal bool C(string P_0)
		{
			return Regex.IsMatch(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fa(), RegexOptions.IgnoreCase);
		}
	}

	private static readonly Regex m_A = new Regex(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fb(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	public static string Format(SpreadsheetCell cell, CultureInfo culture)
	{
		if (cell.Value == null)
		{
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		}
		if (cell.Value is string result)
		{
			return result;
		}
		object value = cell.Value;
		if (value is bool)
		{
			if (!(bool)value)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fr();
			}
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FS();
		}
		string numberFormat = cell.NumberFormat;
		if (string.IsNullOrEmpty(numberFormat) || numberFormat.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fs(), StringComparison.OrdinalIgnoreCase))
		{
			string text;
			if (!(cell.Value is DateTime dateTime))
			{
				text = Convert.ToString(cell.Value, culture);
				if (text == null)
				{
					return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
				}
			}
			else
			{
				text = dateTime.ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FT(), culture);
			}
			return text;
		}
		List<List<string>> list = new List<List<string>>
		{
			new List<string>()
		};
		foreach (Match item in SpreadsheetDisplay.m_A.Matches(numberFormat))
		{
			if (item.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ft())
			{
				list.Add(new List<string>());
			}
			else
			{
				list[list.Count - 1].Add(item.Value);
			}
		}
		value = cell.Value;
		double num = ((value is DateTime dateTime2) ? dateTime2.ToOADate() : ((!(value is TimeSpan timeSpan)) ? Convert.ToDouble(cell.Value, CultureInfo.InvariantCulture) : timeSpan.TotalDays));
		double num2 = num;
		int num3 = ((num2 < 0.0 && list.Count > 1) ? 1 : ((num2 == 0.0 && list.Count > 2) ? 2 : 0));
		for (int i = 0; i < Math.Min(3, list.Count); i++)
		{
			string text2 = list[i].FirstOrDefault((string P_0) => P_0.StartsWith('[') && P_0.Length > 2 && _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hP().Contains(P_0[1]));
			if (text2 == null)
			{
				continue;
			}
			Match match2 = Regex.Match(text2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FU());
			if (match2.Success && double.TryParse(match2.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				string value2 = match2.Groups[1].Value;
				bool flag = ((value2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fu()) ? (num2 < result2) : ((value2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FV()) ? (num2 > result2) : ((value2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fv()) ? (num2 <= result2) : ((value2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FW()) ? (num2 >= result2) : ((!(value2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fw())) ? (num2 == result2) : (num2 != result2))))));
				bool num4 = flag;
				num3 = Math.Min(i + 1, list.Count - 1);
				if (num4)
				{
					num3 = i;
					break;
				}
			}
		}
		List<string> list2 = list[num3];
		if (list2.Count == 0)
		{
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		}
		bool flag2 = list2.Any((string P_0) => Regex.IsMatch(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hp(), RegexOptions.IgnoreCase));
		StringBuilder stringBuilder = new StringBuilder();
		bool flag3 = list2.Any((string P_0) => P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FZ(), StringComparison.OrdinalIgnoreCase) || P_0.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fA(), StringComparison.OrdinalIgnoreCase));
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			string text3 = list2[num5];
			char c = text3[0];
			if ((c == '*' || c == '_') ? true : false)
			{
				continue;
			}
			if (text3[0] == '[')
			{
				if (flag2 && Regex.IsMatch(text3, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FX(), RegexOptions.IgnoreCase))
				{
					char c2 = char.ToLowerInvariant(text3[1]);
					double num6 = Math.Floor(Math.Abs(num2) * (double)(c2 switch
					{
						'm' => 1440, 
						'h' => 24, 
						_ => 86400, 
					}));
					stringBuilder.Append('"').Append(num6.ToString(new string('0', text3.Length - 2), culture)).Append('"');
				}
				else if (text3.StartsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fx(), StringComparison.Ordinal))
				{
					string value2 = text3;
					string value3 = value2.Substring(2, value2.Length - 1 - 2).Split('-')[0];
					stringBuilder.Append('"').Append(value3).Append('"');
				}
				continue;
			}
			if (!flag2)
			{
				stringBuilder.Append((text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FY()) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fy() : text3);
				continue;
			}
			if (text3.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FZ(), StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fz());
				continue;
			}
			if (text3.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fA(), StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append('t');
				continue;
			}
			c = text3[0];
			if ((c == '"' || c == '\\') ? true : false)
			{
				stringBuilder.Append(text3);
				continue;
			}
			string text4 = text3.ToLowerInvariant();
			if (Regex.IsMatch(text4, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fa()))
			{
				string text5 = list2.Take(num5).LastOrDefault((string P_0) => Regex.IsMatch(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hp(), RegexOptions.IgnoreCase))?.ToLowerInvariant();
				string text6 = list2.Skip(num5 + 1).FirstOrDefault((string P_0) => Regex.IsMatch(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fa(), RegexOptions.IgnoreCase))?.ToLowerInvariant();
				if (text4[0] == 'm')
				{
					text4 = new string(((text5 != null && text5.TrimStart('[').StartsWith('h')) || (text6 != null && text6.StartsWith('s'))) ? 'm' : 'M', text3.Length);
				}
				if (text4[0] == 'h' && !flag3)
				{
					text4 = new string('H', text3.Length);
				}
				stringBuilder.Append(text4);
			}
			else
			{
				stringBuilder.Append('"').Append(text3).Append('"');
			}
		}
		try
		{
			if (flag2)
			{
				return ((cell.Value is DateTime dateTime3) ? dateTime3 : DateTime.FromOADate(Math.Abs(num2))).ToString((stringBuilder.Length == 1) ? (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fB() + stringBuilder) : stringBuilder.ToString(), culture);
			}
			return ((num3 == 1 && num2 < 0.0) ? (0.0 - num2) : num2).ToString(stringBuilder.ToString(), culture);
		}
		catch (Exception ex) when (((ex is FormatException || ex is ArgumentException) ? 1 : 0) != 0)
		{
			return Convert.ToString(cell.Value, culture) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		}
	}
}

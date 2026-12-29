using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;

namespace CBoard.Windows.Office.Pdf;

public static class PageRanges
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct A
	{
		public int A;
	}

	public static IReadOnlyList<int> Parse(string text, int pageCount)
	{
		A a = default(A);
		a.A = pageCount;
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		if (string.IsNullOrWhiteSpace(text) || a.A < 1)
		{
			throw A(ref a);
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim().Split('-');
			int num;
			int num2;
			if (array2.Length == 1)
			{
				num = (num2 = A(array2[0], ref a));
			}
			else
			{
				if (array2.Length != 2 || (array2[0].Trim().Length <= 0 && array2[1].Trim().Length <= 0))
				{
					throw A(ref a);
				}
				num = ((array2[0].Trim().Length == 0) ? 1 : A(array2[0], ref a));
				num2 = ((array2[1].Trim().Length == 0) ? a.A : A(array2[1], ref a));
			}
			if (num < 1 || num2 > a.A || num > num2)
			{
				throw A(ref a);
			}
			for (int j = num - 1; j < num2; j++)
			{
				if (hashSet.Add(j))
				{
					list.Add(j);
				}
			}
		}
		return list.AsReadOnly();
	}

	[CompilerGenerated]
	internal static int A(string P_0, ref A P_1)
	{
		if (!int.TryParse(P_0.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			throw A(ref P_1);
		}
		return result;
	}

	[CompilerGenerated]
	internal static OfficeException A(ref A P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ck());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.A);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cL());
		return new OfficeException(OfficeErrorKind.Unsupported, null, null, defaultInterpolatedStringHandler.ToStringAndClear());
	}
}

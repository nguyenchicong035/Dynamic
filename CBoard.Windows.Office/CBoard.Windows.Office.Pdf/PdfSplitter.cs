using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;

namespace CBoard.Windows.Office.Pdf;

public static class PdfSplitter
{
	[CompilerGenerated]
	private sealed class A
	{
		public int A;

		internal int[] A(string P_0)
		{
			return PageRanges.Parse(P_0, this.A).ToArray();
		}
	}

	public static int CountOutputs(int pageCount, SplitPdfOptions options)
	{
		a(pageCount, options);
		return options.Mode switch
		{
			SplitPdfMode.EachPage => pageCount, 
			SplitPdfMode.EveryNPages => (pageCount - 1) / options.N + 1, 
			_ => A(pageCount, options).Length, 
		};
	}

	public static async Task SplitAsync(string input, Func<string, string> outputPath, SplitPdfOptions? options = null, Action<double>? progress = null, CancellationToken token = default(CancellationToken))
	{
		if ((object)options == null)
		{
			options = new SplitPdfOptions();
		}
		token.ThrowIfCancellationRequested();
		using PdfPageEditor pdfPageEditor = PdfPageEditor.Open(input, options.Password);
		int count = pdfPageEditor.Pages.Count;
		int num = CountOutputs(count, options);
		int[][] array = ((options.Mode == SplitPdfMode.Ranges) ? A(count, options) : null);
		int num2 = 0;
		progress?.Invoke(0.0);
		for (int i = 0; i < num; i++)
		{
			token.ThrowIfCancellationRequested();
			int[] array2 = ((array != null) ? array[i] : Enumerable.Range(num2, Math.Min((options.Mode == SplitPdfMode.EachPage) ? 1 : options.N, count - num2)).ToArray());
			string arg = A(input, array2, options.Mode == SplitPdfMode.EachPage, count);
			await pdfPageEditor.ExtractAsync(array2, outputPath(arg), token).ConfigureAwait(continueOnCapturedContext: false);
			num2 += array2.Length;
			progress?.Invoke(((double)i + 1.0) / (double)num);
		}
		token.ThrowIfCancellationRequested();
	}

	private static string A(string P_0, int[] P_1, bool P_2, int P_3)
	{
		string text;
		if (!P_2)
		{
			if (P_1.Length != 1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(P_1[0] + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ao());
				defaultInterpolatedStringHandler.AppendFormatted(P_1[^1] + 1);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text = (P_1[0] + 1).ToString(CultureInfo.InvariantCulture);
			}
		}
		else
		{
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dA() + (P_1[0] + 1).ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.da() + Math.Max(3, P_3.ToString(CultureInfo.InvariantCulture).Length), CultureInfo.InvariantCulture);
		}
		string text2 = text;
		return Path.GetFileNameWithoutExtension(P_0) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dB() + text2 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.db();
	}

	private static int[][] A(int P_0, SplitPdfOptions P_1)
	{
		return (from text in (P_1.Ranges ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d()).Split(',')
			select PageRanges.Parse(text, P_0).ToArray()).ToArray();
	}

	private static void a(int P_0, SplitPdfOptions P_1)
	{
		ArgumentNullException.ThrowIfNull(P_1, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		if (P_0 < 1 || !Enum.IsDefined(P_1.Mode) || (P_1.Mode == SplitPdfMode.EveryNPages && P_1.N < 1))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, null, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dc());
		}
	}
}

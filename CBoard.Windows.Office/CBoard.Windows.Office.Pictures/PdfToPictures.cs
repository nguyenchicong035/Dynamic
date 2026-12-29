using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office.Pictures;

public static class PdfToPictures
{
	public static async Task ConvertAsync(string input, Func<string, string> outputPath, PdfToPicturesOptions? options = null, Action<double>? progress = null, CancellationToken token = default(CancellationToken))
	{
		if ((object)options == null)
		{
			options = new PdfToPicturesOptions();
		}
		int dpi = options.Dpi;
		bool flag = ((dpi == 72 || dpi == 150 || dpi == 300) ? true : false);
		if (!flag || !Enum.IsDefined(options.Format))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, input);
		}
		token.ThrowIfCancellationRequested();
		using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(input, options.Password);
		IReadOnlyList<int> readOnlyList;
		if (options.Pages != null)
		{
			readOnlyList = PageRanges.Parse(options.Pages, pdfiumDocument.PageCount);
		}
		else
		{
			IReadOnlyList<int> readOnlyList2 = Enumerable.Range(0, pdfiumDocument.PageCount).ToArray();
			readOnlyList = readOnlyList2;
		}
		IReadOnlyList<int> readOnlyList3 = readOnlyList;
		string text = ((pdfiumDocument.PageCount > 999) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ha() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HA());
		progress?.Invoke(0.0);
		for (int i = 0; i < readOnlyList3.Count; i++)
		{
			token.ThrowIfCancellationRequested();
			string arg = Path.GetFileNameWithoutExtension(input) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HB() + (readOnlyList3[i] + 1).ToString(text, CultureInfo.InvariantCulture) + ((options.Format == PictureFormat.Jpg) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cf() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cF());
			await A(pdfiumDocument, readOnlyList3[i], outputPath(arg), options, token).ConfigureAwait(continueOnCapturedContext: false);
			progress?.Invoke(((double)i + 1.0) / (double)readOnlyList3.Count);
		}
		token.ThrowIfCancellationRequested();
	}

	private static async Task A(PdfiumDocument P_0, int P_1, string P_2, PdfToPicturesOptions P_3, CancellationToken P_4)
	{
		RenderedPage renderedPage = P_0.Render(P_1, P_3.Dpi);
		P_4.ThrowIfCancellationRequested();
		using FileStream fileStream = new FileStream(P_2, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
		await d.A(fileStream, renderedPage.Bgra, renderedPage.Width, renderedPage.Height, P_3.Dpi, P_3.Dpi, P_3.Format == PictureFormat.Jpg, false, P_4).ConfigureAwait(continueOnCapturedContext: false);
	}
}

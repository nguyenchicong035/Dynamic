using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office;

public sealed class ExtractPdfTool : IOfficeTool
{
	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ee();

	public async Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		ExtractPdfOptions extractPdfOptions2;
		if (options != null)
		{
			if (!(options is ExtractPdfOptions extractPdfOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JC(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			extractPdfOptions2 = extractPdfOptions;
		}
		else
		{
			extractPdfOptions2 = new ExtractPdfOptions();
		}
		ExtractPdfOptions extractPdfOptions3 = extractPdfOptions2;
		token.ThrowIfCancellationRequested();
		string text = context.Inputs[0];
		using PdfPageEditor pdfPageEditor = extractPdfOptions3.StagedEditor?.Snapshot() ?? PdfPageEditor.Open(text, extractPdfOptions3.Password);
		IReadOnlyList<int> pages = PageRanges.Parse(extractPdfOptions3.Pages, pdfPageEditor.Pages.Count);
		context.Report(0.5);
		string output = context.Produce(extractPdfOptions3.OutputName ?? (Path.GetFileNameWithoutExtension(text) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jc()), text);
		await pdfPageEditor.ExtractAsync(pages, output, token).ConfigureAwait(continueOnCapturedContext: false);
		context.Report(1.0);
	}
}

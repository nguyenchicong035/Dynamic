using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;

namespace CBoard.Windows.Office;

public sealed class ToPdfTool(EngineLocator locator) : IOfficeTool
{
	[CompilerGenerated]
	private EngineLocator A = locator;

	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ec();

	public async Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		string text = context.Inputs[0];
		OfficeFamily family = OfficeFormats.FamilyOf(Path.GetExtension(text)) ?? throw new OfficeException(OfficeErrorKind.Unsupported, text);
		IConversionEngine? obj = this.locator.Best(family) ?? throw new OfficeException(OfficeErrorKind.EngineMissing, text);
		object options = context.Options;
		PdfConvertOptions pdfConvertOptions2;
		if (options != null)
		{
			if (!(options is PdfConvertOptions pdfConvertOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jg(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			pdfConvertOptions2 = pdfConvertOptions;
		}
		else
		{
			pdfConvertOptions2 = new PdfConvertOptions();
		}
		PdfConvertOptions options2 = pdfConvertOptions2;
		context.Report(0.0);
		string output = context.Produce(Path.GetFileNameWithoutExtension(text) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), text);
		Task task = obj.ToPdfAsync(text, output, options2, token);
		context.Report(0.1);
		await task.ConfigureAwait(continueOnCapturedContext: false);
		context.Report(1.0);
	}
}

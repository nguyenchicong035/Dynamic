using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Excel;
using CBoard.Windows.Office.Jobs;

namespace CBoard.Windows.Office;

public sealed class MergeExcelTool(EngineLocator? engines = null) : IOfficeTool
{
	[CompilerGenerated]
	private EngineLocator? A = engines;

	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eH();

	public async Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count == 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		MergeExcelOptions mergeExcelOptions2;
		if (options != null)
		{
			if (!(options is MergeExcelOptions mergeExcelOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JD(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			mergeExcelOptions2 = mergeExcelOptions;
		}
		else
		{
			mergeExcelOptions2 = new MergeExcelOptions();
		}
		MergeExcelOptions mergeExcelOptions3 = mergeExcelOptions2;
		string text = context.Inputs[0];
		string text2 = mergeExcelOptions3.FileName ?? (Path.GetFileNameWithoutExtension(text) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jd());
		if (string.IsNullOrWhiteSpace(text2) || text2.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || !text2.EndsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FE(), StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(text2)))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		await ExcelMerger.MergeAsync(context.Inputs, context.Produce(text2, text), mergeExcelOptions3, context.Report, token, this.engines).ConfigureAwait(continueOnCapturedContext: false);
	}
}

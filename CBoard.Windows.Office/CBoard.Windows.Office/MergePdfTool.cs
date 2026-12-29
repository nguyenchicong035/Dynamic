using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office;

public sealed class MergePdfTool : IOfficeTool
{
	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eF();

	public Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count == 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		MergePdfOptions mergePdfOptions2;
		if (options != null)
		{
			if (!(options is MergePdfOptions mergePdfOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gb(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			mergePdfOptions2 = mergePdfOptions;
		}
		else
		{
			mergePdfOptions2 = new MergePdfOptions();
		}
		MergePdfOptions mergePdfOptions3 = mergePdfOptions2;
		string text = context.Inputs[0];
		string text2 = mergePdfOptions3.FileName ?? (Path.GetFileNameWithoutExtension(text) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gc());
		if (!ValidFileName(text2))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		string output = context.Produce(text2, text);
		return PdfMerger.MergeAsync(context.Inputs, output, mergePdfOptions3, context.Report, token);
	}

	public static bool ValidFileName(string name)
	{
		if (!string.IsNullOrWhiteSpace(name) && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && name.EndsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), StringComparison.OrdinalIgnoreCase))
		{
			return !string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(name));
		}
		return false;
	}
}

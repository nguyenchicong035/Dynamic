using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pictures;

namespace CBoard.Windows.Office;

public sealed class PicturesToPdfTool : IOfficeTool
{
	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eD();

	public Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count == 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		PicturesToPdfOptions picturesToPdfOptions2;
		if (options != null)
		{
			if (!(options is PicturesToPdfOptions picturesToPdfOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gd(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			picturesToPdfOptions2 = picturesToPdfOptions;
		}
		else
		{
			picturesToPdfOptions2 = new PicturesToPdfOptions();
		}
		PicturesToPdfOptions options2 = picturesToPdfOptions2;
		string text = context.Inputs[0];
		string output = context.Produce(Path.GetFileNameWithoutExtension(text) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), text);
		return PicturesToPdf.ConvertAsync(context.Inputs, output, options2, context.Report, token);
	}
}

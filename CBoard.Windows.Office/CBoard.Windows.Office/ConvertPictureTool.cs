using System;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pictures;

namespace CBoard.Windows.Office;

public sealed class ConvertPictureTool : IOfficeTool
{
	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eG();

	public Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		ConvertPictureOptions convertPictureOptions2;
		if (options != null)
		{
			if (!(options is ConvertPictureOptions convertPictureOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GE(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			convertPictureOptions2 = convertPictureOptions;
		}
		else
		{
			convertPictureOptions2 = new ConvertPictureOptions();
		}
		ConvertPictureOptions convertPictureOptions3 = convertPictureOptions2;
		string text = context.Inputs[0];
		return PictureFiles.ConvertAsync(text, context.Produce(PictureFiles.ConvertedName(text, convertPictureOptions3.Format), text), convertPictureOptions3.Format, token, context.Report);
	}
}

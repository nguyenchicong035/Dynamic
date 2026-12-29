using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office;

public sealed class SplitPdfTool : IOfficeTool
{
	[CompilerGenerated]
	private sealed class A
	{
		public JobContext A;

		public string A;

		internal string A(string P_0)
		{
			return this.A.Produce(P_0, this.A);
		}
	}

	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eE();

	public Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		SplitPdfOptions splitPdfOptions2;
		if (options != null)
		{
			if (!(options is SplitPdfOptions splitPdfOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ge(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			splitPdfOptions2 = splitPdfOptions;
		}
		else
		{
			splitPdfOptions2 = new SplitPdfOptions();
		}
		SplitPdfOptions options2 = splitPdfOptions2;
		string A = context.Inputs[0];
		return PdfSplitter.SplitAsync(A, (string P_0) => context.Produce(P_0, A), options2, context.Report, token);
	}
}

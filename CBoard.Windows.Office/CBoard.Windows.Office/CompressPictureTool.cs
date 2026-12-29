using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using CBoard.Windows.Office.Pictures;

namespace CBoard.Windows.Office;

public sealed class CompressPictureTool : IOfficeTool
{
	[CompilerGenerated]
	private sealed class A
	{
		public string A;

		public string a;

		public CancellationToken A;

		public JobContext A;

		public CompressPictureOptions A;

		internal Task<CompressResult> A(PdfCompressionLevel P_0)
		{
			a a = new a
			{
				A = this,
				A = P_0
			};
			return PictureFiles.CompressAsync(this.A, this.a, a.A, this.A, a.A);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public PdfCompressionLevel A;

		public A A;

		internal void A(double P_0)
		{
			this.A.A.Report(((double)(this.A - this.A.A.Level) + P_0) / (double)(3 - this.A.A.Level));
		}
	}

	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eg();

	public async Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		CompressPictureOptions compressPictureOptions2;
		if (options != null)
		{
			if (!(options is CompressPictureOptions compressPictureOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jf(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			compressPictureOptions2 = compressPictureOptions;
		}
		else
		{
			compressPictureOptions2 = new CompressPictureOptions();
		}
		CompressPictureOptions A = compressPictureOptions2;
		string A2 = context.Inputs[0];
		string text = PictureFiles.CompressedName(A2, A.Suffix);
		string a = Path.Combine(context.WorkFolder, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JG() + Path.GetExtension(text));
		A CS_0024_003C_003E8__locals0;
		CompressResult compressResult = await CompressPdfTool.A(A.Level, a, delegate(PdfCompressionLevel P_0)
		{
			a a2 = new a();
			a2.A = CS_0024_003C_003E8__locals0;
			a2.A = P_0;
			return PictureFiles.CompressAsync(A2, a, a2.A, token, a2.A);
		}, token).ConfigureAwait(continueOnCapturedContext: false);
		if (!compressResult.KeptOriginal)
		{
			File.Move(a, context.Produce(text, A2));
		}
		context.SetResult(compressResult);
	}
}

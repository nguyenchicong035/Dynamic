using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office;

public sealed class CompressPdfTool : IOfficeTool
{
	[CompilerGenerated]
	private sealed class A
	{
		public string A;

		public string a;

		public string B;

		public JobContext A;

		public CompressPdfOptions A;

		public CancellationToken A;

		internal Task<CompressResult> A(PdfCompressionLevel P_0)
		{
			a a = new a
			{
				A = this,
				A = P_0
			};
			return PdfCompressor.CompressAsync(this.A, this.a, a.A, B, a.A, this.A);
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

	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ef();

	public async Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		CompressPdfOptions compressPdfOptions2;
		if (options != null)
		{
			if (!(options is CompressPdfOptions compressPdfOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JB(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			compressPdfOptions2 = compressPdfOptions;
		}
		else
		{
			compressPdfOptions2 = new CompressPdfOptions();
		}
		CompressPdfOptions A = compressPdfOptions2;
		string A2 = context.Inputs[0];
		string B = A.Passwords?.GetValueOrDefault(A2) ?? A.Password;
		using (new FileStream(A2, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			string a = Path.Combine(context.WorkFolder, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jb());
			A CS_0024_003C_003E8__locals0;
			CompressResult compressResult = await CompressPdfTool.A(A.Level, a, delegate(PdfCompressionLevel P_0)
			{
				a a2 = new a();
				a2.A = CS_0024_003C_003E8__locals0;
				a2.A = P_0;
				return PdfCompressor.CompressAsync(A2, a, a2.A, B, a2.A, token);
			}, token).ConfigureAwait(continueOnCapturedContext: false);
			if (!compressResult.KeptOriginal)
			{
				File.Move(a, context.Produce(Path.GetFileNameWithoutExtension(A2) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), A2));
			}
			context.SetResult(compressResult);
		}
	}

	internal static async Task<CompressResult> A(PdfCompressionLevel P_0, string P_1, Func<PdfCompressionLevel, Task<CompressResult>> P_2, CancellationToken P_3 = default(CancellationToken))
	{
		if (!Enum.IsDefined(P_0))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		PdfCompressionLevel pdfCompressionLevel = P_0;
		CompressResult compressResult2;
		while (true)
		{
			P_3.ThrowIfCancellationRequested();
			CompressResult compressResult = (await P_2(pdfCompressionLevel).ConfigureAwait(continueOnCapturedContext: false))._003CClone_003E_0024();
			compressResult.UsedLevel = pdfCompressionLevel;
			compressResult2 = compressResult;
			P_3.ThrowIfCancellationRequested();
			if (!compressResult2.KeptOriginal && compressResult2.After < compressResult2.Before)
			{
				return compressResult2;
			}
			File.Delete(P_1);
			if (pdfCompressionLevel == PdfCompressionLevel.Strong)
			{
				break;
			}
			pdfCompressionLevel++;
		}
		CompressResult compressResult3 = compressResult2._003CClone_003E_0024();
		compressResult3.KeptOriginal = true;
		return compressResult3;
	}
}

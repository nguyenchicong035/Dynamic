using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace CBoard.Windows.Office;

public sealed class PdfToWordTool(EngineLocator locator) : IOfficeTool
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<char, bool> A;

		internal bool A(char P_0)
		{
			return !char.IsWhiteSpace(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public string A;

		public PdfToWordOptions A;

		public JobContext A;

		internal string A()
		{
			return PdfToWordTool.A(this.A, this.A.Passwords?.GetValueOrDefault(this.A), this.A.WorkFolder);
		}
	}

	[CompilerGenerated]
	private EngineLocator m_A = locator;

	internal const int A = 20;

	public string Id => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eI();

	public async Task RunAsync(JobContext context, CancellationToken token)
	{
		if (context.Inputs.Count != 1)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		object options = context.Options;
		PdfToWordOptions pdfToWordOptions2;
		if (options != null)
		{
			if (!(options is PdfToWordOptions pdfToWordOptions))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JF(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GC());
			}
			pdfToWordOptions2 = pdfToWordOptions;
		}
		else
		{
			pdfToWordOptions2 = new PdfToWordOptions();
		}
		PdfToWordOptions A = pdfToWordOptions2;
		string A2 = context.Inputs[0];
		IConversionEngine conversionEngine = this.locator.Best(OfficeFamily.Word);
		if (!(conversionEngine is MsOfficeEngine msOfficeEngine))
		{
			throw new OfficeException(OfficeErrorKind.EngineMissing, A2);
		}
		context.Report(0.0);
		string input = await Task.Run(() => PdfToWordTool.A(A2, A.Passwords?.GetValueOrDefault(A2), context.WorkFolder), token).ConfigureAwait(continueOnCapturedContext: false);
		string output = context.Produce(Path.GetFileNameWithoutExtension(A2) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I(), A2);
		context.Report(0.1);
		await msOfficeEngine.ToOoxmlAsync(input, output, token).ConfigureAwait(continueOnCapturedContext: false);
		context.Report(1.0);
	}

	internal static string A(string P_0, string? password, string P_2)
	{
		using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(P_0, password);
		int pageCount = pdfiumDocument.PageCount;
		if (pageCount == 0)
		{
			throw new OfficeException(OfficeErrorKind.Damaged, P_0);
		}
		long num = 0L;
		long num2 = 20L * (long)pageCount;
		for (int i = 0; i < pageCount; i++)
		{
			if (num >= num2)
			{
				break;
			}
			num += pdfiumDocument.GetText(i).Count((char c) => !char.IsWhiteSpace(c));
		}
		if (num < num2)
		{
			throw new OfficeException(OfficeErrorKind.NoText, P_0);
		}
		if (!pdfiumDocument.IsEncrypted)
		{
			return P_0;
		}
		if (new FileInfo(P_0).Length > 33554432)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_0, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cQ());
		}
		string text = Path.Combine(P_2, Path.GetFileName(P_0));
		File.WriteAllBytes(text, pdfiumDocument.A(33554432L));
		return text;
	}
}

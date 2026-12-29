using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace CBoard.Windows.Office.Pdf;

public static class PdfMerger
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<string, string> A;
	}

	[CompilerGenerated]
	private sealed class a
	{
		public CancellationToken A;

		public PdfDocument A;

		public int A;
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		public PdfDocument A;

		public E A;

		public a A;

		internal bool A(KeyValuePair<string, string> P_0)
		{
			return StringComparer.OrdinalIgnoreCase.Equals(Path.GetFullPath(P_0.Key), this.A);
		}

		internal bool A()
		{
			Dictionary<PdfObjectID, PdfPage> dictionary = new Dictionary<PdfObjectID, PdfPage>();
			for (int i = 0; i < this.A.PageCount; i++)
			{
				this.A.A.ThrowIfCancellationRequested();
				PdfPage pdfPage = this.A.Pages[i];
				dictionary.Add(pdfPage.Internals.ObjectID, this.A.A.AddPage(pdfPage));
			}
			PdfPage pdfPage2 = dictionary[this.A.Pages[0].Internals.ObjectID];
			PdfOutline pdfOutline = this.A.A.Outlines.Add(Path.GetFileName(this.A), pdfPage2, opened: true);
			G.A(this.A.Outlines, pdfOutline.Outlines, dictionary, pdfPage2);
			if (this.A.A == 0)
			{
				this.A.A(this.A.A);
			}
			return true;
		}
	}

	public static async Task MergeAsync(IReadOnlyList<string> inputs, string output, MergePdfOptions? options = null, Action<double>? progress = null, CancellationToken token = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(inputs, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.g());
		if (inputs.Count == 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		string[] array = inputs.Select(Path.GetFullPath).ToArray();
		string fullPath = Path.GetFullPath(output);
		if (((ReadOnlySpan<string>)array).Contains(fullPath, (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, fullPath, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HV());
		}
		token.ThrowIfCancellationRequested();
		PdfDocument A = new PdfDocument();
		try
		{
			progress?.Invoke(0.0);
			for (int i = 0; i < array.Length; i++)
			{
				token.ThrowIfCancellationRequested();
				string A2 = array[i];
				string password = options?.Passwords?.FirstOrDefault((KeyValuePair<string, string> P_0) => StringComparer.OrdinalIgnoreCase.Equals(Path.GetFullPath(P_0.Key), A2)).Value;
				E A3 = E.A(A2, password);
				try
				{
					PdfDocument A4 = A3.A(PdfDocumentOpenMode.Import);
					try
					{
						E.A(A2, delegate
						{
							Dictionary<PdfObjectID, PdfPage> dictionary = new Dictionary<PdfObjectID, PdfPage>();
							for (int j = 0; j < A4.PageCount; j++)
							{
								token.ThrowIfCancellationRequested();
								PdfPage pdfPage = A4.Pages[j];
								dictionary.Add(pdfPage.Internals.ObjectID, A.AddPage(pdfPage));
							}
							PdfPage pdfPage2 = dictionary[A4.Pages[0].Internals.ObjectID];
							PdfOutline pdfOutline = A.Outlines.Add(Path.GetFileName(A2), pdfPage2, opened: true);
							G.A(A4.Outlines, pdfOutline.Outlines, dictionary, pdfPage2);
							if (i == 0)
							{
								A3.A(A);
							}
							return true;
						});
						progress?.Invoke(((double)i + 1.0) / (double)array.Length);
					}
					finally
					{
						if (A4 != null)
						{
							((IDisposable)A4).Dispose();
						}
					}
				}
				finally
				{
					if (A3 != null)
					{
						((IDisposable)A3).Dispose();
					}
				}
			}
			token.ThrowIfCancellationRequested();
			using FileStream fileStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
			_ = 1;
			try
			{
				await E.A(A, fileStream, array[0]).ConfigureAwait(continueOnCapturedContext: false);
				token.ThrowIfCancellationRequested();
				await fileStream.FlushAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				fileStream.Dispose();
				File.Delete(fullPath);
				throw;
			}
		}
		finally
		{
			if (A != null)
			{
				((IDisposable)A).Dispose();
			}
		}
	}
}

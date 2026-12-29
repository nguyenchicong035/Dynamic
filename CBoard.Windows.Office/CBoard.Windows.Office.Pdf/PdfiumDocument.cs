using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using PDFiumCore;
using PDFiumCore.Delegates;

namespace CBoard.Windows.Office.Pdf;

public sealed class PdfiumDocument : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<char, bool> A;

		public static Func<PdfSearchHit, int> A;

		internal bool A(char P_0)
		{
			return P_0 > '\u007f';
		}

		internal int A(PdfSearchHit P_0)
		{
			return P_0.Start;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public long A;

		public PdfiumDocument A;

		public MemoryStream A;

		public Exception A;

		internal unsafe int A(nint P_0, nint P_1, ulong P_2)
		{
			try
			{
				if (P_2 > (ulong)Math.Max(0L, this.A - this.A.Length))
				{
					throw new OfficeException(OfficeErrorKind.Unsupported, this.A.m_A, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cQ());
				}
				this.A.Write(new ReadOnlySpan<byte>((void*)P_1, checked((int)P_2)));
				return 1;
			}
			catch (Exception a)
			{
				this.A = a;
				return 0;
			}
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public IReadOnlySet<string> A;

		public CancellationToken A;

		public double A;

		public PdfiumDocument A;

		public bool A;

		public Func_int___IntPtr A;

		internal RenderedPage A(FpdfPageT page)
		{
			b b = new b
			{
				A = this,
				A = page
			};
			return PdfiumDocument.A(b.A, this.A, (Func<RenderedPage>)b.A);
		}

		internal int A(nint P_0)
		{
			return this.A.IsCancellationRequested ? 1 : 0;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public FpdfPageT A;

		public B A;

		internal RenderedPage A()
		{
			this.A.A.ThrowIfCancellationRequested();
			checked
			{
				int num = (int)Math.Round((double)fpdfview.FPDF_GetPageWidthF(this.A) * this.A.A / 72.0);
				int num2 = (int)Math.Round((double)fpdfview.FPDF_GetPageHeightF(this.A) * this.A.A / 72.0);
				if (num <= 0 || num2 <= 0)
				{
					throw new OfficeException(OfficeErrorKind.Damaged, this.A.A.m_A);
				}
				int num3 = num * 4;
				byte[] array = new byte[num3 * num2];
				GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				try
				{
					FpdfBitmapT fpdfBitmapT = fpdfview.FPDFBitmapCreateEx(num, num2, 4, gCHandle.AddrOfPinnedObject(), num3);
					if (fpdfBitmapT == null || fpdfBitmapT.__Instance == IntPtr.Zero)
					{
						throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HU());
					}
					try
					{
						fpdfview.FPDFBitmapFillRect(fpdfBitmapT, 0, 0, num, num2, 4294967295uL);
						using IFSDK_PAUSE iFSDK_PAUSE = new IFSDK_PAUSE
						{
							Version = 1
						};
						iFSDK_PAUSE.NeedToPauseNow = this.A.A;
						try
						{
							int num4;
							for (num4 = fpdf_progressive.FPDF_RenderPageBitmapStart(fpdfBitmapT, this.A, 0, 0, num, num2, 0, (this.A.A ? 1 : 0) | 0x200, iFSDK_PAUSE); num4 == 1; num4 = fpdf_progressive.FPDF_RenderPageContinue(this.A, iFSDK_PAUSE))
							{
								this.A.A.ThrowIfCancellationRequested();
							}
							this.A.A.ThrowIfCancellationRequested();
							if (num4 != 2)
							{
								throw new OfficeException(OfficeErrorKind.Damaged, this.A.A.m_A);
							}
						}
						finally
						{
							fpdf_progressive.FPDF_RenderPageClose(this.A);
						}
						if (this.A.A)
						{
							FpdfFormHandleT fpdfFormHandleT = this.A.A.a();
							if (fpdfFormHandleT != null)
							{
								fpdf_formfill.FPDF_FFLDraw(fpdfFormHandleT, fpdfBitmapT, this.A, 0, 0, num, num2, 0, 1);
							}
						}
						return new RenderedPage(array, num, num2, num3);
					}
					finally
					{
						fpdfview.FPDFBitmapDestroy(fpdfBitmapT);
					}
				}
				finally
				{
					gCHandle.Free();
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct C<A> where A : notnull
	{
		public FpdfAnnotationT A;
	}

	[CompilerGenerated]
	private sealed class c
	{
		public FpdfSignatureT A;

		internal ulong A(nint P_0, ulong P_1)
		{
			return fpdf_signature.FPDFSignatureObjGetContents(this.A, P_0, P_1);
		}

		internal unsafe ulong a(nint P_0, ulong P_1)
		{
			return fpdf_signature.FPDFSignatureObjGetSubFilter(this.A, (sbyte*)P_0, P_1);
		}

		internal ulong B(nint P_0, ulong P_1)
		{
			return fpdf_signature.FPDFSignatureObjGetReason(this.A, P_0, P_1);
		}

		internal unsafe ulong b(nint P_0, ulong P_1)
		{
			return fpdf_signature.FPDFSignatureObjGetTime(this.A, (sbyte*)P_0, P_1);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public CancellationToken A;

		public string A;

		public int A;

		internal List<PdfSearchHit> A(FpdfPageT P_0, FpdfTextpageT P_1)
		{
			this.A.ThrowIfCancellationRequested();
			List<PdfSearchHit> list = new List<PdfSearchHit>();
			if (this.A.Length == 0)
			{
				return list;
			}
			ushort[] array = MemoryMarshal.Cast<byte, ushort>(Encoding.Unicode.GetBytes(this.A + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hu()).AsSpan()).ToArray();
			FpdfSchhandleT fpdfSchhandleT = fpdf_text.FPDFTextFindStart(P_1, ref array[0], 0uL, 0);
			if (fpdfSchhandleT == null || fpdfSchhandleT.__Instance == IntPtr.Zero)
			{
				return list;
			}
			try
			{
				while (fpdf_text.FPDFTextFindNext(fpdfSchhandleT) != 0)
				{
					this.A.ThrowIfCancellationRequested();
					int num = fpdf_text.FPDFTextGetSchResultIndex(fpdfSchhandleT);
					int num2 = fpdf_text.FPDFTextGetSchCount(fpdfSchhandleT);
					list.Add(new PdfSearchHit(this.A, num, num2, a(P_0, P_1, num, num2)));
				}
			}
			finally
			{
				fpdf_text.FPDFTextFindClose(fpdfSchhandleT);
			}
			if (this.A.Any(PdfiumDocument.A.A.A))
			{
				StringBuilder stringBuilder = new StringBuilder();
				List<int> list2 = new List<int>();
				for (int i = 0; i < fpdf_text.FPDFTextCountChars(P_1); i++)
				{
					this.A.ThrowIfCancellationRequested();
					uint num3 = fpdf_text.FPDFTextGetUnicode(P_1, i);
					string text = (Rune.IsValid((int)num3) ? char.ConvertFromUtf32((int)num3).ToUpperInvariant() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hu());
					stringBuilder.Append(text);
					for (int j = 0; j < text.Length; j++)
					{
						list2.Add(i);
					}
				}
				string text2 = stringBuilder.ToString();
				string text3 = this.A.ToUpperInvariant();
				int startIndex = 0;
				while ((startIndex = text2.IndexOf(text3, startIndex, StringComparison.Ordinal)) >= 0)
				{
					d d = new d();
					this.A.ThrowIfCancellationRequested();
					d.A = list2[startIndex];
					int num4 = list2[startIndex + text3.Length - 1] - d.A + 1;
					if (!list.Any(d.A))
					{
						list.Add(new PdfSearchHit(this.A, d.A, num4, a(P_0, P_1, d.A, num4)));
					}
					startIndex += text3.Length;
				}
			}
			return list.OrderBy(PdfiumDocument.A.A.A).ToList();
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public int A;

		internal bool A(PdfSearchHit P_0)
		{
			return P_0.Start == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public double A;

		public double a;

		public double B;

		internal int A(FpdfPageT P_0, FpdfTextpageT P_1)
		{
			return PdfiumDocument.A(P_0, P_1, this.A, a, B);
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public int A;

		public int a;

		internal PdfTextSelection A(FpdfPageT P_0, FpdfTextpageT P_1)
		{
			return PdfiumDocument.A(P_0, P_1, this.A, a);
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public double A;

		public double a;

		internal PdfTextSelection A(FpdfPageT P_0, FpdfTextpageT P_1)
		{
			f f = default(f);
			f.A = P_1;
			int num = PdfiumDocument.A(P_0, f.A, this.A, a, 8.0);
			if (num < 0)
			{
				return new PdfTextSelection(0, 0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), Array.Empty<PdfTextRect>());
			}
			int num2 = num;
			int i = num + 1;
			if (PdfiumDocument.A(num, ref f))
			{
				while (num2 > 0 && PdfiumDocument.A(num2 - 1, ref f))
				{
					num2--;
				}
				for (int num3 = fpdf_text.FPDFTextCountChars(f.A); i < num3 && PdfiumDocument.A(i, ref f); i++)
				{
				}
			}
			return PdfiumDocument.A(P_0, f.A, num2, i - num2);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct f
	{
		public FpdfTextpageT A;
	}

	[CompilerGenerated]
	private sealed class G
	{
		public double A;

		public double a;

		public double B;

		public double b;

		internal PdfTextRect? A(FpdfPageT P_0)
		{
			return PdfiumDocument.A(P_0, this.A, a, B, b);
		}
	}

	[CompilerGenerated]
	private sealed class g<A> where A : notnull
	{
		public PdfiumDocument A;

		public Func<FpdfPageT, FpdfTextpageT, A> A;

		internal A A(FpdfPageT page)
		{
			FpdfTextpageT fpdfTextpageT = fpdf_text.FPDFTextLoadPage(page);
			if (fpdfTextpageT == null || fpdfTextpageT.__Instance == IntPtr.Zero)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.A.m_A);
			}
			try
			{
				return this.A(page, fpdfTextpageT);
			}
			finally
			{
				fpdf_text.FPDFTextClosePage(fpdfTextpageT);
			}
		}
	}

	private readonly FileStream m_A;

	private readonly FPDF_FILEACCESS m_A;

	private readonly Func_int___IntPtr_ulong_bytePtr_ulong m_A;

	private readonly string m_A;

	private FpdfDocumentT? m_A;

	private FpdfFormHandleT? m_A;

	private FPDF_FORMFILLINFO? m_A;

	public int PageCount
	{
		get
		{
			lock (global::A.f.A)
			{
				A();
				return fpdfview.FPDF_GetPageCount(this.m_A);
			}
		}
	}

	internal bool IsEncrypted
	{
		get
		{
			lock (global::A.f.A)
			{
				A();
				return fpdfview.FPDF_GetSecurityHandlerRevision(this.m_A) >= 0;
			}
		}
	}

	public int SignatureCount
	{
		get
		{
			lock (global::A.f.A)
			{
				A();
				return Math.Max(0, fpdf_signature.FPDF_GetSignatureCount(this.m_A));
			}
		}
	}

	private unsafe PdfiumDocument(string path)
	{
		this.m_A = path;
		this.m_A = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
		this.m_A = A;
		try
		{
			this.m_A = new FPDF_FILEACCESS
			{
				MFileLen = checked((ulong)this.m_A.Length),
				MGetBlock = this.m_A
			};
		}
		catch
		{
			this.m_A.Dispose();
			throw;
		}
	}

	public static PdfiumDocument Open(string path, string? password = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Db());
		lock (global::A.f.A)
		{
			global::A.f.A();
			PdfiumDocument pdfiumDocument = new PdfiumDocument(path);
			try
			{
				pdfiumDocument.m_A = fpdfview.FPDF_LoadCustomDocument(pdfiumDocument.m_A, password);
				if (pdfiumDocument.m_A == null || pdfiumDocument.m_A.__Instance == IntPtr.Zero)
				{
					throw new OfficeException((fpdfview.FPDF_GetLastError() != 4) ? OfficeErrorKind.Damaged : ((password == null) ? OfficeErrorKind.PasswordRequired : OfficeErrorKind.WrongPassword), path);
				}
				return pdfiumDocument;
			}
			catch
			{
				pdfiumDocument.Dispose();
				throw;
			}
		}
	}

	private unsafe int A(nint P_0, ulong P_1, byte* P_2, ulong P_3)
	{
		checked
		{
			try
			{
				this.m_A.Position = (long)P_1;
				this.m_A.ReadExactly(new Span<byte>(P_2, (int)P_3));
				return 1;
			}
			catch
			{
				return 0;
			}
		}
	}

	public void TrimCache(string? password = null)
	{
		lock (global::A.f.A)
		{
			A();
			FpdfDocumentT fpdfDocumentT = fpdfview.FPDF_LoadCustomDocument(this.m_A, password);
			if (fpdfDocumentT == null || fpdfDocumentT.__Instance == IntPtr.Zero)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			B();
			fpdfview.FPDF_CloseDocument(this.m_A);
			this.m_A = fpdfDocumentT;
		}
	}

	public SizeF PageSize(int index)
	{
		lock (global::A.f.A)
		{
			A();
			if (index < 0 || index >= PageCount)
			{
				throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DC());
			}
			double width = 0.0;
			double height = 0.0;
			if (fpdfview.FPDF_GetPageSizeByIndex(this.m_A, index, ref width, ref height) == 0)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			return new SizeF((float)width, (float)height);
		}
	}

	internal unsafe byte[] A(long P_0 = long.MaxValue)
	{
		lock (global::A.f.A)
		{
			this.A();
			MemoryStream A = new MemoryStream();
			try
			{
				Exception A2 = null;
				using FPDF_FILEWRITE_ fPDF_FILEWRITE_ = new FPDF_FILEWRITE_
				{
					Version = 1
				};
				Func_int___IntPtr___IntPtr_ulong obj = (fPDF_FILEWRITE_.WriteBlock = delegate(nint num2, nint pointer, ulong num)
				{
					try
					{
						if (num > (ulong)Math.Max(0L, P_0 - A.Length))
						{
							throw new OfficeException(OfficeErrorKind.Unsupported, this.m_A, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cQ());
						}
						A.Write(new ReadOnlySpan<byte>((void*)pointer, checked((int)num)));
						return 1;
					}
					catch (Exception ex2)
					{
						A2 = ex2;
						return 0;
					}
				});
				if (fpdf_save.FPDF_SaveAsCopy(this.m_A, fPDF_FILEWRITE_, 3uL) == 0)
				{
					if (A2 is OfficeException ex)
					{
						throw ex;
					}
					throw new OfficeException(OfficeErrorKind.Damaged, this.m_A, A2);
				}
				GC.KeepAlive(obj);
				return A.ToArray();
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

	public RenderedPage Render(int index, double dpi, bool annotations = true, CancellationToken cancellationToken = default(CancellationToken), IReadOnlySet<string>? excludeMarks = null)
	{
		if (!double.IsFinite(dpi) || dpi <= 0.0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dc());
		}
		B CS_0024_003C_003E8__locals0;
		return A(index, delegate(FpdfPageT page)
		{
			b b = new b();
			b.A = CS_0024_003C_003E8__locals0;
			b.A = page;
			return A(b.A, excludeMarks, b.A);
		});
	}

	private static T A<T>(FpdfPageT P_0, IReadOnlySet<string>? names, Func<T> P_2)
	{
		if (names == null || names.Count <= 0)
		{
			return P_2();
		}
		List<(FpdfAnnotationT, int)> list = new List<(FpdfAnnotationT, int)>();
		try
		{
			C<T> c = default(C<T>);
			for (int i = 0; i < fpdf_annot.FPDFPageGetAnnotCount(P_0); i++)
			{
				c.A = fpdf_annot.FPDFPageGetAnnot(P_0, i);
				if (c.A == null || c.A.__Instance == IntPtr.Zero)
				{
					continue;
				}
				bool flag = false;
				try
				{
					if (!(A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DD(), ref c) != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dd()) && names.Contains(A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DE(), ref c)))
					{
						int num = fpdf_annot.FPDFAnnotGetFlags(c.A);
						list.Add((c.A, num));
						flag = true;
						if (fpdf_annot.FPDFAnnotSetFlags(c.A, num | 2) == 0)
						{
							throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.De());
						}
					}
				}
				finally
				{
					if (!flag)
					{
						fpdf_annot.FPDFPageCloseAnnot(c.A);
					}
				}
			}
			return P_2();
		}
		finally
		{
			foreach (var (annot, flags) in list)
			{
				fpdf_annot.FPDFAnnotSetFlags(annot, flags);
				fpdf_annot.FPDFPageCloseAnnot(annot);
			}
		}
	}

	public string GetText(int index)
	{
		return A(index, delegate(FpdfPageT page)
		{
			FpdfTextpageT fpdfTextpageT = fpdf_text.FPDFTextLoadPage(page);
			if (fpdfTextpageT == null || fpdfTextpageT.__Instance == IntPtr.Zero)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			try
			{
				int num = fpdf_text.FPDFTextCountChars(fpdfTextpageT);
				if (num < 0)
				{
					throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
				}
				if (num == 0)
				{
					return string.Empty;
				}
				ushort[] array = new ushort[checked(num + 1)];
				int num2 = fpdf_text.FPDFTextGetText(fpdfTextpageT, 0, num, ref array[0]);
				if (num2 <= 0)
				{
					throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
				}
				return Encoding.Unicode.GetString(MemoryMarshal.AsBytes(array.AsSpan(0, num2 - 1)));
			}
			finally
			{
				fpdf_text.FPDFTextClosePage(fpdfTextpageT);
			}
		});
	}

	private T A<T>(int P_0, Func<FpdfPageT, T> P_1)
	{
		lock (global::A.f.A)
		{
			A();
			if (P_0 < 0 || P_0 >= PageCount)
			{
				throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DC());
			}
			FpdfPageT fpdfPageT = fpdfview.FPDF_LoadPage(this.m_A, P_0);
			if (fpdfPageT == null || fpdfPageT.__Instance == IntPtr.Zero)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			try
			{
				return P_1(fpdfPageT);
			}
			finally
			{
				fpdfview.FPDF_ClosePage(fpdfPageT);
			}
		}
	}

	private void A()
	{
		ObjectDisposedException.ThrowIf(this.m_A == null || this.m_A.__Instance == IntPtr.Zero, this);
	}

	private FpdfFormHandleT? a()
	{
		if (this.m_A != null)
		{
			return this.m_A;
		}
		this.m_A = new FPDF_FORMFILLINFO
		{
			Version = 1
		};
		FpdfFormHandleT fpdfFormHandleT = fpdf_formfill.FPDFDOC_InitFormFillEnvironment(this.m_A, this.m_A);
		if (fpdfFormHandleT == null || fpdfFormHandleT.__Instance == IntPtr.Zero)
		{
			this.m_A.Dispose();
			this.m_A = null;
			return null;
		}
		return this.m_A = fpdfFormHandleT;
	}

	private void B()
	{
		if (this.m_A != null)
		{
			fpdf_formfill.FPDFDOC_ExitFormFillEnvironment(this.m_A);
		}
		this.m_A = null;
		this.m_A?.Dispose();
		this.m_A = null;
	}

	public void Dispose()
	{
		lock (global::A.f.A)
		{
			B();
			if (this.m_A != null && this.m_A.__Instance != IntPtr.Zero)
			{
				fpdfview.FPDF_CloseDocument(this.m_A);
			}
			GC.KeepAlive(this.m_A);
			this.m_A = null;
			this.m_A.Dispose();
			this.m_A.Dispose();
		}
	}

	internal unsafe IReadOnlyList<global::A.F> b()
	{
		lock (global::A.f.A)
		{
			this.A();
			List<global::A.F> list = new List<global::A.F>();
			int num = fpdf_signature.FPDF_GetSignatureCount(this.m_A);
			if (num < 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DF());
			}
			for (int i = 0; i < num; i++)
			{
				FpdfSignatureT A = fpdf_signature.FPDF_GetSignatureObject(this.m_A, i);
				int buffer = 0;
				ulong num2 = fpdf_signature.FPDFSignatureObjGetByteRange(A, ref buffer, 0uL);
				int[] array = ((num2 != 0 && num2 <= 64) ? new int[(uint)num2] : Array.Empty<int>());
				if (array.Length != 0 && fpdf_signature.FPDFSignatureObjGetByteRange(A, ref array[0], (ulong)array.Length) != num2)
				{
					array = Array.Empty<int>();
				}
				byte[] contents = this.A((nint P_0, ulong P_1) => fpdf_signature.FPDFSignatureObjGetContents(A, P_0, P_1));
				byte[] bytes = this.A((nint P_0, ulong P_1) => fpdf_signature.FPDFSignatureObjGetSubFilter(A, (sbyte*)P_0, P_1));
				byte[] bytes2 = this.A((nint P_0, ulong P_1) => fpdf_signature.FPDFSignatureObjGetReason(A, P_0, P_1));
				byte[] bytes3 = this.A((nint P_0, ulong P_1) => fpdf_signature.FPDFSignatureObjGetTime(A, (sbyte*)P_0, P_1));
				list.Add(new global::A.F(array, contents, Encoding.ASCII.GetString(bytes).TrimEnd('\0'), Encoding.Unicode.GetString(bytes2).TrimEnd('\0'), Encoding.ASCII.GetString(bytes3).TrimEnd('\0')));
			}
			return list.AsReadOnly();
		}
	}

	public IReadOnlyList<PdfSearchHit> Search(int index, string query, CancellationToken token = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(query, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Df());
		return A(index, delegate(FpdfPageT P_0, FpdfTextpageT P_1)
		{
			token.ThrowIfCancellationRequested();
			List<PdfSearchHit> list = new List<PdfSearchHit>();
			if (query.Length == 0)
			{
				return list;
			}
			ushort[] array = MemoryMarshal.Cast<byte, ushort>(Encoding.Unicode.GetBytes(query + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hu()).AsSpan()).ToArray();
			FpdfSchhandleT fpdfSchhandleT = fpdf_text.FPDFTextFindStart(P_1, ref array[0], 0uL, 0);
			if (fpdfSchhandleT == null || fpdfSchhandleT.__Instance == IntPtr.Zero)
			{
				return list;
			}
			try
			{
				while (fpdf_text.FPDFTextFindNext(fpdfSchhandleT) != 0)
				{
					token.ThrowIfCancellationRequested();
					int num = fpdf_text.FPDFTextGetSchResultIndex(fpdfSchhandleT);
					int num2 = fpdf_text.FPDFTextGetSchCount(fpdfSchhandleT);
					list.Add(new PdfSearchHit(index, num, num2, a(P_0, P_1, num, num2)));
				}
			}
			finally
			{
				fpdf_text.FPDFTextFindClose(fpdfSchhandleT);
			}
			if (query.Any(PdfiumDocument.A.A.A))
			{
				StringBuilder stringBuilder = new StringBuilder();
				List<int> list2 = new List<int>();
				for (int i = 0; i < fpdf_text.FPDFTextCountChars(P_1); i++)
				{
					token.ThrowIfCancellationRequested();
					uint num3 = fpdf_text.FPDFTextGetUnicode(P_1, i);
					string text = (Rune.IsValid((int)num3) ? char.ConvertFromUtf32((int)num3).ToUpperInvariant() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hu());
					stringBuilder.Append(text);
					for (int j = 0; j < text.Length; j++)
					{
						list2.Add(i);
					}
				}
				string text2 = stringBuilder.ToString();
				string text3 = query.ToUpperInvariant();
				int startIndex = 0;
				while ((startIndex = text2.IndexOf(text3, startIndex, StringComparison.Ordinal)) >= 0)
				{
					d d = new d();
					token.ThrowIfCancellationRequested();
					d.A = list2[startIndex];
					int num4 = list2[startIndex + text3.Length - 1] - d.A + 1;
					if (!list.Any(d.A))
					{
						list.Add(new PdfSearchHit(index, d.A, num4, a(P_0, P_1, d.A, num4)));
					}
					startIndex += text3.Length;
				}
			}
			return list.OrderBy(PdfiumDocument.A.A.A).ToList();
		});
	}

	public int CharIndexAtPoint(int index, double x, double y, double tolerance = 8.0)
	{
		if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(tolerance) || tolerance < 0.0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DG());
		}
		return A(index, (FpdfPageT P_0, FpdfTextpageT P_1) => A(P_0, P_1, x, y, tolerance));
	}

	public PdfTextSelection GetTextRange(int index, int start, int count)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(start, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dg());
		ArgumentOutOfRangeException.ThrowIfNegative(count, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DH());
		return A(index, (FpdfPageT P_0, FpdfTextpageT P_1) => A(P_0, P_1, start, count));
	}

	public PdfTextSelection SelectWord(int index, double x, double y)
	{
		return A(index, delegate(FpdfPageT P_0, FpdfTextpageT P_1)
		{
			f f = default(f);
			f.A = P_1;
			int num = A(P_0, f.A, x, y, 8.0);
			if (num < 0)
			{
				return new PdfTextSelection(0, 0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), Array.Empty<PdfTextRect>());
			}
			int num2 = num;
			int i = num + 1;
			if (A(num, ref f))
			{
				while (num2 > 0 && A(num2 - 1, ref f))
				{
					num2--;
				}
				for (int num3 = fpdf_text.FPDFTextCountChars(f.A); i < num3 && A(i, ref f); i++)
				{
				}
			}
			return A(P_0, f.A, num2, i - num2);
		});
	}

	private static int A(FpdfPageT P_0, FpdfTextpageT P_1, double P_2, double P_3, double P_4)
	{
		double page_x = 0.0;
		double page_y = 0.0;
		int size_x = (int)Math.Round(fpdfview.FPDF_GetPageWidthF(P_0) * 100f);
		int size_y = (int)Math.Round(fpdfview.FPDF_GetPageHeightF(P_0) * 100f);
		if (fpdfview.FPDF_DeviceToPage(P_0, 0, 0, size_x, size_y, 0, (int)Math.Round(P_2 * 100.0), (int)Math.Round(P_3 * 100.0), ref page_x, ref page_y) == 0)
		{
			return -1;
		}
		return fpdf_text.FPDFTextGetCharIndexAtPos(P_1, page_x, page_y, P_4, P_4);
	}

	private static PdfTextSelection A(FpdfPageT P_0, FpdfTextpageT P_1, int P_2, int P_3)
	{
		int num = fpdf_text.FPDFTextCountChars(P_1);
		if (P_2 > num)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dg());
		}
		P_3 = Math.Min(P_3, num - P_2);
		if (P_3 == 0)
		{
			return new PdfTextSelection(P_2, 0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), Array.Empty<PdfTextRect>());
		}
		ushort[] array = new ushort[checked(P_3 + 1)];
		int num2 = fpdf_text.FPDFTextGetText(P_1, P_2, P_3, ref array[0]);
		string text = ((num2 <= 1) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d() : Encoding.Unicode.GetString(MemoryMarshal.AsBytes(array.AsSpan(0, num2 - 1))));
		return new PdfTextSelection(P_2, P_3, text, a(P_0, P_1, P_2, P_3));
	}

	private static IReadOnlyList<PdfTextRect> a(FpdfPageT P_0, FpdfTextpageT P_1, int P_2, int P_3)
	{
		List<PdfTextRect> list = new List<PdfTextRect>();
		int num = fpdf_text.FPDFTextCountRects(P_1, P_2, P_3);
		for (int i = 0; i < num; i++)
		{
			double left = 0.0;
			double top = 0.0;
			double right = 0.0;
			double bottom = 0.0;
			if (fpdf_text.FPDFTextGetRect(P_1, i, ref left, ref top, ref right, ref bottom) != 0)
			{
				PdfTextRect? pdfTextRect = A(P_0, left, top, right, bottom);
				if (pdfTextRect.HasValue)
				{
					PdfTextRect valueOrDefault = pdfTextRect.GetValueOrDefault();
					list.Add(valueOrDefault);
				}
			}
		}
		return list;
	}

	internal PdfTextRect? A(int P_0, double P_1, double P_2, double P_3, double P_4)
	{
		return A(P_0, (FpdfPageT fpdfPageT) => A(fpdfPageT, P_1, P_4, P_3, P_2));
	}

	private static PdfTextRect? A(FpdfPageT P_0, double P_1, double P_2, double P_3, double P_4)
	{
		int num = (int)Math.Round(fpdfview.FPDF_GetPageWidthF(P_0) * 100f);
		int num2 = (int)Math.Round(fpdfview.FPDF_GetPageHeightF(P_0) * 100f);
		int device_x = 0;
		int device_y = 0;
		int device_x2 = 0;
		int device_y2 = 0;
		fpdfview.FPDF_PageToDevice(P_0, 0, 0, num, num2, 0, P_1, P_2, ref device_x, ref device_y);
		fpdfview.FPDF_PageToDevice(P_0, 0, 0, num, num2, 0, P_3, P_4, ref device_x2, ref device_y2);
		double num3 = (double)Math.Clamp(Math.Min(device_x, device_x2), 0, num) / 100.0;
		double num4 = (double)Math.Clamp(Math.Min(device_y, device_y2), 0, num2) / 100.0;
		double num5 = (double)Math.Clamp(Math.Max(device_x, device_x2), 0, num) / 100.0;
		double num6 = (double)Math.Clamp(Math.Max(device_y, device_y2), 0, num2) / 100.0;
		if (!(num5 > num3) || !(num6 > num4))
		{
			return null;
		}
		return new PdfTextRect(num3, num4, num5 - num3, num6 - num4);
	}

	private T A<T>(int P_0, Func<FpdfPageT, FpdfTextpageT, T> P_1)
	{
		return A(P_0, delegate(FpdfPageT page)
		{
			FpdfTextpageT fpdfTextpageT = fpdf_text.FPDFTextLoadPage(page);
			if (fpdfTextpageT == null || fpdfTextpageT.__Instance == IntPtr.Zero)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			try
			{
				return P_1(page, fpdfTextpageT);
			}
			finally
			{
				fpdf_text.FPDFTextClosePage(fpdfTextpageT);
			}
		});
	}

	[CompilerGenerated]
	internal static string A<A>(string P_0, ref C<A> P_1) where A : notnull
	{
		ushort buffer = 0;
		ulong num = fpdf_annot.FPDFAnnotGetStringValue(P_1.A, P_0, ref buffer, 0uL);
		if (num <= 2)
		{
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		}
		ushort[] array = new ushort[checked((int)num) / 2];
		fpdf_annot.FPDFAnnotGetStringValue(P_1.A, P_0, ref array[0], num);
		return Encoding.Unicode.GetString(MemoryMarshal.AsBytes(array.AsSpan(0, array.Length - 1)));
	}

	[CompilerGenerated]
	private string A(FpdfPageT page)
	{
		FpdfTextpageT fpdfTextpageT = fpdf_text.FPDFTextLoadPage(page);
		if (fpdfTextpageT == null || fpdfTextpageT.__Instance == IntPtr.Zero)
		{
			throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
		}
		try
		{
			int num = fpdf_text.FPDFTextCountChars(fpdfTextpageT);
			if (num < 0)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			if (num == 0)
			{
				return string.Empty;
			}
			ushort[] array = new ushort[checked(num + 1)];
			int num2 = fpdf_text.FPDFTextGetText(fpdfTextpageT, 0, num, ref array[0]);
			if (num2 <= 0)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, this.m_A);
			}
			return Encoding.Unicode.GetString(MemoryMarshal.AsBytes(array.AsSpan(0, num2 - 1)));
		}
		finally
		{
			fpdf_text.FPDFTextClosePage(fpdfTextpageT);
		}
	}

	[CompilerGenerated]
	private unsafe byte[] A(Func<nint, ulong, ulong> P_0)
	{
		ulong num = P_0(IntPtr.Zero, 0uL);
		if (num == 0L || num > (ulong)this.m_A.Length)
		{
			return Array.Empty<byte>();
		}
		byte[] array = new byte[checked((int)num)];
		fixed (byte* arg = array)
		{
			if (P_0((nint)arg, num) != num)
			{
				return Array.Empty<byte>();
			}
		}
		return array;
	}

	[CompilerGenerated]
	internal static bool A(int P_0, ref f P_1)
	{
		uint num = fpdf_text.FPDFTextGetUnicode(P_1.A, P_0);
		bool flag = num <= 65535;
		if (flag)
		{
			bool flag2 = char.IsLetterOrDigit((char)num) || num == 95;
			if (!flag2)
			{
				UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory((char)num);
				bool flag3 = (uint)(unicodeCategory - 5) <= 1u;
				flag2 = flag3;
			}
			flag = flag2;
		}
		return flag;
	}
}

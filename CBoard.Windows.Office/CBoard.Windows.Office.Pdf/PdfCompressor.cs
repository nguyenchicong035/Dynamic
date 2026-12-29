using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace CBoard.Windows.Office.Pdf;

public static class PdfCompressor
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<string, bool> A;

		public static Func<string, bool> a;

		public static Func<string, bool> B;

		public static Func<(PdfItem First, PdfItem Second), bool> A;

		internal bool A(string P_0)
		{
			return P_0 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo();
		}

		internal bool a(string P_0)
		{
			return P_0 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo();
		}

		internal bool B(string P_0)
		{
			return P_0 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo();
		}

		internal bool A((PdfItem First, PdfItem Second) p)
		{
			return PdfCompressor.A(p.First, p.Second);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public PdfDocument A;

		internal bool A()
		{
			return G.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public PdfDocument A;

		public CancellationToken A;

		public bool A;

		internal bool A()
		{
			return G.A(this.A);
		}

		internal Dictionary<PdfDictionary, global::A.e.A> a()
		{
			return global::A.e.A(this.A, this.A);
		}

		internal bool B()
		{
			if (this.A)
			{
				PdfCompressor.A(this.A);
			}
			PdfCompressor.A(this.A, this.A);
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public int A;

		public Func<KeyValuePair<PdfDictionary, global::A.e.A>, bool> A;

		internal bool A(KeyValuePair<PdfDictionary, global::A.e.A> P_0)
		{
			return P_0.Value.Page == this.A;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct C
	{
		public HashSet<PdfDictionary> A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct c
	{
		public HashSet<PdfObject> A;

		public Dictionary<PdfObjectID, PdfReference> A;
	}

	[CompilerGenerated]
	private sealed class D
	{
		public PdfDictionary A;

		public PdfDictionary.PdfStream A;

		internal bool A(PdfDictionary P_0)
		{
			if (PdfCompressor.A(this.A, P_0))
			{
				return ((ReadOnlySpan<byte>)this.A.Value.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)P_0.Stream.Value);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public PdfDictionary A;

		public PdfDictionary a;

		internal bool A(string P_0)
		{
			return PdfCompressor.A(this.A.Elements[P_0], a.Elements[P_0]);
		}
	}

	public static bool HasDigitalSignatures(string input, string? password = null)
	{
		using global::A.E e = global::A.E.A(input, password);
		PdfDocument A = e.A(PdfDocumentOpenMode.Modify);
		try
		{
			return global::A.E.A(input, () => G.A(A));
		}
		finally
		{
			if (A != null)
			{
				((IDisposable)A).Dispose();
			}
		}
	}

	public static async Task<CompressResult> CompressAsync(string input, string? output = null, PdfCompressionLevel level = PdfCompressionLevel.Medium, string? password = null, Action<double>? progress = null, CancellationToken ct = default(CancellationToken))
	{
		ct.ThrowIfCancellationRequested();
		output = Path.GetFullPath(output ?? OutputPath.Next(Path.GetDirectoryName(Path.GetFullPath(input)), Path.GetFileNameWithoutExtension(input), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB()));
		var (compressResult, num) = await A(input, output, level, password, progress, ct).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (compressResult.Before >= 67108864)
			{
				GC.Collect(2, GCCollectionMode.Forced, blocking: true);
			}
			using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(output, password);
			if (pdfiumDocument.PageCount != num)
			{
				throw new OfficeException(OfficeErrorKind.Damaged, input);
			}
			for (int i = 0; i < pdfiumDocument.PageCount; i++)
			{
				ct.ThrowIfCancellationRequested();
				if (i > 0 && i % 32 == 0)
				{
					pdfiumDocument.TrimCache(password);
				}
				pdfiumDocument.GetText(i);
			}
			ct.ThrowIfCancellationRequested();
			return compressResult;
		}
		catch
		{
			File.Delete(output);
			throw;
		}
	}

	private static async Task<(CompressResult Result, int PageCount)> A(string P_0, string P_1, PdfCompressionLevel P_2, string? password, Action<double>? progress, CancellationToken P_5)
	{
		if (!Enum.IsDefined(P_2))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_0);
		}
		P_5.ThrowIfCancellationRequested();
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		using global::A.E e = global::A.E.A(P_0, password);
		PdfDocument A = e.A(PdfDocumentOpenMode.Modify);
		try
		{
			int pageCount = A.PageCount;
			bool A2 = global::A.E.A(P_0, () => G.A(A));
			long length = fileStream.Length;
			if (StringComparer.OrdinalIgnoreCase.Equals(e.Path, P_1))
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, P_0, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HK());
			}
			progress?.Invoke(0.0);
			Dictionary<PdfDictionary, global::A.e.A> dictionary = ((P_2 == PdfCompressionLevel.Light) ? null : global::A.E.A(P_0, () => global::A.e.A(A, P_5)));
			long num = 0L;
			int A3;
			for (A3 = 0; A3 < pageCount; A3++)
			{
				P_5.ThrowIfCancellationRequested();
				if (dictionary != null)
				{
					foreach (KeyValuePair<PdfDictionary, global::A.e.A> item in dictionary.Where((KeyValuePair<PdfDictionary, global::A.e.A> keyValuePair) => keyValuePair.Value.Page == A3))
					{
						item.Deconstruct(out var key, out var value);
						PdfDictionary pdfDictionary = key;
						global::A.e.A a = value;
						long num2 = num;
						num = num2 + await global::A.e.A(A, pdfDictionary, a.Width, a.Height, (P_2 == PdfCompressionLevel.Medium) ? 150 : 96, (P_2 == PdfCompressionLevel.Medium) ? 75 : 60, P_5).ConfigureAwait(continueOnCapturedContext: false);
						if (num >= 8388608)
						{
							GC.Collect(2, GCCollectionMode.Forced, blocking: true);
							num = 0L;
						}
					}
				}
				progress?.Invoke(((double)A3 + 1.0) / (double)pageCount);
			}
			P_5.ThrowIfCancellationRequested();
			global::A.E.A(P_0, delegate
			{
				if (A2)
				{
					PdfCompressor.A(A);
				}
				PdfCompressor.A(A, P_5);
				return true;
			});
			A.Options.CompressContentStreams = true;
			A.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
			e.A(A);
			using FileStream fileStream2 = new FileStream(P_1, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
			int num3;
			_ = num3 - 1;
			_ = 2;
			try
			{
				await global::A.E.A(A, fileStream2, P_0).ConfigureAwait(continueOnCapturedContext: false);
				P_5.ThrowIfCancellationRequested();
				bool flag = fileStream2.Length >= length;
				if (flag)
				{
					fileStream2.Position = 0L;
					fileStream2.SetLength(0L);
					await fileStream.CopyToAsync(fileStream2, P_5).ConfigureAwait(continueOnCapturedContext: false);
				}
				await fileStream2.FlushAsync(P_5).ConfigureAwait(continueOnCapturedContext: false);
				long length2 = fileStream2.Length;
				fileStream2.Dispose();
				return (Result: new CompressResult(length, length2, flag, A2)
				{
					UsedLevel = P_2
				}, PageCount: pageCount);
			}
			catch
			{
				fileStream2.Dispose();
				File.Delete(P_1);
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

	private static void A(PdfDocument P_0)
	{
		C c = default(C);
		c.A = new HashSet<PdfDictionary>();
		PdfDictionary? dictionary = P_0.Internals.Catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP());
		A(dictionary?.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap()), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), ref c);
		dictionary?.Elements.Remove(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc());
		P_0.Internals.Catalog.Elements.Remove(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BO());
	}

	private static void A(PdfDocument P_0, CancellationToken P_1)
	{
		long num = 0L;
		Dictionary<string, List<PdfDictionary>> dictionary = new Dictionary<string, List<PdfDictionary>>();
		c c = default(c);
		c.A = new Dictionary<PdfObjectID, PdfReference>();
		foreach (PdfDictionary A in P_0.Internals.GetAllObjects().OfType<PdfDictionary>())
		{
			P_1.ThrowIfCancellationRequested();
			PdfDictionary.PdfStream A2 = A.Stream;
			if (A2 == null || A.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aL()))
			{
				continue;
			}
			if (!A.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR()))
			{
				num += A2.Length;
				byte[] array = PdfCompressor.A(A2.Value);
				if (array.Length < A2.Length)
				{
					A2.Value = array;
					A.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cp());
				}
				if (num >= 16777216)
				{
					GC.Collect(2, GCCollectionMode.Forced, blocking: true);
					num = 0L;
				}
			}
			if (A.Reference != null)
			{
				string key = Convert.ToHexString(SHA256.HashData(A2.Value));
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = new List<PdfDictionary>());
				}
				PdfDictionary pdfDictionary = value.FirstOrDefault((PdfDictionary pdfDictionary2) => PdfCompressor.A(A, pdfDictionary2) && ((ReadOnlySpan<byte>)A2.Value.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)pdfDictionary2.Stream.Value));
				if (pdfDictionary == null)
				{
					value.Add(A);
				}
				else
				{
					c.A[A.Internals.ObjectID] = pdfDictionary.Reference;
				}
			}
		}
		c.A = new HashSet<PdfObject>();
		PdfObject[] allObjects = P_0.Internals.GetAllObjects();
		for (int num2 = 0; num2 < allObjects.Length; num2++)
		{
			PdfCompressor.A(allObjects[num2], ref c);
		}
	}

	private static bool A(PdfDictionary P_0, PdfDictionary P_1)
	{
		if (P_0.Elements.Keys.Where((string text) => text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo()).Order().SequenceEqual(P_1.Elements.Keys.Where((string text) => text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo()).Order()))
		{
			return P_0.Elements.Keys.Where((string text) => text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo()).All((string key) => A(P_0.Elements[key], P_1.Elements[key]));
		}
		return false;
	}

	private static bool A(PdfItem? P_0, PdfItem? P_1)
	{
		if (P_0 == null)
		{
			if (P_1 == null)
			{
				return true;
			}
		}
		else if (P_1 != null)
		{
			if (P_0 is PdfReference pdfReference)
			{
				if (P_1 is PdfReference pdfReference2)
				{
					return pdfReference.ObjectID == pdfReference2.ObjectID;
				}
			}
			else if (P_0 is PdfArray pdfArray)
			{
				if (P_1 is PdfArray pdfArray2)
				{
					return pdfArray.Elements.Count == pdfArray2.Elements.Count && pdfArray.Elements.Zip(pdfArray2.Elements).All(((PdfItem First, PdfItem Second) p) => A(p.First, p.Second));
				}
			}
			else if (P_0 is PdfDictionary pdfDictionary && P_1 is PdfDictionary pdfDictionary2)
			{
				return pdfDictionary.Stream == null && pdfDictionary2.Stream == null && A(pdfDictionary, pdfDictionary2);
			}
			return P_0.GetType() == P_1.GetType() && P_0.ToString() == P_1.ToString();
		}
		return false;
	}

	internal static byte[] A(byte[] P_0)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (ZLibStream zLibStream = new ZLibStream(memoryStream, CompressionLevel.SmallestSize, leaveOpen: true))
		{
			zLibStream.Write(P_0);
		}
		return memoryStream.ToArray();
	}

	[CompilerGenerated]
	internal static void A(PdfArray? fields, string P_1, ref C P_2)
	{
		if (fields == null)
		{
			return;
		}
		foreach (PdfItem field in fields)
		{
			if (G.A(field) is PdfDictionary pdfDictionary && P_2.A.Add(pdfDictionary))
			{
				string text = pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aT());
				if (text.Length == 0)
				{
					text = P_1;
				}
				if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at())
				{
					pdfDictionary.Elements.Remove(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU());
				}
				A(pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK()), text, ref P_2);
			}
		}
	}

	[CompilerGenerated]
	internal static void A(PdfItem? P_0, ref c P_1)
	{
		if (!(P_0 is PdfObject pdfObject) || !P_1.A.Add(pdfObject))
		{
			return;
		}
		if (pdfObject is PdfDictionary pdfDictionary)
		{
			string[] array = pdfDictionary.Elements.Keys.ToArray();
			foreach (string key in array)
			{
				PdfItem pdfItem = pdfDictionary.Elements[key];
				if (pdfItem is PdfReference pdfReference && P_1.A.TryGetValue(pdfReference.ObjectID, out PdfReference value))
				{
					pdfDictionary.Elements[key] = value;
				}
				else
				{
					A(pdfItem, ref P_1);
				}
			}
		}
		else
		{
			if (!(pdfObject is PdfArray pdfArray))
			{
				return;
			}
			for (int j = 0; j < pdfArray.Elements.Count; j++)
			{
				PdfItem pdfItem2 = pdfArray.Elements[j];
				if (pdfItem2 is PdfReference pdfReference2 && P_1.A.TryGetValue(pdfReference2.ObjectID, out PdfReference value2))
				{
					pdfArray.Elements[j] = value2;
				}
				else
				{
					A(pdfItem2, ref P_1);
				}
			}
		}
	}
}

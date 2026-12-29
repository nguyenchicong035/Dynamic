using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;
using PdfSharp.Pdf.IO;
using Windows.Foundation;
using Windows.Graphics.Imaging;

namespace A;

internal sealed class E : IDisposable
{
	[CompilerGenerated]
	private sealed class A
	{
		public E A;

		public PdfDocumentOpenMode A;

		internal PdfDocument A()
		{
			using Stream stream = ((this.A.m_A != null) ? ((Stream)new MemoryStream(this.A.m_A, writable: false)) : ((Stream)new FileStream(System.IO.Path.Combine(this.A.b, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cq()), FileMode.Open, FileAccess.Read, FileShare.Read)));
			return PdfReader.Open(stream, this.A);
		}
	}

	internal const long A = 33554432L;

	internal const string A = "Encrypted PDF editing, compression and merging support up to 32 MiB. Open larger encrypted PDFs in View.";

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly string? B;

	private readonly string? b;

	private readonly byte[]? m_A;

	private int m_A = 1;

	internal string Path
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
	}

	internal bool Encrypted
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	internal string? Password
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
	}

	private E(string path, string? folder, byte[]? data, bool encrypted, string? password)
	{
		bool flag = encrypted;
		this.a = path;
		b = folder;
		this.m_A = data;
		this.m_A = flag;
		B = password;
	}

	internal static E A(string P_0, string? password, string? logicalPath = null)
	{
		P_0 = System.IO.Path.GetFullPath(P_0);
		using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(P_0, password);
		if (pdfiumDocument.PageCount == 0)
		{
			throw new OfficeException(OfficeErrorKind.Damaged, P_0);
		}
		if (pdfiumDocument.IsEncrypted)
		{
			if (new FileInfo(P_0).Length > 33554432)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, P_0, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cQ());
			}
			return new E(logicalPath ?? P_0, null, pdfiumDocument.A(33554432L), encrypted: true, password);
		}
		string text = OfficeTemp.Create();
		try
		{
			File.Copy(P_0, System.IO.Path.Combine(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cq()));
			return new E(logicalPath ?? P_0, text, null, encrypted: false, password);
		}
		catch
		{
			OfficeTemp.Delete(text);
			throw;
		}
	}

	internal E A()
	{
		Interlocked.Increment(ref this.m_A);
		return this;
	}

	public void Dispose()
	{
		if (Interlocked.Decrement(ref this.m_A) == 0 && b != null)
		{
			OfficeTemp.Delete(b);
		}
	}

	internal PdfDocument A(PdfDocumentOpenMode P_0 = PdfDocumentOpenMode.Modify)
	{
		return A(Path, delegate
		{
			using Stream stream = ((this.m_A != null) ? ((Stream)new MemoryStream(this.m_A, writable: false)) : ((Stream)new FileStream(System.IO.Path.Combine(b, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cq()), FileMode.Open, FileAccess.Read, FileShare.Read)));
			return PdfReader.Open(stream, P_0);
		});
	}

	internal void A(PdfDocument P_0)
	{
		if (Encrypted)
		{
			P_0.SecuritySettings.UserPassword = Password ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
			P_0.SecuritySettings.OwnerPassword = (string.IsNullOrEmpty(Password) ? Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L()) : Password);
			P_0.SecurityHandler.SetEncryptionToV5();
		}
	}

	internal static T A<T>(string P_0, Func<T> P_1)
	{
		try
		{
			return P_1();
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			bool flag = ex is InvalidDataException;
			if (!flag)
			{
				flag = (!(ex is OfficeException) && !(ex is IOException) && !(ex is UnauthorizedAccessException) && !(ex is OperationCanceledException) && !(ex is OutOfMemoryException)) || 1 == 0;
			}
			return flag;
		}).Invoke())
		{
			throw new OfficeException(OfficeErrorKind.Damaged, P_0, ex);
		}
	}

	internal static async Task A(PdfDocument P_0, Stream P_1, string P_2)
	{
		try
		{
			await P_0.SaveAsync(P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			bool flag = ex is InvalidDataException;
			if (!flag)
			{
				flag = (!(ex is OfficeException) && !(ex is IOException) && !(ex is UnauthorizedAccessException) && !(ex is OperationCanceledException) && !(ex is OutOfMemoryException)) || 1 == 0;
			}
			return flag;
		}).Invoke())
		{
			throw new OfficeException(OfficeErrorKind.Damaged, P_2, ex);
		}
	}
}
internal static class e
{
	internal sealed class A(int Page, double Width, double Height) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public int Page
		{
			[CompilerGenerated]
			get
			{
				return this.Page;
			}
			[CompilerGenerated]
			init
			{
				this.Page = num;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public A(int Page, double Width, double Height)
		{
			this.m_A = Page;
			this.m_A = Width;
			a = Height;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hk());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CY());
			P_0.Append(Page.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Da());
			P_0.Append(Width.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cZ());
			P_0.Append(Height.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Page)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Page, other.Page) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<double>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out int P_0, out double P_1, out double P_2)
		{
			P_0 = Page;
			P_1 = Width;
			P_2 = Height;
		}
	}

	private readonly struct a : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double m_a;

		[CompilerGenerated]
		private readonly double m_B;

		[CompilerGenerated]
		private readonly double b;

		public double A
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public double B
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = num;
			}
		}

		public double C
		{
			[CompilerGenerated]
			get
			{
				return this.m_B;
			}
			[CompilerGenerated]
			init
			{
				this.m_B = num;
			}
		}

		public double D
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = num;
			}
		}

		internal static a Identity => new a(1.0, 0.0, 0.0, 1.0);

		public a(double A, double B, double C, double D)
		{
			this.m_A = A;
			m_a = B;
			this.m_B = C;
			b = D;
		}

		internal a A(a P_0)
		{
			return new a(this.A * P_0.A + C * P_0.B, B * P_0.A + D * P_0.B, this.A * P_0.C + C * P_0.D, B * P_0.C + D * P_0.D);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HL());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hl());
			P_0.Append(this.A.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HM());
			P_0.Append(B.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hm());
			P_0.Append(C.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HN());
			P_0.Append(D.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(a P_0, a P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(a P_0, a P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<double>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_B)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is a)
			{
				return Equals((a)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(a other)
		{
			if (EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(m_a, other.m_a) && EqualityComparer<double>.Default.Equals(this.m_B, other.m_B))
			{
				return EqualityComparer<double>.Default.Equals(b, other.b);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out double P_0, out double P_1, out double P_2, out double P_3)
		{
			P_0 = this.A;
			P_1 = B;
			P_2 = C;
			P_3 = D;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<string, bool> A;

		public static Func<string, bool> a;

		internal bool A(string P_0)
		{
			bool flag = ((P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bi()) ? true : false);
			return !flag;
		}

		internal bool a(string P_0)
		{
			bool flag = ((P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.br()) ? true : false);
			return !flag;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct b
	{
		public HashSet<PdfObject> A;

		public HashSet<PdfDictionary> A;

		public CancellationToken A;

		public Dictionary<PdfDictionary, A> A;
	}

	internal static Dictionary<PdfDictionary, A> A(PdfDocument P_0, CancellationToken P_1)
	{
		b b2 = default(b);
		b2.A = P_1;
		b2.A = new Dictionary<PdfDictionary, A>();
		b2.A = new HashSet<PdfDictionary>();
		b2.A = new HashSet<PdfObject>();
		foreach (PdfDictionary item in P_0.Internals.GetAllObjects().OfType<PdfDictionary>())
		{
			string[] array = new string[4]
			{
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cR(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cr(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cS()
			};
			foreach (string key in array)
			{
				PdfItem pdfItem = item.Elements[key];
				if (pdfItem != null)
				{
					A(pdfItem, ref b2);
				}
			}
		}
		try
		{
			for (int n = 0; n < P_0.PageCount; n++)
			{
				b2.A.ThrowIfCancellationRequested();
				PdfPage pdfPage = P_0.Pages[n];
				double num = (pdfPage.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cs()) ? pdfPage.Elements.GetReal(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cs()) : 1.0);
				A(ContentReader.ReadContent(pdfPage), A(pdfPage), new a(num, 0.0, 0.0, num), n, new HashSet<PdfDictionary>(), ref b2);
			}
		}
		catch (Exception ex) when (((ex is ContentReaderException || ex is NotSupportedException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			b2.A.Clear();
		}
		foreach (PdfDictionary item2 in b2.A)
		{
			b2.A.Remove(item2);
		}
		return b2.A;
	}

	private static double A(CObject P_0)
	{
		if (!(P_0 is CInteger cInteger))
		{
			if (!(P_0 is CReal { Value: var value }))
			{
				throw new ContentReaderException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cT());
			}
			return value;
		}
		return cInteger.Value;
	}

	private static PdfDictionary? A(PdfDictionary P_0)
	{
		HashSet<PdfDictionary> hashSet = new HashSet<PdfDictionary>();
		PdfDictionary pdfDictionary = P_0;
		while (pdfDictionary != null && hashSet.Add(pdfDictionary))
		{
			PdfDictionary dictionary = pdfDictionary.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct());
			if (dictionary != null)
			{
				return dictionary;
			}
			pdfDictionary = pdfDictionary.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bi());
		}
		return null;
	}

	internal static async Task<long> A(PdfDocument P_0, PdfDictionary P_1, double P_2, double P_3, int P_4, int P_5, CancellationToken P_6)
	{
		bool flag = P_1.Stream == null || P_1.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hn()) != 8 || P_1.Elements.GetBoolean(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HO()) || P_1.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ho()) || P_1.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HP()) || P_1.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hp()) || P_1.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HQ()) || P_1.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aL());
		bool flag2 = default(bool);
		if (!flag)
		{
			if (G.A(P_1.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hq()]) is PdfName pdfName)
			{
				string value = pdfName.Value;
				if (value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HR() || value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hr())
				{
					flag2 = true;
					goto IL_011f;
				}
			}
			flag2 = false;
			goto IL_011f;
		}
		goto IL_0126;
		IL_011f:
		flag = !flag2;
		goto IL_0126;
		IL_0126:
		if (flag)
		{
			return 0L;
		}
		int integer = P_1.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HS());
		int integer2 = P_1.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hs());
		if (integer <= 0 || integer2 <= 0 || P_2 <= 0.0 || P_3 <= 0.0)
		{
			return 0L;
		}
		double num = Math.Max(P_2 * (double)P_4 / 72.0 / (double)integer, P_3 * (double)P_4 / 72.0 / (double)integer2);
		if (num >= 1.0)
		{
			return 0L;
		}
		int num2 = Math.Clamp((int)Math.Ceiling((double)integer * num), 1, integer);
		int num3 = Math.Clamp((int)Math.Ceiling((double)integer2 * num), 1, integer2);
		PdfDictionary pdfDictionary = null;
		if (P_1.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cS()))
		{
			pdfDictionary = P_1.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cS());
			if (pdfDictionary == null || pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hq()) != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hr() || pdfDictionary.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hn()) != 8 || pdfDictionary.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HS()) != integer || pdfDictionary.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hs()) != integer2 || pdfDictionary.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HT()) || pdfDictionary.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cS()) || pdfDictionary.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ho()))
			{
				return 0L;
			}
		}
		try
		{
			using SoftwareBitmap softwareBitmap = await A(P_1, num2, num3, P_6).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)softwareBitmap == null)
			{
				return 0L;
			}
			byte[] array = null;
			if (pdfDictionary != null)
			{
				using SoftwareBitmap softwareBitmap2 = await A(pdfDictionary, num2, num3, P_6).ConfigureAwait(continueOnCapturedContext: false);
				if ((object)softwareBitmap2 == null)
				{
					return (long)num2 * (long)num3 * 4;
				}
				byte[] array2 = new byte[num2 * num3 * 4];
				softwareBitmap2.CopyToBuffer(array2.AsBuffer());
				array = new byte[num2 * num3];
				for (int m = 0; m < array.Length; m++)
				{
					array[m] = array2[m * 4];
				}
				array = PdfCompressor.A(array);
			}
			using MemoryStream memoryStream = new MemoryStream();
			BitmapPropertySet encodingOptions = new BitmapPropertySet { [_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hb()] = new BitmapTypedValue((float)P_5 / 100f, PropertyType.Single) };
			BitmapEncoder obj = await BitmapEncoder.CreateAsync(BitmapEncoder.JpegEncoderId, memoryStream.AsRandomAccessStream(), encodingOptions).AsTask(P_6).ConfigureAwait(continueOnCapturedContext: false);
			obj.SetSoftwareBitmap(softwareBitmap);
			await obj.FlushAsync().AsTask(P_6).ConfigureAwait(continueOnCapturedContext: false);
			byte[] array3 = memoryStream.ToArray();
			int num4 = array3.Length;
			byte[] array4 = array;
			if (num4 + ((array4 != null) ? array4.Length : 0) >= P_1.Stream.Length)
			{
				return (long)num2 * (long)num3 * 4;
			}
			P_6.ThrowIfCancellationRequested();
			if (pdfDictionary != null && array != null)
			{
				PdfDictionary pdfDictionary2 = new PdfDictionary(P_0);
				foreach (string item in pdfDictionary.Elements.Keys.Where(delegate(string text)
				{
					bool flag3 = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.br()) ? true : false);
					return !flag3;
				}))
				{
					pdfDictionary2.Elements[item] = pdfDictionary.Elements[item].Clone();
				}
				pdfDictionary2.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HS(), num2);
				pdfDictionary2.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hs(), num3);
				pdfDictionary2.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cp());
				pdfDictionary2.CreateStream(array);
				P_0.Internals.AddObject(pdfDictionary2);
				P_1.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cS()] = pdfDictionary2.Reference;
			}
			P_1.Stream.Value = array3;
			P_1.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HS(), num2);
			P_1.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hs(), num3);
			P_1.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hq(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HR());
			P_1.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ht());
			P_1.Elements.Remove(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.br());
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			flag2 = ((ex is NotSupportedException || ex is InvalidDataException) ? true : false);
			if (!flag2)
			{
				int hResult = ex.HResult;
				flag2 = ((hResult == -2003292336 || (uint)(hResult - -2003292320) <= 1u) ? true : false);
			}
			return flag2;
		}).Invoke())
		{
		}
		return (long)num2 * (long)num3 * 4;
	}

	private static async Task<SoftwareBitmap?> A(PdfDictionary P_0, int P_1, int P_2, CancellationToken P_3)
	{
		PdfItem pdfItem = P_0.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bR()];
		byte[] buffer;
		if (pdfItem is PdfName pdfName && pdfName.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ht())
		{
			if (P_0.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.br()))
			{
				return null;
			}
			buffer = P_0.Stream.Value;
		}
		else
		{
			if (pdfItem != null && (!(pdfItem is PdfName pdfName2) || !(pdfName2.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cp())))
			{
				return null;
			}
			int integer = P_0.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HS());
			int integer2 = P_0.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hs());
			int num = ((P_0.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hq()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hr()) ? 1 : 3);
			byte[] unfilteredValue = P_0.Stream.UnfilteredValue;
			if (unfilteredValue.Length != (long)integer * (long)integer2 * num)
			{
				return null;
			}
			byte[] array = new byte[checked(integer * integer2 * 4)];
			for (int m = 0; m < integer * integer2; m++)
			{
				array[m * 4] = unfilteredValue[m * num + ((num == 3) ? 2 : 0)];
				array[m * 4 + 1] = unfilteredValue[m * num + ((num == 3) ? 1 : 0)];
				array[m * 4 + 2] = unfilteredValue[m * num];
				array[m * 4 + 3] = byte.MaxValue;
			}
			using MemoryStream memoryStream = new MemoryStream();
			await d.A(memoryStream, array, integer, integer2, 96.0, 96.0, false, false, P_3).ConfigureAwait(continueOnCapturedContext: false);
			buffer = memoryStream.ToArray();
		}
		using MemoryStream stream = new MemoryStream(buffer, writable: false);
		BitmapDecoder bitmapDecoder = await BitmapDecoder.CreateAsync(stream.AsRandomAccessStream()).AsTask(P_3).ConfigureAwait(continueOnCapturedContext: false);
		if (bitmapDecoder.PixelWidth != P_0.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HS()) || bitmapDecoder.PixelHeight != P_0.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hs()))
		{
			return null;
		}
		return await bitmapDecoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore, new BitmapTransform
		{
			ScaledWidth = (uint)P_1,
			ScaledHeight = (uint)P_2,
			InterpolationMode = BitmapInterpolationMode.Fant
		}, ExifOrientationMode.IgnoreExifOrientation, ColorManagementMode.DoNotColorManage).AsTask(P_3).ConfigureAwait(continueOnCapturedContext: false);
	}

	[CompilerGenerated]
	internal static void A(PdfItem? P_0, ref b P_1)
	{
		if (!(G.A(P_0) is PdfObject pdfObject) || !P_1.A.Add(pdfObject))
		{
			return;
		}
		if (pdfObject is PdfDictionary pdfDictionary)
		{
			if (pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cU())
			{
				P_1.A.Add(pdfDictionary);
			}
			{
				foreach (string item in pdfDictionary.Elements.Keys.Where(delegate(string text)
				{
					bool flag = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bi()) ? true : false);
					return !flag;
				}))
				{
					A(pdfDictionary.Elements[item], ref P_1);
				}
				return;
			}
		}
		if (!(pdfObject is PdfArray pdfArray))
		{
			return;
		}
		foreach (PdfItem element in pdfArray.Elements)
		{
			A(element, ref P_1);
		}
	}

	[CompilerGenerated]
	internal static void A(CSequence P_0, PdfDictionary? resources, a P_2, int P_3, HashSet<PdfDictionary> P_4, ref b P_5)
	{
		Stack<a> stack = new Stack<a>();
		foreach (COperator item in P_0.OfType<COperator>())
		{
			P_5.A.ThrowIfCancellationRequested();
			string name = item.Name;
			if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cu()))
			{
				if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cV()))
				{
					if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cv()))
					{
						if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cW()))
						{
							continue;
						}
						string name2 = ((CName)item.Operands[0]).Name;
						PdfDictionary pdfDictionary = resources?.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cw())?.Elements.GetDictionary(name2);
						if (pdfDictionary == null)
						{
							continue;
						}
						if (pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cU())
						{
							double num = Math.Sqrt(P_2.A * P_2.A + P_2.B * P_2.B);
							double num2 = Math.Sqrt(P_2.C * P_2.C + P_2.D * P_2.D);
							A value;
							if (!double.IsFinite(num + num2))
							{
								P_5.A.Add(pdfDictionary);
							}
							else if (P_5.A.TryGetValue(pdfDictionary, out value))
							{
								Dictionary<PdfDictionary, A> dictionary = P_5.A;
								A obj = value.A();
								obj.Width = Math.Max(num, value.Width);
								obj.Height = Math.Max(num2, value.Height);
								dictionary[pdfDictionary] = obj;
							}
							else
							{
								P_5.A[pdfDictionary] = new A(P_3, num, num2);
							}
						}
						else if (pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cX() && pdfDictionary.Stream != null)
						{
							if (!P_4.Add(pdfDictionary))
							{
								A(pdfDictionary, ref P_5);
								continue;
							}
							PdfArray array = pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cx());
							a a2 = ((array == null) ? a.Identity : new a(array.Elements.GetReal(0), array.Elements.GetReal(1), array.Elements.GetReal(2), array.Elements.GetReal(3)));
							A(ContentReader.ReadContent(pdfDictionary.Stream.UnfilteredValue), pdfDictionary.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()) ?? resources, P_2.A(a2), P_3, P_4, ref P_5);
							P_4.Remove(pdfDictionary);
						}
					}
					else
					{
						P_2 = P_2.A(new a(A(item.Operands[0]), A(item.Operands[1]), A(item.Operands[2]), A(item.Operands[3])));
					}
				}
				else
				{
					P_2 = stack.Pop();
				}
			}
			else
			{
				stack.Push(P_2);
			}
		}
	}
}

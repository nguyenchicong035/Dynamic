using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf.Annotations;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace CBoard.Windows.Office.Pdf;

public sealed class PdfPageEditor : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Action<string, string> A;

		public static Func<PageSlot, (string Source, int SourceIndex, int Rotation)> A;

		public static Func<PageSlot, (string Source, int SourceIndex, int Rotation)> a;

		public static Func<PdfMark, string> A;

		internal void A(string P_0, string P_1)
		{
			File.Replace(P_0, P_1, null);
		}

		internal (string Source, int SourceIndex, int Rotation) A(PageSlot P_0)
		{
			return (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation);
		}

		internal (string Source, int SourceIndex, int Rotation) a(PageSlot P_0)
		{
			return (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation);
		}

		internal string A(PdfMark P_0)
		{
			return P_0.Nm;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public int[] A;

		public int A;

		public PdfPageEditor A;

		internal bool A(PageSlot P_0, int P_1)
		{
			return !((ReadOnlySpan<int>)this.A).Contains(P_1);
		}

		internal bool A(int P_0)
		{
			return P_0 < this.A;
		}

		internal PageSlot a(int P_0)
		{
			return this.A.m_A[P_0];
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public int[] A;

		internal bool A(PageSlot P_0, int P_1)
		{
			return !((ReadOnlySpan<int>)this.A).Contains(P_1);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public int[] A;

		public int A;

		internal PageSlot A(PageSlot P_0, int P_1)
		{
			if (!((ReadOnlySpan<int>)this.A).Contains(P_1))
			{
				return P_0;
			}
			PageSlot pageSlot = P_0._003CClone_003E_0024();
			pageSlot.Rotation = a(P_0.Rotation + this.A);
			return pageSlot;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public global::A.E A;

		public PdfDocument A;

		internal PageSlot A(int P_0)
		{
			return PdfPageEditor.A(this.A.Path, this.A.Pages[P_0], P_0);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public int[] A;

		internal IEnumerable<PageSlot> A(PageSlot P_0, int P_1)
		{
			if (((ReadOnlySpan<int>)this.A).Contains(P_1))
			{
				return new PageSlot[2] { P_0, P_0 };
			}
			return new PageSlot[1] { P_0 };
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public PdfMark A;

		internal bool A(PdfMark P_0)
		{
			return P_0.Nm == this.A.Nm;
		}

		internal PdfMark a(PdfMark P_0)
		{
			if (!(P_0.Nm == this.A.Nm))
			{
				return P_0;
			}
			return this.A;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public PdfMark A;

		internal bool A(PdfMark P_0)
		{
			return P_0.Nm == this.A.Nm;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string A;

		internal bool A(PdfMark P_0)
		{
			return P_0.Nm == this.A;
		}

		internal bool a(PdfMark P_0)
		{
			return P_0.Nm != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public PointF A;

		public double A;

		internal bool A(PdfMark P_0)
		{
			return global::A.g.A(P_0, this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public HashSet<string> A;

		internal bool A(PdfMark P_0)
		{
			return !this.A.Contains(P_0.Nm);
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public int A;

		public ReadOnlyCollection<PdfMark> A;

		internal PageSlot A(PageSlot P_0, int P_1)
		{
			if (P_1 != this.A)
			{
				return P_0;
			}
			PageSlot pageSlot = P_0._003CClone_003E_0024();
			pageSlot.Marks = this.A;
			return pageSlot;
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public global::A.i A;

		public string A;

		internal void A(FileStream P_0)
		{
			this.A = global::A.i.A(this.A, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public PdfDocument A;

		public PageSlot[] A;

		public CancellationToken A;

		public PdfPageEditor A;

		public Dictionary<string, PdfDocument> A;

		public bool A;

		internal PdfDocument A()
		{
			H h = new H
			{
				A = this
			};
			PdfPage[] array = this.A.Pages.Cast<PdfPage>().ToArray();
			h.A = new HashSet<PdfPage>();
			List<PdfPage> list = new List<PdfPage>();
			PageSlot[] array2 = this.A;
			for (int i = 0; i < array2.Length; i++)
			{
				h h2 = new h
				{
					A = h,
					A = array2[i]
				};
				this.A.ThrowIfCancellationRequested();
				PdfPage pdfPage;
				if (h2.A.Source == null)
				{
					pdfPage = this.A.AddPage(new PdfPage
					{
						Width = XUnit.FromPoint(h2.A.Size.Width),
						Height = XUnit.FromPoint(h2.A.Size.Height)
					});
				}
				else if (StringComparer.OrdinalIgnoreCase.Equals(h2.A.Source, this.A.m_A) && h2.A.A.Add(array[h2.A.SourceIndex]))
				{
					pdfPage = array[h2.A.SourceIndex];
				}
				else
				{
					I i2 = new I
					{
						A = h2
					};
					if (!this.A.TryGetValue(i2.A.A.Source, out i2.A))
					{
						this.A[i2.A.A.Source] = (i2.A = this.A.m_A[i2.A.A.Source].A(PdfDocumentOpenMode.Import));
					}
					pdfPage = global::A.E.A(i2.A.A.Source, i2.A);
				}
				pdfPage.Rotate = a(pdfPage.Rotate + h2.A.Rotation);
				foreach (PdfMark item in h2.A.OriginalMarks.Where(h2.A))
				{
					PdfAnnotationWriter.Remove(pdfPage, item.Nm);
				}
				foreach (PdfMark item2 in h2.A.Marks.Where(h2.a))
				{
					PdfAnnotationWriter.Add(pdfPage, item2);
				}
				if (this.A)
				{
					PdfAnnotationWriter.Flatten(pdfPage);
				}
				list.Add(pdfPage);
			}
			global::A.G.A(this.A, array, h.A);
			global::A.G.A(this.A, array.Length, this.A, this.A.m_A);
			foreach (PdfPage item3 in array.Where(h.A))
			{
				this.A.Pages.Remove(item3);
			}
			for (int j = 0; j < list.Count; j++)
			{
				int num = this.A.Pages.Cast<PdfPage>().ToList().IndexOf(list[j]);
				if (num != j)
				{
					this.A.Pages.MovePage(num, j);
				}
			}
			return this.A;
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public HashSet<PdfPage> A;

		public g A;

		public Func<PdfPage, bool> A;

		internal bool A(PdfPage P_0)
		{
			return !this.A.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public PageSlot A;

		public H A;

		public Func<PdfMark, bool> A;

		public Func<PdfMark, bool> a;

		internal bool A(PdfMark P_0)
		{
			return !this.A.Marks.Contains(P_0);
		}

		internal bool a(PdfMark P_0)
		{
			return !this.A.OriginalMarks.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public PdfDocument A;

		public h A;

		internal PdfPage A()
		{
			return this.A.A.A.A.AddPage(this.A.Pages[this.A.A.SourceIndex]);
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public int? A;

		public PdfPageEditor A;

		internal bool A(int P_0)
		{
			if (P_0 >= 0)
			{
				return P_0 >= (this.A ?? this.A.m_A.Length);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public global::A.E A;

		public PdfDocument A;

		internal PageSlot[] A()
		{
			return PdfPageEditor.A(this.A.Path, this.A);
		}

		internal bool a()
		{
			return global::A.G.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public string A;

		internal PageSlot A(PdfPage P_0, int P_1)
		{
			return PdfPageEditor.A(this.A, P_0, P_1);
		}
	}

	public const long MaxEncryptedSourceBytes = 33554432L;

	public const string SizeLimitMessage = "Encrypted PDF editing, compression and merging support up to 32 MiB. Open larger encrypted PDFs in View.";

	private readonly string m_A;

	private readonly Dictionary<string, global::A.E> m_A = new Dictionary<string, global::A.E>(StringComparer.OrdinalIgnoreCase);

	private readonly Stack<PageSlot[]> m_A = new Stack<PageSlot[]>();

	private readonly Stack<PageSlot[]> m_a = new Stack<PageSlot[]>();

	private PageSlot[] m_A = Array.Empty<PageSlot>();

	private PageSlot[] m_a = Array.Empty<PageSlot>();

	private bool m_A;

	private PageSlot[]? m_B;

	[CompilerGenerated]
	private EventHandler? m_A;

	[CompilerGenerated]
	private bool m_a;

	[CompilerGenerated]
	private Action<string, string> m_A = delegate(string P_0, string P_1)
	{
		File.Replace(P_0, P_1, null);
	};

	public IReadOnlyList<PageSlot> Pages
	{
		get
		{
			A();
			return Array.AsReadOnly(this.m_A);
		}
	}

	public bool IsDirty
	{
		get
		{
			A();
			return !((ReadOnlySpan<PageSlot>)this.m_A).SequenceEqual((ReadOnlySpan<PageSlot>)this.m_a);
		}
	}

	public bool PagesChanged
	{
		get
		{
			A();
			return !this.m_A.Select((PageSlot P_0) => (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation)).SequenceEqual(this.m_a.Select((PageSlot P_0) => (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation)));
		}
	}

	public bool CanUndo
	{
		get
		{
			A();
			return this.m_A.Count > 0;
		}
	}

	public bool CanRedo
	{
		get
		{
			A();
			return this.m_a.Count > 0;
		}
	}

	public bool HasDigitalSignatures
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		private set
		{
			this.m_a = flag;
		}
	}

	internal Action<string, string> ReplaceFile
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = action;
		}
	}

	public event EventHandler? Changed
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.m_A;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.m_A;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private PdfPageEditor(string path)
	{
		this.m_A = path;
	}

	public static PdfPageEditor Open(string path, string? password = null)
	{
		global::A.E e = global::A.E.A(path, password);
		PdfPageEditor pdfPageEditor = new PdfPageEditor(e.Path);
		try
		{
			pdfPageEditor.A(e);
			return pdfPageEditor;
		}
		catch
		{
			e.Dispose();
			throw;
		}
	}

	public PdfPageEditor Snapshot()
	{
		A();
		PdfPageEditor pdfPageEditor = new PdfPageEditor(this.m_A)
		{
			A = this.m_A,
			a = this.m_A,
			HasDigitalSignatures = HasDigitalSignatures
		};
		foreach (KeyValuePair<string, global::A.E> item in this.m_A)
		{
			pdfPageEditor.m_A.Add(item.Key, item.Value.A());
		}
		return pdfPageEditor;
	}

	public void Move(IReadOnlyList<int> pages, int targetIndex)
	{
		int[] A = this.A(pages);
		this.A(targetIndex);
		List<PageSlot> list = this.m_A.Where((PageSlot P_0, int P_1) => !((ReadOnlySpan<int>)A).Contains(P_1)).ToList();
		list.InsertRange(targetIndex - A.Count((int P_0) => P_0 < targetIndex), A.Select((int P_0) => this.m_A[P_0]));
		this.A(list);
	}

	public void Delete(IReadOnlyList<int> pages)
	{
		int[] A = this.A(pages);
		if (A.Length == this.m_A.Length)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, this.m_A, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DU());
		}
		this.A(this.m_A.Where((PageSlot P_0, int P_1) => !((ReadOnlySpan<int>)A).Contains(P_1)));
	}

	public void Rotate(IReadOnlyList<int> pages, int degrees)
	{
		int[] A = this.A(pages);
		bool flag;
		switch (degrees)
		{
		case -180:
		case -90:
		case 90:
		case 180:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Du());
		}
		this.A(this.m_A.Select(delegate(PageSlot P_0, int P_1)
		{
			if (((ReadOnlySpan<int>)A).Contains(P_1))
			{
				PageSlot pageSlot = P_0._003CClone_003E_0024();
				pageSlot.Rotation = a(P_0.Rotation + degrees);
				return pageSlot;
			}
			return P_0;
		}));
	}

	public void InsertBlank(int index)
	{
		A(index);
		SizeF size = new SizeF(595.276f, 841.89f);
		if (this.m_A.Length != 0)
		{
			PageSlot pageSlot = this.m_A[Math.Min(index, this.m_A.Length - 1)];
			size = pageSlot.Size;
			int num = pageSlot.Rotation;
			if (pageSlot.Source != null)
			{
				using PdfDocument pdfDocument = this.m_A[pageSlot.Source].A(PdfDocumentOpenMode.Modify);
				num += pdfDocument.Pages[pageSlot.SourceIndex].Rotate;
			}
			int num2 = a(num);
			if ((num2 == 90 || num2 == 270) ? true : false)
			{
				size = new SizeF(size.Height, size.Width);
			}
		}
		List<PageSlot> list = this.m_A.ToList();
		list.Insert(index, new PageSlot(null, -1, 0, size));
		A(list);
	}

	public void InsertFrom(string otherPdf, IReadOnlyList<int>? pages, int index, string? password = null)
	{
		this.A(index);
		string fullPath = Path.GetFullPath(otherPdf);
		global::A.E value;
		global::A.E A = (this.m_A.TryGetValue(fullPath, out value) ? value : global::A.E.A(fullPath, password));
		try
		{
			PdfDocument A2 = A.A(PdfDocumentOpenMode.Modify);
			try
			{
				int[] source = ((pages == null) ? Enumerable.Range(0, A2.PageCount).ToArray() : this.A(pages, A2.PageCount));
				List<PageSlot> list = this.m_A.ToList();
				list.InsertRange(index, source.Select((int P_0) => PdfPageEditor.A(A.Path, A2.Pages[P_0], P_0)));
				this.m_A[fullPath] = A;
				this.A(list);
			}
			finally
			{
				if (A2 != null)
				{
					((IDisposable)A2).Dispose();
				}
			}
		}
		catch
		{
			if (value == null && !this.m_A.ContainsKey(fullPath))
			{
				A.Dispose();
			}
			throw;
		}
	}

	public void Duplicate(IReadOnlyList<int> pages)
	{
		int[] A = this.A(pages);
		this.A(this.m_A.SelectMany((PageSlot P_0, int P_1) => ((ReadOnlySpan<int>)A).Contains(P_1) ? new PageSlot[2] { P_0, P_0 } : new PageSlot[1] { P_0 }));
	}

	public void Undo()
	{
		A(this.m_A, this.m_a);
	}

	public void Redo()
	{
		A(this.m_a, this.m_A);
	}

	public void BeginMarkGesture()
	{
		A();
		if (this.m_B != null)
		{
			throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DV());
		}
		this.m_B = this.m_A;
	}

	public void EndMarkGesture(bool cancel = false)
	{
		A();
		PageSlot[] b = this.m_B;
		if (b == null)
		{
			return;
		}
		this.m_B = null;
		if (b != this.m_A)
		{
			if (cancel)
			{
				this.m_A = b;
			}
			else
			{
				this.m_A.Push(b);
				this.m_a.Clear();
			}
			this.m_A?.Invoke(this, EventArgs.Empty);
		}
	}

	public void ReplaceMark(int pageIndex, PdfMark mark)
	{
		A(new b<int>(pageIndex));
		mark = global::A.g.A(mark);
		if (!this.m_A[pageIndex].Marks.Any((PdfMark P_0) => P_0.Nm == mark.Nm))
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dv(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
		}
		A(pageIndex, this.m_A[pageIndex].Marks.Select((PdfMark P_0) => (!(P_0.Nm == mark.Nm)) ? P_0 : mark));
	}

	public string AddMark(int pageIndex, PdfMark mark)
	{
		A(new b<int>(pageIndex));
		mark = global::A.g.A(mark);
		if (this.m_A[pageIndex].Marks.Any((PdfMark P_0) => P_0.Nm == mark.Nm))
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dw(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
		}
		A(pageIndex, this.m_A[pageIndex].Marks.Append(mark));
		return mark.Nm;
	}

	public PdfMark? RemoveMark(int pageIndex, string nm)
	{
		A(new b<int>(pageIndex));
		ArgumentException.ThrowIfNullOrWhiteSpace(nm, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DX());
		PdfMark? pdfMark = this.m_A[pageIndex].Marks.FirstOrDefault((PdfMark P_0) => P_0.Nm == nm);
		if ((object)pdfMark != null)
		{
			A(pageIndex, this.m_A[pageIndex].Marks.Where((PdfMark P_0) => P_0.Nm != nm));
		}
		return pdfMark;
	}

	public IReadOnlyList<PdfMark> RemoveMarksAt(int pageIndex, PointF point, double radius)
	{
		this.A(new b<int>(pageIndex));
		global::A.g.A(point);
		if (!double.IsFinite(radius) || radius < 0.0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dx());
		}
		PdfMark[] array = this.m_A[pageIndex].Marks.Where((PdfMark P_0) => global::A.g.A(P_0, point, radius)).ToArray();
		if (array.Length != 0)
		{
			HashSet<string> A = array.Select((PdfMark P_0) => P_0.Nm).ToHashSet<string>(StringComparer.Ordinal);
			this.A(pageIndex, this.m_A[pageIndex].Marks.Where((PdfMark P_0) => !A.Contains(P_0.Nm)));
		}
		return Array.AsReadOnly(array);
	}

	private void A(int P_0, IEnumerable<PdfMark> P_1)
	{
		ReadOnlyCollection<PdfMark> A = Array.AsReadOnly(P_1.ToArray());
		this.A(this.m_A.Select(delegate(PageSlot pageSlot2, int num)
		{
			if (num == P_0)
			{
				PageSlot pageSlot = pageSlot2._003CClone_003E_0024();
				pageSlot.Marks = A;
				return pageSlot;
			}
			return pageSlot2;
		}));
	}

	public Task ExtractAsync(IReadOnlyList<int> pages, string output, CancellationToken token = default(CancellationToken))
	{
		int[] source = A(pages);
		return A(source.Select((int P_0) => this.m_A[P_0]).ToArray(), output, token);
	}

	public async Task SaveAsAsync(string output, CancellationToken token = default(CancellationToken), bool flatten = false)
	{
		A();
		PageSlot[] array = this.m_A;
		await A(array, output, token, flatten).ConfigureAwait(continueOnCapturedContext: false);
		this.m_a = array;
		this.m_A?.Invoke(this, EventArgs.Empty);
	}

	public async Task SaveAsync(CancellationToken token = default(CancellationToken), bool flatten = false)
	{
		this.A();
		PageSlot[] array = this.m_A;
		global::A.i A = null;
		string? directoryName = Path.GetDirectoryName(this.m_A);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as());
		defaultInterpolatedStringHandler.AppendFormatted(Guid.NewGuid(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L());
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB());
		string A2 = Path.Combine(directoryName, defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			await this.A(array, A2, token, flatten, delegate(FileStream P_0)
			{
				A = global::A.i.A(A2, P_0);
			}).ConfigureAwait(continueOnCapturedContext: false);
			global::A.E e = global::A.E.A(A2, this.m_A[this.m_A].Password, this.m_A);
			try
			{
				using PdfDocument pdfDocument = e.A(PdfDocumentOpenMode.Modify);
				PageSlot[] slots = PdfPageEditor.A(e.Path, pdfDocument);
				bool value = global::A.G.A(pdfDocument);
				token.ThrowIfCancellationRequested();
				this.A();
				if (array != this.m_A)
				{
					throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hv());
				}
				ReplaceFile(A2, this.m_A);
				this.A(e, slots, value);
			}
			catch
			{
				e.Dispose();
				throw;
			}
			this.m_A?.Invoke(this, EventArgs.Empty);
		}
		finally
		{
			if (File.Exists(A2))
			{
				File.Delete(A2);
			}
			A?.Dispose();
		}
	}

	private async Task A(PageSlot[] P_0, string P_1, CancellationToken P_2, bool P_3 = false, Action<FileStream>? recordStaging = null)
	{
		A();
		string fullPath = Path.GetFullPath(P_1);
		if (this.m_A.ContainsKey(fullPath))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, fullPath, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HW());
		}
		P_2.ThrowIfCancellationRequested();
		using PdfDocument pdfDocument = A(P_0, P_2, P_3);
		this.m_A[this.m_A].A(pdfDocument);
		using FileStream fileStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
		_ = 1;
		try
		{
			recordStaging?.Invoke(fileStream);
			await global::A.E.A(pdfDocument, fileStream, this.m_A).ConfigureAwait(continueOnCapturedContext: false);
			P_2.ThrowIfCancellationRequested();
			await fileStream.FlushAsync(P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			fileStream.Dispose();
			File.Delete(fullPath);
			throw;
		}
	}

	private PdfDocument A(PageSlot[] P_0, CancellationToken P_1, bool P_2)
	{
		PdfDocument A = this.m_A[this.m_A].A(PdfDocumentOpenMode.Modify);
		Dictionary<string, PdfDocument> A2 = new Dictionary<string, PdfDocument>(StringComparer.OrdinalIgnoreCase);
		try
		{
			g CS_0024_003C_003E8__locals0;
			return global::A.E.A(this.m_A, delegate
			{
				H h = new H();
				h.A = CS_0024_003C_003E8__locals0;
				PdfPage[] array = A.Pages.Cast<PdfPage>().ToArray();
				h.A = new HashSet<PdfPage>();
				List<PdfPage> list = new List<PdfPage>();
				PageSlot[] array2 = P_0;
				for (int i = 0; i < array2.Length; i++)
				{
					h h2 = new h();
					h2.A = h;
					h2.A = array2[i];
					P_1.ThrowIfCancellationRequested();
					PdfPage pdfPage;
					if (h2.A.Source == null)
					{
						pdfPage = A.AddPage(new PdfPage
						{
							Width = XUnit.FromPoint(h2.A.Size.Width),
							Height = XUnit.FromPoint(h2.A.Size.Height)
						});
					}
					else if (StringComparer.OrdinalIgnoreCase.Equals(h2.A.Source, this.m_A) && h2.A.A.Add(array[h2.A.SourceIndex]))
					{
						pdfPage = array[h2.A.SourceIndex];
					}
					else
					{
						I i2 = new I();
						i2.A = h2;
						if (!A2.TryGetValue(i2.A.A.Source, out i2.A))
						{
							A2[i2.A.A.Source] = (i2.A = this.m_A[i2.A.A.Source].A(PdfDocumentOpenMode.Import));
						}
						pdfPage = global::A.E.A(i2.A.A.Source, i2.A);
					}
					pdfPage.Rotate = a(pdfPage.Rotate + h2.A.Rotation);
					foreach (PdfMark item in h2.A.OriginalMarks.Where(h2.A))
					{
						PdfAnnotationWriter.Remove(pdfPage, item.Nm);
					}
					foreach (PdfMark item2 in h2.A.Marks.Where(h2.a))
					{
						PdfAnnotationWriter.Add(pdfPage, item2);
					}
					if (P_2)
					{
						PdfAnnotationWriter.Flatten(pdfPage);
					}
					list.Add(pdfPage);
				}
				global::A.G.A(A, array, h.A);
				global::A.G.A(A, array.Length, P_0, this.m_A);
				foreach (PdfPage item3 in array.Where(h.A))
				{
					A.Pages.Remove(item3);
				}
				for (int j = 0; j < list.Count; j++)
				{
					int num = A.Pages.Cast<PdfPage>().ToList().IndexOf(list[j]);
					if (num != j)
					{
						A.Pages.MovePage(num, j);
					}
				}
				return A;
			});
		}
		catch
		{
			A.Dispose();
			throw;
		}
		finally
		{
			foreach (PdfDocument value in A2.Values)
			{
				value.Dispose();
			}
		}
	}

	private void A(IEnumerable<PageSlot> P_0)
	{
		PageSlot[] array = P_0.ToArray();
		if (this.m_B == null)
		{
			this.m_A.Push(this.m_A);
			this.m_a.Clear();
		}
		this.m_A = array;
		this.m_A?.Invoke(this, EventArgs.Empty);
	}

	private void A(Stack<PageSlot[]> P_0, Stack<PageSlot[]> P_1)
	{
		A();
		if (P_0.TryPop(out PageSlot[] result))
		{
			P_1.Push(this.m_A);
			this.m_A = result;
			this.m_A?.Invoke(this, EventArgs.Empty);
		}
	}

	private int[] A(IReadOnlyList<int> P_0, int? P_1 = null)
	{
		A();
		ArgumentNullException.ThrowIfNull(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DY());
		if (P_0.Count == 0 || P_0.Any((int num) => num < 0 || num >= (P_1 ?? this.m_A.Length)))
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DY());
		}
		return P_0.Distinct().Order().ToArray();
	}

	private void A(int P_0)
	{
		A();
		if (P_0 < 0 || P_0 > this.m_A.Length)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DC());
		}
	}

	private void A(global::A.E P_0, PageSlot[]? slots = null, bool? P_2 = null)
	{
		if (slots == null)
		{
			PdfDocument A = P_0.A(PdfDocumentOpenMode.Modify);
			try
			{
				slots = global::A.E.A(P_0.Path, () => PdfPageEditor.A(P_0.Path, A));
				P_2 = global::A.E.A(P_0.Path, () => global::A.G.A(A));
			}
			finally
			{
				if (A != null)
				{
					((IDisposable)A).Dispose();
				}
			}
		}
		foreach (global::A.E value in this.m_A.Values)
		{
			value.Dispose();
		}
		this.m_A.Clear();
		this.m_A[P_0.Path] = P_0;
		this.m_A = (this.m_a = slots);
		this.m_B = null;
		HasDigitalSignatures = P_2.Value;
		this.m_A.Clear();
		this.m_a.Clear();
	}

	private static PageSlot[] A(string P_0, PdfDocument P_1)
	{
		return P_1.Pages.Cast<PdfPage>().Select((PdfPage pdfPage, int num) => A(P_0, pdfPage, num)).ToArray();
	}

	private static PageSlot A(string P_0, PdfPage P_1, int P_2)
	{
		IReadOnlyList<PdfMark> readOnlyList = PdfAnnotationWriter.List(P_1);
		PdfRectangle pdfRectangle = ((P_1.CropBox.Width > 0.0 && P_1.CropBox.Height > 0.0) ? P_1.CropBox : P_1.MediaBox);
		return new PageSlot(P_0, P_2, 0, new SizeF((float)P_1.Width.Point, (float)P_1.Height.Point))
		{
			Marks = readOnlyList,
			OriginalMarks = readOnlyList,
			OriginalRotation = P_1.Rotate,
			Origin = new PointF((float)pdfRectangle.X1, (float)pdfRectangle.Y1),
			ViewBox = new SizeF((float)pdfRectangle.Width, (float)pdfRectangle.Height)
		};
	}

	private static int a(int P_0)
	{
		return (P_0 % 360 + 360) % 360;
	}

	private void A()
	{
		ObjectDisposedException.ThrowIf(this.m_A, this);
	}

	public void Dispose()
	{
		if (this.m_A)
		{
			return;
		}
		this.m_A = true;
		foreach (global::A.E value in this.m_A.Values)
		{
			value.Dispose();
		}
		this.m_A.Clear();
		this.m_A = (this.m_a = Array.Empty<PageSlot>());
		this.m_B = null;
		this.m_A.Clear();
		this.m_a.Clear();
	}

	[CompilerGenerated]
	private PageSlot B(int P_0)
	{
		return this.m_A[P_0];
	}
}

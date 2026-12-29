#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Office;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using CBoard.Windows.Office.Pdf.Annotations;
using CBoard.Windows.Office.Signatures;
using Microsoft.Win32;
using a;
using b;
using c;

namespace CBoard.Windows.App.Office;

internal sealed class PdfWorkspace : UserControl, IDisposable, IComponentConnector
{
	private sealed class A(Border root, System.Windows.Controls.Image image, Canvas overlay)
	{
		[CompilerGenerated]
		private readonly Border A = root;

		[CompilerGenerated]
		private readonly System.Windows.Controls.Image A = image;

		[CompilerGenerated]
		private readonly Canvas A = overlay;

		[CompilerGenerated]
		private global::a.Q? A;

		internal Border Root
		{
			[CompilerGenerated]
			get
			{
				return this.root;
			}
		}

		internal System.Windows.Controls.Image Image
		{
			[CompilerGenerated]
			get
			{
				return this.image;
			}
		}

		internal Canvas Overlay
		{
			[CompilerGenerated]
			get
			{
				return this.overlay;
			}
		}

		internal global::a.Q? Key
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = a;
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Predicate<ToggleButton> A;

		public static Func<PageSlot, (string Source, int SourceIndex, int Rotation)> A;

		public static Func<PageSlot, (string Source, int SourceIndex, int Rotation)> a;

		public static Func<int, int> A;

		public static Action A;

		public static Func<SignatureCertificate, string> A;

		public static Func<PageSlot, (string Source, int SourceIndex, int Rotation)> B;

		public static Func<PdfMark, string> A;

		public static Func<PageSlot, IReadOnlySet<string>> A;

		public static Func<StackPanel, IEnumerable<RadioButton>> A;

		public static Func<StackPanel, IEnumerable<RadioButton>> a;

		public static Func<CBoard.Windows.Office.Pdf.SizeF, float> A;

		public static Func<StackPanel, IEnumerable<RadioButton>> B;

		public static Action<Task> A;

		public static Action a;

		internal bool A(ToggleButton P_0)
		{
			return P_0.IsKeyboardFocusWithin;
		}

		internal (string Source, int SourceIndex, int Rotation) A(PageSlot P_0)
		{
			return (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation);
		}

		internal (string Source, int SourceIndex, int Rotation) a(PageSlot P_0)
		{
			return (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation);
		}

		internal int A(int P_0)
		{
			return P_0 + 1;
		}

		internal void A()
		{
			GC.Collect(2, GCCollectionMode.Forced, blocking: true);
		}

		internal string A(SignatureCertificate P_0)
		{
			return P_0.Subject;
		}

		internal (string Source, int SourceIndex, int Rotation) B(PageSlot P_0)
		{
			return (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation);
		}

		internal IReadOnlySet<string> b(PageSlot P_0)
		{
			return P_0.Marks.Select((PdfMark pdfMark) => pdfMark.Nm).ToHashSet<string>(StringComparer.Ordinal);
		}

		internal string A(PdfMark P_0)
		{
			return P_0.Nm;
		}

		internal IEnumerable<RadioButton> A(StackPanel P_0)
		{
			return P_0.Children.OfType<RadioButton>();
		}

		internal IEnumerable<RadioButton> a(StackPanel P_0)
		{
			return P_0.Children.OfType<RadioButton>();
		}

		internal float A(CBoard.Windows.Office.Pdf.SizeF P_0)
		{
			return P_0.Width;
		}

		internal IEnumerable<RadioButton> B(StackPanel P_0)
		{
			return P_0.Children.OfType<RadioButton>();
		}

		internal void A(Task P_0)
		{
		}

		internal void a()
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
			GC.Collect();
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public PdfiumDocument A;

		public string A;

		public string a;

		internal PdfPageEditor A()
		{
			this.A.TrimCache(this.A);
			GC.Collect(2, GCCollectionMode.Forced, blocking: true);
			return PdfPageEditor.Open(a, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public PdfWorkspace A;

		public object A;

		public EventArgs A;

		internal void A()
		{
			this.A.OnEditorChanged(this.A, this.A);
		}

		internal CBoard.Windows.Office.Pdf.SizeF A(PageSlot P_0)
		{
			return global::a.P.A(P_0, this.A.m_a);
		}

		internal CBoard.Windows.Office.Pdf.SizeF a(PageSlot P_0)
		{
			return global::a.P.A(P_0, this.A.m_a);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public Action<int[]> A;

		public int[] A;

		internal void A()
		{
			this.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public PdfWorkspace A;

		public int[] A;

		public int A;

		internal void A()
		{
			this.A.m_A.Move(this.A, this.A);
			this.A.m_A.A(this.A);
			this.A.m_A.b(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public PdfWorkspace A;

		public int A;

		internal void A()
		{
			this.A.m_A.Delete(this.A.m_A.Pages);
			this.A.m_A.A();
			this.A.m_C = this.A;
			this.A.d.Text = global::a.A.A(global::a.A.Tools_PagesDeleted, this.A);
			this.A.K.Visibility = Visibility.Visible;
			this.A.D.Visibility = Visibility.Visible;
			UIElementAutomationPeer.CreatePeerForElement(this.A.d)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
			this.A.m_A.Start();
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public bool A;

		public PdfPageEditor A;

		public string A;

		public CancellationToken A;

		public string a;

		public PdfiumDocument A;

		public string B;

		internal async Task? A()
		{
			this.A.ThrowIfCancellationRequested();
			if (new FileInfo(a).Length >= 67108864)
			{
				this.A.TrimCache(B);
				GC.Collect(2, GCCollectionMode.Forced, blocking: true);
			}
			if (this.A)
			{
				await this.A.SaveAsync(this.A);
			}
			else
			{
				await this.A.SaveAsAsync(this.A, this.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public PdfWorkspace A;

		public int A;

		public global::a.p A;

		public Func<int, bool> A;

		internal void A(bool? P_0)
		{
			if (!this.A.m_A.TryGetValue(this.A, out global::a.p value) || value != this.A)
			{
				throw new ElementNotAvailableException();
			}
			if (this.A.m_B)
			{
				throw new ElementNotEnabledException();
			}
			if (!P_0.HasValue)
			{
				this.A.m_A.A(new global::A.f<int>(this.A));
			}
			else
			{
				this.A.m_A.A(P_0.Value ? this.A.m_A.Pages.Append(this.A) : this.A.m_A.Pages.Where((int num) => num != this.A));
			}
			this.A.h();
			this.A.N();
		}

		internal bool A(int P_0)
		{
			return P_0 != this.A;
		}

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			this.A.A(this.A, this.A, P_1);
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_A.A(this.A, Keyboard.Modifiers.HasFlag(ModifierKeys.Control), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
			this.A.h();
			this.A.N();
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			int num;
			switch (P_1.Key)
			{
			case Key.Left:
				num = this.A - 1;
				break;
			case Key.Right:
				num = this.A + 1;
				break;
			case Key.Up:
				num = this.A - this.A.OrganizeColumns;
				break;
			case Key.Down:
				num = this.A + this.A.OrganizeColumns;
				break;
			case Key.Tab:
				if (this.A.m_A.Count < this.A.m_A.Length)
				{
					num = this.A + ((!Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) ? 1 : (-1));
					break;
				}
				goto default;
			default:
				num = -1;
				break;
			}
			int num2 = num;
			if (num2 >= 0 && num2 < this.A.m_A.Length && (P_1.Key != Key.Tab || !this.A.m_A.ContainsKey(num2)))
			{
				Rect rect = this.A.a(num2);
				if (rect.Top < this.A.B.VerticalOffset)
				{
					this.A.B.ScrollToVerticalOffset(Math.Max(0.0, rect.Top - 22.0));
				}
				else if (rect.Bottom > this.A.B.VerticalOffset + this.A.B.ViewportHeight)
				{
					this.A.B.ScrollToVerticalOffset(rect.Bottom - this.A.B.ViewportHeight + 22.0);
				}
				this.A.UpdateLayout();
				this.A.L();
				if (this.A.m_A.TryGetValue(num2, out (ToggleButton, System.Windows.Controls.Image) value))
				{
					value.Item1.Focus();
				}
				P_1.Handled = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public int A;

		public int a;

		public Func<int, bool> A;

		internal bool A(int P_0)
		{
			if (P_0 >= this.A)
			{
				return P_0 > a;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public PdfWorkspace A;

		public System.Windows.Point A;

		internal bool A(int P_0)
		{
			Rect rect = this.A.a(P_0);
			if (this.A.Y < rect.Bottom)
			{
				if (!(this.A.Y < rect.Top))
				{
					return this.A.X < rect.X + rect.Width / 2.0;
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public (int First, int Last) A;

		public PdfWorkspace A;

		public int A;

		public int a;

		public Func<int, bool> A;

		public Func<int, bool> a;

		internal bool A(int P_0)
		{
			if ((P_0 < this.A.First || P_0 > this.A.Last) && P_0 != this.A.m_a)
			{
				return P_0 != this.A.m_b;
			}
			return false;
		}

		internal bool a(int P_0)
		{
			if (P_0 >= this.A)
			{
				return P_0 > this.a;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public int A;

		public Border A;

		public f A;

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			if (this.A.A.m_A)
			{
				this.A.A.A(this.A, P_1.GetPosition(this.A));
				P_1.Handled = true;
				return;
			}
			int num = this.A.A.B(this.A, P_1.GetPosition(this.A));
			if (num >= 0)
			{
				this.A.A.A(num, true);
				P_1.Handled = true;
			}
			else
			{
				this.A.A.A(this.A, this.A, P_1);
			}
		}

		internal void A(object P_0, MouseEventArgs P_1)
		{
			if (this.A.A.m_A)
			{
				this.A.A.A(this.A, P_1.GetPosition(this.A), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
				return;
			}
			if (!this.A.IsMouseCaptured)
			{
				this.A.Cursor = ((this.A.A.B(this.A, P_1.GetPosition(this.A)) >= 0) ? Cursors.Hand : Cursors.IBeam);
			}
			this.A.A.A(this.A, this.A, P_1);
		}

		internal void a(object P_0, MouseButtonEventArgs P_1)
		{
			if (this.A.A.m_A)
			{
				this.A.A.a(this.A, P_1.GetPosition(this.A), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
				P_1.Handled = true;
			}
			else
			{
				this.A.A.a(this.A, this.A, P_1);
			}
		}

		internal void a(object P_0, MouseEventArgs P_1)
		{
			if (this.A.A.m_a == this.A)
			{
				this.A.A.D();
				this.A.A.v();
			}
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public int A;

		public f A;

		internal void A()
		{
			this.A.A.c(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public HashSet<global::a.Q> A;

		public Func<KeyValuePair<global::a.Q, CancellationTokenSource>, bool> A;

		internal bool A(KeyValuePair<global::a.Q, CancellationTokenSource> P_0)
		{
			return !this.A.Contains(P_0.Key);
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public CancellationTokenSource A;

		public global::a.Q A;

		public Func<A, bool> A;

		internal bool A(A P_0)
		{
			if (!this.A.IsCancellationRequested)
			{
				return P_0.Key == this.A;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public IReadOnlyList<global::A.v> A;

		public PdfWorkspace A;

		internal void A(string P_0)
		{
			this.A.Sharing?.Send(P_0, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public PdfPageEditor A;

		public string A;

		public string a;

		public CancellationToken A;

		internal async Task? A()
		{
			if (this.A == null)
			{
				File.Copy(this.A, a);
			}
			else
			{
				await this.A.ExtractAsync(Enumerable.Range(0, this.A.Pages.Count).ToArray(), a, this.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public (string Path, string? Password) A;

		internal SignatureReport A()
		{
			return new PdfSignatureInspector().Inspect(this.A.Path, this.A.Password);
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public Border A;

		internal void A()
		{
			this.A.BringIntoView();
			this.A.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public PdfWorkspace A;

		public SignatureInfo A;

		public int A;

		public Border A;

		public Border a;

		public StackPanel A;

		internal void A()
		{
			this.A.a(this.A);
		}

		internal void a()
		{
			if (!this.A.m_A.Add(this.A))
			{
				this.A.m_A.Remove(this.A);
			}
			this.A.Visibility = ((!this.A.m_A.Contains(this.A)) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			this.A.A(this.A, false);
			P_1.Handled = true;
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			bool flag = P_1.OriginalSource != this.a;
			if (!flag)
			{
				Key key = P_1.Key;
				bool flag2 = ((key == Key.Return || key == Key.Space) ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				this.A.A(this.A, false);
				P_1.Handled = true;
			}
		}

		internal void A(string P_0)
		{
			TextBlock textBlock = global::a.Z.A(P_0, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			this.A.Children.Add(textBlock);
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public int A;

		public K A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A.c(this.A - 1);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct L
	{
		public Grid A;
	}

	[CompilerGenerated]
	private sealed class l
	{
		public PdfiumDocument A;

		public string A;

		public CancellationToken A;

		public PdfWorkspace A;
	}

	[CompilerGenerated]
	private sealed class M
	{
		public PageSlot A;

		public int A;

		public l A;

		public Func<PdfTextRect, PdfTextRect> A;

		internal IReadOnlyList<PdfSearchHit> A()
		{
			return this.A.A.Search(this.A.SourceIndex, this.A.A, this.A.A);
		}

		internal PdfSearchHit A(PdfSearchHit P_0)
		{
			PdfSearchHit pdfSearchHit = P_0._003CClone_003E_0024();
			pdfSearchHit.Page = this.A;
			pdfSearchHit.Rects = P_0.Rects.Select((PdfTextRect pdfTextRect) => global::a.P.A(pdfTextRect, this.A.A.m_a[this.A.SourceIndex], this.A.Rotation)).ToArray();
			return pdfSearchHit;
		}

		internal PdfTextRect A(PdfTextRect P_0)
		{
			return global::a.P.A(P_0, this.A.A.m_a[this.A.SourceIndex], this.A.Rotation);
		}
	}

	[CompilerGenerated]
	private sealed class m
	{
		public CancellationToken A;

		public bool A;

		public PdfiumDocument A;

		public PageSlot A;

		public bool a;

		public System.Windows.Point A;

		public System.Windows.Point a;

		public CBoard.Windows.Office.Pdf.SizeF A;

		internal PdfTextSelection A()
		{
			this.A.ThrowIfCancellationRequested();
			if (this.A)
			{
				return this.A.GetTextRange(this.A.SourceIndex, 0, int.MaxValue);
			}
			if (this.a)
			{
				return this.A.SelectWord(this.A.SourceIndex, this.A.X, this.A.Y);
			}
			int num = this.A.CharIndexAtPoint(this.A.SourceIndex, this.A.X, this.A.Y);
			int num2 = this.A.CharIndexAtPoint(this.A.SourceIndex, a.X, a.Y, 24.0);
			this.A.ThrowIfCancellationRequested();
			if (num >= 0 && num2 >= 0)
			{
				return this.A.GetTextRange(this.A.SourceIndex, Math.Min(num, num2), Math.Abs(num2 - num) + 1);
			}
			return new PdfTextSelection(0, 0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), Array.Empty<PdfTextRect>());
		}

		internal PdfTextRect A(PdfTextRect P_0)
		{
			return global::a.P.A(P_0, this.A, this.A.Rotation);
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public double A;

		public A A;

		public int A;

		public Func<PdfSearchHit, bool> A;

		internal void A(IEnumerable<PdfTextRect> P_0, string P_1, bool P_2 = false)
		{
			foreach (PdfTextRect item in P_0)
			{
				System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
				{
					Width = item.Width * this.A,
					Height = item.Height * this.A,
					IsHitTestVisible = false,
					StrokeThickness = (P_2 ? 2 : 0),
					Opacity = 0.4
				};
				rectangle.SetResourceReference(Shape.FillProperty, P_1);
				if (P_2)
				{
					rectangle.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amo());
				}
				Canvas.SetLeft(rectangle, item.X * this.A);
				Canvas.SetTop(rectangle, item.Y * this.A);
				this.A.Overlay.Children.Add(rectangle);
			}
		}

		internal bool A(PdfSearchHit P_0)
		{
			return P_0.Page == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class n
	{
		public PdfDrawTool A;

		public PdfWorkspace A;

		internal void A()
		{
			this.A.DrawTool = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class O
	{
		public int A;

		public PdfWorkspace A;

		internal void A()
		{
			this.A.d();
			this.A.m_A = this.A;
			this.A.b();
		}
	}

	[CompilerGenerated]
	private sealed class o
	{
		public int A;

		public PdfWorkspace A;

		internal void A()
		{
			this.A.d();
			this.A.m_A = this.A;
			this.A.b();
		}
	}

	[CompilerGenerated]
	private sealed class P
	{
		public Action A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public string A;

		public PdfWorkspace A;

		public CancellationToken A;

		public PdfiumDocument A;

		public CBoard.Windows.Office.Pdf.SizeF[] A;

		public PdfPageEditor A;

		public string a;

		internal async Task<int> A(string? password)
		{
			Q q = new Q
			{
				A = this,
				A = password
			};
			(PdfiumDocument, CBoard.Windows.Office.Pdf.SizeF[], PdfPageEditor) tuple = await Task.Run((Func<(PdfiumDocument, CBoard.Windows.Office.Pdf.SizeF[], PdfPageEditor)>)q.A, this.A);
			this.A = tuple.Item1;
			this.A = tuple.Item2;
			this.A = tuple.Item3;
			a = q.A;
			this.A.ThrowIfCancellationRequested();
			return this.A.Length;
		}

		internal Task<string?> A(bool P_0)
		{
			if (this.A.IsCancellationRequested)
			{
				return Task.FromResult<string>(null);
			}
			PdfPasswordDialog pdfPasswordDialog = new PdfPasswordDialog(Window.GetWindow(this.A), this.A, P_0);
			return Task.FromResult((pdfPasswordDialog.ShowDialog() == true) ? pdfPasswordDialog.Password : null);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string A;

		public p A;

		internal (PdfiumDocument document, CBoard.Windows.Office.Pdf.SizeF[] pageSizes, PdfPageEditor staged) A()
		{
			this.A.A.ThrowIfCancellationRequested();
			PdfiumDocument pdfiumDocument = PdfiumDocument.Open(this.A.A, this.A);
			try
			{
				int pageCount = pdfiumDocument.PageCount;
				if (pageCount <= 0)
				{
					throw new OfficeException(OfficeErrorKind.Damaged, this.A.A);
				}
				CBoard.Windows.Office.Pdf.SizeF[] array = new CBoard.Windows.Office.Pdf.SizeF[pageCount];
				for (int i = 0; i < pageCount; i++)
				{
					this.A.A.ThrowIfCancellationRequested();
					array[i] = pdfiumDocument.PageSize(i);
					if (!float.IsFinite(array[i].Width) || !float.IsFinite(array[i].Height) || array[i].Width <= 0f || array[i].Height <= 0f)
					{
						throw new OfficeException(OfficeErrorKind.Damaged, this.A.A);
					}
				}
				PdfPageEditor item = null;
				if (new FileInfo(this.A.A).Length <= 67108864 || this.A.A.m_a || this.A.A.m_A)
				{
					try
					{
						item = PdfPageEditor.Open(this.A.A, this.A);
					}
					catch (OfficeException ex) when (ex.Kind == OfficeErrorKind.Unsupported && ex.Message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abw())
					{
					}
				}
				return (document: pdfiumDocument, pageSizes: array, staged: item);
			}
			catch
			{
				pdfiumDocument.Dispose();
				throw;
			}
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public PdfWorkspace A;

		public PdfiumDocument A;

		public IReadOnlySet<string>[] A;

		public bool A;

		public int A;

		public string A;

		internal RenderedPage A(int P_0, double P_1, CancellationToken P_2)
		{
			if (this.A.Dispatcher.CheckAccess())
			{
				this.A.RenderedOnDispatcher = true;
			}
			PdfiumDocument pdfiumDocument = this.A;
			IReadOnlySet<string>[] array = this.A;
			RenderedPage result = pdfiumDocument.Render(P_0, P_1, annotations: true, P_2, (array != null) ? array[P_0] : null);
			if (this.A && ++this.A % 32 == 0)
			{
				this.A.TrimCache(this.A);
			}
			int renderCount = this.A.RenderCount;
			this.A.RenderCount = renderCount + 1;
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public PdfWorkspace A;

		public int A;

		public Canvas A;

		public Func<UIElement, bool> A;

		internal bool A(UIElement P_0)
		{
			return P_0 != this.A.m_A;
		}

		internal bool A(PdfMark P_0)
		{
			if (this.A.m_a == this.A)
			{
				return !(this.A.m_a?.Nm == P_0.Nm);
			}
			return true;
		}

		internal bool a(PdfMark P_0)
		{
			return P_0.Nm == this.A.m_A;
		}

		internal void A(UIElement P_0, double P_1, double P_2)
		{
			Canvas.SetLeft(P_0, P_1);
			Canvas.SetTop(P_0, P_2);
			this.A.Children.Add(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class r
	{
		public PdfPageEditor A;

		internal void A(Task P_0)
		{
			this.A.Dispose();
		}
	}

	[CompilerGenerated]
	private sealed class S
	{
		public PdfWorkspace A;

		public int A;

		public string A;

		internal void A()
		{
			this.A.m_A.RemoveMark(this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class s
	{
		public PageSlot A;

		public System.Windows.Point A;

		public PdfWorkspace A;

		internal bool A(PdfMark P_0)
		{
			return global::a.O.A(this.A, P_0, this.A, this.A.m_B);
		}
	}

	[CompilerGenerated]
	private sealed class T
	{
		public PdfWorkspace A;

		public PdfMark A;

		public PdfMark a;

		public int A;

		internal void A()
		{
			if (this.A.m_A == PdfDrawTool.Eraser)
			{
				this.A.m_A.EndMarkGesture();
			}
			else if ((object)this.A != null && (object)a == null)
			{
				this.A.m_A.AddMark(this.A, this.A);
			}
			else if ((object)this.A != null && a != this.A)
			{
				this.A.m_A.ReplaceMark(this.A, this.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class t
	{
		public PdfWorkspace A;

		public int A;

		public TextMark A;

		internal void A()
		{
			this.A.m_A.AddMark(this.A, this.A);
		}
	}

	private bool m_A;

	private PdfDrawTool m_A;

	private int m_A = 1;

	private double m_A = 4.0;

	private static readonly string[] m_A = new string[6]
	{
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCo(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCP(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCp(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCQ(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCq(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCR()
	};

	private readonly List<RadioButton> m_A = new List<RadioButton>();

	private readonly List<RadioButton> m_a = new List<RadioButton>();

	private readonly List<RadioButton> m_B = new List<RadioButton>();

	private readonly List<CBoard.Windows.Office.Pdf.Annotations.PointF> m_A = new List<CBoard.Windows.Office.Pdf.Annotations.PointF>();

	private int m_a = -1;

	private int m_B = -1;

	private int m_b = -1;

	private System.Windows.Point m_A;

	private PdfMark? m_A;

	private PdfMark? m_a;

	private string? m_A;

	private TextBox? m_A;

	private System.Windows.Point m_a;

	private System.Drawing.Color m_A;

	private readonly global::a.o m_A = new global::a.o();

	private readonly Dictionary<int, (ToggleButton Button, System.Windows.Controls.Image Image)> m_A = new Dictionary<int, (ToggleButton, System.Windows.Controls.Image)>();

	private readonly Dictionary<int, global::a.p> m_A = new Dictionary<int, global::a.p>();

	private DispatcherTimer m_A;

	private bool m_a;

	private bool m_B;

	private bool m_b;

	private CancellationTokenSource? m_A;

	private Task m_A = Task.CompletedTask;

	[CompilerGenerated]
	private JobStatus? m_A;

	private int m_C;

	private Button m_A;

	private Button m_a;

	private Button m_B;

	private Button m_b;

	private Button m_C;

	private TextBlock m_A;

	private System.Windows.Point? m_A;

	private int m_c = -1;

	private int m_D = -1;

	private bool m_C;

	private bool m_c;

	private int[] m_A = Array.Empty<int>();

	private int[]? m_a;

	private System.Windows.Shapes.Rectangle? m_A;

	private System.Windows.Shapes.Rectangle? m_a;

	private Border? m_A;

	[CompilerGenerated]
	private Action<ExtractPdfOptions, string>? m_A;

	[CompilerGenerated]
	private Func<Task<bool>>? m_A;

	[CompilerGenerated]
	private Task m_a = Task.CompletedTask;

	private bool m_D;

	private string m_a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr();

	private const double m_a = 154.0;

	private readonly Dictionary<int, A> m_A = new Dictionary<int, A>();

	private readonly Dictionary<int, (ToggleButton Button, System.Windows.Controls.Image Image)> m_a = new Dictionary<int, (ToggleButton, System.Windows.Controls.Image)>();

	private readonly Dictionary<global::a.Q, CancellationTokenSource> m_A = new Dictionary<global::a.Q, CancellationTokenSource>();

	private (string? Source, int SourceIndex, int Rotation)[] m_A = Array.Empty<(string, int, int)>();

	[CompilerGenerated]
	private global::a.t? m_A;

	private Button m_c;

	private Button? m_D;

	private SignatureReport? m_A;

	private bool m_d;

	private (string Path, string? Password)? m_A;

	private readonly HashSet<int> m_A = new HashSet<int>();

	private readonly List<Border> m_A = new List<Border>();

	private int m_d = -1;

	private System.Windows.Shapes.Rectangle? m_B;

	private Task m_B = Task.CompletedTask;

	[CompilerGenerated]
	private Task m_b = Task.CompletedTask;

	private readonly List<PdfSearchHit> m_A = new List<PdfSearchHit>();

	private int m_E = -1;

	private CancellationTokenSource? m_a;

	private DispatcherTimer m_a;

	private DispatcherTimer m_B;

	private bool m_E;

	private int m_e = -1;

	private PdfTextSelection? m_A;

	private int m_F = -1;

	private System.Windows.Point m_B;

	private System.Windows.Point m_b;

	private CancellationTokenSource? m_B;

	[CompilerGenerated]
	private Task m_C = Task.CompletedTask;

	[CompilerGenerated]
	private Task m_c = Task.CompletedTask;

	private readonly Action m_A;

	private readonly Action<string> m_A;

	private PdfiumDocument? m_A;

	private global::a.q? m_A;

	private CBoard.Windows.Office.Pdf.SizeF[] m_A = Array.Empty<CBoard.Windows.Office.Pdf.SizeF>();

	private CBoard.Windows.Office.Pdf.SizeF[] m_a = Array.Empty<CBoard.Windows.Office.Pdf.SizeF>();

	private PdfPageEditor? m_A;

	private string? m_B;

	private global::a.r? m_A;

	private CancellationTokenSource m_b = new CancellationTokenSource();

	private readonly DispatcherTimer m_b;

	private double m_B = 1.0;

	private int m_f = 1;

	private string? m_b;

	private bool m_e;

	private bool m_F;

	private int m_G;

	private string? m_C;

	[CompilerGenerated]
	private Task m_D = Task.CompletedTask;

	[CompilerGenerated]
	private Task m_d = Task.CompletedTask;

	[CompilerGenerated]
	private bool m_f;

	[CompilerGenerated]
	private int m_g;

	internal Button d;

	internal TextBlock a;

	internal TextBlock B;

	internal ContentControl A;

	internal StackPanel A;

	internal Button E;

	internal Button e;

	internal ContentControl a;

	internal ToolsBarButton A;

	internal Button F;

	internal Popup A;

	internal RecipientPicker A;

	internal Button f;

	internal Button G;

	internal ContentControl B;

	internal ColumnDefinition A;

	internal Border a;

	internal ScrollViewer A;

	internal Canvas A;

	internal Grid A;

	internal RowDefinition A;

	internal Border B;

	internal TextBox a;

	internal TextBlock b;

	internal StackPanel a;

	internal Button g;

	internal TextBox B;

	internal Button H;

	internal ContentControl b;

	internal Button h;

	internal StackPanel B;

	internal TextBox b;

	internal TextBlock C;

	internal Button I;

	internal Button i;

	internal Button J;

	internal ScrollViewer a;

	internal Canvas a;

	internal Border b;

	internal TextBlock c;

	internal Button j;

	internal Border C;

	internal ToolBar A;

	internal Grid a;

	internal WrapPanel A;

	internal Border c;

	internal TextBlock D;

	internal ScrollViewer B;

	internal PdfOrganizeCanvas A;

	internal Border D;

	internal TextBlock d;

	internal Button K;

	internal ContentControl C;

	private bool m_G;

	internal bool IsDrawing => this.m_A;

	internal PdfDrawTool DrawTool
	{
		get
		{
			return this.m_A;
		}
		set
		{
			d();
			D();
			this.m_A = pdfDrawTool;
			C();
			b();
		}
	}

	private System.Drawing.Color DrawingColor => ColorTranslator.FromHtml(PdfWorkspace.m_A[this.m_A]);

	internal JobStatus? SaveStatus
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = jobStatus;
		}
	}

	internal Action<ExtractPdfOptions, string>? ExtractRequested
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = value;
		}
	}

	internal Func<Task<bool>>? OrganizeAllowed
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = value;
		}
	}

	internal PdfPageEditor? Editor => this.m_A;

	internal string? DocumentPath => this.m_b;

	internal bool HasUnsavedChanges
	{
		get
		{
			PdfPageEditor? pdfPageEditor = this.m_A;
			if ((pdfPageEditor == null || !pdfPageEditor.IsDirty) && !this.m_B)
			{
				return !string.IsNullOrWhiteSpace(this.m_A?.Text);
			}
			return true;
		}
	}

	internal global::a.o PageSelection => this.m_A;

	internal bool IsOrganizing => this.m_a;

	internal int RealizedOrganizePages => this.m_A.Count;

	internal Task Saving
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		private set
		{
			this.m_a = task;
		}
	}

	private int OrganizeColumns => Math.Clamp((int)((this.B.ViewportWidth - 40.0 + 22.0) / 142.0), 1, 6);

	internal global::a.t? Sharing
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = t;
		}
	}

	internal Task InspectingSignatures
	{
		[CompilerGenerated]
		get
		{
			return this.m_b;
		}
		[CompilerGenerated]
		private set
		{
			this.m_b = task;
		}
	}

	internal SignatureReport? Signatures => this.m_A;

	internal int SelectedSignature => this.m_d;

	private double SignatureOverlay
	{
		get
		{
			if (this.C.Visibility != Visibility.Visible || this.A.Width.Value != 0.0 || this.m_d < 0)
			{
				return 0.0;
			}
			return this.C.Width;
		}
	}

	internal Task SearchTask
	{
		[CompilerGenerated]
		get
		{
			return this.m_C;
		}
		[CompilerGenerated]
		private set
		{
			this.m_C = task;
		}
	}

	internal Task SelectionTask
	{
		[CompilerGenerated]
		get
		{
			return this.m_c;
		}
		[CompilerGenerated]
		private set
		{
			this.m_c = task;
		}
	}

	internal int HitCount => this.m_A.Count;

	internal string SelectedText => this.m_A?.Text ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();

	internal Task Loading
	{
		[CompilerGenerated]
		get
		{
			return this.m_D;
		}
		[CompilerGenerated]
		private set
		{
			this.m_D = task;
		}
	}

	internal Task Closing
	{
		[CompilerGenerated]
		get
		{
			return this.m_d;
		}
		[CompilerGenerated]
		private set
		{
			this.m_d = task;
		}
	}

	internal int CurrentPage => this.m_G;

	internal bool HasFirstPage
	{
		get
		{
			if (this.m_A.TryGetValue(0, out A value))
			{
				return value.Image.Source != null;
			}
			return false;
		}
	}

	internal int RealizedPages => this.m_A.Count;

	internal bool RenderedOnDispatcher
	{
		[CompilerGenerated]
		get
		{
			return this.m_f;
		}
		[CompilerGenerated]
		private set
		{
			this.m_f = flag;
		}
	}

	internal int RenderCount
	{
		[CompilerGenerated]
		get
		{
			return this.m_g;
		}
		[CompilerGenerated]
		private set
		{
			this.m_g = num;
		}
	}

	private void A()
	{
		string[] array = new string[8]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abi(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abj(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abK(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abk(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abl()
		};
		PdfDrawTool[] values = Enum.GetValues<PdfDrawTool>();
		for (int i = 0; i < values.Length; i++)
		{
			PdfDrawTool A = values[i];
			System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
			{
				Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abM() + array[(int)A]),
				Width = 18.0,
				Height = 18.0,
				Stretch = Stretch.Uniform,
				StrokeThickness = 2.0,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			path.SetBinding(Shape.StrokeProperty, new Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
			{
				RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(ToggleButton), 1)
			});
			RadioButton radioButton = this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abN(), path, delegate
			{
				DrawTool = A;
			});
			AutomationProperties.SetAutomationId(radioButton, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abn() + A);
			this.m_A.Add(radioButton);
		}
		aA();
		for (int num = 0; num < PdfWorkspace.m_A.Length; num++)
		{
			int A2 = num;
			RadioButton radioButton2 = this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abO(), null, delegate
			{
				d();
				this.m_A = A2;
				b();
			});
			radioButton2.Background = (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(PdfWorkspace.m_A[num]);
			this.m_a.Add(radioButton2);
		}
		aA();
		int[] array2 = new int[3] { 2, 4, 8 };
		foreach (int A3 in array2)
		{
			Border border = new Border
			{
				Width = 16.0,
				Height = A3,
				CornerRadius = new CornerRadius(4.0)
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
			this.m_B.Add(this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abo(), border, delegate
			{
				d();
				this.m_A = A3;
				b();
			}));
		}
		base.PreviewMouseDown += delegate
		{
			TextBox textBox = this.m_A;
			if (textBox != null && !textBox.IsMouseOver)
			{
				d();
			}
		};
	}

	private void a()
	{
		if (this.m_A.Count != 0)
		{
			string[] array = new string[8]
			{
				global::a.A.Tools_Pen,
				global::a.A.Tools_Highlighter,
				global::a.A.Tools_Eraser,
				global::a.A.Tools_Text,
				global::a.A.Tools_Rectangle,
				global::a.A.Tools_Ellipse,
				global::a.A.Tools_Line,
				global::a.A.Tools_Arrow
			};
			string[] array2 = new string[6]
			{
				global::a.A.Tools_Black,
				global::a.A.Tools_Red,
				global::a.A.Tools_Blue,
				global::a.A.Tools_Green,
				global::a.A.Tools_Yellow,
				global::a.A.Tools_Purple
			};
			A(this.A, global::a.A.Tools_DrawingTools);
			for (int i = 0; i < array.Length; i++)
			{
				A(this.m_A[i], array[i]);
			}
			for (int j = 0; j < array2.Length; j++)
			{
				A(this.m_a[j], array2[j]);
			}
			for (int k = 0; k < 3; k++)
			{
				A(this.m_B[k], global::a.A.A(global::a.A.Tools_Thickness, 2 << k));
			}
			this.C.Visibility = ((!this.m_A || this.m_A == null) ? Visibility.Collapsed : Visibility.Visible);
			this.C.Effect = B();
			this.B.Visibility = (this.m_A ? Visibility.Collapsed : Visibility.Visible);
			this.A.Height = new GridLength((!this.m_A) ? 46 : 0);
			this.a.Visibility = ((this.m_A || this.m_a) ? Visibility.Collapsed : Visibility.Visible);
			Grid.SetColumn(this.A, (!this.m_A) ? 1 : 0);
			Grid.SetColumnSpan(this.A, (!this.m_A) ? 1 : 2);
			this.h.Visibility = (this.m_A ? Visibility.Collapsed : ((this.B.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible));
			b();
		}
	}

	private DropShadowEffect B()
	{
		bool flag = ((SolidColorBrush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS())).Color.R < 128;
		return new DropShadowEffect
		{
			BlurRadius = 40.0,
			ShadowDepth = 10.0,
			Direction = 270.0,
			Opacity = (flag ? 0.7 : 0.35),
			Color = (flag ? Colors.Black : System.Windows.Media.Color.FromRgb(11, 28, 49))
		};
	}

	private void b()
	{
		for (int i = 0; i < this.m_A.Count; i++)
		{
			this.m_A[i].IsChecked = i == (int)this.m_A;
		}
		for (int j = 0; j < this.m_a.Count; j++)
		{
			this.m_a[j].IsChecked = j == this.m_A;
		}
		for (int k = 0; k < this.m_B.Count; k++)
		{
			this.m_B[k].IsChecked = (double)(2 << k) == this.m_A;
		}
		foreach (A value in this.m_A.Values)
		{
			value.Root.Cursor = (this.m_A ? ((this.m_A == PdfDrawTool.Text) ? Cursors.IBeam : Cursors.Cross) : Cursors.IBeam);
		}
	}

	private void OnDrawToolbarKey(object sender, KeyEventArgs e)
	{
		Key key = e.Key;
		if ((uint)(key - 21) > 5u)
		{
			return;
		}
		ToggleButton[] array = this.A.Items.OfType<ToggleButton>().ToArray();
		int num = Array.FindIndex(array, (ToggleButton P_0) => P_0.IsKeyboardFocusWithin);
		if (num < 0)
		{
			return;
		}
		int num2;
		if (e.Key == Key.Home)
		{
			num2 = 0;
		}
		else
		{
			int num3;
			if (e.Key == Key.End)
			{
				num3 = array.Length - 1;
			}
			else
			{
				int num4 = num;
				key = e.Key;
				bool flag = (uint)(key - 23) <= 1u;
				num3 = (num4 + ((!flag) ? 1 : (-1)) + array.Length) % array.Length;
			}
			num2 = num3;
		}
		int num5 = num2;
		array[num5].Focus();
		array[num5].IsChecked = true;
		e.Handled = true;
	}

	private void A(int P_0, A P_1)
	{
		R CS_0024_003C_003E8__locals20 = new R();
		CS_0024_003C_003E8__locals20.A = this;
		CS_0024_003C_003E8__locals20.A = P_0;
		if (this.m_A == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals20.A = P_1.Overlay;
		UIElement[] array = (from UIElement uIElement in CS_0024_003C_003E8__locals20.A.Children
			where uIElement != CS_0024_003C_003E8__locals20.A.m_A
			select uIElement).ToArray();
		foreach (UIElement element in array)
		{
			CS_0024_003C_003E8__locals20.A.Children.Remove(element);
		}
		CS_0024_003C_003E8__locals20.A.IsHitTestVisible = true;
		CS_0024_003C_003E8__locals20.A.ClipToBounds = false;
		PageSlot pageSlot = this.m_A.Pages[CS_0024_003C_003E8__locals20.A];
		IEnumerable<PdfMark> enumerable = pageSlot.Marks.Where((PdfMark pdfMark3) => CS_0024_003C_003E8__locals20.A.m_a != CS_0024_003C_003E8__locals20.A || !(CS_0024_003C_003E8__locals20.A.m_a?.Nm == pdfMark3.Nm));
		if (this.m_a == CS_0024_003C_003E8__locals20.A)
		{
			PdfMark pdfMark = this.m_A;
			if ((object)pdfMark != null)
			{
				enumerable = enumerable.Append(pdfMark);
			}
		}
		CS_0024_003C_003E8__locals20.A.Children.Insert(0, new global::a.O(pageSlot, enumerable, this.m_B)
		{
			IsHitTestVisible = false,
			Clip = new RectangleGeometry(new Rect(0.0, 0.0, P_1.Root.Width, P_1.Root.Height))
		});
		if (!this.m_A || this.m_B != CS_0024_003C_003E8__locals20.A)
		{
			return;
		}
		PdfMark pdfMark2 = ((this.m_a == CS_0024_003C_003E8__locals20.A && (object)this.m_a != null) ? this.m_A : pageSlot.Marks.FirstOrDefault((PdfMark pdfMark3) => pdfMark3.Nm == CS_0024_003C_003E8__locals20.A.m_A));
		if ((object)pdfMark2 != null)
		{
			Rect rect = global::a.O.A(pageSlot, pdfMark2, this.m_B);
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
			{
				Width = rect.Width + 12.0,
				Height = rect.Height + 12.0,
				StrokeThickness = 1.5,
				IsHitTestVisible = false
			};
			rectangle.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			CS_0024_003C_003E8__locals20.A(rectangle, rect.Left - 6.0, rect.Top - 6.0);
			System.Windows.Point[] array2 = new System.Windows.Point[4] { rect.TopLeft, rect.TopRight, rect.BottomLeft, rect.BottomRight };
			for (int num = 0; num < array2.Length; num++)
			{
				System.Windows.Point point = array2[num];
				Border border = new Border
				{
					Width = 10.0,
					Height = 10.0,
					CornerRadius = new CornerRadius(3.0),
					Background = System.Windows.Media.Brushes.White,
					BorderThickness = new Thickness(1.5),
					IsHitTestVisible = false
				};
				border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
				CS_0024_003C_003E8__locals20.A(border, point.X + (double)((point.X == rect.Left) ? (-13) : 3), point.Y + (double)((point.Y == rect.Top) ? (-13) : 3));
			}
			Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), c, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
			button.Width = 28.0;
			button.Height = 28.0;
			button.Margin = new Thickness(0.0);
			button.Padding = new Thickness(0.0);
			button.Content = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abP(), 14.0);
			A((DependencyObject)button, global::a.A.Tools_DeleteShape);
			Border border2 = new Border
			{
				Padding = new Thickness(3.0),
				CornerRadius = new CornerRadius(10.0),
				Child = button,
				Effect = B()
			};
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
			CS_0024_003C_003E8__locals20.A(border2, rect.Right - 22.0, rect.Top - 52.0);
		}
	}

	private void C()
	{
		this.m_A = null;
		this.m_B = -1;
		v();
	}

	private void c()
	{
		D();
		string A = this.m_A;
		if (A != null && this.m_B >= 0 && !this.m_B)
		{
			int A2 = this.m_B;
			C();
			this.A((Action)delegate
			{
				this.m_A.RemoveMark(A2, A);
			});
		}
	}

	internal void A(int P_0, System.Windows.Point P_1)
	{
		if (!this.m_A || this.m_A == null || this.m_B || this.m_a >= 0)
		{
			return;
		}
		d();
		Focus();
		this.m_A = P_1;
		this.m_a = P_0;
		this.m_A.Clear();
		this.m_a = (this.m_A = null);
		PageSlot A = this.m_A.Pages[P_0];
		PdfDrawTool pdfDrawTool = this.m_A;
		if ((uint)(pdfDrawTool - 3) <= 4u)
		{
			PdfMark pdfMark = A.Marks.LastOrDefault((PdfMark pdfMark2) => global::a.O.A(A, pdfMark2, P_1, this.m_B));
			this.m_A = pdfMark?.Nm;
			this.m_B = (((object)pdfMark == null) ? (-1) : P_0);
			if ((object)pdfMark != null)
			{
				this.m_a = (this.m_A = pdfMark);
			}
			else if (this.m_A == PdfDrawTool.Text)
			{
				this.m_a = -1;
				a(P_0, P_1);
				return;
			}
		}
		else
		{
			this.m_A = null;
			this.m_B = -1;
		}
		if (this.m_A == PdfDrawTool.Eraser)
		{
			this.m_A.BeginMarkGesture();
		}
		this.m_A[P_0].Root.CaptureMouse();
		this.A(P_0, P_1, false);
	}

	internal void A(int P_0, System.Windows.Point P_1, bool P_2)
	{
		if (this.m_a != P_0 || this.m_A == null)
		{
			return;
		}
		PageSlot pageSlot = this.m_A.Pages[P_0];
		P_1 = new System.Windows.Point(Math.Clamp(P_1.X, 0.0, this.m_A[P_0].Root.Width), Math.Clamp(P_1.Y, 0.0, this.m_A[P_0].Root.Height));
		PdfMark pdfMark = this.m_a;
		if ((object)pdfMark != null)
		{
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF = global::a.N.A(pageSlot, this.m_A, this.m_B);
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF2 = global::a.N.A(pageSlot, P_1, this.m_B);
			this.m_A = global::a.N.A(pdfMark, new CBoard.Windows.Office.Pdf.Annotations.PointF(pointF2.X - pointF.X, pointF2.Y - pointF.Y));
		}
		else if (this.m_A == PdfDrawTool.Eraser)
		{
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF3 = global::a.N.A(pageSlot, P_1, this.m_B);
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF4 = this.m_A.LastOrDefault(pointF3);
			int num = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(Math.Pow(pointF3.X - pointF4.X, 2.0) + Math.Pow(pointF3.Y - pointF4.Y, 2.0)) / (3.0 / this.m_B)));
			for (int i = 1; i <= num; i++)
			{
				this.m_A.RemoveMarksAt(P_0, new CBoard.Windows.Office.Pdf.Annotations.PointF(pointF4.X + (pointF3.X - pointF4.X) * (float)i / (float)num, pointF4.Y + (pointF3.Y - pointF4.Y) * (float)i / (float)num), 4.5 / this.m_B);
			}
			this.m_A.Add(pointF3);
		}
		else
		{
			P_1 = global::a.N.A(this.m_A, this.m_A, P_1, P_2);
			PdfDrawTool pdfDrawTool = this.m_A;
			if ((uint)pdfDrawTool > 1u)
			{
				this.m_A.Clear();
			}
			if (this.m_A.Count == 0)
			{
				this.m_A.Add(global::a.N.A(pageSlot, this.m_A, this.m_B));
			}
			this.m_A.Add(global::a.N.A(pageSlot, P_1, this.m_B));
			this.m_A = global::a.N.A(this.m_A, this.m_A, DrawingColor, this.m_A);
		}
		A(P_0, this.m_A[P_0]);
	}

	internal void a(int P_0, System.Windows.Point P_1, bool P_2 = false)
	{
		if (this.m_a != P_0 || this.m_A == null)
		{
			return;
		}
		this.A(P_0, P_1, P_2);
		PdfMark A = this.m_A;
		PdfMark a = this.m_a;
		this.m_a = -1;
		this.m_A = (this.m_a = null);
		this.m_A[P_0].Root.ReleaseMouseCapture();
		this.A((Action)delegate
		{
			if (this.m_A == PdfDrawTool.Eraser)
			{
				this.m_A.EndMarkGesture();
			}
			else if ((object)A != null && (object)a == null)
			{
				this.m_A.AddMark(P_0, A);
			}
			else if ((object)A != null && a != A)
			{
				this.m_A.ReplaceMark(P_0, A);
			}
		});
		v();
	}

	private void D()
	{
		int num = this.m_a;
		this.m_a = -1;
		this.m_A = (this.m_a = null);
		this.m_A.Clear();
		if (num >= 0 && this.m_A == PdfDrawTool.Eraser)
		{
			this.m_A?.EndMarkGesture(cancel: true);
		}
		if (this.m_A.TryGetValue(num, out A value))
		{
			value.Root.ReleaseMouseCapture();
		}
	}

	private void a(int P_0, System.Windows.Point P_1)
	{
		this.m_b = P_0;
		this.m_a = P_1;
		this.m_A = DrawingColor;
		this.m_A = new global::a.n
		{
			MinWidth = 32.0,
			FontFamily = global::a.O.A,
			FontSize = 15.0 * this.m_B,
			Foreground = global::a.O.A(this.m_A),
			RenderTransform = new RotateTransform(this.m_A.Pages[P_0].OriginalRotation + this.m_A.Pages[P_0].Rotation)
		};
		this.m_A.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abp());
		A(this.m_A, global::a.A.Tools_Text);
		Canvas.SetLeft(this.m_A, P_1.X);
		Canvas.SetTop(this.m_A, P_1.Y);
		this.m_A[P_0].Overlay.Children.Add(this.m_A);
		this.m_A.Focus();
	}

	internal void d()
	{
		TextBox textBox = this.m_A;
		if (textBox == null || this.m_A == null)
		{
			return;
		}
		int A = this.m_b;
		this.m_A = null;
		this.m_b = -1;
		textBox.UpdateLayout();
		System.Windows.Point point = this.m_a + (Vector)textBox.RenderTransform.Transform(new System.Windows.Point(8.0, 4.0));
		System.Windows.Point point2 = this.m_a + (Vector)textBox.RenderTransform.Transform(new System.Windows.Point(Math.Max(9.0, textBox.ActualWidth - 8.0), Math.Max(5.0, textBox.ActualHeight - 4.0)));
		RectF rectF = global::a.N.A(new CBoard.Windows.Office.Pdf.Annotations.PointF[2]
		{
			global::a.N.A(this.m_A.Pages[A], point, this.m_B),
			global::a.N.A(this.m_A.Pages[A], point2, this.m_B)
		});
		if (textBox.Parent is Canvas canvas)
		{
			canvas.Children.Remove(textBox);
		}
		TextMark A2 = global::a.N.A(rectF, textBox.Text, this.m_A);
		if ((object)A2 != null)
		{
			this.A((Action)delegate
			{
				this.m_A.AddMark(A, A2);
			});
		}
	}

	private bool A(KeyEventArgs P_0)
	{
		if (!this.m_A)
		{
			return false;
		}
		if (P_0.Key == Key.Escape)
		{
			d();
			D();
			C();
			Focus();
			return true;
		}
		if (P_0.Key == Key.Delete && !(Keyboard.FocusedElement is TextBox))
		{
			c();
			return true;
		}
		return false;
	}

	private void E()
	{
		D();
		if (this.m_A?.Parent is Canvas canvas)
		{
			canvas.Children.Remove(this.m_A);
		}
		this.m_A = null;
		this.m_b = -1;
		this.m_A = null;
		this.m_B = -1;
	}

	internal void e()
	{
		this.m_A?.Cancel();
	}

	private async Task<bool> F()
	{
		PdfPageEditor? pdfPageEditor = this.m_A;
		Func<Task<bool>> organizeAllowed = default(Func<Task<bool>>);
		int num;
		if (pdfPageEditor != null && pdfPageEditor.PagesChanged)
		{
			organizeAllowed = OrganizeAllowed;
			num = ((organizeAllowed == null) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		if (!flag)
		{
			flag = await organizeAllowed();
		}
		return flag;
	}

	internal void f()
	{
		bool limited = global::b.Z.Limited;
		if (this.A.Content is Border { Child: Grid child } && child.Children.OfType<StackPanel>().FirstOrDefault()?.Children[1] is RadioButton radioButton)
		{
			string tools_OrganizeMode = global::a.A.Tools_OrganizeMode;
			radioButton.Content = ((!limited) ? ((object)tools_OrganizeMode) : ((object)new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Children = 
				{
					(UIElement)new TextBlock
					{
						Text = tools_OrganizeMode,
						VerticalAlignment = VerticalAlignment.Center
					},
					(UIElement)new PremiumBadge
					{
						Width = 13.0,
						Height = 12.0,
						Still = true,
						Margin = new Thickness(5.0, -2.0, 0.0, 0.0),
						VerticalAlignment = VerticalAlignment.Center
					}
				}
			}));
			AutomationProperties.SetName(radioButton, (!limited) ? tools_OrganizeMode : (global::b.Z.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ()) ? global::a.A.A(global::a.A.Tools_PremiumUsedName, tools_OrganizeMode, global::b.Z.A(DateTimeOffset.Now)) : (global::b.Z.Offline ? global::a.A.A(global::a.A.Tools_PremiumOfflineName, tools_OrganizeMode) : global::a.A.A(global::a.A.Tools_PremiumLeft, tools_OrganizeMode))));
		}
		this.D.Text = global::a.A.Tools_OrganizeFree;
		this.c.Visibility = ((!limited || global::b.Z.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ()) || global::b.Z.Offline) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void G()
	{
		this.A.SelectedTiles = () => this.m_A.Pages.Select(B).ToArray();
		this.m_A = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(6L)
		};
		this.m_A.Tick += delegate
		{
			i();
		};
		this.m_A = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		this.m_A.Margin = new Thickness(0.0, 0.0, 8.0, 6.0);
		this.A.Children.Add(this.m_A);
		this.m_A = a(delegate
		{
			A(delegate(int[] P_0)
			{
				this.m_A.Rotate(P_0, -90);
			});
		});
		this.m_a = a(delegate
		{
			A(delegate(int[] P_0)
			{
				this.m_A.Rotate(P_0, 90);
			});
		});
		this.m_B = a(I);
		this.m_b = a(J);
		this.m_C = a(delegate
		{
			A((Action)delegate
			{
				this.m_A.InsertBlank(this.m_A.Pages.LastOrDefault(-1) + 1);
			});
		});
		this.E.Content = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abq(), 18.0, 2.0);
		this.e.Content = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abR(), 18.0, 2.0);
	}

	private async Task g()
	{
		this.m_D = true;
		CancellationToken token = this.m_b.Token;
		string a = this.m_b;
		string A = this.m_B;
		PdfiumDocument A2 = this.m_A;
		PdfPageEditor pdfPageEditor = null;
		try
		{
			pdfPageEditor = await Task.Run(delegate
			{
				A2.TrimCache(A);
				GC.Collect(2, GCCollectionMode.Forced, blocking: true);
				return PdfPageEditor.Open(a, A);
			}, token);
			token.ThrowIfCancellationRequested();
			this.m_A = pdfPageEditor;
			pdfPageEditor = null;
			this.m_A.Changed += OnEditorChanged;
			X();
			this.m_A = Array.Empty<(string, int, int)>();
			OnEditorChanged(this.m_A, EventArgs.Empty);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			if (!token.IsCancellationRequested)
			{
				this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr());
				this.A(ex2);
			}
		}
		finally
		{
			pdfPageEditor?.Dispose();
			this.m_D = false;
		}
		if (!token.IsCancellationRequested && this.m_A != null)
		{
			this.A(this.m_a);
		}
	}

	internal void A(string P_0)
	{
		this.m_a = P_0;
		if (P_0 != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr() && this.m_A != null && this.m_A == null)
		{
			if (!this.m_D)
			{
				InlineArray2<Task> buffer = default(InlineArray2<Task>);
				global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 0) = Closing;
				global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 1) = g();
				Closing = Task.WhenAll(global::c.g.A<InlineArray2<Task>, Task>(in buffer, 2));
			}
			return;
		}
		d();
		D();
		C();
		bool flag = P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ();
		l();
		this.m_a = flag;
		this.m_A = P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS();
		Grid grid = this.A;
		Visibility visibility = (this.a.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible));
		grid.Visibility = visibility;
		this.a.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag || this.m_A)
		{
			U();
			Q();
		}
		Y();
		UpdateLayout();
		A((System.Windows.Point?)null, (double?)null);
		N();
	}

	private void H()
	{
		if (this.m_A != null)
		{
			this.A.Visibility = ((this.m_a && this.m_A != null) ? Visibility.Collapsed : Visibility.Visible);
			this.a.Visibility = ((!this.m_a || this.m_A == null) ? Visibility.Collapsed : Visibility.Visible);
			A((DependencyObject)this.E, global::a.A.Tools_Undo + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abs());
			A((DependencyObject)this.e, global::a.A.Tools_Redo + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abT());
			A((DependencyObject)this.G, global::a.A.Tools_Save + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abt());
			A((DependencyObject)this.f, global::a.A.Tools_SaveAs + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abU());
			A(this.B, global::a.A.Tools_Pages);
			A(this.A, global::a.A.Tools_Pages);
			A(this.m_A, global::a.A.Tools_RotateLeft, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBk());
			A(this.m_a, global::a.A.Tools_RotateRight, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBL());
			A(this.m_B, global::a.A.Tools_DeletePages, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abP());
			A(this.m_b, global::a.A.Tools_ExtractPages, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abu());
			A(this.m_C, global::a.A.Tools_InsertBlank, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abV());
			A(this.K, global::a.A.Tools_Undo);
			if (this.m_C > 0)
			{
				this.d.Text = global::a.A.A(global::a.A.Tools_PagesDeleted, this.m_C);
			}
			h();
		}
	}

	private static Border A(string P_0, double P_1 = 15.0, double P_2 = 2.2)
	{
		Border border = global::a.Z.A(P_0, P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), P_1, P_2);
		border.Background = System.Windows.Media.Brushes.Transparent;
		border.Margin = new Thickness(0.0);
		return border;
	}

	private void h()
	{
		if (this.m_A == null)
		{
			return;
		}
		int num = this.m_A.Pages.Length;
		foreach (KeyValuePair<int, global::a.p> item in this.m_A)
		{
			item.Deconstruct(out var key, out var value);
			int num2 = key;
			global::a.p obj = value;
			obj.IsChecked = this.m_A.A(num2);
			A(obj, global::a.A.A(global::a.A.Tools_PageName, num2 + 1, this.m_A.Length) + (this.m_A.A(num2) ? global::a.A.Tools_Selected : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()));
		}
		this.m_A.Text = ((num == 0) ? global::a.A.Tools_OrganizeHelp : global::a.A.A(global::a.A.Tools_PagesSelected, num));
		TextBlock textBlock = this.m_A;
		double actualWidth = this.a.ActualWidth;
		textBlock.Width = ((actualWidth > 0.0 && actualWidth < 1000.0) ? Math.Max(1.0, this.a.ActualWidth - 48.0) : double.NaN);
		TextBlock textBlock2 = this.m_A;
		actualWidth = this.a.ActualWidth;
		textBlock2.MaxWidth = ((actualWidth > 0.0 && actualWidth < 1000.0) ? double.PositiveInfinity : 300.0);
		Button button = this.m_A;
		Button button2 = this.m_a;
		bool flag = (this.m_b.IsEnabled = num > 0 && !this.m_B);
		bool isEnabled = (button2.IsEnabled = flag);
		button.IsEnabled = isEnabled;
		this.m_B.IsEnabled = num > 0 && num < this.m_A.Length && !this.m_B;
		this.m_B.ToolTip = ((num == this.m_A.Length) ? global::a.A.Tools_KeepPage : (global::a.A.Tools_DeletePages + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abv()));
		this.m_C.IsEnabled = this.m_A != null && !this.m_B;
		Button button3 = this.E;
		PdfPageEditor? pdfPageEditor = this.m_A;
		button3.IsEnabled = pdfPageEditor != null && pdfPageEditor.CanUndo && !this.m_B;
		Button button4 = this.e;
		PdfPageEditor? pdfPageEditor2 = this.m_A;
		button4.IsEnabled = pdfPageEditor2 != null && pdfPageEditor2.CanRedo && !this.m_B;
		Button button5 = this.G;
		Button button6 = this.f;
		PdfPageEditor? pdfPageEditor3 = this.m_A;
		isEnabled = (button6.IsEnabled = pdfPageEditor3 != null && pdfPageEditor3.IsDirty && !this.m_B);
		button5.IsEnabled = isEnabled;
		P();
		x();
	}

	private void OnEditorChanged(object? sender, EventArgs e)
	{
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				OnEditorChanged(sender, e);
			});
		}
		else
		{
			if (sender != this.m_A || this.m_B)
			{
				return;
			}
			if (((ReadOnlySpan<CBoard.Windows.Office.Pdf.SizeF>)this.m_A.Pages.Select((PageSlot P_0) => global::a.P.A(P_0, this.m_a)).ToArray()).SequenceEqual((ReadOnlySpan<CBoard.Windows.Office.Pdf.SizeF>)this.m_A) && this.m_A.Pages.Select((PageSlot P_0) => (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation)).SequenceEqual(this.m_A))
			{
				h();
				v();
				n();
				return;
			}
			this.m_A = this.m_A.Pages.Select((PageSlot P_0) => (Source: P_0.Source, SourceIndex: P_0.SourceIndex, Rotation: P_0.Rotation)).ToArray();
			bool isKeyboardFocusWithin = this.A.IsKeyboardFocusWithin;
			w();
			i();
			foreach (CancellationTokenSource value in this.m_A.Values)
			{
				value.Cancel();
			}
			this.m_A.Clear();
			this.a.Children.Clear();
			this.A.Children.Clear();
			this.m_A.Clear();
			this.m_a.Clear();
			foreach (var value2 in this.m_A.Values)
			{
				this.A.Children.Remove(value2.Button);
			}
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A = this.m_A.Pages.Select((PageSlot P_0) => global::a.P.A(P_0, this.m_a)).ToArray();
			this.m_A.B(this.m_A.Length);
			this.m_G = Math.Min(this.m_G, this.m_A.Length - 1);
			this.A.Height = (double)this.m_A.Length * 154.0 + 24.0;
			this.m_A = null;
			Y();
			A((System.Windows.Point?)null, (double?)null);
			N();
			if (isKeyboardFocusWithin)
			{
				Focus();
			}
		}
	}

	private void A(Action P_0)
	{
		if (this.m_A == null || this.m_B)
		{
			return;
		}
		try
		{
			P_0();
			h();
			N();
		}
		catch (Exception ex)
		{
			A(ex);
		}
	}

	private void A(Action<int[]> P_0)
	{
		int[] A = this.m_A.Pages;
		if (A != null && A.Length > 0)
		{
			this.A((Action)delegate
			{
				P_0(A);
			});
		}
	}

	internal void A(int P_0)
	{
		if (this.m_A != null && this.m_A.Pages.Length != 0 && !this.m_B)
		{
			int[] A = this.m_A.Pages;
			this.A((Action)delegate
			{
				this.m_A.Move(A, P_0);
				this.m_A.A(A);
				this.m_A.b(P_0);
			});
		}
	}

	internal void I()
	{
		int A = this.m_A.Pages.Length;
		if (this.m_A != null && A != 0 && A != this.m_A.Length && !this.m_B)
		{
			this.A((Action)delegate
			{
				this.m_A.Delete(this.m_A.Pages);
				this.m_A.A();
				this.m_C = A;
				this.d.Text = global::a.A.A(global::a.A.Tools_PagesDeleted, A);
				this.K.Visibility = Visibility.Visible;
				this.D.Visibility = Visibility.Visible;
				UIElementAutomationPeer.CreatePeerForElement(this.d)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
				this.m_A.Start();
			});
		}
	}

	private void OnUndo(object sender, RoutedEventArgs e)
	{
		d();
		D();
		A((Action)delegate
		{
			this.m_A.Undo();
		});
	}

	private void OnRedo(object sender, RoutedEventArgs e)
	{
		d();
		D();
		A((Action)delegate
		{
			this.m_A.Redo();
		});
	}

	private void OnSnackUndo(object sender, RoutedEventArgs e)
	{
		A((Action)delegate
		{
			this.m_A.Undo();
		});
		Focus();
	}

	private void i()
	{
		this.m_A.Stop();
		this.m_C = 0;
		this.D.Visibility = Visibility.Collapsed;
	}

	private void A(Exception P_0)
	{
		OfficeTelemetry.Failure(this.m_B ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abW() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), OfficeErrors.Classify(P_0));
		this.m_C = 0;
		this.d.Text = ((P_0 is OfficeException && P_0.Message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abw()) ? global::a.A.Tools_PdfSizeLimit : global::a.V.A(OfficeErrors.Classify(P_0)));
		this.K.Visibility = Visibility.Collapsed;
		this.D.Visibility = Visibility.Visible;
		this.m_A.Stop();
		this.m_A.Start();
	}

	private void J()
	{
		if (this.m_A != null && this.m_b != null && this.m_A.Pages.Length != 0 && !this.m_B)
		{
			SaveFileDialog saveFileDialog = B(global::a.P.A(this.m_b, this.m_A.Pages));
			if (saveFileDialog.ShowDialog(Window.GetWindow(this)) == true)
			{
				a(saveFileDialog.FileName);
			}
		}
	}

	internal void a(string P_0)
	{
		if (this.m_A != null && this.m_A.Pages.Length != 0 && !this.m_B)
		{
			ExtractRequested?.Invoke(new ExtractPdfOptions
			{
				StagedEditor = this.m_A.Snapshot(),
				Pages = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG(), this.m_A.Pages.Select((int num) => num + 1)),
				OutputName = System.IO.Path.GetFileName(P_0)
			}, P_0);
		}
	}

	private SaveFileDialog B(string P_0)
	{
		return new SaveFileDialog
		{
			Filter = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abX(),
			DefaultExt = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(),
			AddExtension = true,
			InitialDirectory = System.IO.Path.GetDirectoryName(this.m_b),
			FileName = P_0,
			Title = global::a.A.Tools_SaveAs,
			OverwritePrompt = false
		};
	}

	private void OnSave(object sender, RoutedEventArgs e)
	{
		Saving = K();
	}

	private void OnSaveAs(object sender, RoutedEventArgs e)
	{
		Saving = k();
	}

	internal async Task<bool> j()
	{
		d();
		D();
		while (this.m_B && !this.m_b)
		{
			await Task.Delay(100);
		}
		if (this.m_b)
		{
			return false;
		}
		PdfLeaveDialog pdfLeaveDialog = global::a.P.A(this.m_A?.IsDirty ?? false, this.m_A?.HasDigitalSignatures ?? false);
		if (pdfLeaveDialog == PdfLeaveDialog.None)
		{
			return true;
		}
		this.m_b = true;
		try
		{
			PdfChangesDialog pdfChangesDialog = new PdfChangesDialog(Window.GetWindow(this), this.m_b, pdfLeaveDialog);
			pdfChangesDialog.ShowDialog();
			bool flag = pdfChangesDialog.Choice == PdfChangesChoice.Discard;
			if (!flag)
			{
				bool flag2 = pdfChangesDialog.Choice == PdfChangesChoice.SaveAs;
				if (flag2)
				{
					flag2 = await k();
				}
				flag = flag2;
			}
			return flag;
		}
		finally
		{
			this.m_b = false;
		}
	}

	private async Task<bool> K()
	{
		d();
		D();
		PdfPageEditor? pdfPageEditor = this.m_A;
		bool flag = pdfPageEditor == null || !pdfPageEditor.IsDirty || this.m_B;
		if (!flag)
		{
			flag = !(await F());
		}
		if (flag)
		{
			return false;
		}
		PdfLeaveDialog kind = global::a.P.A(true, this.m_A.HasDigitalSignatures, true);
		PdfChangesDialog pdfChangesDialog = new PdfChangesDialog(Window.GetWindow(this), this.m_b, kind);
		pdfChangesDialog.ShowDialog();
		return pdfChangesDialog.Choice switch
		{
			PdfChangesChoice.SaveAs => await k(), 
			PdfChangesChoice.Discard => await A(this.m_b, true), 
			_ => false, 
		};
	}

	private async Task<bool> k()
	{
		d();
		D();
		bool flag = this.m_A == null || this.m_B;
		if (!flag)
		{
			flag = !(await F());
		}
		if (flag)
		{
			return false;
		}
		SaveFileDialog saveFileDialog = B(System.IO.Path.GetFileNameWithoutExtension(this.m_b) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqE());
		flag = saveFileDialog.ShowDialog(Window.GetWindow(this)) == true;
		if (flag)
		{
			flag = await A(saveFileDialog.FileName, false);
		}
		return flag;
	}

	internal async Task<bool> A(string P_0, bool P_1 = false)
	{
		d();
		D();
		PdfPageEditor A = this.m_A;
		if (A == null || this.m_B)
		{
			return false;
		}
		bool pagesChanged = A.PagesChanged;
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.m_b.Token);
		this.m_A = cancellationTokenSource;
		SaveStatus = JobStatus.Running;
		this.m_B = true;
		Grid grid = this.a;
		bool isEnabled = (this.A.IsEnabled = false);
		grid.IsEnabled = isEnabled;
		h();
		Focus();
		try
		{
			CancellationToken A2 = cancellationTokenSource.Token;
			string a = this.m_b;
			PdfiumDocument A3 = this.m_A;
			string B = this.m_B;
			this.m_A = Task.Run(async delegate
			{
				A2.ThrowIfCancellationRequested();
				if (new FileInfo(a).Length >= 67108864)
				{
					A3.TrimCache(B);
					GC.Collect(2, GCCollectionMode.Forced, blocking: true);
				}
				if (P_1)
				{
					await A.SaveAsync(A2);
				}
				else
				{
					await A.SaveAsAsync(P_0, A2);
				}
			}, A2);
			await this.m_A;
			SaveStatus = JobStatus.Done;
			this.m_B = false;
			if (pagesChanged)
			{
				global::b.Z.b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ());
			}
			if (new FileInfo(P_0).Length >= 67108864)
			{
				await Task.Run(delegate
				{
					GC.Collect(2, GCCollectionMode.Forced, blocking: true);
				});
			}
			await b(P_0);
			return true;
		}
		catch (Exception ex)
		{
			SaveStatus = ((OfficeErrors.Classify(ex) == OfficeErrorKind.Cancelled) ? JobStatus.Cancelled : JobStatus.Failed);
			this.A(ex);
			return false;
		}
		finally
		{
			this.m_A = null;
			this.m_B = false;
			Grid grid2 = this.a;
			isEnabled = (this.A.IsEnabled = true);
			grid2.IsEnabled = isEnabled;
			h();
		}
	}

	private async Task b(string P_0)
	{
		bool flag = this.m_b;
		this.m_b = false;
		try
		{
			await a(P_0, this.m_B);
		}
		finally
		{
			this.m_b = flag;
		}
	}

	private Rect a(int P_0)
	{
		int organizeColumns = OrganizeColumns;
		double num = Math.Max(20.0, (this.B.ViewportWidth - (double)(organizeColumns * 142 - 22)) / 2.0);
		System.Windows.Size size = global::a.P.A(this.m_A[P_0]);
		return new Rect(num + (double)(P_0 % organizeColumns * 142) + (120.0 - size.Width) / 2.0, 22 + P_0 / organizeColumns * 208, size.Width, size.Height + 26.0);
	}

	private global::a.p B(int P_0)
	{
		if (this.m_A.TryGetValue(P_0, out global::a.p A))
		{
			return A;
		}
		System.Windows.Size size = global::a.P.A(this.m_A[P_0]);
		A = new global::a.p
		{
			Width = size.Width,
			Height = size.Height + 26.0,
			OutlineHeight = size.Height + 10.0,
			Tag = P_0,
			TabIndex = P_0,
			IsChecked = this.m_A.A(P_0),
			SelectionOwner = this.A,
			ChangeSelection = delegate(bool? flag)
			{
				if (!this.m_A.TryGetValue(P_0, out global::a.p value) || value != A)
				{
					throw new ElementNotAvailableException();
				}
				if (this.m_B)
				{
					throw new ElementNotEnabledException();
				}
				if (!flag.HasValue)
				{
					this.m_A.A(new global::A.f<int>(P_0));
				}
				else
				{
					this.m_A.A(flag.Value ? this.m_A.Pages.Append(P_0) : this.m_A.Pages.Where((int num) => num != P_0));
				}
				h();
				N();
			}
		};
		A.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abx());
		A.PreviewMouseLeftButtonDown += delegate(object obj, MouseButtonEventArgs e)
		{
			this.A(P_0, A, e);
		};
		A.Click += delegate
		{
			this.m_A.A(P_0, Keyboard.Modifiers.HasFlag(ModifierKeys.Control), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
			h();
			N();
		};
		A.KeyDown += delegate(object obj, KeyEventArgs e)
		{
			int num;
			switch (e.Key)
			{
			case Key.Left:
				num = P_0 - 1;
				break;
			case Key.Right:
				num = P_0 + 1;
				break;
			case Key.Up:
				num = P_0 - OrganizeColumns;
				break;
			case Key.Down:
				num = P_0 + OrganizeColumns;
				break;
			case Key.Tab:
				if (this.m_A.Count < this.m_A.Length)
				{
					num = P_0 + ((!Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) ? 1 : (-1));
					break;
				}
				goto default;
			default:
				num = -1;
				break;
			}
			int num2 = num;
			if (num2 >= 0 && num2 < this.m_A.Length && (e.Key != Key.Tab || !this.m_A.ContainsKey(num2)))
			{
				Rect rect = a(num2);
				if (rect.Top < this.B.VerticalOffset)
				{
					this.B.ScrollToVerticalOffset(Math.Max(0.0, rect.Top - 22.0));
				}
				else if (rect.Bottom > this.B.VerticalOffset + this.B.ViewportHeight)
				{
					this.B.ScrollToVerticalOffset(rect.Bottom - this.B.ViewportHeight + 22.0);
				}
				UpdateLayout();
				L();
				if (this.m_A.TryGetValue(num2, out (ToggleButton, System.Windows.Controls.Image) value))
				{
					value.Item1.Focus();
				}
				e.Handled = true;
			}
		};
		PdfWorkspace.A(A, global::a.A.A(global::a.A.Tools_PageName, P_0 + 1, this.m_A.Length) + (this.m_A.A(P_0) ? global::a.A.Tools_Selected : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()));
		this.m_A.Add(P_0, A);
		return A;
	}

	private void OnOrganizeScroll(object sender, ScrollChangedEventArgs e)
	{
		N();
	}

	private void OnOrganizeSize(object sender, SizeChangedEventArgs e)
	{
		h();
		N();
	}

	private void L()
	{
		if (this.m_A == null || this.m_A == null || this.B.ViewportHeight <= 0.0)
		{
			return;
		}
		Q();
		int organizeColumns = OrganizeColumns;
		this.A.Height = 44.0 + Math.Ceiling((double)this.m_A.Length / (double)organizeColumns) * 208.0;
		int A = Math.Max(0, (int)((this.B.VerticalOffset - 22.0) / 208.0) * organizeColumns);
		int a = Math.Min(this.m_A.Length - 1, ((int)((this.B.VerticalOffset + this.B.ViewportHeight) / 208.0) + 1) * organizeColumns - 1);
		HashSet<global::a.Q> hashSet = new HashSet<global::a.Q>();
		int[] array = this.m_A.Keys.Where((int P_0) => P_0 < A || P_0 > a).ToArray();
		foreach (int key in array)
		{
			ToggleButton item = this.m_A[key].Button;
			this.A.Children.Remove(item);
			item.Content = null;
			this.m_A.Remove(key);
		}
		for (int num2 = A; num2 <= a; num2++)
		{
			if (!this.m_A.TryGetValue(num2, out (ToggleButton, System.Windows.Controls.Image) value))
			{
				System.Windows.Size size = global::a.P.A(this.m_A[num2]);
				System.Windows.Controls.Image image = new System.Windows.Controls.Image
				{
					Stretch = Stretch.Uniform,
					IsHitTestVisible = false
				};
				Border border = new Border
				{
					Width = size.Width,
					Height = size.Height,
					Child = this.A(image, num2, size.Width, size.Height),
					CornerRadius = new CornerRadius(4.0),
					ClipToBounds = true
				};
				border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abY());
				StackPanel stackPanel = new StackPanel();
				stackPanel.Children.Add(border);
				stackPanel.Children.Add(global::a.Z.A((num2 + 1).ToString(CultureInfo.CurrentCulture), 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
				TextBlock obj = (TextBlock)stackPanel.Children[1];
				obj.HorizontalAlignment = HorizontalAlignment.Center;
				obj.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
				global::a.p p = B(num2);
				p.Content = stackPanel;
				Dictionary<int, (ToggleButton Button, System.Windows.Controls.Image Image)> dictionary = this.m_A;
				int key2 = num2;
				value = (p, image);
				dictionary.Add(key2, value);
				this.A.Children.Add(p);
			}
			Rect rect = this.a(num2);
			Canvas.SetLeft(value.Item1, rect.X);
			Canvas.SetTop(value.Item1, rect.Y);
			value.Item1.IsChecked = this.m_A.A(num2);
			value.Item1.Opacity = ((this.m_C && this.m_A.A(num2)) ? 0.35 : 1.0);
			PdfWorkspace.A(value.Item1, global::a.A.A(global::a.A.Tools_PageName, num2 + 1, this.m_A.Length) + (this.m_A.A(num2) ? global::a.A.Tools_Selected : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()));
			global::a.Q? q = this.A(num2, 120.0);
			if (q.HasValue)
			{
				global::a.Q valueOrDefault = q.GetValueOrDefault();
				hashSet.Add(valueOrDefault);
				if (value.Item2.Source == null)
				{
					this.A(valueOrDefault);
				}
			}
		}
		this.A(hashSet);
	}

	private void A(int P_0, ToggleButton P_1, MouseButtonEventArgs P_2)
	{
		if (!this.m_B)
		{
			P_1.Focus();
			this.m_c = P_0;
			this.m_A = P_2.GetPosition(this.A);
			this.m_c = !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
			if (!this.m_c)
			{
				this.m_A.A(P_0, Keyboard.Modifiers.HasFlag(ModifierKeys.Control), true);
			}
			this.A.CaptureMouse();
			h();
			N();
			P_2.Handled = true;
		}
	}

	private void OnOrganizeDown(object sender, MouseButtonEventArgs e)
	{
		if (!this.m_B && e.OriginalSource == this.A)
		{
			Focus();
			this.m_c = -1;
			this.m_A = e.GetPosition(this.A);
			this.m_A = this.m_A.Pages;
			this.m_A.A(Array.Empty<int>(), this.m_A);
			this.A.CaptureMouse();
			h();
			N();
			e.Handled = true;
		}
	}

	private void OnOrganizeMove(object sender, MouseEventArgs e)
	{
		System.Windows.Point? point = this.m_A;
		if (!point.HasValue)
		{
			return;
		}
		System.Windows.Point valueOrDefault = point.GetValueOrDefault();
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		System.Windows.Point A = e.GetPosition(this.A);
		if (!this.m_C && this.m_A == null && Math.Abs(A.X - valueOrDefault.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(A.Y - valueOrDefault.Y) < SystemParameters.MinimumVerticalDragDistance)
		{
			return;
		}
		System.Windows.Point position = e.GetPosition(this.B);
		if (position.Y < 24.0)
		{
			this.B.ScrollToVerticalOffset(this.B.VerticalOffset - 24.0);
		}
		else if (position.Y > this.B.ViewportHeight - 24.0)
		{
			this.B.ScrollToVerticalOffset(this.B.VerticalOffset + 24.0);
		}
		if (this.m_c < 0)
		{
			if (this.m_A == null)
			{
				this.m_A = new System.Windows.Shapes.Rectangle
				{
					StrokeThickness = 1.0,
					Opacity = 0.35,
					IsHitTestVisible = false
				};
				this.m_A.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
				this.m_A.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT());
				this.A.Children.Add(this.m_A);
			}
			Rect rect = new Rect(valueOrDefault, A);
			this.m_A.Width = rect.Width;
			this.m_A.Height = rect.Height;
			Canvas.SetLeft(this.m_A, rect.X);
			Canvas.SetTop(this.m_A, rect.Y);
			this.m_A.A(rect, Enumerable.Range(0, this.m_A.Length).Select(a).ToArray(), this.m_A);
		}
		else
		{
			if (!this.m_C && !this.m_A.A(this.m_c))
			{
				this.m_a = this.m_A.Pages;
				this.m_A.A(new global::A.f<int>(this.m_c));
			}
			this.m_C = true;
			this.m_D = Enumerable.Range(0, this.m_A.Length).FirstOrDefault(delegate(int P_0)
			{
				Rect rect2 = a(P_0);
				return A.Y < rect2.Bottom && (A.Y < rect2.Top || A.X < rect2.X + rect2.Width / 2.0);
			}, this.m_A.Length);
			this.A(A, this.m_D);
		}
		h();
		N();
		e.Handled = true;
	}

	internal void A(System.Windows.Point P_0, int P_1)
	{
		if (this.m_A.Pages.Length == 0)
		{
			return;
		}
		this.m_C = true;
		this.m_D = P_1;
		foreach (KeyValuePair<int, (ToggleButton, System.Windows.Controls.Image)> item in this.m_A)
		{
			item.Deconstruct(out var key, out var value);
			int num = key;
			value.Item1.Opacity = (this.m_A.A(num) ? 0.35 : 1.0);
		}
		if (this.m_a == null)
		{
			this.m_a = new System.Windows.Shapes.Rectangle
			{
				Width = 3.0,
				RadiusX = 1.5,
				RadiusY = 1.5,
				IsHitTestVisible = false
			};
			this.m_a.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			this.A.Children.Add(this.m_a);
		}
		Rect rect = a(Math.Min(P_1, this.m_A.Length - 1));
		this.m_a.Height = rect.Height - 26.0 + 10.0;
		Canvas.SetLeft(this.m_a, (P_1 == this.m_A.Length) ? (rect.Right + 11.0) : (rect.Left - 11.0));
		Canvas.SetTop(this.m_a, rect.Top - 5.0);
		if (this.m_A == null)
		{
			System.Windows.Size size = global::a.P.A(this.m_A[this.m_A.Pages.First()]);
			System.Windows.Controls.Image image = new System.Windows.Controls.Image
			{
				Width = size.Width,
				Height = size.Height,
				Stretch = Stretch.Uniform
			};
			(ToggleButton, System.Windows.Controls.Image) valueOrDefault = this.m_A.GetValueOrDefault(this.m_A.Pages.FirstOrDefault());
			image.Source = valueOrDefault.Item2?.Source;
			image.LayoutTransform = valueOrDefault.Item2?.LayoutTransform;
			Grid grid = new Grid();
			grid.Children.Add(image);
			Border border = new Border
			{
				CornerRadius = new CornerRadius(12.0),
				Padding = new Thickness(8.0, 3.0, 8.0, 3.0),
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Bottom
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			border.Child = new TextBlock
			{
				Text = this.m_A.Pages.Length.ToString(CultureInfo.CurrentCulture),
				Foreground = System.Windows.Media.Brushes.White,
				FontWeight = FontWeights.Bold
			};
			grid.Children.Add(border);
			this.m_A = new Border
			{
				Child = grid,
				Width = size.Width,
				Height = size.Height,
				IsHitTestVisible = false,
				RenderTransform = new RotateTransform(2.0),
				Effect = new DropShadowEffect
				{
					BlurRadius = 22.0,
					ShadowDepth = 12.0,
					Opacity = 0.35
				}
			};
			this.m_A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abY());
			A(this.m_A, global::a.A.A(global::a.A.Tools_DragPages, this.m_A.Pages.Length));
			Panel.SetZIndex(this.m_A, 4);
			this.A.Children.Add(this.m_A);
		}
		Canvas.SetLeft(this.m_A, P_0.X + 12.0);
		Canvas.SetTop(this.m_A, P_0.Y - 30.0);
	}

	private void OnOrganizeUp(object sender, MouseButtonEventArgs e)
	{
		System.Windows.Point? point = this.m_A;
		if (point.HasValue)
		{
			int num = (this.m_C ? this.m_D : (-1));
			int[]? array = this.m_a;
			int num2 = this.m_c;
			int[] array2 = array;
			this.m_a = null;
			if (!this.m_C && this.m_c && this.m_c >= 0)
			{
				this.m_A.A(this.m_c, false, false);
			}
			else if (this.m_c < 0 && this.m_A == null)
			{
				this.m_A.A();
			}
			l();
			if (num >= 0)
			{
				A(num);
			}
			if (array2 != null)
			{
				this.m_A.A((num >= 0) ? ((IEnumerable<int>)global::a.o.A(array2, num2, num, this.m_A.Length)) : ((IEnumerable<int>)array2));
			}
			h();
			N();
			e.Handled = true;
		}
	}

	private void OnOrganizeCaptureLost(object sender, MouseEventArgs e)
	{
		System.Windows.Point? point = this.m_A;
		if (point.HasValue)
		{
			l();
			h();
			N();
		}
	}

	internal void l()
	{
		this.m_A = null;
		this.m_c = (this.m_D = -1);
		this.m_C = (this.m_c = false);
		int[] array = this.m_a;
		if (array != null)
		{
			this.m_A.A(array);
		}
		this.m_a = null;
		this.A.ReleaseMouseCapture();
		if (this.m_A != null)
		{
			this.A.Children.Remove(this.m_A);
		}
		if (this.m_a != null)
		{
			this.A.Children.Remove(this.m_a);
		}
		if (this.m_A != null)
		{
			this.A.Children.Remove(this.m_A);
		}
		this.m_A = (this.m_a = null);
		this.m_A = null;
		foreach (var value in this.m_A.Values)
		{
			value.Button.Opacity = 1.0;
		}
	}

	private void M()
	{
		l();
		i();
		this.m_A.A();
		this.m_A.Clear();
		this.m_A.Clear();
		this.A.Children.Clear();
		this.A.Height = 0.0;
		h();
	}

	internal void m()
	{
		z();
	}

	private bool a(KeyEventArgs P_0)
	{
		bool flag = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
		if (flag && P_0.Key == Key.S)
		{
			Saving = (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? k() : K());
			return true;
		}
		if (Keyboard.FocusedElement is TextBox)
		{
			return false;
		}
		if (flag && P_0.Key == Key.Z)
		{
			D();
			A((Action)delegate
			{
				this.m_A.Undo();
			});
			return true;
		}
		if (flag && P_0.Key == Key.Y)
		{
			D();
			A((Action)delegate
			{
				this.m_A.Redo();
			});
			return true;
		}
		if (!this.m_a)
		{
			return false;
		}
		if (flag && P_0.Key == Key.A)
		{
			this.m_A.a(this.m_A.Length);
			h();
			N();
			return true;
		}
		if (P_0.Key == Key.Delete)
		{
			I();
			return true;
		}
		if (P_0.Key == Key.Escape)
		{
			l();
			this.m_A.A();
			h();
			N();
			return true;
		}
		Key key = ((P_0.Key == Key.System) ? P_0.SystemKey : P_0.Key);
		bool flag2 = Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);
		if (flag2)
		{
			bool flag3 = ((key == Key.Left || key == Key.Right) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			int num = this.m_A.A((key != Key.Left) ? 1 : (-1), this.m_A.Length);
			if (num >= 0)
			{
				A(num);
			}
			return true;
		}
		return false;
	}

	private void N()
	{
		if (this.m_a)
		{
			L();
		}
		else
		{
			if (this.m_A == null || this.m_A == null || !base.IsVisible || this.a.ViewportHeight <= 0.0)
			{
				return;
			}
			(int First, int Last) A = this.m_A.A(this.a.VerticalOffset, this.a.ViewportHeight);
			HashSet<global::a.Q> hashSet = new HashSet<global::a.Q>();
			int[] array = this.m_A.Keys.Where((int P_0) => (P_0 < A.First || P_0 > A.Last) && P_0 != this.m_a && P_0 != this.m_b).ToArray();
			foreach (int key in array)
			{
				this.a.Children.Remove(this.m_A[key].Root);
				this.m_A[key].Image.Source = null;
				this.m_A.Remove(key);
			}
			DpiScale dpi = VisualTreeHelper.GetDpi(this);
			for (int num2 = A.First; num2 <= A.Last; num2++)
			{
				if (!this.m_A.TryGetValue(num2, out A value))
				{
					int A2 = num2;
					System.Windows.Controls.Image image = new System.Windows.Controls.Image
					{
						Stretch = Stretch.Fill,
						IsHitTestVisible = false
					};
					Canvas canvas = new Canvas
					{
						IsHitTestVisible = false,
						ClipToBounds = true
					};
					Grid grid = new Grid();
					grid.Children.Add(image);
					grid.Children.Add(canvas);
					Border A3 = new Border
					{
						Child = grid,
						Cursor = ((this.m_A && this.m_A != PdfDrawTool.Text) ? Cursors.Cross : Cursors.IBeam)
					};
					A3.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abY());
					A3.MouseLeftButtonDown += delegate(object P_0, MouseButtonEventArgs P_1)
					{
						if (this.m_A)
						{
							this.A(A2, P_1.GetPosition(A3));
							P_1.Handled = true;
						}
						else
						{
							int num4 = B(A2, P_1.GetPosition(A3));
							if (num4 >= 0)
							{
								this.A(num4, true);
								P_1.Handled = true;
							}
							else
							{
								this.A(A2, A3, P_1);
							}
						}
					};
					A3.MouseMove += delegate(object P_0, MouseEventArgs P_1)
					{
						if (this.m_A)
						{
							this.A(A2, P_1.GetPosition(A3), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
						}
						else
						{
							if (!A3.IsMouseCaptured)
							{
								A3.Cursor = ((B(A2, P_1.GetPosition(A3)) >= 0) ? Cursors.Hand : Cursors.IBeam);
							}
							this.A(A2, A3, P_1);
						}
					};
					A3.MouseLeftButtonUp += delegate(object P_0, MouseButtonEventArgs P_1)
					{
						if (this.m_A)
						{
							this.a(A2, P_1.GetPosition(A3), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
							P_1.Handled = true;
						}
						else
						{
							this.a(A2, A3, P_1);
						}
					};
					A3.LostMouseCapture += delegate
					{
						if (this.m_a == A2)
						{
							D();
							v();
						}
					};
					value = new A(A3, image, canvas);
					this.m_A.Add(num2, value);
					this.a.Children.Add(A3);
				}
				Rect rect = this.m_A[num2];
				Canvas.SetLeft(value.Root, rect.X);
				Canvas.SetTop(value.Root, rect.Y);
				value.Root.Width = rect.Width;
				value.Root.Height = rect.Height;
				PdfWorkspace.A(value.Root, global::a.A.A(global::a.A.Tools_PageName, num2 + 1, this.m_A.Length));
				B(num2, value);
				global::a.Q? q = this.A(num2, 0.0, this.m_B * 96.0 * Math.Max(dpi.DpiScaleX, dpi.DpiScaleY));
				if (!q.HasValue)
				{
					continue;
				}
				global::a.Q valueOrDefault = q.GetValueOrDefault();
				hashSet.Add(valueOrDefault);
				if (!this.m_b.IsEnabled)
				{
					q = value.Key;
					global::a.Q q2 = valueOrDefault;
					if (!q.HasValue || q.GetValueOrDefault() != q2 || value.Image.Source == null)
					{
						value.Key = valueOrDefault;
						this.A(valueOrDefault);
					}
				}
			}
			int A4 = Math.Clamp((int)(this.A.VerticalOffset / 154.0), 0, this.m_A.Length - 1);
			int a = Math.Min(this.m_A.Length - 1, A4 + (int)Math.Ceiling(this.A.ViewportHeight / 154.0) + 1);
			array = this.m_a.Keys.Where((int P_0) => P_0 < A4 || P_0 > a).ToArray();
			foreach (int key2 in array)
			{
				this.A.Children.Remove(this.m_a[key2].Button);
				this.m_a[key2].Image.Source = null;
				this.m_a.Remove(key2);
			}
			for (int num3 = A4; num3 <= a; num3++)
			{
				if (!this.m_a.TryGetValue(num3, out (ToggleButton, System.Windows.Controls.Image) value2))
				{
					int A5 = num3;
					System.Windows.Controls.Image image2 = new System.Windows.Controls.Image
					{
						Width = 86.0,
						Height = 122.0,
						Stretch = Stretch.Uniform
					};
					Border border = new Border
					{
						Child = this.A(image2, num3, 86.0, 122.0),
						Width = 86.0,
						Height = 122.0,
						HorizontalAlignment = HorizontalAlignment.Center
					};
					border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abY());
					StackPanel content = new StackPanel
					{
						Children = 
						{
							(UIElement)border,
							(UIElement)new TextBlock
							{
								Text = (num3 + 1).ToString(CultureInfo.CurrentCulture),
								FontSize = 11.0,
								HorizontalAlignment = HorizontalAlignment.Center,
								Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
							}
						}
					};
					global::a.z z = new global::a.z(delegate
					{
						c(A5);
					})
					{
						Content = content,
						Width = 96.0,
						Height = 144.0,
						Padding = new Thickness(0.0),
						Tag = num3,
						TabIndex = num3
					};
					z.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aby());
					Canvas.SetLeft(z, 9.0);
					Canvas.SetTop(z, 12.0 + (double)num3 * 154.0);
					Dictionary<int, (ToggleButton Button, System.Windows.Controls.Image Image)> dictionary = this.m_a;
					int key3 = num3;
					value2 = (z, image2);
					dictionary.Add(key3, value2);
					this.A.Children.Add(z);
				}
				value2.Item1.IsChecked = num3 == this.m_G;
				this.A(value2.Item2, num3);
				PdfWorkspace.A(value2.Item1, global::a.A.A(global::a.A.Tools_PageName, num3 + 1, this.m_A.Length) + ((num3 == this.m_G) ? global::a.A.Tools_Selected : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()));
				global::a.Q? q = this.A(num3, 86.0);
				if (q.HasValue)
				{
					global::a.Q valueOrDefault2 = q.GetValueOrDefault();
					hashSet.Add(valueOrDefault2);
					if (value2.Item2.Source == null)
					{
						this.A(valueOrDefault2);
					}
				}
			}
			this.A(hashSet);
		}
	}

	private Grid A(System.Windows.Controls.Image P_0, int P_1, double P_2, double P_3)
	{
		Grid result = new Grid
		{
			Width = P_2,
			Height = P_3,
			ClipToBounds = true,
			Children = { (UIElement)P_0 }
		};
		A(P_0, P_1);
		return result;
	}

	private void A(System.Windows.Controls.Image P_0, int P_1)
	{
		if (this.m_A != null && P_0.Parent is Grid grid)
		{
			global::a.O[] array = grid.Children.OfType<global::a.O>().ToArray();
			foreach (global::a.O element in array)
			{
				grid.Children.Remove(element);
			}
			CBoard.Windows.Office.Pdf.SizeF sizeF = this.m_A[P_1];
			double num = Math.Min(grid.Width / (double)sizeF.Width, grid.Height / (double)sizeF.Height);
			global::a.O element2 = new global::a.O(this.m_A.Pages[P_1], this.m_A.Pages[P_1].Marks, num * 72.0 / 96.0)
			{
				Width = (double)sizeF.Width * num,
				Height = (double)sizeF.Height * num,
				IsHitTestVisible = false,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			grid.Children.Add(element2);
		}
	}

	private void n()
	{
		int key;
		(ToggleButton, System.Windows.Controls.Image) value;
		foreach (KeyValuePair<int, (ToggleButton, System.Windows.Controls.Image)> item in this.m_a)
		{
			item.Deconstruct(out key, out value);
			int num = key;
			(ToggleButton, System.Windows.Controls.Image) tuple = value;
			A(tuple.Item2, num);
		}
		foreach (KeyValuePair<int, (ToggleButton, System.Windows.Controls.Image)> item2 in this.m_A)
		{
			item2.Deconstruct(out key, out value);
			int num2 = key;
			(ToggleButton, System.Windows.Controls.Image) tuple2 = value;
			A(tuple2.Item2, num2);
		}
	}

	private void A(HashSet<global::a.Q> P_0)
	{
		KeyValuePair<global::a.Q, CancellationTokenSource>[] array = this.m_A.Where<KeyValuePair<global::a.Q, CancellationTokenSource>>((KeyValuePair<global::a.Q, CancellationTokenSource> keyValuePair2) => !P_0.Contains(keyValuePair2.Key)).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			KeyValuePair<global::a.Q, CancellationTokenSource> keyValuePair = array[num];
			keyValuePair.Value.Cancel();
			this.m_A.Remove(keyValuePair.Key);
		}
	}

	private global::a.Q? A(int P_0, double P_1 = 0.0, double P_2 = 0.0)
	{
		if (P_0 < 0 || P_0 >= this.m_A.Length)
		{
			return null;
		}
		PageSlot pageSlot = this.m_A?.Pages[P_0] ?? new PageSlot(this.m_b, P_0, 0, this.m_a[P_0]);
		if (pageSlot.Source == null)
		{
			return null;
		}
		CBoard.Windows.Office.Pdf.SizeF sizeF = this.m_a[pageSlot.SourceIndex];
		return global::a.q.A(pageSlot.SourceIndex, sizeF, (P_2 > 0.0) ? P_2 : (P_1 * 72.0 / (double)Math.Max(sizeF.Width, sizeF.Height * 120f / 156f)));
	}

	private void A(int P_0, System.Windows.Controls.Image P_1, BitmapSource P_2)
	{
		if (P_0 < this.m_A.Length)
		{
			P_1.LayoutTransform = new RotateTransform(this.m_A?.Pages[P_0].Rotation ?? 0);
			P_1.Source = P_2;
		}
	}

	private async void A(global::a.Q P_0)
	{
		global::a.q q = this.m_A;
		if (q == null || this.m_A.ContainsKey(P_0))
		{
			return;
		}
		CancellationTokenSource A = CancellationTokenSource.CreateLinkedTokenSource(this.m_b.Token);
		this.m_A.Add(P_0, A);
		try
		{
			BitmapSource bitmapSource = await q.A(P_0, A.Token);
			if (A.IsCancellationRequested)
			{
				return;
			}
			int key;
			foreach (KeyValuePair<int, A> item in this.m_A)
			{
				item.Deconstruct(out key, out var value);
				int num = key;
				A a = value;
				if (a.Key == P_0)
				{
					this.A(num, a.Image, bitmapSource);
					Q();
				}
			}
			(ToggleButton, System.Windows.Controls.Image) value2;
			foreach (KeyValuePair<int, (ToggleButton, System.Windows.Controls.Image)> item2 in this.m_a)
			{
				item2.Deconstruct(out key, out value2);
				int num2 = key;
				(ToggleButton, System.Windows.Controls.Image) tuple = value2;
				if (this.A(num2, 86.0) == P_0)
				{
					this.A(num2, tuple.Item2, bitmapSource);
				}
			}
			foreach (KeyValuePair<int, (ToggleButton, System.Windows.Controls.Image)> item3 in this.m_A)
			{
				item3.Deconstruct(out key, out value2);
				int num3 = key;
				(ToggleButton, System.Windows.Controls.Image) tuple2 = value2;
				if (this.A(num3, 120.0) == P_0)
				{
					this.A(num3, tuple2.Item2, bitmapSource);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), OfficeErrors.Classify(exception));
			foreach (A item4 in this.m_A.Values.Where((A a2) => !A.IsCancellationRequested && a2.Key == P_0))
			{
				TextBlock textBlock = global::a.Z.A(global::a.V.A(OfficeErrors.Classify(exception)), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), null);
				textBlock.MaxWidth = Math.Max(1.0, item4.Root.Width - 48.0);
				Canvas.SetLeft(textBlock, 24.0);
				Canvas.SetTop(textBlock, 24.0);
				item4.Overlay.Children.Add(textBlock);
			}
		}
		finally
		{
			if (this.m_A.TryGetValue(P_0, out CancellationTokenSource value3) && value3 == A)
			{
				this.m_A.Remove(P_0);
			}
			A.Dispose();
		}
	}

	private void O()
	{
		this.A.Content = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abZ(), 16.0, 2.0);
		this.F.Content = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abz(), 16.0, 2.0);
		this.A.Expanded = () => this.A.IsOpen;
		this.A.ExpandMenu = delegate
		{
			if (!this.A.IsOpen)
			{
				OnSendFile(this.A, new RoutedEventArgs());
			}
		};
		this.A.CollapseMenu = delegate
		{
			this.A.IsOpen = false;
		};
		this.A.SendRequested += delegate(IReadOnlyList<global::A.v> P_0)
		{
			this.A.IsOpen = false;
			A(delegate(string arg)
			{
				Sharing?.Send(arg, P_0);
			});
		};
		this.A.SignInRequested += delegate
		{
			this.A.IsOpen = false;
			Sharing?.SignIn();
		};
	}

	private void o()
	{
		A((DependencyObject)this.A, global::a.A.Tools_Send);
		A((DependencyObject)this.F, global::a.A.Tools_ShareLink);
	}

	private void P()
	{
		ToolsBarButton toolsBarButton = this.A;
		bool isEnabled = (this.F.IsEnabled = (object)Sharing != null && this.m_b != null && this.m_A != null && !this.m_B);
		toolsBarButton.IsEnabled = isEnabled;
	}

	private void OnSendFile(object sender, RoutedEventArgs e)
	{
		global::a.t sharing = Sharing;
		if ((object)sharing != null)
		{
			this.A.A(sharing.Recipients, !sharing.SignedIn());
			this.A.IsHitTestVisible = false;
			this.A.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
			this.A.HorizontalOffset = this.A.ActualWidth - this.A.DesiredSize.Width;
			this.A.IsOpen = true;
			this.A.A();
		}
	}

	private void OnShareLink(object sender, RoutedEventArgs e)
	{
		A(delegate(string P_0)
		{
			Sharing?.ShareLink(P_0);
		});
	}

	private void OnSendPopupClosed(object? sender, EventArgs e)
	{
		this.A.A();
		this.A.IsHitTestVisible = true;
		this.A.A();
	}

	private void OnPickerKey(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			this.A.a();
			this.A.IsOpen = this.A.IsOpen;
			e.Handled = true;
		}
		else if (e.Key == Key.Return)
		{
			this.A.B();
			e.Handled = true;
		}
	}

	private async Task A(Action<string> P_0)
	{
		d();
		D();
		string A = this.m_b;
		if (A == null || this.m_B)
		{
			return;
		}
		PdfPageEditor pdfPageEditor = this.m_A;
		PdfPageEditor A2 = ((pdfPageEditor != null && pdfPageEditor.IsDirty) ? pdfPageEditor : null);
		CancellationToken A3 = this.m_b.Token;
		DirectoryInfo directoryInfo = null;
		this.m_B = true;
		Grid grid = this.a;
		bool isEnabled = (this.A.IsEnabled = false);
		grid.IsEnabled = isEnabled;
		h();
		string a;
		try
		{
			directoryInfo = Directory.CreateTempSubdirectory(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqe());
			a = System.IO.Path.Combine(directoryInfo.FullName, System.IO.Path.GetFileName(A));
			this.m_A = Task.Run(async delegate
			{
				if (A2 == null)
				{
					File.Copy(A, a);
				}
				else
				{
					await A2.ExtractAsync(Enumerable.Range(0, A2.Pages.Count).ToArray(), a, A3);
				}
			}, A3);
			await this.m_A;
		}
		catch (Exception ex)
		{
			try
			{
				directoryInfo?.Delete(recursive: true);
			}
			catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
			if (OfficeErrors.Classify(ex) != OfficeErrorKind.Cancelled)
			{
				this.A(ex);
			}
			return;
		}
		finally
		{
			this.m_B = false;
			Grid grid2 = this.a;
			bool isEnabled2 = (this.A.IsEnabled = true);
			grid2.IsEnabled = isEnabled2;
			h();
		}
		P_0(a);
	}

	private void p()
	{
		this.m_c = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), delegate
		{
			A(this.C.Visibility != Visibility.Visible);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCA(), false);
		this.m_c.Visibility = Visibility.Collapsed;
		AutomationProperties.SetLiveSetting(this.m_c, AutomationLiveSetting.Polite);
		this.a.Content = this.m_c;
	}

	private void A(string P_0, string? password)
	{
		this.m_A = (P_0, password);
		this.m_d = true;
		q();
	}

	private void Q()
	{
		(string, string)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(string Path, string? Password) A = tuple.GetValueOrDefault();
			this.m_A = null;
			InspectingSignatures = this.A(() => new PdfSignatureInspector().Inspect(A.Path, A.Password));
		}
	}

	internal async Task A(Func<SignatureReport> P_0)
	{
		CancellationToken token = this.m_b.Token;
		try
		{
			await Dispatcher.Yield(DispatcherPriority.Background);
			token.ThrowIfCancellationRequested();
			SignatureReport signatureReport = await (Task<SignatureReport>)(this.m_B = Task.Run(P_0, token));
			if (!token.IsCancellationRequested)
			{
				A(signatureReport);
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			if (!token.IsCancellationRequested)
			{
				OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), OfficeErrors.Classify(exception));
				s();
				C(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqd());
			}
		}
	}

	internal void A(SignatureReport P_0)
	{
		this.m_A = P_0;
		this.m_d = false;
		this.m_d = -1;
		this.m_B = null;
		q();
		UIElementAutomationPeer.CreatePeerForElement(this.m_c)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
	}

	private void q()
	{
		if (this.m_c == null)
		{
			return;
		}
		SignatureReport signatureReport = this.m_A;
		if ((object)signatureReport == null)
		{
			if (!this.m_d)
			{
				return;
			}
			this.m_c.Visibility = Visibility.Visible;
			a(global::a.A.Tools_SigChecking, SignatureStatus.None);
			A((DependencyObject)this.m_c, global::a.A.Tools_SigChecking + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Tools_SigShow);
		}
		else
		{
			this.m_c.Visibility = Visibility.Visible;
			a(global::a.U.A(signatureReport), signatureReport.Overall);
			A((DependencyObject)this.m_c, ((signatureReport.Overall == SignatureStatus.None) ? global::a.A.Tools_SigNone : (global::a.U.A(signatureReport.Signatures.Count) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.U.A(signatureReport.Overall).Label.ToLower(global::a.A.Culture ?? CultureInfo.CurrentUICulture))) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Tools_SigShow);
		}
		if (this.C.Visibility == Visibility.Visible)
		{
			S();
		}
	}

	private static System.Windows.Shapes.Path A(string P_0, string P_1, double P_2 = 14.0)
	{
		string text = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCa()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCc() : ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCB()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCD() : ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCd() : ((!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCC())) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCc() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCE()))));
		string source = text;
		System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
		path.Data = Geometry.Parse(source);
		path.Width = P_2;
		path.Height = P_2;
		path.Stretch = Stretch.Uniform;
		path.StrokeThickness = 2.0;
		path.StrokeLineJoin = PenLineJoin.Round;
		path.StrokeStartLineCap = PenLineCap.Round;
		path.StrokeEndLineCap = PenLineCap.Round;
		path.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
		path.VerticalAlignment = VerticalAlignment.Center;
		path.IsHitTestVisible = false;
		path.SetResourceReference(Shape.StrokeProperty, P_1);
		return path;
	}

	private static DockPanel A(string P_0, SignatureStatus P_1)
	{
		(string, string, string, string) tuple = global::a.U.A(P_1);
		DockPanel obj = new DockPanel
		{
			Children = { (UIElement)A(tuple.Item3, tuple.Item1, 14.0) }
		};
		TextBlock textBlock = global::a.Z.A(P_0, 12.5, tuple.Item1, FontWeights.SemiBold);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		obj.Children.Add(textBlock);
		return obj;
	}

	private void a(string P_0, SignatureStatus P_1)
	{
		(string, string, string, string) tuple = global::a.U.A(P_1);
		this.m_c.Content = A(P_0, P_1);
		this.m_c.SetResourceReference(Control.BackgroundProperty, tuple.Item2);
		this.m_c.SetResourceReference(Control.ForegroundProperty, tuple.Item1);
		r();
	}

	internal void A(bool P_0)
	{
		this.C.Visibility = ((!P_0) ? Visibility.Collapsed : Visibility.Visible);
		this.m_c.BorderThickness = new Thickness(P_0 ? 2 : 0);
		if (!P_0 && this.m_d >= 0)
		{
			this.m_d = -1;
			this.m_B = null;
			v();
		}
		r();
		if (P_0)
		{
			S();
			global::a.Z.A(this.C, 24.0, 0.0, 420.0);
			this.m_D?.Focus();
		}
		else
		{
			this.m_c.Focus();
		}
	}

	internal void A(int P_0, bool P_1 = false)
	{
		SignatureReport signatureReport = this.m_A;
		if ((object)signatureReport == null || P_0 < 0 || P_0 >= signatureReport.Signatures.Count)
		{
			return;
		}
		this.m_d = P_0;
		this.m_B = null;
		if (P_1 && this.C.Visibility != Visibility.Visible)
		{
			this.A(true);
		}
		else
		{
			r();
		}
		R();
		if (P_1 && P_0 < this.m_A.Count)
		{
			Border A = this.m_A[P_0];
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				A.BringIntoView();
				A.Focus();
			});
		}
		for (int num = 0; num < this.m_A.Length; num++)
		{
			PdfTextRect? pdfTextRect = this.A(P_0, num);
			if (pdfTextRect.HasValue)
			{
				PdfTextRect valueOrDefault = pdfTextRect.GetValueOrDefault();
				if (!P_1)
				{
					a(num, valueOrDefault);
				}
				this.A(num, valueOrDefault);
				break;
			}
		}
		v();
	}

	private void A(int P_0, PdfTextRect P_1)
	{
		if (!(SignatureOverlay <= 0.0) && this.m_A != null)
		{
			double num = this.m_B * 96.0 / 72.0;
			double val = this.m_A[P_0].X + P_1.X * num - 16.0;
			double num2 = this.m_A[P_0].X + (P_1.X + P_1.Width) * num + 16.0;
			this.a.UpdateLayout();
			this.a.ScrollToHorizontalOffset(Math.Max(0.0, Math.Min(val, num2 - (this.a.ViewportWidth - SignatureOverlay))));
		}
	}

	private PdfTextRect? A(int P_0, int P_1)
	{
		SignatureArea signatureArea = this.m_A?.Signatures[P_0].Area;
		if ((object)signatureArea == null || P_1 < 0 || P_1 >= this.m_A.Length)
		{
			return null;
		}
		PageSlot pageSlot = this.m_A?.Pages[P_1] ?? new PageSlot(this.m_b, P_1, 0, this.m_a[P_1]);
		if (pageSlot.Source == null || pageSlot.SourceIndex != signatureArea.Page)
		{
			return null;
		}
		return global::a.P.A(signatureArea.Rect, this.m_a[signatureArea.Page], pageSlot.Rotation);
	}

	internal int B(int P_0, System.Windows.Point P_1)
	{
		SignatureReport signatureReport = this.m_A;
		if ((object)signatureReport == null || this.m_A || this.m_a)
		{
			return -1;
		}
		double num = this.m_B * 96.0 / 72.0;
		for (int i = 0; i < signatureReport.Signatures.Count; i++)
		{
			PdfTextRect? pdfTextRect = A(i, P_0);
			if (pdfTextRect.HasValue)
			{
				PdfTextRect valueOrDefault = pdfTextRect.GetValueOrDefault();
				if (new Rect(valueOrDefault.X * num, valueOrDefault.Y * num, valueOrDefault.Width * num, valueOrDefault.Height * num).Contains(P_1))
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void a(int P_0, A P_1)
	{
		if (this.m_d < 0)
		{
			return;
		}
		PdfTextRect? pdfTextRect = A(this.m_d, P_0);
		if (!pdfTextRect.HasValue)
		{
			return;
		}
		PdfTextRect valueOrDefault = pdfTextRect.GetValueOrDefault();
		if (this.m_B == null)
		{
			this.m_B = new System.Windows.Shapes.Rectangle
			{
				StrokeThickness = 2.0,
				RadiusX = 4.0,
				RadiusY = 4.0,
				IsHitTestVisible = false
			};
			this.m_B.SetResourceReference(Shape.StrokeProperty, global::a.U.A(this.m_A.Signatures[this.m_d].Status).Ink);
			if (Motion.Enabled)
			{
				this.m_B.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, 0.15, TimeSpan.FromMilliseconds(180L))
				{
					AutoReverse = true,
					RepeatBehavior = new RepeatBehavior(2.0)
				});
			}
		}
		(this.m_B.Parent as Panel)?.Children.Remove(this.m_B);
		double num = this.m_B * 96.0 / 72.0;
		this.m_B.Width = valueOrDefault.Width * num + 6.0;
		this.m_B.Height = valueOrDefault.Height * num + 6.0;
		Canvas.SetLeft(this.m_B, valueOrDefault.X * num - 3.0);
		Canvas.SetTop(this.m_B, valueOrDefault.Y * num - 3.0);
		P_1.Overlay.Children.Add(this.m_B);
	}

	private void R()
	{
		for (int i = 0; i < this.m_A.Count; i++)
		{
			bool flag = i == this.m_d;
			this.m_A[i].BorderThickness = new Thickness(flag ? 2 : 0);
			this.m_A[i].Padding = new Thickness(flag ? 12 : 14);
			SignatureReport signatureReport = this.m_A;
			if ((object)signatureReport != null && i < signatureReport.Signatures.Count)
			{
				A(this.m_A[i], global::a.U.B(signatureReport.Signatures[i]) + (flag ? global::a.A.Tools_Selected : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()));
			}
		}
	}

	private void OnSignatureSize(object sender, SizeChangedEventArgs e)
	{
		r();
	}

	private void r()
	{
		if (this.C != null)
		{
			bool flag = base.ActualWidth < 1000.0;
			this.A.Width = new GridLength((this.C.Visibility == Visibility.Visible && !flag) ? 320 : 0);
			if (this.m_A != null)
			{
				this.a.Width = this.m_A.Width + SignatureOverlay;
			}
			this.m_c.MaxWidth = (flag ? 120 : 280);
			if (this.m_c.Content is DockPanel { Children: { Count: 2 } children } && children[0] is FrameworkElement frameworkElement && children[1] is TextBlock textBlock)
			{
				textBlock.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
				frameworkElement.Margin = new Thickness(0.0, 0.0, (!flag) ? 6 : 0, 0.0);
				this.m_c.ToolTip = (flag ? textBlock.Text : null);
			}
		}
	}

	private void S()
	{
		bool isKeyboardFocusWithin = this.C.IsKeyboardFocusWithin;
		DockPanel dockPanel = new DockPanel();
		dockPanel.SetResourceReference(Panel.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCe());
		DockPanel dockPanel2 = new DockPanel
		{
			Margin = new Thickness(18.0, 14.0, 14.0, 10.0)
		};
		this.m_D = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaV(), delegate
		{
			A(false);
		}, global::a.A.Tools_SigClose, 14.0, 2.4);
		this.m_D.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBl());
		A((DependencyObject)this.m_D, global::a.A.Tools_SigClose + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCF());
		DockPanel.SetDock(this.m_D, Dock.Right);
		dockPanel2.Children.Add(this.m_D);
		UIElementCollection children = dockPanel2.Children;
		string tools_SigTitle = global::a.A.Tools_SigTitle;
		SignatureReport signatureReport = this.m_A;
		string text;
		if ((object)signatureReport != null)
		{
			IReadOnlyList<SignatureInfo> signatures = signatureReport.Signatures;
			if (signatures != null && signatures.Count > 0)
			{
				text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + signatureReport.Signatures.Count;
				goto IL_0127;
			}
		}
		text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		goto IL_0127;
		IL_0127:
		children.Add(global::a.Z.A(tools_SigTitle + text, 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.Bold));
		DockPanel.SetDock(dockPanel2, Dock.Top);
		dockPanel.Children.Add(dockPanel2);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(14.0, 0.0, 14.0, 16.0)
		};
		this.m_A.Clear();
		if ((object)this.m_A == null)
		{
			stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_SigChecking, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		}
		else if (this.m_A.Overall == SignatureStatus.None)
		{
			StackPanel stackPanel2 = new StackPanel
			{
				Margin = new Thickness(10.0, 30.0, 10.0, 0.0)
			};
			System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCf(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), 28.0);
			path.HorizontalAlignment = HorizontalAlignment.Center;
			path.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
			stackPanel2.Children.Add(path);
			TextBlock textBlock = global::a.Z.A(global::a.A.Tools_SigNone, 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
			textBlock.TextAlignment = TextAlignment.Center;
			textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
			stackPanel2.Children.Add(textBlock);
			TextBlock textBlock2 = global::a.Z.A(global::a.A.Tools_SigNoneSentence, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			textBlock2.TextAlignment = TextAlignment.Center;
			stackPanel2.Children.Add(textBlock2);
			stackPanel.Children.Add(stackPanel2);
		}
		else
		{
			for (int num = 0; num < this.m_A.Signatures.Count; num++)
			{
				stackPanel.Children.Add(A(this.m_A.Signatures[num], num));
			}
		}
		dockPanel.Children.Add(new ScrollViewer
		{
			Content = stackPanel,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			Focusable = false
		});
		Border border = new Border
		{
			Child = dockPanel,
			BorderThickness = new Thickness(1.0, 0.0, 0.0, 0.0)
		};
		border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		A(border, global::a.A.Tools_SigTitle);
		this.C.Content = border;
		R();
		if (isKeyboardFocusWithin)
		{
			this.m_D.Focus();
		}
	}

	private Border A(SignatureInfo P_0, int P_1)
	{
		K CS_0024_003C_003E8__locals68 = new K();
		CS_0024_003C_003E8__locals68.A = this;
		CS_0024_003C_003E8__locals68.A = P_0;
		CS_0024_003C_003E8__locals68.A = P_1;
		CS_0024_003C_003E8__locals68.A = new StackPanel();
		DockPanel dockPanel = new DockPanel();
		System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
		{
			Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCG()),
			Width = 18.0,
			Height = 18.0,
			Stretch = Stretch.Uniform,
			StrokeThickness = 2.0,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		path.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
		Border border = new Border
		{
			Child = path,
			Width = 36.0,
			Height = 36.0,
			CornerRadius = new CornerRadius(10.0),
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
		dockPanel.Children.Add(border);
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(global::a.Z.A(CS_0024_003C_003E8__locals68.A.SignerName, 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.Bold));
		if (CS_0024_003C_003E8__locals68.A.Organization.Length > 0)
		{
			stackPanel.Children.Add(global::a.Z.A(CS_0024_003C_003E8__locals68.A.Organization, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		}
		dockPanel.Children.Add(stackPanel);
		CS_0024_003C_003E8__locals68.A.Children.Add(dockPanel);
		(string, string, string, string) tuple = global::a.U.A(CS_0024_003C_003E8__locals68.A.Status);
		Border border2 = new Border
		{
			Child = PdfWorkspace.A(tuple.Item4, CS_0024_003C_003E8__locals68.A.Status),
			CornerRadius = new CornerRadius(13.0),
			Padding = new Thickness(8.0, 4.0, 10.0, 4.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		border2.SetResourceReference(Border.BackgroundProperty, tuple.Item2);
		CS_0024_003C_003E8__locals68.A.Children.Add(border2);
		TextBlock textBlock = global::a.Z.A(global::a.U.A(CS_0024_003C_003E8__locals68.A), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ(), null);
		textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		if (CS_0024_003C_003E8__locals68.A.Status == SignatureStatus.ChangedAfterSigning && CS_0024_003C_003E8__locals68.A.ChangedPages.Count > 0)
		{
			string text = global::a.U.A(CS_0024_003C_003E8__locals68.A.ChangedPages);
			int num = textBlock.Text.IndexOf(text, StringComparison.Ordinal);
			if (num >= 0)
			{
				string text2 = textBlock.Text;
				textBlock.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
				textBlock.Inlines.Add(new Run(text2.Substring(0, num)));
				string[] array = Regex.Split(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCg());
				foreach (string text3 in array)
				{
					K A = CS_0024_003C_003E8__locals68;
					if (!int.TryParse(text3, out var A2))
					{
						textBlock.Inlines.Add(new Run(text3));
						continue;
					}
					Hyperlink hyperlink = new Hyperlink(new Run(text3));
					hyperlink.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br());
					AutomationProperties.SetName(hyperlink, global::a.A.A(global::a.A.Tools_SigPage, A2));
					hyperlink.Click += delegate
					{
						A.A.c(A2 - 1);
					};
					textBlock.Inlines.Add(hyperlink);
				}
				textBlock.Inlines.Add(new Run(text2.Substring(num + text.Length)));
			}
		}
		CS_0024_003C_003E8__locals68.A.Children.Add(textBlock);
		if ((object)CS_0024_003C_003E8__locals68.A.Area == null)
		{
			CS_0024_003C_003E8__locals68.A(global::a.A.Tools_SigNoArea);
		}
		foreach (string item in global::a.U.a(CS_0024_003C_003E8__locals68.A))
		{
			CS_0024_003C_003E8__locals68.A(item);
		}
		CS_0024_003C_003E8__locals68.A(global::a.U.A(CS_0024_003C_003E8__locals68.A, false));
		if (CS_0024_003C_003E8__locals68.A.Reason.Length > 0)
		{
			CS_0024_003C_003E8__locals68.A(global::a.A.A(global::a.A.Tools_SigReason, CS_0024_003C_003E8__locals68.A.Reason));
		}
		if (CS_0024_003C_003E8__locals68.A.Location.Length > 0)
		{
			CS_0024_003C_003E8__locals68.A(global::a.A.A(global::a.A.Tools_SigLocation, CS_0024_003C_003E8__locals68.A.Location));
		}
		if (CS_0024_003C_003E8__locals68.A.Status == SignatureStatus.NotTrusted && CS_0024_003C_003E8__locals68.A.LeafCertificate.Length != 0)
		{
			Button button = global::a.Z.A(global::a.A.A(global::a.A.Tools_SigTrust, CS_0024_003C_003E8__locals68.A.Issuer), delegate
			{
				CS_0024_003C_003E8__locals68.A.a(CS_0024_003C_003E8__locals68.A);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCH(), false);
			button.Content = global::a.Z.A(global::a.A.A(global::a.A.Tools_SigTrust, CS_0024_003C_003E8__locals68.A.Issuer), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), FontWeights.SemiBold);
			button.HorizontalContentAlignment = HorizontalAlignment.Left;
			button.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			CS_0024_003C_003E8__locals68.A.Children.Add(button);
		}
		CS_0024_003C_003E8__locals68.A = PdfWorkspace.A(CS_0024_003C_003E8__locals68.A);
		CS_0024_003C_003E8__locals68.A.Visibility = ((!this.m_A.Contains(CS_0024_003C_003E8__locals68.A)) ? Visibility.Collapsed : Visibility.Visible);
		Button button2 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), delegate
		{
			if (!CS_0024_003C_003E8__locals68.A.m_A.Add(CS_0024_003C_003E8__locals68.A))
			{
				CS_0024_003C_003E8__locals68.A.m_A.Remove(CS_0024_003C_003E8__locals68.A);
			}
			CS_0024_003C_003E8__locals68.A.Visibility = ((!CS_0024_003C_003E8__locals68.A.m_A.Contains(CS_0024_003C_003E8__locals68.A)) ? Visibility.Collapsed : Visibility.Visible);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCH(), false);
		button2.Content = global::a.Z.A(global::a.A.Tools_SigDetails, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), FontWeights.SemiBold);
		button2.HorizontalAlignment = HorizontalAlignment.Left;
		button2.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		PdfWorkspace.A((DependencyObject)button2, global::a.U.B(CS_0024_003C_003E8__locals68.A) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Tools_SigDetails);
		CS_0024_003C_003E8__locals68.A.Children.Add(button2);
		CS_0024_003C_003E8__locals68.A.Children.Add(CS_0024_003C_003E8__locals68.A);
		CS_0024_003C_003E8__locals68.a = new Border
		{
			Child = CS_0024_003C_003E8__locals68.A,
			CornerRadius = new CornerRadius(18.0),
			Padding = new Thickness(14.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		CS_0024_003C_003E8__locals68.a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		CS_0024_003C_003E8__locals68.a.SetResourceReference(Border.BorderBrushProperty, tuple.Item1);
		PdfWorkspace.A(CS_0024_003C_003E8__locals68.a, global::a.U.B(CS_0024_003C_003E8__locals68.A));
		CS_0024_003C_003E8__locals68.a.Focusable = true;
		CS_0024_003C_003E8__locals68.a.Cursor = Cursors.Hand;
		CS_0024_003C_003E8__locals68.a.MouseLeftButtonDown += delegate(object obj, MouseButtonEventArgs e)
		{
			CS_0024_003C_003E8__locals68.A.A(CS_0024_003C_003E8__locals68.A, false);
			e.Handled = true;
		};
		CS_0024_003C_003E8__locals68.a.KeyDown += delegate(object obj, KeyEventArgs e)
		{
			bool flag = e.OriginalSource != CS_0024_003C_003E8__locals68.a;
			if (!flag)
			{
				Key key = e.Key;
				bool flag2 = ((key == Key.Return || key == Key.Space) ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				CS_0024_003C_003E8__locals68.A.A(CS_0024_003C_003E8__locals68.A, false);
				e.Handled = true;
			}
		};
		this.m_A.Add(CS_0024_003C_003E8__locals68.a);
		return CS_0024_003C_003E8__locals68.a;
	}

	private static Border A(SignatureInfo P_0)
	{
		L l = default(L);
		l.A = new Grid();
		l.A.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		l.A.ColumnDefinitions.Add(new ColumnDefinition());
		SignatureCertificate signatureCertificate = P_0.Certificates.FirstOrDefault();
		if ((object)signatureCertificate != null)
		{
			A(global::a.A.Tools_SigIssuedTo, signatureCertificate.Subject, ref l);
			A(global::a.A.Tools_SigIssuedBy, signatureCertificate.Issuer, ref l);
			A(global::a.A.Tools_SigValidity, global::a.U.A(signatureCertificate.NotBefore) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCh() + global::a.U.A(signatureCertificate.NotAfter), ref l);
			A(global::a.A.Tools_SigSerial, signatureCertificate.SerialNumber, ref l);
		}
		A(global::a.A.Tools_SigSignedOn, global::a.U.A(P_0, false), ref l);
		A(global::a.A.Tools_SigChain, string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abC(), P_0.Certificates.Select((SignatureCertificate signatureCertificate2) => signatureCertificate2.Subject)), ref l);
		Border border = new Border();
		border.Child = l.A;
		border.CornerRadius = new CornerRadius(12.0);
		border.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		border.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
		return border;
	}

	private void a(SignatureInfo P_0)
	{
		try
		{
			using X509Certificate2 certificate = X509CertificateLoader.LoadCertificate(P_0.LeafCertificate);
			X509Certificate2UI.DisplayCertificate(certificate, new WindowInteropHelper(Window.GetWindow(this)).Handle);
		}
		catch (CryptographicException)
		{
			C(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCI());
			this.C.ToolTip = global::a.A.Tools_ActionFailed;
		}
	}

	private static void C(string P_0)
	{
		if (Application.Current is App app)
		{
			ICompanionLog log = app.Log;
			if (log != null)
			{
				log.Warn(P_0);
				return;
			}
		}
		Trace.TraceWarning(P_0);
	}

	private void s()
	{
		this.m_A = null;
		this.m_A = null;
		this.m_d = false;
		this.m_A.Clear();
		this.m_A.Clear();
		this.m_d = -1;
		this.m_B = null;
		this.m_c.Visibility = Visibility.Collapsed;
		this.m_c.BorderThickness = new Thickness(0.0);
		this.m_D = null;
		this.C.Visibility = Visibility.Collapsed;
		this.C.Content = null;
		r();
	}

	private void T()
	{
		this.m_a = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(200L)
		};
		this.m_a.Tick += delegate
		{
			this.m_a.Stop();
			SearchTask = c(this.b.Text);
		};
		this.m_B = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(35L)
		};
		this.m_B.Tick += delegate
		{
			if (this.m_E && SelectionTask.IsCompleted)
			{
				this.m_E = false;
				SelectionTask = A(this.m_F, this.m_B, this.m_b);
				if (Mouse.LeftButton != MouseButtonState.Pressed)
				{
					this.m_B.Stop();
				}
			}
		};
	}

	private void OnFind(object sender, RoutedEventArgs e)
	{
		t();
	}

	internal void t()
	{
		this.B.Visibility = Visibility.Visible;
		this.h.Visibility = Visibility.Collapsed;
		u();
		this.b.Focus();
		this.b.SelectAll();
		if (this.b.Text.Length > 0)
		{
			SearchTask = c(this.b.Text);
		}
	}

	private void OnCloseFind(object sender, RoutedEventArgs e)
	{
		U();
	}

	private void U()
	{
		this.m_a.Stop();
		this.m_a?.Cancel();
		this.m_A.Clear();
		this.m_E = -1;
		this.B.Visibility = Visibility.Collapsed;
		this.h.Visibility = Visibility.Visible;
		u();
		v();
		Focus();
	}

	private void u()
	{
		bool flag = this.B.Visibility == Visibility.Visible && this.a.ActualWidth < 850.0;
		this.b.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((flag && this.a.ActualWidth < 690.0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnFindText(object sender, TextChangedEventArgs e)
	{
		this.m_a?.Cancel();
		this.m_A.Clear();
		this.m_E = -1;
		this.m_a.Stop();
		if (this.m_A != null)
		{
			this.m_a.Start();
		}
		V();
		v();
	}

	internal async Task c(string P_0)
	{
		this.m_a.Stop();
		this.m_a?.Cancel();
		this.m_a?.Dispose();
		this.m_a = CancellationTokenSource.CreateLinkedTokenSource(this.m_b.Token);
		CancellationToken A = this.m_a.Token;
		this.m_A.Clear();
		this.m_E = -1;
		V();
		v();
		PdfiumDocument A2 = this.m_A;
		if (A2 == null || P_0.Length == 0)
		{
			return;
		}
		int num = this.m_A.Length;
		this.C.Text = global::a.A.Tools_Searching;
		try
		{
			for (int i = 0; i < num; i++)
			{
				A.ThrowIfCancellationRequested();
				int A3 = i;
				PageSlot A4 = this.m_A?.Pages[A3] ?? new PageSlot(this.m_b, A3, 0, this.m_a[A3]);
				IReadOnlyList<PdfSearchHit> readOnlyList = ((A4.Source != null) ? (await Task.Run(() => A2.Search(A4.SourceIndex, P_0, A), A)) : Array.Empty<PdfSearchHit>());
				IReadOnlyList<PdfSearchHit> source = readOnlyList;
				source = source.Select(delegate(PdfSearchHit pdfSearchHit2)
				{
					PdfSearchHit pdfSearchHit = pdfSearchHit2._003CClone_003E_0024();
					pdfSearchHit.Page = A3;
					pdfSearchHit.Rects = pdfSearchHit2.Rects.Select((PdfTextRect pdfTextRect) => global::a.P.A(pdfTextRect, this.m_a[A4.SourceIndex], A4.Rotation)).ToArray();
					return pdfSearchHit;
				}).ToArray();
				A.ThrowIfCancellationRequested();
				this.m_A.AddRange(source);
				if (this.m_E < 0 && this.m_A.Count > 0)
				{
					b(1);
				}
				if (source.Count > 0)
				{
					V();
					v();
				}
			}
			V();
		}
		catch (OperationCanceledException) when (A.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), OfficeErrors.Classify(exception));
			if (!A.IsCancellationRequested)
			{
				this.C.Text = global::a.V.A(OfficeErrors.Classify(exception));
			}
		}
	}

	private void V()
	{
		this.C.Text = global::a.A.A(global::a.A.Tools_MatchCount, this.m_E + 1, this.m_A.Count);
		Button button = this.I;
		bool isEnabled = (this.i.IsEnabled = this.m_A.Count > 0);
		button.IsEnabled = isEnabled;
		UIElementAutomationPeer.CreatePeerForElement(this.C)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
	}

	private void OnPreviousHit(object sender, RoutedEventArgs e)
	{
		b(-1);
	}

	private void OnNextHit(object sender, RoutedEventArgs e)
	{
		b(1);
	}

	internal void b(int P_0)
	{
		if (this.m_A.Count != 0 && this.m_A != null)
		{
			this.m_E = (this.m_E + P_0 + this.m_A.Count) % this.m_A.Count;
			PdfSearchHit pdfSearchHit = this.m_A[this.m_E];
			PdfTextRect pdfTextRect = pdfSearchHit.Rects.FirstOrDefault();
			if (pdfTextRect.Width > 0.0)
			{
				a(pdfSearchHit.Page, pdfTextRect);
			}
			else
			{
				c(pdfSearchHit.Page);
			}
			V();
			v();
		}
	}

	private void a(int P_0, PdfTextRect P_1)
	{
		c(P_0);
		if (this.m_A != null)
		{
			double num = this.m_B * 96.0 / 72.0;
			this.a.ScrollToVerticalOffset(this.m_A[P_0].Y + P_1.Y * num - this.a.ViewportHeight / 3.0);
			this.a.ScrollToHorizontalOffset(Math.Max(0.0, this.m_A[P_0].X + P_1.X * num - this.a.ViewportWidth / 3.0));
		}
	}

	private System.Windows.Point b(int P_0, System.Windows.Point P_1)
	{
		double num = this.m_B * 96.0 / 72.0;
		return new System.Windows.Point(Math.Clamp(P_1.X / num, 0.0, this.m_A[P_0].Width), Math.Clamp(P_1.Y / num, 0.0, this.m_A[P_0].Height));
	}

	private void A(int P_0, Border P_1, MouseButtonEventArgs P_2)
	{
		if (this.m_A != null)
		{
			Focus();
			this.m_F = P_0;
			this.m_B = (this.m_b = b(P_0, P_2.GetPosition(P_1)));
			this.m_e = P_0;
			this.m_A = null;
			v();
			if (P_2.ClickCount == 2)
			{
				this.m_B.Stop();
				this.m_E = false;
				SelectionTask = A(P_0, this.m_B, this.m_b, true);
			}
			else
			{
				P_1.CaptureMouse();
				this.m_E = true;
				this.m_B.Start();
			}
			P_2.Handled = true;
		}
	}

	private void A(int P_0, Border P_1, MouseEventArgs P_2)
	{
		if (this.m_F == P_0 && P_1.IsMouseCaptured && P_2.LeftButton == MouseButtonState.Pressed)
		{
			this.m_b = b(P_0, P_2.GetPosition(P_1));
			this.m_E = true;
			System.Windows.Point position = P_2.GetPosition(this.a);
			if (position.Y < 24.0)
			{
				this.a.ScrollToVerticalOffset(this.a.VerticalOffset - 24.0);
			}
			else if (position.Y > this.a.ViewportHeight - 24.0)
			{
				this.a.ScrollToVerticalOffset(this.a.VerticalOffset + 24.0);
			}
			P_2.Handled = true;
		}
	}

	private void a(int P_0, Border P_1, MouseButtonEventArgs P_2)
	{
		if (P_1.IsMouseCaptured)
		{
			this.m_b = b(P_0, P_2.GetPosition(P_1));
			this.m_E = true;
			P_1.ReleaseMouseCapture();
			P_2.Handled = true;
		}
	}

	internal async Task A(int P_0, System.Windows.Point P_1, System.Windows.Point P_2, bool P_3 = false, bool P_4 = false)
	{
		PdfiumDocument A = this.m_A;
		if (A == null || P_0 < 0 || P_0 >= this.m_A.Length)
		{
			return;
		}
		this.m_B?.Cancel();
		this.m_B?.Dispose();
		this.m_B = CancellationTokenSource.CreateLinkedTokenSource(this.m_b.Token);
		CancellationToken A2 = this.m_B.Token;
		PageSlot A3 = this.m_A?.Pages[P_0] ?? new PageSlot(this.m_b, P_0, 0, this.m_a[P_0]);
		if (A3.Source == null)
		{
			return;
		}
		CBoard.Windows.Office.Pdf.SizeF A4 = this.m_a[A3.SourceIndex];
		P_1 = global::a.P.A(P_1, A4, A3.Rotation);
		P_2 = global::a.P.A(P_2, A4, A3.Rotation);
		try
		{
			PdfTextSelection pdfTextSelection = await Task.Run(delegate
			{
				A2.ThrowIfCancellationRequested();
				if (P_4)
				{
					return A.GetTextRange(A3.SourceIndex, 0, int.MaxValue);
				}
				if (P_3)
				{
					return A.SelectWord(A3.SourceIndex, P_1.X, P_1.Y);
				}
				int num = A.CharIndexAtPoint(A3.SourceIndex, P_1.X, P_1.Y);
				int num2 = A.CharIndexAtPoint(A3.SourceIndex, P_2.X, P_2.Y, 24.0);
				A2.ThrowIfCancellationRequested();
				return (num >= 0 && num2 >= 0) ? A.GetTextRange(A3.SourceIndex, Math.Min(num, num2), Math.Abs(num2 - num) + 1) : new PdfTextSelection(0, 0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), Array.Empty<PdfTextRect>());
			}, A2);
			if (!A2.IsCancellationRequested)
			{
				this.m_e = P_0;
				PdfWorkspace pdfWorkspace = this;
				PdfTextSelection pdfTextSelection2 = pdfTextSelection._003CClone_003E_0024();
				pdfTextSelection2.Rects = pdfTextSelection.Rects.Select((PdfTextRect pdfTextRect) => global::a.P.A(pdfTextRect, A4, A3.Rotation)).ToArray();
				pdfWorkspace.m_A = pdfTextSelection2;
				v();
			}
		}
		catch (OperationCanceledException) when (A2.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), OfficeErrors.Classify(exception));
			if (!A2.IsCancellationRequested)
			{
				this.a.ToolTip = global::a.V.A(OfficeErrors.Classify(exception));
			}
		}
	}

	private void v()
	{
		foreach (var (num2, a2) in this.m_A)
		{
			B(num2, a2);
		}
	}

	private void B(int P_0, A P_1)
	{
		N CS_0024_003C_003E8__locals23 = new N();
		CS_0024_003C_003E8__locals23.A = P_1;
		CS_0024_003C_003E8__locals23.A = P_0;
		if (this.m_A)
		{
			A(CS_0024_003C_003E8__locals23.A, CS_0024_003C_003E8__locals23.A);
			return;
		}
		CS_0024_003C_003E8__locals23.A.Overlay.Children.Clear();
		if (this.m_A != null)
		{
			CS_0024_003C_003E8__locals23.A.Overlay.Children.Add(new global::a.O(this.m_A.Pages[CS_0024_003C_003E8__locals23.A], this.m_A.Pages[CS_0024_003C_003E8__locals23.A].Marks, this.m_B)
			{
				IsHitTestVisible = false,
				Clip = new RectangleGeometry(new Rect(0.0, 0.0, CS_0024_003C_003E8__locals23.A.Root.Width, CS_0024_003C_003E8__locals23.A.Root.Height))
			});
		}
		CS_0024_003C_003E8__locals23.A.Overlay.IsHitTestVisible = true;
		a(CS_0024_003C_003E8__locals23.A, CS_0024_003C_003E8__locals23.A);
		CS_0024_003C_003E8__locals23.A = this.m_B * 96.0 / 72.0;
		foreach (PdfSearchHit item in this.m_A.Where((PdfSearchHit pdfSearchHit) => pdfSearchHit.Page == CS_0024_003C_003E8__locals23.A))
		{
			CS_0024_003C_003E8__locals23.A(item.Rects, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCi(), this.m_E >= 0 && (object)item == this.m_A[this.m_E]);
		}
		if (this.m_e != CS_0024_003C_003E8__locals23.A)
		{
			return;
		}
		PdfTextSelection pdfTextSelection = this.m_A;
		if ((object)pdfTextSelection != null && pdfTextSelection.Count > 0)
		{
			CS_0024_003C_003E8__locals23.A(pdfTextSelection.Rects, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT());
			PdfTextRect pdfTextRect = pdfTextSelection.Rects.LastOrDefault();
			if (pdfTextRect.Width > 0.0)
			{
				Button button = global::a.Z.A(global::a.A.Tools_Copy + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCJ(), W, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
				A((DependencyObject)button, global::a.A.Tools_Copy);
				Canvas.SetLeft(button, Math.Max(0.0, Math.Min(pdfTextRect.X * CS_0024_003C_003E8__locals23.A, CS_0024_003C_003E8__locals23.A.Root.Width - 150.0)));
				Canvas.SetTop(button, Math.Max(0.0, Math.Min((pdfTextRect.Y + pdfTextRect.Height) * CS_0024_003C_003E8__locals23.A + 8.0, CS_0024_003C_003E8__locals23.A.Root.Height - 36.0)));
				CS_0024_003C_003E8__locals23.A.Overlay.Children.Add(button);
			}
		}
	}

	internal void W()
	{
		if (string.IsNullOrEmpty(SelectedText))
		{
			return;
		}
		try
		{
			System.Windows.Clipboard.SetText(SelectedText, TextDataFormat.UnicodeText);
		}
		catch (ExternalException)
		{
			this.a.ToolTip = global::a.A.Tools_ActionFailed;
		}
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (this.m_B && e.Key == Key.Escape)
		{
			this.e();
			e.Handled = true;
			return;
		}
		if (this.m_A && this.A.IsKeyboardFocusWithin)
		{
			OnDrawToolbarKey(this.A, e);
			if (e.Handled)
			{
				return;
			}
		}
		if (A(e))
		{
			e.Handled = true;
		}
		else if (a(e))
		{
			e.Handled = true;
		}
		else
		{
			if (this.m_a)
			{
				return;
			}
			bool flag = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
			if (flag && e.Key == Key.F)
			{
				t();
				e.Handled = true;
				return;
			}
			bool flag2 = flag;
			if (flag2)
			{
				Key key = e.Key;
				bool flag3 = ((key == Key.Add || key == Key.OemPlus) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				A(1.2);
				e.Handled = true;
				return;
			}
			flag2 = flag;
			if (flag2)
			{
				Key key = e.Key;
				bool flag3 = ((key == Key.Subtract || key == Key.OemMinus) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				A(5.0 / 6.0);
				e.Handled = true;
				return;
			}
			if (e.Key == Key.Escape)
			{
				if (this.C.Visibility == Visibility.Visible)
				{
					A(false);
				}
				else if (this.B.Visibility == Visibility.Visible)
				{
					U();
				}
				else
				{
					this.m_B.Stop();
					this.m_B?.Cancel();
					this.m_E = false;
					this.m_A = null;
					v();
				}
				e.Handled = true;
				return;
			}
			flag2 = this.B.Visibility == Visibility.Visible;
			if (flag2)
			{
				bool flag3 = e.Key == Key.Return && !(Keyboard.FocusedElement is TextBox);
				if (!flag3)
				{
					bool flag4 = this.b.IsKeyboardFocused;
					if (flag4)
					{
						Key key = e.Key;
						bool flag5 = ((key == Key.Return || key == Key.Up || key == Key.Down) ? true : false);
						flag4 = flag5;
					}
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			if (flag2)
			{
				b((!Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) && e.Key != Key.Up) ? 1 : (-1));
				e.Handled = true;
			}
			else if (!(Keyboard.FocusedElement is TextBox))
			{
				if (flag && e.Key == Key.A)
				{
					SelectionTask = A(this.m_G, default(System.Windows.Point), default(System.Windows.Point), false, true);
					e.Handled = true;
				}
				else if (flag && e.Key == Key.C)
				{
					W();
					e.Handled = true;
				}
				else if (e.Key == Key.Prior || (e.Key == Key.Left && !(Keyboard.FocusedElement is RadioButton)))
				{
					c(this.m_G - 1);
					e.Handled = true;
				}
				else if (e.Key == Key.Next || (e.Key == Key.Right && !(Keyboard.FocusedElement is RadioButton)))
				{
					c(this.m_G + 1);
					e.Handled = true;
				}
			}
		}
	}

	private void w()
	{
		this.m_a.Stop();
		this.m_B.Stop();
		this.m_E = false;
		this.m_a?.Cancel();
		this.m_B?.Cancel();
		this.m_a?.Dispose();
		this.m_B?.Dispose();
		this.m_a = (this.m_B = null);
		this.m_A.Clear();
		this.m_E = -1;
		this.m_A = null;
		this.m_e = (this.m_F = -1);
		this.b.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		this.m_a.Stop();
		this.B.Visibility = Visibility.Collapsed;
		this.h.Visibility = Visibility.Visible;
		u();
		V();
	}

	internal bool C(int P_0)
	{
		if (this.m_A.TryGetValue(P_0, out A value))
		{
			return value.Image.Source != null;
		}
		return false;
	}

	internal PdfWorkspace(Action back, Action<string> mode)
	{
		InitializeComponent();
		this.a.GotKeyboardFocus += delegate
		{
			this.m_C = this.a.Text;
		};
		this.m_A = back;
		this.m_A = mode;
		this.m_b = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(160L)
		};
		this.m_b.Tick += delegate
		{
			this.m_b.Stop();
			N();
		};
		p();
		T();
		G();
		A();
		O();
		Y();
	}

	internal void A(IReadOnlyList<string>? files)
	{
		if (!this.m_e)
		{
			string text = files?.FirstOrDefault();
			if (text != null)
			{
				Loading = a(text, null);
			}
		}
	}

	internal async Task a(string P_0, string? knownPassword = null)
	{
		if (!(await j()))
		{
			return;
		}
		z();
		this.m_b = P_0;
		this.a.Text = System.IO.Path.GetFileName(P_0);
		this.b.Visibility = Visibility.Visible;
		this.c.Text = global::a.A.Tools_Loading;
		this.j.Visibility = Visibility.Collapsed;
		CancellationToken A = this.m_b.Token;
		PdfiumDocument A2 = null;
		PdfPageEditor A3 = null;
		CBoard.Windows.Office.Pdf.SizeF[] A4 = Array.Empty<CBoard.Windows.Office.Pdf.SizeF>();
		string a = null;
		try
		{
			_ = 1;
			try
			{
				if (!System.IO.Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase))
				{
					throw new OfficeException(OfficeErrorKind.Unsupported, P_0);
				}
				p CS_0024_003C_003E8__locals0;
				(int, string)? tuple = await global::a.T.A(async delegate(string? password)
				{
					Q q = new Q();
					q.A = CS_0024_003C_003E8__locals0;
					q.A = password;
					(PdfiumDocument, CBoard.Windows.Office.Pdf.SizeF[], PdfPageEditor) tuple2 = await Task.Run((Func<(PdfiumDocument, CBoard.Windows.Office.Pdf.SizeF[], PdfPageEditor)>)q.A, A);
					A2 = tuple2.Item1;
					A4 = tuple2.Item2;
					A3 = tuple2.Item3;
					a = q.A;
					A.ThrowIfCancellationRequested();
					return A4.Length;
				}, delegate(bool wrong)
				{
					if (A.IsCancellationRequested)
					{
						return Task.FromResult<string>(null);
					}
					PdfPasswordDialog pdfPasswordDialog = new PdfPasswordDialog(Window.GetWindow(this), P_0, wrong);
					return Task.FromResult((pdfPasswordDialog.ShowDialog() == true) ? pdfPasswordDialog.Password : null);
				}, knownPassword);
				A.ThrowIfCancellationRequested();
				if (!tuple.HasValue)
				{
					this.c.Text = global::a.A.Tools_PasswordMessage;
					return;
				}
				this.m_A = A2;
				A2 = null;
				this.m_A = (this.m_a = A4);
				this.m_A = A3;
				A3 = null;
				this.m_B = a;
				this.m_A = this.m_A?.Pages.Select((PageSlot pageSlot) => (Source: pageSlot.Source, SourceIndex: pageSlot.SourceIndex, Rotation: pageSlot.Rotation)).ToArray() ?? Array.Empty<(string, int, int)>();
				if (this.m_A != null)
				{
					this.m_A.Changed += OnEditorChanged;
				}
				X();
				this.A.Height = (double)this.m_A.Length * 154.0 + 24.0;
				this.b.Visibility = Visibility.Collapsed;
				this.m_G = 0;
				this.A(P_0, a);
				Y();
				this.a.ScrollToTop();
				this.A.ScrollToTop();
				UpdateLayout();
				this.A((System.Windows.Point?)null, (double?)null);
				N();
				if (this.m_A == null && (this.m_a || this.m_A))
				{
					this.A(this.m_a ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS());
				}
			}
			catch (OperationCanceledException) when (A.IsCancellationRequested)
			{
			}
			catch (Exception exception)
			{
				OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), OfficeErrors.Classify(exception));
				if (!A.IsCancellationRequested)
				{
					this.c.Text = global::a.V.A(OfficeErrors.Classify(exception));
				}
			}
		}
		finally
		{
			A3?.Dispose();
			if (A2 != null)
			{
				await Task.Run((Action)A2.Dispose);
			}
			if (!A.IsCancellationRequested)
			{
				this.j.Visibility = Visibility.Visible;
			}
		}
	}

	private void X()
	{
		PdfiumDocument A = this.m_A;
		string A2 = this.m_B;
		bool A3 = this.m_A.Length >= 128;
		int A4 = 0;
		IReadOnlySet<string>[] A5 = ((IEnumerable<PageSlot>)this.m_A?.Pages).Select((Func<PageSlot, IReadOnlySet<string>>)((PageSlot P_0) => P_0.Marks.Select((PdfMark pdfMark) => pdfMark.Nm).ToHashSet<string>(StringComparer.Ordinal))).ToArray();
		this.m_A = new global::a.q(delegate(int P_0, double P_1, CancellationToken P_2)
		{
			if (base.Dispatcher.CheckAccess())
			{
				RenderedOnDispatcher = true;
			}
			PdfiumDocument pdfiumDocument = A;
			IReadOnlySet<string>[] array = A5;
			RenderedPage result = pdfiumDocument.Render(P_0, P_1, annotations: true, P_2, (array != null) ? array[P_0] : null);
			if (A3 && ++A4 % 32 == 0)
			{
				A.TrimCache(A2);
			}
			int renderCount = RenderCount;
			RenderCount = renderCount + 1;
			return result;
		}, 16000000L);
	}

	private void x()
	{
		TextBlock textBlock = this.B;
		PdfPageEditor? pdfPageEditor = this.m_A;
		textBlock.Text = ((pdfPageEditor != null && pdfPageEditor.IsDirty) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCj() + global::a.A.Tools_Edited) : ((this.m_A.Length == 0 || this.m_b == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : (global::a.A.A(this.m_A.Length) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.Z.a(this.m_b))));
		this.B.Visibility = ((this.B.Text.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	internal void Y()
	{
		this.d.Content = global::a.Z.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCK(), global::a.A.Tools_Title, 14.0, 2.2, 4.0);
		AutomationProperties.SetName(this.d, global::a.A.Tools_Title);
		this.a.Text = ((this.m_b == null) ? global::a.A.Tools_View : System.IO.Path.GetFileName(this.m_b));
		this.a.ToolTip = this.m_b;
		x();
		this.G.Content = global::a.A.Tools_Save;
		this.f.Content = global::a.A.Tools_SaveAs;
		this.j.Content = global::a.A.Tools_OpenPdf;
		if (this.m_b == null)
		{
			this.c.Text = global::a.A.Tools_OpenPdfHint;
		}
		this.A.Content = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCk(), new string[3]
		{
			global::a.A.Tools_ViewMode,
			global::a.A.Tools_OrganizeMode,
			global::a.A.Tools_DrawMode
		}, this.m_A ? 2 : (this.m_a ? 1 : 0), delegate(int P_0)
		{
			this.m_A(P_0 switch
			{
				1 => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ(), 
				0 => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), 
				_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS(), 
			});
		});
		this.b.Content = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCL(), new string[2]
		{
			global::a.A.Tools_FitWidth,
			global::a.A.Tools_FitPage
		}, this.m_f - 1, delegate(int P_0)
		{
			this.m_f = P_0 + 1;
			A((System.Windows.Point?)null, (double?)null);
		});
		foreach (RadioButton item in ((Grid)((Border)this.b.Content).Child).Children.OfType<StackPanel>().SelectMany((StackPanel P_0) => P_0.Children.OfType<RadioButton>()))
		{
			item.MinWidth = 0.0;
			item.Height = 26.0;
			item.FontSize = 12.5;
			item.Padding = new Thickness(10.0, 0.0, 10.0, 0.0);
		}
		foreach (RadioButton item2 in ((Grid)((Border)this.A.Content).Child).Children.OfType<StackPanel>().SelectMany((StackPanel P_0) => P_0.Children.OfType<RadioButton>()))
		{
			item2.MinWidth = 0.0;
		}
		f();
		this.h.Content = global::a.A.Tools_Find;
		A((DependencyObject)this.H, global::a.A.Tools_ZoomIn + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCl());
		A((DependencyObject)this.g, global::a.A.Tools_ZoomOut + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCM());
		A(this.B, global::a.A.Tools_Zoom);
		A(this.a, global::a.A.Tools_PageNumber);
		A((DependencyObject)this.h, global::a.A.Tools_Find + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCm());
		A(this.b, global::a.A.Tools_FindDocument);
		A((DependencyObject)this.I, global::a.A.Tools_PreviousMatch);
		A((DependencyObject)this.i, global::a.A.Tools_NextMatch);
		A((DependencyObject)this.J, global::a.A.Tools_CloseFind + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCF());
		A(this.A, global::a.A.Tools_Pages);
		A(this.a, global::a.A.Tools_ViewMode);
		A((DependencyObject)this.d, global::a.A.Tools_Title);
		y();
		V();
		N();
		q();
		H();
		a();
		o();
		P();
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			FrameworkElement[] array = new FrameworkElement[6] { this.d, this.G, this.f, this.h, this.A, this.b };
			for (int i = 0; i < array.Length; i++)
			{
				A((DependencyObject)array[i]);
			}
		});
	}

	private static void A(DependencyObject P_0, string P_1)
	{
		AutomationProperties.SetName(P_0, P_1);
		if (P_0 is Control control)
		{
			control.ToolTip = P_1;
		}
	}

	private void A(System.Windows.Point? P_0 = null, double? P_1 = null)
	{
		if (this.m_A.Length == 0 || this.a.ViewportWidth <= 0.0 || this.m_F)
		{
			return;
		}
		this.m_F = true;
		try
		{
			System.Windows.Point point = P_0 ?? new System.Windows.Point(this.a.ViewportWidth / 2.0, this.a.ViewportHeight / 2.0);
			global::a.R? r = this.m_A?.A(new System.Windows.Point(this.a.HorizontalOffset + point.X, this.a.VerticalOffset + point.Y));
			double num = this.m_B;
			if (P_1.HasValue)
			{
				double valueOrDefault = P_1.GetValueOrDefault();
				num = Math.Clamp(valueOrDefault, 0.1, 5.0);
			}
			else if (this.m_f > 0)
			{
				CBoard.Windows.Office.Pdf.SizeF sizeF = this.m_A[this.m_G];
				float num2 = ((this.m_f == 1) ? this.m_A.Max((CBoard.Windows.Office.Pdf.SizeF sizeF2) => sizeF2.Width) : sizeF.Width);
				num = Math.Clamp((this.a.ViewportWidth - 48.0) * 72.0 / (double)(96f * num2), 0.1, 5.0);
				if (this.m_f == 2)
				{
					num = Math.Min(num, Math.Max(0.1, (this.a.ViewportHeight - 48.0) * 72.0 / (double)(96f * sizeF.Height)));
				}
			}
			if (Math.Abs(num - this.m_B) > 1E-05)
			{
				d();
				D();
			}
			this.m_B = num;
			double num3 = ((this.m_A == null) ? 0.0 : (this.m_A[0].Width / (double)this.m_A[0].Width));
			this.m_A = new global::a.r(this.m_A, this.m_B, this.a.ViewportWidth, this.m_A ? 70.0 : 24.0);
			this.a.Width = this.m_A.Width + SignatureOverlay;
			this.a.Height = this.m_A.Height;
			if (r.HasValue)
			{
				global::a.R valueOrDefault2 = r.GetValueOrDefault();
				System.Windows.Point point2 = this.m_A.A(valueOrDefault2, point);
				this.a.ScrollToHorizontalOffset(point2.X);
				this.a.ScrollToVerticalOffset(point2.Y);
			}
			this.B.Text = (this.m_B * 100.0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN(), CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD();
			if (Math.Abs(num3 - this.m_B * 96.0 / 72.0) > 0.001)
			{
				this.m_b.Stop();
				this.m_b.Start();
			}
			N();
		}
		finally
		{
			this.m_F = false;
		}
	}

	internal void c(int P_0)
	{
		if (this.m_A != null)
		{
			P_0 = Math.Clamp(P_0, 0, this.m_A.Length - 1);
			this.m_G = P_0;
			if (this.m_f == 2)
			{
				A((System.Windows.Point?)null, (double?)null);
			}
			this.a.ScrollToVerticalOffset(this.m_A[P_0].Top - (this.m_A ? 70.0 : 24.0));
			D(P_0);
			y();
			N();
		}
	}

	private void D(int P_0)
	{
		double num = (double)P_0 * 154.0 + 12.0;
		double min = Math.Min(num, Math.Max(0.0, num + 154.0 - this.A.ViewportHeight));
		this.A.ScrollToVerticalOffset(Math.Clamp(this.A.VerticalOffset, min, num));
	}

	private void y()
	{
		if (!this.a.IsKeyboardFocused)
		{
			this.a.Text = ((this.m_A.Length != 0) ? (this.m_G + 1) : 0).ToString(CultureInfo.CurrentCulture);
		}
		this.b.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCn() + this.m_A.Length.ToString(CultureInfo.CurrentCulture);
		if (this.m_A.Length != 0)
		{
			A(this.a, global::a.A.A(global::a.A.Tools_PageName, this.m_G + 1, this.m_A.Length));
		}
	}

	private void OnScroll(object sender, ScrollChangedEventArgs e)
	{
		if (this.m_A != null && !this.m_F)
		{
			if (e.ViewportWidthChange != 0.0 || e.ViewportHeightChange != 0.0)
			{
				A((System.Windows.Point?)null, (double?)null);
			}
			int num = this.m_A.A(this.a.VerticalOffset + Math.Min(160.0, this.a.ViewportHeight / 2.0));
			if (this.m_G != num)
			{
				this.m_G = num;
				D(num);
				y();
			}
			N();
		}
	}

	private void OnThumbnailScroll(object sender, ScrollChangedEventArgs e)
	{
		N();
	}

	private void OnViewportSize(object sender, SizeChangedEventArgs e)
	{
		u();
		A((System.Windows.Point?)null, (double?)null);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		(Window.GetWindow(this) as MainWindow)?.b(true);
		A((System.Windows.Point?)null, (double?)null);
		N();
		Window window = Window.GetWindow(this);
		if (window != null && window.IsActive)
		{
			Focus();
		}
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		(Window.GetWindow(this) as MainWindow)?.b(false);
		foreach (CancellationTokenSource value in this.m_A.Values)
		{
			value.Cancel();
		}
		this.m_b.Stop();
		this.m_a?.Cancel();
		this.m_B.Stop();
		this.m_B?.Cancel();
	}

	private void OnBack(object sender, RoutedEventArgs e)
	{
		this.m_A();
	}

	internal void A(UIElement? P_0)
	{
		this.B.Content = P_0;
	}

	private void OnChoose(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Multiselect = false,
			Filter = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abX(),
			Title = global::a.A.Tools_OpenPdf
		};
		if (openFileDialog.ShowDialog(Window.GetWindow(this)) == true)
		{
			Loading = a(openFileDialog.FileName, null);
		}
	}

	private void OnPageInput(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			OnPageBlur(sender, e);
			Focus();
			e.Handled = true;
		}
	}

	private void OnPageBlur(object sender, RoutedEventArgs e)
	{
		if (this.a.Text != this.m_C && int.TryParse(this.a.Text, out var result) && result >= 1 && result <= this.m_A.Length)
		{
			c(result - 1);
		}
		this.a.Text = ((this.m_A.Length != 0) ? (this.m_G + 1) : 0).ToString(CultureInfo.CurrentCulture);
		this.m_C = this.a.Text;
	}

	internal void A(double P_0, System.Windows.Point? P_1 = null)
	{
		this.m_f = 0;
		A(P_1, this.m_B * P_0);
		Z();
	}

	private void Z()
	{
		foreach (RadioButton item in ((Grid)((Border)this.b.Content).Child).Children.OfType<StackPanel>().SelectMany((StackPanel P_0) => P_0.Children.OfType<RadioButton>()))
		{
			item.IsChecked = false;
		}
	}

	private void OnZoomIn(object sender, RoutedEventArgs e)
	{
		A(1.2);
	}

	private void OnZoomOut(object sender, RoutedEventArgs e)
	{
		A(5.0 / 6.0);
	}

	private void OnZoomInput(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			OnZoomBlur(sender, e);
			Focus();
			e.Handled = true;
		}
	}

	private void OnZoomBlur(object sender, RoutedEventArgs e)
	{
		if (!(this.B.Text == (this.m_B * 100.0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN(), CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD()))
		{
			if (double.TryParse(this.B.Text.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()).Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && double.IsFinite(result) && result >= 10.0 && result <= 500.0)
			{
				this.m_f = 0;
				double? num = result / 100.0;
				A(null, num);
				Z();
			}
			this.B.Text = (this.m_B * 100.0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN(), CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD();
		}
	}

	private void OnWheel(object sender, MouseWheelEventArgs e)
	{
		if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
		{
			A((e.Delta > 0) ? 1.1 : 0.9090909090909091, e.GetPosition(this.a));
			e.Handled = true;
		}
	}

	protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
	{
		base.OnDpiChanged(oldDpi, newDpi);
		if (this.m_b != null)
		{
			this.m_b.Stop();
			this.m_b.Start();
			N();
		}
	}

	internal void z()
	{
		this.m_b.Cancel();
		this.m_b.Dispose();
		this.m_b = new CancellationTokenSource();
		InlineArray2<Task> buffer = default(InlineArray2<Task>);
		global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 0) = Closing;
		global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 1) = this.m_B.ContinueWith(delegate
		{
		}, TaskScheduler.Default);
		Closing = Task.WhenAll(global::c.g.A<InlineArray2<Task>, Task>(in buffer, 2));
		s();
		E();
		this.m_b.Stop();
		w();
		foreach (CancellationTokenSource value in this.m_A.Values)
		{
			value.Cancel();
		}
		this.m_A.Clear();
		M();
		PdfPageEditor A = this.m_A;
		if (A != null)
		{
			A.Changed -= OnEditorChanged;
			if (this.m_A.IsCompleted)
			{
				A.Dispose();
			}
			else
			{
				InlineArray2<Task> buffer2 = default(InlineArray2<Task>);
				global::c.g.a<InlineArray2<Task>, Task>(ref buffer2, 0) = Closing;
				global::c.g.a<InlineArray2<Task>, Task>(ref buffer2, 1) = this.m_A.ContinueWith(delegate
				{
					A.Dispose();
				}, TaskScheduler.Default);
				Closing = Task.WhenAll(global::c.g.A<InlineArray2<Task>, Task>(in buffer2, 2));
			}
			this.m_A = null;
		}
		this.m_a = Array.Empty<CBoard.Windows.Office.Pdf.SizeF>();
		this.m_B = null;
		this.a.Children.Clear();
		this.A.Children.Clear();
		this.m_A.Clear();
		this.m_a.Clear();
		Canvas canvas = this.a;
		Canvas canvas2 = this.a;
		double num = (this.A.Height = 0.0);
		double width = (canvas2.Height = num);
		canvas.Width = width;
		this.m_A = null;
		this.m_A = null;
		this.m_A = Array.Empty<CBoard.Windows.Office.Pdf.SizeF>();
		this.m_G = 0;
		this.m_b = null;
		x();
		this.a.Text = global::a.A.Tools_View;
		this.c.Text = global::a.A.Tools_OpenPdfHint;
		y();
		PdfiumDocument pdfiumDocument = this.m_A;
		if (pdfiumDocument != null)
		{
			this.m_A = null;
			InlineArray2<Task> buffer3 = default(InlineArray2<Task>);
			global::c.g.a<InlineArray2<Task>, Task>(ref buffer3, 0) = Closing;
			global::c.g.a<InlineArray2<Task>, Task>(ref buffer3, 1) = Task.Run((Action)pdfiumDocument.Dispose);
			Closing = Task.WhenAll(global::c.g.A<InlineArray2<Task>, Task>(in buffer3, 2));
		}
		this.b.Visibility = Visibility.Visible;
		H();
		base.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, (Action)delegate
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
			GC.Collect();
		});
	}

	public void Dispose()
	{
		if (!this.m_e)
		{
			this.m_e = true;
			z();
			this.m_b.Dispose();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_G)
		{
			this.m_G = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCO(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	internal Delegate A(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void A(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 1:
			((PdfWorkspace)P_1).PreviewKeyDown += OnKeyDown;
			((PdfWorkspace)P_1).Loaded += OnLoaded;
			((PdfWorkspace)P_1).Unloaded += OnUnloaded;
			break;
		case 2:
			this.d = (Button)P_1;
			this.d.Click += OnBack;
			break;
		case 3:
			this.a = (TextBlock)P_1;
			break;
		case 4:
			this.B = (TextBlock)P_1;
			break;
		case 5:
			this.A = (ContentControl)P_1;
			break;
		case 6:
			this.A = (StackPanel)P_1;
			break;
		case 7:
			this.E = (Button)P_1;
			this.E.Click += OnUndo;
			break;
		case 8:
			this.e = (Button)P_1;
			this.e.Click += OnRedo;
			break;
		case 9:
			this.a = (ContentControl)P_1;
			break;
		case 10:
			this.A = (ToolsBarButton)P_1;
			break;
		case 11:
			this.F = (Button)P_1;
			this.F.Click += OnShareLink;
			break;
		case 12:
			this.A = (Popup)P_1;
			this.A.Closed += OnSendPopupClosed;
			break;
		case 13:
			this.A = (RecipientPicker)P_1;
			break;
		case 14:
			this.f = (Button)P_1;
			this.f.Click += OnSaveAs;
			break;
		case 15:
			this.G = (Button)P_1;
			this.G.Click += OnSave;
			break;
		case 16:
			this.B = (ContentControl)P_1;
			break;
		case 17:
			((Grid)P_1).SizeChanged += OnSignatureSize;
			break;
		case 18:
			this.A = (ColumnDefinition)P_1;
			break;
		case 19:
			this.a = (Border)P_1;
			break;
		case 20:
			this.A = (ScrollViewer)P_1;
			this.A.ScrollChanged += OnThumbnailScroll;
			break;
		case 21:
			this.A = (Canvas)P_1;
			break;
		case 22:
			this.A = (Grid)P_1;
			break;
		case 23:
			this.A = (RowDefinition)P_1;
			break;
		case 24:
			this.B = (Border)P_1;
			break;
		case 25:
			this.a = (TextBox)P_1;
			this.a.KeyDown += OnPageInput;
			this.a.LostKeyboardFocus += OnPageBlur;
			break;
		case 26:
			this.b = (TextBlock)P_1;
			break;
		case 27:
			this.a = (StackPanel)P_1;
			break;
		case 28:
			this.g = (Button)P_1;
			this.g.Click += OnZoomOut;
			break;
		case 29:
			this.B = (TextBox)P_1;
			this.B.KeyDown += OnZoomInput;
			this.B.LostKeyboardFocus += OnZoomBlur;
			break;
		case 30:
			this.H = (Button)P_1;
			this.H.Click += OnZoomIn;
			break;
		case 31:
			this.b = (ContentControl)P_1;
			break;
		case 32:
			this.h = (Button)P_1;
			this.h.Click += OnFind;
			break;
		case 33:
			this.B = (StackPanel)P_1;
			break;
		case 34:
			this.b = (TextBox)P_1;
			this.b.TextChanged += OnFindText;
			break;
		case 35:
			this.C = (TextBlock)P_1;
			break;
		case 36:
			this.I = (Button)P_1;
			this.I.Click += OnPreviousHit;
			break;
		case 37:
			this.i = (Button)P_1;
			this.i.Click += OnNextHit;
			break;
		case 38:
			this.J = (Button)P_1;
			this.J.Click += OnCloseFind;
			break;
		case 39:
			this.a = (ScrollViewer)P_1;
			this.a.ScrollChanged += OnScroll;
			this.a.PreviewMouseWheel += OnWheel;
			this.a.SizeChanged += OnViewportSize;
			break;
		case 40:
			this.a = (Canvas)P_1;
			break;
		case 41:
			this.b = (Border)P_1;
			break;
		case 42:
			this.c = (TextBlock)P_1;
			break;
		case 43:
			this.j = (Button)P_1;
			this.j.Click += OnChoose;
			break;
		case 44:
			this.C = (Border)P_1;
			break;
		case 45:
			this.A = (ToolBar)P_1;
			this.A.PreviewKeyDown += OnDrawToolbarKey;
			break;
		case 46:
			this.a = (Grid)P_1;
			break;
		case 47:
			this.A = (WrapPanel)P_1;
			break;
		case 48:
			this.c = (Border)P_1;
			break;
		case 49:
			this.D = (TextBlock)P_1;
			break;
		case 50:
			this.B = (ScrollViewer)P_1;
			this.B.ScrollChanged += OnOrganizeScroll;
			this.B.SizeChanged += OnOrganizeSize;
			break;
		case 51:
			this.A = (PdfOrganizeCanvas)P_1;
			break;
		case 52:
			this.D = (Border)P_1;
			break;
		case 53:
			this.d = (TextBlock)P_1;
			break;
		case 54:
			this.K = (Button)P_1;
			this.K.Click += OnSnackUndo;
			break;
		case 55:
			this.C = (ContentControl)P_1;
			break;
		default:
			this.m_G = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(object P_0, MouseButtonEventArgs P_1)
	{
		TextBox textBox = this.m_A;
		if (textBox != null && !textBox.IsMouseOver)
		{
			d();
		}
	}

	[CompilerGenerated]
	private RadioButton A(string P_0, object? content, Action P_2)
	{
		RadioButton radioButton = new RadioButton
		{
			Content = content,
			GroupName = P_0,
			VerticalAlignment = VerticalAlignment.Center
		};
		radioButton.SetResourceReference(FrameworkElement.StyleProperty, P_0);
		radioButton.Checked += delegate
		{
			P_2();
		};
		this.A.Items.Add(radioButton);
		return radioButton;
	}

	[CompilerGenerated]
	private void aA()
	{
		Border border = new Border
		{
			Width = 1.0,
			Height = 20.0,
			Margin = new Thickness(4.0, 0.0, 4.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		this.A.Items.Add(border);
	}

	[CompilerGenerated]
	private global::a.p[] aa()
	{
		return this.m_A.Pages.Select(B).ToArray();
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		i();
	}

	[CompilerGenerated]
	private void aB()
	{
		A(delegate(int[] P_0)
		{
			this.m_A.Rotate(P_0, -90);
		});
	}

	[CompilerGenerated]
	private void A(int[] P_0)
	{
		this.m_A.Rotate(P_0, -90);
	}

	[CompilerGenerated]
	private void ab()
	{
		A(delegate(int[] P_0)
		{
			this.m_A.Rotate(P_0, 90);
		});
	}

	[CompilerGenerated]
	private void a(int[] P_0)
	{
		this.m_A.Rotate(P_0, 90);
	}

	[CompilerGenerated]
	private void aC()
	{
		A((Action)delegate
		{
			this.m_A.InsertBlank(this.m_A.Pages.LastOrDefault(-1) + 1);
		});
	}

	[CompilerGenerated]
	private void ac()
	{
		this.m_A.InsertBlank(this.m_A.Pages.LastOrDefault(-1) + 1);
	}

	[CompilerGenerated]
	private Button a(Action P_0)
	{
		Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
		button.Margin = new Thickness(4.0, 0.0, 0.0, 6.0);
		this.A.Children.Add(button);
		return button;
	}

	[CompilerGenerated]
	internal static void A(Button P_0, string P_1, string? icon = null)
	{
		if (icon == null)
		{
			P_0.Content = P_1;
		}
		else
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			Border border = A(icon, 15.0, 2.2);
			border.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
			stackPanel.Children.Add(border);
			stackPanel.Children.Add(global::a.Z.A(P_1, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
			P_0.Content = stackPanel;
		}
		A((DependencyObject)P_0, P_1);
	}

	[CompilerGenerated]
	private void aD()
	{
		this.m_A.Undo();
	}

	[CompilerGenerated]
	private void ad()
	{
		this.m_A.Redo();
	}

	[CompilerGenerated]
	private void aE()
	{
		this.m_A.Undo();
	}

	[CompilerGenerated]
	private void ae()
	{
		this.m_A.Undo();
	}

	[CompilerGenerated]
	private void aF()
	{
		this.m_A.Redo();
	}

	[CompilerGenerated]
	private bool af()
	{
		return this.A.IsOpen;
	}

	[CompilerGenerated]
	private void aG()
	{
		if (!this.A.IsOpen)
		{
			OnSendFile(this.A, new RoutedEventArgs());
		}
	}

	[CompilerGenerated]
	private void ag()
	{
		this.A.IsOpen = false;
	}

	[CompilerGenerated]
	private void A(IReadOnlyList<global::A.v> P_0)
	{
		this.A.IsOpen = false;
		A(delegate(string arg)
		{
			Sharing?.Send(arg, P_0);
		});
	}

	[CompilerGenerated]
	private void aH()
	{
		this.A.IsOpen = false;
		Sharing?.SignIn();
	}

	[CompilerGenerated]
	private void D(string P_0)
	{
		Sharing?.ShareLink(P_0);
	}

	[CompilerGenerated]
	private void ah()
	{
		A(this.C.Visibility != Visibility.Visible);
	}

	[CompilerGenerated]
	private void aI()
	{
		A(false);
	}

	[CompilerGenerated]
	internal static void A(string P_0, string P_1, ref L P_2)
	{
		int count = P_2.A.RowDefinitions.Count;
		P_2.A.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		TextBlock textBlock = global::a.Z.A(P_0, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock.Margin = new Thickness(0.0, 0.0, 12.0, 4.0);
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		Grid.SetRow(textBlock, count);
		P_2.A.Children.Add(textBlock);
		TextBlock textBlock2 = global::a.Z.A(P_1, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
		textBlock2.Margin = new Thickness(0.0, 0.0, 0.0, 4.0);
		if (P_0 == global::a.A.Tools_SigSerial)
		{
			textBlock2.FontFamily = new System.Windows.Media.FontFamily(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCr());
			textBlock2.FontSize = 11.5;
		}
		Grid.SetRow(textBlock2, count);
		Grid.SetColumn(textBlock2, 1);
		P_2.A.Children.Add(textBlock2);
	}

	[CompilerGenerated]
	private void a(object? _, EventArgs P_1)
	{
		this.m_a.Stop();
		SearchTask = c(this.b.Text);
	}

	[CompilerGenerated]
	private void B(object? _, EventArgs P_1)
	{
		if (this.m_E && SelectionTask.IsCompleted)
		{
			this.m_E = false;
			SelectionTask = A(this.m_F, this.m_B, this.m_b);
			if (Mouse.LeftButton != MouseButtonState.Pressed)
			{
				this.m_B.Stop();
			}
		}
	}

	[CompilerGenerated]
	private void A(object P_0, KeyboardFocusChangedEventArgs P_1)
	{
		this.m_C = this.a.Text;
	}

	[CompilerGenerated]
	private void b(object? _, EventArgs P_1)
	{
		this.m_b.Stop();
		N();
	}

	[CompilerGenerated]
	private void d(int P_0)
	{
		this.m_A(P_0 switch
		{
			1 => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ(), 
			0 => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), 
			_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS(), 
		});
	}

	[CompilerGenerated]
	private void E(int P_0)
	{
		this.m_f = P_0 + 1;
		A((System.Windows.Point?)null, (double?)null);
	}

	[CompilerGenerated]
	private void ai()
	{
		FrameworkElement[] array = new FrameworkElement[6] { this.d, this.G, this.f, this.h, this.A, this.b };
		for (int i = 0; i < array.Length; i++)
		{
			A((DependencyObject)array[i]);
		}
	}

	[CompilerGenerated]
	internal static void A(DependencyObject P_0)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(P_0); i++)
		{
			A(VisualTreeHelper.GetChild(P_0, i));
		}
		if (P_0 is UIElement uIElement)
		{
			uIElement.InvalidateMeasure();
		}
	}
}

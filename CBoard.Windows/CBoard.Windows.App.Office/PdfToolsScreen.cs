using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using CBoard.Windows.Office;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Excel;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using CBoard.Windows.Office.Pictures;
using CBoard.Windows.Office.Word;
using a;
using b;

namespace CBoard.Windows.App.Office;

internal sealed class PdfToolsScreen : UserControl, IDisposable, IComponentConnector
{
	private sealed class A : Grid
	{
		private sealed class A : FrameworkElementAutomationPeer
		{
			public A(PdfToolsScreen.A owner)
				: base(owner)
			{
			}

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.Group;
			}

			protected override string GetClassNameCore()
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTX();
			}
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}
	}

	private sealed class a(FrameworkElement target, bool picture) : Adorner(this.A)
	{
		[CompilerGenerated]
		private FrameworkElement A = target;

		[CompilerGenerated]
		private bool A = picture;

		protected override void OnRender(DrawingContext drawing)
		{
			base.IsHitTestVisible = false;
			Pen pen = new Pen((Brush)this.target.FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs()), 3.0)
			{
				StartLineCap = PenLineCap.Round,
				EndLineCap = PenLineCap.Round
			};
			drawing.DrawLine(pen, picture ? new Point(-7.0, 0.0) : new Point(16.0, 0.0), picture ? new Point(-7.0, 150.0) : new Point(this.target.ActualWidth - 16.0, 0.0));
		}
	}

	private sealed class B : Border
	{
		private sealed class A : FrameworkElementAutomationPeer
		{
			public A(B owner)
				: base(owner)
			{
			}

			protected override string GetClassNameCore()
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKM();
			}

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.ListItem;
			}
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}
	}

	[CompilerGenerated]
	private static class b
	{
		public static Action A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class C
	{
		public static readonly C A = new C();

		public static Func<global::a.S, bool> A;

		public static Func<global::a.S, string> A;

		public static Func<global::a.S, int> A;

		public static Func<global::a.S, bool> a;

		public static Func<global::a.S, string> a;

		public static Func<global::a.S, string> B;

		public static Func<global::a.S, bool> B;

		public static Func<OfficeJob, bool> A;

		public static Func<global::a.S, bool> b;

		public static Func<global::a.S, string> b;

		public static Func<global::a.S, bool> C;

		public static Func<global::a.S, bool> c;

		public static Func<global::a.S, bool> D;

		public static Func<OfficeJob, bool> a;

		public static Func<OfficeJob, CompressResult> A;

		public static Func<CompressResult, bool> A;

		public static Func<CompressResult, long> A;

		public static Func<CompressResult, long> a;

		public static Func<OfficeJob, bool> B;

		public static Func<OfficeJob, bool> b;

		public static Func<OfficeJob, bool> C;

		public static Func<global::a.S, bool> d;

		public static Func<global::a.S, string> C;

		public static Func<global::a.S, string> c;

		public static Func<string, string[]> A;

		public static Func<OfficeJob, bool> c;

		public static Func<OfficeJob, IEnumerable<string>> A;

		public static Func<global::a.S, string> D;

		public static Func<global::a.S, string> d;

		public static Func<global::a.S, int> a;

		public static Func<global::a.S, bool> E;

		public static Func<global::a.S, string> E;

		public static Func<global::a.S, string> e;

		public static Func<global::a.S, bool> e;

		public static Func<global::a.S, string> F;

		public static Func<global::a.S, string> f;

		public static Func<global::a.S, bool> F;

		public static Func<global::a.S, string> G;

		public static Func<global::a.S, string> g;

		public static Func<string, string[]> a;

		internal bool A(global::a.S P_0)
		{
			return !P_0.Error.HasValue;
		}

		internal string a(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal int B(global::a.S P_0)
		{
			return P_0.Pages;
		}

		internal bool b(global::a.S P_0)
		{
			if (!P_0.Error.HasValue)
			{
				return !P_0.PreviewError.HasValue;
			}
			return false;
		}

		internal string C(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string c(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal bool D(global::a.S P_0)
		{
			return P_0.HadSignatures;
		}

		internal bool A(OfficeJob P_0)
		{
			if (P_0 != null && P_0.Status == JobStatus.Done && P_0.Result is CompressResult compressResult)
			{
				return !compressResult.KeptOriginal;
			}
			return false;
		}

		internal bool d(global::a.S P_0)
		{
			return !P_0.Error.HasValue;
		}

		internal string E(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal bool e(global::a.S P_0)
		{
			return PdfToolsScreen.A(P_0.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW();
		}

		internal bool F(global::a.S P_0)
		{
			return PdfToolsScreen.A(P_0.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW();
		}

		internal bool f(global::a.S P_0)
		{
			return PdfToolsScreen.B(P_0.Path);
		}

		internal bool a(OfficeJob P_0)
		{
			if (P_0.Status == JobStatus.Done)
			{
				return P_0.Result is CompressResult;
			}
			return false;
		}

		internal CompressResult B(OfficeJob P_0)
		{
			return (CompressResult)P_0.Result;
		}

		internal bool A(CompressResult P_0)
		{
			return !P_0.KeptOriginal;
		}

		internal long a(CompressResult P_0)
		{
			return P_0.Before;
		}

		internal long B(CompressResult P_0)
		{
			if (!P_0.KeptOriginal)
			{
				return P_0.After;
			}
			return P_0.Before;
		}

		internal bool b(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			if ((uint)(status - 2) <= 2u)
			{
				return true;
			}
			return false;
		}

		internal bool C(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			if ((uint)(status - 3) <= 1u)
			{
				return true;
			}
			return false;
		}

		internal bool c(OfficeJob P_0)
		{
			if (P_0.Status == JobStatus.Done)
			{
				return P_0.Outputs.Count > 0;
			}
			return false;
		}

		internal bool G(global::a.S P_0)
		{
			return !P_0.Error.HasValue;
		}

		internal string g(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string H(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string[] A(string P_0)
		{
			return new string[1] { P_0 };
		}

		internal bool D(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			if ((uint)(status - 3) <= 1u)
			{
				return true;
			}
			return false;
		}

		internal IEnumerable<string> d(OfficeJob P_0)
		{
			return P_0.Outputs;
		}

		internal string h(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string I(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal int i(global::a.S P_0)
		{
			return P_0.Rotation;
		}

		internal bool J(global::a.S P_0)
		{
			return P_0.Password != null;
		}

		internal string j(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string K(global::a.S P_0)
		{
			return P_0.Password;
		}

		internal bool k(global::a.S P_0)
		{
			return P_0.Password != null;
		}

		internal string L(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string l(global::a.S P_0)
		{
			return P_0.Password;
		}

		internal bool M(global::a.S P_0)
		{
			return P_0.Password != null;
		}

		internal string m(global::a.S P_0)
		{
			return P_0.Path;
		}

		internal string N(global::a.S P_0)
		{
			return P_0.Password;
		}

		internal string[] a(string P_0)
		{
			return new string[1] { P_0 };
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public Guid A;

		internal bool A(OfficeJob P_0)
		{
			return P_0.BatchId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public global::a.S A;

		internal global::B.b A()
		{
			return global::B.C.B(this.A.Path);
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public PdfToolsScreen A;

		public TextBlock A;

		internal void A(int P_0)
		{
			this.A.m_A = ((P_0 == 0) ? WordMergeMode.PageBreak : WordMergeMode.NewSection);
			this.A.Text = global::B.C.A(this.A.m_A);
		}

		internal void A(string? P_0)
		{
			this.A.m_B = P_0;
			this.A.e();
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public OfficeJob A;

		internal bool A(OfficeJob P_0)
		{
			bool flag = P_0.BatchId == this.A.BatchId;
			if (flag)
			{
				JobStatus status = P_0.Status;
				bool flag2 = (uint)status <= 1u;
				flag = flag2;
			}
			return flag;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public OfficeJob A;

		public global::a.S A;

		internal bool A(OfficeJob P_0)
		{
			if (P_0.BatchId == this.A.BatchId && P_0.Inputs.Count == 1)
			{
				return P_0.Inputs[0] == this.A.Path;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public string A;

		internal bool A(global::a.S P_0)
		{
			return P_0.Path.Equals(this.A, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public ExcelMergeMode A;

		public PdfToolsScreen A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.CurrentJob = null;
			PdfToolsScreen pdfToolsScreen = this.A;
			MergeExcelOptions mergeExcelOptions = this.A.m_A._003CClone_003E_0024();
			mergeExcelOptions.Mode = this.A;
			pdfToolsScreen.m_A = mergeExcelOptions;
			this.A.e();
			this.A.A(this.A);
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			Key key = P_1.Key;
			if ((uint)(key - 23) <= 3u)
			{
				this.A.CurrentJob = null;
				PdfToolsScreen pdfToolsScreen = this.A;
				MergeExcelOptions mergeExcelOptions = this.A.m_A._003CClone_003E_0024();
				mergeExcelOptions.Mode = ((this.A == ExcelMergeMode.KeepSheets) ? ExcelMergeMode.StackRows : ExcelMergeMode.KeepSheets);
				pdfToolsScreen.m_A = mergeExcelOptions;
				this.A.e();
				this.A.A(this.A.m_A.Mode);
				P_1.Handled = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public TextBlock A;

		public CheckBox A;

		public PdfToolsScreen A;

		internal void A(int P_0)
		{
			this.A.CurrentJob = null;
			PdfToolsScreen pdfToolsScreen = this.A;
			MergeExcelOptions mergeExcelOptions = this.A.m_A._003CClone_003E_0024();
			mergeExcelOptions.HeaderRow = Math.Clamp(this.A.m_A.HeaderRow + P_0, 1, 1048576);
			pdfToolsScreen.m_A = mergeExcelOptions;
			this.A.Text = this.A.m_A.HeaderRow.ToString(CultureInfo.CurrentCulture);
			this.A.B();
		}

		internal void A()
		{
			A(-1);
		}

		internal void a()
		{
			A(1);
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			Key key = P_1.Key;
			if ((uint)(key - 23) <= 3u)
			{
				key = P_1.Key;
				bool flag = (uint)(key - 24) <= 1u;
				A(flag ? 1 : (-1));
				P_1.Handled = true;
			}
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.CurrentJob = null;
			PdfToolsScreen pdfToolsScreen = this.A;
			MergeExcelOptions mergeExcelOptions = this.A.m_A._003CClone_003E_0024();
			mergeExcelOptions.SourceColumn = this.A.IsChecked == true;
			pdfToolsScreen.m_A = mergeExcelOptions;
			this.A.B();
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public global::a.S A;

		public PdfToolsScreen A;

		internal Task<int> A(string? password)
		{
			return Task.Run((Func<int>)new H
			{
				A = this,
				A = password
			}.A);
		}

		internal Task<string?> A(bool P_0)
		{
			if (this.A.m_b)
			{
				return Task.FromResult<string>(null);
			}
			PdfPasswordDialog pdfPasswordDialog = new PdfPasswordDialog(Window.GetWindow(this.A), this.A.Path, P_0);
			return Task.FromResult((pdfPasswordDialog.ShowDialog() == true) ? pdfPasswordDialog.Password : null);
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public string A;

		public g A;

		internal int A()
		{
			using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(this.A.A.Path, this.A);
			if (this.A.A.ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX())
			{
				this.A.A.HadSignatures = PdfCompressor.HasDigitalSignatures(this.A.A.Path, this.A);
			}
			return pdfiumDocument.PageCount;
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public Guid A;

		internal bool A(OfficeJob P_0)
		{
			return P_0.BatchId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public OfficeJob A;

		internal bool A(global::a.S P_0)
		{
			return P_0.Path == this.A.Inputs[0];
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public Exception A;

		internal bool A(global::a.S P_0)
		{
			if (this.A is OfficeException ex)
			{
				return string.Equals(System.IO.Path.GetFullPath(P_0.Path), ex.FilePath, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public PdfCompressionLevel A;

		public PdfToolsScreen A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_A = this.A;
			this.A.i();
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public StackPanel A;

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.Clip = new RectangleGeometry(new Rect(this.A.RenderSize), 20.0, 20.0);
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public global::a.S A;

		public PdfToolsScreen A;

		internal void A(global::a.m P_0)
		{
			this.A.B(this.A);
		}

		internal void A()
		{
			this.A.a(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public OfficeJob A;

		public PdfToolsScreen A;

		internal void A(global::a.m P_0)
		{
			this.A.A(this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class L
	{
		public string A;

		public PdfToolsScreen A;

		internal void A(string P_0)
		{
			this.A.m_A.A(P_0, new global::A.f<string>(this.A), false);
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public PdfToolsScreen A;

		public global::a.S A;

		public Border A;

		public B A;

		internal void A()
		{
			this.A.A(this.A, -90);
		}

		internal void a()
		{
			this.A.A(this.A, 90);
		}

		internal void B()
		{
			this.A.B(this.A);
		}

		internal void b()
		{
			this.A.a(this.A);
		}

		internal void C()
		{
			this.A.Opacity = ((this.A.IsMouseOver || (this.A.IsKeyboardFocusWithin && InputManager.Current.MostRecentInputDevice is KeyboardDevice)) ? 1 : 0);
		}

		internal void A(object P_0, MouseEventArgs P_1)
		{
			C();
		}

		internal void a(object P_0, MouseEventArgs P_1)
		{
			C();
		}

		internal void A(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			C();
		}

		internal void A(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			C();
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Delete && P_1.OriginalSource == this.A)
			{
				this.A.B(this.A);
				P_1.Handled = true;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct M
	{
		public StackPanel A;
	}

	[CompilerGenerated]
	private sealed class m
	{
		public string A;

		internal void A()
		{
			global::a.Z.A(this.A, false);
		}

		internal void a()
		{
			global::a.Z.A(this.A, true);
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public PdfToolsScreen A;

		public FrameworkElement A;

		public Point? A;

		public global::a.S A;

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			if (!this.A.Busy && !PdfToolsScreen.A(P_1.OriginalSource as DependencyObject, (DependencyObject)this.A))
			{
				this.A = P_1.GetPosition(this.A);
				this.A.Focus();
			}
		}

		internal void a(object P_0, MouseButtonEventArgs P_1)
		{
			this.A = null;
		}

		internal void A(object P_0, MouseEventArgs P_1)
		{
			if (this.A.Busy || !this.A.HasValue)
			{
				return;
			}
			Point valueOrDefault = this.A.GetValueOrDefault();
			if (P_1.LeftButton != MouseButtonState.Pressed)
			{
				return;
			}
			Point position = P_1.GetPosition(this.A);
			if (Math.Abs(position.X - valueOrDefault.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(position.Y - valueOrDefault.Y) < SystemParameters.MinimumVerticalDragDistance)
			{
				return;
			}
			this.A = null;
			PdfToolsScreen.A(this.A, true);
			try
			{
				DragDrop.DoDragDrop(this.A, new DataObject(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqD(), this.A), DragDropEffects.Move);
			}
			finally
			{
				PdfToolsScreen.A(this.A, false);
				this.A.C();
			}
		}

		internal void A(object P_0, DragEventArgs P_1)
		{
			if (P_1.Data.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqD()))
			{
				P_1.Effects = ((!this.A.Busy) ? DragDropEffects.Move : DragDropEffects.None);
				this.A.A(this.A);
				P_1.Handled = true;
			}
		}

		internal void a(object P_0, DragEventArgs P_1)
		{
			this.A.C();
		}

		internal void B(object P_0, DragEventArgs P_1)
		{
			if (!this.A.Busy && P_1.Data.GetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqD()) is global::a.S s)
			{
				this.A.C();
				this.A.a(s, this.A.State.Inputs.IndexOf(this.A));
				P_1.Handled = true;
			}
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			Key key = ((P_1.Key == Key.System) ? P_1.SystemKey : P_1.Key);
			bool flag = this.A.Busy || !Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);
			if (!flag)
			{
				bool flag2 = ((key == Key.Left || key == Key.Right) ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				this.A.a(this.A, this.A.State.Inputs.IndexOf(this.A) + ((key != Key.Left) ? 1 : (-1)));
				P_1.Handled = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class n
	{
		public global::a.S A;

		internal bool A(FrameworkElement P_0)
		{
			return P_0.Tag == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class O
	{
		public PdfToolsScreen A;

		public int A;

		internal void A()
		{
			this.A.State.A(this.A, Keyboard.Modifiers.HasFlag(ModifierKeys.Control), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
			this.A.D();
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.c();
		}
	}

	[CompilerGenerated]
	private sealed class o
	{
		public StackPanel A;

		public FrameworkElement A;

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.Width = Math.Min(420.0, this.A.ActualWidth);
		}
	}

	[CompilerGenerated]
	private sealed class P
	{
		public double A;

		public Border A;

		public Border a;

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.Width = a.ActualWidth * this.A;
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public Panel A;

		public PdfToolsScreen A;

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			if (P_1.OriginalSource == this.A && this.A.State.Selected.Count != 0)
			{
				this.A.State.Selected.Clear();
				this.A.D();
				P_1.Handled = true;
			}
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape && this.A.State.Selected.Count != 0)
			{
				this.A.State.Selected.Clear();
				this.A.D();
				P_1.Handled = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public PdfToolsScreen A;

		public OfficeJob A;

		public string A;

		internal void A()
		{
			this.A.m_A.A(this.A);
		}

		internal void a()
		{
			global::a.Z.A(this.A, false);
		}

		internal void B()
		{
			global::a.Z.A(this.A, true);
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public ContentControl A;

		public Q A;

		internal void A()
		{
			if (!this.A.A.m_b && this.A.A.m_A == this.A)
			{
				this.A.UpdateLayout();
				this.A.BringIntoView();
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public PdfToolsScreen A;

		public int[] A;

		internal void A(string P_0)
		{
			this.A.m_C = P_0;
			this.A.i();
		}

		internal void A(int P_0)
		{
			this.A.m_B = P_0;
			this.A.e();
		}

		internal void a(int P_0)
		{
			PdfToolsScreen pdfToolsScreen = this.A;
			PdfToPicturesOptions pdfToPicturesOptions = this.A.m_A._003CClone_003E_0024();
			pdfToPicturesOptions.Format = (PictureFormat)P_0;
			pdfToolsScreen.m_A = pdfToPicturesOptions;
			this.A.e();
		}

		internal void B(int P_0)
		{
			PdfToolsScreen pdfToolsScreen = this.A;
			PdfToPicturesOptions pdfToPicturesOptions = this.A.m_A._003CClone_003E_0024();
			pdfToPicturesOptions.Dpi = this.A[P_0];
			pdfToolsScreen.m_A = pdfToPicturesOptions;
			this.A.e();
		}
	}

	[CompilerGenerated]
	private sealed class r
	{
		public TextBox A;

		public PdfToolsScreen A;

		internal void A(int P_0)
		{
			int result;
			int num = ((!int.TryParse(this.A.m_c, NumberStyles.None, CultureInfo.InvariantCulture, out result)) ? 1 : result);
			this.A.Text = Math.Clamp((long)num + (long)P_0, 1L, 2147483647L).ToString(CultureInfo.InvariantCulture);
		}

		internal void A()
		{
			A(-1);
		}

		internal void a()
		{
			A(1);
		}
	}

	[CompilerGenerated]
	private sealed class S
	{
		public Action<string> A;

		public TextBox A;

		internal void A(object P_0, TextChangedEventArgs P_1)
		{
			this.A(this.A.Text);
		}
	}

	[CompilerGenerated]
	private sealed class s
	{
		public OfficeJob A;

		internal bool A(OfficeJob P_0)
		{
			return P_0.BatchId == this.A.BatchId;
		}
	}

	[CompilerGenerated]
	private sealed class T
	{
		public global::a.S A;

		internal bool A(OfficeJob P_0)
		{
			return P_0.Inputs[0] == this.A.Path;
		}
	}

	[CompilerGenerated]
	private sealed class t
	{
		public PdfToolsScreen A;

		public OfficeJob A;

		public global::a.S A;

		internal void A()
		{
			this.A.m_A.Retry(this.A.Id);
		}

		internal void a()
		{
			this.A.a(this.A);
		}

		internal void B()
		{
			this.A.e(this.A);
		}

		internal void b()
		{
			this.A.e(this.A);
		}

		internal void C()
		{
			this.A.m_A.Cancel(this.A.Id);
		}

		internal void c()
		{
			this.A.m_A.Retry(this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class U
	{
		public Border A;

		public Border a;

		public double A;

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.Width = a.ActualWidth * this.A;
		}
	}

	[CompilerGenerated]
	private sealed class u
	{
		public string A;

		internal void A()
		{
			global::a.Z.A(this.A, false);
		}

		internal void a()
		{
			global::a.Z.A(this.A, true);
		}
	}

	[CompilerGenerated]
	private sealed class V
	{
		public string[] A;

		public PdfToolsScreen A;

		internal void A()
		{
			this.A.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(), this.A, false);
		}
	}

	private PdfCompressionLevel m_A = PdfCompressionLevel.Medium;

	private MergeExcelOptions m_A = new MergeExcelOptions();

	private CancellationTokenSource m_A = new CancellationTokenSource();

	private ExcelMergePreview? m_A;

	private StackPanel? m_A;

	private bool m_A;

	[CompilerGenerated]
	private Task m_A = Task.CompletedTask;

	private const string m_A = "CBoard.Office.ToolInput";

	private readonly Dictionary<int, (ToggleButton Button, Image Image)> m_A = new Dictionary<int, (ToggleButton, Image)>();

	private readonly HashSet<int> m_A = new HashSet<int>();

	private a? m_A;

	private bool m_a;

	private ContentControl? m_A;

	private WrapPanel? m_A;

	private int m_A;

	private bool m_B;

	private WordMergeMode m_A;

	private readonly ToolsHost m_A;

	private readonly JobRunner m_A;

	[CompilerGenerated]
	private readonly string m_a;

	[CompilerGenerated]
	private readonly global::a.s m_A;

	[CompilerGenerated]
	private Task m_a = Task.CompletedTask;

	[CompilerGenerated]
	private OfficeJob? m_A;

	private readonly List<string> m_A = new List<string>();

	private readonly Dictionary<global::a.S, global::a.m> m_A = new Dictionary<global::a.S, global::a.m>();

	private readonly Dictionary<global::a.S, TextBlock> m_A = new Dictionary<global::a.S, TextBlock>();

	private readonly Dictionary<global::a.S, BitmapSource> m_A = new Dictionary<global::a.S, BitmapSource>();

	private readonly global::B.B m_A = new global::B.B();

	private CancellationTokenSource m_a = new CancellationTokenSource();

	private bool m_b;

	private int m_a;

	private string? m_B;

	private string? m_b;

	private PicturesToPdfOptions m_A = new PicturesToPdfOptions();

	private PdfToPicturesOptions m_A = new PdfToPicturesOptions();

	private int m_B;

	private string m_C = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abG();

	private SplitPdfMode m_A;

	private string m_c = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abg();

	private TextBlock? m_A;

	private TextBlock? m_a;

	private WrapPanel? m_a;

	private int m_b;

	private bool m_C;

	internal ScrollViewer A;

	internal Grid A;

	internal StackPanel a;

	internal StackPanel B;

	internal ContentControl a;

	internal WrapPanel B;

	internal StackPanel b;

	internal StackPanel C;

	internal DockPanel A;

	internal TextBlock B;

	internal Button A;

	internal TextBlock b;

	internal StackPanel c;

	internal Border A;

	internal Grid a;

	internal DockPanel a;

	internal Button a;

	internal StackPanel D;

	internal TextBlock C;

	private bool m_c;

	internal Task PreviewLoading
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = task;
		}
	}

	private string TargetName => this.m_A switch
	{
		1 => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS(), 
		2 => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), 
		_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs(), 
	};

	private global::a.S[] Runnable => State.Inputs.Where((global::a.S P_0) => !P_0.Error.HasValue && !c(P_0)).ToArray();

	private OfficeJob[] BatchJobs
	{
		get
		{
			OfficeJob A = CurrentJob;
			if (A == null)
			{
				return Array.Empty<OfficeJob>();
			}
			return this.m_A.Jobs.Where((OfficeJob P_0) => P_0.BatchId == A.BatchId).ToArray();
		}
	}

	internal bool BatchFinished
	{
		get
		{
			if (CurrentJob != null)
			{
				return !Running;
			}
			return false;
		}
	}

	private bool ManyCompressed
	{
		get
		{
			if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA() && State.Inputs.Count > 1 && BatchFinished)
			{
				return BatchJobs.Any((OfficeJob P_0) => P_0 != null && P_0.Status == JobStatus.Done && P_0.Result is CompressResult compressResult && !compressResult.KeptOriginal);
			}
			return false;
		}
	}

	internal string ToolId
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
	}

	internal global::a.s State
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	internal Task Loading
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

	internal OfficeJob? CurrentJob
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = officeJob;
		}
	}

	private bool IsPictureTool
	{
		get
		{
			string toolId = ToolId;
			if (toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() || toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA())
			{
				return true;
			}
			return false;
		}
	}

	private bool IsCompress
	{
		get
		{
			string toolId = ToolId;
			if (toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX() || toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA())
			{
				return true;
			}
			return false;
		}
	}

	private bool OneJobPerFile
	{
		get
		{
			bool flag = IsCompress;
			if (!flag)
			{
				string toolId = ToolId;
				bool flag2 = ((toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() || toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()) ? true : false);
				flag = flag2;
			}
			return flag;
		}
	}

	private bool Running
	{
		get
		{
			OfficeJob A = CurrentJob;
			if (A != null)
			{
				return this.m_A.Jobs.Any(delegate(OfficeJob P_0)
				{
					bool flag = P_0.BatchId == A.BatchId;
					if (flag)
					{
						JobStatus status = P_0.Status;
						bool flag2 = (uint)status <= 1u;
						flag = flag2;
					}
					return flag;
				});
			}
			return false;
		}
	}

	private bool Busy
	{
		get
		{
			if (!Running)
			{
				return this.m_a > 0;
			}
			return true;
		}
	}

	private bool IsMerge
	{
		get
		{
			string toolId = ToolId;
			if (toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo() || toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi() || toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())
			{
				return true;
			}
			return false;
		}
	}

	private bool CompressDone
	{
		get
		{
			if (IsCompress && State.Inputs.Count == 1)
			{
				OfficeJob? currentJob = CurrentJob;
				if (currentJob == null)
				{
					return false;
				}
				return currentJob.Status == JobStatus.Done;
			}
			return false;
		}
	}

	private bool HasResultCard
	{
		get
		{
			bool flag = IsMerge;
			bool flag2;
			if (flag)
			{
				JobStatus? jobStatus = CurrentJob?.Status;
				if (jobStatus.HasValue)
				{
					JobStatus valueOrDefault = jobStatus.GetValueOrDefault();
					if ((uint)(valueOrDefault - 2) <= 1u)
					{
						flag2 = true;
						goto IL_0048;
					}
				}
				flag2 = false;
				goto IL_0048;
			}
			goto IL_004a;
			IL_0048:
			flag = flag2;
			goto IL_004a;
			IL_004a:
			if (!flag)
			{
				return CompressDone;
			}
			return true;
		}
	}

	private void A()
	{
		TextBlock textBlock = global::a.Z.A(global::a.A.Tools_CompressLevel, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), FontWeights.SemiBold);
		textBlock.Margin = new Thickness(4.0, 4.0, 0.0, 10.0);
		this.c.Children.Add(textBlock);
		A a = new A
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
		};
		AutomationProperties.SetName(a, global::a.A.Tools_CompressLevel);
		for (int i = 0; i < 5; i++)
		{
			a.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = ((i % 2 == 0) ? new GridLength(1.0, GridUnitType.Star) : new GridLength(10.0))
			});
		}
		PdfCompressionLevel[] values = Enum.GetValues<PdfCompressionLevel>();
		foreach (PdfCompressionLevel A in values)
		{
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(global::a.Z.A(global::a.L.a(A), 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
			string text;
			string text2;
			string text3;
			if (IsPictureTool)
			{
				(text, text2, text3) = this.a(A);
			}
			else
			{
				string text4 = A switch
				{
					PdfCompressionLevel.Light => global::a.A.Tools_CompressLightHint, 
					PdfCompressionLevel.Medium => global::a.A.Tools_CompressMediumHint, 
					_ => global::a.A.Tools_CompressStrongHint, 
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBc());
				defaultInterpolatedStringHandler.AppendFormatted(global::a.L.A(A));
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD());
				string text5 = defaultInterpolatedStringHandler.ToStringAndClear();
				text3 = text5;
				text2 = null;
				text = text4;
			}
			TextBlock textBlock2 = global::a.Z.A(text, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			textBlock2.LineHeight = 18.125;
			textBlock2.Margin = new Thickness(0.0, 4.0, 0.0, 4.0);
			stackPanel.Children.Add(textBlock2);
			if (text2 != null)
			{
				TextBlock textBlock3 = global::a.Z.A(text2, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ(), FontWeights.SemiBold);
				Typography.SetNumeralAlignment(textBlock3, FontNumeralAlignment.Tabular);
				textBlock3.Margin = new Thickness(0.0, 0.0, 0.0, 4.0);
				stackPanel.Children.Add(textBlock3);
			}
			stackPanel.Children.Add(global::a.Z.A(text3, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), FontWeights.Bold));
			RadioButton radioButton = new RadioButton
			{
				Content = stackPanel,
				GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBd(),
				IsChecked = (A == this.m_A)
			};
			radioButton.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBd());
			AutomationProperties.SetName(radioButton, global::a.L.a(A));
			AutomationProperties.SetHelpText(radioButton, text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + ((text2 == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : (text2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA())) + text3);
			radioButton.Checked += delegate
			{
				this.m_A = A;
				this.i();
			};
			Grid.SetColumn(radioButton, (int)A * 2);
			a.Children.Add(radioButton);
		}
		this.c.Children.Add(a);
		if (IsPictureTool)
		{
			L();
		}
	}

	private void A(OfficeJob P_0)
	{
		CompressResult compressResult = (CompressResult)P_0.Result;
		object options = P_0.Options;
		PdfCompressionLevel pdfCompressionLevel = ((!(options is CompressPictureOptions compressPictureOptions)) ? ((CompressPdfOptions)options).Level : compressPictureOptions.Level);
		PdfCompressionLevel pdfCompressionLevel2 = pdfCompressionLevel;
		string fileName = System.IO.Path.GetFileName(P_0.Inputs[0]);
		M m = default(M);
		m.A = new StackPanel
		{
			Margin = new Thickness(20.0)
		};
		DockPanel dockPanel = new DockPanel();
		Border border = global::a.Z.A(compressResult.KeptOriginal ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU(), 18.0, compressResult.KeptOriginal ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBE(), 18.0, compressResult.KeptOriginal ? 2.0 : 2.4);
		border.Background = Brushes.Transparent;
		((FrameworkElement)border.Child).Width = 18.0;
		((FrameworkElement)border.Child).Height = 18.0;
		border.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		dockPanel.Children.Add(border);
		dockPanel.Children.Add(global::a.Z.A((!compressResult.KeptOriginal) ? global::a.A.A(IsPictureTool ? global::a.A.Tools_PictureSmaller : global::a.A.Tools_CompressSmaller, fileName) : (IsPictureTool ? global::a.A.Tools_PictureNoGain : global::a.A.Tools_CompressNoGain), 15.0, (compressResult.KeptOriginal && IsPictureTool) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
		m.A.Children.Add(dockPanel);
		if (compressResult.KeptOriginal)
		{
			PdfToolsScreen.A(global::a.Z.A(IsPictureTool ? this.A(fileName, compressResult.Before) : global::a.L.A(fileName, compressResult.Before, pdfCompressionLevel2), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null), ref m);
		}
		else
		{
			TextBlock textBlock = global::a.Z.A(global::a.A.A(global::a.A.Tools_CompressSize, global::a.Z.A(compressResult.Before), global::a.Z.A(compressResult.After), Math.Round(100.0 * (double)(compressResult.Before - compressResult.After) / (double)compressResult.Before)), 28.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.ExtraBold);
			Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
			textBlock.LayoutTransform = new ScaleTransform(0.97, 1.0);
			PdfToolsScreen.A(textBlock, ref m);
			if (IsPictureTool)
			{
				string text = B(compressResult.UsedLevel);
				if (text != null)
				{
					TextBlock textBlock2 = global::a.Z.A(text, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ(), FontWeights.SemiBold);
					Typography.SetNumeralAlignment(textBlock2, FontNumeralAlignment.Tabular);
					PdfToolsScreen.A(textBlock2, ref m);
				}
			}
			string text2 = global::a.L.A(pdfCompressionLevel2, compressResult.UsedLevel);
			if (text2.Length > 0)
			{
				PdfToolsScreen.A(global::a.Z.A(text2, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null), ref m);
			}
			PdfToolsScreen.A(PdfToolsScreen.A(m.A, (double)compressResult.After / (double)compressResult.Before), ref m);
			string A = P_0.Outputs.Single();
			PdfToolsScreen.A(global::a.Z.A(global::a.A.A((P_0.OutputFolder != null) ? global::a.A.Tools_CompressSavedFolder : (IsPictureTool ? global::a.A.Tools_PictureSaved : global::a.A.Tools_CompressSaved), System.IO.Path.GetFileName(A), System.IO.Path.GetDirectoryName(A)), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null), ref m);
			PdfToolsScreen.A(new WrapPanel
			{
				Children = 
				{
					(UIElement)global::a.Z.A(global::a.A.Tools_Open, delegate
					{
						global::a.Z.A(A, false);
					}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN(), false),
					(UIElement)global::a.Z.A(global::a.A.Tools_ShowFolder, delegate
					{
						global::a.Z.A(A, true);
					}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), false)
				}
			}, ref m);
			this.A(m.A, P_0);
		}
		ContentControl element = global::a.Z.A((UIElement)m.A);
		AutomationProperties.SetLiveSetting(element, AutomationLiveSetting.Polite);
		this.c.Children.Add(element);
	}

	private static StackPanel A(FrameworkElement P_0, double P_1)
	{
		StackPanel A = new StackPanel
		{
			Width = 420.0,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		P_0.SizeChanged += delegate
		{
			A.Width = Math.Min(420.0, P_0.ActualWidth);
		};
		double[] array = new double[2] { 1.0, P_1 };
		foreach (double A2 in array)
		{
			Border A3 = new Border
			{
				CornerRadius = new CornerRadius(4.0),
				HorizontalAlignment = HorizontalAlignment.Left
			};
			A3.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg());
			Border a = new Border
			{
				Height = 8.0,
				CornerRadius = new CornerRadius(4.0),
				Child = A3,
				Margin = new Thickness(0.0, (A.Children.Count != 0) ? 6 : 0, 0.0, 0.0)
			};
			a.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			a.SizeChanged += delegate
			{
				A3.Width = a.ActualWidth * A2;
			};
			A.Children.Add(a);
		}
		return A;
	}

	private static async Task A(global::a.S P_0)
	{
		P_0.Workbook = (await ExcelMerger.PreviewAsync(new global::A.f<string>(P_0.Path))).Files.Single();
		P_0.Error = null;
	}

	private void A(string P_0, StackPanel P_1)
	{
		TextBlock textBlock = global::a.Z.A(P_0, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), FontWeights.SemiBold);
		textBlock.Margin = new Thickness(4.0, 4.0, 0.0, 10.0);
		P_1.Children.Add(textBlock);
	}

	private void a()
	{
		this.A(global::a.A.Tools_ExcelHow, this.c);
		A a = new A
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
		};
		AutomationProperties.SetName(a, global::a.A.Tools_ExcelHow);
		a.ColumnDefinitions.Add(new ColumnDefinition());
		a.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(10.0)
		});
		a.ColumnDefinitions.Add(new ColumnDefinition());
		ExcelMergeMode[] values = Enum.GetValues<ExcelMergeMode>();
		foreach (ExcelMergeMode A in values)
		{
			string text = ((A == ExcelMergeMode.KeepSheets) ? global::a.A.Tools_ExcelKeep : global::a.A.Tools_ExcelStack);
			string text2 = ((A == ExcelMergeMode.KeepSheets) ? global::a.A.Tools_ExcelKeepHint : global::a.A.Tools_ExcelStackHint);
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(global::a.Z.A(text, 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
			TextBlock textBlock = global::a.Z.A(text2, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			textBlock.LineHeight = 18.125;
			textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock);
			RadioButton radioButton = new RadioButton
			{
				Content = stackPanel,
				GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBe(),
				IsChecked = (this.m_A.Mode == A)
			};
			radioButton.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBd());
			AutomationProperties.SetName(radioButton, text);
			AutomationProperties.SetHelpText(radioButton, text2);
			radioButton.Checked += delegate
			{
				CurrentJob = null;
				PdfToolsScreen pdfToolsScreen = this;
				MergeExcelOptions mergeExcelOptions = this.m_A._003CClone_003E_0024();
				mergeExcelOptions.Mode = A;
				pdfToolsScreen.m_A = mergeExcelOptions;
				e();
				this.A(A);
			};
			radioButton.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
			{
				Key key = P_1.Key;
				if ((uint)(key - 23) <= 3u)
				{
					CurrentJob = null;
					PdfToolsScreen pdfToolsScreen = this;
					MergeExcelOptions mergeExcelOptions = this.m_A._003CClone_003E_0024();
					mergeExcelOptions.Mode = ((A == ExcelMergeMode.KeepSheets) ? ExcelMergeMode.StackRows : ExcelMergeMode.KeepSheets);
					pdfToolsScreen.m_A = mergeExcelOptions;
					e();
					this.A(this.m_A.Mode);
					P_1.Handled = true;
				}
			};
			Grid.SetColumn(radioButton, (int)A * 2);
			a.Children.Add(radioButton);
		}
		this.c.Children.Add(a);
		if (this.m_A.Mode == ExcelMergeMode.StackRows)
		{
			G CS_0024_003C_003E8__locals19 = new G();
			CS_0024_003C_003E8__locals19.A = this;
			StackPanel stackPanel2 = new StackPanel();
			StackPanel stackPanel3 = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			CS_0024_003C_003E8__locals19.A = global::a.Z.A(this.m_A.HeaderRow.ToString(CultureInfo.CurrentCulture), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.Bold);
			CS_0024_003C_003E8__locals19.A.MinWidth = 26.0;
			CS_0024_003C_003E8__locals19.A.TextAlignment = TextAlignment.Center;
			Typography.SetNumeralAlignment(CS_0024_003C_003E8__locals19.A, FontNumeralAlignment.Tabular);
			Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBF(), delegate
			{
				CS_0024_003C_003E8__locals19.A(-1);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
			Button button2 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI(), delegate
			{
				CS_0024_003C_003E8__locals19.A(1);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
			Button[] array = new Button[2] { button, button2 };
			foreach (Button obj in array)
			{
				obj.Width = 28.0;
				obj.Height = 28.0;
				obj.Padding = new Thickness(0.0);
				obj.Margin = new Thickness(0.0);
			}
			AutomationProperties.SetName(button, global::a.A.Tools_ExcelHeader + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBf());
			AutomationProperties.SetName(button2, global::a.A.Tools_ExcelHeader + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBG());
			stackPanel3.Children.Add(button);
			stackPanel3.Children.Add(CS_0024_003C_003E8__locals19.A);
			stackPanel3.Children.Add(button2);
			stackPanel3.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
			{
				Key key = P_1.Key;
				if ((uint)(key - 23) <= 3u)
				{
					key = P_1.Key;
					bool flag = (uint)(key - 24) <= 1u;
					CS_0024_003C_003E8__locals19.A(flag ? 1 : (-1));
					P_1.Handled = true;
				}
			};
			Border border = new Border
			{
				Child = stackPanel3,
				Padding = new Thickness(2.0),
				CornerRadius = new CornerRadius(18.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			border.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			PdfToolsScreen.A(stackPanel2, global::a.A.Tools_ExcelHeader, global::a.A.Tools_ExcelHeaderHint, border);
			CS_0024_003C_003E8__locals19.A = new CheckBox
			{
				IsChecked = this.m_A.SourceColumn,
				VerticalAlignment = VerticalAlignment.Center
			};
			CS_0024_003C_003E8__locals19.A.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BX());
			AutomationProperties.SetName(CS_0024_003C_003E8__locals19.A, global::a.A.Tools_ExcelAddSource);
			CS_0024_003C_003E8__locals19.A.Click += delegate
			{
				CS_0024_003C_003E8__locals19.A.CurrentJob = null;
				PdfToolsScreen pdfToolsScreen = CS_0024_003C_003E8__locals19.A;
				MergeExcelOptions mergeExcelOptions = CS_0024_003C_003E8__locals19.A.m_A._003CClone_003E_0024();
				mergeExcelOptions.SourceColumn = CS_0024_003C_003E8__locals19.A.IsChecked == true;
				pdfToolsScreen.m_A = mergeExcelOptions;
				CS_0024_003C_003E8__locals19.A.B();
			};
			PdfToolsScreen.A(stackPanel2, global::a.A.Tools_ExcelAddSource, global::a.A.Tools_ExcelSourceHint, CS_0024_003C_003E8__locals19.A);
			this.c.Children.Add(global::a.Z.A((UIElement)stackPanel2));
		}
		this.m_A = new StackPanel();
		AutomationProperties.SetLiveSetting(this.m_A, AutomationLiveSetting.Polite);
		this.c.Children.Add(this.m_A);
		StackPanel stackPanel4 = new StackPanel();
		PdfToolsScreen.A(stackPanel4, global::a.A.Tools_FileName, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), g());
		this.m_A = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), null);
		this.m_A.Margin = new Thickness(20.0, 0.0, 20.0, 10.0);
		stackPanel4.Children.Add(this.m_A);
		this.c.Children.Add(global::a.Z.A((UIElement)stackPanel4));
		B();
	}

	private void A(ExcelMergeMode P_0)
	{
		this.c.Children.OfType<A>().FirstOrDefault()?.Children.OfType<RadioButton>().ElementAt((int)P_0).Focus();
	}

	private void B()
	{
		this.m_A.Cancel();
		this.m_A.Dispose();
		this.m_A = new CancellationTokenSource();
		this.m_A = null;
		A(false);
		foreach (global::a.S input in State.Inputs)
		{
			input.PreviewError = null;
		}
		this.m_A = State.Inputs.Count > 0 && State.Inputs.All((global::a.S P_0) => !P_0.Error.HasValue);
		this.m_A?.Children.Clear();
		if (this.m_A)
		{
			this.m_A?.Children.Add(global::a.Z.A(global::a.A.Tools_Loading, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		}
		i();
		PreviewLoading = A(this.m_A.Token);
	}

	private async Task A(CancellationToken P_0)
	{
		if (!this.m_A)
		{
			return;
		}
		try
		{
			string[] inputs = State.Inputs.Select((global::a.S s2) => s2.Path).ToArray();
			MergeExcelOptions mergeExcelOptions = this.m_A._003CClone_003E_0024();
			mergeExcelOptions.SourceColumnTitle = global::a.A.Tools_ExcelSource;
			ExcelMergePreview excelMergePreview = await ExcelMerger.PreviewAsync(inputs, mergeExcelOptions, P_0);
			if (!this.m_b && !P_0.IsCancellationRequested)
			{
				this.m_A = excelMergePreview;
				this.A(excelMergePreview);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			Exception A = ex3;
			if (!this.m_b && !P_0.IsCancellationRequested)
			{
				global::a.S s = State.Inputs.FirstOrDefault((global::a.S s2) => A is OfficeException ex4 && string.Equals(System.IO.Path.GetFullPath(s2.Path), ex4.FilePath, StringComparison.OrdinalIgnoreCase)) ?? State.Inputs.FirstOrDefault();
				if (s != null)
				{
					s.PreviewError = OfficeErrors.Classify(A);
					OfficeTelemetry.Failure(ToolId, s.PreviewError.Value);
				}
				this.m_A?.Children.Clear();
			}
		}
		finally
		{
			if (!this.m_b && !P_0.IsCancellationRequested)
			{
				this.m_A = false;
				b();
				i();
			}
		}
	}

	private void A(ExcelMergePreview P_0)
	{
		StackPanel stackPanel = this.m_A;
		if (stackPanel == null)
		{
			return;
		}
		stackPanel.Children.Clear();
		if (this.m_A.Mode == ExcelMergeMode.KeepSheets)
		{
			this.A(global::a.A.A(global::a.A.Tools_ExcelGetSheets, P_0.SheetNames.Count), stackPanel);
			StackPanel stackPanel2 = new StackPanel
			{
				Margin = new Thickness(16.0)
			};
			WrapPanel wrapPanel = new WrapPanel
			{
				Margin = new Thickness(0.0, 0.0, -8.0, -8.0)
			};
			foreach (string sheetName in P_0.SheetNames)
			{
				StackPanel stackPanel3 = new StackPanel
				{
					Orientation = Orientation.Horizontal
				};
				Border border = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBg(), 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), 14.0, 2.0);
				border.Background = Brushes.Transparent;
				border.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
				((System.Windows.Shapes.Path)border.Child).Width = 14.0;
				((System.Windows.Shapes.Path)border.Child).Height = 14.0;
				stackPanel3.Children.Add(border);
				stackPanel3.Children.Add(global::a.Z.A(sheetName, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
				Border border2 = new Border
				{
					Child = stackPanel3,
					Height = 32.0,
					Padding = new Thickness(12.0, 0.0, 12.0, 0.0),
					CornerRadius = new CornerRadius(10.0),
					Margin = new Thickness(0.0, 0.0, 8.0, 8.0)
				};
				border2.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
				wrapPanel.Children.Add(border2);
			}
			stackPanel2.Children.Add(wrapPanel);
			TextBlock textBlock = global::a.Z.A(global::a.A.Tools_ExcelNameLimit, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
			stackPanel2.Children.Add(textBlock);
			stackPanel.Children.Add(global::a.Z.A((UIElement)stackPanel2));
			return;
		}
		this.A(global::a.A.A(global::a.A.Tools_ExcelPreviewRows, P_0.TotalRows), stackPanel);
		Grid grid = new Grid();
		Typography.SetNumeralAlignment(grid, FontNumeralAlignment.Tabular);
		for (int i = 0; i < P_0.Headers.Count; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto,
				MaxWidth = 240.0
			});
		}
		if (grid.ColumnDefinitions.Count > 0)
		{
			grid.ColumnDefinitions.Last().Width = new GridLength(1.0, GridUnitType.Star);
		}
		for (int j = 0; j <= P_0.Rows.Count; j++)
		{
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		for (int k = 0; k <= P_0.Rows.Count; k++)
		{
			for (int l = 0; l < P_0.Headers.Count; l++)
			{
				SpreadsheetCell cell = ((k == 0) ? new SpreadsheetCell(P_0.Headers[l]) : P_0.Rows[k - 1][l]);
				object value = cell.Value;
				bool flag = value == null || (value is string value2 && string.IsNullOrWhiteSpace(value2));
				bool flag2 = k > 0 && l == 0 && this.m_A.SourceColumn;
				TextBlock textBlock2 = global::a.Z.A(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBH() : SpreadsheetDisplay.Format(cell, global::a.A.Culture ?? CultureInfo.CurrentCulture), (k == 0) ? 11.5 : 12.5, (k == 0) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq() : (flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw() : (flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())), (k == 0) ? FontWeights.Bold : (flag2 ? FontWeights.SemiBold : FontWeights.Normal));
				textBlock2.TextWrapping = TextWrapping.NoWrap;
				textBlock2.TextTrimming = TextTrimming.CharacterEllipsis;
				textBlock2.ToolTip = textBlock2.Text;
				if ((value is byte || value is short || value is int || value is long || value is float || value is double || value is decimal) ? true : false)
				{
					textBlock2.TextAlignment = TextAlignment.Right;
				}
				Border border3 = new Border
				{
					Child = textBlock2,
					MaxWidth = 240.0,
					Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
					BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0)
				};
				border3.SetResourceReference(Control.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
				if (k == 0)
				{
					border3.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
				}
				Grid.SetRow(border3, k);
				Grid.SetColumn(border3, l);
				grid.Children.Add(border3);
			}
		}
		StackPanel A = new StackPanel();
		A.SizeChanged += delegate
		{
			A.Clip = new RectangleGeometry(new Rect(A.RenderSize), 20.0, 20.0);
		};
		ScrollViewer scrollViewer = new ScrollViewer
		{
			Content = grid,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
			VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
		};
		scrollViewer.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBh());
		scrollViewer.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg());
		AutomationProperties.SetName(scrollViewer, global::a.A.A(global::a.A.Tools_ExcelPreviewRows, P_0.TotalRows));
		A.Children.Add(scrollViewer);
		foreach (ExcelMissingColumn item in P_0.MissingColumns.Take(3))
		{
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(12.0, 10.0, 12.0, 10.0)
			};
			Border border4 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), 14.0, 2.0);
			border4.Background = Brushes.Transparent;
			border4.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
			((System.Windows.Shapes.Path)border4.Child).Width = 14.0;
			((System.Windows.Shapes.Path)border4.Child).Height = 14.0;
			dockPanel.Children.Add(border4);
			dockPanel.Children.Add(global::a.Z.A(global::a.A.A(global::a.A.Tools_ExcelMissing, item.Column, System.IO.Path.GetFileName(item.File)), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
			A.Children.Add(dockPanel);
		}
		if (P_0.MissingColumns.Count > 3)
		{
			int num = P_0.MissingColumns.Count - 3;
			TextBlock textBlock3 = global::a.Z.A((num == 1) ? global::a.A.Tools_ExcelMoreMissingOne : global::a.A.A(global::a.A.Tools_ExcelMoreMissing, num), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			textBlock3.Margin = new Thickness(12.0, 10.0, 12.0, 10.0);
			A.Children.Add(textBlock3);
		}
		stackPanel.Children.Add(global::a.Z.A((UIElement)A));
	}

	private void b()
	{
		this.b.Children.Clear();
		this.B.Children.Clear();
		this.C.Children.Clear();
		this.m_A.Clear();
		this.m_A.Clear();
		this.B.Visibility = ((!(ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI())) ? Visibility.Collapsed : Visibility.Visible);
		if (IsPictureTool)
		{
			J();
		}
		else
		{
			foreach (global::a.S A in State.Inputs)
			{
				if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI())
				{
					this.B.Children.Add(b(A));
					continue;
				}
				global::a.m m = new global::a.m(A.Path, this.m_A, delegate
				{
					B(A);
				});
				if (CompressDone)
				{
					m.BorderThickness = new Thickness(0.0);
					m.CornerRadius = new CornerRadius(20.0);
				}
				OfficeErrorKind? officeErrorKind = A.Error ?? A.PreviewError;
				object obj;
				if (!officeErrorKind.HasValue)
				{
					obj = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()) ? global::a.l.A(A.Workbook) : ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()) ? global::B.C.A(A.WordPage) : (global::a.Z.a(A.Path) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.A.A(A.Pages))));
				}
				else
				{
					OfficeErrorKind valueOrDefault = officeErrorKind.GetValueOrDefault();
					obj = global::a.V.A(valueOrDefault, A.EncryptedPdfTooLarge);
				}
				m.A((string)obj, officeErrorKind.HasValue);
				OfficeJob officeJob = f(A);
				if (officeJob != null && !HasResultCard)
				{
					m.a(officeJob);
				}
				this.m_A.Add(A, m);
				DockPanel dockPanel = new DockPanel();
				if (A.Error.HasValue)
				{
					Button element = global::a.Z.A(global::a.A.Tools_Open, delegate
					{
						a(A);
					}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
					DockPanel.SetDock(element, Dock.Right);
					dockPanel.Children.Add(element);
				}
				dockPanel.Children.Add(m);
				if (IsMerge)
				{
					this.A(m, A);
				}
				this.b.Children.Add(dockPanel);
			}
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI())
		{
			StackPanel stackPanel = new StackPanel
			{
				HorizontalAlignment = HorizontalAlignment.Center
			};
			Border border = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBj(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), 22.0, 2.0, 0.0);
			border.HorizontalAlignment = HorizontalAlignment.Center;
			border.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
			stackPanel.Children.Add(border);
			stackPanel.Children.Add(new TextBlock
			{
				Text = global::a.A.Tools_AddPictures,
				FontSize = 13.0,
				FontWeight = FontWeights.Normal,
				TextAlignment = TextAlignment.Center,
				TextWrapping = TextWrapping.Wrap
			});
			Button button = global::a.Z.A(global::a.A.Tools_AddPictures, delegate
			{
				OnAdd(this, new RoutedEventArgs());
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBK(), false);
			button.Content = stackPanel;
			button.Width = 120.0;
			button.Height = 150.0;
			button.Margin = new Thickness(7.0);
			button.VerticalAlignment = VerticalAlignment.Top;
			this.B.Children.Add(button);
			OfficeJob A2 = CurrentJob;
			if (A2 != null)
			{
				global::a.S s = State.Inputs.FirstOrDefault();
				if (s != null)
				{
					global::a.m m2 = new global::a.m(s.Path, this.m_A, delegate
					{
						this.A(A2.Id);
					});
					m2.a(A2);
					this.m_A.Add(s, m2);
					this.b.Children.Add(m2);
				}
			}
		}
		foreach (string A3 in this.m_A)
		{
			this.C.Children.Add(global::a.Z.A(A3, delegate(string P_0)
			{
				this.m_A.A(P_0, new global::A.f<string>(A3), false);
			}));
		}
		OfficeJob currentJob = CurrentJob;
		if (currentJob != null && !IsPictureTool)
		{
			a(currentJob);
		}
	}

	private async Task a(global::a.S P_0)
	{
		if (Busy)
		{
			return;
		}
		this.m_a++;
		i();
		try
		{
			if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI())
			{
				Dictionary<global::a.S, BitmapSource> dictionary = this.m_A;
				dictionary[P_0] = await global::B.a.A(P_0.Path, P_0.Rotation);
				P_0.Error = null;
			}
			else if (IsPictureTool)
			{
				await d(P_0);
			}
			else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi())
			{
				await A(P_0);
			}
			else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())
			{
				await F(P_0);
			}
			else
			{
				await G(P_0);
			}
		}
		catch (Exception exception)
		{
			P_0.Error = OfficeErrors.Classify(exception);
			OfficeTelemetry.Failure(ToolId, P_0.Error.Value);
		}
		finally
		{
			this.m_a--;
			if (!this.m_b)
			{
				b();
				e();
			}
		}
	}

	private void B(global::a.S P_0)
	{
		if (!Busy)
		{
			int value = State.Inputs.IndexOf(P_0);
			State.Inputs.Remove(P_0);
			this.m_A.Remove(P_0);
			P_0.Password = null;
			State.Selected.Clear();
			CurrentJob = null;
			b();
			e();
			if (State.Inputs.Count == 0)
			{
				this.A.Focus();
			}
			else
			{
				C(State.Inputs[Math.Clamp(value, 0, State.Inputs.Count - 1)]);
			}
		}
	}

	private FrameworkElement b(global::a.S P_0)
	{
		l CS_0024_003C_003E8__locals46 = new l();
		CS_0024_003C_003E8__locals46.A = this;
		CS_0024_003C_003E8__locals46.A = P_0;
		int num = State.Inputs.IndexOf(CS_0024_003C_003E8__locals46.A) + 1;
		StackPanel stackPanel = new StackPanel();
		Grid grid = new Grid
		{
			Width = 120.0,
			Height = 150.0
		};
		Image image = new Image
		{
			Width = 120.0,
			Height = 150.0,
			Stretch = Stretch.Uniform
		};
		image.Clip = new RectangleGeometry(new Rect(0.0, 0.0, 120.0, 150.0), 12.0, 12.0);
		if (this.m_A.TryGetValue(CS_0024_003C_003E8__locals46.A, out BitmapSource value))
		{
			image.Source = value;
		}
		Border border = new Border
		{
			Child = image,
			CornerRadius = new CornerRadius(12.0),
			BorderThickness = new Thickness(1.0)
		};
		border.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
		border.SetResourceReference(Control.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		grid.Children.Add(border);
		grid.Children.Add(new Border
		{
			Child = new TextBlock
			{
				Text = num.ToString(CultureInfo.CurrentCulture),
				Foreground = Brushes.White,
				FontSize = 11.5,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			},
			Background = new SolidColorBrush(Color.FromArgb(184, 11, 28, 49)),
			MinWidth = 22.0,
			Height = 22.0,
			CornerRadius = new CornerRadius(11.0),
			Margin = new Thickness(8.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top
		});
		stackPanel.Children.Add(grid);
		TextBlock textBlock = global::a.Z.A(System.IO.Path.GetFileName(CS_0024_003C_003E8__locals46.A.Path), 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.Medium);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		OfficeErrorKind? error = CS_0024_003C_003E8__locals46.A.Error;
		object obj;
		if (error.HasValue)
		{
			OfficeErrorKind valueOrDefault = error.GetValueOrDefault();
			obj = ((valueOrDefault == OfficeErrorKind.EngineMissing) ? global::a.A.Tools_CodecNeeded : global::a.V.A(valueOrDefault));
		}
		else
		{
			obj = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		}
		TextBlock textBlock2 = global::a.Z.A((string)obj, 11.0, (!CS_0024_003C_003E8__locals46.A.Error.HasValue) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), null);
		stackPanel.Children.Add(textBlock2);
		this.m_A.Add(CS_0024_003C_003E8__locals46.A, textBlock2);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBk(), delegate
		{
			CS_0024_003C_003E8__locals46.A.A(CS_0024_003C_003E8__locals46.A, -90);
		}, global::a.A.Tools_RotateLeft);
		Button button2 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBL(), delegate
		{
			CS_0024_003C_003E8__locals46.A.A(CS_0024_003C_003E8__locals46.A, 90);
		}, global::a.A.Tools_RotateRight);
		Button button3 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaV(), delegate
		{
			CS_0024_003C_003E8__locals46.A.B(CS_0024_003C_003E8__locals46.A);
		}, global::a.A.Tools_Remove);
		AutomationProperties.SetName(button, global::a.A.Tools_RotateLeft + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + System.IO.Path.GetFileName(CS_0024_003C_003E8__locals46.A.Path));
		AutomationProperties.SetName(button2, global::a.A.Tools_RotateRight + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + System.IO.Path.GetFileName(CS_0024_003C_003E8__locals46.A.Path));
		AutomationProperties.SetName(button3, global::a.A.Tools_Remove + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + System.IO.Path.GetFileName(CS_0024_003C_003E8__locals46.A.Path));
		Button[] array = new Button[3] { button, button2, button3 };
		foreach (Button button4 in array)
		{
			button4.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBl());
			button4.Margin = new Thickness(1.0, 0.0, 1.0, 0.0);
			stackPanel2.Children.Add(button4);
		}
		CS_0024_003C_003E8__locals46.A = new Border
		{
			Child = stackPanel2,
			Padding = new Thickness(2.0),
			CornerRadius = new CornerRadius(10.0),
			VerticalAlignment = VerticalAlignment.Bottom,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
			Opacity = 0.0
		};
		CS_0024_003C_003E8__locals46.A.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		grid.Children.Add(CS_0024_003C_003E8__locals46.A);
		if (CS_0024_003C_003E8__locals46.A.Error.HasValue)
		{
			stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Retry, delegate
			{
				CS_0024_003C_003E8__locals46.A.a(CS_0024_003C_003E8__locals46.A);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
		}
		CS_0024_003C_003E8__locals46.A = new B
		{
			Child = stackPanel,
			Width = 120.0,
			MinHeight = 174.0,
			Margin = new Thickness(7.0),
			CornerRadius = new CornerRadius(12.0),
			BorderThickness = new Thickness(0.0),
			Focusable = true,
			Tag = CS_0024_003C_003E8__locals46.A
		};
		CS_0024_003C_003E8__locals46.A.SetResourceReference(Control.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		CS_0024_003C_003E8__locals46.A.MouseEnter += delegate
		{
			CS_0024_003C_003E8__locals46.C();
		};
		CS_0024_003C_003E8__locals46.A.MouseLeave += delegate
		{
			CS_0024_003C_003E8__locals46.C();
		};
		CS_0024_003C_003E8__locals46.A.IsKeyboardFocusWithinChanged += delegate
		{
			CS_0024_003C_003E8__locals46.C();
		};
		CS_0024_003C_003E8__locals46.A.GotKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals46.C();
		};
		CS_0024_003C_003E8__locals46.A.SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bd());
		KeyboardNavigation.SetIsTabStop(CS_0024_003C_003E8__locals46.A, isTabStop: true);
		AutomationProperties.SetName(CS_0024_003C_003E8__locals46.A, global::a.A.A(global::a.A.Tools_PictureName, num, State.Inputs.Count, System.IO.Path.GetFileName(CS_0024_003C_003E8__locals46.A.Path)) + ((!CS_0024_003C_003E8__locals46.A.Error.HasValue) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + textBlock2.Text)));
		A(CS_0024_003C_003E8__locals46.A, CS_0024_003C_003E8__locals46.A);
		CS_0024_003C_003E8__locals46.A.PreviewKeyDown += delegate(object obj2, KeyEventArgs e)
		{
			if (e.Key == Key.Delete && e.OriginalSource == CS_0024_003C_003E8__locals46.A)
			{
				CS_0024_003C_003E8__locals46.A.B(CS_0024_003C_003E8__locals46.A);
				e.Handled = true;
			}
		};
		return CS_0024_003C_003E8__locals46.A;
	}

	private async Task A(global::a.S P_0, int P_1)
	{
		if (Busy)
		{
			return;
		}
		this.m_a++;
		i();
		int num = (P_0.Rotation + P_1 + 360) % 360;
		try
		{
			Dictionary<global::a.S, BitmapSource> dictionary = this.m_A;
			dictionary[P_0] = await global::B.a.A(P_0.Path, num);
			P_0.Rotation = num;
			P_0.Error = null;
		}
		catch (Exception exception)
		{
			P_0.Error = OfficeErrors.Classify(exception);
			OfficeTelemetry.Failure(ToolId, P_0.Error.Value);
		}
		finally
		{
			this.m_a--;
			if (!this.m_b)
			{
				b();
				i();
				C(P_0);
			}
		}
	}

	private void A(FrameworkElement P_0, global::a.S P_1)
	{
		P_0.Tag = P_1;
		P_0.ToolTip = global::a.A.Tools_Reorder;
		P_0.AllowDrop = true;
		AutomationProperties.SetHelpText(P_0, global::a.A.Tools_Reorder);
		Point? A = null;
		P_0.PreviewMouseLeftButtonDown += delegate(object obj, MouseButtonEventArgs e)
		{
			if (!Busy && !PdfToolsScreen.A(e.OriginalSource as DependencyObject, P_0))
			{
				A = e.GetPosition(P_0);
				P_0.Focus();
			}
		};
		P_0.PreviewMouseLeftButtonUp += delegate
		{
			A = null;
		};
		P_0.MouseMove += delegate(object obj, MouseEventArgs e)
		{
			if (!Busy && A.HasValue)
			{
				Point valueOrDefault = A.GetValueOrDefault();
				if (e.LeftButton == MouseButtonState.Pressed)
				{
					Point position = e.GetPosition(P_0);
					if (!(Math.Abs(position.X - valueOrDefault.X) < SystemParameters.MinimumHorizontalDragDistance) || !(Math.Abs(position.Y - valueOrDefault.Y) < SystemParameters.MinimumVerticalDragDistance))
					{
						A = null;
						PdfToolsScreen.A(P_0, true);
						try
						{
							DragDrop.DoDragDrop(P_0, new DataObject(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqD(), P_1), DragDropEffects.Move);
						}
						finally
						{
							PdfToolsScreen.A(P_0, false);
							C();
						}
					}
				}
			}
		};
		P_0.DragOver += delegate(object obj, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqD()))
			{
				e.Effects = ((!Busy) ? DragDropEffects.Move : DragDropEffects.None);
				this.A(P_0);
				e.Handled = true;
			}
		};
		P_0.DragLeave += delegate
		{
			C();
		};
		P_0.Drop += delegate(object obj, DragEventArgs e)
		{
			if (!Busy && e.Data.GetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqD()) is global::a.S s)
			{
				C();
				a(s, State.Inputs.IndexOf(P_1));
				e.Handled = true;
			}
		};
		P_0.PreviewKeyDown += delegate(object obj, KeyEventArgs e)
		{
			Key key = ((e.Key == Key.System) ? e.SystemKey : e.Key);
			bool flag = Busy || !Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);
			if (!flag)
			{
				bool flag2 = ((key == Key.Left || key == Key.Right) ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				a(P_1, State.Inputs.IndexOf(P_1) + ((key != Key.Left) ? 1 : (-1)));
				e.Handled = true;
			}
		};
	}

	internal static void A(FrameworkElement P_0, bool P_1)
	{
		Panel.SetZIndex(P_0, P_1 ? 3 : 0);
		P_0.RenderTransformOrigin = new Point(0.5, 0.5);
		P_0.RenderTransform = ((!P_1 || !Motion.Enabled) ? Transform.Identity : new TransformGroup
		{
			Children = 
			{
				(Transform)new ScaleTransform((P_0 is global::a.m) ? 1.02 : 1.04, (P_0 is global::a.m) ? 1.02 : 1.04),
				(Transform)new RotateTransform((!(P_0 is global::a.m)) ? 2 : 0)
			}
		});
		P_0.Effect = (P_1 ? new DropShadowEffect
		{
			Color = Color.FromRgb(11, 28, 49),
			BlurRadius = 28.0,
			ShadowDepth = 14.0,
			Opacity = 0.3
		} : null);
	}

	internal void A(FrameworkElement P_0)
	{
		C();
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(P_0);
		if (adornerLayer != null)
		{
			this.m_A = new a(P_0, ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI());
			adornerLayer.Add(this.m_A);
		}
	}

	internal void C()
	{
		if (this.m_A != null)
		{
			AdornerLayer.GetAdornerLayer(this.m_A.AdornedElement)?.Remove(this.m_A);
		}
		this.m_A = null;
	}

	private static bool A(DependencyObject? child, DependencyObject P_1)
	{
		while (child != null && child != P_1)
		{
			if (child is ButtonBase)
			{
				return true;
			}
			child = VisualTreeHelper.GetParent(child);
		}
		return false;
	}

	private void a(global::a.S P_0, int P_1)
	{
		State.A(State.Inputs.IndexOf(P_0), P_1);
		CurrentJob = null;
		b();
		e();
		C(P_0);
	}

	private void C(global::a.S P_0)
	{
		if (this.m_A.TryGetValue(P_0, out global::a.m value))
		{
			value.Focus();
			return;
		}
		this.B.Children.OfType<FrameworkElement>().FirstOrDefault((FrameworkElement frameworkElement) => frameworkElement.Tag == P_0)?.Focus();
	}

	private StackPanel A(int P_0, int P_1)
	{
		Image image = new Image
		{
			Width = 50.0,
			Height = 66.0,
			Stretch = Stretch.Uniform
		};
		global::a.z z = new global::a.z(delegate
		{
			State.A(P_0, Keyboard.Modifiers.HasFlag(ModifierKeys.Control), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
			D();
		})
		{
			Content = image,
			Width = 52.0,
			Height = 68.0,
			Padding = new Thickness(0.0),
			Margin = new Thickness(0.0)
		};
		z.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBM());
		z.SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bd());
		this.m_A.Add(P_0, (z, image));
		a(P_0, P_1);
		z.Loaded += delegate
		{
			c();
		};
		TextBlock textBlock = global::a.Z.A((P_0 + 1).ToString(CultureInfo.CurrentCulture), 11.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		return new StackPanel
		{
			Margin = new Thickness(4.0),
			Children = 
			{
				(UIElement)z,
				(UIElement)textBlock
			}
		};
	}

	private void c()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				this.m_a = false;
				E();
			});
		}
	}

	private void D()
	{
		foreach (int key in this.m_A.Keys)
		{
			a(key, this.m_A.Count);
		}
		i();
	}

	private void A(Panel P_0)
	{
		P_0.Background = Brushes.Transparent;
		P_0.MouseLeftButtonDown += delegate(object obj, MouseButtonEventArgs e)
		{
			if (e.OriginalSource == P_0 && State.Selected.Count != 0)
			{
				State.Selected.Clear();
				D();
				e.Handled = true;
			}
		};
		P_0.PreviewKeyDown += delegate(object obj, KeyEventArgs e)
		{
			if (e.Key == Key.Escape && State.Selected.Count != 0)
			{
				State.Selected.Clear();
				D();
				e.Handled = true;
			}
		};
	}

	private void a(int P_0, int P_1)
	{
		ToggleButton item = this.m_A[P_0].Button;
		item.IsChecked = State.Selected.Contains(P_0);
		AutomationProperties.SetName(item, global::a.A.A(global::a.A.Tools_PageName, P_0 + 1, P_1) + ((item.IsChecked == true) ? global::a.A.Tools_Selected : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()));
	}

	private void d()
	{
		this.m_a.Cancel();
		this.m_a.Dispose();
		this.m_a = new CancellationTokenSource();
		this.m_A.Clear();
		this.m_A.Clear();
	}

	private void OnScroll(object sender, ScrollChangedEventArgs e)
	{
		E();
	}

	private void E()
	{
		if (this.m_b || !base.IsLoaded || this.m_a.IsCancellationRequested || this.m_a == null)
		{
			return;
		}
		global::a.S s = State.Inputs.FirstOrDefault();
		if (s == null || s.Pages <= 0)
		{
			return;
		}
		CancellationToken token = this.m_a.Token;
		List<int> list = new List<int>();
		foreach (var (item, tuple2) in this.m_A)
		{
			if (tuple2.Item1.IsLoaded)
			{
				Rect rect = tuple2.Item1.TransformToAncestor(this.A).TransformBounds(new Rect(tuple2.Item1.RenderSize));
				if (rect.Bottom >= 0.0 && rect.Top <= this.A.ViewportHeight && list.Count < 40)
				{
					list.Add(item);
					continue;
				}
				tuple2.Item2.Source = null;
				this.m_A.Remove(item);
			}
		}
		foreach (int item2 in list)
		{
			if (this.m_A.Add(item2))
			{
				A(s, item2, this.m_A[item2].Image, token);
			}
		}
	}

	private async Task A(global::a.S P_0, int P_1, Image P_2, CancellationToken P_3)
	{
		try
		{
			BitmapSource source = await this.m_A.A(P_0.Path, P_0.Password, P_1, P_3);
			if (!P_3.IsCancellationRequested && this.m_A.Contains(P_1))
			{
				P_2.Source = source;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			if (!P_3.IsCancellationRequested)
			{
				P_2.ToolTip = global::a.V.A(OfficeErrors.Classify(exception));
				P_0.Error = OfficeErrors.Classify(exception);
				OfficeTelemetry.Failure(ToolId, P_0.Error.Value);
				i();
			}
		}
	}

	private void A(bool P_0 = false)
	{
		if (this.m_A != null)
		{
			this.c.Children.Remove(this.m_A);
		}
		this.m_A = null;
		bool flag = !IsMerge;
		OfficeJob A = default(OfficeJob);
		bool flag2;
		if (!flag)
		{
			A = CurrentJob;
			if (A != null)
			{
				JobStatus status = A.Status;
				if ((uint)(status - 2) <= 1u)
				{
					flag2 = true;
					goto IL_0071;
				}
			}
			flag2 = false;
			goto IL_0071;
		}
		goto IL_0078;
		IL_0071:
		flag = !flag2;
		goto IL_0078;
		IL_0078:
		if (flag)
		{
			return;
		}
		bool flag3 = A.Status == JobStatus.Failed;
		string A2 = (flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : A.Outputs.Single());
		string fileName = System.IO.Path.GetFileName(A2);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(20.0)
		};
		DockPanel dockPanel = new DockPanel();
		Border border = global::a.Z.A(flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU(), 18.0, flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBE(), 18.0, flag3 ? 2.0 : 2.4);
		border.Background = Brushes.Transparent;
		border.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		((FrameworkElement)border.Child).Width = 18.0;
		((FrameworkElement)border.Child).Height = 18.0;
		dockPanel.Children.Add(border);
		dockPanel.Children.Add(global::a.Z.A(flag3 ? global::a.A.A(global::a.A.Tools_Failed, global::a.V.A(A.Error ?? OfficeErrorKind.Unknown, A.EncryptedPdfTooLarge)) : global::a.A.A(global::a.A.Tools_MergeReady, fileName), 15.0, flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
		stackPanel.Children.Add(dockPanel);
		TextBlock textBlock = global::a.Z.A(flag3 ? System.IO.Path.GetFileName(A.ErrorFile ?? A.Inputs[0]) : global::a.A.A((A.OutputFolder == null) ? global::a.A.Tools_MergeSaved : global::a.A.Tools_CompressSavedFolder, fileName, System.IO.Path.GetDirectoryName(A2)), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		if (flag3)
		{
			wrapPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Retry, delegate
			{
				this.m_A.A(A);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN(), false));
		}
		else
		{
			wrapPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Open, delegate
			{
				global::a.Z.A(A2, false);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN(), false));
			wrapPanel.Children.Add(global::a.Z.A(global::a.A.Tools_ShowFolder, delegate
			{
				global::a.Z.A(A2, true);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), false));
		}
		stackPanel.Children.Add(wrapPanel);
		if (!flag3)
		{
			this.A(stackPanel, A);
		}
		this.m_A = global::a.Z.A((UIElement)stackPanel);
		AutomationProperties.SetAutomationId(this.m_A, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBm());
		AutomationProperties.SetLiveSetting(this.m_A, AutomationLiveSetting.Polite);
		this.c.Children.Add(this.m_A);
		if (!P_0)
		{
			return;
		}
		ContentControl A3 = this.m_A;
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			if (!this.m_b && this.m_A == A3)
			{
				A3.UpdateLayout();
				A3.BringIntoView();
			}
		});
	}

	private void e()
	{
		d();
		this.m_a = null;
		this.m_A = null;
		this.m_a = null;
		this.c.Children.Clear();
		if (IsPictureTool)
		{
			m();
			return;
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi())
		{
			a();
			A(false);
			i();
			return;
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())
		{
			n();
			A(false);
			i();
			return;
		}
		if (CompressDone)
		{
			OfficeJob currentJob = CurrentJob;
			if (currentJob != null && currentJob.Result is CompressResult)
			{
				A(currentJob);
				i();
				return;
			}
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI())
		{
			F();
		}
		else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN())
		{
			f();
		}
		else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn())
		{
			G();
		}
		else if (IsCompress)
		{
			A();
		}
		else if (!(ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
		{
			StackPanel stackPanel = new StackPanel();
			A(stackPanel, global::a.A.Tools_FileName, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), g());
			this.m_A = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), null);
			this.m_A.Margin = new Thickness(20.0, 0.0, 20.0, 10.0);
			stackPanel.Children.Add(this.m_A);
			Border border = new Border
			{
				Height = 1.0
			};
			border.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
			stackPanel.Children.Add(border);
			stackPanel.Children.Add(global::a.Z.a(Window.GetWindow(this), this.m_B, delegate(string? P_0)
			{
				this.m_B = P_0;
				e();
			}, global::a.A.Tools_NextFirst, true));
			this.c.Children.Add(global::a.Z.A((UIElement)stackPanel));
		}
		string toolId = ToolId;
		string text = ((toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()) ? global::a.A.A(global::a.A.Tools_NextPicture, System.IO.Path.GetFileNameWithoutExtension(State.Inputs.FirstOrDefault()?.Path ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS())) : ((toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()) ? global::a.A.A(global::a.A.Tools_PicturesFolder, System.IO.Path.GetFileNameWithoutExtension(State.Inputs.FirstOrDefault()?.Path ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS())) : ((!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo())) ? global::a.A.Tools_NextTo : global::a.A.Tools_NextFirst)));
		string text2 = text;
		if (ToolId != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo())
		{
			this.c.Children.Add(global::a.Z.A(Window.GetWindow(this), this.m_B, delegate(string? P_0)
			{
				this.m_B = P_0;
				e();
			}, text2, ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()));
		}
		A(false);
		i();
	}

	private Border A(string P_0, string[] P_1, int P_2, Action<int> P_3)
	{
		return global::a.Z.A(ToolId + P_0, P_1, P_2, P_3);
	}

	private static void A(StackPanel P_0, string P_1, string P_2, UIElement P_3)
	{
		if (P_0.Children.Count > 0)
		{
			Border border = new Border
			{
				Height = 1.0
			};
			border.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
			P_0.Children.Add(border);
		}
		P_0.Children.Add(global::a.Z.A(P_1, P_2, P_3));
	}

	private void F()
	{
		StackPanel stackPanel = new StackPanel();
		A(stackPanel, global::a.A.Tools_PageSize, (this.m_A.PageSize == PicturePageSize.FitPicture) ? global::a.A.Tools_FitPictureHint : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aZ(), new string[3]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBP(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBp(),
			global::a.A.Tools_FitPicture
		}, (int)this.m_A.PageSize, delegate(int P_0)
		{
			PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
			picturesToPdfOptions.PageSize = (PicturePageSize)P_0;
			this.m_A = picturesToPdfOptions;
			e();
		}));
		A(stackPanel, global::a.A.Tools_Orientation, (this.m_A.Orientation == PictureOrientation.Auto) ? global::a.A.Tools_AutoHint : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBQ(), new string[3]
		{
			global::a.A.Tools_Portrait,
			global::a.A.Tools_Landscape,
			global::a.A.Tools_Auto
		}, (int)this.m_A.Orientation, delegate(int P_0)
		{
			PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
			picturesToPdfOptions.Orientation = (PictureOrientation)P_0;
			this.m_A = picturesToPdfOptions;
			e();
		}));
		A(stackPanel, global::a.A.Tools_Margin, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBq(), new string[3]
		{
			global::a.A.Tools_None,
			global::a.A.Tools_Small,
			global::a.A.Tools_Large
		}, (int)this.m_A.Margin, delegate(int P_0)
		{
			PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
			picturesToPdfOptions.Margin = (PictureMargin)P_0;
			this.m_A = picturesToPdfOptions;
		}));
		this.c.Children.Add(global::a.Z.A((UIElement)stackPanel));
	}

	private void f()
	{
		StackPanel stackPanel = new StackPanel();
		this.m_a = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		this.m_A = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), FontWeights.SemiBold);
		AutomationProperties.SetLiveSetting(this.m_A, AutomationLiveSetting.Polite);
		StackPanel stackPanel2 = new StackPanel();
		if (this.m_B == 2)
		{
			StackPanel stackPanel3 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
			};
			stackPanel3.Children.Add(PdfToolsScreen.A(global::a.A.Tools_Pages, this.m_C, delegate(string P_0)
			{
				this.m_C = P_0;
				i();
			}));
			this.m_a.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
			stackPanel3.Children.Add(this.m_a);
			stackPanel2.Children.Add(stackPanel3);
			this.m_A.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		}
		else
		{
			stackPanel2.Children.Add(this.m_a);
		}
		stackPanel2.Children.Add(this.m_A);
		stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Pages, stackPanel2, this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBR(), new string[3]
		{
			global::a.A.Tools_All,
			global::a.A.Tools_ChoosePages,
			global::a.A.Tools_Range
		}, this.m_B, delegate(int P_0)
		{
			this.m_B = P_0;
			e();
		})));
		if (this.m_B == 1)
		{
			global::a.S s = State.Inputs.FirstOrDefault();
			if (s != null && s.Pages > 0)
			{
				Border border = new Border
				{
					Height = 1.0
				};
				border.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
				stackPanel.Children.Add(border);
				this.m_a = new WrapPanel
				{
					Margin = new Thickness(16.0, 12.0, 16.0, 12.0)
				};
				for (int num = 0; num < s.Pages; num++)
				{
					this.m_a.Children.Add(this.A(num, s.Pages));
				}
				this.A(this.m_a);
				stackPanel.Children.Add(this.m_a);
			}
		}
		PdfToolsScreen.A(stackPanel, global::a.A.Tools_Format, (this.m_A.Format == PictureFormat.Png) ? global::a.A.Tools_PngHint : global::a.A.Tools_JpgHint, this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBr(), new string[2]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs()
		}, (int)this.m_A.Format, delegate(int P_0)
		{
			PdfToolsScreen pdfToolsScreen = this;
			PdfToPicturesOptions pdfToPicturesOptions = this.m_A._003CClone_003E_0024();
			pdfToPicturesOptions.Format = (PictureFormat)P_0;
			pdfToolsScreen.m_A = pdfToPicturesOptions;
			e();
		}));
		int[] A = new int[3] { 72, 150, 300 };
		StackPanel stackPanel4 = stackPanel;
		string tools_Sharpness = global::a.A.Tools_Sharpness;
		PdfToolsScreen.A(stackPanel4, tools_Sharpness, this.m_A.Dpi switch
		{
			72 => global::a.A.Tools_Dpi72, 
			300 => global::a.A.Tools_Dpi300, 
			_ => global::a.A.Tools_Dpi150, 
		}, this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBT(), new string[3]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBt(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBU(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBu()
		}, Array.IndexOf(A, this.m_A.Dpi), delegate(int P_0)
		{
			PdfToolsScreen pdfToolsScreen = this;
			PdfToPicturesOptions pdfToPicturesOptions = this.m_A._003CClone_003E_0024();
			pdfToPicturesOptions.Dpi = A[P_0];
			pdfToolsScreen.m_A = pdfToPicturesOptions;
			e();
		}));
		this.c.Children.Add(global::a.Z.A((UIElement)stackPanel));
	}

	private void G()
	{
		StackPanel stackPanel = new StackPanel();
		A(stackPanel, global::a.A.Tools_SplitMode, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBV(), new string[3]
		{
			global::a.A.Tools_EveryN,
			global::a.A.Tools_ByRanges,
			global::a.A.Tools_EachPage
		}, (int)this.m_A, delegate(int P_0)
		{
			this.m_A = (SplitPdfMode)P_0;
			e();
		}));
		if (this.m_A == SplitPdfMode.EveryNPages)
		{
			r CS_0024_003C_003E8__locals6 = new r();
			CS_0024_003C_003E8__locals6.A = this;
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			CS_0024_003C_003E8__locals6.A = A(global::a.A.Tools_PagesPerFile, this.m_c, delegate(string P_0)
			{
				this.m_c = P_0;
				i();
			});
			CS_0024_003C_003E8__locals6.A.Width = 60.0;
			Button element = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBF(), delegate
			{
				CS_0024_003C_003E8__locals6.A(-1);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
			Button element2 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI(), delegate
			{
				CS_0024_003C_003E8__locals6.A(1);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
			AutomationProperties.SetName(element, global::a.A.Tools_PagesPerFile + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBf());
			AutomationProperties.SetName(element2, global::a.A.Tools_PagesPerFile + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBG());
			stackPanel2.Children.Add(element);
			stackPanel2.Children.Add(CS_0024_003C_003E8__locals6.A);
			stackPanel2.Children.Add(element2);
			A(stackPanel, global::a.A.Tools_PagesPerFile, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), stackPanel2);
		}
		else if (this.m_A == SplitPdfMode.Ranges)
		{
			A(stackPanel, global::a.A.Tools_Ranges, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), A(global::a.A.Tools_Ranges, this.m_C, delegate(string P_0)
			{
				this.m_C = P_0;
				i();
			}));
		}
		this.m_A = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), null);
		this.m_A.Margin = new Thickness(20.0, 0.0, 20.0, 10.0);
		AutomationProperties.SetLiveSetting(this.m_A, AutomationLiveSetting.Polite);
		stackPanel.Children.Add(this.m_A);
		this.m_a = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
		this.m_a.Margin = new Thickness(20.0, 10.0, 20.0, 14.0);
		stackPanel.Children.Add(this.m_a);
		this.m_A = new WrapPanel
		{
			Margin = new Thickness(14.0, 0.0, 14.0, 14.0)
		};
		stackPanel.Children.Add(this.m_A);
		this.c.Children.Add(global::a.Z.A((UIElement)stackPanel));
	}

	private TextBox g()
	{
		TextBox textBox = A(global::a.A.Tools_FileName, h(), delegate(string P_0)
		{
			this.m_b = P_0;
			i();
		});
		textBox.Width = 280.0;
		return textBox;
	}

	private static TextBox A(string P_0, string P_1, Action<string> P_2)
	{
		TextBox A = new TextBox
		{
			Text = P_1,
			Width = 150.0,
			Height = 36.0,
			Padding = new Thickness(12.0, 0.0, 12.0, 0.0),
			FontSize = 13.5,
			VerticalContentAlignment = VerticalAlignment.Center
		};
		A.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBv());
		A.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		A.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
		A.SetResourceReference(Control.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		AutomationProperties.SetName(A, P_0);
		A.TextChanged += delegate
		{
			P_2(A.Text);
		};
		return A;
	}

	private string? H()
	{
		return this.m_B switch
		{
			1 => State.PagesText, 
			2 => this.m_C, 
			_ => null, 
		};
	}

	private string h()
	{
		string text = this.m_b;
		if (text != null)
		{
			string text2 = text;
			string toolId = ToolId;
			string text3 = ((toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaT() : ((!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBW()));
			return global::a.s.A(text2, text3);
		}
		return (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()) ? global::a.l.A(State.Inputs.FirstOrDefault()?.Path) : ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()) ? global::B.C.b(State.Inputs.FirstOrDefault()?.Path) : global::a.A.A(global::a.A.Tools_MergedOutputName, System.IO.Path.GetFileNameWithoutExtension(State.Inputs.FirstOrDefault()?.Path ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS())));
	}

	private SplitPdfOptions I()
	{
		int result;
		return new SplitPdfOptions
		{
			Mode = this.m_A,
			Ranges = this.m_C,
			N = (int.TryParse(this.m_c, NumberStyles.None, CultureInfo.InvariantCulture, out result) ? result : 0)
		};
	}

	private void i()
	{
		if (IsPictureTool)
		{
			M();
			return;
		}
		List<global::a.S> inputs = State.Inputs;
		int num = inputs.Sum((global::a.S P_0) => P_0.Pages);
		this.m_C = inputs.Count > 0 && inputs.All((global::a.S P_0) => !P_0.Error.HasValue && !P_0.PreviewError.HasValue) && (!IsMerge || inputs.Count >= 2);
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi())
		{
			this.m_C &= !this.m_A && (object)this.m_A != null && global::a.l.a(h());
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())
		{
			this.m_C &= global::B.C.A(inputs.Select((global::a.S P_0) => P_0.Path).ToArray(), this.m_A.WordEngineAvailable) && global::B.C.C(h());
		}
		bool flag = ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO() && !global::a.Y.A(OfficeFamily.Word);
		this.m_C &= !flag;
		this.m_b = num;
		string text = null;
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo() && !MergePdfTool.ValidFileName(h()))
		{
			this.m_C = false;
			text = global::a.A.Tools_FileNameError;
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi() && !global::a.l.a(h()))
		{
			text = global::a.A.Tools_FileNameError;
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ() && !global::B.C.C(h()))
		{
			text = global::a.A.Tools_FileNameError;
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN() && this.m_B == 1 && State.Selected.Count == 0)
		{
			this.m_C = false;
			this.m_b = 0;
		}
		else
		{
			try
			{
				if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN() && num > 0)
				{
					string text2 = H();
					if (text2 != null)
					{
						this.m_b = PageRanges.Parse(text2, num).Count;
					}
				}
				if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn() && num > 0)
				{
					this.m_b = global::a.s.A(num, this.m_A, this.m_c, this.m_C);
				}
			}
			catch (OfficeException)
			{
				this.m_C = false;
				this.m_b = 0;
				text = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn() && this.m_A == SplitPdfMode.EveryNPages) ? global::a.A.Tools_NumberError : global::a.A.A(global::a.A.Tools_RangeError, num));
			}
		}
		if (this.m_A != null)
		{
			this.m_A.Text = text ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			this.m_A.Visibility = ((text == null) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (this.m_a != null)
		{
			this.m_a.Text = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn()) ? global::a.A.A(global::a.A.Tools_MakesFiles, this.m_b) : ((this.m_B == 1) ? global::a.A.A(global::a.A.Tools_SelectionCount, State.Selected.Count, num) : global::a.A.A(this.m_b)));
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn())
		{
			A(num, text == null);
		}
		Button button = this.a;
		string content;
		if (this.m_a > 0)
		{
			content = global::a.A.Tools_Loading;
			goto IL_059c;
		}
		string text3;
		if (Running)
		{
			text3 = global::a.A.Tools_Working;
			goto IL_0598;
		}
		string toolId = ToolId;
		if (toolId == null)
		{
			goto IL_058d;
		}
		switch (toolId.Length)
		{
		case 15:
			break;
		case 11:
			goto IL_0448;
		case 9:
			goto IL_048c;
		case 10:
			goto IL_04ce;
		case 12:
			goto IL_04e4;
		default:
			goto IL_058d;
		}
		char c = toolId[1];
		string text4;
		if (c != 'd')
		{
			if (c != 'i' || !(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()))
			{
				goto IL_058d;
			}
			text4 = global::a.A.Tools_MakePdf;
		}
		else
		{
			if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()))
			{
				goto IL_058d;
			}
			text4 = global::a.A.A(global::a.A.Tools_SavePictures, this.m_b);
		}
		goto IL_0594;
		IL_04ce:
		if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()))
		{
			goto IL_058d;
		}
		text4 = global::a.A.A(global::a.A.Tools_MergeFiles, inputs.Count);
		goto IL_0594;
		IL_0939:
		content = global::a.A.A(global::a.A.Tools_FilesCount, this.m_b);
		goto IL_0959;
		IL_059c:
		button.Content = content;
		this.a.IsEnabled = this.m_C && !Busy;
		this.a.Opacity = (this.a.IsEnabled ? 1.0 : 0.45);
		this.c.IsEnabled = !Busy;
		this.B.IsEnabled = !Busy;
		this.A.IsEnabled = !Busy;
		DockPanel dockPanel = this.A;
		bool flag2 = ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI() || Running;
		if (!flag2)
		{
			content = ToolId;
			bool flag3 = ((content == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN() || content == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn()) ? true : false);
			flag2 = flag3 && inputs.Count > 0;
		}
		dockPanel.Visibility = ((flag2 || CompressDone) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Text = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()) ? global::a.A.A(global::a.A.Tools_FilesPages, inputs.Count, num) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		TextBlock textBlock = this.C;
		text3 = ToolId;
		if (text3 == null)
		{
			goto IL_0939;
		}
		switch (text3.Length)
		{
		case 15:
			break;
		case 11:
			goto IL_075b;
		case 9:
			goto IL_07a2;
		case 10:
			goto IL_07e4;
		case 12:
			goto IL_07fa;
		default:
			goto IL_0939;
		}
		c = text3[1];
		if (c != 'd')
		{
			if (c != 'i' || !(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()))
			{
				goto IL_0939;
			}
			content = global::a.A.a(inputs.Count);
		}
		else
		{
			if (!(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()))
			{
				goto IL_0939;
			}
			content = global::a.A.A(global::a.A.Tools_PicturesSummary, this.m_b, (this.m_A.Format == PictureFormat.Png) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs(), this.m_A.Dpi);
		}
		goto IL_0959;
		IL_04e4:
		if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()))
		{
			goto IL_058d;
		}
		text4 = global::a.A.Tools_Compress;
		goto IL_0594;
		IL_07a2:
		if (!(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
		{
			goto IL_0939;
		}
		content = global::a.A.A(num);
		goto IL_0959;
		IL_07fa:
		if (!(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()))
		{
			goto IL_0939;
		}
		content = global::a.L.A(inputs.Select((global::a.S P_0) => P_0.Path), this.m_A, inputs.Any((global::a.S P_0) => P_0.HadSignatures));
		goto IL_0959;
		IL_075b:
		c = text3[0];
		if (c != 'm')
		{
			if (c != 'p' || !(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
			{
				goto IL_0939;
			}
			content = (flag ? global::a.A.Tools_NeedsWord : global::a.A.A(global::a.A.Tools_FilesCount, inputs.Count));
		}
		else
		{
			if (!(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()))
			{
				goto IL_0939;
			}
			content = global::a.A.Tools_ExcelSavedAs;
		}
		goto IL_0959;
		IL_0959:
		textBlock.Text = content;
		this.a.Visibility = (CompressDone ? Visibility.Collapsed : Visibility.Visible);
		if (IsCompress)
		{
			this.C.TextWrapping = TextWrapping.Wrap;
			this.C.Margin = new Thickness(0.0, 0.0, 16.0, 0.0);
		}
		return;
		IL_07e4:
		if (!(text3 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()))
		{
			goto IL_0939;
		}
		content = global::a.A.A(global::a.A.Tools_FilesCount, inputs.Count);
		goto IL_0959;
		IL_0594:
		text3 = text4;
		goto IL_0598;
		IL_0448:
		c = toolId[0];
		if (c != 'm')
		{
			if (c != 'p' || !(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
			{
				goto IL_058d;
			}
			text4 = global::a.A.Tools_ToWord;
		}
		else
		{
			if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()))
			{
				goto IL_058d;
			}
			text4 = global::a.l.A(inputs.Count);
		}
		goto IL_0594;
		IL_058d:
		text4 = global::a.A.Tools_SplitAction;
		goto IL_0594;
		IL_048c:
		if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
		{
			goto IL_058d;
		}
		text4 = global::a.A.A(global::a.A.Tools_MergeFiles, inputs.Count);
		goto IL_0594;
		IL_0598:
		content = text3;
		goto IL_059c;
	}

	private void A(int P_0, bool P_1)
	{
		if (this.m_A == null)
		{
			return;
		}
		this.m_A.Children.Clear();
		if (!P_1 || P_0 == 0)
		{
			return;
		}
		SplitPdfOptions splitPdfOptions = I();
		string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(State.Inputs[0].Path);
		string[] array = ((splitPdfOptions.Mode == SplitPdfMode.Ranges) ? this.m_C.Split(',') : Array.Empty<string>());
		for (int i = 0; i < Math.Min(8, this.m_b); i++)
		{
			int num = ((splitPdfOptions.Mode == SplitPdfMode.EachPage) ? i : (i * splitPdfOptions.N));
			int num2 = ((splitPdfOptions.Mode == SplitPdfMode.EachPage) ? 1 : Math.Min(splitPdfOptions.N, P_0 - num));
			if (splitPdfOptions.Mode == SplitPdfMode.Ranges)
			{
				IReadOnlyList<int> readOnlyList = PageRanges.Parse(array[i], P_0);
				num = readOnlyList[0];
				num2 = readOnlyList.Count;
			}
			string text;
			if (splitPdfOptions.Mode != SplitPdfMode.EachPage)
			{
				if (num2 != 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(num + 1);
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bG());
					defaultInterpolatedStringHandler.AppendFormatted(num + num2);
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text = (num + 1).ToString(CultureInfo.InvariantCulture);
				}
			}
			else
			{
				text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBx() + (num + 1).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBY() + Math.Max(3, P_0.ToString(CultureInfo.InvariantCulture).Length), CultureInfo.InvariantCulture);
			}
			string text2 = text;
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(6.0),
				Width = 206.0
			};
			dockPanel.Children.Add(global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBy()));
			StackPanel stackPanel = new StackPanel();
			TextBlock textBlock = global::a.Z.A(fileNameWithoutExtension + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cj() + text2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaY(), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
			textBlock.TextWrapping = TextWrapping.NoWrap;
			textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
			stackPanel.Children.Add(textBlock);
			stackPanel.Children.Add(global::a.Z.A(global::a.A.A(num2), 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
			dockPanel.Children.Add(stackPanel);
			this.m_A.Children.Add(dockPanel);
		}
		if (this.m_b > 8)
		{
			this.m_A.Children.Add(global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI() + (this.m_b - 8), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		}
	}

	private static string A(string P_0)
	{
		return System.IO.Path.GetExtension(P_0).ToLowerInvariant();
	}

	private bool c(global::a.S P_0)
	{
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() && this.m_A != 2)
		{
			return PictureFiles.IsAlready(P_0.Path, (this.m_A != 1) ? PictureFormat.Jpg : PictureFormat.Png);
		}
		return false;
	}

	private OfficeJob? D(global::a.S P_0)
	{
		return BatchJobs.FirstOrDefault((OfficeJob officeJob) => officeJob.Inputs[0] == P_0.Path);
	}

	private static string a(string P_0)
	{
		string text = A(P_0);
		if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb()))
		{
			if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EG()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eg()))
			{
				if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED())
				{
					return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abB();
				}
				return text.TrimStart('.').ToUpperInvariant();
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aba();
		}
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs();
	}

	private static bool B(string P_0)
	{
		string text = A(P_0);
		bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()) ? true : false);
		return !flag;
	}

	private async Task d(global::a.S P_0)
	{
		P_0.Picture = await global::B.a.a(P_0.Path);
		P_0.Error = null;
	}

	private void J()
	{
		foreach (global::a.S input in State.Inputs)
		{
			this.b.Children.Add(E(input));
		}
	}

	private FrameworkElement E(global::a.S P_0)
	{
		OfficeJob A = D(P_0);
		string fileName = System.IO.Path.GetFileName(P_0.Path);
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Image child = new Image
		{
			Source = P_0.Picture?.Thumbnail,
			Stretch = Stretch.UniformToFill,
			Width = 36.0,
			Height = 36.0,
			Clip = new RectangleGeometry(new Rect(0.0, 0.0, 36.0, 36.0), 10.0, 10.0)
		};
		Border border = new Border
		{
			Width = 36.0,
			Height = 36.0,
			CornerRadius = new CornerRadius(10.0),
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0),
			BorderThickness = new Thickness(1.0),
			Child = child,
			VerticalAlignment = VerticalAlignment.Center
		};
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
		border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		grid.Children.Add(border);
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		TextBlock textBlock = global::a.Z.A(fileName, 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.ToolTip = P_0.Path;
		stackPanel.Children.Add(textBlock);
		global::B.A picture = P_0.Picture;
		string text = (((object)picture != null) ? global::a.Z.A(picture.Bytes) : global::a.Z.a(P_0.Path));
		global::B.A picture2 = P_0.Picture;
		string text2 = (((object)picture2 != null) ? global::a.A.A(global::a.A.Tools_PictureMeta, a(P_0.Path), text, B(picture2.Width, picture2.Height)) : (a(P_0.Path) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text));
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		UIElement uIElement = null;
		string text3 = text2;
		bool flag = ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA();
		CompressResult compressResult = A?.Result as CompressResult;
		OfficeJob officeJob = A;
		OfficeErrorKind? officeErrorKind = ((officeJob != null && officeJob.Status == JobStatus.Failed) ? A.Error : ((A == null) ? P_0.Error : ((OfficeErrorKind?)null)));
		if (officeErrorKind.HasValue)
		{
			OfficeErrorKind valueOrDefault = officeErrorKind.GetValueOrDefault();
			string text4 = valueOrDefault switch
			{
				OfficeErrorKind.Damaged => global::a.A.Tools_PictureDamaged, 
				OfficeErrorKind.EngineMissing => global::a.A.Tools_HeifRow, 
				_ => global::a.V.A(valueOrDefault), 
			};
			uIElement = PdfToolsScreen.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aau(), text4, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), 13.0, 2.2);
			text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text4;
			if (A != null && valueOrDefault != OfficeErrorKind.Damaged)
			{
				stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Retry, delegate
				{
					this.m_A.Retry(A.Id);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
			}
			else if (valueOrDefault == OfficeErrorKind.EngineMissing)
			{
				stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Retry, delegate
				{
					a(P_0);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
			}
			else
			{
				stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Remove, delegate
				{
					e(P_0);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
			}
		}
		else if (A == null)
		{
			if (c(P_0))
			{
				stackPanel2.Children.Add(PdfToolsScreen.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU(), global::a.A.A(global::a.A.Tools_AlreadySkipped, TargetName), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), 13.0, 2.4, true));
				text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.A(global::a.A.Tools_AlreadySkipped, TargetName);
			}
			else if (flag)
			{
				if (B(P_0.Path))
				{
					uIElement = b(global::a.A.Tools_WillSaveJpg);
				}
				else if (PdfToolsScreen.A(P_0.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW())
				{
					uIElement = b(global::a.A.Tools_PngSizeOnly);
				}
				Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaV(), delegate
				{
					e(P_0);
				}, global::a.A.Tools_Remove + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + fileName);
				button.ToolTip = global::a.A.Tools_Remove;
				stackPanel2.Children.Add(button);
			}
			else
			{
				Border border2 = new Border
				{
					Height = 26.0,
					CornerRadius = new CornerRadius(13.0),
					Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
					Child = new StackPanel
					{
						Orientation = Orientation.Horizontal,
						Children = 
						{
							(UIElement)global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abb(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ(), 13.0, 2.4),
							(UIElement)global::a.Z.A(TargetName, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ(), FontWeights.Bold)
						}
					}
				};
				border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
				stackPanel2.Children.Add(border2);
				if (this.m_A == 0)
				{
					global::B.A? picture3 = P_0.Picture;
					if ((object)picture3 != null && picture3.Alpha)
					{
						uIElement = PdfToolsScreen.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), global::a.A.Tools_TurnsWhite, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR(), 13.0, 2.2);
					}
				}
			}
		}
		else if (A.Status == JobStatus.Waiting)
		{
			stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Waiting, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		}
		else if (A.Status == JobStatus.Running)
		{
			string text5 = Math.Round(A.Progress * 100.0).ToString(CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD();
			stackPanel2.Children.Add(global::a.Z.A(flag ? (global::a.L.a(((CompressPictureOptions)A.Options).Level) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text5) : text5, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
			stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Cancel, delegate
			{
				this.m_A.Cancel(A.Id);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
			uIElement = PdfToolsScreen.A(A.Progress);
			text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text5;
		}
		else if (A.Status == JobStatus.Cancelled)
		{
			stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Cancelled, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
			stackPanel2.Children.Add(global::a.Z.A(global::a.A.Tools_Retry, delegate
			{
				this.m_A.Retry(A.Id);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
		}
		else if ((object)compressResult != null && compressResult.KeptOriginal)
		{
			if (!CompressDone)
			{
				stackPanel2.Children.Add(PdfToolsScreen.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), global::a.A.Tools_KeptRow, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), 13.0, 2.2, true));
			}
			text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Tools_KeptRow;
		}
		else
		{
			string text6 = A.Outputs.FirstOrDefault();
			if (text6 != null && !CompressDone)
			{
				stackPanel2.Children.Add(PdfToolsScreen.A(text6, global::a.Z.A(A.OutputBytes)));
				if (flag && (object)compressResult != null)
				{
					text2 = a(P_0.Path) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.Z.A(compressResult.Before) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abC() + global::a.Z.A(compressResult.After);
					string text7 = (B(P_0.Path) ? global::a.A.Tools_SavedJpg : ((PdfToolsScreen.A(P_0.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()) ? global::a.A.Tools_PngSizeOnlyDone : null));
					TextBlock textBlock2 = new TextBlock
					{
						FontSize = 12.5
					};
					textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
					Run run = new Run(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBF() + PdfToolsScreen.A(compressResult.Before, compressResult.After) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD())
					{
						FontWeight = FontWeights.Bold
					};
					run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBE());
					textBlock2.Inlines.Add(run);
					if (text7 != null)
					{
						textBlock2.Inlines.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text7);
					}
					uIElement = textBlock2;
				}
				else
				{
					uIElement = global::a.Z.A(global::a.A.A(global::a.A.Tools_SavedAs, System.IO.Path.GetFileName(text6)), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
				}
				text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.A(global::a.A.Tools_Done, global::a.Z.A(A.OutputBytes));
			}
		}
		TextBlock textBlock3 = global::a.Z.A(text2, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock3.TextWrapping = TextWrapping.NoWrap;
		textBlock3.TextTrimming = TextTrimming.CharacterEllipsis;
		stackPanel.Children.Add(textBlock3);
		if (uIElement != null)
		{
			if (uIElement is FrameworkElement frameworkElement)
			{
				frameworkElement.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
			}
			stackPanel.Children.Add(uIElement);
		}
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		Grid.SetColumn(stackPanel2, 2);
		grid.Children.Add(stackPanel2);
		int num;
		if (CurrentJob != null)
		{
			global::a.S s = P_0;
			List<global::a.S> inputs = State.Inputs;
			num = ((s == inputs[inputs.Count - 1]) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		Border border3 = new Border();
		border3.Child = grid;
		border3.MinHeight = 60.0;
		border3.Padding = new Thickness(16.0, 10.0, 16.0, 10.0);
		border3.BorderThickness = new Thickness(0.0, 0.0, 0.0, (!flag2) ? 1 : 0);
		border3.Focusable = true;
		border3.Tag = P_0;
		border3.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		border3.SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bd());
		KeyboardNavigation.SetIsTabStop(border3, isTabStop: true);
		AutomationProperties.SetName(border3, fileName + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text3);
		return border3;
	}

	private static string B(int P_0, int P_1)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 2, invariantCulture);
		handler.AppendFormatted(P_0);
		handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET());
		handler.AppendFormatted(P_1);
		return string.Create(invariantCulture, ref handler);
	}

	private static long A(long P_0, long P_1)
	{
		if (P_0 > 0)
		{
			return (long)Math.Round(100.0 * (double)(P_0 - P_1) / (double)P_0);
		}
		return 0L;
	}

	private static FrameworkElement A(string P_0, string P_1, string P_2, double P_3, double P_4, bool P_5 = false)
	{
		StackPanel obj = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)global::a.Z.A(P_0, P_2, P_3, P_4) }
		};
		TextBlock textBlock = global::a.Z.A(P_1, 12.5, P_2, FontWeights.SemiBold);
		textBlock.TextWrapping = (P_5 ? TextWrapping.NoWrap : TextWrapping.Wrap);
		obj.Children.Add(textBlock);
		return obj;
	}

	private static TextBlock b(string P_0)
	{
		return global::a.Z.A(P_0, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), FontWeights.SemiBold);
	}

	private static Border A(double P_0)
	{
		Border A = new Border
		{
			CornerRadius = new CornerRadius(4.0),
			HorizontalAlignment = HorizontalAlignment.Left
		};
		A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
		Border a = new Border
		{
			Height = 4.0,
			CornerRadius = new CornerRadius(4.0),
			MaxWidth = 320.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Child = A
		};
		a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
		a.SizeChanged += delegate
		{
			A.Width = a.ActualWidth * P_0;
		};
		return a;
	}

	private static StackPanel A(string P_0, string P_1)
	{
		StackPanel obj = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		FrameworkElement frameworkElement = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU(), P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBE(), 14.0, 2.4, true);
		frameworkElement.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		obj.Children.Add(frameworkElement);
		obj.Children.Add(global::a.Z.A(global::a.A.Tools_Open, delegate
		{
			global::a.Z.A(P_0, false);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
		Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dr(), delegate
		{
			global::a.Z.A(P_0, true);
		}, global::a.A.Tools_ShowFolder, 16.0, 2.0);
		button.ToolTip = global::a.A.Tools_ShowFolder;
		obj.Children.Add(button);
		return obj;
	}

	private void e(global::a.S P_0)
	{
		if (!Running)
		{
			State.Inputs.Remove(P_0);
			CurrentJob = null;
			b();
			e();
			if (State.Inputs.Count == 0)
			{
				this.A.Focus();
			}
		}
	}

	private void j()
	{
		this.B.Children.Clear();
		if (!IsPictureTool)
		{
			return;
		}
		if (ManyCompressed)
		{
			this.B.Children.Add(l());
		}
		int num = State.Inputs.Count((global::a.S P_0) => (D(P_0)?.Error ?? ((D(P_0) == null) ? P_0.Error : ((OfficeErrorKind?)null))) == OfficeErrorKind.EngineMissing);
		if (num > 0)
		{
			Button action = global::a.Z.A(global::a.A.Tools_GetHeif, global::C.T.A, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN(), false);
			this.B.Children.Add(PdfToolsScreen.A(true, (num == 1) ? global::a.A.Tools_HeifTitleOne : global::a.A.A(global::a.A.Tools_HeifTitle, num), BatchFinished ? global::a.A.Tools_HeifDetailDone : global::a.A.Tools_HeifDetail, action));
		}
		global::a.S[] array = State.Inputs.Where((global::a.S P_0) => !P_0.Error.HasValue).ToArray();
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() && CurrentJob == null && array.Length != 0 && array.All(c))
		{
			int num2 = array.Length;
			string text = num2 switch
			{
				1 => global::a.A.A(global::a.A.Tools_AllSameOne, TargetName), 
				2 => global::a.A.A(global::a.A.Tools_AllSameTwo, TargetName), 
				_ => global::a.A.A(global::a.A.Tools_AllSame, num2, TargetName), 
			};
			string[] A = array.Select((global::a.S P_0) => P_0.Path).ToArray();
			this.B.Children.Add(PdfToolsScreen.A(false, text, global::a.A.A(global::a.A.Tools_AllSameDetail, (this.m_A == 1) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS()), global::a.Z.A(global::a.A.Tools_CompressPicture, delegate
			{
				this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(), A, false);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), false)));
		}
	}

	private static Border A(bool P_0, string P_1, string P_2, Button? action)
	{
		string text = (P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
		DockPanel dockPanel = new DockPanel();
		Border border = global::a.Z.A(P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aau() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), 18.0, 2.0, 12.0);
		border.VerticalAlignment = VerticalAlignment.Top;
		dockPanel.Children.Add(border);
		if (action != null)
		{
			action.VerticalAlignment = VerticalAlignment.Center;
			action.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
			DockPanel.SetDock(action, Dock.Right);
			dockPanel.Children.Add(action);
		}
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(global::a.Z.A(P_1, 13.0, text, FontWeights.Bold));
		TextBlock textBlock = global::a.Z.A(P_2, 13.0, text, null);
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		dockPanel.Children.Add(stackPanel);
		Border border2 = new Border();
		border2.Child = dockPanel;
		border2.CornerRadius = new CornerRadius(16.0);
		border2.Padding = new Thickness(16.0, 14.0, 16.0, 14.0);
		border2.Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
		border2.SetResourceReference(Border.BackgroundProperty, P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT());
		AutomationProperties.SetLiveSetting(border2, AutomationLiveSetting.Polite);
		AutomationProperties.SetName(border2, P_1 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + P_2);
		return border2;
	}

	private void K()
	{
		string text = this.m_A switch
		{
			0 => global::a.A.Tools_JpgPictureHint, 
			1 => global::a.A.Tools_PngPictureHint, 
			_ => global::a.A.Tools_PdfPictureHint, 
		};
		this.c.Children.Add(global::a.Z.A((UIElement)global::a.Z.A(global::a.A.Tools_ConvertToLabel, text, A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abc(), new string[3]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ()
		}, this.m_A, delegate(int P_0)
		{
			this.m_A = P_0;
			if (BatchFinished)
			{
				CurrentJob = null;
			}
			b();
			e();
		}))));
	}

	private string k()
	{
		string input = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()) ? (Runnable.FirstOrDefault() ?? State.Inputs.FirstOrDefault()) : State.Inputs.FirstOrDefault())?.Path ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abD();
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz())
		{
			string text = PictureFiles.ConvertedName(input, (this.m_A != 1) ? PictureFormat.Jpg : PictureFormat.Png);
			return global::a.A.A(global::a.A.Tools_ConvertNextTo, text, System.IO.Path.GetFileNameWithoutExtension(text) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abd() + System.IO.Path.GetExtension(text));
		}
		string text2 = PictureFiles.CompressedName(input, global::a.A.Tools_CompressedSuffix);
		return global::a.A.A((State.Inputs.Count == 1) ? global::a.A.Tools_PictureNextToOne : global::a.A.Tools_PictureNextTo, text2);
	}

	private static (int Width, int Height) A(global::B.A info, PdfCompressionLevel P_1)
	{
		return PictureFiles.Scaled(info.Width, info.Height, PictureFiles.Rule(P_1).LongSide);
	}

	private static double A(global::a.S P_0, PdfCompressionLevel P_1)
	{
		int item = PictureFiles.Rule(P_1).Quality;
		global::B.A picture = P_0.Picture;
		double num;
		if ((object)picture != null)
		{
			(int Width, int Height) tuple = A(picture, P_1);
			int item2 = tuple.Width;
			int item3 = tuple.Height;
			num = (double)item2 * (double)item3 / ((double)picture.Width * (double)picture.Height);
		}
		else
		{
			num = 1.0;
		}
		double x = num;
		bool num2 = A(P_0.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW();
		double num3 = Math.Pow(x, 0.75);
		double num4 = ((!num2) ? (item switch
		{
			85 => 0.75, 
			75 => 0.6, 
			_ => 0.45, 
		}) : 1.0);
		double num5 = num3 * num4;
		return Math.Clamp(1.0 - num5, 0.0, 0.95);
	}

	private (long Before, long After) A(PdfCompressionLevel P_0)
	{
		long num = 0L;
		long num2 = 0L;
		foreach (global::a.S input in State.Inputs)
		{
			global::B.A picture = input.Picture;
			if ((object)picture != null)
			{
				num += picture.Bytes;
				num2 += (long)((double)picture.Bytes * (1.0 - A(input, P_0)));
			}
		}
		return (Before: num, After: num2);
	}

	private (string Description, string? Pixels, string Estimate) a(PdfCompressionLevel P_0)
	{
		bool flag = State.Inputs.Count > 0 && State.Inputs.All((global::a.S s2) => A(s2.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
		object item = P_0 switch
		{
			PdfCompressionLevel.Light => (!flag) ? global::a.A.Tools_PictureLightHint : global::a.A.Tools_PngLightHint, 
			PdfCompressionLevel.Medium => (!flag) ? global::a.A.Tools_PictureMediumHint : global::a.A.Tools_PngMediumHint, 
			_ => (!flag) ? global::a.A.Tools_PictureStrongHint : global::a.A.Tools_PngStrongHint, 
		};
		string text = null;
		List<global::a.S> inputs = State.Inputs;
		if (inputs != null && inputs.Count == 1)
		{
			global::a.S s = inputs[0];
			if (s != null)
			{
				global::B.A picture = s.Picture;
				if ((object)picture != null)
				{
					var (num, num2) = A(picture, P_0);
					object obj;
					if (!flag || P_0 != PdfCompressionLevel.Light)
					{
						int num3 = num2;
						int width = picture.Width;
						int height = picture.Height;
						obj = ((num == width && num3 == height) ? (B(num, num2) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abE()) : (B(picture.Width, picture.Height) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abC() + B(num, num2) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abE()));
					}
					else
					{
						obj = global::a.A.Tools_PngLightPx;
					}
					text = (string)obj;
				}
			}
		}
		(long Before, long After) tuple2 = A(P_0);
		long item2 = tuple2.Before;
		long item3 = tuple2.After;
		long num4 = A(item2, item3);
		string item4 = text;
		string item5;
		if (num4 != 0L)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBc());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBD());
			item5 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			item5 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abe();
		}
		return (Description: (string)item, Pixels: item4, Estimate: item5);
	}

	private void L()
	{
		List<string> list = new List<string>();
		if (State.Inputs.Any((global::a.S P_0) => A(P_0.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()))
		{
			list.Add(global::a.A.Tools_PngResizeOnly);
		}
		if (State.Inputs.Any((global::a.S P_0) => B(P_0.Path)))
		{
			list.Add(global::a.A.Tools_OthersToJpg);
		}
		if (list.Count == 0)
		{
			return;
		}
		DockPanel dockPanel = new DockPanel();
		Border border = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), 18.0, 2.0, 12.0);
		border.VerticalAlignment = VerticalAlignment.Top;
		dockPanel.Children.Add(border);
		StackPanel stackPanel = new StackPanel();
		foreach (string item in list)
		{
			TextBlock textBlock = global::a.Z.A(item, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), null);
			if (stackPanel.Children.Count > 0)
			{
				textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
			}
			stackPanel.Children.Add(textBlock);
		}
		dockPanel.Children.Add(stackPanel);
		Border border2 = new Border
		{
			Child = dockPanel,
			CornerRadius = new CornerRadius(16.0),
			Padding = new Thickness(16.0, 14.0, 16.0, 14.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
		};
		border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT());
		this.c.Children.Add(border2);
	}

	private string? B(PdfCompressionLevel P_0)
	{
		List<global::a.S> inputs = State.Inputs;
		if (inputs != null && inputs.Count == 1)
		{
			global::a.S s = inputs[0];
			if (s != null)
			{
				global::B.A picture = s.Picture;
				if ((object)picture != null)
				{
					(int Width, int Height) tuple = A(picture, P_0);
					int item = tuple.Width;
					int item2 = tuple.Height;
					int num = item2;
					int width = picture.Width;
					int height = picture.Height;
					string text = ((item == width && num == height) ? (B(item, item2) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abE()) : (B(picture.Width, picture.Height) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abC() + B(item, item2) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abE()));
					string text2 = ((A(s.Path) == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()) ? global::a.L.a(P_0) : global::a.A.A(global::a.A.Tools_QualityLevel, global::a.L.a(P_0), PictureFiles.Rule(P_0).Quality));
					return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text2;
				}
			}
		}
		return null;
	}

	private string A(string P_0, long P_1)
	{
		string tools_PictureNoGainDetail = global::a.A.Tools_PictureNoGainDetail;
		object[] obj = new object[3]
		{
			P_0,
			global::a.Z.A(P_1),
			null
		};
		List<global::a.S> inputs = State.Inputs;
		string text;
		if (inputs != null && inputs.Count == 1)
		{
			global::a.S s = inputs[0];
			if (s != null)
			{
				global::B.A picture = s.Picture;
				if ((object)picture != null)
				{
					text = B(picture.Width, picture.Height);
					goto IL_005f;
				}
			}
		}
		text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aX();
		goto IL_005f;
		IL_005f:
		obj[2] = text;
		return global::a.A.A(tools_PictureNoGainDetail, obj);
	}

	private FrameworkElement l()
	{
		CompressResult[] array = (from P_0 in BatchJobs.Where((OfficeJob P_0) => P_0.Status == JobStatus.Done && P_0.Result is CompressResult).ToArray()
			select (CompressResult)P_0.Result).ToArray();
		int num = array.Count((CompressResult P_0) => !P_0.KeptOriginal);
		long num2 = array.Sum((CompressResult P_0) => P_0.Before);
		long num3 = array.Sum((CompressResult P_0) => (!P_0.KeptOriginal) ? P_0.After : P_0.Before);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(20.0)
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel2.Children.Add(global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBE(), 18.0, 2.4, 8.0));
		stackPanel2.Children.Add(global::a.Z.A(global::a.A.A(global::a.A.Tools_PicturesSmaller, num, BatchJobs.Length), 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
		stackPanel.Children.Add(stackPanel2);
		TextBlock textBlock = global::a.Z.A(global::a.A.A(global::a.A.Tools_CompressSize, global::a.Z.A(num2), global::a.Z.A(num3), A(num2, num3)), 28.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.ExtraBold);
		Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
		textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		AutomationProperties.SetName(textBlock, global::a.A.A(global::a.A.Tools_SizeSaved, global::a.Z.A(num2), global::a.Z.A(num3), A(num2, num3)));
		stackPanel.Children.Add(textBlock);
		StackPanel stackPanel3 = A(stackPanel, (num2 == 0L) ? 1.0 : ((double)num3 / (double)num2));
		stackPanel3.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		stackPanel.Children.Add(stackPanel3);
		TextBlock textBlock2 = global::a.Z.A(global::a.A.A(global::a.A.Tools_PicturesSaved, global::a.A.Tools_CompressedSuffix) + ((num < array.Length) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.Tools_PicturesKept) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock2.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock2);
		ContentControl contentControl = global::a.Z.A((UIElement)stackPanel);
		AutomationProperties.SetLiveSetting(contentControl, AutomationLiveSetting.Polite);
		return contentControl;
	}

	private void M()
	{
		OfficeJob[] batchJobs = BatchJobs;
		string text = global::a.L.a(this.m_A);
		bool flag = true;
		string text2;
		string text3;
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() && this.m_A == 2 && CurrentJob == null)
		{
			text2 = global::a.A.A(global::a.A.Tools_PdfThere, A(State.Inputs.Count));
			text3 = global::a.A.Tools_ContinuePicturesPdf + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abF();
			flag = State.Inputs.Count > 0;
		}
		else if (Running)
		{
			int num = batchJobs.Count(delegate(OfficeJob P_0)
			{
				JobStatus status = P_0.Status;
				return (uint)(status - 2) <= 2u;
			});
			text2 = (this.m_B ? global::a.A.A(global::a.A.Tools_FromIsland, text) : global::a.A.A(global::a.A.Tools_DoneOf, num, batchJobs.Length));
			text3 = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()) ? global::a.A.Tools_ConvertingPictures : global::a.A.Tools_Compressing);
			flag = false;
		}
		else if (BatchFinished)
		{
			int num2 = batchJobs.Count(delegate(OfficeJob P_0)
			{
				JobStatus status = P_0.Status;
				return (uint)(status - 3) <= 1u;
			});
			int num3 = batchJobs.Count((OfficeJob P_0) => P_0.Status == JobStatus.Done && P_0.Outputs.Count > 0);
			int num4 = State.Inputs.Count(c);
			text2 = ((num2 > 0) ? global::a.A.A(global::a.A.Tools_ConvertFailedSummary, num3, num2) : ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA()) ? global::a.A.A(global::a.A.Tools_NewFiles, text, num3) : ((num4 > 0) ? global::a.A.A(global::a.A.Tools_ConvertedSkipped, num3, num4, TargetName) : global::a.A.A(global::a.A.Tools_ConvertedOnly, num3))));
			text3 = ((num2 > 0) ? global::a.A.Tools_Retry : global::a.A.Tools_ShowFolder);
			flag = num2 > 0 || num3 > 0;
		}
		else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz())
		{
			int num5 = Runnable.Length;
			int num6 = State.Inputs.Count((global::a.S P_0) => !P_0.Error.HasValue && c(P_0));
			text2 = ((num5 == 0) ? global::a.A.Tools_NothingToConvert : ((num6 > 0) ? global::a.A.A(global::a.A.Tools_ConvertSkipped, A(num5), num6, TargetName) : A(num5)));
			text3 = global::a.A.A(global::a.A.Tools_ConvertTo, TargetName);
			flag = num5 > 0;
		}
		else
		{
			(long Before, long After) tuple = A(this.m_A);
			long item = tuple.Before;
			long item2 = tuple.After;
			int num7 = Runnable.Length;
			text2 = ((item > 0) ? global::a.A.A(global::a.A.Tools_PictureEstimate, global::a.Z.A(item), global::a.Z.A(item2)) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			text3 = ((num7 == 1) ? global::a.A.Tools_Compress : global::a.A.A(global::a.A.Tools_CompressN, num7));
			flag = num7 > 0;
		}
		this.C.Text = text2;
		this.a.Content = ((this.m_a > 0) ? global::a.A.Tools_Loading : text3);
		this.a.IsEnabled = flag && this.m_a == 0 && !Running;
		this.a.Opacity = (this.a.IsEnabled ? 1.0 : 0.45);
		this.c.IsEnabled = !Busy;
		this.A.IsEnabled = !Busy;
		this.A.Visibility = ((CurrentJob != null) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		this.a.Visibility = (CompressDone ? Visibility.Collapsed : Visibility.Visible);
		this.C.TextWrapping = TextWrapping.Wrap;
		this.C.Margin = new Thickness(0.0, 0.0, 16.0, 0.0);
	}

	private void m()
	{
		j();
		bool flag = ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA();
		if (CompressDone)
		{
			OfficeJob currentJob = CurrentJob;
			if (currentJob != null && currentJob.Result is CompressResult)
			{
				A(currentJob);
				goto IL_00b3;
			}
		}
		if (!ManyCompressed)
		{
			if (flag)
			{
				A();
			}
			else
			{
				K();
			}
			if (CurrentJob == null && (!(ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()) || this.m_A != 2))
			{
				this.c.Children.Add(global::a.Z.A(Window.GetWindow(this), this.m_B, delegate(string? P_0)
				{
					this.m_B = P_0;
					e();
				}, k()));
			}
		}
		goto IL_00b3;
		IL_00b3:
		M();
	}

	private void a(bool P_0)
	{
		if (Busy || this.m_b)
		{
			return;
		}
		if (BatchFinished && !P_0)
		{
			N();
			return;
		}
		this.m_B = P_0;
		if (P_0)
		{
			this.m_A = PdfCompressionLevel.Medium;
			this.m_B = null;
		}
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() && this.m_A == 2)
		{
			this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI(), (from s in State.Inputs
				where !s.Error.HasValue
				select s.Path).ToArray(), false);
			return;
		}
		string[] array = Runnable.Select((global::a.S s) => s.Path).ToArray();
		if (array.Length != 0)
		{
			object options = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()) ? ((object)new ConvertPictureOptions
			{
				Format = ((this.m_A != 1) ? PictureFormat.Jpg : PictureFormat.Png)
			}) : ((object)new CompressPictureOptions
			{
				Level = this.m_A,
				Suffix = global::a.A.Tools_CompressedSuffix
			}));
			Guid A = this.m_A.Enqueue(ToolId, array.Select((string text) => new string[1] { text }).ToArray(), this.m_B, options);
			CurrentJob = this.m_A.Jobs.First((OfficeJob officeJob) => officeJob.BatchId == A);
			b();
			e();
		}
	}

	private static string A(int P_0)
	{
		if (P_0 != 1)
		{
			return global::a.A.A(global::a.A.Tools_PictureCount, P_0);
		}
		return global::a.A.Tools_PictureCountOne;
	}

	private void N()
	{
		OfficeJob[] batchJobs = BatchJobs;
		OfficeJob[] array = batchJobs.Where(delegate(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			return (uint)(status - 3) <= 1u;
		}).ToArray();
		if (array.Length != 0)
		{
			OfficeJob[] array2 = array;
			foreach (OfficeJob officeJob in array2)
			{
				this.m_A.Retry(officeJob.Id);
			}
		}
		else
		{
			string text = batchJobs.SelectMany((OfficeJob P_0) => P_0.Outputs).FirstOrDefault();
			if (text != null)
			{
				global::a.Z.A(text, true);
			}
		}
	}

	private static async Task F(global::a.S P_0)
	{
		global::a.S s = P_0;
		s.WordPage = await Task.Run(() => global::B.C.B(P_0.Path));
		P_0.Error = null;
	}

	private void n()
	{
		StackPanel stackPanel = new StackPanel();
		TextBlock A = global::a.Z.A(global::B.C.A(this.m_A), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_WordBetween, A, this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abf(), new string[2]
		{
			global::a.A.Tools_WordPage,
			global::a.A.Tools_WordSection
		}, (this.m_A != WordMergeMode.PageBreak) ? 1 : 0, delegate(int P_0)
		{
			this.m_A = ((P_0 == 0) ? WordMergeMode.PageBreak : WordMergeMode.NewSection);
			A.Text = global::B.C.A(this.m_A);
		})));
		PdfToolsScreen.A(stackPanel, global::a.A.Tools_FileName, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), g());
		this.m_A = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), null);
		this.m_A.Margin = new Thickness(20.0, 0.0, 20.0, 10.0);
		AutomationProperties.SetLiveSetting(this.m_A, AutomationLiveSetting.Polite);
		stackPanel.Children.Add(this.m_A);
		Border border = new Border
		{
			Height = 1.0
		};
		border.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		stackPanel.Children.Add(border);
		stackPanel.Children.Add(global::a.Z.a(Window.GetWindow(this), this.m_B, delegate(string? P_0)
		{
			this.m_B = P_0;
			e();
		}, global::a.A.Tools_NextFirst, true));
		this.c.Children.Add(global::a.Z.A((UIElement)stackPanel));
		string text = global::B.C.A(State.Inputs.Select((global::a.S P_0) => P_0.Path), this.m_A.WordEngineAvailable);
		if (text != null)
		{
			DockPanel dockPanel = new DockPanel();
			Border border2 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), 18.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), 18.0, 2.0);
			border2.Background = Brushes.Transparent;
			border2.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
			border2.VerticalAlignment = VerticalAlignment.Top;
			dockPanel.Children.Add(border2);
			dockPanel.Children.Add(global::a.Z.A(text, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), null));
			Border border3 = new Border
			{
				Child = dockPanel,
				CornerRadius = new CornerRadius(16.0),
				Padding = new Thickness(16.0, 14.0, 16.0, 14.0),
				Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
			};
			border3.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT());
			AutomationProperties.SetLiveSetting(border3, AutomationLiveSetting.Polite);
			this.c.Children.Add(border3);
		}
	}

	private OfficeJob? f(global::a.S P_0)
	{
		OfficeJob A = CurrentJob;
		object obj;
		if (A != null)
		{
			obj = this.m_A.Jobs.FirstOrDefault((OfficeJob officeJob) => officeJob.BatchId == A.BatchId && officeJob.Inputs.Count == 1 && officeJob.Inputs[0] == P_0.Path);
			if (obj == null)
			{
				return A;
			}
		}
		else
		{
			obj = null;
		}
		return (OfficeJob?)obj;
	}

	internal PdfToolsScreen(ToolsHost host, JobRunner runner, string toolId)
	{
		InitializeComponent();
		this.m_A = host;
		this.m_A = runner;
		this.m_a = toolId;
		this.m_A = new global::a.s(toolId);
		O();
		o();
		base.Unloaded += delegate
		{
			if (!this.m_b)
			{
				this.m_a.Cancel();
				this.m_A.Cancel();
			}
		};
		base.Loaded += delegate
		{
			if (!this.m_b)
			{
				if (this.m_a.IsCancellationRequested || this.m_A.IsCancellationRequested)
				{
					e();
				}
				E();
			}
		};
	}

	internal void a(FrameworkElement P_0)
	{
		this.a.Children.Insert(0, P_0);
		this.A.ScrollToTop();
	}

	internal void A(IEnumerable<string> P_0, bool P_1 = false)
	{
		if (Running || this.m_b || (OneJobPerFile && this.m_a > 0))
		{
			return;
		}
		string[] array = P_0.ToArray();
		if (array.Length == 0)
		{
			return;
		}
		if (OneJobPerFile && (P_1 || CurrentJob != null) && array.Any((string text) => !Directory.Exists(text) && ((!IsPictureTool) ? System.IO.Path.GetExtension(text).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase) : global::a.V.A(text))))
		{
			foreach (global::a.S input in State.Inputs)
			{
				input.Password = null;
			}
			State.Inputs.Clear();
			if (P_1)
			{
				this.m_A = 0;
			}
		}
		CurrentJob = null;
		this.m_B = false;
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi())
		{
			this.m_A.Cancel();
			this.m_A = null;
		}
		this.m_a++;
		i();
		Loading = A(Loading, array);
	}

	private async Task A(Task P_0, string[] P_1)
	{
		await P_0;
		try
		{
			foreach (string A in P_1)
			{
				if (this.m_b)
				{
					break;
				}
				if (State.Inputs.Any((global::a.S s2) => s2.Path.Equals(A, StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				if (!State.A(A))
				{
					if (!this.m_A.Contains(A))
					{
						this.m_A.Add(A);
					}
					continue;
				}
				global::a.S s = new global::a.S(A);
				if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI())
				{
					try
					{
						Dictionary<global::a.S, BitmapSource> dictionary = this.m_A;
						global::a.S key = s;
						dictionary[key] = await global::B.a.A(A, 0);
					}
					catch (Exception exception)
					{
						s.Error = OfficeErrors.Classify(exception);
					}
				}
				else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi())
				{
					try
					{
						await PdfToolsScreen.A(s);
					}
					catch (Exception exception2)
					{
						s.Error = OfficeErrors.Classify(exception2);
					}
				}
				else if (IsPictureTool)
				{
					try
					{
						await d(s);
					}
					catch (Exception exception3)
					{
						s.Error = OfficeErrors.Classify(exception3);
					}
				}
				else if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())
				{
					try
					{
						await F(s);
					}
					catch (Exception exception4)
					{
						s.Error = OfficeErrors.Classify(exception4);
					}
				}
				else
				{
					try
					{
						await G(s);
					}
					catch (Exception exception5)
					{
						s.Error = OfficeErrors.Classify(exception5);
					}
				}
				if (!this.m_b)
				{
					OfficeErrorKind? error = s.Error;
					if (error.HasValue)
					{
						OfficeErrorKind valueOrDefault = error.GetValueOrDefault();
						OfficeTelemetry.Failure(ToolId, valueOrDefault);
					}
					State.Inputs.Add(s);
					continue;
				}
				break;
			}
		}
		finally
		{
			this.m_a--;
			if (!this.m_b)
			{
				b();
				e();
			}
		}
	}

	private async Task<bool> G(global::a.S P_0)
	{
		P_0.EncryptedPdfTooLarge = false;
		try
		{
			g CS_0024_003C_003E8__locals0;
			(int, string)? tuple = await global::a.T.A(delegate(string? password)
			{
				H obj = new H();
				obj.A = CS_0024_003C_003E8__locals0;
				obj.A = password;
				return Task.Run((Func<int>)obj.A);
			}, delegate(bool wrong)
			{
				if (this.m_b)
				{
					return Task.FromResult<string>(null);
				}
				PdfPasswordDialog pdfPasswordDialog = new PdfPasswordDialog(Window.GetWindow(this), P_0.Path, wrong);
				return Task.FromResult((pdfPasswordDialog.ShowDialog() == true) ? pdfPasswordDialog.Password : null);
			}, P_0.Password);
			if (tuple.HasValue)
			{
				(int, string) valueOrDefault = tuple.GetValueOrDefault();
				P_0.Pages = valueOrDefault.Item1;
				P_0.Password = valueOrDefault.Item2;
				P_0.Error = null;
				return true;
			}
			P_0.Error = OfficeErrorKind.PasswordRequired;
			return false;
		}
		catch (OfficeException ex) when (ex.Kind == OfficeErrorKind.Unsupported && ex.Message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abw())
		{
			P_0.EncryptedPdfTooLarge = true;
			throw;
		}
	}

	internal void O()
	{
		string text = ((ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI() || IsPictureTool) ? global::a.A.Tools_AddPictures : global::a.A.Tools_Add);
		this.A.Content = global::a.Z.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBj(), text);
		AutomationProperties.SetName(this.A, text);
		this.b.Text = (IsPictureTool ? global::a.A.Tools_DropPictures : global::a.A.Tools_OrDrop);
		foreach (global::a.m value in this.m_A.Values)
		{
			value.a();
		}
		b();
		e();
	}

	internal async Task B(bool P_0 = false)
	{
		bool flag = !Busy && !this.m_b;
		if (flag)
		{
			flag = !(await this.m_A.A(ToolId));
		}
		if (flag)
		{
			return;
		}
		if (IsPictureTool)
		{
			a(P_0);
			return;
		}
		if (P_0 && IsCompress)
		{
			this.m_A = PdfCompressionLevel.Medium;
			this.m_B = null;
			e();
		}
		if (P_0 && ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO())
		{
			this.m_B = null;
			e();
		}
		i();
		if (!this.m_C || Busy || this.m_b)
		{
			return;
		}
		string toolId = ToolId;
		if ((!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()) && !(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()) && !(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ())) || 1 == 0)
		{
			this.m_a++;
			i();
			try
			{
				foreach (global::a.S input in State.Inputs)
				{
					try
					{
						if (!(await G(input)))
						{
							return;
						}
					}
					catch (Exception exception)
					{
						input.Error = OfficeErrors.Classify(exception);
						return;
					}
				}
			}
			finally
			{
				this.m_a--;
				if (!this.m_b)
				{
					b();
					e();
				}
			}
		}
		i();
		if (!this.m_C || this.m_b)
		{
			return;
		}
		string[] array = State.Inputs.Select((global::a.S s) => s.Path).ToArray();
		toolId = ToolId;
		if (toolId == null)
		{
			goto IL_069b;
		}
		switch (toolId.Length)
		{
		case 15:
			break;
		case 11:
			goto IL_0368;
		case 9:
			goto IL_03af;
		case 12:
			goto IL_03c5;
		case 10:
			goto IL_0407;
		default:
			goto IL_069b;
		}
		char c = toolId[1];
		object obj;
		if (c != 'd')
		{
			if (c != 'i' || !(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()))
			{
				goto IL_069b;
			}
			PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
			picturesToPdfOptions.Rotations = State.Inputs.Select((global::a.S s) => s.Rotation).ToArray();
			obj = picturesToPdfOptions;
		}
		else
		{
			if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()))
			{
				goto IL_069b;
			}
			PdfToPicturesOptions pdfToPicturesOptions = this.m_A._003CClone_003E_0024();
			pdfToPicturesOptions.Pages = H();
			pdfToPicturesOptions.Password = State.Inputs[0].Password;
			obj = pdfToPicturesOptions;
		}
		goto IL_06c4;
		IL_06c4:
		object options = obj;
		string text = this.m_B;
		if (ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN() && text == null)
		{
			string text2 = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(array[0])), global::a.A.A(global::a.A.Tools_PicturesOutputName, System.IO.Path.GetFileNameWithoutExtension(array[0])));
			text = text2;
			int num = 1;
			while (Directory.Exists(text) || File.Exists(text))
			{
				text = text2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cj() + num + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CK();
				num++;
			}
		}
		Guid A = this.m_A.Enqueue(ToolId, OneJobPerFile ? ((IReadOnlyList<IReadOnlyList<string>>)array.Select((string text3) => new string[1] { text3 }).ToArray()) : ((IReadOnlyList<IReadOnlyList<string>>)new string[1][] { array }), text, options);
		CurrentJob = this.m_A.Jobs.First((OfficeJob officeJob) => officeJob.BatchId == A);
		if (IsMerge)
		{
			this.A(true);
		}
		b();
		if (IsCompress)
		{
			e();
		}
		a(CurrentJob);
		return;
		IL_03af:
		if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
		{
			goto IL_069b;
		}
		obj = new MergePdfOptions
		{
			FileName = h(),
			Passwords = State.Inputs.Where((global::a.S s) => s.Password != null).ToDictionary<global::a.S, string, string>((global::a.S s) => s.Path, (global::a.S s) => s.Password, StringComparer.OrdinalIgnoreCase)
		};
		goto IL_06c4;
		IL_03c5:
		if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()))
		{
			goto IL_069b;
		}
		obj = new CompressPdfOptions
		{
			Level = this.m_A,
			Passwords = State.Inputs.Where((global::a.S s) => s.Password != null).ToDictionary((global::a.S s) => s.Path, (global::a.S s) => s.Password)
		};
		goto IL_06c4;
		IL_069b:
		SplitPdfOptions splitPdfOptions = I()._003CClone_003E_0024();
		splitPdfOptions.Password = State.Inputs[0].Password;
		obj = splitPdfOptions;
		goto IL_06c4;
		IL_0407:
		if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()))
		{
			goto IL_069b;
		}
		obj = new MergeWordOptions
		{
			Mode = this.m_A,
			FileName = h()
		};
		goto IL_06c4;
		IL_0368:
		c = toolId[0];
		if (c != 'm')
		{
			if (c != 'p' || !(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
			{
				goto IL_069b;
			}
			obj = new PdfToWordOptions
			{
				Passwords = State.Inputs.Where((global::a.S s) => s.Password != null).ToDictionary<global::a.S, string, string>((global::a.S s) => s.Path, (global::a.S s) => s.Password, StringComparer.OrdinalIgnoreCase)
			};
		}
		else
		{
			if (!(toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()))
			{
				goto IL_069b;
			}
			MergeExcelOptions mergeExcelOptions = this.m_A._003CClone_003E_0024();
			mergeExcelOptions.FileName = h();
			mergeExcelOptions.SourceColumnTitle = global::a.A.Tools_ExcelSource;
			obj = mergeExcelOptions;
		}
		goto IL_06c4;
	}

	internal void a(OfficeJob P_0)
	{
		OfficeJob currentJob = CurrentJob;
		if (currentJob == null || currentJob.BatchId != P_0.BatchId)
		{
			return;
		}
		if (IsPictureTool)
		{
			if (currentJob.Id == P_0.Id)
			{
				CurrentJob = P_0;
			}
			if (BatchFinished)
			{
				b();
				e();
				return;
			}
			int num = State.Inputs.FindIndex((global::a.S s4) => s4.Path == P_0.Inputs[0]);
			if (num >= 0 && num < this.b.Children.Count)
			{
				this.b.Children.RemoveAt(num);
				this.b.Children.Insert(num, E(State.Inputs[num]));
			}
			M();
			return;
		}
		global::a.S key;
		global::a.m value;
		if (currentJob.Id != P_0.Id)
		{
			foreach (KeyValuePair<global::a.S, global::a.m> item in this.m_A)
			{
				item.Deconstruct(out key, out value);
				global::a.S s = key;
				global::a.m m = value;
				if (s.Path == P_0.Inputs[0])
				{
					m.a(P_0);
				}
			}
			i();
			return;
		}
		JobStatus status = currentJob.Status;
		CurrentJob = P_0;
		if (!HasResultCard)
		{
			foreach (KeyValuePair<global::a.S, global::a.m> item2 in this.m_A)
			{
				item2.Deconstruct(out key, out value);
				global::a.S s2 = key;
				value.a(f(s2));
			}
		}
		foreach (KeyValuePair<global::a.S, TextBlock> item3 in this.m_A)
		{
			item3.Deconstruct(out key, out var value2);
			global::a.S s3 = key;
			TextBlock textBlock = value2;
			value2 = textBlock;
			string text = P_0.Status switch
			{
				JobStatus.Running => global::a.A.A(global::a.A.Tools_Converting, Math.Round(P_0.Progress * 100.0)), 
				JobStatus.Done => global::a.A.A(global::a.A.Tools_Done, global::a.Z.A(P_0.OutputBytes)), 
				JobStatus.Failed => global::a.A.A(global::a.A.Tools_Failed, global::a.V.A(P_0.Error ?? OfficeErrorKind.Unknown, P_0.EncryptedPdfTooLarge)), 
				JobStatus.Cancelled => global::a.A.Tools_Cancelled, 
				_ => global::a.A.Tools_Waiting, 
			};
			value2.Text = text;
			if (textBlock.Parent is FrameworkElement { Parent: FrameworkElement parent })
			{
				AutomationProperties.SetName(parent, global::a.A.A(global::a.A.Tools_PictureName, State.Inputs.IndexOf(s3) + 1, State.Inputs.Count, System.IO.Path.GetFileName(s3.Path)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + textBlock.Text);
			}
		}
		i();
		if (IsMerge && status != P_0.Status)
		{
			JobStatus status2 = P_0.Status;
			bool flag = (uint)(status2 - 2) <= 1u;
			bool flag2 = flag;
			if (flag2)
			{
				b();
			}
			A(flag2);
		}
		if (IsCompress && status != P_0.Status)
		{
			if (P_0.Status == JobStatus.Done)
			{
				b();
			}
			e();
		}
	}

	internal void A(Guid P_0)
	{
		OfficeJob? currentJob = CurrentJob;
		if (currentJob != null && !(currentJob.Id != P_0))
		{
			CurrentJob = null;
			b();
			e();
		}
	}

	internal void o()
	{
		this.D.Children.Clear();
		bool flag = global::b.Z.Limited && global::b.Z.A(ToolId);
		this.D.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		AutomationProperties.SetHelpText(this.a, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		if (flag)
		{
			bool flag2 = global::b.Z.a(ToolId);
			string text = (global::b.Z.Offline ? global::a.A.Tools_NeedsConnection : (flag2 ? global::a.A.Tools_FreeUsed : global::a.A.Tools_RunUsesFree));
			if (!flag2 && !global::b.Z.Offline)
			{
				this.D.Children.Add(new PremiumBadge
				{
					Width = 15.0,
					Height = 14.0,
					Still = true,
					Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center
				});
			}
			TextBlock textBlock = global::a.Z.A(text, 12.0, (flag2 || global::b.Z.Offline) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abH(), FontWeights.SemiBold);
			textBlock.TextWrapping = TextWrapping.NoWrap;
			this.D.Children.Add(textBlock);
			AutomationProperties.SetHelpText(this.a, text);
		}
	}

	private void A(Panel P_0, OfficeJob P_1)
	{
		if (this.m_A.A(P_1.BatchId))
		{
			string name = global::a.V.All.First((global::a.u u) => u.Id == ToolId).Name;
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
			};
			dockPanel.Children.Add(new PremiumBadge
			{
				Width = 16.0,
				Height = 15.0,
				Still = true,
				Margin = new Thickness(0.0, 0.0, 7.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			});
			dockPanel.Children.Add(global::a.Z.A(global::a.A.A(global::a.A.Tools_FreeSpent, name, global::b.Z.A(DateTimeOffset.Now)), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abH(), null));
			Border border = new Border
			{
				BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0),
				Padding = new Thickness(0.0, 10.0, 0.0, 0.0),
				Margin = new Thickness(0.0, 12.0, 0.0, 0.0),
				Child = dockPanel
			};
			dockPanel.Margin = new Thickness(0.0);
			border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
			P_0.Children.Add(border);
		}
	}

	private void OnAdd(object sender, RoutedEventArgs e)
	{
		A(global::a.Z.A(Window.GetWindow(this)));
	}

	private async void OnRun(object sender, RoutedEventArgs e)
	{
		await B(false);
	}

	public void Dispose()
	{
		this.m_b = true;
		this.m_a.Cancel();
		this.m_a.Dispose();
		this.m_A.Cancel();
		this.m_A.Dispose();
		this.m_A.Clear();
		this.m_A.A();
		foreach (global::a.S input in State.Inputs)
		{
			input.Password = null;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_c)
		{
			this.m_c = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abh(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void A(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 1:
			this.A = (ScrollViewer)P_1;
			this.A.ScrollChanged += OnScroll;
			break;
		case 2:
			this.A = (Grid)P_1;
			break;
		case 3:
			this.a = (StackPanel)P_1;
			break;
		case 4:
			this.B = (StackPanel)P_1;
			break;
		case 5:
			this.a = (ContentControl)P_1;
			break;
		case 6:
			this.B = (WrapPanel)P_1;
			break;
		case 7:
			this.b = (StackPanel)P_1;
			break;
		case 8:
			this.C = (StackPanel)P_1;
			break;
		case 9:
			this.A = (DockPanel)P_1;
			break;
		case 10:
			this.B = (TextBlock)P_1;
			break;
		case 11:
			this.A = (Button)P_1;
			this.A.Click += OnAdd;
			break;
		case 12:
			this.b = (TextBlock)P_1;
			break;
		case 13:
			this.c = (StackPanel)P_1;
			break;
		case 14:
			this.A = (Border)P_1;
			break;
		case 15:
			this.a = (Grid)P_1;
			break;
		case 16:
			this.a = (DockPanel)P_1;
			break;
		case 17:
			this.a = (Button)P_1;
			this.a.Click += OnRun;
			break;
		case 18:
			this.D = (StackPanel)P_1;
			break;
		case 19:
			this.C = (TextBlock)P_1;
			break;
		default:
			this.m_c = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	internal static void A(UIElement P_0, ref M P_1)
	{
		if (P_0 is FrameworkElement frameworkElement)
		{
			frameworkElement.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		}
		P_1.A.Children.Add(P_0);
	}

	[CompilerGenerated]
	private void P()
	{
		OnAdd(this, new RoutedEventArgs());
	}

	[CompilerGenerated]
	private void p()
	{
		this.m_a = false;
		E();
	}

	[CompilerGenerated]
	private void C(string? P_0)
	{
		this.m_B = P_0;
		e();
	}

	[CompilerGenerated]
	private void c(string? P_0)
	{
		this.m_B = P_0;
		e();
	}

	[CompilerGenerated]
	private void a(int P_0)
	{
		PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
		picturesToPdfOptions.PageSize = (PicturePageSize)P_0;
		this.m_A = picturesToPdfOptions;
		e();
	}

	[CompilerGenerated]
	private void B(int P_0)
	{
		PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
		picturesToPdfOptions.Orientation = (PictureOrientation)P_0;
		this.m_A = picturesToPdfOptions;
		e();
	}

	[CompilerGenerated]
	private void b(int P_0)
	{
		PicturesToPdfOptions picturesToPdfOptions = this.m_A._003CClone_003E_0024();
		picturesToPdfOptions.Margin = (PictureMargin)P_0;
		this.m_A = picturesToPdfOptions;
	}

	[CompilerGenerated]
	private void C(int P_0)
	{
		this.m_A = (SplitPdfMode)P_0;
		e();
	}

	[CompilerGenerated]
	private void D(string P_0)
	{
		this.m_c = P_0;
		i();
	}

	[CompilerGenerated]
	private void d(string P_0)
	{
		this.m_C = P_0;
		i();
	}

	[CompilerGenerated]
	private void E(string P_0)
	{
		this.m_b = P_0;
		i();
	}

	[CompilerGenerated]
	private bool g(global::a.S P_0)
	{
		if (!P_0.Error.HasValue)
		{
			return !c(P_0);
		}
		return false;
	}

	[CompilerGenerated]
	private bool H(global::a.S P_0)
	{
		return (D(P_0)?.Error ?? ((D(P_0) == null) ? P_0.Error : ((OfficeErrorKind?)null))) == OfficeErrorKind.EngineMissing;
	}

	[CompilerGenerated]
	private void c(int P_0)
	{
		this.m_A = P_0;
		if (BatchFinished)
		{
			CurrentJob = null;
		}
		b();
		e();
	}

	[CompilerGenerated]
	private bool h(global::a.S P_0)
	{
		if (!P_0.Error.HasValue)
		{
			return c(P_0);
		}
		return false;
	}

	[CompilerGenerated]
	private void e(string? P_0)
	{
		this.m_B = P_0;
		e();
	}

	[CompilerGenerated]
	private void A(object P_0, RoutedEventArgs P_1)
	{
		if (!this.m_b)
		{
			this.m_a.Cancel();
			this.m_A.Cancel();
		}
	}

	[CompilerGenerated]
	private void a(object P_0, RoutedEventArgs P_1)
	{
		if (!this.m_b)
		{
			if (this.m_a.IsCancellationRequested || this.m_A.IsCancellationRequested)
			{
				e();
			}
			E();
		}
	}

	[CompilerGenerated]
	private bool F(string P_0)
	{
		if (!Directory.Exists(P_0))
		{
			if (!IsPictureTool)
			{
				return System.IO.Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase);
			}
			return global::a.V.A(P_0);
		}
		return false;
	}

	[CompilerGenerated]
	private bool A(global::a.u P_0)
	{
		return P_0.Id == ToolId;
	}
}

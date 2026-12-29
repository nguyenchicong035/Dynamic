using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;
using a;

namespace CBoard.Windows.App.Office;

internal sealed class ToPdfScreen : UserControl, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Action A;

		public static Func<global::a.m, OfficeFamily?> A;

		public static Func<global::a.m, bool> A;

		public static Func<global::a.m, OfficeFamily> A;

		public static Func<global::a.m, bool> a;

		public static Func<global::a.m, bool> B;

		public static Func<global::a.m, OfficeJob> A;

		public static Func<OfficeJob, bool> A;

		public static Func<OfficeJob, bool> a;

		public static Func<OfficeJob, bool> B;

		public static Func<global::a.m, bool> b;

		public static Func<global::a.m, IReadOnlyList<string>> A;

		public static Func<global::a.m, bool> C;

		internal void A()
		{
			global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqi(), false);
		}

		internal OfficeFamily? A(global::a.m P_0)
		{
			return OfficeFormats.FamilyOf(Path.GetExtension(P_0.FilePath));
		}

		internal bool a(global::a.m P_0)
		{
			return P_0.Job == null;
		}

		internal OfficeFamily B(global::a.m P_0)
		{
			return OfficeFormats.FamilyOf(Path.GetExtension(P_0.FilePath)).Value;
		}

		internal bool b(global::a.m P_0)
		{
			return P_0.Job == null;
		}

		internal bool C(global::a.m P_0)
		{
			return P_0.Job != null;
		}

		internal OfficeJob c(global::a.m P_0)
		{
			return P_0.Job;
		}

		internal bool A(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			if ((uint)status <= 1u)
			{
				return true;
			}
			return false;
		}

		internal bool a(OfficeJob P_0)
		{
			return P_0.Status == JobStatus.Done;
		}

		internal bool B(OfficeJob P_0)
		{
			return P_0.Status == JobStatus.Failed;
		}

		internal bool D(global::a.m P_0)
		{
			return P_0.Job == null;
		}

		internal IReadOnlyList<string> d(global::a.m P_0)
		{
			return new string[1] { P_0.FilePath };
		}

		internal bool E(global::a.m P_0)
		{
			JobStatus? jobStatus = P_0.Job?.Status;
			if (jobStatus.HasValue)
			{
				JobStatus valueOrDefault = jobStatus.GetValueOrDefault();
				if ((uint)valueOrDefault <= 1u)
				{
					return true;
				}
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public string A;

		public ToPdfScreen A;

		internal void A(string P_0)
		{
			this.A.m_A.A(P_0, new global::A.f<string>(this.A), false);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public TextBlock A;

		public ToPdfScreen A;

		internal void A(int P_0)
		{
			ToPdfScreen toPdfScreen = this.A;
			PdfConvertOptions pdfConvertOptions = this.A.m_A._003CClone_003E_0024();
			pdfConvertOptions.ExcelScope = (ExcelScope)P_0;
			toPdfScreen.m_A = pdfConvertOptions;
			this.A.Text = ((P_0 == 0) ? global::a.A.Tools_EverySheet : global::a.A.Tools_OnlyActive);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public PowerPointLayout[] A;

		public ToPdfScreen A;

		internal void A(int P_0)
		{
			ToPdfScreen toPdfScreen = this.A;
			PdfConvertOptions pdfConvertOptions = this.A.m_A._003CClone_003E_0024();
			pdfConvertOptions.PowerPointLayout = this.A[P_0];
			toPdfScreen.m_A = pdfConvertOptions;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public Guid A;

		public Func<OfficeJob, bool> A;

		internal bool A(OfficeJob P_0)
		{
			return P_0.BatchId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public OfficeJob A;

		internal bool A(global::a.m P_0)
		{
			return P_0.FilePath == this.A.Inputs[0];
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public OfficeJob A;

		public Func<global::a.m, bool> A;

		internal bool A(global::a.m P_0)
		{
			return P_0.Job?.Id == this.A.Id;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public Guid A;

		public Func<global::a.m, bool> A;

		internal bool A(global::a.m P_0)
		{
			OfficeJob? job = P_0.Job;
			if (job == null)
			{
				return false;
			}
			return job.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string A;

		internal bool A(global::a.m P_0)
		{
			bool flag = P_0.FilePath.Equals(this.A, StringComparison.OrdinalIgnoreCase);
			bool flag2;
			if (flag)
			{
				JobStatus? jobStatus = P_0.Job?.Status;
				if (jobStatus.HasValue)
				{
					JobStatus valueOrDefault = jobStatus.GetValueOrDefault();
					if ((uint)(valueOrDefault - 2) <= 2u)
					{
						flag2 = true;
						goto IL_0054;
					}
				}
				flag2 = false;
				goto IL_0054;
			}
			goto IL_0059;
			IL_0054:
			flag = !flag2;
			goto IL_0059;
			IL_0059:
			return flag;
		}
	}

	private readonly ToolsHost m_A;

	private readonly JobRunner m_A;

	private readonly EngineLocator m_A;

	private readonly List<global::a.m> m_A = new List<global::a.m>();

	private readonly List<string> m_A = new List<string>();

	private PdfConvertOptions m_A = new PdfConvertOptions();

	private string? m_A;

	private bool m_A;

	internal ScrollViewer A;

	internal Grid A;

	internal StackPanel A;

	internal Border A;

	internal StackPanel a;

	internal TextBlock A;

	internal TextBlock a;

	internal StackPanel B;

	internal StackPanel b;

	internal WrapPanel A;

	internal Button A;

	internal TextBlock B;

	internal StackPanel C;

	internal Border a;

	internal Grid a;

	internal DockPanel A;

	internal Button a;

	internal Button B;

	internal TextBlock b;

	private bool m_a;

	internal ToPdfScreen(ToolsHost host, JobRunner runner, EngineLocator locator)
	{
		InitializeComponent();
		this.m_A = host;
		this.m_A = runner;
		this.m_A = locator;
		A();
	}

	internal void A(IEnumerable<string> P_0)
	{
		foreach (string A in P_0)
		{
			if (Directory.Exists(A) || !OfficeFormats.FamilyOf(Path.GetExtension(A)).HasValue)
			{
				this.m_A.Add(A);
			}
			else if (!this.m_A.Any(delegate(global::a.m m2)
			{
				bool flag = m2.FilePath.Equals(A, StringComparison.OrdinalIgnoreCase);
				bool flag2;
				if (flag)
				{
					JobStatus? jobStatus = m2.Job?.Status;
					if (jobStatus.HasValue)
					{
						JobStatus valueOrDefault = jobStatus.GetValueOrDefault();
						if ((uint)(valueOrDefault - 2) <= 2u)
						{
							flag2 = true;
							goto IL_0054;
						}
					}
					flag2 = false;
					goto IL_0054;
				}
				goto IL_0059;
				IL_0054:
				flag = !flag2;
				goto IL_0059;
				IL_0059:
				return flag;
			}))
			{
				global::a.m m = new global::a.m(A, this.m_A, this.A);
				this.m_A.Add(m);
				this.B.Children.Add(m);
			}
		}
		a();
		B();
		b();
	}

	internal void A(FrameworkElement P_0)
	{
		this.A.Children.Insert(0, P_0);
		this.A.ScrollToTop();
	}

	private void A(global::a.m P_0)
	{
		int value = this.m_A.IndexOf(P_0);
		bool isKeyboardFocusWithin = P_0.IsKeyboardFocusWithin;
		this.m_A.Remove(P_0);
		this.B.Children.Remove(P_0);
		if (isKeyboardFocusWithin)
		{
			if (this.m_A.Count > 0)
			{
				this.m_A[Math.Clamp(value, 0, this.m_A.Count - 1)].Focus();
			}
			else
			{
				this.A.Focus();
			}
		}
		B();
		b();
	}

	internal void A()
	{
		this.A.Content = global::a.Z.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBj(), global::a.A.Tools_Add);
		AutomationProperties.SetName(this.A, global::a.A.Tools_Add);
		this.B.Text = global::a.A.Tools_OrDrop;
		this.B.Content = global::a.A.Tools_CancelAll;
		this.A.Text = global::a.A.Tools_NoEngine;
		this.a.Text = global::a.A.Tools_NoEngineDetail;
		this.a.Children.Clear();
		this.a.Children.Add(global::a.Z.A(global::a.A.Tools_GetLibreOffice, delegate
		{
			global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqi(), false);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN(), false));
		this.a.Children.Add(global::a.Z.A(global::a.A.Tools_CheckAgain, delegate
		{
			this.m_A.Refresh();
			b();
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), false));
		foreach (global::a.m item in this.m_A)
		{
			item.a();
		}
		a();
		B();
	}

	private void a()
	{
		this.b.Children.Clear();
		foreach (string A in this.m_A)
		{
			this.b.Children.Add(global::a.Z.A(A, delegate(string P_0)
			{
				this.m_A.A(P_0, new global::A.f<string>(A), false);
			}));
		}
	}

	private void B()
	{
		this.C.Children.Clear();
		HashSet<OfficeFamily?> hashSet = this.m_A.Select((global::a.m P_0) => OfficeFormats.FamilyOf(Path.GetExtension(P_0.FilePath))).ToHashSet();
		if (hashSet.Contains(OfficeFamily.Excel))
		{
			this.C.Children.Add(ToPdfScreen.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acf()));
			StackPanel stackPanel = new StackPanel();
			TextBlock A = global::a.Z.A((this.m_A.ExcelScope == ExcelScope.WholeWorkbook) ? global::a.A.Tools_EverySheet : global::a.A.Tools_OnlyActive, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			Border border = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adC(), new string[2]
			{
				global::a.A.Tools_WholeWorkbook,
				global::a.A.Tools_ActiveSheet
			}, (int)this.m_A.ExcelScope, delegate(int P_0)
			{
				ToPdfScreen toPdfScreen = this;
				PdfConvertOptions pdfConvertOptions = this.m_A._003CClone_003E_0024();
				pdfConvertOptions.ExcelScope = (ExcelScope)P_0;
				toPdfScreen.m_A = pdfConvertOptions;
				A.Text = ((P_0 == 0) ? global::a.A.Tools_EverySheet : global::a.A.Tools_OnlyActive);
			});
			stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Sheets, A, border));
			Border border2 = new Border
			{
				Height = 1.0
			};
			border2.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
			stackPanel.Children.Add(border2);
			CheckBox checkBox = new CheckBox
			{
				IsChecked = this.m_A.FitAllColumnsOnOnePage
			};
			checkBox.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BX());
			AutomationProperties.SetName(checkBox, global::a.A.Tools_FitColumns);
			checkBox.Checked += delegate
			{
				PdfConvertOptions pdfConvertOptions = this.m_A._003CClone_003E_0024();
				pdfConvertOptions.FitAllColumnsOnOnePage = true;
				this.m_A = pdfConvertOptions;
			};
			checkBox.Unchecked += delegate
			{
				PdfConvertOptions pdfConvertOptions = this.m_A._003CClone_003E_0024();
				pdfConvertOptions.FitAllColumnsOnOnePage = false;
				this.m_A = pdfConvertOptions;
			};
			stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_FitColumns, global::a.A.Tools_FitExplanation, checkBox));
			this.C.Children.Add(global::a.Z.A((UIElement)stackPanel));
		}
		if (hashSet.Contains(OfficeFamily.PowerPoint))
		{
			StackPanel stackPanel2 = new StackPanel
			{
				Tag = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adc()
			};
			stackPanel2.Children.Add(ToPdfScreen.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adD()));
			PowerPointLayout[] A2 = new PowerPointLayout[3]
			{
				PowerPointLayout.Handouts,
				PowerPointLayout.Slides,
				PowerPointLayout.NotesPages
			};
			Border border3 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.add(), new string[3]
			{
				global::a.A.Tools_AllSlides,
				global::a.A.Tools_OneSlidePerPage,
				global::a.A.Tools_WithNotes
			}, Array.IndexOf(A2, this.m_A.PowerPointLayout), delegate(int P_0)
			{
				ToPdfScreen toPdfScreen = this;
				PdfConvertOptions pdfConvertOptions = this.m_A._003CClone_003E_0024();
				pdfConvertOptions.PowerPointLayout = A2[P_0];
				toPdfScreen.m_A = pdfConvertOptions;
			});
			stackPanel2.Children.Add(global::a.Z.A((UIElement)global::a.Z.A(global::a.A.Tools_Slides, global::a.A.Tools_HiddenSlides, border3)));
			this.C.Children.Add(stackPanel2);
		}
		ContentControl contentControl = global::a.Z.A(Window.GetWindow(this), this.m_A, delegate(string? P_0)
		{
			this.m_A = P_0;
			B();
		});
		contentControl.Tag = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adc();
		this.C.Children.Add(contentControl);
		C();
	}

	private static TextBlock A(string P_0)
	{
		TextBlock textBlock = global::a.Z.A(P_0, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), FontWeights.SemiBold);
		textBlock.Margin = new Thickness(4.0, 4.0, 0.0, 10.0);
		return textBlock;
	}

	internal void b()
	{
		OfficeFamily[] array = (from P_0 in this.m_A
			where P_0.Job == null
			select OfficeFormats.FamilyOf(Path.GetExtension(P_0.FilePath)).Value).Distinct().ToArray();
		this.m_A = ((array.Length == 0) ? ((IEnumerable<OfficeFamily>)Enum.GetValues<OfficeFamily>()) : ((IEnumerable<OfficeFamily>)array)).Any((OfficeFamily P_0) => this.m_A.Best(P_0) == null);
		this.A.Visibility = ((!this.m_A) ? Visibility.Collapsed : Visibility.Visible);
		C();
	}

	private void C()
	{
		int num = this.m_A.Count((global::a.m P_0) => P_0.Job == null);
		OfficeJob[] array = (from P_0 in this.m_A
			where P_0.Job != null
			select P_0.Job).ToArray();
		bool flag = array.Any(delegate(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			return (uint)status <= 1u;
		});
		this.A.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		foreach (FrameworkElement child in this.C.Children)
		{
			if (child.Tag as string == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adc())
			{
				child.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
			}
		}
		this.B.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Content = ((flag && num == 0) ? global::a.A.Tools_Working : global::a.A.A(global::a.A.Tools_ConvertFiles, (num == 0) ? this.m_A.Count : num));
		this.a.IsEnabled = num > 0 && !this.m_A;
		this.a.Opacity = (this.a.IsEnabled ? 1.0 : 0.45);
		this.b.Text = ((num == 0 && array.Length != 0) ? global::a.A.A(global::a.A.Tools_BatchProgress, array.Count((OfficeJob P_0) => P_0.Status == JobStatus.Done), array.Length, array.Count((OfficeJob P_0) => P_0.Status == JobStatus.Failed)) : global::a.A.A(global::a.A.Tools_FileCount, num));
	}

	internal void A(bool P_0 = false)
	{
		if (P_0)
		{
			this.m_A = new PdfConvertOptions();
			this.m_A = null;
			B();
		}
		b();
		global::a.m[] array = this.m_A.Where((global::a.m m) => m.Job == null).ToArray();
		if (this.m_A || array.Length == 0)
		{
			return;
		}
		Guid A = this.m_A.Enqueue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ(), ((IEnumerable<global::a.m>)array).Select((Func<global::a.m, IReadOnlyList<string>>)((global::a.m m) => new string[1] { m.FilePath })).ToArray(), this.m_A, this.m_A);
		foreach (OfficeJob A2 in this.m_A.Jobs.Where((OfficeJob officeJob) => officeJob.BatchId == A))
		{
			array.First((global::a.m m) => m.FilePath == A2.Inputs[0]).a(A2);
		}
		C();
	}

	internal void A(OfficeJob P_0)
	{
		foreach (global::a.m item in this.m_A.Where((global::a.m m) => m.Job?.Id == P_0.Id))
		{
			item.a(P_0);
		}
		C();
	}

	internal void A(Guid P_0)
	{
		global::a.m[] array = this.m_A.Where(delegate(global::a.m m2)
		{
			OfficeJob? job = m2.Job;
			return job != null && job.Id == P_0;
		}).ToArray();
		foreach (global::a.m m in array)
		{
			A(m);
		}
	}

	private void OnAdd(object sender, RoutedEventArgs e)
	{
		A(global::a.Z.A(Window.GetWindow(this)));
	}

	private void OnConvert(object sender, RoutedEventArgs e)
	{
		A(false);
	}

	private void OnCancelAll(object sender, RoutedEventArgs e)
	{
		foreach (global::a.m item in this.m_A.Where(delegate(global::a.m P_0)
		{
			JobStatus? jobStatus = P_0.Job?.Status;
			if (jobStatus.HasValue)
			{
				JobStatus valueOrDefault = jobStatus.GetValueOrDefault();
				if ((uint)valueOrDefault <= 1u)
				{
					return true;
				}
			}
			return false;
		}))
		{
			this.m_A.Cancel(item.Job.Id);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adE(), UriKind.Relative);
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
			break;
		case 2:
			this.A = (Grid)P_1;
			break;
		case 3:
			this.A = (StackPanel)P_1;
			break;
		case 4:
			this.A = (Border)P_1;
			break;
		case 5:
			this.a = (StackPanel)P_1;
			break;
		case 6:
			this.A = (TextBlock)P_1;
			break;
		case 7:
			this.a = (TextBlock)P_1;
			break;
		case 8:
			this.B = (StackPanel)P_1;
			break;
		case 9:
			this.b = (StackPanel)P_1;
			break;
		case 10:
			this.A = (WrapPanel)P_1;
			break;
		case 11:
			this.A = (Button)P_1;
			this.A.Click += OnAdd;
			break;
		case 12:
			this.B = (TextBlock)P_1;
			break;
		case 13:
			this.C = (StackPanel)P_1;
			break;
		case 14:
			this.a = (Border)P_1;
			break;
		case 15:
			this.a = (Grid)P_1;
			break;
		case 16:
			this.A = (DockPanel)P_1;
			break;
		case 17:
			this.a = (Button)P_1;
			this.a.Click += OnConvert;
			break;
		case 18:
			this.B = (Button)P_1;
			this.B.Click += OnCancelAll;
			break;
		case 19:
			this.b = (TextBlock)P_1;
			break;
		default:
			this.m_a = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	private void c()
	{
		this.m_A.Refresh();
		b();
	}

	[CompilerGenerated]
	private void A(object P_0, RoutedEventArgs P_1)
	{
		PdfConvertOptions pdfConvertOptions = this.m_A._003CClone_003E_0024();
		pdfConvertOptions.FitAllColumnsOnOnePage = true;
		this.m_A = pdfConvertOptions;
	}

	[CompilerGenerated]
	private void a(object P_0, RoutedEventArgs P_1)
	{
		PdfConvertOptions pdfConvertOptions = this.m_A._003CClone_003E_0024();
		pdfConvertOptions.FitAllColumnsOnOnePage = false;
		this.m_A = pdfConvertOptions;
	}

	[CompilerGenerated]
	private void a(string? P_0)
	{
		this.m_A = P_0;
		B();
	}

	[CompilerGenerated]
	private bool A(OfficeFamily P_0)
	{
		return this.m_A.Best(P_0) == null;
	}
}

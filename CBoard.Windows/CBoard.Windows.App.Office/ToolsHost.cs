using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using CBoard.Windows.Office;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using a;
using b;

namespace CBoard.Windows.App.Office;

internal sealed class ToolsHost : UserControl, global::a.M, IDisposable, IAsyncDisposable, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<string, string> A;

		public static Func<OfficeJob, bool> A;

		internal string A(string P_0)
		{
			return P_0;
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
	}

	[CompilerGenerated]
	private sealed class B
	{
		public ToolsHost A;

		public bool A;

		internal void A()
		{
			Window window = Window.GetWindow(this.A);
			if (window != null && window.IsActive)
			{
				if (this.A)
				{
					this.A.m_A.Focus();
				}
				else
				{
					this.A.b.Focus();
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public RotateTransform A;

		internal void A()
		{
			this.A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(Motion.Enabled ? 0.8 : 2.4))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
		}

		internal void a()
		{
			this.A.BeginAnimation(RotateTransform.AngleProperty, null);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public OfficeJob A;

		public string A;

		internal bool A(global::a.u P_0)
		{
			return P_0.Id == ((this.A.ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() : this.A.ToolId);
		}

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
	private sealed class c
	{
		public Guid A;

		internal bool A(OfficeJob P_0)
		{
			if (P_0.BatchId == this.A)
			{
				return P_0.Error == OfficeErrorKind.DiskFull;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public ToolsHost A;

		public Task A;

		public Application A;

		public Action A;

		internal async Task? A()
		{
			_ = 1;
			try
			{
				try
				{
					this.A.m_A.Dispose();
				}
				finally
				{
					this.A.m_A.Dispose();
				}
				await this.A.Recovery.ConfigureAwait(continueOnCapturedContext: false);
				await this.A.ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				if (this.A.m_A != null)
				{
					OfficeTelemetry.Emitted -= this.A.m_A;
				}
				if (this.A != null && !this.A.Dispatcher.HasShutdownStarted)
				{
					this.A.Dispatcher.BeginInvoke((Action)delegate
					{
						this.A.Exit -= this.A.OnExit;
					});
				}
			}
		}

		internal void a()
		{
			this.A.Exit -= this.A.OnExit;
		}
	}

	private readonly Action<string, string> m_A;

	private readonly EngineLocator m_A;

	private readonly JobRunner m_A;

	private readonly ToolsHome m_A;

	private readonly ToPdfScreen m_A;

	private readonly Dictionary<string, PdfToolsScreen> m_A;

	private readonly JobsDrawer m_A;

	private readonly PdfWorkspace m_A;

	private readonly DockPanel m_A;

	private readonly DispatcherTimer m_A;

	private readonly HashSet<Guid> m_A = new HashSet<Guid>();

	private readonly HashSet<Guid> m_a = new HashSet<Guid>();

	private readonly Action m_A;

	private string? m_A;

	private string[] m_A = Array.Empty<string>();

	private bool m_A;

	private readonly Action<string>? m_A;

	[CompilerGenerated]
	private readonly Task m_A;

	[CompilerGenerated]
	private Task m_a = Task.CompletedTask;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(60L);

	[CompilerGenerated]
	private readonly Action? m_a;

	internal StackPanel A;

	internal Button A;

	internal StackPanel a;

	internal TextBlock A;

	internal Button a;

	internal System.Windows.Shapes.Path A;

	internal Grid A;

	internal TextBlock a;

	internal Border A;

	internal TextBlock B;

	internal TextBlock b;

	internal TextBlock C;

	internal ContentControl A;

	internal ContentControl a;

	internal Border a;

	internal Button B;

	internal TextBlock c;

	internal TextBlock D;

	internal StackPanel B;

	internal TextBlock d;

	private bool m_a;

	public bool IsPdfWorkspace
	{
		get
		{
			string text = this.m_A;
			if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS())
			{
				return true;
			}
			return false;
		}
	}

	public bool HasUnsavedPdfChanges => this.m_A.HasUnsavedChanges;

	public bool IsIdle
	{
		get
		{
			if (this.m_A == null && this.m_A.Files.Count == 0)
			{
				return this.m_A.Jobs.Count == 0;
			}
			return false;
		}
	}

	internal global::a.t? PdfSharing
	{
		init
		{
			this.m_A.Sharing = sharing;
		}
	}

	internal bool WordEngineAvailable
	{
		get
		{
			if (!this.m_A)
			{
				return this.m_A.Best(OfficeFamily.Word) != null;
			}
			return false;
		}
	}

	internal Task Recovery
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	internal Task Shutdown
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

	internal Action? PremiumRequested
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = action;
		}
	}

	public Task<bool> A()
	{
		return this.m_A.j();
	}

	public void a()
	{
		this.m_A.m();
	}

	public ToolsHost(Action<string, string> notify, EngineLocator? locator = null, Action<string>? telemetry = null, string? dataFolder = null)
	{
		InitializeComponent();
		this.m_A = notify;
		this.m_A = locator ?? new EngineLocator();
		this.m_A = telemetry;
		if (this.m_A != null)
		{
			OfficeTelemetry.Emitted += this.m_A;
		}
		this.m_A = ((dataFolder == null) ? Task.CompletedTask : OfficeRecovery.CleanupAsync(dataFolder));
		this.m_A = new JobRunner(new e<IOfficeTool>(new IOfficeTool[12]
		{
			new ToPdfTool(this.m_A),
			new PicturesToPdfTool(),
			new PdfToPicturesTool(),
			new MergePdfTool(),
			new SplitPdfTool(),
			new ExtractPdfTool(),
			new CompressPdfTool(),
			new ConvertPictureTool(),
			new CompressPictureTool(),
			new MergeExcelTool(this.m_A),
			new MergeWordTool(this.m_A),
			new PdfToWordTool(this.m_A)
		}), new DispatcherSynchronizationContext(base.Dispatcher));
		this.m_A = new ToolsHome(this);
		this.m_A = new ToPdfScreen(this, this.m_A, this.m_A);
		this.m_A = new string[10]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()
		}.ToDictionary((string P_0) => P_0, (string P_0) => new PdfToolsScreen(this, this.m_A, P_0));
		this.m_A = new JobsDrawer(this.m_A, delegate
		{
			A(false);
		});
		this.m_A = (DockPanel)this.a.Parent;
		this.m_A = new PdfWorkspace(delegate
		{
			A(null, null, false);
		}, delegate(string P_0)
		{
			A(P_0, null, false);
		});
		this.m_A.ExtractRequested = async delegate(ExtractPdfOptions P_0, string P_1)
		{
			if (await A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ()))
			{
				this.m_A.Enqueue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat(), new global::A.f<IReadOnlyList<string>>(new global::A.f<string>(this.m_A.DocumentPath)), System.IO.Path.GetDirectoryName(P_1), P_0);
			}
		};
		this.m_A.OrganizeAllowed = () => A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ());
		this.m_A = delegate
		{
			base.Dispatcher.BeginInvoke(new Action(OnUsesChanged));
		};
		global::b.Z.Changed += this.m_A;
		global::C.e.Changed += this.m_A;
		this.a.Content = this.m_A;
		this.m_A = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(5L)
		};
		this.m_A.Tick += delegate
		{
			D();
		};
		this.m_A.JobChanged += OnJobChanged;
		this.m_A.JobRemoved += OnJobRemoved;
		this.m_A.BatchBlocked += OnBatchBlocked;
		Application current = Application.Current;
		if (current != null)
		{
			current.Exit += OnExit;
		}
		A(null, null, false);
	}

	public async void A(string? P_0, IReadOnlyList<string>? files, bool P_2)
	{
		await a(P_0, files, P_2);
	}

	private async Task a(string? toolId, IReadOnlyList<string>? files, bool P_2)
	{
		if (this.m_A)
		{
			return;
		}
		bool flag;
		if (toolId == null)
		{
			global::b.Z.a();
		}
		else
		{
			flag = global::b.Z.A(toolId) && global::b.Z.Limited;
			if (flag)
			{
				flag = !(await this.A(toolId, files));
			}
			if (flag)
			{
				return;
			}
		}
		string text = toolId;
		flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS()) ? true : false);
		bool A = flag;
		if (IsPdfWorkspace && !A)
		{
			if (!(await this.m_A.j()))
			{
				this.m_A.Y();
				return;
			}
			this.m_A.z();
		}
		this.m_A = toolId;
		if (this.a.Parent is Panel panel)
		{
			panel.Children.Remove(this.a);
		}
		this.m_A.A((UIElement?)null);
		if (A)
		{
			this.m_A.A(this.a);
		}
		else if (toolId != null)
		{
			this.m_A.Children.Insert(0, this.a);
		}
		this.a.Visibility = ((toolId != null) ? Visibility.Collapsed : Visibility.Visible);
		(Window.GetWindow(this) as MainWindow)?.b(A);
		if (this.A.Parent is Panel panel2)
		{
			panel2.Children.Remove(this.A);
		}
		PdfToolsScreen value;
		if (toolId == null)
		{
			this.A.Content = this.m_A;
			this.m_A.A(this.A);
			if (files != null)
			{
				this.m_A.A(files, true);
			}
		}
		else if (toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ())
		{
			this.A.Content = this.m_A;
			this.m_A.A(this.A);
			if (files != null)
			{
				this.m_A.A(files);
			}
			this.m_A.b();
		}
		else if (A)
		{
			this.A.Content = this.m_A;
			this.m_A.A(toolId);
			this.m_A.A(files);
		}
		else if (this.m_A.TryGetValue(toolId, out value))
		{
			this.A.Content = value;
			value.a(this.A);
			if (files != null)
			{
				PdfToolsScreen pdfToolsScreen = value;
				flag = P_2;
				if (!flag)
				{
					text = toolId;
					bool flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA()) ? true : false);
					flag = flag2;
				}
				pdfToolsScreen.A(files, flag);
			}
		}
		else
		{
			this.m_A = files?.ToArray() ?? Array.Empty<string>();
			b();
		}
		C();
		this.b.Focusable = true;
		AutomationProperties.SetName(this.b, global::a.A.Tools_Title + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + this.b.Text);
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			Window window = Window.GetWindow(this);
			if (window != null && window.IsActive)
			{
				if (A)
				{
					this.m_A.Focus();
				}
				else
				{
					this.b.Focus();
				}
			}
		});
		if (!A)
		{
			global::a.Z.A((FrameworkElement)this.A.Content);
		}
		if (P_2 && toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ())
		{
			this.m_A.A(true);
		}
		flag = P_2;
		if (flag)
		{
			text = toolId;
			bool flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			PdfToolsScreen pdfToolsScreen2 = this.m_A[toolId];
			await pdfToolsScreen2.Loading;
			await pdfToolsScreen2.B(true);
		}
	}

	private async Task<bool> A(string P_0, IReadOnlyList<string>? files)
	{
		Task<ToolAccess> task = global::b.Z.B(P_0);
		if (await Task.WhenAny(task, Task.Delay(300)) != task && !this.m_A)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			this.m_A.A(P_0, true);
			Mouse.OverrideCursor = Cursors.AppStarting;
			try
			{
				await task;
				if (stopwatch.ElapsedMilliseconds < 400)
				{
					await Task.Delay(400 - (int)stopwatch.ElapsedMilliseconds);
				}
			}
			finally
			{
				Mouse.OverrideCursor = null;
				this.m_A.A(P_0, false);
			}
		}
		ToolAccess toolAccess = await task;
		if (toolAccess == ToolAccess.Open || this.m_A)
		{
			return !this.m_A;
		}
		bool flag = P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() && files == null && IsPdfWorkspace;
		if (!flag && this.m_A != null)
		{
			await a(null, files, false);
		}
		else if (!flag && files != null)
		{
			this.m_A.A(files, true);
		}
		bool num = await A(P_0, toolAccess, flag);
		if (!num && flag)
		{
			this.m_A.Y();
		}
		return num;
	}

	internal async Task<bool> A(string P_0)
	{
		if (!global::b.Z.A(P_0) || !global::b.Z.Limited)
		{
			return true;
		}
		if (global::b.Z.Offline)
		{
			return await A(P_0, ToolAccess.Offline, false);
		}
		bool flag = !global::b.Z.a(P_0);
		if (!flag)
		{
			flag = await A(P_0, ToolAccess.UsedUp, false);
		}
		return flag;
	}

	private async Task<bool> A(string P_0, ToolAccess P_1, bool P_2)
	{
		while (P_1 != ToolAccess.Open && !this.m_A)
		{
			IReadOnlyList<string> readOnlyList2;
			if (!P_2)
			{
				if (this.m_A != null)
				{
					IReadOnlyList<string> readOnlyList = Array.Empty<string>();
					readOnlyList2 = readOnlyList;
				}
				else
				{
					readOnlyList2 = this.m_A.Files;
				}
			}
			else
			{
				IReadOnlyList<string> readOnlyList = Array.Empty<string>();
				readOnlyList2 = readOnlyList;
			}
			IReadOnlyList<string> readOnlyList3 = readOnlyList2;
			object obj;
			if (P_2)
			{
				string documentPath = this.m_A.DocumentPath;
				if (documentPath != null)
				{
					obj = global::a.A.A(global::a.A.Tools_InviteKeptView, System.IO.Path.GetFileName(documentPath));
					goto IL_00d4;
				}
			}
			obj = ((readOnlyList3.Count == 1) ? global::a.A.A(global::a.A.Tools_InviteKept, System.IO.Path.GetFileName(readOnlyList3[0])) : ((readOnlyList3.Count > 1) ? global::a.A.A(global::a.A.Tools_InviteKeptMany, readOnlyList3.Count) : null));
			goto IL_00d4;
			IL_00d4:
			string kept = (string)obj;
			if (this.m_A == null)
			{
				this.m_A.B();
			}
			ToolInviteDialog toolInviteDialog = new ToolInviteDialog(Window.GetWindow(this), P_0, P_1 == ToolAccess.Offline, kept);
			toolInviteDialog.ShowDialog();
			if (!toolInviteDialog.Accepted)
			{
				return false;
			}
			if (P_1 == ToolAccess.UsedUp)
			{
				PremiumRequested?.Invoke();
				return false;
			}
			P_1 = await global::b.Z.B(P_0);
		}
		return !this.m_A;
	}

	internal async void A(OfficeJob P_0)
	{
		bool flag = this.m_a.Contains(P_0.BatchId);
		if (!flag)
		{
			flag = await A((P_0.ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() : P_0.ToolId);
		}
		if (flag)
		{
			this.m_A.Retry(P_0.Id);
		}
	}

	internal bool A(Guid P_0)
	{
		if (this.m_a.Contains(P_0))
		{
			return global::b.Z.Limited;
		}
		return false;
	}

	private void OnUsesChanged()
	{
		if (this.m_A)
		{
			return;
		}
		this.m_A.a();
		foreach (PdfToolsScreen value in this.m_A.Values)
		{
			value.o();
		}
		this.m_A.f();
	}

	private void b()
	{
		if (this.A.Parent is Panel panel)
		{
			panel.Children.Remove(this.A);
		}
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(this.A);
		stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Coming, 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		Grid grid = new Grid
		{
			Margin = new Thickness(24.0, 18.0, 40.0, 40.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			MaxWidth = 760.0
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(0.0)
		});
		grid.Children.Add(stackPanel);
		this.A.Content = new ScrollViewer
		{
			Content = grid,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			Focusable = false
		};
	}

	public void B()
	{
		if (this.m_A)
		{
			return;
		}
		this.m_A.A();
		this.m_A.A();
		foreach (PdfToolsScreen value in this.m_A.Values)
		{
			value.O();
		}
		this.m_A.A();
		this.m_A.Y();
		bool flag = this.m_A != null;
		if (flag)
		{
			string text = this.m_A;
			bool flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS()) ? true : false);
			flag = !flag2;
		}
		if (flag && !this.m_A.ContainsKey(this.m_A))
		{
			b();
		}
		C();
		D();
	}

	private void C()
	{
		global::a.u u = global::a.V.All.FirstOrDefault((global::a.u P_0) => P_0.Id == this.m_A);
		this.b.Text = u?.Name ?? global::a.A.Tools_Title;
		TextBlock textBlock = this.C;
		string text = this.m_A;
		string text2;
		char c;
		if (text != null)
		{
			if (text == null)
			{
				goto IL_0243;
			}
			switch (text.Length)
			{
			case 15:
				break;
			case 9:
				goto IL_00b9;
			case 11:
				goto IL_00d9;
			case 6:
				goto IL_00f9;
			case 12:
				goto IL_0177;
			case 16:
				goto IL_018c;
			case 10:
				goto IL_01cb;
			default:
				goto IL_0243;
			}
			c = text[1];
			if (c != 'd')
			{
				if (c != 'i')
				{
					if (c != 'o' || !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()))
					{
						goto IL_0243;
					}
					text2 = global::a.A.Tools_ConvertPictureDescription;
				}
				else
				{
					if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()))
					{
						goto IL_0243;
					}
					text2 = global::a.A.Tools_PicturesDescription;
				}
			}
			else
			{
				if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()))
				{
					goto IL_0243;
				}
				text2 = global::a.A.Tools_PdfPicturesDescription;
			}
		}
		else
		{
			text2 = global::a.A.Tools_HomeDescription;
		}
		goto IL_0250;
		IL_00b9:
		c = text[0];
		if (c != 'm')
		{
			if (c != 's' || !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn()))
			{
				goto IL_0243;
			}
			text2 = global::a.A.Tools_SplitDescription;
		}
		else
		{
			if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
			{
				goto IL_0243;
			}
			text2 = global::a.A.Tools_MergeDescription;
		}
		goto IL_0250;
		IL_0177:
		if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()))
		{
			goto IL_0243;
		}
		text2 = global::a.A.Tools_CompressDescription;
		goto IL_0250;
		IL_00f9:
		if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ()))
		{
			goto IL_0243;
		}
		text2 = global::a.A.Tools_ToPdfDescription;
		goto IL_0250;
		IL_0250:
		textBlock.Text = text2;
		this.A.Content = global::a.Z.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCK(), global::a.A.Tools_Title, 14.0, 2.2, 4.0);
		AutomationProperties.SetName(this.A, global::a.A.Tools_Title);
		this.A.Visibility = ((this.m_A == null) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Text = global::a.A.Tools_Jobs;
		this.A.Text = global::a.A.Tools_Local;
		AutomationProperties.SetName(this.B, global::a.A.Tools_Close);
		this.c();
		return;
		IL_018c:
		if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA()))
		{
			goto IL_0243;
		}
		text2 = global::a.A.Tools_CompressPictureDescription;
		goto IL_0250;
		IL_01cb:
		if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()))
		{
			goto IL_0243;
		}
		text2 = global::a.A.Tools_WordDescription;
		goto IL_0250;
		IL_00d9:
		c = text[0];
		if (c != 'm')
		{
			if (c != 'p' || !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
			{
				goto IL_0243;
			}
			text2 = global::a.A.Tools_PdfToWordDescription;
		}
		else
		{
			if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()))
			{
				goto IL_0243;
			}
			text2 = global::a.A.Tools_ExcelDescription;
		}
		goto IL_0250;
		IL_0243:
		text2 = u?.Description;
		goto IL_0250;
	}

	private void c()
	{
		int num = this.m_A.Jobs.Count(delegate(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			return (uint)status <= 1u;
		});
		this.B.Text = num.ToString(CultureInfo.CurrentCulture);
		AutomationProperties.SetName(this.a, (num > 0) ? global::a.A.A(global::a.A.Tools_JobsRunning, num) : global::a.A.Tools_Jobs);
		bool num2 = this.A.Visibility == Visibility.Visible;
		this.A.Visibility = ((num <= 0) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((num > 0) ? Visibility.Collapsed : Visibility.Visible);
		if (num2 == num > 0)
		{
			return;
		}
		Motion.WhileVisible(this.A, null, null);
		if (num > 0)
		{
			RotateTransform A = (RotateTransform)this.A.RenderTransform;
			Motion.WhileVisible(this.A, delegate
			{
				A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(Motion.Enabled ? 0.8 : 2.4))
				{
					RepeatBehavior = RepeatBehavior.Forever
				}));
			}, delegate
			{
				A.BeginAnimation(RotateTransform.AngleProperty, null);
			});
		}
	}

	private void OnJobChanged(object? sender, OfficeJob job)
	{
		if (this.m_A)
		{
			return;
		}
		if (job.Status == JobStatus.Waiting)
		{
			this.m_A.Remove(job.Id);
		}
		string text = ((job.ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() : job.ToolId);
		if (job.Status == JobStatus.Done && job.Outputs.Count > 0 && !(job.Result is CompressResult { KeptOriginal: not false }) && global::b.Z.A(text) && global::b.Z.Limited && this.m_a.Add(job.BatchId))
		{
			global::b.Z.b(text);
		}
		this.m_A.A(job);
		if (this.m_A.TryGetValue(job.ToolId, out PdfToolsScreen value))
		{
			value.a(job);
		}
		this.m_A.A(job, this.m_A);
		this.m_A.A(job);
		c();
		JobStatus status = job.Status;
		bool flag = (uint)(status - 2) <= 1u;
		if (!flag || !this.m_A.Add(job.Id))
		{
			return;
		}
		string text2 = ((job.Status != JobStatus.Done) ? (job.DisplayName + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.A(global::a.A.Tools_Failed, global::a.V.A(job.Error ?? OfficeErrorKind.Unknown, job.EncryptedPdfTooLarge))) : ((job.Result is CompressResult { KeptOriginal: not false }) ? global::a.A.Tools_CompressNoGain : global::a.A.A(global::a.A.Tools_Ready, System.IO.Path.GetFileName(job.Outputs.FirstOrDefault() ?? job.DisplayName))));
		this.d.Text = text2;
		UIElementAutomationPeer.CreatePeerForElement(this.d)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
		bool flag2 = Window.GetWindow(this)?.IsActive ?? false;
		if (!(job.ToolId == this.m_A && base.IsVisible && flag2))
		{
			if (!flag2)
			{
				this.m_A(text2, global::a.A.Tools_Local);
			}
			else
			{
				A(job, text2);
			}
		}
	}

	private void OnJobRemoved(object? sender, Guid id)
	{
		if (this.m_A)
		{
			return;
		}
		this.m_A.A(id);
		this.m_A.A(id);
		this.m_A.A(id);
		foreach (PdfToolsScreen value in this.m_A.Values)
		{
			value.A(id);
		}
		c();
	}

	private void A(OfficeJob P_0, string P_1)
	{
		this.c.Text = P_1;
		this.D.Visibility = ((!this.A(P_0.BatchId)) ? Visibility.Collapsed : Visibility.Visible);
		if (this.A(P_0.BatchId))
		{
			this.D.Text = global::a.A.A(global::a.A.Tools_FreeSpent, global::a.V.All.First((global::a.u u) => u.Id == ((P_0.ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ() : P_0.ToolId)).Name, global::b.Z.A(DateTimeOffset.Now));
		}
		this.B.Children.Clear();
		string A = P_0.Outputs.FirstOrDefault();
		if (A != null)
		{
			this.B.Children.Add(global::a.Z.A(global::a.A.Tools_Open, delegate
			{
				global::a.Z.A(A, false);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
			this.B.Children.Add(global::a.Z.A(global::a.A.Tools_ShowFolder, delegate
			{
				global::a.Z.A(A, true);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
		}
		this.a.Visibility = Visibility.Visible;
		global::a.Z.A(this.a, 0.0, 16.0, 420.0, 0.0, Motion.SpringIsland);
		this.m_A.Stop();
		this.m_A.Start();
	}

	private void OnBatchBlocked(object? sender, Guid batch)
	{
		if (this.m_A)
		{
			return;
		}
		OfficeJob officeJob = this.m_A.Jobs.FirstOrDefault((OfficeJob P_0) => P_0.BatchId == batch && P_0.Error == OfficeErrorKind.DiskFull);
		if (officeJob != null)
		{
			string drive = System.IO.Path.GetPathRoot(officeJob.OutputFolder ?? officeJob.Inputs[0])?.TrimEnd('\\') ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			DiskFullDialog diskFullDialog = new DiskFullDialog(Window.GetWindow(this), drive);
			diskFullDialog.ShowDialog();
			string folder = diskFullDialog.Folder;
			if (folder != null)
			{
				this.m_A.ResumeBatch(batch, folder);
			}
			else
			{
				this.m_A.CancelBatch(batch);
			}
		}
	}

	private void A(bool P_0)
	{
		this.a.Visibility = ((!P_0) ? Visibility.Collapsed : Visibility.Visible);
		if (P_0)
		{
			global::a.Z.A(this.a, 40.0, 0.0, 420.0);
			this.m_A.a();
		}
		else
		{
			this.a.Focus();
		}
	}

	private void OnJobs(object sender, RoutedEventArgs e)
	{
		A(this.a.Visibility != Visibility.Visible);
	}

	private void OnBack(object sender, RoutedEventArgs e)
	{
		A(null, null, false);
	}

	private void OnToastClose(object sender, RoutedEventArgs e)
	{
		D();
	}

	private void D()
	{
		this.m_A.Stop();
		this.a.Visibility = Visibility.Collapsed;
	}

	private void OnDragOver(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effects = (e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None);
			if (this.m_A == null)
			{
				this.m_A.A(e.Effects == DragDropEffects.Copy);
			}
			e.Handled = true;
		}
	}

	private void OnDragLeave(object sender, DragEventArgs e)
	{
		Point position = e.GetPosition(this);
		if (position.X < 0.0 || position.Y < 0.0 || position.X >= base.ActualWidth || position.Y >= base.ActualHeight)
		{
			this.m_A.A(false);
		}
	}

	private void OnDrop(object sender, DragEventArgs e)
	{
		if (!e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			return;
		}
		this.m_A.A(false);
		if (e.Data.GetData(DataFormats.FileDrop) is string[] array)
		{
			PdfToolsScreen value;
			if (this.m_A == null)
			{
				this.m_A.A(array);
			}
			else if (this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ())
			{
				this.m_A.A(array);
			}
			else if (IsPdfWorkspace)
			{
				this.m_A.A(array);
			}
			else if (this.m_A.TryGetValue(this.m_A, out value))
			{
				value.A(array);
			}
			else
			{
				this.m_A = this.m_A.Concat(array).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
			}
		}
		e.Handled = true;
	}

	private void OnExit(object? sender, ExitEventArgs e)
	{
		if (sender is Application application)
		{
			application.Exit -= OnExit;
		}
		Dispose();
		try
		{
			if (!Shutdown.Wait(ToolsHost.m_A))
			{
				OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akG(), OfficeErrorKind.Timeout);
			}
		}
		catch (AggregateException ex)
		{
			OfficeTelemetry.Failure(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akG(), OfficeErrors.Classify(ex.GetBaseException()));
		}
	}

	public ValueTask DisposeAsync()
	{
		Dispose();
		return new ValueTask(Shutdown.WaitAsync(ToolsHost.m_A));
	}

	public void Dispose()
	{
		if (this.m_A)
		{
			return;
		}
		this.m_A = true;
		base.IsEnabled = false;
		global::b.Z.Changed -= this.m_A;
		global::C.e.Changed -= this.m_A;
		this.m_A.Stop();
		this.m_A.Dispose();
		foreach (PdfToolsScreen value in this.m_A.Values)
		{
			value.Dispose();
		}
		Task A = this.m_A.Closing;
		Application A2 = Application.Current;
		Shutdown = Task.Run(async delegate
		{
			_ = 1;
			try
			{
				try
				{
					this.m_A.Dispose();
				}
				finally
				{
					this.m_A.Dispose();
				}
				await Recovery.ConfigureAwait(continueOnCapturedContext: false);
				await A.ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				if (this.m_A != null)
				{
					OfficeTelemetry.Emitted -= this.m_A;
				}
				if (A2 != null && !base.Dispatcher.HasShutdownStarted)
				{
					base.Dispatcher.BeginInvoke((Action)delegate
					{
						A2.Exit -= OnExit;
					});
				}
			}
		});
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqg(), UriKind.Relative);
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
			((ToolsHost)P_1).PreviewDragOver += OnDragOver;
			((ToolsHost)P_1).PreviewDragLeave += OnDragLeave;
			((ToolsHost)P_1).PreviewDrop += OnDrop;
			break;
		case 2:
			this.A = (StackPanel)P_1;
			break;
		case 3:
			this.A = (Button)P_1;
			this.A.Click += OnBack;
			break;
		case 4:
			this.a = (StackPanel)P_1;
			break;
		case 5:
			this.A = (TextBlock)P_1;
			break;
		case 6:
			this.a = (Button)P_1;
			this.a.Click += OnJobs;
			break;
		case 7:
			this.A = (System.Windows.Shapes.Path)P_1;
			break;
		case 8:
			this.A = (Grid)P_1;
			break;
		case 9:
			this.a = (TextBlock)P_1;
			break;
		case 10:
			this.A = (Border)P_1;
			break;
		case 11:
			this.B = (TextBlock)P_1;
			break;
		case 12:
			this.b = (TextBlock)P_1;
			break;
		case 13:
			this.C = (TextBlock)P_1;
			break;
		case 14:
			this.A = (ContentControl)P_1;
			break;
		case 15:
			this.a = (ContentControl)P_1;
			break;
		case 16:
			this.a = (Border)P_1;
			break;
		case 17:
			this.B = (Button)P_1;
			this.B.Click += OnToastClose;
			break;
		case 18:
			this.c = (TextBlock)P_1;
			break;
		case 19:
			this.D = (TextBlock)P_1;
			break;
		case 20:
			this.B = (StackPanel)P_1;
			break;
		case 21:
			this.d = (TextBlock)P_1;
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
	private PdfToolsScreen a(string P_0)
	{
		return new PdfToolsScreen(this, this.m_A, P_0);
	}

	[CompilerGenerated]
	private void d()
	{
		A(false);
	}

	[CompilerGenerated]
	private void E()
	{
		A(null, null, false);
	}

	[CompilerGenerated]
	private void B(string P_0)
	{
		A(P_0, null, false);
	}

	[CompilerGenerated]
	private async void A(ExtractPdfOptions P_0, string P_1)
	{
		if (await A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ()))
		{
			this.m_A.Enqueue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat(), new global::A.f<IReadOnlyList<string>>(new global::A.f<string>(this.m_A.DocumentPath)), System.IO.Path.GetDirectoryName(P_1), P_0);
		}
	}

	[CompilerGenerated]
	private Task<bool> e()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ());
	}

	[CompilerGenerated]
	private void F()
	{
		base.Dispatcher.BeginInvoke(new Action(OnUsesChanged));
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		D();
	}

	[CompilerGenerated]
	private bool A(global::a.u P_0)
	{
		return P_0.Id == this.m_A;
	}
}

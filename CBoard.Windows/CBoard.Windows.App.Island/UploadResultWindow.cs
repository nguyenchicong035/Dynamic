using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class UploadResultWindow : Window, IComponentConnector, IStyleConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<global::A.R, bool> A;

		public static Func<global::A.R, bool> a;

		public static Func<global::A.R, global::b.V> A;

		public static Func<global::A.R, bool> B;

		public static Func<global::A.R, string> A;

		internal bool A(global::A.R P_0)
		{
			return (object)P_0.Url != null;
		}

		internal bool a(global::A.R P_0)
		{
			return P_0.Video;
		}

		internal global::b.V B(global::A.R P_0)
		{
			return new global::b.V(P_0);
		}

		internal bool b(global::A.R P_0)
		{
			return (object)P_0.Url != null;
		}

		internal string C(global::A.R P_0)
		{
			return P_0.Url.AbsoluteUri;
		}
	}

	private readonly global::B.q m_A;

	private readonly DispatcherTimer m_A;

	private IReadOnlyList<global::A.R> m_A = Array.Empty<global::A.R>();

	private bool m_A;

	internal Canvas A;

	internal Border A;

	internal DropShadowEffect A;

	internal Grid A;

	internal Button A;

	internal TextBlock A;

	internal TextBlock a;

	internal ItemsControl A;

	internal Button a;

	internal TextBlock B;

	private bool m_a;

	public bool IsOpen => this.m_A.IsOpen;

	public bool IsOpening => this.m_A.IsOpening;

	public UploadResultWindow(global::B.Q host)
	{
		InitializeComponent();
		this.m_A = new global::B.q(this, this.A, this.A, this.A, this.A, host);
		this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(2200L), DispatcherPriority.Normal, delegate
		{
			this.m_A.Stop();
			this.B.Text = string.Empty;
		}, base.Dispatcher);
		this.m_A.Stop();
		base.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				P_1.Handled = true;
				this.m_A.A();
			}
		};
	}

	public void A(IReadOnlyList<global::A.R> P_0, bool P_1)
	{
		this.m_A = P_0;
		int num = P_0.Count((global::A.R r) => (object)r.Url != null);
		this.A.ToolTip = global::a.A.Detail_Close;
		A(this.A, global::a.A.Detail_Close);
		this.a.Content = global::a.A.Upload_CopyAll;
		this.a.Visibility = ((num <= 1) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Text = ((num == 0) ? global::a.A.Upload_ResultNone : (P_0.Any((global::A.R r) => r.Video) ? global::a.A.Video_ResultTitle : global::a.A.A(global::a.A.Upload_ResultTitle, num, P_0.Count)));
		this.a.Text = ((num == 0) ? string.Empty : (P_1 ? global::a.A.Upload_ResultCopied : global::a.A.Upload_ResultNotCopied));
		this.a.Visibility = ((num == 0) ? Visibility.Collapsed : Visibility.Visible);
		this.A.ItemsSource = P_0.Select((global::A.R result) => new b.V(result)).ToList();
		this.B.Text = string.Empty;
		if (this.m_A.IsOpen && !this.m_A.IsClosing)
		{
			this.m_A.c();
			Activate();
		}
		else
		{
			this.m_A.a();
			this.m_A.A(true);
			this.m_A.c();
		}
	}

	public void A()
	{
		this.m_A.a();
	}

	public void a()
	{
		this.m_A.b();
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		b.f.A(new WindowInteropHelper(this).Handle, false, true);
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (!this.m_A)
		{
			e.Cancel = true;
			this.m_A.A();
		}
		base.OnClosing(e);
	}

	public void B()
	{
		this.m_A = true;
		this.m_A.e();
		Close();
	}

	private void OnCopyClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: b.V tag }))
		{
			return;
		}
		global::A.R result = tag.Result;
		if ((object)result != null)
		{
			Uri url = result.Url;
			if ((object)url != null)
			{
				global::B.o.A(A(url.AbsoluteUri), sender);
			}
		}
	}

	private void OnCopyAllClick(object sender, RoutedEventArgs e)
	{
		A(string.Join(Environment.NewLine, from P_0 in this.m_A
			where (object)P_0.Url != null
			select P_0.Url.AbsoluteUri));
	}

	private bool A(string P_0)
	{
		bool flag = c.a.A(P_0);
		this.B.Text = (flag ? global::a.A.Upload_Copied : global::a.A.Shot_CopyFailed);
		this.B.SetResourceReference(TextBlock.ForegroundProperty, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb());
		this.m_A.Stop();
		this.m_A.Start();
		return flag;
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		this.m_A.A();
	}

	private void OnHeaderDown(object sender, MouseButtonEventArgs e)
	{
		if (!this.m_A.IsFormed || e.ChangedButton != MouseButton.Left || A(e.OriginalSource as DependencyObject, (DependencyObject)sender))
		{
			return;
		}
		this.m_A.B();
		try
		{
			DragMove();
		}
		catch (InvalidOperationException)
		{
		}
	}

	private static bool A(DependencyObject? node, DependencyObject P_1)
	{
		while (node != null && node != P_1)
		{
			if (node is ButtonBase)
			{
				return true;
			}
			node = ((node is Visual) ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node));
		}
		return false;
	}

	private static void A(DependencyObject P_0, string P_1)
	{
		AutomationProperties.SetName(P_0, P_1);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKP(), UriKind.Relative);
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
			this.A = (Canvas)P_1;
			break;
		case 2:
			this.A = (Border)P_1;
			break;
		case 3:
			this.A = (DropShadowEffect)P_1;
			break;
		case 4:
			this.A = (Grid)P_1;
			break;
		case 5:
			((DockPanel)P_1).MouseLeftButtonDown += OnHeaderDown;
			break;
		case 6:
			this.A = (Button)P_1;
			this.A.Click += OnCloseClick;
			break;
		case 7:
			this.A = (TextBlock)P_1;
			break;
		case 8:
			this.a = (TextBlock)P_1;
			break;
		case 9:
			this.A = (ItemsControl)P_1;
			break;
		case 11:
			this.a = (Button)P_1;
			this.a.Click += OnCopyAllClick;
			break;
		case 12:
			this.B = (TextBlock)P_1;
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void a(int P_0, object P_1)
	{
		if (P_0 == 10)
		{
			((Button)P_1).Click += OnCopyClick;
		}
	}

	void IStyleConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		this.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		this.m_A.Stop();
		this.B.Text = string.Empty;
	}

	[CompilerGenerated]
	private void A(object P_0, KeyEventArgs P_1)
	{
		if (P_1.Key == Key.Escape)
		{
			P_1.Handled = true;
			this.m_A.A();
		}
	}
}

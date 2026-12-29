using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.Core.Share;
using a;
using b;

namespace CBoard.Windows.App.Island;

internal sealed class RemoteAskWindow : Window, IComponentConnector
{
	private const string m_A = "M8 2.5h8A1.5 1.5 0 0 1 17.5 4v16a1.5 1.5 0 0 1-1.5 1.5H8A1.5 1.5 0 0 1 6.5 20V4A1.5 1.5 0 0 1 8 2.5zM11 18.5h2";

	private const string m_a = "M12 3v9M6.3 6.3a8 8 0 1 0 11.4 0";

	private static readonly double m_A = 39.5840674352314;

	private readonly global::B.q m_A;

	private readonly DispatcherTimer m_A;

	private bool m_A;

	[CompilerGenerated]
	private Action<RemoteApproval, bool?>? m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private RemoteApproval? m_A;

	[CompilerGenerated]
	private bool m_a;

	internal Canvas A;

	internal Border A;

	internal DropShadowEffect A;

	internal Grid A;

	internal Border a;

	internal Path A;

	internal Grid a;

	internal Ellipse A;

	internal TextBlock A;

	internal TextBlock a;

	internal TextBlock B;

	internal TextBlock b;

	internal Button A;

	internal Button a;

	internal TextBlock C;

	private bool m_B;

	public RemoteApproval? Approval
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = remoteApproval;
		}
	}

	public bool ShowsTurnedOff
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

	public bool IsOpen => this.m_A.IsOpen;

	public bool IsClosing => this.m_A.IsClosing;

	public event Action<RemoteApproval, bool?>? Answered
	{
		[CompilerGenerated]
		add
		{
			Action<RemoteApproval, bool?> action = this.m_A;
			Action<RemoteApproval, bool?> action2;
			do
			{
				action2 = action;
				Action<RemoteApproval, bool?> value2 = (Action<RemoteApproval, bool?>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RemoteApproval, bool?> action = this.m_A;
			Action<RemoteApproval, bool?> action2;
			do
			{
				action2 = action;
				Action<RemoteApproval, bool?> value2 = (Action<RemoteApproval, bool?>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? SettingsRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public RemoteAskWindow(global::B.Q host)
	{
		InitializeComponent();
		this.m_A = new global::B.q(this, this.A, this.A, this.A, this.A, host, 62.0);
		this.m_A = new DispatcherTimer(TimeSpan.FromSeconds(1L), DispatcherPriority.Normal, delegate
		{
			c();
		}, base.Dispatcher);
		this.m_A.Stop();
	}

	public void A(RemoteApproval P_0, bool P_1)
	{
		Approval = P_0;
		ShowsTurnedOff = false;
		A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ca(), false);
		string text = (string.IsNullOrEmpty(P_0.Kind) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJD() : P_0.Kind);
		this.B.Text = global::a.A.A(global::a.A.Remote_Ask, text, P_0.Email);
		this.b.Text = global::a.A.A(global::a.A.Remote_AskSub, string.IsNullOrEmpty(P_0.Browser) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJd() : P_0.Browser);
		this.a.Text = global::a.A.A(global::a.A.Remote_Away, P_0.At.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.CurrentUICulture));
		this.a.Visibility = ((!P_1) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Content = global::a.A.Remote_Deny;
		this.a.Content = global::a.A.Remote_Allow;
		this.C.Text = global::a.A.Remote_AskFoot;
		this.C.Visibility = Visibility.Visible;
		this.a.Visibility = Visibility.Visible;
		AutomationProperties.SetName(this.A, this.B.Text);
		AutomationProperties.SetHelpText(this.A, this.b.Text);
		c();
		this.m_A.Start();
		C();
	}

	public void A(string P_0)
	{
		Approval = null;
		ShowsTurnedOff = true;
		this.m_A.Stop();
		A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJE(), true);
		this.B.Text = global::a.A.Remote_TurnedOff;
		this.b.Text = global::a.A.A(global::a.A.Remote_OffCardBody, string.IsNullOrEmpty(P_0) ? global::a.A.Remote_APhone : P_0);
		this.a.Visibility = Visibility.Collapsed;
		this.a.Visibility = Visibility.Collapsed;
		this.C.Visibility = Visibility.Collapsed;
		this.A.Content = global::a.A.Remote_Dismiss;
		this.a.Content = global::a.A.Remote_OpenSettings;
		AutomationProperties.SetName(this.A, this.B.Text);
		C();
	}

	public void A()
	{
		this.m_A.Stop();
		Approval = null;
		ShowsTurnedOff = false;
		if (this.m_A.IsOpen)
		{
			this.m_A.A();
		}
	}

	public void a()
	{
		this.m_A.a();
	}

	public void B()
	{
		this.m_A.b();
	}

	public void b()
	{
		this.m_A = true;
		this.m_A.Stop();
		this.m_A.e();
		Close();
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		global::b.f.A(new WindowInteropHelper(this).Handle, false, false);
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

	private void C()
	{
		if (!this.m_A.IsOpen)
		{
			this.m_A.A(false);
		}
	}

	private void A(string P_0, bool P_1)
	{
		this.A.Data = Geometry.Parse(P_0);
		this.A.Stroke = (P_1 ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 159, 10)) : Brushes.White);
		if (P_1)
		{
			this.a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}
		else
		{
			this.a.Background = new LinearGradientBrush(Color.FromRgb(127, 166, 245), Color.FromRgb(36, 87, 197), new Point(0.0, 0.0), new Point(1.0, 1.0));
		}
	}

	private void c()
	{
		RemoteApproval approval = Approval;
		if ((object)approval == null)
		{
			return;
		}
		TimeSpan timeSpan = approval.ExpiresAt - DateTimeOffset.UtcNow;
		if (timeSpan <= TimeSpan.Zero)
		{
			A();
			this.m_A?.Invoke(approval, null);
			return;
		}
		double num = Math.Clamp(timeSpan.TotalSeconds / 120.0, 0.0, 1.0);
		this.A.StrokeDashArray = new DoubleCollection
		{
			RemoteAskWindow.m_A * num,
			RemoteAskWindow.m_A * 2.0
		};
		this.A.Stroke = ((timeSpan.TotalSeconds < 30.0) ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 159, 10)) : new SolidColorBrush(Color.FromRgb(127, 166, 245)));
		TextBlock textBlock = this.A;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted((int)timeSpan.TotalMinutes);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
		defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Seconds, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (timeSpan.Seconds == 0 || (int)timeSpan.TotalSeconds == 30)
		{
			AutomationProperties.SetItemStatus(this.a, this.A.Text);
		}
	}

	private void OnNo(object sender, RoutedEventArgs e)
	{
		RemoteApproval approval = Approval;
		if ((object)approval != null)
		{
			A();
			this.m_A?.Invoke(approval, false);
		}
		else
		{
			A();
		}
	}

	private void OnYes(object sender, RoutedEventArgs e)
	{
		RemoteApproval approval = Approval;
		if ((object)approval != null)
		{
			A();
			this.m_A?.Invoke(approval, true);
		}
		else
		{
			A();
			this.m_A?.Invoke();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_B)
		{
			this.m_B = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJe(), UriKind.Relative);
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
			this.a = (Border)P_1;
			break;
		case 6:
			this.A = (Path)P_1;
			break;
		case 7:
			this.a = (Grid)P_1;
			break;
		case 8:
			this.A = (Ellipse)P_1;
			break;
		case 9:
			this.A = (TextBlock)P_1;
			break;
		case 10:
			this.a = (TextBlock)P_1;
			break;
		case 11:
			this.B = (TextBlock)P_1;
			break;
		case 12:
			this.b = (TextBlock)P_1;
			break;
		case 13:
			this.A = (Button)P_1;
			this.A.Click += OnNo;
			break;
		case 14:
			this.a = (Button)P_1;
			this.a.Click += OnYes;
			break;
		case 15:
			this.C = (TextBlock)P_1;
			break;
		default:
			this.m_B = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		c();
	}
}

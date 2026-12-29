using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.Core.Share;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class FileShareWindow : Window, IComponentConnector
{
	private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(1600L);

	private readonly global::B.q m_A;

	private readonly DispatcherTimer m_A;

	private readonly DispatcherTimer m_a;

	private readonly List<TextBlock> m_A = new List<TextBlock>();

	private SentFile? m_A;

	private Uri? m_A;

	private bool m_A;

	internal Canvas A;

	internal Border A;

	internal DropShadowEffect A;

	internal StackPanel A;

	internal TextBlock A;

	internal TextBlock a;

	internal Border a;

	internal Path A;

	internal TextBlock B;

	internal StackPanel a;

	internal Grid A;

	internal Image A;

	internal TextBlock b;

	internal TextBlock C;

	internal StackPanel B;

	internal Button A;

	internal TextBox A;

	internal TextBlock c;

	internal Button a;

	private bool m_a;

	public bool IsOpen => this.m_A.IsOpen;

	public bool IsOpening => this.m_A.IsOpening;

	public FileShareWindow(global::B.Q host)
	{
		InitializeComponent();
		this.m_A = new global::B.q(this, this.A, this.A, this.A, this.A, host);
		this.m_A = new DispatcherTimer(TimeSpan.FromSeconds(1L), DispatcherPriority.Normal, delegate
		{
			d();
		}, base.Dispatcher);
		this.m_A.Stop();
		this.m_a = new DispatcherTimer(FileShareWindow.m_A, DispatcherPriority.Normal, delegate
		{
			this.m_a.Stop();
			A(false);
		}, base.Dispatcher);
		this.m_a.Stop();
		C();
		base.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				P_1.Handled = true;
				this.m_A.A();
			}
		};
	}

	internal static string A(long P_0)
	{
		return ((double)P_0 / 1000000.0).ToString((P_0 < 10000000) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFK() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN(), CultureInfo.CurrentCulture);
	}

	public void A(SentFile P_0, bool P_1)
	{
		this.m_A = P_0;
		this.a.Text = global::a.A.File_ShareCode;
		this.C.Text = ((P_0.Text == null) ? global::a.A.Share_ScanFile : global::a.A.Text_ShareCardHint);
		A(P_0.Text);
		this.B.Visibility = Visibility.Visible;
		for (int i = 0; i < this.m_A.Count; i++)
		{
			this.m_A[i].Text = ((i < P_0.Code.Length) ? P_0.Code[i].ToString() : string.Empty);
		}
		A(P_0.Url, P_1);
		d();
		this.m_A.Start();
		c();
	}

	public void A(Uri P_0, bool P_1, bool P_2)
	{
		this.m_A = null;
		this.m_A.Stop();
		A(null);
		this.a.Text = (P_1 ? global::a.A.Video_ResultTitle : global::a.A.Upload_OneTitle);
		this.A.Text = global::a.A.Share_Lasts30;
		this.C.Text = global::a.A.Share_ScanMedia;
		this.B.Visibility = Visibility.Collapsed;
		A(P_0, P_2);
	}

	private void A(Uri P_0, bool P_1)
	{
		this.m_A = P_0;
		this.b.Text = global::a.A.Share_ScanTitle;
		this.a.Visibility = Visibility.Visible;
		this.a.Opacity = 1.0;
		this.A.IsEnabled = true;
		this.c.Visibility = Visibility.Collapsed;
		this.A.Text = P_0.AbsoluteUri;
		this.A.Source = global::a.k.A(P_0.AbsoluteUri, true);
		this.a.Content = global::a.A.File_Done;
		A(P_1);
		if (P_1)
		{
			this.m_a.Stop();
			this.m_a.Start();
		}
		b();
		D();
	}

	public void A(string P_0, string P_1)
	{
		this.m_A = null;
		this.m_A = null;
		this.m_A.Stop();
		A(null);
		this.a.Text = global::a.A.A(global::a.A.File_SendFailedTitle, P_0);
		this.A.Text = string.Empty;
		this.a.Visibility = Visibility.Collapsed;
		this.c.Visibility = Visibility.Visible;
		this.c.Text = P_1;
		this.c.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb());
		this.a.Content = global::a.A.File_Done;
		b();
	}

	private void A(string? P_0)
	{
		this.a.Visibility = ((P_0 == null) ? Visibility.Collapsed : Visibility.Visible);
		if (P_0 != null)
		{
			bool flag = (object)IslandWindow.T(P_0) != null;
			this.A.Data = Geometry.Parse(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFL() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFk());
			string[] array = P_0.Trim().Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFl(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq()).Split('\n');
			this.B.Text = ((array.Length <= 2) ? string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq(), array) : (array[0] + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq() + array[1].TrimEnd() + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS()));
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

	public void B()
	{
		this.m_A = true;
		this.m_A.Stop();
		this.m_A.e();
		Close();
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		global::b.f.A(new WindowInteropHelper(this).Handle, false, true);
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

	private void b()
	{
		if (this.m_A.IsOpen && !this.m_A.IsClosing)
		{
			this.m_A.c();
			return;
		}
		this.m_A.a();
		this.m_A.A(true);
		this.m_A.c();
	}

	private void C()
	{
		for (int i = 0; i < 6; i++)
		{
			TextBlock textBlock = new TextBlock
			{
				FontSize = 16.0,
				FontWeight = FontWeights.ExtraBold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			Border border = new Border
			{
				Width = 26.0,
				Height = 34.0,
				CornerRadius = new CornerRadius(9.0),
				Margin = new Thickness(i switch
				{
					3 => 10, 
					0 => 0, 
					_ => 4, 
				}, 0.0, 0.0, 0.0),
				Child = textBlock,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new ScaleTransform()
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			this.m_A.Add(textBlock);
			this.B.Children.Add(border);
		}
	}

	private void c()
	{
		for (int i = 0; i < this.B.Children.Count; i++)
		{
			UIElement uIElement = this.B.Children[i];
			if (uIElement is FrameworkElement && uIElement.RenderTransform is ScaleTransform scaleTransform)
			{
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop, 450 + 40 * i));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop, 450 + 40 * i));
			}
		}
	}

	private void D()
	{
		if (this.A.RenderTransform is ScaleTransform scaleTransform)
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 550.0, Motion.EaseOut, 300.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(Motion.Enabled ? 0.85 : 1.0, 1.0, 550.0, Motion.Pop, 300.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(Motion.Enabled ? 0.85 : 1.0, 1.0, 550.0, Motion.Pop, 300.0));
		}
	}

	private void d()
	{
		SentFile sentFile = this.m_A;
		if ((object)sentFile != null)
		{
			TimeSpan timeSpan = sentFile.ExpiresAt - DateTimeOffset.UtcNow;
			if (timeSpan <= TimeSpan.Zero)
			{
				this.m_A.Stop();
				this.A.Text = global::a.A.File_ExpiredShort;
				this.a.Opacity = 0.45;
				this.A.IsEnabled = false;
			}
			else
			{
				this.a.Opacity = 1.0;
				this.A.IsEnabled = true;
				this.A.Text = HubPanel.A(timeSpan);
			}
		}
	}

	private void A(bool P_0)
	{
		this.A.Content = (P_0 ? global::a.A.File_Copied : global::a.A.File_CopyShort);
		if (P_0)
		{
			this.A.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC());
		}
		else
		{
			this.A.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		}
	}

	private void OnCopyLinkClick(object sender, RoutedEventArgs e)
	{
		Uri uri = this.m_A;
		if ((object)uri != null && global::c.a.A(uri.AbsoluteUri))
		{
			A(true);
			this.m_a.Stop();
			this.m_a.Start();
		}
	}

	private void OnLinkFocused(object sender, KeyboardFocusChangedEventArgs e)
	{
		this.A.SelectAll();
	}

	private void OnLinkPressed(object sender, MouseButtonEventArgs e)
	{
		if (!this.A.IsKeyboardFocusWithin)
		{
			e.Handled = true;
			this.A.Focus();
		}
	}

	private void OnDoneClick(object sender, RoutedEventArgs e)
	{
		this.m_A.A();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFM(), UriKind.Relative);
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
			this.A = (StackPanel)P_1;
			break;
		case 5:
			this.A = (TextBlock)P_1;
			break;
		case 6:
			this.a = (TextBlock)P_1;
			break;
		case 7:
			this.a = (Border)P_1;
			break;
		case 8:
			this.A = (Path)P_1;
			break;
		case 9:
			this.B = (TextBlock)P_1;
			break;
		case 10:
			this.a = (StackPanel)P_1;
			break;
		case 11:
			this.A = (Grid)P_1;
			break;
		case 12:
			this.A = (Image)P_1;
			break;
		case 13:
			this.b = (TextBlock)P_1;
			break;
		case 14:
			this.C = (TextBlock)P_1;
			break;
		case 15:
			this.B = (StackPanel)P_1;
			break;
		case 16:
			this.A = (Button)P_1;
			this.A.Click += OnCopyLinkClick;
			break;
		case 17:
			this.A = (TextBox)P_1;
			this.A.GotKeyboardFocus += OnLinkFocused;
			this.A.PreviewMouseLeftButtonDown += OnLinkPressed;
			break;
		case 18:
			this.c = (TextBlock)P_1;
			break;
		case 19:
			this.a = (Button)P_1;
			this.a.Click += OnDoneClick;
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
	private void A(object? _, EventArgs P_1)
	{
		d();
	}

	[CompilerGenerated]
	private void a(object? _, EventArgs P_1)
	{
		this.m_a.Stop();
		A(false);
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

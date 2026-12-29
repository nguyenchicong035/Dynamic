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
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.Core.Share;
using a;

namespace CBoard.Windows.App.Views;

internal sealed class OnboardingWindow : Window, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<(Func<string> Title, Func<string> Body), int, global::C.a> A;

		public static Func<global::C.a, bool> A;

		public static Func<global::C.B, IEnumerable<(string Version, global::C.a Item)>> A;

		internal global::C.a A((Func<string> Title, Func<string> Body) text, int P_1)
		{
			Dictionary<string, string> title = new Dictionary<string, string> { [_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()] = text.Title() };
			Dictionary<string, string> body = new Dictionary<string, string> { [_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()] = text.Body() };
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQl());
			defaultInterpolatedStringHandler.AppendFormatted(P_1 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQM());
			return new global::C.a(title, body, null, defaultInterpolatedStringHandler.ToStringAndClear());
		}

		internal bool A(global::C.a P_0)
		{
			return P_0.Stores;
		}

		internal IEnumerable<(string Version, global::C.a Item)> A(global::C.B P_0)
		{
			C c = new C
			{
				A = P_0
			};
			return c.A.Items.Select(c.A);
		}

		internal string A()
		{
			return global::a.A.Intro_Slide1Title;
		}

		internal string a()
		{
			return global::a.A.Intro_Slide1Body;
		}

		internal string B()
		{
			return global::a.A.Intro_Slide2Title;
		}

		internal string b()
		{
			return global::a.A.Intro_Slide2Body;
		}

		internal string C()
		{
			return global::a.A.Intro_Slide3Title;
		}

		internal string c()
		{
			return global::a.A.Intro_Slide3Body;
		}

		internal string D()
		{
			return global::a.A.Intro_Slide4Title;
		}

		internal string d()
		{
			return global::a.A.Intro_Slide4Body;
		}

		internal string E()
		{
			return global::a.A.Intro_Slide5Title;
		}

		internal string e()
		{
			return global::a.A.Intro_Slide5Body;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public OnboardingWindow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.c.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public int A;

		public a A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public OnboardingWindow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.D.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public global::C.B A;

		internal (string Version, global::C.a Item) A(global::C.a P_0)
		{
			return (Version: this.A.Version, Item: P_0);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		public OnboardingWindow A;

		public Screen A;

		internal bool A(Screen P_0)
		{
			return P_0.DeviceName == this.A;
		}

		internal void A()
		{
			double num = PresentationSource.FromVisual(this.A)?.CompositionTarget?.TransformToDevice.M11 ?? VisualTreeHelper.GetDpi(System.Windows.Application.Current.MainWindow ?? this.A).DpiScaleX;
			System.Drawing.Rectangle workingArea = this.A.WorkingArea;
			double num2 = ((this.A.ActualHeight > 0.0) ? this.A.ActualHeight : 600.0);
			this.A.Left = (double)workingArea.X / num + ((double)workingArea.Width / num - this.A.Width) / 2.0;
			this.A.Top = (double)workingArea.Y / num + Math.Max(0.0, ((double)workingArea.Height / num - num2) / 2.0);
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			A();
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public global::C.G A;

		public OnboardingWindow A;

		public bool A;

		internal void A()
		{
			StoreLinks storeLinks = this.A?.Links ?? StoreLinks.Default;
			this.A.A.Content = new global::A.L(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bu(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bV(), storeLinks.Ios, Compact: false);
			this.A.a.Content = new global::A.L(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bW(), storeLinks.Android, Compact: false);
		}

		internal void a()
		{
			this.A.Dispatcher.BeginInvoke((Action)delegate
			{
				if (!this.A)
				{
					A();
				}
			});
		}

		internal void B()
		{
			if (!this.A)
			{
				A();
			}
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A();
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A = true;
			this.A.Changed -= delegate
			{
				this.A.Dispatcher.BeginInvoke((Action)delegate
				{
					if (!this.A)
					{
						A();
					}
				});
			};
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public MediaElement A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.Position = TimeSpan.Zero;
			this.A.Play();
		}

		internal void a(object P_0, RoutedEventArgs P_1)
		{
			this.A.Play();
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Close();
		}
	}

	private readonly IReadOnlyList<global::C.a> m_A;

	private readonly bool m_A;

	private static readonly (Func<string> Title, Func<string> Body)[] m_A = new(Func<string>, Func<string>)[5]
	{
		(() => global::a.A.Intro_Slide1Title, () => global::a.A.Intro_Slide1Body),
		(() => global::a.A.Intro_Slide2Title, () => global::a.A.Intro_Slide2Body),
		(() => global::a.A.Intro_Slide3Title, () => global::a.A.Intro_Slide3Body),
		(() => global::a.A.Intro_Slide4Title, () => global::a.A.Intro_Slide4Body),
		(() => global::a.A.Intro_Slide5Title, () => global::a.A.Intro_Slide5Body)
	};

	private readonly bool m_a;

	private readonly bool m_B = (global::a.A.Culture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO();

	private readonly Border[] m_A;

	private int m_A = -1;

	internal System.Windows.Controls.Button A;

	internal System.Windows.Controls.Image A;

	internal TextBlock A;

	internal StackPanel A;

	internal Grid A;

	internal Border A;

	internal Grid a;

	internal System.Windows.Controls.Image a;

	internal MediaElement A;

	internal StackPanel a;

	internal ContentControl A;

	internal ContentControl a;

	internal TextBlock a;

	internal System.Windows.Controls.Button a;

	internal StackPanel B;

	internal Grid B;

	internal StackPanel b;

	internal TextBlock B;

	internal TextBlock b;

	internal System.Windows.Controls.Button B;

	internal System.Windows.Controls.Button b;

	internal TextBlock C;

	internal System.Windows.Controls.Button C;

	internal System.Windows.Controls.Button c;

	internal StackPanel C;

	internal TextBlock c;

	internal TextBlock D;

	internal StackPanel c;

	internal System.Windows.Controls.Button D;

	internal Hyperlink A;

	internal Run A;

	private bool m_b;

	private int SlideCount => this.m_A.Count;

	private OnboardingWindow(bool dark, IReadOnlyList<global::C.a>? slides = null)
	{
		this.m_a = dark;
		this.m_A = slides != null;
		this.m_A = slides ?? OnboardingWindow.m_A.Select(delegate((Func<string> Title, Func<string> Body) text, int P_1)
		{
			Dictionary<string, string> title = new Dictionary<string, string> { [_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()] = text.Title() };
			Dictionary<string, string> body = new Dictionary<string, string> { [_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()] = text.Body() };
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQl());
			defaultInterpolatedStringHandler.AppendFormatted(P_1 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQM());
			return new global::C.a(title, body, null, defaultInterpolatedStringHandler.ToStringAndClear());
		}).ToList();
		this.m_A = new Border[SlideCount];
		InitializeComponent();
		this.A.Source = new BitmapImage(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Do() + (dark ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dp() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DP()) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()));
		this.A.Background = new SolidColorBrush(dark ? System.Windows.Media.Color.FromRgb(16, 20, 27) : System.Windows.Media.Color.FromRgb(233, 238, 246));
		AutomationProperties.SetName(this.A, global::a.A.Intro_Close);
		base.PreviewKeyDown += OnKey;
		base.Closed += delegate
		{
			this.A.Close();
		};
	}

	public static OnboardingWindow A(bool P_0)
	{
		OnboardingWindow obj = new OnboardingWindow(P_0)
		{
			Title = global::a.A.Intro_WindowName
		};
		AutomationProperties.SetName(obj, global::a.A.Intro_WindowName);
		obj.A();
		return obj;
	}

	private void A()
	{
		AutomationProperties.SetName(this.B, global::a.A.Intro_Slides);
		AutomationProperties.SetItemType(this, global::a.A.Intro_Slides);
		this.B.Content = global::a.A.Intro_Skip;
		this.C.Content = global::a.A.Intro_Back;
		AutomationProperties.SetName(this.a, global::a.A.Intro_Play);
		for (int i = 0; i < SlideCount; i++)
		{
			int A = i;
			this.m_A[i] = new Border
			{
				Width = 6.0,
				Height = 6.0,
				CornerRadius = new CornerRadius(3.0),
				Background = a(false)
			};
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DQ()),
				Content = this.m_A[i]
			};
			AutomationProperties.SetName(button, global::a.A.A(global::a.A.Intro_GoToSlide, i + 1, this.m_A[i].A(this.m_B)));
			button.Click += delegate
			{
				this.A(A);
			};
			this.B.Children.Add(button);
		}
		this.A(0);
		Loaded += delegate
		{
			this.c.Focus();
		};
	}

	public static OnboardingWindow A(global::C.b.B P_0, bool P_1, global::C.G? stores = null)
	{
		global::C.B b = P_0.Releases[0];
		OnboardingWindow A = new OnboardingWindow(P_1, b.Slides ? b.Items : null);
		if (b.Slides)
		{
			OnboardingWindow onboardingWindow = A;
			string title = (A.A.Text = global::a.A.A(global::a.A.WhatsNew_Title, C(b.Version)));
			onboardingWindow.Title = title;
			A.A.FontWeight = FontWeights.SemiBold;
			A.A.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ());
			AutomationProperties.SetName(A, A.Title);
			A.B.MinHeight = 72.0;
			A.B.LineHeight = 26.4;
			A.B.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
			A.b.TextTrimming = TextTrimming.None;
			A.b.TextWrapping = TextWrapping.Wrap;
			A.b.LineHeight = 20.3;
			A.b.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
			A.C.Text = global::a.A.WhatsNew_SeeAll;
			if (b.Items.Any((global::C.a a2) => a2.Stores))
			{
				A.A(stores);
			}
			A.A();
			return A;
		}
		A.A.Visibility = Visibility.Collapsed;
		A.C.Visibility = Visibility.Visible;
		bool flag = P_0.Releases.Count > 1;
		A.c.Text = (flag ? global::a.A.A(global::a.A.WhatsNew_TitleSince, OnboardingWindow.A(P_0.From)) : global::a.A.A(global::a.A.WhatsNew_Title, C(P_0.Releases[0].Version)));
		A.Title = A.c.Text;
		AutomationProperties.SetName(A, A.c.Text);
		TextBlock d = A.D;
		string text2;
		if (!flag)
		{
			text2 = string.Empty;
		}
		else
		{
			string whatsNew_Range = global::a.A.WhatsNew_Range;
			object[] array = new object[2];
			IReadOnlyList<global::C.B> releases = P_0.Releases;
			array[0] = C(releases[releases.Count - 1].Version);
			array[1] = C(P_0.Releases[0].Version);
			text2 = global::a.A.A(whatsNew_Range, array);
		}
		d.Text = text2;
		A.D.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		A.A.Text = global::a.A.WhatsNew_SeeAll;
		A.D.Content = global::a.A.WhatsNew_GotIt;
		List<(string, global::C.a)> list = P_0.Releases.SelectMany(delegate(global::C.B b2)
		{
			C c = new C();
			c.A = b2;
			return c.A.Items.Select(c.A);
		}).ToList();
		if (!flag && list != null && list.Count == 1)
		{
			(string, global::C.a) tuple = list[0];
			string text3 = B(tuple.Item2.Video);
			if (text3 != null)
			{
				A.c.Children.Add(A.A(tuple.Item2, text3));
				goto IL_043f;
			}
		}
		foreach (var (text4, a) in list)
		{
			A.c.Children.Add(A.a(a, flag ? C(text4) : null));
		}
		UIElementCollection children = A.c.Children;
		((FrameworkElement)children[children.Count - 1]).Margin = new Thickness(0.0);
		goto IL_043f;
		IL_043f:
		A.Loaded += delegate
		{
			A.D.Focus();
		};
		return A;
	}

	public void A(string? P_0)
	{
		c CS_0024_003C_003E8__locals7 = new c();
		CS_0024_003C_003E8__locals7.A = P_0;
		CS_0024_003C_003E8__locals7.A = this;
		CS_0024_003C_003E8__locals7.A = Screen.AllScreens.FirstOrDefault((Screen screen) => screen.DeviceName == CS_0024_003C_003E8__locals7.A) ?? Screen.PrimaryScreen;
		if (CS_0024_003C_003E8__locals7.A == null)
		{
			base.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			return;
		}
		CS_0024_003C_003E8__locals7.A();
		base.Loaded += delegate
		{
			CS_0024_003C_003E8__locals7.A();
		};
	}

	private void A(int P_0)
	{
		if (P_0 == this.m_A || P_0 < 0 || P_0 >= SlideCount)
		{
			return;
		}
		bool flag = P_0 > this.m_A;
		bool flag2 = this.m_A < 0;
		this.m_A = P_0;
		string text = this.m_A[P_0].A(this.m_B);
		string text2 = this.m_A[P_0].a(this.m_B);
		string text3 = text;
		this.B.Text = text3;
		this.b.Text = text2;
		AutomationProperties.SetName(this.B, global::a.A.A(global::a.A.Intro_SlideLabel, P_0 + 1, SlideCount, text3));
		AutomationProperties.SetName(this.A, text2);
		if (!flag2)
		{
			(UIElementAutomationPeer.FromElement(this.B) ?? UIElementAutomationPeer.CreatePeerForElement(this.B))?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
			this.b.BeginAnimation(UIElement.OpacityProperty, Motion.Enabled ? Motion.FromTo(0.0, 1.0, 420.0, Motion.EaseOut) : new DoubleAnimation(0.0, 1.0, Motion.Ms(200.0)));
			if (Motion.Enabled)
			{
				this.b.RenderTransform.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(flag ? 24 : (-24), 0.0, 420.0, Motion.EaseOut));
			}
		}
		for (int i = 0; i < SlideCount; i++)
		{
			bool flag3 = i == P_0;
			this.m_A[i].Background = a(flag3);
			this.m_A[i].BeginAnimation(FrameworkElement.WidthProperty, Motion.To(flag3 ? 20 : 6, 400.0, Motion.SpringIsland));
			if (this.m_A[i].Parent is System.Windows.Controls.Button element)
			{
				AutomationProperties.SetItemStatus(element, flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dq() : string.Empty);
			}
		}
		bool flag4 = P_0 == SlideCount - 1;
		this.B.Visibility = (flag4 ? Visibility.Collapsed : Visibility.Visible);
		this.b.Visibility = ((!flag4 || !this.m_A) ? Visibility.Collapsed : Visibility.Visible);
		this.C.Visibility = ((P_0 == 0) ? Visibility.Collapsed : Visibility.Visible);
		this.c.Content = ((!flag4) ? global::a.A.Intro_Next : (this.m_A ? global::a.A.WhatsNew_GotIt : global::a.A.Intro_GetStarted));
		if (!this.c.IsKeyboardFocusWithin && (this.B.IsKeyboardFocused || this.C.IsKeyboardFocused || this.b.IsKeyboardFocused) && (flag4 || P_0 == 0))
		{
			this.c.Focus();
		}
		bool stores = this.m_A[P_0].Stores;
		this.a.Visibility = ((!stores) ? Visibility.Collapsed : Visibility.Visible);
		var (text4, text5) = a(P_0);
		this.a.Source = b(text5);
		this.A.Stop();
		this.A.Opacity = 0.0;
		this.A.Source = null;
		if (stores)
		{
			this.a.Visibility = Visibility.Collapsed;
			a();
		}
		else if (Motion.Enabled)
		{
			this.a.Visibility = Visibility.Collapsed;
			a(text4);
		}
		else
		{
			this.a.Visibility = ((text4 == null) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void a(string? P_0)
	{
		if (P_0 != null)
		{
			this.A.Source = new Uri(P_0);
			this.A.Play();
		}
	}

	private void OnVideoOpened(object sender, RoutedEventArgs e)
	{
		this.A.Opacity = 1.0;
		a();
	}

	private void a()
	{
		this.a.BeginAnimation(UIElement.OpacityProperty, Motion.Enabled ? Motion.FromTo(0.0, 1.0, 320.0, Motion.EaseOut) : new DoubleAnimation(0.0, 1.0, Motion.Ms(200.0)));
		if (Motion.Enabled)
		{
			this.a.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(1.015, 1.0, 320.0, Motion.EaseOut));
			this.a.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(1.015, 1.0, 320.0, Motion.EaseOut));
		}
	}

	private void OnVideoEnded(object sender, RoutedEventArgs e)
	{
		this.A.Position = TimeSpan.Zero;
		this.A.Play();
	}

	private void OnVideoFailed(object? sender, ExceptionRoutedEventArgs e)
	{
		this.A.Opacity = 0.0;
		this.A.Source = null;
		this.a.Visibility = Visibility.Collapsed;
	}

	private void OnPlay(object sender, RoutedEventArgs e)
	{
		this.a.Visibility = Visibility.Collapsed;
		a(a(this.m_A).Video);
	}

	private void OnNext(object sender, RoutedEventArgs e)
	{
		if (this.m_A == SlideCount - 1)
		{
			Close();
		}
		else
		{
			A(this.m_A + 1);
		}
	}

	private void OnBack(object sender, RoutedEventArgs e)
	{
		A(this.m_A - 1);
	}

	private void OnKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Escape:
			Close();
			e.Handled = true;
			break;
		case Key.Right:
			if (this.A.IsVisible && this.m_A < SlideCount - 1)
			{
				A(this.m_A + 1);
				e.Handled = true;
			}
			break;
		case Key.Left:
			if (this.A.IsVisible && this.m_A > 0)
			{
				A(this.m_A - 1);
				e.Handled = true;
			}
			break;
		}
	}

	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private System.Windows.Media.Brush a(bool P_0)
	{
		if (!P_0)
		{
			return new SolidColorBrush(this.m_a ? System.Windows.Media.Color.FromArgb(56, byte.MaxValue, byte.MaxValue, byte.MaxValue) : System.Windows.Media.Color.FromArgb(46, 11, 28, 49));
		}
		return (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
	}

	private (string? Video, string? Still) a(int P_0)
	{
		return this.m_A[P_0].A(this.m_B, System.IO.Path.Combine(AppContext.BaseDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DR()));
	}

	private void A(global::C.G? P_0)
	{
		D CS_0024_003C_003E8__locals15 = new D();
		CS_0024_003C_003E8__locals15.A = P_0;
		CS_0024_003C_003E8__locals15.A = this;
		string[] array = global::a.A.WhatsNew_PhoneSignIn.Split(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bQ());
		this.a.Inlines.Add(new Run(array[0]));
		this.a.Inlines.Add(new Run(global::a.A.WhatsNew_PhoneSettings)
		{
			FontWeight = FontWeights.SemiBold,
			Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ())
		});
		this.a.Inlines.Add(new Run(array[1]));
		CS_0024_003C_003E8__locals15.A();
		if (CS_0024_003C_003E8__locals15.A == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals15.A = false;
		CS_0024_003C_003E8__locals15.A.Changed += delegate
		{
			CS_0024_003C_003E8__locals15.A.Dispatcher.BeginInvoke((Action)delegate
			{
				if (!CS_0024_003C_003E8__locals15.A)
				{
					CS_0024_003C_003E8__locals15.A();
				}
			});
		};
		base.Loaded += delegate
		{
			CS_0024_003C_003E8__locals15.A.A();
		};
		base.Closed += delegate
		{
			CS_0024_003C_003E8__locals15.A = true;
			CS_0024_003C_003E8__locals15.A.Changed -= delegate
			{
				CS_0024_003C_003E8__locals15.A.Dispatcher.BeginInvoke((Action)delegate
				{
					if (!CS_0024_003C_003E8__locals15.A)
					{
						CS_0024_003C_003E8__locals15.A();
					}
				});
			};
		};
	}

	private StackPanel A(global::C.a P_0, string P_1)
	{
		MediaElement A = new MediaElement
		{
			Stretch = Stretch.UniformToFill,
			LoadedBehavior = MediaState.Manual,
			IsMuted = true,
			Source = new Uri(P_1)
		};
		A.MediaEnded += delegate
		{
			A.Position = TimeSpan.Zero;
			A.Play();
		};
		Grid grid = new Grid
		{
			Width = 712.0,
			Height = 445.0,
			Clip = new RectangleGeometry(new Rect(0.0, 0.0, 712.0, 445.0), 14.0, 14.0),
			Background = this.A.Background
		};
		AutomationProperties.SetName(grid, P_0.a(this.m_B));
		BitmapImage bitmapImage = b(System.IO.Path.ChangeExtension(P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr()));
		if (bitmapImage != null)
		{
			grid.Children.Add(new System.Windows.Controls.Image
			{
				Source = bitmapImage,
				Stretch = Stretch.UniformToFill
			});
		}
		if (Motion.Enabled)
		{
			grid.Children.Add(A);
			A.Loaded += delegate
			{
				A.Play();
			};
			base.Closed += delegate
			{
				A.Close();
			};
		}
		grid.Children.Add(new Border
		{
			BorderBrush = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba()),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(14.0),
			IsHitTestVisible = false
		});
		return new StackPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)this.A(P_0.A(this.m_B), 17.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), new Thickness(0.0, 16.0, 0.0, 0.0)),
				(UIElement)this.A(P_0.a(this.m_B), 14.0, FontWeights.Normal, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), new Thickness(0.0, 4.0, 0.0, 0.0))
			}
		};
	}

	private DockPanel a(global::C.a P_0, string? version)
	{
		DockPanel obj = new DockPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 18.0)
		};
		double uniformRadius;
		double height;
		double width;
		if (version != null)
		{
			double num = 100.0;
			double num2 = 10.0;
			uniformRadius = num2;
			height = num;
			width = 160.0;
		}
		else
		{
			double num2 = 48.0;
			double num = 14.0;
			uniformRadius = num;
			height = num2;
			width = 48.0;
		}
		Border border = new Border
		{
			Width = width,
			Height = height,
			CornerRadius = new CornerRadius(uniformRadius),
			Background = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT()),
			VerticalAlignment = VerticalAlignment.Top
		};
		if (version != null)
		{
			string text = B(P_0.Video);
			BitmapImage bitmapImage = b((text != null) ? System.IO.Path.ChangeExtension(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr()) : null);
			if (bitmapImage != null)
			{
				border.Background = new ImageBrush(bitmapImage)
				{
					Stretch = Stretch.UniformToFill
				};
				goto IL_0187;
			}
		}
		border.Child = new System.Windows.Shapes.Path
		{
			Data = ((TryFindResource(P_0.Icon ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DS()) as Geometry) ?? ((Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DS()))),
			Width = 24.0,
			Height = 24.0,
			Stretch = Stretch.Uniform,
			Fill = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br())
		};
		goto IL_0187;
		IL_0187:
		DockPanel.SetDock(border, Dock.Left);
		obj.Children.Add(border);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(16.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		if (version != null)
		{
			TextBlock child = new TextBlock
			{
				Text = version,
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ()),
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel.Children.Add(new Border
			{
				Height = 20.0,
				Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
				CornerRadius = new CornerRadius(10.0),
				Background = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR()),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
				Margin = new Thickness(0.0, 0.0, 0.0, 4.0),
				Child = child
			});
		}
		stackPanel.Children.Add(A(P_0.A(this.m_B), 15.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), default(Thickness)));
		stackPanel.Children.Add(A(P_0.a(this.m_B), 13.5, FontWeights.Normal, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), new Thickness(0.0, 3.0, 0.0, 0.0)));
		obj.Children.Add(stackPanel);
		return obj;
	}

	private TextBlock A(string P_0, double P_1, FontWeight P_2, string P_3, Thickness P_4)
	{
		return new TextBlock
		{
			Text = P_0,
			FontSize = P_1,
			FontWeight = P_2,
			Foreground = (System.Windows.Media.Brush)FindResource(P_3),
			Margin = P_4,
			TextWrapping = TextWrapping.Wrap
		};
	}

	private void OnSeeAll(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CS())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is IOException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
	}

	private static string? B(string? P_0)
	{
		if (P_0 != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DR(), P_0.Replace('/', System.IO.Path.DirectorySeparatorChar));
			if (!File.Exists(text))
			{
				return null;
			}
			return text;
		}
		return null;
	}

	private static BitmapImage? b(string? P_0)
	{
		if (P_0 == null || !File.Exists(P_0))
		{
			return null;
		}
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(P_0);
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	private static string C(string P_0)
	{
		if (!Version.TryParse(P_0, out Version result))
		{
			return P_0;
		}
		return A(result);
	}

	private static string A(Version P_0)
	{
		if (P_0.Build <= 0)
		{
			return P_0.ToString(2);
		}
		return P_0.ToString(3);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_b)
		{
			this.m_b = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ds(), UriKind.Relative);
			System.Windows.Application.LoadComponent(this, resourceLocator);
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
			this.A = (System.Windows.Controls.Button)P_1;
			this.A.Click += OnClose;
			break;
		case 2:
			this.A = (System.Windows.Controls.Image)P_1;
			break;
		case 3:
			this.A = (TextBlock)P_1;
			break;
		case 4:
			this.A = (StackPanel)P_1;
			break;
		case 5:
			this.A = (Grid)P_1;
			break;
		case 6:
			this.A = (Border)P_1;
			break;
		case 7:
			this.a = (Grid)P_1;
			break;
		case 8:
			this.a = (System.Windows.Controls.Image)P_1;
			break;
		case 9:
			this.A = (MediaElement)P_1;
			this.A.MediaOpened += OnVideoOpened;
			this.A.MediaEnded += OnVideoEnded;
			this.A.MediaFailed += OnVideoFailed;
			break;
		case 10:
			this.a = (StackPanel)P_1;
			break;
		case 11:
			this.A = (ContentControl)P_1;
			break;
		case 12:
			this.a = (ContentControl)P_1;
			break;
		case 13:
			this.a = (TextBlock)P_1;
			break;
		case 14:
			this.a = (System.Windows.Controls.Button)P_1;
			this.a.Click += OnPlay;
			break;
		case 15:
			this.B = (StackPanel)P_1;
			break;
		case 16:
			this.B = (Grid)P_1;
			break;
		case 17:
			this.b = (StackPanel)P_1;
			break;
		case 18:
			this.B = (TextBlock)P_1;
			break;
		case 19:
			this.b = (TextBlock)P_1;
			break;
		case 20:
			this.B = (System.Windows.Controls.Button)P_1;
			this.B.Click += OnClose;
			break;
		case 21:
			this.b = (System.Windows.Controls.Button)P_1;
			this.b.Click += OnSeeAll;
			break;
		case 22:
			this.C = (TextBlock)P_1;
			break;
		case 23:
			this.C = (System.Windows.Controls.Button)P_1;
			this.C.Click += OnBack;
			break;
		case 24:
			this.c = (System.Windows.Controls.Button)P_1;
			this.c.Click += OnNext;
			break;
		case 25:
			this.C = (StackPanel)P_1;
			break;
		case 26:
			this.c = (TextBlock)P_1;
			break;
		case 27:
			this.D = (TextBlock)P_1;
			break;
		case 28:
			this.c = (StackPanel)P_1;
			break;
		case 29:
			this.D = (System.Windows.Controls.Button)P_1;
			this.D.Click += OnClose;
			break;
		case 30:
			this.A = (Hyperlink)P_1;
			this.A.Click += OnSeeAll;
			break;
		case 31:
			this.A = (Run)P_1;
			break;
		default:
			this.m_b = true;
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
		this.A.Close();
	}
}

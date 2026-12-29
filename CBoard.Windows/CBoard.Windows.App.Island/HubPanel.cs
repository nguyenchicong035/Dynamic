using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Share;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Share;
using Microsoft.Win32;
using a;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class HubPanel : UserControl, IComponentConnector, IStyleConnector
{
	private enum Tp
	{
		Idle,
		Sending,
		Sent
	}

	private enum Receive
	{
		Idle,
		Checking,
		Found,
		Saving,
		Done,
		Error
	}

	[CompilerGenerated]
	private static class B
	{
		public static Func<char, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Func<global::B.t, bool> A;

		internal bool A(global::B.t P_0)
		{
			return P_0.QrOpen;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public DateTimeOffset A;

		internal void A(global::B.t P_0)
		{
			P_0.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public SentFile A;

		public DateTimeOffset A;

		public HubPanel A;

		internal global::B.t A(SentFile P_0)
		{
			return new global::B.t(P_0, (object)P_0 == this.A && P_0.ExpiresAt - this.A > TimeSpan.FromMinutes(10L) - HubPanel.m_A)
			{
				QrOpen = (P_0.Code == this.A.m_b && P_0.ExpiresAt > this.A)
			};
		}

		internal void A(global::B.t P_0)
		{
			P_0.A(this.A);
		}

		internal void A()
		{
			for (int i = 0; i < this.A.m_A.Count; i++)
			{
				if (this.A.A.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement)
				{
					HubPanel.A(uIElement, 8.0, 400.0, (double)Math.Min(i * 50, 400));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public bool A;

		public global::B.t A;

		public HubPanel A;

		internal void A(global::B.t P_0)
		{
			P_0.QrOpen = this.A && P_0 == this.A;
		}

		internal void A()
		{
			if (this.A.A.ItemContainerGenerator.ContainerFromItem(this.A) is ContentPresenter contentPresenter && contentPresenter.ContentTemplate.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqV(), contentPresenter) is FrameworkElement frameworkElement)
			{
				ScaleTransform scaleTransform = (ScaleTransform)(frameworkElement.RenderTransform = new ScaleTransform());
				frameworkElement.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 300.0, Motion.EaseOut));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(Motion.Enabled ? 0.9 : 1.0, 1.0, 450.0, Motion.Pop));
				frameworkElement.BringIntoView();
			}
		}
	}

	private const double m_A = 104.0;

	private const double m_a = 126.0;

	private const int m_A = 9000;

	private Tp m_A;

	private bool m_A;

	private bool m_a;

	private string? m_A;

	private string m_a = string.Empty;

	[CompilerGenerated]
	private Func<string?, string?, IProgress<double>, Task<bool>>? m_A;

	[CompilerGenerated]
	private Action? m_A;

	private static readonly TimeSpan m_A = TimeSpan.FromMinutes(1L);

	private readonly List<(Border Box, TextBlock Digit, Border Caret)> m_A = new List<(Border, TextBlock, Border)>();

	private readonly DispatcherTimer m_A;

	private ShareClient? m_A;

	private IReadOnlyList<SentFile> m_A = Array.Empty<SentFile>();

	private List<global::B.t> m_A = new List<global::B.t>();

	private Receive m_A;

	private SharedFile? m_A;

	private string? m_B;

	private string? m_b;

	[CompilerGenerated]
	private Action? m_a;

	[CompilerGenerated]
	private Action<string>? m_A;

	[CompilerGenerated]
	private Action? m_B;

	[CompilerGenerated]
	private Action<LanFileOffer>? m_A;

	[CompilerGenerated]
	private bool m_B;

	public const double B = 136.0;

	internal Button A;

	internal TextBlock A;

	internal Border A;

	internal StackPanel A;

	internal Ellipse A;

	internal TextBlock a;

	internal TextBlock B;

	internal DockPanel A;

	internal Button a;

	internal Button B;

	internal TextBlock b;

	internal TextBox A;

	internal TextBlock C;

	internal DockPanel a;

	internal TextBlock c;

	internal TextBlock D;

	internal DockPanel B;

	internal Button b;

	internal TextBlock d;

	internal TextBlock E;

	internal DockPanel b;

	internal Button C;

	internal TextBlock e;

	internal TextBlock F;

	internal Grid A;

	internal StackPanel a;

	internal TextBox a;

	internal Grid a;

	internal TextBlock f;

	internal StackPanel B;

	internal TextBlock G;

	internal Border a;

	internal TextBlock g;

	internal Button c;

	internal TextBlock H;

	internal TextBlock h;

	internal Border B;

	internal TextBlock I;

	internal Border b;

	internal Grid B;

	internal System.Windows.Shapes.Path A;

	internal Button D;

	internal Button d;

	internal TextBlock i;

	internal TextBlock J;

	internal TextBlock j;

	internal ItemsControl A;

	internal TextBlock K;

	private bool m_b;

	public Func<string?, string?, IProgress<double>, Task<bool>>? SendToPhone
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

	public double PhoneExtraHeight
	{
		get
		{
			if (!this.m_A || this.m_a || this.m_A != Tp.Idle)
			{
				return 104.0;
			}
			return 126.0;
		}
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return this.m_B;
		}
		[CompilerGenerated]
		private set
		{
			this.m_B = flag;
		}
	}

	public bool QrOpen => this.m_A.Any((global::B.t P_0) => P_0.QrOpen);

	public event Action? SignInRequested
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

	public event Action? Closed
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_a;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_a;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? Activity
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? QrChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_B;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_B;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<LanFileOffer>? TextFound
	{
		[CompilerGenerated]
		add
		{
			Action<LanFileOffer> action = this.m_A;
			Action<LanFileOffer> action2;
			do
			{
				action2 = action;
				Action<LanFileOffer> value2 = (Action<LanFileOffer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<LanFileOffer> action = this.m_A;
			Action<LanFileOffer> action2;
			do
			{
				action2 = action;
				Action<LanFileOffer> value2 = (Action<LanFileOffer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void A(bool P_0, bool P_1, string? P_2)
	{
		bool flag = P_1;
		bool flag2 = this.m_A;
		bool flag3 = this.m_a;
		string text = this.m_A;
		if (P_0 != flag2 || flag != flag3 || !(P_2 == text))
		{
			flag3 = P_0;
			flag2 = P_1;
			text = P_2;
			this.m_A = flag3;
			this.m_a = flag2;
			this.m_A = text;
			A();
		}
	}

	private void A()
	{
		this.B.Text = global::a.A.Hub_ToPhone;
		this.A.Tag = global::a.A.Hub_PasteText;
		this.B.Content = global::a.A.Hub_Send;
		this.a.Content = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children = 
			{
				(UIElement)new System.Windows.Shapes.Path
				{
					Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afB()),
					Stroke = this.a.Foreground,
					StrokeThickness = 2.2,
					StrokeStartLineCap = PenLineCap.Round,
					StrokeEndLineCap = PenLineCap.Round,
					StrokeLineJoin = PenLineJoin.Round,
					Width = 14.0,
					Height = 14.0,
					Stretch = Stretch.Uniform,
					Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = global::a.A.Hub_ChooseFile,
					VerticalAlignment = VerticalAlignment.Center
				}
			}
		};
		this.b.Content = global::a.A.Hub_SendMore;
		this.d.Text = global::a.A.Personal_PhoneReadyAny;
		this.C.Text = global::a.A.Hub_NoPhoneHint;
		this.e.Text = global::a.A.Hub_SignInFirst;
		this.C.Content = global::a.A.Personal_SignInShort;
		AutomationProperties.SetName(this.A, global::a.A.Hub_TextName);
		this.A.Visibility = A(this.m_A);
		this.A.Fill = (this.m_a ? new SolidColorBrush(Color.FromRgb(48, 209, 88)) : ((Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv())));
		this.A.Opacity = (this.m_a ? 1.0 : 0.6);
		TextBlock textBlock = this.a;
		object text;
		if (!this.m_a)
		{
			text = global::a.A.Hub_NoPhone;
		}
		else
		{
			string text2 = this.m_A;
			text = ((text2 != null && text2.Length > 0) ? text2 : global::a.A.Personal_Phone);
		}
		textBlock.Text = (string)text;
		this.b.Visibility = A(!this.m_A);
		this.A.Visibility = A(this.m_A && this.m_A == Tp.Idle);
		this.C.Visibility = A(this.m_A && !this.m_a && this.m_A == Tp.Idle);
		this.a.Visibility = A(this.m_A && this.m_A == Tp.Sending);
		this.B.Visibility = A(this.m_A && this.m_A == Tp.Sent);
		this.E.Text = this.m_a;
		TextBox textBox = this.A;
		bool isEnabled = (this.a.IsEnabled = this.m_a);
		textBox.IsEnabled = isEnabled;
		a();
	}

	private void a()
	{
		int length = this.A.Text.Length;
		this.b.Visibility = A(length >= 9000);
		this.b.Text = length.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afb() + 10000.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), CultureInfo.CurrentCulture);
		this.b.Foreground = ((TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: { R: <128 } }) ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 159, 10)) : new SolidColorBrush(Color.FromRgb(180, 83, 9)));
		this.B.IsEnabled = this.m_a && !string.IsNullOrWhiteSpace(this.A.Text);
	}

	private void OnTpTextChanged(object sender, TextChangedEventArgs e)
	{
		a();
	}

	private void OnTpKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && this.B.IsEnabled)
		{
			e.Handled = true;
			A(null, this.A.Text);
		}
	}

	private void OnTpSend(object sender, RoutedEventArgs e)
	{
		A(null, this.A.Text);
	}

	private void OnTpFile(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = global::a.A.Hub_ChooseFile,
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == true)
		{
			A(openFileDialog.FileName, null);
		}
	}

	private void OnTpAgain(object sender, RoutedEventArgs e)
	{
		this.m_A = Tp.Idle;
		A();
		this.m_B?.Invoke();
	}

	private void OnTpSignIn(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke();
	}

	private async Task A(string? P_0, string? P_1)
	{
		Func<string, string, IProgress<double>, Task<bool>> sendToPhone = SendToPhone;
		if (sendToPhone != null && this.m_A != Tp.Sending && (P_0 != null || !string.IsNullOrWhiteSpace(P_1)))
		{
			this.m_A = Tp.Sending;
			this.D.Text = global::a.A.A(global::a.A.ToPhone_Sending, (P_0 != null) ? System.IO.Path.GetFileName(P_0) : IslandWindow.a(P_1, 26));
			this.c.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqW();
			A();
			this.m_B?.Invoke();
			bool flag = await sendToPhone(P_0, P_1, new Progress<double>(delegate(double num)
			{
				TextBlock textBlock = this.c;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted((int)(num * 100.0));
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
				textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			}));
			if (flag && P_0 == null)
			{
				this.A.Text = string.Empty;
			}
			this.m_a = ((P_0 == null) ? global::a.A.ToPhone_TextSent : global::a.A.ToPhone_Sent);
			this.m_A = (flag ? Tp.Sent : Tp.Idle);
			A();
			this.m_B?.Invoke();
			if (!flag)
			{
				this.m_A?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akq());
			}
		}
	}

	public HubPanel()
	{
		InitializeComponent();
		this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(500L), DispatcherPriority.Normal, delegate
		{
			e();
		}, base.Dispatcher);
		this.m_A.Stop();
		d();
		DataObject.AddPastingHandler(this.a, OnCodePaste);
		B();
	}

	internal static string A(string P_0)
	{
		if (P_0.Length != 6)
		{
			return P_0;
		}
		return P_0.Substring(0, 3) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + P_0.Substring(3);
	}

	internal static string A(TimeSpan P_0)
	{
		return global::a.A.A(global::a.A.File_ExpiresIn, P_0.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cn(), CultureInfo.InvariantCulture));
	}

	public void B()
	{
		this.A.Text = global::a.A.File_HubTitle;
		this.F.Text = global::a.A.File_ReceiveLabel;
		this.f.Text = global::a.A.File_ReceiveHint;
		G.Text = global::a.A.File_Finding;
		this.c.Content = global::a.A.Lan_Download;
		this.d.Content = global::a.A.File_Open;
		this.D.Content = global::a.A.File_ReceiveAnother;
		i.Text = global::a.A.File_SavedToDownloads;
		j.Text = global::a.A.File_SentLive;
		K.Text = global::a.A.File_NoneSent;
		AutomationProperties.SetName(this.A, global::a.A.Detail_Close);
		AutomationProperties.SetName(this.a, global::a.A.File_ReceiveLabel);
		A();
	}

	public void A(ShareClient P_0, IReadOnlyList<SentFile> P_1)
	{
		this.m_A = P_0;
		this.m_A = P_1;
		if (!IsOpen)
		{
			IsOpen = true;
			this.m_b = null;
			Receive receive = this.m_A;
			if ((receive != Receive.Checking && receive != Receive.Saving) || 1 == 0)
			{
				F();
			}
		}
		D();
		C();
	}

	public void b()
	{
		IsOpen = false;
		this.m_A.Stop();
	}

	public void C()
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)delegate
		{
			this.a.Focus();
			Keyboard.Focus(this.a);
		});
	}

	public void c()
	{
		if (!IsOpen)
		{
			return;
		}
		if (this.m_A.Count != this.m_A.Count)
		{
			D();
			return;
		}
		DateTimeOffset A = DateTimeOffset.UtcNow;
		bool qrOpen = QrOpen;
		this.m_A.ForEach(delegate(global::B.t P_0)
		{
			P_0.A(A);
		});
		if (qrOpen && !QrOpen)
		{
			this.m_b = null;
			this.m_B?.Invoke();
		}
	}

	private void D()
	{
		DateTimeOffset A = DateTimeOffset.UtcNow;
		SentFile A2 = this.m_A.LastOrDefault();
		this.m_A = (from P_0 in this.m_A.Reverse()
			select new global::B.t(P_0, (object)P_0 == A2 && P_0.ExpiresAt - A > TimeSpan.FromMinutes(10L) - HubPanel.m_A)
			{
				QrOpen = (P_0.Code == this.m_b && P_0.ExpiresAt > A)
			}).ToList();
		this.m_A.ForEach(delegate(global::B.t P_0)
		{
			P_0.A(A);
		});
		this.A.ItemsSource = this.m_A;
		K.Visibility = ((this.m_A.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			for (int i = 0; i < this.m_A.Count; i++)
			{
				if (this.A.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement)
				{
					HubPanel.A(uIElement, 8.0, 400.0, Math.Min(i * 50, 400));
				}
			}
		});
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		this.m_a?.Invoke();
	}

	private void d()
	{
		for (int i = 0; i < 6; i++)
		{
			TextBlock textBlock = new TextBlock
			{
				FontSize = 22.0,
				FontWeight = FontWeights.ExtraBold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new ScaleTransform()
			};
			Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			Border border = new Border
			{
				Width = 2.0,
				Height = 22.0,
				CornerRadius = new CornerRadius(1.0),
				Visibility = Visibility.Collapsed
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			Border border2 = new Border
			{
				Width = 46.0,
				Height = 54.0,
				CornerRadius = new CornerRadius(14.0),
				BorderThickness = new Thickness(1.5),
				Margin = new Thickness(i switch
				{
					3 => 18, 
					0 => 0, 
					_ => 8, 
				}, 0.0, 0.0, 0.0),
				Child = new Grid
				{
					Children = 
					{
						(UIElement)textBlock,
						(UIElement)border
					}
				}
			};
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			this.m_A.Add((border2, textBlock, border));
			this.a.Children.Add(border2);
		}
		E();
	}

	private void E()
	{
		string text = this.a.Text;
		Receive receive = this.m_A;
		bool flag = ((receive == Receive.Idle || receive == Receive.Error) ? true : false);
		bool flag2 = flag;
		int num = ((this.a.IsKeyboardFocused && flag2) ? Math.Min(this.a.CaretIndex, 5) : (-1));
		receive = this.m_A;
		flag = (uint)(receive - 2) <= 2u;
		bool flag3 = flag;
		for (int i = 0; i < this.m_A.Count; i++)
		{
			(Border Box, TextBlock Digit, Border Caret) tuple = this.m_A[i];
			Border item = tuple.Box;
			TextBlock item2 = tuple.Digit;
			Border item3 = tuple.Caret;
			string text2 = ((i < text.Length) ? text[i].ToString() : string.Empty);
			if (item2.Text != text2)
			{
				item2.Text = text2;
				if (text2.Length > 0 && item2.RenderTransform is ScaleTransform scaleTransform)
				{
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 350.0, Motion.Pop));
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 350.0, Motion.Pop));
				}
			}
			item.BorderThickness = new Thickness((i == num || flag3) ? 2.0 : 1.5);
			item.SetResourceReference(Border.BorderBrushProperty, flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC() : ((i == num) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC()));
			item3.Visibility = ((i != num || i < text.Length) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (num >= 0)
		{
			this.m_A.Start();
		}
		else
		{
			this.m_A.Stop();
		}
	}

	private void e()
	{
		foreach (var item2 in this.m_A)
		{
			Border item = item2.Caret;
			item.Opacity = ((!(item.Opacity > 0.5)) ? 1 : 0);
		}
	}

	private void OnCodeCaretMoved(object sender, RoutedEventArgs e)
	{
		E();
	}

	private void OnCodePreviewInput(object sender, TextCompositionEventArgs e)
	{
		Receive receive = this.m_A;
		bool flag = ((receive == Receive.Checking || receive == Receive.Saving) ? true : false);
		e.Handled = flag || !e.Text.All(char.IsAsciiDigit);
	}

	private void OnCodePaste(object sender, DataObjectPastingEventArgs e)
	{
		e.CancelCommand();
		Receive receive = this.m_A;
		bool flag = ((receive == Receive.Checking || receive == Receive.Saving) ? true : false);
		if (!flag && e.SourceDataObject.GetData(DataFormats.UnicodeText) is string source)
		{
			this.a.Text = new string(source.Where(char.IsAsciiDigit).Take(6).ToArray());
			this.a.CaretIndex = this.a.Text.Length;
		}
	}

	private void OnCodeKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && this.m_A == Receive.Found)
		{
			e.Handled = true;
			OnDownloadClick(sender, e);
		}
	}

	private async void OnCodeChanged(object sender, TextChangedEventArgs e)
	{
		Receive receive = this.m_A;
		bool flag = ((receive == Receive.Found || (uint)(receive - 4) <= 1u) ? true : false);
		if (flag && global::A.o.B(this.a.Text) == null)
		{
			A(Receive.Idle);
		}
		E();
		if (this.m_A != Receive.Idle)
		{
			return;
		}
		ShareClient shareClient = this.m_A;
		if (shareClient == null)
		{
			return;
		}
		string text = global::A.o.B(this.a.Text);
		if (text == null)
		{
			return;
		}
		A(Receive.Checking);
		this.a.IsReadOnly = true;
		var (sharedFile, receiveFailure) = await global::A.o.A(shareClient, text);
		this.a.IsReadOnly = false;
		if ((object)sharedFile == null)
		{
			A(receiveFailure);
			return;
		}
		if (sharedFile.IsText)
		{
			await A(shareClient, sharedFile, text);
			return;
		}
		this.m_A = sharedFile;
		TextBlock textBlock = g;
		string extension = System.IO.Path.GetExtension(sharedFile.Name);
		string text2;
		if (extension != null)
		{
			int length = extension.Length;
			if (length > 1 && length <= 5)
			{
				text2 = extension.Substring(1).ToUpperInvariant();
				goto IL_01fa;
			}
		}
		text2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aff();
		goto IL_01fa;
		IL_01fa:
		textBlock.Text = text2;
		H.Text = sharedFile.Name;
		h.Text = global::C.e.A(sharedFile.Size);
		A(Receive.Found);
	}

	private async Task A(ShareClient P_0, SharedFile P_1, string P_2)
	{
		A(Receive.Checking);
		string text;
		try
		{
			text = await P_0.ReadTextAsync(P_1.Url, CancellationToken.None);
		}
		catch (ShareException ex)
		{
			A((ex.StatusCode == HttpStatusCode.NotFound) ? ReceiveFailure.NotFound : ReceiveFailure.Failed);
			return;
		}
		F();
		this.m_A?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqw());
		this.m_A?.Invoke(LanFileOffer.ForCode(global::a.A.Text_FromCode, text, P_2, P_1.ExpiresAt ?? DateTimeOffset.UtcNow.AddMinutes(10.0)));
	}

	private async void OnDownloadClick(object sender, RoutedEventArgs e)
	{
		SharedFile sharedFile = this.m_A;
		if ((object)sharedFile == null)
		{
			return;
		}
		ShareClient shareClient = this.m_A;
		if (shareClient != null && this.m_A == Receive.Found)
		{
			I.Text = global::a.A.A(global::a.A.File_Downloading, sharedFile.Name);
			A(Receive.Saving);
			var (text, receiveFailure) = await global::A.o.A(shareClient, sharedFile);
			if (text == null)
			{
				A(receiveFailure);
				return;
			}
			this.m_B = text;
			this.m_A?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqv());
			A(Receive.Done);
			A(this.B);
			this.A.BeginAnimation(Shape.StrokeDashOffsetProperty, Motion.FromTo(Motion.Enabled ? 7.5 : 0.0, 0.0, 500.0, Motion.EaseOut, 350.0));
		}
	}

	private void OnOpenClick(object sender, RoutedEventArgs e)
	{
		string text = this.m_B;
		if (text != null)
		{
			global::A.o.b(text);
		}
	}

	private void OnAnotherClick(object sender, RoutedEventArgs e)
	{
		F();
		C();
	}

	private void F()
	{
		this.m_A = null;
		this.m_B = null;
		this.a.Text = string.Empty;
		A(Receive.Idle);
	}

	private void A(ReceiveFailure P_0)
	{
		TextBlock textBlock = J;
		textBlock.Text = P_0 switch
		{
			ReceiveFailure.NotFound => global::a.A.File_NotFound, 
			ReceiveFailure.RateLimited => global::a.A.File_TooManyTries, 
			ReceiveFailure.SaveFailed => global::a.A.File_SaveFailed, 
			_ => global::a.A.File_ReceiveFailed, 
		};
		A(Receive.Error);
		if (this.A.RenderTransform is TranslateTransform translateTransform && Motion.Enabled)
		{
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
			{
				Duration = TimeSpan.FromMilliseconds(300L)
			};
			(double, double)[] array = new(double, double)[5]
			{
				(0.15, -6.0),
				(0.35, 6.0),
				(0.55, -6.0),
				(0.75, 6.0),
				(1.0, 0.0)
			};
			for (int i = 0; i < array.Length; i++)
			{
				var (percent, value) = array[i];
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(value, KeyTime.FromPercent(percent)));
			}
			doubleAnimationUsingKeyFrames.Completed += delegate
			{
				this.a.Text = string.Empty;
			};
			translateTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimationUsingKeyFrames);
		}
		else
		{
			this.a.Text = string.Empty;
		}
	}

	private void A(Receive P_0)
	{
		bool num = P_0 != this.m_A;
		this.m_A = P_0;
		this.f.Visibility = A(P_0 == Receive.Idle);
		this.B.Visibility = A(P_0 == Receive.Checking);
		this.a.Visibility = A(P_0 == Receive.Found);
		this.B.Visibility = A(P_0 == Receive.Saving);
		this.b.Visibility = A(P_0 == Receive.Done);
		J.Visibility = A(P_0 == Receive.Error);
		if (num && base.IsLoaded)
		{
			A(this.a, 8.0, 350.0);
		}
		E();
	}

	private static void A(UIElement P_0, double P_1, double P_2, double P_3 = 0.0)
	{
		TranslateTransform translateTransform = (TranslateTransform)(P_0.RenderTransform = new TranslateTransform(0.0, P_1));
		P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, P_2, Motion.EaseOut, P_3));
		translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(P_1, 0.0, P_2, Motion.EaseOut, P_3));
	}

	private static void A(FrameworkElement P_0)
	{
		if (P_0.RenderTransform is ScaleTransform scaleTransform)
		{
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 550.0, Motion.Pop, 200.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 550.0, Motion.Pop, 200.0));
		}
	}

	private static Visibility A(bool P_0)
	{
		if (!P_0)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	private void OnRowCopyCode(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.t tag } && global::c.a.A(tag.File.Code))
		{
			tag.a();
		}
	}

	private void OnRowToggleQr(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }))
		{
			return;
		}
		global::B.t A = tag as global::B.t;
		if (A == null || A.Expired)
		{
			return;
		}
		bool A2 = !A.QrOpen;
		this.m_A.ForEach(delegate(global::B.t P_0)
		{
			P_0.QrOpen = A2 && P_0 == A;
		});
		this.m_b = (A2 ? A.File.Code : null);
		this.m_B?.Invoke();
		if (!A2)
		{
			return;
		}
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			if (this.A.ItemContainerGenerator.ContainerFromItem(A) is ContentPresenter contentPresenter && contentPresenter.ContentTemplate.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqV(), contentPresenter) is FrameworkElement frameworkElement2)
			{
				ScaleTransform scaleTransform = (ScaleTransform)(frameworkElement2.RenderTransform = new ScaleTransform());
				frameworkElement2.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 300.0, Motion.EaseOut));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(Motion.Enabled ? 0.9 : 1.0, 1.0, 450.0, Motion.Pop));
				frameworkElement2.BringIntoView();
			}
		});
	}

	private void OnRowCopyLink(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.t tag } && global::c.a.A(tag.File.Url.AbsoluteUri))
		{
			tag.A();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_b)
		{
			this.m_b = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afc(), UriKind.Relative);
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
			this.A = (Button)P_1;
			this.A.Click += OnCloseClick;
			break;
		case 2:
			this.A = (TextBlock)P_1;
			break;
		case 3:
			this.A = (Border)P_1;
			break;
		case 4:
			this.A = (StackPanel)P_1;
			break;
		case 5:
			this.A = (Ellipse)P_1;
			break;
		case 6:
			this.a = (TextBlock)P_1;
			break;
		case 7:
			this.B = (TextBlock)P_1;
			break;
		case 8:
			this.A = (DockPanel)P_1;
			break;
		case 9:
			this.a = (Button)P_1;
			this.a.Click += OnTpFile;
			break;
		case 10:
			this.B = (Button)P_1;
			this.B.Click += OnTpSend;
			break;
		case 11:
			this.b = (TextBlock)P_1;
			break;
		case 12:
			this.A = (TextBox)P_1;
			this.A.TextChanged += OnTpTextChanged;
			this.A.KeyDown += OnTpKeyDown;
			break;
		case 13:
			this.C = (TextBlock)P_1;
			break;
		case 14:
			this.a = (DockPanel)P_1;
			break;
		case 15:
			this.c = (TextBlock)P_1;
			break;
		case 16:
			this.D = (TextBlock)P_1;
			break;
		case 17:
			this.B = (DockPanel)P_1;
			break;
		case 18:
			this.b = (Button)P_1;
			this.b.Click += OnTpAgain;
			break;
		case 19:
			this.d = (TextBlock)P_1;
			break;
		case 20:
			this.E = (TextBlock)P_1;
			break;
		case 21:
			this.b = (DockPanel)P_1;
			break;
		case 22:
			this.C = (Button)P_1;
			this.C.Click += OnTpSignIn;
			break;
		case 23:
			this.e = (TextBlock)P_1;
			break;
		case 24:
			this.F = (TextBlock)P_1;
			break;
		case 25:
			this.A = (Grid)P_1;
			break;
		case 26:
			this.a = (StackPanel)P_1;
			break;
		case 27:
			this.a = (TextBox)P_1;
			this.a.PreviewTextInput += OnCodePreviewInput;
			this.a.TextChanged += OnCodeChanged;
			this.a.SelectionChanged += OnCodeCaretMoved;
			this.a.GotKeyboardFocus += OnCodeCaretMoved;
			this.a.LostKeyboardFocus += OnCodeCaretMoved;
			this.a.KeyDown += OnCodeKeyDown;
			break;
		case 28:
			this.a = (Grid)P_1;
			break;
		case 29:
			this.f = (TextBlock)P_1;
			break;
		case 30:
			this.B = (StackPanel)P_1;
			break;
		case 31:
			G = (TextBlock)P_1;
			break;
		case 32:
			this.a = (Border)P_1;
			break;
		case 33:
			g = (TextBlock)P_1;
			break;
		case 34:
			this.c = (Button)P_1;
			this.c.Click += OnDownloadClick;
			break;
		case 35:
			H = (TextBlock)P_1;
			break;
		case 36:
			h = (TextBlock)P_1;
			break;
		case 37:
			this.B = (Border)P_1;
			break;
		case 38:
			I = (TextBlock)P_1;
			break;
		case 39:
			this.b = (Border)P_1;
			break;
		case 40:
			this.B = (Grid)P_1;
			break;
		case 41:
			this.A = (System.Windows.Shapes.Path)P_1;
			break;
		case 42:
			this.D = (Button)P_1;
			this.D.Click += OnAnotherClick;
			break;
		case 43:
			this.d = (Button)P_1;
			this.d.Click += OnOpenClick;
			break;
		case 44:
			i = (TextBlock)P_1;
			break;
		case 45:
			J = (TextBlock)P_1;
			break;
		case 46:
			j = (TextBlock)P_1;
			break;
		case 47:
			this.A = (ItemsControl)P_1;
			break;
		case 51:
			K = (TextBlock)P_1;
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void a(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 48:
			((Button)P_1).Click += OnRowToggleQr;
			break;
		case 49:
			((Button)P_1).Click += OnRowCopyCode;
			break;
		case 50:
			((Button)P_1).Click += OnRowCopyLink;
			break;
		}
	}

	void IStyleConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		this.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(double P_0)
	{
		TextBlock textBlock = this.c;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted((int)(P_0 * 100.0));
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
		textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		e();
	}

	[CompilerGenerated]
	private void f()
	{
		this.a.Focus();
		Keyboard.Focus(this.a);
	}

	[CompilerGenerated]
	private void a(object? _, EventArgs P_1)
	{
		this.a.Text = string.Empty;
	}
}

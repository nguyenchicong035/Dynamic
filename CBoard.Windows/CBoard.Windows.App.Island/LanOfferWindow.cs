using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Share;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Lan;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class LanOfferWindow : Window, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<LanFile, string> A;

		internal string A(LanFile P_0)
		{
			return P_0.Name;
		}
	}

	private readonly global::B.q m_A;

	private readonly global::b.K m_A;

	private global::A.S? m_A;

	private bool m_A;

	private bool m_a;

	private int m_A = -1;

	private readonly DispatcherTimer m_A;

	private DateTimeOffset m_A;

	private bool m_B;

	[CompilerGenerated]
	private Action<LanFileOffer>? m_A;

	[CompilerGenerated]
	private LanFileOffer? m_A;

	internal Canvas A;

	internal Border A;

	internal DropShadowEffect A;

	internal Grid A;

	internal AvatarView A;

	internal Border a;

	internal Border B;

	internal TextBlock A;

	internal Path A;

	internal TextBlock a;

	internal ReceivedPreview A;

	internal ReceivedText A;

	internal Button A;

	internal PremiumBadge A;

	internal UniformGrid A;

	internal Button a;

	internal Button B;

	internal Button b;

	private bool m_b;

	public LanFileOffer? Offer
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = lanFileOffer;
		}
	}

	public bool IsOpen => this.m_A.IsOpen;

	public bool IsClosing => this.m_A.IsClosing;

	public event Action<LanFileOffer>? Done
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

	public LanOfferWindow(global::B.Q host, global::b.K received)
	{
		InitializeComponent();
		this.m_A = received;
		this.m_A = new global::B.q(this, this.A, this.A, this.A, this.A, host, 62.0);
		this.A.CopyAllRequested += delegate
		{
			OnDownloadClick(this, new RoutedEventArgs());
		};
		this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(100L), DispatcherPriority.Normal, delegate
		{
			C();
		}, base.Dispatcher);
		this.m_A.Stop();
	}

	private static bool A(LanFileOffer P_0)
	{
		if (P_0.Text != null)
		{
			return P_0.Files.Count == 0;
		}
		return false;
	}

	public void a(LanFileOffer P_0)
	{
		if (P_0 != Offer)
		{
			Offer = P_0;
			this.m_a = false;
			this.m_B = false;
			this.m_A.Stop();
			this.m_A = (A(P_0) ? null : global::A.S.A(P_0));
			b(P_0);
		}
		if (!this.m_A.IsOpen)
		{
			this.m_A.A(false);
		}
	}

	public void B(LanFileOffer P_0)
	{
		if (P_0 == Offer && A(P_0) && !this.m_A.IsEnabled && this.m_A.IsOpen)
		{
			c(P_0);
			return;
		}
		bool flag = P_0 == Offer && !this.m_a;
		if (flag)
		{
			global::A.S s = this.m_A;
			bool flag2 = ((s == null || (!s.Fetching && s.Path == null)) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			Offer = null;
			this.m_A?.Dispose();
			this.m_A = null;
			this.m_A.A();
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
		this.m_A?.Dispose();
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

	private void b(LanFileOffer P_0)
	{
		bool flag = A(P_0);
		global::b.f.b(new WindowInteropHelper(this).EnsureHandle(), flag);
		this.B.Visibility = Visibility.Collapsed;
		this.B.Visibility = Visibility.Collapsed;
		AvatarView avatarView = this.A;
		Border border = this.a;
		double num = (this.a.Height = (flag ? 40 : 36));
		double size = (border.Width = num);
		avatarView.Size = size;
		string text = P_0.Text;
		if (text != null)
		{
			this.A.MaxTextHeight = 170.0;
			this.A.A(text, (P_0.Code == null) ? P_0.SenderName : global::a.A.Text_FromCode);
			AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Text_OfferLabel, (P_0.Code == null) ? P_0.SenderName : global::a.A.Text_FromCode));
		}
		else
		{
			this.A.Visibility = Visibility.Collapsed;
		}
		if (flag)
		{
			A(P_0, P_0.Text);
			return;
		}
		if (P_0.Text != null)
		{
			this.B.Content = A(global::a.A.Text_Copy);
			this.B.Visibility = Visibility.Visible;
		}
		this.A.Visibility = (P_0.ViaQr ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((!P_0.ViaQr) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Avatar = P_0.SenderAvatar;
		this.A.NameText = P_0.SenderName;
		this.A.Seed = P_0.SenderId ?? P_0.SenderName;
		this.A.Text = ((P_0.Text != null) ? global::a.A.A(global::a.A.Text_PhoneOfferMixed, P_0.SenderName, P_0.Files.Count) : (P_0.FromFriend ? global::a.A.A(global::a.A.Friends_FileOffer, P_0.SenderName, P_0.Files[0].Name) : ((P_0.Files.Count == 1) ? global::a.A.A(global::a.A.Lan_OfferOne, P_0.SenderName) : global::a.A.A(global::a.A.Lan_OfferMany, P_0.SenderName, P_0.Files.Count))));
		TextBlock textBlock = this.a;
		DateTimeOffset? expiresAt = P_0.ExpiresAt;
		string text2;
		if (expiresAt.HasValue)
		{
			DateTimeOffset valueOrDefault = expiresAt.GetValueOrDefault();
			text2 = global::a.A.A(global::a.A.Friends_FileMeta, FileShareWindow.A(P_0.TotalBytes), Math.Max(1, (int)Math.Ceiling((valueOrDefault - DateTimeOffset.UtcNow).TotalMinutes)));
		}
		else
		{
			text2 = global::a.A.A(P_0.ViaQr ? global::a.A.Inbox_OfferMeta : global::a.A.Lan_OfferMeta, FileShareWindow.A(P_0.TotalBytes));
		}
		textBlock.Text = text2;
		this.a.ToolTip = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), P_0.Files.Select((LanFile lanFile) => lanFile.Name));
		this.a.Content = global::a.A.Lan_Decline;
		this.a.IsEnabled = true;
		this.b.Content = global::a.A.Lan_Download;
		this.b.IsEnabled = true;
		this.b.Visibility = Visibility.Visible;
		global::A.S? s = this.m_A;
		bool flag2 = s != null && s.Kind == ReceivedKind.Video;
		this.A.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((!flag2 || global::C.e.IsPremium) ? Visibility.Collapsed : Visibility.Visible);
		this.A.A(this.m_A, this.m_A, this.A);
	}

	private void OnPreviewSizeChanged(object sender, SizeChangedEventArgs e)
	{
		this.m_A.c();
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		LanFileOffer offer = Offer;
		if (offer != null && !this.m_a)
		{
			offer.Decline();
			D(offer);
		}
	}

	private void A(LanFileOffer P_0, string P_1)
	{
		bool flag = P_0.Code != null;
		this.A.Visibility = ((P_0.ViaQr || flag) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((!P_0.ViaQr || flag) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Avatar = P_0.SenderAvatar;
		this.A.NameText = P_0.SenderName;
		this.A.Seed = P_0.SenderId ?? P_0.SenderName;
		TextShape shape = this.A.Shape;
		TextBlock textBlock = this.A;
		string text = ((!flag) ? global::a.A.A(shape switch
		{
			TextShape.Link => global::a.A.Text_OfferLink, 
			TextShape.Code => global::a.A.Text_OfferCode, 
			_ => global::a.A.Text_OfferText, 
		}, P_0.SenderName) : global::a.A.Text_FromCode);
		textBlock.Text = text;
		int num = Math.Max(1, (int)Math.Ceiling(((P_0.ExpiresAt ?? DateTimeOffset.UtcNow.AddMinutes(10.0)) - DateTimeOffset.UtcNow).TotalMinutes));
		int num2 = ReceivedText.B(P_1);
		string text2 = IslandWindow.e(P_1.Length);
		textBlock = this.a;
		text = ((!flag) ? (shape switch
		{
			TextShape.Link => global::a.A.A(global::a.A.Text_MetaLink, num), 
			TextShape.Code => global::a.A.A(global::a.A.Text_MetaCode, num), 
			_ => (num2 != 1) ? global::a.A.A(global::a.A.Text_MetaLines, num2, text2, num) : global::a.A.A(global::a.A.Text_MetaOneLine, text2, num), 
		}) : global::a.A.A(global::a.A.Text_MetaFromCode, HubPanel.A(P_0.Code), text2, num));
		textBlock.Text = text;
		this.a.ToolTip = null;
		Path path = this.A;
		PremiumBadge premiumBadge = this.A;
		Visibility visibility = (this.A.Visibility = Visibility.Collapsed);
		Visibility visibility3 = (premiumBadge.Visibility = visibility);
		path.Visibility = visibility3;
		this.A.A(null, this.m_A, this.A);
		this.a.Content = global::a.A.Lan_Decline;
		this.a.IsEnabled = true;
		this.b.Content = A(global::a.A.Text_Copy);
		this.b.ToolTip = global::a.A.Text_CopyTip;
		this.b.IsEnabled = true;
		this.b.Visibility = Visibility.Visible;
	}

	private static StackPanel A(string P_0)
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIk(), 2.1, P_0, false);
	}

	private static StackPanel b()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFz(), 3.0, global::a.A.Text_Copied, true);
	}

	private static StackPanel A(string P_0, double P_1, string P_2, bool P_3)
	{
		Path path = new Path
		{
			Data = Geometry.Parse(P_0),
			StrokeThickness = P_1,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};
		path.SetBinding(Shape.StrokeProperty, new Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
		{
			RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Button), 1)
		});
		if (P_3)
		{
			path.StrokeDashArray = new DoubleCollection { 7.5, 7.5 };
			path.BeginAnimation(Shape.StrokeDashOffsetProperty, Motion.FromTo(Motion.Enabled ? 7.5 : 0.0, 0.0, 350.0, Motion.EaseOut));
		}
		Viewbox element = new Viewbox
		{
			Width = 15.0,
			Height = 15.0,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			Child = new Canvas
			{
				Width = 24.0,
				Height = 24.0,
				Children = { (UIElement)path }
			}
		};
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children = 
			{
				(UIElement)element,
				(UIElement)new TextBlock
				{
					Text = P_2,
					VerticalAlignment = VerticalAlignment.Center
				}
			}
		};
	}

	private void C(LanFileOffer P_0)
	{
		if (!global::c.a.A(this.A.CopyText))
		{
			this.a.Text = global::a.A.Clip_CopyFailed;
			return;
		}
		P_0.AcceptAsync();
		this.a.IsEnabled = false;
		this.b.Content = b();
		AutomationProperties.SetName(this.b, global::a.A.Text_Copied);
		this.m_A = DateTimeOffset.UtcNow;
		this.m_A.Start();
	}

	private void C()
	{
		if (base.IsMouseOver)
		{
			this.m_A = DateTimeOffset.UtcNow;
		}
		else if (DateTimeOffset.UtcNow - this.m_A >= TimeSpan.FromSeconds(1.2))
		{
			LanFileOffer offer = Offer;
			if (offer != null)
			{
				this.m_A.Stop();
				D(offer);
			}
		}
	}

	private void OnCopyTextClick(object sender, RoutedEventArgs e)
	{
		if (Offer != null && global::c.a.A(this.A.CopyText))
		{
			global::B.o.A(this.B);
		}
	}

	private void c(LanFileOffer P_0)
	{
		this.m_B = true;
		this.A.b((P_0.Code == null) ? P_0.SenderName : null);
		this.a.Text = global::a.A.Text_MetaExpired;
		this.b.Visibility = Visibility.Collapsed;
		this.a.Content = global::a.A.Text_Close;
		this.a.IsEnabled = true;
	}

	private async void OnDownloadClick(object sender, RoutedEventArgs e)
	{
		LanFileOffer offer = Offer;
		if (offer == null || this.m_a)
		{
			return;
		}
		if (A(offer))
		{
			if (!this.m_B && !this.m_A.IsEnabled)
			{
				C(offer);
			}
			return;
		}
		this.m_a = true;
		this.m_A = -1;
		this.a.IsEnabled = false;
		this.b.IsEnabled = false;
		A(0.0);
		global::A.S s = this.m_A;
		IReadOnlyList<string> readOnlyList = ((s == null) ? (await offer.AcceptAsync(new Progress<double>(A))) : (await s.A(new Progress<double>(A))));
		IReadOnlyList<string> readOnlyList2 = readOnlyList;
		this.m_a = false;
		if (offer == Offer)
		{
			if (readOnlyList2 != null && readOnlyList2.Count > 0)
			{
				global::A.o.b(readOnlyList2[0]);
				D(offer);
			}
			else
			{
				this.a.Text = global::a.A.Lan_ReceiveFailed;
				this.b.Visibility = Visibility.Collapsed;
				this.a.IsEnabled = true;
			}
		}
	}

	private void A(double P_0)
	{
		int num = (int)(P_0 * 100.0);
		if (num != this.m_A)
		{
			this.m_A = num;
			this.a.Text = global::a.A.A(global::a.A.Lan_Receiving, num);
		}
	}

	private void D(LanFileOffer P_0)
	{
		this.m_A.Stop();
		Offer = null;
		this.m_A?.Dispose();
		this.m_A = null;
		this.m_A.A();
		this.m_A?.Invoke(P_0);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_b)
		{
			this.m_b = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIL(), UriKind.Relative);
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
			this.A = (AvatarView)P_1;
			break;
		case 6:
			this.a = (Border)P_1;
			break;
		case 7:
			this.B = (Border)P_1;
			break;
		case 8:
			this.A = (TextBlock)P_1;
			break;
		case 9:
			this.A = (Path)P_1;
			break;
		case 10:
			this.a = (TextBlock)P_1;
			break;
		case 11:
			this.A = (ReceivedPreview)P_1;
			break;
		case 12:
			this.A = (ReceivedText)P_1;
			break;
		case 13:
			this.A = (Button)P_1;
			break;
		case 14:
			this.A = (PremiumBadge)P_1;
			break;
		case 15:
			this.A = (UniformGrid)P_1;
			break;
		case 16:
			this.a = (Button)P_1;
			this.a.Click += OnCloseClick;
			break;
		case 17:
			this.B = (Button)P_1;
			this.B.Click += OnCopyTextClick;
			break;
		case 18:
			this.b = (Button)P_1;
			this.b.Click += OnDownloadClick;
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
	private void c()
	{
		OnDownloadClick(this, new RoutedEventArgs());
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		C();
	}
}

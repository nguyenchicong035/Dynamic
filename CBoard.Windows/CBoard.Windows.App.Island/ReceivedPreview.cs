using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Share;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class ReceivedPreview : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public string A;

		internal (BitmapSource Bitmap, int Width, int Height)? A()
		{
			return ReceivedPreview.A(this.A, 656);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public global::B.T A;

		public string A;

		internal void A(double P_0)
		{
			this.A.A(P_0, global::a.A.A(global::a.A.Rpv_Getting, (int)(P_0 * 100.0)));
		}

		internal (BitmapSource Picture, bool NeedsHeif) A()
		{
			return global::A.q.B(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public ReceivedPreview A;

		public global::A.S A;

		internal void A(BitmapSource P_0)
		{
			this.A.A(this.A, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public ReceivedPreview A;

		public global::A.S A;

		public global::B.T A;

		public bool A;

		public global::b.K A;

		public Action<double> A;

		internal void A(double P_0)
		{
			this.A.A(this.A, this.A, this.A, 1, P_0);
		}

		internal Task<(global::C.Y? Link, string? Failure)> A(string P_0)
		{
			this.A.A(this.A, this.A, this.A, 2, 0.0);
			return this.A.A(P_0, new Progress<double>(delegate(double num)
			{
				this.A.A(this.A, this.A, this.A, 2, num);
			}));
		}

		internal void a(double P_0)
		{
			this.A.A(this.A, this.A, this.A, 2, P_0);
		}
	}

	private const double m_A = 328.0;

	private const double m_a = 120.0;

	private const double m_B = 240.0;

	private const double m_b = 160.0;

	private const double C = 52.0;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(2.4);

	private global::B.T? m_A;

	private global::B.T? m_a;

	private global::B.T? m_B;

	private global::B.T? m_b;

	private const int m_A = 656;

	private global::A.S? m_A;

	private global::b.K? m_A;

	private global::A.S? m_a;

	private (int Stage, int Percent) m_A;

	private int m_a = -1;

	[CompilerGenerated]
	private double? m_A;

	private global::A.S? m_B;

	internal Grid A;

	internal Border A;

	internal Grid a;

	internal Image A;

	internal Rectangle A;

	internal Image a;

	internal StackPanel A;

	internal TextBlock A;

	internal StackPanel a;

	internal TextBlock a;

	internal TextBlock B;

	internal DockPanel A;

	internal TextBlock b;

	internal TextBlock C;

	internal StackPanel B;

	internal Button A;

	internal Button a;

	internal Button B;

	internal Border a;

	internal TextBlock c;

	internal TextBlock D;

	internal Grid B;

	internal Border B;

	internal Border b;

	internal Border C;

	internal Button b;

	internal TextBlock d;

	internal TextBlock E;

	private bool m_A;

	public double? FixedHeight
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = num;
		}
	}

	public ReceivedPreview()
	{
		InitializeComponent();
	}

	public void A(global::A.S? P_0, global::b.K host, Button? P_2)
	{
		this.m_A = P_0;
		this.m_A = host;
		this.m_a = null;
		if (this.m_A == null)
		{
			this.m_A = new global::B.T(this.A, (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ait()), global::a.A.Rpv_CopyPicture, labelled: true);
		}
		if (this.m_a == null)
		{
			this.m_a = new global::B.T(this.a, (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiU()), global::a.A.Rpv_CopyLink, labelled: true);
		}
		if (this.m_B == null)
		{
			this.m_B = new global::B.T(this.B, (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiu()), global::a.A.Rpv_Edit, labelled: true);
		}
		this.m_A.A();
		this.m_a.A();
		this.m_B.A();
		Image image = this.a;
		ImageSource source = (this.A.Source = null);
		image.Source = source;
		this.a.Opacity = 0.0;
		Border border = this.a;
		Visibility visibility = (this.C.Visibility = Visibility.Collapsed);
		border.Visibility = visibility;
		this.A.Visibility = Visibility.Collapsed;
		if (P_2 != null)
		{
			if (this.m_b == null)
			{
				this.m_b = new global::B.T(P_2, (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiU()), global::a.A.Rpv_CopyLink, labelled: false);
			}
			this.m_b.A();
			P_2.Visibility = ((P_0 == null || P_0.Kind != ReceivedKind.Video) ? Visibility.Collapsed : Visibility.Visible);
			P_2.Click -= OnCopyLink;
			P_2.Click += OnCopyLink;
			AutomationProperties.SetName(P_2, global::C.e.IsPremium ? global::a.A.Rpv_CopyLink : global::a.A.Rpv_CopyLinkPremium);
			P_2.ToolTip = (global::C.e.IsPremium ? null : global::a.A.Rpv_VideoPremium);
		}
		if (P_0 == null || P_0.Kind == ReceivedKind.Other)
		{
			base.Visibility = Visibility.Collapsed;
			return;
		}
		base.Visibility = Visibility.Visible;
		if (P_0.Kind == ReceivedKind.Picture)
		{
			this.A.Visibility = Visibility.Visible;
			if (P_0.AutoPreview)
			{
				A();
				a(P_0);
			}
			else
			{
				A(P_0);
			}
		}
	}

	private void A()
	{
		this.A.Height = FixedHeight ?? 160.0;
		A(true, false, false);
		this.A.Text = global::a.A.Rpv_Loading;
		AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Rpv_PreviewLoading, this.m_A.Offer.SenderName, this.m_A.File.Name));
	}

	private void A(global::A.S P_0)
	{
		this.A.Height = 52.0;
		A(false, true);
		this.b.Text = global::a.A.Rpv_TooLarge;
		this.C.Text = global::C.e.A(P_0.File.Size);
		AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Rpv_PreviewBig, P_0.File.Name, global::C.e.A(P_0.File.Size)));
	}

	private void A(global::A.S P_0, bool P_1)
	{
		this.A.Height = FixedHeight ?? 120.0;
		A(false, false, true);
		this.a.Text = global::a.A.Rpv_LoadFailed;
		this.B.Text = (P_1 ? string.Empty : ((P_0.Offer.FromFriend || P_0.Offer.ViaQr) ? global::a.A.Rpv_WhyOffline : global::a.A.A(global::a.A.Rpv_WhyGone, P_0.Offer.SenderName)));
		AutomationProperties.SetName(this.A, global::a.A.Rpv_LoadFailed);
	}

	private void A(bool P_0 = false, bool P_1 = false, bool P_2 = false)
	{
		this.A.Visibility = A(P_0);
		this.a.Visibility = A(P_2);
		this.A.Visibility = A(P_1);
		this.a.Visibility = A(!P_0 && !P_1 && !P_2);
		this.B.Visibility = A(!P_2);
		this.B.VerticalAlignment = (P_1 ? VerticalAlignment.Center : VerticalAlignment.Top);
		global::B.T? t = this.m_A;
		global::B.T? t2 = this.m_a;
		bool flag = (this.m_B.OnPicture = !P_1);
		bool onPicture = (t2.OnPicture = flag);
		t.OnPicture = onPicture;
	}

	private async Task a(global::A.S P_0)
	{
		string A = await P_0.A();
		(BitmapSource, int, int)? tuple = ((A != null) ? (await Task.Run(() => ReceivedPreview.A(A, 656))) : (((BitmapSource, int, int)?)null));
		(BitmapSource, int, int)? tuple2 = tuple;
		if (P_0 == this.m_A)
		{
			if (!tuple2.HasValue)
			{
				this.A(P_0, A != null);
				return;
			}
			var (bitmapSource, num, num2) = tuple2.GetValueOrDefault();
			this.a.Source = bitmapSource;
			AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Rpv_PreviewName, P_0.Offer.SenderName, P_0.File.Name, num, num2));
			bool flag = (double)num <= 328.0 && (double)num2 <= 240.0;
			this.A.Source = (flag ? null : bitmapSource);
			this.A.Visibility = ReceivedPreview.A(!flag);
			this.A.Opacity = ((TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: { R: <128 } }) ? 0.38 : 0.1);
			this.A.Height = FixedHeight ?? (flag ? Math.Max(120.0, num2 + 32) : Math.Clamp(328.0 * (double)num2 / (double)num, 120.0, 240.0));
			this.A(false, false, false);
			this.a.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 240.0));
		}
	}

	internal static (BitmapSource Bitmap, int Width, int Height)? A(string P_0, int P_1)
	{
		try
		{
			int num;
			int num2;
			int num3;
			using (FileStream bitmapStream = File.OpenRead(P_0))
			{
				BitmapFrame bitmapFrame = BitmapDecoder.Create(bitmapStream, BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.None).Frames[0];
				int pixelWidth = bitmapFrame.PixelWidth;
				num = bitmapFrame.PixelHeight;
				num2 = pixelWidth;
				num3 = global::C.T.A(bitmapFrame);
			}
			bool flag = num3 >= 5 && num3 <= 8;
			if (flag)
			{
				int num4 = num;
				num = num2;
				num2 = num4;
			}
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
			bitmapImage.UriSource = new Uri(P_0);
			if (num2 > P_1 && flag)
			{
				bitmapImage.DecodePixelHeight = P_1;
			}
			else if (num2 > P_1)
			{
				bitmapImage.DecodePixelWidth = P_1;
			}
			bitmapImage.EndInit();
			BitmapSource bitmapSource = global::C.T.A(bitmapImage, num3);
			bitmapSource.Freeze();
			return (bitmapSource, num2, num);
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is IOException || ex is FileFormatException || ex is ArgumentException || ex is InvalidOperationException || ex is OutOfMemoryException || ex is COMException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private void OnFrameSizeChanged(object sender, SizeChangedEventArgs e)
	{
		this.a.Clip = new RectangleGeometry(new Rect(e.NewSize), 14.0, 14.0);
	}

	private void OnActionsSizeChanged(object sender, SizeChangedEventArgs e)
	{
		this.A.Margin = new Thickness(12.0, 0.0, e.NewSize.Width + 16.0, 0.0);
	}

	private void OnFrameKeyDown(object sender, KeyEventArgs e)
	{
		if ((Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.None && e.Key == Key.C)
		{
			e.Handled = true;
			if ((Keyboard.Modifiers & ModifierKeys.Shift) != ModifierKeys.None)
			{
				OnCopyLink(this.a, e);
			}
			else
			{
				OnCopyPicture(this.A, e);
			}
		}
	}

	private async void OnCopyPicture(object sender, RoutedEventArgs e)
	{
		global::A.S s = this.m_A;
		if (s == null || this.m_a == s)
		{
			return;
		}
		global::b.K k = this.m_A;
		if (k == null)
		{
			return;
		}
		this.m_a = s;
		BitmapSource bitmapSource = await A(s, this.m_A, global::a.A.Rpv_CopyingWhenReady);
		if (this.m_a == s)
		{
			this.m_a = null;
		}
		if (s != this.m_A)
		{
			return;
		}
		if (bitmapSource == null)
		{
			this.m_A.a(global::a.A.Rpv_LoadFailed);
			return;
		}
		k.A();
		DataObject dataObject = new DataObject();
		dataObject.SetImage(bitmapSource);
		if (global::c.a.A(dataObject))
		{
			this.m_A.A(global::a.A.Clip_Copied, ReceivedPreview.m_A);
			A(global::a.A.Rpv_PictureCopied);
		}
		else
		{
			this.m_A.a(global::a.A.Clip_CopyFailed);
		}
	}

	private async Task<BitmapSource?> A(global::A.S P_0, global::B.T P_1, string P_2)
	{
		if (P_0.Path == null)
		{
			Action<double> action = delegate(double num)
			{
				P_1.A(num, global::a.A.A(global::a.A.Rpv_Getting, (int)(num * 100.0)));
			};
			if (P_0.AutoPreview)
			{
				P_1.A(P_2);
				this.A(P_2);
			}
			else
			{
				P_0.FetchProgress += action;
				action(0.0);
			}
			await P_0.A();
			P_0.FetchProgress -= action;
		}
		string A = P_0.Path;
		return (A == null) ? null : (await Task.Run(() => global::A.q.B(A))).Item1;
	}

	private async void OnEdit(object sender, RoutedEventArgs e)
	{
		global::A.S A = this.m_A;
		if (A == null || this.m_B == A || A.Linking)
		{
			return;
		}
		global::b.K k = this.m_A;
		if (k == null)
		{
			return;
		}
		this.m_B = A;
		BitmapSource bitmapSource = await this.A(A, this.m_B, global::a.A.Rpv_EditingWhenReady);
		if (this.m_B == A)
		{
			this.m_B = null;
		}
		if (A != this.m_A)
		{
			return;
		}
		if (bitmapSource == null)
		{
			this.m_B.a(global::a.A.Rpv_LoadFailed);
			return;
		}
		this.m_B.A();
		k.A(bitmapSource, delegate(BitmapSource P_0)
		{
			this.A(A, P_0);
		});
	}

	private async Task A(global::A.S P_0, BitmapSource P_1)
	{
		bool flag = await P_0.A(P_1);
		if (P_0 != this.m_A)
		{
			return;
		}
		if (!flag)
		{
			this.m_B.a(global::a.A.Rpv_EditNotKept);
			A(global::a.A.Rpv_EditNotKept);
			return;
		}
		this.m_a.A();
		if (P_0.AutoPreview)
		{
			await a(P_0);
		}
	}

	private async void OnCopyLink(object sender, RoutedEventArgs e)
	{
		global::A.S A = this.m_A;
		if (A == null || A.Linking)
		{
			return;
		}
		global::b.K A2 = this.m_A;
		if (A2 == null)
		{
			return;
		}
		bool A3 = A.Kind == ReceivedKind.Video;
		global::B.T A4 = (A3 ? this.m_b : this.m_a);
		if (A3 && !global::C.e.IsPremium && (object)A.Link == null)
		{
			this.d.Text = global::a.A.Rpv_VideoPremium;
			this.b.Content = global::a.A.Bm_GetPremium;
			this.C.Visibility = Visibility.Visible;
			this.A(global::a.A.Rpv_VideoPremium);
			return;
		}
		this.m_a = -1;
		this.m_A = default((int, int));
		Action<double> action = delegate(double P_0)
		{
			this.A(A, A4, A3, 1, P_0);
		};
		A.FetchProgress += action;
		if (A.Path == null)
		{
			action(0.0);
		}
		var (y, text) = await A.A(delegate(string P_0)
		{
			this.A(A, A4, A3, 2, 0.0);
			return A2.A(P_0, new Progress<double>(delegate(double num)
			{
				this.A(A, A4, A3, 2, num);
			}));
		});
		A.FetchProgress -= action;
		if (A != this.m_A)
		{
			return;
		}
		if ((object)y == null)
		{
			this.A(A4, A3, text ?? global::a.A.A(global::a.A.Rpv_TookBack, A.Offer.SenderName));
			return;
		}
		this.A(y, A4, A2);
		if (A3 && this.a.Visibility == Visibility.Visible)
		{
			this.D.Text = global::a.A.Clip_LinkCopied;
			this.c.Text = string.Empty;
			this.B.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC());
			this.b.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC());
		}
	}

	private void A(global::C.Y P_0, global::B.T P_1, global::b.K P_2)
	{
		P_2.A();
		if (global::c.a.A(P_0.Url.AbsoluteUri))
		{
			P_1.A(global::a.A.Clip_LinkCopied, ReceivedPreview.m_A);
			A(global::a.A.Clip_LinkCopied);
		}
		else
		{
			P_1.a(global::a.A.Clip_CopyFailed);
		}
	}

	private void A(global::A.S P_0, global::B.T P_1, bool P_2, int P_3, double P_4)
	{
		int num = (int)(Math.Clamp(P_4, 0.0, 1.0) * 100.0);
		if (P_0 != this.m_A)
		{
			return;
		}
		int num2 = num;
		(int, int) tuple = this.m_A;
		if (P_3 == tuple.Item1 && num2 == tuple.Item2)
		{
			return;
		}
		bool flag = this.m_A.Stage != P_3;
		this.m_A = (Stage: P_3, Percent: num);
		if (num / 25 != this.m_a)
		{
			this.m_a = num / 25;
			A(global::a.A.A(global::a.A.Rpv_MakingLinkSpoken, num));
		}
		if (!P_2)
		{
			P_1.A((P_3 == 1) ? 0.0 : P_4, global::a.A.A(global::a.A.Rpv_MakingLink, (P_3 != 1) ? num : 0));
			return;
		}
		P_1.A(P_4, string.Empty);
		if (flag)
		{
			this.a.Visibility = Visibility.Visible;
			this.a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			this.D.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			this.B.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			this.b.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			this.D.Text = ((P_3 == 1) ? global::a.A.A(global::a.A.Rpv_StageReceive, P_0.Offer.SenderName) : global::a.A.Rpv_StageUpload);
		}
		TextBlock textBlock = this.c;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
		textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		((ScaleTransform)this.B.RenderTransform).ScaleX = ((P_3 == 1) ? P_4 : 1.0);
		((ScaleTransform)this.b.RenderTransform).ScaleX = ((P_3 == 2) ? P_4 : 0.0);
		AutomationProperties.SetName(this.B, this.D.Text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + this.c.Text);
	}

	private void A(global::B.T P_0, bool P_1, string P_2)
	{
		A(global::a.A.Rpv_LinkFailedSpoken);
		if (!P_1)
		{
			P_0.a(P_2);
			return;
		}
		P_0.a(string.Empty);
		this.a.Visibility = Visibility.Visible;
		this.a.Background = new SolidColorBrush(Color.FromArgb(36, byte.MaxValue, 69, 58));
		this.D.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa());
		this.D.Text = P_2;
		this.c.Text = string.Empty;
	}

	private void OnGetPremium(object sender, RoutedEventArgs e)
	{
		this.m_A?.a();
	}

	private void A(string P_0)
	{
		this.E.Text = P_0;
	}

	private static Visibility A(bool P_0)
	{
		if (!P_0)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiV(), UriKind.Relative);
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
			this.A = (Grid)P_1;
			this.A.KeyDown += OnFrameKeyDown;
			break;
		case 2:
			this.A = (Border)P_1;
			break;
		case 3:
			this.a = (Grid)P_1;
			this.a.SizeChanged += OnFrameSizeChanged;
			break;
		case 4:
			this.A = (Image)P_1;
			break;
		case 5:
			this.A = (Rectangle)P_1;
			break;
		case 6:
			this.a = (Image)P_1;
			break;
		case 7:
			this.A = (StackPanel)P_1;
			break;
		case 8:
			this.A = (TextBlock)P_1;
			break;
		case 9:
			this.a = (StackPanel)P_1;
			break;
		case 10:
			this.a = (TextBlock)P_1;
			break;
		case 11:
			this.B = (TextBlock)P_1;
			break;
		case 12:
			this.A = (DockPanel)P_1;
			break;
		case 13:
			this.b = (TextBlock)P_1;
			break;
		case 14:
			this.C = (TextBlock)P_1;
			break;
		case 15:
			this.B = (StackPanel)P_1;
			this.B.SizeChanged += OnActionsSizeChanged;
			break;
		case 16:
			this.A = (Button)P_1;
			this.A.Click += OnCopyPicture;
			break;
		case 17:
			this.a = (Button)P_1;
			this.a.Click += OnCopyLink;
			break;
		case 18:
			this.B = (Button)P_1;
			this.B.Click += OnEdit;
			break;
		case 19:
			this.a = (Border)P_1;
			break;
		case 20:
			this.c = (TextBlock)P_1;
			break;
		case 21:
			this.D = (TextBlock)P_1;
			break;
		case 22:
			this.B = (Grid)P_1;
			break;
		case 23:
			this.B = (Border)P_1;
			break;
		case 24:
			this.b = (Border)P_1;
			break;
		case 25:
			this.C = (Border)P_1;
			break;
		case 26:
			this.b = (Button)P_1;
			this.b.Click += OnGetPremium;
			break;
		case 27:
			this.d = (TextBlock)P_1;
			break;
		case 28:
			this.E = (TextBlock)P_1;
			break;
		default:
			this.m_A = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}
}

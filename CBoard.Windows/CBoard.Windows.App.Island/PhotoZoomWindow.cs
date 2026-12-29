using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using a;
using b;

namespace CBoard.Windows.App.Island;

internal sealed class PhotoZoomWindow : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public PhotoZoomWindow A;

		public Window A;

		internal void A(object? _, EventArgs P_1)
		{
			nint handle = new WindowInteropHelper(this.A).Handle;
			global::b.f.A(handle, false, true);
			global::b.f.A(handle, new WindowInteropHelper(this.A).Handle);
		}

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.a();
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.Activate();
			this.A.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 250.0));
			this.A.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, PhotoZoomWindow.m_A));
			this.A.A.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-14.0, 0.0, 350.0, PhotoZoomWindow.m_A));
			this.A.A.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.96, 1.0, 350.0, PhotoZoomWindow.m_A));
			this.A.A.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.96, 1.0, 350.0, PhotoZoomWindow.m_A));
		}

		internal void A(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				P_1.Handled = true;
				this.A.A();
			}
		}

		internal void a(object? _, EventArgs P_1)
		{
			this.A.A();
		}

		internal void A(object? _, CancelEventArgs P_1)
		{
			this.A.m_A = true;
		}
	}

	private const double m_A = 900.0;

	private const double m_a = 24.0;

	private const double B = 24.0;

	private const double b = 66.0;

	private static readonly CubicBezierEase m_A = new CubicBezierEase(0.2, 0.8, 0.2, 1.0);

	private readonly Size m_A;

	private readonly double C;

	private bool m_A;

	internal Grid A;

	internal Border A;

	internal ScaleTransform A;

	internal TranslateTransform A;

	internal Button A;

	internal TextBlock A;

	internal TextBlock a;

	internal Image A;

	private bool m_a;

	public PhotoZoomWindow(Window island, ImageSource photo, string title, string meta, string label, double islandHeight)
	{
		PhotoZoomWindow A = this;
		InitializeComponent();
		base.Owner = island;
		base.Title = label;
		this.m_A = new Size(photo.Width, photo.Height);
		C = islandHeight;
		this.A.Source = photo;
		this.A.Text = title;
		this.a.Text = meta;
		AutomationProperties.SetName(this, label);
		AutomationProperties.SetName(this.A, label);
		AutomationProperties.SetName(this.A, global::a.A.Photo_ZoomClose);
		this.A.ToolTip = global::a.A.Photo_ZoomCloseTip;
		this.A.Cursor = global::b.J.Out;
		base.SourceInitialized += delegate
		{
			nint handle = new WindowInteropHelper(A).Handle;
			global::b.f.A(handle, false, true);
			global::b.f.A(handle, new WindowInteropHelper(island).Handle);
		};
		base.SizeChanged += delegate
		{
			A.a();
		};
		base.Loaded += delegate
		{
			A.Activate();
			A.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 250.0));
			A.A.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, PhotoZoomWindow.m_A));
			A.A.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-14.0, 0.0, 350.0, PhotoZoomWindow.m_A));
			A.A.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.96, 1.0, 350.0, PhotoZoomWindow.m_A));
			A.A.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.96, 1.0, 350.0, PhotoZoomWindow.m_A));
		};
		base.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				P_1.Handled = true;
				A.A();
			}
		};
		base.Deactivated += delegate
		{
			A.A();
		};
		base.Closing += delegate
		{
			A.m_A = true;
		};
	}

	internal static Size A(Size P_0, double P_1, Size P_2)
	{
		double num = Math.Min(2.0 * P_1, P_2.Height - 66.0 - 48.0);
		double num2 = Math.Min(900.0, P_2.Width - 24.0 - 48.0);
		double num3 = Math.Max(0.0, Math.Min(num2 / P_0.Width, num / P_0.Height));
		return new Size(P_0.Width * num3, P_0.Height * num3);
	}

	public void A()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Close();
		}
	}

	private void a()
	{
		Size size = A(this.m_A, C, new Size(base.ActualWidth, base.ActualHeight));
		this.A.Width = size.Width;
		this.A.Height = size.Height;
		this.A.Clip = new RectangleGeometry(new Rect(size), 14.0, 14.0);
	}

	private void OnBackdropClick(object sender, MouseButtonEventArgs e)
	{
		A();
	}

	private void OnCardClick(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void OnClose(object sender, RoutedEventArgs e)
	{
		A();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiR(), UriKind.Relative);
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
			this.A.MouseLeftButtonUp += OnBackdropClick;
			break;
		case 2:
			this.A = (Border)P_1;
			this.A.MouseLeftButtonUp += OnCardClick;
			break;
		case 3:
			this.A = (ScaleTransform)P_1;
			break;
		case 4:
			this.A = (TranslateTransform)P_1;
			break;
		case 5:
			this.A = (Button)P_1;
			this.A.Click += OnClose;
			break;
		case 6:
			this.A = (TextBlock)P_1;
			break;
		case 7:
			this.a = (TextBlock)P_1;
			break;
		case 8:
			this.A = (Image)P_1;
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
}

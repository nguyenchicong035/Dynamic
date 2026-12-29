using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Infrastructure;
using a;
using b;

namespace CBoard.Windows.App.Screenshot;

internal sealed class CaptureOverlayWindow : Window, IComponentConnector
{
	private enum DragMode
	{
		None,
		NewSelection,
		Move,
		Resize,
		Draw
	}

	private enum CaptureAction
	{
		Cancel,
		Copy,
		Save,
		Pin,
		Link,
		Send,
		SignIn
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<global::A.v, bool> A;

		public static Func<CaptureOverlayWindow, bool> A;

		internal bool A(global::A.v P_0)
		{
			return !P_0.Off;
		}

		internal bool A(CaptureOverlayWindow P_0)
		{
			return !P_0.m_b;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public BitmapSource A;

		public int A;

		internal BitmapSource A()
		{
			return global::A.T.A(this.A, this.A);
		}
	}

	private const double m_A = 8.0;

	private const double m_a = 7.0;

	private const double m_B = 8.0;

	private readonly global::A.Y m_A;

	private readonly global::A.V? m_A;

	private Action<Int32Rect?>? m_A;

	private readonly global::A.W m_A;

	private readonly List<global::A.s> m_A = new List<global::A.s>();

	private readonly System.Windows.Shapes.Rectangle[] m_A = new System.Windows.Shapes.Rectangle[8];

	private readonly ToggleButton[] m_A;

	private readonly DispatcherTimer m_A;

	private double m_b = 1.0;

	private double m_C = 1.0;

	private Rect m_A;

	private Rect m_a;

	private bool m_A;

	private bool m_a;

	private AnnotationKind? m_A;

	private DragMode m_A;

	private SelectionHandle m_A;

	private System.Windows.Point m_A;

	private Rect m_B;

	private bool m_B;

	private AnnotationKind m_A;

	private Task<BitmapSource>? m_A;

	private System.Windows.Media.Brush? m_A;

	private List<System.Windows.Point> m_A = new List<System.Windows.Point>();

	private System.Windows.Controls.TextBox? m_A;

	private bool m_b;

	private readonly BitmapSource? m_A;

	private Rect m_b;

	private readonly Action<BitmapSource>? m_A;

	private CaptureOverlayWindow[] m_A;

	private IReadOnlyList<global::A.v> m_A = Array.Empty<global::A.v>();

	internal Grid A;

	internal System.Windows.Controls.Image A;

	internal System.Windows.Controls.Image a;

	internal Path A;

	internal AnnotationLayer A;

	internal Canvas A;

	internal System.Windows.Shapes.Rectangle A;

	internal Border A;

	internal TextBlock A;

	internal Canvas a;

	internal Canvas B;

	internal Border a;

	internal ToggleButton A;

	internal ToggleButton a;

	internal ToggleButton B;

	internal ToggleButton b;

	internal ToggleButton C;

	internal ToggleButton c;

	internal ToggleButton D;

	internal ToggleButton d;

	internal System.Windows.Controls.RadioButton A;

	internal System.Windows.Controls.RadioButton a;

	internal System.Windows.Controls.RadioButton B;

	internal System.Windows.Controls.RadioButton b;

	internal System.Windows.Controls.RadioButton C;

	internal System.Windows.Controls.RadioButton c;

	internal System.Windows.Controls.RadioButton D;

	internal System.Windows.Controls.RadioButton d;

	internal System.Windows.Controls.RadioButton E;

	internal System.Windows.Controls.RadioButton e;

	internal System.Windows.Controls.Button A;

	internal System.Windows.Controls.Button a;

	internal System.Windows.Controls.Button B;

	internal System.Windows.Controls.Button b;

	internal ToggleButton E;

	internal System.Windows.Controls.Button C;

	internal System.Windows.Controls.Button c;

	internal RecipientPicker A;

	internal Border B;

	internal TextBlock a;

	internal Border b;

	internal TextBlock B;

	private bool m_C;

	private Rect Limit
	{
		get
		{
			if (this.m_A != null)
			{
				return this.m_b;
			}
			return this.m_A;
		}
	}

	private bool Leads => this.m_A[0] == this;

	public static CaptureOverlayWindow A(IReadOnlyList<global::A.Y> P_0, Func<global::A.Y, CaptureOverlayWindow> P_1)
	{
		CaptureOverlayWindow[] array = P_0.Select(P_1).ToArray();
		CaptureOverlayWindow[] array2 = array;
		foreach (CaptureOverlayWindow obj in array2)
		{
			obj.m_A = array;
			obj.Show();
		}
		return array[0];
	}

	private void A()
	{
		f();
		h();
		this.m_A = (this.m_a = false);
		this.m_A.Clear();
		e();
		G();
	}

	public CaptureOverlayWindow(global::A.Y snapshot, global::A.V? host, global::A.W preferences, Action<Int32Rect?>? pick = null, BitmapSource? picture = null, Action<BitmapSource>? edited = null)
	{
		this.m_A = pick;
		this.m_A = picture;
		this.m_A = edited;
		this.m_A = snapshot;
		this.m_A = host;
		this.m_A = preferences;
		this.m_A = new CaptureOverlayWindow[1] { this };
		InitializeComponent();
		DpiScale dpi = VisualTreeHelper.GetDpi(this);
		base.Left = (double)snapshot.Bounds.X / dpi.DpiScaleX;
		base.Top = (double)snapshot.Bounds.Y / dpi.DpiScaleY;
		base.Width = (double)snapshot.Bounds.Width / dpi.DpiScaleX;
		base.Height = (double)snapshot.Bounds.Height / dpi.DpiScaleY;
		this.A.Source = snapshot.Image;
		this.m_A = new ToggleButton[8] { this.A, this.a, this.B, this.b, this.C, this.c, this.D, this.d };
		this.m_A = new DispatcherTimer(TimeSpan.FromSeconds(2.5), DispatcherPriority.Normal, delegate
		{
			this.b.Visibility = Visibility.Collapsed;
		}, base.Dispatcher);
		this.m_A.Stop();
		this.b.Visibility = ((host == null || !host.CanShare) ? Visibility.Collapsed : Visibility.Visible);
		this.E.Visibility = ((host == null || (host.SignedIn && !host.A().Any((global::A.v P_0) => !P_0.Off))) ? Visibility.Collapsed : Visibility.Visible);
		this.A.SendRequested += delegate(IReadOnlyList<global::A.v> P_0)
		{
			this.m_A = P_0;
			A(CaptureAction.Send);
		};
		this.A.SignInRequested += delegate
		{
			A(CaptureAction.SignIn);
		};
		c();
		b();
		C();
		base.Loaded += OnLoaded;
		base.SizeChanged += delegate
		{
			B();
		};
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		nint handle = new WindowInteropHelper(this).Handle;
		Int32Rect bounds = this.m_A.Bounds;
		global::A.X.A(handle, global::A.X.A, bounds.X, bounds.Y, bounds.Width, bounds.Height, 64u);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		B();
		if (Leads)
		{
			Activate();
			Focus();
		}
		BitmapSource bitmapSource = this.m_A;
		if (bitmapSource != null)
		{
			A(bitmapSource);
		}
	}

	private void A(BitmapSource P_0)
	{
		System.Drawing.Point position = System.Windows.Forms.Cursor.Position;
		Rect rect = global::b.f.A(new System.Windows.Point(position.X, position.Y));
		Rect rect2 = new Rect((rect.X - (double)this.m_A.Bounds.X) / this.m_C, (rect.Y - (double)this.m_A.Bounds.Y) / this.m_C, rect.Width / this.m_C, rect.Height / this.m_C);
		this.m_b = (this.m_a = global::A.u.A(new System.Windows.Size((double)P_0.PixelWidth / this.m_b, (double)P_0.PixelHeight / this.m_b), rect2, 0.8));
		Canvas.SetLeft(this.a, this.m_b.Left);
		Canvas.SetTop(this.a, this.m_b.Top);
		this.a.Width = this.m_b.Width;
		this.a.Height = this.m_b.Height;
		this.a.Source = P_0;
		this.a.Visibility = Visibility.Visible;
		this.m_A = (this.m_a = true);
		G();
		a();
	}

	private void a()
	{
		bool enabled = Motion.Enabled;
		this.a.Opacity = 0.0;
		this.A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, Motion.Ms(enabled ? 180 : 150))
		{
			EasingFunction = Motion.EaseOut
		});
		this.a.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, Motion.Ms(enabled ? 220 : 150))
		{
			EasingFunction = Motion.EaseOut,
			BeginTime = TimeSpan.FromMilliseconds(enabled ? 60 : 0)
		});
		if (enabled)
		{
			ScaleTransform scaleTransform = new ScaleTransform(0.96, 0.96);
			this.a.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
			this.a.RenderTransform = scaleTransform;
			DoubleAnimation animation = Motion.FromTo(0.96, 1.0, 220.0, Motion.EaseOut, 60.0);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		}
	}

	private void B()
	{
		if (!(this.A.ActualWidth <= 0.0) && !(this.A.ActualHeight <= 0.0))
		{
			this.m_A = new Rect(0.0, 0.0, this.A.ActualWidth, this.A.ActualHeight);
			this.m_b = (double)this.m_A.Image.PixelWidth / this.m_A.Width;
			this.m_C = (double)this.m_A.Bounds.Width / this.m_A.Width;
			G();
		}
	}

	private void b()
	{
		this.a.Text = ((this.m_A == null) ? global::a.A.Shot_Hint : global::a.A.Rec_PickHint);
		A(this.A, global::a.A.Shot_Tool_Pen);
		A(this.a, global::a.A.Shot_Tool_Line);
		A(this.B, global::a.A.Shot_Tool_Arrow);
		A(this.b, global::a.A.Shot_Tool_Rectangle);
		A(this.C, global::a.A.Shot_Tool_Marker);
		A(this.c, global::a.A.Shot_Tool_Text);
		A(this.D, global::a.A.Shot_Tool_MosaicBox);
		A(this.d, global::a.A.Shot_Tool_MosaicBrush);
		A(this.d, global::a.A.Shot_Size_Thin);
		A(this.E, global::a.A.Shot_Size_Medium);
		A(this.e, global::a.A.Shot_Size_Thick);
		A(this.A, global::a.A.Shot_Undo);
		A(this.a, global::a.A.Shot_Pin);
		A(this.B, global::a.A.Shot_Save);
		A(this.b, global::a.A.Shot_Link);
		A(this.E, global::a.A.Shot_SendTip);
		A(this.C, global::a.A.Shot_Copy);
		A(this.c, global::a.A.Shot_Close);
		A(this.A, global::a.A.Shot_Color_Red);
		A(this.a, global::a.A.Shot_Color_Orange);
		A(this.B, global::a.A.Shot_Color_Yellow);
		A(this.b, global::a.A.Shot_Color_Green);
		A(this.C, global::a.A.Shot_Color_Blue);
		A(this.c, global::a.A.Shot_Color_Black);
		A(this.D, global::a.A.Shot_Color_White);
	}

	private static void A(FrameworkElement P_0, string P_1)
	{
		P_0.ToolTip = P_1;
		AutomationProperties.SetName(P_0, P_1);
	}

	private void C()
	{
		(new System.Windows.Controls.RadioButton[7] { this.A, this.a, this.B, this.b, this.C, this.c, this.D }.FirstOrDefault((System.Windows.Controls.RadioButton P_0) => ((SolidColorBrush)P_0.Background).Color == this.m_A.Color) ?? this.A).IsChecked = true;
		((this.m_A.Thickness <= 2.0) ? this.d : ((this.m_A.Thickness >= 8.0) ? this.e : this.E)).IsChecked = true;
	}

	private void c()
	{
		for (int i = 0; i < this.m_A.Length; i++)
		{
			this.m_A[i] = new System.Windows.Shapes.Rectangle
			{
				Width = 8.0,
				Height = 8.0,
				Fill = System.Windows.Media.Brushes.White,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(58, 111, 224)),
				StrokeThickness = 1.5,
				Visibility = Visibility.Collapsed
			};
			this.A.Children.Add(this.m_A[i]);
		}
	}

	private void OnSurfaceMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (this.A.IsOpen)
		{
			h();
			e.Handled = true;
			return;
		}
		F();
		System.Windows.Point position = e.GetPosition(this.a);
		if (this.m_a)
		{
			SelectionHandle selectionHandle = global::A.u.A(this.m_a, position, 7.0);
			if ((uint)selectionHandle > 1u)
			{
				A(DragMode.Resize, position, selectionHandle);
				return;
			}
			if (selectionHandle == SelectionHandle.Inside)
			{
				if (this.m_A == AnnotationKind.Text)
				{
					a(position);
					e.Handled = true;
					return;
				}
				AnnotationKind? annotationKind = this.m_A;
				if (annotationKind.HasValue)
				{
					AnnotationKind valueOrDefault = annotationKind.GetValueOrDefault();
					A(valueOrDefault, position);
				}
				else
				{
					A(DragMode.Move, position, SelectionHandle.Inside);
				}
				return;
			}
		}
		A(DragMode.NewSelection, position, SelectionHandle.None);
	}

	private void A(DragMode P_0, System.Windows.Point P_1, SelectionHandle P_2)
	{
		this.m_A = P_0;
		this.m_A = P_2;
		this.m_A = P_1;
		this.m_B = this.m_a;
		this.m_B = this.m_a;
		if (P_0 == DragMode.NewSelection)
		{
			this.m_a = false;
			foreach (CaptureOverlayWindow item in this.m_A.Where((CaptureOverlayWindow captureOverlayWindow) => captureOverlayWindow != this))
			{
				item.A();
			}
		}
		this.a.CaptureMouse();
	}

	private void A(AnnotationKind P_0, System.Windows.Point P_1)
	{
		this.m_A = DragMode.Draw;
		this.m_A = P_0;
		bool flag = (uint)(P_0 - 6) <= 1u;
		if (flag && this.m_A == null)
		{
			this.m_A = global::A.T.A(H().Result, (this.m_A == null) ? this.m_A : this.m_b);
		}
		this.m_A = global::A.u.A(P_1, this.m_a);
		int num = 1;
		List<System.Windows.Point> list = new List<System.Windows.Point>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = this.m_A;
		this.m_A = list;
		this.a.CaptureMouse();
		E();
	}

	private void OnSurfaceMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		System.Windows.Point position = e.GetPosition(this.a);
		switch (this.m_A)
		{
		case DragMode.None:
			A(position);
			break;
		case DragMode.NewSelection:
			this.m_a = global::A.u.A(this.m_A, position, Limit);
			this.m_A = true;
			G();
			break;
		case DragMode.Move:
			this.m_a = global::A.u.A(this.m_B, position - this.m_A, Limit);
			G();
			break;
		case DragMode.Resize:
			this.m_a = global::A.u.A(this.m_B, this.m_A, position, Limit);
			G();
			break;
		case DragMode.Draw:
			A(global::A.u.A(position, this.m_a), Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
			break;
		}
	}

	private void OnSurfaceMouseUp(object sender, MouseButtonEventArgs e)
	{
		DragMode dragMode = this.m_A;
		this.m_A = DragMode.None;
		this.a.ReleaseMouseCapture();
		switch (dragMode)
		{
		case DragMode.NewSelection:
		{
			Rect rect = global::A.u.A(this.m_A, e.GetPosition(this.a), Limit);
			if (rect.Width >= 8.0 && rect.Height >= 8.0)
			{
				this.m_a = rect;
				this.m_A = true;
				if (this.m_A != null)
				{
					J();
					break;
				}
				this.m_A.Clear();
				this.m_a = true;
			}
			else
			{
				this.m_a = this.m_B;
				this.m_A = this.m_B;
				this.m_a = this.m_B;
			}
			this.e();
			G();
			break;
		}
		case DragMode.Draw:
			D();
			break;
		}
		A(e.GetPosition(this.a));
	}

	private void OnSurfaceRightClick(object sender, MouseButtonEventArgs e)
	{
		if (this.m_A == DragMode.None)
		{
			F();
			if (this.m_A != null && this.m_a != this.m_b)
			{
				this.m_a = this.m_b;
				G();
			}
			else if (this.m_A && this.m_A == null)
			{
				this.m_A = false;
				this.m_a = false;
				this.m_A.Clear();
				this.e();
				G();
			}
			else
			{
				A(CaptureAction.Cancel);
			}
		}
	}

	private void A(System.Windows.Point P_0)
	{
		if (!this.m_a)
		{
			this.a.Cursor = System.Windows.Input.Cursors.Cross;
			return;
		}
		Canvas canvas = this.a;
		System.Windows.Input.Cursor cursor;
		switch (global::A.u.A(this.m_a, P_0, 7.0))
		{
		case SelectionHandle.TopLeft:
		case SelectionHandle.BottomRight:
			cursor = System.Windows.Input.Cursors.SizeNWSE;
			break;
		case SelectionHandle.TopRight:
		case SelectionHandle.BottomLeft:
			cursor = System.Windows.Input.Cursors.SizeNESW;
			break;
		case SelectionHandle.Top:
		case SelectionHandle.Bottom:
			cursor = System.Windows.Input.Cursors.SizeNS;
			break;
		case SelectionHandle.Right:
		case SelectionHandle.Left:
			cursor = System.Windows.Input.Cursors.SizeWE;
			break;
		case SelectionHandle.Inside:
		{
			AnnotationKind? annotationKind = this.m_A;
			cursor = ((!annotationKind.HasValue) ? System.Windows.Input.Cursors.SizeAll : ((this.m_A == AnnotationKind.Text) ? System.Windows.Input.Cursors.IBeam : System.Windows.Input.Cursors.Cross));
			break;
		}
		default:
			cursor = System.Windows.Input.Cursors.Cross;
			break;
		}
		canvas.Cursor = cursor;
	}

	private void A(System.Windows.Point P_0, bool P_1)
	{
		AnnotationKind annotationKind = this.m_A;
		bool flag = ((annotationKind == AnnotationKind.Pen || annotationKind == AnnotationKind.Marker || annotationKind == AnnotationKind.MosaicBrush) ? true : false);
		if (flag && !P_1)
		{
			List<System.Windows.Point> list = this.m_A;
			if ((P_0 - list[list.Count - 1]).Length >= 1.5)
			{
				this.m_A.Add(P_0);
			}
		}
		else
		{
			System.Windows.Point point = (P_1 ? A(this.m_A, this.m_A, P_0) : P_0);
			int num = 2;
			List<System.Windows.Point> list2 = new List<System.Windows.Point>(num);
			CollectionsMarshal.SetCount(list2, num);
			Span<System.Windows.Point> span = CollectionsMarshal.AsSpan(list2);
			span[0] = this.m_A;
			span[1] = point;
			this.m_A = list2;
		}
		E();
	}

	private static System.Windows.Point A(AnnotationKind P_0, System.Windows.Point P_1, System.Windows.Point P_2)
	{
		Vector vector = P_2 - P_1;
		if ((P_0 == AnnotationKind.Rectangle || P_0 == AnnotationKind.MosaicBox) ? true : false)
		{
			double num = Math.Max(Math.Abs(vector.X), Math.Abs(vector.Y));
			return new System.Windows.Point(P_1.X + ((vector.X < 0.0) ? (0.0 - num) : num), P_1.Y + ((vector.Y < 0.0) ? (0.0 - num) : num));
		}
		double num2 = Math.PI / 4.0;
		double num3 = Math.Round(Math.Atan2(vector.Y, vector.X) / num2) * num2;
		double length = vector.Length;
		return new System.Windows.Point(P_1.X + Math.Cos(num3) * length, P_1.Y + Math.Sin(num3) * length);
	}

	private void D()
	{
		global::A.s s = d();
		this.m_A = new List<System.Windows.Point>();
		if ((object)s != null)
		{
			if (!s.Freehand)
			{
				IReadOnlyList<System.Windows.Point> points = s.Points;
				if (!((points[points.Count - 1] - s.Points[0]).Length >= 3.0))
				{
					goto IL_0060;
				}
			}
			this.m_A.Add(s);
		}
		goto IL_0060;
		IL_0060:
		e();
	}

	private global::A.s? d()
	{
		if (this.m_A == DragMode.Draw || this.m_A.Count > 0)
		{
			AnnotationKind kind = this.m_A;
			System.Windows.Media.Color color = this.m_A.Color;
			double thickness = this.m_A.Thickness;
			IReadOnlyList<System.Windows.Point> points = this.m_A;
			AnnotationKind annotationKind = this.m_A;
			bool flag = (uint)(annotationKind - 6) <= 1u;
			return new global::A.s(kind, color, thickness, points, null, flag ? this.m_A : null);
		}
		return null;
	}

	private void E()
	{
		this.A.A((this.m_A == DragMode.Draw) ? d() : null);
	}

	private void e()
	{
		this.A.A(this.m_A);
		E();
	}

	private void a(System.Windows.Point P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(this.m_A.Color);
		System.Windows.Controls.TextBox textBox = new System.Windows.Controls.TextBox
		{
			FontFamily = new System.Windows.Media.FontFamily(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ep()),
			FontSize = global::A.t.A(this.m_A.Thickness),
			Foreground = solidColorBrush,
			CaretBrush = solidColorBrush,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(51, 128, 128, 128)),
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(153, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(0.0),
			AcceptsReturn = true,
			MinWidth = 48.0,
			MaxWidth = Math.Max(48.0, this.m_a.Right - P_0.X),
			TextWrapping = TextWrapping.Wrap,
			Cursor = System.Windows.Input.Cursors.IBeam
		};
		Canvas.SetLeft(textBox, P_0.X - 1.0);
		Canvas.SetTop(textBox, P_0.Y - 1.0);
		textBox.PreviewKeyDown += OnTextKeyDown;
		textBox.LostKeyboardFocus += delegate
		{
			F();
		};
		this.m_A = textBox;
		this.B.Children.Add(textBox);
		textBox.Focus();
	}

	private void OnTextKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			f();
		}
		else if (e.Key == Key.Return && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
		{
			e.Handled = true;
			F();
		}
	}

	private void F()
	{
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox != null)
		{
			this.m_A = null;
			this.B.Children.Remove(textBox);
			string text = textBox.Text.TrimEnd();
			if (text.Length > 0)
			{
				System.Windows.Point item = new System.Windows.Point(Canvas.GetLeft(textBox) + 1.0, Canvas.GetTop(textBox) + 1.0);
				this.m_A.Add(new global::A.s(AnnotationKind.Text, this.m_A.Color, this.m_A.Thickness, new global::A.f<System.Windows.Point>(item), text));
				e();
			}
			Focus();
		}
	}

	private void f()
	{
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox != null)
		{
			this.m_A = null;
			this.B.Children.Remove(textBox);
			Focus();
		}
	}

	private void G()
	{
		if (this.m_A.IsEmpty || this.m_A.Width <= 0.0)
		{
			return;
		}
		RectangleGeometry rectangleGeometry = new RectangleGeometry(this.m_A);
		this.A.Data = (this.m_A ? ((Geometry)new CombinedGeometry(GeometryCombineMode.Exclude, rectangleGeometry, new RectangleGeometry(this.m_a))) : ((Geometry)rectangleGeometry));
		this.B.Visibility = ((this.m_A || !Leads) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Clip = (this.m_A ? new RectangleGeometry(this.m_a) : null);
		this.A.Visibility = ((!this.m_A) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((!this.m_A) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((!this.m_a) ? Visibility.Collapsed : Visibility.Visible);
		System.Windows.Shapes.Rectangle[] array = this.m_A;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Visibility = ((!this.m_a) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (this.m_A)
		{
			Canvas.SetLeft(this.A, this.m_a.Left);
			Canvas.SetTop(this.A, this.m_a.Top);
			this.A.Width = this.m_a.Width;
			this.A.Height = this.m_a.Height;
			BitmapSource bitmapSource = this.m_A;
			Int32Rect int32Rect = ((bitmapSource != null) ? global::A.u.A(this.m_a, this.m_b, bitmapSource.PixelWidth, bitmapSource.PixelHeight) : global::A.u.A(this.m_a, this.m_b, this.m_A.Image.PixelWidth, this.m_A.Image.PixelHeight));
			TextBlock textBlock = this.A;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(int32Rect.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET());
			defaultInterpolatedStringHandler.AppendFormatted(int32Rect.Height);
			textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			this.A.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
			System.Windows.Size desiredSize = this.A.DesiredSize;
			bool flag = this.m_a.Top - desiredSize.Height - 4.0 >= 0.0;
			Canvas.SetLeft(this.A, this.m_a.Left);
			Canvas.SetTop(this.A, flag ? (this.m_a.Top - desiredSize.Height - 4.0) : (this.m_a.Top + 4.0));
			if (this.m_a)
			{
				g();
				this.a.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
				System.Windows.Point point = global::A.u.A(this.m_a, this.a.DesiredSize, this.m_A.Size, 8.0);
				Canvas.SetLeft(this.a, point.X);
				Canvas.SetTop(this.a, point.Y);
			}
		}
	}

	private void g()
	{
		Rect rect = this.m_a;
		System.Windows.Point[] array = new System.Windows.Point[8]
		{
			rect.TopLeft,
			new System.Windows.Point(rect.Left + rect.Width / 2.0, rect.Top),
			rect.TopRight,
			new System.Windows.Point(rect.Right, rect.Top + rect.Height / 2.0),
			rect.BottomRight,
			new System.Windows.Point(rect.Left + rect.Width / 2.0, rect.Bottom),
			rect.BottomLeft,
			new System.Windows.Point(rect.Left, rect.Top + rect.Height / 2.0)
		};
		for (int i = 0; i < this.m_A.Length; i++)
		{
			Canvas.SetLeft(this.m_A[i], array[i].X - 4.0);
			Canvas.SetTop(this.m_A[i], array[i].Y - 4.0);
		}
	}

	private void A(string P_0)
	{
		this.B.Text = P_0;
		this.b.Visibility = Visibility.Visible;
		this.m_A.Stop();
		this.m_A.Start();
	}

	private void OnToolClick(object sender, RoutedEventArgs e)
	{
		F();
		ToggleButton toggleButton = (ToggleButton)sender;
		AnnotationKind annotationKind = Enum.Parse<AnnotationKind>((string)toggleButton.Tag);
		this.m_A = ((this.m_A == annotationKind) ? ((AnnotationKind?)null) : new AnnotationKind?(annotationKind));
		AnnotationKind? annotationKind2 = this.m_A;
		bool flag;
		if (annotationKind2.HasValue)
		{
			AnnotationKind valueOrDefault = annotationKind2.GetValueOrDefault();
			if ((uint)(valueOrDefault - 6) <= 1u)
			{
				flag = true;
				goto IL_0078;
			}
		}
		flag = false;
		goto IL_0078;
		IL_0078:
		if (flag)
		{
			H();
		}
		ToggleButton[] array = this.m_A;
		foreach (ToggleButton toggleButton2 in array)
		{
			annotationKind2 = this.m_A;
			toggleButton2.IsChecked = annotationKind2.HasValue && toggleButton2 == toggleButton;
		}
	}

	private Task<BitmapSource> H()
	{
		if (this.m_A == null)
		{
			BitmapSource bitmapSource = this.m_A;
			double num2;
			BitmapSource A;
			if (bitmapSource == null)
			{
				BitmapSource image = this.m_A.Image;
				double num = this.m_b;
				num2 = num;
				A = image;
			}
			else
			{
				BitmapSource image = bitmapSource;
				double num = (double)bitmapSource.PixelWidth / this.m_b.Width;
				num2 = num;
				A = image;
			}
			int A2 = global::A.T.A(num2);
			this.m_A = (A.IsFrozen ? Task.Run(() => global::A.T.A(A, A2)) : Task.FromResult(global::A.T.A(A, A2)));
		}
		return this.m_A;
	}

	private void OnColorChecked(object sender, RoutedEventArgs e)
	{
		System.Windows.Media.Color color = ((SolidColorBrush)((System.Windows.Controls.RadioButton)sender).Background).Color;
		this.m_A.Color = color;
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox != null)
		{
			System.Windows.Media.Brush foreground = (textBox.CaretBrush = new SolidColorBrush(color));
			textBox.Foreground = foreground;
		}
	}

	private void OnSizeChecked(object sender, RoutedEventArgs e)
	{
		this.m_A.Thickness = double.Parse((string)((System.Windows.Controls.RadioButton)sender).Tag, CultureInfo.InvariantCulture);
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox != null)
		{
			textBox.FontSize = global::A.t.A(this.m_A.Thickness);
		}
	}

	private void OnUndo(object sender, RoutedEventArgs e)
	{
		i();
	}

	private void OnCopy(object sender, RoutedEventArgs e)
	{
		A(CaptureAction.Copy);
	}

	private void OnSave(object sender, RoutedEventArgs e)
	{
		A(CaptureAction.Save);
	}

	private void OnPin(object sender, RoutedEventArgs e)
	{
		A(CaptureAction.Pin);
	}

	private void OnLink(object sender, RoutedEventArgs e)
	{
		A(CaptureAction.Link);
	}

	private void OnSendChecked(object sender, RoutedEventArgs e)
	{
		global::A.V v = this.m_A;
		if (v == null || !this.m_a)
		{
			this.E.IsChecked = false;
			return;
		}
		F();
		this.A.A(v.A, !v.SignedIn);
		I();
	}

	private void OnSendUnchecked(object sender, RoutedEventArgs e)
	{
		if (this.A.IsOpen)
		{
			this.A.A();
			Focus();
		}
	}

	private void h()
	{
		this.E.IsChecked = false;
	}

	private void I()
	{
		if (this.A.IsOpen)
		{
			this.A.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
			System.Windows.Size desiredSize = this.A.DesiredSize;
			Rect rect = new Rect(Canvas.GetLeft(this.a), Canvas.GetTop(this.a), this.a.DesiredSize.Width, this.a.DesiredSize.Height);
			double num = rect.Bottom + 6.0;
			double num2 = rect.Top - 6.0 - desiredSize.Height;
			double value = ((num + desiredSize.Height + 8.0 <= this.m_A.Height) ? num : ((num2 >= 8.0) ? num2 : ((this.m_A.Height - rect.Bottom > rect.Top) ? num : num2)));
			Canvas.SetLeft(this.A, Math.Clamp(rect.Right - desiredSize.Width, 8.0, Math.Max(8.0, this.m_A.Width - desiredSize.Width - 8.0)));
			Canvas.SetTop(this.A, Math.Clamp(value, 8.0, Math.Max(8.0, this.m_A.Height - desiredSize.Height - 8.0)));
		}
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		A(CaptureAction.Cancel);
	}

	private void i()
	{
		f();
		if (this.m_A.Count > 0)
		{
			this.m_A.RemoveAt(this.m_A.Count - 1);
			e();
		}
	}

	private void OnPreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (this.m_A != null)
		{
			return;
		}
		if (this.A.IsOpen)
		{
			if (e.Key == Key.Escape)
			{
				this.A.a();
				if (!this.A.IsOpen)
				{
					h();
				}
				e.Handled = true;
			}
			else if (e.Key == Key.Return)
			{
				this.A.B();
				e.Handled = true;
			}
			return;
		}
		bool flag = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
		switch (e.Key)
		{
		default:
			return;
		case Key.Escape:
			A(CaptureAction.Cancel);
			break;
		case Key.Return:
			if (this.m_a)
			{
				A(CaptureAction.Copy);
				break;
			}
			return;
		case Key.C:
			if (flag)
			{
				A(CaptureAction.Copy);
				break;
			}
			return;
		case Key.S:
			if (flag)
			{
				A(CaptureAction.Save);
				break;
			}
			return;
		case Key.Z:
			if (flag)
			{
				i();
				break;
			}
			return;
		}
		e.Handled = true;
	}

	private void A(CaptureAction P_0)
	{
		if (this.m_b)
		{
			return;
		}
		F();
		if (P_0 == CaptureAction.Cancel)
		{
			K();
		}
		else
		{
			if (!this.m_a)
			{
				return;
			}
			BitmapSource bitmapSource = this.m_A;
			BitmapSource bitmapSource2 = ((bitmapSource != null) ? global::A.U.A(bitmapSource, this.m_b, this.m_a, this.m_A) : global::A.U.A(this.m_A.Image, this.m_a, this.m_b, this.m_A));
			bool flag = this.m_A.A(bitmapSource2);
			switch (P_0)
			{
			case CaptureAction.Copy:
				if (flag)
				{
					a(bitmapSource2);
				}
				else
				{
					A(global::a.A.Shot_CopyFailed);
				}
				break;
			case CaptureAction.SignIn:
				if (flag)
				{
					a(bitmapSource2);
					this.m_A.a();
				}
				else
				{
					A(global::a.A.Shot_CopyFailed);
				}
				break;
			case CaptureAction.Save:
				switch (this.m_A.A(bitmapSource2, this))
				{
				case SaveOutcome.Saved:
					a(bitmapSource2);
					break;
				case SaveOutcome.Failed:
					A(global::a.A.Shot_SaveFailed);
					break;
				}
				break;
			case CaptureAction.Pin:
			{
				Int32Rect int32Rect = j();
				DpiScale dpi = VisualTreeHelper.GetDpi(this);
				System.Windows.Size value = ((this.m_A == null) ? new System.Windows.Size((double)int32Rect.Width / dpi.DpiScaleX, (double)int32Rect.Height / dpi.DpiScaleY) : this.m_a.Size);
				this.m_A.A(bitmapSource2, new System.Windows.Point((double)int32Rect.X / dpi.DpiScaleX, (double)int32Rect.Y / dpi.DpiScaleY), value);
				a(bitmapSource2);
				break;
			}
			case CaptureAction.Link:
				this.m_A.a(bitmapSource2);
				a(bitmapSource2);
				break;
			case CaptureAction.Send:
				this.m_A.A(bitmapSource2, this.m_A);
				a(bitmapSource2);
				break;
			}
		}
	}

	private void a(BitmapSource P_0)
	{
		K();
		this.m_A?.Invoke(P_0);
	}

	private void J()
	{
		Action<Int32Rect?>? action = this.m_A;
		this.m_A = null;
		action?.Invoke(j());
		K();
	}

	private Int32Rect j()
	{
		Int32Rect bounds = this.m_A.Bounds;
		Int32Rect int32Rect = global::A.u.A(this.m_a, this.m_C, bounds.Width, bounds.Height);
		return new Int32Rect(bounds.X + int32Rect.X, bounds.Y + int32Rect.Y, int32Rect.Width, int32Rect.Height);
	}

	protected override void OnClosed(EventArgs e)
	{
		this.m_b = true;
		base.OnClosed(e);
		Action<Int32Rect?>? action = this.m_A;
		this.m_A = null;
		action?.Invoke(null);
		foreach (CaptureOverlayWindow item in this.m_A.Where((CaptureOverlayWindow P_0) => !P_0.m_b))
		{
			item.K();
		}
	}

	private void K()
	{
		this.m_b = true;
		this.m_A.Stop();
		Close();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_C)
		{
			this.m_C = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Et(), UriKind.Relative);
			System.Windows.Application.LoadComponent(this, resourceLocator);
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
			((CaptureOverlayWindow)P_1).PreviewKeyDown += OnPreviewKeyDown;
			break;
		case 2:
			this.A = (Grid)P_1;
			break;
		case 3:
			this.A = (System.Windows.Controls.Image)P_1;
			break;
		case 4:
			this.a = (System.Windows.Controls.Image)P_1;
			break;
		case 5:
			this.A = (Path)P_1;
			break;
		case 6:
			this.A = (AnnotationLayer)P_1;
			break;
		case 7:
			this.A = (Canvas)P_1;
			break;
		case 8:
			this.A = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 9:
			this.A = (Border)P_1;
			break;
		case 10:
			this.A = (TextBlock)P_1;
			break;
		case 11:
			this.a = (Canvas)P_1;
			this.a.MouseLeftButtonDown += OnSurfaceMouseDown;
			this.a.MouseMove += OnSurfaceMouseMove;
			this.a.MouseLeftButtonUp += OnSurfaceMouseUp;
			this.a.MouseRightButtonDown += OnSurfaceRightClick;
			break;
		case 12:
			this.B = (Canvas)P_1;
			break;
		case 13:
			this.a = (Border)P_1;
			break;
		case 14:
			this.A = (ToggleButton)P_1;
			this.A.Click += OnToolClick;
			break;
		case 15:
			this.a = (ToggleButton)P_1;
			this.a.Click += OnToolClick;
			break;
		case 16:
			this.B = (ToggleButton)P_1;
			this.B.Click += OnToolClick;
			break;
		case 17:
			this.b = (ToggleButton)P_1;
			this.b.Click += OnToolClick;
			break;
		case 18:
			this.C = (ToggleButton)P_1;
			this.C.Click += OnToolClick;
			break;
		case 19:
			this.c = (ToggleButton)P_1;
			this.c.Click += OnToolClick;
			break;
		case 20:
			this.D = (ToggleButton)P_1;
			this.D.Click += OnToolClick;
			break;
		case 21:
			this.d = (ToggleButton)P_1;
			this.d.Click += OnToolClick;
			break;
		case 22:
			this.A = (System.Windows.Controls.RadioButton)P_1;
			this.A.Checked += OnColorChecked;
			break;
		case 23:
			this.a = (System.Windows.Controls.RadioButton)P_1;
			this.a.Checked += OnColorChecked;
			break;
		case 24:
			this.B = (System.Windows.Controls.RadioButton)P_1;
			this.B.Checked += OnColorChecked;
			break;
		case 25:
			this.b = (System.Windows.Controls.RadioButton)P_1;
			this.b.Checked += OnColorChecked;
			break;
		case 26:
			this.C = (System.Windows.Controls.RadioButton)P_1;
			this.C.Checked += OnColorChecked;
			break;
		case 27:
			this.c = (System.Windows.Controls.RadioButton)P_1;
			this.c.Checked += OnColorChecked;
			break;
		case 28:
			this.D = (System.Windows.Controls.RadioButton)P_1;
			this.D.Checked += OnColorChecked;
			break;
		case 29:
			this.d = (System.Windows.Controls.RadioButton)P_1;
			this.d.Checked += OnSizeChecked;
			break;
		case 30:
			this.E = (System.Windows.Controls.RadioButton)P_1;
			this.E.Checked += OnSizeChecked;
			break;
		case 31:
			this.e = (System.Windows.Controls.RadioButton)P_1;
			this.e.Checked += OnSizeChecked;
			break;
		case 32:
			this.A = (System.Windows.Controls.Button)P_1;
			this.A.Click += OnUndo;
			break;
		case 33:
			this.a = (System.Windows.Controls.Button)P_1;
			this.a.Click += OnPin;
			break;
		case 34:
			this.B = (System.Windows.Controls.Button)P_1;
			this.B.Click += OnSave;
			break;
		case 35:
			this.b = (System.Windows.Controls.Button)P_1;
			this.b.Click += OnLink;
			break;
		case 36:
			this.E = (ToggleButton)P_1;
			this.E.Checked += OnSendChecked;
			this.E.Unchecked += OnSendUnchecked;
			break;
		case 37:
			this.C = (System.Windows.Controls.Button)P_1;
			this.C.Click += OnCopy;
			break;
		case 38:
			this.c = (System.Windows.Controls.Button)P_1;
			this.c.Click += OnCloseClick;
			break;
		case 39:
			this.A = (RecipientPicker)P_1;
			break;
		case 40:
			this.B = (Border)P_1;
			break;
		case 41:
			this.a = (TextBlock)P_1;
			break;
		case 42:
			this.b = (Border)P_1;
			break;
		case 43:
			this.B = (TextBlock)P_1;
			break;
		default:
			this.m_C = true;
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
		this.b.Visibility = Visibility.Collapsed;
	}

	[CompilerGenerated]
	private void A(IReadOnlyList<global::A.v> P_0)
	{
		this.m_A = P_0;
		A(CaptureAction.Send);
	}

	[CompilerGenerated]
	private void k()
	{
		A(CaptureAction.SignIn);
	}

	[CompilerGenerated]
	private void A(object P_0, SizeChangedEventArgs P_1)
	{
		B();
	}

	[CompilerGenerated]
	private bool A(System.Windows.Controls.RadioButton P_0)
	{
		return ((SolidColorBrush)P_0.Background).Color == this.m_A.Color;
	}

	[CompilerGenerated]
	private bool A(CaptureOverlayWindow P_0)
	{
		return P_0 != this;
	}

	[CompilerGenerated]
	private void A(object P_0, KeyboardFocusChangedEventArgs P_1)
	{
		F();
	}
}

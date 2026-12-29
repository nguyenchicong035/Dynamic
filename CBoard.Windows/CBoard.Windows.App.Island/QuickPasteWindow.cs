using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Clipboard;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class QuickPasteWindow : Window, IComponentConnector, IStyleConnector
{
	private enum Phase
	{
		Hidden,
		Pop,
		Grow,
		Open,
		Shrink,
		Vanish
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<global::C.x, global::b.j> A;

		internal global::b.j A(global::C.x P_0)
		{
			return new global::b.j(P_0, IslandWindow.d(P_0.Text ?? string.Empty));
		}
	}

	private const double m_A = 300.0;

	private const double m_a = 16.0;

	private const double m_B = 12.0;

	private const double m_b = 24.0;

	private const double m_C = 6.0;

	private const double m_c = 0.16;

	private const double D = 0.34;

	private const double d = 0.18;

	private const double E = 0.14;

	private const uint m_A = 27u;

	private readonly Stopwatch m_A = Stopwatch.StartNew();

	private global::A.w? m_A;

	private Phase m_A;

	private TimeSpan m_A;

	private bool m_A;

	private double e;

	private global::B.P? m_A;

	private global::b.j? m_A;

	private System.Windows.Point m_A;

	private System.Windows.Point m_a;

	private bool m_a;

	private bool m_B;

	[CompilerGenerated]
	private Action<global::C.x>? m_A;

	internal Canvas A;

	internal Border A;

	internal Grid A;

	internal ScrollViewer A;

	internal ItemsControl A;

	internal TextBlock A;

	private bool m_b;

	public bool IsOpen
	{
		get
		{
			Phase phase = this.m_A;
			if ((uint)(phase - 1) <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	public event Action<global::C.x>? Picked
	{
		[CompilerGenerated]
		add
		{
			Action<global::C.x> action = this.m_A;
			Action<global::C.x> action2;
			do
			{
				action2 = action;
				Action<global::C.x> value2 = (Action<global::C.x>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<global::C.x> action = this.m_A;
			Action<global::C.x> action2;
			do
			{
				action2 = action;
				Action<global::C.x> value2 = (Action<global::C.x>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public QuickPasteWindow()
	{
		InitializeComponent();
		Canvas.SetLeft(this.A, 24.0);
		Canvas.SetTop(this.A, 24.0);
		base.SourceInitialized += delegate
		{
			global::b.f.A(new WindowInteropHelper(this).Handle, false, false);
		};
	}

	public void A(IReadOnlyList<global::C.x> P_0, System.Windows.Point P_1)
	{
		B();
		this.A.ItemsSource = P_0.Select((global::C.x x) => new global::b.j(x, IslandWindow.d(x.Text ?? string.Empty))).ToList();
		this.A.Visibility = ((P_0.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((P_0.Count > 0) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Text = global::a.A.QuickPaste_Empty;
		this.A.ScrollToTop();
		nint num = global::b.f.A(this);
		CompositionTarget compositionTarget = PresentationSource.FromVisual(this)?.CompositionTarget;
		double num2 = ((compositionTarget != null) ? Math.Max(0.5, compositionTarget.TransformToDevice.M11) : 1.0);
		this.A.Height = double.NaN;
		this.A.Measure(new System.Windows.Size(300.0, double.PositiveInfinity));
		e = Math.Ceiling(this.A.DesiredSize.Height);
		this.A.Height = e;
		base.Width = 348.0;
		base.Height = e + 48.0;
		Rectangle workingArea = Screen.FromPoint(new System.Drawing.Point((int)P_1.X, (int)P_1.Y)).WorkingArea;
		System.Windows.Point point = new System.Windows.Point(P_1.X / num2, P_1.Y / num2);
		this.m_a = point.X + 6.0 + 300.0 <= (double)workingArea.Right / num2;
		this.m_B = point.Y + 6.0 + e <= (double)workingArea.Bottom / num2;
		System.Windows.Point point2 = new System.Windows.Point(this.m_a ? 18.0 : 330.0, this.m_B ? 18.0 : (24.0 + e + 6.0));
		base.Left = point.X - point2.X;
		base.Top = Math.Max((double)workingArea.Top / num2 - 24.0, Math.Min(point.Y - point2.Y, (double)workingArea.Bottom / num2 - base.Height + 24.0));
		this.m_a = new System.Windows.Point(point.X - base.Left, point.Y - base.Top);
		global::b.f.B(num, false);
		A(Phase.Pop);
		A(0.0);
		Show();
		C();
		if (this.m_A == null)
		{
			this.m_A = b();
		}
		this.m_A.A(new global::A.z(0u, 27u));
	}

	public bool A()
	{
		if (!base.IsVisible || !global::b.f.A(out System.Windows.Point point))
		{
			return false;
		}
		System.Windows.Point point2 = this.A.PointToScreen(new System.Windows.Point(0.0, 0.0));
		System.Windows.Point point3 = this.A.PointToScreen(new System.Windows.Point(this.A.ActualWidth, this.A.ActualHeight));
		return new Rect(point2, point3).Contains(point);
	}

	public void a()
	{
		if (IsOpen)
		{
			this.m_A?.A();
			global::b.f.B(global::b.f.A(this), true);
			A(Phase.Shrink);
			C();
		}
	}

	public void B()
	{
		this.m_A?.A();
		if (this.m_A != Phase.Hidden)
		{
			this.m_A = Phase.Hidden;
			c();
			Hide();
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		c();
		this.m_A?.Dispose();
		base.OnClosed(e);
	}

	private global::A.w b()
	{
		global::A.w w = new global::A.w();
		w.Pressed += a;
		return w;
	}

	private void OnRowClick(object sender, MouseButtonEventArgs e)
	{
		this.m_A = null;
		if (IsOpen && sender is FrameworkElement { Tag: global::b.j tag })
		{
			a();
			this.m_A?.Invoke(tag.Entry);
		}
	}

	private void OnRowDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::b.j tag })
		{
			this.m_A = tag;
			this.m_A = e.GetPosition(this);
		}
	}

	private void OnRowMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		Vector vector = e.GetPosition(this) - this.m_A;
		if (Math.Abs(vector.X) >= SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) >= SystemParameters.MinimumVerticalDragDistance)
		{
			A(sender, e);
		}
	}

	private void OnRowLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		A(sender, e);
	}

	private void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
	{
		global::b.j j = this.m_A;
		if ((object)j == null || !IsOpen || P_1.LeftButton != MouseButtonState.Pressed)
		{
			this.m_A = null;
			return;
		}
		this.m_A = null;
		global::C.x x = j.Entry.A();
		x.Kind = ClipboardKind.Text;
		System.Windows.DataObject dataObject = global::c.B.A(x, TimeProvider.System);
		if (dataObject == null)
		{
			return;
		}
		B();
		DependencyObject dependencyObject = (DependencyObject)P_0;
		if (this.m_A == null)
		{
			this.m_A = new global::B.P();
		}
		this.m_A.A(global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ais()), j.Preview);
		System.Windows.GiveFeedbackEventHandler handler = delegate(object obj, System.Windows.GiveFeedbackEventArgs e)
		{
			this.m_A.A(e);
		};
		DragDrop.AddGiveFeedbackHandler(dependencyObject, handler);
		try
		{
			DragDrop.DoDragDrop(dependencyObject, dataObject, System.Windows.DragDropEffects.Copy);
		}
		catch (COMException)
		{
		}
		finally
		{
			DragDrop.RemoveGiveFeedbackHandler(dependencyObject, handler);
			this.m_A.A();
		}
	}

	private void A(Phase P_0)
	{
		this.m_A = P_0;
		this.m_A = this.m_A.Elapsed;
	}

	private void C()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			CompositionTarget.Rendering += OnFrame;
		}
	}

	private void c()
	{
		if (this.m_A)
		{
			this.m_A = false;
			CompositionTarget.Rendering -= OnFrame;
		}
	}

	private void OnFrame(object? sender, EventArgs e)
	{
		double totalSeconds = (this.m_A.Elapsed - this.m_A).TotalSeconds;
		switch (this.m_A)
		{
		case Phase.Pop:
		{
			double num6 = Math.Min(1.0, totalSeconds / 0.16);
			A(12.0 * B(num6));
			if (num6 >= 1.0)
			{
				A(Phase.Grow);
			}
			break;
		}
		case Phase.Grow:
		{
			double num2 = Math.Min(1.0, totalSeconds / 0.34);
			double num3 = a(num2 / 0.85) + 0.035 * Math.Sin(Math.PI * Math.Clamp((num2 - 0.55) / 0.45, 0.0, 1.0));
			A(num3, a((num2 - 0.12) / 0.88), a(num2));
			this.A.Opacity = a((num2 - 0.45) / 0.55);
			if (num2 >= 1.0)
			{
				A(1.0, 1.0, 1.0);
				this.A.Opacity = 1.0;
				A(Phase.Open);
				c();
			}
			break;
		}
		case Phase.Shrink:
		{
			double num4 = Math.Min(1.0, totalSeconds / 0.18);
			double num5 = 1.0 - a(num4);
			A(num5, num5, num5);
			this.A.Opacity = 1.0 - a(num4 / 0.5);
			if (num4 >= 1.0)
			{
				A(Phase.Vanish);
			}
			break;
		}
		case Phase.Vanish:
		{
			double num = Math.Min(1.0, totalSeconds / 0.14);
			A(12.0 * (1.0 - a(num)));
			if (num >= 1.0)
			{
				B();
			}
			break;
		}
		default:
			c();
			break;
		}
	}

	private void A(double P_0)
	{
		P_0 = Math.Max(0.0, P_0);
		A(new Rect(this.m_a.X - P_0, this.m_a.Y - P_0, 2.0 * P_0, 2.0 * P_0), P_0);
		this.A.Opacity = 0.0;
	}

	private void A(double P_0, double P_1, double P_2)
	{
		double num = a(24.0, 300.0, P_0);
		double num2 = a(24.0, e, P_1);
		double num3 = (this.m_a ? a(this.m_a.X - 12.0, 24.0, P_0) : a(this.m_a.X + 12.0, 324.0, P_0));
		double num4 = (this.m_B ? a(this.m_a.Y - 12.0, 24.0, P_1) : a(this.m_a.Y + 12.0, 24.0 + e, P_1));
		Rect rect = new Rect(this.m_a ? num3 : (num3 - num), this.m_B ? num4 : (num4 - num2), Math.Max(0.0, num), Math.Max(0.0, num2));
		A(rect, a(12.0, 16.0, P_2));
	}

	private void A(Rect P_0, double P_1)
	{
		P_1 = Math.Min(P_1, Math.Min(P_0.Width, P_0.Height) / 2.0);
		this.A.Width = P_0.Width;
		this.A.Height = P_0.Height;
		this.A.CornerRadius = new CornerRadius(P_1);
		Canvas.SetLeft(this.A, P_0.X);
		Canvas.SetTop(this.A, P_0.Y);
		this.A.Clip = new RectangleGeometry(new Rect(P_0.X - 24.0, P_0.Y - 24.0, P_0.Width, P_0.Height), P_1, P_1);
	}

	private static double a(double P_0, double P_1, double P_2)
	{
		return P_0 + (P_1 - P_0) * P_2;
	}

	private static double a(double P_0)
	{
		P_0 = Math.Clamp(P_0, 0.0, 1.0);
		return P_0 * P_0 * (3.0 - 2.0 * P_0);
	}

	private static double B(double P_0)
	{
		P_0 = Math.Clamp(P_0, 0.0, 1.0);
		double num = P_0 - 1.0;
		return 1.0 + 3.2 * num * num * num + 2.2 * num * num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_b)
		{
			this.m_b = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiT(), UriKind.Relative);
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
			this.A = (Canvas)P_1;
			break;
		case 2:
			this.A = (Border)P_1;
			break;
		case 3:
			this.A = (Grid)P_1;
			break;
		case 4:
			this.A = (ScrollViewer)P_1;
			break;
		case 5:
			this.A = (ItemsControl)P_1;
			break;
		case 7:
			this.A = (TextBlock)P_1;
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
		if (P_0 == 6)
		{
			((Border)P_1).MouseLeftButtonDown += OnRowDown;
			((Border)P_1).MouseMove += OnRowMove;
			((Border)P_1).MouseLeave += OnRowLeave;
			((Border)P_1).MouseLeftButtonUp += OnRowClick;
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
		global::b.f.A(new WindowInteropHelper(this).Handle, false, false);
	}

	[CompilerGenerated]
	private void A(object P_0, System.Windows.GiveFeedbackEventArgs P_1)
	{
		this.m_A.A(P_1);
	}
}

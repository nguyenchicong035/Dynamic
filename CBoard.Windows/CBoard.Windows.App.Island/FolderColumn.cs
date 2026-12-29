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
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.App.Infrastructure;
using a;

namespace CBoard.Windows.App.Island;

internal sealed class FolderColumn : UserControl, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public global::B.S A;

		public FolderColumn A;

		public string A;

		public (string Label, string Text, double Fraction, bool Full) A;

		internal global::B.s A(global::B.r P_0)
		{
			return new global::B.s(P_0, P_0.Id == this.A.Selected, (P_0.Id == this.A.m_A) ? FolderRowMode.Editing : ((P_0.Id == this.A.m_a) ? FolderRowMode.Confirm : FolderRowMode.Normal));
		}

		internal void A()
		{
			FolderColumn.A(this.A.b(this.A));
		}

		internal void a()
		{
			this.A.A.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(this.A.A.ActualWidth * Math.Clamp(this.A.Fraction, 0.0, 1.0), 500.0, Motion.EaseOut));
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public UIElement A;

		internal void A()
		{
			this.A.Focus();
			(this.A as TextBox)?.SelectAll();
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		internal bool A(global::B.s P_0)
		{
			return P_0.Entry.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public FolderColumn A;

		public string A;

		internal void A()
		{
			FrameworkElement frameworkElement = this.A.b(this.A);
			if (frameworkElement != null && VisualTreeHelper.GetChildrenCount(frameworkElement) > 0 && VisualTreeHelper.GetChild(frameworkElement, 0) is Grid { Children: { Count: >=1 } children } && children[0] is Border border)
			{
				border.Focus();
			}
		}
	}

	private static readonly Brush m_A = A(Color.FromRgb(226, 176, 74));

	private global::B.S? m_A;

	private bool m_A;

	private bool m_a;

	private string? m_A;

	private string? m_a;

	private string? m_B;

	[CompilerGenerated]
	private Action<string?>? m_A;

	[CompilerGenerated]
	private Action<string>? m_a;

	[CompilerGenerated]
	private Action<string, string>? m_A;

	[CompilerGenerated]
	private Action<string>? m_B;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action? m_a;

	[CompilerGenerated]
	private Action<string?, DragEventArgs>? m_A;

	[CompilerGenerated]
	private Action<string?, DragEventArgs>? m_a;

	internal Button A;

	internal Run A;

	internal Run a;

	internal StackPanel A;

	internal TextBlock A;

	internal TextBlock a;

	internal Grid A;

	internal Border A;

	internal Border a;

	internal Path A;

	internal TextBlock B;

	internal TextBlock b;

	internal Border B;

	internal Button a;

	internal Run B;

	internal Run b;

	internal Button B;

	internal Border b;

	internal Button b;

	internal TextBox A;

	internal ItemsControl A;

	private bool m_B;

	public bool Typing
	{
		get
		{
			if (Keyboard.FocusedElement is TextBox descendant)
			{
				return IsAncestorOf(descendant);
			}
			return false;
		}
	}

	private bool Busy
	{
		get
		{
			if (!this.m_A && !this.m_a && this.m_A == null)
			{
				return this.m_a != null;
			}
			return true;
		}
	}

	public event Action<string?>? Picked
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, action3);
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
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? CreateRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, string>? RenameRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string, string> action = this.m_A;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string> action = this.m_A;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? DeleteRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_B;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_B;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? PremiumRequested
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

	public event Action? KeyboardWanted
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

	public event Action<string?, DragEventArgs>? FolderDragOver
	{
		[CompilerGenerated]
		add
		{
			Action<string, DragEventArgs> action = this.m_A;
			Action<string, DragEventArgs> action2;
			do
			{
				action2 = action;
				Action<string, DragEventArgs> value2 = (Action<string, DragEventArgs>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, DragEventArgs> action = this.m_A;
			Action<string, DragEventArgs> action2;
			do
			{
				action2 = action;
				Action<string, DragEventArgs> value2 = (Action<string, DragEventArgs>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string?, DragEventArgs>? FolderDrop
	{
		[CompilerGenerated]
		add
		{
			Action<string, DragEventArgs> action = this.m_a;
			Action<string, DragEventArgs> action2;
			do
			{
				action2 = action;
				Action<string, DragEventArgs> value2 = (Action<string, DragEventArgs>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, DragEventArgs> action = this.m_a;
			Action<string, DragEventArgs> action2;
			do
			{
				action2 = action;
				Action<string, DragEventArgs> value2 = (Action<string, DragEventArgs>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public FolderColumn()
	{
		InitializeComponent();
		this.a.AllowDrop = true;
		this.a.DragEnter += delegate(object P_0, DragEventArgs P_1)
		{
			A(null, this.a, P_1);
		};
		this.a.DragOver += delegate(object P_0, DragEventArgs P_1)
		{
			A(null, this.a, P_1);
		};
		this.a.DragLeave += delegate(object P_0, DragEventArgs P_1)
		{
			A(this.a, P_1);
		};
		this.a.Drop += delegate(object P_0, DragEventArgs P_1)
		{
			a(null, this.a, P_1);
		};
	}

	public void A(global::B.S P_0)
	{
		this.m_A = P_0;
		b();
	}

	public void A()
	{
		if (Busy)
		{
			this.m_A = (this.m_a = false);
			this.m_A = (this.m_a = null);
			b();
		}
	}

	public bool a()
	{
		if (!Busy)
		{
			return false;
		}
		A();
		return true;
	}

	public void B()
	{
		this.m_A = false;
		this.m_a = true;
		b();
		A(this.B);
	}

	private void b()
	{
		global::B.S A = this.m_A;
		if ((object)A == null)
		{
			return;
		}
		this.A.Text = global::a.A.Bm_Folders;
		this.a.Text = A.Cap ?? string.Empty;
		FolderColumn.A(this.a, A.CapFull, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		this.A.ToolTip = ((A.Upsell != null && A.FullTip != null) ? A.FullTip : global::a.A.Bm_NewFolder);
		AutomationProperties.SetName(this.A, global::a.A.Bm_NewFolder);
		this.A.Data = A.AllGlyph;
		this.b.Text = A.AllLabel;
		AutomationProperties.SetName(this.a, A.AllLabel);
		this.a.Tag = A.AllSelected;
		this.b.FontWeight = (A.AllSelected ? FontWeights.Bold : FontWeights.Normal);
		this.B.Text = A.AllCount;
		this.B.FontWeight = (A.AllCountFull ? FontWeights.Bold : FontWeights.Normal);
		FolderColumn.A(this.B, A.AllCountFull, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		bool flag = this.m_a && A.Upsell != null;
		this.B.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		string upsell = A.Upsell;
		if (upsell != null)
		{
			int num = upsell.IndexOf(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU(), StringComparison.Ordinal);
			this.B.Text = ((num < 0) ? upsell : upsell.Substring(0, num + 1));
			this.b.Text = ((num < 0) ? string.Empty : upsell.Substring(num + 2));
		}
		this.B.Content = global::a.A.Bm_GetPremium;
		this.a.ToolTip = global::a.A.Bm_Close;
		AutomationProperties.SetName(this.a, global::a.A.Bm_Close);
		this.b.Visibility = ((!this.m_A) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Tag = global::a.A.Bm_FolderName;
		AutomationProperties.SetName(this.A, global::a.A.Bm_FolderName);
		this.b.ToolTip = global::a.A.Bm_Create;
		AutomationProperties.SetName(this.b, global::a.A.Bm_Create);
		this.A.ItemsSource = A.Folders.Select((global::B.r P_0) => new global::B.s(P_0, P_0.Id == A.Selected, (P_0.Id == this.m_A) ? FolderRowMode.Editing : ((P_0.Id == this.m_a) ? FolderRowMode.Confirm : FolderRowMode.Normal))).ToList();
		string A2 = this.m_B;
		if (A2 != null)
		{
			this.m_B = null;
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				FolderColumn.A(b(A2));
			});
		}
		this.A.Visibility = ((!A.Meter.HasValue) ? Visibility.Collapsed : Visibility.Visible);
		(string, string, double, bool)? meter = A.Meter;
		if (meter.HasValue)
		{
			(string Label, string Text, double Fraction, bool Full) A3 = meter.GetValueOrDefault();
			this.a.Text = A3.Label;
			this.A.Text = A3.Text;
			FolderColumn.A(this.A, A3.Full, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			if (A3.Full)
			{
				this.A.Background = FolderColumn.m_A;
			}
			else
			{
				this.A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			}
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				this.A.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(this.A.ActualWidth * Math.Clamp(A3.Fraction, 0.0, 1.0), 500.0, Motion.EaseOut));
			});
		}
	}

	private void OnAllClick(object sender, MouseButtonEventArgs e)
	{
		A((string?)null);
	}

	private void OnAllKey(object sender, KeyEventArgs e)
	{
		Key key = e.Key;
		if ((key == Key.Return || key == Key.Space) ? true : false)
		{
			e.Handled = true;
			A((string?)null);
		}
	}

	private void A(string? P_0)
	{
		this.m_A = (this.m_a = null);
		this.m_A?.Invoke(P_0);
	}

	private void OnFolderClick(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.s tag } && !A(e.OriginalSource as DependencyObject, (DependencyObject)sender))
		{
			A(tag.Entry.Id);
		}
	}

	private void OnFolderKey(object sender, KeyEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.s tag } && e.OriginalSource == sender)
		{
			switch (e.Key)
			{
			default:
				return;
			case Key.Return:
			case Key.Space:
				A(tag.Entry.Id);
				break;
			case Key.F2:
				a(tag.Entry.Id);
				break;
			case Key.Delete:
				B(tag.Entry.Id);
				break;
			}
			e.Handled = true;
		}
	}

	private void OnNewFolder(object sender, RoutedEventArgs e)
	{
		this.m_a?.Invoke();
		this.m_A = (this.m_a = null);
		if (this.m_A?.Upsell != null)
		{
			B();
			return;
		}
		this.m_a = false;
		this.m_A = true;
		this.A.Text = string.Empty;
		b();
		A(this.b);
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Func<bool>)(() => this.A.Focus()));
	}

	private void OnNewKey(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			e.Handled = true;
			C();
		}
		else if (e.Key == Key.Escape)
		{
			e.Handled = true;
			this.m_A = false;
			b();
		}
	}

	private void OnNewCommit(object sender, RoutedEventArgs e)
	{
		C();
	}

	private void C()
	{
		string text = this.A.Text.Trim();
		this.m_A = false;
		b();
		if (text.Length > 0)
		{
			this.m_a?.Invoke(text);
		}
	}

	private void OnUpsellClose(object sender, RoutedEventArgs e)
	{
		this.m_a = false;
		b();
	}

	private void OnGetPremium(object sender, RoutedEventArgs e)
	{
		this.m_a = false;
		b();
		this.m_A?.Invoke();
	}

	private void OnRename(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.s tag })
		{
			a(tag.Entry.Id);
		}
	}

	private void a(string P_0)
	{
		this.m_a?.Invoke();
		this.m_A = (this.m_a = false);
		this.m_a = null;
		this.m_A = (this.m_B = P_0);
		b();
	}

	private void OnInputShown(object sender, DependencyPropertyChangedEventArgs e)
	{
		UIElement A = sender as UIElement;
		if (A != null && A.IsVisible)
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)delegate
			{
				A.Focus();
				(A as TextBox)?.SelectAll();
			});
		}
	}

	private void OnRenameKey(object sender, KeyEventArgs e)
	{
		if (sender is TextBox { Tag: global::B.s tag } textBox)
		{
			if (e.Key == Key.Return)
			{
				e.Handled = true;
				A(tag, textBox.Text);
			}
			else if (e.Key == Key.Escape)
			{
				e.Handled = true;
				this.m_A = null;
				b();
				C(tag.Entry.Id);
			}
		}
	}

	private void OnRenameCommit(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.s tag } frameworkElement)
		{
			TextBox textBox = (frameworkElement.Parent as DockPanel)?.Children.OfType<TextBox>().FirstOrDefault();
			if (textBox != null)
			{
				A(tag, textBox.Text);
			}
		}
	}

	private void A(global::B.s P_0, string P_1)
	{
		this.m_A = null;
		b();
		P_1 = P_1.Trim();
		if (P_1.Length > 0 && P_1 != P_0.Entry.Name)
		{
			this.m_A?.Invoke(P_0.Entry.Id, P_1);
		}
		C(P_0.Entry.Id);
	}

	private void OnAskDelete(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.s tag })
		{
			B(tag.Entry.Id);
		}
	}

	private void B(string P_0)
	{
		this.m_a?.Invoke();
		this.m_A = (this.m_a = false);
		this.m_A = null;
		this.m_a = (this.m_B = P_0);
		b();
	}

	private void OnCancelDelete(object sender, RoutedEventArgs e)
	{
		string text = this.m_a;
		this.m_a = null;
		b();
		if (text != null)
		{
			C(text);
		}
	}

	private void OnConfirmDelete(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.s tag })
		{
			this.m_a = null;
			b();
			this.m_B?.Invoke(tag.Entry.Id);
		}
	}

	private void OnFolderDragOver(object sender, DragEventArgs e)
	{
		if (sender is Border { Tag: global::B.s tag } border)
		{
			A(tag.Entry.Id, border, e);
		}
	}

	private void OnFolderDragLeave(object sender, DragEventArgs e)
	{
		A(sender as Border, e);
	}

	private void OnFolderDrop(object sender, DragEventArgs e)
	{
		if (sender is Border { Tag: global::B.s tag } border)
		{
			a(tag.Entry.Id, border, e);
		}
	}

	private void A(string? id, Border P_1, DragEventArgs P_2)
	{
		P_2.Effects = DragDropEffects.None;
		this.m_A?.Invoke(id, P_2);
		P_2.Handled = true;
		A(P_1, P_2.Effects != DragDropEffects.None);
	}

	private void A(Border? row, DragEventArgs P_1)
	{
		A(row, false);
		P_1.Handled = true;
	}

	private void a(string? id, Border P_1, DragEventArgs P_2)
	{
		A(P_1, false);
		P_2.Handled = true;
		this.m_a?.Invoke(id, P_2);
	}

	private static void A(Border? P_0, bool P_1)
	{
		if (P_0 != null && P_0.Child is Grid { Children: { Count: >=1 } children } && children[0] is Border border)
		{
			border.Opacity = (P_1 ? 1 : 0);
		}
		else if (P_0 != null && P_1)
		{
			P_0.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}
		else
		{
			P_0?.ClearValue(Border.BackgroundProperty);
		}
	}

	private FrameworkElement? b(string P_0)
	{
		if (this.A.ItemsSource is IEnumerable<global::B.s> source)
		{
			global::B.s s = source.FirstOrDefault((global::B.s s2) => s2.Entry.Id == P_0);
			if ((object)s != null)
			{
				return this.A.ItemContainerGenerator.ContainerFromItem(s) as FrameworkElement;
			}
		}
		return null;
	}

	private void C(string P_0)
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)delegate
		{
			FrameworkElement frameworkElement = b(P_0);
			if (frameworkElement != null && VisualTreeHelper.GetChildrenCount(frameworkElement) > 0 && VisualTreeHelper.GetChild(frameworkElement, 0) is Grid { Children: { Count: >=1 } children } && children[0] is Border border)
			{
				border.Focus();
			}
		});
	}

	private static void A(FrameworkElement? P_0)
	{
		if (P_0 != null)
		{
			TranslateTransform translateTransform = new TranslateTransform(0.0, -8.0);
			ScaleTransform scaleTransform = new ScaleTransform(0.97, 0.97);
			P_0.RenderTransformOrigin = new Point(0.5, 0.5);
			P_0.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)scaleTransform,
					(Transform)translateTransform
				}
			};
			P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 450.0, Motion.RowIn));
			translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-8.0, 0.0, 450.0, Motion.RowIn));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.97, 1.0, 450.0, Motion.RowIn));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.97, 1.0, 450.0, Motion.RowIn));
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

	private static void A(FrameworkContentElement P_0, bool P_1, string P_2)
	{
		if (P_1)
		{
			P_0.SetValue(TextElement.ForegroundProperty, FolderColumn.m_A);
		}
		else
		{
			P_0.SetResourceReference(TextElement.ForegroundProperty, P_2);
		}
	}

	private static void A(TextBlock P_0, bool P_1, string P_2)
	{
		if (P_1)
		{
			P_0.Foreground = FolderColumn.m_A;
		}
		else
		{
			P_0.SetResourceReference(TextBlock.ForegroundProperty, P_2);
		}
	}

	private static Brush A(Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_B)
		{
			this.m_B = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFy(), UriKind.Relative);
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
			this.A = (Button)P_1;
			this.A.Click += OnNewFolder;
			break;
		case 2:
			this.A = (Run)P_1;
			break;
		case 3:
			this.a = (Run)P_1;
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
			this.A = (Grid)P_1;
			break;
		case 8:
			this.A = (Border)P_1;
			break;
		case 9:
			this.a = (Border)P_1;
			this.a.MouseLeftButtonUp += OnAllClick;
			this.a.KeyDown += OnAllKey;
			break;
		case 10:
			this.A = (Path)P_1;
			break;
		case 11:
			this.B = (TextBlock)P_1;
			break;
		case 12:
			this.b = (TextBlock)P_1;
			break;
		case 13:
			this.B = (Border)P_1;
			break;
		case 14:
			this.a = (Button)P_1;
			this.a.Click += OnUpsellClose;
			break;
		case 15:
			this.B = (Run)P_1;
			break;
		case 16:
			this.b = (Run)P_1;
			break;
		case 17:
			this.B = (Button)P_1;
			this.B.Click += OnGetPremium;
			break;
		case 18:
			this.b = (Border)P_1;
			break;
		case 19:
			this.b = (Button)P_1;
			this.b.Click += OnNewCommit;
			break;
		case 20:
			this.A = (TextBox)P_1;
			this.A.KeyDown += OnNewKey;
			break;
		case 21:
			this.A = (ItemsControl)P_1;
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void a(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 22:
			((Border)P_1).MouseLeftButtonUp += OnFolderClick;
			((Border)P_1).KeyDown += OnFolderKey;
			((Border)P_1).DragEnter += OnFolderDragOver;
			((Border)P_1).DragOver += OnFolderDragOver;
			((Border)P_1).DragLeave += OnFolderDragLeave;
			((Border)P_1).Drop += OnFolderDrop;
			break;
		case 23:
			((Button)P_1).Click += OnRename;
			break;
		case 24:
			((Button)P_1).Click += OnAskDelete;
			break;
		case 25:
			((Button)P_1).Click += OnRenameCommit;
			break;
		case 26:
			((TextBox)P_1).KeyDown += OnRenameKey;
			((TextBox)P_1).IsVisibleChanged += OnInputShown;
			break;
		case 27:
			((Button)P_1).Click += OnCancelDelete;
			break;
		case 28:
			((Button)P_1).Click += OnConfirmDelete;
			((Button)P_1).IsVisibleChanged += OnInputShown;
			break;
		}
	}

	void IStyleConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		this.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(object P_0, DragEventArgs P_1)
	{
		A(null, this.a, P_1);
	}

	[CompilerGenerated]
	private void a(object P_0, DragEventArgs P_1)
	{
		A(null, this.a, P_1);
	}

	[CompilerGenerated]
	private void B(object P_0, DragEventArgs P_1)
	{
		A(this.a, P_1);
	}

	[CompilerGenerated]
	private void b(object P_0, DragEventArgs P_1)
	{
		a(null, this.a, P_1);
	}

	[CompilerGenerated]
	private bool c()
	{
		return this.A.Focus();
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Infrastructure;
using a;

namespace CBoard.Windows.App.Screenshot;

internal sealed class RecipientPicker : UserControl, IComponentConnector, IStyleConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<PickerRow, bool> A;

		public static Func<PickerRow, bool> a;

		public static Func<PickerRow, global::A.v> A;

		public static Func<PickerRow, bool> B;

		public static Func<PickerRow, bool> b;

		public static Func<PickerRow, bool> C;

		internal bool A(PickerRow P_0)
		{
			return P_0.To.Pc;
		}

		internal bool a(PickerRow P_0)
		{
			return P_0.Checked;
		}

		internal global::A.v B(PickerRow P_0)
		{
			return P_0.To;
		}

		internal bool b(PickerRow P_0)
		{
			return P_0.To.Pc;
		}

		internal bool C(PickerRow P_0)
		{
			return P_0.To.Active;
		}

		internal bool c(PickerRow P_0)
		{
			return P_0.Checked;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public string A;

		internal bool A(PickerRow P_0)
		{
			if (P_0.To.Phone)
			{
				return P_0.Folded.Contains(this.A, StringComparison.Ordinal);
			}
			return false;
		}

		internal bool a(PickerRow P_0)
		{
			if (P_0.To.Pc)
			{
				return P_0.Folded.Contains(this.A, StringComparison.Ordinal);
			}
			return false;
		}

		internal bool B(PickerRow P_0)
		{
			if (!P_0.To.Pc && !P_0.To.Phone)
			{
				return P_0.Folded.Contains(this.A, StringComparison.Ordinal);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		internal bool A(PickerRow P_0)
		{
			return P_0.Key == this.A;
		}
	}

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(5L);

	private readonly HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal);

	private readonly DispatcherTimer m_A = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(1L)
	};

	private Func<IReadOnlyList<global::A.v>>? m_A;

	private bool m_A;

	private IReadOnlyList<PickerRow> m_A = Array.Empty<PickerRow>();

	private List<object> m_A = new List<object>();

	private DateTime m_A;

	[CompilerGenerated]
	private Action<IReadOnlyList<global::A.v>>? m_A;

	[CompilerGenerated]
	private Action? m_A;

	internal TextBlock A;

	internal TextBox A;

	internal Button A;

	internal Button a;

	internal TextBlock a;

	internal ItemsControl A;

	internal StackPanel A;

	internal TextBlock B;

	internal TextBlock b;

	private bool m_a;

	public bool IsOpen => base.Visibility == Visibility.Visible;

	public event Action<IReadOnlyList<global::A.v>>? SendRequested
	{
		[CompilerGenerated]
		add
		{
			Action<IReadOnlyList<global::A.v>> action = this.m_A;
			Action<IReadOnlyList<global::A.v>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyList<global::A.v>> value2 = (Action<IReadOnlyList<global::A.v>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IReadOnlyList<global::A.v>> action = this.m_A;
			Action<IReadOnlyList<global::A.v>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyList<global::A.v>> value2 = (Action<IReadOnlyList<global::A.v>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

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

	public RecipientPicker()
	{
		InitializeComponent();
		this.A.Text = global::a.A.Shot_Search;
		this.b.Text = global::a.A.Shot_NoMatchHint;
		AutomationProperties.SetName(this.A, global::a.A.Shot_Search);
		this.m_A.Tick += delegate
		{
			c();
		};
		base.Unloaded += delegate
		{
			this.m_A.Stop();
		};
	}

	public void A(Func<IReadOnlyList<global::A.v>> P_0, bool P_1 = false)
	{
		this.m_A = P_0;
		this.m_A = P_1;
		this.m_A = DateTime.UtcNow + RecipientPicker.m_A;
		C();
		if (!this.m_A.Any((PickerRow pickerRow) => pickerRow.To.Pc))
		{
			this.m_A.Start();
		}
		base.Visibility = Visibility.Visible;
		D();
		base.Opacity = 0.0;
		TranslateTransform translateTransform = new TranslateTransform();
		ScaleTransform scaleTransform = new ScaleTransform(1.0, 1.0, base.Width / 2.0, 0.0);
		base.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)scaleTransform,
				(Transform)translateTransform
			}
		};
		BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, Motion.Enabled ? 160 : 120, Motion.EaseOut));
		if (Motion.Enabled)
		{
			translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-4.0, 0.0, 160.0, Motion.EaseOut));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.98, 1.0, 160.0, Motion.EaseOut));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.98, 1.0, 160.0, Motion.EaseOut));
		}
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Func<bool>)(() => this.A.Focus()));
	}

	public void A()
	{
		this.m_A.Stop();
		base.Visibility = Visibility.Collapsed;
	}

	public bool a()
	{
		if (!IsOpen)
		{
			return false;
		}
		if (this.A.Text.Length > 0)
		{
			this.A.Clear();
		}
		else
		{
			A();
		}
		return true;
	}

	public void B()
	{
		IReadOnlyList<global::A.v> readOnlyList = b();
		if (readOnlyList.Count > 0)
		{
			this.m_A?.Invoke(readOnlyList);
		}
	}

	internal static string A(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		for (int i = 0; i < P_0.Length; i++)
		{
			char c = P_0[i];
			bool flag = ((c == 'Đ' || c == 'đ') ? true : false);
			char c2 = (flag ? 'd' : (char.IsSurrogate(c) ? c : c.ToString().Normalize(NormalizationForm.FormD)[0]));
			stringBuilder.Append(char.ToLower(c2, CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	private IReadOnlyList<global::A.v> b()
	{
		return (from P_0 in this.m_A
			where P_0.Checked
			select P_0.To).ToList();
	}

	private void C()
	{
		this.m_A = (this.m_A?.Invoke() ?? Array.Empty<global::A.v>()).Select(delegate(global::A.v P_0)
		{
			PickerRow pickerRow = new PickerRow(P_0, A);
			pickerRow.A(this.m_A.Contains(pickerRow.Key));
			return pickerRow;
		}).ToList();
	}

	private void A(PickerRow P_0)
	{
		if (P_0.Checked)
		{
			this.m_A.Add(P_0.Key);
		}
		else
		{
			this.m_A.Remove(P_0.Key);
		}
		d();
	}

	private void c()
	{
		if (DateTime.UtcNow >= this.m_A)
		{
			this.m_A.Stop();
		}
		C();
		if (this.m_A.Any((PickerRow P_0) => P_0.To.Pc))
		{
			this.m_A.Stop();
		}
		D();
	}

	private void D()
	{
		string A = RecipientPicker.A(this.A.Text.Trim());
		this.A.Visibility = ((this.A.Text.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((this.A.Text.Length > 0) ? Visibility.Collapsed : Visibility.Visible);
		List<PickerRow> list = this.m_A.Where((PickerRow P_0) => P_0.To.Phone && P_0.Folded.Contains(A, StringComparison.Ordinal)).ToList();
		List<PickerRow> list2 = this.m_A.Where((PickerRow P_0) => P_0.To.Pc && P_0.Folded.Contains(A, StringComparison.Ordinal)).ToList();
		List<PickerRow> list3 = (from P_0 in this.m_A
			where !P_0.To.Pc && !P_0.To.Phone && P_0.Folded.Contains(A, StringComparison.Ordinal)
			orderby P_0.To.Active descending
			select P_0).ToList();
		bool flag = this.m_A.IsEnabled && A.Length == 0;
		List<object> list4 = new List<object>();
		if (list.Count > 0)
		{
			list4.Add(new PickerHeader(global::a.A.Capture_GroupYou, string.Empty));
			list4.AddRange(list);
		}
		if (list2.Count > 0 || flag)
		{
			list4.Add(new PickerHeader(global::a.A.Shot_GroupLan, list2.Count.ToString(CultureInfo.CurrentCulture)));
			list4.AddRange(list2);
			if (list2.Count == 0)
			{
				list4.Add(new PickerNote(global::a.A.Shot_LookingForPcs));
			}
		}
		if (list3.Count > 0)
		{
			list4.Add(new PickerHeader(global::a.A.Shot_GroupFriends, list3.Count.ToString(CultureInfo.CurrentCulture)));
			list4.AddRange(list3);
		}
		if (this.m_A && A.Length == 0)
		{
			list4.Add(new PickerSignIn(global::a.A.Shot_SignInText, global::a.A.Shot_SignIn));
		}
		foreach (PickerRow item in list.Concat(list2).Concat(list3))
		{
			item.A(A);
		}
		this.m_A = list4;
		this.A.ItemsSource = list4;
		this.A.Visibility = ((list4.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Text = global::a.A.A(global::a.A.Shot_NoMatch, this.A.Text.Trim());
		d();
	}

	private void d()
	{
		int num = this.m_A.Count((string P_0) => this.m_A.Any((PickerRow pickerRow) => pickerRow.Key == P_0));
		int num2 = this.m_A.OfType<PickerRow>().Count((PickerRow P_0) => P_0.Checked);
		this.a.Text = ((num == 0) ? global::a.A.Shot_PickHint : ((num > num2) ? global::a.A.A(global::a.A.Shot_SelectedHidden, num, num - num2) : global::a.A.A(global::a.A.Shot_Selected, num)));
		this.a.Content = ((num > 0) ? global::a.A.A(global::a.A.Shot_SendCount, num) : global::a.A.Shot_SendButton);
		this.a.IsEnabled = num > 0;
		AutomationProperties.SetName(this.a, (num == 1) ? global::a.A.Shot_SendToRecipientsOne : global::a.A.A(global::a.A.Shot_SendToRecipients, num));
	}

	private void OnListKeyDown(object sender, KeyEventArgs e)
	{
		bool flag;
		switch (e.Key)
		{
		case Key.End:
		case Key.Home:
		case Key.Up:
		case Key.Down:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag && (e.OriginalSource as FrameworkElement)?.DataContext is PickerRow item)
		{
			List<PickerRow> list = this.m_A.OfType<PickerRow>().ToList();
			int num = list.IndexOf(item);
			int index = e.Key switch
			{
				Key.Home => 0, 
				Key.End => list.Count - 1, 
				Key.Up => Math.Max(0, num - 1), 
				_ => Math.Min(list.Count - 1, num + 1), 
			};
			e.Handled = true;
			A(this.m_A.IndexOf(list[index]));
		}
	}

	private void A(int P_0)
	{
		DependencyObject dependencyObject = this.A.ItemContainerGenerator.ContainerFromIndex(P_0);
		if (dependencyObject == null)
		{
			A<VirtualizingStackPanel>(this.A)?.BringIndexIntoViewPublic(P_0);
			this.A.UpdateLayout();
			dependencyObject = this.A.ItemContainerGenerator.ContainerFromIndex(P_0);
		}
		if (dependencyObject != null)
		{
			CheckBox checkBox = A<CheckBox>(dependencyObject);
			if (checkBox != null)
			{
				checkBox.Focus();
				checkBox.BringIntoView();
			}
		}
	}

	private static T? A<T>(DependencyObject P_0) where T : DependencyObject
	{
		int num = 0;
		while (num < VisualTreeHelper.GetChildrenCount(P_0))
		{
			DependencyObject child = VisualTreeHelper.GetChild(P_0, num);
			T val = child as T;
			if (val == null)
			{
				T val2 = A<T>(child);
				if (val2 == null || (val = val2) == null)
				{
					num++;
					continue;
				}
			}
			return val;
		}
		return null;
	}

	private void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		D();
	}

	private void OnClearSearch(object sender, RoutedEventArgs e)
	{
		this.A.Clear();
		this.A.Focus();
	}

	private void OnRowsTextInput(object sender, TextCompositionEventArgs e)
	{
		if (e.Text.Length != 0 && !char.IsControl(e.Text[0]) && !(e.Text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA()))
		{
			e.Handled = true;
			this.A.Focus();
			this.A.Text += e.Text;
			this.A.CaretIndex = this.A.Text.Length;
		}
	}

	private void OnSend(object sender, RoutedEventArgs e)
	{
		B();
	}

	private void OnSignIn(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ec(), UriKind.Relative);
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
		case 2:
			this.A = (TextBlock)P_1;
			break;
		case 3:
			this.A = (TextBox)P_1;
			this.A.TextChanged += OnSearchChanged;
			break;
		case 4:
			this.A = (Button)P_1;
			this.A.Click += OnClearSearch;
			break;
		case 5:
			this.a = (Button)P_1;
			this.a.Click += OnSend;
			break;
		case 6:
			this.a = (TextBlock)P_1;
			break;
		case 7:
			this.A = (ItemsControl)P_1;
			this.A.PreviewKeyDown += OnListKeyDown;
			this.A.PreviewTextInput += OnRowsTextInput;
			break;
		case 8:
			this.A = (StackPanel)P_1;
			break;
		case 9:
			this.B = (TextBlock)P_1;
			break;
		case 10:
			this.b = (TextBlock)P_1;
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void a(int P_0, object P_1)
	{
		if (P_0 == 1)
		{
			((Button)P_1).Click += OnSignIn;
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
		c();
	}

	[CompilerGenerated]
	private void A(object P_0, RoutedEventArgs P_1)
	{
		this.m_A.Stop();
	}

	[CompilerGenerated]
	private bool E()
	{
		return this.A.Focus();
	}

	[CompilerGenerated]
	private PickerRow A(global::A.v P_0)
	{
		PickerRow pickerRow = new PickerRow(P_0, A);
		pickerRow.A(this.m_A.Contains(pickerRow.Key));
		return pickerRow;
	}

	[CompilerGenerated]
	private bool a(string P_0)
	{
		return this.m_A.Any((PickerRow pickerRow) => pickerRow.Key == P_0);
	}
}

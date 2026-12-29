using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using Microsoft.Win32;
using a;
using c;

namespace CBoard.Windows.App.Notes;

internal sealed class NoteEditor : UserControl, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private static class A
	{
		public static DataObjectPastingEventHandler A;

		public static Func<byte[], global::C.V> A;

		public static Func<string, global::C.V> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<global::C.V, byte[]> A;

		public static Func<global::C.V, byte[]> a;

		public static Func<global::B.E, string> A;

		public static Func<global::B.E, bool> A;

		public static Func<global::B.E, bool> a;

		public static Func<global::B.E, global::B.c> A;

		public static Func<global::C.V, byte[]> B;

		public static Func<global::C.V, byte[]> b;

		public static Func<global::B.e, global::C.V> A;

		public static Func<string, bool> A;

		public static Func<global::C.V, ImageSource> A;

		internal byte[] A(global::C.V P_0)
		{
			return P_0.Png;
		}

		internal byte[] a(global::C.V P_0)
		{
			return P_0.Png;
		}

		internal string A(global::B.E P_0)
		{
			return $"{P_0.Done}{P_0.Text.Trim()}";
		}

		internal bool a(global::B.E P_0)
		{
			return P_0.Done;
		}

		internal bool B(global::B.E P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0.Text);
		}

		internal global::B.c b(global::B.E P_0)
		{
			return new global::B.c(P_0.Text.Trim(), P_0.Done);
		}

		internal byte[] B(global::C.V P_0)
		{
			return P_0.Png;
		}

		internal byte[] b(global::C.V P_0)
		{
			return P_0.Png;
		}

		internal global::C.V A(global::B.e P_0)
		{
			return P_0.Image;
		}

		internal bool A(string P_0)
		{
			if (global::C.W.a(P_0))
			{
				return File.Exists(P_0);
			}
			return false;
		}

		internal ImageSource C(global::C.V P_0)
		{
			return P_0.Thumbnail;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public NoteEditor A;

		public IReadOnlyList<global::B.e> A;

		public HashSet<object> A;

		internal global::B.e A(global::C.V P_0)
		{
			return new global::B.e(P_0, this.A.m_A.Contains(P_0));
		}

		internal void A()
		{
			for (int i = 0; i < this.A.m_A.Count; i++)
			{
				if (this.A != null && !this.A.Contains(this.A.m_A[i]) && this.A.A.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement frameworkElement)
				{
					ScaleTransform scaleTransform = new ScaleTransform(0.0, 0.0);
					frameworkElement.RenderTransformOrigin = new Point(0.5, 0.5);
					frameworkElement.RenderTransform = scaleTransform;
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop));
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public List<string> A;

		internal List<global::C.V> A()
		{
			return this.A.Select(global::C.W.A).OfType<global::C.V>().ToList();
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public BitmapSource A;

		internal global::C.V A()
		{
			return global::C.W.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal bool A(global::C.X P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public TextDecorationLocation A;

		internal bool A(TextDecoration P_0)
		{
			return P_0.Location == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public NoteEditor A;

		public int A;

		internal void A()
		{
			if (this.A.a.ItemContainerGenerator.ContainerFromIndex(this.A) is UIElement uIElement)
			{
				TranslateTransform translateTransform = new TranslateTransform(0.0, -8.0);
				ScaleTransform scaleTransform = new ScaleTransform(0.97, 0.97);
				uIElement.RenderTransformOrigin = new Point(0.5, 0.5);
				uIElement.RenderTransform = new TransformGroup
				{
					Children = 
					{
						(Transform)scaleTransform,
						(Transform)translateTransform
					}
				};
				uIElement.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 450.0, Motion.EaseOut));
				translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-8.0, 0.0, 450.0, Motion.RowIn));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.97, 1.0, 450.0, Motion.RowIn));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.97, 1.0, 450.0, Motion.RowIn));
			}
		}
	}

	private readonly global::B.F m_A;

	private readonly ObservableCollection<global::B.E> m_A = new ObservableCollection<global::B.E>();

	private readonly DispatcherTimer m_A;

	private readonly List<global::C.V> m_A = new List<global::C.V>();

	private readonly HashSet<global::C.V> m_A = new HashSet<global::C.V>(ReferenceEqualityComparer.Instance);

	private global::B.d? m_A;

	private global::B.D? m_A;

	private string m_A = string.Empty;

	private List<byte[]> m_A = new List<byte[]>();

	private global::B.e? m_A;

	private Point m_A;

	private bool m_A;

	private global::B.P? m_A;

	private DateTime m_A;

	private DateTime m_a;

	[CompilerGenerated]
	private Action<bool>? m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private bool m_a;

	[CompilerGenerated]
	private bool m_B;

	internal Grid A;

	internal Button A;

	internal ComboBox A;

	internal TextBox A;

	internal TextBlock A;

	internal DockPanel A;

	internal Button a;

	internal Button B;

	internal Button b;

	internal DockPanel a;

	internal Button C;

	internal Button c;

	internal TextBlock a;

	internal TextBlock B;

	internal ScrollViewer A;

	internal Button D;

	internal Button d;

	internal Button E;

	internal Button e;

	internal Button F;

	internal Button f;

	internal RichTextBox A;

	internal TextBlock b;

	internal Border A;

	internal Button G;

	internal TextBlock C;

	internal Button g;

	internal TextBlock c;

	internal TextBlock D;

	internal StackPanel A;

	internal TextBlock d;

	internal Button H;

	internal Button h;

	internal TextBlock E;

	internal StackPanel a;

	internal System.Windows.Shapes.Path A;

	internal TextBlock e;

	internal ScrollViewer a;

	internal ItemsControl A;

	internal TextBlock F;

	internal TextBlock f;

	internal ItemsControl a;

	internal Button I;

	internal TextBox a;

	internal TextBlock G;

	internal CheckBox A;

	internal TextBlock g;

	internal Button i;

	internal DockPanel B;

	internal RadioButton A;

	internal TextBlock H;

	internal RadioButton a;

	internal TextBlock h;

	internal TextBlock I;

	internal Popup A;

	internal StackPanel B;

	internal Button J;

	internal TextBlock i;

	internal TextBox B;

	internal TextBox b;

	internal WrapPanel A;

	internal Button j;

	internal Button K;

	internal Button k;

	internal Button L;

	internal StackPanel b;

	internal TextBlock J;

	internal UniformGrid A;

	internal UniformGrid a;

	internal Border a;

	private bool m_b;

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		private set
		{
			this.m_a = flag;
		}
	}

	public bool HasPictures => this.m_A.Count > 0;

	public bool IsDirty
	{
		get
		{
			if (IsOpen)
			{
				if (!(c() != this.m_A))
				{
					return !this.m_A.Select((global::C.V P_0) => P_0.Png).SequenceEqual(this.m_A, ReferenceEqualityComparer.Instance);
				}
				return true;
			}
			return false;
		}
	}

	private static CultureInfo Culture => global::a.A.Culture ?? CultureInfo.CurrentUICulture;

	private bool Daily => this.a.IsChecked == true;

	public bool PickingPictures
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

	public event Action<bool>? Closed
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? PicturesChanged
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

	public NoteEditor(global::B.F host)
	{
		this.m_A = host;
		InitializeComponent();
		DataObject.AddPastingHandler(this.A, OnPaste);
		this.a.ItemsSource = this.m_A;
		this.m_A.CollectionChanged += delegate(object? _, NotifyCollectionChangedEventArgs P_1)
		{
			F();
			if (P_1.Action == NotifyCollectionChangedAction.Add && base.IsLoaded)
			{
				A(P_1.NewStartingIndex);
			}
		};
		this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(1600L), DispatcherPriority.Normal, delegate
		{
			this.m_A.Stop();
			K();
		}, base.Dispatcher);
		this.m_A.Stop();
		base.PreviewDragEnter += OnDragOverCard;
		base.PreviewDragOver += OnDragOverCard;
		base.PreviewDragLeave += OnDragLeaveCard;
		base.PreviewDrop += OnDropOnCard;
		base.GiveFeedback += OnDragOutFeedback;
		base.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
		{
			OnKey(P_1);
		};
		C();
	}

	public void A(global::B.d book, global::B.D? P_1, string? P_2)
	{
		if (IsOpen)
		{
			bool flag = (object)P_1 != null && P_1.Id == this.m_A?.Id;
			if (flag || IsDirty)
			{
				if (!flag)
				{
					I();
				}
				b();
				return;
			}
		}
		a(book, P_1, P_2);
		IsOpen = true;
		this.A.ScrollToTop();
		b();
	}

	public void A()
	{
		if (IsOpen)
		{
			if (IsDirty)
			{
				I();
			}
			else
			{
				A(false);
			}
		}
	}

	public void a()
	{
		A(false);
	}

	public void B()
	{
		this.m_A?.Close();
	}

	private void b()
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(D));
	}

	public void C()
	{
		this.A.Text = global::a.A.Note_Title;
		this.b.Text = global::a.A.Note_Body;
		this.D.ToolTip = global::a.A.Note_Bold;
		this.d.ToolTip = global::a.A.Note_Italic;
		this.E.ToolTip = global::a.A.Note_Underline;
		this.e.ToolTip = global::a.A.Note_Strike;
		this.F.ToolTip = global::a.A.Note_Bullets;
		this.f.ToolTip = global::a.A.Note_Numbering;
		this.f.Text = global::a.A.Note_Checklist;
		this.G.Text = global::a.A.Note_AddItem;
		this.I.ToolTip = global::a.A.Note_AddItemTip;
		AutomationProperties.SetName(this.I, global::a.A.Note_AddItemTip);
		this.g.Text = global::a.A.Note_Reminder;
		this.I.Text = global::a.A.Note_Repeat;
		this.H.Text = global::a.A.Note_Once;
		this.h.Text = global::a.A.Note_EveryDay;
		TextBox textBox = this.B;
		object toolTip = (this.b.ToolTip = global::a.A.Note_TimeHint);
		textBox.ToolTip = toolTip;
		this.j.Content = global::a.A.Note_PresetQuarter;
		this.K.Content = global::a.A.Note_PresetHour;
		this.k.Content = global::a.A.A(global::a.A.Note_PresetEvening, A(20, 0));
		this.L.Content = global::a.A.A(global::a.A.Note_PresetMorning, A(9, 0));
		this.a.Content = global::a.A.Note_Delete;
		this.B.Content = global::a.A.Note_Cancel;
		Button button = this.b;
		toolTip = (this.c.Content = global::a.A.Note_Save);
		button.Content = toolTip;
		this.A.ToolTip = global::a.A.Note_Close;
		this.a.Text = global::a.A.Detail_Unsaved;
		this.C.Content = global::a.A.Detail_Discard;
		this.C.Text = global::a.A.Detail_AddPicture;
		this.c.Text = global::a.A.Detail_Paste;
		this.D.Text = global::a.A.Detail_DropHint;
		this.H.Content = global::a.A.Note_ClearPicks;
		if (IsOpen)
		{
			F();
			G();
			j();
		}
	}

	private void a(global::B.d book, global::B.D? P_1, string? P_2)
	{
		this.m_A = book;
		this.m_A = P_1;
		global::C.X x = new global::C.X(string.Empty, global::a.A.Note_General);
		this.A.ItemsSource = book.Folders.Prepend(x).ToList();
		this.A.SelectedItem = book.Folders.FirstOrDefault((global::C.X x2) => x2.Id == P_2) ?? x;
		this.A.Text = P_1?.Title ?? string.Empty;
		this.A.Document.Blocks.Clear();
		A(P_1?.Body);
		this.m_A.Clear();
		foreach (global::B.c item in P_1?.Checklist ?? Array.Empty<global::B.c>())
		{
			this.m_A.Add(new global::B.E
			{
				Text = item.Text,
				Done = item.Done
			});
		}
		this.a.Clear();
		this.m_A.Clear();
		List<global::C.V> list = this.m_A;
		IReadOnlyList<byte[]> source;
		if ((object)P_1 != null)
		{
			source = book.C(P_1.Id);
		}
		else
		{
			IReadOnlyList<byte[]> readOnlyList = Array.Empty<byte[]>();
			source = readOnlyList;
		}
		list.AddRange(source.Select(global::C.W.A).OfType<global::C.V>());
		this.m_A = this.m_A.Select((global::C.V v) => v.Png).ToList();
		this.m_A.Clear();
		j();
		TimeSpan? timeSpan = P_1?.DailyAt;
		DateTime? obj;
		if (timeSpan.HasValue)
		{
			TimeSpan valueOrDefault = timeSpan.GetValueOrDefault();
			obj = global::B.d.A(valueOrDefault, DateTimeOffset.UtcNow).ToLocalTime().DateTime;
		}
		else
		{
			DateTimeOffset? dateTimeOffset = P_1?.RemindAt;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
				if (valueOrDefault2 > DateTimeOffset.UtcNow)
				{
					obj = valueOrDefault2.ToLocalTime().DateTime;
					goto IL_0274;
				}
			}
			obj = null;
		}
		goto IL_0274;
		IL_0274:
		DateTime? dateTime = obj;
		((!(P_1?.DailyAt).HasValue) ? this.A : this.a).IsChecked = true;
		A(dateTime ?? f());
		this.A.IsChecked = dateTime.HasValue;
		Button button = this.i;
		Visibility visibility = (this.B.Visibility = ((!dateTime.HasValue) ? Visibility.Collapsed : Visibility.Visible));
		button.Visibility = visibility;
		this.A.IsOpen = false;
		this.b.Visibility = Visibility.Collapsed;
		this.a.Visibility = (((object)P_1 == null) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Visibility = Visibility.Collapsed;
		i();
		F();
		E();
		this.m_A = c();
	}

	private string c()
	{
		InlineArray7<object> buffer = default(InlineArray7<object>);
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 0) = this.A.Text.Trim();
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 1) = (this.A.SelectedItem as global::C.X)?.Id ?? string.Empty;
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 2) = d();
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 3) = string.Join('\u0002', this.m_A.Select((global::B.E P_0) => $"{P_0.Done}{P_0.Text.Trim()}"));
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 4) = this.a.Text.Trim();
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 5) = ((this.A.IsChecked == true) ? this.m_A.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adU(), CultureInfo.InvariantCulture) : string.Empty);
		global::c.g.a<InlineArray7<object>, object>(ref buffer, 6) = this.A.IsChecked == true && Daily;
		return string.Join('\u0001', global::c.g.A<InlineArray7<object>, object>(in buffer, 7));
	}

	private void D()
	{
		if ((object)this.m_A == null)
		{
			this.A.Focus();
			Keyboard.Focus(this.A);
		}
		else
		{
			this.A.CaretPosition = this.A.Document.ContentEnd;
			this.A.Focus();
			Keyboard.Focus(this.A);
		}
	}

	private void A(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return;
		}
		try
		{
			FlowDocument document = this.A.Document;
			using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(P_0));
			new TextRange(document.ContentStart, document.ContentEnd).Load(stream, DataFormats.Xaml);
			A(document);
		}
		catch (Exception ex) when (((ex is ArgumentException || ex is XmlException || ex is XamlParseException) ? 1 : 0) != 0)
		{
		}
	}

	private string d()
	{
		FlowDocument document = this.A.Document;
		TextRange textRange = new TextRange(document.ContentStart, document.ContentEnd);
		if (string.IsNullOrWhiteSpace(textRange.Text))
		{
			return string.Empty;
		}
		using MemoryStream memoryStream = new MemoryStream();
		textRange.Save(memoryStream, DataFormats.Xaml);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	private static void A(DependencyObject P_0)
	{
		if (P_0 is TextElement textElement)
		{
			textElement.ClearValue(TextElement.ForegroundProperty);
			textElement.ClearValue(TextElement.BackgroundProperty);
			textElement.ClearValue(TextElement.FontFamilyProperty);
			textElement.ClearValue(TextElement.FontSizeProperty);
		}
		foreach (DependencyObject item in LogicalTreeHelper.GetChildren(P_0).OfType<DependencyObject>())
		{
			A(item);
		}
	}

	private static void OnPaste(object sender, DataObjectPastingEventArgs e)
	{
		if (e.DataObject.GetData(DataFormats.UnicodeText) is string data)
		{
			e.DataObject = new DataObject(DataFormats.UnicodeText, data);
		}
		else
		{
			e.CancelCommand();
		}
	}

	private void OnBold(object sender, RoutedEventArgs e)
	{
		A(EditingCommands.ToggleBold);
	}

	private void OnItalic(object sender, RoutedEventArgs e)
	{
		A(EditingCommands.ToggleItalic);
	}

	private void OnUnderline(object sender, RoutedEventArgs e)
	{
		A(EditingCommands.ToggleUnderline);
	}

	private void OnBullets(object sender, RoutedEventArgs e)
	{
		A(EditingCommands.ToggleBullets);
	}

	private void OnNumbering(object sender, RoutedEventArgs e)
	{
		A(EditingCommands.ToggleNumbering);
	}

	private void A(RoutedUICommand P_0)
	{
		P_0.Execute(null, this.A);
		this.A.Focus();
		E();
	}

	private void OnStrike(object sender, RoutedEventArgs e)
	{
		this.A.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, A(TextDecorationLocation.Strikethrough) ? new TextDecorationCollection() : TextDecorations.Strikethrough);
		this.A.Focus();
		E();
	}

	private bool A(TextDecorationLocation P_0)
	{
		if (this.A.Selection.GetPropertyValue(Inline.TextDecorationsProperty) is TextDecorationCollection source)
		{
			return source.Any((TextDecoration textDecoration) => textDecoration.Location == P_0);
		}
		return false;
	}

	private void OnBodySelectionChanged(object sender, RoutedEventArgs e)
	{
		E();
	}

	private void E()
	{
		TextSelection selection = this.A.Selection;
		List list = (selection.Start.Paragraph?.Parent as ListItem)?.List;
		A(this.D, object.Equals(selection.GetPropertyValue(TextElement.FontWeightProperty), FontWeights.Bold));
		A(this.d, object.Equals(selection.GetPropertyValue(TextElement.FontStyleProperty), FontStyles.Italic));
		A(this.E, A(TextDecorationLocation.Underline));
		A(this.e, A(TextDecorationLocation.Strikethrough));
		A(this.F, list != null && list.MarkerStyle == TextMarkerStyle.Disc);
		A(this.f, list != null && list.MarkerStyle == TextMarkerStyle.Decimal);
	}

	private static void A(Button P_0, bool P_1)
	{
		if (P_1)
		{
			P_0.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			P_0.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		}
		else
		{
			P_0.Background = Brushes.Transparent;
			P_0.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		}
	}

	private void OnBodyChanged(object sender, TextChangedEventArgs e)
	{
		FlowDocument document = this.A.Document;
		bool flag = document.Blocks.Count <= 1 && !(document.Blocks.FirstBlock is List) && string.IsNullOrWhiteSpace(new TextRange(document.ContentStart, document.ContentEnd).Text);
		this.b.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnBodyFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		this.A.BeginAnimation(UIElement.OpacityProperty, Motion.To(this.A.IsKeyboardFocusWithin ? 1 : 0, 200.0));
	}

	private void A(int P_0)
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			if (this.a.ItemContainerGenerator.ContainerFromIndex(P_0) is UIElement uIElement)
			{
				TranslateTransform translateTransform = new TranslateTransform(0.0, -8.0);
				ScaleTransform scaleTransform = new ScaleTransform(0.97, 0.97);
				uIElement.RenderTransformOrigin = new Point(0.5, 0.5);
				uIElement.RenderTransform = new TransformGroup
				{
					Children = 
					{
						(Transform)scaleTransform,
						(Transform)translateTransform
					}
				};
				uIElement.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 450.0, Motion.EaseOut));
				translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-8.0, 0.0, 450.0, Motion.RowIn));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.97, 1.0, 450.0, Motion.RowIn));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.97, 1.0, 450.0, Motion.RowIn));
			}
		});
	}

	private void OnNewItemKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			e.Handled = true;
			this.e();
		}
	}

	private void e()
	{
		string text = this.a.Text.Trim();
		if (text.Length > 0)
		{
			this.m_A.Add(new global::B.E
			{
				Text = text
			});
			this.a.Clear();
		}
	}

	private void OnAddItemClick(object sender, RoutedEventArgs e)
	{
		this.e();
		this.a.Focus();
	}

	private void OnRemoveItem(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.E tag })
		{
			this.m_A.Remove(tag);
		}
	}

	private void F()
	{
		this.F.Text = ((this.m_A.Count == 0) ? string.Empty : global::a.A.A(global::a.A.Note_Progress, this.m_A.Count((global::B.E P_0) => P_0.Done), this.m_A.Count));
	}

	private void OnNewItemChanged(object sender, TextChangedEventArgs e)
	{
		this.G.Visibility = ((this.a.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		this.I.IsEnabled = this.a.Text.Trim().Length > 0;
	}

	private void OnTitleChanged(object sender, TextChangedEventArgs e)
	{
		this.A.Visibility = ((this.A.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Visibility = Visibility.Collapsed;
	}

	private static DateTime f()
	{
		DateTime dateTime = DateTime.Now.AddMinutes(30.0);
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0, DateTimeKind.Local).AddHours(1.0);
	}

	private void A(DateTime P_0)
	{
		this.m_A = new DateTime(P_0.Year, P_0.Month, P_0.Day, P_0.Hour, P_0.Minute, 0, DateTimeKind.Local);
		G();
		this.B.Visibility = Visibility.Collapsed;
	}

	private void G()
	{
		DateTime today = DateTime.Today;
		string text = ((this.m_A.Date == today) ? global::a.A.Note_Today : ((this.m_A.Date == today.AddDays(1.0)) ? global::a.A.Note_Tomorrow : this.m_A.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adW(), Culture)));
		this.i.Text = text;
		this.i.Content = (Daily ? global::a.A.Note_EveryDay : text) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + this.m_A.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adw(), Culture);
		this.J.Visibility = (Daily ? Visibility.Collapsed : Visibility.Visible);
		if (Daily)
		{
			this.b.Visibility = Visibility.Collapsed;
		}
		this.B.Text = this.m_A.Hour.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp(), CultureInfo.InvariantCulture);
		this.b.Text = this.m_A.Minute.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp(), CultureInfo.InvariantCulture);
		this.k.Visibility = ((!(DateTime.Now.TimeOfDay < new TimeSpan(19, 30, 0))) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnRepeatChanged(object sender, RoutedEventArgs e)
	{
		G();
		this.B.Visibility = Visibility.Collapsed;
	}

	private static string A(int P_0, int P_1)
	{
		return new DateTime(2000, 1, 1, P_0, P_1, 0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adw(), Culture);
	}

	private void OnReminderToggled(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = this.A.IsChecked == true;
		if (valueOrDefault && !Daily && this.m_A <= DateTime.Now)
		{
			A(f());
		}
		Button button = this.i;
		Visibility visibility = (this.B.Visibility = ((!valueOrDefault) ? Visibility.Collapsed : Visibility.Visible));
		button.Visibility = visibility;
		if (valueOrDefault && this.i.RenderTransform is TranslateTransform translateTransform)
		{
			this.i.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.EaseOut));
			translateTransform.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(-6.0, 0.0, 350.0, Motion.EaseOut));
		}
		this.B.Visibility = Visibility.Collapsed;
	}

	private void OnReminderChip(object sender, RoutedEventArgs e)
	{
		this.A.IsOpen = true;
	}

	private void OnReminderPopupClosed(object? sender, EventArgs e)
	{
		g();
		this.b.Visibility = Visibility.Collapsed;
	}

	private void OnPreset(object sender, RoutedEventArgs e)
	{
		DateTime now = DateTime.Now;
		if (!((sender as FrameworkElement)?.Tag is string text))
		{
			goto IL_008f;
		}
		DateTime dateTime;
		if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adX()))
		{
			if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adx()))
			{
				if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adY()))
				{
					goto IL_008f;
				}
				dateTime = now.Date.AddHours(20.0);
			}
			else
			{
				dateTime = now.AddHours(1.0);
			}
		}
		else
		{
			dateTime = now.AddMinutes(15.0);
		}
		goto IL_00bb;
		IL_00bb:
		DateTime dateTime2 = dateTime;
		A((dateTime2.Second > 0) ? dateTime2.AddMinutes(1.0) : dateTime2);
		return;
		IL_008f:
		dateTime = now.Date.AddDays(1.0).AddHours(9.0);
		goto IL_00bb;
	}

	private void OnTimeFocused(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			base.Dispatcher.BeginInvoke(new Action(textBox.SelectAll));
		}
	}

	private void OnTimeCommitted(object sender, KeyboardFocusChangedEventArgs e)
	{
		g();
	}

	private void g()
	{
		int result;
		int num = (int.TryParse(this.B.Text, NumberStyles.None, CultureInfo.InvariantCulture, out result) ? Math.Clamp(result, 0, 23) : this.m_A.Hour);
		int result2;
		int num2 = (int.TryParse(this.b.Text, NumberStyles.None, CultureInfo.InvariantCulture, out result2) ? Math.Clamp(result2, 0, 59) : this.m_A.Minute);
		A(this.m_A.Date.AddHours(num).AddMinutes(num2));
	}

	private void OnTimeKey(object sender, KeyEventArgs e)
	{
		int num = e.Key switch
		{
			Key.Up => 1, 
			Key.Down => -1, 
			_ => 0, 
		};
		if (num != 0)
		{
			e.Handled = true;
			A(sender == this.B, num);
			((TextBox)sender).SelectAll();
		}
		else if (e.Key == Key.Return)
		{
			e.Handled = true;
			g();
		}
	}

	private void OnTimeWheel(object sender, MouseWheelEventArgs e)
	{
		e.Handled = true;
		A(this.B.IsMouseOver, (e.Delta > 0) ? 1 : (-1));
	}

	private void OnTimeUp(object sender, RoutedEventArgs e)
	{
		A(false, 1);
	}

	private void OnTimeDown(object sender, RoutedEventArgs e)
	{
		A(false, -1);
	}

	private void A(bool P_0, int P_1)
	{
		g();
		TimeSpan timeSpan = this.m_A.TimeOfDay;
		if (P_0)
		{
			timeSpan += TimeSpan.FromHours(P_1);
		}
		else
		{
			int num = (int)timeSpan.TotalMinutes;
			timeSpan = TimeSpan.FromMinutes((P_1 > 0) ? ((num / 5 + 1) * 5) : ((num + 4) / 5 * 5 - 5));
		}
		TimeSpan timeSpan2 = TimeSpan.FromDays(1);
		A(this.m_A.Date + TimeSpan.FromTicks((timeSpan.Ticks % timeSpan2.Ticks + timeSpan2.Ticks) % timeSpan2.Ticks));
	}

	private void OnDateClick(object sender, RoutedEventArgs e)
	{
		g();
		this.m_a = new DateTime(this.m_A.Year, this.m_A.Month, 1);
		H();
		this.b.Visibility = ((this.b.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnPreviousMonth(object sender, RoutedEventArgs e)
	{
		this.m_a = this.m_a.AddMonths(-1);
		H();
	}

	private void OnNextMonth(object sender, RoutedEventArgs e)
	{
		this.m_a = this.m_a.AddMonths(1);
		H();
	}

	private void H()
	{
		CultureInfo culture = Culture;
		string text = this.m_a.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ady(), culture);
		this.J.Text = char.ToUpper(text[0], culture) + text.Substring(1);
		this.A.Children.Clear();
		for (int i = 0; i < 7; i++)
		{
			this.A.Children.Add(new TextBlock
			{
				Text = culture.DateTimeFormat.ShortestDayNames[(i + 1) % 7],
				FontSize = 10.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 0.0, 4.0),
				Foreground = (Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv())
			});
		}
		this.a.Children.Clear();
		Style style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adZ());
		Brush brush = (Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adz());
		DateTime today = DateTime.Today;
		DateTime dateTime = this.m_a.AddDays(-((int)(this.m_a.DayOfWeek + 6) % 7));
		for (int j = 0; j < 42; j++)
		{
			DateTime dateTime2 = dateTime.AddDays(j);
			Button button = new Button
			{
				Style = style,
				Content = dateTime2.Day.ToString(culture),
				Tag = dateTime2,
				IsEnabled = (dateTime2 >= today)
			};
			if (dateTime2 == this.m_A.Date)
			{
				button.Background = brush;
				button.Foreground = Brushes.White;
			}
			else if (dateTime2.Month != this.m_a.Month)
			{
				button.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			}
			if (dateTime2 == today)
			{
				button.BorderBrush = brush;
				button.BorderThickness = new Thickness(1.0);
			}
			button.Click += OnDayClick;
			this.a.Children.Add(button);
		}
	}

	private void OnDayClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: var tag } && tag is DateTime dateTime)
		{
			A(dateTime + this.m_A.TimeOfDay);
			this.b.Visibility = Visibility.Collapsed;
		}
	}

	private void OnSave(object sender, RoutedEventArgs e)
	{
		h();
	}

	private void h()
	{
		global::B.d d = this.m_A;
		if (d == null)
		{
			return;
		}
		i();
		string text = this.A.Text.Trim();
		if (text.Length == 0)
		{
			a(global::a.A.Note_TitleRequired);
			this.A.Focus();
			return;
		}
		DateTimeOffset? dateTimeOffset = null;
		TimeSpan? dailyAt = null;
		if (this.A.IsChecked == true && Daily)
		{
			g();
			dailyAt = this.m_A.TimeOfDay;
			dateTimeOffset = global::B.d.A(dailyAt.Value, DateTimeOffset.UtcNow);
		}
		else if (this.A.IsChecked == true)
		{
			g();
			dateTimeOffset = new DateTimeOffset(this.m_A);
			if (dateTimeOffset <= DateTimeOffset.Now)
			{
				a(global::a.A.Note_TimePast);
				return;
			}
		}
		e();
		global::C.X x = this.A.SelectedItem as global::C.X;
		if (!d.A(new global::B.D(this.m_A?.Id ?? Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS()), text, string.IsNullOrEmpty(x?.Id) ? null : x.Id, this.d(), (from P_0 in this.m_A
			where !string.IsNullOrWhiteSpace(P_0.Text)
			select new global::B.c(P_0.Text.Trim(), P_0.Done)).ToList(), DateTimeOffset.UtcNow, dateTimeOffset?.ToUniversalTime(), dailyAt), this.m_A.Select((global::C.V P_0) => P_0.Png).ToList()))
		{
			a(global::a.A.A(global::a.A.Note_Limit, 20));
			return;
		}
		this.m_A = c();
		this.m_A = this.m_A.Select((global::C.V P_0) => P_0.Png).ToList();
		A(true);
	}

	private void OnDelete(object sender, RoutedEventArgs e)
	{
		if ((object)this.m_A != null && this.m_A != null && ConfirmDialog.A(Window.GetWindow(this), global::a.A.Note_Delete, global::a.A.A(global::a.A.Note_DeleteConfirm, this.m_A.Title), global::a.A.Note_Delete))
		{
			this.m_A.b(this.m_A.Id);
			A(false);
		}
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		A();
	}

	private void OnDiscardClick(object sender, RoutedEventArgs e)
	{
		A(false);
	}

	private void A(bool P_0 = false)
	{
		this.A.IsOpen = false;
		this.A.IsDropDownOpen = false;
		i();
		this.m_A.Clear();
		IsOpen = false;
		this.m_A?.Invoke(P_0);
	}

	private void I()
	{
		this.A.Visibility = Visibility.Hidden;
		this.a.Visibility = Visibility.Visible;
	}

	private void i()
	{
		this.A.Visibility = Visibility.Visible;
		this.a.Visibility = Visibility.Collapsed;
	}

	private void a(string P_0)
	{
		this.B.Text = P_0;
		this.B.Visibility = Visibility.Visible;
	}

	public void J()
	{
		if (this.A.IsOpen)
		{
			this.A.IsOpen = false;
		}
		else if (this.A.IsDropDownOpen)
		{
			this.A.IsDropDownOpen = false;
		}
		else if (this.a.Visibility == Visibility.Visible)
		{
			i();
		}
		else if (this.m_A.Count > 0)
		{
			this.m_A.Clear();
			j();
		}
		else
		{
			A();
		}
	}

	public void OnKey(KeyEventArgs e)
	{
		if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
		{
			e.Handled = true;
			h();
		}
		else if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control && L())
		{
			e.Handled = true;
			l();
		}
	}

	private void j()
	{
		IReadOnlyList<global::B.e> A = this.A.ItemsSource as IReadOnlyList<global::B.e>;
		this.A.ItemsSource = this.m_A.Select((global::C.V P_0) => new global::B.e(P_0, this.m_A.Contains(P_0))).ToList();
		this.a.Visibility = ((this.m_A.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		K();
		HashSet<object> A2 = A?.Select((global::B.e P_0) => P_0.Image).ToHashSet(ReferenceEqualityComparer.Instance) ?? new HashSet<object>();
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			for (int i = 0; i < this.m_A.Count; i++)
			{
				if (A != null && !A2.Contains(this.m_A[i]) && this.A.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement frameworkElement)
				{
					ScaleTransform scaleTransform = new ScaleTransform(0.0, 0.0);
					frameworkElement.RenderTransformOrigin = new Point(0.5, 0.5);
					frameworkElement.RenderTransform = scaleTransform;
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop));
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop));
				}
			}
		});
	}

	private void K()
	{
		bool isEnabled = this.m_A.IsEnabled;
		int count = this.m_A.Count;
		this.a.Visibility = ((!isEnabled) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((isEnabled || count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		this.D.Visibility = ((isEnabled || count != 0) ? Visibility.Collapsed : Visibility.Visible);
		this.d.Text = global::a.A.A(global::a.A.Note_Picked, count);
		this.E.Text = ((count == 1) ? global::a.A.Note_CopyImage : global::a.A.A(global::a.A.Note_CopyImages, count));
	}

	private void OnClearPicks(object sender, RoutedEventArgs e)
	{
		this.m_A.Clear();
		j();
	}

	private void OnCopyPicks(object sender, RoutedEventArgs e)
	{
		List<global::C.V> list = this.m_A.Where(this.m_A.Contains).ToList();
		if (list.Count != 0)
		{
			this.m_A.A();
			bool flag = global::c.B.A(new global::C.v(string.Empty, list, Array.Empty<string>()), TimeProvider.System);
			this.m_A.A(flag);
			if (!flag)
			{
				a(global::a.A.Clip_CopyFailed);
				return;
			}
			this.e.Text = ((list.Count == 1) ? global::a.A.Note_ImageCopied : global::a.A.A(global::a.A.Note_ImagesCopied, list.Count));
			this.m_A.Clear();
			this.m_A.Stop();
			this.m_A.Start();
			j();
			this.A.BeginAnimation(Shape.StrokeDashOffsetProperty, Motion.FromTo(Motion.Enabled ? 5.5 : 0.0, 0.0, 300.0, Motion.EaseOut));
		}
	}

	private void k()
	{
		j();
		this.m_A?.Invoke();
	}

	private bool A(global::C.V P_0)
	{
		if (this.m_A.Count >= 20)
		{
			return false;
		}
		this.m_A.Add(P_0);
		return true;
	}

	private async void A(IReadOnlyList<string> P_0)
	{
		List<string> A = P_0.Where((string text) => global::C.W.a(text) && File.Exists(text)).ToList();
		if (A.Count == 0)
		{
			a(global::a.A.Detail_NotAdded);
			return;
		}
		List<global::C.V> list = await Task.Run(() => A.Select(global::C.W.A).OfType<global::C.V>().ToList());
		if (IsOpen)
		{
			this.A(list);
		}
	}

	private async void A(BitmapSource P_0)
	{
		BitmapSource A = global::C.W.a(P_0);
		global::C.V v = ((A != null) ? (await Task.Run(() => global::C.W.A(A))) : null);
		global::C.V v2 = v;
		if (IsOpen)
		{
			NoteEditor noteEditor = this;
			IReadOnlyList<global::C.V> readOnlyList2;
			if ((object)v2 != null)
			{
				IReadOnlyList<global::C.V> readOnlyList = new global::A.f<global::C.V>(v2);
				readOnlyList2 = readOnlyList;
			}
			else
			{
				IReadOnlyList<global::C.V> readOnlyList = Array.Empty<global::C.V>();
				readOnlyList2 = readOnlyList;
			}
			noteEditor.A(readOnlyList2);
		}
	}

	private void A(IReadOnlyList<global::C.V> P_0)
	{
		if (P_0.Count == 0)
		{
			a(global::a.A.Detail_NotAdded);
			return;
		}
		if (!P_0.All(A))
		{
			a(global::a.A.A(global::a.A.Detail_TooMany, 20));
		}
		k();
	}

	internal static bool L()
	{
		try
		{
			return !System.Windows.Clipboard.ContainsText() && (System.Windows.Clipboard.ContainsImage() || System.Windows.Clipboard.ContainsFileDropList());
		}
		catch (Exception ex) when (((ex is COMException || ex is ExternalException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private void l()
	{
		global::C.z z;
		try
		{
			IDataObject dataObject = System.Windows.Clipboard.GetDataObject();
			z = ((dataObject != null) ? global::c.A.a(dataObject) : null);
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
		{
			a(global::a.A.Clip_CopyFailed);
			return;
		}
		if ((object)z != null)
		{
			switch (z.Kind)
			{
			case ClipboardKind.Files:
			{
				IReadOnlyList<string> files = z.Files;
				if (files == null)
				{
					break;
				}
				A(files);
				return;
			}
			case ClipboardKind.Image:
			{
				BitmapSource bitmap = z.Bitmap;
				if (bitmap == null)
				{
					break;
				}
				A(bitmap);
				return;
			}
			}
		}
		a(global::a.A.Detail_NotAdded);
	}

	private void OnPasteClick(object sender, RoutedEventArgs e)
	{
		l();
	}

	private void OnAddPictureClick(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = global::a.A.Detail_PickTitle,
			Multiselect = true,
			CheckFileExists = true,
			Filter = global::a.A.Detail_PickPictures + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEA(),
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
		};
		Window window = Window.GetWindow(this);
		PickingPictures = true;
		try
		{
			if (openFileDialog.ShowDialog(window) == true && openFileDialog.FileNames.Length != 0)
			{
				A(openFileDialog.FileNames);
			}
		}
		finally
		{
			PickingPictures = false;
		}
		window?.Activate();
	}

	private global::C.v a(global::C.V P_0)
	{
		string empty = string.Empty;
		List<global::C.V> list;
		if (!this.m_A.Contains(P_0))
		{
			int num = 1;
			list = new List<global::C.V>(num);
			CollectionsMarshal.SetCount(list, num);
			CollectionsMarshal.AsSpan(list)[0] = P_0;
		}
		else
		{
			list = this.m_A.Where(this.m_A.Contains).ToList();
		}
		return new global::C.v(empty, list, Array.Empty<string>());
	}

	private void OnCopyImage(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.e tag })
		{
			this.m_A.A();
			bool flag = global::c.B.A(a(tag.Image), TimeProvider.System);
			this.m_A.A(flag);
			if (!flag)
			{
				a(global::a.A.Clip_CopyFailed);
			}
			global::B.o.A(flag, sender);
		}
	}

	private void OnRemoveImage(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.e tag })
		{
			this.m_A.Remove(tag.Image);
			this.m_A.Remove(tag.Image);
			k();
		}
	}

	private void OnTileDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.e tag })
		{
			this.m_A = tag;
			this.m_A = e.GetPosition(this);
		}
	}

	private void OnTileMove(object sender, MouseEventArgs e)
	{
		global::B.e e2 = this.m_A;
		if ((object)e2 == null)
		{
			return;
		}
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			this.m_A = null;
			return;
		}
		Vector vector = e.GetPosition(this) - this.m_A;
		if (!(Math.Abs(vector.X) < SystemParameters.MinimumHorizontalDragDistance) || !(Math.Abs(vector.Y) < SystemParameters.MinimumVerticalDragDistance))
		{
			this.m_A = null;
			A((DependencyObject)sender, e2.Image);
		}
	}

	private void OnTileUp(object sender, MouseButtonEventArgs e)
	{
		global::B.e e2 = this.m_A;
		if ((object)e2 != null)
		{
			this.m_A = null;
			if (!this.m_A.Remove(e2.Image))
			{
				this.m_A.Add(e2.Image);
			}
			j();
		}
	}

	private void A(DependencyObject P_0, global::C.V P_1)
	{
		global::C.v v = a(P_1);
		DataObject dataObject = global::c.B.A(v, TimeProvider.System, true);
		if (dataObject == null)
		{
			a(global::a.A.Clip_DragFailed);
			return;
		}
		this.m_A = true;
		if (this.m_A == null)
		{
			this.m_A = new global::B.P();
		}
		this.m_A.A(v.Images.Select((global::C.V v2) => v2.Thumbnail).ToList());
		try
		{
			DragDrop.DoDragDrop(P_0, dataObject, DragDropEffects.Copy);
		}
		catch (COMException)
		{
			a(global::a.A.Clip_DragFailed);
		}
		finally
		{
			this.m_A = false;
			this.m_A.A();
		}
	}

	private void OnDragOutFeedback(object sender, GiveFeedbackEventArgs e)
	{
		if (this.m_A)
		{
			this.m_A?.A(e);
		}
	}

	private static bool A(IDataObject P_0)
	{
		if (!P_0.GetDataPresent(DataFormats.FileDrop))
		{
			if (P_0.GetDataPresent(DataFormats.Bitmap))
			{
				return !P_0.GetDataPresent(DataFormats.UnicodeText);
			}
			return false;
		}
		return true;
	}

	private void OnDragOverCard(object sender, DragEventArgs e)
	{
		if (A(e.Data))
		{
			e.Handled = true;
			if (!IsOpen || this.m_A)
			{
				e.Effects = DragDropEffects.None;
				return;
			}
			this.a.Visibility = Visibility.Visible;
			e.Effects = DragDropEffects.Copy;
		}
	}

	private void OnDragLeaveCard(object sender, DragEventArgs e)
	{
		Point position = e.GetPosition(this.A);
		if (position.X <= 0.0 || position.Y <= 0.0 || position.X >= this.A.ActualWidth || position.Y >= this.A.ActualHeight)
		{
			this.a.Visibility = Visibility.Collapsed;
		}
	}

	private void OnDropOnCard(object sender, DragEventArgs e)
	{
		this.a.Visibility = Visibility.Collapsed;
		if (!A(e.Data))
		{
			return;
		}
		e.Handled = true;
		if (!IsOpen || this.m_A)
		{
			return;
		}
		try
		{
			if (e.Data.GetData(DataFormats.FileDrop) is string[] array && array.Length > 0)
			{
				A(array);
			}
			else if (e.Data.GetData(DataFormats.Bitmap) is BitmapSource bitmapSource)
			{
				A(bitmapSource);
			}
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
		{
			a(global::a.A.Detail_NotAdded);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_b)
		{
			this.m_b = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEa(), UriKind.Relative);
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
			break;
		case 2:
			this.A = (Button)P_1;
			this.A.Click += OnCloseClick;
			break;
		case 3:
			this.A = (ComboBox)P_1;
			break;
		case 4:
			this.A = (TextBox)P_1;
			this.A.TextChanged += OnTitleChanged;
			break;
		case 5:
			this.A = (TextBlock)P_1;
			break;
		case 6:
			this.A = (DockPanel)P_1;
			break;
		case 7:
			this.a = (Button)P_1;
			this.a.Click += OnDelete;
			break;
		case 8:
			this.B = (Button)P_1;
			this.B.Click += OnCloseClick;
			break;
		case 9:
			this.b = (Button)P_1;
			this.b.Click += OnSave;
			break;
		case 10:
			this.a = (DockPanel)P_1;
			break;
		case 11:
			this.C = (Button)P_1;
			this.C.Click += OnDiscardClick;
			break;
		case 12:
			this.c = (Button)P_1;
			this.c.Click += OnSave;
			break;
		case 13:
			this.a = (TextBlock)P_1;
			break;
		case 14:
			this.B = (TextBlock)P_1;
			break;
		case 15:
			this.A = (ScrollViewer)P_1;
			break;
		case 16:
			this.D = (Button)P_1;
			this.D.Click += OnBold;
			break;
		case 17:
			this.d = (Button)P_1;
			this.d.Click += OnItalic;
			break;
		case 18:
			this.E = (Button)P_1;
			this.E.Click += OnUnderline;
			break;
		case 19:
			this.e = (Button)P_1;
			this.e.Click += OnStrike;
			break;
		case 20:
			this.F = (Button)P_1;
			this.F.Click += OnBullets;
			break;
		case 21:
			this.f = (Button)P_1;
			this.f.Click += OnNumbering;
			break;
		case 22:
			this.A = (RichTextBox)P_1;
			this.A.TextChanged += OnBodyChanged;
			this.A.SelectionChanged += OnBodySelectionChanged;
			this.A.GotKeyboardFocus += OnBodyFocus;
			this.A.LostKeyboardFocus += OnBodyFocus;
			break;
		case 23:
			this.b = (TextBlock)P_1;
			break;
		case 24:
			this.A = (Border)P_1;
			break;
		case 25:
			this.G = (Button)P_1;
			this.G.Click += OnAddPictureClick;
			break;
		case 26:
			this.C = (TextBlock)P_1;
			break;
		case 27:
			this.g = (Button)P_1;
			this.g.Click += OnPasteClick;
			break;
		case 28:
			this.c = (TextBlock)P_1;
			break;
		case 29:
			this.D = (TextBlock)P_1;
			break;
		case 30:
			this.A = (StackPanel)P_1;
			break;
		case 31:
			this.d = (TextBlock)P_1;
			break;
		case 32:
			this.H = (Button)P_1;
			this.H.Click += OnClearPicks;
			break;
		case 33:
			this.h = (Button)P_1;
			this.h.Click += OnCopyPicks;
			break;
		case 34:
			this.E = (TextBlock)P_1;
			break;
		case 35:
			this.a = (StackPanel)P_1;
			break;
		case 36:
			this.A = (System.Windows.Shapes.Path)P_1;
			break;
		case 37:
			this.e = (TextBlock)P_1;
			break;
		case 38:
			this.a = (ScrollViewer)P_1;
			break;
		case 39:
			this.A = (ItemsControl)P_1;
			break;
		case 43:
			this.F = (TextBlock)P_1;
			break;
		case 44:
			this.f = (TextBlock)P_1;
			break;
		case 45:
			this.a = (ItemsControl)P_1;
			break;
		case 47:
			this.I = (Button)P_1;
			this.I.Click += OnAddItemClick;
			break;
		case 48:
			this.a = (TextBox)P_1;
			this.a.KeyDown += OnNewItemKeyDown;
			this.a.TextChanged += OnNewItemChanged;
			break;
		case 49:
			this.G = (TextBlock)P_1;
			break;
		case 50:
			this.A = (CheckBox)P_1;
			this.A.Checked += OnReminderToggled;
			this.A.Unchecked += OnReminderToggled;
			break;
		case 51:
			this.g = (TextBlock)P_1;
			break;
		case 52:
			this.i = (Button)P_1;
			this.i.Click += OnReminderChip;
			break;
		case 53:
			this.B = (DockPanel)P_1;
			break;
		case 54:
			this.A = (RadioButton)P_1;
			this.A.Checked += OnRepeatChanged;
			break;
		case 55:
			this.H = (TextBlock)P_1;
			break;
		case 56:
			this.a = (RadioButton)P_1;
			this.a.Checked += OnRepeatChanged;
			break;
		case 57:
			this.h = (TextBlock)P_1;
			break;
		case 58:
			this.I = (TextBlock)P_1;
			break;
		case 59:
			this.A = (Popup)P_1;
			this.A.Closed += OnReminderPopupClosed;
			break;
		case 60:
			this.B = (StackPanel)P_1;
			break;
		case 61:
			this.J = (Button)P_1;
			this.J.Click += OnDateClick;
			break;
		case 62:
			this.i = (TextBlock)P_1;
			break;
		case 63:
			((Border)P_1).MouseWheel += OnTimeWheel;
			break;
		case 64:
			this.B = (TextBox)P_1;
			this.B.PreviewKeyDown += OnTimeKey;
			this.B.LostKeyboardFocus += OnTimeCommitted;
			this.B.GotKeyboardFocus += OnTimeFocused;
			break;
		case 65:
			this.b = (TextBox)P_1;
			this.b.PreviewKeyDown += OnTimeKey;
			this.b.LostKeyboardFocus += OnTimeCommitted;
			this.b.GotKeyboardFocus += OnTimeFocused;
			break;
		case 66:
			((RepeatButton)P_1).Click += OnTimeUp;
			break;
		case 67:
			((RepeatButton)P_1).Click += OnTimeDown;
			break;
		case 68:
			this.A = (WrapPanel)P_1;
			break;
		case 69:
			this.j = (Button)P_1;
			this.j.Click += OnPreset;
			break;
		case 70:
			this.K = (Button)P_1;
			this.K.Click += OnPreset;
			break;
		case 71:
			this.k = (Button)P_1;
			this.k.Click += OnPreset;
			break;
		case 72:
			this.L = (Button)P_1;
			this.L.Click += OnPreset;
			break;
		case 73:
			this.b = (StackPanel)P_1;
			break;
		case 74:
			((Button)P_1).Click += OnNextMonth;
			break;
		case 75:
			((Button)P_1).Click += OnPreviousMonth;
			break;
		case 76:
			this.J = (TextBlock)P_1;
			break;
		case 77:
			this.A = (UniformGrid)P_1;
			break;
		case 78:
			this.a = (UniformGrid)P_1;
			break;
		case 79:
			this.a = (Border)P_1;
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
		case 40:
			((Grid)P_1).MouseLeftButtonDown += OnTileDown;
			((Grid)P_1).MouseMove += OnTileMove;
			((Grid)P_1).MouseLeave += OnTileMove;
			((Grid)P_1).MouseLeftButtonUp += OnTileUp;
			break;
		case 41:
			((Button)P_1).Click += OnCopyImage;
			break;
		case 42:
			((Button)P_1).Click += OnRemoveImage;
			break;
		case 46:
			((Button)P_1).Click += OnRemoveItem;
			break;
		case 43:
		case 44:
		case 45:
			break;
		}
	}

	void IStyleConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		this.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void A(object? _, NotifyCollectionChangedEventArgs P_1)
	{
		F();
		if (P_1.Action == NotifyCollectionChangedAction.Add && base.IsLoaded)
		{
			A(P_1.NewStartingIndex);
		}
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		this.m_A.Stop();
		K();
	}

	[CompilerGenerated]
	private void A(object P_0, KeyEventArgs P_1)
	{
		OnKey(P_1);
	}
}

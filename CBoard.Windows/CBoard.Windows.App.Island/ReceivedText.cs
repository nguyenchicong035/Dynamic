using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Navigation;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using a;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class ReceivedText : UserControl, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static RequestNavigateEventHandler A;

		internal void A(object P_0, RequestNavigateEventArgs P_1)
		{
			ReceivedText.A(P_1.Uri);
		}
	}

	private const double m_A = 20.9;

	private const double m_a = 28.0;

	private static readonly Regex m_A = new Regex(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiY(), RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private Uri? m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private double m_B = 170.0;

	[CompilerGenerated]
	private TextShape m_A;

	[CompilerGenerated]
	private string m_A = string.Empty;

	internal Border A;

	internal RichTextBox A;

	internal StackPanel A;

	internal TextBlock A;

	internal Button A;

	internal TextBlock a;

	internal TextBlock B;

	internal Border a;

	internal StackPanel a;

	internal Border B;

	internal TextBlock b;

	internal TextBlock C;

	private bool m_A;

	public double MaxTextHeight
	{
		[CompilerGenerated]
		get
		{
			return this.m_B;
		}
		[CompilerGenerated]
		set
		{
			this.m_B = num;
		}
	}

	public TextShape Shape
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = textShape;
		}
	}

	public string CopyText
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = text;
		}
	}

	public event Action? CopyAllRequested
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

	public ReceivedText()
	{
		InitializeComponent();
	}

	public static TextShape A(string P_0)
	{
		if (a(P_0) == null)
		{
			if ((object)IslandWindow.T(P_0) == null)
			{
				return TextShape.Lines;
			}
			return TextShape.Link;
		}
		return TextShape.Code;
	}

	public static string? a(string P_0)
	{
		Match match = Regex.Match(P_0.Trim(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiv());
		string text = (match.Success ? (match.Groups[1].Value + match.Groups[2].Value) : null);
		if (text != null)
		{
			int length = text.Length;
			if (length >= 4 && length <= 8)
			{
				return text;
			}
		}
		return null;
	}

	public static int B(string P_0)
	{
		return P_0.TrimEnd('\r', '\n').Split('\n').Length;
	}

	public void A(string P_0, string P_1)
	{
		Shape = A(P_0);
		this.A.Visibility = ((Shape != TextShape.Lines) ? Visibility.Collapsed : Visibility.Visible);
		this.A.Visibility = ((Shape != TextShape.Link) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((Shape != TextShape.Code) ? Visibility.Collapsed : Visibility.Visible);
		this.B.Visibility = Visibility.Collapsed;
		base.Visibility = Visibility.Visible;
		CopyText = P_0;
		switch (Shape)
		{
		case TextShape.Code:
		{
			string text = (CopyText = a(P_0));
			c(text);
			break;
		}
		case TextShape.Link:
			this.m_A = IslandWindow.T(P_0);
			this.a.Text = this.m_A.Host;
			this.B.Text = this.m_A.AbsoluteUri.Substring(this.m_A.GetLeftPart(UriPartial.Authority).Length);
			this.A.ToolTip = global::a.A.Text_OpenLink + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + this.m_A.AbsoluteUri;
			AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Text_LinkLabel, this.m_A.Host));
			break;
		default:
			C(P_0);
			AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Text_FromLabel, P_1, B(P_0)));
			break;
		}
	}

	public void b(string? P_0)
	{
		Border border = this.A;
		Button button = this.A;
		Visibility visibility = (this.a.Visibility = Visibility.Collapsed);
		Visibility visibility3 = (button.Visibility = visibility);
		border.Visibility = visibility3;
		this.B.Visibility = Visibility.Visible;
		this.b.Text = global::a.A.Text_Expired;
		this.C.Text = ((P_0 == null) ? global::a.A.Text_ExpiredAskSender : global::a.A.A(global::a.A.Text_ExpiredAsk, P_0));
		AutomationProperties.SetName(this.B, global::a.A.Text_Expired);
		CopyText = string.Empty;
	}

	private void C(string P_0)
	{
		Paragraph paragraph = new Paragraph
		{
			LineHeight = 20.9,
			LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
			Margin = new Thickness(0.0)
		};
		string[] array = P_0.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFl(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq()).TrimEnd('\n').Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			if (i > 0)
			{
				paragraph.Inlines.Add(new LineBreak());
			}
			int num = 0;
			foreach (Match item in ReceivedText.m_A.Matches(array[i]))
			{
				string text = item.Value.TrimEnd('.', ',', ';', ':', '!', '?', ')', ']', '}', '\'', '"');
				InlineCollection inlines = paragraph.Inlines;
				string obj = array[i];
				int num2 = num;
				inlines.Add(new Run(obj.Substring(num2, item.Index - num2)));
				if (Uri.TryCreate(text, UriKind.Absolute, out Uri result))
				{
					Hyperlink hyperlink = new Hyperlink(new Run(text))
					{
						NavigateUri = result,
						ToolTip = global::a.A.Text_OpenLink,
						Cursor = Cursors.Hand,
						Focusable = true
					};
					hyperlink.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiW());
					hyperlink.RequestNavigate += delegate(object obj2, RequestNavigateEventArgs e)
					{
						A(e.Uri);
					};
					paragraph.Inlines.Add(hyperlink);
				}
				else
				{
					paragraph.Inlines.Add(new Run(text));
				}
				num = item.Index + text.Length;
			}
			paragraph.Inlines.Add(new Run(array[i].Substring(num)));
		}
		paragraph.Margin = new Thickness(9.0, 7.0, 1.0, 7.0);
		this.A.Document = new FlowDocument(paragraph)
		{
			FontFamily = base.FontFamily,
			FontSize = 13.5,
			TextAlignment = TextAlignment.Left
		};
		this.A.MaxHeight = MaxTextHeight;
		this.A.ScrollToHome();
	}

	private void c(string P_0)
	{
		this.a.Children.Clear();
		for (int i = 0; i < P_0.Length; i++)
		{
			int num = ((i > 0 && P_0.Length > 4 && i % 3 == 0) ? 6 : 0);
			TextBlock textBlock = new TextBlock
			{
				Text = P_0[i].ToString(),
				FontSize = 32.0,
				FontWeight = FontWeights.ExtraBold,
				Margin = new Thickness(2.2 + (double)num, 0.0, 2.2, 0.0)
			};
			Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			this.a.Children.Add(textBlock);
		}
		AutomationProperties.SetName(this.a, global::a.A.A(global::a.A.Text_CodeLabel, string.Join(' ', P_0.ToCharArray())));
	}

	private void OnBodyScroll(object sender, ScrollChangedEventArgs e)
	{
		double num = e.ExtentHeight - e.VerticalOffset - e.ViewportHeight;
		bool flag = num > 1.0;
		this.A.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			this.A.Text = global::a.A.A(global::a.A.Text_MoreLines, (int)Math.Ceiling(num / 20.9));
		}
		double actualHeight = this.A.ActualHeight;
		this.A.OpacityMask = ((flag && actualHeight > 28.0) ? new LinearGradientBrush(new GradientStopCollection
		{
			new GradientStop(Colors.Black, 0.0),
			new GradientStop(Colors.Black, 1.0 - 28.0 / actualHeight),
			new GradientStop(Colors.Transparent, 1.0)
		}, 90.0) : null);
	}

	private void OnBodyKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.C && (Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.None)
		{
			e.Handled = true;
			if (sender == this.A && !this.A.Selection.IsEmpty)
			{
				global::c.a.A(this.A.Selection.Text);
			}
			else
			{
				this.m_A?.Invoke();
			}
		}
	}

	private void OnBodyFocus(object sender, DependencyPropertyChangedEventArgs e)
	{
		this.A.BorderThickness = new Thickness((this.A.IsKeyboardFocusWithin && InputManager.Current.MostRecentInputDevice is KeyboardDevice) ? 2 : 0);
	}

	private void OnLinkClick(object sender, RoutedEventArgs e)
	{
		Uri uri = this.m_A;
		if ((object)uri != null)
		{
			A(uri);
		}
	}

	private void OnLinkHover(object sender, MouseEventArgs e)
	{
		this.a.TextDecorations = (this.A.IsMouseOver ? TextDecorations.Underline : null);
	}

	private static void A(Uri P_0)
	{
		string scheme = P_0.Scheme;
		if ((!(scheme == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiw()) && !(scheme == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiX())) || 1 == 0)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(P_0.AbsoluteUri)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_A)
		{
			this.m_A = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aix(), UriKind.Relative);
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
			this.A = (Border)P_1;
			break;
		case 2:
			this.A = (RichTextBox)P_1;
			this.A.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler(OnBodyScroll));
			this.A.PreviewKeyDown += OnBodyKeyDown;
			this.A.IsKeyboardFocusWithinChanged += OnBodyFocus;
			break;
		case 3:
			this.A = (StackPanel)P_1;
			break;
		case 4:
			this.A = (TextBlock)P_1;
			break;
		case 5:
			this.A = (Button)P_1;
			this.A.Click += OnLinkClick;
			this.A.MouseEnter += OnLinkHover;
			this.A.MouseLeave += OnLinkHover;
			break;
		case 6:
			this.a = (TextBlock)P_1;
			break;
		case 7:
			this.B = (TextBlock)P_1;
			break;
		case 8:
			this.a = (Border)P_1;
			this.a.PreviewKeyDown += OnBodyKeyDown;
			break;
		case 9:
			this.a = (StackPanel)P_1;
			break;
		case 10:
			this.B = (Border)P_1;
			break;
		case 11:
			this.b = (TextBlock)P_1;
			break;
		case 12:
			this.C = (TextBlock)P_1;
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

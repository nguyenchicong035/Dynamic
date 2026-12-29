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
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Recording;
using a;

namespace CBoard.Windows.App.Island;

internal sealed class RecordSetupPanel : UserControl, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static RoutedEventHandler A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			C();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public RecordSetupPanel A;

		public bool A;

		public g A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_A = null;
			if (this.A)
			{
				this.A.m_A?.A(this.A);
			}
			else
			{
				this.A.m_A?.a(this.A);
			}
			this.A.B();
			this.A.m_A?.Invoke();
		}
	}

	internal const string A = "M12 3a3 3 0 0 0-3 3v6a3 3 0 0 0 6 0V6a3 3 0 0 0-3-3zM5 11a7 7 0 0 0 14 0M12 18v3";

	internal const string a = "M12 3a3 3 0 0 0-3 3v6a3 3 0 0 0 6 0V6a3 3 0 0 0-3-3zM5 11a7 7 0 0 0 14 0M12 18v3M3 3l18 18";

	internal const string B = "M11 5L6 9H3v6h3l5 4zM15.5 8.5a5 5 0 0 1 0 7M18.5 5.5a9 9 0 0 1 0 13";

	internal const string b = "M11 5L6 9H3v6h3l5 4zM22 9l-6 6M16 9l6 6";

	private static readonly double[] m_A = new double[12]
	{
		5.0, 9.0, 13.0, 8.0, 11.0, 6.0, 12.0, 7.0, 10.0, 4.0,
		9.0, 6.0
	};

	private static readonly Brush m_A = A(Color.FromRgb(48, 209, 88));

	private static readonly Brush m_a = A(Color.FromRgb(127, 166, 245));

	private readonly DispatcherTimer m_A;

	private readonly DateTime m_A = DateTime.UtcNow;

	private H? m_A;

	private I? m_A;

	private bool? m_A;

	private bool m_A;

	private double m_A;

	private double m_a;

	[CompilerGenerated]
	private Action? m_A;

	internal StackPanel A;

	internal RadioButton A;

	internal RadioButton a;

	internal TextBlock A;

	internal Button A;

	internal TextBlock a;

	internal Button a;

	internal TextBlock B;

	internal Border A;

	internal CheckBox A;

	internal Border a;

	internal Path A;

	internal TextBlock b;

	internal StackPanel a;

	internal Button B;

	internal StackPanel B;

	internal TextBlock C;

	internal Border B;

	internal CheckBox a;

	internal Border b;

	internal Path a;

	internal TextBlock c;

	internal Button b;

	internal StackPanel b;

	internal CheckBox B;

	internal TextBlock D;

	internal Border C;

	internal TextBlock d;

	internal StackPanel C;

	private bool m_a;

	public double ExtraHeight
	{
		get
		{
			bool? flag = this.m_A;
			int num;
			if (flag.HasValue)
			{
				bool valueOrDefault = flag == true;
				H h = this.m_A;
				if (h != null)
				{
					num = 46 + 36 * A(h, valueOrDefault).Count;
					goto IL_0037;
				}
			}
			num = 0;
			goto IL_0037;
			IL_0037:
			return num;
		}
	}

	public event Action? HeightChanged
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

	public RecordSetupPanel()
	{
		InitializeComponent();
		A(this.B);
		A(this.b);
		this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(50L), DispatcherPriority.Render, delegate
		{
			b();
		}, base.Dispatcher);
		this.m_A.Stop();
	}

	public void A(H P_0, I P_1)
	{
		this.m_A = P_0;
		this.m_A = P_1;
		B();
		if (!this.m_A.IsEnabled)
		{
			this.m_A.Start();
		}
	}

	public void A()
	{
		this.m_A.Stop();
		this.m_A = null;
		this.m_A = null;
		this.m_A = null;
	}

	public void a()
	{
		this.m_A?.Start();
	}

	private static Brush A(Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	private static List<g> A(H P_0, bool P_1)
	{
		return (P_1 ? P_0.Mics : P_0.Speakers).ToList();
	}

	private void A(StackPanel P_0)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Bottom
		};
		double[] array = RecordSetupPanel.m_A;
		foreach (double height in array)
		{
			stackPanel.Children.Add(new Border
			{
				Width = 3.0,
				Height = height,
				Margin = new Thickness(0.0, 0.0, 2.0, 0.0),
				CornerRadius = new CornerRadius(2.0),
				VerticalAlignment = VerticalAlignment.Bottom,
				RenderTransformOrigin = new Point(0.5, 1.0),
				RenderTransform = new ScaleTransform(1.0, 0.25)
			});
		}
		P_0.Children.Add(stackPanel);
		TextBlock textBlock = new TextBlock
		{
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
			FontSize = 11.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		P_0.Children.Add(textBlock);
	}

	private void B()
	{
		H h = this.m_A;
		if (h != null)
		{
			I i = this.m_A;
			if ((object)i != null)
			{
				this.m_A = true;
				this.A.Text = global::a.A.RecSetup_Title;
				this.A.Content = global::a.A.Rec_Area_Screen;
				this.a.Content = global::a.A.Rec_Area_Region;
				AutomationProperties.SetName(this.A, global::a.A.Rec_Area);
				this.A.IsChecked = i.Area == RecordingArea.Screen;
				this.a.IsChecked = i.Area == RecordingArea.Region;
				this.a.Content = global::a.A.RecSetup_Cancel;
				this.a.Text = global::a.A.RecSetup_Start;
				AutomationProperties.SetName(this.A, global::a.A.RecSetup_Start);
				D.Text = global::a.A.Rec_HighlightCursor;
				this.B.IsChecked = i.HighlightCursor;
				this.B.IsEnabled = i.IncludeCursor;
				this.B.ToolTip = global::a.A.Rec_HighlightCursorHint;
				AutomationProperties.SetName(this.B, global::a.A.Rec_HighlightCursor);
				bool flag = h.MicState == MicState.Ok;
				this.b.Text = global::a.A.RecSetup_Mic;
				A(this.A, this.a, this.A, this.A, this.B, this.B, h.MicOn, h.MicOn ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiZ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiy(), this.m_A == true);
				this.A.IsEnabled = flag;
				AutomationProperties.SetName(this.A, global::a.A.RecSetup_MicSwitch);
				this.a.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
				this.B.Content = h.Mic?.Name ?? string.Empty;
				AutomationProperties.SetName(this.B, global::a.A.A(global::a.A.RecSetup_MicSource, h.Mic?.Name ?? string.Empty));
				A(h.MicState);
				c.Text = global::a.A.RecSetup_System;
				A(this.B, this.b, this.a, this.a, this.b, this.b, h.SystemOn, h.SystemOn ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJA() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiz(), this.m_A == false);
				AutomationProperties.SetName(this.a, global::a.A.RecSetup_SystemSwitch);
				string text = h.Speaker?.Name ?? global::a.A.RecSetup_AllSound;
				this.b.Content = text;
				this.b.IsEnabled = h.Speakers.Count > 0;
				AutomationProperties.SetName(this.b, global::a.A.A(global::a.A.RecSetup_SystemSource, text));
				TextBlock textBlock = this.B;
				bool micOn = h.MicOn;
				bool systemOn = h.SystemOn;
				string text2 = (micOn ? ((!systemOn) ? global::a.A.RecSetup_RecordsMic : global::a.A.RecSetup_RecordsBoth) : ((!systemOn) ? global::a.A.RecSetup_VideoOnly : global::a.A.RecSetup_RecordsSystem));
				textBlock.Text = text2;
				A(h);
				this.m_A = false;
			}
		}
	}

	private static void A(Border P_0, Border P_1, Path P_2, CheckBox P_3, Button P_4, StackPanel P_5, bool P_6, string P_7, bool P_8)
	{
		P_3.IsChecked = P_6;
		P_0.BorderThickness = new Thickness(P_8 ? 1.5 : 0.0);
		P_0.BorderBrush = RecordSetupPanel.m_a;
		P_4.Tag = (P_8 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDu() : null);
		if (P_6)
		{
			P_1.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJa());
			P_2.Stroke = Brushes.White;
		}
		else
		{
			P_1.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			P_2.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		}
		P_2.Data = Geometry.Parse(P_7);
		double opacity = (P_5.Opacity = (P_6 ? 1.0 : 0.45));
		P_4.Opacity = opacity;
		((TextBlock)P_5.Children[1]).Text = (P_6 ? string.Empty : global::a.A.RecSetup_Off);
	}

	private void A(MicState P_0)
	{
		this.C.Inlines.Clear();
		this.C.Visibility = ((P_0 == MicState.Ok) ? Visibility.Collapsed : Visibility.Visible);
		switch (P_0)
		{
		case MicState.None:
			this.C.Inlines.Add(global::a.A.RecSetup_NoMic);
			break;
		case MicState.Blocked:
		{
			this.C.Inlines.Add(global::a.A.RecSetup_MicBlocked + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
			Hyperlink hyperlink = new Hyperlink(new Run(global::a.A.RecSetup_OpenPrivacy))
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJB())
			};
			hyperlink.Click += delegate
			{
				C();
			};
			this.C.Inlines.Add(hyperlink);
			break;
		}
		}
	}

	private void A(H P_0)
	{
		Border border = this.C;
		bool? flag = this.m_A;
		border.Visibility = ((!flag.HasValue) ? Visibility.Collapsed : Visibility.Visible);
		this.C.Children.Clear();
		flag = this.m_A;
		if (!flag.HasValue)
		{
			return;
		}
		bool valueOrDefault = flag == true;
		d.Text = (valueOrDefault ? global::a.A.RecSetup_RecordFrom : global::a.A.RecSetup_RecordPlayingOn);
		AutomationProperties.SetName(this.C, d.Text);
		g g = (valueOrDefault ? P_0.Mic : P_0.Speaker);
		foreach (g item in A(P_0, valueOrDefault))
		{
			this.C.Children.Add(A(item, item == g, valueOrDefault));
		}
	}

	private Button A(g P_0, bool P_1, bool P_2)
	{
		Border border = new Border
		{
			Width = 14.0,
			Height = 14.0,
			CornerRadius = new CornerRadius(7.0),
			BorderThickness = new Thickness(P_1 ? 4.5 : 1.5),
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		border.SetResourceReference(Border.BorderBrushProperty, P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJa() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		TextBlock textBlock = new TextBlock
		{
			Text = (P_0.IsDefault ? global::a.A.RecSetup_Default : string.Empty),
			FontSize = 11.0,
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		TextBlock element = new TextBlock
		{
			Text = P_0.Name,
			TextTrimming = TextTrimming.CharacterEllipsis,
			VerticalAlignment = VerticalAlignment.Center
		};
		DockPanel dockPanel = new DockPanel();
		DockPanel.SetDock(border, Dock.Left);
		DockPanel.SetDock(textBlock, Dock.Right);
		dockPanel.Children.Add(border);
		dockPanel.Children.Add(textBlock);
		dockPanel.Children.Add(element);
		Button obj = new Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJb()),
			Content = dockPanel,
			Tag = (P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CH() : null),
			HorizontalContentAlignment = HorizontalAlignment.Stretch
		};
		AutomationProperties.SetName(obj, P_0.IsDefault ? (P_0.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.RecSetup_Default) : P_0.Name);
		obj.Click += delegate
		{
			this.m_A = null;
			if (P_2)
			{
				this.m_A?.A(P_0);
			}
			else
			{
				this.m_A?.a(P_0);
			}
			B();
			this.m_A?.Invoke();
		};
		return obj;
	}

	private void b()
	{
		H h = this.m_A;
		if (h != null)
		{
			this.m_A = A(this.m_A, h.A());
			this.m_a = A(this.m_a, h.a());
			double totalSeconds = (DateTime.UtcNow - this.m_A).TotalSeconds;
			A(this.B, h.MicOn, this.m_A, totalSeconds);
			A(this.b, h.SystemOn, this.m_a, totalSeconds);
		}
	}

	private static void A(StackPanel P_0, bool P_1, double P_2, double P_3)
	{
		StackPanel stackPanel = (StackPanel)P_0.Children[0];
		for (int i = 0; i < stackPanel.Children.Count; i++)
		{
			Border border = (Border)stackPanel.Children[i];
			border.Height = (P_1 ? RecordSetupPanel.m_A[i] : 3.0);
			if (P_1)
			{
				border.Background = RecordSetupPanel.m_A;
			}
			else
			{
				border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			}
			double num = 0.6 + 0.4 * Math.Sin(P_3 * Math.PI * 2.0 / 1.4 + (double)i * 0.8);
			((ScaleTransform)border.RenderTransform).ScaleY = ((!P_1) ? 1.0 : ((!Motion.Enabled) ? 1.0 : (0.25 + 0.75 * Math.Min(1.0, P_2 * 1.4) * num)));
		}
	}

	private static void C()
	{
		try
		{
			Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJC())
			{
				UseShellExecute = true
			});
		}
		catch (Win32Exception)
		{
		}
	}

	private void A(bool P_0)
	{
		this.m_A = ((this.m_A == P_0) ? ((bool?)null) : new bool?(P_0));
		B();
		this.m_A?.Invoke();
	}

	private void OnAreaChecked(object sender, RoutedEventArgs e)
	{
		if (!this.m_A)
		{
			this.m_A?.PickArea((sender == this.a) ? RecordingArea.Region : RecordingArea.Screen);
		}
	}

	private void OnMicSwitch(object sender, RoutedEventArgs e)
	{
		if (!this.m_A)
		{
			this.m_A?.A(this.A.IsChecked == true);
		}
	}

	private void OnHighlightSwitch(object sender, RoutedEventArgs e)
	{
		if (!this.m_A)
		{
			this.m_A?.SetHighlightCursor(this.B.IsChecked == true);
		}
	}

	private void OnSysSwitch(object sender, RoutedEventArgs e)
	{
		if (!this.m_A)
		{
			this.m_A?.a(this.a.IsChecked == true);
		}
	}

	private void OnMicDevice(object sender, RoutedEventArgs e)
	{
		A(true);
	}

	private void OnSysDevice(object sender, RoutedEventArgs e)
	{
		A(false);
	}

	private void OnStart(object sender, RoutedEventArgs e)
	{
		this.m_A?.Start();
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		this.m_A?.Cancel();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJc(), UriKind.Relative);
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
			this.A = (StackPanel)P_1;
			break;
		case 2:
			this.A = (RadioButton)P_1;
			this.A.Checked += OnAreaChecked;
			break;
		case 3:
			this.a = (RadioButton)P_1;
			this.a.Checked += OnAreaChecked;
			break;
		case 4:
			this.A = (TextBlock)P_1;
			break;
		case 5:
			this.A = (Button)P_1;
			this.A.Click += OnStart;
			break;
		case 6:
			this.a = (TextBlock)P_1;
			break;
		case 7:
			this.a = (Button)P_1;
			this.a.Click += OnCancel;
			break;
		case 8:
			this.B = (TextBlock)P_1;
			break;
		case 9:
			this.A = (Border)P_1;
			break;
		case 10:
			this.A = (CheckBox)P_1;
			this.A.Checked += OnMicSwitch;
			this.A.Unchecked += OnMicSwitch;
			break;
		case 11:
			this.a = (Border)P_1;
			break;
		case 12:
			this.A = (Path)P_1;
			break;
		case 13:
			this.b = (TextBlock)P_1;
			break;
		case 14:
			this.a = (StackPanel)P_1;
			break;
		case 15:
			this.B = (Button)P_1;
			this.B.Click += OnMicDevice;
			break;
		case 16:
			this.B = (StackPanel)P_1;
			break;
		case 17:
			this.C = (TextBlock)P_1;
			break;
		case 18:
			this.B = (Border)P_1;
			break;
		case 19:
			this.a = (CheckBox)P_1;
			this.a.Checked += OnSysSwitch;
			this.a.Unchecked += OnSysSwitch;
			break;
		case 20:
			this.b = (Border)P_1;
			break;
		case 21:
			this.a = (Path)P_1;
			break;
		case 22:
			c = (TextBlock)P_1;
			break;
		case 23:
			this.b = (Button)P_1;
			this.b.Click += OnSysDevice;
			break;
		case 24:
			this.b = (StackPanel)P_1;
			break;
		case 25:
			this.B = (CheckBox)P_1;
			this.B.Checked += OnHighlightSwitch;
			this.B.Unchecked += OnHighlightSwitch;
			break;
		case 26:
			D = (TextBlock)P_1;
			break;
		case 27:
			this.C = (Border)P_1;
			break;
		case 28:
			d = (TextBlock)P_1;
			break;
		case 29:
			this.C = (StackPanel)P_1;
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

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		b();
	}

	[CompilerGenerated]
	internal static double A(double P_0, float P_1)
	{
		return Math.Max(Math.Sqrt(P_1), P_0 * 0.8);
	}
}

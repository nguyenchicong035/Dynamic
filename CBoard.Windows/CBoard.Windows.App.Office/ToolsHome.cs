using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Views;
using CBoard.Windows.Office.Jobs;
using a;
using b;

namespace CBoard.Windows.App.Office;

internal sealed class ToolsHome : UserControl, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<global::a.u, string> A;

		public static Action A;

		internal string A(global::a.u P_0)
		{
			return P_0.Group;
		}

		internal void A()
		{
			global::b.Z.A();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public string A;

		public ToolsHome A;

		internal void A()
		{
			this.A.m_A.Remove(this.A);
			this.A.A();
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public global::a.u A;

		public ToolsHome A;

		internal void A()
		{
			this.A.A(this.A.Id);
		}

		internal bool A(string P_0)
		{
			return !global::a.V.A(this.A.Id, new global::A.f<string>(P_0));
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public ToolsHome A;

		public OfficeJob A;

		internal void A(global::a.m P_0)
		{
			this.A.A(this.A.Id);
		}
	}

	private readonly ToolsHost m_A;

	private readonly List<string> m_A = new List<string>();

	private readonly Dictionary<Guid, global::a.m> m_A = new Dictionary<Guid, global::a.m>();

	private bool m_A;

	private readonly List<UniformGrid> m_A = new List<UniformGrid>();

	private readonly Dictionary<string, (Button Tile, global::a.u Tool, ContentControl Line, PremiumBadge Badge)> m_A = new Dictionary<string, (Button, global::a.u, ContentControl, PremiumBadge)>();

	private string? m_A;

	private bool m_a;

	internal ScrollViewer A;

	internal Grid A;

	internal StackPanel A;

	internal Border A;

	internal Rectangle A;

	internal StackPanel a;

	internal ContentControl A;

	internal StackPanel B;

	internal TextBlock A;

	internal TextBlock a;

	internal StackPanel b;

	private bool m_B;

	private int TileColumns
	{
		get
		{
			double actualWidth = this.B.ActualWidth;
			if (!(actualWidth > 0.0) || !(actualWidth < 620.0))
			{
				return 3;
			}
			return 2;
		}
	}

	internal IReadOnlyList<string> Files => this.m_A;

	internal ToolsHome(ToolsHost host)
	{
		InitializeComponent();
		this.m_A = host;
		this.B.SizeChanged += delegate
		{
			foreach (UniformGrid item in this.m_A)
			{
				item.Columns = TileColumns;
			}
		};
		A();
	}

	internal void A(IEnumerable<string> P_0, bool P_1 = false)
	{
		if (P_1 || this.m_a)
		{
			this.m_A.Clear();
		}
		this.m_a = false;
		foreach (string item in P_0)
		{
			if (!Directory.Exists(item) && !this.m_A.Contains<string>(item, StringComparer.OrdinalIgnoreCase))
			{
				this.m_A.Add(item);
			}
		}
		A();
	}

	internal void A()
	{
		this.A.Text = global::a.A.Tools_Recent;
		this.a.Text = global::a.A.Tools_Empty;
		this.a.Children.Clear();
		if (this.m_A.Count == 0)
		{
			DockPanel dockPanel = new DockPanel();
			Button element = global::a.Z.A(global::a.A.Tools_Choose, b, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN(), false);
			DockPanel.SetDock(element, Dock.Right);
			dockPanel.Children.Add(element);
			dockPanel.Children.Add(global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acx(), 48.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), 22.0, 2.0));
			StackPanel stackPanel = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Drop, 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
			stackPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Formats, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
			dockPanel.Children.Add(stackPanel);
			this.a.Children.Add(dockPanel);
		}
		else
		{
			string[] array = this.m_A.ToArray();
			foreach (string A in array)
			{
				DockPanel dockPanel2 = new DockPanel
				{
					Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
				};
				Button element2 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaV(), delegate
				{
					this.m_A.Remove(A);
					this.A();
				}, global::a.A.Tools_Remove);
				AutomationProperties.SetName(element2, global::a.A.Tools_Remove + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + System.IO.Path.GetFileName(A));
				DockPanel.SetDock(element2, Dock.Right);
				dockPanel2.Children.Add(element2);
				dockPanel2.Children.Add(global::a.Z.A(A));
				StackPanel stackPanel2 = new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center
				};
				stackPanel2.Children.Add(global::a.Z.A(System.IO.Path.GetFileName(A), 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold));
				stackPanel2.Children.Add(global::a.Z.A(global::a.Z.a(A), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
				dockPanel2.Children.Add(stackPanel2);
				this.a.Children.Add(dockPanel2);
			}
			this.a.Children.Add(global::a.Z.A((this.m_A.Count == 1) ? global::a.A.Tools_PickTool : global::a.A.Tools_PickToolMany, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null));
		}
		this.B.Children.Clear();
		this.m_A.Clear();
		this.m_A.Clear();
		UniformGrid uniformGrid = new UniformGrid
		{
			Columns = 2,
			Margin = new Thickness(-6.0, 0.0, -6.0, 0.0)
		};
		foreach (IGrouping<string, global::a.u> item in from P_0 in global::a.V.All
			group P_0 by P_0.Group)
		{
			StackPanel stackPanel3 = new StackPanel
			{
				Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
			};
			stackPanel3.Children.Add(global::a.Z.A(item.Key, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), FontWeights.SemiBold));
			UniformGrid uniformGrid2 = new UniformGrid
			{
				Columns = ((item.Count() == 1) ? 1 : TileColumns),
				Margin = new Thickness(-5.0, 10.0, -5.0, 0.0)
			};
			if (item.Count() > 1)
			{
				this.m_A.Add(uniformGrid2);
			}
			foreach (global::a.u A2 in item)
			{
				bool flag = global::a.V.A(A2.Id, this.m_A);
				Button button = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), delegate
				{
					this.A(A2.Id);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acY(), false);
				button.IsEnabled = flag;
				button.HorizontalAlignment = HorizontalAlignment.Stretch;
				button.Margin = new Thickness(5.0, 0.0, 5.0, 10.0);
				DockPanel dockPanel3 = new DockPanel();
				dockPanel3.Children.Add(global::a.Z.A(A2.Icon, 36.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()));
				StackPanel stackPanel4 = new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center
				};
				TextBlock textBlock = global::a.Z.A(A2.Name, 14.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
				textBlock.TextWrapping = TextWrapping.NoWrap;
				textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
				stackPanel4.Children.Add(textBlock);
				ContentControl contentControl = new ContentControl
				{
					Content = ToolsHome.A(A2),
					Focusable = false,
					IsTabStop = false
				};
				stackPanel4.Children.Add(contentControl);
				dockPanel3.Children.Add(stackPanel4);
				button.Content = dockPanel3;
				string path = this.m_A.FirstOrDefault((string P_0) => !global::a.V.A(A2.Id, new global::A.f<string>(P_0))) ?? this.m_A.FirstOrDefault() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
				AutomationProperties.SetName(button, flag ? (A2.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + A2.Description) : global::a.A.A(global::a.A.Tools_CantUse, A2.Name, System.IO.Path.GetFileName(path)));
				button.ToolTip = AutomationProperties.GetName(button);
				if (global::b.Z.A(A2.Id))
				{
					stackPanel4.Margin = new Thickness(0.0, 0.0, 16.0, 0.0);
					PremiumBadge premiumBadge = new PremiumBadge
					{
						Width = 18.0,
						Height = 17.0,
						Still = true,
						HorizontalAlignment = HorizontalAlignment.Right,
						VerticalAlignment = VerticalAlignment.Top,
						Margin = new Thickness(0.0, -2.0, -4.0, 0.0)
					};
					button.Content = null;
					button.Content = new Grid
					{
						Children = 
						{
							(UIElement)dockPanel3,
							(UIElement)premiumBadge
						}
					};
					this.m_A[A2.Id] = (button, A2, contentControl, premiumBadge);
				}
				uniformGrid2.Children.Add(button);
			}
			stackPanel3.Children.Add(uniformGrid2);
			if (item.Count() == 1)
			{
				stackPanel3.Margin = new Thickness(6.0, 0.0, 6.0, 14.0);
				uniformGrid.Children.Add(stackPanel3);
			}
			else
			{
				this.B.Children.Add(stackPanel3);
			}
		}
		this.B.Children.Add(uniformGrid);
		a();
		foreach (global::a.m value in this.m_A.Values)
		{
			value.a();
		}
		this.A(false);
		double num = 0.0;
		foreach (FrameworkElement child in this.B.Children)
		{
			global::a.Z.A(child, 0.0, 12.0, 500.0, num);
			num += 40.0;
		}
	}

	internal void a()
	{
		bool limited = global::b.Z.Limited;
		DateTimeOffset now = DateTimeOffset.Now;
		this.A.Content = (limited ? A(now) : null);
		this.A.Visibility = ((!limited) ? Visibility.Collapsed : Visibility.Visible);
		foreach (KeyValuePair<string, (Button, global::a.u, ContentControl, PremiumBadge)> item in this.m_A)
		{
			item.Deconstruct(out var key, out var value);
			(Button, global::a.u, ContentControl, PremiumBadge) tuple = value;
			string text = key;
			var (button, u, contentControl, _) = tuple;
			tuple.Item4.Visibility = ((!limited) ? Visibility.Collapsed : Visibility.Visible);
			bool flag = global::b.Z.a(text);
			bool offline = global::b.Z.Offline;
			bool flag2 = this.m_A == text;
			FrameworkElement frameworkElement = ((!limited || !(flag || offline || flag2)) ? ((FrameworkElement)A(u)) : ((FrameworkElement)(flag2 ? A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acZ(), global::a.A.Tools_Checking, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()) : (offline ? A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acy(), global::a.A.Tools_NeedsConnection, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()) : A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCw(), global::a.A.A(global::a.A.Tools_FreeAgain, global::b.Z.A(now, true)), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abH())))));
			if (!object.Equals((contentControl.Content as FrameworkElement)?.Tag, frameworkElement.Tag))
			{
				contentControl.Content = frameworkElement;
				global::a.Z.A(frameworkElement, 0.0, 0.0, 200.0);
			}
			if (button.IsEnabled)
			{
				string text2 = ((!limited) ? (u.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + u.Description) : (flag2 ? (u.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Tools_CheckingFull) : (offline ? global::a.A.A(global::a.A.Tools_PremiumOfflineName, u.Name) : (flag ? global::a.A.A(global::a.A.Tools_PremiumUsedName, u.Name, global::b.Z.A(now)) : global::a.A.A(global::a.A.Tools_PremiumLeftName, u.Name, u.Description)))));
				AutomationProperties.SetName(button, text2);
				button.ToolTip = text2;
			}
		}
	}

	private static TextBlock A(global::a.u P_0)
	{
		TextBlock textBlock = global::a.Z.A(P_0.Description, 12.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock.MaxHeight = 32.0;
		textBlock.LineHeight = 16.0;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.Tag = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acz();
		return textBlock;
	}

	private static StackPanel A(string P_0, string P_1, string P_2)
	{
		FrameworkElement element = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acZ()) ? global::a.Z.A(P_2, 12.0) : global::a.Z.A(P_0, P_2, 12.0, 2.0));
		TextBlock textBlock = global::a.Z.A(P_1, 12.0, P_2, FontWeights.SemiBold);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children = 
			{
				(UIElement)element,
				(UIElement)textBlock
			},
			Tag = P_0 + P_1
		};
	}

	private FrameworkElement A(DateTimeOffset P_0)
	{
		if (global::b.Z.Offline)
		{
			Button element = global::a.Z.A(global::a.A.Tools_TryAgain, delegate
			{
				global::b.Z.A();
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true);
			DockPanel.SetDock(element, Dock.Right);
			TextBlock textBlock = global::a.Z.A(global::a.A.Tools_FreeOffline, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ(), null);
			textBlock.Margin = new Thickness(10.0, 0.0, 10.0, 0.0);
			Border border = new Border();
			border.CornerRadius = new CornerRadius(14.0);
			border.Padding = new Thickness(14.0, 10.0, 10.0, 10.0);
			border.Child = new DockPanel
			{
				Children = 
				{
					(UIElement)element,
					(UIElement)global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acy(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), 18.0, 2.0, 0.0),
					(UIElement)textBlock
				}
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			AutomationProperties.SetLiveSetting(border, AutomationLiveSetting.Polite);
			AutomationProperties.SetName(border, global::a.A.Tools_FreeOffline);
			return border;
		}
		TextBlock textBlock2 = global::a.Z.A(global::a.A.A(global::a.A.Tools_FreeLeft, global::b.Z.Left, global::b.Z.A.Length, global::b.Z.A(P_0, true)), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abH(), FontWeights.SemiBold);
		textBlock2.TextWrapping = TextWrapping.NoWrap;
		Typography.SetNumeralAlignment(textBlock2, FontNumeralAlignment.Tabular);
		DockPanel.SetDock(textBlock2, Dock.Right);
		TextBlock textBlock3 = global::a.Z.A(global::a.A.Tools_FreeLegend, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
		textBlock3.Margin = new Thickness(10.0, 0.0, 12.0, 0.0);
		textBlock3.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock3.TextWrapping = TextWrapping.NoWrap;
		return new DockPanel
		{
			MinHeight = 22.0,
			Margin = new Thickness(4.0, 0.0, 0.0, 0.0),
			Children = 
			{
				(UIElement)textBlock2,
				(UIElement)new PremiumBadge
				{
					Width = 18.0,
					Height = 17.0,
					Still = true
				},
				(UIElement)textBlock3
			}
		};
	}

	internal void A(string P_0, bool P_1)
	{
		this.m_A = (P_1 ? P_0 : null);
		if (this.m_A.TryGetValue(P_0, out (Button, global::a.u, ContentControl, PremiumBadge) value))
		{
			AutomationProperties.SetItemStatus(value.Item1, P_1 ? global::a.A.Tools_CheckingFull : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		}
		a();
	}

	internal void B()
	{
		this.m_a = false;
	}

	internal void A(string P_0)
	{
		this.m_a = this.m_A.Count > 0;
		this.m_A.A(P_0, this.m_A.ToArray(), false);
	}

	private void b()
	{
		A(global::a.Z.A(Window.GetWindow(this)));
	}

	internal void A(FrameworkElement P_0)
	{
		this.A.Children.Insert(0, P_0);
		this.A.ScrollToTop();
	}

	internal void A(bool P_0)
	{
		if (P_0 && this.m_A)
		{
			return;
		}
		this.m_A = P_0;
		this.A.StrokeDashArray = ((P_0 || this.m_A.Count > 0) ? null : new DoubleCollection(new e<double>(new double[2] { 3.0, 2.0 })));
		this.A.SetResourceReference(Shape.StrokeProperty, P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs() : ((this.m_A.Count > 0) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg()));
		Brush brush = (Brush)FindResource(P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		if (this.A.Background is SolidColorBrush solidColorBrush && brush is SolidColorBrush solidColorBrush2)
		{
			SolidColorBrush solidColorBrush3 = new SolidColorBrush(solidColorBrush.Color);
			this.A.Background = solidColorBrush3;
			ColorAnimation colorAnimation = new ColorAnimation(solidColorBrush2.Color, TimeSpan.FromMilliseconds(Motion.Enabled ? 200 : 0));
			if (!P_0)
			{
				colorAnimation.Completed += delegate
				{
					if (!this.m_A)
					{
						this.A.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
					}
				};
			}
			solidColorBrush3.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
		}
		else
		{
			this.A.Background = brush;
		}
	}

	internal void A(OfficeJob P_0, JobRunner P_1)
	{
		if (!this.m_A.TryGetValue(P_0.Id, out global::a.m value))
		{
			value = new global::a.m(P_0.Inputs[0], P_1, delegate
			{
				A(P_0.Id);
			}, compact: false, showTool: true);
			this.m_A.Add(P_0.Id, value);
			this.b.Children.Insert(0, value);
		}
		value.a(P_0);
		this.a.Visibility = Visibility.Collapsed;
	}

	internal void A(Guid P_0)
	{
		if (this.m_A.Remove(P_0, out global::a.m value))
		{
			this.b.Children.Remove(value);
		}
		this.a.Visibility = ((this.m_A.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_B)
		{
			this.m_B = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDA(), UriKind.Relative);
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
			this.A = (ScrollViewer)P_1;
			break;
		case 2:
			this.A = (Grid)P_1;
			break;
		case 3:
			this.A = (StackPanel)P_1;
			break;
		case 4:
			this.A = (Border)P_1;
			break;
		case 5:
			this.A = (Rectangle)P_1;
			break;
		case 6:
			this.a = (StackPanel)P_1;
			break;
		case 7:
			this.A = (ContentControl)P_1;
			break;
		case 8:
			this.B = (StackPanel)P_1;
			break;
		case 9:
			this.A = (TextBlock)P_1;
			break;
		case 10:
			this.a = (TextBlock)P_1;
			break;
		case 11:
			this.b = (StackPanel)P_1;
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

	[CompilerGenerated]
	private void A(object P_0, SizeChangedEventArgs P_1)
	{
		foreach (UniformGrid item in this.m_A)
		{
			item.Columns = TileColumns;
		}
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		if (!this.m_A)
		{
			this.A.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		}
	}
}

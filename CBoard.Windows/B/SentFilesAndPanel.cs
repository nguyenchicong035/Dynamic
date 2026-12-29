using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Office.Engines;
using a;

namespace B
{
	internal sealed class T
	{
		private readonly Button m_A;

		private readonly Geometry m_A;

		private readonly string m_A;

		private readonly bool m_A;

		private readonly System.Windows.Shapes.Path m_A;

		private readonly ContentControl m_A = new ContentControl();

		private readonly Grid m_A = new Grid
		{
			Width = 15.0,
			Height = 15.0
		};

		private readonly System.Windows.Shapes.Path m_a = new System.Windows.Shapes.Path
		{
			StrokeThickness = 2.0,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round
		};

		private readonly System.Windows.Shapes.Path B;

		private readonly TextBlock m_A;

		private readonly DispatcherTimer m_A = new DispatcherTimer();

		private bool m_a;

		private bool B;

		public bool OnPicture
		{
			set
			{
				if (flag)
				{
					this.m_A.ClearValue(Control.BackgroundProperty);
					this.m_A.ClearValue(Control.ForegroundProperty);
					this.m_A.ClearValue(Control.BorderThicknessProperty);
				}
				else
				{
					this.m_A.SetResourceReference(Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
					this.m_A.SetResourceReference(Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
					this.m_A.BorderThickness = new Thickness(0.0);
				}
			}
		}

		public T(Button button, Geometry icon, string label, bool labelled)
		{
			this.m_A = button;
			this.m_A = icon;
			this.m_A = label;
			this.m_A = labelled;
			this.m_A = new System.Windows.Shapes.Path
			{
				Data = icon,
				Width = 15.0,
				Height = 15.0,
				Stretch = Stretch.Uniform
			};
			this.m_A.SetBinding(Shape.FillProperty, new Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
			{
				Source = button
			});
			this.m_A.Style = (Style)button.FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFZ());
			this.m_A.Width = (this.m_A.Height = 15.0);
			Ellipse ellipse = new Ellipse
			{
				StrokeThickness = 2.0,
				Opacity = 0.25
			};
			ellipse.SetBinding(Shape.StrokeProperty, new Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
			{
				Source = button
			});
			this.m_a.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			this.m_A.Children.Add(ellipse);
			this.m_A.Children.Add(this.m_a);
			this.B = new System.Windows.Shapes.Path
			{
				Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFz()),
				Width = 15.0,
				Height = 15.0,
				Stretch = Stretch.Uniform,
				StrokeThickness = 3.0,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			this.B.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA());
			this.m_A = new TextBlock
			{
				FontSize = 12.0,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center,
				MaxWidth = 0.0,
				Opacity = 0.0
			};
			this.m_A.SetBinding(TextBlock.ForegroundProperty, new Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
			{
				Source = button
			});
			button.Content = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Children = 
				{
					(UIElement)new Grid
					{
						Children = 
						{
							(UIElement)this.m_A,
							(UIElement)this.m_A,
							(UIElement)this.m_A,
							(UIElement)this.B
						}
					},
					(UIElement)this.m_A
				}
			};
			AutomationProperties.SetName(button, label);
			if (labelled)
			{
				button.MouseEnter += delegate
				{
					a();
				};
				button.MouseLeave += delegate
				{
					a();
				};
				button.GotKeyboardFocus += delegate
				{
					a();
				};
				button.LostKeyboardFocus += delegate
				{
					a();
				};
			}
			this.m_A.Tick += delegate
			{
				A();
			};
			A();
		}

		public void A()
		{
			this.m_A.Stop();
			this.m_a = false;
			A(true);
			this.m_A.Text = this.m_A;
			this.m_A.ClearValue(TextBlock.ForegroundProperty);
			this.m_A.SetBinding(TextBlock.ForegroundProperty, new Binding(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abm())
			{
				Source = this.m_A
			});
			a();
		}

		public void A(string P_0)
		{
			this.m_A.Stop();
			this.m_a = true;
			A(false, true);
			this.m_A.Text = P_0;
			a();
		}

		public void A(double P_0, string P_1)
		{
			this.m_A.Stop();
			this.m_a = true;
			A(false, false, true);
			this.m_a.Data = A(Math.Clamp(P_0, 0.0, 1.0));
			this.m_A.Text = P_1;
			a();
		}

		public void A(string P_0, TimeSpan P_1)
		{
			this.m_a = true;
			A(false, false, false, true);
			this.m_A.Text = P_0;
			a();
			this.m_A.Interval = P_1;
			this.m_A.Start();
		}

		public void a(string P_0)
		{
			this.m_A.Stop();
			this.m_a = !string.IsNullOrEmpty(P_0);
			A(true);
			this.m_A.Text = ((P_0.Length > 0) ? P_0 : this.m_A);
			this.m_A.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa());
			a();
		}

		private void A(bool P_0 = false, bool P_1 = false, bool P_2 = false, bool P_3 = false)
		{
			this.m_A.Visibility = ((!P_0) ? Visibility.Collapsed : Visibility.Visible);
			this.m_A.Visibility = ((!P_1) ? Visibility.Collapsed : Visibility.Visible);
			this.m_A.Visibility = ((!P_2) ? Visibility.Collapsed : Visibility.Visible);
			this.B.Visibility = ((!P_3) ? Visibility.Collapsed : Visibility.Visible);
			if (P_3 && Motion.Enabled)
			{
				this.B.RenderTransformOrigin = new Point(0.5, 0.5);
				ScaleTransform scaleTransform = new ScaleTransform();
				this.B.RenderTransform = scaleTransform;
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.Pop));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.Pop));
			}
		}

		private void a()
		{
			bool flag = this.m_A && (this.m_a || this.m_A.IsMouseOver || this.m_A.IsKeyboardFocusWithin) && this.m_A.Text.Length > 0;
			if (flag != B)
			{
				B = flag;
				this.m_A.BeginAnimation(FrameworkElement.MaxWidthProperty, Motion.To(flag ? 210 : 0, Motion.Enabled ? (flag ? 400 : 300) : 0, flag ? Motion.SpringSoft : Motion.EaseOut));
				this.m_A.BeginAnimation(UIElement.OpacityProperty, Motion.To(flag ? 1 : 0, Motion.Enabled ? 200 : 0, null, flag ? 80 : 0));
				this.m_A.Margin = new Thickness(flag ? 6 : 0, 0.0, 0.0, 0.0);
			}
		}

		private static Geometry A(double P_0)
		{
			if (P_0 >= 0.999)
			{
				return new EllipseGeometry(new Point(7.5, 7.5), 6.5, 6.5);
			}
			double num = P_0 * 2.0 * Math.PI;
			Point point = new Point(7.5 + 6.5 * Math.Sin(num), 7.5 - 6.5 * Math.Cos(num));
			return new PathGeometry(new global::A.f<PathFigure>(new PathFigure
			{
				StartPoint = new Point(7.5, 1.0),
				IsClosed = false,
				Segments = { (PathSegment)new ArcSegment(point, new Size(6.5, 6.5), 0.0, P_0 > 0.5, SweepDirection.Clockwise, isStroked: true) }
			}));
		}

		[CompilerGenerated]
		private void A(object P_0, MouseEventArgs P_1)
		{
			a();
		}

		[CompilerGenerated]
		private void a(object P_0, MouseEventArgs P_1)
		{
			a();
		}

		[CompilerGenerated]
		private void A(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			a();
		}

		[CompilerGenerated]
		private void a(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			a();
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			A();
		}
	}
	internal sealed class t(SentFile file, bool isNew) : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private SentFile m_A = file;

		[CompilerGenerated]
		private bool m_A = isNew;

		private static readonly Brush m_A = A(48, 209, 88);

		private DateTimeOffset? m_A;

		private DateTimeOffset? m_a;

		private bool m_a;

		private ImageSource? m_A;

		[CompilerGenerated]
		private PropertyChangedEventHandler? m_A;

		[CompilerGenerated]
		private bool B;

		[CompilerGenerated]
		private string m_A = string.Empty;

		public bool QrOpen
		{
			get
			{
				return this.m_a;
			}
			set
			{
				if (flag != this.m_a)
				{
					this.m_a = flag;
					A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afD(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afd(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afE(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afe(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afF());
				}
			}
		}

		public Visibility QrVisibility
		{
			get
			{
				if (!this.m_a)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public ImageSource? QrImage
		{
			get
			{
				if (!this.m_a)
				{
					return this.m_A;
				}
				return this.m_A ?? (this.m_A = global::a.k.A(Link, true));
			}
		}

		public Brush QrInk => A(this.m_a ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());

		public Brush QrFill
		{
			get
			{
				if (!this.m_a)
				{
					return Brushes.Transparent;
				}
				return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			}
		}

		public string QrTip => global::a.A.Hub_QrTip;

		public string QrTitle => global::a.A.Hub_QrTitle;

		public string QrHint => global::a.A.A(global::a.A.Hub_QrHint, this.file.Name);

		public SentFile File => this.file;

		public string Name
		{
			get
			{
				string text = this.file.Text;
				if (text == null)
				{
					return this.file.Name;
				}
				return IslandWindow.a(text, 30);
			}
		}

		public string Extension
		{
			get
			{
				if (this.file.Text == null)
				{
					string extension = System.IO.Path.GetExtension(this.file.Name);
					if (extension != null)
					{
						int length = extension.Length;
						if (length > 1 && length <= 5)
						{
							return extension.Substring(1).ToUpperInvariant();
						}
					}
					return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aff();
				}
				return string.Empty;
			}
		}

		public Visibility TextVisibility
		{
			get
			{
				if (this.file.Text != null)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public string Link => this.file.Url.AbsoluteUri;

		public bool IsNew => this.isNew;

		public string JustSent => global::a.A.File_JustSent;

		public Visibility NewVisibility
		{
			get
			{
				if (!this.isNew || Expired)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public bool Expired
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			private set
			{
				B = flag;
			}
		}

		public string Code
		{
			get
			{
				if (!Expired)
				{
					return HubPanel.A(this.file.Code);
				}
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afG();
			}
		}

		public string Left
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

		public double RowOpacity
		{
			get
			{
				if (!Expired)
				{
					return 1.0;
				}
				return 0.45;
			}
		}

		public Visibility CopyVisibility
		{
			get
			{
				if (!Expired)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public string LinkLabel
		{
			get
			{
				DateTimeOffset? dateTimeOffset = this.m_A;
				if (!dateTimeOffset.HasValue)
				{
					return global::a.A.File_CopyShort;
				}
				return global::a.A.File_Copied;
			}
		}

		public Brush LinkCopyInk
		{
			get
			{
				DateTimeOffset? dateTimeOffset = this.m_A;
				if (!dateTimeOffset.HasValue)
				{
					return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
				}
				return t.m_A;
			}
		}

		public Brush CodeCopyInk
		{
			get
			{
				DateTimeOffset? dateTimeOffset = this.m_a;
				if (!dateTimeOffset.HasValue)
				{
					return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
				}
				return t.m_A;
			}
		}

		public string CopyCodeTip => global::a.A.File_CopyCode;

		public string CopyLinkTip => global::a.A.Upload_CopyLink;

		public event PropertyChangedEventHandler? PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				PropertyChangedEventHandler propertyChangedEventHandler = this.m_A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref this.m_A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				PropertyChangedEventHandler propertyChangedEventHandler = this.m_A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref this.m_A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
		}

		public void A()
		{
			this.m_A = DateTimeOffset.UtcNow;
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afg(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afH());
		}

		public void a()
		{
			this.m_a = DateTimeOffset.UtcNow;
			A(new string[1] { _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afh() });
		}

		public void A(DateTimeOffset P_0)
		{
			TimeSpan timeSpan = this.file.ExpiresAt - P_0;
			bool flag = timeSpan <= TimeSpan.Zero;
			Left = (flag ? global::a.A.File_ExpiredShort : HubPanel.A(timeSpan));
			string text = this.file.Text;
			if (text != null)
			{
				Left = global::a.A.A(global::a.A.Text_PickLine, IslandWindow.e(text.Length)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + Left;
			}
			if (flag != Expired)
			{
				Expired = flag;
				A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afI(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afi(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afJ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afj(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afK());
			}
			if (flag)
			{
				QrOpen = false;
			}
			DateTimeOffset? dateTimeOffset = this.m_A;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (P_0 - valueOrDefault > TimeSpan.FromMilliseconds(1400L))
				{
					this.m_A = null;
					A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afg(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afH());
				}
			}
			dateTimeOffset = this.m_a;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
				if (P_0 - valueOrDefault2 > TimeSpan.FromMilliseconds(1400L))
				{
					this.m_a = null;
					A(new string[1] { _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afh() });
				}
			}
			A(new string[1] { _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afk() });
		}

		private void A(params string[] names)
		{
			foreach (string propertyName in names)
			{
				this.m_A?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		private static Brush A(string P_0)
		{
			return (Brush)Application.Current.FindResource(P_0);
		}

		private static Brush A(byte P_0, byte P_1, byte P_2)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(P_0, P_1, P_2));
			solidColorBrush.Freeze();
			return solidColorBrush;
		}
	}
}
namespace b
{
	internal static class T
	{
		[CompilerGenerated]
		private sealed class A
		{
			public Action<string?> A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A(null);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			public A A;

			internal bool A(global::a.u P_0)
			{
				return P_0.Id == this.A;
			}

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A.A(this.A);
			}
		}

		internal static readonly ControlTemplate A = (ControlTemplate)XamlReader.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKl());

		internal static Border A()
		{
			return new Border
			{
				Width = 520.0,
				CornerRadius = new CornerRadius(16.0),
				Padding = new Thickness(6.0),
				Margin = new Thickness(20.0),
				Effect = new DropShadowEffect
				{
					BlurRadius = 32.0,
					ShadowDepth = 8.0,
					Direction = 270.0,
					Opacity = 0.35,
					Color = Colors.Black
				}
			};
		}

		internal static t A(bool? P_0, bool P_1, Action<string?> picked)
		{
			bool limited = Z.Limited;
			DateTimeOffset now = DateTimeOffset.Now;
			t t2 = new t();
			AutomationProperties.SetName(t2, global::a.A.Tools_Title);
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(10.0, 8.0, 10.0, 6.0)
			};
			Border border = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDU(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), 13.0, 2.0);
			border.Background = Brushes.Transparent;
			border.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
			StackPanel element = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				Children = 
				{
					(UIElement)border,
					(UIElement)global::a.Z.A(global::a.A.Tools_Local, 11.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), null)
				}
			};
			DockPanel.SetDock(element, Dock.Right);
			dockPanel.Children.Add(element);
			dockPanel.Children.Add(global::a.Z.A(global::a.A.Tools_Title, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), FontWeights.Bold));
			t2.Children.Add(dockPanel);
			Grid grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			for (int num = 0; num < global::a.w.A.Length; num++)
			{
				StackPanel stackPanel = new StackPanel
				{
					Margin = new Thickness(2.0, 0.0, 2.0, 0.0)
				};
				string text = null;
				U u2 = null;
				string[] array = global::a.w.A[num];
				foreach (string A in array)
				{
					global::a.u u3 = global::a.V.All.Single((global::a.u u5) => u5.Id == A);
					if (text != u3.Group)
					{
						u2 = new U
						{
							Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
						};
						AutomationProperties.SetName(u2, u3.Group);
						TextBlock textBlock = global::a.Z.A(u3.Group, 11.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), FontWeights.Bold);
						textBlock.Margin = new Thickness(10.0, 6.0, 0.0, 4.0);
						u2.Children.Add(textBlock);
						stackPanel.Children.Add(u2);
						text = u3.Group;
					}
					bool flag = (A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ() && (P_0 ?? (!global::a.Y.Any))) || (A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO() && (P_0 ?? (!global::a.Y.A(OfficeFamily.Word))));
					StackPanel stackPanel2 = new StackPanel
					{
						VerticalAlignment = VerticalAlignment.Center
					};
					TextBlock textBlock2 = global::a.Z.A(u3.Name, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), FontWeights.SemiBold);
					textBlock2.Opacity = (flag ? 0.5 : 1.0);
					stackPanel2.Children.Add(textBlock2);
					bool flag2 = limited && Z.A(A) && !flag;
					bool flag3 = flag2 && Z.a(A);
					bool flag4 = flag2 && Z.Offline;
					if (flag3 || flag4)
					{
						TextBlock element2 = global::a.Z.A(flag4 ? global::a.A.Tools_NeedsConnection : global::a.A.A(global::a.A.Tools_FreeAgain, Z.A(now, true)), 11.5, flag4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKk(), FontWeights.SemiBold);
						Border element3 = global::a.Z.A(flag4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acy() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCw(), flag4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKk(), 12.0, 2.0);
						stackPanel2.Children.Add(new StackPanel
						{
							Orientation = Orientation.Horizontal,
							Children = 
							{
								(UIElement)element3,
								(UIElement)element2
							}
						});
					}
					if (flag)
					{
						TextBlock textBlock3 = global::a.Z.A((A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()) ? global::a.A.Tools_NeedsWord : global::a.A.Tools_PopupNeedsEngine, 11.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), FontWeights.SemiBold);
						textBlock3.Foreground = new SolidColorBrush(P_1 ? Color.FromRgb(180, 83, 9) : Color.FromRgb(byte.MaxValue, 159, 10));
						stackPanel2.Children.Add(textBlock3);
					}
					Border border2 = IslandWindow.A(u3.Icon, 26.0, 8.0, false, 16.0, 2.0);
					border2.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
					border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
					border2.Opacity = (flag ? 0.5 : 1.0);
					DockPanel.SetDock(border2, Dock.Left);
					DockPanel dockPanel2 = new DockPanel();
					dockPanel2.Children.Add(border2);
					if (flag)
					{
						System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
						{
							Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKL()),
							Width = 13.0,
							Height = 13.0,
							Stretch = Stretch.Uniform,
							StrokeThickness = 1.1916666666666667,
							Margin = new Thickness(4.0, 0.0, 0.0, 0.0),
							StrokeStartLineCap = PenLineCap.Round,
							StrokeEndLineCap = PenLineCap.Round,
							StrokeLineJoin = PenLineJoin.Round
						};
						path.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
						DockPanel.SetDock(path, Dock.Right);
						dockPanel2.Children.Add(path);
					}
					if (flag2)
					{
						PremiumBadge element4 = new PremiumBadge
						{
							Width = 16.0,
							Height = 15.0,
							Still = true,
							Margin = new Thickness(4.0, 0.0, 0.0, 0.0),
							VerticalAlignment = VerticalAlignment.Center
						};
						DockPanel.SetDock(element4, Dock.Right);
						dockPanel2.Children.Add(element4);
					}
					dockPanel2.Children.Add(stackPanel2);
					u u4 = new u
					{
						MinHeight = 36.0,
						Padding = new Thickness(3.0, 3.0, 8.0, 3.0),
						Template = T.A,
						Cursor = Cursors.Hand,
						HorizontalContentAlignment = HorizontalAlignment.Stretch,
						Focusable = false,
						Content = dockPanel2
					};
					AutomationProperties.SetName(u4, flag ? global::a.A.A(global::a.A.Tools_SetupHelp, u3.Name) : (flag4 ? global::a.A.A(global::a.A.Tools_PremiumOfflineName, u3.Name) : (flag3 ? (global::a.A.A(global::a.A.Tools_PremiumUsedName, u3.Name, Z.A(now)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.Tools_PremiumDropName) : (flag2 ? global::a.A.A(global::a.A.Tools_PremiumLeft, u3.Name) : u3.Name))));
					u4.Click += delegate
					{
						picked(A);
					};
					u2.Children.Add(u4);
				}
				Grid.SetColumn(stackPanel, num);
				grid.Children.Add(stackPanel);
			}
			t2.Children.Add(grid);
			if (limited)
			{
				TextBlock textBlock4 = global::a.Z.A(Z.Offline ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : global::a.A.A(global::a.A.Tools_PopupLeft, Z.Left, Z.A.Length), 11.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKk(), FontWeights.SemiBold);
				DockPanel.SetDock(textBlock4, Dock.Right);
				TextBlock textBlock5 = global::a.Z.A(global::a.A.Tools_PopupLegend, 11.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), null);
				textBlock5.Margin = new Thickness(8.0, 0.0, 8.0, 0.0);
				textBlock5.TextTrimming = TextTrimming.CharacterEllipsis;
				textBlock5.TextWrapping = TextWrapping.NoWrap;
				DockPanel child = new DockPanel
				{
					MinHeight = 30.0,
					Margin = new Thickness(10.0, 0.0, 10.0, 0.0),
					Children = 
					{
						(UIElement)textBlock4,
						(UIElement)new PremiumBadge
						{
							Width = 15.0,
							Height = 14.0,
							Still = true,
							VerticalAlignment = VerticalAlignment.Center
						},
						(UIElement)textBlock5
					}
				};
				Border border3 = new Border
				{
					BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0),
					Margin = new Thickness(0.0, 2.0, 0.0, 0.0),
					Child = child
				};
				border3.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
				AutomationProperties.SetName(border3, global::a.A.Tools_PopupLegend + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + textBlock4.Text);
				t2.Children.Add(border3);
			}
			DockPanel dockPanel3 = new DockPanel();
			Border border4 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDM(), 15.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), 15.0, 2.0);
			border4.Background = Brushes.Transparent;
			border4.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
			DockPanel.SetDock(border4, Dock.Left);
			dockPanel3.Children.Add(border4);
			Border border5 = global::a.Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDu(), 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), 13.0, 2.0);
			border5.Background = Brushes.Transparent;
			border5.Margin = new Thickness(0.0);
			DockPanel.SetDock(border5, Dock.Right);
			dockPanel3.Children.Add(border5);
			dockPanel3.Children.Add(global::a.Z.A(global::a.A.Tools_OpenTools, 13.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), FontWeights.SemiBold));
			Button button = new Button
			{
				Height = 38.0,
				Content = dockPanel3,
				Template = T.A,
				Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
				Cursor = Cursors.Hand,
				HorizontalContentAlignment = HorizontalAlignment.Stretch,
				Focusable = false
			};
			Border border6 = new Border
			{
				Height = 1.0,
				Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
			};
			border6.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			t2.Children.Add(border6);
			AutomationProperties.SetName(button, global::a.A.Tools_OpenTools);
			button.Click += delegate
			{
				picked(null);
			};
			t2.Children.Add(button);
			return t2;
		}

		internal static void A(Border P_0, double P_1)
		{
			ScaleTransform scaleTransform = new ScaleTransform();
			TranslateTransform translateTransform = new TranslateTransform();
			P_0.RenderTransformOrigin = new Point(P_1, 0.0);
			P_0.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)scaleTransform,
					(Transform)translateTransform
				}
			};
			P_0.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(Motion.Enabled ? 160 : 120))
			{
				EasingFunction = Motion.EaseOut
			});
			if (Motion.Enabled)
			{
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.98, 1.0, 160.0, Motion.EaseOut));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.98, 1.0, 160.0, Motion.EaseOut));
				translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-4.0, 0.0, 160.0, Motion.EaseOut));
			}
		}
	}
	internal sealed class t : StackPanel
	{
		private sealed class A : FrameworkElementAutomationPeer
		{
			public A(t menu)
				: base(menu)
			{
			}

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.Menu;
			}
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}
	}
}

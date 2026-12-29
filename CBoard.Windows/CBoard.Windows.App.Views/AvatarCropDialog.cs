using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Infrastructure;
using a;

namespace CBoard.Windows.App.Views;

internal sealed class AvatarCropDialog : UserControl, IComponentConnector
{
	private enum Phase
	{
		Loading,
		Bad,
		Ready,
		Saving,
		Offline,
		Limit,
		Expired
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		internal string A()
		{
			return global::a.A.Crop_PreviewCard;
		}

		internal string a()
		{
			return global::a.A.Crop_PreviewStories;
		}

		internal string B()
		{
			return global::a.A.Crop_PreviewFriends;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public AvatarCropDialog A;

		public int A;

		public byte[] A;

		public string A;

		public Action A;

		internal void A(Task P_0)
		{
			this.A.Dispatcher.Invoke(delegate
			{
				if (this.A == this.A.m_A && this.A.m_A == Phase.Loading)
				{
					this.A.m_a = true;
					this.A.A();
				}
			});
		}

		internal void A()
		{
			if (this.A == this.A.m_A && this.A.m_A == Phase.Loading)
			{
				this.A.m_a = true;
				this.A.A();
			}
		}

		internal (BitmapSource Picture, global::C.T.AvatarTrouble Trouble) a()
		{
			try
			{
				this.A = File.ReadAllBytes(this.A);
				return global::C.T.A(this.A);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return (Picture: null, Trouble: global::C.T.AvatarTrouble.Unreadable);
			}
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public Border A;

		internal void A()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.5, Motion.Ms(600.0))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase()
			}));
		}

		internal void a()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public BitmapSource A;

		public global::C.r A;

		public bool A;

		internal byte[] A()
		{
			return global::C.T.A(this.A, this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public AvatarCropDialog A;

		public bool A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Visibility = Visibility.Collapsed;
			this.A.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.m_A = null;
			this.A.A.Source = null;
			this.A.m_A.Clear();
			this.A.m_A?.Invoke(this.A);
		}
	}

	private static readonly (double Size, Func<string> Where)[] m_A = new(double, Func<string>)[3]
	{
		(52.0, () => global::a.A.Crop_PreviewCard),
		(30.0, () => global::a.A.Crop_PreviewStories),
		(20.0, () => global::a.A.Crop_PreviewFriends)
	};

	private readonly List<(Border Box, Image Image, RotateTransform Turn, double Size)> m_A = new List<(Border, Image, RotateTransform, double)>();

	private Func<byte[], Task<AvatarUpload>>? m_A;

	private Phase m_A;

	private BitmapSource? m_A;

	private bool m_A;

	private global::C.r m_A = global::C.r.Start;

	private global::C.T.AvatarTrouble m_A;

	private string m_A = string.Empty;

	private string m_a = string.Empty;

	private int m_A;

	private bool m_a;

	private Point? m_A;

	private bool m_B;

	private bool m_b;

	[CompilerGenerated]
	private Action<bool>? m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action? m_a;

	internal Grid A;

	internal Border A;

	internal ScaleTransform A;

	internal TranslateTransform A;

	internal StackPanel A;

	internal Button A;

	internal TextBlock A;

	internal TextBlock a;

	internal Grid a;

	internal ColumnDefinition A;

	internal StackPanel a;

	internal Border a;

	internal Grid B;

	internal Canvas A;

	internal Image A;

	internal RotateTransform A;

	internal System.Windows.Shapes.Path A;

	internal Border B;

	internal Border b;

	internal System.Windows.Shapes.Path a;

	internal Viewbox A;

	internal TextBlock B;

	internal TextBlock b;

	internal Button a;

	internal TextBlock C;

	internal Button B;

	internal Button b;

	internal Button C;

	internal Button c;

	internal Slider A;

	internal Border C;

	internal TextBlock c;

	internal DockPanel A;

	internal TextBlock D;

	internal TextBlock d;

	internal StackPanel B;

	internal StackPanel b;

	internal UniformGrid A;

	internal TextBlock E;

	internal Border c;

	internal ContentControl A;

	internal TextBlock e;

	internal DockPanel a;

	internal Button D;

	internal TextBlock F;

	internal Button d;

	internal Button E;

	internal System.Windows.Shapes.Path B;

	internal TextBlock f;

	internal Button e;

	private bool m_C;

	public bool IsOpen => base.Visibility == Visibility.Visible;

	public bool Compact
	{
		get
		{
			return this.m_b;
		}
		set
		{
			if (this.m_b != flag)
			{
				this.m_b = flag;
				this.A.Width = (flag ? 492 : 560);
				this.A.Padding = new Thickness(flag ? 20 : 24);
				Border border = this.a;
				double width = (this.a.Height = StageSide);
				border.Width = width;
				this.A.Width = new GridLength(flag ? 20 : 24);
				FrameworkElement[] array = new FrameworkElement[3] { this.a, this.c, this.a };
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Margin = new Thickness(0.0, flag ? 12 : 16, 0.0, 0.0);
				}
				a(false);
			}
		}
	}

	private double StageSide => this.m_b ? 264 : 320;

	private double FrameSide => this.m_b ? 216 : 256;

	private double FrameOffset => this.m_b ? 24 : 32;

	private bool Editable
	{
		get
		{
			bool flag = this.m_A != null;
			if (flag)
			{
				Phase phase = this.m_A;
				bool flag2 = ((phase == Phase.Ready || phase == Phase.Offline) ? true : false);
				flag = flag2;
			}
			return flag;
		}
	}

	private bool IsDark
	{
		get
		{
			if (FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS()) is SolidColorBrush { Color: var color })
			{
				return color.R < 128;
			}
			return false;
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

	public event Action? PremiumWanted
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

	public event Action? ChooseWanted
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

	public AvatarCropDialog()
	{
		InitializeComponent();
		base.Visibility = Visibility.Collapsed;
		AutomationProperties.SetAutomationId(this.a, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aM());
		base.PreviewKeyDown += OnKey;
		e.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.am());
		this.A.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aN());
		this.a.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.an());
		this.B.SetResourceReference(FrameworkElement.StyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.an());
		base.SizeChanged += delegate(object P_0, SizeChangedEventArgs P_1)
		{
			Compact = P_1.NewSize.Height < 600.0;
		};
	}

	public async void A(string P_0, Func<byte[], Task<AvatarUpload>> P_1)
	{
		this.m_A = P_1;
		int A = ++this.m_A;
		this.m_A = System.IO.Path.GetFileName(P_0);
		AvatarCropDialog avatarCropDialog = this;
		string text;
		if (!File.Exists(P_0))
		{
			text = string.Empty;
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Max(1L, new FileInfo(P_0).Length / 1024));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDE());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		avatarCropDialog.m_a = text;
		this.m_A = null;
		this.m_A = global::C.r.Start;
		this.m_A = Phase.Loading;
		if (!IsOpen)
		{
			B();
		}
		this.a.Focus();
		this.m_a = false;
		this.A();
		Task.Delay(150).ContinueWith(delegate
		{
			base.Dispatcher.Invoke(delegate
			{
				if (A == this.m_A && this.m_A == Phase.Loading)
				{
					this.m_a = true;
					this.A();
				}
			});
		}, TaskScheduler.Default);
		byte[] A2 = null;
		(BitmapSource, global::C.T.AvatarTrouble) tuple = await Task.Run(delegate
		{
			try
			{
				A2 = File.ReadAllBytes(P_0);
				return global::C.T.A(A2);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return ((BitmapSource Picture, global::C.T.AvatarTrouble Trouble))(Picture: null, Trouble: global::C.T.AvatarTrouble.Unreadable);
			}
		});
		if (A == this.m_A)
		{
			this.m_A = tuple.Item1;
			this.m_A = tuple.Item2;
			this.m_A = A2 != null && global::C.T.B((ReadOnlySpan<byte>)A2) && this.m_A != null && global::C.T.a(this.m_A);
			this.m_A = ((this.m_A == null) ? Phase.Bad : Phase.Ready);
			this.A.Source = this.m_A;
			this.A();
			this.a.Focus();
		}
	}

	private void A()
	{
		this.A.Text = global::a.A.Crop_Title;
		AutomationProperties.SetName(this, global::a.A.Crop_Title);
		this.a.Text = global::a.A.Crop_Hint;
		AutomationProperties.SetName(this.a, global::a.A.Crop_Area);
		AutomationProperties.SetItemType(this.a, global::a.A.Crop_AreaRole);
		this.A.ToolTip = global::a.A.Crop_Close;
		AutomationProperties.SetName(this.A, global::a.A.Crop_Close);
		A(this.C, global::a.A.Crop_ZoomOut);
		A(this.c, global::a.A.Crop_ZoomIn);
		A(this.b, global::a.A.Crop_Rotate);
		AutomationProperties.SetName(this.A, global::a.A.Crop_Zoom);
		this.d.Text = global::a.A.Crop_Preview;
		this.D.Text = global::a.A.Crop_Privacy;
		this.E.Text = global::a.A.Crop_Clear;
		this.c.Text = global::a.A.Crop_Small;
		this.B.Content = global::a.A.Crop_ChooseAnother;
		F.Text = global::a.A.Crop_ChooseAnother;
		this.d.Content = global::a.A.Account_Cancel;
		e.Content = global::a.A.Account_GetPremium;
		this.C.Text = global::a.A.Crop_GetHeif;
		bool flag = this.m_A != null;
		bool flag2 = this.m_A == Phase.Loading;
		this.b.Visibility = (((!flag2 || !this.m_a) && this.m_A != Phase.Bad) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		Viewbox viewbox = this.A;
		Button button = this.a;
		Visibility visibility = (this.B.Visibility = Visibility.Collapsed);
		Visibility visibility3 = (button.Visibility = visibility);
		viewbox.Visibility = visibility3;
		if (flag2)
		{
			this.B.Text = global::a.A.Crop_Opening;
			this.b.Text = ((this.m_a.Length > 0) ? (this.m_A + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + this.m_a) : this.m_A);
			AutomationProperties.SetLiveSetting(this.B, AutomationLiveSetting.Polite);
		}
		else if (this.m_A == Phase.Bad)
		{
			Viewbox viewbox2 = this.A;
			visibility3 = (this.B.Visibility = Visibility.Visible);
			viewbox2.Visibility = visibility3;
			this.a.Visibility = ((this.m_A != global::C.T.AvatarTrouble.NeedsHeif) ? Visibility.Collapsed : Visibility.Visible);
			TextBlock textBlock = this.B;
			textBlock.Text = this.m_A switch
			{
				global::C.T.AvatarTrouble.Moving => global::a.A.Crop_Moving, 
				global::C.T.AvatarTrouble.NeedsHeif => global::a.A.Crop_NeedsHeif, 
				_ => global::a.A.Account_AvatarBadPhoto, 
			};
			this.b.Text = this.m_A;
			AutomationProperties.SetLiveSetting(this.B, AutomationLiveSetting.Assertive);
		}
		this.A.Visibility = ((!flag) ? Visibility.Hidden : Visibility.Visible);
		this.a.Cursor = (Editable ? Cursors.SizeAll : Cursors.Arrow);
		this.a.Opacity = ((this.m_A == Phase.Saving) ? 0.55 : 1.0);
		int num;
		if (Editable)
		{
			BitmapSource bitmapSource = this.m_A;
			if (bitmapSource != null)
			{
				num = ((this.m_A.a(bitmapSource.PixelWidth, bitmapSource.PixelHeight) > 1.0) ? 1 : 0);
				goto IL_033b;
			}
		}
		num = 0;
		goto IL_033b;
		IL_033b:
		bool flag3 = (byte)num != 0;
		Button button2 = this.C;
		Button button3 = this.c;
		bool flag4 = (this.A.IsEnabled = flag3);
		bool isEnabled = (button3.IsEnabled = flag4);
		button2.IsEnabled = isEnabled;
		this.b.IsEnabled = Editable;
		this.b.Visibility = ((!flag || !this.m_A) ? Visibility.Collapsed : Visibility.Visible);
		bool flag7 = this.m_A == Phase.Saving;
		Button button4 = this.A;
		Button button5 = this.d;
		flag4 = (this.D.IsEnabled = !flag7);
		isEnabled = (button5.IsEnabled = flag4);
		button4.IsEnabled = isEnabled;
		Button button6 = this.D;
		Phase phase = this.m_A;
		isEnabled = ((phase == Phase.Bad || (uint)(phase - 5) <= 1u) ? true : false);
		button6.Visibility = (isEnabled ? Visibility.Collapsed : Visibility.Visible);
		button6 = E;
		phase = this.m_A;
		isEnabled = (uint)(phase - 5) <= 1u;
		button6.Visibility = (isEnabled ? Visibility.Collapsed : Visibility.Visible);
		button6 = E;
		phase = this.m_A;
		isEnabled = ((phase == Phase.Ready || phase == Phase.Offline) ? true : false);
		button6.IsEnabled = isEnabled;
		this.B.Visibility = ((!flag7) ? Visibility.Collapsed : Visibility.Visible);
		f.Text = (flag7 ? global::a.A.Crop_Saving : ((this.m_A == Phase.Offline) ? global::a.A.Crop_TryAgain : global::a.A.Crop_Save));
		AutomationProperties.SetItemStatus(E, flag7 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ao() : string.Empty);
		e.Visibility = ((this.m_A != Phase.Expired) ? Visibility.Collapsed : Visibility.Visible);
		a();
		A(flag);
		a(false);
	}

	private static void A(Button P_0, string P_1)
	{
		P_0.ToolTip = P_1;
		AutomationProperties.SetName(P_0, P_1);
	}

	private void a()
	{
		var (text, source) = this.m_A switch
		{
			Phase.Offline => (global::a.A.Account_AvatarFailed, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aP()), 
			Phase.Limit => (global::a.A.Crop_Limit, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ap()), 
			Phase.Expired => (global::a.A.Crop_PremiumOnly, null), 
			_ => (null, null), 
		};
		this.c.Visibility = ((text == null) ? Visibility.Collapsed : Visibility.Visible);
		if (text != null)
		{
			bool isDark = IsDark;
			Brush brush;
			if (this.m_A == Phase.Expired)
			{
				this.c.Background = (isDark ? new LinearGradientBrush(Color.FromRgb(58, 46, 18), Color.FromRgb(44, 36, 16), 45.0) : new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 248, 230), Color.FromRgb(251, 234, 192), 45.0));
				brush = new SolidColorBrush(isDark ? Color.FromRgb(252, 231, 174) : Color.FromRgb(61, 42, 8));
				this.A.Content = new PremiumBadge
				{
					Width = 22.0,
					Height = 21.0
				};
			}
			else
			{
				this.c.SetResourceReference(Border.BackgroundProperty, (this.m_A == Phase.Offline) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aq() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ());
				brush = (Brush)FindResource((this.m_A == Phase.Offline) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR());
				this.A.Content = new Viewbox
				{
					Width = 16.0,
					Height = 16.0,
					Child = new Canvas
					{
						Width = 24.0,
						Height = 24.0,
						Children = { (UIElement)new System.Windows.Shapes.Path
						{
							Data = Geometry.Parse(source),
							Stroke = brush,
							StrokeThickness = 2.0,
							StrokeStartLineCap = PenLineCap.Round,
							StrokeEndLineCap = PenLineCap.Round,
							StrokeLineJoin = PenLineJoin.Round
						} }
					}
				};
			}
			this.e.Text = text;
			this.e.Foreground = brush;
			AutomationProperties.SetLiveSetting(this.e, AutomationLiveSetting.Assertive);
		}
	}

	private void A(bool P_0)
	{
		this.m_A.Clear();
		this.B.Children.Clear();
		(double, Func<string>)[] array = AvatarCropDialog.m_A;
		for (int i = 0; i < array.Length; i++)
		{
			(double, Func<string>) tuple = array[i];
			double item = tuple.Item1;
			Func<string> item2 = tuple.Item2;
			(Border Box, Image Image, RotateTransform Turn) tuple2 = A(item, P_0);
			Border item3 = tuple2.Box;
			Image item4 = tuple2.Image;
			RotateTransform item5 = tuple2.Turn;
			Border element = new Border
			{
				Width = 52.0,
				Child = item3
			};
			TextBlock textBlock = new TextBlock
			{
				Text = item2(),
				FontSize = 12.0,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(12.0, 0.0, 0.0, 0.0),
				TextWrapping = TextWrapping.Wrap
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
			this.B.Children.Add(new DockPanel
			{
				Margin = new Thickness(0.0, (this.B.Children.Count != 0) ? 12 : 0, 0.0, 0.0),
				Children = 
				{
					(UIElement)element,
					(UIElement)textBlock
				}
			});
			this.m_A.Add((item3, item4, item5, item));
		}
		this.A.Children.Clear();
		if (P_0 && this.m_A)
		{
			(Color, int)[] array2 = new(Color, int)[2]
			{
				(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0),
				(Color.FromRgb(24, 29, 38), 1)
			};
			for (int i = 0; i < array2.Length; i++)
			{
				var (color, num) = array2[i];
				var (border, item6, item7) = A(30.0, true, true);
				this.A.Children.Add(new Border
				{
					Height = 40.0,
					CornerRadius = new CornerRadius(10.0),
					Margin = new Thickness((num != 0) ? 4 : 0, 0.0, (num == 0) ? 4 : 0, 0.0),
					Background = new SolidColorBrush(color),
					BorderBrush = new SolidColorBrush(Color.FromArgb(20, 11, 28, 49)),
					BorderThickness = new Thickness(1.0),
					Child = border
				});
				this.m_A.Add((border, item6, item7, 30.0));
			}
		}
	}

	private (Border Box, Image Image, RotateTransform Turn) A(double P_0, bool P_1, bool P_2 = false)
	{
		RotateTransform rotateTransform = new RotateTransform();
		Image image = new Image
		{
			Source = this.m_A,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = rotateTransform,
			IsHitTestVisible = false
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		Canvas canvas = new Canvas
		{
			Width = P_0,
			Height = P_0,
			ClipToBounds = true,
			Children = { (UIElement)image }
		};
		Border A = new Border
		{
			Width = P_0,
			Height = P_0,
			CornerRadius = new CornerRadius(P_0 * 0.28),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Clip = new RectangleGeometry(new Rect(0.0, 0.0, P_0, P_0), P_0 * 0.28, P_0 * 0.28),
			Child = new Grid
			{
				Children = 
				{
					(UIElement)canvas,
					(UIElement)new Border
					{
						BorderThickness = new Thickness(1.0),
						CornerRadius = new CornerRadius(P_0 * 0.28),
						BorderBrush = new SolidColorBrush(IsDark ? Color.FromArgb(36, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(26, 11, 28, 49))
					}
				}
			}
		};
		if (!P_2)
		{
			A.SetResourceReference(Border.BackgroundProperty, P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aT());
		}
		if (!P_1)
		{
			canvas.Visibility = Visibility.Hidden;
			if (Motion.Enabled)
			{
				Motion.WhileVisible(A, delegate
				{
					A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.5, Motion.Ms(600.0))
					{
						AutoReverse = true,
						RepeatBehavior = RepeatBehavior.Forever,
						EasingFunction = new SineEase()
					}));
				}, delegate
				{
					A.BeginAnimation(UIElement.OpacityProperty, null);
				});
			}
		}
		return (Box: A, Image: image, Turn: rotateTransform);
	}

	private void a(bool P_0 = false)
	{
		double frameSide = FrameSide;
		double frameOffset = FrameOffset;
		double stageSide = StageSide;
		Border border = this.B;
		double width = (this.B.Height = frameSide);
		border.Width = width;
		this.B.CornerRadius = new CornerRadius(frameSide * 0.28);
		Canvas.SetLeft(this.B, frameOffset);
		Canvas.SetTop(this.B, frameOffset);
		Geometry data = this.A.Data;
		if (data != null)
		{
			double width2 = data.Bounds.Width;
			if (width2 == stageSide)
			{
				goto IL_00dd;
			}
		}
		this.A.Data = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(new Rect(0.0, 0.0, stageSide, stageSide)), new RectangleGeometry(new Rect(frameOffset, frameOffset, frameSide, frameSide), frameSide * 0.28, frameSide * 0.28));
		goto IL_00dd;
		IL_00dd:
		BitmapSource bitmapSource = this.m_A;
		if (bitmapSource == null)
		{
			this.C.Visibility = Visibility.Collapsed;
			return;
		}
		int pixelWidth = bitmapSource.PixelWidth;
		int pixelHeight = bitmapSource.PixelHeight;
		int num2 = pixelWidth;
		A(this.A, this.A, this.m_A.A(num2, pixelHeight, frameSide, frameOffset, P_0 && Motion.Enabled));
		foreach (var item4 in this.m_A)
		{
			Image item = item4.Image;
			RotateTransform item2 = item4.Turn;
			double item3 = item4.Size;
			A(item, item2, this.m_A.C(num2, pixelHeight).A(num2, pixelHeight, item3, 0.0, false));
		}
		this.C.Visibility = ((!(this.m_A.C(num2, pixelHeight).b(num2, pixelHeight) < 144.0)) ? Visibility.Collapsed : Visibility.Visible);
		this.m_B = true;
		this.A.Value = this.m_A.C(num2, pixelHeight).c(num2, pixelHeight);
		this.m_B = false;
		AutomationProperties.SetItemStatus(this.A, string.Format(global::a.A.Crop_ZoomValue, Math.Round(this.m_A.C(num2, pixelHeight).Zoom * 100.0)));
	}

	private static void A(Image P_0, RotateTransform P_1, (double X, double Y, double Width, double Height, double Scale, int Degrees) at)
	{
		P_0.BeginAnimation(Canvas.LeftProperty, null);
		P_0.BeginAnimation(Canvas.TopProperty, null);
		Canvas.SetLeft(P_0, at.X);
		Canvas.SetTop(P_0, at.Y);
		P_0.Width = at.Width;
		P_0.Height = at.Height;
		P_1.Angle = at.Degrees;
	}

	private void OnStageDown(object sender, MouseButtonEventArgs e)
	{
		if (Editable)
		{
			this.a.Focus();
			this.m_A = e.GetPosition(this.a);
			this.a.CaptureMouse();
			this.A.Fill = new SolidColorBrush(Color.FromArgb(107, 8, 12, 20));
			e.Handled = true;
		}
	}

	private void OnStageMove(object sender, MouseEventArgs e)
	{
		Point? point = this.m_A;
		if (!point.HasValue)
		{
			return;
		}
		Point valueOrDefault = point.GetValueOrDefault();
		BitmapSource bitmapSource = this.m_A;
		if (bitmapSource != null)
		{
			Point position = e.GetPosition(this.a);
			this.m_A = position;
			this.m_A = this.m_A.A(bitmapSource.PixelWidth, bitmapSource.PixelHeight, FrameSide, position.X - valueOrDefault.X, position.Y - valueOrDefault.Y);
			if (!Motion.Enabled)
			{
				this.m_A = this.m_A.C(bitmapSource.PixelWidth, bitmapSource.PixelHeight);
			}
			a(true);
		}
	}

	private void OnStageUp(object sender, MouseButtonEventArgs e)
	{
		this.a.ReleaseMouseCapture();
	}

	private void OnStageLost(object sender, MouseEventArgs e)
	{
		Point? point = this.m_A;
		if (!point.HasValue)
		{
			return;
		}
		BitmapSource bitmapSource = this.m_A;
		if (bitmapSource != null)
		{
			this.m_A = null;
			this.A.Fill = new SolidColorBrush(Color.FromArgb(148, 8, 12, 20));
			double left = Canvas.GetLeft(this.A);
			double top = Canvas.GetTop(this.A);
			double fromValue = left;
			this.m_A = this.m_A.C(bitmapSource.PixelWidth, bitmapSource.PixelHeight);
			a(false);
			if (Motion.Enabled)
			{
				Duration duration = Motion.Ms(300.0);
				this.A.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(fromValue, Canvas.GetLeft(this.A), duration)
				{
					EasingFunction = Motion.SpringIsland,
					FillBehavior = FillBehavior.Stop
				});
				this.A.BeginAnimation(Canvas.TopProperty, new DoubleAnimation(top, Canvas.GetTop(this.A), duration)
				{
					EasingFunction = Motion.SpringIsland,
					FillBehavior = FillBehavior.Stop
				});
			}
		}
	}

	private void OnStageWheel(object sender, MouseWheelEventArgs e)
	{
		if (Editable)
		{
			double num = (Keyboard.Modifiers.HasFlag(ModifierKeys.Control) ? Math.Exp((double)e.Delta / 120.0) : ((e.Delta > 0) ? 1.1 : 0.9090909090909091));
			Point position = e.GetPosition(this.a);
			A(this.m_A.Zoom * num, position.X - FrameOffset - FrameSide / 2.0, position.Y - FrameOffset - FrameSide / 2.0);
			e.Handled = true;
		}
	}

	private void A(double P_0, double P_1 = 0.0, double P_2 = 0.0)
	{
		if (Editable)
		{
			BitmapSource bitmapSource = this.m_A;
			if (bitmapSource != null)
			{
				this.m_A = this.m_A.A(bitmapSource.PixelWidth, bitmapSource.PixelHeight, FrameSide, P_0, P_1, P_2);
				a(false);
			}
		}
	}

	private void OnZoomSlider(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (!this.m_B)
		{
			BitmapSource bitmapSource = this.m_A;
			if (bitmapSource != null)
			{
				A(global::C.r.D(e.NewValue, this.m_A.a(bitmapSource.PixelWidth, bitmapSource.PixelHeight)));
			}
		}
	}

	private void OnZoomIn(object sender, RoutedEventArgs e)
	{
		A(this.m_A.Zoom * 1.1);
	}

	private void OnZoomOut(object sender, RoutedEventArgs e)
	{
		A(this.m_A.Zoom / 1.1);
	}

	private void OnRotate(object sender, RoutedEventArgs e)
	{
		if (Editable)
		{
			this.m_A = this.m_A.A();
			a(false);
		}
	}

	private unsafe void OnKey(object sender, KeyEventArgs e)
	{
		switch (e.Key)
		{
		default:
			return;
		case Key.Escape:
			if (this.m_A != Phase.Saving)
			{
				B(false);
			}
			break;
		case Key.Return:
			if (!(Keyboard.FocusedElement is Button) || Keyboard.FocusedElement == E)
			{
				if (E.IsVisible && E.IsEnabled)
				{
					OnSave(this, e);
				}
				break;
			}
			return;
		case Key.Add:
		case Key.OemPlus:
			A(this.m_A.Zoom * 1.1);
			break;
		case Key.Subtract:
		case Key.OemMinus:
			A(this.m_A.Zoom / 1.1);
			break;
		case Key.R:
			OnRotate(this, e);
			break;
		case Key.Left:
		case Key.Up:
		case Key.Right:
		case Key.Down:
			if (this.a.IsKeyboardFocused && Editable)
			{
				BitmapSource bitmapSource = this.m_A;
				if (bitmapSource != null)
				{
					int num = (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 16 : 4);
					object obj = e.Key switch
					{
						Key.Left => (-num, 0), 
						Key.Right => (num, 0), 
						Key.Up => (0, -num), 
						_ => (0, num), 
					};
					int item = ((ValueTuple<int, int>*)(&obj))->Item1;
					int item2 = ((ValueTuple<int, int>*)(&obj))->Item2;
					this.m_A = this.m_A.A(bitmapSource.PixelWidth, bitmapSource.PixelHeight, FrameSide, -item, -item2).C(bitmapSource.PixelWidth, bitmapSource.PixelHeight);
					a(false);
					break;
				}
				return;
			}
			return;
		}
		e.Handled = true;
	}

	private async void OnSave(object sender, RoutedEventArgs e)
	{
		BitmapSource A = this.m_A;
		bool flag = A == null || this.m_A == null;
		if (!flag)
		{
			Phase phase = this.m_A;
			bool flag2 = ((phase == Phase.Ready || phase == Phase.Offline) ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			this.m_A = Phase.Saving;
			this.A();
			global::C.r r = this.m_A.C(A.PixelWidth, A.PixelHeight);
			flag = this.m_A;
			bool A2 = flag;
			global::C.r A3 = r;
			byte[] array = await Task.Run(() => global::C.T.A(A, A3, A2));
			Phase phase;
			switch ((array != null) ? (await this.m_A(array)) : AvatarUpload.Refused)
			{
			case AvatarUpload.Saved:
				B(true);
				return;
			case AvatarUpload.DailyLimit:
				phase = Phase.Limit;
				break;
			case AvatarUpload.NeedsPremium:
				phase = Phase.Expired;
				break;
			case AvatarUpload.Refused:
				phase = Phase.Bad;
				break;
			default:
				phase = Phase.Offline;
				break;
			}
			this.m_A = phase;
			this.m_A = global::C.T.AvatarTrouble.Unreadable;
			if (this.m_A == Phase.Bad)
			{
				this.m_A = null;
			}
			this.A();
		}
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		B(false);
	}

	private void OnChoose(object sender, RoutedEventArgs e)
	{
		this.m_a?.Invoke();
	}

	private void OnGetPremium(object sender, RoutedEventArgs e)
	{
		B(false);
		this.m_A?.Invoke();
	}

	private void OnGetHeif(object sender, RoutedEventArgs e)
	{
		global::C.T.A();
	}

	private void B()
	{
		base.Visibility = Visibility.Visible;
		bool enabled = Motion.Enabled;
		this.A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, Motion.Ms(enabled ? 200 : 150)));
		this.A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, Motion.Ms(enabled ? 280 : 150))
		{
			EasingFunction = Motion.EaseOut
		});
		if (enabled)
		{
			this.A.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(8.0, 0.0, Motion.Ms(280.0))
			{
				EasingFunction = Motion.EaseOut
			});
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.98, 1.0, Motion.Ms(280.0))
			{
				EasingFunction = Motion.EaseOut
			});
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.98, 1.0, Motion.Ms(280.0))
			{
				EasingFunction = Motion.EaseOut
			});
		}
	}

	private void B(bool P_0)
	{
		if (IsOpen)
		{
			this.m_A++;
			this.m_A = null;
			bool enabled = Motion.Enabled;
			Duration duration = Motion.Ms(enabled ? 160 : 150);
			CubicEase easingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseIn
			};
			DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, duration)
			{
				EasingFunction = easingFunction
			};
			doubleAnimation.Completed += delegate
			{
				base.Visibility = Visibility.Collapsed;
				this.A.BeginAnimation(UIElement.OpacityProperty, null);
				this.A.BeginAnimation(UIElement.OpacityProperty, null);
				this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
				this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
				this.m_A = null;
				this.A.Source = null;
				this.m_A.Clear();
				this.m_A?.Invoke(P_0);
			};
			if (enabled)
			{
				this.A.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.98, duration)
				{
					EasingFunction = easingFunction
				});
				this.A.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.98, duration)
				{
					EasingFunction = easingFunction
				});
			}
			this.A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, duration)
			{
				EasingFunction = easingFunction
			});
			this.A.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_C)
		{
			this.m_C = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.at(), UriKind.Relative);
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
			this.A = (Border)P_1;
			break;
		case 3:
			this.A = (ScaleTransform)P_1;
			break;
		case 4:
			this.A = (TranslateTransform)P_1;
			break;
		case 5:
			this.A = (StackPanel)P_1;
			break;
		case 6:
			this.A = (Button)P_1;
			this.A.Click += OnCancel;
			break;
		case 7:
			this.A = (TextBlock)P_1;
			break;
		case 8:
			this.a = (TextBlock)P_1;
			break;
		case 9:
			this.a = (Grid)P_1;
			break;
		case 10:
			this.A = (ColumnDefinition)P_1;
			break;
		case 11:
			this.a = (StackPanel)P_1;
			break;
		case 12:
			this.a = (Border)P_1;
			this.a.MouseLeftButtonDown += OnStageDown;
			this.a.MouseMove += OnStageMove;
			this.a.MouseLeftButtonUp += OnStageUp;
			this.a.LostMouseCapture += OnStageLost;
			this.a.MouseWheel += OnStageWheel;
			break;
		case 13:
			this.B = (Grid)P_1;
			break;
		case 14:
			this.A = (Canvas)P_1;
			break;
		case 15:
			this.A = (Image)P_1;
			break;
		case 16:
			this.A = (RotateTransform)P_1;
			break;
		case 17:
			this.A = (System.Windows.Shapes.Path)P_1;
			break;
		case 18:
			this.B = (Border)P_1;
			break;
		case 19:
			this.b = (Border)P_1;
			break;
		case 20:
			this.a = (System.Windows.Shapes.Path)P_1;
			break;
		case 21:
			this.A = (Viewbox)P_1;
			break;
		case 22:
			this.B = (TextBlock)P_1;
			break;
		case 23:
			this.b = (TextBlock)P_1;
			break;
		case 24:
			this.a = (Button)P_1;
			this.a.Click += OnGetHeif;
			break;
		case 25:
			this.C = (TextBlock)P_1;
			break;
		case 26:
			this.B = (Button)P_1;
			this.B.Click += OnChoose;
			break;
		case 27:
			this.b = (Button)P_1;
			this.b.Click += OnRotate;
			break;
		case 28:
			this.C = (Button)P_1;
			this.C.Click += OnZoomOut;
			break;
		case 29:
			this.c = (Button)P_1;
			this.c.Click += OnZoomIn;
			break;
		case 30:
			this.A = (Slider)P_1;
			this.A.ValueChanged += OnZoomSlider;
			break;
		case 31:
			this.C = (Border)P_1;
			break;
		case 32:
			this.c = (TextBlock)P_1;
			break;
		case 33:
			this.A = (DockPanel)P_1;
			break;
		case 34:
			this.D = (TextBlock)P_1;
			break;
		case 35:
			this.d = (TextBlock)P_1;
			break;
		case 36:
			this.B = (StackPanel)P_1;
			break;
		case 37:
			this.b = (StackPanel)P_1;
			break;
		case 38:
			this.A = (UniformGrid)P_1;
			break;
		case 39:
			this.E = (TextBlock)P_1;
			break;
		case 40:
			this.c = (Border)P_1;
			break;
		case 41:
			this.A = (ContentControl)P_1;
			break;
		case 42:
			this.e = (TextBlock)P_1;
			break;
		case 43:
			this.a = (DockPanel)P_1;
			break;
		case 44:
			this.D = (Button)P_1;
			this.D.Click += OnChoose;
			break;
		case 45:
			F = (TextBlock)P_1;
			break;
		case 46:
			this.d = (Button)P_1;
			this.d.Click += OnCancel;
			break;
		case 47:
			E = (Button)P_1;
			E.Click += OnSave;
			break;
		case 48:
			this.B = (System.Windows.Shapes.Path)P_1;
			break;
		case 49:
			f = (TextBlock)P_1;
			break;
		case 50:
			e = (Button)P_1;
			e.Click += OnGetPremium;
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
	private void A(object P_0, SizeChangedEventArgs P_1)
	{
		Compact = P_1.NewSize.Height < 600.0;
	}
}

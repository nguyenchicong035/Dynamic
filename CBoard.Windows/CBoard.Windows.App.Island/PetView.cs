using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using b;

namespace CBoard.Windows.App.Island;

internal sealed class PetView : UserControl, IComponentConnector
{
	private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(2600L);

	private const double m_A = 0.9;

	private static readonly Brush m_A = A(245, 158, 11);

	private static readonly Brush m_a = A(167, 139, 250);

	private static readonly Brush[] m_A = new Brush[6]
	{
		A(245, 158, 11),
		A(34, 197, 94),
		A(96, 165, 250),
		A(244, 114, 182),
		A(167, 139, 250),
		A(250, 204, 21)
	};

	private readonly DispatcherTimer m_A;

	private PetMood m_A;

	private bool m_A;

	private bool m_a;

	private double m_a = 1.0;

	internal Canvas A;

	internal Canvas a;

	internal ScaleTransform A;

	internal RotateTransform A;

	internal TranslateTransform A;

	internal Image A;

	internal Canvas B;

	internal Path A;

	internal Rectangle A;

	internal Rectangle a;

	internal Canvas b;

	internal ScaleTransform a;

	internal Ellipse A;

	internal TextBlock A;

	internal Canvas C;

	internal TextBlock a;

	internal TranslateTransform a;

	internal TextBlock B;

	internal TranslateTransform B;

	internal Canvas c;

	internal Ellipse a;

	internal Ellipse B;

	internal Ellipse b;

	internal Canvas D;

	internal TextBlock b;

	internal TranslateTransform b;

	internal Canvas d;

	internal ScaleTransform B;

	private bool m_B;

	public PetMood Mood
	{
		get
		{
			return this.m_A;
		}
		set
		{
			if (this.m_A != petMood)
			{
				this.m_A = petMood;
				if (!this.m_A)
				{
					b();
				}
			}
		}
	}

	public bool IsCelebrating => this.m_A;

	public bool Walking
	{
		get
		{
			return this.m_a;
		}
		set
		{
			if (this.m_a != flag)
			{
				this.m_a = flag;
				if (this.m_A == PetMood.Roaming && !this.m_A)
				{
					b();
				}
			}
		}
	}

	public double Facing
	{
		get
		{
			return this.m_a;
		}
		set
		{
			this.m_a = ((!(num < 0.0)) ? 1 : (-1));
			if (this.m_A == PetMood.Roaming && this.m_a && !this.m_A)
			{
				this.A.X = this.m_a * 0.9;
			}
		}
	}

	public PetView()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			h.Changed += OnPetChanged;
			A();
			b();
		};
		base.Unloaded += delegate
		{
			h.Changed -= OnPetChanged;
		};
		A();
		this.m_A = new DispatcherTimer(PetView.m_A, DispatcherPriority.Normal, delegate
		{
			B();
		}, base.Dispatcher);
		this.m_A.Stop();
		base.IsVisibleChanged += delegate
		{
			b();
		};
		b();
	}

	private void OnPetChanged()
	{
		A();
		b();
	}

	private void A()
	{
		h current = h.Current;
		double num = ((current.Aspect <= 1.0) ? 36.0 : (36.0 / current.Aspect));
		double num2 = num * current.Aspect;
		this.A.Width = num2;
		this.A.Height = num;
		Canvas.SetLeft(this.A, (40.0 - num2) / 2.0);
		Canvas.SetTop(this.A, 37.5 - num);
		H skin = current.Skin;
		this.A.Data = Geometry.Parse(skin.BandPath);
		Canvas.SetLeft(this.A, skin.CupLeftX);
		Canvas.SetLeft(this.a, skin.CupRightX);
		Canvas.SetTop(this.A, skin.CupTop);
		Canvas.SetTop(this.a, skin.CupTop);
	}

	public void a()
	{
		if (base.IsVisible)
		{
			this.m_A = true;
			this.m_A.Stop();
			this.m_A.Start();
			b();
		}
	}

	private void B()
	{
		this.m_A.Stop();
		this.m_A = false;
		b();
	}

	private void b()
	{
		F();
		if (!base.IsVisible)
		{
			return;
		}
		if (this.m_A)
		{
			A(false, true, true);
			E();
			return;
		}
		switch (this.m_A)
		{
		case PetMood.Working:
			A(false, false, false);
			d();
			break;
		case PetMood.NeedsApproval:
			A(false, false, false);
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bc(), PetView.m_A);
			break;
		case PetMood.NeedsInput:
			A(false, false, false);
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aX(), PetView.m_a);
			break;
		case PetMood.Happy:
		{
			A(false, true);
			this.d.Visibility = Visibility.Visible;
			ScaleTransform scaleTransform = this.B;
			double scaleX = (this.B.ScaleY = 1.0);
			scaleTransform.ScaleX = scaleX;
			break;
		}
		case PetMood.Listening:
			A(false, true);
			c();
			break;
		case PetMood.Roaming:
			A(false, false, false);
			D();
			break;
		default:
			A(true);
			C();
			break;
		}
	}

	private void A(bool P_0 = false, bool P_1 = false, bool P_2 = false)
	{
		this.A.Source = h.Current.A(P_0, P_1, P_2);
	}

	private void C()
	{
		this.D.Visibility = Visibility.Visible;
		A(this.A, ScaleTransform.ScaleYProperty, 1.0, 1.045, 1.9, 15);
		A(this.A, ScaleTransform.ScaleXProperty, 1.0, 0.985, 1.9, 15);
		TimeSpan timeSpan = TimeSpan.FromSeconds(2.8);
		this.b.BeginAnimation(TranslateTransform.YProperty, Motion.Ambient(new DoubleAnimation(0.0, -8.0, timeSpan)
		{
			RepeatBehavior = RepeatBehavior.Forever
		}, 15));
		this.b.BeginAnimation(TranslateTransform.XProperty, Motion.Ambient(new DoubleAnimation(0.0, 3.0, timeSpan)
		{
			RepeatBehavior = RepeatBehavior.Forever
		}, 15));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = Motion.Ambient(new DoubleAnimationUsingKeyFrames
		{
			Duration = timeSpan,
			RepeatBehavior = RepeatBehavior.Forever
		}, 15);
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.95, KeyTime.FromPercent(0.25)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.95, KeyTime.FromPercent(0.6)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));
		this.b.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
	}

	private void c()
	{
		this.B.Visibility = Visibility.Visible;
		this.C.Visibility = Visibility.Visible;
		A(this.A, TranslateTransform.YProperty, 0.0, -3.0, 0.225);
		A(this.A, RotateTransform.AngleProperty, -5.5, 5.5, 0.6);
		A(this.a, this.a, 0.0, 6.0, -15.0, 1.9);
		A(this.B, this.B, 0.95, -5.0, -13.0, 1.9);
	}

	public void A(double P_0)
	{
		if (this.m_A == PetMood.Listening)
		{
			this.A.BeginAnimation(TranslateTransform.YProperty, A(0.0, -3.0 * P_0));
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(1.0, 1.0 + 0.06 * P_0));
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, A(1.0, 1.0 - 0.06 * P_0));
		}
	}

	private void D()
	{
		if (this.m_a)
		{
			this.A.X = this.m_a * 0.9;
			A(this.A, TranslateTransform.YProperty, 0.0, -2.6, 0.17, 60);
			A(this.A, RotateTransform.AngleProperty, -6.0, 6.0, 0.34, 60);
		}
		else
		{
			A(this.A, RotateTransform.AngleProperty, -2.5, 2.5, 1.3);
			A(this.A, ScaleTransform.ScaleYProperty, 1.0, 1.035, 1.1);
		}
	}

	private static void A(UIElement P_0, TranslateTransform P_1, double P_2, double P_3, double P_4, double P_5)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(P_5);
		TimeSpan value = TimeSpan.FromSeconds(P_2);
		P_1.BeginAnimation(TranslateTransform.XProperty, Motion.Ambient(new DoubleAnimation(0.0, P_3, timeSpan)
		{
			BeginTime = value,
			RepeatBehavior = RepeatBehavior.Forever
		}));
		P_1.BeginAnimation(TranslateTransform.YProperty, Motion.Ambient(new DoubleAnimation(0.0, P_4, timeSpan)
		{
			BeginTime = value,
			RepeatBehavior = RepeatBehavior.Forever
		}));
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = Motion.Ambient(new DoubleAnimationUsingKeyFrames
		{
			Duration = timeSpan,
			BeginTime = value,
			RepeatBehavior = RepeatBehavior.Forever
		});
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.2)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.9, KeyTime.FromPercent(0.65)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));
		P_0.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
	}

	private void d()
	{
		this.c.Visibility = Visibility.Visible;
		A(this.A, TranslateTransform.YProperty, 0.0, -1.3, 0.38);
		A(this.A, RotateTransform.AngleProperty, -2.0, 2.0, 0.85);
		Ellipse[] array = new Ellipse[3] { this.a, this.B, this.b };
		for (int i = 0; i < array.Length; i++)
		{
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = Motion.Ambient(new DoubleAnimationUsingKeyFrames
			{
				Duration = TimeSpan.FromSeconds(1.0),
				BeginTime = TimeSpan.FromSeconds((double)i * 0.18),
				RepeatBehavior = RepeatBehavior.Forever
			});
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.25, KeyTime.FromPercent(0.0)));
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromPercent(0.25)));
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.25, KeyTime.FromPercent(0.5)));
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.25, KeyTime.FromPercent(1.0)));
			array[i].BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
		}
	}

	private void A(string P_0, Brush P_1)
	{
		this.A.Text = P_0;
		this.A.Fill = P_1;
		this.b.Visibility = Visibility.Visible;
		A(this.A, RotateTransform.AngleProperty, -3.5, 3.5, 0.22);
		A(this.a, ScaleTransform.ScaleXProperty, 1.0, 1.22, 0.45);
		A(this.a, ScaleTransform.ScaleYProperty, 1.0, 1.22, 0.45);
	}

	private void E()
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromSeconds(0.5),
			RepeatBehavior = new RepeatBehavior(4.0)
		};
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(-4.5, KeyTime.FromPercent(0.42), new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		}));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, KeyTime.FromPercent(0.9), new BounceEase
		{
			EasingMode = EasingMode.EaseOut,
			Bounces = 1,
			Bounciness = 3.0
		}));
		doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0)));
		this.A.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames);
		DoubleAnimation animation = new DoubleAnimation(-7.0, 7.0, TimeSpan.FromSeconds(0.17))
		{
			AutoReverse = true,
			RepeatBehavior = new RepeatBehavior(TimeSpan.FromMilliseconds(2000L))
		};
		this.A.BeginAnimation(RotateTransform.AngleProperty, animation);
		this.d.Visibility = Visibility.Visible;
		DoubleAnimation animation2 = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(480L))
		{
			BeginTime = TimeSpan.FromMilliseconds(120L),
			EasingFunction = new BackEase
			{
				EasingMode = EasingMode.EaseOut,
				Amplitude = 0.9
			}
		};
		this.B.BeginAnimation(ScaleTransform.ScaleXProperty, animation2);
		this.B.BeginAnimation(ScaleTransform.ScaleYProperty, animation2);
		e();
	}

	private void e()
	{
		this.A.Children.Clear();
		Random shared = Random.Shared;
		for (int i = 0; i < 16; i++)
		{
			Brush fill = PetView.m_A[i % PetView.m_A.Length];
			Shape shape = ((i % 3 == 0) ? ((Shape)new Ellipse
			{
				Width = 3.2,
				Height = 3.2,
				Fill = fill
			}) : ((Shape)new Rectangle
			{
				Width = 3.0,
				Height = 5.5,
				Fill = fill,
				RadiusX = 0.6,
				RadiusY = 0.6
			}));
			TranslateTransform translateTransform = new TranslateTransform();
			RotateTransform rotateTransform = new RotateTransform();
			shape.RenderTransformOrigin = new Point(0.5, 0.5);
			shape.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)rotateTransform,
					(Transform)translateTransform
				}
			};
			Canvas.SetLeft(shape, 19.0);
			Canvas.SetTop(shape, 17.0);
			this.A.Children.Add(shape);
			double num = (-80.0 + 160.0 * (double)i / 15.0 + (double)shared.Next(-6, 7)) * Math.PI / 180.0;
			double num2 = 22.0 + shared.NextDouble() * 40.0;
			double num3 = Math.Sin(num) * num2 * 0.4;
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(1100 + shared.Next(0, 400));
			translateTransform.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0.0, Math.Cos(num) * num2, timeSpan)
			{
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			});
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
			{
				Duration = timeSpan
			};
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, KeyTime.FromPercent(0.0)));
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(num3 - 3.0, KeyTime.FromPercent(0.45), new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}));
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(num3 + 7.0, KeyTime.FromPercent(1.0), new QuadraticEase
			{
				EasingMode = EasingMode.EaseIn
			}));
			translateTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames);
			rotateTransform.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(0.0, shared.Next(-540, 540), timeSpan));
			shape.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(500L))
			{
				BeginTime = timeSpan - TimeSpan.FromMilliseconds(520L)
			});
		}
	}

	private void F()
	{
		this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
		this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		this.A.BeginAnimation(RotateTransform.AngleProperty, null);
		this.A.BeginAnimation(TranslateTransform.XProperty, null);
		this.A.BeginAnimation(TranslateTransform.YProperty, null);
		this.a.BeginAnimation(ScaleTransform.ScaleXProperty, null);
		this.a.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		this.B.BeginAnimation(ScaleTransform.ScaleXProperty, null);
		this.B.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		this.b.BeginAnimation(TranslateTransform.XProperty, null);
		this.b.BeginAnimation(TranslateTransform.YProperty, null);
		this.b.BeginAnimation(UIElement.OpacityProperty, null);
		this.a.BeginAnimation(UIElement.OpacityProperty, null);
		this.B.BeginAnimation(UIElement.OpacityProperty, null);
		this.b.BeginAnimation(UIElement.OpacityProperty, null);
		this.a.BeginAnimation(TranslateTransform.XProperty, null);
		this.a.BeginAnimation(TranslateTransform.YProperty, null);
		this.B.BeginAnimation(TranslateTransform.XProperty, null);
		this.B.BeginAnimation(TranslateTransform.YProperty, null);
		this.a.BeginAnimation(UIElement.OpacityProperty, null);
		this.B.BeginAnimation(UIElement.OpacityProperty, null);
		ScaleTransform scaleTransform = this.A;
		double scaleX = (this.A.ScaleY = 1.0);
		scaleTransform.ScaleX = scaleX;
		this.A.Angle = 0.0;
		TranslateTransform translateTransform = this.A;
		scaleX = (this.A.Y = 0.0);
		translateTransform.X = scaleX;
		ScaleTransform scaleTransform2 = this.a;
		scaleX = (this.a.ScaleY = 1.0);
		scaleTransform2.ScaleX = scaleX;
		ScaleTransform scaleTransform3 = this.B;
		scaleX = (this.B.ScaleY = 0.0);
		scaleTransform3.ScaleX = scaleX;
		TranslateTransform translateTransform2 = this.b;
		scaleX = (this.b.Y = 0.0);
		translateTransform2.X = scaleX;
		this.b.Opacity = 0.0;
		Ellipse ellipse = this.a;
		Ellipse ellipse2 = this.B;
		double num6 = (this.b.Opacity = 0.25);
		scaleX = (ellipse2.Opacity = num6);
		ellipse.Opacity = scaleX;
		TextBlock textBlock = this.a;
		scaleX = (this.B.Opacity = 0.0);
		textBlock.Opacity = scaleX;
		TranslateTransform translateTransform3 = this.a;
		TranslateTransform translateTransform4 = this.a;
		TranslateTransform translateTransform5 = this.B;
		double num10 = (this.B.Y = 0.0);
		num6 = (translateTransform5.X = num10);
		scaleX = (translateTransform4.Y = num6);
		translateTransform3.X = scaleX;
		this.B.Visibility = Visibility.Collapsed;
		this.C.Visibility = Visibility.Collapsed;
		this.b.Visibility = Visibility.Collapsed;
		this.c.Visibility = Visibility.Collapsed;
		this.D.Visibility = Visibility.Collapsed;
		this.d.Visibility = Visibility.Collapsed;
		this.A.Children.Clear();
	}

	private static void A(Animatable P_0, DependencyProperty P_1, double P_2, double P_3, double P_4, int P_5 = 30)
	{
		DoubleAnimation timeline = new DoubleAnimation(P_2, P_3, TimeSpan.FromSeconds(P_4))
		{
			AutoReverse = true,
			RepeatBehavior = RepeatBehavior.Forever,
			EasingFunction = new SineEase
			{
				EasingMode = EasingMode.EaseInOut
			}
		};
		P_0.BeginAnimation(P_1, Motion.Ambient(timeline, P_5));
	}

	private static Brush A(byte P_0, byte P_1, byte P_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(P_0, P_1, P_2));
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
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ain(), UriKind.Relative);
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
			this.A = (Canvas)P_1;
			break;
		case 2:
			this.a = (Canvas)P_1;
			break;
		case 3:
			this.A = (ScaleTransform)P_1;
			break;
		case 4:
			this.A = (RotateTransform)P_1;
			break;
		case 5:
			this.A = (TranslateTransform)P_1;
			break;
		case 6:
			this.A = (Image)P_1;
			break;
		case 7:
			this.B = (Canvas)P_1;
			break;
		case 8:
			this.A = (Path)P_1;
			break;
		case 9:
			this.A = (Rectangle)P_1;
			break;
		case 10:
			this.a = (Rectangle)P_1;
			break;
		case 11:
			this.b = (Canvas)P_1;
			break;
		case 12:
			this.a = (ScaleTransform)P_1;
			break;
		case 13:
			this.A = (Ellipse)P_1;
			break;
		case 14:
			this.A = (TextBlock)P_1;
			break;
		case 15:
			this.C = (Canvas)P_1;
			break;
		case 16:
			this.a = (TextBlock)P_1;
			break;
		case 17:
			this.a = (TranslateTransform)P_1;
			break;
		case 18:
			this.B = (TextBlock)P_1;
			break;
		case 19:
			this.B = (TranslateTransform)P_1;
			break;
		case 20:
			this.c = (Canvas)P_1;
			break;
		case 21:
			this.a = (Ellipse)P_1;
			break;
		case 22:
			this.B = (Ellipse)P_1;
			break;
		case 23:
			this.b = (Ellipse)P_1;
			break;
		case 24:
			this.D = (Canvas)P_1;
			break;
		case 25:
			this.b = (TextBlock)P_1;
			break;
		case 26:
			this.b = (TranslateTransform)P_1;
			break;
		case 27:
			this.d = (Canvas)P_1;
			break;
		case 28:
			this.B = (ScaleTransform)P_1;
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
	private void A(object P_0, RoutedEventArgs P_1)
	{
		h.Changed += OnPetChanged;
		A();
		b();
	}

	[CompilerGenerated]
	private void a(object P_0, RoutedEventArgs P_1)
	{
		h.Changed -= OnPetChanged;
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		B();
	}

	[CompilerGenerated]
	private void A(object P_0, DependencyPropertyChangedEventArgs P_1)
	{
		b();
	}

	[CompilerGenerated]
	internal static DoubleAnimationUsingKeyFrames A(double P_0, double P_1)
	{
		return new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromMilliseconds(260L),
			KeyFrames = 
			{
				(DoubleKeyFrame)new LinearDoubleKeyFrame(P_1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(40L))),
				(DoubleKeyFrame)new EasingDoubleKeyFrame(P_0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(260L)))
				{
					EasingFunction = Motion.EaseOut
				}
			}
		};
	}
}

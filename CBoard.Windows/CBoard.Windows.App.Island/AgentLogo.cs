using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;

namespace CBoard.Windows.App.Island;

internal sealed class AgentLogo : Border
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		internal void A(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((AgentLogo)P_0).A();
		}

		internal void a(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((AgentLogo)P_0).A();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public AgentLogo A;

		public bool A;

		internal void A()
		{
			this.A.m_A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(this.A ? 2.4 : 3.0))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
			DoubleAnimation animation = ((!this.A) ? null : Motion.Ambient(new DoubleAnimation(1.0, 0.78, TimeSpan.FromMilliseconds(600L))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			}));
			this.A.m_A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.A.m_A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		}

		internal void a()
		{
			this.A.m_A.BeginAnimation(RotateTransform.AngleProperty, null);
			this.A.m_A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.m_A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		}
	}

	public static readonly DependencyProperty A = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeD(), typeof(string), typeof(AgentLogo), new PropertyMetadata(null, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((AgentLogo)P_0).A();
	}));

	public static readonly DependencyProperty a = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aed(), typeof(bool), typeof(AgentLogo), new PropertyMetadata(false, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((AgentLogo)P_0).A();
	}));

	private static readonly Brush m_A = A(Color.FromRgb(217, 119, 87));

	internal static readonly Brush a = a();

	private static readonly Brush B = A(Color.FromRgb(58, 58, 64));

	private static readonly Brush b = A(Color.FromArgb(36, 0, 0, 0));

	private static readonly Geometry m_A = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeE());

	private static readonly Geometry m_a = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aee());

	private readonly Path m_A = new Path
	{
		Fill = Brushes.White,
		Stretch = Stretch.Uniform,
		RenderTransformOrigin = new Point(0.5, 0.5)
	};

	private readonly RotateTransform m_A = new RotateTransform();

	private readonly ScaleTransform m_A = new ScaleTransform();

	public string? Agent
	{
		get
		{
			return (string)GetValue(AgentLogo.A);
		}
		set
		{
			SetValue(AgentLogo.A, value2);
		}
	}

	public bool Spinning
	{
		get
		{
			return (bool)GetValue(AgentLogo.a);
		}
		set
		{
			SetValue(AgentLogo.a, flag);
		}
	}

	public AgentLogo()
	{
		this.m_A.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)this.m_A,
				(Transform)this.m_A
			}
		};
		Child = this.m_A;
		base.SizeChanged += delegate(object P_0, SizeChangedEventArgs P_1)
		{
			this.m_A.Margin = new Thickness(P_1.NewSize.Width * 0.2);
		};
		A();
	}

	private void A()
	{
		string agent = Agent;
		bool flag = ((agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb() || agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()) ? true : false);
		bool A = !flag;
		agent = Agent;
		Brush background = ((agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()) ? B : ((!(agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())) ? AgentLogo.m_A : AgentLogo.a));
		base.Background = background;
		Path path = this.m_A;
		agent = Agent;
		Geometry data = ((agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()) ? AgentLogo.m_a : ((!(agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())) ? AgentLogo.m_A : null));
		path.Data = data;
		base.BorderBrush = ((Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()) ? b : null);
		base.BorderThickness = new Thickness((Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()) ? 1 : 0);
		Motion.WhileVisible(this, null, null);
		if (!Spinning || !Motion.Enabled)
		{
			this.m_A.BeginAnimation(RotateTransform.AngleProperty, null);
			this.m_A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.m_A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			return;
		}
		Motion.WhileVisible(this, delegate
		{
			this.m_A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(A ? 2.4 : 3.0))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
			DoubleAnimation animation = ((!A) ? null : Motion.Ambient(new DoubleAnimation(1.0, 0.78, TimeSpan.FromMilliseconds(600L))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			}));
			this.m_A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.m_A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		}, delegate
		{
			this.m_A.BeginAnimation(RotateTransform.AngleProperty, null);
			this.m_A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.m_A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		});
	}

	private static Geometry A(string P_0)
	{
		Geometry geometry = Geometry.Parse(P_0);
		geometry.Freeze();
		return geometry;
	}

	private static Brush a()
	{
		Rect rect = new Rect(0.0, 0.0, 1.0, 1.0);
		BitmapImage imageSource = new BitmapImage(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aec()));
		DrawingBrush drawingBrush = new DrawingBrush(new DrawingGroup
		{
			Children = 
			{
				(Drawing)new GeometryDrawing(Brushes.White, null, new RectangleGeometry(rect)),
				(Drawing)new ImageDrawing(imageSource, rect)
			}
		});
		drawingBrush.Stretch = Stretch.Fill;
		drawingBrush.Freeze();
		return drawingBrush;
	}

	private static Brush A(Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	[CompilerGenerated]
	private void A(object P_0, SizeChangedEventArgs P_1)
	{
		this.m_A.Margin = new Thickness(P_1.NewSize.Width * 0.2);
	}
}

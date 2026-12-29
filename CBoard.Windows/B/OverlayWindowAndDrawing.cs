using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using b;

namespace B
{
	internal sealed class P : Window
	{
		private const double m_A = 64.0;

		private const double m_a = 6.0;

		private const int m_A = 3;

		private const double B = 220.0;

		private const double b = 14.0;

		private nint m_A;

		public P()
		{
			base.WindowStyle = WindowStyle.None;
			base.AllowsTransparency = true;
			base.Background = Brushes.Transparent;
			base.Topmost = true;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.ResizeMode = ResizeMode.NoResize;
			base.SizeToContent = SizeToContent.WidthAndHeight;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			base.IsHitTestVisible = false;
			base.Opacity = 0.75;
			base.SourceInitialized += delegate
			{
				global::b.f.A(new WindowInteropHelper(this).Handle, true, false);
			};
		}

		public void A(IReadOnlyList<ImageSource?> pictures)
		{
			int num = Math.Min(3, pictures.Count);
			Canvas canvas = new Canvas
			{
				Width = 64.0 + (double)(num - 1) * 6.0 + 22.0,
				Height = 64.0 + (double)(num - 1) * 6.0 + 18.0
			};
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Border obj = new Border
				{
					Width = 64.0,
					Height = 64.0,
					CornerRadius = new CornerRadius(10.0),
					BorderThickness = new Thickness(2.0),
					BorderBrush = Brushes.White
				};
				ImageSource imageSource = pictures[num2];
				obj.Background = ((imageSource != null) ? ((Brush)new ImageBrush(imageSource)
				{
					Stretch = Stretch.UniformToFill
				}) : ((Brush)Brushes.Gray));
				obj.Effect = a();
				Border element = obj;
				Canvas.SetLeft(element, 4.0 + (double)num2 * 6.0);
				Canvas.SetTop(element, 10.0 + (double)num2 * 6.0);
				canvas.Children.Add(element);
			}
			if (pictures.Count > 1)
			{
				Border border = new Border
				{
					MinWidth = 22.0,
					Height = 22.0,
					Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
					CornerRadius = new CornerRadius(11.0),
					Child = new TextBlock
					{
						Text = pictures.Count.ToString(CultureInfo.CurrentCulture),
						Foreground = Brushes.White,
						FontSize = 12.0,
						FontWeight = FontWeights.SemiBold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center
					}
				};
				border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
				Canvas.SetLeft(border, 56.0);
				canvas.Children.Add(border);
			}
			A(canvas);
		}

		public void A(Geometry P_0, string P_1)
		{
			Path path = new Path
			{
				Data = P_0,
				Width = 16.0,
				Height = 16.0,
				Stretch = Stretch.Uniform,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 1.0, 8.0, 0.0)
			};
			path.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			TextBlock textBlock = new TextBlock
			{
				Text = P_1,
				FontSize = 12.0,
				TextWrapping = TextWrapping.Wrap,
				TextTrimming = TextTrimming.CharacterEllipsis,
				MaxHeight = 34.0
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			Border border = new Border
			{
				MaxWidth = 220.0,
				Margin = new Thickness(4.0, 4.0, 10.0, 10.0),
				Padding = new Thickness(10.0, 8.0, 12.0, 8.0),
				CornerRadius = new CornerRadius(12.0),
				BorderThickness = new Thickness(1.5),
				Effect = a(),
				Child = new DockPanel
				{
					Children = 
					{
						(UIElement)path,
						(UIElement)textBlock
					}
				}
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			A(border);
		}

		public void A(GiveFeedbackEventArgs P_0)
		{
			if (global::b.f.A(out Point point))
			{
				if (this.m_A != IntPtr.Zero && global::b.f.A(this.m_A, out var size))
				{
					double num = 14.0 * VisualTreeHelper.GetDpi(this).DpiScaleX;
					global::b.f.A(this.m_A, new Point(point.X + num + size.Width / 2.0, point.Y + num + size.Height / 2.0), true);
				}
				if (P_0.Effects == DragDropEffects.None && global::b.f.a(point))
				{
					P_0.UseDefaultCursors = false;
					Mouse.SetCursor(Cursors.Arrow);
					P_0.Handled = true;
				}
			}
		}

		public void A()
		{
			Hide();
			base.Content = null;
		}

		private void A(UIElement P_0)
		{
			base.Content = P_0;
			this.m_A = new WindowInteropHelper(this).EnsureHandle();
			base.Left = -10000.0;
			base.Top = -10000.0;
			Show();
		}

		private static DropShadowEffect a()
		{
			return new DropShadowEffect
			{
				BlurRadius = 8.0,
				ShadowDepth = 1.0,
				Opacity = 0.35
			};
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			global::b.f.A(new WindowInteropHelper(this).Handle, true, false);
		}
	}
	internal readonly struct p : IEquatable<p>
	{
		[CompilerGenerated]
		private readonly Point m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly Rect m_A;

		public Point BottomCenter
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = point;
			}
		}

		public double HalfFlat
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public Rect Bounds
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = rect;
			}
		}

		public p(Point BottomCenter, double HalfFlat, Rect Bounds)
		{
			this.m_A = BottomCenter;
			this.m_A = HalfFlat;
			this.m_A = Bounds;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFA());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFa());
			P_0.Append(BottomCenter.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFB());
			P_0.Append(HalfFlat.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eE());
			P_0.Append(Bounds.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(p P_0, p P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(p P_0, p P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Point>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Rect>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is p)
			{
				return Equals((p)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(p other)
		{
			if (EqualityComparer<Point>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<Rect>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out Point P_0, out double P_1, out Rect P_2)
		{
			P_0 = BottomCenter;
			P_1 = HalfFlat;
			P_2 = Bounds;
		}
	}
}
namespace b
{
	internal sealed class P : FrameworkElement
	{
		private readonly DrawingVisual m_A = new DrawingVisual();

		protected override int VisualChildrenCount => 1;

		public P()
		{
			base.IsHitTestVisible = false;
			AddVisualChild(this.m_A);
		}

		public void A(Drawing? P_0)
		{
			using DrawingContext drawingContext = this.m_A.RenderOpen();
			if (P_0 != null)
			{
				drawingContext.DrawDrawing(P_0);
			}
		}

		protected override Visual GetVisualChild(int index)
		{
			return this.m_A;
		}
	}
	internal readonly struct p : IEquatable<p>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly TimeSpan m_A;

		[CompilerGenerated]
		private readonly TimeSpan a;

		public static readonly p A = new p(null, -1, TimeSpan.Zero, TimeSpan.Zero);

		public string? Text
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = text;
			}
		}

		public int Dots
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public TimeSpan Start
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = timeSpan;
			}
		}

		public TimeSpan End
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = timeSpan;
			}
		}

		public p(string? Text, int Dots, TimeSpan Start, TimeSpan End)
		{
			this.m_A = Text;
			this.m_A = Dots;
			this.m_A = Start;
			a = End;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajO());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ew());
			P_0.Append((object?)Text);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajo());
			P_0.Append(Dots.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaj());
			P_0.Append(Start.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajP());
			P_0.Append(End.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(p P_0, p P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(p P_0, p P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<string>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is p)
			{
				return Equals((p)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(p other)
		{
			if (EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<TimeSpan>.Default.Equals(a, other.a);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out int P_1, out TimeSpan P_2, out TimeSpan P_3)
		{
			P_0 = Text;
			P_1 = Dots;
			P_2 = Start;
			P_3 = End;
		}
	}
}

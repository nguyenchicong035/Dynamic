using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Views;
using a;

namespace C;

internal readonly struct L : IEquatable<L>
{
	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly double? m_A;

	[CompilerGenerated]
	private readonly double? a;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly double? B;

	[CompilerGenerated]
	private readonly int a;

	public bool Thirsty
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = flag;
		}
	}

	public double? Watering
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

	public double? Sparkle
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = num;
		}
	}

	public int SparklePlot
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

	public double? Seed
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = num;
		}
	}

	public int SeedPlot
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = num;
		}
	}

	public L(bool Thirsty, double? Watering = null, double? Sparkle = null, int SparklePlot = -1, double? Seed = null, int SeedPlot = -1)
	{
		this.m_A = Thirsty;
		this.m_A = Watering;
		this.a = Sparkle;
		this.m_A = SparklePlot;
		B = Seed;
		a = SeedPlot;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNs());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNT());
		P_0.Append(Thirsty.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNt());
		P_0.Append(Watering.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNU());
		P_0.Append(Sparkle.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNu());
		P_0.Append(SparklePlot.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNR());
		P_0.Append(Seed.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNV());
		P_0.Append(SeedPlot.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(L P_0, L P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(L P_0, L P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<bool>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is L)
		{
			return Equals((L)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(L other)
	{
		if (EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double?>.Default.Equals(this.a, other.a) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double?>.Default.Equals(B, other.B))
		{
			return EqualityComparer<int>.Default.Equals(a, other.a);
		}
		return false;
	}

	[CompilerGenerated]
	public void A(out bool P_0, out double? P_1, out double? P_2, out int P_3, out double? P_4, out int P_5)
	{
		P_0 = Thirsty;
		P_1 = Watering;
		P_2 = Sparkle;
		P_3 = SparklePlot;
		P_4 = Seed;
		P_5 = SeedPlot;
	}
}
internal static class l
{
	public sealed class A(string Title, string Line, string? Avatar, string? AvatarName, string? Seed, string? Sign, IReadOnlyList<M> Plots, string Date, int Current = -1, string Ground = "meadow", bool Premium = false) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private readonly string? c;

		[CompilerGenerated]
		private readonly IReadOnlyList<M> m_A;

		[CompilerGenerated]
		private readonly string D;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly string d;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return this.Title;
			}
			[CompilerGenerated]
			init
			{
				this.Title = text;
			}
		}

		public string Line
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public string? Avatar
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = text;
			}
		}

		public string? AvatarName
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = text;
			}
		}

		public string? Seed
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = text;
			}
		}

		public string? Sign
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = text;
			}
		}

		public IReadOnlyList<M> Plots
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = readOnlyList;
			}
		}

		public string Date
		{
			[CompilerGenerated]
			get
			{
				return D;
			}
			[CompilerGenerated]
			init
			{
				D = text;
			}
		}

		public int Current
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

		public string Ground
		{
			[CompilerGenerated]
			get
			{
				return d;
			}
			[CompilerGenerated]
			init
			{
				d = text;
			}
		}

		public bool Premium
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public A(string Title, string Line, string? Avatar, string? AvatarName, string? Seed, string? Sign, IReadOnlyList<M> Plots, string Date, int Current = -1, string Ground = "meadow", bool Premium = false)
		{
			this.m_A = Title;
			a = Line;
			B = Avatar;
			b = AvatarName;
			C = Seed;
			c = Sign;
			this.m_A = Plots;
			D = Date;
			this.m_A = Current;
			d = Ground;
			this.m_A = Premium;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EV());
			P_0.Append((object?)Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTB());
			P_0.Append((object?)Line);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
			P_0.Append((object?)Avatar);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTb());
			P_0.Append((object?)AvatarName);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNR());
			P_0.Append((object?)Seed);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTC());
			P_0.Append((object?)Sign);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTc());
			P_0.Append(Plots);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTD());
			P_0.Append((object?)Date);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTd());
			P_0.Append(Current.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTE());
			P_0.Append((object?)Ground);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cH());
			P_0.Append(Premium.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Title)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<IReadOnlyList<M>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Title, other.Title) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<string>.Default.Equals(c, other.c) && EqualityComparer<IReadOnlyList<M>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(D, other.D) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(d, other.d))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			b = original.b;
			C = original.C;
			c = original.c;
			this.m_A = original.m_A;
			D = original.D;
			this.m_A = original.m_A;
			d = original.d;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string? Avatar, out string? AvatarName, out string? Seed, out string? Sign, out IReadOnlyList<M> P_6, out string P_7, out int P_8, out string P_9, out bool P_10)
		{
			P_0 = Title;
			P_1 = Line;
			Avatar = this.Avatar;
			AvatarName = this.AvatarName;
			Seed = this.Seed;
			Sign = this.Sign;
			P_6 = Plots;
			P_7 = Date;
			P_8 = Current;
			P_9 = Ground;
			P_10 = Premium;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public A A;

		internal string A(string P_0)
		{
			return o.a(P_0, this.A.Premium);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public char[] A;

		internal bool A(char P_0)
		{
			return !((ReadOnlySpan<char>)this.A).Contains(P_0);
		}
	}

	public const int A = 880;

	public const int a = 720;

	private const double m_A = 440.0;

	private const double m_a = 360.0;

	private const double m_B = 62.0;

	private const double b = 44.0;

	private const double C = 192.0;

	private static readonly Brush m_A = A(728113u);

	private static readonly Brush m_a = A(5991296u);

	public static BitmapSource A(A P_0)
	{
		k k2 = new k(20.0, decorated: false);
		k2.A(P_0.Ground, false);
		k2.A(P_0.Plots, P_0.Current, (string text) => o.a(text, P_0.Premium));
		k2.A(0.0, false, new L(Thirsty: false));
		Grid grid = new Grid
		{
			Width = 400.0,
			Height = 254.0
		};
		grid.Children.Add(k2);
		string sign = P_0.Sign;
		if (sign != null)
		{
			grid.Children.Add(A(sign, P_0));
		}
		Grid grid2 = new Grid();
		grid2.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(62.0)
		});
		grid2.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(254.0)
		});
		grid2.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(44.0)
		});
		DockPanel element = a(P_0);
		DockPanel element2 = B(P_0);
		Grid.SetRow(grid, 1);
		Grid.SetRow(element2, 2);
		grid2.Children.Add(element);
		grid2.Children.Add(grid);
		grid2.Children.Add(element2);
		Border border = new Border
		{
			Width = 440.0,
			Height = 360.0,
			CornerRadius = new CornerRadius(24.0),
			Background = Brushes.White,
			Child = grid2
		};
		TextOptions.SetTextFormattingMode(border, TextFormattingMode.Ideal);
		border.Measure(new Size(440.0, 360.0));
		border.Arrange(new Rect(0.0, 0.0, 440.0, 360.0));
		border.UpdateLayout();
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(880, 720, 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(border);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	public static byte[] A(BitmapSource P_0)
	{
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(P_0));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	public static BitmapSource OnWhite(BitmapSource picture)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			Rect rectangle = new Rect(0.0, 0.0, (double)(picture.PixelWidth * 96) / 192.0, (double)(picture.PixelHeight * 96) / 192.0);
			drawingContext.DrawRectangle(Brushes.White, null, rectangle);
			drawingContext.DrawImage(picture, rectangle);
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(picture.PixelWidth, picture.PixelHeight, 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	public static string A(string? friend, DateTime P_1)
	{
		char[] A = Path.GetInvalidFileNameChars();
		string text = new string((friend ?? string.Empty).Where((char value) => !((ReadOnlySpan<char>)A).Contains(value)).ToArray()).Trim().TrimEnd('.');
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendFormatted((text.Length > 0) ? text : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNv());
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNW());
		defaultInterpolatedStringHandler.AppendFormatted(P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNw());
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static DockPanel a(A P_0)
	{
		AvatarView element = new AvatarView
		{
			Size = 30.0,
			Avatar = P_0.Avatar,
			NameText = P_0.AvatarName,
			Seed = P_0.Seed,
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		DockPanel.SetDock(element, Dock.Left);
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = P_0.Title,
			FontSize = 16.0,
			LineHeight = 20.0,
			FontWeight = FontWeights.ExtraBold,
			Foreground = l.m_A,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = P_0.Line,
			FontSize = 12.0,
			LineHeight = 15.0,
			Foreground = l.m_a,
			Margin = new Thickness(0.0, 1.0, 0.0, 0.0),
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		return new DockPanel
		{
			Margin = new Thickness(20.0, 8.0, 20.0, 4.0),
			Children = 
			{
				(UIElement)element,
				(UIElement)stackPanel
			}
		};
	}

	private static DockPanel B(A P_0)
	{
		TextBlock element = new TextBlock
		{
			Text = P_0.Date,
			FontSize = 12.0,
			Foreground = l.m_a,
			VerticalAlignment = VerticalAlignment.Center
		};
		DockPanel.SetDock(element, Dock.Right);
		Image element2 = new Image
		{
			Width = 16.0,
			Height = 15.0,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			Source = new BitmapImage(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aV() + typeof(l).Assembly.GetName().Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNX()))
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel.Children.Add(element2);
		stackPanel.Children.Add(new TextBlock
		{
			Text = global::a.A.Snap_Brand,
			FontSize = 12.0,
			Foreground = l.m_a,
			VerticalAlignment = VerticalAlignment.Center
		});
		return new DockPanel
		{
			Margin = new Thickness(20.0, 2.0, 20.0, 6.0),
			Children = 
			{
				(UIElement)element,
				(UIElement)stackPanel
			}
		};
	}

	private static Grid A(string P_0, A P_1)
	{
		SolidColorBrush solidColorBrush = A(8014370u);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel.Children.Add(new AvatarView
		{
			Size = 13.0,
			Avatar = P_1.Avatar,
			NameText = P_1.AvatarName,
			Seed = P_1.Seed,
			VerticalAlignment = VerticalAlignment.Center
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = P_0,
			FontSize = 10.5,
			FontWeight = FontWeights.ExtraBold,
			Foreground = A(4006671u),
			Margin = new Thickness(5.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		});
		return new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(12.0, 0.0, 0.0, 9.0),
			Children = 
			{
				(UIElement)new Border
				{
					Width = 3.0,
					Height = 7.0,
					Background = solidColorBrush,
					CornerRadius = new CornerRadius(0.0, 0.0, 1.0, 1.0),
					HorizontalAlignment = HorizontalAlignment.Left,
					VerticalAlignment = VerticalAlignment.Bottom,
					Margin = new Thickness(10.0, 0.0, 0.0, -7.0)
				},
				(UIElement)new Border
				{
					Width = 3.0,
					Height = 7.0,
					Background = solidColorBrush,
					CornerRadius = new CornerRadius(0.0, 0.0, 1.0, 1.0),
					HorizontalAlignment = HorizontalAlignment.Right,
					VerticalAlignment = VerticalAlignment.Bottom,
					Margin = new Thickness(0.0, 0.0, 10.0, -7.0)
				},
				(UIElement)new Border
				{
					Height = 17.0,
					CornerRadius = new CornerRadius(4.0),
					Padding = new Thickness(3.0, 0.0, 8.0, 0.0),
					BorderBrush = solidColorBrush,
					BorderThickness = new Thickness(1.5),
					Background = new LinearGradientBrush(Color.FromRgb(224, 168, 102), Color.FromRgb(201, 138, 75), 90.0),
					Effect = new DropShadowEffect
					{
						BlurRadius = 4.0,
						ShadowDepth = 2.0,
						Direction = 270.0,
						Opacity = 0.3,
						Color = Color.FromRgb(40, 25, 10)
					},
					Child = stackPanel
				}
			}
		};
	}

	private static SolidColorBrush A(uint P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb((byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}
}

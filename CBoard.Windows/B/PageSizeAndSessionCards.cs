using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Island;
using CBoard.Windows.Office.Pdf;
using a;

namespace B
{
	internal sealed class B
	{
		[CompilerGenerated]
		private sealed class A
		{
			public CancellationToken A;

			public string A;

			public string a;

			public int A;

			internal BitmapSource A()
			{
				this.A.ThrowIfCancellationRequested();
				using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(this.A, a);
				SizeF sizeF = pdfiumDocument.PageSize(this.A);
				RenderedPage renderedPage = pdfiumDocument.Render(this.A, 11520f / Math.Max(sizeF.Width, sizeF.Height));
				BitmapSource bitmapSource = BitmapSource.Create(renderedPage.Width, renderedPage.Height, 96.0, 96.0, PixelFormats.Bgra32, null, renderedPage.Bgra, renderedPage.Stride);
				bitmapSource.Freeze();
				return bitmapSource;
			}
		}

		internal const int A = 40;

		private readonly SemaphoreSlim m_A = new SemaphoreSlim(1);

		private readonly Dictionary<(string Path, string? Password, int Page), BitmapSource> m_A = new Dictionary<(string, string, int), BitmapSource>();

		private readonly Queue<(string Path, string? Password, int Page)> m_A = new Queue<(string, string, int)>();

		internal async Task<BitmapSource> A(string P_0, string? password, int P_2, CancellationToken P_3)
		{
			await this.m_A.WaitAsync(P_3);
			try
			{
				(string path, string password, int page) tuple = (path: P_0, password: password, page: P_2);
				if (this.m_A.TryGetValue(tuple, out BitmapSource value))
				{
					return value;
				}
				BitmapSource bitmapSource = await Task.Run(delegate
				{
					P_3.ThrowIfCancellationRequested();
					using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(P_0, password);
					SizeF sizeF = pdfiumDocument.PageSize(P_2);
					RenderedPage renderedPage = pdfiumDocument.Render(P_2, 11520f / Math.Max(sizeF.Width, sizeF.Height));
					BitmapSource bitmapSource2 = BitmapSource.Create(renderedPage.Width, renderedPage.Height, 96.0, 96.0, PixelFormats.Bgra32, null, renderedPage.Bgra, renderedPage.Stride);
					bitmapSource2.Freeze();
					return bitmapSource2;
				}, P_3);
				P_3.ThrowIfCancellationRequested();
				if (this.m_A.Count == 40)
				{
					this.m_A.Remove(this.m_A.Dequeue());
				}
				this.m_A.Add(tuple, bitmapSource);
				this.m_A.Enqueue(tuple);
				return bitmapSource;
			}
			finally
			{
				this.m_A.Release();
			}
		}

		internal async Task A()
		{
			await this.m_A.WaitAsync();
			try
			{
				this.m_A.Clear();
				this.m_A.Clear();
			}
			finally
			{
				this.m_A.Release();
			}
		}
	}
	internal sealed class b(double Width, double Height, bool Landscape) : IEquatable<b>
	{
		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(b);
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return this.Width;
			}
			[CompilerGenerated]
			init
			{
				this.Width = num;
			}
		}

		public double Height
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

		public bool Landscape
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

		public b(double Width, double Height, bool Landscape)
		{
			this.m_A = Width;
			a = Height;
			this.m_A = Landscape;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ade());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adF());
			P_0.Append(Width.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ada());
			P_0.Append(Height.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adf());
			P_0.Append(Landscape.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(b? P_0, b? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(b? P_0, b? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.Width)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as b);
		}

		[CompilerGenerated]
		public bool Equals(b? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(this.Width, other.Width) && EqualityComparer<double>.Default.Equals(a, other.a))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public b A()
		{
			return new b(this);
		}

		[CompilerGenerated]
		private b(b original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out double P_0, out double P_1, out bool P_2)
		{
			P_0 = Width;
			P_1 = Height;
			P_2 = Landscape;
		}
	}
}
namespace b
{
	internal sealed class B(string Title, string Host, string State, Brush PillBrush, Brush PillInk, AgentSession Session) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string m_B;

		[CompilerGenerated]
		private readonly Brush m_A;

		[CompilerGenerated]
		private readonly Brush a;

		[CompilerGenerated]
		private readonly AgentSession m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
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

		public string Host
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public string State
		{
			[CompilerGenerated]
			get
			{
				return m_B;
			}
			[CompilerGenerated]
			init
			{
				m_B = text;
			}
		}

		public Brush PillBrush
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = brush;
			}
		}

		public Brush PillInk
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = brush;
			}
		}

		public AgentSession Session
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = agentSession;
			}
		}

		public string? Agent => Session.Agent;

		public bool Working => Session.State == AgentSessionState.Working;

		public string DismissTip => global::a.A.Session_Dismiss;

		public bool IsPhone => (object)Session.Phone != null;

		public bool Confirm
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

		public bool Leaving
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = flag;
			}
		}

		public string Stop => global::a.A.PhoneAgent_Stop;

		public string Cancel => global::a.A.PhoneAgent_Cancel;

		public string StopTitle => global::a.A.A(global::a.A.PhoneAgent_StopTitle, Title);

		public string StopBody => global::a.A.A(global::a.A.PhoneAgent_StopBody, Session.Phone?.Kind ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());

		public string StopLabel => global::a.A.A(global::a.A.PhoneAgent_StopLabel, Title, Session.Phone?.Kind ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());

		public B(string Title, string Host, string State, Brush PillBrush, Brush PillInk, AgentSession Session)
		{
			this.m_A = Title;
			this.a = Host;
			m_B = State;
			this.m_A = PillBrush;
			this.a = PillInk;
			this.m_A = Session;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIc());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aID());
			P_0.Append((object?)Host);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aId());
			P_0.Append((object?)State);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIE());
			P_0.Append(PillBrush);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIe());
			P_0.Append(PillInk);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIF());
			P_0.Append(Session);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIf());
			P_0.Append((object?)Agent);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIG());
			P_0.Append(Working.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIg());
			P_0.Append((object?)DismissTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIH());
			P_0.Append(IsPhone.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIh());
			P_0.Append(Confirm.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aII());
			P_0.Append(Leaving.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIi());
			P_0.Append((object?)Stop);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaK());
			P_0.Append((object?)Cancel);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIJ());
			P_0.Append((object?)StopTitle);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIj());
			P_0.Append((object?)StopBody);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIK());
			P_0.Append((object?)StopLabel);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(B? P_0, B? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(B? P_0, B? P_1)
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Title)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_B)) * -1521134295 + EqualityComparer<Brush>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Brush>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<AgentSession>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as B);
		}

		[CompilerGenerated]
		public bool Equals(B? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Title, other.Title) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(m_B, other.m_B) && EqualityComparer<Brush>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Brush>.Default.Equals(this.a, other.a) && EqualityComparer<AgentSession>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public B A()
		{
			return new B(this);
		}

		[CompilerGenerated]
		private B(B original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			m_B = original.m_B;
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out Brush P_3, out Brush P_4, out AgentSession P_5)
		{
			P_0 = Title;
			P_1 = Host;
			P_2 = State;
			P_3 = PillBrush;
			P_4 = PillInk;
			P_5 = Session;
		}
	}
	internal sealed class b
	{
		[CompilerGenerated]
		private readonly Canvas m_A = new Canvas();

		[CompilerGenerated]
		private readonly Canvas a = new Canvas();

		[CompilerGenerated]
		private readonly Border m_A = new Border
		{
			Effect = new BlurEffect
			{
				RenderingBias = RenderingBias.Performance
			}
		};

		[CompilerGenerated]
		private readonly Border a = new Border
		{
			BorderThickness = new Thickness(2.0)
		};

		[CompilerGenerated]
		private readonly Grid m_A = new Grid
		{
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new ScaleTransform()
		};

		[CompilerGenerated]
		private readonly ShadowBorder m_A = new ShadowBorder();

		[CompilerGenerated]
		private readonly Border B = new Border();

		[CompilerGenerated]
		private readonly Canvas B = new Canvas
		{
			ClipToBounds = true
		};

		[CompilerGenerated]
		private readonly Border m_b = new Border();

		[CompilerGenerated]
		private readonly Ellipse m_A = new Ellipse
		{
			Width = 160.0,
			Height = 90.0
		};

		[CompilerGenerated]
		private readonly Ellipse a = new Ellipse
		{
			Width = 160.0,
			Height = 90.0
		};

		[CompilerGenerated]
		private readonly Path m_A = new Path();

		[CompilerGenerated]
		private readonly Path a = new Path();

		[CompilerGenerated]
		private readonly Path B = new Path
		{
			StrokeThickness = 1.2,
			StrokeLineJoin = PenLineJoin.Round
		};

		[CompilerGenerated]
		private readonly Canvas m_b = new Canvas();

		[CompilerGenerated]
		private readonly Path m_b = A(5.0, 0.35);

		[CompilerGenerated]
		private readonly Path C = A(1.5, 1.0);

		[CompilerGenerated]
		private readonly Path c = A(2.5, 0.3);

		[CompilerGenerated]
		private readonly Path D = A(0.8, 0.9);

		[CompilerGenerated]
		private readonly Canvas C = new Canvas
		{
			Effect = new DropShadowEffect
			{
				ShadowDepth = 0.0,
				BlurRadius = 4.0,
				Opacity = 0.8,
				RenderingBias = RenderingBias.Performance
			}
		};

		public const int A = 60;

		[CompilerGenerated]
		private readonly Ellipse[] m_A = new Ellipse[60];

		internal static readonly (double X, double Y, double R)[] A = new(double, double, double)[18]
		{
			(44.0, 6.0, 2.3),
			(70.0, 32.0, 2.9),
			(92.0, 8.0, 3.6),
			(118.0, 31.0, 2.1),
			(140.0, 5.0, 2.6),
			(163.0, 33.0, 3.4),
			(186.0, 7.0, 2.2),
			(207.0, 30.0, 4.2),
			(228.0, 6.0, 2.9),
			(250.0, 32.0, 2.3),
			(268.0, 9.0, 4.4),
			(286.0, 31.0, 2.6),
			(300.0, 5.0, 2.1),
			(314.0, 33.0, 3.6),
			(330.0, 8.0, 2.9),
			(347.0, 29.0, 2.3),
			(356.0, 15.0, 2.0),
			(58.0, 20.0, 1.8)
		};

		[CompilerGenerated]
		private readonly Canvas c = new Canvas
		{
			Effect = new DropShadowEffect
			{
				ShadowDepth = 0.0,
				BlurRadius = 3.0,
				Opacity = 1.0,
				RenderingBias = RenderingBias.Performance
			}
		};

		[CompilerGenerated]
		private readonly Path[] m_A = new Path[18];

		[CompilerGenerated]
		private readonly Canvas D = new Canvas
		{
			OpacityMask = new LinearGradientBrush
			{
				MappingMode = BrushMappingMode.Absolute,
				StartPoint = new Point(30.0, 0.0),
				EndPoint = new Point(90.0, 0.0),
				GradientStops = 
				{
					new GradientStop(Colors.Transparent, 0.0),
					new GradientStop(Colors.Black, 1.0)
				}
			}
		};

		[CompilerGenerated]
		private readonly Path d = A(4.0, 1.0);

		[CompilerGenerated]
		private readonly Path E = A(1.4, 1.0);

		[CompilerGenerated]
		private readonly Ellipse B = new Ellipse
		{
			Width = 4.0,
			Height = 4.0
		};

		[CompilerGenerated]
		private readonly Canvas d = new Canvas();

		[CompilerGenerated]
		private readonly Border C = new Border
		{
			BorderThickness = new Thickness(1.5)
		};

		public const int a = 14;

		[CompilerGenerated]
		private readonly Canvas[] m_A = new Canvas[2];

		[CompilerGenerated]
		private readonly Path[] a = new Path[2];

		[CompilerGenerated]
		private readonly Path[][] m_A = new Path[2][];

		[CompilerGenerated]
		private readonly StackPanel m_A = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};

		[CompilerGenerated]
		private readonly StackPanel a = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Height = 14.0
		};

		[CompilerGenerated]
		private readonly Rectangle[] m_A = new Rectangle[4];

		[CompilerGenerated]
		private readonly StackPanel B = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Height = 10.0
		};

		[CompilerGenerated]
		private readonly Rectangle[] a = new Rectangle[8];

		[CompilerGenerated]
		private readonly Ellipse m_b = new Ellipse
		{
			Width = 6.0,
			Height = 6.0,
			Margin = new Thickness(4.0, 0.0, 4.0, 0.0),
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new ScaleTransform()
		};

		[CompilerGenerated]
		private TextBlock? m_A;

		[CompilerGenerated]
		private TextBlock? a;

		public Canvas Outer
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Canvas Halo
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Border Glow
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Border Ring
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Grid BgCopy
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public ShadowBorder BgFill
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Border BgTint
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
		}

		public Canvas Inner
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
		}

		public Border InnerTint
		{
			[CompilerGenerated]
			get
			{
				return this.m_b;
			}
		}

		public Ellipse Aurora1
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Ellipse Aurora2
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Path WaveBack
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Path WaveFront
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Path WaveCrest
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
		}

		public Canvas Bolt
		{
			[CompilerGenerated]
			get
			{
				return this.m_b;
			}
		}

		public Path BoltGlow
		{
			[CompilerGenerated]
			get
			{
				return this.m_b;
			}
		}

		public Path BoltCore
		{
			[CompilerGenerated]
			get
			{
				return this.C;
			}
		}

		public Path TwigGlow
		{
			[CompilerGenerated]
			get
			{
				return this.c;
			}
		}

		public Path TwigCore
		{
			[CompilerGenerated]
			get
			{
				return this.D;
			}
		}

		public Canvas Marquee
		{
			[CompilerGenerated]
			get
			{
				return this.C;
			}
		}

		public Ellipse[] Bulbs
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Canvas Sparkle
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
		}

		public Path[] Stars
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Canvas Heart
		{
			[CompilerGenerated]
			get
			{
				return D;
			}
		}

		public Path HeartGlow
		{
			[CompilerGenerated]
			get
			{
				return this.d;
			}
		}

		public Path HeartLine
		{
			[CompilerGenerated]
			get
			{
				return E;
			}
		}

		public Ellipse HeartPen
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
		}

		public Canvas Top
		{
			[CompilerGenerated]
			get
			{
				return d;
			}
		}

		public Border Tube
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
		}

		public Canvas[] Bands
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public Path[] BandGlows
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Path[][] BandSegments
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public StackPanel Indicator
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public StackPanel Eq
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Rectangle[] Bars
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public StackPanel Vu
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
		}

		public Rectangle[] Cells
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
		}

		public Ellipse Dot
		{
			[CompilerGenerated]
			get
			{
				return m_b;
			}
		}

		public TextBlock? Title
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = textBlock;
			}
		}

		public TextBlock? Artist
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			set
			{
				a = textBlock;
			}
		}

		public b()
		{
			Halo.Children.Add(Glow);
			Halo.Children.Add(Ring);
			BgCopy.Children.Add(BgFill);
			BgCopy.Children.Add(BgTint);
			Outer.Children.Add(Halo);
			Outer.Children.Add(BgCopy);
			Inner.Children.Add(InnerTint);
			Inner.Children.Add(Aurora1);
			Inner.Children.Add(Aurora2);
			Inner.Children.Add(WaveBack);
			Inner.Children.Add(WaveFront);
			Inner.Children.Add(WaveCrest);
			Bolt.Children.Add(BoltGlow);
			Bolt.Children.Add(BoltCore);
			Bolt.Children.Add(TwigGlow);
			Bolt.Children.Add(TwigCore);
			Inner.Children.Add(Bolt);
			for (int num = 0; num < Bulbs.Length; num++)
			{
				Bulbs[num] = new Ellipse
				{
					Width = 3.2,
					Height = 3.2,
					RenderTransformOrigin = new Point(0.5, 0.5),
					RenderTransform = new ScaleTransform()
				};
				Marquee.Children.Add(Bulbs[num]);
			}
			Inner.Children.Add(Marquee);
			for (int num2 = 0; num2 < Stars.Length; num2++)
			{
				(double X, double Y, double R) tuple = global::b.b.A[num2];
				double item = tuple.Y;
				double item2 = tuple.R;
				Geometry geometry = Geometry.Parse(FormattableString.Invariant(FormattableStringFactory.Create(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIl(), 0.0 - item2, item2, item2, 0.0 - item2, 0.0 - item2)));
				geometry.Freeze();
				Stars[num2] = new Path
				{
					Data = geometry,
					RenderTransform = new ScaleTransform()
				};
				Canvas.SetTop(Stars[num2], item);
				Sparkle.Children.Add(Stars[num2]);
			}
			Inner.Children.Add(Sparkle);
			Heart.Children.Add(HeartGlow);
			Heart.Children.Add(HeartLine);
			Heart.Children.Add(HeartPen);
			Inner.Children.Add(Heart);
			Top.Children.Add(Tube);
			for (int num3 = 0; num3 < Bands.Length; num3++)
			{
				BandGlows[num3] = new Path
				{
					StrokeThickness = 9.0,
					StrokeLineJoin = PenLineJoin.Round,
					StrokeStartLineCap = PenLineCap.Round,
					StrokeEndLineCap = PenLineCap.Round,
					Effect = new BlurEffect
					{
						Radius = 10.0,
						RenderingBias = RenderingBias.Performance
					}
				};
				Bands[num3] = new Canvas
				{
					Children = { (UIElement)BandGlows[num3] }
				};
				BandSegments[num3] = new Path[14];
				for (int num4 = 0; num4 < 14; num4++)
				{
					BandSegments[num3][num4] = new Path
					{
						StrokeThickness = 3.0,
						StrokeStartLineCap = PenLineCap.Round,
						StrokeEndLineCap = PenLineCap.Round,
						Data = new LineGeometry()
					};
					Bands[num3].Children.Add(BandSegments[num3][num4]);
				}
				Top.Children.Add(Bands[num3]);
			}
			for (int num5 = 0; num5 < Bars.Length; num5++)
			{
				Bars[num5] = new Rectangle
				{
					Width = 3.0,
					Height = 14.0,
					RadiusX = 1.5,
					RadiusY = 1.5,
					Margin = new Thickness(1.0, 0.0, 1.0, 0.0),
					VerticalAlignment = VerticalAlignment.Bottom,
					RenderTransformOrigin = new Point(0.5, 1.0),
					RenderTransform = new ScaleTransform(1.0, 0.22)
				};
				Eq.Children.Add(Bars[num5]);
			}
			for (int num6 = 0; num6 < Cells.Length; num6++)
			{
				Cells[num6] = new Rectangle
				{
					Width = 3.0,
					Height = 10.0,
					Margin = new Thickness(0.0, 0.0, (num6 < Cells.Length - 1) ? 1 : 0, 0.0),
					SnapsToDevicePixels = true
				};
				Vu.Children.Add(Cells[num6]);
			}
			Indicator.Children.Add(Eq);
			Indicator.Children.Add(Vu);
			Indicator.Children.Add(Dot);
			FrameworkElement[] array = new FrameworkElement[4] { Outer, Inner, Top, Indicator };
			for (int num7 = 0; num7 < array.Length; num7++)
			{
				array[num7].IsHitTestVisible = false;
			}
		}

		private static Path A(double P_0, double P_1)
		{
			return new Path
			{
				StrokeThickness = P_0,
				Opacity = P_1,
				StrokeLineJoin = PenLineJoin.Round,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			};
		}
	}
}

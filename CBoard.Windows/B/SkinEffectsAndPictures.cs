using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Island;
using CBoard.Windows.App.Share;
using a;

namespace B
{
	internal sealed class V(SkinFxKind Kind, double X, double Y, double Size, Color Color, double Seconds, double Delay, int Layer) : IEquatable<V>
	{
		[CompilerGenerated]
		private readonly SkinFxKind m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly double B;

		[CompilerGenerated]
		private readonly Color m_A;

		[CompilerGenerated]
		private readonly double b;

		[CompilerGenerated]
		private readonly double C;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(V);
			}
		}

		public SkinFxKind Kind
		{
			[CompilerGenerated]
			get
			{
				return this.Kind;
			}
			[CompilerGenerated]
			init
			{
				this.Kind = skinFxKind;
			}
		}

		public double X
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

		public double Y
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

		public double Size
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

		public Color Color
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = color;
			}
		}

		public double Seconds
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = num;
			}
		}

		public double Delay
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = num;
			}
		}

		public int Layer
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

		public V(SkinFxKind Kind, double X, double Y, double Size, Color Color, double Seconds, double Delay, int Layer)
		{
			this.m_A = Kind;
			this.m_A = X;
			a = Y;
			B = Size;
			this.m_A = Color;
			b = Seconds;
			C = Delay;
			this.m_A = Layer;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afW());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EM());
			P_0.Append(Kind.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBa());
			P_0.Append(X.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBB());
			P_0.Append(Y.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ads());
			P_0.Append(Size.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Em());
			P_0.Append(Color.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afw());
			P_0.Append(Seconds.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afX());
			P_0.Append(Delay.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afx());
			P_0.Append(Layer.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(V? P_0, V? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(V? P_0, V? P_1)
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<SkinFxKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as V);
		}

		[CompilerGenerated]
		public bool Equals(V? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<SkinFxKind>.Default.Equals(this.Kind, other.Kind) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(a, other.a) && EqualityComparer<double>.Default.Equals(B, other.B) && EqualityComparer<Color>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(b, other.b) && EqualityComparer<double>.Default.Equals(C, other.C))
				{
					return EqualityComparer<int>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public V A()
		{
			return new V(this);
		}

		[CompilerGenerated]
		private V(V original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			b = original.b;
			C = original.C;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out SkinFxKind P_0, out double P_1, out double P_2, out double P_3, out Color P_4, out double P_5, out double P_6, out int P_7)
		{
			P_0 = Kind;
			P_1 = X;
			P_2 = Y;
			P_3 = Size;
			P_4 = Color;
			P_5 = Seconds;
			P_6 = Delay;
			P_7 = Layer;
		}
	}
	internal sealed class v(string Id, Func<string> Name, double Aspect, double PillScrim, double PanelScrim, double CardScrim, Point PillAnchor, Point PanelAnchor, Point NoteAnchor, (Color A, Color B) Neon, Color Edge, bool Sweep, IReadOnlyList<V> Fx, double Head = 0.25, double PillZoom = 1.0, double Blur = 24.0, int Set = 1) : IEquatable<v>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly Func<string> m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly double B;

		[CompilerGenerated]
		private readonly double b;

		[CompilerGenerated]
		private readonly Point m_A;

		[CompilerGenerated]
		private readonly Point a;

		[CompilerGenerated]
		private readonly Point B;

		[CompilerGenerated]
		private readonly (Color A, Color B) m_A;

		[CompilerGenerated]
		private readonly Color m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<V> m_A;

		[CompilerGenerated]
		private readonly double C;

		[CompilerGenerated]
		private readonly double c;

		[CompilerGenerated]
		private readonly double D;

		[CompilerGenerated]
		private readonly int m_A;

		private BitmapSource? m_A;

		private BitmapSource? a;

		private bool a;

		private static v? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(v);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public Func<string> Name
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = func;
			}
		}

		public double Aspect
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

		public double PillScrim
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

		public double PanelScrim
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = num;
			}
		}

		public double CardScrim
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = num;
			}
		}

		public Point PillAnchor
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

		public Point PanelAnchor
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = point;
			}
		}

		public Point NoteAnchor
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = point;
			}
		}

		public (Color A, Color B) Neon
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = value;
			}
		}

		public Color Edge
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = color;
			}
		}

		public bool Sweep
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

		public IReadOnlyList<V> Fx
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

		public double Head
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = num;
			}
		}

		public double PillZoom
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = num;
			}
		}

		public double Blur
		{
			[CompilerGenerated]
			get
			{
				return D;
			}
			[CompilerGenerated]
			init
			{
				D = num;
			}
		}

		public int Set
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

		public Uri Picture => new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afY() + Id + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr());

		public v(string Id, Func<string> Name, double Aspect, double PillScrim, double PanelScrim, double CardScrim, Point PillAnchor, Point PanelAnchor, Point NoteAnchor, (Color A, Color B) Neon, Color Edge, bool Sweep, IReadOnlyList<V> Fx, double Head = 0.25, double PillZoom = 1.0, double Blur = 24.0, int Set = 1)
		{
			this.m_A = Id;
			this.m_A = Name;
			this.m_A = Aspect;
			this.a = PillScrim;
			this.B = PanelScrim;
			b = CardScrim;
			this.m_A = PillAnchor;
			this.a = PanelAnchor;
			B = NoteAnchor;
			this.m_A = Neon;
			this.m_A = Edge;
			this.m_A = Sweep;
			this.m_A = Fx;
			C = Head;
			c = PillZoom;
			D = Blur;
			this.m_A = Set;
			base._002Ector();
		}

		public (BitmapSource Picture, BitmapSource Blurred) A(int P_0)
		{
			if (this.m_A == null || this.a == null || (this.m_A.PixelWidth < P_0 && !a))
			{
				v v2 = v.m_A;
				if ((object)v2 != null)
				{
					v2.m_A = (v2.a = null);
				}
				v.m_A = this;
				BitmapSource bitmapSource = A(Picture, 0);
				this.a = W.A(bitmapSource, Blur);
				a = P_0 >= bitmapSource.PixelWidth;
				this.m_A = (a ? bitmapSource : A(Picture, P_0));
			}
			return (Picture: this.m_A, Blurred: this.a);
		}

		public static BitmapSource A(Uri P_0, int P_1)
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.UriSource = P_0;
			bitmapImage.DecodePixelWidth = P_1;
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bM());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append(Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afy());
			P_0.Append(Aspect.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afZ());
			P_0.Append(PillScrim.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afz());
			P_0.Append(PanelScrim.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGA());
			P_0.Append(CardScrim.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGa());
			P_0.Append(PillAnchor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGB());
			P_0.Append(PanelAnchor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGb());
			P_0.Append(NoteAnchor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGC());
			P_0.Append(Neon.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGc());
			P_0.Append(Edge.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGD());
			P_0.Append(Sweep.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGd());
			P_0.Append(Fx);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGE());
			P_0.Append(Head.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGe());
			P_0.Append(PillZoom.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGF());
			P_0.Append(Blur.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGf());
			P_0.Append(Set.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGG());
			P_0.Append(Picture);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v? P_0, v? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v? P_0, v? P_1)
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
			return (((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<Func<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<Point>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Point>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<Point>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<(Color, Color)>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<V>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as v);
		}

		[CompilerGenerated]
		public bool Equals(v? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<Func<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.a, other.a) && EqualityComparer<double>.Default.Equals(this.B, other.B) && EqualityComparer<double>.Default.Equals(b, other.b) && EqualityComparer<Point>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Point>.Default.Equals(this.a, other.a) && EqualityComparer<Point>.Default.Equals(B, other.B) && EqualityComparer<(Color, Color)>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Color>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<V>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(C, other.C) && EqualityComparer<double>.Default.Equals(c, other.c) && EqualityComparer<double>.Default.Equals(D, other.D) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<BitmapSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<BitmapSource>.Default.Equals(this.a, other.a))
				{
					return EqualityComparer<bool>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public v A()
		{
			return new v(this);
		}

		[CompilerGenerated]
		private v(v original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			b = original.b;
			this.m_A = original.m_A;
			this.a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			C = original.C;
			c = original.c;
			D = original.D;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out string P_0, out Func<string> P_1, out double P_2, out double P_3, out double P_4, out double P_5, out Point P_6, out Point P_7, out Point P_8, out (Color A, Color B) Neon, out Color P_10, out bool P_11, out IReadOnlyList<V> P_12, out double P_13, out double P_14, out double P_15, out int P_16)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Aspect;
			P_3 = PillScrim;
			P_4 = PanelScrim;
			P_5 = CardScrim;
			P_6 = PillAnchor;
			P_7 = PanelAnchor;
			P_8 = NoteAnchor;
			Neon = this.Neon;
			P_10 = Edge;
			P_11 = Sweep;
			P_12 = Fx;
			P_13 = Head;
			P_14 = PillZoom;
			P_15 = Blur;
			P_16 = Set;
		}
	}
}
namespace b
{
	internal sealed class V(global::A.R Result) : IEquatable<V>
	{
		[CompilerGenerated]
		private readonly global::A.R m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(V);
			}
		}

		public global::A.R Result
		{
			[CompilerGenerated]
			get
			{
				return this.Result;
			}
			[CompilerGenerated]
			init
			{
				this.Result = r2;
			}
		}

		public string Name => Result.Name;

		public string Detail
		{
			get
			{
				string text = Result.Url?.AbsoluteUri;
				if (text == null)
				{
					string text2 = ((!Result.Video) ? (Result.Failure switch
					{
						UploadFailure.TooLarge => global::a.A.A(global::a.A.Upload_TooLarge, global::C.e.ImageBytes / 1048576), 
						UploadFailure.TooMany => global::a.A.A(global::a.A.Upload_TooMany, 20), 
						UploadFailure.Unreadable => global::a.A.Upload_Unreadable, 
						UploadFailure.RateLimited => global::a.A.Upload_RateLimited, 
						UploadFailure.DailyLimit => global::a.A.A(global::a.A.Upload_DailyLimit, global::C.e.ImagesPerDay), 
						_ => global::a.A.Upload_Failed, 
					}) : VideoFailure);
					text = text2;
				}
				return text;
			}
		}

		private string VideoFailure => Result.Failure switch
		{
			UploadFailure.TooLarge => global::a.A.A(global::a.A.Video_TooLarge, global::C.e.A(500000000L)), 
			UploadFailure.Unreadable => global::a.A.Video_Unsupported, 
			UploadFailure.RateLimited => global::a.A.Upload_RateLimited, 
			UploadFailure.DailyLimit => global::a.A.A(global::a.A.Video_DailyLimit, 10), 
			UploadFailure.PremiumOnly => global::a.A.Premium_VideoOnly, 
			_ => global::a.A.Upload_Failed, 
		};

		public Geometry Glyph => global::A.J.A(((object)Result.Url == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajq() : (Result.Video ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKm() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKM()));

		public Brush GlyphBrush => A(((object)Result.Url == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());

		public Brush DetailBrush => A(((object)Result.Url == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());

		public Visibility CopyVisibility
		{
			get
			{
				if ((object)Result.Url != null)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public string CopyTip => global::a.A.Upload_CopyLink;

		public V(global::A.R Result)
		{
			this.m_A = Result;
			base._002Ector();
		}

		private static Brush A(string P_0)
		{
			return (Brush)Application.Current.FindResource(P_0);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKN());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKn());
			P_0.Append(Result);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahr());
			P_0.Append((object?)Detail);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHX());
			P_0.Append(Glyph);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKO());
			P_0.Append(GlyphBrush);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKo());
			P_0.Append(DetailBrush);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHv());
			P_0.Append(CopyVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adT());
			P_0.Append((object?)CopyTip);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(V? P_0, V? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(V? P_0, V? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<global::A.R>.Default.GetHashCode(this.Result);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as V);
		}

		[CompilerGenerated]
		public bool Equals(V? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<global::A.R>.Default.Equals(this.Result, other.Result);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public V A()
		{
			return new V(this);
		}

		[CompilerGenerated]
		private V(V original)
		{
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out global::A.R P_0)
		{
			P_0 = Result;
		}
	}
	internal sealed class v(BitmapSource Picture, double Luminance) : IEquatable<v>
	{
		[CompilerGenerated]
		private readonly BitmapSource m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(v);
			}
		}

		public BitmapSource Picture
		{
			[CompilerGenerated]
			get
			{
				return this.Picture;
			}
			[CompilerGenerated]
			init
			{
				this.Picture = bitmapSource;
			}
		}

		public double Luminance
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

		public v(BitmapSource Picture, double Luminance)
		{
			this.m_A = Picture;
			this.m_A = Luminance;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKp());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKQ());
			P_0.Append(Picture);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKq());
			P_0.Append(Luminance.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v? P_0, v? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v? P_0, v? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.Picture)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as v);
		}

		[CompilerGenerated]
		public bool Equals(v? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<BitmapSource>.Default.Equals(this.Picture, other.Picture))
				{
					return EqualityComparer<double>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public v A()
		{
			return new v(this);
		}

		[CompilerGenerated]
		private v(v original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out BitmapSource P_0, out double P_1)
		{
			P_0 = Picture;
			P_1 = Luminance;
		}
	}
}

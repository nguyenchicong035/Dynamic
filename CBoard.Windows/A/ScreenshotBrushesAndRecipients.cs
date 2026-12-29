using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.Office.Jobs;

namespace A
{
	internal static class T
	{
		public const double A = 10.0;

		public const double a = 6.0;

		public const int A = 12;

		public static int A(double P_0)
		{
			return Math.Max(4, (int)Math.Round(10.0 * P_0));
		}

		public static Brush A(BitmapSource P_0, Rect P_1)
		{
			ImageBrush imageBrush = new ImageBrush(P_0);
			imageBrush.ViewportUnits = BrushMappingMode.Absolute;
			imageBrush.Viewport = P_1;
			imageBrush.Stretch = Stretch.Fill;
			imageBrush.Freeze();
			return imageBrush;
		}

		public static BitmapSource A(BitmapSource P_0, int P_1)
		{
			PixelFormat pixelFormat = ((P_0.Format == PixelFormats.Bgr32) ? PixelFormats.Bgr32 : PixelFormats.Bgra32);
			BitmapSource obj = ((P_0.Format == pixelFormat) ? P_0 : new FormatConvertedBitmap(P_0, pixelFormat, null, 0.0));
			int pixelWidth = obj.PixelWidth;
			int pixelHeight = obj.PixelHeight;
			int num = pixelWidth * 4;
			byte[] array = new byte[num * pixelHeight];
			obj.CopyPixels(array, num, 0);
			Span<int> span = stackalloc int[4];
			for (int num2 = 0; num2 < pixelHeight; num2 += P_1)
			{
				int num3 = Math.Min(num2 + P_1, pixelHeight);
				for (int num4 = 0; num4 < pixelWidth; num4 += P_1)
				{
					int num5 = Math.Min(num4 + P_1, pixelWidth);
					span.Clear();
					for (int num6 = num2; num6 < num3; num6++)
					{
						for (int num7 = num6 * num + num4 * 4; num7 < num6 * num + num5 * 4; num7 += 4)
						{
							span[0] += array[num7];
							span[1] += array[num7 + 1];
							span[2] += array[num7 + 2];
							span[3] += array[num7 + 3];
						}
					}
					int num8 = (num3 - num2) * (num5 - num4);
					byte b2 = (byte)Math.Clamp(span[0] / num8 + Random.Shared.Next(-12, 13), 0, 255);
					byte b3 = (byte)Math.Clamp(span[1] / num8 + Random.Shared.Next(-12, 13), 0, 255);
					byte b4 = (byte)Math.Clamp(span[2] / num8 + Random.Shared.Next(-12, 13), 0, 255);
					byte b5 = (byte)(span[3] / num8);
					for (int num9 = num2; num9 < num3; num9++)
					{
						for (int num10 = num9 * num + num4 * 4; num10 < num9 * num + num5 * 4; num10 += 4)
						{
							array[num10] = b2;
							array[num10 + 1] = b3;
							array[num10 + 2] = b4;
							array[num10 + 3] = b5;
						}
					}
				}
			}
			BitmapSource bitmapSource = BitmapSource.Create(pixelWidth, pixelHeight, 96.0, 96.0, pixelFormat, null, array, num);
			bitmapSource.Freeze();
			return bitmapSource;
		}
	}
	internal static class t
	{
		public const double A = 4.0;

		public const byte A = 102;

		public static double A(double P_0)
		{
			return 10.0 + P_0 * 3.0;
		}

		public static void A(DrawingContext P_0, s P_1, double P_2)
		{
			IReadOnlyList<Point> points = P_1.Points;
			if (points.Count == 0)
			{
				return;
			}
			switch (P_1.Kind)
			{
			case AnnotationKind.Pen:
				A(P_0, points, A(P_1.Color), P_1.Thickness, PenLineCap.Round);
				break;
			case AnnotationKind.Marker:
				A(P_0, points, A(Color.FromArgb(102, P_1.Color.R, P_1.Color.G, P_1.Color.B)), P_1.Thickness * 4.0, PenLineCap.Flat);
				break;
			case AnnotationKind.MosaicBrush:
			{
				Brush mosaic2 = P_1.Mosaic;
				if (mosaic2 != null)
				{
					A(P_0, points, mosaic2, P_1.Thickness * 6.0, PenLineCap.Round);
				}
				break;
			}
			case AnnotationKind.MosaicBox:
				if (points.Count > 1)
				{
					Brush mosaic = P_1.Mosaic;
					if (mosaic != null)
					{
						P_0.DrawRectangle(mosaic, null, new Rect(points[0], points[points.Count - 1]));
					}
				}
				break;
			case AnnotationKind.Line:
				if (points.Count > 1)
				{
					P_0.DrawLine(A(P_1.Color, P_1.Thickness, PenLineCap.Round), points[0], points[points.Count - 1]);
				}
				break;
			case AnnotationKind.Arrow:
				if (points.Count > 1)
				{
					A(P_0, points[0], points[points.Count - 1], P_1.Color, P_1.Thickness);
				}
				break;
			case AnnotationKind.Rectangle:
				if (points.Count > 1)
				{
					P_0.DrawRectangle(null, A(P_1.Color, P_1.Thickness, PenLineCap.Flat), new Rect(points[0], points[points.Count - 1]));
				}
				break;
			case AnnotationKind.Text:
				if (!string.IsNullOrEmpty(P_1.Text))
				{
					FormattedText formattedText = new FormattedText(P_1.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ep()), A(P_1.Thickness), A(new SolidColorBrush(P_1.Color)), P_2);
					P_0.DrawText(formattedText, points[0]);
				}
				break;
			}
		}

		private static void A(DrawingContext P_0, IReadOnlyList<Point> P_1, Brush P_2, double P_3, PenLineCap P_4)
		{
			if (P_1.Count == 1)
			{
				P_0.DrawEllipse(P_2, null, P_1[0], P_3 / 2.0, P_3 / 2.0);
				return;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(P_1[0], isFilled: false, isClosed: false);
				for (int num = 1; num < P_1.Count; num++)
				{
					streamGeometryContext.LineTo(P_1[num], isStroked: true, isSmoothJoin: true);
				}
			}
			streamGeometry.Freeze();
			P_0.DrawGeometry(null, A(P_2, P_3, P_4), streamGeometry);
		}

		private static void A(DrawingContext P_0, Point P_1, Point P_2, Color P_3, double P_4)
		{
			Vector vector = P_2 - P_1;
			double length = vector.Length;
			if (!(length < 1.0))
			{
				Vector vector2 = vector / length;
				Vector vector3 = new Vector(0.0 - vector2.Y, vector2.X);
				double num = Math.Min(length, Math.Max(12.0, P_4 * 4.5));
				double num2 = num * 0.45;
				Point point = P_2 - vector2 * num;
				P_0.DrawLine(A(P_3, P_4, PenLineCap.Round), P_1, P_2 - vector2 * (num * 0.6));
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(P_2, isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(point + vector3 * num2, isStroked: false, isSmoothJoin: false);
					streamGeometryContext.LineTo(point - vector3 * num2, isStroked: false, isSmoothJoin: false);
				}
				streamGeometry.Freeze();
				P_0.DrawGeometry(A(new SolidColorBrush(P_3)), null, streamGeometry);
			}
		}

		private static Pen A(Color P_0, double P_1, PenLineCap P_2)
		{
			return A(A(P_0), P_1, P_2);
		}

		private static Pen A(Brush P_0, double P_1, PenLineCap P_2)
		{
			Pen pen = new Pen(P_0, P_1);
			pen.StartLineCap = P_2;
			pen.EndLineCap = P_2;
			pen.LineJoin = PenLineJoin.Round;
			pen.Freeze();
			return pen;
		}

		private static SolidColorBrush A(Color P_0)
		{
			return A(new SolidColorBrush(P_0));
		}

		private static T A<T>(T P_0) where T : Freezable
		{
			P_0.Freeze();
			return P_0;
		}
	}
}
namespace a
{
	internal static class T
	{
		internal static async Task<(int Pages, string? Password)?> A(Func<string?, Task<int>> read, Func<bool, Task<string?>> prompt, string? P_2 = null)
		{
			while (true)
			{
				try
				{
					return (await read(P_2), P_2);
				}
				catch (OfficeException ex) when ((uint)(ex.Kind - 1) <= 1u)
				{
					P_2 = await prompt(ex.Kind == OfficeErrorKind.WrongPassword);
					if (P_2 == null)
					{
						return null;
					}
				}
			}
		}
	}
	internal sealed class t(Func<IReadOnlyList<global::A.v>> Recipients, Func<bool> SignedIn, Action SignIn, Action<string, IReadOnlyList<global::A.v>> Send, Action<string> ShareLink) : IEquatable<t>
	{
		[CompilerGenerated]
		private readonly Func<IReadOnlyList<global::A.v>> m_A;

		[CompilerGenerated]
		private readonly Func<bool> m_A;

		[CompilerGenerated]
		private readonly Action m_A;

		[CompilerGenerated]
		private readonly Action<string, IReadOnlyList<global::A.v>> m_A;

		[CompilerGenerated]
		private readonly Action<string> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(t);
			}
		}

		public Func<IReadOnlyList<global::A.v>> Recipients
		{
			[CompilerGenerated]
			get
			{
				return this.Recipients;
			}
			[CompilerGenerated]
			init
			{
				this.Recipients = func;
			}
		}

		public Func<bool> SignedIn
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

		public Action SignIn
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public Action<string, IReadOnlyList<global::A.v>> Send
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public Action<string> ShareLink
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public t(Func<IReadOnlyList<global::A.v>> Recipients, Func<bool> SignedIn, Action SignIn, Action<string, IReadOnlyList<global::A.v>> Send, Action<string> ShareLink)
		{
			this.m_A = Recipients;
			this.m_A = SignedIn;
			this.m_A = SignIn;
			this.m_A = Send;
			this.m_A = ShareLink;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCS());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCs());
			P_0.Append(Recipients);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCT());
			P_0.Append(SignedIn);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCt());
			P_0.Append(SignIn);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCU());
			P_0.Append(Send);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCu());
			P_0.Append(ShareLink);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(t? P_0, t? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(t? P_0, t? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Func<IReadOnlyList<global::A.v>>>.Default.GetHashCode(this.Recipients)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Action<string, IReadOnlyList<global::A.v>>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Action<string>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as t);
		}

		[CompilerGenerated]
		public bool Equals(t? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Func<IReadOnlyList<global::A.v>>>.Default.Equals(this.Recipients, other.Recipients) && EqualityComparer<Func<bool>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Action>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Action<string, IReadOnlyList<global::A.v>>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<Action<string>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public t A()
		{
			return new t(this);
		}

		[CompilerGenerated]
		private t(t original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out Func<IReadOnlyList<global::A.v>> P_0, out Func<bool> P_1, out Action P_2, out Action<string, IReadOnlyList<global::A.v>> P_3, out Action<string> P_4)
		{
			P_0 = Recipients;
			P_1 = SignedIn;
			P_2 = SignIn;
			P_3 = Send;
			P_4 = ShareLink;
		}
	}
}

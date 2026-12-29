using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;

namespace CBoard.Windows.Office.Pdf.Annotations;

public static class PdfAnnotationWriter
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<PdfDictionary, PdfMark> A;

		public static Func<PdfItem, PdfItem> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<PointF, IEnumerable<double>> A;

		public static Func<double, bool> A;

		public static Func<(double X, double Y), double> A;

		public static Func<(double X, double Y), double> a;

		public static Func<(double X, double Y), double> B;

		public static Func<(double X, double Y), double> b;

		public static Func<PdfDictionary, (PdfDictionary Annotation, PdfDictionary Appearance, string Name, string Content)> A;

		public static Func<PdfDictionary, bool> A;

		public static Func<PdfItem, IReadOnlyList<PointF>> A;

		public static Func<double, PdfItem> A;

		internal IEnumerable<double> A(PointF P_0)
		{
			return new double[2] { P_0.X, P_0.Y };
		}

		internal (PdfDictionary Annotation, PdfDictionary Appearance, string Name, string Content) A(PdfDictionary P_0)
		{
			c c = new c();
			PdfDictionary pdfDictionary = P_0.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW())?.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dZ()) ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hw());
			if (pdfDictionary.Stream == null || pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cX())
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HX());
			}
			PdfRectangle rectangle = P_0.Elements.GetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj());
			PdfRectangle rectangle2 = pdfDictionary.Elements.GetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ea());
			c.A = pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cx());
			if (c.A != null && c.A.Elements.Count != 6)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hx());
			}
			c.A = ((c.A != null) ? Enumerable.Range(0, 6).Select(c.A).ToArray() : new double[6] { 1.0, 0.0, 0.0, 1.0, 0.0, 0.0 });
			if (c.A.Any((double d) => !double.IsFinite(d)))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hx());
			}
			(double, double)[] source = new(double, double)[4]
			{
				(rectangle2.X1, rectangle2.Y1),
				(rectangle2.X1, rectangle2.Y2),
				(rectangle2.X2, rectangle2.Y1),
				(rectangle2.X2, rectangle2.Y2)
			}.Select(c.A).ToArray();
			double num = source.Min(((double X, double Y) p) => p.X);
			double num2 = source.Min(((double X, double Y) p) => p.Y);
			double num3 = rectangle.Width / (source.Max(((double X, double Y) p) => p.X) - num);
			double num4 = rectangle.Height / (source.Max(((double X, double Y) p) => p.Y) - num2);
			double num5 = rectangle.X1 - num3 * num;
			double num6 = rectangle.Y1 - num4 * num2;
			if (!double.IsFinite(num3) || !double.IsFinite(num4) || num3 <= 0.0 || num4 <= 0.0 || !double.IsFinite(num5) || !double.IsFinite(num6))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HY());
			}
			string text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hy() + Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HZ());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num3));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hz());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num4));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num5));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num6));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hA());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ha());
			string item = defaultInterpolatedStringHandler.ToStringAndClear();
			return (Annotation: P_0, Appearance: pdfDictionary, Name: text, Content: item);
		}

		internal bool A(double P_0)
		{
			return !double.IsFinite(P_0);
		}

		internal double A((double X, double Y) p)
		{
			return p.X;
		}

		internal double a((double X, double Y) p)
		{
			return p.Y;
		}

		internal double B((double X, double Y) p)
		{
			return p.X;
		}

		internal double b((double X, double Y) p)
		{
			return p.Y;
		}

		internal bool a(PdfDictionary P_0)
		{
			if (P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dd())
			{
				return !string.IsNullOrWhiteSpace(P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()));
			}
			return false;
		}

		internal IReadOnlyList<PointF> A(PdfItem P_0)
		{
			e e = new e
			{
				A = (PdfArray)G.A(P_0)
			};
			return Array.AsReadOnly(Enumerable.Range(0, e.A.Elements.Count / 2).Select(e.A).ToArray());
		}

		internal PdfItem a(double P_0)
		{
			return new PdfReal(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public PdfMark A;

		public PdfDocument A;

		public PdfDictionary A;

		public RectF A;

		internal bool A(PdfDictionary P_0)
		{
			return P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()) == this.A.Nm;
		}

		internal PdfItem A(IReadOnlyList<PointF> P_0)
		{
			return PdfAnnotationWriter.A(this.A, P_0.SelectMany(PdfAnnotationWriter.a.A.A).ToArray());
		}

		internal void A(RectF P_0)
		{
			this.A.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ee()] = PdfAnnotationWriter.A(this.A, (double)(P_0.X - this.A.X), (double)(P_0.Y - this.A.Y), (double)(this.A.X + this.A.Width - P_0.X - P_0.Width), (double)(this.A.Y + this.A.Height - P_0.Y - P_0.Height));
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public string A;

		internal bool A(PdfDictionary P_0)
		{
			return P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()) == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public HashSet<string> A;

		internal bool A(PdfDictionary P_0)
		{
			if (this.A != null)
			{
				return this.A.Contains(P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()));
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public PdfArray A;

		public double[] A;

		internal double A(int P_0)
		{
			return this.A.Elements.GetReal(P_0);
		}

		internal (double X, double Y) A((double, double) P_0)
		{
			return (X: this.A[0] * P_0.Item1 + this.A[2] * P_0.Item2 + this.A[4], Y: this.A[1] * P_0.Item1 + this.A[3] * P_0.Item2 + this.A[5]);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public RectF A;

		internal XPoint A(PointF P_0)
		{
			return new XPoint(P_0.X - this.A.X, this.A.Height - (P_0.Y - this.A.Y));
		}

		internal XRect A(RectF P_0)
		{
			return new XRect(P_0.X - this.A.X, this.A.Height - (P_0.Y - this.A.Y) - P_0.Height, P_0.Width, P_0.Height);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct d
	{
		public XGraphics A;

		public XFont A;

		public XBrush A;

		public XRect A;

		public double A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct E
	{
		public PdfArray A;

		public PdfArray a;
	}

	[CompilerGenerated]
	private sealed class e
	{
		public PdfArray A;

		internal PointF A(int P_0)
		{
			return new PointF((float)this.A.Elements.GetReal(P_0 * 2), (float)this.A.Elements.GetReal(P_0 * 2 + 1));
		}
	}

	private const string m_A = "Ciiboard";

	private static readonly string m_a = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Eg() + new string('#', 324);

	public static string Add(PdfPage page, PdfMark mark)
	{
		B CS_0024_003C_003E8__locals63 = new B();
		CS_0024_003C_003E8__locals63.A = mark;
		ArgumentNullException.ThrowIfNull(page, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dl());
		CS_0024_003C_003E8__locals63.A = g.A(CS_0024_003C_003E8__locals63.A);
		if (A(page).Any((PdfDictionary P_0) => P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()) == CS_0024_003C_003E8__locals63.A.Nm))
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dw(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
		}
		CS_0024_003C_003E8__locals63.A = page.Owner;
		CS_0024_003C_003E8__locals63.A = g.a(CS_0024_003C_003E8__locals63.A);
		CS_0024_003C_003E8__locals63.A = new PdfDictionary(CS_0024_003C_003E8__locals63.A);
		CS_0024_003C_003E8__locals63.A.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bh(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dM());
		PdfDictionary.DictionaryElements elements = CS_0024_003C_003E8__locals63.A.Elements;
		string value;
		if (!(CS_0024_003C_003E8__locals63.A is InkMark))
		{
			if (!(CS_0024_003C_003E8__locals63.A is RectMark))
			{
				if (!(CS_0024_003C_003E8__locals63.A is EllipseMark))
				{
					if (!(CS_0024_003C_003E8__locals63.A is LineMark))
					{
						if (!(CS_0024_003C_003E8__locals63.A is TextMark))
						{
							throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dP(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
						}
						value = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@do();
					}
					else
					{
						value = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dO();
					}
				}
				else
				{
					value = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dn();
				}
			}
			else
			{
				value = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dN();
			}
		}
		else
		{
			value = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dm();
		}
		elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS(), value);
		CS_0024_003C_003E8__locals63.A.Elements.SetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj(), A(CS_0024_003C_003E8__locals63.A));
		CS_0024_003C_003E8__locals63.A.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dp()] = A(CS_0024_003C_003E8__locals63.A, (double)(int)CS_0024_003C_003E8__locals63.A.Color.R / 255.0, (double)(int)CS_0024_003C_003E8__locals63.A.Color.G / 255.0, (double)(int)CS_0024_003C_003E8__locals63.A.Color.B / 255.0);
		CS_0024_003C_003E8__locals63.A.Elements.SetReal(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dQ(), CS_0024_003C_003E8__locals63.A.Opacity);
		PdfDictionary.DictionaryElements elements2 = CS_0024_003C_003E8__locals63.A.Elements;
		string key = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.By();
		PdfDictionary pdfDictionary = new PdfDictionary(CS_0024_003C_003E8__locals63.A);
		pdfDictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bs()] = new PdfReal(CS_0024_003C_003E8__locals63.A.Width);
		pdfDictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dE()] = new PdfName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dE());
		elements2[key] = pdfDictionary;
		CS_0024_003C_003E8__locals63.A.Elements.SetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq(), CS_0024_003C_003E8__locals63.A.Nm);
		CS_0024_003C_003E8__locals63.A.Elements.SetDateTime(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.S(), DateTime.UtcNow);
		CS_0024_003C_003E8__locals63.A.Elements.SetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aS(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dd());
		CS_0024_003C_003E8__locals63.A.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aL(), 4);
		CS_0024_003C_003E8__locals63.A.Elements.SetReference(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak(), page);
		if (!(CS_0024_003C_003E8__locals63.A is InkMark inkMark))
		{
			if (!(CS_0024_003C_003E8__locals63.A is RectMark rectMark))
			{
				if (!(CS_0024_003C_003E8__locals63.A is EllipseMark ellipseMark))
				{
					if (!(CS_0024_003C_003E8__locals63.A is LineMark lineMark))
					{
						if (CS_0024_003C_003E8__locals63.A is TextMark textMark)
						{
							CS_0024_003C_003E8__locals63.A.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM()] = new PdfString(textMark.Text, PdfStringEncoding.Unicode);
							CS_0024_003C_003E8__locals63.A.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.du(), 0);
						}
					}
					else
					{
						CS_0024_003C_003E8__locals63.A.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ds()] = A(CS_0024_003C_003E8__locals63.A, lineMark.Start.X, lineMark.Start.Y, lineMark.End.X, lineMark.End.Y);
						CS_0024_003C_003E8__locals63.A.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dT()] = new PdfArray(CS_0024_003C_003E8__locals63.A, new PdfName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dt()), new PdfName(lineMark.ArrowEnd ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dU() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dt()));
					}
				}
				else
				{
					CS_0024_003C_003E8__locals63.A(ellipseMark.Rect);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals63.A(rectMark.Rect);
			}
		}
		else
		{
			CS_0024_003C_003E8__locals63.A.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dR()] = new PdfArray(CS_0024_003C_003E8__locals63.A, ((IEnumerable<IReadOnlyList<PointF>>)inkMark.Strokes).Select((Func<IReadOnlyList<PointF>, PdfItem>)((IReadOnlyList<PointF> P_0) => A(CS_0024_003C_003E8__locals63.A, P_0.SelectMany(PdfAnnotationWriter.a.A.A).ToArray()))).ToArray());
			if (inkMark.Opacity < 1.0)
			{
				CS_0024_003C_003E8__locals63.A.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dr(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dS());
			}
		}
		PdfDictionary pdfDictionary2 = A(CS_0024_003C_003E8__locals63.A, CS_0024_003C_003E8__locals63.A, CS_0024_003C_003E8__locals63.A);
		if (CS_0024_003C_003E8__locals63.A is TextMark textMark2)
		{
			PdfDictionary? dictionary = pdfDictionary2.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()).Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dV());
			string text = dictionary?.Elements.Keys.FirstOrDefault() ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dv());
			PdfDictionary? dictionary2 = dictionary.Elements.GetDictionary(text);
			string name = dictionary2.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dW());
			string value2 = name.Substring(0, name.IndexOf('+') + 1) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dw();
			dictionary2.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dW(), value2);
			PdfDictionary? dictionary3 = dictionary2.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dX()).Elements.GetDictionary(0);
			dictionary3.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dW(), value2);
			dictionary3.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dx()).Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dY(), value2);
			CS_0024_003C_003E8__locals63.A.Elements.SetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX(), FormattableString.Invariant(FormattableStringFactory.Create(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dy(), text, textMark2.FontSize, (double)(int)textMark2.Color.R / 255.0, (double)(int)textMark2.Color.G / 255.0, (double)(int)textMark2.Color.B / 255.0)));
		}
		PdfDictionary.DictionaryElements elements3 = CS_0024_003C_003E8__locals63.A.Elements;
		string key2 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW();
		PdfDictionary pdfDictionary3 = new PdfDictionary(CS_0024_003C_003E8__locals63.A);
		pdfDictionary3.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dZ()] = pdfDictionary2.Reference;
		elements3[key2] = pdfDictionary3;
		CS_0024_003C_003E8__locals63.A.Internals.AddObject(CS_0024_003C_003E8__locals63.A);
		PdfArray pdfArray = page.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s()) ?? new PdfArray(CS_0024_003C_003E8__locals63.A);
		pdfArray.Elements.Add(CS_0024_003C_003E8__locals63.A.Reference);
		page.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s()] = pdfArray;
		return CS_0024_003C_003E8__locals63.A.Nm;
	}

	public static bool Remove(PdfPage page, string nm)
	{
		ArgumentNullException.ThrowIfNull(page, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dl());
		ArgumentException.ThrowIfNullOrWhiteSpace(nm, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DX());
		PdfDictionary pdfDictionary = A(page).FirstOrDefault((PdfDictionary P_0) => P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()) == nm);
		if (pdfDictionary != null)
		{
			return page.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s()).Elements.Remove((PdfItem)(((object)pdfDictionary.Reference) ?? ((object)pdfDictionary)));
		}
		return false;
	}

	public static IReadOnlyList<PdfMark> List(PdfPage page)
	{
		ArgumentNullException.ThrowIfNull(page, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dl());
		return Array.AsReadOnly(A(page).Select(A).ToArray());
	}

	public static void Flatten(PdfPage page, IEnumerable<string>? nms = null)
	{
		ArgumentNullException.ThrowIfNull(page, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dl());
		HashSet<string> A = nms?.ToHashSet<string>(StringComparer.Ordinal);
		(PdfDictionary, PdfDictionary, string, string)[] array = (from P_0 in PdfAnnotationWriter.A(page)
			where A == null || A.Contains(P_0.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()))
			select P_0).ToArray().Select(delegate(PdfDictionary P_0)
		{
			c c = new c();
			PdfDictionary pdfDictionary2 = P_0.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW())?.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dZ()) ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hw());
			if (pdfDictionary2.Stream == null || pdfDictionary2.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cX())
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HX());
			}
			PdfRectangle rectangle = P_0.Elements.GetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj());
			PdfRectangle rectangle2 = pdfDictionary2.Elements.GetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ea());
			c.A = pdfDictionary2.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cx());
			if (c.A != null && c.A.Elements.Count != 6)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hx());
			}
			c.A = ((c.A != null) ? Enumerable.Range(0, 6).Select(c.A).ToArray() : new double[6] { 1.0, 0.0, 0.0, 1.0, 0.0, 0.0 });
			if (c.A.Any((double d) => !double.IsFinite(d)))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hx());
			}
			(double, double)[] source = new(double, double)[4]
			{
				(rectangle2.X1, rectangle2.Y1),
				(rectangle2.X1, rectangle2.Y2),
				(rectangle2.X2, rectangle2.Y1),
				(rectangle2.X2, rectangle2.Y2)
			}.Select(c.A).ToArray();
			double num2 = source.Min(((double X, double Y) p) => p.X);
			double num3 = source.Min(((double X, double Y) p) => p.Y);
			double num4 = rectangle.Width / (source.Max(((double X, double Y) p) => p.X) - num2);
			double num5 = rectangle.Height / (source.Max(((double X, double Y) p) => p.Y) - num3);
			double num6 = rectangle.X1 - num4 * num2;
			double num7 = rectangle.Y1 - num5 * num3;
			if (!double.IsFinite(num4) || !double.IsFinite(num5) || num4 <= 0.0 || num5 <= 0.0 || !double.IsFinite(num6) || !double.IsFinite(num7))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HY());
			}
			string text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hy() + Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.HZ());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num4));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Hz());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num5));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num6));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax());
			defaultInterpolatedStringHandler.AppendFormatted(PdfAnnotationWriter.A(num7));
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hA());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ha());
			string item = defaultInterpolatedStringHandler.ToStringAndClear();
			return (Annotation: P_0, Appearance: pdfDictionary2, Name: text, Content: item);
		}).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			(PdfDictionary, PdfDictionary, string, string) tuple = array[num];
			PdfResources resources = page.Resources;
			PdfDictionary pdfDictionary = resources.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cw()) ?? new PdfDictionary(page.Owner);
			resources.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cw()] = pdfDictionary;
			if (tuple.Item2.Reference == null)
			{
				page.Owner.Internals.AddObject(tuple.Item2);
			}
			pdfDictionary.Elements[tuple.Item3] = tuple.Item2.Reference;
			page.Contents.AppendContent().CreateStream(Encoding.ASCII.GetBytes(tuple.Item4));
			Remove(page, tuple.Item1.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq()));
		}
	}

	private static PdfDictionary A(PdfDocument P_0, PdfMark P_1, RectF P_2)
	{
		D CS_0024_003C_003E8__locals17 = new D();
		CS_0024_003C_003E8__locals17.A = P_2;
		PdfPage pdfPage = new PdfPage(P_0)
		{
			Width = XUnit.FromPoint(CS_0024_003C_003E8__locals17.A.Width),
			Height = XUnit.FromPoint(CS_0024_003C_003E8__locals17.A.Height)
		};
		using (XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage))
		{
			XColor color = XColor.FromArgb(P_1.Color.R, P_1.Color.G, P_1.Color.B);
			XPen pen = new XPen(color, P_1.Width)
			{
				LineCap = XLineCap.Round,
				LineJoin = XLineJoin.Round
			};
			if (!(P_1 is InkMark inkMark))
			{
				if (!(P_1 is RectMark rectMark))
				{
					if (!(P_1 is EllipseMark ellipseMark))
					{
						if (!(P_1 is LineMark lineMark))
						{
							if (P_1 is TextMark textMark)
							{
								J.A();
								XFont xFont = new XFont(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dz(), textMark.FontSize, XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
								A(xGraphics, textMark.Text, xFont, new XSolidBrush(color), CS_0024_003C_003E8__locals17.A(textMark.Rect));
							}
						}
						else
						{
							xGraphics.DrawLine(pen, CS_0024_003C_003E8__locals17.A(lineMark.Start), CS_0024_003C_003E8__locals17.A(lineMark.End));
							PointF[] array = g.A(lineMark);
							if (array != null && array.Length == 2)
							{
								xGraphics.DrawLines(pen, new XPoint[3]
								{
									CS_0024_003C_003E8__locals17.A(array[0]),
									CS_0024_003C_003E8__locals17.A(lineMark.End),
									CS_0024_003C_003E8__locals17.A(array[1])
								});
							}
						}
					}
					else
					{
						xGraphics.DrawEllipse(pen, CS_0024_003C_003E8__locals17.A(ellipseMark.Rect));
					}
				}
				else
				{
					xGraphics.DrawRectangle(pen, CS_0024_003C_003E8__locals17.A(rectMark.Rect));
				}
			}
			else
			{
				foreach (IReadOnlyList<PointF> stroke in inkMark.Strokes)
				{
					if (stroke.Count == 1)
					{
						XPoint xPoint = CS_0024_003C_003E8__locals17.A(stroke[0]);
						xGraphics.DrawEllipse(new XSolidBrush(color), xPoint.X - P_1.Width / 2.0, xPoint.Y - P_1.Width / 2.0, P_1.Width, P_1.Width);
					}
					else
					{
						xGraphics.DrawLines(pen, stroke.Select((PointF pointF) => new XPoint(pointF.X - CS_0024_003C_003E8__locals17.A.X, CS_0024_003C_003E8__locals17.A.Height - (pointF.Y - CS_0024_003C_003E8__locals17.A.Y))).ToArray());
					}
				}
			}
		}
		PdfDictionary pdfDictionary = new PdfDictionary(P_0);
		pdfDictionary.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bh(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cw());
		pdfDictionary.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cX());
		pdfDictionary.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EA(), 1);
		pdfDictionary.Elements.SetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ea(), new PdfRectangle(new XRect(0.0, 0.0, CS_0024_003C_003E8__locals17.A.Width, CS_0024_003C_003E8__locals17.A.Height)));
		pdfDictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()] = pdfPage.Resources;
		PdfDictionary pdfDictionary2 = new PdfDictionary(P_0);
		pdfDictionary2.Elements.SetReal(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dQ(), P_1.Opacity);
		pdfDictionary2.Elements.SetReal(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EB(), P_1.Opacity);
		pdfDictionary2.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dr(), (P_1 is InkMark && P_1.Opacity < 1.0) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dS() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Eb());
		PdfDictionary.DictionaryElements elements = pdfPage.Resources.Elements;
		string key = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EC();
		PdfDictionary pdfDictionary3 = new PdfDictionary(P_0);
		pdfDictionary3.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ec()] = pdfDictionary2;
		elements[key] = pdfDictionary3;
		byte[] unfilteredValue = pdfPage.Contents.CreateSingleContent().Stream.UnfilteredValue;
		pdfDictionary.CreateStream(Encoding.ASCII.GetBytes(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ED()).Concat(unfilteredValue).Concat(Encoding.ASCII.GetBytes(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ed()))
			.ToArray());
		P_0.Internals.AddObject(pdfDictionary);
		return pdfDictionary;
	}

	private static void A(XGraphics P_0, string P_1, XFont P_2, XBrush P_3, XRect P_4)
	{
		d d = default(d);
		d.A = P_0;
		d.A = P_2;
		d.A = P_3;
		d.A = P_4;
		d.A.IntersectClip(d.A);
		d.A = d.A.Y;
		string[] array = P_1.Replace(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EE(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aV(), StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
		foreach (string obj in array)
		{
			string text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
			bool flag = true;
			string[] array2 = obj.Split(' ');
			foreach (string text2 in array2)
			{
				string text3 = (flag ? text2 : (text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax() + text2));
				flag = false;
				if (text.Length > 0 && d.A.MeasureString(text3, d.A).Width > d.A.Width)
				{
					A(text, ref d);
					text = text2;
				}
				else
				{
					text = text3;
				}
			}
			A(text, ref d);
		}
	}

	private static IEnumerable<PdfDictionary> A(PdfPage P_0)
	{
		return (P_0.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())?.Elements.Select(G.A).OfType<PdfDictionary>() ?? Array.Empty<PdfDictionary>()).Where((PdfDictionary pdfDictionary) => pdfDictionary.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dd() && !string.IsNullOrWhiteSpace(pdfDictionary.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq())));
	}

	private static PdfMark A(PdfDictionary P_0)
	{
		PdfDictionary.DictionaryElements elements = P_0.Elements;
		E e = default(E);
		e.A = elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dp());
		Color color = Color.FromArgb(A(0, ref e), A(1, ref e), A(2, ref e));
		double width = elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.By())?.Elements.GetReal(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bs()) ?? 1.0;
		double opacity = (elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dQ()) ? elements.GetReal(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dQ()) : 1.0);
		PdfRectangle rectangle = elements.GetRectangle(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj());
		e.a = elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ee());
		RectF rect = new RectF((float)(rectangle.X1 + a(0, ref e)), (float)(rectangle.Y1 + a(1, ref e)), (float)(rectangle.Width - a(0, ref e) - a(2, ref e)), (float)(rectangle.Height - a(1, ref e) - a(3, ref e)));
		PdfArray array = elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ds());
		string name = elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS());
		PdfMark pdfMark;
		if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dm()))
		{
			if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dN()))
			{
				if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dn()))
				{
					if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dO()))
					{
						if (!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@do()))
						{
							throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EF());
						}
						pdfMark = new TextMark(rect, elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM()), A(elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX())), color);
					}
					else
					{
						pdfMark = new LineMark(new PointF((float)array.Elements.GetReal(0), (float)array.Elements.GetReal(1)), new PointF((float)array.Elements.GetReal(2), (float)array.Elements.GetReal(3)), color, width, opacity, elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dT())?.Elements.GetName(1) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dU());
					}
				}
				else
				{
					pdfMark = new EllipseMark(rect, color, width, opacity);
				}
			}
			else
			{
				pdfMark = new RectMark(rect, color, width, opacity);
			}
		}
		else
		{
			pdfMark = new InkMark(((IEnumerable<PdfItem>)elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dR()).Elements).Select((Func<PdfItem, IReadOnlyList<PointF>>)delegate(PdfItem pdfItem)
			{
				e e2 = new e();
				e2.A = (PdfArray)G.A(pdfItem);
				return Array.AsReadOnly(Enumerable.Range(0, e2.A.Elements.Count / 2).Select(e2.A).ToArray());
			}).ToArray(), color, width, opacity);
		}
		return g.A(pdfMark with
		{
			Nm = elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dq())
		});
	}

	private static double A(string P_0)
	{
		string[] array = P_0.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		int num = Array.IndexOf(array, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ef());
		if (num <= 0 || !double.TryParse(array[num - 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EG());
		}
		return result;
	}

	private static PdfArray A(PdfDocument P_0, params double[] values)
	{
		return new PdfArray(P_0, ((IEnumerable<double>)values).Select((Func<double, PdfItem>)((double value) => new PdfReal(value))).ToArray());
	}

	private static string A(double P_0)
	{
		return P_0.ToString(PdfAnnotationWriter.m_a, CultureInfo.InvariantCulture);
	}

	private static PdfRectangle A(RectF P_0)
	{
		return new PdfRectangle(new XRect(P_0.X, P_0.Y, P_0.Width, P_0.Height));
	}

	[CompilerGenerated]
	internal static void A(string P_0, ref d P_1)
	{
		P_1.A.DrawString((P_0.Length == 0) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax() : P_0, P_1.A, P_1.A, new XPoint(P_1.A.X, P_1.A), XStringFormats.TopLeft);
		P_1.A += P_1.A.GetHeight();
	}

	[CompilerGenerated]
	internal static int A(int P_0, ref E P_1)
	{
		return (int)Math.Round(Math.Clamp(P_1.A.Elements.GetReal(P_0), 0.0, 1.0) * 255.0);
	}

	[CompilerGenerated]
	internal static double a(int P_0, ref E P_1)
	{
		return P_1.a?.Elements.GetReal(P_0) ?? 0.0;
	}
}

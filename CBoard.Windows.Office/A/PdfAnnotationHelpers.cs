using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Pdf;
using CBoard.Windows.Office.Pdf.Annotations;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;

namespace A;

internal static class G
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<PdfItem, PdfItem> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<PdfPage, IEnumerable<PdfItem>> A;

		public static Func<PdfPage, PdfReference> A;

		internal IEnumerable<PdfItem> A(PdfPage P_0)
		{
			return P_0.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())?.Elements.Select(G.A) ?? Array.Empty<PdfItem>();
		}

		internal PdfReference a(PdfPage P_0)
		{
			return P_0.Reference;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct B
	{
		public HashSet<PdfDictionary> A;
	}

	[CompilerGenerated]
	private sealed class b
	{
		public HashSet<PdfPage> A;

		public HashSet<PdfDictionary> A;

		public HashSet<PdfDictionary> a;

		public HashSet<PdfReference> A;

		internal bool A(PdfPage P_0)
		{
			return !this.A.Contains(P_0);
		}

		internal bool a(PdfPage P_0)
		{
			return !this.A.Contains(P_0);
		}

		internal void A(PdfOutlineCollection P_0)
		{
			for (int num = P_0.Count - 1; num >= 0; num--)
			{
				PdfOutline pdfOutline = P_0[num];
				A(pdfOutline.Outlines);
				PdfPage destinationPage = pdfOutline.DestinationPage;
				if (destinationPage != null && !this.A.Contains(destinationPage))
				{
					PdfOutline[] array = pdfOutline.Outlines.ToArray();
					pdfOutline.Outlines.Clear();
					P_0.RemoveAt(num);
					for (int m = 0; m < array.Length; m++)
					{
						if (num + m == P_0.Count)
						{
							P_0.Add(array[m]);
						}
						else
						{
							P_0.Insert(num + m, array[m]);
						}
					}
				}
			}
		}

		internal void A(PdfArray? P_0)
		{
			if (P_0 == null)
			{
				return;
			}
			for (int num = P_0.Elements.Count - 1; num >= 0; num--)
			{
				if (!(G.A(P_0.Elements[num]) is PdfDictionary pdfDictionary) || !this.A.Add(pdfDictionary))
				{
					continue;
				}
				PdfArray array = pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK());
				A(array);
				if (!this.a.Contains(pdfDictionary) && !this.A.Contains(pdfDictionary.Elements.GetReference(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak())))
				{
					if (array == null)
					{
						continue;
					}
					PdfArray.ArrayElements elements = array.Elements;
					if (elements == null || elements.Count != 0)
					{
						continue;
					}
				}
				P_0.Elements.RemoveAt(num);
			}
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public PageSlot A;

		internal bool A(KeyValuePair<int, PdfDictionary> P_0)
		{
			return P_0.Key <= this.A.SourceIndex;
		}
	}

	internal static PdfItem? A(PdfItem? P_0)
	{
		if (!(P_0 is PdfReference pdfReference))
		{
			return P_0;
		}
		return pdfReference.Value;
	}

	internal static bool A(PdfDocument P_0)
	{
		B b2 = default(B);
		b2.A = new HashSet<PdfDictionary>();
		return A(P_0.Internals.Catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP())?.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap()), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), ref b2);
	}

	internal static void A(PdfDocument P_0, PdfPage[] P_1, HashSet<PdfPage> P_2)
	{
		b CS_0024_003C_003E8__locals8 = new b();
		CS_0024_003C_003E8__locals8.A = P_2;
		CS_0024_003C_003E8__locals8.A(P_0.Outlines);
		CS_0024_003C_003E8__locals8.a = P_1.Where((PdfPage item) => !CS_0024_003C_003E8__locals8.A.Contains(item)).SelectMany((PdfPage pdfPage) => pdfPage.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())?.Elements.Select(A) ?? Array.Empty<PdfItem>()).OfType<PdfDictionary>()
			.ToHashSet();
		CS_0024_003C_003E8__locals8.A = (from pdfPage in P_1
			where !CS_0024_003C_003E8__locals8.A.Contains(pdfPage)
			select pdfPage.Reference).ToHashSet();
		CS_0024_003C_003E8__locals8.A = new HashSet<PdfDictionary>();
		CS_0024_003C_003E8__locals8.A(P_0.Internals.Catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP())?.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap()));
	}

	internal static void A(PdfDocument P_0, int P_1, PageSlot[] P_2, string P_3)
	{
		PdfCatalog catalog = P_0.Internals.Catalog;
		PdfDictionary dictionary = catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dD());
		if (dictionary == null)
		{
			return;
		}
		PdfArray array = dictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dd());
		if (array == null || array.Elements.Count % 2 != 0)
		{
			catalog.Elements.Remove(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dD());
			return;
		}
		SortedDictionary<int, PdfDictionary> sortedDictionary = new SortedDictionary<int, PdfDictionary>();
		for (int m = 0; m < array.Elements.Count; m += 2)
		{
			int integer = array.Elements.GetInteger(m);
			if (integer >= 0 && integer < P_1 && G.A(array.Elements[m + 1]) is PdfDictionary value)
			{
				sortedDictionary[integer] = value;
			}
		}
		PdfArray pdfArray = new PdfArray(P_0);
		PdfDictionary pdfDictionary;
		for (int n = 0; n < P_2.Length; pdfArray.Elements.Add(new PdfInteger(n)), pdfArray.Elements.Add(pdfDictionary), n++)
		{
			PageSlot A = P_2[n];
			pdfDictionary = new PdfDictionary(P_0);
			KeyValuePair<int, PdfDictionary> keyValuePair = sortedDictionary.Where((KeyValuePair<int, PdfDictionary> keyValuePair2) => keyValuePair2.Key <= A.SourceIndex).LastOrDefault();
			if (StringComparer.OrdinalIgnoreCase.Equals(P_3, A.Source))
			{
				PdfDictionary value2 = keyValuePair.Value;
				if (value2 != null)
				{
					string[] array2 = new string[2]
					{
						_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dE(),
						_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak()
					};
					foreach (string key in array2)
					{
						PdfItem pdfItem = value2.Elements[key];
						if (pdfItem != null)
						{
							pdfDictionary.Elements[key] = pdfItem.Clone();
						}
					}
					if (value2.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dE()))
					{
						pdfDictionary.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.de(), ((!value2.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.de())) ? 1 : value2.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.de())) + A.SourceIndex - keyValuePair.Key);
					}
					continue;
				}
			}
			pdfDictionary.Elements.SetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dE(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bf());
			pdfDictionary.Elements.SetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.de(), n + 1);
		}
		PdfDictionary.DictionaryElements elements = catalog.Elements;
		string key2 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dD();
		PdfDictionary pdfDictionary2 = new PdfDictionary(P_0);
		pdfDictionary2.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dd()] = pdfArray;
		elements[key2] = pdfDictionary2;
	}

	internal static void A(PdfOutlineCollection P_0, PdfOutlineCollection P_1, IReadOnlyDictionary<PdfObjectID, PdfPage> P_2, PdfPage P_3)
	{
		foreach (PdfOutline item in P_0)
		{
			PdfPage destinationPage = item.DestinationPage;
			PdfPage value;
			PdfPage pdfPage = ((destinationPage != null && P_2.TryGetValue(destinationPage.Internals.ObjectID, out value)) ? value : P_3);
			PdfOutline pdfOutline = P_1.Add(item.Title, pdfPage, item.Opened, item.Style);
			pdfOutline.PageDestinationType = item.PageDestinationType;
			pdfOutline.Left = item.Left;
			pdfOutline.Top = item.Top;
			pdfOutline.Right = item.Right;
			pdfOutline.Bottom = item.Bottom;
			pdfOutline.Zoom = item.Zoom;
			pdfOutline.TextColor = item.TextColor;
			A(item.Outlines, pdfOutline.Outlines, P_2, pdfPage);
		}
	}

	[CompilerGenerated]
	internal static bool A(PdfArray? fields, string P_1, ref B P_2)
	{
		if (fields == null)
		{
			return false;
		}
		foreach (PdfItem field in fields)
		{
			if (!(A(field) is PdfDictionary pdfDictionary) || !P_2.A.Add(pdfDictionary))
			{
				continue;
			}
			string text = pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aT());
			if (text.Length == 0)
			{
				text = P_1;
			}
			if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at())
			{
				PdfItem pdfItem = A(pdfDictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU()]);
				if (pdfItem != null && !(pdfItem is PdfNull))
				{
					return true;
				}
			}
			if (A(pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK()), text, ref P_2))
			{
				return true;
			}
		}
		return false;
	}
}
internal static class g
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<IReadOnlyList<PointF>, bool> A;

		public static Func<IReadOnlyList<PointF>, IEnumerable<PointF>> A;

		public static Func<IReadOnlyList<PointF>, IReadOnlyList<PointF>> A;

		public static Func<IReadOnlyList<PointF>, IEnumerable<PointF>> a;

		public static Func<PointF, float> A;

		public static Func<PointF, float> a;

		public static Func<PointF, float> B;

		public static Func<PointF, float> b;

		internal bool A(IReadOnlyList<PointF> P_0)
		{
			if (P_0 != null)
			{
				return P_0.Count == 0;
			}
			return true;
		}

		internal IEnumerable<PointF> a(IReadOnlyList<PointF> P_0)
		{
			return P_0;
		}

		internal IReadOnlyList<PointF> B(IReadOnlyList<PointF> P_0)
		{
			return Array.AsReadOnly(P_0.ToArray());
		}

		internal IEnumerable<PointF> b(IReadOnlyList<PointF> P_0)
		{
			return P_0;
		}

		internal float A(PointF P_0)
		{
			return P_0.X;
		}

		internal float a(PointF P_0)
		{
			return P_0.Y;
		}

		internal float B(PointF P_0)
		{
			return P_0.X;
		}

		internal float b(PointF P_0)
		{
			return P_0.Y;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public LineMark A;

		public double A;

		internal PointF A(double P_0)
		{
			return new PointF((float)((double)this.A.End.X - this.A * Math.Cos(P_0)), (float)((double)this.A.End.Y - this.A * Math.Sin(P_0)));
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public PointF A;

		public double A;

		internal bool A(IReadOnlyList<PointF> P_0)
		{
			return g.A(P_0, this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public RectF A;

		internal PointF A(int P_0)
		{
			return new PointF((float)((double)(this.A.X + this.A.Width / 2f) + (double)(this.A.Width / 2f) * Math.Cos((double)P_0 * Math.PI / 64.0)), (float)((double)(this.A.Y + this.A.Height / 2f) + (double)(this.A.Height / 2f) * Math.Sin((double)P_0 * Math.PI / 64.0)));
		}
	}

	internal static PdfMark A(PdfMark P_0)
	{
		ArgumentNullException.ThrowIfNull(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
		ArgumentException.ThrowIfNullOrWhiteSpace(P_0.Nm, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dF());
		if (!double.IsFinite(P_0.Width) || ((P_0 is TextMark) ? (P_0.Width != 0.0) : (P_0.Width <= 0.0)))
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.df());
		}
		if (!double.IsFinite(P_0.Opacity) || P_0.Opacity < 0.0 || P_0.Opacity > 1.0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dG());
		}
		if (!(P_0 is InkMark inkMark))
		{
			if (!(P_0 is LineMark lineMark))
			{
				if (!(P_0 is TextMark textMark))
				{
					if (!(P_0 is RectMark rectMark))
					{
						if (!(P_0 is EllipseMark ellipseMark))
						{
							throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dI(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
						}
						a(ellipseMark.Rect);
					}
					else
					{
						a(rectMark.Rect);
					}
				}
				else
				{
					ArgumentNullException.ThrowIfNull(textMark.Text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dh());
					if (!double.IsFinite(textMark.FontSize) || textMark.FontSize <= 0.0)
					{
						throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
					}
					a(textMark.Rect);
				}
			}
			else
			{
				A(lineMark.Start);
				A(lineMark.End);
			}
		}
		else
		{
			ArgumentNullException.ThrowIfNull(inkMark.Strokes, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dg());
			if (inkMark.Strokes.Count == 0 || inkMark.Strokes.Any((IReadOnlyList<PointF> readOnlyList) => readOnlyList == null || readOnlyList.Count == 0))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dH(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
			}
			foreach (PointF item in inkMark.Strokes.SelectMany((IReadOnlyList<PointF> result) => result))
			{
				A(item);
			}
			P_0 = inkMark with
			{
				Strokes = Array.AsReadOnly(((IEnumerable<IReadOnlyList<PointF>>)inkMark.Strokes).Select((Func<IReadOnlyList<PointF>, IReadOnlyList<PointF>>)((IReadOnlyList<PointF> source) => Array.AsReadOnly(source.ToArray()))).ToArray())
			};
		}
		a(a(P_0));
		return P_0;
	}

	internal static RectF a(PdfMark P_0)
	{
		RectF rectF;
		if (!(P_0 is RectMark rectMark))
		{
			if (!(P_0 is EllipseMark ellipseMark))
			{
				if (!(P_0 is TextMark textMark))
				{
					if (!(P_0 is InkMark inkMark))
					{
						if (!(P_0 is LineMark lineMark))
						{
							throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dI(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DW());
						}
						rectF = A(new PointF[2] { lineMark.Start, lineMark.End }.Concat(A(lineMark)));
					}
					else
					{
						rectF = A(inkMark.Strokes.SelectMany((IReadOnlyList<PointF> result2) => result2));
					}
				}
				else
				{
					rectF = textMark.Rect;
				}
			}
			else
			{
				rectF = ellipseMark.Rect;
			}
		}
		else
		{
			rectF = rectMark.Rect;
		}
		RectF result = rectF;
		if (P_0 is TextMark)
		{
			return result;
		}
		float num = (float)(P_0.Width / 2.0);
		return new RectF(result.X - num, result.Y - num, Math.Max(0.001f, result.Width + 2f * num), Math.Max(0.001f, result.Height + 2f * num));
	}

	private static RectF A(IEnumerable<PointF> P_0)
	{
		PointF[] source = P_0.ToArray();
		float num = source.Min((PointF pointF) => pointF.X);
		float num2 = source.Min((PointF pointF) => pointF.Y);
		return new RectF(num, num2, source.Max((PointF pointF) => pointF.X) - num, source.Max((PointF pointF) => pointF.Y) - num2);
	}

	internal static PointF[] A(LineMark P_0)
	{
		if (!P_0.ArrowEnd || P_0.Start == P_0.End)
		{
			return Array.Empty<PointF>();
		}
		double num = Math.Atan2(P_0.End.Y - P_0.Start.Y, P_0.End.X - P_0.Start.X);
		double A = Math.Max(6.0, P_0.Width * 4.0);
		return new double[2]
		{
			num - Math.PI / 6.0,
			num + Math.PI / 6.0
		}.Select((double num2) => new PointF((float)((double)P_0.End.X - A * Math.Cos(num2)), (float)((double)P_0.End.Y - A * Math.Sin(num2)))).ToArray();
	}

	internal static bool A(PdfMark P_0, PointF P_1, double P_2)
	{
		double A = P_2 + P_0.Width / 2.0;
		if (!(P_0 is InkMark inkMark))
		{
			if (!(P_0 is LineMark lineMark))
			{
				if (!(P_0 is RectMark rectMark))
				{
					if (!(P_0 is EllipseMark ellipseMark))
					{
						if (P_0 is TextMark textMark)
						{
							return g.A(textMark.Rect, P_1, P_2);
						}
						return false;
					}
					return a(ellipseMark.Rect, P_1, A);
				}
				return g.A(g.A(rectMark.Rect), P_1, A);
			}
			int result;
			if (!g.A(new B<PointF>(new PointF[2] { lineMark.Start, lineMark.End }), P_1, A))
			{
				PointF[] array = g.A(lineMark);
				result = ((array != null && array.Length == 2 && g.A(new B<PointF>(new PointF[3]
				{
					array[0],
					lineMark.End,
					array[1]
				}), P_1, A)) ? 1 : 0);
			}
			else
			{
				result = 1;
			}
			return (byte)result != 0;
		}
		return inkMark.Strokes.Any((IReadOnlyList<PointF> readOnlyList) => g.A(readOnlyList, P_1, A));
	}

	private static PointF[] A(RectF P_0)
	{
		return new PointF[5]
		{
			new PointF(P_0.X, P_0.Y),
			new PointF(P_0.X + P_0.Width, P_0.Y),
			new PointF(P_0.X + P_0.Width, P_0.Y + P_0.Height),
			new PointF(P_0.X, P_0.Y + P_0.Height),
			new PointF(P_0.X, P_0.Y)
		};
	}

	private static bool A(RectF P_0, PointF P_1, double P_2)
	{
		PointF pointF = new PointF(Math.Clamp(P_1.X, P_0.X, P_0.X + P_0.Width), Math.Clamp(P_1.Y, P_0.Y, P_0.Y + P_0.Height));
		return A(pointF, pointF, P_1) <= P_2;
	}

	private static bool a(RectF P_0, PointF P_1, double P_2)
	{
		return A((from num in Enumerable.Range(0, 129)
			select new PointF((float)((double)(P_0.X + P_0.Width / 2f) + (double)(P_0.Width / 2f) * Math.Cos((double)num * Math.PI / 64.0)), (float)((double)(P_0.Y + P_0.Height / 2f) + (double)(P_0.Height / 2f) * Math.Sin((double)num * Math.PI / 64.0)))).ToArray(), P_1, P_2);
	}

	private static bool A(IReadOnlyList<PointF> P_0, PointF P_1, double P_2)
	{
		if (P_0.Count == 1)
		{
			return A(P_0[0], P_0[0], P_1) <= P_2;
		}
		for (int m = 1; m < P_0.Count; m++)
		{
			if (A(P_0[m - 1], P_0[m], P_1) <= P_2)
			{
				return true;
			}
		}
		return false;
	}

	private static double A(PointF P_0, PointF P_1, PointF P_2)
	{
		double num = P_1.X - P_0.X;
		double num2 = P_1.Y - P_0.Y;
		double num3 = ((num == 0.0 && num2 == 0.0) ? 0.0 : Math.Clamp(((double)(P_2.X - P_0.X) * num + (double)(P_2.Y - P_0.Y) * num2) / (num * num + num2 * num2), 0.0, 1.0));
		return Math.Sqrt(Math.Pow((double)(P_2.X - P_0.X) - num3 * num, 2.0) + Math.Pow((double)(P_2.Y - P_0.Y) - num3 * num2, 2.0));
	}

	internal static void A(PointF P_0)
	{
		if (!float.IsFinite(P_0.X) || !float.IsFinite(P_0.Y))
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dA());
		}
	}

	private static void a(RectF P_0)
	{
		A(new PointF(P_0.X, P_0.Y));
		if (!float.IsFinite(P_0.Width) || !float.IsFinite(P_0.Height) || P_0.Width <= 0f || P_0.Height <= 0f || !float.IsFinite(P_0.X + P_0.Width) || !float.IsFinite(P_0.Y + P_0.Height))
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.di());
		}
	}
}

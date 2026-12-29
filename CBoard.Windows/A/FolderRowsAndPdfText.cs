using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Office;
using CBoard.Windows.Office.Pdf;
using CBoard.Windows.Office.Pdf.Annotations;

namespace A
{
	internal sealed class N(string Id, string Name, string DeleteTip, string CountText, bool First) : IEquatable<N>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(N);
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

		public string Name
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

		public string DeleteTip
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

		public string CountText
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

		public bool First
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

		public Visibility LineVisibility
		{
			get
			{
				if (!First)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public N(string Id, string Name, string DeleteTip, string CountText, bool First)
		{
			this.m_A = Id;
			a = Name;
			B = DeleteTip;
			b = CountText;
			this.m_A = First;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DL());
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
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DM());
			P_0.Append((object?)DeleteTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dm());
			P_0.Append((object?)CountText);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DN());
			P_0.Append(First.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dn());
			P_0.Append(LineVisibility.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(N? P_0, N? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(N? P_0, N? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as N);
		}

		[CompilerGenerated]
		public bool Equals(N? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public N A()
		{
			return new N(this);
		}

		[CompilerGenerated]
		private N(N original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			b = original.b;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out string P_3, out bool P_4)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = DeleteTip;
			P_3 = CountText;
			P_4 = First;
		}
	}
	internal static class n
	{
		public readonly struct A : IEquatable<A>
		{
			[CompilerGenerated]
			private readonly string m_A;

			[CompilerGenerated]
			private readonly string a;

			public string Id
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

			public string Icon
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

			public A(string Id, string Icon)
			{
				this.m_A = Id;
				a = Icon;
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQm());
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
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
				P_0.Append((object?)Id);
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCy());
				P_0.Append((object?)Icon);
				return true;
			}

			[CompilerGenerated]
			public static bool operator !=(A P_0, A P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(A P_0, A P_1)
			{
				return P_0.Equals(P_1);
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return EqualityComparer<string>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
			}

			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				if (obj is A)
				{
					return Equals((A)obj);
				}
				return false;
			}

			[CompilerGenerated]
			public bool Equals(A other)
			{
				if (EqualityComparer<string>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
				}
				return false;
			}

			[CompilerGenerated]
			public void A(out string P_0, out string P_1)
			{
				P_0 = Id;
				P_1 = Icon;
			}
		}

		private struct a
		{
			public Guid A;

			public int A;
		}

		private struct B
		{
			public ushort A;

			public ushort a;

			public ushort B;

			public ushort b;

			public nint A;

			public nint a;
		}

		[ComImport]
		[Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		private interface b
		{
			void A(out uint P_0);

			void A(uint P_0, out a P_1);

			void A(ref a P_0, out B P_1);

			void a(ref a P_0, ref B P_1);

			void A();
		}

		private static readonly Guid m_A = new Guid(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DZ());

		private const int m_A = 2;

		private const int m_a = 3;

		private const int m_B = 4;

		private const int m_b = 5;

		public static readonly A A = new A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dz(), Path.Combine(AppContext.BaseDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DR(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dA()));

		public static readonly A a = new A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.da(), Path.Combine(AppContext.BaseDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DR(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dB()));

		public static void A(nint P_0, A? P_1)
		{
			Guid gUID = typeof(b).GUID;
			Marshal.ThrowExceptionForHR(A(P_0, ref gUID, out b b2));
			try
			{
				if (P_1.HasValue)
				{
					A valueOrDefault = P_1.GetValueOrDefault();
					A(b2, 5, valueOrDefault.Id);
					A(b2, 2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx() + Environment.ProcessPath + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx());
					A(b2, 4, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY());
					A(b2, 3, valueOrDefault.Icon + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dy());
				}
				else
				{
					A(b2, 2, null);
					A(b2, 3, null);
					A(b2, 4, null);
					A(b2, 5, null);
				}
			}
			finally
			{
				Marshal.ReleaseComObject(b2);
			}
		}

		private static void A(b P_0, int P_1, string? value)
		{
			a a2 = new a
			{
				A = n.m_A,
				A = P_1
			};
			B b2 = new B
			{
				A = (ushort)((value != null) ? 31u : 0u),
				A = ((value == null) ? IntPtr.Zero : Marshal.StringToCoTaskMemUni(value))
			};
			try
			{
				P_0.a(ref a2, ref b2);
			}
			finally
			{
				Marshal.FreeCoTaskMem(b2.A);
			}
		}

		[DllImport("shell32.dll", EntryPoint = "SHGetPropertyStoreForWindow")]
		private static extern int A(nint P_0, ref Guid P_1, out b P_2);
	}
}
namespace a
{
	internal static class N
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<CBoard.Windows.Office.Pdf.Annotations.PointF, float> A;

			public static Func<CBoard.Windows.Office.Pdf.Annotations.PointF, float> a;

			public static Func<CBoard.Windows.Office.Pdf.Annotations.PointF, float> B;

			public static Func<CBoard.Windows.Office.Pdf.Annotations.PointF, float> b;

			public static Func<IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>, IEnumerable<CBoard.Windows.Office.Pdf.Annotations.PointF>> A;

			internal float A(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return P_0.X;
			}

			internal float a(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return P_0.Y;
			}

			internal float B(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return P_0.X;
			}

			internal float b(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return P_0.Y;
			}

			internal IEnumerable<CBoard.Windows.Office.Pdf.Annotations.PointF> A(IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> P_0)
			{
				return P_0;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public CBoard.Windows.Office.Pdf.Annotations.PointF A;

			internal CBoard.Windows.Office.Pdf.Annotations.PointF A(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return new CBoard.Windows.Office.Pdf.Annotations.PointF(P_0.X + this.A.X, P_0.Y + this.A.Y);
			}

			internal RectF A(RectF P_0)
			{
				RectF result = P_0;
				result.X = P_0.X + this.A.X;
				result.Y = P_0.Y + this.A.Y;
				return result;
			}

			internal IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> A(IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> P_0)
			{
				return P_0.Select((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => new CBoard.Windows.Office.Pdf.Annotations.PointF(pointF.X + this.A.X, pointF.Y + this.A.Y)).ToArray();
			}
		}

		internal const double A = 0.75;

		internal static CBoard.Windows.Office.Pdf.Annotations.PointF A(PageSlot P_0, System.Windows.Point P_1, double P_2)
		{
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF = PageGeometry.FromView(P_0.ViewBox, P_0.OriginalRotation + P_0.Rotation, new CBoard.Windows.Office.Pdf.Annotations.PointF((float)(P_1.X * 0.75 / P_2), (float)(P_1.Y * 0.75 / P_2)));
			return new CBoard.Windows.Office.Pdf.Annotations.PointF(pointF.X + P_0.Origin.X, pointF.Y + P_0.Origin.Y);
		}

		internal static System.Windows.Point A(PageSlot P_0, CBoard.Windows.Office.Pdf.Annotations.PointF P_1, double P_2)
		{
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF = PageGeometry.ToView(P_0.ViewBox, P_0.OriginalRotation + P_0.Rotation, new CBoard.Windows.Office.Pdf.Annotations.PointF(P_1.X - P_0.Origin.X, P_1.Y - P_0.Origin.Y));
			return new System.Windows.Point((double)pointF.X * P_2 / 0.75, (double)pointF.Y * P_2 / 0.75);
		}

		internal static System.Windows.Point A(PdfDrawTool P_0, System.Windows.Point P_1, System.Windows.Point P_2, bool P_3)
		{
			if (!P_3)
			{
				return P_2;
			}
			double num = P_2.X - P_1.X;
			double num2 = P_2.Y - P_1.Y;
			if ((uint)(P_0 - 4) <= 1u)
			{
				double num3 = Math.Max(Math.Abs(num), Math.Abs(num2));
				return new System.Windows.Point(P_1.X + Math.CopySign(num3, num), P_1.Y + Math.CopySign(num3, num2));
			}
			if ((uint)(P_0 - 6) <= 1u)
			{
				double num4 = Math.Round(Math.Atan2(num2, num) / (Math.PI / 4.0)) * Math.PI / 4.0;
				double num5 = Math.Sqrt(num * num + num2 * num2);
				return new System.Windows.Point(P_1.X + Math.Cos(num4) * num5, P_1.Y + Math.Sin(num4) * num5);
			}
			return P_2;
		}

		internal static PdfMark? A(PdfDrawTool P_0, IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> P_1, System.Drawing.Color P_2, double P_3)
		{
			if (P_1.Count == 0)
			{
				return null;
			}
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF = P_1[0];
			CBoard.Windows.Office.Pdf.Annotations.PointF pointF2 = P_1[P_1.Count - 1];
			double num = P_3 * 0.75;
			RectF rect = A(P_1);
			switch (P_0)
			{
			case PdfDrawTool.Pen:
			case PdfDrawTool.Highlighter:
				return new InkMark(new global::A.f<IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>>((P_1.Count != 1) ? ((IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>)P_1.ToArray()) : ((IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>)new CBoard.Windows.Office.Pdf.Annotations.PointF[2] { pointF, pointF })), P_2, (P_0 == PdfDrawTool.Highlighter) ? (num * 4.0) : num, (P_0 == PdfDrawTool.Highlighter) ? 0.38 : 1.0);
			case PdfDrawTool.Rectangle:
				if (rect.Width > 0f && rect.Height > 0f)
				{
					return new RectMark(rect, P_2, num);
				}
				break;
			case PdfDrawTool.Ellipse:
				if (rect.Width > 0f && rect.Height > 0f)
				{
					return new EllipseMark(rect, P_2, num);
				}
				break;
			case PdfDrawTool.Line:
			case PdfDrawTool.Arrow:
				if (pointF != pointF2)
				{
					return new LineMark(pointF, pointF2, P_2, num, 1.0, P_0 == PdfDrawTool.Arrow);
				}
				break;
			}
			return null;
		}

		internal static TextMark? A(RectF P_0, string P_1, System.Drawing.Color P_2)
		{
			if (!string.IsNullOrWhiteSpace(P_1))
			{
				return new TextMark(P_0, P_1, 11.25, P_2);
			}
			return null;
		}

		internal static RectF A(IEnumerable<CBoard.Windows.Office.Pdf.Annotations.PointF> P_0)
		{
			CBoard.Windows.Office.Pdf.Annotations.PointF[] source = P_0.ToArray();
			float num = source.Min((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => pointF.X);
			float num2 = source.Min((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => pointF.Y);
			return new RectF(num, num2, source.Max((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => pointF.X) - num, source.Max((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => pointF.Y) - num2);
		}

		internal static RectF A(PdfMark P_0)
		{
			if (!(P_0 is RectMark { Rect: var rect }))
			{
				if (!(P_0 is EllipseMark { Rect: var rect2 }))
				{
					if (!(P_0 is TextMark { Rect: var rect3 }))
					{
						if (!(P_0 is LineMark lineMark))
						{
							if (P_0 is InkMark inkMark)
							{
								return A(inkMark.Strokes.SelectMany((IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> result) => result));
							}
							throw new ArgumentOutOfRangeException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaw());
						}
						return A(new e<CBoard.Windows.Office.Pdf.Annotations.PointF>(new CBoard.Windows.Office.Pdf.Annotations.PointF[2] { lineMark.Start, lineMark.End }));
					}
					return rect3;
				}
				return rect2;
			}
			return rect;
		}

		internal static PdfMark A(PdfMark P_0, CBoard.Windows.Office.Pdf.Annotations.PointF P_1)
		{
			a CS_0024_003C_003E8__locals9 = new a();
			CS_0024_003C_003E8__locals9.A = P_1;
			if (CS_0024_003C_003E8__locals9.A == default(CBoard.Windows.Office.Pdf.Annotations.PointF))
			{
				return P_0;
			}
			if (!(P_0 is RectMark rectMark))
			{
				if (!(P_0 is EllipseMark ellipseMark))
				{
					if (!(P_0 is TextMark textMark))
					{
						if (!(P_0 is LineMark lineMark))
						{
							if (P_0 is InkMark inkMark)
							{
								return inkMark with
								{
									Strokes = ((IEnumerable<IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>>)inkMark.Strokes).Select((Func<IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>, IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>>)((IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> source) => source.Select((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => new CBoard.Windows.Office.Pdf.Annotations.PointF(pointF.X + CS_0024_003C_003E8__locals9.A.X, pointF.Y + CS_0024_003C_003E8__locals9.A.Y)).ToArray())).ToArray()
								};
							}
							throw new ArgumentOutOfRangeException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaw());
						}
						return lineMark with
						{
							Start = CS_0024_003C_003E8__locals9.A(lineMark.Start),
							End = CS_0024_003C_003E8__locals9.A(lineMark.End)
						};
					}
					return textMark with
					{
						Rect = CS_0024_003C_003E8__locals9.A(textMark.Rect)
					};
				}
				return ellipseMark with
				{
					Rect = CS_0024_003C_003E8__locals9.A(ellipseMark.Rect)
				};
			}
			return rectMark with
			{
				Rect = CS_0024_003C_003E8__locals9.A(rectMark.Rect)
			};
		}
	}
	internal sealed class n : TextBox
	{
		private readonly DispatcherTimer m_A = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(500L)
		};

		private bool m_A = true;

		private int m_A;

		private int m_a;

		internal bool HasComposition => this.m_a > 0;

		internal n()
		{
			base.CaretBrush = System.Windows.Media.Brushes.Transparent;
			this.m_A.Tick += delegate
			{
				this.m_A = !Motion.Enabled || !this.m_A;
				InvalidateVisual();
			};
			base.Loaded += delegate
			{
				this.m_A.Start();
			};
			base.Unloaded += delegate
			{
				this.m_A.Stop();
			};
			base.SelectionChanged += delegate
			{
				this.m_A = true;
				InvalidateVisual();
			};
			base.TextChanged += delegate
			{
				this.m_A = true;
				InvalidateVisual();
			};
			TextCompositionManager.AddPreviewTextInputStartHandler(this, delegate(object P_0, TextCompositionEventArgs P_1)
			{
				this.m_A = base.CaretIndex;
				this.m_a = P_1.TextComposition.CompositionText.Length;
				InvalidateVisual();
			});
			TextCompositionManager.AddPreviewTextInputUpdateHandler(this, delegate(object P_0, TextCompositionEventArgs P_1)
			{
				this.m_a = P_1.TextComposition.CompositionText.Length;
				InvalidateVisual();
			});
			base.PreviewTextInput += delegate
			{
				this.m_a = 0;
				InvalidateVisual();
			};
		}

		protected override void OnRender(DrawingContext dc)
		{
			base.OnRender(dc);
			if (this.m_A && base.SelectionLength == 0)
			{
				Rect rectFromCharacterIndex = GetRectFromCharacterIndex(base.CaretIndex);
				if (!rectFromCharacterIndex.IsEmpty)
				{
					dc.DrawRectangle(new SolidColorBrush(System.Windows.Media.Color.FromRgb(11, 28, 49)), null, new Rect(rectFromCharacterIndex.X, rectFromCharacterIndex.Y, 1.5, 18.0 * base.FontSize / 15.0));
				}
			}
			if (this.m_a > 0)
			{
				Rect rectFromCharacterIndex2 = GetRectFromCharacterIndex(Math.Min(this.m_A, base.Text.Length));
				Rect rectFromCharacterIndex3 = GetRectFromCharacterIndex(Math.Min(this.m_A + this.m_a, base.Text.Length));
				if (!rectFromCharacterIndex2.IsEmpty && !rectFromCharacterIndex3.IsEmpty)
				{
					dc.DrawLine(new System.Windows.Media.Pen(base.Foreground, 2.0), new System.Windows.Point(rectFromCharacterIndex2.Left, rectFromCharacterIndex2.Bottom), new System.Windows.Point(rectFromCharacterIndex3.Left, rectFromCharacterIndex3.Bottom));
				}
			}
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			this.m_A = !Motion.Enabled || !this.m_A;
			InvalidateVisual();
		}

		[CompilerGenerated]
		private void A(object P_0, RoutedEventArgs P_1)
		{
			this.m_A.Start();
		}

		[CompilerGenerated]
		private void a(object P_0, RoutedEventArgs P_1)
		{
			this.m_A.Stop();
		}

		[CompilerGenerated]
		private void B(object P_0, RoutedEventArgs P_1)
		{
			this.m_A = true;
			InvalidateVisual();
		}

		[CompilerGenerated]
		private void A(object P_0, TextChangedEventArgs P_1)
		{
			this.m_A = true;
			InvalidateVisual();
		}

		[CompilerGenerated]
		private void A(object P_0, TextCompositionEventArgs P_1)
		{
			this.m_A = base.CaretIndex;
			this.m_a = P_1.TextComposition.CompositionText.Length;
			InvalidateVisual();
		}

		[CompilerGenerated]
		private void a(object P_0, TextCompositionEventArgs P_1)
		{
			this.m_a = P_1.TextComposition.CompositionText.Length;
			InvalidateVisual();
		}

		[CompilerGenerated]
		private void B(object P_0, TextCompositionEventArgs P_1)
		{
			this.m_a = 0;
			InvalidateVisual();
		}
	}
}

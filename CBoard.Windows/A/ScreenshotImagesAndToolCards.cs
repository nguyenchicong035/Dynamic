using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.Office.Signatures;

namespace A
{
	internal static class U
	{
		public static BitmapSource A(BitmapSource P_0, Rect P_1, double P_2, IEnumerable<s> P_3)
		{
			Int32Rect sourceRect = u.A(P_1, P_2, P_0.PixelWidth, P_0.PixelHeight);
			return A(new CroppedBitmap(P_0, sourceRect), sourceRect.Width, sourceRect.Height, new Vector(sourceRect.X, sourceRect.Y), P_2, P_3);
		}

		public static BitmapSource A(BitmapSource P_0, Rect P_1, Rect P_2, IEnumerable<s> P_3)
		{
			double num = (double)P_0.PixelWidth / P_1.Width;
			Int32Rect sourceRect = u.A(P_2, P_1, P_0.PixelWidth, P_0.PixelHeight);
			return A((sourceRect.X == 0 && sourceRect.Y == 0 && sourceRect.Width == P_0.PixelWidth && sourceRect.Height == P_0.PixelHeight) ? P_0 : new CroppedBitmap(P_0, sourceRect), sourceRect.Width, sourceRect.Height, (Vector)P_1.TopLeft * num + new Vector(sourceRect.X, sourceRect.Y), num, P_3);
		}

		private static BitmapSource A(BitmapSource P_0, int P_1, int P_2, Vector P_3, double P_4, IEnumerable<s> P_5)
		{
			Rect rect = new Rect(0.0, 0.0, P_1, P_2);
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.PushClip(new RectangleGeometry(rect));
				drawingContext.DrawImage(P_0, rect);
				drawingContext.PushTransform(new TranslateTransform(0.0 - P_3.X, 0.0 - P_3.Y));
				drawingContext.PushTransform(new ScaleTransform(P_4, P_4));
				foreach (s item in P_5)
				{
					t.A(drawingContext, item, P_4);
				}
				drawingContext.Pop();
				drawingContext.Pop();
				drawingContext.Pop();
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_1, P_2, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			renderTargetBitmap.Freeze();
			return renderTargetBitmap;
		}

		public static byte[] A(BitmapSource P_0, string P_1)
		{
			string text = Path.GetExtension(P_1).ToLowerInvariant();
			bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb()) ? true : false);
			BitmapEncoder bitmapEncoder = (flag ? ((BitmapEncoder)new JpegBitmapEncoder
			{
				QualityLevel = 92
			}) : ((BitmapEncoder)new PngBitmapEncoder()));
			bitmapEncoder.Frames.Add(BitmapFrame.Create(P_0));
			using MemoryStream memoryStream = new MemoryStream();
			bitmapEncoder.Save(memoryStream);
			return memoryStream.ToArray();
		}
	}
	internal static class u
	{
		public const double A = 8.0;

		public static Rect A(Point P_0, Point P_1, Rect P_2)
		{
			return new Rect(A(P_0, P_2), A(P_1, P_2));
		}

		public static Point A(Point P_0, Rect P_1)
		{
			return new Point(Math.Clamp(P_0.X, P_1.Left, P_1.Right), Math.Clamp(P_0.Y, P_1.Top, P_1.Bottom));
		}

		public static SelectionHandle A(Rect P_0, Point P_1, double P_2)
		{
			bool flag = Math.Abs(P_1.X - P_0.Left) <= P_2;
			bool flag2 = Math.Abs(P_1.X - P_0.Right) <= P_2;
			bool flag3 = Math.Abs(P_1.Y - P_0.Top) <= P_2;
			bool flag4 = Math.Abs(P_1.Y - P_0.Bottom) <= P_2;
			bool num = P_1.X >= P_0.Left - P_2 && P_1.X <= P_0.Right + P_2;
			bool flag5 = P_1.Y >= P_0.Top - P_2 && P_1.Y <= P_0.Bottom + P_2;
			if (!num || !flag5)
			{
				return SelectionHandle.None;
			}
			if (flag)
			{
				if (!flag3)
				{
					if (flag4)
					{
						return SelectionHandle.BottomLeft;
					}
					return SelectionHandle.Left;
				}
				return SelectionHandle.TopLeft;
			}
			if (flag2)
			{
				if (!flag3)
				{
					if (flag4)
					{
						return SelectionHandle.BottomRight;
					}
					return SelectionHandle.Right;
				}
				return SelectionHandle.TopRight;
			}
			if (!flag3)
			{
				if (flag4)
				{
					return SelectionHandle.Bottom;
				}
				return SelectionHandle.Inside;
			}
			return SelectionHandle.Top;
		}

		public static Rect A(Rect P_0, SelectionHandle P_1, Point P_2, Rect P_3)
		{
			double num = P_0.Left;
			double num2 = P_0.Top;
			double num3 = P_0.Right;
			double num4 = P_0.Bottom;
			if ((P_1 == SelectionHandle.TopLeft || (uint)(P_1 - 8) <= 1u) ? true : false)
			{
				num = Math.Clamp(P_2.X, P_3.Left, num3 - 8.0);
			}
			else if ((uint)(P_1 - 4) <= 2u)
			{
				num3 = Math.Clamp(P_2.X, num + 8.0, P_3.Right);
			}
			if ((uint)(P_1 - 2) <= 2u)
			{
				num2 = Math.Clamp(P_2.Y, P_3.Top, num4 - 8.0);
			}
			else if ((uint)(P_1 - 6) <= 2u)
			{
				num4 = Math.Clamp(P_2.Y, num2 + 8.0, P_3.Bottom);
			}
			return new Rect(new Point(num, num2), new Point(num3, num4));
		}

		public static Rect A(Rect P_0, Vector P_1, Rect P_2)
		{
			return new Rect(Math.Clamp(P_0.X + P_1.X, P_2.Left, Math.Max(P_2.Left, P_2.Right - P_0.Width)), Math.Clamp(P_0.Y + P_1.Y, P_2.Top, Math.Max(P_2.Top, P_2.Bottom - P_0.Height)), P_0.Width, P_0.Height);
		}

		public static Point A(Rect P_0, Size P_1, Size P_2, double P_3)
		{
			double num = Math.Clamp(P_0.Right - P_1.Width, 0.0, Math.Max(0.0, P_2.Width - P_1.Width));
			double num2 = ((P_0.Bottom + P_3 + P_1.Height <= P_2.Height) ? (P_0.Bottom + P_3) : ((!(P_0.Top - P_3 - P_1.Height >= 0.0)) ? Math.Max(0.0, Math.Min(P_0.Bottom - P_3 - P_1.Height, P_2.Height - P_1.Height)) : (P_0.Top - P_3 - P_1.Height)));
			return new Point(num, num2);
		}

		public static Rect A(Size P_0, Rect P_1, double P_2)
		{
			double num = Math.Min(1.0, Math.Min(P_1.Width * P_2 / P_0.Width, P_1.Height * P_2 / P_0.Height));
			double num2 = P_0.Width * num;
			double num3 = P_0.Height * num;
			double num4 = num2;
			return new Rect(P_1.Left + (P_1.Width - num4) / 2.0, P_1.Top + (P_1.Height - num3) / 2.0, num4, num3);
		}

		public static Int32Rect A(Rect P_0, Rect P_1, int P_2, int P_3)
		{
			return A(new Rect(P_0.X - P_1.X, P_0.Y - P_1.Y, P_0.Width, P_0.Height), (double)P_2 / P_1.Width, P_2, P_3);
		}

		public static Int32Rect A(Rect P_0, double P_1, int P_2, int P_3)
		{
			int num = Math.Clamp((int)Math.Round(P_0.Left * P_1), 0, Math.Max(0, P_2 - 1));
			int num2 = Math.Clamp((int)Math.Round(P_0.Top * P_1), 0, Math.Max(0, P_3 - 1));
			int num3 = Math.Clamp((int)Math.Round(P_0.Right * P_1), num + 1, Math.Max(num + 1, P_2));
			int num4 = Math.Clamp((int)Math.Round(P_0.Bottom * P_1), num2 + 1, Math.Max(num2 + 1, P_3));
			return new Int32Rect(num, num2, num3 - num, num4 - num2);
		}
	}
}
namespace a
{
	internal static class U
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<int, bool> A;

			internal bool A(int P_0)
			{
				return P_0 > 0;
			}
		}

		private static CultureInfo Culture => global::a.A.Culture ?? CultureInfo.CurrentUICulture;

		private static string DateFormat
		{
			get
			{
				if (!(Culture.TwoLetterISOLanguageName == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO()))
				{
					return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bx();
				}
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCv();
			}
		}

		internal static (string Ink, string Background, string Icon, string Label) A(SignatureStatus P_0)
		{
			return P_0 switch
			{
				SignatureStatus.Valid => (Ink: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz(), Background: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bL(), Icon: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCa(), Label: global::a.A.Tools_SigValid), 
				SignatureStatus.ChangedAfterSigning => (Ink: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR(), Background: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ(), Icon: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb(), Label: global::a.A.Tools_SigChanged), 
				SignatureStatus.Invalid => (Ink: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), Background: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aq(), Icon: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCC(), Label: global::a.A.Tools_SigInvalid), 
				SignatureStatus.NotTrusted => (Ink: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), Background: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT(), Icon: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCB(), Label: global::a.A.Tools_SigNotTrusted), 
				_ => (Ink: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), Background: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR(), Icon: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCf(), Label: global::a.A.Tools_SigNone), 
			};
		}

		internal static string A(SignatureInfo P_0)
		{
			return P_0.Status switch
			{
				SignatureStatus.Valid => global::a.A.Tools_SigValidSentence, 
				SignatureStatus.ChangedAfterSigning => (P_0.ChangedPages.Count == 0) ? global::a.A.Tools_SigChangedUnknownSentence : global::a.A.A((P_0.ChangedPages.Count == 1) ? global::a.A.Tools_SigChangedOneSentence : global::a.A.Tools_SigChangedSentence, A(P_0.ChangedPages)), 
				SignatureStatus.Invalid => global::a.A.Tools_SigInvalidSentence, 
				SignatureStatus.NotTrusted => global::a.A.A(global::a.A.Tools_SigNotTrustedSentence, P_0.Issuer), 
				_ => global::a.A.Tools_SigNoneSentence, 
			};
		}

		internal static IEnumerable<string> a(SignatureInfo P_0)
		{
			if (P_0.LaterChangesUnknown)
			{
				yield return global::a.A.Tools_SigLaterUnknown;
			}
			if (P_0.TimestampProblem)
			{
				yield return global::a.A.Tools_SigTimestampProblem;
			}
		}

		internal static string A(int P_0)
		{
			if (P_0 != 1)
			{
				return global::a.A.A(global::a.A.Tools_SigCount, P_0);
			}
			return global::a.A.Tools_SigCountOne;
		}

		internal static string A(SignatureReport P_0)
		{
			if (P_0.Overall != SignatureStatus.None)
			{
				return A(P_0.Signatures.Count) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + A(P_0.Overall).Label;
			}
			return global::a.A.Tools_SigNone;
		}

		internal static string A(IEnumerable<int> P_0)
		{
			int[] array = P_0.Where((int num3) => num3 > 0).Distinct().Order()
				.ToArray();
			List<string> list = new List<string>();
			for (int num = 0; num < array.Length; num++)
			{
				int num2 = array[num];
				for (; num + 1 < array.Length && array[num + 1] == array[num] + 1; num++)
				{
				}
				string item;
				if (num2 != array[num])
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCV());
					defaultInterpolatedStringHandler.AppendFormatted(array[num]);
					item = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					item = num2.ToString(CultureInfo.CurrentCulture);
				}
				list.Add(item);
			}
			string text;
			if (list.Count > 1)
			{
				text = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), list.SkipLast(1)) + global::a.A.Tools_SigAnd + list[list.Count - 1];
			}
			else
			{
				text = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), list);
			}
			string text2 = text;
			return global::a.A.A((array.Length == 1) ? global::a.A.Tools_SigPage : global::a.A.Tools_SigPages, text2);
		}

		internal static string A(DateTimeOffset P_0)
		{
			return P_0.ToLocalTime().ToString(DateFormat, Culture);
		}

		internal static string A(SignatureInfo P_0, bool P_1 = false)
		{
			DateTimeOffset? signingTime = P_0.SigningTime;
			if (signingTime.HasValue)
			{
				DateTimeOffset valueOrDefault = signingTime.GetValueOrDefault();
				return global::a.A.A(global::a.A.Tools_SigSigned, valueOrDefault.ToLocalTime().ToString(P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCW() : DateFormat, Culture), valueOrDefault.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), Culture)) + ((P_0.TimeSource == TimeSource.Timestamp) ? global::a.A.Tools_SigTimestamp : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			}
			return global::a.A.Tools_SigTimeUnknown;
		}

		internal static string B(SignatureInfo P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 4);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.SignerName);
			defaultInterpolatedStringHandler.AppendFormatted((P_0.Organization.Length > 0) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + P_0.Organization) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU());
			defaultInterpolatedStringHandler.AppendFormatted(A(P_0.Status).Label);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU());
			defaultInterpolatedStringHandler.AppendFormatted(A(P_0, true));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}
	internal sealed class u(string Id, string Name, string Description, string Group, string Icon) : IEquatable<u>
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
		private readonly string C;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(u);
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

		public string Description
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

		public string Group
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

		public string Icon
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

		public u(string Id, string Name, string Description, string Group, string Icon)
		{
			this.m_A = Id;
			a = Name;
			B = Description;
			b = Group;
			C = Icon;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCx());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bi());
			P_0.Append((object?)Description);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCY());
			P_0.Append((object?)Group);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCy());
			P_0.Append((object?)Icon);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(u? P_0, u? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(u? P_0, u? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as u);
		}

		[CompilerGenerated]
		public bool Equals(u? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b))
				{
					return EqualityComparer<string>.Default.Equals(C, other.C);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public u A()
		{
			return new u(this);
		}

		[CompilerGenerated]
		private u(u original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			b = original.b;
			C = original.C;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out string P_3, out string P_4)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Description;
			P_3 = Group;
			P_4 = Icon;
		}
	}
}

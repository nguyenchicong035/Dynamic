using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Office;
using CBoard.Windows.Office.Engines;

namespace A
{
	internal sealed class Y(BitmapSource Image, Int32Rect Bounds) : IEquatable<Y>
	{
		[CompilerGenerated]
		private readonly BitmapSource m_A;

		[CompilerGenerated]
		private readonly Int32Rect m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Y);
			}
		}

		public BitmapSource Image
		{
			[CompilerGenerated]
			get
			{
				return this.Image;
			}
			[CompilerGenerated]
			init
			{
				this.Image = bitmapSource;
			}
		}

		public Int32Rect Bounds
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = int32Rect;
			}
		}

		public Y(BitmapSource Image, Int32Rect Bounds)
		{
			this.m_A = Image;
			this.m_A = Bounds;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eD());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ed());
			P_0.Append(Image);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eE());
			P_0.Append(Bounds.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Y? P_0, Y? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Y? P_0, Y? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.Image)) * -1521134295 + EqualityComparer<Int32Rect>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Y);
		}

		[CompilerGenerated]
		public bool Equals(Y? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<BitmapSource>.Default.Equals(this.Image, other.Image))
				{
					return EqualityComparer<Int32Rect>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Y A()
		{
			return new Y(this);
		}

		[CompilerGenerated]
		private Y(Y original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out BitmapSource P_0, out Int32Rect P_1)
		{
			P_0 = Image;
			P_1 = Bounds;
		}
	}
	internal readonly struct y : IEquatable<y>
	{
		[CompilerGenerated]
		private readonly Rectangle m_A;

		[CompilerGenerated]
		private readonly Rectangle a;

		public Rectangle App
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = rectangle;
			}
		}

		public Rectangle Real
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = rectangle;
			}
		}

		public y(Rectangle App, Rectangle Real)
		{
			this.m_A = App;
			a = Real;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ee());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eF());
			P_0.Append(App.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ef());
			P_0.Append(Real.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(y P_0, y P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(y P_0, y P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<Rectangle>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<Rectangle>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is y)
			{
				return Equals((y)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(y other)
		{
			if (EqualityComparer<Rectangle>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<Rectangle>.Default.Equals(a, other.a);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out Rectangle P_0, out Rectangle P_1)
		{
			P_0 = App;
			P_1 = Real;
		}
	}
}
namespace a
{
	internal static class Y
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<OfficeFamily, bool> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			internal IReadOnlySet<OfficeFamily> A()
			{
				HashSet<OfficeFamily> hashSet = new HashSet<OfficeFamily>();
				OfficeFamily[] values = Enum.GetValues<OfficeFamily>();
				foreach (OfficeFamily officeFamily in values)
				{
					string text = officeFamily switch
					{
						OfficeFamily.Word => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqF(), 
						OfficeFamily.Excel => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqf(), 
						OfficeFamily.PowerPoint => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqG(), 
						_ => null, 
					};
					try
					{
						if (text != null && (object)Type.GetTypeFromProgID(text) != null)
						{
							hashSet.Add(officeFamily);
						}
					}
					catch (Exception ex) when (((ex is SecurityException || ex is COMException) ? 1 : 0) != 0)
					{
					}
				}
				return hashSet;
			}
		}

		private static readonly Lazy<IReadOnlySet<OfficeFamily>> m_A = new Lazy<IReadOnlySet<OfficeFamily>>(delegate
		{
			HashSet<OfficeFamily> hashSet = new HashSet<OfficeFamily>();
			OfficeFamily[] values = Enum.GetValues<OfficeFamily>();
			foreach (OfficeFamily officeFamily in values)
			{
				string text = officeFamily switch
				{
					OfficeFamily.Word => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqF(), 
					OfficeFamily.Excel => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqf(), 
					OfficeFamily.PowerPoint => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqG(), 
					_ => null, 
				};
				try
				{
					if (text != null && (object)Type.GetTypeFromProgID(text) != null)
					{
						hashSet.Add(officeFamily);
					}
				}
				catch (Exception ex) when (((ex is SecurityException || ex is COMException) ? 1 : 0) != 0)
				{
				}
			}
			return hashSet;
		});

		internal static bool Any => Enum.GetValues<OfficeFamily>().Any(A);

		internal static bool A(OfficeFamily P_0)
		{
			return Y.m_A.Value.Contains(P_0);
		}
	}
	internal static class y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static UserControl A(Action<string, string> P_0, Action<string> P_1, string? dataFolder, t P_3, Action P_4)
		{
			return new ToolsHost(P_0, null, P_1, dataFolder)
			{
				PdfSharing = P_3,
				PremiumRequested = P_4
			};
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;

namespace A
{
	internal interface V
	{
		bool CanShare { get; }

		bool SignedIn { get; }

		bool A(BitmapSource P_0);

		SaveOutcome A(BitmapSource P_0, Window P_1);

		void A(BitmapSource P_0, Point P_1, Size? P_2 = null);

		void a(BitmapSource P_0);

		IReadOnlyList<v> A();

		void A(BitmapSource P_0, IReadOnlyList<v> P_1);

		void a();
	}
	internal sealed class v(string Id, string Name, bool Pc, string? Avatar, bool Active, bool Phone = false, bool Off = false, string? Side = null) : IEquatable<v>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly bool b;

		[CompilerGenerated]
		private readonly string? b;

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

		public string Name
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

		public bool Pc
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

		public string? Avatar
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = text;
			}
		}

		public bool Active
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

		public bool Phone
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = flag;
			}
		}

		public bool Off
		{
			[CompilerGenerated]
			get
			{
				return this.b;
			}
			[CompilerGenerated]
			init
			{
				this.b = flag;
			}
		}

		public string? Side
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

		public v(string Id, string Name, bool Pc, string? Avatar, bool Active, bool Phone = false, bool Off = false, string? Side = null)
		{
			this.m_A = Id;
			this.a = Name;
			this.m_A = Pc;
			this.B = Avatar;
			a = Active;
			B = Phone;
			this.b = Off;
			b = Side;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EQ());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eq());
			P_0.Append(Pc.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
			P_0.Append((object?)Avatar);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ER());
			P_0.Append(Active.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Er());
			P_0.Append(Phone.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ES());
			P_0.Append(Off.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Es());
			P_0.Append((object?)Side);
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(this.b, other.b))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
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
			this.a = original.a;
			this.m_A = original.m_A;
			this.B = original.B;
			a = original.a;
			B = original.B;
			this.b = original.b;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out bool P_2, out string? Avatar, out bool P_4, out bool P_5, out bool P_6, out string? Side)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Pc;
			Avatar = this.Avatar;
			P_4 = Active;
			P_5 = Phone;
			P_6 = Off;
			Side = this.Side;
		}
	}
}
namespace a
{
	internal static class V
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, bool> A;

			public static Func<string, bool> a;

			public static Func<string, bool> B;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string, bool> A;

			public static Func<string, bool> a;

			internal bool A(string P_0)
			{
				return OfficeFormats.FamilyOf(Path.GetExtension(P_0)).HasValue;
			}

			internal bool a(string P_0)
			{
				return OfficeFormats.FamilyOf(Path.GetExtension(P_0)) == OfficeFamily.Excel;
			}
		}

		internal static readonly string[] A = new string[28]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acm(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acn(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acO(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aco(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acP(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaT(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acp(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acQ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acq(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ach(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acR(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acS(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acs(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acT(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.act(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EG(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eg(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE()
		};

		internal static u[] All => new u[14]
		{
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ(), global::a.A.Tools_ToPdf, global::a.A.Tools_ToPdfHint, global::a.A.Tools_Convert, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCz()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI(), global::a.A.Tools_PicturesToPdf, global::a.A.Tools_PicturesHint, global::a.A.Tools_Convert, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acA()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN(), global::a.A.Tools_PdfToPictures, global::a.A.Tools_PdfPicturesHint, global::a.A.Tools_Convert, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aca()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO(), global::a.A.Tools_PdfToWord, global::a.A.Tools_PdfToWordHint, global::a.A.Tools_Convert, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acB()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz(), global::a.A.Tools_ConvertPicture, global::a.A.Tools_ConvertPictureHint, global::a.A.Tools_Convert, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acb()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(), global::a.A.Tools_CompressPicture, global::a.A.Tools_CompressPictureHint, global::a.A.Tools_Convert, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acC()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), global::a.A.Tools_View, global::a.A.Tools_ViewHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acc()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ(), global::a.A.Tools_Organize, global::a.A.Tools_OrganizeHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acD()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS(), global::a.A.Tools_Draw, global::a.A.Tools_DrawHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acd()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo(), global::a.A.Tools_MergePdf, global::a.A.Tools_MergePdfHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acE()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn(), global::a.A.Tools_SplitPdf, global::a.A.Tools_SplitHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ace()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX(), global::a.A.Tools_CompressPdf, global::a.A.Tools_CompressHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acF()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi(), global::a.A.Tools_MergeExcel, global::a.A.Tools_MergeExcelHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acf(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBg()),
			new u(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ(), global::a.A.Tools_MergeWord, global::a.A.Tools_MergeWordHint, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acG(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acB())
		};

		internal static bool A(string P_0, IReadOnlyList<string> P_1)
		{
			if (P_1.Count == 0)
			{
				return true;
			}
			if (P_0 != null)
			{
				switch (P_0.Length)
				{
				case 15:
				{
					char c2 = P_0[1];
					if (c2 != 'd')
					{
						if (c2 != 'i')
						{
							if (c2 != 'o' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()))
							{
								break;
							}
						}
						else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()))
						{
							break;
						}
						goto IL_023a;
					}
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN()))
					{
						break;
					}
					goto IL_031f;
				}
				case 11:
				{
					char c2 = P_0[0];
					if (c2 != 'm')
					{
						if (c2 != 'p' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
						{
							break;
						}
						goto IL_02fb;
					}
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()))
					{
						break;
					}
					return P_1.Count >= 2 && P_1.All((string path) => OfficeFormats.FamilyOf(Path.GetExtension(path)) == OfficeFamily.Excel);
				}
				case 9:
				{
					char c2 = P_0[0];
					if (c2 != 'm')
					{
						if (c2 != 's' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn()))
						{
							break;
						}
						goto IL_031f;
					}
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
					{
						break;
					}
					return P_1.Count >= 2 && P_1.All(a);
				}
				case 12:
				{
					char c2 = P_0[0];
					if (c2 != 'c')
					{
						if (c2 != 'o' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ()))
						{
							break;
						}
						goto IL_031f;
					}
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()))
					{
						break;
					}
					goto IL_02fb;
				}
				case 8:
				{
					char c2 = P_0[0];
					if (c2 != 'd')
					{
						if (c2 != 'v' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr()))
						{
							break;
						}
					}
					else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS()))
					{
						break;
					}
					goto IL_031f;
				}
				case 6:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ()))
					{
						break;
					}
					return P_1.All((string path) => OfficeFormats.FamilyOf(Path.GetExtension(path)).HasValue);
				case 16:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA()))
					{
						break;
					}
					goto IL_023a;
				case 10:
					{
						if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()))
						{
							break;
						}
						return P_1.Count >= 2 && P_1.All(global::B.C.A);
					}
					IL_031f:
					return P_1.Count == 1 && a(P_1[0]);
					IL_023a:
					return P_1.All(A);
					IL_02fb:
					return P_1.All(a);
				}
			}
			return false;
		}

		internal static bool A(string P_0)
		{
			string text = Path.GetExtension(P_0).ToLowerInvariant();
			if (text != null)
			{
				int length = text.Length;
				if (length != 4)
				{
					if (length == 5)
					{
						char c2 = text[1];
						if ((uint)c2 <= 106u)
						{
							if (c2 != 'h')
							{
								if (c2 == 'j' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb())
								{
									goto IL_0104;
								}
							}
							else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE())
							{
								goto IL_0104;
							}
						}
						else if (c2 != 't')
						{
							if (c2 == 'w' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED())
							{
								goto IL_0104;
							}
						}
						else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eg())
						{
							goto IL_0104;
						}
					}
				}
				else
				{
					char c2 = text[1];
					if ((uint)c2 <= 106u)
					{
						if (c2 != 'b')
						{
							if (c2 == 'j' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr())
							{
								goto IL_0104;
							}
						}
						else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EF())
						{
							goto IL_0104;
						}
					}
					else if (c2 != 'p')
					{
						if (c2 == 't' && text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EG())
						{
							goto IL_0104;
						}
					}
					else if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW())
					{
						goto IL_0104;
					}
				}
			}
			return false;
			IL_0104:
			return true;
		}

		private static bool a(string P_0)
		{
			return Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase);
		}

		internal static string? B(string P_0)
		{
			if (!Directory.Exists(P_0))
			{
				if (!A(P_0))
				{
					if (!a(P_0))
					{
						if (!OfficeFormats.FamilyOf(Path.GetExtension(P_0)).HasValue)
						{
							return null;
						}
						return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ();
					}
					return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr();
				}
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI();
			}
			return null;
		}

		internal static (string Label, string Color) b(string P_0)
		{
			switch (OfficeFormats.FamilyOf(Path.GetExtension(P_0)))
			{
			case OfficeFamily.Word:
				return (Label: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acg(), Color: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acH());
			case OfficeFamily.Excel:
			{
				string text = Path.GetExtension(P_0).ToLowerInvariant();
				bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ach() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acI()) ? true : false);
				return (Label: flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acJ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aci(), Color: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acj());
			}
			case OfficeFamily.PowerPoint:
				return (Label: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acK(), Color: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ack());
			default:
				if (a(P_0))
				{
					return (Label: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ(), Color: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acL());
				}
				if (A(P_0))
				{
					return (Label: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acl(), Color: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCR());
				}
				return (Label: Path.GetExtension(P_0).TrimStart('.').ToUpperInvariant(), Color: _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acM());
			}
		}

		internal static string A(OfficeErrorKind P_0)
		{
			return A(P_0, false);
		}

		internal static string A(OfficeErrorKind P_0, bool P_1)
		{
			if (P_0 == OfficeErrorKind.Unsupported && P_1)
			{
				return global::a.A.Tools_PdfSizeLimit;
			}
			return P_0 switch
			{
				OfficeErrorKind.FileLocked => global::a.A.Tools_ErrorFileLocked, 
				OfficeErrorKind.PasswordRequired => global::a.A.Tools_ErrorPasswordRequired, 
				OfficeErrorKind.WrongPassword => global::a.A.Tools_ErrorWrongPassword, 
				OfficeErrorKind.Damaged => global::a.A.Tools_ErrorDamaged, 
				OfficeErrorKind.EngineMissing => global::a.A.Tools_NoEngine, 
				OfficeErrorKind.Unsupported => global::a.A.Tools_ErrorUnsupported, 
				OfficeErrorKind.Timeout => global::a.A.Tools_ErrorTimeout, 
				OfficeErrorKind.Cancelled => global::a.A.Tools_Cancelled, 
				OfficeErrorKind.DiskFull => global::a.A.Tools_ErrorDiskFull, 
				OfficeErrorKind.NoText => global::a.A.Tools_ErrorNoText, 
				_ => global::a.A.Tools_ErrorUnknown, 
			};
		}
	}
	internal sealed class v(string? Id, string Name, string Sub, bool Start, bool Locked) : IEquatable<v>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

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
				return typeof(v);
			}
		}

		public string? Id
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
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public string Sub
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

		public bool Start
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

		public bool Locked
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

		public v(string? Id, string Name, string Sub, bool Start, bool Locked)
		{
			this.m_A = Id;
			this.a = Name;
			B = Sub;
			this.m_A = Start;
			a = Locked;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acU());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acu());
			P_0.Append((object?)Sub);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaj());
			P_0.Append(Start.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acV());
			P_0.Append(Locked.ToString());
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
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
			this.a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out string? Id, out string P_1, out string P_2, out bool P_3, out bool P_4)
		{
			Id = this.Id;
			P_1 = Name;
			P_2 = Sub;
			P_3 = Start;
			P_4 = Locked;
		}
	}
}

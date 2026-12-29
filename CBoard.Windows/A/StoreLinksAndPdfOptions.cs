using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Recording;
using CBoard.Windows.App.Views;
using CBoard.Windows.Office.Excel;
using CBoard.Windows.Office.Pdf;
using a;

namespace A
{
	internal sealed class L(string Platform, string Store, string? Link, bool Compact) : IEquatable<global::A.L>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(global::A.L);
			}
		}

		public string Platform
		{
			[CompilerGenerated]
			get
			{
				return this.Platform;
			}
			[CompilerGenerated]
			init
			{
				this.Platform = text;
			}
		}

		public string Store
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

		public string? Link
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

		public bool Compact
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

		public string Caption => Platform + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + Store;

		public string Waiting => global::a.A.A(global::a.A.Phone_StoreWaiting, Store);

		public string WaitingBody => global::a.A.Phone_WaitingBody;

		public string Note
		{
			get
			{
				if (Link != null)
				{
					return global::a.A.Phone_Hidden;
				}
				return Waiting;
			}
		}

		public string CodeName => global::a.A.A(global::a.A.Phone_QrName, (Store == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bV()) ? global::a.A.Phone_AppStore : Store);

		public BitmapSource? Qr
		{
			get
			{
				if (Link != null && !Compact)
				{
					return global::a.k.A(Link);
				}
				return null;
			}
		}

		public BitmapSource? SlideQr
		{
			get
			{
				BitmapSource qr = Qr;
				if (qr != null)
				{
					return new CroppedBitmap(qr, new Int32Rect(16, 16, qr.PixelWidth - 32, qr.PixelHeight - 32));
				}
				return null;
			}
		}

		public L(string Platform, string Store, string? Link, bool Compact)
		{
			this.m_A = Platform;
			a = Store;
			B = Link;
			this.m_A = Compact;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cA());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ca());
			P_0.Append((object?)Platform);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cB());
			P_0.Append((object?)Store);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cb());
			P_0.Append((object?)Link);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cC());
			P_0.Append(Compact.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cc());
			P_0.Append((object?)Caption);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cD());
			P_0.Append((object?)Waiting);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cd());
			P_0.Append((object?)WaitingBody);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cE());
			P_0.Append((object?)Note);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ce());
			P_0.Append((object?)CodeName);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cF());
			P_0.Append(Qr);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cf());
			P_0.Append(SlideQr);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(global::A.L? P_0, global::A.L? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(global::A.L? P_0, global::A.L? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Platform)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as global::A.L);
		}

		[CompilerGenerated]
		public bool Equals(global::A.L? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Platform, other.Platform) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public global::A.L A()
		{
			return new global::A.L(this);
		}

		[CompilerGenerated]
		private L(global::A.L original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string? Link, out bool P_3)
		{
			P_0 = Platform;
			P_1 = Store;
			Link = this.Link;
			P_3 = Compact;
		}
	}
	internal interface l
	{
		global::a.t PdfSharing { get; }

		string? OfficeDataFolder { get; }

		void A(string P_0, string P_1);

		void A(string P_0);

		Task A();

		void a();

		Task B();

		Task b();

		void A(bool P_0);

		void a(bool P_0);

		void B(bool P_0);

		void b(bool P_0);

		Task<bool> A(string P_0, IReadOnlyList<Uri> P_1);

		Task<Uri> A(byte[] P_0, string P_1);

		Task C();

		Task c();

		Task C(bool P_0);

		Task c(bool P_0);

		Task D(bool P_0);

		Task d(bool P_0);

		void D();

		void E(bool P_0);

		void a(string P_0);

		void e(bool P_0);

		void F(bool P_0);

		void B(string P_0);

		void b(string P_0);

		void C(string P_0);

		void f(bool P_0);

		void G(bool P_0);

		void g(bool P_0);

		void H(bool P_0);

		void A(z P_0);

		void d();

		void h(bool P_0);

		void a(z P_0);

		void A(RecordingArea P_0);

		void A(int P_0);

		void I(bool P_0);

		void i(bool P_0);

		void A(bool P_0, string? P_1);

		void a(bool P_0, string? P_1);

		void E();

		void e();

		void F();

		void c(string P_0);

		void a(string P_0, string P_1);

		void D(string P_0);

		void A(ThemePreference P_0);

		void J(bool P_0);

		void j(bool P_0);

		void K(bool P_0);

		void k(bool P_0);

		void A(string P_0, bool P_1);

		void L(bool P_0);

		void l(bool P_0);

		void M(bool P_0);

		void m(bool P_0);

		void a(int P_0);

		void d(string? P_0);

		void A(LanguagePreference P_0);

		Task f();

		void G();

		Task g();

		Task H();

		Task E(string? avatar);

		Task<AvatarUpload> A(byte[] P_0);

		void h();
	}
}
namespace a
{
	internal static class L
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<PdfCompressionLevel, string> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string, long> A;

			internal long A(string P_0)
			{
				return new FileInfo(P_0).Length;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public PdfCompressionLevel A;

			public PdfCompressionLevel a;

			internal bool A(PdfCompressionLevel P_0)
			{
				if (P_0 >= this.A)
				{
					return P_0 < a;
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public PdfCompressionLevel A;

			internal bool A(PdfCompressionLevel P_0)
			{
				return P_0 >= this.A;
			}
		}

		internal static int A(PdfCompressionLevel P_0)
		{
			return P_0 switch
			{
				PdfCompressionLevel.Light => 10, 
				PdfCompressionLevel.Medium => 60, 
				_ => 80, 
			};
		}

		internal static string a(PdfCompressionLevel P_0)
		{
			return P_0 switch
			{
				PdfCompressionLevel.Light => global::a.A.Tools_CompressLight, 
				PdfCompressionLevel.Medium => global::a.A.Tools_CompressMedium, 
				_ => global::a.A.Tools_CompressStrong, 
			};
		}

		internal static string A(long P_0, PdfCompressionLevel P_1)
		{
			return global::a.A.A(global::a.A.Tools_CompressEstimate, Z.A(P_0), Z.A((long)((double)P_0 * (1.0 - (double)A(P_1) / 100.0))));
		}

		internal static string A(IEnumerable<string> P_0, PdfCompressionLevel P_1, bool P_2)
		{
			string text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			try
			{
				long num = P_0.Sum((string fileName) => new FileInfo(fileName).Length);
				if (num > 0)
				{
					text = A(num, P_1);
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
			if (!P_2)
			{
				return text;
			}
			return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq() + global::a.A.Tools_SignaturesLost;
		}

		internal static string A(PdfCompressionLevel P_0, PdfCompressionLevel P_1)
		{
			if (P_0 != P_1)
			{
				return global::a.A.A(global::a.A.Tools_CompressUsed, a(P_1), A(from pdfCompressionLevel in Enum.GetValues<PdfCompressionLevel>()
					where pdfCompressionLevel >= P_0 && pdfCompressionLevel < P_1
					select pdfCompressionLevel));
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		}

		internal static string A(string P_0, long P_1, PdfCompressionLevel P_2)
		{
			return global::a.A.A(P_2 switch
			{
				PdfCompressionLevel.Light => global::a.A.Tools_CompressNoGainAllDetail, 
				PdfCompressionLevel.Medium => global::a.A.Tools_CompressNoGainManyDetail, 
				_ => global::a.A.Tools_CompressNoGainDetail, 
			}, P_0, Z.A(P_1), A(from pdfCompressionLevel in Enum.GetValues<PdfCompressionLevel>()
				where pdfCompressionLevel >= P_2
				select pdfCompressionLevel));
		}

		private static string A(IEnumerable<PdfCompressionLevel> P_0)
		{
			string[] array = P_0.Select(a).ToArray();
			return array.Length switch
			{
				3 => global::a.A.A(global::a.A.Tools_CompressThreeLevels, array[0], array[1], array[2]), 
				2 => global::a.A.A(global::a.A.Tools_CompressTwoLevels, array[0], array[1]), 
				_ => array[0], 
			};
		}
	}
	internal static class l
	{
		internal static string A(ExcelPreviewFile? file)
		{
			if ((object)file != null)
			{
				string encoding = file.Encoding;
				if (encoding == null)
				{
					return global::a.A.A((file.Sheets == 1) ? global::a.A.Tools_ExcelOneSheet : global::a.A.Tools_ExcelSheets, file.Sheets);
				}
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aar() + encoding;
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
		}

		internal static string A(string? first)
		{
			return Path.GetFileNameWithoutExtension(first ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS()) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aas();
		}

		internal static string A(int P_0)
		{
			return global::a.A.A(global::a.A.Tools_MergeFiles, P_0);
		}

		internal static bool a(string P_0)
		{
			if (!string.IsNullOrWhiteSpace(P_0) && P_0.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && P_0.EndsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaT(), StringComparison.OrdinalIgnoreCase))
			{
				return !string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(P_0));
			}
			return false;
		}
	}
}

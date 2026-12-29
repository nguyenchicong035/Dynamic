using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.App.Infrastructure;
using a;

namespace C
{
	internal static class A
	{
		private static readonly CultureInfo m_A = CultureInfo.CurrentUICulture;

		public static CultureInfo A(LanguagePreference P_0, CultureInfo P_1)
		{
			return P_0 switch
			{
				LanguagePreference.English => CultureInfo.GetCultureInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()), 
				LanguagePreference.Vietnamese => CultureInfo.GetCultureInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO()), 
				_ => string.Equals(P_1.TwoLetterISOLanguageName, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO(), StringComparison.OrdinalIgnoreCase) ? CultureInfo.GetCultureInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO()) : CultureInfo.GetCultureInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()), 
			};
		}

		public static void A(LanguagePreference P_0)
		{
			CultureInfo.CurrentUICulture = (CultureInfo.DefaultThreadCurrentUICulture = (global::a.A.Culture = A(P_0, global::C.A.m_A)));
		}
	}
	internal sealed class a(Dictionary<string, string> Title, Dictionary<string, string> Body, string? Icon = null, string? Video = null, bool Stores = false) : IEquatable<a>
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, bool> A;
		}

		[CompilerGenerated]
		private sealed class a
		{
			public bool A;

			public string A;

			public global::C.a A;

			internal string? A(string P_0)
			{
				B b2 = new B
				{
					A = this,
					A = P_0
				};
				return new string[2]
				{
					this.A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()
				}.Select(b2.A).FirstOrDefault(File.Exists);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			public a A;

			internal string A(string P_0)
			{
				return Path.Combine(this.A.A, Path.ChangeExtension(this.A.A.Video.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asO(), P_0), this.A).Replace('/', Path.DirectorySeparatorChar));
			}
		}

		[CompilerGenerated]
		private readonly Dictionary<string, string> m_A;

		[CompilerGenerated]
		private readonly Dictionary<string, string> m_a;

		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? m_a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(global::C.a);
			}
		}

		[JsonPropertyName("title")]
		public Dictionary<string, string> Title
		{
			[CompilerGenerated]
			get
			{
				return this.Title;
			}
			[CompilerGenerated]
			init
			{
				this.Title = dictionary;
			}
		}

		[JsonPropertyName("body")]
		public Dictionary<string, string> Body
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			init
			{
				this.m_a = dictionary;
			}
		}

		[JsonPropertyName("icon")]
		public string? Icon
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

		[JsonPropertyName("video")]
		public string? Video
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			init
			{
				this.m_a = text;
			}
		}

		[JsonPropertyName("stores")]
		public bool Stores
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

		public a(Dictionary<string, string> Title, Dictionary<string, string> Body, string? Icon = null, string? Video = null, bool Stores = false)
		{
			this.m_A = Title;
			this.m_a = Body;
			this.m_A = Icon;
			this.m_a = Video;
			this.m_A = Stores;
			base._002Ector();
		}

		public string A(bool P_0)
		{
			return A(Title, P_0);
		}

		public string a(bool P_0)
		{
			return A(Body, P_0);
		}

		public (string? Video, string? Still) A(bool P_0, string P_1)
		{
			a a2 = new a();
			a2.A = P_0;
			a2.A = P_1;
			a2.A = this;
			if (Stores || Video == null)
			{
				return (Video: null, Still: null);
			}
			return (Video: a2.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ()), Still: a2.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr()));
		}

		private static string A(Dictionary<string, string> P_0, bool P_1)
		{
			return P_0.GetValueOrDefault(P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DO() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()) ?? P_0.GetValueOrDefault(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMc()) ?? P_0.Values.FirstOrDefault() ?? string.Empty;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMF());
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
			P_0.Append(Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adK());
			P_0.Append(Body);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCy());
			P_0.Append((object?)Icon);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ek());
			P_0.Append((object?)Video);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMf());
			P_0.Append(Stores.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(global::C.a? P_0, global::C.a? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(global::C.a? P_0, global::C.a? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Dictionary<string, string>>.Default.GetHashCode(this.Title)) * -1521134295 + EqualityComparer<Dictionary<string, string>>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as global::C.a);
		}

		[CompilerGenerated]
		public bool Equals(global::C.a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Dictionary<string, string>>.Default.Equals(this.Title, other.Title) && EqualityComparer<Dictionary<string, string>>.Default.Equals(this.m_a, other.m_a) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_a, other.m_a))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public global::C.a A()
		{
			return new global::C.a(this);
		}

		[CompilerGenerated]
		private a(global::C.a original)
		{
			this.m_A = original.m_A;
			this.m_a = original.m_a;
			this.m_A = original.m_A;
			this.m_a = original.m_a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out Dictionary<string, string> P_0, out Dictionary<string, string> P_1, out string? Icon, out string? Video, out bool P_4)
		{
			P_0 = Title;
			P_1 = Body;
			Icon = this.Icon;
			Video = this.Video;
			P_4 = Stores;
		}
	}
}
namespace c
{
	internal static class A
	{
		[CompilerGenerated]
		private sealed class A
		{
			public IDataObject A;

			internal bool A(string P_0)
			{
				return this.A.GetDataPresent(P_0);
			}
		}

		public const int A = 1000000;

		public const int a = 50;

		public const long A = 25000000L;

		private static readonly string[] m_A = new string[2]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPi()
		};

		private const string m_A = "CanIncludeInClipboardHistory";

		public static bool A(IDataObject P_0)
		{
			try
			{
				if (global::c.A.m_A.Any((string format) => P_0.GetDataPresent(format)))
				{
					return true;
				}
				return P_0.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPh()) && A(P_0.GetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPh())) == 0;
			}
			catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
			{
				return false;
			}
		}

		public static global::C.z? a(IDataObject P_0)
		{
			if (A(P_0))
			{
				return null;
			}
			if (P_0.GetDataPresent(DataFormats.FileDrop) && P_0.GetData(DataFormats.FileDrop) is string[] array && array.Length > 0)
			{
				return new global::C.z(ClipboardKind.Files, null, array.Take(50).ToArray(), null);
			}
			if (P_0.GetDataPresent(DataFormats.UnicodeText) && P_0.GetData(DataFormats.UnicodeText) is string text)
			{
				if (!string.IsNullOrWhiteSpace(text) && text.Length <= 1000000)
				{
					return new global::C.z(ClipboardKind.Text, text, null, null);
				}
				return null;
			}
			if (P_0.GetDataPresent(DataFormats.Bitmap) && P_0.GetData(DataFormats.Bitmap) is BitmapSource { PixelWidth: >0, PixelHeight: >0 } bitmapSource && (long)bitmapSource.PixelWidth * (long)bitmapSource.PixelHeight <= 25000000)
			{
				return new global::C.z(ClipboardKind.Image, null, null, bitmapSource);
			}
			return null;
		}

		private static int? A(object? P_0)
		{
			if (!(P_0 is int))
			{
				if (!(P_0 is Stream stream))
				{
					if (P_0 is byte[] array && array.Length >= 4)
					{
						return BitConverter.ToInt32(array, 0);
					}
					return null;
				}
				Span<byte> span = stackalloc byte[4];
				if (stream.Read(span) != 4)
				{
					return null;
				}
				return BitConverter.ToInt32(span);
			}
			return (int)P_0;
		}
	}
	internal static class a
	{
		private const int m_A = 4;

		public static bool A(object P_0)
		{
			for (int i = 0; i < 4; i++)
			{
				try
				{
					Clipboard.SetDataObject(P_0, copy: true);
					return true;
				}
				catch (Exception ex) when (((ex is ExternalException || ex is InvalidOperationException) ? 1 : 0) != 0)
				{
					Thread.Sleep(60 * (i + 1));
				}
			}
			return false;
		}
	}
}

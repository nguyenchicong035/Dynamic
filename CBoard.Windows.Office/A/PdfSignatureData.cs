using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Signatures;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;

namespace A;

internal static class C
{
	internal static void A(SignedCms P_0, ReadOnlyMemory<byte> encoded, HashAlgorithmName P_2, ref string P_3)
	{
		P_3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.l();
		try
		{
			P_0.CheckSignature(verifySignatureOnly: true);
		}
		catch (CryptographicException ex) when (ex.Message.TrimEnd('.').Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.M(), StringComparison.Ordinal))
		{
			P_3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.m();
			if (!A(P_0, encoded, P_2))
			{
				P_3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.N();
				throw;
			}
		}
	}

	private static bool A(SignedCms cms, ReadOnlyMemory<byte> P_1, HashAlgorithmName P_2)
	{
		AsnReader asnReader = new AsnReader(P_1, AsnEncodingRules.BER).ReadSequence();
		if (asnReader.ReadObjectIdentifier() != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.n())
		{
			return false;
		}
		AsnReader asnReader2 = asnReader.ReadSequence(new Asn1Tag(TagClass.ContextSpecific, 0)).ReadSequence();
		asnReader2.ReadInteger();
		asnReader2.ReadSetOf();
		asnReader2.ReadSequence();
		if (asnReader2.PeekTag().HasSameClassAndValue(new Asn1Tag(TagClass.ContextSpecific, 0)))
		{
			asnReader2.ReadEncodedValue();
		}
		if (asnReader2.PeekTag().HasSameClassAndValue(new Asn1Tag(TagClass.ContextSpecific, 1)))
		{
			asnReader2.ReadEncodedValue();
		}
		AsnReader asnReader3 = asnReader2.ReadSetOf();
		AsnReader asnReader4 = asnReader3.ReadSequence();
		asnReader3.ThrowIfNotEmpty();
		asnReader2.ThrowIfNotEmpty();
		asnReader4.ReadInteger();
		asnReader4.ReadEncodedValue();
		asnReader4.ReadSequence();
		if (!asnReader4.PeekTag().HasSameClassAndValue(new Asn1Tag(TagClass.ContextSpecific, 0)))
		{
			return false;
		}
		byte[] array = asnReader4.ReadEncodedValue().ToArray();
		string text = asnReader4.ReadSequence().ReadObjectIdentifier();
		HashAlgorithmName hashAlgorithmName = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.O()) ? P_2 : ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.o()) ? HashAlgorithmName.SHA1 : ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.P()) ? HashAlgorithmName.SHA256 : ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.p()) ? HashAlgorithmName.SHA384 : ((!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Q())) ? default(HashAlgorithmName) : HashAlgorithmName.SHA512)))));
		HashAlgorithmName hashAlgorithmName2 = hashAlgorithmName;
		if (hashAlgorithmName2 == default(HashAlgorithmName) || hashAlgorithmName2 != P_2)
		{
			return false;
		}
		byte[] signature = asnReader4.ReadOctetString();
		array[0] = 49;
		using RSA rSA = cms.SignerInfos[0].Certificate?.GetRSAPublicKey();
		return rSA?.VerifyData(array, signature, P_2, RSASignaturePadding.Pkcs1) ?? false;
	}
}
internal sealed class c(byte[] bytes, string? password) : IDisposable
{
	private sealed class A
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

			public static Func<string, string> A;

			internal string A(string P_0)
			{
				return P_0.Length + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + P_0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct B
		{
			public MemoryStream A;
		}

		[CompilerGenerated]
		private sealed class b
		{
			public HashSet<string> A;

			public Func<string, bool> A;

			internal bool A(string P_0)
			{
				return !this.A.Contains(P_0);
			}
		}

		[CompilerGenerated]
		private Dictionary<long, byte[]> m_A;

		[CompilerGenerated]
		private Dictionary<string, (byte[] Hash, HashSet<string>? Names)> m_A;

		[CompilerGenerated]
		private readonly PdfDocument m_A;

		private byte[][]? m_A;

		private readonly Dictionary<PdfPage, (byte[] Hash, HashSet<string>? Names)> m_A;

		private readonly Dictionary<PdfPage, byte[]> m_A;

		internal PdfDocument Document
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal byte[][] PageHashes => this.m_A ?? (this.m_A = a());

		public A(PdfDocument document, Dictionary<long, byte[]> streamHashes, Dictionary<string, (byte[] Hash, HashSet<string>? Names)> contentHashes)
		{
			this.m_A = streamHashes;
			this.m_A = contentHashes;
			this.m_A = document;
			this.m_A = new Dictionary<PdfPage, (byte[], HashSet<string>)>();
			this.m_A = new Dictionary<PdfPage, byte[]>();
			base._002Ector();
		}

		internal global::A.c.b A()
		{
			global::A.c.b b2 = new global::A.c.b(this.m_A);
			for (int m = 0; m < Document.PageCount; m++)
			{
				b2.A[Document.Pages[m]] = PageHashes[m];
			}
			return b2;
		}

		private byte[][] a()
		{
			global::A.c.b b2 = new global::A.c.b(this.m_A);
			Dictionary<PdfItem, (byte[], HashSet<string>)> dictionary = new Dictionary<PdfItem, (byte[], HashSet<string>)>();
			Dictionary<(PdfDictionary, string), byte[]> dictionary2 = new Dictionary<(PdfDictionary, string), byte[]>();
			byte[][] array = new byte[Document.PageCount][];
			B b3 = default(B);
			for (int m = 0; m < array.Length; m++)
			{
				PdfPage pdfPage = Document.Pages[m];
				PdfItem pdfItem = PdfSignatureInspector.A(pdfPage.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM()]);
				if (pdfItem == null)
				{
					pdfItem = PdfNull.Value;
				}
				if (!dictionary.TryGetValue(pdfItem, out var value))
				{
					string key = Convert.ToHexString(b2.a(pdfItem));
					if (!this.m_A.TryGetValue(key, out value))
					{
						b3.A = new MemoryStream();
						try
						{
							A(pdfItem, 0, ref b3);
							byte[] array2 = b3.A.ToArray();
							value = (SHA256.HashData(array2), global::A.D.A(array2));
							this.m_A.Add(key, value);
						}
						finally
						{
							if (b3.A != null)
							{
								((IDisposable)b3.A).Dispose();
							}
						}
					}
					dictionary.Add(pdfItem, value);
				}
				using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
				this.m_A[pdfPage] = value;
				incrementalHash.AppendData(value.Item1);
				PdfDictionary pdfDictionary = A(pdfPage, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()) as PdfDictionary;
				byte[] value2 = SHA256.HashData(default(ReadOnlySpan<byte>));
				if (pdfDictionary != null)
				{
					HashSet<string> item = value.Item2;
					string item2 = ((item == null) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GJ() : string.Concat(from P_0 in item.Order<string>(StringComparer.Ordinal)
						select P_0.Length + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + P_0));
					if (!dictionary2.TryGetValue((pdfDictionary, item2), out value2))
					{
						using IncrementalHash incrementalHash2 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
						foreach (string item3 in pdfDictionary.Elements.Keys.Order<string>(StringComparer.Ordinal))
						{
							if (item3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gj())
							{
								continue;
							}
							if (PdfSignatureInspector.A(pdfDictionary.Elements[item3]) is PdfDictionary pdfDictionary2 && item != null)
							{
								foreach (string item4 in pdfDictionary2.Elements.Keys.Where(item.Contains).Order<string>(StringComparer.Ordinal))
								{
									incrementalHash2.AppendData(Encoding.UTF8.GetBytes(item3.Length + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + item3 + item4.Length + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + item4));
									incrementalHash2.AppendData(b2.a(pdfDictionary2.Elements[item4]));
								}
							}
							else
							{
								incrementalHash2.AppendData(Encoding.UTF8.GetBytes(item3.Length + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + item3));
								incrementalHash2.AppendData(b2.a(pdfDictionary.Elements[item3]));
							}
						}
						value2 = (dictionary2[(pdfDictionary, item2)] = incrementalHash2.GetHashAndReset());
					}
				}
				incrementalHash.AppendData(value2);
				this.m_A[pdfPage] = value2;
				string[] array3 = new string[4]
				{
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GK(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gk(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GL(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cs()
				};
				foreach (string text in array3)
				{
					incrementalHash.AppendData(b2.a(A(pdfPage, text)));
				}
				array[m] = incrementalHash.GetHashAndReset();
			}
			return array;
		}

		internal string A(global::A.c.A P_0, int P_1)
		{
			if (Document.PageCount != P_0.Document.PageCount)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bm());
				defaultInterpolatedStringHandler.AppendFormatted(Document.PageCount);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BN());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Document.PageCount);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			PdfPage pdfPage = Document.Pages[P_1];
			PdfPage pdfPage2 = P_0.Document.Pages[P_1];
			string text = global::A.c.b.A(Document.Internals.Catalog, pdfPage);
			if (!((ReadOnlySpan<byte>)this.m_A[pdfPage].Hash.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)P_0.m_A[pdfPage2].Hash))
			{
				return text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gl();
			}
			global::A.c.b b2 = new global::A.c.b(this.m_A);
			global::A.c.b b3 = new global::A.c.b(this.m_A);
			if (!((ReadOnlySpan<byte>)this.m_A[pdfPage].AsSpan()).SequenceEqual((ReadOnlySpan<byte>)P_0.m_A[pdfPage2]))
			{
				return b2.A(b3, A(b2, pdfPage, this.m_A[pdfPage].Names), A(b3, pdfPage2, P_0.m_A[pdfPage2].Names), text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()) ?? (text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GM());
			}
			string[] array = new string[4]
			{
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GK(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gk(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GL(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cs()
			};
			foreach (string text2 in array)
			{
				string text3 = b2.A(b3, A(pdfPage, text2), A(pdfPage2, text2), text + text2);
				if (text3 != null)
				{
					return text3;
				}
			}
			return text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gm();
		}

		internal static PdfItem? A(PdfDictionary P_0, string P_1)
		{
			HashSet<PdfDictionary> hashSet = new HashSet<PdfDictionary>();
			PdfDictionary pdfDictionary = P_0;
			while (pdfDictionary != null && hashSet.Add(pdfDictionary))
			{
				PdfItem pdfItem = pdfDictionary.Elements[P_1];
				if (pdfItem != null)
				{
					return PdfSignatureInspector.A(pdfItem);
				}
				pdfDictionary = pdfDictionary.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bi());
			}
			return null;
		}

		[CompilerGenerated]
		internal static void A(PdfItem? P_0, int P_1, ref B P_2)
		{
			if (P_1 > 64)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GN());
			}
			P_0 = PdfSignatureInspector.A(P_0);
			if (P_0 is PdfArray pdfArray)
			{
				{
					foreach (PdfItem element in pdfArray.Elements)
					{
						A(element, P_1 + 1, ref P_2);
					}
					return;
				}
			}
			if (P_0 is PdfDictionary pdfDictionary)
			{
				PdfDictionary.PdfStream stream = pdfDictionary.Stream;
				if (stream != null)
				{
					P_2.A.Write(stream.UnfilteredValue);
					return;
				}
			}
			if ((P_0 != null && !(P_0 is PdfNull)) || 1 == 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GN());
			}
		}

		[CompilerGenerated]
		internal static PdfDictionary? A(global::A.c.b P_0, PdfPage P_1, HashSet<string>? names)
		{
			if (!(A(P_1, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()) is PdfDictionary pdfDictionary))
			{
				return null;
			}
			P_0.A(pdfDictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gj());
			if (names != null)
			{
				foreach (PdfDictionary item in pdfDictionary.Elements.Values.Select(PdfSignatureInspector.A).OfType<PdfDictionary>())
				{
					P_0.A(item, item.Elements.Keys.Where((string item) => !names.Contains(item)).ToArray());
				}
			}
			return pdfDictionary;
		}
	}

	private sealed class a(string Name, string Type, PdfDictionary Dictionary, string Key) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string m_a;

		[CompilerGenerated]
		private readonly PdfDictionary m_A;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.Name;
			}
			[CompilerGenerated]
			init
			{
				this.Name = text;
			}
		}

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = text;
			}
		}

		public PdfDictionary Dictionary
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = pdfDictionary;
			}
		}

		public string Key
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

		public a(string Name, string Type, PdfDictionary Dictionary, string Key)
		{
			this.m_A = Name;
			m_a = Type;
			this.m_A = Dictionary;
			B = Key;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gn());
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gf());
			P_0.Append((object?)Name);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GO());
			P_0.Append((object?)Type);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Go());
			P_0.Append(Dictionary);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GP());
			P_0.Append((object?)Key);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(a? P_0, a? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(a? P_0, a? P_1)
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
			return (((EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<PdfDictionary>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as a);
		}

		[CompilerGenerated]
		public bool Equals(a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<string>.Default.Equals(m_a, other.m_a) && EqualityComparer<PdfDictionary>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public a A()
		{
			return new a(this);
		}

		[CompilerGenerated]
		private a(a original)
		{
			this.m_A = original.m_A;
			m_a = original.m_a;
			this.m_A = original.m_A;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out PdfDictionary P_2, out string P_3)
		{
			P_0 = Name;
			P_1 = Type;
			P_2 = Dictionary;
			P_3 = Key;
		}
	}

	private sealed class B
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<PdfItem, string> A;

			internal string A(PdfItem P_0)
			{
				if (!(PdfSignatureInspector.A(P_0) is PdfString pdfString))
				{
					throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JH());
				}
				return pdfString.Value;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			public Func<string, bool> A;

			public Func<string, bool> a;

			internal bool A((string Action, string[] Fields) rule)
			{
				bool flag = rule.Fields.Any((string P_0) => this.A == P_0 || this.A.StartsWith(P_0 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal));
				bool flag2 = rule.Fields.Any((string P_0) => P_0.StartsWith(this.A + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal));
				if (!(rule.Action == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gt()) && (!(rule.Action == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GU()) || !(flag || flag2)))
				{
					if (rule.Action == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gu())
					{
						return !flag;
					}
					return false;
				}
				return true;
			}

			internal bool A(string P_0)
			{
				if (!(this.A == P_0))
				{
					return this.A.StartsWith(P_0 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal);
				}
				return true;
			}

			internal bool a(string P_0)
			{
				return P_0.StartsWith(this.A + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal);
			}
		}

		private readonly int m_A;

		private readonly List<(string Action, string[] Fields)> m_A = new List<(string, string[])>();

		internal bool NoChanges => this.m_A == 1;

		internal bool Annotations => this.m_A == 3;

		internal bool A(string P_0)
		{
			if (this.m_A != 1 && (this.m_A >= 2 || this.m_A.Count > 0))
			{
				return !a(P_0);
			}
			return false;
		}

		internal bool a(string P_0)
		{
			return this.m_A.Any<(string, string[])>(delegate((string Action, string[] Fields) rule)
			{
				bool flag = rule.Fields.Any((string text) => P_0 == text || P_0.StartsWith(text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal));
				bool flag2 = rule.Fields.Any((string text) => text.StartsWith(P_0 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal));
				return rule.Action == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gt() || (rule.Action == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GU() && (flag || flag2)) || (rule.Action == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gu() && !flag);
			});
		}

		internal B(PdfDocument signed, PdfDocument before)
		{
			PdfDictionary pdfDictionary = signed.Internals.Catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BO())?.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gp());
			foreach (PdfSignatureInspector.A item2 in PdfSignatureInspector.A(signed).Concat(PdfSignatureInspector.A(before)))
			{
				PdfArray array = item2.Signature.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GQ());
				if (array == null)
				{
					continue;
				}
				foreach (PdfItem element in array.Elements)
				{
					PdfDictionary dictionary;
					string name;
					if (PdfSignatureInspector.A(element) is PdfDictionary pdfDictionary2)
					{
						dictionary = pdfDictionary2.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gq());
						if (dictionary != null)
						{
							name = pdfDictionary2.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gr());
							if (name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gp())
							{
								if (pdfDictionary == item2.Signature)
								{
									goto IL_015d;
								}
								PdfReference pdfReference = pdfDictionary?.Reference;
								if (pdfReference != null)
								{
									PdfObjectID objectID = pdfReference.ObjectID;
									PdfObjectID? obj = item2.Signature.Reference?.ObjectID;
									if (objectID == obj)
									{
										goto IL_015d;
									}
								}
							}
							goto IL_01c6;
						}
					}
					throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GR());
					IL_015d:
					int num = (dictionary.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak()) ? dictionary.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak()) : 2);
					if ((num < 1 || num > 3) ? true : false)
					{
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GS());
					}
					this.m_A = ((this.m_A == 0) ? num : Math.Min(this.m_A, num));
					goto IL_01c6;
					IL_01c6:
					if (name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gs())
					{
						string name2 = dictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GT());
						if ((!(name2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gt()) && !(name2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GU()) && !(name2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gu())) || 1 == 0)
						{
							throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GV());
						}
						string[] item = dictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap())?.Elements.Select(delegate(PdfItem P_0)
						{
							if (!(PdfSignatureInspector.A(P_0) is PdfString pdfString))
							{
								throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JH());
							}
							return pdfString.Value;
						}).ToArray() ?? Array.Empty<string>();
						this.m_A.Add((name2, item));
					}
					if ((!(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gp()) && !(name == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gs())) || 1 == 0)
					{
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gv());
					}
				}
			}
		}
	}

	private sealed class b(Dictionary<long, byte[]> streamHashes)
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<PdfItem, bool> A;

			public static Func<char, char> A;

			internal bool A(PdfItem P_0)
			{
				PdfItem pdfItem = PdfSignatureInspector.A(P_0);
				if (pdfItem is PdfString || pdfItem is PdfStringObject)
				{
					return true;
				}
				return false;
			}

			internal char A(char P_0)
			{
				if (!char.IsControl(P_0))
				{
					return P_0;
				}
				return '?';
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct a
		{
			public PdfObject A;

			public HashSet<PdfObject> A;
		}

		[CompilerGenerated]
		private sealed class B
		{
			public global::A.c.b A;

			public PdfDictionary A;

			internal bool A(string P_0)
			{
				HashSet<string> value;
				bool flag = !this.A.m_A.TryGetValue(this.A, out value) || !value.Contains(P_0);
				if (flag)
				{
					bool flag2 = this.A.A.ContainsKey(this.A);
					if (flag2)
					{
						bool flag3 = ((P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()) ? true : false);
						flag2 = flag3;
					}
					flag = !flag2;
				}
				if (flag)
				{
					if (this.A.Stream != null)
					{
						return !(P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo());
					}
					return true;
				}
				return false;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct b
		{
			public global::A.c.b A;

			public global::A.c.b a;

			public HashSet<(PdfObject, PdfObject)> A;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct C
		{
			public global::A.c.b A;

			public HashSet<PdfObject> A;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct c
		{
			public IncrementalHash A;
		}

		[CompilerGenerated]
		private Dictionary<long, byte[]> m_A = streamHashes;

		private readonly Dictionary<PdfDictionary, HashSet<string>> m_A = new Dictionary<PdfDictionary, HashSet<string>>();

		private readonly Dictionary<PdfArray, PdfItem[]> m_A = new Dictionary<PdfArray, PdfItem[]>();

		private readonly Dictionary<PdfObject, byte[]> m_A = new Dictionary<PdfObject, byte[]>();

		internal readonly Dictionary<PdfDictionary, byte[]> A = new Dictionary<PdfDictionary, byte[]>();

		internal void A(PdfDictionary P_0, params string[] keys)
		{
			if (!this.m_A.TryGetValue(P_0, out HashSet<string> value))
			{
				value = (this.m_A[P_0] = new HashSet<string>());
			}
			value.UnionWith(keys);
		}

		internal void A(PdfArray P_0, Func<PdfItem, bool> P_1)
		{
			this.m_A[P_0] = P_0.Elements.Where(P_1).ToArray();
		}

		internal bool A(PdfArray P_0)
		{
			if (this.m_A.TryGetValue(P_0, out PdfItem[] value))
			{
				return value.Length == 0;
			}
			return false;
		}

		internal bool A(PdfDictionary P_0)
		{
			return !a(P_0).Any();
		}

		internal bool a(PdfArray P_0)
		{
			return B(P_0).All(delegate(PdfItem pdfItem2)
			{
				PdfItem pdfItem = PdfSignatureInspector.A(pdfItem2);
				return (pdfItem is PdfString || pdfItem is PdfStringObject) ? true : false;
			});
		}

		internal static string A(string P_0)
		{
			return new string((from c2 in P_0.Take(80)
				select (!char.IsControl(c2)) ? c2 : '?').ToArray());
		}

		internal static string A(PdfItem P_0, PdfObject P_1)
		{
			a a2 = default(a);
			a2.A = P_1;
			a2.A = new HashSet<PdfObject>();
			return A(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.be(), 0, ref a2) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GW();
		}

		private IEnumerable<string> a(PdfDictionary P_0)
		{
			return P_0.Elements.Keys.Where(delegate(string text)
			{
				HashSet<string> value;
				bool flag = !this.m_A.TryGetValue(P_0, out value) || !value.Contains(text);
				if (flag)
				{
					bool flag2 = this.A.ContainsKey(P_0);
					if (flag2)
					{
						bool flag3 = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()) ? true : false);
						flag2 = flag3;
					}
					flag = !flag2;
				}
				return flag && (P_0.Stream == null || !(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bo()));
			}).Order<string>(StringComparer.Ordinal);
		}

		private PdfItem[] B(PdfArray P_0)
		{
			if (!this.m_A.TryGetValue(P_0, out PdfItem[] value))
			{
				return P_0.Elements.ToArray();
			}
			return value;
		}

		private static string A(PdfItem? item)
		{
			item = PdfSignatureInspector.A(item);
			if (item is PdfDictionary pdfDictionary)
			{
				string text = ((pdfDictionary.Stream == null) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gw() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bP());
				string[] array = new string[3]
				{
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bh(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aT()
				};
				int num = 0;
				while (num < array.Length)
				{
					string text2 = array[num];
					PdfName pdfName = PdfSignatureInspector.A(pdfDictionary.Elements[text2]) as PdfName;
					bool flag = (object)pdfName != null;
					bool flag2;
					if (flag)
					{
						string value = pdfName.Value;
						if (value != null)
						{
							switch (value.Length)
							{
							case 4:
							{
								char c2 = value[1];
								if (c2 != 'B')
								{
									if (c2 != 'O')
									{
										if (c2 != 'S' || !(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at()))
										{
											break;
										}
									}
									else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bI()))
									{
										break;
									}
								}
								else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GX()))
								{
									break;
								}
								goto IL_029a;
							}
							case 6:
							{
								char c2 = value[1];
								if (c2 != 'A')
								{
									if (c2 != 'I')
									{
										if (c2 != 'P' || !(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gx()))
										{
											break;
										}
									}
									else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cU()))
									{
										break;
									}
								}
								else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dM()))
								{
									break;
								}
								goto IL_029a;
							}
							case 5:
							{
								char c2 = value[3];
								if ((uint)c2 <= 110u)
								{
									if (c2 != 'g')
									{
										if (c2 != 'n' || !(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dV()))
										{
											break;
										}
									}
									else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GY()))
									{
										break;
									}
								}
								else if (c2 != 'r')
								{
									if (c2 != 'x' || !(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gy()))
									{
										break;
									}
								}
								else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cX()))
								{
									break;
								}
								goto IL_029a;
							}
							case 3:
							{
								char c2 = value[1];
								if (c2 != 'C')
								{
									if (c2 != 'T' || !(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gz()))
									{
										break;
									}
								}
								else if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gA()))
								{
									break;
								}
								goto IL_029a;
							}
							case 7:
								if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bs()))
								{
									break;
								}
								goto IL_029a;
							case 8:
								if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GZ()))
								{
									break;
								}
								goto IL_029a;
							case 9:
								{
									if (!(value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@do()))
									{
										break;
									}
									goto IL_029a;
								}
								IL_029a:
								flag2 = true;
								goto IL_02a2;
							}
						}
						flag2 = false;
						goto IL_02a2;
					}
					goto IL_02a6;
					IL_02a6:
					if (flag)
					{
						text = text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax() + text2.Substring(1) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ga() + pdfName.Value;
					}
					num++;
					continue;
					IL_02a2:
					flag = flag2;
					goto IL_02a6;
				}
				return text;
			}
			if (item is PdfArray pdfArray)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gB() + pdfArray.Elements.Count + ((pdfArray.Elements.Count > 0 && PdfSignatureInspector.A(pdfArray.Elements[0]) is PdfDictionary item2) ? (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gb() + A((PdfItem?)item2)) : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d()) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eM();
			}
			if (item != null && !(item is PdfNull))
			{
				if (!(item is PdfString) && !(item is PdfStringObject))
				{
					if (item is PdfName)
					{
						return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gC();
					}
					return item.GetType().Name;
				}
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cf();
			}
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bx();
		}

		internal string? A(global::A.c.b other, PdfItem? P_1, PdfItem? P_2, string path)
		{
			b b2 = default(b);
			b2.A = this;
			b2.a = other;
			if (((ReadOnlySpan<byte>)a(P_1).AsSpan()).SequenceEqual((ReadOnlySpan<byte>)b2.a.a(P_2)))
			{
				return null;
			}
			b2.A = new HashSet<(PdfObject, PdfObject)>();
			return A(P_1, P_2, path, 0, ref b2) ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gc());
		}

		internal byte[] a(PdfItem? root)
		{
			C c2 = default(C);
			c2.A = this;
			c2.A = new HashSet<PdfObject>();
			return A(root, 0, ref c2);
		}

		[CompilerGenerated]
		internal static string? A(PdfItem? P_0, string path, int P_2, ref a P_3)
		{
			P_0 = PdfSignatureInspector.A(P_0);
			if (P_0 == P_3.A)
			{
				return path;
			}
			if (P_2 > 128 || !(P_0 is PdfObject item) || !P_3.A.Add(item))
			{
				return null;
			}
			if (P_0 is PdfDictionary pdfDictionary)
			{
				foreach (string item2 in pdfDictionary.Elements.Keys.Order<string>(StringComparer.Ordinal))
				{
					if ((!(item2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bi()) && !(item2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak())) || 1 == 0)
					{
						string text = A(pdfDictionary.Elements[item2], path + A(item2), P_2 + 1, ref P_3);
						if (text != null)
						{
							return text;
						}
					}
				}
			}
			else if (P_0 is PdfArray pdfArray)
			{
				for (int m = 0; m < pdfArray.Elements.Count; m++)
				{
					string text2 = A(pdfArray.Elements[m], path + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gD() + m + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gd(), P_2 + 1, ref P_3);
					if (text2 != null)
					{
						return text2;
					}
				}
			}
			return null;
		}

		[CompilerGenerated]
		private string? A(PdfItem? P_0, PdfItem? P_1, string at, int P_3, ref b P_4)
		{
			if (((ReadOnlySpan<byte>)a(P_0).AsSpan()).SequenceEqual((ReadOnlySpan<byte>)P_4.a.a(P_1)))
			{
				return null;
			}
			P_0 = PdfSignatureInspector.A(P_0);
			P_1 = PdfSignatureInspector.A(P_1);
			if (P_3 > 128)
			{
				return at + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gE();
			}
			if (P_0 is PdfObject item && P_1 is PdfObject item2 && !P_4.A.Add((item, item2)))
			{
				return null;
			}
			if (P_0 is PdfDictionary pdfDictionary && P_1 is PdfDictionary pdfDictionary2)
			{
				HashSet<string> hashSet = a(pdfDictionary).ToHashSet<string>(StringComparer.Ordinal);
				HashSet<string> hashSet2 = P_4.a.a(pdfDictionary2).ToHashSet<string>(StringComparer.Ordinal);
				foreach (string item3 in hashSet.Union(hashSet2).Order<string>(StringComparer.Ordinal))
				{
					string text = at + A(item3);
					if (!hashSet.Contains(item3))
					{
						return text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ge() + A(pdfDictionary2.Elements[item3]) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as();
					}
					if (!hashSet2.Contains(item3))
					{
						return text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gF() + A(pdfDictionary.Elements[item3]) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as();
					}
					string text2 = A(pdfDictionary.Elements[item3], pdfDictionary2.Elements[item3], text, P_3 + 1, ref P_4);
					if (text2 != null)
					{
						return text2;
					}
				}
				if (pdfDictionary.Stream == null != (pdfDictionary2.Stream == null))
				{
					return at + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gf();
				}
				if (pdfDictionary.Stream != null && pdfDictionary2.Stream != null && !((ReadOnlySpan<byte>)pdfDictionary.Stream.Value.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)pdfDictionary2.Stream.Value))
				{
					return at + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gG();
				}
			}
			else
			{
				if (!(P_0 is PdfArray pdfArray) || !(P_1 is PdfArray pdfArray2))
				{
					return at + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aJ() + ((A(P_0) == A(P_1)) ? (A(P_0) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gJ()) : (A(P_0) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BN() + A(P_1) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as()));
				}
				PdfItem[] array = B(pdfArray);
				PdfItem[] array2 = P_4.a.B(pdfArray2);
				if (array.Length != array2.Length)
				{
					int num = Math.Min(array.Length, array2.Length);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
					defaultInterpolatedStringHandler.AppendFormatted(at);
					defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gg());
					defaultInterpolatedStringHandler.AppendFormatted(array.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BN());
					defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gH());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gh());
					return defaultInterpolatedStringHandler.ToStringAndClear() + ((array.Length < array2.Length) ? (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gi() + A(array2[num])) : (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gI() + A(array[num]))) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as();
				}
				for (int m = 0; m < array.Length; m++)
				{
					string text3 = A(array[m], array2[m], at + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gD() + m + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gd(), P_3 + 1, ref P_4);
					if (text3 != null)
					{
						return text3;
					}
				}
			}
			return null;
		}

		[CompilerGenerated]
		private byte[] A(PdfItem? item, int P_1, ref C P_2)
		{
			if (P_1 > 128)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gj());
			}
			item = PdfSignatureInspector.A(item);
			if (item is PdfObject key && this.m_A.TryGetValue(key, out byte[] value))
			{
				return value;
			}
			if (item is PdfObject item2 && !P_2.A.Add(item2))
			{
				return SHA256.HashData("cycle"u8);
			}
			c c2 = default(c);
			c2.A = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
			try
			{
				if (item is PdfDictionary pdfDictionary)
				{
					A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CE(), ref c2);
					byte[] value2 = null;
					PdfDictionary.PdfStream stream = pdfDictionary.Stream;
					if (stream != null)
					{
						long num = pdfDictionary.Reference?.Position ?? 0;
						if (num <= 0 || !this.streamHashes.TryGetValue(num, out value2))
						{
							value2 = SHA256.HashData(stream.Value);
							if (num > 0)
							{
								this.streamHashes[num] = value2;
							}
						}
					}
					if (this.A.TryGetValue(pdfDictionary, out byte[] value3))
					{
						c2.A.AppendData(value3);
					}
					foreach (string item4 in a(pdfDictionary))
					{
						A(item4, ref c2);
						c2.A.AppendData(A(pdfDictionary.Elements[item4], P_1 + 1, ref P_2));
					}
					if (value2 != null)
					{
						A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bP(), ref c2);
						c2.A.AppendData(value2);
					}
					A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gK(), ref c2);
				}
				else if (item is PdfArray pdfArray)
				{
					A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CF(), ref c2);
					PdfItem[] array = B(pdfArray);
					foreach (PdfItem item3 in array)
					{
						c2.A.AppendData(A(item3, P_1 + 1, ref P_2));
					}
					A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gk(), ref c2);
				}
				else if (item is PdfString pdfString)
				{
					A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gL() + pdfString.Value, ref c2);
				}
				else if (item is PdfStringObject pdfStringObject)
				{
					A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gL() + pdfStringObject.Value, ref c2);
				}
				else
				{
					A(item?.GetType().Name + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + item, ref c2);
				}
				byte[] hashAndReset = c2.A.GetHashAndReset();
				if (item is PdfObject pdfObject)
				{
					P_2.A.Remove(pdfObject);
					this.m_A[pdfObject] = hashAndReset;
				}
				return hashAndReset;
			}
			finally
			{
				if (c2.A != null)
				{
					((IDisposable)c2.A).Dispose();
				}
			}
		}

		[CompilerGenerated]
		internal static void A(string P_0, ref c P_1)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(P_0);
			P_1.A.AppendData(BitConverter.GetBytes(bytes.Length));
			P_1.A.AppendData(bytes);
		}
	}

	[CompilerGenerated]
	private static class C
	{
		public static Func<a, string> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class c
	{
		public static readonly c A = new c();

		public static Func<global::A.D.B, bool> A;

		public static Func<KeyValuePair<int, global::A.D.a>, global::A.D.a> A;

		public static Func<KeyValuePair<int, global::A.D.a>, int> A;

		public static Func<Match, int> A;

		public static Func<int, bool> A;

		public static Func<int, int> A;

		public static Func<string, bool> A;

		public static Func<a, string> A;

		public static Func<string, bool> a;

		public static Func<a, bool> A;

		public static Func<a, PdfDictionary> A;

		public static Func<PdfDictionary, IEnumerable<PdfItem>> A;

		public static Func<string, bool> B;

		public static Func<PdfItem, bool> A;

		internal bool A(global::A.D.B P_0)
		{
			return P_0.Hybrid == 0;
		}

		internal global::A.D.a A(KeyValuePair<int, global::A.D.a> P_0)
		{
			return P_0.Value;
		}

		internal int a(KeyValuePair<int, global::A.D.a> P_0)
		{
			return P_0.Key;
		}

		internal int A(Match P_0)
		{
			if (!long.TryParse(P_0.Groups[1].Value, CultureInfo.InvariantCulture, out var result) || result <= 0 || result >= P_0.Index)
			{
				return -1;
			}
			return P_0.Index + P_0.Length;
		}

		internal bool A(int P_0)
		{
			return P_0 > 0;
		}

		internal int a(int P_0)
		{
			return P_0 + 1;
		}

		internal bool A(string P_0)
		{
			if (P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gl() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gM())
			{
				return true;
			}
			return false;
		}

		internal string A(a P_0)
		{
			return P_0.Name;
		}

		internal bool a(string P_0)
		{
			bool flag = ((P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bx() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bC()) ? true : false);
			return !flag;
		}

		internal bool a(a P_0)
		{
			return P_0.Type == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at();
		}

		internal PdfDictionary B(a P_0)
		{
			return P_0.Dictionary;
		}

		internal IEnumerable<PdfItem> A(PdfDictionary P_0)
		{
			return new PdfItem[2]
			{
				P_0.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW()],
				P_0.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gm()]
			};
		}

		internal bool B(string P_0)
		{
			if (P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bF() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bf() || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bG())
			{
				return true;
			}
			return false;
		}

		internal bool A(PdfItem P_0)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public global::A.c A;

		public int A;

		internal A A()
		{
			return new A(this.A.b(this.A), this.A.m_A, this.A.m_A);
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public int A;

		internal bool A(global::A.D.B P_0)
		{
			return P_0.Offset < this.A;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public SortedDictionary<int, global::A.D.a> A;

		public MemoryStream A;

		public d A;

		internal void A(global::A.D.B P_0)
		{
			if (P_0.End > this.A.A)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gN());
			}
			foreach (var (key, value) in P_0.Entries)
			{
				this.A.TryAdd(key, value);
			}
		}

		internal void A(string P_0)
		{
			this.A.Write(Encoding.Latin1.GetBytes(P_0));
		}

		internal long A(KeyValuePair<int, global::A.D.a> P_0)
		{
			if (P_0.Value.Type != 2 || !this.A.TryGetValue(checked((int)P_0.Value.First), out global::A.D.a value))
			{
				return P_0.Value.First;
			}
			return value.First;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public int A;

		public Func<global::A.D.B, bool> A;

		internal bool A(global::A.D.B P_0)
		{
			return P_0.Offset == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public int A;

		internal bool A(int P_0)
		{
			return P_0 > this.A;
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public byte[][] A;

		public byte[][] a;

		internal bool A(int P_0)
		{
			if (P_0 < this.A.Length && P_0 < a.Length)
			{
				return !((ReadOnlySpan<byte>)this.A[P_0].AsSpan()).SequenceEqual((ReadOnlySpan<byte>)a[P_0]);
			}
			return true;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct G
	{
		public HashSet<PdfDictionary> A;

		public Dictionary<string, int> A;

		public List<a> A;
	}

	[CompilerGenerated]
	private sealed class g
	{
		public HashSet<string> A;

		public byte[] A;

		public int A;

		public int a;

		public B A;

		public List<a> A;

		public HashSet<PdfDictionary> A;

		public Func<PdfItem, bool> A;

		internal bool A(a P_0)
		{
			return !this.A.Contains(global::A.c.A(P_0));
		}

		internal string? A(PdfDictionary P_0)
		{
			if (!global::A.c.A(P_0))
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gn();
			}
			PdfDictionary? dictionary = P_0.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU());
			int[] array = PdfSignatureInspector.A(dictionary);
			long num = dictionary.Reference?.Position ?? P_0.Reference?.Position ?? (-1);
			long num2 = (long)array[2] + (long)array[3];
			if (array[0] != 0 || array[2] <= array[1] || array[3] < 0 || num2 > this.A.Length)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gO();
			}
			if (num < this.A)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.go();
			}
			if (num >= array[1])
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gP();
			}
			if (num2 <= this.A)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gp();
			}
			int num3 = (int)num2;
			while (num3 > 0 && global::A.D.A(this.A[num3 - 1]))
			{
				num3--;
			}
			if (num3 != this.a)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gQ();
			}
			return null;
		}

		internal bool a(PdfDictionary P_0)
		{
			return A(P_0) == null;
		}

		internal bool a(a P_0)
		{
			h h2 = new h
			{
				A = this,
				A = P_0
			};
			bool flag = h2.A.Type == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at();
			if (flag)
			{
				PdfItem pdfItem = PdfSignatureInspector.A(h2.A.Dictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU()]);
				bool flag2 = ((pdfItem == null || pdfItem is PdfNull) ? true : false);
				flag = flag2;
			}
			if (flag && !this.A.a(h2.A.Name))
			{
				return this.A.Any(h2.A);
			}
			return false;
		}

		internal bool A(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary item)
			{
				return !this.A.Contains(item);
			}
			return true;
		}

		internal bool a(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary item)
			{
				return !this.A.Contains(item);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public a A;

		public g A;

		internal bool A(a P_0)
		{
			if (P_0.Name == this.A.Name)
			{
				return this.A.a(P_0.Dictionary);
			}
			return false;
		}

		internal bool a(a P_0)
		{
			if (P_0.Name == this.A.Name)
			{
				return global::A.c.A(P_0.Dictionary);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public a A;

		public g A;

		internal bool A(a P_0)
		{
			if (global::A.c.A(P_0) == global::A.c.A(this.A))
			{
				return this.A.a(P_0.Dictionary);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public a A;

		internal bool A(a P_0)
		{
			return global::A.c.A(P_0) == global::A.c.A(this.A);
		}

		internal bool A(string P_0)
		{
			if (!(this.A.Name == P_0))
			{
				return this.A.Name.StartsWith(P_0 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public HashSet<PdfDictionary> A;

		public HashSet<PdfDictionary> a;

		public b A;

		public Func<PdfItem, bool> A;

		internal IEnumerable<PdfItem> A(PdfPage P_0)
		{
			return new PdfItem[2]
			{
				global::A.c.A.A(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()),
				P_0.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM()]
			}.Concat(P_0.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())?.Elements.Where((PdfItem pdfItem) => !(PdfSignatureInspector.A(pdfItem) is PdfDictionary item) || !this.A.Contains(item)) ?? Array.Empty<PdfItem>());
		}

		internal bool A(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary item)
			{
				return !this.A.Contains(item);
			}
			return true;
		}

		internal bool a(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary item)
			{
				return this.a.Contains(item);
			}
			return false;
		}

		internal bool A(PdfItem? P_0, bool P_1 = false, int P_2 = 0)
		{
			j j2 = new j
			{
				A = this,
				A = P_1,
				A = P_2
			};
			if (j2.A > 128)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gq());
			}
			P_0 = PdfSignatureInspector.A(P_0);
			if (P_0 is PdfDictionary item)
			{
				return this.a.Contains(item);
			}
			if (!(P_0 is PdfArray pdfArray))
			{
				return false;
			}
			j2.a = false;
			this.A.A(pdfArray, j2.A);
			if ((j2.A & j2.a) && this.A.a(pdfArray))
			{
				this.A.A(pdfArray, c.A.A);
			}
			return this.A.A(pdfArray);
		}

		internal void A(PdfDictionary P_0, string P_1)
		{
			PdfArray array = P_0.Elements.GetArray(P_1);
			if (array != null && A(array, P_1 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gR()))
			{
				this.A.A(P_0, P_1);
			}
		}

		internal bool A(PdfDictionary P_0)
		{
			string[] array = new string[5]
			{
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gr(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gS(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gs(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gT(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gR()
			};
			foreach (string text in array)
			{
				A(P_0, text);
			}
			PdfArray array2 = P_0.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bw());
			if (array2 != null)
			{
				this.A.A(array2, delegate(PdfItem pdfItem)
				{
					if (PdfSignatureInspector.A(pdfItem) is PdfDictionary pdfDictionary)
					{
						PdfArray array3 = pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bF());
						if (array3 != null)
						{
							return !A(array3, false, 0);
						}
					}
					return true;
				});
				if (this.A.A(array2))
				{
					this.A.A(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bw());
				}
			}
			return this.A.A(P_0);
		}

		internal bool B(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary pdfDictionary)
			{
				PdfArray array = pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bF());
				if (array != null)
				{
					return !A(array, false, 0);
				}
			}
			return true;
		}

		internal bool b(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary pdfDictionary)
			{
				return !A(pdfDictionary);
			}
			return true;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct J
	{
		public HashSet<PdfObject> A;

		public HashSet<PdfDictionary> A;
	}

	[CompilerGenerated]
	private sealed class j
	{
		public bool A;

		public int A;

		public bool a;

		public i A;

		internal bool A(PdfItem P_0)
		{
			bool flag = this.A.A(P_0, this.A, this.A + 1);
			a |= flag;
			return !flag;
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public HashSet<PdfDictionary> A;

		public bool A;

		internal bool A(PdfItem P_0)
		{
			if (PdfSignatureInspector.A(P_0) is PdfDictionary pdfDictionary)
			{
				if (!this.A.Contains(pdfDictionary))
				{
					if (this.A)
					{
						return pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bs();
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private byte[] m_A = bytes;

	[CompilerGenerated]
	private string? m_A = password;

	private readonly Dictionary<int, Lazy<A>> m_A = new Dictionary<int, Lazy<A>>();

	private readonly Dictionary<(int Before, int After), (bool Changed, int[] Pages, string? Detail, bool Unknown)> m_A = new Dictionary<(int, int), (bool, int[], string, bool)>();

	private readonly Dictionary<long, byte[]> m_A = new Dictionary<long, byte[]>();

	private readonly Dictionary<string, (byte[] Hash, HashSet<string>? Names)> m_A = new Dictionary<string, (byte[], HashSet<string>)>();

	private int[]? m_A;

	private global::A.D.B[]? m_A;

	private int A(int P_0)
	{
		while (P_0 > 0 && global::A.D.A(this.bytes[P_0 - 1]))
		{
			P_0--;
		}
		return P_0;
	}

	internal PdfDocument a(int P_0)
	{
		return B(P_0).Document;
	}

	private A B(int P_0)
	{
		P_0 = A(P_0);
		if (!this.m_A.TryGetValue(P_0, out Lazy<A> value))
		{
			value = (this.m_A[P_0] = new Lazy<A>(() => new A(b(P_0), this.m_A, this.m_A)));
		}
		return value.Value;
	}

	private PdfDocument b(int P_0)
	{
		d d2 = new d();
		d2.A = P_0;
		Exception ex = null;
		PdfDocument pdfDocument = null;
		try
		{
			pdfDocument = PdfSignatureInspector.A(this.bytes, d2.A, this.password);
		}
		catch (Exception ex2) when (PdfSignatureInspector.A(ex2))
		{
			ex = ex2;
		}
		try
		{
			E CS_0024_003C_003E8__locals25 = new E();
			CS_0024_003C_003E8__locals25.A = d2;
			if (this.m_A == null)
			{
				this.m_A = A();
			}
			global::A.D.B[] array = this.m_A.Where((global::A.D.B b3) => b3.Offset < CS_0024_003C_003E8__locals25.A.A).ToArray();
			if (array.Length == 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.au());
			}
			if (pdfDocument != null && array.All((global::A.D.B b3) => b3.Hybrid == 0))
			{
				return pdfDocument;
			}
			pdfDocument?.Dispose();
			pdfDocument = null;
			CS_0024_003C_003E8__locals25.A = new SortedDictionary<int, global::A.D.a>();
			global::A.D.B[] array2 = array;
			foreach (global::A.D.B b2 in array2)
			{
				if (b2.Hybrid > 0)
				{
					CS_0024_003C_003E8__locals25.A(global::A.D.A(this.bytes, b2.Hybrid));
				}
				CS_0024_003C_003E8__locals25.A(b2);
			}
			CS_0024_003C_003E8__locals25.A = new MemoryStream();
			try
			{
				CS_0024_003C_003E8__locals25.A.Write(this.bytes);
				CS_0024_003C_003E8__locals25.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aV());
				long position = CS_0024_003C_003E8__locals25.A.Position;
				int num2;
				KeyValuePair<int, global::A.D.a>[] source;
				checked
				{
					num2 = CS_0024_003C_003E8__locals25.A.Keys.Max() + 1;
					CS_0024_003C_003E8__locals25.A.Add(num2, new global::A.D.a(1, position, 0));
					source = CS_0024_003C_003E8__locals25.A.OrderByDescending<KeyValuePair<int, global::A.D.a>, long>((KeyValuePair<int, global::A.D.a> keyValuePair) => (keyValuePair.Value.Type != 2 || !CS_0024_003C_003E8__locals25.A.TryGetValue((int)keyValuePair.Value.First, out global::A.D.a value2)) ? keyValuePair.Value.First : value2.First).ToArray();
				}
				using MemoryStream memoryStream = new MemoryStream();
				foreach (global::A.D.a item in source.Select((KeyValuePair<int, global::A.D.a> keyValuePair) => keyValuePair.Value))
				{
					memoryStream.WriteByte((byte)item.Type);
					for (int num3 = 56; num3 >= 0; num3 -= 8)
					{
						memoryStream.WriteByte((byte)(item.First >> num3));
					}
					for (int num4 = 24; num4 >= 0; num4 -= 8)
					{
						memoryStream.WriteByte((byte)(item.Second >> num4));
					}
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.av());
				defaultInterpolatedStringHandler.AppendFormatted(num2 + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aW());
				CS_0024_003C_003E8__locals25.A(defaultInterpolatedStringHandler.ToStringAndClear());
				foreach (int item2 in source.Select((KeyValuePair<int, global::A.D.a> keyValuePair) => keyValuePair.Key))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
					defaultInterpolatedStringHandler2.AppendFormatted(item2);
					defaultInterpolatedStringHandler2.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aw());
					CS_0024_003C_003E8__locals25.A(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(11, 1);
				defaultInterpolatedStringHandler3.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aX());
				defaultInterpolatedStringHandler3.AppendFormatted(memoryStream.Length);
				defaultInterpolatedStringHandler3.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax());
				CS_0024_003C_003E8__locals25.A(defaultInterpolatedStringHandler3.ToStringAndClear());
				string[] array3 = new string[4]
				{
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aY(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ay(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aZ(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.az()
				};
				foreach (string text in array3)
				{
					array2 = array;
					for (int num5 = 0; num5 < array2.Length; num5++)
					{
						if (array2[num5].Dictionary.TryGetValue(text, out string value))
						{
							CS_0024_003C_003E8__locals25.A(text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax() + value + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax());
							break;
						}
					}
				}
				CS_0024_003C_003E8__locals25.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BA());
				memoryStream.WriteTo(CS_0024_003C_003E8__locals25.A);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(35, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ba());
				defaultInterpolatedStringHandler4.AppendFormatted(position);
				defaultInterpolatedStringHandler4.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BB());
				CS_0024_003C_003E8__locals25.A(defaultInterpolatedStringHandler4.ToStringAndClear());
				byte[] array4 = CS_0024_003C_003E8__locals25.A.ToArray();
				PdfDocument pdfDocument2 = PdfSignatureInspector.A(array4, array4.Length, this.password);
				try
				{
					PdfObject[] allObjects = pdfDocument2.Internals.GetAllObjects();
					foreach (PdfObject pdfObject in allObjects)
					{
						long num6 = pdfObject.Reference?.Position ?? 0;
						if (num6 == position)
						{
							continue;
						}
						if (num6 < CS_0024_003C_003E8__locals25.A.A)
						{
							if (pdfObject is PdfObjectStream || !(pdfObject is PdfDictionary pdfDictionary))
							{
								continue;
							}
							PdfDictionary.PdfStream stream = pdfDictionary.Stream;
							if (stream == null || num6 <= 0 || num6 + stream.Value.LongLength <= CS_0024_003C_003E8__locals25.A.A)
							{
								continue;
							}
						}
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bb());
					}
					return pdfDocument2;
				}
				catch
				{
					pdfDocument2.Dispose();
					throw;
				}
			}
			finally
			{
				if (CS_0024_003C_003E8__locals25.A != null)
				{
					((IDisposable)CS_0024_003C_003E8__locals25.A).Dispose();
				}
			}
		}
		catch (Exception ex3) when (PdfSignatureInspector.A(ex3))
		{
			pdfDocument?.Dispose();
			throw new InvalidDataException(((ex == null) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d() : (A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BC(), ex) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ax())) + A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bc(), ex3));
		}
	}

	private global::A.D.B[] A()
	{
		MatchCollection matchCollection = Regex.Matches(Encoding.Latin1.GetString(this.bytes), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BD(), RegexOptions.CultureInvariant);
		if (matchCollection.Count != 0)
		{
			if (int.TryParse(matchCollection[matchCollection.Count - 1].Groups[1].Value, CultureInfo.InvariantCulture, out var A))
			{
				List<global::A.D.B> list = new List<global::A.D.B>();
				while (A > 0)
				{
					if (list.Count >= 256 || list.Any((global::A.D.B P_0) => P_0.Offset == A))
					{
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BE());
					}
					global::A.D.B b2 = global::A.D.A(this.bytes, A);
					list.Add(b2);
					int previous = b2.Previous;
					if (previous == 0 && b2.Hybrid > 0)
					{
						previous = global::A.D.A(this.bytes, b2.Hybrid).Previous;
					}
					if (previous >= A)
					{
						throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Be());
					}
					A = previous;
				}
				return list.ToArray();
			}
		}
		throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bd());
	}

	internal (bool Changed, IReadOnlyList<int> Pages, string? Detail, bool Unknown) C(int P_0)
	{
		SortedSet<int> sortedSet = new SortedSet<int>();
		bool flag = false;
		bool flag2 = false;
		string text = null;
		string text2 = null;
		string text3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BF();
		try
		{
			if (this.m_A == null)
			{
				this.m_A = (from Match match in Regex.Matches(Encoding.Latin1.GetString(this.bytes), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BD(), RegexOptions.CultureInvariant)
					select (!long.TryParse(match.Groups[1].Value, CultureInfo.InvariantCulture, out var result) || result <= 0 || result >= match.Index) ? (-1) : (match.Index + match.Length) into num3
					where num3 > 0
					select num3).ToArray();
			}
			int A = this.A(P_0);
			int[] array = this.m_A.Where((int num3) => num3 > A).ToArray();
			if (array.Length > 128)
			{
				return (Changed: false, Pages: Array.Empty<int>(), Detail: _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bf(), Unknown: true);
			}
			int[] array2 = array;
			foreach (int num2 in array2)
			{
				(int, int) key = (A, num2);
				if (!this.m_A.TryGetValue(key, out (bool, int[], string, bool) value))
				{
					int[] array3 = Array.Empty<int>();
					try
					{
						text3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BG();
						A a2 = B(A);
						text3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bg();
						A a3 = B(num2);
						text3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BH();
						array3 = global::A.c.A(a2, a3);
						text3 = ((array3.Length != 0) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BI() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bh());
						string text4 = ((array3.Length != 0) ? a2.A(a3, array3[0] - 1) : global::A.c.A(a2, a3, this.bytes, A, num2));
						value = (text4 != null, array3, text4, false);
					}
					catch (Exception ex) when (PdfSignatureInspector.A(ex))
					{
						value = (array3.Length != 0, array3, global::A.c.A(text3, ex), array3.Length == 0);
					}
					this.m_A[key] = value;
				}
				sortedSet.UnionWith(value.Item2);
				flag |= value.Item1;
				flag2 |= value.Item4;
				if (value.Item4)
				{
					if (text2 == null)
					{
						text2 = value.Item3;
					}
				}
				else if (value.Item1 && text == null)
				{
					text = value.Item3;
				}
				A = num2;
			}
			if (this.A(this.bytes.Length) != A)
			{
				flag2 = true;
				if (text2 == null)
				{
					text2 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bi();
				}
			}
			return (Changed: flag, Pages: Array.AsReadOnly(sortedSet.ToArray()), Detail: global::A.c.A(text, text2), Unknown: flag2);
		}
		catch (Exception ex2) when (PdfSignatureInspector.A(ex2))
		{
			return (Changed: flag, Pages: Array.AsReadOnly(sortedSet.ToArray()), Detail: global::A.c.A(text, text2 ?? global::A.c.A(text3, ex2)), Unknown: true);
		}
	}

	private static string? A(string? P_0, string? P_1)
	{
		if (P_0 != null)
		{
			if (P_1 != null)
			{
				return P_0 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BJ() + P_1;
			}
			return P_0;
		}
		return P_1;
	}

	internal static string A(string P_0, Exception P_1)
	{
		string text = P_1.Message.Replace('\r', ' ').Replace('\n', ' ');
		if (text.Length > 2048)
		{
			text = text.Substring(0, 2048);
		}
		text = Regex.Replace(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bj(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BK(), RegexOptions.CultureInvariant);
		text = Regex.Replace(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bk(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BL(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bl() + P_0 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aJ() + P_1.GetType().Name + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aJ() + text;
	}

	public void Dispose()
	{
		foreach (Lazy<A> value in this.m_A.Values)
		{
			if (value.IsValueCreated)
			{
				value.Value.Document.Dispose();
			}
		}
	}

	private static int[] A(A P_0, A P_1)
	{
		byte[][] A = P_0.PageHashes;
		byte[][] a2 = P_1.PageHashes;
		return (from num in Enumerable.Range(0, Math.Max(A.Length, a2.Length))
			where num >= A.Length || num >= a2.Length || !((ReadOnlySpan<byte>)A[num].AsSpan()).SequenceEqual((ReadOnlySpan<byte>)a2[num])
			select num + 1).ToArray();
	}

	private static List<a> A(PdfDocument P_0)
	{
		G g2 = default(G);
		g2.A = new List<a>();
		g2.A = new HashSet<PdfDictionary>();
		g2.A = new Dictionary<string, int>(StringComparer.Ordinal);
		A(P_0.Internals.Catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP())?.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap()), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), 0, ref g2);
		return g2.A;
	}

	private static string A(a P_0)
	{
		return P_0.Key;
	}

	private static bool A(PdfDictionary P_0)
	{
		PdfDictionary dictionary = P_0.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU());
		if (dictionary != null && PdfSignatureInspector.A(dictionary).Length == 4)
		{
			return dictionary.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM());
		}
		return false;
	}

	private static string? A(A P_0, A P_1, byte[] P_2, int P_3, int P_4)
	{
		PdfDocument document = P_0.Document;
		PdfDocument document2 = P_1.Document;
		if (document.PageCount != document2.PageCount)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bm());
			defaultInterpolatedStringHandler.AppendFormatted(document.PageCount);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BN());
			defaultInterpolatedStringHandler.AppendFormatted(document2.PageCount);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		b b2 = P_0.A();
		b b3 = P_1.A();
		PdfCatalog catalog = document.Internals.Catalog;
		PdfCatalog catalog2 = document2.Internals.Catalog;
		b2.A(catalog, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bn(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BO(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bo(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BP(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bp(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BQ(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bq());
		b3.A(catalog2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bn(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BO(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bo(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BP(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bp(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BQ(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bq());
		List<a> list = global::A.c.A(document);
		List<a> A = global::A.c.A(document2);
		HashSet<string> A2 = list.Select(global::A.c.A).ToHashSet<string>(StringComparer.Ordinal);
		a[] array = A.Where((a a4) => !A2.Contains(global::A.c.A(a4))).ToArray();
		HashSet<PdfDictionary> A3 = new HashSet<PdfDictionary>();
		B A4 = new B(document, document);
		if (A4.NoChanges)
		{
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BR();
		}
		a[] array2 = array;
		g CS_0024_003C_003E8__locals2;
		foreach (a A5 in array2)
		{
			if (A5.Type != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at())
			{
				return global::A.c.b.A(catalog2, A5.Dictionary) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Br();
			}
			string name = A5.Dictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS());
			if (name != null && name.Length > 0 && name != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bs())
			{
				return global::A.c.b.A(catalog2, A5.Dictionary) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BT();
			}
			if (A4.a(A5.Name))
			{
				return global::A.c.b.A(catalog2, A5.Dictionary) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bt();
			}
			string text = A5.Dictionary.Elements.Keys.FirstOrDefault((string text3) => (text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gl() || text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gM()) ? true : false);
			if (text != null)
			{
				return global::A.c.b.A(catalog2, A5.Dictionary) + text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BU();
			}
			if ((object)A.FirstOrDefault((a a4) => a4.Name == A5.Name && CS_0024_003C_003E8__locals2.a(a4.Dictionary)) == null)
			{
				a a2 = A.FirstOrDefault((a a4) => a4.Name == A5.Name && global::A.c.A(a4.Dictionary));
				return global::A.c.b.A(catalog2, A5.Dictionary) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bu() + CS_0024_003C_003E8__locals2.A(a2?.Dictionary ?? A5.Dictionary) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BV();
			}
			A3.Add(A5.Dictionary);
		}
		string[] source = (from a4 in list.Where(delegate(a a4)
			{
				h h2 = new h();
				h2.A = CS_0024_003C_003E8__locals2;
				h2.A = a4;
				bool flag3 = h2.A.Type == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at();
				if (flag3)
				{
					PdfItem pdfItem = PdfSignatureInspector.A(h2.A.Dictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU()]);
					bool flag4 = ((pdfItem == null || pdfItem is PdfNull) ? true : false);
					flag3 = flag4;
				}
				return flag3 && !A4.a(h2.A.Name) && A.Any(h2.A);
			})
			select a4.Name).ToArray();
		foreach (a A6 in list)
		{
			a a3 = A.FirstOrDefault((a a4) => global::A.c.A(a4) == global::A.c.A(A6));
			if ((object)a3 == null)
			{
				return global::A.c.b.A(catalog, A6.Dictionary) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bv();
			}
			bool flag = A6.Type == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at() && source.Any((string text3) => A6.Name == text3 || A6.Name.StartsWith(text3 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as(), StringComparison.Ordinal));
			bool flag2 = A6.Type != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at() && A4.A(A6.Name);
			if (A6.Type == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at() && !A4.a(A6.Name))
			{
				string[] keys = new string[12]
				{
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bw(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aL(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.S(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bx(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BY(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.By(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BZ(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bz(),
					_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak()
				};
				b2.A(A6.Dictionary, keys);
				b3.A(a3.Dictionary, keys);
			}
			if (flag || flag2)
			{
				b2.A(A6.Dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bw(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bA());
				b3.A(a3.Dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bw(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bA());
			}
		}
		foreach (a item2 in A)
		{
			PdfArray array3 = item2.Dictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK());
			if (array3 != null)
			{
				b3.A(array3, (PdfItem pdfItem) => !(PdfSignatureInspector.A(pdfItem) is PdfDictionary item) || !A3.Contains(item));
			}
		}
		PdfDictionary dictionary = catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP());
		PdfDictionary dictionary2 = catalog2.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP());
		if (dictionary == null && dictionary2 != null)
		{
			string text2 = dictionary2.Elements.Keys.FirstOrDefault(delegate(string text3)
			{
				bool flag3 = ((text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap() || text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc() || text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bx() || text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX() || text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bC()) ? true : false);
				return !flag3;
			});
			if (text2 != null)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ba() + global::A.c.b.A(text2) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bB();
			}
			if (A.Count != array.Length)
			{
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bb();
			}
			b3.A(catalog2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP());
		}
		else if (dictionary2 != null)
		{
			b3.A(dictionary2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bx(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bC());
			if (dictionary != null)
			{
				b2.A(dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bx(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BX(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bC());
			}
			PdfArray array4 = dictionary2.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap());
			if (array4 != null)
			{
				b3.A(array4, (PdfItem pdfItem) => !(PdfSignatureInspector.A(pdfItem) is PdfDictionary item) || !A3.Contains(item));
			}
			if (dictionary != null && (dictionary2.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc()) & -4) == 0 && (dictionary.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc()) & -4) == 0)
			{
				b2.A(dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc());
				b3.A(dictionary2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bc());
			}
		}
		for (int num2 = 0; num2 < document.PageCount; num2++)
		{
			b2.A(document.Pages[num2], _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bD(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bd());
			b3.A(document2.Pages[num2], _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bD(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bd());
			global::A.c.A(b2, document.Pages[num2], new HashSet<PdfDictionary>(), A4.Annotations);
			global::A.c.A(b3, document2.Pages[num2], A3, A4.Annotations);
		}
		if (catalog.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bE()) || catalog2.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bE()))
		{
			global::A.c.A(b2, document, list);
			global::A.c.A(b3, document2, A);
		}
		return b2.A(b3, catalog, catalog2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.be());
	}

	private static void A(b P_0, PdfDocument P_1, List<a> P_2)
	{
		i CS_0024_003C_003E8__locals19 = new i();
		CS_0024_003C_003E8__locals19.A = P_0;
		PdfCatalog catalog = P_1.Internals.Catalog;
		PdfDictionary dictionary = catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bE());
		if (dictionary == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals19.A = (from a2 in P_2
			where a2.Type == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at()
			select a2.Dictionary).ToHashSet();
		CS_0024_003C_003E8__locals19.a = A(CS_0024_003C_003E8__locals19.A.SelectMany((PdfDictionary pdfDictionary) => new PdfItem[2]
		{
			pdfDictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BW()],
			pdfDictionary.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.gm()]
		}));
		if (CS_0024_003C_003E8__locals19.a.Count == 0)
		{
			return;
		}
		IEnumerable<PdfItem> roots = P_1.Pages.Cast<PdfPage>().SelectMany((PdfPage pdfPage) => new PdfItem[2]
		{
			global::A.c.A.A(pdfPage, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ct()),
			pdfPage.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BM()]
		}.Concat(pdfPage.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())?.Elements.Where((PdfItem pdfItem) => !(PdfSignatureInspector.A(pdfItem) is PdfDictionary item) || !CS_0024_003C_003E8__locals19.A.Contains(item)) ?? Array.Empty<PdfItem>()));
		CS_0024_003C_003E8__locals19.a.ExceptWith(A(roots));
		if (CS_0024_003C_003E8__locals19.a.Count == 0)
		{
			return;
		}
		PdfArray array = dictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bF());
		if (array != null && array.Elements.All((PdfItem pdfItem) => PdfSignatureInspector.A(pdfItem) is PdfDictionary item && CS_0024_003C_003E8__locals19.a.Contains(item)) && dictionary.Elements.Keys.All((string text) => (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bF() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bf() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bG()) ? true : false))
		{
			CS_0024_003C_003E8__locals19.A.A(catalog, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bE());
			return;
		}
		CS_0024_003C_003E8__locals19.A(dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bF());
		PdfDictionary dictionary2 = dictionary.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bf());
		if (dictionary2 != null && CS_0024_003C_003E8__locals19.A(dictionary2))
		{
			CS_0024_003C_003E8__locals19.A.A(dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bf());
		}
		PdfArray array2 = dictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bG());
		if (array2 != null)
		{
			CS_0024_003C_003E8__locals19.A.A(array2, (PdfItem pdfItem) => !(PdfSignatureInspector.A(pdfItem) is PdfDictionary pdfDictionary) || !CS_0024_003C_003E8__locals19.A(pdfDictionary));
			if (CS_0024_003C_003E8__locals19.A.A(array2))
			{
				CS_0024_003C_003E8__locals19.A.A(dictionary, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bG());
			}
		}
		if (CS_0024_003C_003E8__locals19.A.A(dictionary))
		{
			CS_0024_003C_003E8__locals19.A.A(catalog, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bE());
		}
	}

	private static void A(b P_0, PdfPage P_1, HashSet<PdfDictionary> P_2, bool P_3)
	{
		PdfArray array = P_1.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s());
		if (array != null)
		{
			P_0.A(array, (PdfItem pdfItem) => !(PdfSignatureInspector.A(pdfItem) is PdfDictionary pdfDictionary) || (!P_2.Contains(pdfDictionary) && (!P_3 || pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Bs())));
			if (P_0.A(array))
			{
				P_0.A(P_1, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s());
			}
		}
	}

	[CompilerGenerated]
	internal static void A(PdfArray? array, string P_1, string P_2, int P_3, ref G P_4)
	{
		if (array == null)
		{
			return;
		}
		if (P_3 > 64)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aR());
		}
		foreach (PdfItem element in array.Elements)
		{
			if (!(PdfSignatureInspector.A(element) is PdfDictionary pdfDictionary) || !P_4.A.Add(pdfDictionary))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ar());
			}
			string text = pdfDictionary.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aS());
			string text2 = ((P_1.Length == 0) ? text : ((text.Length == 0) ? P_1 : (P_1 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as() + text)));
			string text3 = pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aT());
			if (text3.Length == 0)
			{
				text3 = P_2;
			}
			string text4 = text2.Length + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + text2 + text3 + pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.BS());
			P_4.A.TryGetValue(text4, out var value);
			P_4.A[text4] = value + 1;
			P_4.A.Add(new a(text2, text3, pdfDictionary, text4 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + value));
			A(pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK()), text2, text3, P_3 + 1, ref P_4);
		}
	}

	[CompilerGenerated]
	internal static HashSet<PdfDictionary> A(IEnumerable<PdfItem?> roots)
	{
		J j2 = default(J);
		j2.A = new HashSet<PdfObject>();
		j2.A = new HashSet<PdfDictionary>();
		foreach (PdfItem root in roots)
		{
			A(root, 0, ref j2);
		}
		return j2.A;
	}

	[CompilerGenerated]
	internal static void A(PdfItem? P_0, int P_1, ref J P_2)
	{
		P_0 = PdfSignatureInspector.A(P_0);
		if (P_1 > 128)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bH());
		}
		if (!(P_0 is PdfObject item) || !P_2.A.Add(item))
		{
			return;
		}
		if (P_0 is PdfArray pdfArray)
		{
			{
				foreach (PdfItem element in pdfArray.Elements)
				{
					A(element, P_1 + 1, ref P_2);
				}
				return;
			}
		}
		if (!(P_0 is PdfDictionary pdfDictionary))
		{
			return;
		}
		if (pdfDictionary.Elements.GetName(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bh()) == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bI())
		{
			P_2.A.Add(pdfDictionary);
			return;
		}
		foreach (string key in pdfDictionary.Elements.Keys)
		{
			if ((!(key == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bi()) && !(key == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak()) && !(key == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())) || 1 == 0)
			{
				A(pdfDictionary.Elements[key], P_1 + 1, ref P_2);
			}
		}
	}
}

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
using A;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace CBoard.Windows.Office.Signatures;

public sealed class PdfSignatureInspector
{
	internal sealed class A(string Name, PdfDictionary Field, PdfDictionary Signature, long Position) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly PdfDictionary m_A;

		[CompilerGenerated]
		private readonly PdfDictionary a;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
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

		public PdfDictionary Field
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

		public PdfDictionary Signature
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = pdfDictionary;
			}
		}

		public long Position
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public A(string Name, PdfDictionary Field, PdfDictionary Signature, long Position)
		{
			this.m_A = Name;
			this.m_A = Field;
			a = Signature;
			this.m_A = Position;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GF());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GG());
			P_0.Append(Field);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gg());
			P_0.Append(Signature);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GH());
			P_0.Append(Position.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<PdfDictionary>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PdfDictionary>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<PdfDictionary>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<PdfDictionary>.Default.Equals(a, other.a))
				{
					return EqualityComparer<long>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out PdfDictionary P_1, out PdfDictionary P_2, out long P_3)
		{
			P_0 = Name;
			P_1 = Field;
			P_2 = Signature;
			P_3 = Position;
		}
	}

	[CompilerGenerated]
	private static class a
	{
		public static Func<PdfItem, PdfItem> A;

		public static Func<double, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<(int End, SignatureInfo Info), int> A;

		public static Func<(int End, SignatureInfo Info), SignatureInfo> A;

		public static Func<SignatureInfo, int> A;

		public static Func<CryptographicAttributeObject, bool> A;

		public static Func<PdfItem, double> A;

		public static Func<X509ChainStatus, X509ChainStatusFlags> A;

		public static Func<X509ChainStatusFlags, bool> A;

		public static Func<X509ChainStatusFlags, bool> a;

		public static Func<X509ChainElement, SignatureCertificate> A;

		public static Func<CryptographicAttributeObject, bool> a;

		public static Func<CryptographicAttributeObject, bool> B;

		public static Func<PdfItem, int> A;

		internal int A((int End, SignatureInfo Info) entry)
		{
			return entry.End;
		}

		internal SignatureInfo a((int End, SignatureInfo Info) entry)
		{
			return entry.Info;
		}

		internal int A(SignatureInfo P_0)
		{
			return PdfSignatureInspector.A(P_0.Status);
		}

		internal bool A(CryptographicAttributeObject P_0)
		{
			return P_0.Oid.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gh();
		}

		internal double A(PdfItem P_0)
		{
			PdfItem pdfItem = PdfSignatureInspector.A(P_0);
			if (!(pdfItem is PdfInteger pdfInteger))
			{
				if (!(pdfItem is PdfLongInteger pdfLongInteger))
				{
					if (!(pdfItem is PdfReal { Value: var value }))
					{
						return double.NaN;
					}
					return value;
				}
				return pdfLongInteger.Value;
			}
			return pdfInteger.Value;
		}

		internal X509ChainStatusFlags A(X509ChainStatus P_0)
		{
			return P_0.Status;
		}

		internal bool A(X509ChainStatusFlags P_0)
		{
			return P_0 != X509ChainStatusFlags.NoError;
		}

		internal bool a(X509ChainStatusFlags P_0)
		{
			return (P_0 & ~(X509ChainStatusFlags.UntrustedRoot | X509ChainStatusFlags.PartialChain)) == 0;
		}

		internal SignatureCertificate A(X509ChainElement P_0)
		{
			return PdfSignatureInspector.A(P_0.Certificate);
		}

		internal bool a(CryptographicAttributeObject P_0)
		{
			return P_0.Oid.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GI();
		}

		internal bool B(CryptographicAttributeObject P_0)
		{
			return P_0.Oid.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gi();
		}

		internal int a(PdfItem P_0)
		{
			if (!int.TryParse(PdfSignatureInspector.A(P_0)?.ToString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
			{
				return -1;
			}
			return result;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct b
	{
		public Match A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct C
	{
		public HashSet<PdfDictionary> A;

		public List<A> A;
	}

	[CompilerGenerated]
	private sealed class c
	{
		public PdfSignatureInspector A;

		public byte[] A;

		public global::A.c A;

		public PdfiumDocument A;

		public List<A> A;

		public Dictionary<PdfObjectID, int> A;

		internal A? A(F P_0)
		{
			E e = new E
			{
				A = P_0
			};
			try
			{
				A a = this.A.FirstOrDefault(e.A);
				if ((object)a != null)
				{
					this.A.Remove(a);
				}
				return a;
			}
			catch (Exception ex) when (PdfSignatureInspector.A(ex))
			{
				return null;
			}
		}

		internal (int End, SignatureInfo Info) a(F P_0)
		{
			A field = A(P_0);
			(int, SignatureInfo) tuple = this.A.A(this.A, P_0, field, this.A);
			int item = tuple.Item1;
			SignatureInfo signatureInfo = tuple.Item2._003CClone_003E_0024();
			signatureInfo.Area = PdfSignatureInspector.A(this.A, field, this.A);
			return (End: item, Info: signatureInfo);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct D
	{
		public A A;
	}

	[CompilerGenerated]
	private sealed class d
	{
		public int[] A;

		internal bool A(F P_0)
		{
			return ((ReadOnlySpan<int>)P_0.ByteRange).SequenceEqual((ReadOnlySpan<int>)this.A);
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public F A;

		internal bool A(A P_0)
		{
			return ((ReadOnlySpan<int>)PdfSignatureInspector.A(P_0.Signature)).SequenceEqual((ReadOnlySpan<int>)this.A.ByteRange);
		}
	}

	private readonly Action<X509ChainPolicy>? m_A;

	[CompilerGenerated]
	private readonly long m_A = 67108864L;

	internal long InMemoryLimit
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = num;
		}
	}

	public PdfSignatureInspector()
	{
	}

	internal PdfSignatureInspector(Action<X509ChainPolicy> configureChain)
	{
		this.m_A = configureChain;
	}

	public SignatureReport Inspect(string path, string? password = null)
	{
		c CS_0024_003C_003E8__locals25 = new c();
		CS_0024_003C_003E8__locals25.A = this;
		CS_0024_003C_003E8__locals25.A = PdfiumDocument.Open(path, password);
		try
		{
			List<F> list = CS_0024_003C_003E8__locals25.A.b().ToList();
			if (new FileInfo(path).Length > InMemoryLimit)
			{
				if (list.Count != 0)
				{
					throw new OfficeException(OfficeErrorKind.Unsupported, path, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.q());
				}
				return new SignatureReport(Array.Empty<SignatureInfo>(), SignatureStatus.None);
			}
			CS_0024_003C_003E8__locals25.A = File.ReadAllBytes(path);
			CS_0024_003C_003E8__locals25.A = new global::A.c(CS_0024_003C_003E8__locals25.A, password);
			try
			{
				PdfDocument pdfDocument = null;
				try
				{
					pdfDocument = CS_0024_003C_003E8__locals25.A.a(CS_0024_003C_003E8__locals25.A.Length);
				}
				catch (Exception ex) when (PdfSignatureInspector.A(ex))
				{
				}
				CS_0024_003C_003E8__locals25.A = new List<A>();
				try
				{
					if (pdfDocument != null)
					{
						CS_0024_003C_003E8__locals25.A = PdfSignatureInspector.A(pdfDocument);
					}
				}
				catch (Exception ex2) when (PdfSignatureInspector.A(ex2))
				{
				}
				List<F> list2 = list.ToList();
				D d = default(D);
				foreach (A item2 in CS_0024_003C_003E8__locals25.A)
				{
					d.A = item2;
					int[] A = PdfSignatureInspector.A(d.A.Signature);
					int num = list2.FindIndex((F P_0) => ((ReadOnlySpan<int>)P_0.ByteRange).SequenceEqual((ReadOnlySpan<int>)A));
					if (num >= 0)
					{
						list2.RemoveAt(num);
						continue;
					}
					byte[] contents;
					try
					{
						contents = global::A.D.A(CS_0024_003C_003E8__locals25.A, A);
					}
					catch (Exception ex3) when (PdfSignatureInspector.A(ex3))
					{
						contents = Array.Empty<byte>();
					}
					list.Add(new F(A, contents, PdfSignatureInspector.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.R(), ref d), PdfSignatureInspector.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.r(), ref d), PdfSignatureInspector.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.S(), ref d)));
				}
				if (list.Count == 0)
				{
					return new SignatureReport(Array.Empty<SignatureInfo>(), SignatureStatus.None);
				}
				CS_0024_003C_003E8__locals25.A = new Dictionary<PdfObjectID, int>();
				try
				{
					if (pdfDocument != null)
					{
						for (int num2 = 0; num2 < pdfDocument.PageCount; num2++)
						{
							PdfReference reference = pdfDocument.Pages[num2].Reference;
							if (reference != null)
							{
								CS_0024_003C_003E8__locals25.A.TryAdd(reference.ObjectID, num2);
							}
							IEnumerable<PdfItem> enumerable = pdfDocument.Pages[num2].Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.s())?.Elements;
							foreach (PdfItem item3 in enumerable ?? Enumerable.Empty<PdfItem>())
							{
								if (item3 is PdfReference pdfReference)
								{
									CS_0024_003C_003E8__locals25.A.TryAdd(pdfReference.ObjectID, num2);
								}
							}
						}
					}
				}
				catch (Exception ex4) when (PdfSignatureInspector.A(ex4))
				{
				}
				SignatureInfo[] array = (from entry in list.Select(delegate(F P_0)
					{
						A field = CS_0024_003C_003E8__locals25.A(P_0);
						(int, SignatureInfo) tuple = CS_0024_003C_003E8__locals25.A.A(CS_0024_003C_003E8__locals25.A, P_0, field, CS_0024_003C_003E8__locals25.A);
						int item = tuple.Item1;
						SignatureInfo signatureInfo = tuple.Item2._003CClone_003E_0024();
						signatureInfo.Area = PdfSignatureInspector.A(CS_0024_003C_003E8__locals25.A, field, CS_0024_003C_003E8__locals25.A);
						return (End: item, Info: signatureInfo);
					})
					orderby entry.End
					select entry.Info).ToArray();
				return new SignatureReport(Array.AsReadOnly(array), array.MaxBy((SignatureInfo P_0) => PdfSignatureInspector.A(P_0.Status)).Status);
			}
			finally
			{
				if (CS_0024_003C_003E8__locals25.A != null)
				{
					((IDisposable)CS_0024_003C_003E8__locals25.A).Dispose();
				}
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

	private (int End, SignatureInfo Info) A(byte[] P_0, F P_1, A? field, global::A.c P_3)
	{
		SignatureInfo signatureInfo = new SignatureInfo
		{
			FieldName = (field?.Name ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d()),
			SubFilter = P_1.SubFilter,
			Reason = P_1.Reason,
			SigningTime = a(P_1.Time)
		};
		int num = int.MaxValue;
		InvalidReason value = InvalidReason.ByteRange;
		string text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.T();
		try
		{
			SignatureInfo signatureInfo2 = signatureInfo._003CClone_003E_0024();
			signatureInfo2.Location = field?.Signature.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.t()) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
			signatureInfo2.ContactInfo = field?.Signature.Elements.GetString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.U()) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
			signatureInfo = signatureInfo2;
			num = global::A.D.A(P_0, field?.Position ?? (-1), P_1.ByteRange, P_1.Contents);
			if (!A(P_0, num))
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.u());
			}
			SignatureInfo signatureInfo3 = signatureInfo._003CClone_003E_0024();
			signatureInfo3.CoversWholeRevision = true;
			signatureInfo = signatureInfo3;
			value = InvalidReason.Unsupported;
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.V();
			string subFilter = P_1.SubFilter;
			if ((!(subFilter == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.v()) && !(subFilter == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.W()) && !(subFilter == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.w())) || 1 == 0)
			{
				throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.X());
			}
			value = InvalidReason.Cms;
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.x();
			ReadOnlyMemory<byte> encoded = new AsnReader(P_1.Contents, AsnEncodingRules.BER).ReadEncodedValue();
			if (((ReadOnlySpan<byte>)P_1.Contents.AsSpan(encoded.Length)).ContainsAnyExcept((byte)0))
			{
				throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Y());
			}
			SignedCms signedCms = new SignedCms();
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.y();
			signedCms.Decode(encoded.Span);
			if (signedCms.SignerInfos.Count != 1)
			{
				throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Z());
			}
			SignerInfo signerInfo = signedCms.SignerInfos[0];
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.z();
			X509Certificate2 x509Certificate = signerInfo.Certificate ?? throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aA());
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aa();
			SignatureInfo signatureInfo4 = signatureInfo._003CClone_003E_0024();
			signatureInfo4.SignerName = A(x509Certificate.SubjectName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aB());
			signatureInfo4.Organization = A(x509Certificate.SubjectName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ab());
			signatureInfo4.Issuer = A(x509Certificate.IssuerName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aB());
			signatureInfo4.LeafCertificate = x509Certificate.RawData;
			signatureInfo4.Certificates = Array.AsReadOnly(new SignatureCertificate[1] { A(x509Certificate) });
			signatureInfo = signatureInfo4;
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aC();
			SignatureInfo signatureInfo5 = signatureInfo._003CClone_003E_0024();
			signatureInfo5.SigningTime = a(signerInfo) ?? signatureInfo.SigningTime;
			signatureInfo = signatureInfo5;
			HashAlgorithmName hashAlgorithmName = A(signerInfo.DigestAlgorithm.Value);
			if (hashAlgorithmName == default(HashAlgorithmName))
			{
				int item = num;
				SignatureInfo signatureInfo6 = signatureInfo._003CClone_003E_0024();
				signatureInfo6.InvalidReason = InvalidReason.Unsupported;
				signatureInfo6.InvalidDetail = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ac();
				return (End: item, Info: signatureInfo6);
			}
			SignatureInfo signatureInfo7 = signatureInfo._003CClone_003E_0024();
			signatureInfo7.DigestAlgorithm = hashAlgorithmName.Name;
			signatureInfo = signatureInfo7;
			int[] byteRange = P_1.ByteRange;
			value = InvalidReason.Digest;
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aD();
			using IncrementalHash incrementalHash = IncrementalHash.CreateHash((P_1.SubFilter == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.w()) ? HashAlgorithmName.SHA1 : hashAlgorithmName);
			incrementalHash.AppendData(P_0, 0, byteRange[1]);
			incrementalHash.AppendData(P_0, byteRange[2], byteRange[3]);
			byte[] hashAndReset = incrementalHash.GetHashAndReset();
			SignedCms signedCms2;
			if (P_1.SubFilter == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.w())
			{
				text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ad();
				if (!CryptographicOperations.FixedTimeEquals(signedCms.ContentInfo.Content, hashAndReset))
				{
					throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aE());
				}
				signedCms2 = signedCms;
			}
			else
			{
				text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ae();
				if (signedCms.ContentInfo.Content.Length != 0)
				{
					throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aF());
				}
				CryptographicAttributeObject[] array = (from CryptographicAttributeObject cryptographicAttributeObject in signerInfo.SignedAttributes
					where cryptographicAttributeObject.Oid.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gh()
					select cryptographicAttributeObject).ToArray();
				if (signerInfo.SignedAttributes.Count > 0)
				{
					if (array.Length != 1 || array[0].Values.Count != 1)
					{
						throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.af());
					}
					AsnReader asnReader = new AsnReader(array[0].Values[0].RawData, AsnEncodingRules.BER);
					byte[] array2 = asnReader.ReadOctetString();
					asnReader.ThrowIfNotEmpty();
					if (!CryptographicOperations.FixedTimeEquals(array2, hashAndReset))
					{
						throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aE());
					}
				}
				byte[] array3 = new byte[checked(byteRange[1] + byteRange[3])];
				P_0.AsSpan(0, byteRange[1]).CopyTo(array3);
				P_0.AsSpan(byteRange[2], byteRange[3]).CopyTo(array3.AsSpan(byteRange[1]));
				signedCms2 = new SignedCms(new ContentInfo(array3), detached: true);
				value = InvalidReason.Cms;
				text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aG();
				signedCms2.Decode(encoded.Span);
			}
			value = InvalidReason.Cms;
			global::A.C.A(signedCms2, encoded, hashAlgorithmName, ref text);
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ag();
			try
			{
				Rfc3161TimestampToken rfc3161TimestampToken = A(signerInfo);
				if (rfc3161TimestampToken != null)
				{
					SignedCms signedCms3 = rfc3161TimestampToken.AsSignedCms();
					if (A(signedCms3.SignerInfos[0].Certificate, signedCms3.Certificates, rfc3161TimestampToken.TokenInfo.Timestamp).Status != SignatureStatus.Valid)
					{
						throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aH());
					}
					SignatureInfo signatureInfo8 = signatureInfo._003CClone_003E_0024();
					signatureInfo8.SigningTime = rfc3161TimestampToken.TokenInfo.Timestamp;
					signatureInfo8.TimeSource = TimeSource.Timestamp;
					signatureInfo = signatureInfo8;
				}
			}
			catch (Exception ex) when (A(ex))
			{
				SignatureInfo signatureInfo9 = signatureInfo._003CClone_003E_0024();
				signatureInfo9.TimestampProblem = true;
				signatureInfo9.TimeSource = TimeSource.Claimed;
				signatureInfo9.SigningTime = a(P_1.Time) ?? signatureInfo.SigningTime;
				signatureInfo = signatureInfo9;
			}
			DateTimeOffset dateTimeOffset = signatureInfo.SigningTime ?? DateTimeOffset.UtcNow;
			text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ah();
			(SignatureStatus, IReadOnlyList<SignatureCertificate>, IReadOnlyList<X509ChainStatusFlags>) tuple = A(x509Certificate, signedCms2.Certificates, dateTimeOffset);
			SignatureInfo signatureInfo10 = signatureInfo._003CClone_003E_0024();
			signatureInfo10.Certificates = tuple.Item2;
			signatureInfo10.ChainStatus = tuple.Item3;
			signatureInfo = signatureInfo10;
			SignatureStatus signatureStatus = tuple.Item1;
			string invalidDetail = ((signatureStatus == SignatureStatus.Invalid) ? (_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aI() + string.Join(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ai(), tuple.Item3)) : null);
			(bool, IReadOnlyList<int>, string, bool) tuple2 = P_3.C(num);
			if (signatureStatus != SignatureStatus.Invalid && tuple2.Item1)
			{
				signatureStatus = SignatureStatus.ChangedAfterSigning;
			}
			int item2 = num;
			SignatureInfo signatureInfo11 = signatureInfo._003CClone_003E_0024();
			signatureInfo11.Status = signatureStatus;
			signatureInfo11.ChangedPages = tuple2.Item2;
			signatureInfo11.LaterChangesUnknown = tuple2.Item4;
			signatureInfo11.ChangeDetail = ((signatureStatus == SignatureStatus.ChangedAfterSigning || tuple2.Item4) ? tuple2.Item3 : null);
			signatureInfo11.InvalidDetail = invalidDetail;
			return (End: item2, Info: signatureInfo11);
		}
		catch (Exception ex2) when (A(ex2))
		{
			int item3 = num;
			SignatureInfo signatureInfo4 = signatureInfo._003CClone_003E_0024();
			signatureInfo4.Status = SignatureStatus.Invalid;
			signatureInfo4.InvalidReason = value;
			signatureInfo4.InvalidDetail = text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aJ() + ex2.GetType().Name + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aJ() + ex2.Message;
			return (End: item3, Info: signatureInfo4);
		}
	}

	private static SignatureArea? A(PdfiumDocument P_0, A? field, Dictionary<PdfObjectID, int> P_2)
	{
		if ((object)field == null)
		{
			return null;
		}
		try
		{
			IEnumerable<PdfDictionary> enumerable2;
			if (!field.Field.Elements.ContainsKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj()))
			{
				IEnumerable<PdfItem> enumerable = field.Field.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK())?.Elements;
				enumerable2 = (enumerable ?? Enumerable.Empty<PdfItem>()).Select(A).OfType<PdfDictionary>();
			}
			else
			{
				IEnumerable<PdfDictionary> enumerable3 = new b<PdfDictionary>(field.Field);
				enumerable2 = enumerable3;
			}
			foreach (PdfDictionary item in enumerable2)
			{
				int num = -1;
				PdfReference reference = item.Reference;
				int value2;
				if (reference != null && P_2.TryGetValue(reference.ObjectID, out var value))
				{
					num = value;
				}
				else if (item.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ak()] is PdfReference pdfReference && P_2.TryGetValue(pdfReference.ObjectID, out value2))
				{
					num = value2;
				}
				if (num < 0 || (item.Elements.GetInteger(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aL()) & 0x22) != 0 || !(A(item.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aj()]) is PdfArray pdfArray))
				{
					continue;
				}
				PdfArray.ArrayElements elements = pdfArray.Elements;
				if (elements == null || elements.Count != 4)
				{
					continue;
				}
				double[] array = pdfArray.Elements.Select(delegate(PdfItem pdfItem2)
				{
					PdfItem pdfItem = A(pdfItem2);
					if (pdfItem is PdfInteger pdfInteger)
					{
						return pdfInteger.Value;
					}
					if (pdfItem is PdfLongInteger pdfLongInteger)
					{
						return pdfLongInteger.Value;
					}
					return (!(pdfItem is PdfReal { Value: var value3 })) ? double.NaN : value3;
				}).ToArray();
				if (!array.All(double.IsFinite))
				{
					continue;
				}
				PdfTextRect? pdfTextRect = P_0.A(num, Math.Min(array[0], array[2]), Math.Min(array[1], array[3]), Math.Max(array[0], array[2]), Math.Max(array[1], array[3]));
				if (pdfTextRect.HasValue)
				{
					PdfTextRect valueOrDefault = pdfTextRect.GetValueOrDefault();
					if (valueOrDefault.Width >= 1.0 && valueOrDefault.Height >= 1.0)
					{
						return new SignatureArea(num, valueOrDefault);
					}
				}
			}
		}
		catch (Exception ex) when (A(ex))
		{
		}
		return null;
	}

	private (SignatureStatus Status, IReadOnlyList<SignatureCertificate> Certificates, IReadOnlyList<X509ChainStatusFlags> Flags) A(X509Certificate2 P_0, X509Certificate2Collection P_1, DateTimeOffset P_2)
	{
		using X509Chain x509Chain = new X509Chain();
		this.m_A?.Invoke(x509Chain.ChainPolicy);
		x509Chain.ChainPolicy.ExtraStore.AddRange(P_1);
		x509Chain.ChainPolicy.VerificationTime = P_2.UtcDateTime;
		x509Chain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;
		x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
		x509Chain.ChainPolicy.DisableCertificateDownloads = true;
		x509Chain.ChainPolicy.UrlRetrievalTimeout = TimeSpan.Zero;
		bool num = x509Chain.Build(P_0);
		X509ChainStatusFlags[] array = (from x509ChainStatus in x509Chain.ChainStatus
			select x509ChainStatus.Status into x509ChainStatusFlags
			where x509ChainStatusFlags != X509ChainStatusFlags.NoError
			select x509ChainStatusFlags).ToArray();
		return (Status: (!num) ? ((array.Length != 0 && array.All((X509ChainStatusFlags x509ChainStatusFlags) => (x509ChainStatusFlags & ~(X509ChainStatusFlags.UntrustedRoot | X509ChainStatusFlags.PartialChain)) == 0)) ? SignatureStatus.NotTrusted : SignatureStatus.Invalid) : SignatureStatus.Valid, Certificates: Array.AsReadOnly((from X509ChainElement x509ChainElement in x509Chain.ChainElements
			select A(x509ChainElement.Certificate)).ToArray()), Flags: Array.AsReadOnly(array));
	}

	private static SignatureCertificate A(X509Certificate2 P_0)
	{
		return new SignatureCertificate(P_0.Subject, P_0.Issuer, P_0.NotBefore.ToUniversalTime(), P_0.NotAfter.ToUniversalTime(), P_0.SerialNumber, P_0.Thumbprint);
	}

	private static Rfc3161TimestampToken? A(SignerInfo P_0)
	{
		CryptographicAttributeObject[] array = (from CryptographicAttributeObject cryptographicAttributeObject in P_0.UnsignedAttributes
			where cryptographicAttributeObject.Oid.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GI()
			select cryptographicAttributeObject).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (array.Length != 1 || array[0].Values.Count != 1 || !Rfc3161TimestampToken.TryDecode(array[0].Values[0].RawData, out Rfc3161TimestampToken token, out int bytesConsumed) || bytesConsumed != array[0].Values[0].RawData.Length || !token.VerifySignatureForSignerInfo(P_0, out X509Certificate2 _))
		{
			throw new CryptographicException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.al());
		}
		return token;
	}

	private static DateTimeOffset? a(SignerInfo P_0)
	{
		CryptographicAttributeObject[] array = (from CryptographicAttributeObject cryptographicAttributeObject in P_0.SignedAttributes
			where cryptographicAttributeObject.Oid.Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Gi()
			select cryptographicAttributeObject).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (array.Length != 1 || array[0].Values.Count != 1)
		{
			throw new CryptographicException();
		}
		return new Pkcs9SigningTime(array[0].Values[0].RawData).SigningTime.ToUniversalTime();
	}

	internal static HashAlgorithmName A(string? P_0)
	{
		if (!(P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aM()))
		{
			if (!(P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.am()))
			{
				if (!(P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aN()))
				{
					if (P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.an())
					{
						return HashAlgorithmName.SHA512;
					}
					return default(HashAlgorithmName);
				}
				return HashAlgorithmName.SHA384;
			}
			return HashAlgorithmName.SHA256;
		}
		return HashAlgorithmName.SHA1;
	}

	private static string A(X500DistinguishedName P_0, string P_1)
	{
		AsnReader asnReader = new AsnReader(P_0.RawData, AsnEncodingRules.BER).ReadSequence();
		while (asnReader.HasData)
		{
			AsnReader asnReader2 = asnReader.ReadSetOf(skipSortOrderValidation: true);
			while (asnReader2.HasData)
			{
				AsnReader asnReader3 = asnReader2.ReadSequence();
				if (asnReader3.ReadObjectIdentifier() == P_1)
				{
					return asnReader3.ReadCharacterString((UniversalTagNumber)asnReader3.PeekTag().TagValue);
				}
			}
		}
		return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
	}

	private static DateTimeOffset? a(string P_0)
	{
		b b = default(b);
		b.A = Regex.Match(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aO(), RegexOptions.CultureInvariant);
		if (!b.A.Success)
		{
			return null;
		}
		try
		{
			TimeSpan timeSpan = new TimeSpan(A(8, 0, ref b), A(9, 0, ref b), 0);
			if (b.A.Groups[7].Value == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ao())
			{
				timeSpan = -timeSpan;
			}
			return new DateTimeOffset(A(1, 0, ref b), A(2, 1, ref b), A(3, 1, ref b), A(4, 0, ref b), A(5, 0, ref b), A(6, 0, ref b), timeSpan);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static List<A> A(PdfDocument P_0)
	{
		C c = default(C);
		c.A = new List<A>();
		c.A = new HashSet<PdfDictionary>();
		A(P_0.Internals.Catalog.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aP())?.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ap()), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), 0, ref c);
		return c.A;
	}

	internal static PdfItem? A(PdfItem? P_0)
	{
		if (!(P_0 is PdfReference pdfReference))
		{
			return P_0;
		}
		return pdfReference.Value;
	}

	internal static int[] A(PdfDictionary P_0)
	{
		int result;
		return (A(P_0.Elements[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aQ()]) as PdfArray)?.Elements.Select((PdfItem pdfItem) => (!int.TryParse(A(pdfItem)?.ToString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out result)) ? (-1) : result).ToArray() ?? Array.Empty<int>();
	}

	internal static PdfDocument A(byte[] P_0, int P_1, string? password)
	{
		using MemoryStream stream = new MemoryStream(P_0, 0, P_1, writable: false);
		return PdfReader.Open(stream, password, PdfDocumentOpenMode.Import);
	}

	internal static bool A(byte[] P_0, int P_1)
	{
		if (P_1 <= 0 || P_1 > P_0.Length)
		{
			return false;
		}
		while (P_1 > 0 && global::A.D.A(P_0[P_1 - 1]))
		{
			P_1--;
		}
		return Regex.IsMatch(Encoding.Latin1.GetString(P_0, Math.Max(0, P_1 - 80), Math.Min(80, P_1)), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aq(), RegexOptions.CultureInvariant);
	}

	internal static bool A(Exception P_0)
	{
		if ((P_0 is OutOfMemoryException || P_0 is IOException || P_0 is UnauthorizedAccessException || P_0 is OperationCanceledException) ? true : false)
		{
			return P_0 is InvalidDataException;
		}
		return true;
	}

	private static int A(SignatureStatus P_0)
	{
		return P_0 switch
		{
			SignatureStatus.Invalid => 4, 
			SignatureStatus.ChangedAfterSigning => 3, 
			SignatureStatus.NotTrusted => 2, 
			SignatureStatus.Valid => 1, 
			_ => 0, 
		};
	}

	[CompilerGenerated]
	internal static string A(string P_0, ref D P_1)
	{
		PdfItem pdfItem = A(P_1.A.Signature.Elements[P_0]);
		if (!(pdfItem is PdfString pdfString))
		{
			if (!(pdfItem is PdfStringObject pdfStringObject))
			{
				if (pdfItem is PdfName pdfName)
				{
					return pdfName.Value.TrimStart('/');
				}
				return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
			}
			return pdfStringObject.Value;
		}
		return pdfString.Value;
	}

	[CompilerGenerated]
	internal static int A(int P_0, int P_1 = 0, ref b P_2)
	{
		if (!P_2.A.Groups[P_0].Success)
		{
			return P_1;
		}
		return int.Parse(P_2.A.Groups[P_0].Value, CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	internal static void A(PdfArray? array, string P_1, string P_2, int P_3, ref C P_4)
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
			if (!(A(element) is PdfDictionary pdfDictionary) || !P_4.A.Add(pdfDictionary))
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
			if (text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.at())
			{
				PdfDictionary dictionary = pdfDictionary.Elements.GetDictionary(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aU());
				if (dictionary != null)
				{
					P_4.A.Add(new A(text2, pdfDictionary, dictionary, dictionary.Reference?.Position ?? pdfDictionary.Reference?.Position ?? (-1)));
				}
			}
			A(pdfDictionary.Elements.GetArray(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aK()), text2, text3, P_3 + 1, ref P_4);
		}
	}
}

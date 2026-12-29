using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CBoard.Windows.Office.Word;

public static class WordMerger
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<string, string> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<SectionProperties, IEnumerable<HeaderReference>> A;

		public static Func<SectionProperties, IEnumerable<FooterReference>> A;

		public static Func<Style, bool> A;

		public static Func<Style, bool> a;

		public static Func<Style, string> A;

		public static Func<Style, bool> B;

		public static Func<Style, bool> b;

		public static Func<Paragraph, bool> A;

		public static Func<OpenXmlElement, bool> A;

		public static Func<SectionProperties, bool> A;

		internal IEnumerable<HeaderReference> A(SectionProperties P_0)
		{
			return P_0.Elements<HeaderReference>();
		}

		internal IEnumerable<FooterReference> a(SectionProperties P_0)
		{
			return P_0.Elements<FooterReference>();
		}

		internal bool A(Style P_0)
		{
			if (P_0.Type?.Value == StyleValues.Paragraph)
			{
				return P_0.Default?.Value ?? false;
			}
			return false;
		}

		internal bool a(Style P_0)
		{
			return (object)P_0.StyleId != null;
		}

		internal string B(Style P_0)
		{
			return P_0.StyleId.Value;
		}

		internal bool b(Style P_0)
		{
			if (P_0.Type?.Value == StyleValues.Paragraph)
			{
				return P_0.Default?.Value ?? false;
			}
			return false;
		}

		internal bool C(Style P_0)
		{
			if (P_0.Type?.Value == StyleValues.Table)
			{
				return P_0.Default?.Value ?? false;
			}
			return false;
		}

		internal bool A(Paragraph P_0)
		{
			return P_0.ParagraphProperties?.ParagraphStyleId == null;
		}

		internal bool A(OpenXmlElement P_0)
		{
			if (P_0 is ParagraphStyleId || P_0 is RunStyle || P_0 is TableStyle || P_0 is BasedOn || P_0 is NextParagraphStyle || P_0 is LinkedStyle || P_0 is StyleLink || P_0 is NumberingStyleLink)
			{
				return true;
			}
			return false;
		}

		internal bool B(SectionProperties P_0)
		{
			OpenXmlElement parent = P_0.Parent;
			if (parent is Body || parent is ParagraphProperties)
			{
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public CancellationToken A;

		public EngineLocator A;

		public string[] A;

		public Action<double> A;

		public string A;

		public WordMergeMode A;

		public Action<double> a;

		public Action<double> B;

		internal async Task<string>? A()
		{
			this.A.ThrowIfCancellationRequested();
			using EngineLocator engineLocator = ((this.A == null) ? new EngineLocator() : null);
			IConversionEngine conversionEngine = (this.A ?? engineLocator).Best(OfficeFamily.Word);
			string text = OfficeTemp.Create();
			bool flag = false;
			try
			{
				string[] array = new string[this.A.Length];
				this.A?.Invoke(0.0);
				for (int i = 0; i < this.A.Length; i++)
				{
					this.A.ThrowIfCancellationRequested();
					int num = i;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
					defaultInterpolatedStringHandler.AppendFormatted(i);
					defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I());
					array[num] = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
					try
					{
						string text2 = Path.GetExtension(this.A[i]).ToLowerInvariant();
						string text3 = text2;
						if ((!(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I()) && !(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fO()) && !(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fP()) && !(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fp())) || 1 == 0)
						{
							throw new OfficeException(OfficeErrorKind.Unsupported, this.A[i]);
						}
						if (text2 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I() && conversionEngine == null)
						{
							throw new OfficeException(OfficeErrorKind.EngineMissing, this.A[i]);
						}
						string text4 = ((text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I()) ? array[i] : Path.Combine(text, $"{i}{text2}"));
						using (FileStream fileStream = new FileStream(this.A[i], FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I())
							{
								L.A(this.A[i], OfficeFamily.Word);
							}
							using FileStream destination = new FileStream(text4, FileMode.CreateNew, FileAccess.Write, FileShare.None);
							await fileStream.CopyToAsync(destination, this.A).ConfigureAwait(continueOnCapturedContext: false);
						}
						if (text2 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I())
						{
							await conversionEngine.ToOoxmlAsync(text4, array[i], this.A).ConfigureAwait(continueOnCapturedContext: false);
						}
						using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(array[i], isEditable: false);
						if (wordprocessingDocument.MainDocumentPart?.Document?.Body == null)
						{
							throw new InvalidDataException();
						}
					}
					catch (Exception ex)
					{
						throw WordMerger.A(ex, this.A[i]);
					}
					try
					{
						WordMerger.A(array[i], i);
					}
					catch (Exception ex2)
					{
						throw WordMerger.A(ex2, this.A[i]);
					}
					this.A?.Invoke(0.3 * (double)(i + 1) / (double)this.A.Length);
				}
				this.A.ThrowIfCancellationRequested();
				if (conversionEngine is MsOfficeEngine msOfficeEngine)
				{
					await msOfficeEngine.A(this.A, array, this.A, this.A, delegate(double P_0)
					{
						this.A?.Invoke(0.3 + 0.7 * P_0);
					}, this.A).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					WordMerger.A(array, this.A, this.A, (Action<double>)delegate(double P_0)
					{
						this.A?.Invoke(0.3 + 0.7 * P_0);
					}, this.A);
				}
				flag = true;
				return this.A;
			}
			finally
			{
				try
				{
					OfficeTemp.Delete(text);
				}
				catch
				{
					if (flag)
					{
						File.Delete(this.A);
					}
					throw;
				}
			}
		}

		internal void A(double P_0)
		{
			this.A?.Invoke(0.3 + 0.7 * P_0);
		}

		internal void a(double P_0)
		{
			this.A?.Invoke(0.3 + 0.7 * P_0);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public SectionProperties A;

		internal bool A(SectionProperties P_0)
		{
			return P_0 != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public HeaderFooterValues A;

		internal bool A(HeaderReference P_0)
		{
			EnumValue<HeaderFooterValues>? type = P_0.Type;
			if (type == null)
			{
				return false;
			}
			return type.Value == this.A;
		}

		internal bool A(FooterReference P_0)
		{
			EnumValue<HeaderFooterValues>? type = P_0.Type;
			if (type == null)
			{
				return false;
			}
			return type.Value == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal bool A(Style P_0)
		{
			return P_0.StyleId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public string A;

		internal string A(Style P_0)
		{
			return this.A + P_0.StyleId.Value;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public OpenXmlElement A;

		internal bool A(OpenXmlElement P_0)
		{
			if (P_0.LocalName == this.A.LocalName)
			{
				return P_0.NamespaceUri == this.A.NamespaceUri;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public HashSet<OpenXmlPart> A;

		internal IEnumerable<OpenXmlPartRootElement> A(OpenXmlPartContainer P_0)
		{
			if (P_0 is OpenXmlPart openXmlPart)
			{
				OpenXmlPartRootElement rootElement = openXmlPart.RootElement;
				if (rootElement != null)
				{
					yield return rootElement;
				}
			}
			foreach (IdPartPair part in P_0.Parts)
			{
				if (!this.A.Add(part.OpenXmlPart))
				{
					continue;
				}
				foreach (OpenXmlPartRootElement item in A(part.OpenXmlPart))
				{
					yield return item;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public Style A;

		internal bool A(Style P_0)
		{
			return P_0.StyleId == this.A.StyleId;
		}
	}

	public static Task<string> MergeAsync(IReadOnlyList<string> inputs, string? output = null, WordMergeMode mode = WordMergeMode.NewSection, Action<double>? progress = null, CancellationToken ct = default(CancellationToken), EngineLocator? engines = null)
	{
		ArgumentNullException.ThrowIfNull(inputs, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.g());
		if (inputs.Count == 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		if (!Enum.IsDefined(mode))
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.H());
		}
		string[] A = inputs.Select(Path.GetFullPath).ToArray();
		output = Path.GetFullPath(output ?? OutputPath.Next(Path.GetDirectoryName(A[0]), Path.GetFileNameWithoutExtension(A[0]) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.h(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I()));
		if (((ReadOnlySpan<string>)A).Contains(output, (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase) || !output.EndsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I(), StringComparison.OrdinalIgnoreCase))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, output);
		}
		string A2 = output;
		return Task.Run(async delegate
		{
			ct.ThrowIfCancellationRequested();
			using EngineLocator engineLocator = ((engines == null) ? new EngineLocator() : null);
			IConversionEngine conversionEngine = (engines ?? engineLocator).Best(OfficeFamily.Word);
			string text = OfficeTemp.Create();
			bool flag = false;
			try
			{
				string[] array = new string[A.Length];
				progress?.Invoke(0.0);
				for (int i = 0; i < A.Length; i++)
				{
					ct.ThrowIfCancellationRequested();
					int num = i;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
					defaultInterpolatedStringHandler.AppendFormatted(i);
					defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I());
					array[num] = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
					try
					{
						string text2 = Path.GetExtension(A[i]).ToLowerInvariant();
						string text3 = text2;
						if ((!(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I()) && !(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fO()) && !(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fP()) && !(text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fp())) || 1 == 0)
						{
							throw new OfficeException(OfficeErrorKind.Unsupported, A[i]);
						}
						if (text2 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I() && conversionEngine == null)
						{
							throw new OfficeException(OfficeErrorKind.EngineMissing, A[i]);
						}
						string text4 = ((text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I()) ? array[i] : Path.Combine(text, $"{i}{text2}"));
						using (FileStream fileStream = new FileStream(A[i], FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							if (text2 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I())
							{
								L.A(A[i], OfficeFamily.Word);
							}
							using FileStream destination = new FileStream(text4, FileMode.CreateNew, FileAccess.Write, FileShare.None);
							await fileStream.CopyToAsync(destination, ct).ConfigureAwait(continueOnCapturedContext: false);
						}
						if (text2 != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I())
						{
							await conversionEngine.ToOoxmlAsync(text4, array[i], ct).ConfigureAwait(continueOnCapturedContext: false);
						}
						using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(array[i], isEditable: false);
						if (wordprocessingDocument.MainDocumentPart?.Document?.Body == null)
						{
							throw new InvalidDataException();
						}
					}
					catch (Exception ex)
					{
						throw WordMerger.A(ex, A[i]);
					}
					try
					{
						WordMerger.A(array[i], i);
					}
					catch (Exception ex2)
					{
						throw WordMerger.A(ex2, A[i]);
					}
					progress?.Invoke(0.3 * (double)(i + 1) / (double)A.Length);
				}
				ct.ThrowIfCancellationRequested();
				if (conversionEngine is MsOfficeEngine msOfficeEngine)
				{
					await msOfficeEngine.A(A, array, A2, mode, delegate(double P_0)
					{
						progress?.Invoke(0.3 + 0.7 * P_0);
					}, ct).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					WordMerger.A(array, A2, mode, delegate(double P_0)
					{
						progress?.Invoke(0.3 + 0.7 * P_0);
					}, ct);
				}
				flag = true;
				return A2;
			}
			finally
			{
				try
				{
					OfficeTemp.Delete(text);
				}
				catch
				{
					if (flag)
					{
						File.Delete(A2);
					}
					throw;
				}
			}
		}, ct);
	}

	private static Exception A(Exception P_0, string P_1)
	{
		if (P_0 is OperationCanceledException)
		{
			return P_0;
		}
		bool flag = ((P_0 is EndOfStreamException || P_0 is XmlException || P_0 is OpenXmlPackageException || P_0 is FileFormatException || P_0 is COMException || P_0 is ArgumentException || P_0 is KeyNotFoundException) ? true : false);
		return new OfficeException(flag ? OfficeErrorKind.Damaged : OfficeErrors.Classify(P_0), P_1, P_0);
	}

	private static void A(string[] P_0, string P_1, WordMergeMode P_2, Action<double> P_3, CancellationToken P_4)
	{
		bool flag = false;
		try
		{
			using (FileStream stream = new FileStream(P_1, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
			{
				flag = true;
				using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document);
				MainDocumentPart mainDocumentPart = wordprocessingDocument.AddMainDocumentPart();
				Body body = new Body();
				mainDocumentPart.Document = new Document(body);
				SectionProperties sectionProperties = null;
				for (int i = 0; i < P_0.Length; i++)
				{
					P_4.ThrowIfCancellationRequested();
					using (WordprocessingDocument wordprocessingDocument2 = WordprocessingDocument.Open(P_0[i], isEditable: true))
					{
						MainDocumentPart mainDocumentPart2 = wordprocessingDocument2.MainDocumentPart;
						A(mainDocumentPart2, mainDocumentPart);
						Body body2 = mainDocumentPart2.Document.Body;
						SectionProperties sectionProperties2 = ((P_2 == WordMergeMode.PageBreak) ? A(body2).FirstOrDefault() : body2.Elements<SectionProperties>().LastOrDefault()) ?? new SectionProperties();
						if (P_2 == WordMergeMode.NewSection || i == 0)
						{
							SectionProperties sectionProperties3 = A(mainDocumentPart2, mainDocumentPart, sectionProperties2);
							sectionProperties3.GetFirstChild<SectionType>()?.Remove();
							sectionProperties3.AddChild(new SectionType
							{
								Val = SectionMarkValues.NextPage
							});
							if (sectionProperties == null)
							{
								sectionProperties = sectionProperties3;
							}
							if (P_2 == WordMergeMode.NewSection)
							{
								body.Append((i == P_0.Length - 1) ? ((OpenXmlCompositeElement)sectionProperties3) : ((OpenXmlCompositeElement)new Paragraph(new ParagraphProperties(sectionProperties3))));
							}
						}
						if (P_2 == WordMergeMode.PageBreak)
						{
							a(body2);
						}
						else if (sectionProperties2.Parent != null)
						{
							sectionProperties2.Remove();
						}
					}
					AlternativeFormatImportPart alternativeFormatImportPart = mainDocumentPart.AddAlternativeFormatImportPart(AlternativeFormatImportPartType.WordprocessingML);
					using (FileStream sourceStream = File.OpenRead(P_0[i]))
					{
						alternativeFormatImportPart.FeedData(sourceStream);
					}
					AltChunk altChunk = new AltChunk(new AltChunkProperties(new MatchSource
					{
						Val = true
					}))
					{
						Id = mainDocumentPart.GetIdOfPart(alternativeFormatImportPart)
					};
					if (P_2 == WordMergeMode.NewSection)
					{
						body.InsertBefore(altChunk, body.LastChild);
					}
					else
					{
						if (i != 0)
						{
							body.Append(new Paragraph(new Run(new Break
							{
								Type = BreakValues.Page
							})));
						}
						body.Append(altChunk);
					}
					P_3((double)(i + 1) / (double)P_0.Length);
				}
				if (P_2 == WordMergeMode.PageBreak)
				{
					body.Append(sectionProperties);
				}
				P_4.ThrowIfCancellationRequested();
			}
			P_4.ThrowIfCancellationRequested();
		}
		catch
		{
			if (flag)
			{
				File.Delete(P_1);
			}
			throw;
		}
	}

	internal static SectionProperties A(MainDocumentPart P_0, MainDocumentPart P_1, SectionProperties P_2)
	{
		SectionProperties sectionProperties = (SectionProperties)P_2.CloneNode(deep: true);
		SectionProperties[] source = WordMerger.A(P_0.Document.Body).TakeWhile((SectionProperties sectionProperties2) => sectionProperties2 != P_2).Append(P_2)
			.ToArray();
		sectionProperties.RemoveAllChildren<HeaderReference>();
		sectionProperties.RemoveAllChildren<FooterReference>();
		DocumentSettingsPart? documentSettingsPart = P_0.DocumentSettingsPart;
		bool flag = (documentSettingsPart == null || documentSettingsPart.Settings?.GetFirstChild<EvenAndOddHeaders>()?.Val?.Value != false) && P_0.DocumentSettingsPart?.Settings?.GetFirstChild<EvenAndOddHeaders>() != null;
		if (flag)
		{
			DocumentSettingsPart documentSettingsPart2 = P_1.DocumentSettingsPart ?? P_1.AddNewPart<DocumentSettingsPart>();
			DocumentSettingsPart documentSettingsPart3 = documentSettingsPart2;
			if (documentSettingsPart3.Settings == null)
			{
				Settings settings = (documentSettingsPart3.Settings = new Settings());
			}
			if (documentSettingsPart2.Settings.GetFirstChild<EvenAndOddHeaders>() == null)
			{
				documentSettingsPart2.Settings.AddChild(new EvenAndOddHeaders());
			}
		}
		List<OpenXmlElement> list = new List<OpenXmlElement>();
		HeaderFooterValues[] array = new HeaderFooterValues[3]
		{
			HeaderFooterValues.Default,
			HeaderFooterValues.First,
			HeaderFooterValues.Even
		};
		foreach (HeaderFooterValues headerFooterValues in array)
		{
			HeaderFooterValues A = ((headerFooterValues == HeaderFooterValues.Even && !flag) ? HeaderFooterValues.Default : headerFooterValues);
			HeaderReference headerReference = source.SelectMany((SectionProperties sectionProperties2) => sectionProperties2.Elements<HeaderReference>()).LastOrDefault(delegate(HeaderReference headerReference2)
			{
				EnumValue<HeaderFooterValues>? type = headerReference2.Type;
				return type != null && type.Value == A;
			});
			FooterReference footerReference = source.SelectMany((SectionProperties sectionProperties2) => sectionProperties2.Elements<FooterReference>()).LastOrDefault(delegate(FooterReference footerReference2)
			{
				EnumValue<HeaderFooterValues>? type = footerReference2.Type;
				return type != null && type.Value == A;
			});
			HeaderPart headerPart = ((headerReference == null) ? P_1.AddNewPart<HeaderPart>() : P_1.AddPart((HeaderPart)P_0.GetPartById(headerReference.Id)));
			FooterPart footerPart = ((footerReference == null) ? P_1.AddNewPart<FooterPart>() : P_1.AddPart((FooterPart)P_0.GetPartById(footerReference.Id)));
			if (headerReference == null)
			{
				headerPart.Header = new Header(new Paragraph());
			}
			if (footerReference == null)
			{
				footerPart.Footer = new Footer(new Paragraph());
			}
			list.Add(new HeaderReference
			{
				Type = headerFooterValues,
				Id = P_1.GetIdOfPart(headerPart)
			});
			list.Add(new FooterReference
			{
				Type = headerFooterValues,
				Id = P_1.GetIdOfPart(footerPart)
			});
		}
		foreach (OpenXmlElement item in list.AsEnumerable().Reverse())
		{
			sectionProperties.PrependChild(item);
		}
		return sectionProperties;
	}

	internal static void A(string P_0, int P_1)
	{
		using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(P_0, isEditable: true);
		MainDocumentPart mainDocumentPart = wordprocessingDocument.MainDocumentPart;
		SectionProperties[] array = WordMerger.A(mainDocumentPart.Document.Body);
		foreach (SectionProperties sectionProperties in array)
		{
			foreach (HeaderReference item in sectionProperties.Elements<HeaderReference>())
			{
				if (!(mainDocumentPart.GetPartById(item.Id) is HeaderPart))
				{
					throw new InvalidDataException();
				}
			}
			foreach (FooterReference item2 in sectionProperties.Elements<FooterReference>())
			{
				if (!(mainDocumentPart.GetPartById(item2.Id) is FooterPart))
				{
					throw new InvalidDataException();
				}
			}
		}
		StyleDefinitionsPart styleDefinitionsPart = mainDocumentPart.StyleDefinitionsPart ?? mainDocumentPart.AddNewPart<StyleDefinitionsPart>();
		Styles styles = styleDefinitionsPart.Styles ?? (styleDefinitionsPart.Styles = new Styles());
		if (!styles.Elements<Style>().Any((Style style2) => style2.Type?.Value == StyleValues.Paragraph && (style2.Default?.Value ?? false)))
		{
			string A;
			for (A = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.i(); styles.Elements<Style>().Any((Style style2) => style2.StyleId == A); A += _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J())
			{
			}
			styles.Append(new Style(new StyleName
			{
				Val = A
			})
			{
				Type = StyleValues.Paragraph,
				StyleId = A,
				Default = true
			});
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.j());
		defaultInterpolatedStringHandler.AppendFormatted(P_1 + 1);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.J());
		string A2 = defaultInterpolatedStringHandler.ToStringAndClear();
		Dictionary<string, string> dictionary = (from style2 in styles.Elements<Style>()
			where (object)style2.StyleId != null
			select style2).ToDictionary((Style style2) => style2.StyleId.Value, (Style style2) => A2 + style2.StyleId.Value);
		DocDefaults firstChild = styles.GetFirstChild<DocDefaults>();
		string text = styles.Elements<Style>().FirstOrDefault((Style style2) => style2.Type?.Value == StyleValues.Paragraph && (style2.Default?.Value ?? false))?.StyleId?.Value;
		string text2 = styles.Elements<Style>().FirstOrDefault((Style style2) => style2.Type?.Value == StyleValues.Table && (style2.Default?.Value ?? false))?.StyleId?.Value;
		foreach (Style item3 in styles.Elements<Style>())
		{
			if ((object)item3.StyleId != null)
			{
				item3.StyleId = dictionary[item3.StyleId];
				item3.CustomStyle = true;
				StyleName firstChild2 = item3.GetFirstChild<StyleName>();
				if (firstChild2 != null)
				{
					firstChild2.Val = A2 + firstChild2.Val;
				}
				item3.GetFirstChild<Aliases>()?.Remove();
				if (item3.BasedOn == null)
				{
					ParagraphPropertiesBaseStyle? defaults = firstChild?.GetFirstChild<ParagraphPropertiesDefault>()?.ParagraphPropertiesBaseStyle;
					Style style = item3;
					WordMerger.A(defaults, style.StyleParagraphProperties ?? (style.StyleParagraphProperties = new StyleParagraphProperties()));
					RunPropertiesBaseStyle? defaults2 = firstChild?.GetFirstChild<RunPropertiesDefault>()?.RunPropertiesBaseStyle;
					style = item3;
					WordMerger.A(defaults2, style.StyleRunProperties ?? (style.StyleRunProperties = new StyleRunProperties()));
				}
			}
		}
		foreach (OpenXmlPartRootElement item4 in WordMerger.A(mainDocumentPart))
		{
			foreach (Paragraph item5 in from paragraph2 in item4.Descendants<Paragraph>()
				where paragraph2.ParagraphProperties?.ParagraphStyleId == null
				select paragraph2)
			{
				if (text != null)
				{
					Paragraph paragraph = item5;
					(paragraph.ParagraphProperties ?? (paragraph.ParagraphProperties = new ParagraphProperties())).ParagraphStyleId = new ParagraphStyleId
					{
						Val = text
					};
				}
			}
			foreach (Table item6 in item4.Descendants<Table>())
			{
				if (text2 == null)
				{
					break;
				}
				TableProperties tableProperties = item6.GetFirstChild<TableProperties>() ?? item6.PrependChild(new TableProperties());
				if (tableProperties.TableStyle == null)
				{
					tableProperties.TableStyle = new TableStyle
					{
						Val = text2
					};
				}
			}
			foreach (OpenXmlElement item7 in from openXmlElement in item4.Descendants()
				where (openXmlElement is ParagraphStyleId || openXmlElement is RunStyle || openXmlElement is TableStyle || openXmlElement is BasedOn || openXmlElement is NextParagraphStyle || openXmlElement is LinkedStyle || openXmlElement is StyleLink || openXmlElement is NumberingStyleLink) ? true : false
				select openXmlElement)
			{
				string value = item7.GetAttribute(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.K(), item7.NamespaceUri).Value;
				if (value != null && dictionary.TryGetValue(value, out var value2))
				{
					item7.SetAttribute(new OpenXmlAttribute(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.k(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.K(), item7.NamespaceUri, value2));
				}
			}
		}
		Numbering numbering = mainDocumentPart.NumberingDefinitionsPart?.Numbering;
		if (numbering == null)
		{
			return;
		}
		foreach (AbstractNum item8 in numbering.Elements<AbstractNum>())
		{
			item8.GetFirstChild<Nsid>()?.Remove();
			item8.AddChild(new Nsid
			{
				Val = Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L()).Substring(0, 8)
					.ToUpperInvariant()
			});
		}
	}

	private static void A(OpenXmlCompositeElement? defaults, OpenXmlCompositeElement P_1)
	{
		if (defaults == null)
		{
			return;
		}
		foreach (OpenXmlElement A in defaults.ChildElements)
		{
			if (!P_1.ChildElements.Any((OpenXmlElement openXmlElement) => openXmlElement.LocalName == A.LocalName && openXmlElement.NamespaceUri == A.NamespaceUri))
			{
				P_1.AddChild(A.CloneNode(deep: true));
			}
		}
	}

	private static IEnumerable<OpenXmlPartRootElement> A(OpenXmlPartContainer P_0)
	{
		E e = new E();
		e.A = new HashSet<OpenXmlPart>();
		return e.A(P_0);
	}

	private static void A(MainDocumentPart P_0, MainDocumentPart P_1)
	{
		Styles styles = P_0.StyleDefinitionsPart?.Styles;
		if (styles == null)
		{
			return;
		}
		if (P_1.StyleDefinitionsPart == null)
		{
			P_1.AddPart(P_0.StyleDefinitionsPart);
			return;
		}
		foreach (Style A in styles.Elements<Style>())
		{
			if (!P_1.StyleDefinitionsPart.Styles.Elements<Style>().Any((Style style2) => style2.StyleId == A.StyleId))
			{
				Style style = (Style)A.CloneNode(deep: true);
				style.Default = null;
				P_1.StyleDefinitionsPart.Styles.Append(style);
			}
		}
	}

	private static SectionProperties[] A(Body P_0)
	{
		return P_0.Descendants<SectionProperties>().Where(delegate(SectionProperties sectionProperties)
		{
			OpenXmlElement parent = sectionProperties.Parent;
			return (parent is Body || parent is ParagraphProperties) ? true : false;
		}).ToArray();
	}

	private static void a(Body P_0)
	{
		SectionProperties[] array = A(P_0);
		foreach (SectionProperties sectionProperties in array)
		{
			if (sectionProperties.Parent is ParagraphProperties { Parent: Paragraph parent })
			{
				parent.Append(new Run(new Break
				{
					Type = BreakValues.Page
				}));
			}
			sectionProperties.Remove();
		}
	}

	internal static void A(string[] P_0, string P_1, WordMergeMode P_2, Action P_3)
	{
		using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(P_1, isEditable: true);
		MainDocumentPart mainDocumentPart = wordprocessingDocument.MainDocumentPart;
		Body body = mainDocumentPart.Document.Body;
		SectionProperties[] array = A(body);
		int num = 0;
		for (int i = 0; i < P_0.Length; i++)
		{
			P_3();
			using WordprocessingDocument wordprocessingDocument2 = WordprocessingDocument.Open(P_0[i], isEditable: false);
			MainDocumentPart mainDocumentPart2 = wordprocessingDocument2.MainDocumentPart;
			A(mainDocumentPart2, mainDocumentPart);
			SectionProperties[] array2 = A(mainDocumentPart2.Document.Body);
			if (array2.Length == 0)
			{
				array2 = new SectionProperties[1]
				{
					new SectionProperties()
				};
			}
			if (P_2 == WordMergeMode.PageBreak)
			{
				SectionProperties sectionProperties = A(mainDocumentPart2, mainDocumentPart, array2[0]);
				a(body);
				body.Append(sectionProperties);
				return;
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (num >= array.Length)
				{
					throw new OfficeException(OfficeErrorKind.Damaged, P_1);
				}
				SectionProperties sectionProperties2 = A(mainDocumentPart2, mainDocumentPart, array2[j]);
				if (i > 0 && j == 0)
				{
					sectionProperties2.GetFirstChild<SectionType>()?.Remove();
					sectionProperties2.AddChild(new SectionType
					{
						Val = SectionMarkValues.NextPage
					});
				}
				SectionProperties sectionProperties3 = array[num++];
				sectionProperties3.Parent.ReplaceChild(sectionProperties2, sectionProperties3);
			}
		}
		if (num != array.Length)
		{
			throw new OfficeException(OfficeErrorKind.Damaged, P_1);
		}
		P_3();
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExcelDataReader;

namespace CBoard.Windows.Office.Excel;

public static class ExcelMerger
{
	private sealed class A(string Name, int Owner) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private string? a;

		[CompilerGenerated]
		private bool m_A;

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

		public int Owner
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

		public string? Format
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			set
			{
				a = text;
			}
		}

		public bool HasFormat
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = flag;
			}
		}

		public A(string Name, int Owner)
		{
			this.m_A = Name;
			this.m_A = Owner;
			a = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fs();
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hl());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hM());
			P_0.Append(Owner.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cB());
			P_0.Append((object?)Format);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hm());
			P_0.Append(HasFormat.ToString());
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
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
		public void A(out string P_0, out int P_1)
		{
			P_0 = Name;
			P_1 = Owner;
		}
	}

	private sealed class a
	{
		private readonly Dictionary<string, uint> m_A = new Dictionary<string, uint>(StringComparer.Ordinal);

		public uint A(string? P_0)
		{
			if ((P_0 == null || (P_0 != null && P_0.Length == 0) || P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fs()) ? true : false)
			{
				return 0u;
			}
			if (this.m_A.TryGetValue(P_0, out var value))
			{
				return value;
			}
			if (this.m_A.Count >= 64000)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, null, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hN());
			}
			this.m_A.Add(P_0, value = (uint)(this.m_A.Count + 1));
			return value;
		}

		public Stylesheet A()
		{
			NumberingFormats numberingFormats = new NumberingFormats();
			CellFormats cellFormats = new CellFormats(new CellFormat
			{
				FontId = 0u,
				FillId = 0u,
				BorderId = 0u,
				FormatId = 0u,
				NumberFormatId = 0u
			});
			foreach (var (text2, num2) in this.m_A)
			{
				numberingFormats.Append(new NumberingFormat
				{
					NumberFormatId = 163 + num2,
					FormatCode = text2
				});
				cellFormats.Append(new CellFormat
				{
					FontId = 0u,
					FillId = 0u,
					BorderId = 0u,
					FormatId = 0u,
					NumberFormatId = 163 + num2,
					ApplyNumberFormat = true
				});
			}
			return new Stylesheet(numberingFormats, new Fonts(new Font()), new Fills(new Fill(new PatternFill
			{
				PatternType = PatternValues.None
			}), new Fill(new PatternFill
			{
				PatternType = PatternValues.Gray125
			})), new Borders(new Border()), new CellStyleFormats(new CellFormat
			{
				FontId = 0u,
				FillId = 0u,
				BorderId = 0u
			}), cellFormats);
		}
	}

	[CompilerGenerated]
	private static class B
	{
		public static Func<string, string> A;

		public static Func<SpreadsheetCell, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Func<WorksheetPart, string> A;

		public static Func<A, SpreadsheetCell> A;

		public static Func<char, char> A;

		public static Func<A, string> A;

		internal string A(WorksheetPart P_0)
		{
			return P_0.Uri.OriginalString.TrimStart('/');
		}

		internal SpreadsheetCell A(A P_0)
		{
			return new SpreadsheetCell(P_0.Name);
		}

		internal char A(char P_0)
		{
			if (!_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hn().Contains(P_0) && !char.IsControl(P_0))
			{
				return P_0;
			}
			return '_';
		}

		internal string a(A P_0)
		{
			return P_0.Name;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public CancellationToken A;

		public string A;

		public Action<double> A;

		public MergeExcelOptions A;

		public string[] A;

		public EngineLocator A;

		internal async Task<string>? A()
		{
			this.A.ThrowIfCancellationRequested();
			bool flag = false;
			try
			{
				using (FileStream stream = new FileStream(this.A, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
				{
					flag = true;
					using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
					using MemoryStream memoryStream = new MemoryStream();
					HashSet<string> hashSet;
					using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
					{
						WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
						workbookPart.Workbook = new Workbook(new Sheets());
						a a = new a();
						this.A?.Invoke(0.0);
						if (this.A.Mode != ExcelMergeMode.KeepSheets)
						{
							await ExcelMerger.A(this.A, workbookPart, zipArchive, a, this.A, this.A, this.A, this.A).ConfigureAwait(continueOnCapturedContext: false);
						}
						else
						{
							await ExcelMerger.A(this.A, workbookPart, zipArchive, a, this.A, this.A, this.A).ConfigureAwait(continueOnCapturedContext: false);
						}
						if (!workbookPart.Workbook.Sheets.HasChildren)
						{
							using Stream stream2 = zipArchive.CreateEntry(ExcelMerger.A(workbookPart, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hO()).Uri.OriginalString.TrimStart('/')).Open();
							using OpenXmlWriter openXmlWriter = ExcelMerger.A(stream2, (IReadOnlyList<double>)Array.Empty<double>());
							ExcelMerger.A(openXmlWriter);
						}
						workbookPart.AddNewPart<WorkbookStylesPart>().Stylesheet = a.A();
						hashSet = workbookPart.WorksheetParts.Select(b.A.A).ToHashSet<string>(StringComparer.Ordinal);
					}
					memoryStream.Position = 0L;
					using ZipArchive zipArchive2 = new ZipArchive(memoryStream, ZipArchiveMode.Read);
					foreach (ZipArchiveEntry entry in zipArchive2.Entries)
					{
						this.A.ThrowIfCancellationRequested();
						if (hashSet.Contains(entry.FullName))
						{
							continue;
						}
						using Stream stream3 = entry.Open();
						using Stream destination = zipArchive.CreateEntry(entry.FullName).Open();
						await stream3.CopyToAsync(destination, this.A).ConfigureAwait(continueOnCapturedContext: false);
					}
					this.A.ThrowIfCancellationRequested();
				}
				this.A?.Invoke(1.0);
				this.A.ThrowIfCancellationRequested();
				return this.A;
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

	[CompilerGenerated]
	private sealed class c
	{
		public CancellationToken A;

		public string[] A;

		public EngineLocator A;

		public MergeExcelOptions A;

		internal async Task<ExcelMergePreview>? A()
		{
			D d = new D
			{
				A = this
			};
			this.A.ThrowIfCancellationRequested();
			List<ExcelPreviewFile> list = new List<ExcelPreviewFile>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<string> list2 = new List<string>();
			d.A = new List<ExcelMerger.A>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			List<HashSet<string>> list3 = new List<HashSet<string>>();
			List<Dictionary<string, SpreadsheetCell>> list4 = new List<Dictionary<string, SpreadsheetCell>>();
			long num = 0L;
			for (int i = 0; i < this.A.Length; i++)
			{
				using SpreadsheetReader spreadsheetReader = await SpreadsheetReader.OpenAsync(this.A[i], this.A, this.A).ConfigureAwait(continueOnCapturedContext: false);
				HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				int num2 = 0;
				while (spreadsheetReader.HasSheet)
				{
					num2++;
					if (this.A.Mode == ExcelMergeMode.KeepSheets)
					{
						list2.Add(ExcelMerger.A(Path.GetFileNameWithoutExtension(this.A[i]), spreadsheetReader.IsCsv ? null : spreadsheetReader.Name, hashSet));
					}
					else if (num2 == 1)
					{
						SpreadsheetCell[] array = ExcelMerger.A(spreadsheetReader, this.A.HeaderRow, this.A[i]);
						if (array != null)
						{
							ExcelMerger.A(array, d.A, dictionary, i, this.A.SourceColumn, this.A[i]);
							for (int j = 0; j < array.Length; j++)
							{
								hashSet2.Add(ExcelMerger.A(array, j));
							}
							SpreadsheetCell[] array2;
							while ((array2 = spreadsheetReader.Read()) != null)
							{
								if (array2.Length > array.Length)
								{
									Array.Resize(ref array, array2.Length);
									ExcelMerger.A(array, d.A, dictionary, i, this.A.SourceColumn, this.A[i]);
									for (int k = 0; k < array.Length; k++)
									{
										hashSet2.Add(ExcelMerger.A(array, k));
									}
								}
								if (array2.All(ExcelMerger.A))
								{
									continue;
								}
								long num3 = num + 1;
								num = num3;
								if (num3 >= 1048576)
								{
									throw new OfficeException(OfficeErrorKind.Unsupported, this.A[i], null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jh());
								}
								if (list4.Count < 5)
								{
									Dictionary<string, SpreadsheetCell> dictionary2 = new Dictionary<string, SpreadsheetCell>(StringComparer.OrdinalIgnoreCase);
									for (int l = 0; l < array2.Length; l++)
									{
										dictionary2.Add(ExcelMerger.A(array, l), array2[l]);
									}
									if (this.A.SourceColumn)
									{
										dictionary2.Add(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JI(), new SpreadsheetCell(Path.GetFileName(this.A[i])));
									}
									list4.Add(dictionary2);
								}
							}
						}
					}
					spreadsheetReader.NextSheet();
				}
				list.Add(new ExcelPreviewFile(this.A[i], num2, spreadsheetReader.EncodingName));
				list3.Add(hashSet2);
			}
			if (this.A.Mode == ExcelMergeMode.KeepSheets && list2.Count == 0 && this.A.Length != 0)
			{
				list2.Add(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hO());
			}
			List<string> list5 = d.A.Select(b.A.a).ToList();
			d.A = list5.ToList();
			if (this.A.Mode == ExcelMergeMode.StackRows && this.A.SourceColumn)
			{
				list5.Insert(0, this.A.SourceColumnTitle);
				d.A.Insert(0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JI());
			}
			ExcelMissingColumn[] missingColumns = list3.SelectMany(d.A).ToArray();
			SpreadsheetCell[][] rows = list4.Select(d.A).ToArray();
			return new ExcelMergePreview(list, list2, list5, rows, num, missingColumns);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public List<A> A;

		public List<string> A;

		public c A;

		internal IEnumerable<ExcelMissingColumn> A(HashSet<string> P_0, int P_1)
		{
			d d = new d
			{
				A = this,
				A = P_0,
				A = P_1
			};
			return this.A.Where(d.A).Select(d.a);
		}

		internal SpreadsheetCell[] A(Dictionary<string, SpreadsheetCell> P_0)
		{
			E e = new E
			{
				A = P_0
			};
			return this.A.Select(e.A).ToArray();
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public HashSet<string> A;

		public int A;

		public D A;

		internal bool A(A P_0)
		{
			return !this.A.Contains(P_0.Name);
		}

		internal ExcelMissingColumn a(A P_0)
		{
			return new ExcelMissingColumn(this.A.A.A[this.A], P_0.Name);
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Dictionary<string, SpreadsheetCell> A;

		internal SpreadsheetCell A(string P_0)
		{
			return this.A.GetValueOrDefault(P_0);
		}
	}

	public static Task<string> MergeAsync(IReadOnlyList<string> inputs, string? output = null, MergeExcelOptions? options = null, Action<double>? progress = null, CancellationToken ct = default(CancellationToken), EngineLocator? engines = null)
	{
		ArgumentNullException.ThrowIfNull(inputs, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.g());
		if (inputs.Count == 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		if ((object)options == null)
		{
			options = new MergeExcelOptions();
		}
		bool flag = !Enum.IsDefined(options.Mode);
		if (!flag)
		{
			int headerRow = options.HeaderRow;
			bool flag2 = ((headerRow < 1 || headerRow > 1048576) ? true : false);
			flag = flag2;
		}
		if (flag || options.SourceColumnTitle == null)
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fd(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		}
		string[] A = inputs.Select(Path.GetFullPath).ToArray();
		output = Path.GetFullPath(output ?? OutputPath.Next(Path.GetDirectoryName(A[0]), Path.GetFileNameWithoutExtension(A[0]) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.h(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FE()));
		if (((ReadOnlySpan<string>)A).Contains(output, (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase) || !output.EndsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FE(), StringComparison.OrdinalIgnoreCase))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, output, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fe());
		}
		string A2 = output;
		return Task.Run(async delegate
		{
			ct.ThrowIfCancellationRequested();
			bool flag3 = false;
			try
			{
				using (FileStream stream = new FileStream(A2, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
				{
					flag3 = true;
					using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
					using MemoryStream memoryStream = new MemoryStream();
					HashSet<string> hashSet;
					using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
					{
						WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
						workbookPart.Workbook = new Workbook(new Sheets());
						a a = new a();
						progress?.Invoke(0.0);
						if (options.Mode != ExcelMergeMode.KeepSheets)
						{
							await ExcelMerger.A(A, workbookPart, zipArchive, a, options, progress, ct, engines).ConfigureAwait(continueOnCapturedContext: false);
						}
						else
						{
							await ExcelMerger.A(A, workbookPart, zipArchive, a, progress, ct, engines).ConfigureAwait(continueOnCapturedContext: false);
						}
						if (!workbookPart.Workbook.Sheets.HasChildren)
						{
							using Stream stream2 = zipArchive.CreateEntry(ExcelMerger.A(workbookPart, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hO()).Uri.OriginalString.TrimStart('/')).Open();
							using OpenXmlWriter openXmlWriter = ExcelMerger.A(stream2, Array.Empty<double>());
							ExcelMerger.A(openXmlWriter);
						}
						workbookPart.AddNewPart<WorkbookStylesPart>().Stylesheet = a.A();
						hashSet = workbookPart.WorksheetParts.Select(b.A.A).ToHashSet<string>(StringComparer.Ordinal);
					}
					memoryStream.Position = 0L;
					using ZipArchive zipArchive2 = new ZipArchive(memoryStream, ZipArchiveMode.Read);
					foreach (ZipArchiveEntry entry in zipArchive2.Entries)
					{
						ct.ThrowIfCancellationRequested();
						if (!hashSet.Contains(entry.FullName))
						{
							using Stream stream3 = entry.Open();
							using Stream destination = zipArchive.CreateEntry(entry.FullName).Open();
							await stream3.CopyToAsync(destination, ct).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
					ct.ThrowIfCancellationRequested();
				}
				progress?.Invoke(1.0);
				ct.ThrowIfCancellationRequested();
				return A2;
			}
			catch
			{
				if (flag3)
				{
					File.Delete(A2);
				}
				throw;
			}
		}, ct);
	}

	private static async Task A(string[] P_0, WorkbookPart P_1, ZipArchive P_2, a P_3, Action<double>? progress, CancellationToken P_5, EngineLocator? engines)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < P_0.Length; i++)
		{
			using SpreadsheetReader spreadsheetReader = await SpreadsheetReader.OpenAsync(P_0[i], engines, P_5).ConfigureAwait(continueOnCapturedContext: false);
			while (spreadsheetReader.HasSheet)
			{
				string text = A(Path.GetFileNameWithoutExtension(P_0[i]), spreadsheetReader.IsCsv ? null : spreadsheetReader.Name, hashSet);
				using Stream stream = P_2.CreateEntry(A(P_1, text).Uri.OriginalString.TrimStart('/')).Open();
				using OpenXmlWriter openXmlWriter = A(stream, spreadsheetReader.ColumnWidths);
				uint num = 0u;
				SpreadsheetCell[] array;
				while ((array = spreadsheetReader.Read()) != null)
				{
					A(openXmlWriter, array, ++num, P_3, P_0[i]);
					if ((num & 0x3FF) == 0)
					{
						progress?.Invoke(((double)i + spreadsheetReader.Progress) / (double)P_0.Length);
					}
				}
				openXmlWriter.WriteEndElement();
				if (spreadsheetReader.MergedCells.Count > 0)
				{
					openXmlWriter.WriteStartElement(new MergeCells());
					foreach (CellRange mergedCell in spreadsheetReader.MergedCells)
					{
						P_5.ThrowIfCancellationRequested();
						openXmlWriter.WriteElement(new MergeCell
						{
							Reference = A(mergedCell.FromColumn, (uint)(mergedCell.FromRow + 1)) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.bg() + A(mergedCell.ToColumn, (uint)(mergedCell.ToRow + 1))
						});
					}
					openXmlWriter.WriteEndElement();
				}
				openXmlWriter.WriteEndElement();
				spreadsheetReader.NextSheet();
			}
			progress?.Invoke(((double)i + 1.0) / (double)P_0.Length);
		}
	}

	private static async Task A(string[] P_0, WorkbookPart P_1, ZipArchive P_2, a P_3, MergeExcelOptions P_4, Action<double>? progress, CancellationToken P_6, EngineLocator? engines)
	{
		List<A> list = new List<A>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < P_0.Length; i++)
		{
			using SpreadsheetReader spreadsheetReader = await SpreadsheetReader.OpenAsync(P_0[i], engines, P_6).ConfigureAwait(continueOnCapturedContext: false);
			if (spreadsheetReader.HasSheet)
			{
				SpreadsheetCell[] array = A(spreadsheetReader, P_4.HeaderRow, P_0[i]);
				if (array != null)
				{
					int[] array2 = A(array, list, dictionary, i, P_4.SourceColumn, P_0[i]);
					SpreadsheetCell[] array3;
					while ((array3 = spreadsheetReader.Read()) != null)
					{
						if (array3.Length > array2.Length)
						{
							Array.Resize(ref array, array3.Length);
							array2 = A(array, list, dictionary, i, P_4.SourceColumn, P_0[i]);
						}
						for (int j = 0; j < array3.Length; j++)
						{
							A a = list[array2[j]];
							if (a.Owner == i && !a.HasFormat && !A(array3[j]))
							{
								a.Format = ExcelMerger.a(array3[j]) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fs();
								a.HasFormat = true;
							}
						}
						if ((spreadsheetReader.RowNumber & 0x3FF) == 0)
						{
							progress?.Invoke(((double)i + spreadsheetReader.Progress) / (double)(2 * P_0.Length));
						}
					}
				}
			}
			progress?.Invoke(((double)i + 1.0) / (double)(2 * P_0.Length));
		}
		using Stream stream = P_2.CreateEntry(A(P_1, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hO()).Uri.OriginalString.TrimStart('/')).Open();
		using OpenXmlWriter openXmlWriter = A(stream, Array.Empty<double>());
		int num = (P_4.SourceColumn ? 1 : 0);
		IEnumerable<SpreadsheetCell> enumerable = list.Select((A a2) => new SpreadsheetCell(a2.Name));
		if (P_4.SourceColumn)
		{
			enumerable = new SpreadsheetCell[1]
			{
				new SpreadsheetCell(P_4.SourceColumnTitle)
			}.Concat(enumerable);
		}
		uint num2 = 1u;
		A(openXmlWriter, enumerable.ToArray(), num2, P_3, P_0[0]);
		for (int i = 0; i < P_0.Length; i++)
		{
			using SpreadsheetReader spreadsheetReader2 = await SpreadsheetReader.OpenAsync(P_0[i], engines, P_6).ConfigureAwait(continueOnCapturedContext: false);
			if (spreadsheetReader2.HasSheet)
			{
				SpreadsheetCell[] array4 = A(spreadsheetReader2, P_4.HeaderRow, P_0[i]);
				if (array4 != null)
				{
					SpreadsheetCell[] array5;
					while ((array5 = spreadsheetReader2.Read()) != null)
					{
						if (array5.All(A))
						{
							continue;
						}
						SpreadsheetCell[] array6 = new SpreadsheetCell[list.Count + num];
						if (P_4.SourceColumn)
						{
							array6[0] = new SpreadsheetCell(Path.GetFileName(P_0[i]));
						}
						for (int num3 = 0; num3 < array5.Length; num3++)
						{
							string key = A(array4, num3);
							if (!dictionary.TryGetValue(key, out var value))
							{
								throw new OfficeException(OfficeErrorKind.Damaged, P_0[i], null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ho());
							}
							array6[value + num] = new SpreadsheetCell(array5[num3].Value, list[value].Format);
						}
						uint num4 = num2 + 1;
						num2 = num4;
						A(openXmlWriter, array6, num4, P_3, P_0[i]);
						if ((num2 & 0x3FF) == 0)
						{
							progress?.Invoke(0.5 + ((double)i + spreadsheetReader2.Progress) / (double)(2 * P_0.Length));
						}
					}
				}
			}
			progress?.Invoke(0.5 + ((double)i + 1.0) / (double)(2 * P_0.Length));
		}
		A(openXmlWriter);
	}

	private static bool A(SpreadsheetCell P_0)
	{
		if (P_0.Value != null)
		{
			if (P_0.Value is string value)
			{
				return string.IsNullOrWhiteSpace(value);
			}
			return false;
		}
		return true;
	}

	private static string? a(SpreadsheetCell P_0)
	{
		string text = P_0.NumberFormat;
		if (text == null)
		{
			object value = P_0.Value;
			string text2 = ((value is DateTime) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FA() : ((!(value is TimeSpan)) ? null : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FF()));
			text = text2;
		}
		return text;
	}

	private static SpreadsheetCell[]? A(SpreadsheetReader P_0, int P_1, string P_2)
	{
		SpreadsheetCell[] array = null;
		while (P_0.RowNumber < P_1 && (array = P_0.Read()) != null)
		{
		}
		if (array == null && P_0.RowNumber > 0)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_2, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ff());
		}
		return array;
	}

	private static string A(SpreadsheetCell[] P_0, int P_1)
	{
		if (P_1 >= P_0.Length || A(P_0[P_1]))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FG());
			defaultInterpolatedStringHandler.AppendFormatted(P_1 + 1);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return Convert.ToString(P_0[P_1].Value, CultureInfo.InvariantCulture).Trim();
	}

	private static int[] A(SpreadsheetCell[] P_0, List<A> P_1, Dictionary<string, int> P_2, int P_3, bool P_4, string P_5)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int[] array = new int[P_0.Length];
		for (int i = 0; i < P_0.Length; i++)
		{
			string text = A(P_0, i);
			if (!hashSet.Add(text))
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, P_5, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fg() + text);
			}
			if (!P_2.TryGetValue(text, out var value))
			{
				value = P_1.Count;
				if (value + (P_4 ? 1 : 0) >= 16384)
				{
					throw new OfficeException(OfficeErrorKind.Unsupported, P_5, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FH());
				}
				P_2.Add(text, value);
				P_1.Add(new A(text, P_3));
			}
			array[i] = value;
		}
		return array;
	}

	internal static string A(string P_0, string? sheet, HashSet<string> P_2)
	{
		P_0 = A(P_0);
		sheet = ((sheet == null) ? null : A(sheet));
		int num = 1;
		string text3;
		while (true)
		{
			string text;
			if (num != 1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dB());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eM());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
			}
			string text2 = text;
			int num2 = 31 - text2.Length;
			text3 = ((sheet == null) ? A(P_0, num2) : ((sheet.Length + 3 >= num2) ? A(sheet, num2) : (A(P_0, num2 - sheet.Length - 3).TrimEnd(' ', '-', '_', '.') + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fh() + sheet)));
			text3 = A(text3, num2).Trim('\'');
			if (string.IsNullOrWhiteSpace(text3))
			{
				text3 = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FI();
			}
			text3 += text2;
			if (P_2.Add(text3))
			{
				break;
			}
			num++;
		}
		return text3;
	}

	private static WorksheetPart A(WorkbookPart P_0, string P_1)
	{
		WorksheetPart worksheetPart = P_0.AddNewPart<WorksheetPart>();
		Sheets firstChild = P_0.Workbook.GetFirstChild<Sheets>();
		firstChild.Append(new Sheet
		{
			Name = P_1,
			SheetId = (uint)(firstChild.ChildElements.Count + 1),
			Id = P_0.GetIdOfPart(worksheetPart)
		});
		return worksheetPart;
	}

	private static OpenXmlWriter A(Stream P_0, IReadOnlyList<double> P_1)
	{
		OpenXmlWriter openXmlWriter = OpenXmlWriter.Create(P_0);
		openXmlWriter.WriteStartElement(new Worksheet());
		if (P_1.Count > 0)
		{
			openXmlWriter.WriteStartElement(new Columns());
			for (int i = 0; i < P_1.Count; i++)
			{
				openXmlWriter.WriteElement(new Column
				{
					Min = (uint)(i + 1),
					Max = (uint)(i + 1),
					Width = Math.Clamp(P_1[i], 0.0, 255.0),
					CustomWidth = true,
					Hidden = (P_1[i] == 0.0)
				});
			}
			openXmlWriter.WriteEndElement();
		}
		openXmlWriter.WriteStartElement(new SheetData());
		return openXmlWriter;
	}

	private static void A(OpenXmlWriter P_0)
	{
		P_0.WriteEndElement();
		P_0.WriteEndElement();
	}

	private static void A(OpenXmlWriter P_0, SpreadsheetCell[] P_1, uint P_2, a P_3, string P_4)
	{
		if (P_2 > 1048576 || P_1.Length > 16384)
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_4, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fi());
		}
		P_0.WriteStartElement(new Row
		{
			RowIndex = P_2
		});
		for (int i = 0; i < P_1.Length; i++)
		{
			object value = P_1[i].Value;
			if (value == null)
			{
				continue;
			}
			Cell cell = new Cell
			{
				CellReference = A(i, P_2),
				StyleIndex = P_3.A(a(P_1[i]))
			};
			if (!(value is string text))
			{
				if (value is bool flag)
				{
					cell.DataType = CellValues.Boolean;
					cell.CellValue = new CellValue(flag ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FK() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fj());
				}
				else
				{
					cell.DataType = CellValues.Number;
					object obj = ((value is DateTime dateTime) ? ((object)dateTime.ToOADate()) : ((!(value is TimeSpan timeSpan)) ? value : ((object)timeSpan.TotalDays)));
					object obj2 = obj;
					cell.CellValue = new CellValue(Convert.ToString(obj2, CultureInfo.InvariantCulture));
				}
			}
			else
			{
				if (text.Length > 32767)
				{
					throw new OfficeException(OfficeErrorKind.Unsupported, P_4, null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FJ());
				}
				cell.DataType = CellValues.InlineString;
				cell.InlineString = new InlineString(new Text(text)
				{
					Space = SpaceProcessingModeValues.Preserve
				});
			}
			P_0.WriteElement(cell);
		}
		P_0.WriteEndElement();
	}

	private static string A(int P_0, uint P_1)
	{
		string text = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		for (P_0++; P_0 > 0; P_0 = (P_0 - 1) / 26)
		{
			text = (char)(65 + (P_0 - 1) % 26) + text;
		}
		return text + P_1.ToString(CultureInfo.InvariantCulture);
	}

	public static Task<ExcelMergePreview> PreviewAsync(IReadOnlyList<string> inputs, MergeExcelOptions? options = null, CancellationToken ct = default(CancellationToken), EngineLocator? engines = null)
	{
		ArgumentNullException.ThrowIfNull(inputs, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.g());
		if ((object)options == null)
		{
			options = new MergeExcelOptions();
		}
		bool flag = !Enum.IsDefined(options.Mode);
		if (!flag)
		{
			int headerRow = options.HeaderRow;
			bool flag2 = ((headerRow < 1 || headerRow > 1048576) ? true : false);
			flag = flag2;
		}
		if (flag || options.SourceColumnTitle == null)
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Fd(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		}
		string[] A = inputs.Select(Path.GetFullPath).ToArray();
		c CS_0024_003C_003E8__locals0;
		return Task.Run(async delegate
		{
			D d = new D();
			d.A = CS_0024_003C_003E8__locals0;
			ct.ThrowIfCancellationRequested();
			List<ExcelPreviewFile> list = new List<ExcelPreviewFile>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<string> list2 = new List<string>();
			d.A = new List<A>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			List<HashSet<string>> list3 = new List<HashSet<string>>();
			List<Dictionary<string, SpreadsheetCell>> list4 = new List<Dictionary<string, SpreadsheetCell>>();
			long num = 0L;
			for (int i = 0; i < A.Length; i++)
			{
				using SpreadsheetReader spreadsheetReader = await SpreadsheetReader.OpenAsync(A[i], engines, ct).ConfigureAwait(continueOnCapturedContext: false);
				HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				int num2 = 0;
				while (spreadsheetReader.HasSheet)
				{
					num2++;
					if (options.Mode == ExcelMergeMode.KeepSheets)
					{
						list2.Add(ExcelMerger.A(Path.GetFileNameWithoutExtension(A[i]), spreadsheetReader.IsCsv ? null : spreadsheetReader.Name, hashSet));
					}
					else if (num2 == 1)
					{
						SpreadsheetCell[] array = ExcelMerger.A(spreadsheetReader, options.HeaderRow, A[i]);
						if (array != null)
						{
							ExcelMerger.A(array, d.A, dictionary, i, options.SourceColumn, A[i]);
							for (int j = 0; j < array.Length; j++)
							{
								hashSet2.Add(ExcelMerger.A(array, j));
							}
							SpreadsheetCell[] array2;
							while ((array2 = spreadsheetReader.Read()) != null)
							{
								if (array2.Length > array.Length)
								{
									Array.Resize(ref array, array2.Length);
									ExcelMerger.A(array, d.A, dictionary, i, options.SourceColumn, A[i]);
									for (int k = 0; k < array.Length; k++)
									{
										hashSet2.Add(ExcelMerger.A(array, k));
									}
								}
								if (!array2.All(ExcelMerger.A))
								{
									long num3 = num + 1;
									num = num3;
									if (num3 >= 1048576)
									{
										throw new OfficeException(OfficeErrorKind.Unsupported, A[i], null, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jh());
									}
									if (list4.Count < 5)
									{
										Dictionary<string, SpreadsheetCell> dictionary2 = new Dictionary<string, SpreadsheetCell>(StringComparer.OrdinalIgnoreCase);
										for (int l = 0; l < array2.Length; l++)
										{
											dictionary2.Add(ExcelMerger.A(array, l), array2[l]);
										}
										if (options.SourceColumn)
										{
											dictionary2.Add(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JI(), new SpreadsheetCell(Path.GetFileName(A[i])));
										}
										list4.Add(dictionary2);
									}
								}
							}
						}
					}
					spreadsheetReader.NextSheet();
				}
				list.Add(new ExcelPreviewFile(A[i], num2, spreadsheetReader.EncodingName));
				list3.Add(hashSet2);
			}
			if (options.Mode == ExcelMergeMode.KeepSheets && list2.Count == 0 && A.Length != 0)
			{
				list2.Add(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hO());
			}
			List<string> list5 = d.A.Select(b.A.a).ToList();
			d.A = list5.ToList();
			if (options.Mode == ExcelMergeMode.StackRows && options.SourceColumn)
			{
				list5.Insert(0, options.SourceColumnTitle);
				d.A.Insert(0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JI());
			}
			ExcelMissingColumn[] missingColumns = list3.SelectMany(d.A).ToArray();
			SpreadsheetCell[][] rows = list4.Select(d.A).ToArray();
			return new ExcelMergePreview(list, list2, list5, rows, num, missingColumns);
		}, ct);
	}

	[CompilerGenerated]
	internal static string A(string P_0)
	{
		return new string(P_0.Select((char c) => (!_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hn().Contains(c) && !char.IsControl(c)) ? c : '_').ToArray());
	}

	[CompilerGenerated]
	internal static string A(string P_0, int P_1)
	{
		int num = Math.Min(P_0.Length, Math.Max(0, P_1));
		if (num > 0 && char.IsHighSurrogate(P_0[num - 1]))
		{
			num--;
		}
		return P_0.Substring(0, num);
	}
}

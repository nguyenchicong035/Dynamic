using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Jobs;
using ExcelDataReader;
using ExcelDataReader.Exceptions;

namespace CBoard.Windows.Office.Excel;

public sealed class SpreadsheetReader : IDisposable
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<string, SpreadsheetCell> A;
	}

	private readonly string m_A;

	private readonly CancellationToken m_A;

	private FileStream? m_A;

	private IExcelDataReader? m_A;

	private StreamReader? m_A;

	private char m_A;

	private string? a;

	private bool m_A;

	[CompilerGenerated]
	private string? B;

	[CompilerGenerated]
	private int m_A;

	public bool HasSheet => this.m_A;

	public bool IsCsv => this.m_A != null;

	public string? EncodingName
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		private set
		{
			B = b;
		}
	}

	public string Name => this.m_A?.Name ?? Path.GetFileNameWithoutExtension(this.m_A);

	public int RowNumber
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = num;
		}
	}

	public double Progress
	{
		get
		{
			FileStream fileStream = this.m_A;
			if (fileStream == null || fileStream.Length <= 0)
			{
				return 0.0;
			}
			return (double)fileStream.Position / (double)fileStream.Length;
		}
	}

	public IReadOnlyList<CellRange> MergedCells => this.m_A?.MergeCells ?? Array.Empty<CellRange>();

	public IReadOnlyList<double> ColumnWidths
	{
		get
		{
			if (this.m_A != null)
			{
				return Enumerable.Range(0, this.m_A.FieldCount).Select(this.m_A.GetColumnWidth).ToArray();
			}
			return Array.Empty<double>();
		}
	}

	private SpreadsheetReader(string path, CancellationToken token)
	{
		this.m_A = path;
		this.m_A = token;
	}

	public static async Task<SpreadsheetReader> OpenAsync(string path, EngineLocator? engines = null, CancellationToken token = default(CancellationToken))
	{
		Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		SpreadsheetReader spreadsheetReader = new SpreadsheetReader(path, token);
		try
		{
			token.ThrowIfCancellationRequested();
			string text = Path.GetExtension(path).ToLowerInvariant();
			if (OfficeFormats.FamilyOf(text) != OfficeFamily.Excel)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, path);
			}
			string text2 = path;
			if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fQ())
			{
				using EngineLocator engineLocator = ((engines == null) ? new EngineLocator() : null);
				IConversionEngine? obj = (engines ?? engineLocator).Best(OfficeFamily.Excel) ?? throw new OfficeException(OfficeErrorKind.EngineMissing, path);
				spreadsheetReader.a = OfficeTemp.Create();
				text2 = Path.Combine(spreadsheetReader.a, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hQ());
				await obj.ToOoxmlAsync(path, text2, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			string text3 = text;
			if ((text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fr() || text3 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fS()) ? true : false)
			{
				CsvDialect csvDialect = CsvSniffer.Detect(path, token);
				spreadsheetReader.EncodingName = csvDialect.Encoding.WebName.ToUpperInvariant();
				spreadsheetReader.m_A = File.OpenRead(path);
				spreadsheetReader.m_A = new StreamReader(spreadsheetReader.m_A, csvDialect.Encoding, detectEncodingFromByteOrderMarks: true);
				spreadsheetReader.m_A = csvDialect.Delimiter;
			}
			else
			{
				spreadsheetReader.m_A = File.OpenRead(text2);
				Span<byte> span = stackalloc byte[8];
				int num = spreadsheetReader.m_A.Read(span);
				spreadsheetReader.m_A.Position = 0L;
				if (text != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fR() && num == 8 && ((ReadOnlySpan<byte>)span).SequenceEqual((ReadOnlySpan<byte>)new byte[8] { 208, 207, 17, 224, 161, 177, 26, 225 }))
				{
					L.A(text2, OfficeFamily.Excel);
				}
				spreadsheetReader.m_A = ExcelReaderFactory.CreateReader(spreadsheetReader.m_A);
			}
			spreadsheetReader.m_A = true;
			if (spreadsheetReader.m_A != null && spreadsheetReader.m_A.VisibleState != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fd())
			{
				spreadsheetReader.NextSheet();
			}
			return spreadsheetReader;
		}
		catch (Exception ex)
		{
			spreadsheetReader.Dispose();
			throw A(ex, path);
		}
	}

	public SpreadsheetCell[]? Read()
	{
		try
		{
			this.m_A.ThrowIfCancellationRequested();
			if (!this.m_A)
			{
				return null;
			}
			if (this.m_A != null)
			{
				string[] array = CsvSniffer.A(this.m_A, this.m_A, this.m_A);
				if (array == null)
				{
					return null;
				}
				RowNumber++;
				return array.Select(CsvSniffer.a).ToArray();
			}
			if (!this.m_A.Read())
			{
				return null;
			}
			RowNumber++;
			SpreadsheetCell[] array2 = new SpreadsheetCell[this.m_A.FieldCount];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new SpreadsheetCell(this.m_A.GetValue(i), this.m_A.GetNumberFormatString(i));
			}
			return array2;
		}
		catch (Exception ex)
		{
			throw A(ex, this.m_A);
		}
	}

	public bool NextSheet()
	{
		try
		{
			this.m_A.ThrowIfCancellationRequested();
			RowNumber = 0;
			this.m_A = false;
			if (this.m_A == null)
			{
				return false;
			}
			while (this.m_A.NextResult())
			{
				this.m_A.ThrowIfCancellationRequested();
				if (this.m_A.VisibleState == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fd())
				{
					return this.m_A = true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			throw A(ex, this.m_A);
		}
	}

	private static Exception A(Exception P_0, string P_1)
	{
		if (P_0 is OperationCanceledException)
		{
			return P_0;
		}
		if (P_0 is OfficeException ex)
		{
			if (!(ex.FilePath == P_1))
			{
				return new OfficeException(ex.Kind, P_1, ex, ex.Message);
			}
			return ex;
		}
		OfficeErrorKind officeErrorKind = ((P_0 is InvalidPasswordException) ? OfficeErrorKind.PasswordRequired : OfficeErrors.Classify(P_0));
		bool flag = officeErrorKind == OfficeErrorKind.Unknown;
		if (flag)
		{
			bool flag2 = ((P_0 is IOException || P_0 is UnauthorizedAccessException) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			officeErrorKind = OfficeErrorKind.Damaged;
		}
		OfficeErrorKind kind = officeErrorKind;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
		defaultInterpolatedStringHandler.AppendFormatted(officeErrorKind);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.aJ());
		defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(P_1));
		return new OfficeException(kind, P_1, P_0, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public void Dispose()
	{
		try
		{
			this.m_A?.Dispose();
			this.m_A?.Dispose();
			this.m_A?.Dispose();
		}
		finally
		{
			if (this.a != null)
			{
				OfficeTemp.Delete(this.a);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Engines;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace A;

internal static class K
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<Sheet, bool> A;

		internal bool A(Sheet P_0)
		{
			if (P_0.State != null)
			{
				return P_0.State.Value == SheetStateValues.Visible;
			}
			return true;
		}
	}

	internal static void A(string P_0, PdfConvertOptions P_1)
	{
		using SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(P_0, isEditable: true);
		WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fH());
		Workbook workbook = workbookPart.Workbook ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fh());
		Sheet[] array = workbook.Sheets?.Elements<Sheet>().ToArray() ?? Array.Empty<Sheet>();
		Sheet[] array2 = array.Where((Sheet sheet3) => sheet3.State == null || sheet3.State.Value == SheetStateValues.Visible).ToArray();
		if (array2.Length == 0)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fI());
		}
		uint valueOrDefault = (workbook.BookViews?.Elements<WorkbookView>().FirstOrDefault()?.ActiveTab?.Value).GetValueOrDefault();
		Sheet sheet = ((valueOrDefault < array.Length) ? array[valueOrDefault] : null);
		if (sheet == null || !MemoryExtensions.Contains(array2, sheet, null))
		{
			sheet = array2[0];
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (int num = 0; num < array.Length; num++)
		{
			Sheet sheet2 = array[num];
			if (MemoryExtensions.Contains(array2, sheet2, null) && (P_1.ExcelScope == ExcelScope.WholeWorkbook || sheet2 == sheet))
			{
				dictionary[(uint)num] = (uint)dictionary.Count;
				continue;
			}
			workbookPart.DeletePart(sheet2.Id?.Value ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fi()));
			sheet2.Remove();
		}
		BookViews bookViews = workbook.BookViews;
		if (bookViews != null)
		{
			foreach (WorkbookView item in bookViews.Elements<WorkbookView>())
			{
				item.ActiveTab = dictionary.GetValueOrDefault(item.ActiveTab?.Value ?? 0);
				item.FirstSheet = dictionary.GetValueOrDefault(item.FirstSheet?.Value ?? 0);
			}
		}
		DefinedNames definedNames = workbook.DefinedNames;
		if (definedNames != null)
		{
			DefinedName[] array3 = definedNames.Elements<DefinedName>().ToArray();
			foreach (DefinedName definedName in array3)
			{
				UInt32Value localSheetId = definedName.LocalSheetId;
				if ((object)localSheetId != null)
				{
					if (dictionary.TryGetValue(localSheetId.Value, out var value))
					{
						definedName.LocalSheetId = value;
					}
					else
					{
						definedName.Remove();
					}
				}
			}
			if (!definedNames.HasChildren)
			{
				definedNames.Remove();
			}
		}
		if (dictionary.Count != array.Length)
		{
			CalculationChainPart calculationChainPart = workbookPart.CalculationChainPart;
			if (calculationChainPart != null)
			{
				workbookPart.DeletePart(calculationChainPart);
			}
		}
		foreach (Sheet item2 in workbook.Sheets.Elements<Sheet>())
		{
			if (!(workbookPart.GetPartById(item2.Id) is WorksheetPart worksheetPart))
			{
				continue;
			}
			Worksheet worksheet = worksheetPart.Worksheet ?? throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fJ());
			SheetViews sheetViews = worksheet.SheetViews;
			if (sheetViews != null)
			{
				foreach (SheetView item3 in sheetViews.Elements<SheetView>())
				{
					item3.TabSelected = item2 == sheet;
				}
			}
			if (P_1.FitAllColumnsOnOnePage)
			{
				Worksheet worksheet2 = worksheet;
				SheetProperties sheetProperties;
				if (worksheet2.SheetProperties == null)
				{
					sheetProperties = (worksheet2.SheetProperties = new SheetProperties());
				}
				sheetProperties = worksheet.SheetProperties;
				if (sheetProperties.PageSetupProperties == null)
				{
					PageSetupProperties pageSetupProperties = (sheetProperties.PageSetupProperties = new PageSetupProperties());
				}
				worksheet.SheetProperties.PageSetupProperties.FitToPage = true;
				PageSetup pageSetup = worksheet.GetFirstChild<PageSetup>();
				if (pageSetup == null)
				{
					pageSetup = new PageSetup();
					worksheet.AddChild(pageSetup);
				}
				pageSetup.FitToWidth = 1u;
				pageSetup.FitToHeight = 0u;
			}
		}
	}
}
internal sealed class k
{
	internal delegate bool A(nint P_0, nint P_1);

	[CompilerGenerated]
	private static class a
	{
		public static Func<nint, string, bool> A;
	}

	[CompilerGenerated]
	private sealed class B
	{
		public int A;

		public HashSet<nint> A;

		internal bool A(nint P_0, nint P_1)
		{
			k.A(P_0, out uint num);
			if (num == this.A && a(P_0) && !k.A(P_0))
			{
				this.A.Add(P_0);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public bool A;

		public string A;

		internal bool A(nint P_0, nint P_1)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			a(P_0, stringBuilder, stringBuilder.Capacity);
			this.A |= stringBuilder.ToString().Contains(this.A, StringComparison.OrdinalIgnoreCase);
			return !this.A;
		}
	}

	[CompilerGenerated]
	private Func<int, IReadOnlySet<nint>> m_A;

	private readonly Func<nint, string, bool> m_A;

	private int m_A;

	private bool m_A;

	private bool m_a;

	private bool m_B;

	private readonly HashSet<string> m_A;

	private string? m_A;

	private HashSet<nint> m_A;

	private const int m_a = 6;

	internal const uint A = 273u;

	internal string? FileName
	{
		get
		{
			return this.m_A;
		}
		set
		{
			if (this.m_A && !string.Equals(this.m_A, text, StringComparison.OrdinalIgnoreCase))
			{
				this.m_A.Clear();
			}
			this.m_A = text;
		}
	}

	public k(Func<int, IReadOnlySet<nint>> visibleWindows, Func<nint, string, bool>? acceptReopenPrompt = null)
	{
		this.m_A = visibleWindows;
		this.m_A = acceptReopenPrompt ?? new Func<nint, string, bool>(A);
		this.m_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		this.m_A = new HashSet<nint>();
		base._002Ector();
	}

	internal void A(int P_0, bool P_1)
	{
		if (this.m_A != P_0 || this.m_A != P_1)
		{
			this.m_A = P_0;
			this.m_A = P_1;
			this.m_a = false;
			this.m_A = (P_1 ? new HashSet<nint>() : this.m_A(P_0).ToHashSet());
		}
	}

	internal void A()
	{
		this.m_A = 0;
		this.m_a = false;
	}

	internal OfficeDialogAction a()
	{
		if (this.m_A == 0 || this.m_a)
		{
			return OfficeDialogAction.None;
		}
		nint[] array = this.m_A(this.m_A).Except(this.m_A).ToArray();
		if (array.Length == 0)
		{
			return OfficeDialogAction.None;
		}
		if (this.m_A)
		{
			string fileName = FileName;
			if (fileName != null && fileName.Length > 0 && !this.m_A.Contains(fileName) && array.Length == 1 && this.m_A(array[0], fileName))
			{
				this.m_A.Add(fileName);
				this.m_A.Add(array[0]);
				return OfficeDialogAction.None;
			}
		}
		this.m_a = true;
		if (!this.m_A || this.m_B)
		{
			return OfficeDialogAction.Fail;
		}
		this.m_B = true;
		return OfficeDialogAction.Retry;
	}

	internal static IReadOnlySet<nint> A(int P_0)
	{
		HashSet<nint> A = new HashSet<nint>();
		k.A(delegate(nint num, nint num3)
		{
			k.A(num, out var num2);
			if (num2 == P_0 && a(num) && !k.A(num))
			{
				A.Add(num);
			}
			return true;
		}, IntPtr.Zero);
		return A;
	}

	private static bool A(nint P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		A(P_0, stringBuilder, stringBuilder.Capacity);
		string text = stringBuilder.ToString();
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fj() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fK())
		{
			return true;
		}
		return false;
	}

	private static bool A(nint P_0, string P_1)
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		k.A(P_0, stringBuilder, stringBuilder.Capacity);
		if (stringBuilder.ToString() != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fk())
		{
			return false;
		}
		nint num = k.A(P_0, 6);
		if (num == IntPtr.Zero)
		{
			return false;
		}
		bool A = false;
		k.A(P_0, delegate(nint num2, nint num3)
		{
			StringBuilder stringBuilder2 = new StringBuilder(2048);
			a(num2, stringBuilder2, stringBuilder2.Capacity);
			A |= stringBuilder2.ToString().Contains(P_1, StringComparison.OrdinalIgnoreCase);
			return !A;
		}, IntPtr.Zero);
		if (!A)
		{
			return false;
		}
		return k.A(P_0, 273u, new IntPtr(6), num);
	}

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	internal static extern bool A(A P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "EnumChildWindows")]
	private static extern bool A(nint P_0, A P_1, nint P_2);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	internal static extern bool a(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	internal static extern uint A(nint P_0, out uint P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassName")]
	internal static extern int A(nint P_0, StringBuilder P_1, int P_2);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowText")]
	private static extern int a(nint P_0, StringBuilder P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "GetDlgItem")]
	internal static extern nint A(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "PostMessage")]
	internal static extern bool A(nint P_0, uint P_1, nint P_2, nint P_3);
}

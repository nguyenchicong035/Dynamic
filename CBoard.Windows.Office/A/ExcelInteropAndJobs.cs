using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Xml.Linq;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Excel;
using CBoard.Windows.Office.Jobs;
using Microsoft.VisualBasic.FileIO;

namespace A;

internal static class L
{
	[ComImport]
	[Guid("0000000B-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface A
	{
		void A();

		[PreserveSig]
		int A([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1, uint P_2, uint P_3, out IStream P_4);
	}

	[CompilerGenerated]
	private static class a
	{
		public static Func<char, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<XElement, bool> A;

		public static Func<XElement, bool> a;

		public static Func<bool, int, object> A;

		internal bool A(XElement P_0)
		{
			return P_0.Name.LocalName == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iz();
		}

		internal bool a(XElement P_0)
		{
			return ((string?)P_0.Attribute(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JA()))?.Contains(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ja(), StringComparison.OrdinalIgnoreCase) ?? false;
		}

		internal object A(bool P_0, int P_1)
		{
			return new object[2]
			{
				P_1 + 1,
				(!P_0) ? 1 : 2
			};
		}
	}

	internal static void A(string P_0, OfficeFamily P_1)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		string text = Path.GetExtension(P_0).ToLowerInvariant();
		if ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fr() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fS() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB()) ? true : false)
		{
			return;
		}
		Span<byte> span = stackalloc byte[8];
		fileStream.ReadExactly(span);
		if (((ReadOnlySpan<byte>)span).SequenceEqual((ReadOnlySpan<byte>)new byte[8] { 208, 207, 17, 224, 161, 177, 26, 225 }))
		{
			Marshal.ThrowExceptionForHR(A(P_0, null, 32u, IntPtr.Zero, 0u, out A a2));
			try
			{
				if (A(a2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ft(), 1) != null || A(a2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fU(), 1) != null)
				{
					throw new OfficeException(OfficeErrorKind.PasswordRequired, P_0);
				}
				switch (P_1)
				{
				case OfficeFamily.Word:
				{
					byte[] array2 = A(a2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fu(), 12);
					if (array2 == null || array2.Length < 12)
					{
						throw new InvalidDataException();
					}
					if ((BitConverter.ToUInt16(array2, 10) & 0x100) != 0)
					{
						throw new OfficeException(OfficeErrorKind.PasswordRequired, P_0);
					}
					break;
				}
				case OfficeFamily.Excel:
					A(a2, P_0);
					break;
				default:
				{
					byte[] array = A(a2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fV(), 16);
					if (array == null || array.Length < 16)
					{
						throw new InvalidDataException();
					}
					if (BitConverter.ToUInt32(array, 12) == 4090610911u)
					{
						throw new OfficeException(OfficeErrorKind.PasswordRequired, P_0);
					}
					break;
				}
				}
				return;
			}
			finally
			{
				Marshal.FinalReleaseComObject(a2);
			}
		}
		if (span[0] == 80 && span[1] == 75)
		{
			fileStream.Position = 0L;
			using ZipArchive zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Read);
			ZipArchiveEntry entry = zipArchive.GetEntry(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fv());
			if (entry != null)
			{
				using (Stream stream = entry.Open())
				{
					if (XDocument.Load(stream).Descendants().Any((XElement xElement) => xElement.Name.LocalName == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iz()))
					{
						throw new OfficeException(OfficeErrorKind.PasswordRequired, P_0);
					}
					if (zipArchive.GetEntry(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fW()) == null)
					{
						throw new InvalidDataException();
					}
					return;
				}
			}
			string entryName = P_1 switch
			{
				OfficeFamily.Word => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fw(), 
				OfficeFamily.Excel => (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fn()) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fx() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fX(), 
				_ => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fY(), 
			};
			ZipArchiveEntry entry2 = zipArchive.GetEntry(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fy());
			if (entry2 == null || zipArchive.GetEntry(entryName) == null)
			{
				throw new InvalidDataException();
			}
			if (P_1 != OfficeFamily.Excel)
			{
				return;
			}
			using Stream stream2 = entry2.Open();
			if (XDocument.Load(stream2).Descendants().Any((XElement xElement) => ((string?)xElement.Attribute(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JA()))?.Contains(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ja(), StringComparison.OrdinalIgnoreCase) ?? false))
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, P_0);
			}
			return;
		}
		if (P_1 == OfficeFamily.Word && ((ReadOnlySpan<byte>)span.Slice(0, 5)).SequenceEqual("{\\rtf"u8))
		{
			return;
		}
		throw new InvalidDataException();
	}

	private static void A(A P_0, string P_1)
	{
		IStream stream;
		int num = P_0.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fZ(), IntPtr.Zero, 16u, 0u, out stream);
		if (num == -2147287038)
		{
			num = P_0.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fz(), IntPtr.Zero, 16u, 0u, out stream);
		}
		Marshal.ThrowExceptionForHR(num);
		try
		{
			stream.Stat(out var pstatstg, 1);
			byte[] array = new byte[4];
			byte[] array2 = new byte[6];
			ushort num4;
			for (long num2 = 0L; num2 + 4 <= pstatstg.cbSize; num2 += 4 + num4)
			{
				stream.Read(array, 4, IntPtr.Zero);
				ushort num3 = BitConverter.ToUInt16(array);
				num4 = BitConverter.ToUInt16(array, 2);
				if (num2 + 4 + num4 > pstatstg.cbSize)
				{
					throw new InvalidDataException();
				}
				int num5 = ((num3 == 133 && num4 >= 6) ? 6 : 0);
				if (num5 != 0)
				{
					stream.Read(array2, num5, IntPtr.Zero);
				}
				A(num3, (byte)((num5 != 0) ? array2[5] : 0), P_1);
				if (num3 == 10)
				{
					return;
				}
				stream.Seek(num4 - num5, 1, IntPtr.Zero);
			}
			throw new InvalidDataException();
		}
		finally
		{
			Marshal.FinalReleaseComObject(stream);
		}
	}

	private static void A(ushort P_0, byte P_1, string P_2)
	{
		switch (P_0)
		{
		case 47:
			throw new OfficeException(OfficeErrorKind.PasswordRequired, P_2);
		case 133:
			if (P_1 == 1)
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, P_2);
			}
			break;
		}
	}

	internal static char A(string P_0, string P_1)
	{
		CsvDialect csvDialect = CsvSniffer.Detect(P_0);
		using StreamReader streamReader = new StreamReader(P_0, csvDialect.Encoding, detectEncodingFromByteOrderMarks: true);
		using StreamWriter streamWriter = new StreamWriter(P_1, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		string text;
		while ((text = streamReader.ReadLine()) != null)
		{
			streamWriter.WriteLine(text.Normalize(NormalizationForm.FormC));
		}
		return csvDialect.Delimiter;
	}

	internal static object[] A(string P_0, char P_1)
	{
		using TextFieldParser textFieldParser = new TextFieldParser(P_0, Encoding.UTF8, detectEncoding: true)
		{
			HasFieldsEnclosedInQuotes = true,
			TrimWhiteSpace = false
		};
		textFieldParser.SetDelimiters(P_1.ToString());
		List<bool> list = new List<bool>();
		try
		{
			for (int m = 0; m < 200; m++)
			{
				if (textFieldParser.EndOfData)
				{
					break;
				}
				string[] array = textFieldParser.ReadFields();
				while (list.Count < array.Length)
				{
					list.Add(item: false);
				}
				for (int n = 0; n < array.Length; n++)
				{
					string text = array[n].Trim();
					if (text.All(char.IsAsciiDigit) && (text.Length > 15 || (text.Length > 1 && text[0] == '0')))
					{
						list[n] = true;
					}
				}
			}
		}
		catch (MalformedLineException innerException)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GA(), innerException);
		}
		return ((IEnumerable<bool>)list).Select((Func<bool, int, object>)((bool flag, int num) => new object[2]
		{
			num + 1,
			(!flag) ? 1 : 2
		})).ToArray();
	}

	private static byte[]? A(A P_0, string P_1, int P_2)
	{
		IStream stream;
		int num = P_0.A(P_1, IntPtr.Zero, 16u, 0u, out stream);
		if (num == -2147287038)
		{
			return null;
		}
		Marshal.ThrowExceptionForHR(num);
		try
		{
			stream.Stat(out var pstatstg, 1);
			byte[] array = new byte[checked((int)Math.Min(pstatstg.cbSize, P_2))];
			stream.Read(array, array.Length, IntPtr.Zero);
			return array;
		}
		finally
		{
			Marshal.FinalReleaseComObject(stream);
		}
	}

	[DllImport("ole32.dll", CharSet = CharSet.Unicode, EntryPoint = "StgOpenStorage")]
	private static extern int A(string P_0, A? priority, uint P_2, nint P_3, uint P_4, out A P_5);
}
internal static class l
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static k.A A;

		internal bool A(nint P_0, nint P_1)
		{
			if (!k.a(P_0))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(8);
			if (k.A(P_0, stringBuilder, stringBuilder.Capacity) != 6 || stringBuilder.ToString() != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fk())
			{
				return true;
			}
			nint num = k.A(P_0, 1);
			if (num == IntPtr.Zero)
			{
				return true;
			}
			k.A(P_0, out var processId);
			try
			{
				using Process process = Process.GetProcessById((int)processId);
				if (l.A(process))
				{
					k.A(P_0, 273u, new IntPtr(1), num);
				}
			}
			catch (ArgumentException)
			{
			}
			return true;
		}
	}

	private const int m_A = 1;

	private static bool A(Process P_0)
	{
		try
		{
			return P_0.ProcessName.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ga(), StringComparison.OrdinalIgnoreCase) || P_0.ProcessName.StartsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.GB(), StringComparison.OrdinalIgnoreCase);
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}

	internal static HashSet<int> A()
	{
		HashSet<int> hashSet = new HashSet<int>();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				if (A(process))
				{
					hashSet.Add(process.Id);
				}
			}
		}
		return hashSet;
	}

	internal static void A(IReadOnlySet<int> P_0)
	{
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				if (!P_0.Contains(process.Id) && A(process))
				{
					try
					{
						process.Kill();
						OfficeTelemetry.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN());
					}
					catch (Exception ex) when (((ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
					{
					}
				}
			}
		}
	}

	internal static void a()
	{
		k.A(delegate(nint P_0, nint P_1)
		{
			if (!k.a(P_0))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(8);
			if (k.A(P_0, stringBuilder, stringBuilder.Capacity) != 6 || stringBuilder.ToString() != _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fk())
			{
				return true;
			}
			nint num = k.A(P_0, 1);
			if (num == IntPtr.Zero)
			{
				return true;
			}
			k.A(P_0, out var processId);
			try
			{
				using Process process = Process.GetProcessById((int)processId);
				if (A(process))
				{
					k.A(P_0, 273u, new IntPtr(1), num);
				}
			}
			catch (ArgumentException)
			{
			}
			return true;
		}, IntPtr.Zero);
	}
}

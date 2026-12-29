using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.Win32;

namespace CBoard.Windows.Office.Engines;

public sealed class LibreOfficeEngine : IConversionEngine, IDisposable
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<ProcessStartInfo, CancellationToken, Task> A;

		public static Func<RegistryHive, RegistryView, string?> A;

		public static Func<string, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<string, bool> A;

		internal bool A(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}
	}

	private readonly string m_A;

	private readonly Func<ProcessStartInfo, CancellationToken, Task> m_A;

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1);

	private readonly CancellationTokenSource m_A = new CancellationTokenSource();

	private string? m_a;

	private bool m_A;

	private int m_A;

	public string Name => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hq();

	public LibreOfficeEngine(string executable)
		: this(executable, j.A)
	{
	}

	internal LibreOfficeEngine(string executable, Func<ProcessStartInfo, CancellationToken, Task> run)
	{
		this.m_A = Path.GetFullPath(executable);
		this.m_A = run;
	}

	public bool CanConvert(string extension)
	{
		return OfficeFormats.FamilyOf(extension).HasValue;
	}

	public Task ToPdfAsync(string input, string output, PdfConvertOptions options, CancellationToken token)
	{
		ArgumentNullException.ThrowIfNull(options, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		if (options.Timeout <= TimeSpan.Zero || options.Timeout.TotalMilliseconds > 4294967294.0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		}
		return A(input, output, options, false, token);
	}

	public Task ToOoxmlAsync(string input, string output, CancellationToken token)
	{
		return A(input, output, new PdfConvertOptions(), true, token);
	}

	private async Task A(string P_0, string P_1, PdfConvertOptions P_2, bool P_3, CancellationToken P_4)
	{
		ObjectDisposedException.ThrowIf(Volatile.Read(in this.m_A) != 0, this);
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_4, this.m_A.Token);
		await this.m_A.WaitAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		using CancellationTokenSource cancellationTokenSource2 = new CancellationTokenSource(P_2.Timeout);
		using CancellationTokenSource cancellationTokenSource3 = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource.Token, cancellationTokenSource2.Token);
		int num;
		_ = num - 1;
		_ = 2;
		try
		{
			ObjectDisposedException.ThrowIf(Volatile.Read(in this.m_A) != 0, this);
			cancellationTokenSource3.Token.ThrowIfCancellationRequested();
			P_0 = Path.GetFullPath(P_0);
			P_1 = Path.GetFullPath(P_1);
			string extension = Path.GetExtension(P_0);
			OfficeFamily officeFamily = OfficeFormats.FamilyOf(extension) ?? throw new OfficeException(OfficeErrorKind.Unsupported, P_0);
			string text = A(extension, P_3, P_2);
			string value = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as() + text.Split(':')[0];
			if (!Path.GetExtension(P_1).Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				throw new OfficeException(OfficeErrorKind.Unsupported, P_1);
			}
			using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			L.A(P_0, officeFamily);
			if (!File.Exists(this.m_A))
			{
				throw new OfficeException(OfficeErrorKind.EngineMissing, P_0);
			}
			if (this.m_a == null)
			{
				this.m_a = OfficeTemp.Create();
			}
			string text2 = Path.Combine(this.m_a, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ex());
			if (!this.m_A)
			{
				A(text2);
				this.m_A = true;
			}
			string fullName = Directory.CreateDirectory(Path.Combine(this.m_a, Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L()))).FullName;
			try
			{
				string text3 = Path.Combine(fullName, Path.GetFileName(P_0));
				using (FileStream destination = File.Create(text3))
				{
					await fileStream.CopyToAsync(destination, cancellationTokenSource3.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				string fullName2 = Directory.CreateDirectory(Path.Combine(fullName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ji())).FullName;
				if (officeFamily == OfficeFamily.Excel && !P_3)
				{
					if (!extension.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FE(), StringComparison.OrdinalIgnoreCase))
					{
						string fullName3 = Directory.CreateDirectory(Path.Combine(fullName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JJ())).FullName;
						text3 = await A(text2, text3, fullName3, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hu(), cancellationTokenSource3.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					K.A(text3, P_2);
				}
				File.Move(await A(text2, text3, fullName2, text, cancellationTokenSource3.Token).ConfigureAwait(continueOnCapturedContext: false), P_1, overwrite: false);
			}
			finally
			{
				OfficeTemp.Delete(fullName);
			}
		}
		catch (OperationCanceledException) when (cancellationTokenSource2.IsCancellationRequested && !cancellationTokenSource.IsCancellationRequested)
		{
			OfficeTelemetry.Failure(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO(), OfficeErrorKind.Timeout);
			throw new OfficeException(OfficeErrorKind.Timeout, P_0);
		}
		catch (Exception ex2) when ((!(ex2 is OfficeException) && !(ex2 is OperationCanceledException) && !(ex2 is ObjectDisposedException)) || 1 == 0)
		{
			OfficeErrorKind kind = ((ex2 is EndOfStreamException || ex2 is XmlException || ex2 is FileFormatException || ex2 is OpenXmlPackageException || ex2 is COMException) ? OfficeErrorKind.Damaged : ((!(ex2 is Win32Exception { NativeErrorCode: var nativeErrorCode }) || (uint)(nativeErrorCode - 2) > 1u) ? OfficeErrors.Classify(ex2) : OfficeErrorKind.EngineMissing));
			throw new OfficeException(kind, P_0, ex2);
		}
		finally
		{
			try
			{
				if (this.m_a != null)
				{
					OfficeTemp.Delete(this.m_a);
				}
				this.m_a = null;
				this.m_A = false;
			}
			finally
			{
				this.m_A.Release();
			}
		}
	}

	private async Task<string> A(string P_0, string P_1, string P_2, string P_3, CancellationToken P_4)
	{
		P_4.ThrowIfCancellationRequested();
		await this.m_A(A(this.m_A, P_0, P_1, P_2, P_3), P_4).ConfigureAwait(continueOnCapturedContext: false);
		P_4.ThrowIfCancellationRequested();
		string text = Path.Combine(P_2, Path.GetFileNameWithoutExtension(P_1) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as() + P_3.Split(':')[0]);
		if (!File.Exists(text) || new FileInfo(text).Length == 0L)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jj());
		}
		return text;
	}

	private static void A(string P_0)
	{
		File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hR())).FullName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hr()), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hS());
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref this.m_A, 1) != 0)
		{
			return;
		}
		this.m_A.Cancel();
		this.m_A.Wait();
		try
		{
			if (this.m_a != null)
			{
				OfficeTemp.Delete(this.m_a);
			}
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public static string? Find()
	{
		return A(A, File.Exists, new B<string>(new string[2]
		{
			Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
			Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
		}));
	}

	internal static string? A(Func<RegistryHive, RegistryView, string?> readInstallPath, Func<string, bool> P_1, IEnumerable<string> P_2)
	{
		RegistryHive[] array = new RegistryHive[2]
		{
			RegistryHive.LocalMachine,
			RegistryHive.CurrentUser
		};
		foreach (RegistryHive arg in array)
		{
			RegistryView[] array2 = new RegistryView[2]
			{
				RegistryView.Registry64,
				RegistryView.Registry32
			};
			foreach (RegistryView arg2 in array2)
			{
				string text = readInstallPath(arg, arg2)?.Trim().Trim('"');
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] array3 = new string[2]
				{
					Path.Combine(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hs()),
					Path.Combine(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hT(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hs())
				};
				foreach (string text2 in array3)
				{
					if (P_1(text2))
					{
						return text2;
					}
				}
			}
		}
		foreach (string item in P_2.Where((string value) => !string.IsNullOrWhiteSpace(value)).Distinct())
		{
			string text3 = Path.Combine(item, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hq(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hT(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hs());
			if (P_1(text3))
			{
				return text3;
			}
		}
		return null;
	}

	private static string? A(RegistryHive P_0, RegistryView P_1)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(P_0, P_1);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ht());
			return registryKey2?.GetValue(null) as string;
		}
		catch (SecurityException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
	}

	internal static string A(string P_0, bool P_1, PdfConvertOptions P_2)
	{
		OfficeFamily officeFamily = OfficeFormats.FamilyOf(P_0) ?? throw new OfficeException(OfficeErrorKind.Unsupported);
		if (P_1)
		{
			string text = P_0.ToLowerInvariant();
			if (text != null)
			{
				int length = text.Length;
				if (length != 4)
				{
					if (length == 5 && text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fn())
					{
						goto IL_0141;
					}
				}
				else
				{
					switch (text[3])
					{
					case 'c':
						if (!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fO()))
						{
							break;
						}
						goto IL_0138;
					case 't':
						if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fo() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fp())
						{
							goto IL_0138;
						}
						if (!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fs()))
						{
							break;
						}
						goto IL_014a;
					case 'f':
						if (!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fP()))
						{
							break;
						}
						goto IL_0138;
					case 's':
						if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fR() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fQ())
						{
							goto IL_0141;
						}
						if (!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fT()))
						{
							break;
						}
						goto IL_014a;
					case 'p':
						{
							if (!(text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fq()))
							{
								break;
							}
							goto IL_014a;
						}
						IL_0138:
						return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hU();
						IL_014a:
						return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hV();
					}
				}
			}
			throw new OfficeException(OfficeErrorKind.Unsupported);
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		switch (officeFamily)
		{
		case OfficeFamily.Excel:
			return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hv();
		case OfficeFamily.PowerPoint:
		{
			string value = ((P_2.PowerPointLayout == PowerPointLayout.NotesPages) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hw() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hW());
			dictionary[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hX()] = new A<string, string>(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hx(), value);
			dictionary[_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hY()] = new A<string, string>(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hx(), value);
			break;
		}
		}
		string text2 = officeFamily switch
		{
			OfficeFamily.Word => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hy(), 
			OfficeFamily.Excel => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hZ(), 
			_ => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hz(), 
		};
		return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IA() + text2 + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ia() + JsonSerializer.Serialize(dictionary);
		IL_0141:
		return _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hu();
	}

	internal static ProcessStartInfo A(string P_0, string P_1, string P_2, string P_3, string P_4)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(P_0)
		{
			UseShellExecute = false,
			CreateNoWindow = true
		};
		string[] array = new string[12]
		{
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IB(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ib(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IC(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ic(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ID(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Id(),
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EY() + new Uri(Path.GetFullPath(P_1)).AbsoluteUri,
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IE(),
			P_4,
			_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ie(),
			P_3,
			P_2
		};
		foreach (string item in array)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		return processStartInfo;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using Microsoft.Win32.SafeHandles;

namespace A;

internal class I(string directory)
{
	private struct A
	{
		internal ushort A;

		internal ushort a;

		internal nint A;
	}

	[CompilerGenerated]
	private static class a
	{
		public static Func<int, H?> A;
	}

	[CompilerGenerated]
	private sealed class B
	{
		public nint A;

		internal string A(int P_0)
		{
			return Marshal.PtrToStringUni(Marshal.ReadIntPtr(this.A, P_0 * IntPtr.Size)) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		}
	}

	[CompilerGenerated]
	private string m_A = directory;

	private readonly object m_A = new object();

	internal virtual void A(Process P_0, string? profile = null)
	{
		H h2 = a(P_0);
		using Process process = Process.GetCurrentProcess();
		int id = process.Id;
		long ticks = process.StartTime.ToUniversalTime().Ticks;
		H obj = h2.A();
		obj.CommandLine = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d();
		h value = new h(id, ticks, obj, profile);
		lock (this.m_A)
		{
			Directory.CreateDirectory(this.directory);
			string text = A(h2);
			File.WriteAllText(text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Et(), JsonSerializer.Serialize(value));
			File.Move(text + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Et(), text, overwrite: true);
		}
	}

	internal void A(Process P_0)
	{
		try
		{
			lock (this.m_A)
			{
				File.Delete(A(new H(P_0.Id, P_0.StartTime.ToUniversalTime().Ticks, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d())));
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
		{
		}
	}

	internal virtual void A(long P_0, Func<int, H?>? P_1 = null, Action<H>? kill = null)
	{
		if (!Directory.Exists(this.directory) || (File.GetAttributes(this.directory) & FileAttributes.ReparsePoint) != FileAttributes.None)
		{
			return;
		}
		bool flag = P_1 != null;
		if (P_1 == null)
		{
			P_1 = A;
		}
		foreach (string item in Directory.EnumerateFiles(this.directory, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EU()))
		{
			try
			{
				if ((File.GetAttributes(item) & FileAttributes.ReparsePoint) != FileAttributes.None || new FileInfo(item).Length > 16384)
				{
					continue;
				}
				h h2 = JsonSerializer.Deserialize<h>(File.ReadAllText(item));
				if ((object)h2 == null || (object)h2.Process == null || h2.OwnerStarted >= P_0 || (flag ? (P_1(h2.OwnerPid)?.Started == h2.OwnerStarted) : OfficeRecovery.A(h2.OwnerPid, h2.OwnerStarted)))
				{
					continue;
				}
				H h3 = P_1(h2.Process.Pid);
				if ((object)h3 != null && A(h2, h3, P_0))
				{
					if (kill == null)
					{
						A(h2, P_0);
					}
					else
					{
						kill(h3);
					}
				}
				File.Delete(item);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException || ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
			{
			}
		}
	}

	internal static bool A(h P_0, H P_1, long P_2)
	{
		if (string.IsNullOrWhiteSpace(P_1.Image) || string.IsNullOrWhiteSpace(P_0.Process.Image) || P_0.OwnerPid <= 0 || P_0.OwnerStarted <= 0 || P_1.Pid <= 0)
		{
			return false;
		}
		if (P_1.Pid != P_0.Process.Pid || P_1.Started != P_0.Process.Started || P_1.Started < P_0.OwnerStarted || P_1.Started >= P_2 || !StringComparer.OrdinalIgnoreCase.Equals(P_1.Image, P_0.Process.Image))
		{
			return false;
		}
		string fileName = Path.GetFileName(P_1.Image);
		string[] array = A(P_1.CommandLine);
		object obj = M.A;
		if (obj == null)
		{
			obj = new string[3]
			{
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Eu(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EV(),
				_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ev()
			};
			M.A = (string[])obj;
		}
		if (new ReadOnlySpan<string>((string[]?)obj).Contains(fileName, StringComparer.OrdinalIgnoreCase))
		{
			if (((ReadOnlySpan<string>)array).Contains(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EW(), (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase))
			{
				return ((ReadOnlySpan<string>)array).Contains(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ew(), (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase);
			}
			return false;
		}
		if (fileName.Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EX(), StringComparison.OrdinalIgnoreCase))
		{
			string profile = P_0.Profile;
			if (profile != null)
			{
				string directoryName = Path.GetDirectoryName(Path.GetFullPath(profile));
				if (directoryName == null || !Guid.TryParseExact(Path.GetFileName(directoryName), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L(), out var _) || !StringComparer.OrdinalIgnoreCase.Equals(Path.GetDirectoryName(directoryName), Path.GetFullPath(OfficeTemp.Root)) || !Path.GetFileName(profile).Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ex(), StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				return ((ReadOnlySpan<string>)array).Contains(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EY() + new Uri(Path.GetFullPath(profile)).AbsoluteUri, (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase);
			}
		}
		return false;
	}

	private string A(H P_0)
	{
		string path = this.directory;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Pid);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ao());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Started);
		defaultInterpolatedStringHandler.AppendLiteral(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ey());
		return Path.Combine(path, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static H? A(int P_0)
	{
		try
		{
			using Process process = Process.GetProcessById(P_0);
			return a(process);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private static void A(h P_0, long P_1)
	{
		using Process process = Process.GetProcessById(P_0.Process.Pid);
		_ = process.Handle;
		if (A(P_0, a(process), P_1))
		{
			process.Kill();
			if (!process.WaitForExit(5000))
			{
				throw new IOException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EZ());
			}
			OfficeTelemetry.A(Path.GetFileName(P_0.Process.Image).Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EX(), StringComparison.OrdinalIgnoreCase) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN());
		}
	}

	private static H a(Process P_0)
	{
		string image = P_0.MainModule?.FileName ?? throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ez());
		A(P_0.Handle, 60, IntPtr.Zero, 0, out var num);
		if ((num <= 0 || num > 65536) ? true : false)
		{
			throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eA());
		}
		nint num2 = Marshal.AllocHGlobal(num);
		try
		{
			if (A(P_0.Handle, 60, num2, num, out var _) < 0)
			{
				throw new InvalidOperationException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eA());
			}
			A a2 = Marshal.PtrToStructure<A>(num2);
			return new H(P_0.Id, P_0.StartTime.ToUniversalTime().Ticks, image, Marshal.PtrToStringUni(a2.A, a2.A / 2) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d());
		}
		finally
		{
			Marshal.FreeHGlobal(num2);
		}
	}

	private static string[] A(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return Array.Empty<string>();
		}
		int count;
		nint A = I.A(P_0, out count);
		if (A == IntPtr.Zero)
		{
			return Array.Empty<string>();
		}
		try
		{
			return (from num in Enumerable.Range(0, count)
				select Marshal.PtrToStringUni(Marshal.ReadIntPtr(A, num * IntPtr.Size)) ?? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d()).ToArray();
		}
		finally
		{
			I.A(A);
		}
	}

	[DllImport("ntdll.dll", EntryPoint = "NtQueryInformationProcess")]
	private static extern int A(nint P_0, int P_1, nint P_2, int P_3, out int P_4);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "CommandLineToArgvW", SetLastError = true)]
	private static extern nint A(string P_0, out int P_1);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree")]
	private static extern nint A(nint P_0);
}
internal sealed class i(string folder) : IDisposable
{
	internal sealed class A(uint Volume, ulong Index, long Created) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly uint m_A;

		[CompilerGenerated]
		private readonly ulong m_A;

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

		public uint Volume
		{
			[CompilerGenerated]
			get
			{
				return this.Volume;
			}
			[CompilerGenerated]
			init
			{
				this.Volume = num;
			}
		}

		public ulong Index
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

		public long Created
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

		public A(uint Volume, ulong Index, long Created)
		{
			this.m_A = Volume;
			this.m_A = Index;
			this.m_A = Created;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hh());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hI());
			P_0.Append(Volume.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hi());
			P_0.Append(Index.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hJ());
			P_0.Append(Created.ToString());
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Volume)) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<uint>.Default.Equals(this.Volume, other.Volume) && EqualityComparer<ulong>.Default.Equals(this.m_A, other.m_A))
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
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out uint P_0, out ulong P_1, out long P_2)
		{
			P_0 = Volume;
			P_1 = Index;
			P_2 = Created;
		}
	}

	internal sealed class a(string Path, A File, int OwnerPid, long OwnerStarted) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly A m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public string Path
		{
			[CompilerGenerated]
			get
			{
				return this.Path;
			}
			[CompilerGenerated]
			init
			{
				this.Path = text;
			}
		}

		public A File
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a2;
			}
		}

		public int OwnerPid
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

		public long OwnerStarted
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

		public a(string Path, A File, int OwnerPid, long OwnerStarted)
		{
			this.m_A = Path;
			this.m_A = File;
			this.m_A = OwnerPid;
			this.m_A = OwnerStarted;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hj());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FL());
			P_0.Append((object?)Path);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hK());
			P_0.Append(File);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hk());
			P_0.Append(OwnerPid.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ES());
			P_0.Append(OwnerStarted.ToString());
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<i.A>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Path, other.Path) && EqualityComparer<i.A>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<long>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out A P_1, out int P_2, out long P_3)
		{
			P_0 = Path;
			P_1 = File;
			P_2 = OwnerPid;
			P_3 = OwnerStarted;
		}
	}

	private struct B
	{
		public uint A;

		public uint a;

		public uint B;

		public uint b;

		public uint C;

		public uint c;

		public uint D;

		public uint d;

		public uint E;

		public uint e;

		public uint F;

		public uint f;

		public uint G;
	}

	[CompilerGenerated]
	private string m_A = folder;

	internal static i A(string P_0, FileStream P_1)
	{
		string text = OfficeTemp.Create();
		try
		{
			using Process process = Process.GetCurrentProcess();
			a value = new a(Path.GetFullPath(P_0), A(P_1.SafeFileHandle), process.Id, process.StartTime.ToUniversalTime().Ticks);
			using FileStream fileStream = new FileStream(Path.Combine(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ea()), FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
			JsonSerializer.Serialize(fileStream, value);
			fileStream.Flush(flushToDisk: true);
			return new i(text);
		}
		catch
		{
			OfficeTemp.Delete(text);
			throw;
		}
	}

	internal static bool A(string P_0, long P_1)
	{
		string text = Path.Combine(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ea());
		if (!File.Exists(text))
		{
			return true;
		}
		try
		{
			if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != FileAttributes.None || new FileInfo(text).Length > 16384)
			{
				return false;
			}
			a a2 = JsonSerializer.Deserialize<a>(File.ReadAllText(text));
			if ((object)a2 == null || (object)a2.File == null || string.IsNullOrWhiteSpace(a2.Path) || a2.OwnerPid <= 0 || a2.OwnerStarted <= 0 || a2.OwnerStarted >= P_1)
			{
				return false;
			}
			if (OfficeRecovery.A(a2.OwnerPid, a2.OwnerStarted))
			{
				return false;
			}
			string fileName = Path.GetFileName(a2.Path);
			if (fileName.Length != 37 || fileName[0] != '.' || !fileName.EndsWith(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), StringComparison.OrdinalIgnoreCase) || !Guid.TryParseExact(fileName.Substring(1, 32), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L(), out var _) || !Path.IsPathFullyQualified(a2.Path))
			{
				return false;
			}
			using SafeFileHandle safeFileHandle = A(a2.Path, 65664u, 7u, IntPtr.Zero, 3u, 2097152u, IntPtr.Zero);
			if (safeFileHandle.IsInvalid)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if ((uint)(lastWin32Error - 2) <= 1u)
				{
					return true;
				}
				throw new Win32Exception(lastWin32Error);
			}
			if (!A(safeFileHandle, out var b2))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			if ((b2.A & 0x410) != 0 || A(safeFileHandle) != a2.File)
			{
				return true;
			}
			byte b3 = 1;
			if (!A(safeFileHandle, 4, ref b3, 1u))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException || ex is ArgumentException || ex is Win32Exception) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private static A A(SafeFileHandle P_0)
	{
		if (!A(P_0, out var b2))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return new A(b2.d, ((ulong)b2.f << 32) | b2.G, (long)(((ulong)b2.B << 32) | b2.a));
	}

	public void Dispose()
	{
		OfficeTemp.Delete(this.folder);
	}

	[DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandle", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool A(SafeFileHandle P_0, out B P_1);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateFileW", SetLastError = true)]
	private static extern SafeFileHandle A(string P_0, uint P_1, uint P_2, nint P_3, uint P_4, uint P_5, nint P_6);

	[DllImport("kernel32.dll", EntryPoint = "SetFileInformationByHandle", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool A(SafeFileHandle P_0, int P_1, ref byte P_2, uint P_3);
}

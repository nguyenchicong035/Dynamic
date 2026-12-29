using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;

namespace CBoard.Windows.Office.Jobs;

public static class OfficeTemp
{
	internal sealed class A(int Pid, long Started) : IEquatable<A>
	{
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
				return typeof(A);
			}
		}

		public int Pid
		{
			[CompilerGenerated]
			get
			{
				return this.Pid;
			}
			[CompilerGenerated]
			init
			{
				this.Pid = a;
			}
		}

		public long Started
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public A(int Pid, long Started)
		{
			this.m_A = Pid;
			this.m_A = Started;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hL());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EP());
			P_0.Append(Pid.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ep());
			P_0.Append(Started.ToString());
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Pid)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Pid, other.Pid))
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
		}

		[CompilerGenerated]
		public void A(out int P_0, out long P_1)
		{
			P_0 = Pid;
			P_1 = Started;
		}
	}

	[CompilerGenerated]
	private static class a
	{
		public static Func<int, long, bool> A;
	}

	[CompilerGenerated]
	private static string m_A = Path.Combine(Path.GetTempPath(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.el());

	internal const string a = "owner.json";

	internal static string Root
	{
		[CompilerGenerated]
		get
		{
			return OfficeTemp.m_A;
		}
		[CompilerGenerated]
		set
		{
			OfficeTemp.m_A = text;
		}
	}

	public static string Create()
	{
		Directory.CreateDirectory(Root);
		string text = Path.Combine(Root, Guid.NewGuid().ToString(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L()));
		A(text);
		Directory.CreateDirectory(text);
		try
		{
			using Process process = Process.GetCurrentProcess();
			using FileStream fileStream = new FileStream(Path.Combine(text, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ej()), FileMode.CreateNew, FileAccess.Write, FileShare.Read, 4096, FileOptions.WriteThrough);
			JsonSerializer.Serialize(fileStream, new A(process.Id, process.StartTime.ToUniversalTime().Ticks));
			fileStream.Flush(flushToDisk: true);
			return text;
		}
		catch
		{
			Delete(text);
			throw;
		}
	}

	public static void Delete(string folder)
	{
		string path = A(folder);
		if (Directory.Exists(path))
		{
			A(new DirectoryInfo(path));
		}
	}

	internal static void A(DateTime P_0, Func<int, long, bool>? P_1 = null)
	{
		if (!Directory.Exists(Root) || (File.GetAttributes(Root) & FileAttributes.ReparsePoint) != FileAttributes.None)
		{
			return;
		}
		foreach (DirectoryInfo item in new DirectoryInfo(Root).EnumerateDirectories())
		{
			if (!Guid.TryParseExact(item.Name, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.L(), out var _) || item.CreationTimeUtc >= P_0 || (item.Attributes & FileAttributes.ReparsePoint) != FileAttributes.None)
			{
				continue;
			}
			try
			{
				if (!A(item, P_1 ?? new Func<int, long, bool>(OfficeRecovery.A)) && i.A(item.FullName, P_0.Ticks))
				{
					Delete(item.FullName);
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private static bool A(DirectoryInfo P_0, Func<int, long, bool> P_1)
	{
		try
		{
			string text = Path.Combine(P_0.FullName, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ej());
			if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) == 0 && new FileInfo(text).Length <= 1024)
			{
				A a = JsonSerializer.Deserialize<A>(File.ReadAllText(text));
				if ((object)a != null && a.Pid > 0 && a.Started > 0)
				{
					return P_1(a.Pid, a.Started);
				}
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
		{
		}
		return P_0.CreationTimeUtc > DateTime.UtcNow.AddSeconds(-5.0);
	}

	private static string A(string P_0)
	{
		string text = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Root));
		string text2 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(P_0));
		if (!text2.StartsWith(text + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eK(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ek());
		}
		string path = text2;
		while (true)
		{
			if ((Directory.Exists(path) || File.Exists(path)) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != FileAttributes.None)
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eL(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ek());
			}
			if (string.Equals(path, text, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			path = Path.GetDirectoryName(path);
		}
		return text2;
	}

	private static void A(DirectoryInfo P_0)
	{
		foreach (FileSystemInfo item in P_0.EnumerateFileSystemInfos())
		{
			if (item is DirectoryInfo directoryInfo && (item.Attributes & FileAttributes.ReparsePoint) == 0)
			{
				A(directoryInfo);
				continue;
			}
			if ((item.Attributes & (FileAttributes.ReadOnly | FileAttributes.ReparsePoint)) == FileAttributes.ReadOnly)
			{
				item.Attributes &= ~FileAttributes.ReadOnly;
			}
			item.Delete();
		}
		P_0.Delete();
	}
}

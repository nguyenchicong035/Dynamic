using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public sealed class RemoteRoots
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<char, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<RemoteRoot, string> A;

		public static Comparison<FileSystemInfo> A;

		internal string A(RemoteRoot P_0)
		{
			return P_0.Id;
		}

		internal int A(FileSystemInfo P_0, FileSystemInfo P_1)
		{
			return string.CompareOrdinal(a(P_0), a(P_1));
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		public RemoteRoots A;

		internal bool A(FileSystemInfo P_0)
		{
			return string.CompareOrdinal(RemoteRoots.a(P_0), this.A) > 0;
		}

		internal RemoteEntry a(FileSystemInfo P_0)
		{
			if (!(P_0 is DirectoryInfo directoryInfo))
			{
				return new RemoteEntry(P_0.Name, Dir: false, ((FileInfo)P_0).Length, RemoteRoots.A(P_0.LastWriteTimeUtc), null);
			}
			return new RemoteEntry(P_0.Name, Dir: true, 0L, RemoteRoots.A(P_0.LastWriteTimeUtc), this.A.A(directoryInfo));
		}
	}

	public const string NotShared = "not_shared";

	public const string BadPath = "bad_path";

	public const string Hidden = "hidden";

	public const string Blocked = "blocked";

	public const string Missing = "missing";

	public const string Unreadable = "unreadable";

	public const string TooLarge = "too_large";

	public const string Empty = "empty";

	public const string NotAllowed = "not_allowed";

	public const int PageSize = 200;

	private const int m_A = 1000;

	private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EH(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eh(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EI(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ei(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EJ(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ej(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EK(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ek(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EL(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.El(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EM(),
		_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Em()
	};

	private static readonly char[] m_A = new char[8] { '\\', ':', '*', '?', '"', '<', '>', '|' };

	private static readonly EnumerationOptions m_A = new EnumerationOptions
	{
		AttributesToSkip = FileAttributes.None,
		IgnoreInaccessible = false
	};

	private readonly Dictionary<string, RemoteRoot> m_A;

	private readonly HashSet<string> m_a;

	public RemoteRoots(IEnumerable<RemoteRoot> roots, string ownData)
	{
		this.m_A = roots.ToDictionary<RemoteRoot, string>((RemoteRoot P_0) => P_0.Id, StringComparer.Ordinal);
		this.m_a = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = new string[5]
		{
			Environment.GetFolderPath(Environment.SpecialFolder.Windows),
			Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
			Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
			ownData
		};
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				this.m_a.Add(B(text));
			}
		}
	}

	public static bool IsDriveRoot(string path)
	{
		string fullPath = Path.GetFullPath(path);
		return string.Equals(Path.GetPathRoot(fullPath), fullPath, StringComparison.OrdinalIgnoreCase);
	}

	public RemoteResult<string> Resolve(string rootId, string relative)
	{
		if (!this.m_A.TryGetValue(rootId, out RemoteRoot value))
		{
			return RemoteResult<string>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dz());
		}
		string text = B(value.Path);
		if (!Directory.Exists(text))
		{
			return RemoteResult<string>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EA());
		}
		if (A(text))
		{
			return RemoteResult<string>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ea());
		}
		string text2 = text;
		string[] array = ((relative.Length == 0) ? Array.Empty<string>() : relative.Split('/'));
		foreach (string text3 in array)
		{
			if (!a(text3))
			{
				return RemoteResult<string>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EB());
			}
			string text4 = Path.Combine(text2, text3);
			if (!B(text4).StartsWith(text.TrimEnd('\\') + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eb(), StringComparison.OrdinalIgnoreCase))
			{
				return RemoteResult<string>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EB());
			}
			FileSystemInfo fileSystemInfo = (Directory.Exists(text4) ? ((FileSystemInfo)new DirectoryInfo(text4)) : ((FileSystemInfo)new FileInfo(text4)));
			if (!fileSystemInfo.Exists)
			{
				return RemoteResult<string>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EA());
			}
			string text5 = A(fileSystemInfo);
			if (text5 != null)
			{
				return RemoteResult<string>.Fail(text5);
			}
			text2 = text4;
		}
		return new RemoteResult<string>(text2, null);
	}

	public bool IsVisible(FileSystemInfo info)
	{
		return A(info) == null;
	}

	public RemoteResult<RemoteListing> List(string rootId, string relative, string after)
	{
		RemoteResult<string> remoteResult = Resolve(rootId, relative);
		if (remoteResult.Error != null)
		{
			return RemoteResult<RemoteListing>.Fail(remoteResult.Error);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(remoteResult.Value);
		if (!directoryInfo.Exists)
		{
			return RemoteResult<RemoteListing>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EA());
		}
		List<FileSystemInfo> list;
		try
		{
			list = directoryInfo.EnumerateFileSystemInfos(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EC(), RemoteRoots.m_A).Where(IsVisible).ToList();
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return RemoteResult<RemoteListing>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ec());
		}
		list.Sort((FileSystemInfo P_0, FileSystemInfo P_1) => string.CompareOrdinal(a(P_0), a(P_1)));
		int num = ((after.Length != 0) ? list.FindIndex((FileSystemInfo P_0) => string.CompareOrdinal(a(P_0), after) > 0) : 0);
		if (num < 0)
		{
			num = list.Count;
		}
		List<FileSystemInfo> list2 = list.Skip(num).Take(200).ToList();
		List<RemoteEntry> items = list2.Select((FileSystemInfo P_0) => (!(P_0 is DirectoryInfo directoryInfo2)) ? new RemoteEntry(P_0.Name, Dir: false, ((FileInfo)P_0).Length, A(P_0.LastWriteTimeUtc), null) : new RemoteEntry(P_0.Name, Dir: true, 0L, A(P_0.LastWriteTimeUtc), A(directoryInfo2))).ToList();
		object obj;
		if (num + list2.Count >= list.Count)
		{
			obj = null;
		}
		else
		{
			obj = a(list2[list2.Count - 1]);
		}
		string next = (string)obj;
		return new RemoteResult<RemoteListing>(new RemoteListing(items, list.Count, next), null);
	}

	public RemoteResult<RemoteFolder> Walk(string rootId, string relative, long limitBytes, CancellationToken token = default(CancellationToken))
	{
		RemoteResult<string> remoteResult = Resolve(rootId, relative);
		if (remoteResult.Error != null)
		{
			return RemoteResult<RemoteFolder>.Fail(remoteResult.Error);
		}
		string value = remoteResult.Value;
		if (!Directory.Exists(value))
		{
			return RemoteResult<RemoteFolder>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EA());
		}
		if (IsDriveRoot(value))
		{
			return RemoteResult<RemoteFolder>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ED());
		}
		long num = 0L;
		int num2 = 0;
		Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
		stack.Push(new DirectoryInfo(value));
		try
		{
			while (stack.Count > 0)
			{
				foreach (FileSystemInfo item2 in stack.Pop().EnumerateFileSystemInfos(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EC(), RemoteRoots.m_A))
				{
					token.ThrowIfCancellationRequested();
					if (!IsVisible(item2))
					{
						continue;
					}
					if (item2 is DirectoryInfo item)
					{
						stack.Push(item);
						continue;
					}
					num += ((FileInfo)item2).Length;
					num2++;
					if (num > limitBytes)
					{
						return RemoteResult<RemoteFolder>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ed());
					}
				}
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return RemoteResult<RemoteFolder>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ec());
		}
		if (num2 != 0)
		{
			return new RemoteResult<RemoteFolder>(new RemoteFolder(value, Path.GetFileName(value), num, num2), null);
		}
		return RemoteResult<RemoteFolder>.Fail(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EE());
	}

	private string? A(FileSystemInfo P_0)
	{
		if (P_0.Attributes.HasFlag(FileAttributes.ReparsePoint) && P_0.LinkTarget != null)
		{
			return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ea();
		}
		if ((P_0.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != FileAttributes.None)
		{
			return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ee();
		}
		if (!RemoteRoots.m_A.Contains(P_0.Name) && !A(P_0.FullName))
		{
			return null;
		}
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ea();
	}

	private bool A(string P_0)
	{
		return this.m_a.Contains(B(P_0));
	}

	private static bool a(string P_0)
	{
		int length = P_0.Length;
		if (length > 0 && length <= 255 && P_0 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF() && P_0 != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ef() && P_0.IndexOfAny(RemoteRoots.m_A) < 0 && !P_0.Any(char.IsControl) && !P_0.EndsWith('.'))
		{
			return !P_0.EndsWith(' ');
		}
		return false;
	}

	private int? A(DirectoryInfo P_0)
	{
		try
		{
			return P_0.EnumerateFileSystemInfos(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EC(), RemoteRoots.m_A).Where(IsVisible).Take(1000)
				.Count();
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static string a(FileSystemInfo P_0)
	{
		return ((P_0 is DirectoryInfo) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eg() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EG()) + P_0.Name.ToUpperInvariant();
	}

	private static long A(DateTime P_0)
	{
		return new DateTimeOffset(P_0, TimeSpan.Zero).ToUnixTimeMilliseconds();
	}

	private static string B(string P_0)
	{
		return Path.TrimEndingDirectorySeparator(Path.GetFullPath(P_0));
	}
}

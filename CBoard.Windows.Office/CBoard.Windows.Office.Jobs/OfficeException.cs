using System;
using System.Runtime.CompilerServices;

namespace CBoard.Windows.Office.Jobs;

public sealed class OfficeException : Exception
{
	[CompilerGenerated]
	private readonly OfficeErrorKind A;

	[CompilerGenerated]
	private readonly string? A;

	public OfficeErrorKind Kind
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
	}

	public string? FilePath
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
	}

	public OfficeException(OfficeErrorKind kind, string? filePath = null, Exception? inner = null, string? message = null)
	{
		this.A = kind;
		A = filePath;
		base._002Ector(message ?? kind.ToString(), inner);
	}
}

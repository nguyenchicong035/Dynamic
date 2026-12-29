using System;
using System.IO;

namespace CBoard.Windows.Office.Jobs;

public static class OfficeErrors
{
	public static OfficeErrorKind Classify(Exception exception)
	{
		if (!(exception is OfficeException { Kind: var kind }))
		{
			if (!(exception is OperationCanceledException))
			{
				if (!(exception is TimeoutException))
				{
					if (exception is IOException)
					{
						switch (exception.HResult)
						{
						case -2147024864:
						case -2147024863:
							return OfficeErrorKind.FileLocked;
						case -2147024857:
						case -2147024784:
							return OfficeErrorKind.DiskFull;
						}
					}
					else
					{
						if (exception is UnauthorizedAccessException)
						{
							return OfficeErrorKind.FileLocked;
						}
						if (exception is InvalidDataException)
						{
							return OfficeErrorKind.Damaged;
						}
					}
					return OfficeErrorKind.Unknown;
				}
				return OfficeErrorKind.Timeout;
			}
			return OfficeErrorKind.Cancelled;
		}
		return kind;
	}
}

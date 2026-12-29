using System;

namespace CBoard.Windows.Core.Diagnostics;

public sealed class NullCompanionLog : ICompanionLog
{
	public static readonly NullCompanionLog Instance = new NullCompanionLog();

	public void Info(string eventCode)
	{
	}

	public void Warn(string eventCode, Exception? exception = null)
	{
	}

	public void Error(string eventCode, Exception? exception = null)
	{
	}
}

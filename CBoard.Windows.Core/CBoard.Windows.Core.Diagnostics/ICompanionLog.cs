using System;

namespace CBoard.Windows.Core.Diagnostics;

public interface ICompanionLog
{
	void Info(string eventCode);

	void Warn(string eventCode, Exception? exception = null);

	void Error(string eventCode, Exception? exception = null);
}

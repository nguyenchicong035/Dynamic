using System;

namespace CBoard.Windows.Core.Handoff;

public sealed class ClipboardWriteException : Exception
{
	public ClipboardWriteException(string message, Exception? innerException = null)
		: base(message, innerException)
	{
	}
}

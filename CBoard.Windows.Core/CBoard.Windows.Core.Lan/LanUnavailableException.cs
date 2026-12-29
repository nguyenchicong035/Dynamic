using System;

namespace CBoard.Windows.Core.Lan;

public sealed class LanUnavailableException : InvalidOperationException
{
	public LanUnavailableException(string message)
		: base(message)
	{
	}
}

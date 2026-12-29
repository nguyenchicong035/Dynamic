using System;

namespace CBoard.Windows.Core.Island;

public sealed class HookInstallException : Exception
{
	public HookInstallException(string message, Exception? inner = null)
		: base(message, inner)
	{
	}
}

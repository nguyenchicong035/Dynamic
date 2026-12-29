using System;

namespace CBoard.Windows.Core.Island;

public sealed class IslandProtocolException : Exception
{
	public IslandProtocolException(string message)
		: base(message)
	{
	}
}

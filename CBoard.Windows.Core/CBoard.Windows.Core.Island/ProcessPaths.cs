using System;
using System.Text;
using a;

namespace CBoard.Windows.Core.Island;

public static class ProcessPaths
{
	public static string? TryGetImagePath(int processId)
	{
		nint num = O.A(4096, false, processId);
		if (num == IntPtr.Zero)
		{
			return null;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			int capacity = stringBuilder.Capacity;
			return O.A(num, 0, stringBuilder, ref capacity) ? stringBuilder.ToString(0, capacity) : null;
		}
		finally
		{
			O.A(num);
		}
	}
}

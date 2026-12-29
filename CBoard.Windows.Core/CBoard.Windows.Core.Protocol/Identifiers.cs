namespace CBoard.Windows.Core.Protocol;

public static class Identifiers
{
	public const int MaxLength = 128;

	public static bool IsValid(string? value)
	{
		if (string.IsNullOrEmpty(value) || value.Length > 128)
		{
			return false;
		}
		foreach (char c in value)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '_') ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}

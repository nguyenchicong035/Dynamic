using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public static class AgentIds
{
	public const string Claude = "claude";

	public const string Codex = "codex";

	public const string Antigravity = "antigravity";

	public static bool IsKnown(string? agent)
	{
		if (agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi() || agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ() || agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fo())
		{
			return true;
		}
		return false;
	}
}

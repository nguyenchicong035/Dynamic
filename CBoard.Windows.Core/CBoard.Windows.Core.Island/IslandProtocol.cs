using System;
using System.Security.Principal;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public static class IslandProtocol
{
	public const int Version = 1;

	public const int MaxMessageBytes = 524288;

	public const int MaxToolInputChars = 65536;

	public static readonly TimeSpan PermissionWait = TimeSpan.FromSeconds(570L);

	public const string HookMarkerArgument = "--cboard-island";

	public static string PipeName(string? userSid = null)
	{
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JA() + (userSid ?? WindowsIdentity.GetCurrent().User?.Value ?? Environment.UserName);
	}
}

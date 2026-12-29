using System;

namespace CBoard.Windows.Core.Lan;

public static class LanProtocol
{
	public const int DefaultPort = 47291;

	public const string ServiceType = "_cboard._tcp";

	public const string QrMode = "lan";

	public static readonly TimeSpan PairingLifetime = TimeSpan.FromSeconds(120L);

	public static readonly TimeSpan HandshakeTimeout = TimeSpan.FromSeconds(10L);

	public static readonly TimeSpan DeadAfter = TimeSpan.FromSeconds(30L);

	public const int MaxWrongClaimSecrets = 5;

	public const int MaxFrameBytes = 524288;

	public const int NonceLength = 32;

	public const int MaxHosts = 4;

	public const int MaxPendingConnections = 8;

	internal const string A = "cboard-lan-auth-key-v1";

	internal const string a = "cboard-lan-bonjour-v1|";
}

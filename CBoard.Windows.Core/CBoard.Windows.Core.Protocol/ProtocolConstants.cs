using System;

namespace CBoard.Windows.Core.Protocol;

public static class ProtocolConstants
{
	public const int Version = 1;

	public static readonly TimeSpan EventTtl = TimeSpan.FromSeconds(120L);

	public static readonly TimeSpan ClockSkewTolerance = TimeSpan.FromSeconds(300L);

	public static readonly TimeSpan DedupeRetention = TimeSpan.FromMinutes(10L);

	public const int DedupeCapacity = 512;

	public const int MaxTextUtf8Bytes = 65536;

	public const int MaxPlaintextJsonBytes = 393472;

	public const int PublicKeyLength = 65;

	public const int SymmetricKeyLength = 32;

	public const int PairingKeyLength = 32;

	public const int NonceLength = 12;

	public const int TagLength = 16;

	public const int MaxCiphertextLength = 393488;

	public const int MaxDisplayNameLength = 64;

	public const string PlaintextTypeText = "text/plain";

	public const string PairSaltPrefix = "cboard-pair-v1|";

	public const string ContentKeyInfo = "cboard-clipboard-content-key-v1";

	public const string KeyProofLabel = "cboard-pair-proof-v1";
}

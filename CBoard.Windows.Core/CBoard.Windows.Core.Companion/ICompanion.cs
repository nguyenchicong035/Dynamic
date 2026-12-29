using System;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Companion;

public interface ICompanion : IAsyncDisposable
{
	CompanionSnapshot Snapshot { get; }

	bool CanSendText { get; }

	event Action<CompanionSnapshot>? SnapshotChanged;

	event Action<string>? HandoffApplied;

	event Action? HandoffFailed;

	event Action<PairingFailure>? PairingFailed;

	event Action? PairRevoked;

	event Action<string>? PhoneReady;

	Task InitializeAsync(CancellationToken cancellationToken);

	Task StartPairingAsync(CancellationToken cancellationToken);

	Task CancelPairingAsync(CancellationToken cancellationToken);

	Task UnpairAsync(CancellationToken cancellationToken);

	void ForceReconnect();

	Task<bool> SendTextAsync(string text, CancellationToken cancellationToken);

	Task<bool> SendPremiumAsync(string? token, CancellationToken cancellationToken);
}

using System;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Lan;

public interface ILanSocket : IAsyncDisposable
{
	Task SendAsync(string json, CancellationToken cancellationToken);

	Task<string?> ReceiveAsync(CancellationToken cancellationToken);

	Task CloseAsync();
}

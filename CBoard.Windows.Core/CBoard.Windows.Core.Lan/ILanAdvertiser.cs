using System;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Lan;

public interface ILanAdvertiser : IAsyncDisposable
{
	Task StartAsync(string instanceName, int port, CancellationToken cancellationToken);

	Task StopAsync();
}

using System;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Lan;

public sealed class NullLanAdvertiser : ILanAdvertiser, IAsyncDisposable
{
	public Task StartAsync(string instanceName, int port, CancellationToken cancellationToken)
	{
		return Task.CompletedTask;
	}

	public Task StopAsync()
	{
		return Task.CompletedTask;
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}
}

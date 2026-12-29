using System;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Island;

public interface IPhoneAgentRunner : IAsyncDisposable
{
	event Action? TurnCompleted;

	event Action<int>? Exited;

	Task<string> StartAsync(string agent, string directory, string firstText, bool killOnClose, CancellationToken cancel);

	Task SendAsync(string text);

	Task InterruptAsync();

	Task EndAsync();
}

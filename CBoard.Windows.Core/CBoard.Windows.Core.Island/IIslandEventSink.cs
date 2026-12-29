using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Island;

public interface IIslandEventSink
{
	void OnEvent(HookMessage message);

	Task<PermissionReply> OnPermissionRequest(HookMessage message, CancellationToken cancellationToken);
}

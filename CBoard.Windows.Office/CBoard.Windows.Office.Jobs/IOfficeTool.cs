using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Office.Jobs;

public interface IOfficeTool
{
	string Id { get; }

	Task RunAsync(JobContext context, CancellationToken token);
}

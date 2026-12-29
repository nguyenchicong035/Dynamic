using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Handoff;

public interface IClipboardWriter
{
	Task WriteTextAsync(string text, CancellationToken cancellationToken);
}

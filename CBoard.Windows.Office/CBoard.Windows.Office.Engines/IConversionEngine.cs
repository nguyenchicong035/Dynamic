using System;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Office.Engines;

public interface IConversionEngine : IDisposable
{
	string Name { get; }

	bool CanConvert(string extension);

	Task ToPdfAsync(string input, string output, PdfConvertOptions options, CancellationToken token);

	Task ToOoxmlAsync(string input, string output, CancellationToken token);
}

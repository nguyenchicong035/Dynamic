using System.Collections.Generic;

namespace CBoard.Windows.Core.Lan;

public interface ILanAddressProvider
{
	IReadOnlyList<string> GetHosts();
}

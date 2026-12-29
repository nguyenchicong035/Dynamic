using System.Security.Cryptography;

namespace CBoard.Windows.Core.Storage;

public interface IDeviceKeyStore
{
	ECDiffieHellman GetOrCreate();

	void Delete();
}

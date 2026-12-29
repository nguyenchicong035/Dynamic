using CBoard.Windows.Core.Handoff;

namespace CBoard.Windows.Core.Storage;

public interface IPairingStore
{
	PairingState? Load();

	void Save(PairingState state);

	void Delete();
}

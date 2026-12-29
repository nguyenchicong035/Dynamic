namespace CBoard.Windows.Core.Lan;

public interface ILanPairingStore
{
	LanPairingState? Load();

	void Save(LanPairingState state);

	void Delete();
}

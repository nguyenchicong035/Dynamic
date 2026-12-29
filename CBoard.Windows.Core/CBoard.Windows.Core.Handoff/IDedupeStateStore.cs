namespace CBoard.Windows.Core.Handoff;

public interface IDedupeStateStore
{
	DedupeSnapshot? Load();

	void Save(DedupeSnapshot snapshot);

	void Delete();
}

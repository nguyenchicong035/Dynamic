using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Handoff;

namespace CBoard.Windows.Core.Storage;

public sealed class FileDedupeStateStore(LocalFiles files, ICompanionLog log, string fileName = "dedupe.json") : IDedupeStateStore
{
	[CompilerGenerated]
	private LocalFiles A = files;

	[CompilerGenerated]
	private ICompanionLog A = log;

	[CompilerGenerated]
	private string A = fileName;

	public DedupeSnapshot? Load()
	{
		byte[] array = this.files.ReadAllBytesOrNull(fileName);
		if (array == null)
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<DedupeSnapshot>(array);
		}
		catch (JsonException exception)
		{
			this.log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Km(), exception);
			return null;
		}
	}

	public void Save(DedupeSnapshot snapshot)
	{
		this.files.WriteAllBytesAtomic(fileName, JsonSerializer.SerializeToUtf8Bytes(snapshot));
	}

	public void Delete()
	{
		this.files.Delete(fileName);
	}
}

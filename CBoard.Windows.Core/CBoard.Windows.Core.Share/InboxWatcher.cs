using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Storage;

namespace CBoard.Windows.Core.Share;

public sealed class InboxWatcher(ShareClient share, Inbox inbox, Func<string, string> reserve, string unknownSender, ICompanionLog log, bool once = false) : IAsyncDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<SharedFile, bool> A;

		public static Func<SharedFile, bool> a;

		public static Func<SharedFile, LanFile> A;

		public static Func<SharedFile, bool> B;

		internal bool A(SharedFile P_0)
		{
			return !P_0.IsText;
		}

		internal bool a(SharedFile P_0)
		{
			return P_0.IsText;
		}

		internal LanFile B(SharedFile P_0)
		{
			return new LanFile(P_0.Name, P_0.Size);
		}

		internal bool b(SharedFile P_0)
		{
			return !P_0.IsText;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public LanFileOffer A;
	}

	[CompilerGenerated]
	private sealed class B
	{
		public long A;

		public a A;

		internal void A(long P_0)
		{
			this.A.A.A(this.A + P_0);
		}
	}

	[CompilerGenerated]
	private ShareClient m_A = share;

	[CompilerGenerated]
	private Inbox m_A = inbox;

	[CompilerGenerated]
	private Func<string, string> m_A = reserve;

	[CompilerGenerated]
	private string m_A = unknownSender;

	[CompilerGenerated]
	private ICompanionLog m_A = log;

	[CompilerGenerated]
	private bool m_A = once;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(2L);

	private static readonly TimeSpan m_a = TimeSpan.FromSeconds(10L);

	private static readonly TimeSpan m_B = TimeSpan.FromHours(3);

	private readonly CancellationTokenSource m_A = new CancellationTokenSource();

	private readonly HashSet<string> m_A = new HashSet<string>();

	private Task? m_A;

	private string? m_a;

	[CompilerGenerated]
	private Action<LanFileOffer>? m_A;

	[CompilerGenerated]
	private Action<string?>? m_A;

	public Inbox Inbox => this.inbox;

	public event Action<LanFileOffer>? OfferReceived
	{
		[CompilerGenerated]
		add
		{
			Action<LanFileOffer> action = this.m_A;
			Action<LanFileOffer> action2;
			do
			{
				action2 = action;
				Action<LanFileOffer> value2 = (Action<LanFileOffer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<LanFileOffer> action = this.m_A;
			Action<LanFileOffer> action2;
			do
			{
				action2 = action;
				Action<LanFileOffer> value2 = (Action<LanFileOffer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string?>? Uploading
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void Start()
	{
		if (this.m_A == null)
		{
			this.m_A = Task.Run(() => A(this.m_A.Token));
		}
	}

	public async ValueTask DisposeAsync()
	{
		await this.m_A.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (this.m_A != null)
		{
			await this.m_A.ConfigureAwait(continueOnCapturedContext: false);
		}
		this.m_A.Dispose();
	}

	private async Task A(CancellationToken P_0)
	{
		_ = 1;
		try
		{
			while (DateTimeOffset.UtcNow < this.inbox.ExpiresAt + InboxWatcher.m_B)
			{
				try
				{
					InboxState inboxState = await this.share.GetInboxAsync(this.inbox.Id, P_0).ConfigureAwait(continueOnCapturedContext: false);
					if ((object)inboxState == null)
					{
						break;
					}
					foreach (InboxBatch item in inboxState.Batches.Where((InboxBatch inboxBatch) => this.m_A.Add(inboxBatch.Id)))
					{
						A(item, P_0);
					}
					string text = ((inboxState.Pending > 0) ? inboxState.PendingFrom : null);
					if (text != this.m_a)
					{
						this.m_a = text;
						this.m_A?.Invoke(text);
					}
					if (this.once || (DateTimeOffset.UtcNow >= inboxState.ExpiresAt && inboxState.Pending == 0))
					{
						break;
					}
				}
				catch (ShareException exception)
				{
					this.log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lq(), exception);
				}
				await Task.Delay((DateTimeOffset.UtcNow < this.inbox.ExpiresAt) ? InboxWatcher.m_A : InboxWatcher.m_a, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async Task A(InboxBatch P_0, CancellationToken P_1)
	{
		string text = null;
		List<SharedFile> list = P_0.Files.Where((SharedFile sharedFile2) => !sharedFile2.IsText).ToList();
		try
		{
			SharedFile sharedFile = P_0.Files.FirstOrDefault((SharedFile sharedFile2) => sharedFile2.IsText);
			if ((object)sharedFile != null)
			{
				text = await this.share.ReadTextAsync(sharedFile.Url, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex) when (((ex is ShareException || ex is OperationCanceledException) ? 1 : 0) != 0)
		{
			this.log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LP(), ex);
			if (list.Count == 0)
			{
				return;
			}
		}
		LanFileOffer lanFileOffer = new LanFileOffer((P_0.From.Length > 0) ? P_0.From : this.unknownSender, list.Select((SharedFile sharedFile2) => new LanFile(sharedFile2.Name, sharedFile2.Size)).ToList(), viaQr: true)
		{
			Text = text
		};
		IReadOnlyList<string> readOnlyList = null;
		try
		{
			this.m_A?.Invoke(lanFileOffer);
			TimeSpan timeSpan = P_0.ExpiresAt - DateTimeOffset.UtcNow;
			if (await lanFileOffer.A((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero, P_1).ConfigureAwait(continueOnCapturedContext: false))
			{
				readOnlyList = await A(lanFileOffer, P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
				this.log.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lp());
			}
			await this.share.DropInboxBatchAsync(this.inbox.Id, P_0.Id, readOnlyList == null, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex2) when (((ex2 is ShareException || ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is OperationCanceledException) ? 1 : 0) != 0)
		{
			this.log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LQ(), ex2);
		}
		finally
		{
			lanFileOffer.A(readOnlyList);
		}
	}

	private async Task<IReadOnlyList<string>> A(LanFileOffer P_0, InboxBatch P_1, CancellationToken P_2)
	{
		List<string> list = new List<string>();
		long num = 0L;
		foreach (SharedFile item in P_1.Files.Where((SharedFile sharedFile) => !sharedFile.IsText))
		{
			string text = (P_0.Reserve ?? this.reserve)(item.Name);
			string text2 = text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kt();
			try
			{
				await using (FileStream destination = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
				{
					long A = num;
					await this.share.DownloadAsync(item.Url, destination, P_2, delegate(long num2)
					{
						P_0.A(A + num2);
					}).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (File.Exists(text))
				{
					text = (P_0.Reserve ?? this.reserve)(item.Name);
				}
				File.Move(text2, text);
				MarkOfTheWeb.Apply(text, item.Url);
				list.Add(text);
				num += item.Size;
			}
			catch
			{
				try
				{
					File.Delete(text2);
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
				throw;
			}
		}
		return list;
	}

	[CompilerGenerated]
	private Task? A()
	{
		return A(this.m_A.Token);
	}

	[CompilerGenerated]
	private bool A(InboxBatch P_0)
	{
		return this.m_A.Add(P_0.Id);
	}
}

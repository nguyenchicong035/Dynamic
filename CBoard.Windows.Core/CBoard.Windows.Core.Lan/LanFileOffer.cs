using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CBoard.Windows.Core.Lan;

public sealed class LanFileOffer
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<LanFile, long> A;

		internal long A(LanFile P_0)
		{
			return P_0.Size;
		}
	}

	private readonly TaskCompletionSource<bool> m_A = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly TaskCompletionSource<IReadOnlyList<string>?> m_A = new TaskCompletionSource<IReadOnlyList<string>>(TaskCreationOptions.RunContinuationsAsynchronously);

	private IProgress<double>? m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly bool a;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private readonly IReadOnlyList<LanFile> m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private Func<string, string>? m_A;

	public bool ViaQr
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public bool FromFriend
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public DateTimeOffset? ExpiresAt
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public string? SenderAvatar
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = value;
		}
	}

	public string? Text
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public string? Code
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
		[CompilerGenerated]
		init
		{
			this.B = value;
		}
	}

	public string? SenderId
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
		}
	}

	public string SenderName
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
	}

	public IReadOnlyList<LanFile> Files
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public long TotalBytes
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	internal Func<string, string>? Reserve
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = value;
		}
	}

	public event Action? Expired
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal LanFileOffer(string senderName, IReadOnlyList<LanFile> files, bool viaQr = false)
	{
		C = senderName;
		this.m_A = files;
		this.m_A = files.Sum((LanFile P_0) => P_0.Size);
		this.m_A = viaQr;
	}

	public static LanFileOffer ForCode(string senderName, string text, string code, DateTimeOffset expiresAt)
	{
		LanFileOffer obj = new LanFileOffer(senderName, Array.Empty<LanFile>())
		{
			Text = text,
			Code = code,
			ExpiresAt = expiresAt
		};
		obj.A();
		return obj;
	}

	internal async Task A()
	{
		TimeSpan timeSpan = (ExpiresAt ?? DateTimeOffset.UtcNow) - DateTimeOffset.UtcNow;
		await A((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		A(Array.Empty<string>());
	}

	public Task<IReadOnlyList<string>?> AcceptAsync(IProgress<double>? progress = null, Func<string, string>? reserve = null)
	{
		this.m_A = progress;
		Reserve = reserve;
		this.m_A.TrySetResult(result: true);
		return this.m_A.Task;
	}

	public void Decline()
	{
		this.m_A.TrySetResult(result: false);
	}

	internal async Task<bool> A(TimeSpan P_0, CancellationToken P_1)
	{
		try
		{
			return await this.m_A.Task.WaitAsync(P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (TimeoutException)
		{
			if (this.m_A.TrySetResult(result: false))
			{
				this.m_A?.Invoke();
			}
			return await this.m_A.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal void A(long P_0)
	{
		this.m_A?.Report((TotalBytes == 0L) ? 1.0 : ((double)P_0 / (double)TotalBytes));
	}

	internal void A(IReadOnlyList<string>? saved)
	{
		this.m_A.TrySetResult(result: false);
		this.m_A.TrySetResult(saved);
	}
}

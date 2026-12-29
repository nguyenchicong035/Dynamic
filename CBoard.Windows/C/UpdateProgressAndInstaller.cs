using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.Core.Diagnostics;
using Velopack;

namespace C;

internal sealed class I(bool Busy = false, h? Result = null, int? Progress = null) : IEquatable<I>
{
	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly h? m_A;

	[CompilerGenerated]
	private readonly int? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(I);
		}
	}

	public bool Busy
	{
		[CompilerGenerated]
		get
		{
			return this.Busy;
		}
		[CompilerGenerated]
		init
		{
			this.Busy = flag;
		}
	}

	public h? Result
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = h2;
		}
	}

	public int? Progress
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = num;
		}
	}

	public I(bool Busy = false, h? Result = null, int? Progress = null)
	{
		this.m_A = Busy;
		this.m_A = Result;
		this.m_A = Progress;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNG());
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
		if (A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool A(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNg());
		P_0.Append(Busy.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNH());
		P_0.Append(Result);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahB());
		P_0.Append(Progress.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(I? P_0, I? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(I? P_0, I? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Busy)) * -1521134295 + EqualityComparer<h>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as I);
	}

	[CompilerGenerated]
	public bool Equals(I? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.Busy, other.Busy) && EqualityComparer<h>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public I A()
	{
		return new I(this);
	}

	[CompilerGenerated]
	private I(I original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out bool P_0, out h? P_1, out int? P_2)
	{
		P_0 = Busy;
		P_1 = Result;
		P_2 = Progress;
	}
}
internal sealed class i
{
	private readonly UpdateManager? m_A;

	private readonly ICompanionLog m_A;

	private UpdateInfo? m_A;

	public i(string? feedUrl, ICompanionLog log)
	{
		this.m_A = log;
		if (string.IsNullOrWhiteSpace(feedUrl))
		{
			return;
		}
		try
		{
			UpdateManager updateManager = new UpdateManager(feedUrl);
			this.m_A = (updateManager.IsInstalled ? updateManager : null);
		}
		catch (Exception exception)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNh(), exception);
		}
	}

	public async Task<h> A()
	{
		if (this.m_A == null)
		{
			return new h(UpdateOutcome.NotInstalled);
		}
		try
		{
			this.m_A = await this.m_A.CheckForUpdatesAsync();
			return (this.m_A == null) ? new h(UpdateOutcome.UpToDate) : new h(UpdateOutcome.Available, this.m_A.TargetFullRelease.Version.ToString());
		}
		catch (Exception exception)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ass(), exception);
			return new h(UpdateOutcome.Failed);
		}
	}

	public async Task<bool> A(Action<int> P_0, Func<Task<bool>> P_1)
	{
		if (this.m_A == null || this.m_A == null)
		{
			return false;
		}
		try
		{
			await this.m_A.DownloadUpdatesAsync(this.m_A, P_0);
			if (!(await P_1()))
			{
				return false;
			}
			this.m_A.WaitExitThenApplyUpdates(this.m_A.TargetFullRelease, silent: false, restart: true, Array.Empty<string>());
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asT());
			return true;
		}
		catch (Exception exception)
		{
			this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ast(), exception);
			return false;
		}
	}
}

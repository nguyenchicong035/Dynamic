using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;

namespace CBoard.Windows.Office.Jobs;

public static class OfficeRecovery
{
	[CompilerGenerated]
	private sealed class A
	{
		public I A;

		internal void A()
		{
			OfficeRecovery.A(this.A);
		}
	}

	private static readonly object m_A = new object();

	[CompilerGenerated]
	private static I? m_A;

	internal static I? Processes
	{
		[CompilerGenerated]
		get
		{
			return OfficeRecovery.m_A;
		}
		[CompilerGenerated]
		set
		{
			OfficeRecovery.m_A = a;
		}
	}

	public static void Cleanup(string dataFolder)
	{
		A(A(dataFolder));
	}

	public static Task CleanupAsync(string dataFolder)
	{
		I A = OfficeRecovery.A(dataFolder);
		return Task.Run(delegate
		{
			OfficeRecovery.A(A);
		});
	}

	private static I A(string P_0)
	{
		lock (OfficeRecovery.m_A)
		{
			return Processes ?? (Processes = new I(Path.Combine(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Em())));
		}
	}

	private static void A(I P_0)
	{
		using Process process = Process.GetCurrentProcess();
		try
		{
			P_0.A(process.StartTime.ToUniversalTime().Ticks);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			OfficeTelemetry.Failure(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN(), OfficeErrors.Classify(ex));
		}
		try
		{
			OfficeTemp.A(process.StartTime.ToUniversalTime());
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			OfficeTelemetry.Failure(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.En(), OfficeErrors.Classify(ex2));
		}
	}

	internal static void A(Process P_0, string? profile = null)
	{
		try
		{
			Processes?.A(P_0, profile);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
		{
			OfficeTelemetry.Failure((profile == null) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO(), OfficeErrors.Classify(ex));
		}
	}

	internal static bool A(int P_0, long P_1)
	{
		try
		{
			using Process process = Process.GetProcessById(P_0);
			return process.StartTime.ToUniversalTime().Ticks == P_1;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		catch (Win32Exception)
		{
			return true;
		}
	}
}

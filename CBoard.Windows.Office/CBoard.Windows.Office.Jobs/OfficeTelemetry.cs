using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Jobs;

public static class OfficeTelemetry
{
	private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal)
	{
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ec(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eD(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ed(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eE(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ee(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eF(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ef(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eG(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eg(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eH(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eh(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eI(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ei(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eJ(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO(),
		_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.En()
	};

	[CompilerGenerated]
	private static Action<string>? m_A;

	public static event Action<string>? Emitted
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = OfficeTelemetry.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref OfficeTelemetry.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = OfficeTelemetry.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref OfficeTelemetry.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static void Failure(string tool, OfficeErrorKind kind)
	{
		a(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eb() + (OfficeTelemetry.m_A.Contains(tool) ? tool : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.En()) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@as() + (Enum.IsDefined(kind) ? kind : OfficeErrorKind.Unknown).ToString().ToLowerInvariant());
	}

	internal static void A(string P_0)
	{
		a(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eb() + ((P_0 == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EO()) ? P_0 : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN()) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eC());
	}

	private static void a(string P_0)
	{
		Action<string> action = OfficeTelemetry.m_A;
		if (action == null)
		{
			return;
		}
		Delegate[] invocationList = action.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			Action<string> action2 = (Action<string>)invocationList[i];
			try
			{
				action2(P_0);
			}
			catch
			{
			}
		}
	}
}

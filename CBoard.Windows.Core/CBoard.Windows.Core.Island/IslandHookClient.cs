using System;
using System.ComponentModel;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Island;

public static class IslandHookClient
{
	public static readonly TimeSpan ConnectTimeout = TimeSpan.FromMilliseconds(250L);

	public static PermissionReply? Send(HookMessage message, string pipeName, string expectedServerPath, TimeSpan permissionWait, CancellationToken cancellationToken = default(CancellationToken), Action<string>? trace = null)
	{
		try
		{
			using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF(), pipeName, PipeDirection.InOut, PipeOptions.CurrentUserOnly);
			namedPipeClientStream.Connect((int)ConnectTimeout.TotalMilliseconds);
			if (!A(namedPipeClientStream, expectedServerPath, trace))
			{
				return null;
			}
			byte[] bytes = o.A.GetBytes(message.ToJsonLine());
			if (bytes.Length > 524288)
			{
				return null;
			}
			namedPipeClientStream.Write(bytes);
			namedPipeClientStream.Flush();
			if (trace != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iV());
				defaultInterpolatedStringHandler.AppendFormatted(message.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iv());
				defaultInterpolatedStringHandler.AppendFormatted(bytes.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iW());
				trace(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (message.Kind != HookEventKind.PermissionRequest)
			{
				namedPipeClientStream.WaitForPipeDrain();
				return null;
			}
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			cancellationTokenSource.CancelAfter(permissionWait);
			return DecisionLine.Parse(n.A(namedPipeClientStream, 524288, cancellationTokenSource.Token).GetAwaiter().GetResult());
		}
		catch (Exception ex) when (((ex is IOException || ex is TimeoutException || ex is UnauthorizedAccessException || ex is OperationCanceledException || ex is IslandProtocolException || ex is Win32Exception) ? 1 : 0) != 0)
		{
			trace?.Invoke(ex.GetType().Name + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iw() + ex.Message);
			return null;
		}
	}

	private static bool A(NamedPipeClientStream P_0, string P_1, Action<string>? trace)
	{
		if (!O.A(P_0.SafePipeHandle, out var processId))
		{
			trace?.Invoke(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iX() + Marshal.GetLastWin32Error());
			return false;
		}
		string text = ProcessPaths.TryGetImagePath((int)processId);
		int num;
		if (text != null)
		{
			num = (string.Equals(Path.GetFullPath(text), Path.GetFullPath(P_1), StringComparison.OrdinalIgnoreCase) ? 1 : 0);
			if (num != 0)
			{
				goto IL_00aa;
			}
		}
		else
		{
			num = 0;
		}
		if (trace != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ix());
			defaultInterpolatedStringHandler.AppendFormatted(text ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iY());
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iy());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iZ());
			trace(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		goto IL_00aa;
		IL_00aa:
		return (byte)num != 0;
	}
}

using System;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public static class DecisionLine
{
	private const string A = "answer ";

	public static string ToLine(PermissionReply reply)
	{
		if ((object)reply != null)
		{
			string answers = reply.Answers;
			if (answers != null)
			{
				return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jm() + answers + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Eo();
			}
			switch (reply.Decision)
			{
			case PermissionDecision.Allow:
				return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JN();
			case PermissionDecision.Deny:
				return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jn();
			}
		}
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JO();
	}

	public static PermissionReply Parse(string? line)
	{
		string text = line?.Trim();
		if (text != null && text.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jm(), StringComparison.Ordinal))
		{
			return new PermissionReply(PermissionDecision.Allow, text.Substring(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Jm().Length));
		}
		PermissionDecision permissionDecision = ((!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gl())) ? ((text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GM()) ? PermissionDecision.Deny : PermissionDecision.AskInAgent) : PermissionDecision.Allow);
		return permissionDecision;
	}
}

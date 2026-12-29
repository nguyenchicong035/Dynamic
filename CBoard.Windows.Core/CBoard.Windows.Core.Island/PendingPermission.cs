using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Island;

public sealed class PendingPermission(string RequestId, string SessionId, string ProjectName, string ToolName, string ToolInput, bool ToolInputTruncated, long HostWindow, DateTimeOffset ReceivedAt, string? ToolInputJson = null) : IEquatable<PendingPermission>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly string? c;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PendingPermission);
		}
	}

	public string RequestId
	{
		[CompilerGenerated]
		get
		{
			return this.RequestId;
		}
		[CompilerGenerated]
		init
		{
			this.RequestId = value;
		}
	}

	public string SessionId
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public string ProjectName
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = value;
		}
	}

	public string ToolName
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

	public string ToolInput
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		init
		{
			C = value;
		}
	}

	public bool ToolInputTruncated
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

	public long HostWindow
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

	public DateTimeOffset ReceivedAt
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

	public string? ToolInputJson
	{
		[CompilerGenerated]
		get
		{
			return c;
		}
		[CompilerGenerated]
		init
		{
			c = value;
		}
	}

	public PendingPermission(string RequestId, string SessionId, string ProjectName, string ToolName, string ToolInput, bool ToolInputTruncated, long HostWindow, DateTimeOffset ReceivedAt, string? ToolInputJson = null)
	{
		this.m_A = RequestId;
		a = SessionId;
		B = ProjectName;
		b = ToolName;
		C = ToolInput;
		this.m_A = ToolInputTruncated;
		this.m_A = HostWindow;
		this.m_A = ReceivedAt;
		c = ToolInputJson;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gu());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GV());
		P_0.Append((object?)RequestId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gv());
		P_0.Append((object?)SessionId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gq());
		P_0.Append((object?)ProjectName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GW());
		P_0.Append((object?)ToolName);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gw());
		P_0.Append((object?)ToolInput);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GX());
		P_0.Append(ToolInputTruncated.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gr());
		P_0.Append(HostWindow.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Gx());
		P_0.Append(ReceivedAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GY());
		P_0.Append((object?)ToolInputJson);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PendingPermission? left, PendingPermission? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PendingPermission? left, PendingPermission? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.RequestId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PendingPermission);
	}

	[CompilerGenerated]
	public bool Equals(PendingPermission? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.RequestId, other.RequestId) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<string>.Default.Equals(c, other.c);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PendingPermission(PendingPermission original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
		C = original.C;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		c = original.c;
	}

	[CompilerGenerated]
	public void Deconstruct(out string RequestId, out string SessionId, out string ProjectName, out string ToolName, out string ToolInput, out bool ToolInputTruncated, out long HostWindow, out DateTimeOffset ReceivedAt, out string? ToolInputJson)
	{
		RequestId = this.RequestId;
		SessionId = this.SessionId;
		ProjectName = this.ProjectName;
		ToolName = this.ToolName;
		ToolInput = this.ToolInput;
		ToolInputTruncated = this.ToolInputTruncated;
		HostWindow = this.HostWindow;
		ReceivedAt = this.ReceivedAt;
		ToolInputJson = this.ToolInputJson;
	}
}

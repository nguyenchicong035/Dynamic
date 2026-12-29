using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Protocol;

public sealed class AckFrame(string MessageId, AckStatus Status, DiscardReason? Reason = null) : IEquatable<AckFrame>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly AckStatus m_A;

	[CompilerGenerated]
	private readonly DiscardReason? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AckFrame);
		}
	}

	public string MessageId
	{
		[CompilerGenerated]
		get
		{
			return this.MessageId;
		}
		[CompilerGenerated]
		init
		{
			this.MessageId = value;
		}
	}

	public AckStatus Status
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

	public DiscardReason? Reason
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

	public AckFrame(string MessageId, AckStatus Status, DiscardReason? Reason = null)
	{
		this.m_A = MessageId;
		this.m_A = Status;
		this.m_A = Reason;
		base._002Ector();
	}

	public static AckFrame Applied(string messageId)
	{
		return new AckFrame(messageId, AckStatus.Applied);
	}

	public static AckFrame Discarded(string messageId, DiscardReason reason)
	{
		return new AckFrame(messageId, AckStatus.Discarded, reason);
	}

	public string ToJson()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream))
		{
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eC());
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Er(), MessageId);
			utf8JsonWriter.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bA(), (Status == AckStatus.Applied) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eD() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ec());
			DiscardReason? reason = Reason;
			if (reason.HasValue)
			{
				DiscardReason valueOrDefault = reason.GetValueOrDefault();
				Utf8JsonWriter utf8JsonWriter2 = utf8JsonWriter;
				utf8JsonWriter2.WriteString(value: valueOrDefault switch
				{
					DiscardReason.Expired => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ed(), 
					DiscardReason.Superseded => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eE(), 
					_ => _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ee(), 
				}, propertyName: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eF());
			}
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ef());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eG());
		P_0.Append((object?)MessageId);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BO());
		P_0.Append(Status.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eg());
		P_0.Append(Reason.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AckFrame? left, AckFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AckFrame? left, AckFrame? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.MessageId)) * -1521134295 + EqualityComparer<AckStatus>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DiscardReason?>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AckFrame);
	}

	[CompilerGenerated]
	public bool Equals(AckFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.MessageId, other.MessageId) && EqualityComparer<AckStatus>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<DiscardReason?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AckFrame(AckFrame original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string MessageId, out AckStatus Status, out DiscardReason? Reason)
	{
		MessageId = this.MessageId;
		Status = this.Status;
		Reason = this.Reason;
	}
}

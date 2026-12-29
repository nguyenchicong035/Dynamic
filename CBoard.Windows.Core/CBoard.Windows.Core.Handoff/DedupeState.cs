using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Handoff;

public sealed class DedupeState
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<KeyValuePair<string, DateTimeOffset>, DateTimeOffset> A;

		public static Func<KeyValuePair<string, DateTimeOffset>, DedupeEntry> A;

		internal DateTimeOffset A(KeyValuePair<string, DateTimeOffset> P_0)
		{
			return P_0.Value;
		}

		internal DedupeEntry a(KeyValuePair<string, DateTimeOffset> P_0)
		{
			return new DedupeEntry(P_0.Key, P_0.Value);
		}
	}

	private readonly Dictionary<string, DateTimeOffset> m_A = new Dictionary<string, DateTimeOffset>(StringComparer.Ordinal);

	[CompilerGenerated]
	private long m_A;

	public long LastAppliedCreatedAtMs
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = a;
		}
	}

	public int Count => this.m_A.Count;

	public bool Contains(string messageId)
	{
		return this.m_A.ContainsKey(messageId);
	}

	public void RecordApplied(string messageId, long createdAtMs, DateTimeOffset now)
	{
		this.m_A[messageId] = now;
		LastAppliedCreatedAtMs = Math.Max(LastAppliedCreatedAtMs, createdAtMs);
		Prune(now);
	}

	public void Prune(DateTimeOffset now)
	{
		DateTimeOffset dateTimeOffset = now - ProtocolConstants.DedupeRetention;
		string key;
		DateTimeOffset value;
		foreach (KeyValuePair<string, DateTimeOffset> item in this.m_A.ToList())
		{
			item.Deconstruct(out key, out value);
			string key2 = key;
			if (value < dateTimeOffset)
			{
				this.m_A.Remove(key2);
			}
		}
		if (this.m_A.Count <= 512)
		{
			return;
		}
		foreach (KeyValuePair<string, DateTimeOffset> item2 in this.m_A.OrderBy<KeyValuePair<string, DateTimeOffset>, DateTimeOffset>((KeyValuePair<string, DateTimeOffset> P_0) => P_0.Value).Take(this.m_A.Count - 512).ToList())
		{
			item2.Deconstruct(out key, out value);
			string key3 = key;
			this.m_A.Remove(key3);
		}
	}

	public void Reset()
	{
		this.m_A.Clear();
		LastAppliedCreatedAtMs = 0L;
	}

	public DedupeSnapshot ToSnapshot()
	{
		return new DedupeSnapshot(LastAppliedCreatedAtMs, this.m_A.Select<KeyValuePair<string, DateTimeOffset>, DedupeEntry>((KeyValuePair<string, DateTimeOffset> P_0) => new DedupeEntry(P_0.Key, P_0.Value)).ToList());
	}

	public static DedupeState FromSnapshot(DedupeSnapshot? snapshot, DateTimeOffset now)
	{
		DedupeState dedupeState = new DedupeState();
		if ((object)snapshot == null)
		{
			return dedupeState;
		}
		dedupeState.LastAppliedCreatedAtMs = snapshot.LastAppliedCreatedAtMs;
		foreach (DedupeEntry item in snapshot.Entries ?? Array.Empty<DedupeEntry>())
		{
			if (Identifiers.IsValid(item.MessageId))
			{
				dedupeState.m_A[item.MessageId] = item.AppliedAt;
			}
		}
		dedupeState.Prune(now);
		return dedupeState;
	}
}

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Handoff;

public sealed class MessageProcessor(IClipboardWriter clipboard, DedupeState dedupe, IDedupeStateStore dedupeStore, TimeProvider time, ICompanionLog log)
{
	[CompilerGenerated]
	private IClipboardWriter m_A = clipboard;

	[CompilerGenerated]
	private DedupeState m_A = dedupe;

	[CompilerGenerated]
	private IDedupeStateStore m_A = dedupeStore;

	[CompilerGenerated]
	private TimeProvider m_A = time;

	[CompilerGenerated]
	private ICompanionLog m_A = log;

	public async Task<HandoffResult> ProcessAsync(MessageFrame frame, PairingState pairing, CancellationToken cancellationToken)
	{
		ClipboardEnvelope envelope = frame.Envelope;
		string messageId = envelope.MessageId;
		if (envelope.Version != 1 || envelope.PairId != pairing.PairId || envelope.SenderDeviceId != pairing.SenderDeviceId)
		{
			return A(messageId, DiscardReason.Invalid, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ou());
		}
		long num = envelope.ExpiresAtMs - envelope.CreatedAtMs;
		if (num <= 0 || num > (long)ProtocolConstants.EventTtl.TotalMilliseconds)
		{
			return A(messageId, DiscardReason.Invalid, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OV());
		}
		if (frame.ServerNowMs - frame.ReceivedAtMs > (long)ProtocolConstants.EventTtl.TotalMilliseconds)
		{
			return A(messageId, DiscardReason.Expired, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ov());
		}
		long num2 = this.time.GetUtcNow().ToUnixTimeMilliseconds();
		long num3 = (long)ProtocolConstants.ClockSkewTolerance.TotalMilliseconds;
		if (envelope.ExpiresAtMs + num3 < num2)
		{
			return A(messageId, DiscardReason.Expired, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OW());
		}
		if (envelope.CreatedAtMs > num2 + num3)
		{
			return A(messageId, DiscardReason.Invalid, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ow());
		}
		if (this.dedupe.Contains(messageId))
		{
			this.log.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OX());
			return new HandoffResult(HandoffOutcome.Duplicate, AckFrame.Applied(messageId));
		}
		if (envelope.CreatedAtMs < this.dedupe.LastAppliedCreatedAtMs)
		{
			return A(messageId, DiscardReason.Superseded, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ox());
		}
		byte[] array = null;
		string text;
		try
		{
			array = MessageCrypto.Decrypt(pairing.ContentKey, envelope);
			text = ClipboardPlaintext.Parse(array);
		}
		catch (CryptographicException)
		{
			return A(messageId, DiscardReason.Invalid, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OY());
		}
		catch (ProtocolException)
		{
			return A(messageId, DiscardReason.Invalid, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oy());
		}
		finally
		{
			if (array != null)
			{
				CryptographicOperations.ZeroMemory(array);
			}
		}
		try
		{
			await this.clipboard.WriteTextAsync(text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (ClipboardWriteException exception)
		{
			this.log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OZ(), exception);
			return new HandoffResult(HandoffOutcome.Failed, null);
		}
		this.dedupe.RecordApplied(messageId, envelope.CreatedAtMs, this.time.GetUtcNow());
		try
		{
			this.dedupeStore.Save(this.dedupe.ToSnapshot());
		}
		catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			this.log.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oz(), ex3);
		}
		this.log.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oA());
		return new HandoffResult(HandoffOutcome.Applied, AckFrame.Applied(messageId));
	}

	private HandoffResult A(string P_0, DiscardReason P_1, string P_2)
	{
		this.log.Info(P_2);
		return new HandoffResult(HandoffOutcome.Discarded, AckFrame.Discarded(P_0, P_1), P_1);
	}
}

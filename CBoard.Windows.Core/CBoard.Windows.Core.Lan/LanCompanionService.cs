using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Companion;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Handoff;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Lan;

public sealed class LanCompanionService : ICompanion, IAsyncDisposable
{
	private sealed class A(ILanSocket socket, LanPairingState pairing)
	{
		[CompilerGenerated]
		private readonly ILanSocket A = socket;

		[CompilerGenerated]
		private readonly LanPairingState A = pairing;

		public ILanSocket Socket
		{
			[CompilerGenerated]
			get
			{
				return this.socket;
			}
		}

		public LanPairingState Pairing
		{
			[CompilerGenerated]
			get
			{
				return pairing;
			}
		}
	}

	private sealed class a(ECDiffieHellman receiverKey, LanQrPayload qr) : IDisposable
	{
		[CompilerGenerated]
		private readonly ECDiffieHellman A = receiverKey;

		[CompilerGenerated]
		private readonly LanQrPayload A = qr;

		[CompilerGenerated]
		private int A;

		public ECDiffieHellman ReceiverKey
		{
			[CompilerGenerated]
			get
			{
				return this.receiverKey;
			}
		}

		public LanQrPayload Qr
		{
			[CompilerGenerated]
			get
			{
				return this.qr;
			}
		}

		public int WrongSecrets
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = a;
			}
		}

		public void Dispose()
		{
			ReceiverKey.Dispose();
			CryptographicOperations.ZeroMemory(Qr.PairingKey);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public LanCompanionService A;

		public a A;

		internal void A(object? P_0)
		{
			P_0 = this.A.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public string A;

		public int A;

		public LanCompanionService A;

		internal async Task? A()
		{
			_ = 1;
			try
			{
				if (this.A == null || this.A == 0)
				{
					await this.A.m_A.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await this.A.m_A.StartAsync(LanCrypto.BonjourInstanceName(this.A), this.A, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception exception)
			{
				this.A.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Pe(), exception);
			}
		}
	}

	private readonly LanOptions m_A;

	private readonly ILanAddressProvider m_A;

	private readonly ILanAdvertiser m_A;

	private readonly ILanPairingStore m_A;

	private readonly IDedupeStateStore m_A;

	private readonly TimeProvider m_A;

	private readonly ICompanionLog m_A;

	private readonly DedupeState m_A;

	private readonly MessageProcessor m_A;

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim m_a = new SemaphoreSlim(1, 1);

	private readonly object m_A = new object();

	private LanWebSocketServer? m_A;

	private LanPairingState? m_A;

	private a? m_A;

	private A? m_A;

	private ITimer? m_A;

	private PairingFailure? m_A;

	private bool m_A;

	private bool m_a;

	private bool m_B;

	[CompilerGenerated]
	private Action<CompanionSnapshot>? m_A;

	[CompilerGenerated]
	private Action<string>? m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action<PairingFailure>? m_A;

	[CompilerGenerated]
	private Action? m_a;

	[CompilerGenerated]
	private Action<string>? m_a;

	[CompilerGenerated]
	private CompanionSnapshot m_A = new CompanionSnapshot(CompanionMode.Unpaired, ConnectionStatus.Disconnected, null, null, null, LastHandoffFailed: false);

	public CompanionSnapshot Snapshot
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = companionSnapshot;
		}
	}

	public bool CanSendText => Volatile.Read(in this.m_A) != null;

	public int Port => this.m_A?.Port ?? 0;

	public event Action<CompanionSnapshot>? SnapshotChanged
	{
		[CompilerGenerated]
		add
		{
			Action<CompanionSnapshot> action = this.m_A;
			Action<CompanionSnapshot> action2;
			do
			{
				action2 = action;
				Action<CompanionSnapshot> value2 = (Action<CompanionSnapshot>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CompanionSnapshot> action = this.m_A;
			Action<CompanionSnapshot> action2;
			do
			{
				action2 = action;
				Action<CompanionSnapshot> value2 = (Action<CompanionSnapshot>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? HandoffApplied
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? HandoffFailed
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

	public event Action<PairingFailure>? PairingFailed
	{
		[CompilerGenerated]
		add
		{
			Action<PairingFailure> action = this.m_A;
			Action<PairingFailure> action2;
			do
			{
				action2 = action;
				Action<PairingFailure> value2 = (Action<PairingFailure>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PairingFailure> action = this.m_A;
			Action<PairingFailure> action2;
			do
			{
				action2 = action;
				Action<PairingFailure> value2 = (Action<PairingFailure>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? PairRevoked
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_a;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_a;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? PhoneReady
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public LanCompanionService(LanOptions options, ILanAddressProvider addresses, ILanAdvertiser advertiser, ILanPairingStore pairingStore, IDedupeStateStore dedupeStore, IClipboardWriter clipboard, TimeProvider time, ICompanionLog log)
	{
		this.m_A = options;
		this.m_A = addresses;
		this.m_A = advertiser;
		this.m_A = pairingStore;
		this.m_A = dedupeStore;
		this.m_A = time;
		this.m_A = log;
		this.m_A = DedupeState.FromSnapshot(dedupeStore.Load(), time.GetUtcNow());
		this.m_A = new MessageProcessor(clipboard, this.m_A, dedupeStore, time, log);
	}

	public async Task InitializeAsync(CancellationToken cancellationToken)
	{
		await this.m_A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			this.m_A = this.m_A.Load();
			try
			{
				this.m_A = LanWebSocketServer.Start(this.m_A.BindAddress ?? IPAddress.Any, this.m_A.PreferredPort, A, this.m_A);
				this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oi());
			}
			catch (LanUnavailableException exception)
			{
				this.m_A.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oJ(), exception);
			}
			B();
			b();
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public async Task<LanQrPayload> StartPairingAsync(CancellationToken cancellationToken)
	{
		await this.m_A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (this.m_A == null)
			{
				throw new LanUnavailableException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oP());
			}
			IReadOnlyList<string> hosts = this.m_A.GetHosts();
			if (hosts.Count == 0)
			{
				throw new LanUnavailableException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.op());
			}
			a();
			this.m_A = null;
			this.m_a = false;
			ECDiffieHellman eCDiffieHellman = P256Keys.Generate();
			byte[] pairingKey = PairingCrypto.GeneratePairingKey();
			string pairId = Base64Url.Encode(RandomNumberGenerator.GetBytes(16));
			string claimSecret = Base64Url.Encode(RandomNumberGenerator.GetBytes(32));
			DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds((this.m_A.GetUtcNow() + LanProtocol.PairingLifetime).ToUnixTimeSeconds());
			LanQrPayload lanQrPayload = new LanQrPayload(pairId, Base64Url.Encode(RandomNumberGenerator.GetBytes(16)), hosts, this.m_A.HostName, this.m_A.Port, claimSecret, pairingKey, P256Keys.ExportPublicKeyX963(eCDiffieHellman), this.m_A.DeviceDisplayName, dateTimeOffset);
			a A = new a(eCDiffieHellman, lanQrPayload);
			this.m_A = A;
			this.m_A = this.m_A.CreateTimer(delegate(object? P_0)
			{
				P_0 = this.A(A);
			}, null, dateTimeOffset - this.m_A.GetUtcNow(), Timeout.InfiniteTimeSpan);
			this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oQ());
			B();
			b();
			return lanQrPayload;
		}
		finally
		{
			this.m_A.Release();
		}
	}

	private async Task A(CancellationToken P_0)
	{
		await StartPairingAsync(P_0).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task ICompanion.StartPairingAsync(CancellationToken P_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		return this.A(P_0);
	}

	public async Task CancelPairingAsync(CancellationToken cancellationToken)
	{
		await this.m_A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			a();
			this.m_A = null;
			B();
			b();
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public async Task UnpairAsync(CancellationToken cancellationToken)
	{
		await this.m_A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		A a;
		try
		{
			a = A();
			B();
			b();
		}
		finally
		{
			this.m_A.Release();
		}
		if (a != null)
		{
			await A(a, LanFrameWriter.Unpaired(), CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			await a.Socket.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public void ForceReconnect()
	{
		b();
	}

	public async Task<bool> SendTextAsync(string text, CancellationToken cancellationToken)
	{
		A a = Volatile.Read(in this.m_A);
		LanPairingState lanPairingState = this.m_A;
		if (a == null || (object)lanPairingState == null)
		{
			return false;
		}
		try
		{
			long num = this.m_A.GetUtcNow().ToUnixTimeMilliseconds();
			byte[] array = ClipboardPlaintext.Serialize(text);
			ClipboardEnvelope envelope = MessageCrypto.Encrypt(lanPairingState.ContentKey, lanPairingState.PairId, Guid.NewGuid().ToString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.om()), lanPairingState.ReceiverDeviceId, num, num + (long)ProtocolConstants.EventTtl.TotalMilliseconds, array);
			CryptographicOperations.ZeroMemory(array);
			await a.Socket.SendAsync(LanFrameWriter.Message(envelope), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oN());
			return true;
		}
		catch (Exception ex) when (((ex is ProtocolException || ex is CryptographicException || ex is WebSocketException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is IOException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oM(), ex);
			return false;
		}
	}

	public async Task<bool> SendPremiumAsync(string? token, CancellationToken cancellationToken)
	{
		A a = Volatile.Read(in this.m_A);
		if (a == null)
		{
			return false;
		}
		try
		{
			await a.Socket.SendAsync(LanFrameWriter.Premium(token), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			this.m_A.Info((token == null) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ol() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oL());
			return true;
		}
		catch (Exception ex) when (((ex is WebSocketException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is IOException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oM(), ex);
			return false;
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!this.m_B)
		{
			this.m_B = true;
			await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			A a;
			try
			{
				this.a();
				a = Interlocked.Exchange(ref this.m_A, null);
			}
			finally
			{
				this.m_A.Release();
			}
			if (a != null)
			{
				await A(a, LanFrameWriter.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.of()), CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				await a.Socket.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			if (this.m_A != null)
			{
				await this.m_A.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			await this.m_A.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task A(ILanSocket P_0, CancellationToken P_1)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
		cancellationTokenSource.CancelAfter(LanProtocol.HandshakeTimeout);
		string text = await P_0.ReceiveAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		if (text == null)
		{
			return;
		}
		LanClientFrame lanClientFrame = LanFrameParser.Parse(text);
		if (!(lanClientFrame is PairClaimFrame pairClaimFrame))
		{
			if (lanClientFrame is HelloFrame helloFrame)
			{
				A a = await A(P_0, helloFrame, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (a != null)
				{
					await A(a, P_1).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oj());
			}
		}
		else
		{
			await A(P_0, pairClaimFrame, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task A(ILanSocket P_0, PairClaimFrame P_1, CancellationToken P_2)
	{
		LanPairingState lanPairingState = null;
		string text = null;
		byte[] array = null;
		PairingFailure? pairingFailure = null;
		A a = null;
		await this.m_A.WaitAsync(P_2).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			a a2 = this.m_A;
			DateTimeOffset utcNow = this.m_A.GetUtcNow();
			if (a2 == null || a2.Qr.PairId != P_1.PairId || a2.Qr.ExpiresAt <= utcNow)
			{
				text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ed();
			}
			else if (!LanCrypto.Equal(Encoding.UTF8.GetBytes(a2.Qr.ClaimSecret), Encoding.UTF8.GetBytes(P_1.ClaimSecret)))
			{
				text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.og();
				if (++a2.WrongSecrets >= 5)
				{
					this.a();
					this.m_A = PairingFailure.Expired;
					pairingFailure = PairingFailure.Expired;
					B();
					b();
				}
			}
			else
			{
				(lanPairingState, array, text) = A(a2, P_1, utcNow);
				if ((object)lanPairingState == null && text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.my())
				{
					this.a();
					this.m_A = PairingFailure.VerificationFailed;
					pairingFailure = PairingFailure.VerificationFailed;
					B();
					b();
				}
				else if ((object)lanPairingState != null)
				{
					a = A();
					this.a();
					this.m_A.Save(lanPairingState);
					this.m_A = lanPairingState;
					this.m_A = null;
					this.m_a = false;
					this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oH());
					B();
					b();
				}
			}
		}
		finally
		{
			this.m_A.Release();
		}
		if (a != null)
		{
			await a.Socket.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		if (pairingFailure.HasValue)
		{
			PairingFailure valueOrDefault = pairingFailure.GetValueOrDefault();
			this.m_A?.Invoke(valueOrDefault);
		}
		if ((object)lanPairingState == null)
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oh());
			await P_0.SendAsync(LanFrameWriter.PairRejected(text ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mZ()), P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await P_0.SendAsync(LanFrameWriter.PairAccepted(this.m_A.DeviceDisplayName, array), P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static (LanPairingState? State, byte[]? AcceptedMac, string? Rejection) A(a P_0, PairClaimFrame P_1, DateTimeOffset P_2)
	{
		LanQrPayload qr = P_0.Qr;
		byte[] array = PairingCrypto.BuildProofTranscript(qr.PairId, P_1.SenderDeviceId, qr.ReceiverPublicKey, P_1.SenderPublicKey);
		if (!PairingCrypto.VerifyKeyProof(qr.PairingKey, array, P_1.SenderKeyProof))
		{
			return (State: null, AcceptedMac: null, Rejection: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.my());
		}
		byte[] array2;
		try
		{
			array2 = PairingCrypto.DeriveContentKey(P_0.ReceiverKey, P_1.SenderPublicKey, qr.PairId, qr.PairingKey);
		}
		catch (CryptographicException)
		{
			return (State: null, AcceptedMac: null, Rejection: _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mZ());
		}
		return (State: new LanPairingState(qr.PairId, P_1.SenderDeviceId, qr.ReceiverDeviceId, string.IsNullOrWhiteSpace(P_1.SenderDisplayName) ? string.Empty : P_1.SenderDisplayName, array2, P_2), AcceptedMac: LanCrypto.AcceptedMac(LanCrypto.DeriveAuthKey(array2), qr.PairId, P_1.SenderDeviceId), Rejection: null);
	}

	private async Task<A?> A(ILanSocket P_0, HelloFrame P_1, CancellationToken P_2)
	{
		LanPairingState lanPairingState = this.m_A;
		if ((object)lanPairingState == null || lanPairingState.PairId != P_1.PairId || lanPairingState.SenderDeviceId != P_1.SenderDeviceId)
		{
			await P_0.SendAsync(LanFrameWriter.Error(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oe()), P_2).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		byte[] array = LanCrypto.DeriveAuthKey(lanPairingState.ContentKey);
		byte[] array2 = LanCrypto.RandomNonce();
		byte[] array3 = LanCrypto.ServerMac(array, lanPairingState.PairId, P_1.ClientNonce, array2);
		await P_0.SendAsync(LanFrameWriter.Challenge(array2, array3), P_2).ConfigureAwait(continueOnCapturedContext: false);
		string text = await P_0.ReceiveAsync(P_2).ConfigureAwait(continueOnCapturedContext: false);
		if (text == null || !(LanFrameParser.Parse(text) is AuthFrame authFrame) || !LanCrypto.Equal(LanCrypto.ClientMac(array, lanPairingState.PairId, P_1.ClientNonce, array2), authFrame.ClientMac))
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oF());
			return null;
		}
		await P_0.SendAsync(LanFrameWriter.Ready(), P_2).ConfigureAwait(continueOnCapturedContext: false);
		return new A(P_0, lanPairingState);
	}

	private async Task A(A P_0, CancellationToken P_1)
	{
		await this.m_A.WaitAsync(P_1).ConfigureAwait(continueOnCapturedContext: false);
		A a;
		try
		{
			if ((object)this.m_A == null || this.m_A.PairId != P_0.Pairing.PairId)
			{
				return;
			}
			a = Interlocked.Exchange(ref this.m_A, P_0);
			B();
		}
		finally
		{
			this.m_A.Release();
		}
		this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oK());
		if (a != null)
		{
			await a.Socket.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		this.m_a?.Invoke(P_0.Pairing.SenderDeviceId);
		try
		{
			await this.a(P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			await this.m_A.WaitAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				if (this.m_A == P_0)
				{
					Volatile.Write(ref this.m_A, null);
					B();
				}
			}
			finally
			{
				this.m_A.Release();
			}
			this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ok());
		}
	}

	private async Task a(A P_0, CancellationToken P_1)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
		while (true)
		{
			cancellationTokenSource.CancelAfter(this.m_A.DeadAfter ?? LanProtocol.DeadAfter);
			string text;
			try
			{
				text = await P_0.Socket.ReceiveAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException) when (!P_1.IsCancellationRequested)
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.on());
				return;
			}
			if (text == null)
			{
				return;
			}
			LanClientFrame lanClientFrame = LanFrameParser.Parse(text);
			if (!(lanClientFrame is MessageFrameFromPhone messageFrameFromPhone))
			{
				if (!(lanClientFrame is PingFrame))
				{
					if (!(lanClientFrame is AckFromPhone ackFromPhone))
					{
						if (lanClientFrame is ByeFrame)
						{
							return;
						}
						if (lanClientFrame is UnpairedFrame)
						{
							await A(P_0).ConfigureAwait(continueOnCapturedContext: false);
							return;
						}
						if (!(lanClientFrame is UnknownLanFrame))
						{
							break;
						}
					}
					else
					{
						if (ackFromPhone.Applied)
						{
							break;
						}
						this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oO());
					}
				}
				else
				{
					await P_0.Socket.SendAsync(LanFrameWriter.Pong(), P_1).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else
			{
				await A(P_0, messageFrameFromPhone.Envelope, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oo());
	}

	private async Task A(A P_0, ClipboardEnvelope P_1, CancellationToken P_2)
	{
		long num = this.m_A.GetUtcNow().ToUnixTimeMilliseconds();
		LanPairingState pairing = P_0.Pairing;
		MessageFrame frame = new MessageFrame(num, num, P_1);
		PairingState pairing2 = new PairingState(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NV(), pairing.PairId, string.Empty, pairing.SenderDeviceId, Array.Empty<byte>(), pairing.SenderDisplayName, pairing.ContentKey, pairing.PairedAt);
		await this.m_a.WaitAsync(P_2).ConfigureAwait(continueOnCapturedContext: false);
		HandoffResult handoffResult;
		try
		{
			handoffResult = await this.m_A.ProcessAsync(frame, pairing2, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			this.m_a.Release();
		}
		AckFrame ack = handoffResult.Ack;
		if ((object)ack != null)
		{
			await P_0.Socket.SendAsync(ack.ToJson(), P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		switch (handoffResult.Outcome)
		{
		case HandoffOutcome.Applied:
			A(false);
			this.m_A?.Invoke(pairing.SenderDisplayName);
			break;
		case HandoffOutcome.Failed:
			A(true);
			this.m_A?.Invoke();
			break;
		}
	}

	private async Task A(A P_0)
	{
		await this.m_A.WaitAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if ((object)this.m_A == null || this.m_A.PairId != P_0.Pairing.PairId)
			{
				return;
			}
			A();
			this.m_a = true;
			B();
			b();
		}
		finally
		{
			this.m_A.Release();
		}
		this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oI());
		this.m_a?.Invoke();
	}

	private A? A()
	{
		A? result = Interlocked.Exchange(ref this.m_A, null);
		if ((object)this.m_A != null)
		{
			CryptographicOperations.ZeroMemory(this.m_A.ContentKey);
		}
		this.m_A = null;
		this.m_A = false;
		this.m_A.Delete();
		this.m_A.Reset();
		this.m_A.Delete();
		return result;
	}

	private void a()
	{
		this.m_A?.Dispose();
		this.m_A = null;
		this.m_A?.Dispose();
		this.m_A = null;
	}

	private async Task A(a P_0)
	{
		try
		{
			await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (ObjectDisposedException)
		{
			return;
		}
		bool flag = false;
		try
		{
			if (this.m_A == P_0)
			{
				a();
				this.m_A = PairingFailure.Expired;
				flag = true;
				B();
				b();
			}
		}
		finally
		{
			this.m_A.Release();
		}
		if (flag)
		{
			this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oG());
			this.m_A?.Invoke(PairingFailure.Expired);
		}
	}

	private void A(bool P_0)
	{
		lock (this.m_A)
		{
			if (this.m_A == P_0)
			{
				return;
			}
			this.m_A = P_0;
		}
		B();
	}

	private void B()
	{
		CompanionSnapshot companionSnapshot;
		lock (this.m_A)
		{
			CompanionMode companionMode = ((this.m_A != null) ? CompanionMode.Pairing : (((object)this.m_A != null) ? CompanionMode.Paired : CompanionMode.Unpaired));
			ConnectionStatus connection = ((Volatile.Read(in this.m_A) != null) ? ConnectionStatus.Connected : ((this.m_a && companionMode == CompanionMode.Unpaired) ? ConnectionStatus.Revoked : ConnectionStatus.Disconnected));
			companionSnapshot = new CompanionSnapshot(companionMode, connection, this.m_A?.SenderDisplayName, this.m_A?.Qr, this.m_A, this.m_A);
			if (companionSnapshot == Snapshot)
			{
				return;
			}
			Snapshot = companionSnapshot;
		}
		this.m_A?.Invoke(companionSnapshot);
	}

	private void b()
	{
		string A = this.m_A?.Qr.PairId ?? this.m_A?.PairId;
		int A2 = this.m_A?.Port ?? 0;
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				if (A == null || A2 == 0)
				{
					await this.m_A.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await this.m_A.StartAsync(LanCrypto.BonjourInstanceName(A), A2, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Pe(), exception);
			}
		});
	}

	private async Task A(A P_0, string P_1, CancellationToken P_2)
	{
		try
		{
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_2);
			cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(2L));
			await P_0.Socket.SendAsync(P_1, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is OperationCanceledException || ex is ObjectDisposedException || ex is IOException || ex is WebSocketException) ? 1 : 0) != 0)
		{
		}
	}
}

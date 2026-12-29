using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Storage;
using Sentry;
using Sentry.Protocol;
using a;

namespace B
{
	internal sealed class Y : INotifyPropertyChanged
	{
		private double A;

		[CompilerGenerated]
		private PropertyChangedEventHandler? A;

		public double Value
		{
			get
			{
				return this.A;
			}
			set
			{
				if (this.A != num)
				{
					this.A = num;
					A?.Invoke(this, new PropertyChangedEventArgs(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aac()));
					A?.Invoke(this, new PropertyChangedEventArgs(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahH()));
				}
			}
		}

		public string Percent => ((int)(this.A * 100.0)).ToString(CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx();

		public event PropertyChangedEventHandler? PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				PropertyChangedEventHandler propertyChangedEventHandler = A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				PropertyChangedEventHandler propertyChangedEventHandler = A;
				PropertyChangedEventHandler propertyChangedEventHandler2;
				do
				{
					propertyChangedEventHandler2 = propertyChangedEventHandler;
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
					propertyChangedEventHandler = Interlocked.CompareExchange(ref A, value2, propertyChangedEventHandler2);
				}
				while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
			}
		}
	}
	internal sealed class y(LanPeer Peer, string Name, bool Chosen, Visibility BoxVisibility, string Status) : IEquatable<y>
	{
		[CompilerGenerated]
		private readonly LanPeer m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly Visibility m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(y);
			}
		}

		public LanPeer Peer
		{
			[CompilerGenerated]
			get
			{
				return this.Peer;
			}
			[CompilerGenerated]
			init
			{
				this.Peer = lanPeer;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = text;
			}
		}

		public bool Chosen
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public Visibility BoxVisibility
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = visibility;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public string Detail => global::a.A.Lan_PeerDetail;

		public y(LanPeer Peer, string Name, bool Chosen, Visibility BoxVisibility, string Status)
		{
			this.m_A = Peer;
			this.m_A = Name;
			this.m_A = Chosen;
			this.m_A = BoxVisibility;
			a = Status;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahP());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahp());
			P_0.Append(Peer);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahQ());
			P_0.Append(Chosen.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahq());
			P_0.Append(BoxVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahR());
			P_0.Append((object?)Status);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahr());
			P_0.Append((object?)Detail);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(y? P_0, y? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(y? P_0, y? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<LanPeer>.Default.GetHashCode(this.Peer)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Visibility>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as y);
		}

		[CompilerGenerated]
		public bool Equals(y? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<LanPeer>.Default.Equals(this.Peer, other.Peer) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Visibility>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public y A()
		{
			return new y(this);
		}

		[CompilerGenerated]
		private y(y original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out LanPeer P_0, out string P_1, out bool P_2, out Visibility P_3, out string P_4)
		{
			P_0 = Peer;
			P_1 = Name;
			P_2 = Chosen;
			P_3 = BoxVisibility;
			P_4 = Status;
		}
	}
}
namespace b
{
	internal sealed class Y : IDisposable
	{
		private sealed class A : DelegatingHandler
		{
			[CompilerGenerated]
			private CancellationToken m_A;

			[CompilerGenerated]
			private bool m_A;

			public bool Accepted
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
				[CompilerGenerated]
				private set
				{
					this.m_A = flag;
				}
			}

			public A(HttpMessageHandler inner, CancellationToken timeout)
			{
				this.m_A = timeout;
				base._002Ector(inner);
			}

			protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
			{
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, this.m_A);
				HttpResponseMessage httpResponseMessage = await base.SendAsync(request, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				Accepted = httpResponseMessage.IsSuccessStatusCode;
				return httpResponseMessage;
			}

			[CompilerGenerated]
			[DebuggerHidden]
			private Task<HttpResponseMessage> A(HttpRequestMessage P_0, CancellationToken P_1)
			{
				return base.SendAsync(P_0, P_1);
			}
		}

		private sealed class a : DelegatingHandler
		{
			[CompilerGenerated]
			private CancellationToken m_A;

			public a(HttpMessageHandler inner, CancellationToken revoked)
			{
				this.m_A = revoked;
				base._002Ector(inner);
			}

			protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
			{
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.m_A);
				cancellationTokenSource.Token.ThrowIfCancellationRequested();
				return await base.SendAsync(request, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			}

			[CompilerGenerated]
			[DebuggerHidden]
			private Task<HttpResponseMessage> A(HttpRequestMessage P_0, CancellationToken P_1)
			{
				return base.SendAsync(P_0, P_1);
			}
		}

		[CompilerGenerated]
		private static class B
		{
			public static Func<Breadcrumb, bool> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class b
		{
			public static readonly b A = new b();

			public static Func<SentryMetric, SentryMetric?> A;

			public static Func<Breadcrumb, Breadcrumb?> A;

			public static Func<Uri, string> A;

			public static Func<SentryException, bool> A;

			internal SentryMetric? A(SentryMetric P_0)
			{
				return null;
			}

			internal Breadcrumb? A(Breadcrumb P_0)
			{
				if (!Y.A(P_0))
				{
					return null;
				}
				return P_0;
			}

			internal string A(Uri P_0)
			{
				return P_0.AbsoluteUri;
			}

			internal bool A(SentryException P_0)
			{
				Mechanism? mechanism = P_0.Mechanism;
				if (mechanism == null)
				{
					return false;
				}
				return mechanism.Handled == false;
			}

			internal IEnumerable<string> A(string P_0)
			{
				return new string[11]
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asg(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asH(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ash(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asI(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asi(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asJ(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asj(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQx(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asK(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akG(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ask()
				};
			}

			internal string A(string P_0, string P_1)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asL() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB() + P_1;
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public Y A;

			public bool A;

			internal void A()
			{
				this.A.m_A = this.A;
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public Y A;

			public bool A;

			internal void A()
			{
				this.A.m_a = this.A;
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public Y A;

			public CancellationToken A;

			public Func<SentryLog, SentryLog?> A;

			public Func<HttpMessageHandler> A;

			internal void A(SentryOptions P_0)
			{
				P_0.Dsn = this.A.m_b;
				P_0.Release = Release;
				P_0.Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB();
				P_0.IsGlobalModeEnabled = true;
				P_0.SendDefaultPii = false;
				P_0.AutoSessionTracking = false;
				P_0.SendClientReports = false;
				P_0.EnableLogs = this.A.m_A?.DeviceId != null;
				P_0.TracesSampleRate = 0.0;
				P_0.CaptureFailedRequests = false;
				P_0.DisableDiagnosticSourceIntegration();
				P_0.DisableSystemDiagnosticsMetricsIntegration();
				P_0.DisableUnobservedTaskExceptionCapture();
				P_0.DisableWinUiUnhandledExceptionIntegration();
				P_0.SetBeforeSendLog((SentryLog sentryLog) => (!this.A.m_a) ? null : this.A.m_A?.A(sentryLog));
				P_0.SetBeforeSendMetric(Y.b.A.A);
				P_0.CacheDirectoryPath = (this.A.m_a ? Path.Combine(this.A.m_A.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aka()), this.A.m_A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asM() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asl()) : this.A.m_A.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aka()));
				P_0.MaxCacheItems = 19;
				P_0.MaxBreadcrumbs = 50;
				P_0.InitCacheFlushTimeout = TimeSpan.Zero;
				P_0.ShutdownTimeout = TimeSpan.FromSeconds(2L);
				P_0.CreateHttpMessageHandler = () => new a(this.A.m_A?.Invoke() ?? new HttpClientHandler(), this.A);
				P_0.SetBeforeBreadcrumb(Y.b.A.A);
				P_0.SetBeforeSend(this.A.A);
			}

			internal SentryLog? A(SentryLog P_0)
			{
				if (!this.A.m_a)
				{
					return null;
				}
				return this.A.m_A?.A(P_0);
			}

			internal HttpMessageHandler A()
			{
				return new a(this.A.m_A?.Invoke() ?? new HttpClientHandler(), this.A);
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public Y A;

			public string A;

			public string a;

			public Func<SentryEvent, SentryHint, SentryEvent?> A;

			internal async Task<bool>? A()
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10L));
				try
				{
					E e2 = new E
					{
						A = new Y.A(this.A.m_A?.Invoke() ?? new HttpClientHandler
						{
							AllowAutoRedirect = false
						}, cancellationTokenSource.Token)
					};
					try
					{
						SentryOptions sentryOptions = new SentryOptions
						{
							Dsn = this.A.m_b,
							Release = Release,
							Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB(),
							SendDefaultPii = false,
							SendClientReports = false,
							AutoSessionTracking = false,
							EnableLogs = false,
							TracesSampleRate = 0.0,
							Debug = false,
							CacheDirectoryPath = null,
							ShutdownTimeout = TimeSpan.Zero,
							CreateHttpMessageHandler = e2.A
						};
						sentryOptions.SetBeforeSendFeedback(delegate(SentryEvent P_0, SentryHint P_1)
						{
							P_1.Attachments.Clear();
							SentryEvent sentryEvent = new SentryEvent
							{
								Release = Release,
								Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB(),
								Level = SentryLevel.Info
							};
							sentryEvent.Contexts.Feedback = new SentryFeedback(this.A);
							if (this.A.m_a && a != null)
							{
								sentryEvent.User.Id = a;
							}
							return sentryEvent;
						});
						using SentryClient sentryClient = new SentryClient(sentryOptions);
						sentryClient.CaptureFeedback(new SentryFeedback(this.A), out var result);
						if (result != CaptureFeedbackResult.Success)
						{
							return false;
						}
						await sentryClient.FlushAsync(TimeSpan.FromSeconds(10L)).ConfigureAwait(continueOnCapturedContext: false);
						return e2.A.Accepted;
					}
					finally
					{
						if (e2.A != null)
						{
							((IDisposable)e2.A).Dispose();
						}
					}
				}
				catch (Exception)
				{
					return false;
				}
				finally
				{
					cancellationTokenSource.Cancel();
				}
			}

			internal SentryEvent? A(SentryEvent P_0, SentryHint P_1)
			{
				P_1.Attachments.Clear();
				SentryEvent sentryEvent = new SentryEvent
				{
					Release = Release,
					Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB(),
					Level = SentryLevel.Info
				};
				sentryEvent.Contexts.Feedback = new SentryFeedback(this.A);
				if (this.A.m_a && a != null)
				{
					sentryEvent.User.Id = a;
				}
				return sentryEvent;
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public A A;

			internal HttpMessageHandler A()
			{
				return this.A;
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public bool A;

			internal SentryException A(SentryException P_0)
			{
				return new SentryException
				{
					Type = P_0.Type,
					Module = P_0.Module,
					Stacktrace = Y.A(P_0.Stacktrace),
					Mechanism = new Mechanism
					{
						Type = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asm(),
						Handled = this.A
					}
				};
			}
		}

		internal const string A = "crash-reporting-disabled";

		internal const string a = "usage-tracking-disabled";

		internal const string B = "crash-reports";

		private readonly LocalFiles m_A;

		private readonly string? m_b;

		private readonly Func<HttpMessageHandler>? m_A;

		private IDisposable? m_A;

		private CancellationTokenSource? m_A;

		private volatile bool m_A;

		private volatile bool m_a;

		private global::C.J? m_A;

		private bool m_A;

		internal const int A = 2000;

		private const string m_C = "cboard.recovered";

		[CompilerGenerated]
		private static readonly string m_c = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ake() + typeof(Y).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

		private static readonly HashSet<string> m_A = (from P_0 in new string[17]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abW(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akF(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akf(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akG()
			}
			from P_1 in new string[11]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asg(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asH(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ash(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asI(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asi(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asJ(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asj(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQx(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asK(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akG(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ask()
			}
			select _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asL() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB() + P_1).Concat(new e<string>(new string[2]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akg(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akH()
		})).ToHashSet<string>(StringComparer.Ordinal);

		private static readonly HashSet<string> m_a = new HashSet<string>(StringComparer.Ordinal)
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akh(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aki(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akj(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akK(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akk(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akl(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akm(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJK(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akn(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akO(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ako(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akP(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akp(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akQ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akq(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akR(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akS(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aks(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akT(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akt(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akU(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aku(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akV(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akv(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akw(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akX(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akx(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akY(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aky(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akZ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akz(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLA(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLa(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLB(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLb(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLC(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLc(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLD(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLd(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLE(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLe(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLf(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLG(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLg(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLH(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLh(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLi(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLj(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLK(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLk(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLl(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLm(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLn(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLO(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLo(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLP(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLp(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLQ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLq(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLR(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLS(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLs(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLT(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLt(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLU(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLu(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afP(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afl(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLV(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLv(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afQ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afU(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afu(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afV(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aft(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJm(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeY(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLw(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aez(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLX(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLx(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLY(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLy(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLZ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLz(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alA(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ala(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alB(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alb(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alC(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alc(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alD(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ald(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alE(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ale(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alf(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alG(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alg(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alH(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alh(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alI(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ali(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alj(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alK(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alk(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.all(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEj(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alm(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aln(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alO(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alo(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alP(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alp(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alQ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alq(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alR(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alr(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alS(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.als(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alT(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alt(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alU(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alu(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alV(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alv(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alW(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alw(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alX(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alx()
		};

		public bool PreferenceEnabled => this.m_A;

		public bool UsageEnabled => this.m_a;

		internal static string Release
		{
			[CompilerGenerated]
			get
			{
				return Y.m_c;
			}
		}

		public Y(LocalFiles files, bool enabled, string? dsn, Func<HttpMessageHandler>? httpHandlerFactory = null, bool? usageEnabled = false)
		{
			this.m_A = files;
			this.m_b = dsn;
			this.m_A = httpHandlerFactory;
			this.m_A = enabled && !File.Exists(files.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKw()));
			this.m_a = (usageEnabled ?? this.m_A) && !File.Exists(files.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKX()));
			if (this.m_A || this.m_a)
			{
				a();
				return;
			}
			try
			{
				B();
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}

		public static string? A()
		{
			return global::C.H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKx(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKY());
		}

		public void A(bool P_0)
		{
			if (P_0 != this.m_A)
			{
				A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKw(), P_0, delegate
				{
					this.m_A = P_0;
				});
			}
		}

		public void a(bool P_0)
		{
			if (P_0 != this.m_a)
			{
				A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKX(), P_0, delegate
				{
					this.m_a = P_0;
				});
			}
		}

		private void A(string P_0, bool P_1, Action P_2)
		{
			if (!P_1)
			{
				P_2();
			}
			this.m_A?.Cancel();
			try
			{
				if (!P_1)
				{
					this.m_A.WriteAllBytesAtomic(P_0, new byte[1] { 1 });
				}
			}
			finally
			{
				Dispose();
				B();
			}
			if (P_1)
			{
				this.m_A.Delete(P_0);
				P_2();
			}
			a();
		}

		private void a()
		{
			if ((!this.m_A && !this.m_a) || !Uri.TryCreate(this.m_b, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttps && (!(result.Scheme == Uri.UriSchemeHttp) || !result.IsLoopback)))
			{
				return;
			}
			this.m_A = new CancellationTokenSource();
			this.m_A = (this.m_a ? new global::C.J(this.m_A) : null);
			CancellationToken A = this.m_A.Token;
			try
			{
				this.m_A = SentrySdk.Init(delegate(SentryOptions P_0)
				{
					P_0.Dsn = this.m_b;
					P_0.Release = Release;
					P_0.Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB();
					P_0.IsGlobalModeEnabled = true;
					P_0.SendDefaultPii = false;
					P_0.AutoSessionTracking = false;
					P_0.SendClientReports = false;
					P_0.EnableLogs = this.m_A?.DeviceId != null;
					P_0.TracesSampleRate = 0.0;
					P_0.CaptureFailedRequests = false;
					P_0.DisableDiagnosticSourceIntegration();
					P_0.DisableSystemDiagnosticsMetricsIntegration();
					P_0.DisableUnobservedTaskExceptionCapture();
					P_0.DisableWinUiUnhandledExceptionIntegration();
					P_0.SetBeforeSendLog((SentryLog sentryLog) => (!this.m_a) ? null : this.m_A?.A(sentryLog));
					P_0.SetBeforeSendMetric(Y.b.A.A);
					P_0.CacheDirectoryPath = (this.m_a ? Path.Combine(this.m_A.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aka()), this.m_A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asM() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asl()) : this.m_A.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aka()));
					P_0.MaxCacheItems = 19;
					P_0.MaxBreadcrumbs = 50;
					P_0.InitCacheFlushTimeout = TimeSpan.Zero;
					P_0.ShutdownTimeout = TimeSpan.FromSeconds(2L);
					P_0.CreateHttpMessageHandler = () => new a(this.m_A?.Invoke() ?? new HttpClientHandler(), A);
					P_0.SetBeforeBreadcrumb(Y.b.A.A);
					P_0.SetBeforeSend(this.A);
				});
				if (this.m_A?.DeviceId != null && !this.m_A)
				{
					this.m_A.A();
					this.m_A = true;
				}
			}
			catch (Exception)
			{
				this.m_A.Cancel();
				this.m_A.Dispose();
				this.m_A = null;
			}
		}

		public void A(Exception P_0, bool P_1 = false)
		{
			if (this.m_A && this.m_A != null)
			{
				SentryEvent sentryEvent = new SentryEvent(P_0)
				{
					Level = (P_1 ? SentryLevel.Error : SentryLevel.Fatal)
				};
				if (P_1)
				{
					sentryEvent.SetTag(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKy(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abG());
				}
				SentrySdk.CaptureEvent(sentryEvent);
				SentrySdk.Flush(TimeSpan.FromSeconds(2L));
			}
		}

		public void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs args)
		{
			A(args.Exception);
		}

		public void A(string P_0, BreadcrumbLevel P_1)
		{
			if (this.m_A && this.m_A != null && a(P_0))
			{
				SentrySdk.AddBreadcrumb(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKz(), null, P_1);
			}
		}

		public void A(string P_0)
		{
			if (this.m_a && this.m_A != null)
			{
				this.m_A?.A(P_0);
			}
		}

		public void A(string P_0, IReadOnlyList<KeyValuePair<string, object>> values)
		{
			if (this.m_a && this.m_A != null)
			{
				this.m_A?.A(P_0, values);
			}
		}

		public Task<bool> A(string? message, IReadOnlyList<Uri>? pictures = null)
		{
			message = message?.Trim();
			if (string.IsNullOrEmpty(message) || message.Length > 2000 || !Uri.TryCreate(this.m_b, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttps && (!(result.Scheme == Uri.UriSchemeHttp) || !result.IsLoopback)))
			{
				return Task.FromResult(result: false);
			}
			if (pictures != null && pictures.Count > 0)
			{
				message = message + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akA() + string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq(), pictures.Select((Uri P_0) => P_0.AbsoluteUri));
			}
			string a2 = ((!this.m_a) ? null : this.m_A?.DeviceId);
			return Task.Run(async delegate
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10L));
				try
				{
					E e2 = new E();
					e2.A = new A(this.m_A?.Invoke() ?? new HttpClientHandler
					{
						AllowAutoRedirect = false
					}, cancellationTokenSource.Token);
					try
					{
						SentryOptions sentryOptions = new SentryOptions
						{
							Dsn = this.m_b,
							Release = Release,
							Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB(),
							SendDefaultPii = false,
							SendClientReports = false,
							AutoSessionTracking = false,
							EnableLogs = false,
							TracesSampleRate = 0.0,
							Debug = false,
							CacheDirectoryPath = null,
							ShutdownTimeout = TimeSpan.Zero,
							CreateHttpMessageHandler = e2.A
						};
						sentryOptions.SetBeforeSendFeedback(delegate(SentryEvent P_0, SentryHint P_1)
						{
							P_1.Attachments.Clear();
							SentryEvent sentryEvent = new SentryEvent
							{
								Release = Release,
								Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB(),
								Level = SentryLevel.Info
							};
							sentryEvent.Contexts.Feedback = new SentryFeedback(message);
							if (this.m_a && a2 != null)
							{
								sentryEvent.User.Id = a2;
							}
							return sentryEvent;
						});
						using SentryClient sentryClient = new SentryClient(sentryOptions);
						sentryClient.CaptureFeedback(new SentryFeedback(message), out var result2);
						if (result2 != CaptureFeedbackResult.Success)
						{
							return false;
						}
						await sentryClient.FlushAsync(TimeSpan.FromSeconds(10L)).ConfigureAwait(continueOnCapturedContext: false);
						return e2.A.Accepted;
					}
					finally
					{
						if (e2.A != null)
						{
							((IDisposable)e2.A).Dispose();
						}
					}
				}
				catch (Exception)
				{
					return false;
				}
				finally
				{
					cancellationTokenSource.Cancel();
				}
			});
		}

		private SentryEvent? A(SentryEvent P_0, SentryHint P_1)
		{
			if (this.m_A)
			{
				if (P_0.Level != SentryLevel.Fatal)
				{
					IEnumerable<SentryException>? sentryExceptions = P_0.SentryExceptions;
					if (sentryExceptions == null || !sentryExceptions.Any(delegate(SentryException ex)
					{
						Mechanism? mechanism = ex.Mechanism;
						return mechanism != null && mechanism.Handled == false;
					}))
					{
						goto IL_005d;
					}
				}
				SentryEvent sentryEvent = a(P_0, P_1);
				if (this.m_a)
				{
					string text = this.m_A?.DeviceId;
					if (text != null)
					{
						sentryEvent.User.Id = text;
					}
				}
				return sentryEvent;
			}
			goto IL_005d;
			IL_005d:
			return null;
		}

		private void B()
		{
			string path = this.m_A.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aka());
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}

		public void Dispose()
		{
			this.m_A?.Dispose();
			this.m_A = null;
			this.m_A?.Cancel();
			this.m_A?.Dispose();
			this.m_A = null;
		}

		internal static SentryEvent a(SentryEvent P_0, SentryHint P_1)
		{
			P_1.Attachments.Clear();
			bool A = P_0.Tags.ContainsKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKy());
			SentryEvent sentryEvent = new SentryEvent
			{
				Release = Release,
				Environment = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akB(),
				Level = (A ? SentryLevel.Error : SentryLevel.Fatal),
				SentryExceptions = (from ex in P_0.SentryExceptions?.TakeLast(8)
					select new SentryException
					{
						Type = ex.Type,
						Module = ex.Module,
						Stacktrace = Y.A(ex.Stacktrace),
						Mechanism = new Mechanism
						{
							Type = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asm(),
							Handled = A
						}
					}).ToArray()
			};
			sentryEvent.Contexts.OperatingSystem.Name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akb();
			sentryEvent.Contexts.OperatingSystem.Version = Environment.OSVersion.Version.ToString();
			sentryEvent.Contexts.Runtime.Name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akC();
			sentryEvent.Contexts.Runtime.Version = Environment.Version.ToString();
			sentryEvent.SetTag(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akc(), RuntimeInformation.ProcessArchitecture.ToString());
			Exception exception = P_0.Exception;
			if (exception != null)
			{
				string key = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akD();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akd());
				defaultInterpolatedStringHandler.AppendFormatted(exception.HResult, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akE());
				sentryEvent.SetTag(key, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			foreach (Breadcrumb item in P_0.Breadcrumbs.Where(Y.A).TakeLast(50))
			{
				sentryEvent.AddBreadcrumb(item);
			}
			return sentryEvent;
		}

		private static bool A(Breadcrumb P_0)
		{
			bool flag = P_0.Category == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKZ() && P_0.Type == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKz();
			if (flag)
			{
				IReadOnlyDictionary<string, string> data = P_0.Data;
				bool flag2 = ((data == null || data.Count == 0) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				string message = P_0.Message;
				if (message != null)
				{
					return a(message);
				}
			}
			return false;
		}

		private static bool a(string P_0)
		{
			if (!Y.m_a.Contains(P_0))
			{
				return Y.m_A.Contains(P_0);
			}
			return true;
		}

		private static SentryStackTrace? A(SentryStackTrace? P_0)
		{
			if (P_0 == null)
			{
				return null;
			}
			SentryStackTrace sentryStackTrace = new SentryStackTrace();
			foreach (SentryStackFrame item in P_0.Frames.TakeLast(80))
			{
				sentryStackTrace.Frames.Add(new SentryStackFrame
				{
					FileName = ((item.FileName == null) ? null : Path.GetFileName(item.FileName.Replace('\\', '/'))),
					Function = item.Function,
					Module = ((item.Module == null) ? null : Path.GetFileName(item.Module.Replace('\\', '/'))),
					LineNumber = item.LineNumber,
					ColumnNumber = item.ColumnNumber,
					InApp = item.InApp
				});
			}
			return sentryStackTrace;
		}
	}
	internal sealed class y : ICompanionLog
	{
		private const long m_A = 1048576L;

		private readonly string m_A;

		private readonly object m_A = new object();

		private readonly Y? m_A;

		public y(string directory, Y? reporting = null)
		{
			Directory.CreateDirectory(directory);
			this.m_A = Path.Combine(directory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alY());
			this.m_A = reporting;
		}

		public void Info(string eventCode)
		{
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aly(), eventCode, null);
		}

		public void Warn(string eventCode, Exception? exception = null)
		{
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alZ(), eventCode, exception);
		}

		public void Error(string eventCode, Exception? exception = null)
		{
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alz(), eventCode, exception);
		}

		private void A(string P_0, string P_1, Exception? exception)
		{
			Y y2 = this.m_A;
			if (y2 != null)
			{
				BreadcrumbLevel breadcrumbLevel = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alz()) ? BreadcrumbLevel.Error : ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alZ()) ? BreadcrumbLevel.Warning : BreadcrumbLevel.Info));
				y2.A(P_1, breadcrumbLevel);
			}
			if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aly())
			{
				this.m_A?.A(P_1);
			}
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 4, invariantCulture);
			handler.AppendFormatted(DateTimeOffset.UtcNow, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adU());
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
			handler.AppendFormatted(P_0);
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
			handler.AppendFormatted(P_1);
			string value;
			if (exception != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
				defaultInterpolatedStringHandler.AppendFormatted(exception.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMA());
				defaultInterpolatedStringHandler.AppendFormatted(exception.HResult, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMa());
				defaultInterpolatedStringHandler.AppendFormatted(exception.TargetSite?.DeclaringType?.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB());
				defaultInterpolatedStringHandler.AppendFormatted(exception.TargetSite?.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CF());
				defaultInterpolatedStringHandler.AppendFormatted(exception.Message);
				value = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				value = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();
			}
			handler.AppendFormatted(value);
			string text = string.Create(invariantCulture, ref handler);
			lock (this.m_A)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(this.m_A);
					if (fileInfo.Exists && fileInfo.Length > 1048576)
					{
						File.Move(this.m_A, this.m_A + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMb(), overwrite: true);
					}
					File.AppendAllText(this.m_A, text + Environment.NewLine);
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
	}
}

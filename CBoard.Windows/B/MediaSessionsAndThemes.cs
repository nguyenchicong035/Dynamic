using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.Core.Diagnostics;
using NAudio.CoreAudioApi;
using Windows.Media.Control;
using Windows.Storage.Streams;
using a;

namespace B
{
	internal sealed class H : IAsyncDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class B
		{
			public static readonly B A = new B();

			public static Func<GlobalSystemMediaTransportControlsSession, Task<bool>> A;

			public static Func<GlobalSystemMediaTransportControlsSession, Task<bool>> a;

			public static Func<GlobalSystemMediaTransportControlsSession, Task<bool>> B;

			internal Task<bool> A(GlobalSystemMediaTransportControlsSession P_0)
			{
				return P_0.TryTogglePlayPauseAsync().AsTask();
			}

			internal Task<bool> a(GlobalSystemMediaTransportControlsSession P_0)
			{
				return P_0.TrySkipNextAsync().AsTask();
			}

			internal Task<bool> B(GlobalSystemMediaTransportControlsSession P_0)
			{
				return P_0.TrySkipPreviousAsync().AsTask();
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public g A;

			public H A;

			internal void A()
			{
				this.A.Current = this.A;
				this.A.m_A?.Invoke(this.A);
			}
		}

		internal static readonly TimeSpan A = TimeSpan.FromMilliseconds(1500L);

		private readonly Dispatcher m_A;

		private readonly ICompanionLog m_A;

		private readonly SemaphoreSlim m_A = new SemaphoreSlim(1, 1);

		private GlobalSystemMediaTransportControlsSessionManager? m_A;

		private GlobalSystemMediaTransportControlsSession? m_A;

		private byte[]? m_A;

		private BitmapSource? m_A;

		private DateTimeOffset? m_A;

		private DateTimeOffset? m_a;

		private int m_A;

		private bool m_A;

		[CompilerGenerated]
		private Action<g?>? m_A;

		[CompilerGenerated]
		private g? m_A;

		public g? Current
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = g2;
			}
		}

		public event Action<g?>? Changed
		{
			[CompilerGenerated]
			add
			{
				Action<g> action = this.m_A;
				Action<g> action2;
				do
				{
					action2 = action;
					Action<g> value2 = (Action<g>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<g> action = this.m_A;
				Action<g> action2;
				do
				{
					action2 = action;
					Action<g> value2 = (Action<g>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public H(Dispatcher dispatcher, ICompanionLog log)
		{
			this.m_A = dispatcher;
			this.m_A = log;
		}

		public Task A()
		{
			return a();
		}

		public async Task a()
		{
			await this.m_A.WaitAsync();
			try
			{
				if (!this.m_A)
				{
					c();
					A((GlobalSystemMediaTransportControlsSession?)null);
					GlobalSystemMediaTransportControlsSessionManager globalSystemMediaTransportControlsSessionManager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
					if (!this.m_A)
					{
						this.m_A = globalSystemMediaTransportControlsSessionManager;
						globalSystemMediaTransportControlsSessionManager.CurrentSessionChanged += OnManagerChanged;
						globalSystemMediaTransportControlsSessionManager.SessionsChanged += OnManagerChanged;
						this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alk());
						D();
					}
				}
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alK(), exception);
			}
			finally
			{
				this.m_A.Release();
			}
		}

		public Task B()
		{
			return A((GlobalSystemMediaTransportControlsSession P_0) => P_0.TryTogglePlayPauseAsync().AsTask());
		}

		public Task b()
		{
			return A((GlobalSystemMediaTransportControlsSession P_0) => P_0.TrySkipNextAsync().AsTask());
		}

		public Task C()
		{
			return A((GlobalSystemMediaTransportControlsSession P_0) => P_0.TrySkipPreviousAsync().AsTask());
		}

		public ValueTask DisposeAsync()
		{
			this.m_A = true;
			c();
			A((GlobalSystemMediaTransportControlsSession?)null);
			return ValueTask.CompletedTask;
		}

		private void c()
		{
			GlobalSystemMediaTransportControlsSessionManager globalSystemMediaTransportControlsSessionManager = this.m_A;
			if ((object)globalSystemMediaTransportControlsSessionManager == null)
			{
				return;
			}
			this.m_A = null;
			try
			{
				globalSystemMediaTransportControlsSessionManager.CurrentSessionChanged -= OnManagerChanged;
				globalSystemMediaTransportControlsSessionManager.SessionsChanged -= OnManagerChanged;
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEJ(), exception);
			}
		}

		private async Task A(Func<GlobalSystemMediaTransportControlsSession, Task<bool>> P_0)
		{
			GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession = this.m_A;
			if ((object)globalSystemMediaTransportControlsSession == null)
			{
				return;
			}
			try
			{
				if (await P_0(globalSystemMediaTransportControlsSession))
				{
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akm());
				}
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alL(), exception);
			}
		}

		private void D()
		{
			if (Interlocked.Exchange(ref this.m_A, 1) == 0)
			{
				Task.Run(async delegate
				{
					await Task.Delay(60);
					Interlocked.Exchange(ref this.m_A, 0);
					await d();
				});
			}
		}

		private async Task d()
		{
			await this.m_A.WaitAsync();
			try
			{
				if (this.m_A || (object)this.m_A == null)
				{
					return;
				}
				GlobalSystemMediaTransportControlsSession currentSession = this.m_A.GetCurrentSession();
				this.A(currentSession);
				g g2 = (((object)currentSession != null) ? (await a(currentSession)) : null);
				g A = g2;
				DateTimeOffset utcNow = DateTimeOffset.UtcNow;
				if (H.A(A, Current, ref this.m_a, utcNow))
				{
					Task.Run(async delegate
					{
						await Task.Delay(H.A);
						D();
					});
				}
				else
				{
					await this.m_A.InvokeAsync(delegate
					{
						Current = A;
						this.m_A?.Invoke(A);
					});
				}
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.all(), exception);
			}
			finally
			{
				this.m_A.Release();
			}
		}

		internal static bool A(g? P_0, g? P_1, ref DateTimeOffset? P_2, DateTimeOffset P_3)
		{
			if ((object)P_0 != null || (object)P_1 == null)
			{
				P_2 = null;
				return false;
			}
			DateTimeOffset valueOrDefault = P_2.GetValueOrDefault();
			if (!P_2.HasValue)
			{
				valueOrDefault = P_3;
				P_2 = valueOrDefault;
			}
			valueOrDefault = P_3;
			DateTimeOffset? dateTimeOffset = P_2;
			return valueOrDefault - dateTimeOffset < H.A;
		}

		private void A(GlobalSystemMediaTransportControlsSession? P_0)
		{
			if ((object)P_0 == this.m_A)
			{
				return;
			}
			GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession = this.m_A;
			if ((object)globalSystemMediaTransportControlsSession != null)
			{
				this.m_A = null;
				try
				{
					globalSystemMediaTransportControlsSession.MediaPropertiesChanged -= OnSessionChanged;
					globalSystemMediaTransportControlsSession.PlaybackInfoChanged -= OnSessionChanged;
					globalSystemMediaTransportControlsSession.TimelinePropertiesChanged -= OnSessionChanged;
				}
				catch (Exception exception)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEJ(), exception);
				}
			}
			this.m_A = P_0;
			if ((object)P_0 != null)
			{
				P_0.MediaPropertiesChanged += OnSessionChanged;
				P_0.PlaybackInfoChanged += OnSessionChanged;
				P_0.TimelinePropertiesChanged += OnSessionChanged;
			}
		}

		private void OnManagerChanged<T>(GlobalSystemMediaTransportControlsSessionManager sender, T args)
		{
			D();
		}

		private void OnSessionChanged<T>(GlobalSystemMediaTransportControlsSession sender, T args)
		{
			D();
		}

		private async Task<g?> a(GlobalSystemMediaTransportControlsSession P_0)
		{
			GlobalSystemMediaTransportControlsSessionMediaProperties globalSystemMediaTransportControlsSessionMediaProperties = await P_0.TryGetMediaPropertiesAsync();
			if ((object)globalSystemMediaTransportControlsSessionMediaProperties == null || string.IsNullOrWhiteSpace(globalSystemMediaTransportControlsSessionMediaProperties.Title))
			{
				return null;
			}
			GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = P_0.GetPlaybackInfo();
			GlobalSystemMediaTransportControlsSessionTimelineProperties timelineProperties = P_0.GetTimelineProperties();
			bool flag = playbackInfo.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
			this.m_A = (flag ? ((DateTimeOffset?)null) : new DateTimeOffset?(this.m_A ?? DateTimeOffset.UtcNow));
			byte[] array = await A(globalSystemMediaTransportControlsSessionMediaProperties);
			if (array == null || this.m_A == null || !((ReadOnlySpan<byte>)array.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)this.m_A))
			{
				this.m_A = array;
				this.m_A = A(array);
			}
			return new g(globalSystemMediaTransportControlsSessionMediaProperties.Title.Trim(), (globalSystemMediaTransportControlsSessionMediaProperties.Artist ?? globalSystemMediaTransportControlsSessionMediaProperties.AlbumArtist ?? string.Empty).Trim(), A(P_0.SourceAppUserModelId), this.m_A, flag, playbackInfo.Controls.IsPlayPauseToggleEnabled, playbackInfo.Controls.IsNextEnabled, playbackInfo.Controls.IsPreviousEnabled, timelineProperties.Position - timelineProperties.StartTime, timelineProperties.EndTime - timelineProperties.StartTime, timelineProperties.LastUpdatedTime, this.m_A);
		}

		private async Task<byte[]?> A(GlobalSystemMediaTransportControlsSessionMediaProperties P_0)
		{
			if (P_0.Thumbnail == null)
			{
				return null;
			}
			try
			{
				using IRandomAccessStreamWithContentType windowsruntimeStream = await P_0.Thumbnail.OpenReadAsync();
				using Stream stream = windowsruntimeStream.AsStreamForRead();
				MemoryStream memoryStream = new MemoryStream();
				await stream.CopyToAsync(memoryStream);
				return memoryStream.ToArray();
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEj(), exception);
				return null;
			}
		}

		private BitmapSource? A(byte[]? P_0)
		{
			if (P_0 == null)
			{
				return null;
			}
			try
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.DecodePixelWidth = 128;
				bitmapImage.StreamSource = new MemoryStream(P_0);
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEj(), exception);
				return null;
			}
		}

		internal static string A(string? appUserModelId)
		{
			string text = appUserModelId ?? string.Empty;
			(string, string)[] array = new(string, string)[9]
			{
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEK(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEk()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEL(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEl()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEM(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEm()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEN(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEn()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEO(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEo()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEP(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEp()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEQ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEq()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aER(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEr()),
				(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aES(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEs())
			};
			for (int num = 0; num < array.Length; num++)
			{
				var (value, result) = array[num];
				if (text.Contains(value, StringComparison.OrdinalIgnoreCase))
				{
					return result;
				}
			}
			string text2 = text.Split('!')[0];
			text2 = Path.GetFileNameWithoutExtension(text2.Split('_')[0]);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return text2;
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aET();
		}

		[CompilerGenerated]
		private async Task? E()
		{
			await Task.Delay(60);
			Interlocked.Exchange(ref this.m_A, 0);
			await d();
		}

		[CompilerGenerated]
		private async Task? e()
		{
			await Task.Delay(H.A);
			D();
		}
	}
	internal sealed class h : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<Task<global::a.F>> A;

			public static Func<Task<global::a.F>> a;

			internal Task<global::a.F> A()
			{
				return global::a.F.a((string?)null);
			}

			internal Task<global::a.F> a()
			{
				return global::a.F.a(B());
			}
		}

		private i m_A = new i();

		private readonly J m_A = new J();

		private readonly float[] m_A = new float[96000];

		private global::a.F? m_A;

		private bool m_A;

		private volatile bool m_A;

		private int m_A;

		private long m_A;

		private const int m_a = 2000;

		private const double m_A = 4.0;

		private bool m_a;

		private bool m_B;

		[CompilerGenerated]
		private ICompanionLog? m_A;

		public ICompanionLog? Log
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = companionLog;
			}
		}

		public void A(bool P_0)
		{
			if (P_0 != this.m_A)
			{
				this.m_A = P_0;
				if (!P_0)
				{
					this.m_A?.Dispose();
					this.m_A = null;
					this.m_A = false;
					this.m_B = false;
				}
				else
				{
					this.m_A = new i();
					A(++this.m_A);
				}
			}
		}

		public I A(double P_0, bool P_1)
		{
			if (this.m_A && this.m_A && Environment.TickCount64 - this.m_A >= 2000)
			{
				A(false);
				A(true);
			}
			if (this.m_A && !this.m_B && this.m_A != null && this.m_A.SilentFor >= 4.0)
			{
				this.m_a = !this.m_a;
				Log?.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEt() + a(this.m_a) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + A());
				A(false);
				A(true);
				this.m_B = true;
			}
			if (!P_1)
			{
				global::a.F f2 = this.m_A;
				if (f2 != null && !this.m_A)
				{
					int length = f2.a(this.m_A);
					I result = this.m_A.A(this.m_A.AsSpan(0, length), P_0);
					if (!this.m_A.Silent)
					{
						return result;
					}
				}
			}
			return this.m_A.A(P_0);
		}

		public void Dispose()
		{
			A(false);
		}

		public string A()
		{
			global::a.F f2 = this.m_A;
			if (f2 == null)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEU();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEu());
			defaultInterpolatedStringHandler.AppendFormatted(f2.Packets);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEV());
			defaultInterpolatedStringHandler.AppendFormatted(f2.SilentPackets);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEv());
			defaultInterpolatedStringHandler.AppendFormatted(f2.A(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEW());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		private async Task A(int P_0)
		{
			try
			{
				global::a.F f2 = await A(this.m_a, Log);
				if (P_0 != this.m_A || !this.m_A)
				{
					f2.Dispose();
					return;
				}
				f2.Failed += delegate
				{
					Log?.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEx());
					a();
				};
				this.m_A = f2;
				Log?.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqO() + a(this.m_a));
			}
			catch (Exception ex) when (global::a.F.A(ex))
			{
				Log?.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqo(), ex);
				if (P_0 == this.m_A)
				{
					a();
				}
			}
		}

		private void a()
		{
			this.m_A = Environment.TickCount64;
			this.m_A = true;
		}

		private static string a(bool P_0)
		{
			if (!P_0)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEw();
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEX();
		}

		private static async Task<global::a.F> A(bool P_0, ICompanionLog? log)
		{
			Func<Task<global::a.F>> func = () => global::a.F.a((string?)null);
			Func<Task<global::a.F>> func2 = () => global::a.F.a(B());
			try
			{
				return await (P_0 ? func2 : func)();
			}
			catch (Exception ex) when (global::a.F.A(ex))
			{
				log?.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqN() + a(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqn(), ex);
				return await (P_0 ? func : func2)();
			}
		}

		private static string? B()
		{
			try
			{
				using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
				return mMDeviceEnumerator.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia) ? mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia).ID : null;
			}
			catch (Exception ex) when (global::a.F.A(ex))
			{
				return null;
			}
		}

		[CompilerGenerated]
		private void b()
		{
			Log?.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEx());
			a();
		}
	}
}
namespace b
{
	internal sealed class H(string Id, string Name, string BandPath, double CupLeftX, double CupRightX, double CupTop) : IEquatable<H>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly double B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(H);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public string BandPath
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = text;
			}
		}

		public double CupLeftX
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public double CupRightX
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public double CupTop
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = num;
			}
		}

		public H(string Id, string Name, string BandPath, double CupLeftX, double CupRightX, double CupTop)
		{
			this.m_A = Id;
			this.a = Name;
			this.B = BandPath;
			this.m_A = CupLeftX;
			a = CupRightX;
			B = CupTop;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CT());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiA());
			P_0.Append((object?)BandPath);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aia());
			P_0.Append(CupLeftX.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiB());
			P_0.Append(CupRightX.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aib());
			P_0.Append(CupTop.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(H? P_0, H? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(H? P_0, H? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as H);
		}

		[CompilerGenerated]
		public bool Equals(H? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(a, other.a))
				{
					return EqualityComparer<double>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public H A()
		{
			return new H(this);
		}

		[CompilerGenerated]
		private H(H original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out double P_3, out double P_4, out double P_5)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = BandPath;
			P_3 = CupLeftX;
			P_4 = CupRightX;
			P_5 = CupTop;
		}
	}
	internal sealed class h
	{
		[CompilerGenerated]
		private sealed class A
		{
			public string A;

			internal bool A(H P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			internal bool A(H P_0)
			{
				return P_0.Id == this.A;
			}
		}

		private const int m_A = 192;

		private static readonly string m_A = typeof(h).Assembly.GetName().Name;

		[CompilerGenerated]
		private static readonly IReadOnlyList<H> m_A = new e<H>(new H[5]
		{
			new H(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiF(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aif(), 0.2, 34.8, 18.6),
			new H(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiG(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aig(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiH(), 4.4, 30.6, 11.6),
			new H(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aih(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiI(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aif(), 0.2, 34.8, 18.6),
			new H(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aii(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiJ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aif(), 0.2, 34.8, 18.6),
			new H(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aij(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiK(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aik(), 3.4, 31.6, 16.7)
		});

		private static readonly Dictionary<string, h> m_A = new Dictionary<string, h>();

		private static h? m_A;

		[CompilerGenerated]
		private static Action? m_A;

		[CompilerGenerated]
		private readonly H m_A;

		[CompilerGenerated]
		private readonly ImageSource m_A;

		[CompilerGenerated]
		private readonly ImageSource m_a;

		[CompilerGenerated]
		private readonly ImageSource B;

		[CompilerGenerated]
		private readonly ImageSource b;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private static readonly IReadOnlyList<string> m_A = new e<string>(new string[8]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bF(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ail(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aim(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiE(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiD()
		});

		private static readonly Dictionary<(string, string), ImageSource> m_A = new Dictionary<(string, string), ImageSource>();

		public static IReadOnlyList<H> Skins
		{
			[CompilerGenerated]
			get
			{
				return h.m_A;
			}
		}

		public static h Current
		{
			get
			{
				return h.m_A ?? (h.m_A = a(Skins[0]));
			}
			private set
			{
				h.m_A = h2;
			}
		}

		public H Skin
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public ImageSource Neutral
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public ImageSource Sleepy
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
		}

		public ImageSource Happy
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
		}

		public ImageSource Cheer
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
		}

		public double Aspect
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public static IReadOnlyList<string> StickerFaces
		{
			[CompilerGenerated]
			get
			{
				return h.m_A;
			}
		}

		public static event Action? Changed
		{
			[CompilerGenerated]
			add
			{
				Action action = h.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref h.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = h.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref h.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		private h(H skin, BitmapImage neutral, BitmapImage sleepy, BitmapImage happy, BitmapImage cheer)
		{
			this.m_A = skin;
			this.m_A = neutral;
			this.m_a = sleepy;
			B = happy;
			b = cheer;
			this.m_A = (double)neutral.PixelWidth / (double)neutral.PixelHeight;
		}

		public static void A(string? P_0)
		{
			H h2 = Skins.FirstOrDefault((H h3) => h3.Id == P_0) ?? Skins[0];
			if ((object)Current.Skin != h2)
			{
				Current = a(h2);
				h.m_A?.Invoke();
			}
		}

		public static ImageSource A(H P_0)
		{
			return a(P_0).Neutral;
		}

		public static ImageSource A(string P_0, string P_1)
		{
			H h2 = Skins.FirstOrDefault((H h3) => h3.Id == P_0) ?? Skins[0];
			P_1 = ((StickerFaces.Contains(P_1) || P_1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiC()) ? P_1 : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aic());
			if (!h.m_A.TryGetValue((h2.Id, P_1), out ImageSource value))
			{
				return h.m_A[(h2.Id, P_1)] = a(h2.Id, P_1);
			}
			return value;
		}

		public ImageSource A(bool P_0, bool P_1, bool P_2)
		{
			if (!P_2)
			{
				if (!P_0)
				{
					if (!P_1)
					{
						return Neutral;
					}
					return Happy;
				}
				return Sleepy;
			}
			return Cheer;
		}

		private static h a(H P_0)
		{
			if (!h.m_A.TryGetValue(P_0.Id, out h value))
			{
				value = new h(P_0, a(P_0.Id, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aic()), a(P_0.Id, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiD()), a(P_0.Id, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aid()), a(P_0.Id, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiE()));
				h.m_A[P_0.Id] = value;
			}
			return value;
		}

		private static BitmapImage a(string P_0, string P_1)
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aV());
			defaultInterpolatedStringHandler.AppendFormatted(h.m_A);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aie());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dT());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
			bitmapImage.UriSource = new Uri(defaultInterpolatedStringHandler.ToStringAndClear());
			bitmapImage.DecodePixelHeight = 192;
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
	}
}

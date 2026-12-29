using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using QRCoder;
using Windows.Foundation;
using Windows.Media.Core;
using Windows.Media.MediaProperties;
using Windows.Media.Transcoding;
using Windows.Storage;
using Windows.Storage.Streams;
using a;

namespace A
{
	internal static class K
	{
		private static readonly Version m_A = new Version(1, 0);

		public static IReadOnlyList<global::A.j> A()
		{
			return new e<global::A.j>(new global::A.j[10]
			{
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BL(), a.A.Feature_Island, a.A.Feature_Island_Desc, global::A.K.m_A, new Version(1, 6), a.A.Feature_Island_Changes),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bl(), a.A.Feature_Clipboard, a.A.Feature_Clipboard_Desc, global::A.K.m_A, new Version(1, 4), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BM(), a.A.Feature_Files, a.A.Feature_Files_Desc, global::A.K.m_A, new Version(1, 6), a.A.Feature_Files_Changes),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bm(), a.A.Feature_Text, a.A.Feature_Text_Desc, new Version(1, 6), null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BN(), a.A.Feature_Capture, a.A.Feature_Capture_Desc, global::A.K.m_A, new Version(1, 6), a.A.Feature_Capture_Changes),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bn(), a.A.Feature_Friends, a.A.Feature_Friends_Desc, new Version(1, 5), new Version(1, 6), a.A.Feature_Friends_Changes),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BO(), a.A.Feature_Notes, a.A.Feature_Notes_Desc, global::A.K.m_A, new Version(1, 5), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bo(), a.A.Feature_Pets, a.A.Feature_Pets_Desc, global::A.K.m_A, new Version(1, 5), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BP(), a.A.Feature_Garden, a.A.Feature_Garden_Desc, new Version(1, 5), null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()),
				new global::A.j(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bp(), a.A.Feature_Incense, a.A.Feature_Incense_Desc, new Version(1, 6), null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j())
			});
		}

		public static string A(string P_0, int P_1, int P_2)
		{
			string text = string.Format(a.A.Features_Version, P_0);
			if (P_1 > 0)
			{
				text = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + string.Format(a.A.Features_NewCount, P_1);
			}
			if (P_2 > 0)
			{
				text = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + string.Format(a.A.Features_UpdatedCount, P_2);
			}
			return text;
		}
	}
	internal sealed class k(Geometry Icon, bool StrokeIcon, string Title, string Description, string? Badge, bool IsNew, IReadOnlyList<string> Changes, string SpokenName) : IEquatable<global::A.k>
	{
		[CompilerGenerated]
		private readonly Geometry m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly IReadOnlyList<string> m_A;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(global::A.k);
			}
		}

		public Geometry Icon
		{
			[CompilerGenerated]
			get
			{
				return this.Icon;
			}
			[CompilerGenerated]
			init
			{
				this.Icon = geometry;
			}
		}

		public bool StrokeIcon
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

		public string Title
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

		public string Description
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

		public string? Badge
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = text;
			}
		}

		public bool IsNew
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = flag;
			}
		}

		public IReadOnlyList<string> Changes
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = readOnlyList;
			}
		}

		public string SpokenName
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = text;
			}
		}

		public k(Geometry Icon, bool StrokeIcon, string Title, string Description, string? Badge, bool IsNew, IReadOnlyList<string> Changes, string SpokenName)
		{
			this.m_A = Icon;
			this.m_A = StrokeIcon;
			this.m_A = Title;
			this.a = Description;
			B = Badge;
			a = IsNew;
			this.m_A = Changes;
			b = SpokenName;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cx());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bh());
			P_0.Append(Icon);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CY());
			P_0.Append(StrokeIcon.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BI());
			P_0.Append((object?)Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bi());
			P_0.Append((object?)Description);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cy());
			P_0.Append((object?)Badge);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CZ());
			P_0.Append(IsNew.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BK());
			P_0.Append(Changes);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cz());
			P_0.Append((object?)SpokenName);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(global::A.k? P_0, global::A.k? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(global::A.k? P_0, global::A.k? P_1)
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Geometry>.Default.GetHashCode(this.Icon)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as global::A.k);
		}

		[CompilerGenerated]
		public bool Equals(global::A.k? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Geometry>.Default.Equals(this.Icon, other.Icon) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public global::A.k A()
		{
			return new global::A.k(this);
		}

		[CompilerGenerated]
		private k(global::A.k original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			B = original.B;
			a = original.a;
			this.m_A = original.m_A;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out Geometry P_0, out bool P_1, out string P_2, out string P_3, out string? Badge, out bool P_5, out IReadOnlyList<string> P_6, out string P_7)
		{
			P_0 = Icon;
			P_1 = StrokeIcon;
			P_2 = Title;
			P_3 = Description;
			Badge = this.Badge;
			P_5 = IsNew;
			P_6 = Changes;
			P_7 = SpokenName;
		}
	}
}
namespace a
{
	internal sealed class K : IAsyncDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static TypedEventHandler<MediaStreamSource, MediaStreamSourceStartingEventArgs> A;

			internal void A(MediaStreamSource P_0, MediaStreamSourceStartingEventArgs P_1)
			{
				P_1.Request.SetActualStartPosition(TimeSpan.Zero);
			}
		}

		private const int m_A = 6;

		private static readonly TimeSpan m_A = TimeSpan.FromSeconds(15L);

		private const long m_A = 960L;

		private readonly global::a.j m_A;

		private readonly Stopwatch m_A = new Stopwatch();

		private readonly ManualResetEventSlim m_A = new ManualResetEventSlim(initialState: false);

		private readonly TimeSpan m_a;

		private G? m_A;

		private byte[][] m_A = Array.Empty<byte[]>();

		private int m_a;

		private TimeSpan m_B;

		private long m_a;

		private Task? m_A;

		private volatile bool m_A;

		private volatile bool m_a;

		[CompilerGenerated]
		private string? m_A;

		public string? FilePath
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = text;
			}
		}

		public TimeSpan Elapsed => this.m_A.Elapsed;

		public bool IsPaused => this.m_a;

		public Task Completion => this.m_A ?? Task.CompletedTask;

		public K(global::a.j options)
		{
			int framesPerSecond = options.FramesPerSecond;
			if ((framesPerSecond < 1 || framesPerSecond > 120) ? true : false)
			{
				throw new ArgumentOutOfRangeException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aap(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaQ());
			}
			this.m_A = options;
			this.m_a = TimeSpan.FromSeconds(1.0 / (double)options.FramesPerSecond);
		}

		public async Task A()
		{
			Int32Rect area = global::a.j.A(global::A.Z.A(this.m_A.Area, global::A.Z.a()));
			this.m_A = new G(area, this.m_A.IncludeCursor, this.m_A.HighlightCursor);
			this.m_A = (from P_0 in Enumerable.Range(0, 6)
				select new byte[this.m_A.ByteCount]).ToArray();
			uint width = (uint)area.Width;
			uint height = (uint)area.Height;
			VideoEncodingProperties videoEncodingProperties = VideoEncodingProperties.CreateUncompressed(MediaEncodingSubtypes.Bgra8, width, height);
			videoEncodingProperties.FrameRate.Numerator = (uint)this.m_A.FramesPerSecond;
			videoEncodingProperties.FrameRate.Denominator = 1u;
			MediaStreamSource mediaStreamSource = new MediaStreamSource(new VideoStreamDescriptor(videoEncodingProperties))
			{
				BufferTime = TimeSpan.Zero,
				CanSeek = false
			};
			mediaStreamSource.Starting += delegate(MediaStreamSource P_0, MediaStreamSourceStartingEventArgs P_1)
			{
				P_1.Request.SetActualStartPosition(TimeSpan.Zero);
			};
			mediaStreamSource.SampleRequested += OnSampleRequested;
			MediaEncodingProfile mediaEncodingProfile = MediaEncodingProfile.CreateMp4(VideoEncodingQuality.HD1080p);
			mediaEncodingProfile.Audio = null;
			if (this.m_A.Audio != null)
			{
				mediaStreamSource.AddStreamDescriptor(new AudioStreamDescriptor(AudioEncodingProperties.CreatePcm(48000u, 2u, 16u)));
				mediaEncodingProfile.Audio = AudioEncodingProperties.CreateAac(48000u, 2u, 192000u);
			}
			mediaEncodingProfile.Video.Width = width;
			mediaEncodingProfile.Video.Height = height;
			mediaEncodingProfile.Video.FrameRate.Numerator = (uint)this.m_A.FramesPerSecond;
			mediaEncodingProfile.Video.FrameRate.Denominator = 1u;
			mediaEncodingProfile.Video.Bitrate = (uint)Math.Clamp((long)width * (long)height * this.m_A.FramesPerSecond / 8, 2000000L, 60000000L);
			Directory.CreateDirectory(this.m_A.OutputFolder);
			StorageFolder obj = await StorageFolder.GetFolderFromPathAsync(this.m_A.OutputFolder);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQq());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQR());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ());
			StorageFile storageFile = await obj.CreateFileAsync(defaultInterpolatedStringHandler.ToStringAndClear(), CreationCollisionOption.GenerateUniqueName);
			FilePath = storageFile.Path;
			IRandomAccessStream randomAccessStream = await storageFile.OpenAsync(FileAccessMode.ReadWrite);
			try
			{
				PrepareTranscodeResult prepareTranscodeResult = await new MediaTranscoder
				{
					HardwareAccelerationEnabled = true
				}.PrepareMediaStreamSourceTranscodeAsync(mediaStreamSource, randomAccessStream, mediaEncodingProfile);
				if (!prepareTranscodeResult.CanTranscode)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(40, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqa());
					defaultInterpolatedStringHandler2.AppendFormatted(prepareTranscodeResult.FailureReason);
					defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqB());
					throw new InvalidOperationException(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				this.m_A = A(prepareTranscodeResult, randomAccessStream);
			}
			catch
			{
				randomAccessStream.Dispose();
				throw;
			}
			this.m_A.Audio?.B();
			this.m_A.Start();
			this.m_A.Set();
		}

		public void A(Int32Rect P_0)
		{
			G g2 = this.m_A;
			if (g2 != null)
			{
				g2.Source = global::a.j.A(global::A.Z.A(P_0, global::A.Z.a()));
			}
		}

		public void a()
		{
			if (!this.m_a && !this.m_A)
			{
				this.m_a = true;
				this.m_A.Reset();
				this.m_A.Stop();
				this.m_A?.A(true);
			}
		}

		public void B()
		{
			if (this.m_a && !this.m_A)
			{
				this.m_a = false;
				this.m_A.Audio?.B();
				this.m_A?.A(false);
				this.m_A.Start();
				this.m_A.Set();
			}
		}

		public async Task<string> b()
		{
			this.m_A = true;
			this.m_A.Stop();
			this.m_A.Set();
			if (this.m_A != null)
			{
				await this.m_A.WaitAsync(global::a.K.m_A);
			}
			return FilePath ?? throw new InvalidOperationException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqb());
		}

		public async ValueTask DisposeAsync()
		{
			this.m_A = true;
			this.m_A.Set();
			if (this.m_A != null)
			{
				try
				{
					await this.m_A.WaitAsync(global::a.K.m_A);
				}
				catch (Exception ex) when (((ex is TimeoutException || ex is InvalidOperationException || ex is IOException || ex is COMException) ? 1 : 0) != 0)
				{
				}
			}
			this.m_A?.Dispose();
			this.m_A.Dispose();
		}

		private static async Task A(PrepareTranscodeResult P_0, IRandomAccessStream P_1)
		{
			try
			{
				await P_0.TranscodeAsync();
			}
			finally
			{
				P_1.Dispose();
			}
		}

		private void OnSampleRequested(MediaStreamSource sender, MediaStreamSourceSampleRequestedEventArgs args)
		{
			if (args.Request.StreamDescriptor is AudioStreamDescriptor)
			{
				args.Request.Sample = C();
				return;
			}
			try
			{
				while (!this.m_A)
				{
					if (this.m_A.Wait(100))
					{
						TimeSpan elapsed = this.m_A.Elapsed;
						if (!(elapsed < this.m_B))
						{
							byte[] array = this.m_A[this.m_a++ % 6];
							this.m_A.A(array);
							this.m_B = elapsed + this.m_a;
							MediaStreamSample mediaStreamSample = MediaStreamSample.CreateFromBuffer(array.AsBuffer(0, this.m_A.ByteCount), elapsed);
							mediaStreamSample.Duration = this.m_a;
							args.Request.Sample = mediaStreamSample;
							return;
						}
						Thread.Sleep(Math.Clamp((int)(this.m_B - elapsed).TotalMilliseconds, 1, 20));
					}
				}
				args.Request.Sample = null;
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
				args.Request.Sample = null;
			}
		}

		private MediaStreamSample? C()
		{
			while (!this.m_A)
			{
				if (this.m_A.Wait(100))
				{
					long num = (long)(this.m_A.Elapsed.TotalSeconds * 48000.0) - this.m_a;
					if (num >= 960)
					{
						long num2 = Math.Min(num, 48000L);
						short[] array = new short[num2 * 2];
						this.m_A.Audio.A(array);
						MediaStreamSample mediaStreamSample = MediaStreamSample.CreateFromBuffer(MemoryMarshal.AsBytes(array.AsSpan()).ToArray().AsBuffer(), A(this.m_a));
						mediaStreamSample.Duration = A(num2);
						this.m_a += num2;
						return mediaStreamSample;
					}
					Thread.Sleep(Math.Max(1, (int)((960 - num) * 1000 / 48000)));
				}
			}
			return null;
		}

		private static TimeSpan A(long P_0)
		{
			return TimeSpan.FromTicks(P_0 * 10000000 / 48000);
		}

		[CompilerGenerated]
		private byte[] A(int P_0)
		{
			return new byte[this.m_A.ByteCount];
		}
	}
	internal static class k
	{
		public static BitmapImage A(string P_0, bool P_1 = false)
		{
			using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
			using QRCodeData data = qRCodeGenerator.CreateQrCode(P_0, (!P_1) ? QRCodeGenerator.ECCLevel.M : QRCodeGenerator.ECCLevel.Q);
			byte[] graphic = new PngByteQRCode(data).GetGraphic(8, !P_1);
			BitmapImage bitmapImage = new BitmapImage();
			using (MemoryStream streamSource = new MemoryStream(graphic))
			{
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = streamSource;
				bitmapImage.EndInit();
			}
			bitmapImage.Freeze();
			return bitmapImage;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Lan;
using Windows.Networking;
using Windows.Networking.ServiceDiscovery.Dnssd;
using Windows.Networking.Sockets;

namespace B
{
	internal sealed class J
	{
		public const double A = 92.0;

		public const double a = 0.55;

		private double B;

		private double b;

		private double C;

		public I A(double P_0)
		{
			B += P_0;
			double num = 0.0;
			if (B >= b)
			{
				num = 0.55;
				b = B + 0.6521739130434783;
			}
			C = Math.Max(C, num) * Math.Exp((0.0 - P_0) / 0.08);
			double num2 = B * 92.0 / 60.0 % 1.0 * 2.0 * Math.PI;
			return new I(0.3 + 0.12 * Math.Sin(num2), 0.25 + 0.3 * C, 0.3 + 0.1 * Math.Sin(num2 + 1.6), 0.25 + 0.08 * Math.Sin(num2 + 3.1), num, Fake: true);
		}
	}
	internal sealed class j(ICompanionLog log) : ILanAdvertiser, IAsyncDisposable
	{
		[CompilerGenerated]
		private ICompanionLog A = log;

		private readonly SemaphoreSlim A = new SemaphoreSlim(1, 1);

		private DnssdServiceInstance? A;

		private DatagramSocket? A;

		public async Task StartAsync(string instanceName, int port, CancellationToken cancellationToken)
		{
			await this.A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				HostName hostName = new HostName(Environment.MachineName.ToLowerInvariant() + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJ());
				DnssdServiceInstance dnssdServiceInstance = new DnssdServiceInstance(instanceName + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqP(), hostName, (ushort)port);
				dnssdServiceInstance.TextAttributes[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqp()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abG();
				DatagramSocket datagramSocket = new DatagramSocket();
				await datagramSocket.BindServiceNameAsync(port.ToString(CultureInfo.InvariantCulture));
				if ((await dnssdServiceInstance.RegisterDatagramSocketAsync(datagramSocket)).Status == DnssdRegistrationStatus.Success)
				{
					this.A?.Dispose();
					this.A = datagramSocket;
					this.A = dnssdServiceInstance;
					this.log.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLg());
				}
				else
				{
					datagramSocket.Dispose();
					this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLH());
				}
			}
			finally
			{
				this.A.Release();
			}
		}

		public async Task StopAsync()
		{
			await this.A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				this.A = null;
				this.A?.Dispose();
				this.A = null;
			}
			finally
			{
				this.A.Release();
			}
		}

		public ValueTask DisposeAsync()
		{
			this.A = null;
			this.A?.Dispose();
			this.A.Dispose();
			return ValueTask.CompletedTask;
		}
	}
}
namespace b
{
	internal static class J
	{
		private const int m_A = 32;

		[CompilerGenerated]
		private static readonly Cursor m_A = A(true);

		[CompilerGenerated]
		private static readonly Cursor m_a = A(false);

		public static Cursor In
		{
			[CompilerGenerated]
			get
			{
				return J.m_A;
			}
		}

		public static Cursor Out
		{
			[CompilerGenerated]
			get
			{
				return J.m_a;
			}
		}

		private static Cursor A(bool P_0)
		{
			try
			{
				return new Cursor(new MemoryStream(A(a(P_0), 12)));
			}
			catch (Exception ex) when (((ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is COMException) ? 1 : 0) != 0)
			{
				return Cursors.Hand;
			}
		}

		private static byte[] a(bool P_0)
		{
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				EllipseGeometry geometry = new EllipseGeometry(new Point(12.0, 12.0), 8.0, 8.0);
				LineGeometry geometry2 = new LineGeometry(new Point(18.0, 18.0), new Point(27.0, 27.0));
				GeometryGroup geometryGroup = new GeometryGroup
				{
					Children = { (Geometry)new LineGeometry(new Point(8.0, 12.0), new Point(16.0, 12.0)) }
				};
				if (P_0)
				{
					geometryGroup.Children.Add(new LineGeometry(new Point(12.0, 8.0), new Point(12.0, 16.0)));
				}
				drawingContext.DrawGeometry(null, A(Brushes.White, 4.5), geometry);
				drawingContext.DrawGeometry(null, A(Brushes.White, 6.0), geometry2);
				drawingContext.DrawGeometry(new SolidColorBrush(Color.FromArgb(64, byte.MaxValue, byte.MaxValue, byte.MaxValue)), A(Brushes.Black, 2.0), geometry);
				drawingContext.DrawGeometry(null, A(Brushes.Black, 3.5), geometry2);
				drawingContext.DrawGeometry(null, A(Brushes.Black, 2.0), geometryGroup);
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(32, 32, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			byte[] array = new byte[4096];
			new FormatConvertedBitmap(renderTargetBitmap, PixelFormats.Bgra32, null, 0.0).CopyPixels(array, 128, 0);
			return array;
		}

		private static byte[] A(byte[] P_0, short P_1)
		{
			int num = 128;
			using MemoryStream memoryStream = new MemoryStream();
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write((short)0);
			binaryWriter.Write((short)2);
			binaryWriter.Write((short)1);
			binaryWriter.Write((byte)32);
			binaryWriter.Write((byte)32);
			binaryWriter.Write((short)0);
			binaryWriter.Write(P_1);
			binaryWriter.Write(P_1);
			binaryWriter.Write(40 + P_0.Length + num);
			binaryWriter.Write(22);
			binaryWriter.Write(40);
			binaryWriter.Write(32);
			binaryWriter.Write(64);
			binaryWriter.Write((short)1);
			binaryWriter.Write((short)32);
			binaryWriter.Write(0);
			binaryWriter.Write(P_0.Length + num);
			binaryWriter.Write(new byte[16]);
			for (int num2 = 31; num2 >= 0; num2--)
			{
				binaryWriter.Write(P_0, num2 * 32 * 4, 128);
			}
			binaryWriter.Write(new byte[num]);
			binaryWriter.Flush();
			return memoryStream.ToArray();
		}

		[CompilerGenerated]
		internal static Pen A(Brush P_0, double P_1)
		{
			return new Pen(P_0, P_1)
			{
				StartLineCap = PenLineCap.Round,
				EndLineCap = PenLineCap.Round
			};
		}
	}
	internal sealed class j(global::C.x Entry, string Preview) : IEquatable<j>
	{
		[CompilerGenerated]
		private readonly global::C.x m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(j);
			}
		}

		public global::C.x Entry
		{
			[CompilerGenerated]
			get
			{
				return this.Entry;
			}
			[CompilerGenerated]
			init
			{
				this.Entry = x2;
			}
		}

		public string Preview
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

		public Visibility PinVisibility
		{
			get
			{
				if (!Entry.Pinned)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public j(global::C.x Entry, string Preview)
		{
			this.m_A = Entry;
			this.m_A = Preview;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.air());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFT());
			P_0.Append(Entry);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHP());
			P_0.Append((object?)Preview);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiS());
			P_0.Append(PinVisibility.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(j? P_0, j? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(j? P_0, j? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<global::C.x>.Default.GetHashCode(this.Entry)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as j);
		}

		[CompilerGenerated]
		public bool Equals(j? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<global::C.x>.Default.Equals(this.Entry, other.Entry))
				{
					return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public j A()
		{
			return new j(this);
		}

		[CompilerGenerated]
		private j(j original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out global::C.x P_0, out string P_1)
		{
			P_0 = Entry;
			P_1 = Preview;
		}
	}
}

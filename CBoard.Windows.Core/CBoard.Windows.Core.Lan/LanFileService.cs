using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Storage;

namespace CBoard.Windows.Core.Lan;

public sealed class LanFileService : IAsyncDisposable
{
	internal sealed class A(string App, int V, string Id, string Name, int Port, bool Bye, string? Cert = null, string? Avatar = null) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public string App
		{
			[CompilerGenerated]
			get
			{
				return this.App;
			}
			[CompilerGenerated]
			init
			{
				this.App = text;
			}
		}

		public int V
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

		public string Id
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

		public string Name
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

		public int Port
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

		public bool Bye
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

		public string? Cert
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

		public string? Avatar
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = c;
			}
		}

		public A(string App, int V, string Id, string Name, int Port, bool Bye, string? Cert = null, string? Avatar = null)
		{
			this.m_A = App;
			this.m_A = V;
			this.a = Id;
			B = Name;
			a = Port;
			this.m_A = Bye;
			b = Cert;
			C = Avatar;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mz());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NA());
			P_0.Append((object?)App);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Na());
			P_0.Append(V.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KS());
			P_0.Append((object?)Id);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NB());
			P_0.Append(Port.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nb());
			P_0.Append(Bye.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NC());
			P_0.Append((object?)Cert);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bn());
			P_0.Append((object?)Avatar);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.App)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.App, other.App) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(b, other.b))
				{
					return EqualityComparer<string>.Default.Equals(C, other.C);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			B = original.B;
			a = original.a;
			this.m_A = original.m_A;
			b = original.b;
			C = original.C;
		}

		[CompilerGenerated]
		public void A(out string P_0, out int P_1, out string P_2, out string P_3, out int P_4, out bool P_5, out string? Cert, out string? Avatar)
		{
			P_0 = App;
			P_1 = V;
			P_2 = Id;
			P_3 = Name;
			P_4 = Port;
			P_5 = Bye;
			Cert = this.Cert;
			Avatar = this.Avatar;
		}
	}

	private sealed class a(int V, string Name, List<LanFile> Files, string? Avatar = null, string? Text = null) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly List<LanFile> m_A;

		[CompilerGenerated]
		private readonly string? m_a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public int V
		{
			[CompilerGenerated]
			get
			{
				return this.V;
			}
			[CompilerGenerated]
			init
			{
				this.V = num;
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

		public List<LanFile> Files
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = list;
			}
		}

		public string? Avatar
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = text;
			}
		}

		public string? Text
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = b;
			}
		}

		public a(int V, string Name, List<LanFile> Files, string? Avatar = null, string? Text = null)
		{
			this.m_A = V;
			this.m_A = Name;
			this.m_A = Files;
			m_a = Avatar;
			B = Text;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nc());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ND());
			P_0.Append(V.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dh());
			P_0.Append(Files);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bn());
			P_0.Append((object?)Avatar);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bw());
			P_0.Append((object?)Text);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(a? P_0, a? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(a? P_0, a? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.V)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<List<LanFile>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as a);
		}

		[CompilerGenerated]
		public bool Equals(a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.V, other.V) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<List<LanFile>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(m_a, other.m_a))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public a A()
		{
			return new a(this);
		}

		[CompilerGenerated]
		private a(a original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			m_a = original.m_a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out int P_0, out string P_1, out List<LanFile> P_2, out string? Avatar, out string? Text)
		{
			P_0 = V;
			P_1 = Name;
			P_2 = Files;
			Avatar = this.Avatar;
			Text = this.Text;
		}
	}

	private sealed class B(bool Ok) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		public bool Ok
		{
			[CompilerGenerated]
			get
			{
				return this.Ok;
			}
			[CompilerGenerated]
			init
			{
				this.Ok = a;
			}
		}

		public B(bool Ok)
		{
			this.m_A = Ok;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nd());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NE());
			P_0.Append(Ok.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(B? P_0, B? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(B? P_0, B? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as B);
		}

		[CompilerGenerated]
		public bool Equals(B? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public B A()
		{
			return new B(this);
		}

		[CompilerGenerated]
		private B(B original)
		{
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out bool P_0)
		{
			P_0 = Ok;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class b
	{
		public static readonly b A = new b();

		public static Func<(LanPeer Peer, DateTime Seen), LanPeer> A;

		public static Func<LanPeer, string> A;

		public static Func<string, FileInfo> A;

		public static Func<FileInfo, bool> A;

		public static Func<FileInfo, LanFile> A;

		public static Func<LanFile, long> A;

		public static Func<KeyValuePair<string, (LanPeer Peer, DateTime Seen)>, bool> A;

		public static Func<KeyValuePair<string, (LanPeer Peer, DateTime Seen)>, string> A;

		internal LanPeer A((LanPeer Peer, DateTime Seen) p)
		{
			return p.Peer;
		}

		internal string A(LanPeer P_0)
		{
			return P_0.Name;
		}

		internal FileInfo A(string P_0)
		{
			return new FileInfo(P_0);
		}

		internal bool A(FileInfo P_0)
		{
			return P_0.Length > 1099511627776L;
		}

		internal LanFile a(FileInfo P_0)
		{
			return new LanFile(P_0.Name, P_0.Length);
		}

		internal long A(LanFile P_0)
		{
			return P_0.Size;
		}

		internal bool A(KeyValuePair<string, (LanPeer Peer, DateTime Seen)> p)
		{
			return DateTime.UtcNow - p.Value.Seen > LanFileService.m_a;
		}

		internal string a(KeyValuePair<string, (LanPeer Peer, DateTime Seen)> p)
		{
			return p.Key;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public LanPeer A;

		internal bool A(object _, X509Certificate? P_1, X509Chain? P_2, SslPolicyErrors P_3)
		{
			if (this.A.CertHash != null)
			{
				return string.Equals((P_1 == null) ? null : LanFileService.A(P_1), this.A.CertHash, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	public const int BeaconPort = 47293;

	public const int PreferredPort = 47294;

	public const long FreeMaxFileBytes = 500000000L;

	public const long MaxFileBytes = 1099511627776L;

	public const int MaxFiles = 100;

	public static readonly TimeSpan OfferTimeout = TimeSpan.FromMinutes(2L);

	public static readonly TimeSpan TextTimeout = TimeSpan.FromMinutes(10L);

	public const int MaxTextChars = 10000;

	private const string m_A = "cboard-files";

	private const int m_A = 65536;

	private const int m_a = 8;

	private const int m_B = 81920;

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(2L);

	private static readonly TimeSpan m_a = TimeSpan.FromSeconds(7L);

	private static readonly TimeSpan m_B = TimeSpan.FromSeconds(30L);

	private static readonly JsonSerializerOptions m_A = new JsonSerializerOptions(JsonSerializerDefaults.Web);

	private readonly string m_a = Guid.NewGuid().ToString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eP());

	private readonly string m_B;

	[CompilerGenerated]
	private string? m_b;

	private readonly Func<string, string> m_A;

	private readonly ICompanionLog m_A;

	private readonly int m_b;

	private readonly int m_C;

	private readonly CancellationTokenSource m_A = new CancellationTokenSource();

	private readonly Dictionary<string, (LanPeer Peer, DateTime Seen)> m_A = new Dictionary<string, (LanPeer, DateTime)>(StringComparer.Ordinal);

	private X509Certificate2? m_A;

	private TcpListener? m_A;

	private UdpClient? m_A;

	private int c;

	private volatile bool m_A = true;

	private Task m_A = Task.CompletedTask;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action<LanFileOffer>? m_A;

	[CompilerGenerated]
	private int D;

	public string? Avatar
	{
		[CompilerGenerated]
		get
		{
			return this.m_b;
		}
		[CompilerGenerated]
		set
		{
			this.m_b = value;
		}
	}

	public bool Receiving
	{
		get
		{
			return this.m_A;
		}
		set
		{
			if (this.m_A == value)
			{
				return;
			}
			this.m_A = value;
			if (!value)
			{
				UdpClient udpClient = this.m_A;
				if (udpClient != null)
				{
					A(udpClient, A(true));
				}
			}
		}
	}

	public int Port
	{
		[CompilerGenerated]
		get
		{
			return this.D;
		}
		[CompilerGenerated]
		private set
		{
			this.D = d;
		}
	}

	public IReadOnlyList<LanPeer> Peers
	{
		get
		{
			lock (this.m_A)
			{
				return this.m_A.Values.Select<(LanPeer, DateTime), LanPeer>(((LanPeer Peer, DateTime Seen) p) => p.Peer).OrderBy<LanPeer, string>((LanPeer P_0) => P_0.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
			}
		}
	}

	internal string? CertificateHash
	{
		get
		{
			if (this.m_A != null)
			{
				return A(this.m_A);
			}
			return null;
		}
	}

	public event Action? PeersChanged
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

	public event Action<LanFileOffer>? OfferReceived
	{
		[CompilerGenerated]
		add
		{
			Action<LanFileOffer> action = this.m_A;
			Action<LanFileOffer> action2;
			do
			{
				action2 = action;
				Action<LanFileOffer> value2 = (Action<LanFileOffer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<LanFileOffer> action = this.m_A;
			Action<LanFileOffer> action2;
			do
			{
				action2 = action;
				Action<LanFileOffer> value2 = (Action<LanFileOffer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public LanFileService(string name, Func<string, string> reserve, ICompanionLog log, int beaconPort = 47293, int port = 47294)
	{
		this.m_B = DisplayNames.Sanitize(name);
		this.m_A = reserve;
		this.m_A = log;
		this.m_b = beaconPort;
		this.m_C = port;
	}

	public void Start()
	{
		this.m_A = B();
		this.m_A = A(this.m_C);
		Port = ((IPEndPoint)this.m_A.LocalEndpoint).Port;
		List<Task> list = new List<Task> { A(this.m_A, this.m_A.Token) };
		if (this.m_b != 0)
		{
			try
			{
				this.m_A = new UdpClient(AddressFamily.InterNetwork);
				this.m_A.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
				this.m_A.Client.Bind(new IPEndPoint(IPAddress.Any, this.m_b));
				this.m_A.EnableBroadcast = true;
				list.Add(A(this.m_A, this.m_A.Token));
				list.Add(a(this.m_A, this.m_A.Token));
			}
			catch (SocketException exception)
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ep(), exception);
				this.m_A?.Dispose();
				this.m_A = null;
			}
		}
		this.m_A = Task.WhenAll(list);
		this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eQ());
	}

	public async ValueTask DisposeAsync()
	{
		if (!this.m_A.IsCancellationRequested)
		{
			UdpClient udpClient = this.m_A;
			if (udpClient != null && this.m_A)
			{
				await A(udpClient, A(true)).ConfigureAwait(continueOnCapturedContext: false);
			}
			await this.m_A.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
			this.m_A?.Stop();
			this.m_A?.Dispose();
			try
			{
				await this.m_A.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex) when (((ex is OperationCanceledException || ex is ObjectDisposedException || ex is SocketException) ? 1 : 0) != 0)
			{
			}
			this.m_A?.Dispose();
			this.m_A.Dispose();
		}
	}

	public async Task<LanSendResult> SendAsync(LanPeer peer, IReadOnlyList<string> paths, IProgress<double>? progress, CancellationToken token)
	{
		_ = 8;
		try
		{
			List<FileInfo> list = paths.Select((string P_0) => new FileInfo(P_0)).ToList();
			int count = list.Count;
			bool flag = ((count > 100 || count == 0) ? true : false);
			if (flag || list.Any((FileInfo P_0) => P_0.Length > 1099511627776L))
			{
				return LanSendResult.Failed;
			}
			using (CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, this.m_A.Token))
			{
				cancellationTokenSource.CancelAfter(LanFileService.m_B);
				LanSendResult result;
				await using (SslStream sslStream = await A(peer, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false))
				{
					a a = new a(1, this.m_B, list.Select((FileInfo P_0) => new LanFile(P_0.Name, P_0.Length)).ToList(), Avatar);
					await A(sslStream, a, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					cancellationTokenSource.CancelAfter(OfferTimeout + LanFileService.m_B);
					if (!B(await A(sslStream, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false)))
					{
						result = LanSendResult.Declined;
					}
					else
					{
						long num = a.Files.Sum((LanFile P_0) => P_0.Size);
						long num2 = 0L;
						byte[] array = ArrayPool<byte>.Shared.Rent(81920);
						try
						{
							foreach (FileInfo item in list)
							{
								await using FileStream fileStream = new FileStream(item.FullName, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
								long num3 = item.Length;
								while (num3 > 0)
								{
									cancellationTokenSource.CancelAfter(LanFileService.m_B);
									int num4 = await fileStream.ReadAsync(array.AsMemory(0, (int)Math.Min(array.Length, num3)), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
									if (num4 == 0)
									{
										throw new EndOfStreamException();
									}
									await sslStream.WriteAsync(array.AsMemory(0, num4), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
									num3 -= num4;
									num2 += num4;
									progress?.Report((num == 0L) ? 1.0 : ((double)num2 / (double)num));
								}
							}
						}
						finally
						{
							ArrayPool<byte>.Shared.Return(array);
						}
						await sslStream.FlushAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
						cancellationTokenSource.CancelAfter(LanFileService.m_B);
						result = ((!B(await A(sslStream, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false))) ? LanSendResult.Failed : LanSendResult.Delivered);
					}
				}
				return result;
			}
			IL_0899:;
		}
		catch (Exception ex) when (((ex is IOException || ex is SocketException || ex is AuthenticationException || ex is OperationCanceledException || ex is UnauthorizedAccessException || ex is InvalidDataException || ex is JsonException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nh(), ex);
			return LanSendResult.Failed;
		}
		throw null;
	}

	public async Task<LanSendResult> SendTextAsync(LanPeer peer, string text, CancellationToken token)
	{
		int length = text.Length;
		if ((length > 10000 || length == 0) ? true : false)
		{
			return LanSendResult.Failed;
		}
		try
		{
			using (CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, this.m_A.Token))
			{
				cancellationTokenSource.CancelAfter(LanFileService.m_B);
				LanSendResult result;
				await using (SslStream sslStream = await A(peer, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false))
				{
					await A(sslStream, new a(1, this.m_B, new List<LanFile>(), Avatar, text), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					cancellationTokenSource.CancelAfter(TextTimeout + LanFileService.m_B);
					if (!B(await A(sslStream, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false)))
					{
						result = LanSendResult.Declined;
					}
					else
					{
						cancellationTokenSource.CancelAfter(LanFileService.m_B);
						result = ((!B(await A(sslStream, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false))) ? LanSendResult.Failed : LanSendResult.Delivered);
					}
				}
				return result;
			}
			IL_03e3:;
		}
		catch (Exception ex) when (((ex is IOException || ex is SocketException || ex is AuthenticationException || ex is OperationCanceledException || ex is InvalidDataException || ex is JsonException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NI(), ex);
			return LanSendResult.Failed;
		}
		throw null;
	}

	private async Task A(TcpListener P_0, CancellationToken P_1)
	{
		while (!P_1.IsCancellationRequested)
		{
			TcpClient tcpClient;
			try
			{
				tcpClient = await P_0.AcceptTcpClientAsync(P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex) when (((ex is OperationCanceledException || ex is ObjectDisposedException) ? 1 : 0) != 0)
			{
				break;
			}
			catch (SocketException exception)
			{
				this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ne(), exception);
				continue;
			}
			A(tcpClient, P_1);
		}
	}

	private async Task A(TcpClient P_0, CancellationToken P_1)
	{
		bool flag = Interlocked.Increment(ref this.c) > 8 || !this.m_A;
		LanFileOffer lanFileOffer = null;
		try
		{
			using (P_0)
			{
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
				cancellationTokenSource.CancelAfter(LanFileService.m_B);
				await using SslStream sslStream = new SslStream(P_0.GetStream());
				await sslStream.AuthenticateAsServerAsync(new SslServerAuthenticationOptions
				{
					ServerCertificate = this.m_A
				}, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				lanFileOffer = A(await A(sslStream, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false));
				if (lanFileOffer == null)
				{
					this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NG());
					return;
				}
				bool flag2 = false;
				if (!flag)
				{
					cancellationTokenSource.CancelAfter(Timeout.InfiniteTimeSpan);
					this.m_A?.Invoke(lanFileOffer);
					flag2 = await lanFileOffer.A((lanFileOffer.Text == null) ? OfferTimeout : TextTimeout, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				cancellationTokenSource.CancelAfter(LanFileService.m_B);
				await A(sslStream, new B(flag2), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (flag2)
				{
					IReadOnlyList<string> saved = await A(sslStream, lanFileOffer, cancellationTokenSource).ConfigureAwait(continueOnCapturedContext: false);
					cancellationTokenSource.CancelAfter(LanFileService.m_B);
					await A(sslStream, new B(Ok: true), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					lanFileOffer.A(saved);
					this.m_A.Info(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ng());
					return;
				}
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is SocketException || ex is AuthenticationException || ex is OperationCanceledException || ex is UnauthorizedAccessException || ex is InvalidDataException || ex is ObjectDisposedException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NH(), ex);
		}
		finally
		{
			Interlocked.Decrement(ref this.c);
			lanFileOffer?.A(null);
		}
	}

	private async Task<IReadOnlyList<string>> A(Stream P_0, LanFileOffer P_1, CancellationTokenSource P_2)
	{
		List<string> list = new List<string>();
		byte[] array = ArrayPool<byte>.Shared.Rent(81920);
		string text = null;
		long num = 0L;
		try
		{
			foreach (LanFile file in P_1.Files)
			{
				string text2 = (P_1.Reserve ?? this.m_A)(file.Name);
				text = text2 + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kt();
				await using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
				{
					long num2 = file.Size;
					while (num2 > 0)
					{
						P_2.CancelAfter(LanFileService.m_B);
						int num3 = await P_0.ReadAsync(array.AsMemory(0, (int)Math.Min(array.Length, num2)), P_2.Token).ConfigureAwait(continueOnCapturedContext: false);
						if (num3 == 0)
						{
							throw new EndOfStreamException();
						}
						await fileStream.WriteAsync(array.AsMemory(0, num3), P_2.Token).ConfigureAwait(continueOnCapturedContext: false);
						num2 -= num3;
						num += num3;
						P_1.A(num);
					}
				}
				if (File.Exists(text2))
				{
					text2 = (P_1.Reserve ?? this.m_A)(file.Name);
				}
				File.Move(text, text2);
				text = null;
				MarkOfTheWeb.Apply(text2);
				list.Add(text2);
			}
			return list;
		}
		catch
		{
			if (text != null)
			{
				try
				{
					File.Delete(text);
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
			throw;
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	internal static LanFileOffer? A(byte[] P_0)
	{
		a a;
		try
		{
			a = JsonSerializer.Deserialize<a>(P_0, LanFileService.m_A);
		}
		catch (JsonException)
		{
			return null;
		}
		string text = DisplayNames.Sanitize(a?.Name ?? string.Empty);
		if ((object)a != null && a.V == 1)
		{
			string text2 = a.Text;
			if (text2 != null)
			{
				int length = text2.Length;
				if (length > 0 && length <= 10000)
				{
					List<LanFile> files = a.Files;
					if (files != null && files.Count == 0)
					{
						return new LanFileOffer((text.Length > 0) ? text : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eq(), Array.Empty<LanFile>())
						{
							SenderAvatar = A(a.Avatar),
							Text = text2,
							ExpiresAt = DateTimeOffset.UtcNow + TextTimeout
						};
					}
				}
			}
		}
		if ((object)a != null && a.V == 1 && a.Text == null)
		{
			List<LanFile> files2 = a.Files;
			if (files2 != null)
			{
				int length = files2.Count;
				if (length > 0 && length <= 100)
				{
					List<LanFile> list = new List<LanFile>(files2.Count);
					foreach (LanFile item in files2)
					{
						string text3 = item?.Name;
						string text4 = ((text3 != null) ? DisplayNames.WithoutFormatCharacters(text3).Split((ReadOnlySpan<char>)new char[2] { '/', '\\' })[^1].Trim() : string.Empty);
						bool flag = (object)item == null;
						if (!flag)
						{
							length = text4.Length;
							bool flag2 = ((length > 255 || length == 0) ? true : false);
							flag = flag2;
						}
						bool flag3 = flag;
						if (!flag3)
						{
							bool flag2 = ((text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF() || text4 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ef()) ? true : false);
							flag3 = flag2;
						}
						bool flag4 = flag3;
						if (!flag4)
						{
							long size = item.Size;
							bool flag2 = ((size < 0 || size > 1099511627776L) ? true : false);
							flag4 = flag2;
						}
						if (flag4)
						{
							return null;
						}
						list.Add(new LanFile(text4, item.Size));
					}
					return new LanFileOffer((text.Length > 0) ? text : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eq(), list)
					{
						SenderAvatar = A(a.Avatar)
					};
				}
			}
		}
		return null;
	}

	internal static string? A(string? P_0)
	{
		if (P_0 == null || P_0.Length > 36 || !Regex.IsMatch(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eR()))
		{
			return null;
		}
		return P_0;
	}

	private byte[] A(bool P_0 = false)
	{
		return JsonSerializer.SerializeToUtf8Bytes(new A(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.er(), 1, this.m_a, this.m_B, Port, P_0, CertificateHash, Avatar), LanFileService.m_A);
	}

	private static string A(X509Certificate P_0)
	{
		return P_0.GetCertHashString(HashAlgorithmName.SHA256);
	}

	private async Task A(UdpClient P_0, CancellationToken P_1)
	{
		while (!P_1.IsCancellationRequested)
		{
			if (this.m_A)
			{
				await A(P_0, A(false)).ConfigureAwait(continueOnCapturedContext: false);
			}
			A();
			try
			{
				await Task.Delay(LanFileService.m_A, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private async Task A(UdpClient P_0, byte[] P_1)
	{
		foreach (IPAddress item in a())
		{
			try
			{
				await P_0.SendAsync(P_1, new IPEndPoint(item, this.m_b)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex) when (((ex is SocketException || ex is ObjectDisposedException) ? 1 : 0) != 0)
			{
			}
		}
	}

	private async Task a(UdpClient P_0, CancellationToken P_1)
	{
		while (!P_1.IsCancellationRequested)
		{
			UdpReceiveResult udpReceiveResult;
			try
			{
				udpReceiveResult = await P_0.ReceiveAsync(P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex) when (((ex is OperationCanceledException || ex is ObjectDisposedException) ? 1 : 0) != 0)
			{
				break;
			}
			catch (SocketException)
			{
				continue;
			}
			A a = LanFileService.a(udpReceiveResult.Buffer);
			if ((object)a != null && a.Id != this.m_a)
			{
				A(a, udpReceiveResult.RemoteEndPoint.Address);
			}
		}
	}

	internal static A? a(byte[] P_0)
	{
		try
		{
			A a = JsonSerializer.Deserialize<A>(P_0, LanFileService.m_A);
			object obj;
			if ((object)a != null && a.App == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.er() && a.V == 1)
			{
				int port = a.Port;
				if (port > 0 && port <= 65535)
				{
					string id = a.Id;
					if (id != null)
					{
						port = id.Length;
						if (port > 0 && port <= 64)
						{
							obj = a.A();
							((A)obj).Name = DisplayNames.Sanitize(a.Name);
							goto IL_0076;
						}
					}
				}
			}
			obj = null;
			goto IL_0076;
			IL_0076:
			return (A?)obj;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal void A(A P_0, IPAddress P_1)
	{
		bool flag;
		lock (this.m_A)
		{
			object obj;
			if (this.m_A.TryGetValue(P_0.Id, out (LanPeer, DateTime) value))
			{
				(obj, _) = value;
			}
			else
			{
				obj = null;
			}
			LanPeer lanPeer = (LanPeer)obj;
			if ((object)lanPeer != null && (!lanPeer.EndPoint.Address.Equals(P_1) || lanPeer.CertHash != P_0.Cert))
			{
				return;
			}
			if (P_0.Bye)
			{
				flag = this.m_A.Remove(P_0.Id);
			}
			else
			{
				LanPeer lanPeer2 = new LanPeer(P_0.Id, (P_0.Name.Length > 0) ? P_0.Name : P_1.ToString(), new IPEndPoint(P_1, P_0.Port), P_0.Cert, A(P_0.Avatar));
				flag = lanPeer != lanPeer2;
				this.m_A[P_0.Id] = (lanPeer2, DateTime.UtcNow);
			}
		}
		if (flag)
		{
			this.m_A?.Invoke();
		}
	}

	private void A()
	{
		int count;
		lock (this.m_A)
		{
			List<string> list = (from p in this.m_A
				where DateTime.UtcNow - p.Value.Seen > LanFileService.m_a
				select p.Key).ToList();
			list.ForEach(delegate(string P_0)
			{
				this.m_A.Remove(P_0);
			});
			count = list.Count;
		}
		if (count > 0)
		{
			this.m_A?.Invoke();
		}
	}

	private static IEnumerable<IPAddress> a()
	{
		HashSet<IPAddress> hashSet = new HashSet<IPAddress> { IPAddress.Broadcast };
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
				{
					continue;
				}
				foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
				{
					if (LanAddressProvider.IsPrivateIPv4(unicastAddress.Address))
					{
						hashSet.Add(A(unicastAddress.Address, unicastAddress.IPv4Mask));
					}
				}
			}
		}
		catch (NetworkInformationException)
		{
		}
		return hashSet;
	}

	internal static IPAddress A(IPAddress P_0, IPAddress P_1)
	{
		byte[] addressBytes = P_0.GetAddressBytes();
		byte[] addressBytes2 = P_1.GetAddressBytes();
		for (int i = 0; i < addressBytes.Length; i++)
		{
			addressBytes[i] |= (byte)(~addressBytes2[i]);
		}
		return new IPAddress(addressBytes);
	}

	private static async Task<SslStream> A(LanPeer P_0, CancellationToken P_1)
	{
		TcpClient tcpClient = new TcpClient(AddressFamily.InterNetwork);
		try
		{
			await tcpClient.ConnectAsync(P_0.EndPoint, P_1).ConfigureAwait(continueOnCapturedContext: false);
			SslStream sslStream = new SslStream(tcpClient.GetStream(), leaveInnerStreamOpen: false);
			await sslStream.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
			{
				TargetHost = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NF(),
				RemoteCertificateValidationCallback = (object _, X509Certificate? x509Certificate, X509Chain? x509Chain, SslPolicyErrors sslPolicyErrors) => P_0.CertHash == null || string.Equals((x509Certificate == null) ? null : A(x509Certificate), P_0.CertHash, StringComparison.OrdinalIgnoreCase)
			}, P_1).ConfigureAwait(continueOnCapturedContext: false);
			return sslStream;
		}
		catch
		{
			tcpClient.Dispose();
			throw;
		}
	}

	private static TcpListener A(int P_0)
	{
		try
		{
			TcpListener tcpListener = new TcpListener(IPAddress.Any, P_0);
			tcpListener.Start();
			return tcpListener;
		}
		catch (SocketException) when (P_0 != 0)
		{
			TcpListener tcpListener2 = new TcpListener(IPAddress.Any, 0);
			tcpListener2.Start();
			return tcpListener2;
		}
	}

	private static X509Certificate2 B()
	{
		using ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
		using X509Certificate2 x509Certificate = new CertificateRequest(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eS(), key, HashAlgorithmName.SHA256).CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1.0), DateTimeOffset.UtcNow.AddYears(1));
		return X509CertificateLoader.LoadPkcs12(x509Certificate.Export(X509ContentType.Pfx), null);
	}

	private static async Task A<T>(Stream P_0, T P_1, CancellationToken P_2)
	{
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(P_1, LanFileService.m_A);
		await P_0.WriteAsync(array, P_2).ConfigureAwait(continueOnCapturedContext: false);
		await P_0.WriteAsync("\n"u8.ToArray(), P_2).ConfigureAwait(continueOnCapturedContext: false);
		await P_0.FlushAsync(P_2).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<byte[]> A(Stream P_0, CancellationToken P_1)
	{
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[1];
		while (true)
		{
			if (await P_0.ReadAsync(array, P_1).ConfigureAwait(continueOnCapturedContext: false) == 0)
			{
				throw new EndOfStreamException();
			}
			if (array[0] == 10)
			{
				return memoryStream.ToArray();
			}
			if (memoryStream.Length >= 65536)
			{
				break;
			}
			memoryStream.WriteByte(array[0]);
		}
		throw new InvalidDataException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nf());
	}

	private static bool B(byte[] P_0)
	{
		return JsonSerializer.Deserialize<B>(P_0, LanFileService.m_A)?.Ok ?? false;
	}

	[CompilerGenerated]
	private void a(string P_0)
	{
		this.m_A.Remove(P_0);
	}
}

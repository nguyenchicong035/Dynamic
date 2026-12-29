using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using a;

namespace CBoard.Windows.Core.Lan;

public sealed class LanAddressProvider : ILanAddressProvider
{
	internal sealed class A(string Description, bool HasGateway, IPAddress Address) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly IPAddress m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return this.Description;
			}
			[CompilerGenerated]
			init
			{
				this.Description = a;
			}
		}

		public bool HasGateway
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public IPAddress Address
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = a;
			}
		}

		public A(string Description, bool HasGateway, IPAddress Address)
		{
			this.m_A = Description;
			this.m_A = HasGateway;
			this.m_A = Address;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oq());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oR());
			P_0.Append((object?)Description);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.or());
			P_0.Append(HasGateway.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oS());
			P_0.Append(Address);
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Description)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IPAddress>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Description, other.Description) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<IPAddress>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out bool P_1, out IPAddress P_2)
		{
			P_0 = Description;
			P_1 = HasGateway;
			P_2 = Address;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<A, bool> A;

		public static Func<A, int, (A c, int index)> A;

		public static Func<(A c, int index), int> A;

		public static Func<(A c, int index), int> a;

		public static Func<(A c, int index), int> B;

		public static Func<(A c, int index), string> A;

		public static Func<GatewayIPAddressInformation, bool> A;

		internal bool A(A P_0)
		{
			return IsPrivateIPv4(P_0.Address);
		}

		internal (A c, int index) A(A P_0, int P_1)
		{
			return (c: P_0, index: P_1);
		}

		internal int A((A c, int index) x)
		{
			return LanAddressProvider.a().IsMatch(x.c.Description) ? 1 : 0;
		}

		internal int a((A c, int index) x)
		{
			return (!x.c.HasGateway) ? 1 : 0;
		}

		internal int B((A c, int index) x)
		{
			return x.index;
		}

		internal string b((A c, int index) x)
		{
			return x.c.Address.ToString();
		}

		internal bool A(GatewayIPAddressInformation P_0)
		{
			if (P_0.Address.AddressFamily == AddressFamily.InterNetwork)
			{
				return !P_0.Address.Equals(IPAddress.Any);
			}
			return false;
		}
	}

	public IReadOnlyList<string> GetHosts()
	{
		return A(A());
	}

	public static bool IsPrivateIPv4(IPAddress address)
	{
		if (address.AddressFamily != AddressFamily.InterNetwork)
		{
			return false;
		}
		byte[] addressBytes = address.GetAddressBytes();
		if (addressBytes[0] != 10)
		{
			if (addressBytes[0] == 172)
			{
				byte b = addressBytes[1];
				if (b >= 16 && b <= 31)
				{
					goto IL_0048;
				}
			}
			if (addressBytes[0] == 192)
			{
				return addressBytes[1] == 168;
			}
			return false;
		}
		goto IL_0048;
		IL_0048:
		return true;
	}

	internal static IReadOnlyList<string> A(IEnumerable<A> P_0)
	{
		return (from x in P_0.Where((A a) => IsPrivateIPv4(a.Address)).Select((A item, int item2) => (c: item, index: item2))
			orderby a().IsMatch(x.c.Description) ? 1 : 0, (!x.c.HasGateway) ? 1 : 0, x.index
			select x.c.Address.ToString()).Distinct<string>(StringComparer.Ordinal).Take(4).ToList();
	}

	private static List<A> A()
	{
		List<A> list = new List<A>();
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				bool flag = networkInterface.OperationalStatus != OperationalStatus.Up;
				if (!flag)
				{
					NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
					bool flag2 = ((networkInterfaceType == NetworkInterfaceType.Loopback || networkInterfaceType == NetworkInterfaceType.Tunnel) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					continue;
				}
				IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
				bool hasGateway = iPProperties.GatewayAddresses.Any((GatewayIPAddressInformation P_0) => P_0.Address.AddressFamily == AddressFamily.InterNetwork && !P_0.Address.Equals(IPAddress.Any));
				foreach (UnicastIPAddressInformation unicastAddress in iPProperties.UnicastAddresses)
				{
					list.Add(new A(networkInterface.Name + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cF() + networkInterface.Description, hasGateway, unicastAddress.Address));
				}
			}
		}
		catch (NetworkInformationException)
		{
		}
		return list;
	}

	[GeneratedRegex("vEthernet|VMware|VirtualBox|Hyper-V|WSL|Docker|Tailscale|ZeroTier|Bluetooth|TAP-|OpenVPN|WireGuard|Loopback|Virtual", RegexOptions.IgnoreCase)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	private static Regex a()
	{
		return i.A;
	}
}

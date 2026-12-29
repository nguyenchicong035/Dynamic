using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;

namespace CBoard.Windows.Core.Lan;

public static class LanFrameWriter
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Action<Utf8JsonWriter> A;

		public static Action<Utf8JsonWriter> a;

		public static Action<Utf8JsonWriter> B;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NQ());
		}

		internal void a(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bh());
		}

		internal void B(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eW());
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public string A;

		public string a;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nq());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NR(), this.A);
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nr(), a);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NS());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eF(), this.A);
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public string A;

		public string a;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ns());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NT(), this.A);
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nt(), a);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public string A;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf(), this.A);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NU());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy(), this.A);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public ClipboardEnvelope A;

		internal void A(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV());
			P_0.WritePropertyName(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ez());
			this.A.WriteJson(P_0);
		}
	}

	public static string PairAccepted(string receiverDisplayName, ReadOnlySpan<byte> acceptedMac)
	{
		string a = Base64Url.Encode(acceptedMac);
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nq());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NR(), receiverDisplayName);
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nr(), a);
		});
	}

	public static string PairRejected(string reason)
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NS());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eF(), reason);
		});
	}

	public static string Challenge(ReadOnlySpan<byte> serverNonce, ReadOnlySpan<byte> serverMac)
	{
		string A = Base64Url.Encode(serverNonce);
		string a = Base64Url.Encode(serverMac);
		return LanFrameWriter.A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ns());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NT(), A);
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Nt(), a);
		});
	}

	public static string Ready()
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NQ());
		});
	}

	public static string Pong()
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bh());
		});
	}

	public static string Unpaired()
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eW());
		});
	}

	public static string Error(string code)
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf(), code);
		});
	}

	public static string Premium(string? token)
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.NU());
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cy(), token);
		});
	}

	public static string Message(ClipboardEnvelope envelope)
	{
		return A(delegate(Utf8JsonWriter P_0)
		{
			P_0.WriteString(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.eV());
			P_0.WritePropertyName(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ez());
			envelope.WriteJson(P_0);
		});
	}

	private static string A(Action<Utf8JsonWriter> P_0)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream))
		{
			utf8JsonWriter.WriteStartObject();
			P_0(utf8JsonWriter);
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}

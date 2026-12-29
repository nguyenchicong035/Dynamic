using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Protocol;
using a;

namespace CBoard.Windows.Core.Share;

public sealed class GoogleSignIn(HttpClient http, string clientId, string clientSecret, Action<Uri> openBrowser)
{
	private sealed class A(Action dispose) : IDisposable
	{
		[CompilerGenerated]
		private Action A = dispose;

		public void Dispose()
		{
			dispose();
		}
	}

	private sealed class a(string? IdToken) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		[JsonPropertyName("id_token")]
		public string? IdToken
		{
			[CompilerGenerated]
			get
			{
				return this.IdToken;
			}
			[CompilerGenerated]
			init
			{
				this.IdToken = a;
			}
		}

		public a(string? IdToken)
		{
			this.m_A = IdToken;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kZ());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kz());
			P_0.Append((object?)IdToken);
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.IdToken);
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
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<string>.Default.Equals(this.IdToken, other.IdToken);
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
		}

		[CompilerGenerated]
		public void A(out string? P_0)
		{
			P_0 = IdToken;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<(string Key, string Value), string> A;

		internal string A((string Key, string Value) p)
		{
			return p.Key + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LA() + Uri.EscapeDataString(p.Value);
		}
	}

	[CompilerGenerated]
	private HttpClient m_A = http;

	[CompilerGenerated]
	private string m_A = clientId;

	[CompilerGenerated]
	private string m_a = clientSecret;

	[CompilerGenerated]
	private Action<Uri> m_A = openBrowser;

	private static readonly TimeSpan m_A = TimeSpan.FromMinutes(5L);

	public async Task<string> SignInAsync(string doneMessage, CancellationToken cancellationToken)
	{
		string text = Base64Url.Encode(RandomNumberGenerator.GetBytes(32));
		string item = Base64Url.Encode(SHA256.HashData(Encoding.ASCII.GetBytes(text)));
		string text2 = Base64Url.Encode(RandomNumberGenerator.GetBytes(16));
		TcpListener tcpListener = new TcpListener(IPAddress.Loopback, 0);
		tcpListener.Start();
		using (new A(tcpListener.Stop))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lj());
			defaultInterpolatedStringHandler.AppendFormatted(((IPEndPoint)tcpListener.LocalEndpoint).Port);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HW());
			string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			cancellationTokenSource.CancelAfter(GoogleSignIn.m_A);
			this.openBrowser(new Uri(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LK() + A((_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LB(), this.clientId), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LC(), text3), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lk(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf()), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.id(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LL()), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ll(), item), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LM(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lm()), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CE(), text2), (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LN(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ln()))));
			string text4;
			try
			{
				text4 = await A(tcpListener, text2, doneMessage, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException innerException) when (!cancellationToken.IsCancellationRequested)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LO(), null, innerException);
			}
			using HttpResponseMessage httpResponseMessage = await A(text4, text, text3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!httpResponseMessage.IsSuccessStatusCode)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lo(), httpResponseMessage.StatusCode);
			}
			string text5 = (await httpResponseMessage.Content.ReadFromJsonAsync<a>(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))?.IdToken;
			if (text5 == null || text5.Length <= 0)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lo());
			}
			return text5;
		}
	}

	private static async Task<string> A(TcpListener P_0, string P_1, string P_2, CancellationToken P_3)
	{
		while (true)
		{
			using TcpClient tcpClient = await P_0.AcceptTcpClientAsync(P_3).ConfigureAwait(continueOnCapturedContext: false);
			NetworkStream stream = tcpClient.GetStream();
			string text = await A(stream, P_3).ConfigureAwait(continueOnCapturedContext: false);
			NameValueCollection nameValueCollection = ((text == null) ? null : HttpUtility.ParseQueryString(new Uri(new Uri(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LF()), text).Query));
			if (!(nameValueCollection?[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CE()] != P_1))
			{
				await A(stream, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LG(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lg() + WebUtility.HtmlEncode(P_2) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LH(), P_3).ConfigureAwait(continueOnCapturedContext: false);
				string text2 = nameValueCollection[_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf()];
				if (text2 == null || text2.Length <= 0)
				{
					throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lh());
				}
				return text2;
			}
			await A(stream, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lf(), string.Empty, P_3).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static async Task<string?> A(NetworkStream P_0, CancellationToken P_1)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
		cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(5L));
		byte[] array = new byte[8192];
		int num = 0;
		try
		{
			while (num < array.Length)
			{
				int num2 = await P_0.ReadAsync(array.AsMemory(num), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (num2 == 0)
				{
					return null;
				}
				num += num2;
				string text = Encoding.ASCII.GetString(array, 0, num);
				if (!text.Contains(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fm(), StringComparison.Ordinal))
				{
					continue;
				}
				string[] array2 = text.Substring(0, text.IndexOf('\r')).Split(' ');
				object result;
				if (array2 != null && array2.Length == 3 && array2[0] == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Fh())
				{
					string text2 = array2[1];
					if (text2.StartsWith('/'))
					{
						result = text2;
						goto IL_0167;
					}
				}
				result = null;
				goto IL_0167;
				IL_0167:
				return (string?)result;
			}
		}
		catch (OperationCanceledException) when (!P_1.IsCancellationRequested)
		{
		}
		catch (IOException)
		{
		}
		return null;
	}

	private static async Task A(NetworkStream P_0, string P_1, string P_2, CancellationToken P_3)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(P_2);
		Encoding aSCII = Encoding.ASCII;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LI());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Li());
		defaultInterpolatedStringHandler.AppendFormatted(bytes.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LJ());
		byte[] bytes2 = aSCII.GetBytes(defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			await P_0.WriteAsync(bytes2, P_3).ConfigureAwait(continueOnCapturedContext: false);
			await P_0.WriteAsync(bytes, P_3).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (IOException)
		{
		}
	}

	private async Task<HttpResponseMessage> A(string P_0, string P_1, string P_2, CancellationToken P_3)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_3);
		cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(60L));
		try
		{
			return await this.http.PostAsync(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.La(), new FormUrlEncodedContent(new h<KeyValuePair<string, string>>(new KeyValuePair<string, string>[6]
			{
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cf(), P_0),
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LB(), this.clientId),
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lb(), this.clientSecret),
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LC(), P_2),
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lc(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LD()),
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ld(), P_1)
			})), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (HttpRequestException ex)
		{
			string message = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LE();
			Exception innerException = ex;
			throw new ShareException(message, null, innerException);
		}
		catch (OperationCanceledException innerException2) when (!P_3.IsCancellationRequested)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Le(), null, innerException2);
		}
	}

	private static string A(params (string Key, string Value)[] pairs)
	{
		return string.Join('&', pairs.Select(((string Key, string Value) p) => p.Key + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LA() + Uri.EscapeDataString(p.Value)));
	}
}

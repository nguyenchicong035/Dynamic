using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Storage;
using a;

namespace CBoard.Windows.Core.Share;

public sealed class ShareClient(HttpClient http, Uri shareOrigin, string firebaseApiKey, LocalFiles files, TimeProvider time)
{
	private sealed class A(string RefreshToken, string? Email) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		[JsonPropertyName("refreshToken")]
		public string RefreshToken
		{
			[CompilerGenerated]
			get
			{
				return this.RefreshToken;
			}
			[CompilerGenerated]
			init
			{
				this.RefreshToken = text;
			}
		}

		[JsonPropertyName("email")]
		public string? Email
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

		public A(string RefreshToken, string? Email)
		{
			this.m_A = RefreshToken;
			a = Email;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ln());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lO());
			P_0.Append((object?)RefreshToken);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cS());
			P_0.Append((object?)Email);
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.RefreshToken)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.RefreshToken, other.RefreshToken))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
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
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string? Email)
		{
			P_0 = RefreshToken;
			Email = this.Email;
		}
	}

	private sealed class a(string? IdToken, string? RefreshToken, TimeSpan ExpiresIn) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? m_a;

		[CompilerGenerated]
		private readonly TimeSpan m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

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
				this.IdToken = text;
			}
		}

		public string? RefreshToken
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

		public TimeSpan ExpiresIn
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = timeSpan;
			}
		}

		public a(string? IdToken, string? RefreshToken, TimeSpan ExpiresIn)
		{
			this.m_A = IdToken;
			m_a = RefreshToken;
			this.m_A = ExpiresIn;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lo());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lP());
			P_0.Append((object?)RefreshToken);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lp());
			P_0.Append(ExpiresIn.ToString());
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.IdToken)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.IdToken, other.IdToken) && EqualityComparer<string>.Default.Equals(m_a, other.m_a))
				{
					return EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A);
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
			m_a = original.m_a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out TimeSpan P_2)
		{
			P_0 = IdToken;
			P_1 = RefreshToken;
			P_2 = ExpiresIn;
		}
	}

	private sealed class B(string PostBody, string RequestUri, bool ReturnSecureToken, string? IdToken) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? m_B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		[JsonPropertyName("postBody")]
		public string PostBody
		{
			[CompilerGenerated]
			get
			{
				return this.PostBody;
			}
			[CompilerGenerated]
			init
			{
				this.PostBody = text;
			}
		}

		[JsonPropertyName("requestUri")]
		public string RequestUri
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

		[JsonPropertyName("returnSecureToken")]
		public bool ReturnSecureToken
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

		[JsonPropertyName("idToken")]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? IdToken
		{
			[CompilerGenerated]
			get
			{
				return m_B;
			}
			[CompilerGenerated]
			init
			{
				m_B = b;
			}
		}

		public B(string PostBody, string RequestUri, bool ReturnSecureToken, string? IdToken)
		{
			this.m_A = PostBody;
			a = RequestUri;
			this.m_A = ReturnSecureToken;
			m_B = IdToken;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lQ());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lq());
			P_0.Append((object?)PostBody);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lR());
			P_0.Append((object?)RequestUri);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lr());
			P_0.Append(ReturnSecureToken.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lS());
			P_0.Append((object?)IdToken);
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.PostBody)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_B);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.PostBody, other.PostBody) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(m_B, other.m_B);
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
			a = original.a;
			this.m_A = original.m_A;
			m_B = original.m_B;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out bool P_2, out string? IdToken)
		{
			P_0 = PostBody;
			P_1 = RequestUri;
			P_2 = ReturnSecureToken;
			IdToken = this.IdToken;
		}
	}

	private sealed class b(string? IdToken, string? RefreshToken, string? ExpiresIn, string? Email, string? FullName = null, string? DisplayName = null) : IEquatable<b>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string? m_b;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private readonly string? c;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(b);
			}
		}

		[JsonPropertyName("idToken")]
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
				this.IdToken = text;
			}
		}

		[JsonPropertyName("refreshToken")]
		public string? RefreshToken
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

		[JsonPropertyName("expiresIn")]
		public string? ExpiresIn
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

		[JsonPropertyName("email")]
		public string? Email
		{
			[CompilerGenerated]
			get
			{
				return m_b;
			}
			[CompilerGenerated]
			init
			{
				m_b = text;
			}
		}

		[JsonPropertyName("fullName")]
		public string? FullName
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = text;
			}
		}

		[JsonPropertyName("displayName")]
		public string? DisplayName
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = text;
			}
		}

		public b(string? IdToken, string? RefreshToken, string? ExpiresIn, string? Email, string? FullName = null, string? DisplayName = null)
		{
			this.m_A = IdToken;
			a = RefreshToken;
			B = ExpiresIn;
			m_b = Email;
			C = FullName;
			c = DisplayName;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ls());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lP());
			P_0.Append((object?)RefreshToken);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lp());
			P_0.Append((object?)ExpiresIn);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cS());
			P_0.Append((object?)Email);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lT());
			P_0.Append((object?)FullName);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lt());
			P_0.Append((object?)DisplayName);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(b? P_0, b? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(b? P_0, b? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.IdToken)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as b);
		}

		[CompilerGenerated]
		public bool Equals(b? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.IdToken, other.IdToken) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(m_b, other.m_b) && EqualityComparer<string>.Default.Equals(C, other.C))
				{
					return EqualityComparer<string>.Default.Equals(c, other.c);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public b A()
		{
			return new b(this);
		}

		[CompilerGenerated]
		private b(b original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			m_b = original.m_b;
			C = original.C;
			c = original.c;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out string? P_2, out string? P_3, out string? P_4, out string? P_5)
		{
			P_0 = IdToken;
			P_1 = RefreshToken;
			P_2 = ExpiresIn;
			P_3 = Email;
			P_4 = FullName;
			P_5 = DisplayName;
		}
	}

	private sealed class C(string? Email, bool SignedIn, bool Premium, DateTimeOffset? PeriodEnd, string? DeviceToken, DateTimeOffset? DeviceTokenExpiresAt, string? Name = null, string? Avatar = null, string? FriendCode = null, bool? ShowInvite = null, string? Uid = null) : IEquatable<C>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly DateTimeOffset? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private readonly string? m_C;

		[CompilerGenerated]
		private readonly bool? m_A;

		[CompilerGenerated]
		private readonly string? c;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(C);
			}
		}

		[JsonPropertyName("email")]
		public string? Email
		{
			[CompilerGenerated]
			get
			{
				return this.Email;
			}
			[CompilerGenerated]
			init
			{
				this.Email = text;
			}
		}

		[JsonPropertyName("signedIn")]
		public bool SignedIn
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

		[JsonPropertyName("premium")]
		public bool Premium
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = flag;
			}
		}

		[JsonPropertyName("periodEnd")]
		public DateTimeOffset? PeriodEnd
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		[JsonPropertyName("deviceToken")]
		public string? DeviceToken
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

		[JsonPropertyName("deviceTokenExpiresAt")]
		public DateTimeOffset? DeviceTokenExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = dateTimeOffset;
			}
		}

		[JsonPropertyName("name")]
		public string? Name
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

		[JsonPropertyName("avatar")]
		public string? Avatar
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

		[JsonPropertyName("friendCode")]
		public string? FriendCode
		{
			[CompilerGenerated]
			get
			{
				return m_C;
			}
			[CompilerGenerated]
			init
			{
				m_C = text;
			}
		}

		[JsonPropertyName("showInvite")]
		public bool? ShowInvite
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

		[JsonPropertyName("uid")]
		public string? Uid
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = text;
			}
		}

		public C(string? Email, bool SignedIn, bool Premium, DateTimeOffset? PeriodEnd, string? DeviceToken, DateTimeOffset? DeviceTokenExpiresAt, string? Name = null, string? Avatar = null, string? FriendCode = null, bool? ShowInvite = null, string? Uid = null)
		{
			this.m_A = Email;
			this.m_A = SignedIn;
			this.a = Premium;
			this.m_A = PeriodEnd;
			this.a = DeviceToken;
			a = DeviceTokenExpiresAt;
			B = Name;
			b = Avatar;
			m_C = FriendCode;
			this.m_A = ShowInvite;
			c = Uid;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lU());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DL());
			P_0.Append((object?)Email);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dl());
			P_0.Append(SignedIn.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DM());
			P_0.Append(Premium.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dm());
			P_0.Append(PeriodEnd.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DN());
			P_0.Append((object?)DeviceToken);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dn());
			P_0.Append(DeviceTokenExpiresAt.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bn());
			P_0.Append((object?)Avatar);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DO());
			P_0.Append((object?)FriendCode);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Do());
			P_0.Append(ShowInvite.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BW());
			P_0.Append((object?)Uid);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(C? P_0, C? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(C? P_0, C? P_1)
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
			return ((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Email)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_C)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as C);
		}

		[CompilerGenerated]
		public bool Equals(C? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Email, other.Email) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<DateTimeOffset?>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(m_C, other.m_C) && EqualityComparer<bool?>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(c, other.c);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public C A()
		{
			return new C(this);
		}

		[CompilerGenerated]
		private C(C original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
			B = original.B;
			b = original.b;
			m_C = original.m_C;
			this.m_A = original.m_A;
			c = original.c;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out bool P_1, out bool P_2, out DateTimeOffset? P_3, out string? P_4, out DateTimeOffset? P_5, out string? P_6, out string? P_7, out string? P_8, out bool? P_9, out string? P_10)
		{
			P_0 = Email;
			P_1 = SignedIn;
			P_2 = Premium;
			P_3 = PeriodEnd;
			P_4 = DeviceToken;
			P_5 = DeviceTokenExpiresAt;
			P_6 = Name;
			P_7 = Avatar;
			P_8 = FriendCode;
			P_9 = ShowInvite;
			P_10 = Uid;
		}
	}

	private sealed class c(string? Code) : IEquatable<c>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(c);
			}
		}

		[JsonPropertyName("code")]
		public string? Code
		{
			[CompilerGenerated]
			get
			{
				return this.Code;
			}
			[CompilerGenerated]
			init
			{
				this.Code = a;
			}
		}

		public c(string? Code)
		{
			this.m_A = Code;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lu());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
			P_0.Append((object?)Code);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(c? P_0, c? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(c? P_0, c? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as c);
		}

		[CompilerGenerated]
		public bool Equals(c? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<string>.Default.Equals(this.Code, other.Code);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public c A()
		{
			return new c(this);
		}

		[CompilerGenerated]
		private c(c original)
		{
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0)
		{
			P_0 = Code;
		}
	}

	private sealed class D(string? Avatar) : IEquatable<D>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(D);
			}
		}

		[JsonPropertyName("avatar")]
		public string? Avatar
		{
			[CompilerGenerated]
			get
			{
				return this.Avatar;
			}
			[CompilerGenerated]
			init
			{
				this.Avatar = a;
			}
		}

		public D(string? Avatar)
		{
			this.m_A = Avatar;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lV());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lv());
			P_0.Append((object?)Avatar);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(D? P_0, D? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(D? P_0, D? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Avatar);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as D);
		}

		[CompilerGenerated]
		public bool Equals(D? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<string>.Default.Equals(this.Avatar, other.Avatar);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public D A()
		{
			return new D(this);
		}

		[CompilerGenerated]
		private D(D original)
		{
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0)
		{
			P_0 = Avatar;
		}
	}

	private sealed class d(string Code, string Name, bool Admin, int People, int Burning, long? MineLitAt) : IEquatable<d>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly long? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(d);
			}
		}

		public string Code
		{
			[CompilerGenerated]
			get
			{
				return this.Code;
			}
			[CompilerGenerated]
			init
			{
				this.Code = text;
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

		public bool Admin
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

		public int People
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

		public int Burning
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

		public long? MineLitAt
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

		public d(string Code, string Name, bool Admin, int People, int Burning, long? MineLitAt)
		{
			this.m_A = Code;
			this.a = Name;
			this.m_A = Admin;
			this.m_A = People;
			a = Burning;
			this.m_A = MineLitAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lW());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
			P_0.Append((object?)Code);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CX());
			P_0.Append(Admin.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cx());
			P_0.Append(People.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CY());
			P_0.Append(Burning.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cy());
			P_0.Append(MineLitAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(d? P_0, d? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(d? P_0, d? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as d);
		}

		[CompilerGenerated]
		public bool Equals(d? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Code, other.Code) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a))
				{
					return EqualityComparer<long?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public d A()
		{
			return new d(this);
		}

		[CompilerGenerated]
		private d(d original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out bool P_2, out int P_3, out int P_4, out long? P_5)
		{
			P_0 = Code;
			P_1 = Name;
			P_2 = Admin;
			P_3 = People;
			P_4 = Burning;
			P_5 = MineLitAt;
		}
	}

	private sealed class E(IReadOnlyList<d>? Rooms, long Now, long BurnMs) : IEquatable<E>
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<d>? m_A;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly long a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(E);
			}
		}

		public IReadOnlyList<d>? Rooms
		{
			[CompilerGenerated]
			get
			{
				return this.Rooms;
			}
			[CompilerGenerated]
			init
			{
				this.Rooms = value;
			}
		}

		public long Now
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

		public long BurnMs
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

		public E(IReadOnlyList<d>? Rooms, long Now, long BurnMs)
		{
			this.m_A = Rooms;
			this.m_A = Now;
			a = BurnMs;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lw());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cz());
			P_0.Append(Rooms);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cA());
			P_0.Append(Now.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lX());
			P_0.Append(BurnMs.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(E? P_0, E? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(E? P_0, E? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<d>>.Default.GetHashCode(this.Rooms)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as E);
		}

		[CompilerGenerated]
		public bool Equals(E? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<d>>.Default.Equals(this.Rooms, other.Rooms) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<long>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public E A()
		{
			return new E(this);
		}

		[CompilerGenerated]
		private E(E original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out IReadOnlyList<d>? Rooms, out long P_1, out long P_2)
		{
			Rooms = this.Rooms;
			P_1 = Now;
			P_2 = BurnMs;
		}
	}

	private sealed class e(string Code, string Name) : IEquatable<e>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(e);
			}
		}

		public string Code
		{
			[CompilerGenerated]
			get
			{
				return this.Code;
			}
			[CompilerGenerated]
			init
			{
				this.Code = text;
			}
		}

		public string Name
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

		public e(string Code, string Name)
		{
			this.m_A = Code;
			a = Name;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lx());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
			P_0.Append((object?)Code);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(e? P_0, e? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(e? P_0, e? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as e);
		}

		[CompilerGenerated]
		public bool Equals(e? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Code, other.Code))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public e A()
		{
			return new e(this);
		}

		[CompilerGenerated]
		private e(e original)
		{
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1)
		{
			P_0 = Code;
			P_1 = Name;
		}
	}

	private sealed class F(long Id, string Uid, long LitAt, string? Wish) : IEquatable<F>
	{
		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly long a;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(F);
			}
		}

		public long Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = num;
			}
		}

		public string Uid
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

		public long LitAt
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = num;
			}
		}

		public string? Wish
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

		public F(long Id, string Uid, long LitAt, string? Wish)
		{
			this.m_A = Id;
			this.m_A = Uid;
			this.a = LitAt;
			a = Wish;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lY());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bv());
			P_0.Append(Id.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BW());
			P_0.Append((object?)Uid);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cb());
			P_0.Append(LitAt.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cC());
			P_0.Append((object?)Wish);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(F? P_0, F? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(F? P_0, F? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as F);
		}

		[CompilerGenerated]
		public bool Equals(F? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<long>.Default.Equals(this.a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public F A()
		{
			return new F(this);
		}

		[CompilerGenerated]
		private F(F original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out long P_0, out string P_1, out long P_2, out string? Wish)
		{
			P_0 = Id;
			P_1 = Uid;
			P_2 = LitAt;
			Wish = this.Wish;
		}
	}

	private sealed class f(string Uid, string? Name, string? Avatar, int Sticks, long LastAt) : IEquatable<f>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(f);
			}
		}

		public string Uid
		{
			[CompilerGenerated]
			get
			{
				return this.Uid;
			}
			[CompilerGenerated]
			init
			{
				this.Uid = text;
			}
		}

		public string? Name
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

		public string? Avatar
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

		public int Sticks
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

		public long LastAt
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

		public f(string Uid, string? Name, string? Avatar, int Sticks, long LastAt)
		{
			this.m_A = Uid;
			a = Name;
			B = Avatar;
			this.m_A = Sticks;
			this.m_A = LastAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ly());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bm());
			P_0.Append((object?)Uid);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bn());
			P_0.Append((object?)Avatar);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cD());
			P_0.Append(Sticks.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cd());
			P_0.Append(LastAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(f? P_0, f? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(f? P_0, f? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Uid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as f);
		}

		[CompilerGenerated]
		public bool Equals(f? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Uid, other.Uid) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<long>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public f A()
		{
			return new f(this);
		}

		[CompilerGenerated]
		private f(f original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string Uid, out string? P_1, out string? P_2, out int P_3, out long P_4)
		{
			Uid = this.Uid;
			P_1 = Name;
			P_2 = Avatar;
			P_3 = Sticks;
			P_4 = LastAt;
		}
	}

	private sealed class G(F Stick, f Person) : IEquatable<G>
	{
		[CompilerGenerated]
		private readonly F m_A;

		[CompilerGenerated]
		private readonly f m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(G);
			}
		}

		public F Stick
		{
			[CompilerGenerated]
			get
			{
				return this.Stick;
			}
			[CompilerGenerated]
			init
			{
				this.Stick = a;
			}
		}

		public f Person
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

		public G(F Stick, f Person)
		{
			this.m_A = Stick;
			this.m_A = Person;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lZ());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.LT());
			P_0.Append(Stick);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lt());
			P_0.Append(Person);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(G? P_0, G? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(G? P_0, G? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<F>.Default.GetHashCode(this.Stick)) * -1521134295 + EqualityComparer<f>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as G);
		}

		[CompilerGenerated]
		public bool Equals(G? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<F>.Default.Equals(this.Stick, other.Stick))
				{
					return EqualityComparer<f>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public G A()
		{
			return new G(this);
		}

		[CompilerGenerated]
		private G(G original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out F P_0, out f P_1)
		{
			P_0 = Stick;
			P_1 = Person;
		}
	}

	private sealed class g(string? U, string? S, long? ExpiresAt) : IEquatable<g>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly long? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(g);
			}
		}

		[JsonPropertyName("u")]
		public string? U
		{
			[CompilerGenerated]
			get
			{
				return this.U;
			}
			[CompilerGenerated]
			init
			{
				this.U = text;
			}
		}

		[JsonPropertyName("s")]
		public string? S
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

		[JsonPropertyName("expiresAt")]
		public long? ExpiresAt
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

		public g(string? U, string? S, long? ExpiresAt)
		{
			this.m_A = U;
			a = S;
			this.m_A = ExpiresAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lz());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MA());
			P_0.Append((object?)U);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ma());
			P_0.Append((object?)S);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(g? P_0, g? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(g? P_0, g? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.U)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as g);
		}

		[CompilerGenerated]
		public bool Equals(g? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.U, other.U) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<long?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public g A()
		{
			return new g(this);
		}

		[CompilerGenerated]
		private g(g original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out long? P_2)
		{
			P_0 = U;
			P_1 = S;
			P_2 = ExpiresAt;
		}
	}

	private sealed class H(string? Url, DateTimeOffset? ExpiresAt) : IEquatable<H>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(H);
			}
		}

		[JsonPropertyName("url")]
		public string? Url
		{
			[CompilerGenerated]
			get
			{
				return this.Url;
			}
			[CompilerGenerated]
			init
			{
				this.Url = a;
			}
		}

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset? ExpiresAt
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

		public H(string? Url, DateTimeOffset? ExpiresAt)
		{
			this.m_A = Url;
			this.m_A = ExpiresAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MB());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.De());
			P_0.Append((object?)Url);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Url)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Url, other.Url))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out DateTimeOffset? P_1)
		{
			P_0 = Url;
			P_1 = ExpiresAt;
		}
	}

	private sealed class h(string? Code, string? Url, DateTimeOffset? ExpiresAt) : IEquatable<h>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(h);
			}
		}

		[JsonPropertyName("code")]
		public string? Code
		{
			[CompilerGenerated]
			get
			{
				return this.Code;
			}
			[CompilerGenerated]
			init
			{
				this.Code = text;
			}
		}

		[JsonPropertyName("url")]
		public string? Url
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

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset? ExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public h(string? Code, string? Url, DateTimeOffset? ExpiresAt)
		{
			this.m_A = Code;
			a = Url;
			this.m_A = ExpiresAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mb());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
			P_0.Append((object?)Code);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DD());
			P_0.Append((object?)Url);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(h? P_0, h? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(h? P_0, h? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as h);
		}

		[CompilerGenerated]
		public bool Equals(h? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Code, other.Code) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public h A()
		{
			return new h(this);
		}

		[CompilerGenerated]
		private h(h original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out DateTimeOffset? P_2)
		{
			P_0 = Code;
			P_1 = Url;
			P_2 = ExpiresAt;
		}
	}

	private sealed class I(JsonElement? Friend) : IEquatable<I>
	{
		[CompilerGenerated]
		private readonly JsonElement? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(I);
			}
		}

		[JsonPropertyName("friend")]
		public JsonElement? Friend
		{
			[CompilerGenerated]
			get
			{
				return this.Friend;
			}
			[CompilerGenerated]
			init
			{
				this.Friend = a;
			}
		}

		public I(JsonElement? Friend)
		{
			this.m_A = Friend;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MC());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kI());
			P_0.Append(Friend.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(I? P_0, I? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(I? P_0, I? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<JsonElement?>.Default.GetHashCode(this.Friend);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as I);
		}

		[CompilerGenerated]
		public bool Equals(I? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<JsonElement?>.Default.Equals(this.Friend, other.Friend);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public I A()
		{
			return new I(this);
		}

		[CompilerGenerated]
		private I(I original)
		{
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out JsonElement? P_0)
		{
			P_0 = Friend;
		}
	}

	private sealed class i(string? Url) : IEquatable<i>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(i);
			}
		}

		[JsonPropertyName("url")]
		public string? Url
		{
			[CompilerGenerated]
			get
			{
				return this.Url;
			}
			[CompilerGenerated]
			init
			{
				this.Url = a;
			}
		}

		public i(string? Url)
		{
			this.m_A = Url;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mc());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.De());
			P_0.Append((object?)Url);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(i? P_0, i? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(i? P_0, i? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Url);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as i);
		}

		[CompilerGenerated]
		public bool Equals(i? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract)
				{
					return EqualityComparer<string>.Default.Equals(this.Url, other.Url);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public i A()
		{
			return new i(this);
		}

		[CompilerGenerated]
		private i(i original)
		{
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0)
		{
			P_0 = Url;
		}
	}

	private sealed class J(string? Code, string? Url, string? Name, DateTimeOffset? ExpiresAt) : IEquatable<J>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(J);
			}
		}

		[JsonPropertyName("code")]
		public string? Code
		{
			[CompilerGenerated]
			get
			{
				return this.Code;
			}
			[CompilerGenerated]
			init
			{
				this.Code = text;
			}
		}

		[JsonPropertyName("url")]
		public string? Url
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

		[JsonPropertyName("name")]
		public string? Name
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

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset? ExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public J(string? Code, string? Url, string? Name, DateTimeOffset? ExpiresAt)
		{
			this.m_A = Code;
			a = Url;
			B = Name;
			this.m_A = ExpiresAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MD());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Cw());
			P_0.Append((object?)Code);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DD());
			P_0.Append((object?)Url);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(J? P_0, J? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(J? P_0, J? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Code)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as J);
		}

		[CompilerGenerated]
		public bool Equals(J? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Code, other.Code) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public J A()
		{
			return new J(this);
		}

		[CompilerGenerated]
		private J(J original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out string? P_2, out DateTimeOffset? P_3)
		{
			P_0 = Code;
			P_1 = Url;
			P_2 = Name;
			P_3 = ExpiresAt;
		}
	}

	private sealed class j(Stream source, long length, Action<long> written) : HttpContent()
	{
		[CompilerGenerated]
		private Stream A = source;

		[CompilerGenerated]
		private long A = length;

		[CompilerGenerated]
		private Action<long> A = written;

		private const int A = 81920;

		protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
		{
			return SerializeToStreamAsync(stream, context, CancellationToken.None);
		}

		protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
		{
			byte[] array = new byte[(int)Math.Min(81920L, Math.Max(this.length, 1L))];
			long num = 0L;
			while (num < this.length)
			{
				int num2 = await this.source.ReadAsync(array.AsMemory(0, (int)Math.Min(array.Length, this.length - num)), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (num2 == 0)
				{
					throw new EndOfStreamException();
				}
				await stream.WriteAsync(array.AsMemory(0, num2), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				num += num2;
				this.written(num);
			}
		}

		protected override bool TryComputeLength(out long size)
		{
			size = this.length;
			return true;
		}
	}

	private sealed class K(string? Id, long PartSize) : IEquatable<K>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(K);
			}
		}

		[JsonPropertyName("id")]
		public string? Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = a;
			}
		}

		[JsonPropertyName("partSize")]
		public long PartSize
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

		public K(string? Id, long PartSize)
		{
			this.m_A = Id;
			this.m_A = PartSize;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Md());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bv());
			P_0.Append((object?)Id);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ME());
			P_0.Append(PartSize.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(K? P_0, K? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(K? P_0, K? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as K);
		}

		[CompilerGenerated]
		public bool Equals(K? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id))
				{
					return EqualityComparer<long>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public K A()
		{
			return new K(this);
		}

		[CompilerGenerated]
		private K(K original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out long P_1)
		{
			P_0 = Id;
			P_1 = PartSize;
		}
	}

	private sealed class k(int PartNumber, string? ETag) : IEquatable<k>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(k);
			}
		}

		[JsonPropertyName("partNumber")]
		public int PartNumber
		{
			[CompilerGenerated]
			get
			{
				return this.PartNumber;
			}
			[CompilerGenerated]
			init
			{
				this.PartNumber = a;
			}
		}

		[JsonPropertyName("etag")]
		public string? ETag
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

		public k(int PartNumber, string? ETag)
		{
			this.m_A = PartNumber;
			this.m_A = ETag;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Me());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MF());
			P_0.Append(PartNumber.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mf());
			P_0.Append((object?)ETag);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(k? P_0, k? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(k? P_0, k? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.PartNumber)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as k);
		}

		[CompilerGenerated]
		public bool Equals(k? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.PartNumber, other.PartNumber))
				{
					return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public k A()
		{
			return new k(this);
		}

		[CompilerGenerated]
		private k(k original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out int P_0, out string? P_1)
		{
			P_0 = PartNumber;
			P_1 = ETag;
		}
	}

	private sealed class L(int Used, int Limit) : IEquatable<L>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(L);
			}
		}

		public int Used
		{
			[CompilerGenerated]
			get
			{
				return this.Used;
			}
			[CompilerGenerated]
			init
			{
				this.Used = num;
			}
		}

		public int Limit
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

		public L(int Used, int Limit)
		{
			this.m_A = Used;
			a = Limit;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MG());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mg());
			P_0.Append(Used.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MH());
			P_0.Append(Limit.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(L? P_0, L? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(L? P_0, L? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Used)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as L);
		}

		[CompilerGenerated]
		public bool Equals(L? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(this.Used, other.Used))
				{
					return EqualityComparer<int>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public L A()
		{
			return new L(this);
		}

		[CompilerGenerated]
		private L(L original)
		{
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out int P_0, out int P_1)
		{
			P_0 = Used;
			P_1 = Limit;
		}
	}

	private sealed class l(bool Premium, DateTimeOffset ResetsAt, Dictionary<string, L>? Tools) : IEquatable<l>
	{
		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly Dictionary<string, L>? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(l);
			}
		}

		public bool Premium
		{
			[CompilerGenerated]
			get
			{
				return this.Premium;
			}
			[CompilerGenerated]
			init
			{
				this.Premium = a;
			}
		}

		public DateTimeOffset ResetsAt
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

		public Dictionary<string, L>? Tools
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = value;
			}
		}

		public l(bool Premium, DateTimeOffset ResetsAt, Dictionary<string, L>? Tools)
		{
			this.m_A = Premium;
			this.m_A = ResetsAt;
			this.m_A = Tools;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mh());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dp());
			P_0.Append(Premium.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DQ());
			P_0.Append(ResetsAt.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MI());
			P_0.Append(Tools);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(l? P_0, l? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(l? P_0, l? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Premium)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Dictionary<string, L>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as l);
		}

		[CompilerGenerated]
		public bool Equals(l? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.Premium, other.Premium) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<Dictionary<string, L>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public l A()
		{
			return new l(this);
		}

		[CompilerGenerated]
		private l(l original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out bool P_0, out DateTimeOffset P_1, out Dictionary<string, L>? Tools)
		{
			P_0 = Premium;
			P_1 = ResetsAt;
			Tools = this.Tools;
		}
	}

	private sealed class M(string? Error, string? Who = null) : IEquatable<M>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(M);
			}
		}

		[JsonPropertyName("error")]
		public string? Error
		{
			[CompilerGenerated]
			get
			{
				return this.Error;
			}
			[CompilerGenerated]
			init
			{
				this.Error = text;
			}
		}

		[JsonPropertyName("who")]
		public string? Who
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

		public M(string? Error, string? Who = null)
		{
			this.m_A = Error;
			a = Who;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mi());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MJ());
			P_0.Append((object?)Error);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mj());
			P_0.Append((object?)Who);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(M? P_0, M? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(M? P_0, M? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Error)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as M);
		}

		[CompilerGenerated]
		public bool Equals(M? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Error, other.Error))
				{
					return EqualityComparer<string>.Default.Equals(a, other.a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public M A()
		{
			return new M(this);
		}

		[CompilerGenerated]
		private M(M original)
		{
			this.m_A = original.m_A;
			a = original.a;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1)
		{
			P_0 = Error;
			P_1 = Who;
		}
	}

	private sealed class m(string? Url, string? Name, long Size, string? Kind = null, DateTimeOffset? ExpiresAt = null) : IEquatable<m>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(m);
			}
		}

		[JsonPropertyName("url")]
		public string? Url
		{
			[CompilerGenerated]
			get
			{
				return this.Url;
			}
			[CompilerGenerated]
			init
			{
				this.Url = text;
			}
		}

		[JsonPropertyName("name")]
		public string? Name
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

		[JsonPropertyName("size")]
		public long Size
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

		[JsonPropertyName("kind")]
		public string? Kind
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

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset? ExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public m(string? Url, string? Name, long Size, string? Kind = null, DateTimeOffset? ExpiresAt = null)
		{
			this.m_A = Url;
			a = Name;
			this.m_A = Size;
			B = Kind;
			this.m_A = ExpiresAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MK());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.De());
			P_0.Append((object?)Url);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BN());
			P_0.Append((object?)Name);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DF());
			P_0.Append(Size.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cR());
			P_0.Append((object?)Kind);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(m? P_0, m? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(m? P_0, m? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Url)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as m);
		}

		[CompilerGenerated]
		public bool Equals(m? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Url, other.Url) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public m A()
		{
			return new m(this);
		}

		[CompilerGenerated]
		private m(m original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			B = original.B;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out long P_2, out string? P_3, out DateTimeOffset? P_4)
		{
			P_0 = Url;
			P_1 = Name;
			P_2 = Size;
			P_3 = Kind;
			P_4 = ExpiresAt;
		}
	}

	private sealed class N(string? Id, string? Url, DateTimeOffset? ExpiresAt) : IEquatable<N>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(N);
			}
		}

		[JsonPropertyName("id")]
		public string? Id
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

		[JsonPropertyName("url")]
		public string? Url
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

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset? ExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public N(string? Id, string? Url, DateTimeOffset? ExpiresAt)
		{
			this.m_A = Id;
			a = Url;
			this.m_A = ExpiresAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mk());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bv());
			P_0.Append((object?)Id);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DD());
			P_0.Append((object?)Url);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(N? P_0, N? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(N? P_0, N? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as N);
		}

		[CompilerGenerated]
		public bool Equals(N? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public N A()
		{
			return new N(this);
		}

		[CompilerGenerated]
		private N(N original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out DateTimeOffset? P_2)
		{
			P_0 = Id;
			P_1 = Url;
			P_2 = ExpiresAt;
		}
	}

	private sealed class n(DateTimeOffset ExpiresAt, int Pending, List<O>? Batches, string? PendingFrom) : IEquatable<n>
	{
		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly List<O>? m_A;

		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(n);
			}
		}

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset ExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return this.ExpiresAt;
			}
			[CompilerGenerated]
			init
			{
				this.ExpiresAt = a;
			}
		}

		[JsonPropertyName("pending")]
		public int Pending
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

		[JsonPropertyName("batches")]
		public List<O>? Batches
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = value;
			}
		}

		[JsonPropertyName("pendingFrom")]
		public string? PendingFrom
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

		public n(DateTimeOffset ExpiresAt, int Pending, List<O>? Batches, string? PendingFrom)
		{
			this.m_A = ExpiresAt;
			this.m_A = Pending;
			this.m_A = Batches;
			this.m_A = PendingFrom;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ML());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Di());
			P_0.Append(ExpiresAt.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DJ());
			P_0.Append(Pending.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dj());
			P_0.Append(Batches);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DK());
			P_0.Append((object?)PendingFrom);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(n? P_0, n? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(n? P_0, n? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.ExpiresAt)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<List<O>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as n);
		}

		[CompilerGenerated]
		public bool Equals(n? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DateTimeOffset>.Default.Equals(this.ExpiresAt, other.ExpiresAt) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<List<O>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public n A()
		{
			return new n(this);
		}

		[CompilerGenerated]
		private n(n original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out DateTimeOffset P_0, out int P_1, out List<O>? Batches, out string? P_3)
		{
			P_0 = ExpiresAt;
			P_1 = Pending;
			Batches = this.Batches;
			P_3 = PendingFrom;
		}
	}

	private sealed class O(string? Id, string? From, DateTimeOffset ExpiresAt, List<m>? Files) : IEquatable<O>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly List<m>? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(O);
			}
		}

		[JsonPropertyName("id")]
		public string? Id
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

		[JsonPropertyName("from")]
		public string? From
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

		[JsonPropertyName("expiresAt")]
		public DateTimeOffset ExpiresAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		[JsonPropertyName("files")]
		public List<m>? Files
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = value;
			}
		}

		public O(string? Id, string? From, DateTimeOffset ExpiresAt, List<m>? Files)
		{
			this.m_A = Id;
			a = From;
			this.m_A = ExpiresAt;
			this.m_A = Files;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ml());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bv());
			P_0.Append((object?)Id);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DH());
			P_0.Append((object?)From);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dd());
			P_0.Append(ExpiresAt.ToString());
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dh());
			P_0.Append(Files);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(O? P_0, O? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(O? P_0, O? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<List<m>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as O);
		}

		[CompilerGenerated]
		public bool Equals(O? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<List<m>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public O A()
		{
			return new O(this);
		}

		[CompilerGenerated]
		private O(O original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out DateTimeOffset P_2, out List<m>? Files)
		{
			P_0 = Id;
			P_1 = From;
			P_2 = ExpiresAt;
			Files = this.Files;
		}
	}

	private sealed class o(string? IdToken, string? RefreshToken, string? ExpiresIn) : IEquatable<o>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		[JsonPropertyName("idToken")]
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
				this.IdToken = text;
			}
		}

		[JsonPropertyName("refreshToken")]
		public string? RefreshToken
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

		[JsonPropertyName("expiresIn")]
		public string? ExpiresIn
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

		public o(string? IdToken, string? RefreshToken, string? ExpiresIn)
		{
			this.m_A = IdToken;
			a = RefreshToken;
			B = ExpiresIn;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MM());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lP());
			P_0.Append((object?)RefreshToken);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lp());
			P_0.Append((object?)ExpiresIn);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.IdToken)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as o);
		}

		[CompilerGenerated]
		public bool Equals(o? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.IdToken, other.IdToken) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o A()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out string? P_2)
		{
			P_0 = IdToken;
			P_1 = RefreshToken;
			P_2 = ExpiresIn;
		}
	}

	private sealed class P(string? IdToken, string? RefreshToken, string? ExpiresIn) : IEquatable<P>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(P);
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
				this.IdToken = text;
			}
		}

		[JsonPropertyName("refresh_token")]
		public string? RefreshToken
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

		[JsonPropertyName("expires_in")]
		public string? ExpiresIn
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

		public P(string? IdToken, string? RefreshToken, string? ExpiresIn)
		{
			this.m_A = IdToken;
			a = RefreshToken;
			B = ExpiresIn;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mm());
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
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lP());
			P_0.Append((object?)RefreshToken);
			P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.lp());
			P_0.Append((object?)ExpiresIn);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(P? P_0, P? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(P? P_0, P? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.IdToken)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as P);
		}

		[CompilerGenerated]
		public bool Equals(P? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.IdToken, other.IdToken) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<string>.Default.Equals(B, other.B);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public P A()
		{
			return new P(this);
		}

		[CompilerGenerated]
		private P(P original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out string? P_2)
		{
			P_0 = IdToken;
			P_1 = RefreshToken;
			P_2 = ExpiresIn;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class p
	{
		public static readonly p A = new p();

		public static Action<long> A;

		public static Action<HttpRequestMessage> A;

		public static Func<O, bool> A;

		public static Func<m, SharedFile> A;

		public static Func<O, InboxBatch> A;

		public static Func<KeyValuePair<string, L>, bool> A;

		public static Func<KeyValuePair<string, L>, string> A;

		public static Func<d, IncenseRoomRow> A;

		internal void A(long P_0)
		{
			if (P_0 > 40000)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MN());
			}
		}

		internal void A(HttpRequestMessage P_0)
		{
		}

		internal bool A(O P_0)
		{
			string id = P_0.Id;
			if (id != null)
			{
				return id.Length > 0;
			}
			return false;
		}

		internal InboxBatch a(O P_0)
		{
			return new InboxBatch(P_0.Id, P_0.From ?? string.Empty, P_0.ExpiresAt, (P_0.Files ?? new List<m>()).Select((m m) => new SharedFile(ShareClient.A(m.Url), m.Name ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC(), m.Size, m.Kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())).ToList());
		}

		internal SharedFile A(m P_0)
		{
			return new SharedFile(ShareClient.A(P_0.Url), P_0.Name ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC(), P_0.Size, P_0.Kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
		}

		internal bool A(KeyValuePair<string, L> P_0)
		{
			return P_0.Value.Used >= P_0.Value.Limit;
		}

		internal string a(KeyValuePair<string, L> P_0)
		{
			return P_0.Key;
		}

		internal IncenseRoomRow A(d P_0)
		{
			string code = P_0.Code;
			string name = P_0.Name;
			bool admin = P_0.Admin;
			int people = P_0.People;
			int burning = P_0.Burning;
			long? mineLitAt = P_0.MineLitAt;
			DateTimeOffset? mineLitAt2;
			if (mineLitAt.HasValue)
			{
				long valueOrDefault = mineLitAt.GetValueOrDefault();
				mineLitAt2 = DateTimeOffset.FromUnixTimeMilliseconds(valueOrDefault);
			}
			else
			{
				mineLitAt2 = null;
			}
			return new IncenseRoomRow(code, name, admin, people, burning, mineLitAt2);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string A;

		internal void A(HttpRequestMessage P_0)
		{
			P_0.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mn(), Uri.EscapeDataString(this.A));
		}

		internal void a(HttpRequestMessage P_0)
		{
			P_0.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mn(), Uri.EscapeDataString(this.A));
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public string A;

		internal void A(HttpRequestMessage P_0)
		{
			ByteArrayContent byteArrayContent = new ByteArrayContent(Array.Empty<byte>());
			byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(this.A);
			P_0.Content = byteArrayContent;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public long A;

		public int A;

		public IProgress<double> A;

		internal void A(long P_0)
		{
			int num = (int)((this.A == 0L) ? 100 : (P_0 * 100 / this.A));
			if (num != this.A)
			{
				this.A = num;
				this.A?.Report((double)num / 100.0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class r<A> where A : class
	{
		public Action<long> A;
	}

	[CompilerGenerated]
	private sealed class S<A> where A : class
	{
		public long A;

		public r<A> A;

		internal void A(long P_0)
		{
			this.A.A(this.A + P_0);
		}
	}

	[CompilerGenerated]
	private HttpClient m_A = http;

	[CompilerGenerated]
	private Uri m_A = shareOrigin;

	[CompilerGenerated]
	private string m_A = firebaseApiKey;

	[CompilerGenerated]
	private LocalFiles m_A = files;

	[CompilerGenerated]
	private TimeProvider m_A = time;

	public const string FileName = "share-auth.bin";

	private const string m_a = "share-auth-v1";

	private static readonly TimeSpan m_A = TimeSpan.FromMinutes(5L);

	private static readonly TimeSpan m_a = TimeSpan.FromSeconds(60L);

	private static readonly TimeSpan m_B = TimeSpan.FromMinutes(30L);

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1, 1);

	private string? m_B;

	private DateTimeOffset m_A;

	public const int MaxBytes = 5242880;

	public const int PremiumMaxBytes = 10485760;

	public const long MaxFileBytes = 100000000L;

	public const long FreeMaxFileBytes = 500000000L;

	public const long PremiumMaxFileBytes = 2000000000L;

	public const long MaxVideoBytes = 500000000L;

	public const string DailyLimit = "share.daily_limit";

	public const int MaxTextChars = 10000;

	private const int m_A = 3;

	public async Task<Uri> UploadAsync(byte[] image, string contentType, CancellationToken cancellationToken, IProgress<double>? progress = null)
	{
		string parameter = await A(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, new Uri(this.shareOrigin, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mp()));
		object obj;
		if (progress != null)
		{
			obj = new j(new MemoryStream(image, writable: false), image.Length, A(image.Length, progress));
			((HttpContent)obj).Headers.ContentType = new MediaTypeHeaderValue(contentType);
		}
		else
		{
			obj = new ByteArrayContent(image);
			((HttpContent)obj).Headers.ContentType = new MediaTypeHeaderValue(contentType);
		}
		httpRequestMessage.Content = (HttpContent?)obj;
		using HttpRequestMessage httpRequestMessage2 = httpRequestMessage;
		httpRequestMessage2.Headers.Authorization = new AuthenticationHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MO(), parameter);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
		{
			this.m_B = null;
		}
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new ShareException((await A(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mc()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mD() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mQ(), httpResponseMessage.StatusCode);
		}
		return A((await b<i>(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).Url);
	}

	public async Task<SentFile> SendFileAsync(string path, IProgress<double>? progress, CancellationToken cancellationToken)
	{
		SentFile result;
		await using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true))
		{
			string A = Path.GetFileName(path);
			Action<long> action = ShareClient.A(fileStream.Length, progress);
			J j = ((fileStream.Length <= 100000000) ? (await this.A<J>(fileStream, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mH(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mA(), delegate(HttpRequestMessage P_0)
			{
				P_0.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mn(), Uri.EscapeDataString(A));
			}, action, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : (await this.A<J>(fileStream, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mg(), delegate(HttpRequestMessage P_0)
			{
				P_0.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mn(), Uri.EscapeDataString(A));
			}, action, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
			J j2 = j;
			string code = j2.Code;
			if (code == null || code.Length != 6)
			{
				goto IL_01fa;
			}
			DateTimeOffset? expiresAt = j2.ExpiresAt;
			if (!expiresAt.HasValue)
			{
				goto IL_01fa;
			}
			result = new SentFile(ExpiresAt: expiresAt.GetValueOrDefault(), Code: code, Url: ShareClient.A(j2.Url), Name: j2.Name ?? A);
			goto end_IL_005a;
			IL_01fa:
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
			end_IL_005a:;
		}
		return result;
	}

	public async Task<SentFile> SendTextAsync(string text, CancellationToken cancellationToken)
	{
		ByteArrayContent byteArrayContent = new ByteArrayContent(Encoding.UTF8.GetBytes(text));
		byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EX())
		{
			CharSet = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mj()
		};
		ByteArrayContent content = byteArrayContent;
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mH(), content, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mK(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH());
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		J j = await A<J>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mI(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string code = j.Code;
		if (code != null && code.Length == 6)
		{
			DateTimeOffset? expiresAt = j.ExpiresAt;
			if (expiresAt.HasValue)
			{
				DateTimeOffset valueOrDefault = expiresAt.GetValueOrDefault();
				return new SentFile(code, A(j.Url), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), valueOrDefault, text);
			}
		}
		throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
	}

	public async Task<string> ReadTextAsync(Uri url, CancellationToken cancellationToken)
	{
		using MemoryStream memoryStream = new MemoryStream();
		await DownloadAsync(url, memoryStream, cancellationToken, delegate(long P_0)
		{
			if (P_0 > 40000)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MN());
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}

	public async Task<Uri> UploadVideoAsync(string path, IProgress<double>? progress, CancellationToken cancellationToken)
	{
		string A = VideoContentType(path) ?? throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mr(), HttpStatusCode.UnsupportedMediaType);
		Uri result;
		await using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true))
		{
			Action<long> action = ShareClient.A(fileStream.Length, progress);
			i i = ((fileStream.Length <= 100000000) ? (await this.A<i>(fileStream, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ms(), A, delegate
			{
			}, action, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : (await this.A<i>(fileStream, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mS(), delegate(HttpRequestMessage P_0)
			{
				ByteArrayContent byteArrayContent = new ByteArrayContent(Array.Empty<byte>());
				byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(A);
				P_0.Content = byteArrayContent;
			}, action, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
			i i2 = i;
			result = ShareClient.A(i2.Url);
		}
		return result;
	}

	public static string? VideoContentType(string path)
	{
		string text = Path.GetExtension(path).ToLowerInvariant();
		if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Du()))
		{
			if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DV()))
			{
				if (!(text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dv()))
				{
					if (text == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DW())
					{
						return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DY();
					}
					return null;
				}
				return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dx();
			}
			return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DX();
		}
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dw();
	}

	private static Action<long> A(long P_0, IProgress<double>? progress)
	{
		int A = -1;
		return delegate(long num2)
		{
			int num = (int)((P_0 == 0L) ? 100 : (num2 * 100 / P_0));
			if (num != A)
			{
				A = num;
				progress?.Report((double)num / 100.0);
			}
		};
	}

	private async Task<A> A<A>(FileStream P_0, string P_1, string P_2, Action<HttpRequestMessage> P_3, Action<long> P_4, CancellationToken P_5) where A : class
	{
		j j = new j(P_0, P_0.Length, P_4);
		j.Headers.ContentType = new MediaTypeHeaderValue(P_2);
		j content = j;
		using HttpRequestMessage httpRequestMessage = await this.A(HttpMethod.Post, P_1, (HttpContent?)content, P_5).ConfigureAwait(continueOnCapturedContext: false);
		P_3(httpRequestMessage);
		using HttpResponseMessage httpResponseMessage = await this.A(httpRequestMessage, P_5, (TimeSpan?)ShareClient.m_B).ConfigureAwait(continueOnCapturedContext: false);
		return await A<A>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mI(), P_5).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<A> A<A>(FileStream P_0, string P_1, Action<HttpRequestMessage> P_2, Action<long> P_3, CancellationToken P_4) where A : class
	{
		K k;
		using (HttpRequestMessage httpRequestMessage = await this.A(HttpMethod.Post, P_1, null, P_4).ConfigureAwait(continueOnCapturedContext: false))
		{
			P_2(httpRequestMessage);
			httpRequestMessage.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mh(), P_0.Length.ToString(CultureInfo.InvariantCulture));
			using HttpResponseMessage httpResponseMessage = await this.A(httpRequestMessage, P_4).ConfigureAwait(continueOnCapturedContext: false);
			k = await this.A<K>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mI(), P_4).ConfigureAwait(continueOnCapturedContext: false);
		}
		string id = k.Id;
		if (id == null || id.Length <= 0 || k.PartSize <= 0)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
		}
		string text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mi() + Uri.EscapeDataString(id);
		try
		{
			List<k> list = new List<k>();
			byte[] array = new byte[(int)Math.Min(k.PartSize, P_0.Length)];
			int num = 1;
			while (P_0.Position < P_0.Length)
			{
				long A = P_0.Position;
				int num2 = (int)Math.Min(k.PartSize, P_0.Length - A);
				await P_0.ReadExactlyAsync(array.AsMemory(0, num2), P_4).ConfigureAwait(continueOnCapturedContext: false);
				List<k> list2 = list;
				ShareClient shareClient = this;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HW());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				list2.Add(await shareClient.A(defaultInterpolatedStringHandler.ToStringAndClear(), array, num2, delegate(long num3)
				{
					P_3(A + num3);
				}, P_4).ConfigureAwait(continueOnCapturedContext: false));
				num++;
			}
			using HttpRequestMessage httpRequestMessage = await this.A(HttpMethod.Post, text + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mJ(), JsonContent.Create(new d<List<k>>(list)), P_4).ConfigureAwait(continueOnCapturedContext: false);
			using HttpResponseMessage httpResponseMessage = await this.A(httpRequestMessage, P_4).ConfigureAwait(continueOnCapturedContext: false);
			return await this.A<A>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mI(), P_4).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			try
			{
				using HttpRequestMessage httpRequestMessage = await this.A(HttpMethod.Delete, text, null, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				using (await this.A(httpRequestMessage, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false))
				{
				}
			}
			catch (ShareException)
			{
			}
			throw;
		}
	}

	private async Task<k> A(string P_0, byte[] P_1, int P_2, Action<long> P_3, CancellationToken P_4)
	{
		int num = 1;
		HttpStatusCode? statusCode = default(HttpStatusCode?);
		while (true)
		{
			try
			{
				j content = new j(new MemoryStream(P_1, 0, P_2, writable: false), P_2, P_3);
				using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Put, P_0, content, P_4).ConfigureAwait(continueOnCapturedContext: false);
				using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, P_4, ShareClient.m_B).ConfigureAwait(continueOnCapturedContext: false);
				k k = await A<k>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mI(), P_4).ConfigureAwait(continueOnCapturedContext: false);
				string eTag = k.ETag;
				if (eTag == null || eTag.Length <= 0)
				{
					throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
				}
				return k;
			}
			catch (ShareException ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				statusCode = ex.StatusCode;
				return ((!statusCode.HasValue || statusCode.GetValueOrDefault() >= HttpStatusCode.InternalServerError) ? true : false) && num < 3 && !P_4.IsCancellationRequested;
			}).Invoke())
			{
			}
			num++;
		}
	}

	private async Task<HttpRequestMessage> A(HttpMethod P_0, string P_1, HttpContent? content, CancellationToken P_3)
	{
		string parameter = await A(P_3).ConfigureAwait(continueOnCapturedContext: false);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(P_0, new Uri(this.shareOrigin, P_1));
		httpRequestMessage.Content = content;
		httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MO(), parameter);
		return httpRequestMessage;
	}

	private async Task<A> A<A>(HttpResponseMessage P_0, string P_1, CancellationToken P_2) where A : class
	{
		if (P_0.StatusCode == HttpStatusCode.Unauthorized)
		{
			this.m_B = null;
		}
		if (!P_0.IsSuccessStatusCode)
		{
			throw new ShareException((await ShareClient.A(P_0, P_2).ConfigureAwait(continueOnCapturedContext: false) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mc()) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mD() : P_1, P_0.StatusCode);
		}
		return await b<A>(P_0, P_2).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<string?> A(HttpResponseMessage P_0, CancellationToken P_1)
	{
		try
		{
			return (await P_0.Content.ReadFromJsonAsync<M>(P_1).ConfigureAwait(continueOnCapturedContext: false))?.Error;
		}
		catch (Exception ex) when (((ex is JsonException || ex is NotSupportedException || ex is HttpRequestException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public async Task<SharedFile?> FindFileAsync(string code, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, new Uri(this.shareOrigin, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MU() + Uri.EscapeDataString(code)));
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			return null;
		}
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mu(), httpResponseMessage.StatusCode);
		}
		m m = await b<m>(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return new SharedFile(A(m.Url), m.Name ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC(), m.Size, m.Kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), m.ExpiresAt);
	}

	public async Task<Inbox> OpenInboxAsync(string pcName, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MY(), JsonContent.Create(new E<string>(pcName)), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		N n = await A<N>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mt(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if ((object)n != null)
		{
			string id = n.Id;
			if (id != null && id.Length > 0)
			{
				DateTimeOffset? expiresAt = n.ExpiresAt;
				if (expiresAt.HasValue)
				{
					DateTimeOffset valueOrDefault = expiresAt.GetValueOrDefault();
					return new Inbox(id, A(n.Url), valueOrDefault);
				}
			}
		}
		throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
	}

	public async Task<InboxState?> GetInboxAsync(string id, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Get, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ms() + Uri.EscapeDataString(id), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			return null;
		}
		n n = await A<n>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mt(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<InboxBatch> batches = (from P_0 in (n.Batches ?? new List<O>()).Where(delegate(O P_0)
			{
				string id2 = P_0.Id;
				return id2 != null && id2.Length > 0;
			})
			select new InboxBatch(P_0.Id, P_0.From ?? string.Empty, P_0.ExpiresAt, (P_0.Files ?? new List<m>()).Select((m m) => new SharedFile(A(m.Url), m.Name ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bC(), m.Size, m.Kind == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH())).ToList())).ToList();
		return new InboxState(n.ExpiresAt, n.Pending, batches, n.PendingFrom ?? string.Empty);
	}

	public async Task DropInboxBatchAsync(string inboxId, string batchId, bool declined, CancellationToken cancellationToken)
	{
		string text = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ms() + Uri.EscapeDataString(inboxId) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.HW() + Uri.EscapeDataString(batchId) + (declined ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MT() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY());
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Delete, text, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await A<M>(httpResponseMessage, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mt(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task DownloadAsync(Uri url, Stream destination, CancellationToken cancellationToken, Action<long>? received = null)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(ShareClient.m_B);
		try
		{
			using HttpResponseMessage httpResponseMessage = await this.http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (!httpResponseMessage.IsSuccessStatusCode)
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MR(), httpResponseMessage.StatusCode);
			}
			if (received == null)
			{
				await httpResponseMessage.Content.CopyToAsync(destination, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			await using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			byte[] array = new byte[81920];
			long num = 0L;
			while (true)
			{
				int num3;
				int num2 = (num3 = await stream.ReadAsync(array, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false));
				if (num3 <= 0)
				{
					break;
				}
				await destination.WriteAsync(array.AsMemory(0, num2), cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				long obj;
				num = (obj = num + num2);
				received(obj);
			}
		}
		catch (HttpRequestException ex)
		{
			string message = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mr();
			Exception innerException = ex;
			throw new ShareException(message, null, innerException);
		}
		catch (OperationCanceledException innerException2) when (!cancellationToken.IsCancellationRequested)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MS(), null, innerException2);
		}
	}

	public string? SignedInEmail()
	{
		return A()?.Email;
	}

	public async Task<string> SignInWithGoogleAsync(string googleIdToken, CancellationToken cancellationToken)
	{
		await this.m_A.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string text = null;
		string result;
		try
		{
			A a = A();
			string text2 = (((object)a == null || a.Email != null) ? null : (await A(false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
			string text3 = text2;
			b b = await A(googleIdToken, text3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)b == null && text3 != null)
			{
				b = await A(googleIdToken, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			if ((object)b == null || string.IsNullOrEmpty(b.IdToken) || string.IsNullOrEmpty(b.RefreshToken))
			{
				throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mk());
			}
			string text4 = (string.IsNullOrEmpty(b.Email) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mL() : b.Email);
			A(new A(b.RefreshToken, text4));
			this.m_B = b.IdToken;
			this.m_A = this.time.GetUtcNow() + ShareClient.a(b.ExpiresIn);
			text = b.FullName ?? b.DisplayName;
			result = text4;
		}
		finally
		{
			this.m_A.Release();
			if (text != null && text.Length > 0)
			{
				try
				{
					await A<M>(HttpMethod.Put, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dz(), new E<string>(text), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
				{
				}
			}
		}
		return result;
	}

	public async Task SignOutAsync()
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			this.files.Delete(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dD());
			this.m_B = null;
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public async Task<AccountStatus> GetAccountAsync(string? deviceId, CancellationToken cancellationToken)
	{
		string parameter = await A(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string relativeUri = ((deviceId == null) ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mv() : (_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MV() + Uri.EscapeDataString(deviceId)));
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, new Uri(this.shareOrigin, relativeUri));
		httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MO(), parameter);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
		{
			this.m_B = null;
		}
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MW(), httpResponseMessage.StatusCode);
		}
		C c = await b<C>(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return new AccountStatus(c.Email, c.SignedIn, c.Premium, c.PeriodEnd, c.DeviceToken, c.DeviceTokenExpiresAt, c.Name, c.Avatar, c.FriendCode, c.ShowInvite ?? true, c.Uid);
	}

	public async Task<ToolUses> GetToolUsesAsync(CancellationToken cancellationToken)
	{
		l l = await A<l>(HttpMethod.Get, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mw(), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return new ToolUses(l.Premium, l.ResetsAt, (IReadOnlyCollection<string>)(object)(from P_0 in l.Tools ?? new Dictionary<string, L>()
			where P_0.Value.Used >= P_0.Value.Limit
			select P_0.Key).ToArray());
	}

	public Task UseToolAsync(string tool, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dy() + Uri.EscapeDataString(tool) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DZ(), null, cancellationToken);
	}

	public Task<string> GetTokenAsync(CancellationToken cancellationToken)
	{
		return A(cancellationToken);
	}

	public void ForgetToken()
	{
		this.m_B = null;
	}

	public Task SetAvatarAsync(string? avatar, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Put, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dz(), new Dictionary<string, object> { [_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ch()] = avatar }, cancellationToken);
	}

	public Task SetShowInviteAsync(bool show, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Put, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dz(), new e<bool>(show), cancellationToken);
	}

	public async Task<string> RotateFriendCodeAsync(CancellationToken cancellationToken)
	{
		return (await A<c>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mf(), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).Code ?? throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
	}

	public async Task<FriendInvite> CreateInviteAsync(string? pet, string? face, CancellationToken cancellationToken)
	{
		h h = await A<h>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MP(), new F<f<string, string>>((pet == null || face == null) ? null : new f<string, string>(pet, face)), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if ((object)h != null)
		{
			string code = h.Code;
			if (code != null)
			{
				DateTimeOffset? expiresAt = h.ExpiresAt;
				if (expiresAt.HasValue)
				{
					DateTimeOffset valueOrDefault = expiresAt.GetValueOrDefault();
					return new FriendInvite(code, A(h.Url), valueOrDefault);
				}
			}
		}
		throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
	}

	public async Task PostPhotoAsync(byte[] photo, IProgress<double>? progress, CancellationToken cancellationToken, byte[]? thumb = null, bool hold = false)
	{
		j j = new j(new MemoryStream(photo, writable: false), photo.Length, A(photo.Length, progress));
		j.Headers.ContentType = new MediaTypeHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mA());
		using j content = j;
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Post, hold ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mB() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ma(), content, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		A(httpRequestMessage, thumb);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken, ShareClient.m_B).ConfigureAwait(continueOnCapturedContext: false);
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> UploadAvatarAsync(byte[] picture, CancellationToken cancellationToken)
	{
		ByteArrayContent byteArrayContent = new ByteArrayContent(picture);
		byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mA());
		using ByteArrayContent content = byteArrayContent;
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mq(), content, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string avatar = (await b<D>(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).Avatar;
		if (avatar == null || !avatar.StartsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mR(), StringComparison.Ordinal) || !(LanFileService.A(avatar) == avatar))
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
		}
		return avatar;
	}

	public async Task<PairCode> CreatePairCodeAsync(string pcName, CancellationToken cancellationToken)
	{
		g g = await A<g>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MQ(), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if ((object)g != null)
		{
			string u = g.U;
			if (u != null && u.Length > 0)
			{
				string s = g.S;
				if (s != null && s.Length > 0)
				{
					long? expiresAt = g.ExpiresAt;
					if (expiresAt.HasValue)
					{
						long valueOrDefault = expiresAt.GetValueOrDefault();
						return new PairCode(PairCode.LinkFor(u, s, pcName), DateTimeOffset.FromUnixTimeMilliseconds(valueOrDefault));
					}
				}
			}
		}
		throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
	}

	public async Task<PhotoCode> CreatePhotoCodeAsync(CancellationToken cancellationToken)
	{
		H h = await A<H>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mq(), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		DateTimeOffset expiresAt = h.ExpiresAt ?? throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
		return new PhotoCode(A(h.Url), expiresAt);
	}

	public async Task<byte[]?> OpenPhotoAsync(string uid, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Get, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.My() + Uri.EscapeDataString(uid), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken, ShareClient.m_B).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			return null;
		}
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return await httpResponseMessage.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<MediaThumb?> OpenThumbAsync(string uid, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Get, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MZ() + Uri.EscapeDataString(uid), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			return null;
		}
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<string> values;
		int result;
		return new MediaThumb(Seconds: (httpResponseMessage.Headers.TryGetValues(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mz(), out values) && int.TryParse(values.FirstOrDefault(), out result)) ? new int?(result) : ((int?)null), Image: await httpResponseMessage.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	private static void A(HttpRequestMessage P_0, byte[]? thumb)
	{
		if (thumb != null)
		{
			P_0.Headers.Add(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dA(), Convert.ToBase64String(thumb));
		}
	}

	public async Task PostVideoAsync(Stream video, long length, IProgress<double>? progress, CancellationToken cancellationToken, byte[]? thumb = null, bool hold = false)
	{
		j j = new j(video, length, A(length, progress));
		j.Headers.ContentType = new MediaTypeHeaderValue(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mA());
		using j content = j;
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Post, hold ? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mC() : _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mb(), content, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		A(httpRequestMessage, thumb);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken, ShareClient.m_B).ConfigureAwait(continueOnCapturedContext: false);
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> UndoHeldStoryAsync(CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Delete, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mP(), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.Conflict)
		{
			return false;
		}
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	public async Task<bool> SaveVideoAsync(string uid, Stream destination, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = await A(HttpMethod.Get, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mG() + Uri.EscapeDataString(uid), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, cancellationToken, ShareClient.m_B).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			return false;
		}
		await a(httpResponseMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await httpResponseMessage.Content.CopyToAsync(destination, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	public async Task<FriendInfo> RedeemFriendCodeAsync(string code, CancellationToken cancellationToken)
	{
		JsonElement? friend = (await A<I>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.md(), new G<string>(code), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).Friend;
		if (friend.HasValue)
		{
			JsonElement valueOrDefault = friend.GetValueOrDefault();
			FriendInfo friendInfo = FriendsClient.B(valueOrDefault);
			if ((object)friendInfo != null)
			{
				string uid = friendInfo.Uid;
				if (uid != null && uid.Length > 0)
				{
					return friendInfo;
				}
			}
		}
		throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
	}

	public Task RemoveFriendAsync(string uid, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Delete, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.da() + Uri.EscapeDataString(uid), null, cancellationToken);
	}

	public async Task<IncenseRoomList> ListIncenseRoomsAsync(CancellationToken cancellationToken)
	{
		E e = await A<E>(HttpMethod.Get, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mo(), null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return new IncenseRoomList((e.Rooms ?? Array.Empty<d>()).Select(delegate(d P_0)
		{
			string code = P_0.Code;
			string name = P_0.Name;
			bool admin = P_0.Admin;
			int people = P_0.People;
			int burning = P_0.Burning;
			long? mineLitAt = P_0.MineLitAt;
			DateTimeOffset? mineLitAt2;
			if (mineLitAt.HasValue)
			{
				long valueOrDefault = mineLitAt.GetValueOrDefault();
				mineLitAt2 = DateTimeOffset.FromUnixTimeMilliseconds(valueOrDefault);
			}
			else
			{
				mineLitAt2 = null;
			}
			return new IncenseRoomRow(code, name, admin, people, burning, mineLitAt2);
		}).ToList(), DateTimeOffset.FromUnixTimeMilliseconds(e.Now), TimeSpan.FromMilliseconds(e.BurnMs));
	}

	public async Task<(string Code, string Name)> CreateIncenseRoomAsync(string name, CancellationToken cancellationToken)
	{
		e e = await A<e>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mo(), new E<string>(name), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return (Code: e.Code, Name: e.Name);
	}

	public async Task<(string Code, string Name)> JoinIncenseRoomAsync(string code, CancellationToken cancellationToken)
	{
		e e = await A<e>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MX(), new G<string>(code), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return (Code: e.Code, Name: e.Name);
	}

	public async Task<(IncenseStick Stick, IncensePerson Person)> LightIncenseAsync(string code, string? wish, CancellationToken cancellationToken)
	{
		G obj = await A<G>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dB() + Uri.EscapeDataString(code) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mx(), new g<string>(wish), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		F stick = obj.Stick;
		f person = obj.Person;
		return (Stick: new IncenseStick(stick.Id, stick.Uid, DateTimeOffset.FromUnixTimeMilliseconds(stick.LitAt), stick.Wish), Person: new IncensePerson(person.Uid, person.Name, person.Avatar, person.Sticks, DateTimeOffset.FromUnixTimeMilliseconds(person.LastAt)));
	}

	public Task KickFromIncenseRoomAsync(string code, string uid, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Delete, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dB() + Uri.EscapeDataString(code) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.db() + Uri.EscapeDataString(uid), null, cancellationToken);
	}

	public Task LeaveIncenseRoomAsync(string code, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dB() + Uri.EscapeDataString(code) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dC(), null, cancellationToken);
	}

	public Task DeleteIncenseRoomAsync(string code, CancellationToken cancellationToken)
	{
		return A<M>(HttpMethod.Delete, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dB() + Uri.EscapeDataString(code), null, cancellationToken);
	}

	private async Task<A> A<A>(HttpMethod P_0, string P_1, object? body, CancellationToken P_3) where A : class
	{
		using HttpRequestMessage httpRequestMessage = await this.A(P_0, P_1, (HttpContent?)((body == null) ? null : JsonContent.Create(body)), P_3).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await this.A(httpRequestMessage, P_3, (TimeSpan?)null).ConfigureAwait(continueOnCapturedContext: false);
		await a(httpResponseMessage, P_3).ConfigureAwait(continueOnCapturedContext: false);
		return (httpResponseMessage.StatusCode != HttpStatusCode.NoContent) ? (await b<A>(httpResponseMessage, P_3).ConfigureAwait(continueOnCapturedContext: false)) : ((A)(object)new M(null));
	}

	private async Task a(HttpResponseMessage P_0, CancellationToken P_1)
	{
		if (P_0.StatusCode == HttpStatusCode.Unauthorized)
		{
			this.m_B = null;
		}
		if (!P_0.IsSuccessStatusCode)
		{
			M m = await B(P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
			throw new FriendsException(m?.Error ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mo(), m?.Who, P_0.StatusCode);
		}
	}

	private static async Task<M?> B(HttpResponseMessage P_0, CancellationToken P_1)
	{
		try
		{
			return await P_0.Content.ReadFromJsonAsync<M>(P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is JsonException || ex is NotSupportedException || ex is HttpRequestException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static Uri A(string? value)
	{
		if (!Uri.TryCreate(value, UriKind.Absolute, out Uri result) || !(result.Scheme == Uri.UriSchemeHttps))
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dc());
		}
		return result;
	}

	private async Task<string> A(CancellationToken P_0)
	{
		await this.m_A.WaitAsync(P_0).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await A(true, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			this.m_A.Release();
		}
	}

	private async Task<string?> A(bool P_0, CancellationToken P_1)
	{
		if (this.m_B != null && this.time.GetUtcNow() < this.m_A - ShareClient.m_A)
		{
			return this.m_B;
		}
		A a = A();
		a a2 = (((object)a != null) ? (await A(a.RefreshToken, P_1).ConfigureAwait(continueOnCapturedContext: false)) : null);
		a a3 = a2;
		if ((object)a3 == null)
		{
			if (!P_0)
			{
				return null;
			}
			a3 = await this.a(P_1).ConfigureAwait(continueOnCapturedContext: false);
			a = null;
		}
		if (string.IsNullOrEmpty(a3.IdToken) || string.IsNullOrEmpty(a3.RefreshToken))
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
		}
		A(new A(a3.RefreshToken, a?.Email));
		this.m_B = a3.IdToken;
		this.m_A = this.time.GetUtcNow() + a3.ExpiresIn;
		return this.m_B;
	}

	private async Task<b?> A(string P_0, string? linkTo, CancellationToken P_2)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ml() + Uri.EscapeDataString(this.firebaseApiKey))
		{
			Content = JsonContent.Create(new B(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mM() + Uri.EscapeDataString(P_0) + _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mm(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mN(), ReturnSecureToken: true, linkTo))
		};
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, P_2).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.BadRequest)
		{
			return null;
		}
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mk(), httpResponseMessage.StatusCode);
		}
		return await b<b>(httpResponseMessage, P_2).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<a> a(CancellationToken P_0)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mn() + Uri.EscapeDataString(this.firebaseApiKey))
		{
			Content = JsonContent.Create(new H<bool>(returnSecureToken: true))
		};
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, P_0).ConfigureAwait(continueOnCapturedContext: false);
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mO(), httpResponseMessage.StatusCode);
		}
		o o = await b<o>(httpResponseMessage, P_0).ConfigureAwait(continueOnCapturedContext: false);
		return new a(o.IdToken, o.RefreshToken, a(o.ExpiresIn));
	}

	private async Task<a?> A(string P_0, CancellationToken P_1)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mE() + Uri.EscapeDataString(this.firebaseApiKey))
		{
			Content = new FormUrlEncodedContent(new h<KeyValuePair<string, string>>(new KeyValuePair<string, string>[2]
			{
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Lc(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.me()),
				new KeyValuePair<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.me(), P_0)
			}))
		};
		using HttpResponseMessage httpResponseMessage = await A(httpRequestMessage, P_1).ConfigureAwait(continueOnCapturedContext: false);
		if (httpResponseMessage.StatusCode == HttpStatusCode.BadRequest)
		{
			return null;
		}
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mF(), httpResponseMessage.StatusCode);
		}
		P p = await b<P>(httpResponseMessage, P_1).ConfigureAwait(continueOnCapturedContext: false);
		return new a(p.IdToken, p.RefreshToken, a(p.ExpiresIn));
	}

	private async Task<HttpResponseMessage> A(HttpRequestMessage P_0, CancellationToken P_1, TimeSpan? P_2 = null)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
		cancellationTokenSource.CancelAfter(P_2 ?? ShareClient.m_a);
		try
		{
			return await this.http.SendAsync(P_0, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (HttpRequestException ex)
		{
			string message = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mr();
			Exception innerException = ex;
			throw new ShareException(message, null, innerException);
		}
		catch (OperationCanceledException innerException2) when (!P_1.IsCancellationRequested)
		{
			throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.MS(), null, innerException2);
		}
	}

	private static async Task<A> b<A>(HttpResponseMessage P_0, CancellationToken P_1) where A : class
	{
		try
		{
			return (await P_0.Content.ReadFromJsonAsync<A>(P_1).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new ShareException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp());
		}
		catch (JsonException ex)
		{
			string message = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Mp();
			Exception innerException = ex;
			throw new ShareException(message, null, innerException);
		}
	}

	private static TimeSpan a(string? P_0)
	{
		int result;
		return TimeSpan.FromSeconds((int.TryParse(P_0, out result) && result > 0) ? result : 3600);
	}

	private A? A()
	{
		byte[] array = this.files.ReadAllBytesOrNull(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dD());
		if (array == null)
		{
			return null;
		}
		try
		{
			string text = Encoding.UTF8.GetString(DpapiProtector.Unprotect(array, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dd()));
			return text.StartsWith('{') ? JsonSerializer.Deserialize<A>(text) : new A(text, null);
		}
		catch (Exception ex) when (((ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private void A(A P_0)
	{
		this.files.WriteAllBytesAtomic(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dD(), DpapiProtector.Protect(JsonSerializer.SerializeToUtf8Bytes(P_0), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dd()));
	}
}

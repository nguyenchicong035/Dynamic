using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Core.Share;

namespace C;

internal sealed class S(bool SignedIn = false, bool Connected = false, string? Code = null, bool ShowInvite = true, bool ShowActive = true, bool Premium = false, IReadOnlyList<FriendInfo>? Friends = null, IReadOnlySet<string>? Active = null, IReadOnlySet<string>? Muted = null, string? MyUid = null, string? MyName = null, string? MyAvatar = null, string? MyStatus = null, IReadOnlyList<string>? Unseen = null, bool MyPhoto = false, DateTimeOffset? MyStatusAt = null, bool MyVideo = false, IReadOnlyList<StoryOpened>? MyOpeners = null, IReadOnlyList<StoryComment>? MyComments = null, bool Phone = false, string? PhoneName = null, DateTimeOffset? PairedAt = null) : IEquatable<S>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<StoryOpened, string> A;

		public static Func<FriendInfo, string> A;

		public static Func<StoryOpened, FriendInfo, (FriendInfo f, DateTimeOffset At)> A;

		internal string A(StoryOpened P_0)
		{
			return P_0.Uid;
		}

		internal string A(FriendInfo P_0)
		{
			return P_0.Uid;
		}

		internal (FriendInfo f, DateTimeOffset At) A(StoryOpened P_0, FriendInfo P_1)
		{
			return (f: P_1, At: P_0.At);
		}
	}

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly bool m_a;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly bool B;

	[CompilerGenerated]
	private readonly bool b;

	[CompilerGenerated]
	private readonly bool C;

	[CompilerGenerated]
	private readonly IReadOnlyList<FriendInfo>? m_A;

	[CompilerGenerated]
	private readonly IReadOnlySet<string>? m_A;

	[CompilerGenerated]
	private readonly IReadOnlySet<string>? m_a;

	[CompilerGenerated]
	private readonly string? m_a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? m_A;

	[CompilerGenerated]
	private readonly bool c;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private readonly bool D;

	[CompilerGenerated]
	private readonly IReadOnlyList<StoryOpened>? m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<StoryComment>? m_A;

	[CompilerGenerated]
	private readonly bool d;

	[CompilerGenerated]
	private readonly string? c;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_a;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(S);
		}
	}

	public bool SignedIn
	{
		[CompilerGenerated]
		get
		{
			return this.SignedIn;
		}
		[CompilerGenerated]
		init
		{
			this.SignedIn = flag;
		}
	}

	public bool Connected
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = flag;
		}
	}

	public string? Code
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

	public bool ShowInvite
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
		[CompilerGenerated]
		init
		{
			this.B = flag;
		}
	}

	public bool ShowActive
	{
		[CompilerGenerated]
		get
		{
			return this.b;
		}
		[CompilerGenerated]
		init
		{
			this.b = flag;
		}
	}

	public bool Premium
	{
		[CompilerGenerated]
		get
		{
			return this.C;
		}
		[CompilerGenerated]
		init
		{
			this.C = flag;
		}
	}

	public IReadOnlyList<FriendInfo>? Friends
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

	public IReadOnlySet<string>? Active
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

	public IReadOnlySet<string>? Muted
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = value;
		}
	}

	public string? MyUid
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = text;
		}
	}

	public string? MyName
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

	public string? MyAvatar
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

	public string? MyStatus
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

	public IReadOnlyList<string>? Unseen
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

	public bool MyPhoto
	{
		[CompilerGenerated]
		get
		{
			return this.c;
		}
		[CompilerGenerated]
		init
		{
			this.c = flag;
		}
	}

	public DateTimeOffset? MyStatusAt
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

	public bool MyVideo
	{
		[CompilerGenerated]
		get
		{
			return D;
		}
		[CompilerGenerated]
		init
		{
			D = flag;
		}
	}

	public IReadOnlyList<StoryOpened>? MyOpeners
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

	public IReadOnlyList<StoryComment>? MyComments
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

	public bool Phone
	{
		[CompilerGenerated]
		get
		{
			return d;
		}
		[CompilerGenerated]
		init
		{
			d = flag;
		}
	}

	public string? PhoneName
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

	public DateTimeOffset? PairedAt
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		init
		{
			this.m_a = dateTimeOffset;
		}
	}

	public IReadOnlyList<FriendInfo> List => Friends ?? Array.Empty<FriendInfo>();

	public IReadOnlyList<(FriendInfo Friend, DateTimeOffset At)> Openers => (MyOpeners ?? Array.Empty<StoryOpened>()).Join(List, (StoryOpened P_0) => P_0.Uid, (FriendInfo P_0) => P_0.Uid, (StoryOpened P_0, FriendInfo P_1) => (f: P_1, At: P_0.At)).ToList();

	public IReadOnlyList<StoryComment> Comments => MyComments ?? Array.Empty<StoryComment>();

	public IEnumerable<FriendInfo> ByNewestStatus => from P_0 in List
		orderby (!a(P_0.Uid)) ? P_0.StatusAt : ((DateTimeOffset?)null) descending, A(P_0.Uid) descending
		select P_0;

	public S(bool SignedIn = false, bool Connected = false, string? Code = null, bool ShowInvite = true, bool ShowActive = true, bool Premium = false, IReadOnlyList<FriendInfo>? Friends = null, IReadOnlySet<string>? Active = null, IReadOnlySet<string>? Muted = null, string? MyUid = null, string? MyName = null, string? MyAvatar = null, string? MyStatus = null, IReadOnlyList<string>? Unseen = null, bool MyPhoto = false, DateTimeOffset? MyStatusAt = null, bool MyVideo = false, IReadOnlyList<StoryOpened>? MyOpeners = null, IReadOnlyList<StoryComment>? MyComments = null, bool Phone = false, string? PhoneName = null, DateTimeOffset? PairedAt = null)
	{
		this.m_A = SignedIn;
		this.m_a = Connected;
		this.m_A = Code;
		this.B = ShowInvite;
		this.b = ShowActive;
		this.C = Premium;
		this.m_A = Friends;
		this.m_A = Active;
		this.m_a = Muted;
		this.m_a = MyUid;
		B = MyName;
		b = MyAvatar;
		C = MyStatus;
		this.m_A = Unseen;
		this.c = MyPhoto;
		this.m_A = MyStatusAt;
		D = MyVideo;
		this.m_A = MyOpeners;
		this.m_A = MyComments;
		d = Phone;
		c = PhoneName;
		this.m_a = PairedAt;
		base._002Ector();
	}

	public bool A(S P_0)
	{
		if (MyOpeners != P_0.MyOpeners || MyComments != P_0.MyComments)
		{
			S obj = A();
			obj.MyOpeners = P_0.MyOpeners;
			obj.MyComments = P_0.MyComments;
			obj.Unseen = P_0.Unseen;
			return obj == P_0;
		}
		return false;
	}

	public bool A(string P_0)
	{
		if (ShowActive)
		{
			return Active?.Contains(P_0) ?? false;
		}
		return false;
	}

	public bool a(string P_0)
	{
		return Muted?.Contains(P_0) ?? false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOa());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOB());
		P_0.Append(SignedIn.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeQ());
		P_0.Append(Connected.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOb());
		P_0.Append((object?)Code);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOC());
		P_0.Append(ShowInvite.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOc());
		P_0.Append(ShowActive.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cH());
		P_0.Append(Premium.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOD());
		P_0.Append(Friends);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ER());
		P_0.Append(Active);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOd());
		P_0.Append(Muted);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOE());
		P_0.Append((object?)MyUid);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOe());
		P_0.Append((object?)MyName);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOF());
		P_0.Append((object?)MyAvatar);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOf());
		P_0.Append((object?)MyStatus);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOG());
		P_0.Append(Unseen);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOg());
		P_0.Append(MyPhoto.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOH());
		P_0.Append(MyStatusAt.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOh());
		P_0.Append(MyVideo.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOI());
		P_0.Append(MyOpeners);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOi());
		P_0.Append(MyComments);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Er());
		P_0.Append(Phone.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOJ());
		P_0.Append((object?)PhoneName);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOj());
		P_0.Append(PairedAt.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOK());
		P_0.Append(List);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOk());
		P_0.Append(Openers);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOL());
		P_0.Append(Comments);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOl());
		P_0.Append(ByNewestStatus);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(S? P_0, S? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(S? P_0, S? P_1)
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
		return (((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.SignedIn)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.C)) * -1521134295 + EqualityComparer<IReadOnlyList<FriendInfo>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlySet<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlySet<string>>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.c)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<IReadOnlyList<StoryOpened>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<StoryComment>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as S);
	}

	[CompilerGenerated]
	public bool Equals(S? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.SignedIn, other.SignedIn) && EqualityComparer<bool>.Default.Equals(this.m_a, other.m_a) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.B, other.B) && EqualityComparer<bool>.Default.Equals(this.b, other.b) && EqualityComparer<bool>.Default.Equals(this.C, other.C) && EqualityComparer<IReadOnlyList<FriendInfo>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlySet<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlySet<string>>.Default.Equals(this.m_a, other.m_a) && EqualityComparer<string>.Default.Equals(this.m_a, other.m_a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.c, other.c) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(D, other.D) && EqualityComparer<IReadOnlyList<StoryOpened>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<StoryComment>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(d, other.d) && EqualityComparer<string>.Default.Equals(c, other.c))
			{
				return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_a, other.m_a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public S A()
	{
		return new S(this);
	}

	[CompilerGenerated]
	private S(S original)
	{
		this.m_A = original.m_A;
		this.m_a = original.m_a;
		this.m_A = original.m_A;
		this.B = original.B;
		this.b = original.b;
		this.C = original.C;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_a = original.m_a;
		this.m_a = original.m_a;
		B = original.B;
		b = original.b;
		C = original.C;
		this.m_A = original.m_A;
		this.c = original.c;
		this.m_A = original.m_A;
		D = original.D;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		d = original.d;
		c = original.c;
		this.m_a = original.m_a;
	}

	[CompilerGenerated]
	public void A(out bool P_0, out bool P_1, out string? P_2, out bool P_3, out bool P_4, out bool P_5, out IReadOnlyList<FriendInfo>? Friends, out IReadOnlySet<string>? Active, out IReadOnlySet<string>? Muted, out string? P_9, out string? P_10, out string? P_11, out string? P_12, out IReadOnlyList<string>? Unseen, out bool P_14, out DateTimeOffset? P_15, out bool P_16, out IReadOnlyList<StoryOpened>? MyOpeners, out IReadOnlyList<StoryComment>? MyComments, out bool P_19, out string? P_20, out DateTimeOffset? P_21)
	{
		P_0 = SignedIn;
		P_1 = Connected;
		P_2 = Code;
		P_3 = ShowInvite;
		P_4 = ShowActive;
		P_5 = Premium;
		Friends = this.Friends;
		Active = this.Active;
		Muted = this.Muted;
		P_9 = MyUid;
		P_10 = MyName;
		P_11 = MyAvatar;
		P_12 = MyStatus;
		Unseen = this.Unseen;
		P_14 = MyPhoto;
		P_15 = MyStatusAt;
		P_16 = MyVideo;
		MyOpeners = this.MyOpeners;
		MyComments = this.MyComments;
		P_19 = Phone;
		P_20 = PhoneName;
		P_21 = PairedAt;
	}

	[CompilerGenerated]
	private DateTimeOffset? A(FriendInfo P_0)
	{
		if (!a(P_0.Uid))
		{
			return P_0.StatusAt;
		}
		return null;
	}

	[CompilerGenerated]
	private bool a(FriendInfo P_0)
	{
		return A(P_0.Uid);
	}
}
internal interface s
{
	bool CommentedOnce { get; }

	Task A(byte[] P_0, byte[]? thumb, IProgress<double>? progress, bool P_3 = false);

	Task<PhotoCode> B();

	Task<byte[]?> B(string P_0);

	Task A(string P_0, byte[]? thumb, IProgress<double>? progress, bool P_3 = false);

	Task<bool> b();

	Task<MediaThumb?> b(string P_0);

	Task<bool> A(string P_0, string P_1);

	Task a();

	Task a(string P_0);

	Task A(string P_0, string P_1, string P_2);

	Task A(string P_0, long P_1);
}

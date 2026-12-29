using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record FriendsHello : FriendsMessage
{
	public IReadOnlyList<FriendInfo> Friends
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public IReadOnlyDictionary<string, IReadOnlyList<FriendSticker>> Pending
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public IReadOnlyList<FriendFileOffer> Files
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public bool ShowActive
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public string? Status
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public DateTimeOffset? StatusAt
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public bool Photo
	{
		[CompilerGenerated]
		get
		{
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
		}
	}

	public bool Video
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		init
		{
			B = value;
		}
	}

	public IReadOnlyList<NudgeReceived>? Nudges
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public IReadOnlyList<StoryOpened>? Openers
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public IReadOnlyList<StoryComment>? Comments
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		init
		{
			this.A = value;
		}
	}

	public bool Phone
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = value;
		}
	}

	public string? PhoneName
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		init
		{
			a = value;
		}
	}

	public IReadOnlyList<RemoteApproval>? Approvals
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
		[CompilerGenerated]
		init
		{
			A = value;
		}
	}

	[CompilerGenerated]
	private readonly IReadOnlyList<FriendInfo> A;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<string, IReadOnlyList<FriendSticker>> A;

	[CompilerGenerated]
	private readonly IReadOnlyList<FriendFileOffer> A;

	[CompilerGenerated]
	private readonly bool A;

	[CompilerGenerated]
	private readonly string? A;

	[CompilerGenerated]
	private readonly DateTimeOffset? A;

	[CompilerGenerated]
	private readonly bool a;

	[CompilerGenerated]
	private readonly bool B;

	[CompilerGenerated]
	private readonly IReadOnlyList<NudgeReceived>? A;

	[CompilerGenerated]
	private readonly IReadOnlyList<StoryOpened>? A;

	[CompilerGenerated]
	private readonly IReadOnlyList<StoryComment>? A;

	[CompilerGenerated]
	private readonly bool b;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly IReadOnlyList<RemoteApproval>? A;

	public FriendsHello(IReadOnlyList<FriendInfo> Friends, IReadOnlyDictionary<string, IReadOnlyList<FriendSticker>> Pending, IReadOnlyList<FriendFileOffer> Files, bool ShowActive, string? Status, DateTimeOffset? StatusAt, bool Photo = false, bool Video = false, IReadOnlyList<NudgeReceived>? Nudges = null, IReadOnlyList<StoryOpened>? Openers = null, IReadOnlyList<StoryComment>? Comments = null, bool Phone = false, string? PhoneName = null, IReadOnlyList<RemoteApproval>? Approvals = null)
	{
		this.A = Friends;
		this.A = Pending;
		this.A = Files;
		this.A = ShowActive;
		this.A = Status;
		this.A = StatusAt;
		this.a = Photo;
		B = Video;
		this.A = Nudges;
		this.A = Openers;
		this.A = Comments;
		b = Phone;
		a = PhoneName;
		A = Approvals;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KV());
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.aW());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		if (base.PrintMembers(builder))
		{
			builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.iH());
		}
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kv());
		builder.Append(Friends);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.DJ());
		builder.Append(Pending);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Dh());
		builder.Append(Files);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KW());
		builder.Append(ShowActive.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BO());
		builder.Append((object?)Status);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bo());
		builder.Append(StatusAt.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BP());
		builder.Append(Photo.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bp());
		builder.Append(Video.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kw());
		builder.Append(Nudges);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KX());
		builder.Append(Openers);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Kx());
		builder.Append(Comments);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.GU());
		builder.Append(Phone.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.KY());
		builder.Append((object?)PhoneName);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ky());
		builder.Append(Approvals);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<FriendInfo> Friends, out IReadOnlyDictionary<string, IReadOnlyList<FriendSticker>> Pending, out IReadOnlyList<FriendFileOffer> Files, out bool ShowActive, out string? Status, out DateTimeOffset? StatusAt, out bool Photo, out bool Video, out IReadOnlyList<NudgeReceived>? Nudges, out IReadOnlyList<StoryOpened>? Openers, out IReadOnlyList<StoryComment>? Comments, out bool Phone, out string? PhoneName, out IReadOnlyList<RemoteApproval>? Approvals)
	{
		Friends = this.Friends;
		Pending = this.Pending;
		Files = this.Files;
		ShowActive = this.ShowActive;
		Status = this.Status;
		StatusAt = this.StatusAt;
		Photo = this.Photo;
		Video = this.Video;
		Nudges = this.Nudges;
		Openers = this.Openers;
		Comments = this.Comments;
		Phone = this.Phone;
		PhoneName = this.PhoneName;
		Approvals = this.Approvals;
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed record StatusChanged : FriendsMessage
{
	public string Uid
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
			return this.a;
		}
		[CompilerGenerated]
		init
		{
			this.a = value;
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
			return A;
		}
		[CompilerGenerated]
		init
		{
			A = value;
		}
	}

	public bool Video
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

	[CompilerGenerated]
	private readonly string A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly DateTimeOffset? A;

	[CompilerGenerated]
	private readonly bool A;

	[CompilerGenerated]
	private readonly bool a;

	public StatusChanged(string Uid, string? Status, DateTimeOffset? StatusAt, bool Photo = false, bool Video = false)
	{
		this.A = Uid;
		this.a = Status;
		this.A = StatusAt;
		A = Photo;
		a = Video;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.kf());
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
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bm());
		builder.Append((object?)Uid);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BO());
		builder.Append((object?)Status);
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bo());
		builder.Append(StatusAt.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BP());
		builder.Append(Photo.ToString());
		builder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bp());
		builder.Append(Video.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string? Status, out DateTimeOffset? StatusAt, out bool Photo, out bool Video)
	{
		Uid = this.Uid;
		Status = this.Status;
		StatusAt = this.StatusAt;
		Photo = this.Photo;
		Video = this.Video;
	}
}

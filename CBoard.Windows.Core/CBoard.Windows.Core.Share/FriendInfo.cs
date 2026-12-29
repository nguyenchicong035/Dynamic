using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Share;

public sealed class FriendInfo(string Uid, string? Name, string? Avatar, string? Status, DateTimeOffset? StatusAt, bool Photo = false, bool Video = false, FriendGarden? Garden = null) : IEquatable<FriendInfo>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly DateTimeOffset? m_A;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly bool a;

	[CompilerGenerated]
	private readonly FriendGarden? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(FriendInfo);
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
			this.Uid = value;
		}
	}

	public string? Name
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
			B = value;
		}
	}

	public string? Status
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

	public DateTimeOffset? StatusAt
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

	public bool Photo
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

	public FriendGarden? Garden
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

	public bool HasStatus
	{
		get
		{
			string status = Status;
			if ((status != null && status.Length > 0) || Photo || Video)
			{
				return StatusAt.HasValue;
			}
			return false;
		}
	}

	public FriendInfo(string Uid, string? Name, string? Avatar, string? Status, DateTimeOffset? StatusAt, bool Photo = false, bool Video = false, FriendGarden? Garden = null)
	{
		this.m_A = Uid;
		this.a = Name;
		B = Avatar;
		b = Status;
		this.m_A = StatusAt;
		this.m_A = Photo;
		a = Video;
		this.m_A = Garden;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BM());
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
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BO());
		P_0.Append((object?)Status);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bo());
		P_0.Append(StatusAt.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BP());
		P_0.Append(Photo.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bp());
		P_0.Append(Video.ToString());
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BQ());
		P_0.Append(Garden);
		P_0.Append(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bq());
		P_0.Append(HasStatus.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FriendInfo? left, FriendInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FriendInfo? left, FriendInfo? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Uid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<FriendGarden>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FriendInfo);
	}

	[CompilerGenerated]
	public bool Equals(FriendInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Uid, other.Uid) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(a, other.a))
			{
				return EqualityComparer<FriendGarden>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private FriendInfo(FriendInfo original)
	{
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		b = original.b;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string? Name, out string? Avatar, out string? Status, out DateTimeOffset? StatusAt, out bool Photo, out bool Video, out FriendGarden? Garden)
	{
		Uid = this.Uid;
		Name = this.Name;
		Avatar = this.Avatar;
		Status = this.Status;
		StatusAt = this.StatusAt;
		Photo = this.Photo;
		Video = this.Video;
		Garden = this.Garden;
	}
}

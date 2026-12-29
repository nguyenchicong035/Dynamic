using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Clipboard;

namespace C;

internal sealed class X(string Id, string Name) : IEquatable<X>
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
			return typeof(X);
		}
	}

	public string Id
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

	public X(string Id, string Name)
	{
		this.m_A = Id;
		a = Name;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoZ());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
		P_0.Append((object?)Id);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
		P_0.Append((object?)Name);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(X? P_0, X? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(X? P_0, X? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as X);
	}

	[CompilerGenerated]
	public bool Equals(X? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id))
			{
				return EqualityComparer<string>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public X A()
	{
		return new X(this);
	}

	[CompilerGenerated]
	private X(X original)
	{
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void A(out string P_0, out string P_1)
	{
		P_0 = Id;
		P_1 = Name;
	}
}
internal sealed class x : IEquatable<x>
{
	[CompilerGenerated]
	private readonly long m_A;

	[CompilerGenerated]
	private readonly ClipboardKind m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly string? B;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? m_A;

	[CompilerGenerated]
	private readonly byte[]? m_A;

	[CompilerGenerated]
	private readonly ImageSource? m_A;

	[CompilerGenerated]
	private readonly int m_A;

	[CompilerGenerated]
	private readonly int a;

	[CompilerGenerated]
	private readonly bool m_A;

	[CompilerGenerated]
	private readonly string? b;

	[CompilerGenerated]
	private readonly IReadOnlyList<V>? m_A;

	[CompilerGenerated]
	private readonly string? C;

	[CompilerGenerated]
	private readonly Y? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(x);
		}
	}

	public required long Id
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

	public required ClipboardKind Kind
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = clipboardKind;
		}
	}

	public required string Hash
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

	public required DateTimeOffset CopiedAt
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

	public string? SourceApp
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
			B = text;
		}
	}

	public IReadOnlyList<string>? Files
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

	public byte[]? PngBytes
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = array;
		}
	}

	public ImageSource? Thumbnail
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = imageSource;
		}
	}

	public int PixelWidth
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

	public int PixelHeight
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

	public bool Pinned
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

	public string? FolderId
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

	public IReadOnlyList<V>? Images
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

	public string? BundleId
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

	public bool Saved => BundleId != null;

	public Y? Link
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = y2;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoz());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
		P_0.Append(Id.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aep());
		P_0.Append(Kind.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPA());
		P_0.Append((object?)Hash);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPa());
		P_0.Append(CopiedAt.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPB());
		P_0.Append((object?)SourceApp);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EO());
		P_0.Append((object?)Text);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dq());
		P_0.Append(Files);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPb());
		P_0.Append(PngBytes);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adS());
		P_0.Append(Thumbnail);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoU());
		P_0.Append(PixelWidth.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aou());
		P_0.Append(PixelHeight.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHy());
		P_0.Append(Pinned.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adj());
		P_0.Append((object?)FolderId);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aov());
		P_0.Append(Images);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPC());
		P_0.Append((object?)BundleId);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPc());
		P_0.Append(Saved.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cb());
		P_0.Append(Link);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(x? P_0, x? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(x? P_0, x? P_1)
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
		return (((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<ClipboardKind>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<ImageSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<IReadOnlyList<V>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<Y>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as x);
	}

	[CompilerGenerated]
	public bool Equals(x? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<ClipboardKind>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<ImageSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<IReadOnlyList<V>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(C, other.C))
			{
				return EqualityComparer<Y>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public x A()
	{
		return new x(this);
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private x(x original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.a = original.a;
		B = original.B;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		this.m_A = original.m_A;
		b = original.b;
		this.m_A = original.m_A;
		C = original.C;
		this.m_A = original.m_A;
	}

	public x()
	{
	}
}

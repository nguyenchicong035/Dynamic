using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Clipboard;

namespace C;

internal sealed class V(byte[] Png, ImageSource? Thumbnail, int PixelWidth, int PixelHeight) : IEquatable<V>
{
	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly ImageSource? m_A;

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
			return typeof(V);
		}
	}

	public byte[] Png
	{
		[CompilerGenerated]
		get
		{
			return this.Png;
		}
		[CompilerGenerated]
		init
		{
			this.Png = array;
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

	public V(byte[] Png, ImageSource? Thumbnail, int PixelWidth, int PixelHeight)
	{
		this.m_A = Png;
		this.m_A = Thumbnail;
		this.m_A = PixelWidth;
		a = PixelHeight;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoT());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aot());
		P_0.Append(Png);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adS());
		P_0.Append(Thumbnail);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoU());
		P_0.Append(PixelWidth.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aou());
		P_0.Append(PixelHeight.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(V? P_0, V? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(V? P_0, V? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Png)) * -1521134295 + EqualityComparer<ImageSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as V);
	}

	[CompilerGenerated]
	public bool Equals(V? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(this.Png, other.Png) && EqualityComparer<ImageSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<int>.Default.Equals(a, other.a);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public V A()
	{
		return new V(this);
	}

	[CompilerGenerated]
	private V(V original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
	}

	[CompilerGenerated]
	public void A(out byte[] P_0, out ImageSource? Thumbnail, out int P_2, out int P_3)
	{
		P_0 = Png;
		Thumbnail = this.Thumbnail;
		P_2 = PixelWidth;
		P_3 = PixelHeight;
	}
}
internal sealed class v(string Text, IReadOnlyList<V> Images, IReadOnlyList<string> Files) : IEquatable<v>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<(V First, V Second), bool> A;

		internal bool A((V First, V Second) pair)
		{
			if (pair.First.Png != pair.Second.Png)
			{
				return ((ReadOnlySpan<byte>)pair.First.Png.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)pair.Second.Png);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<V> m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> m_A;

	public const int A = 20;

	public const int a = 50;

	public static readonly v A = new v(string.Empty, Array.Empty<V>(), Array.Empty<string>());

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(v);
		}
	}

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return this.Text;
		}
		[CompilerGenerated]
		init
		{
			this.Text = text;
		}
	}

	public IReadOnlyList<V> Images
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = readOnlyList;
		}
	}

	public IReadOnlyList<string> Files
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = readOnlyList;
		}
	}

	public bool HasText => !string.IsNullOrWhiteSpace(Text);

	public bool IsEmpty
	{
		get
		{
			if (!HasText && Images.Count == 0)
			{
				return Files.Count == 0;
			}
			return false;
		}
	}

	public v(string Text, IReadOnlyList<V> Images, IReadOnlyList<string> Files)
	{
		this.m_A = Text;
		this.m_A = Images;
		this.m_A = Files;
		base._002Ector();
	}

	public static v A(x P_0)
	{
		switch (P_0.Kind)
		{
		case ClipboardKind.Text:
			return new v(P_0.Text ?? string.Empty, Array.Empty<V>(), Array.Empty<string>());
		case ClipboardKind.Files:
			return new v(string.Empty, Array.Empty<V>(), P_0.Files?.ToList() ?? new List<string>());
		case ClipboardKind.Image:
		{
			byte[] pngBytes = P_0.PngBytes;
			if (pngBytes != null)
			{
				return new v(string.Empty, new global::A.f<V>(new V(pngBytes, P_0.Thumbnail, P_0.PixelWidth, P_0.PixelHeight)), Array.Empty<string>());
			}
			break;
		}
		case ClipboardKind.Bundle:
			return new v(P_0.Text ?? string.Empty, P_0.Images ?? Array.Empty<V>(), P_0.Files ?? Array.Empty<string>());
		}
		return v.A;
	}

	public bool A(v P_0)
	{
		if (string.Equals(Text, P_0.Text, StringComparison.Ordinal) && Files.SequenceEqual<string>(P_0.Files, StringComparer.OrdinalIgnoreCase) && Images.Count == P_0.Images.Count)
		{
			return Images.Zip(P_0.Images).All(((V First, V Second) pair) => pair.First.Png == pair.Second.Png || ((ReadOnlySpan<byte>)pair.First.Png.AsSpan()).SequenceEqual((ReadOnlySpan<byte>)pair.Second.Png));
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoV());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ew());
		P_0.Append((object?)Text);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aov());
		P_0.Append(Images);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dq());
		P_0.Append(Files);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoW());
		P_0.Append(HasText.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aow());
		P_0.Append(IsEmpty.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(v? P_0, v? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(v? P_0, v? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Text)) * -1521134295 + EqualityComparer<IReadOnlyList<V>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as v);
	}

	[CompilerGenerated]
	public bool Equals(v? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Text, other.Text) && EqualityComparer<IReadOnlyList<V>>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public v A()
	{
		return new v(this);
	}

	[CompilerGenerated]
	private v(v original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out string P_0, out IReadOnlyList<V> P_1, out IReadOnlyList<string> P_2)
	{
		P_0 = Text;
		P_1 = Images;
		P_2 = Files;
	}
}

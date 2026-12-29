using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Lan;
using Microsoft.Win32;
using a;
using c;

namespace B
{
	internal sealed class X(global::c.e? Folder, string Name, string Count, Brush Color, Geometry Glyph, LanPeer? Peer = null) : IEquatable<X>
	{
		[CompilerGenerated]
		private readonly global::c.e? m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly Brush m_A;

		[CompilerGenerated]
		private readonly Geometry m_A;

		[CompilerGenerated]
		private readonly LanPeer? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(X);
			}
		}

		public global::c.e? Folder
		{
			[CompilerGenerated]
			get
			{
				return this.Folder;
			}
			[CompilerGenerated]
			init
			{
				this.Folder = e2;
			}
		}

		public string Name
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

		public string Count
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

		public Brush Color
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = brush;
			}
		}

		public Geometry Glyph
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = geometry;
			}
		}

		public LanPeer? Peer
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = lanPeer;
			}
		}

		public double Width => ((object)Peer == null) ? 124 : 180;

		public X(global::c.e? Folder, string Name, string Count, Brush Color, Geometry Glyph, LanPeer? Peer = null)
		{
			this.m_A = Folder;
			this.m_A = Name;
			a = Count;
			this.m_A = Color;
			this.m_A = Glyph;
			this.m_A = Peer;
			base._002Ector();
		}

		public override string ToString()
		{
			return Name;
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHw());
			P_0.Append(Folder);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ev());
			P_0.Append((object?)Count);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Em());
			P_0.Append(Color);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHX());
			P_0.Append(Glyph);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHx());
			P_0.Append(Peer);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adA());
			P_0.Append(Width.ToString());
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<global::c.e>.Default.GetHashCode(this.Folder)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<Brush>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Geometry>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<LanPeer>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<global::c.e>.Default.Equals(this.Folder, other.Folder) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<Brush>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Geometry>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<LanPeer>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out global::c.e? Folder, out string P_1, out string P_2, out Brush P_3, out Geometry P_4, out LanPeer? Peer)
		{
			Folder = this.Folder;
			P_1 = Name;
			P_2 = Count;
			P_3 = Color;
			P_4 = Glyph;
			Peer = this.Peer;
		}
	}
	internal sealed class x(global::C.x Entry, string Preview, string Meta, Geometry Glyph, ImageSource? Thumbnail, bool Pinned, Geometry PinGlyph, string PinTip, string DeleteTip, string CopyTip, bool Shareable, bool Copyable, Y? Progress = null) : IEquatable<x>
	{
		[CompilerGenerated]
		private readonly global::C.x m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly Geometry m_A;

		[CompilerGenerated]
		private readonly ImageSource? m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly Geometry a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private readonly string C;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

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

		public global::C.x Entry
		{
			[CompilerGenerated]
			get
			{
				return this.Entry;
			}
			[CompilerGenerated]
			init
			{
				this.Entry = x2;
			}
		}

		public string Preview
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

		public string Meta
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

		public Geometry Glyph
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = geometry;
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

		public Geometry PinGlyph
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = geometry;
			}
		}

		public string PinTip
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = text;
			}
		}

		public string DeleteTip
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

		public string CopyTip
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

		public bool Shareable
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = flag;
			}
		}

		public bool Copyable
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = flag;
			}
		}

		public Y? Progress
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

		public bool Linking => Progress != null;

		public string LinkTip => global::a.A.Clip_CopyLink;

		public Visibility LinkVisibility
		{
			get
			{
				if (!Shareable || Linking)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility SpinnerVisibility
		{
			get
			{
				if (!Linking)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility CopyVisibility
		{
			get
			{
				if (!Copyable)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility ThumbnailVisibility
		{
			get
			{
				if (Thumbnail != null)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public Visibility GlyphVisibility
		{
			get
			{
				if (Thumbnail != null)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public string? Extension
		{
			get
			{
				global::C.x entry = Entry;
				if ((object)entry != null && entry.Kind == ClipboardKind.Files)
				{
					IReadOnlyList<string> files = entry.Files;
					if (files != null && files.Count == 1)
					{
						string path = files[0];
						string extension = Path.GetExtension(path);
						if (extension != null)
						{
							int length = extension.Length;
							if (length > 1 && length <= 5)
							{
								return extension.Substring(1).ToUpperInvariant();
							}
						}
					}
				}
				return null;
			}
		}

		public Visibility ExtensionVisibility
		{
			get
			{
				if (Extension != null)
				{
					return Visibility.Visible;
				}
				return Visibility.Collapsed;
			}
		}

		public Visibility IconVisibility
		{
			get
			{
				if (Extension != null)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public bool IsCode
		{
			get
			{
				if (Entry.Kind == ClipboardKind.Text)
				{
					return IslandWindow.D(Entry.Text);
				}
				return false;
			}
		}

		public Brush PinBrush
		{
			get
			{
				if (!Pinned)
				{
					return IslandWindow.b;
				}
				return IslandWindow.B;
			}
		}

		public x(global::C.x Entry, string Preview, string Meta, Geometry Glyph, ImageSource? Thumbnail, bool Pinned, Geometry PinGlyph, string PinTip, string DeleteTip, string CopyTip, bool Shareable, bool Copyable, Y? Progress = null)
		{
			this.m_A = Entry;
			this.m_A = Preview;
			this.a = Meta;
			this.m_A = Glyph;
			this.m_A = Thumbnail;
			this.m_A = Pinned;
			this.a = PinGlyph;
			this.B = PinTip;
			b = DeleteTip;
			C = CopyTip;
			a = Shareable;
			B = Copyable;
			this.m_A = Progress;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHY());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFT());
			P_0.Append(Entry);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHP());
			P_0.Append((object?)Preview);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHM());
			P_0.Append((object?)Meta);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHX());
			P_0.Append(Glyph);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adS());
			P_0.Append(Thumbnail);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHy());
			P_0.Append(Pinned.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHZ());
			P_0.Append(PinGlyph);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHz());
			P_0.Append((object?)PinTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DM());
			P_0.Append((object?)DeleteTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adT());
			P_0.Append((object?)CopyTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahA());
			P_0.Append(Shareable.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aha());
			P_0.Append(Copyable.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahB());
			P_0.Append(Progress);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahb());
			P_0.Append(Linking.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahC());
			P_0.Append((object?)LinkTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahc());
			P_0.Append(LinkVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahD());
			P_0.Append(SpinnerVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHv());
			P_0.Append(CopyVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahd());
			P_0.Append(ThumbnailVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahE());
			P_0.Append(GlyphVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahe());
			P_0.Append((object?)Extension);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahF());
			P_0.Append(ExtensionVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahf());
			P_0.Append(IconVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahG());
			P_0.Append(IsCode.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahg());
			P_0.Append(PinBrush);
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
			return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<global::C.x>.Default.GetHashCode(this.Entry)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<Geometry>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<ImageSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Geometry>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<Y>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<global::C.x>.Default.Equals(this.Entry, other.Entry) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<Geometry>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<ImageSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Geometry>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(B, other.B))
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
		private x(x original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			b = original.b;
			C = original.C;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out global::C.x P_0, out string P_1, out string P_2, out Geometry P_3, out ImageSource? Thumbnail, out bool P_5, out Geometry P_6, out string P_7, out string P_8, out string P_9, out bool P_10, out bool P_11, out Y? Progress)
		{
			P_0 = Entry;
			P_1 = Preview;
			P_2 = Meta;
			P_3 = Glyph;
			Thumbnail = this.Thumbnail;
			P_5 = Pinned;
			P_6 = PinGlyph;
			P_7 = PinTip;
			P_8 = DeleteTip;
			P_9 = CopyTip;
			P_10 = Shareable;
			P_11 = Copyable;
			Progress = this.Progress;
		}
	}
}
namespace b
{
	internal sealed class X(string? EmailHash, string? Uid, string? Name, string? Avatar) : IEquatable<X>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(X);
			}
		}

		public string? EmailHash
		{
			[CompilerGenerated]
			get
			{
				return this.EmailHash;
			}
			[CompilerGenerated]
			init
			{
				this.EmailHash = text;
			}
		}

		public string? Uid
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

		public X(string? EmailHash, string? Uid, string? Name, string? Avatar)
		{
			this.m_A = EmailHash;
			a = Uid;
			B = Name;
			b = Avatar;
			base._002Ector();
		}

		public static X? A(global::A.M state, X? P_1)
		{
			if ((object)state != null)
			{
				string email = state.Email;
				if (email != null)
				{
					string uid = state.Uid;
					if (uid != null)
					{
						return new X(A(email), uid, state.Name, state.Avatar);
					}
				}
			}
			if (state.Email != null)
			{
				return P_1;
			}
			return null;
		}

		public static global::A.M A(X? P_0, string? P_1, bool P_2)
		{
			if (P_1 != null && (object)P_0 != null)
			{
				if (P_0.EmailHash == A(P_1))
				{
					string avatar = P_0.Avatar;
					string name = P_0.Name;
					string uid = P_0.Uid;
					return new global::A.M(P_1, P_2, null, Busy: false, SigningIn: false, null, avatar, name, uid);
				}
			}
			return new global::A.M(P_1);
		}

		private static string A(string P_0)
		{
			return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(P_0.Trim().ToLowerInvariant())));
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKT());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKt());
			P_0.Append((object?)EmailHash);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ck());
			P_0.Append((object?)Uid);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
			P_0.Append((object?)Avatar);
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.EmailHash)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.EmailHash, other.EmailHash) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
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
			B = original.B;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out string? P_1, out string? P_2, out string? P_3)
		{
			P_0 = EmailHash;
			P_1 = Uid;
			P_2 = Name;
			P_3 = Avatar;
		}
	}
	internal sealed class x
	{
		public const string A = "--background";

		private const string m_a = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

		private const string B = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";

		private const string b = "CBoard Windows Companion";

		private const byte m_A = 1;

		private readonly RegistryKey m_A;

		private readonly string C;

		private readonly string c;

		private readonly string D;

		private readonly string d;

		private string Command => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx() + d + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKW();

		public x(RegistryKey root, string runKeyPath, string startupApprovedKeyPath, string valueName, string executablePath)
		{
			this.m_A = root;
			C = runKeyPath;
			c = startupApprovedKeyPath;
			D = valueName;
			d = executablePath;
		}

		public static x A()
		{
			return new x(Registry.CurrentUser, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKU(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKu(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKV(), Environment.ProcessPath ?? throw new InvalidOperationException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKv()));
		}

		public bool a()
		{
			using RegistryKey registryKey = this.m_A.OpenSubKey(C);
			if (!(registryKey?.GetValue(D) is string))
			{
				return false;
			}
			using RegistryKey registryKey2 = this.m_A.OpenSubKey(c);
			return !(registryKey2?.GetValue(D) is byte[] array) || array.Length <= 0 || (array[0] & 1) == 0;
		}

		public void A(bool P_0)
		{
			using (RegistryKey registryKey = this.m_A.CreateSubKey(C))
			{
				if (P_0)
				{
					registryKey.SetValue(D, Command);
				}
				else
				{
					registryKey.DeleteValue(D, throwOnMissingValue: false);
				}
			}
			using RegistryKey registryKey2 = this.m_A.OpenSubKey(c, writable: true);
			registryKey2?.DeleteValue(D, throwOnMissingValue: false);
		}

		public bool a(bool P_0)
		{
			if (P_0)
			{
				A(true);
				return true;
			}
			using RegistryKey registryKey = this.m_A.OpenSubKey(C, writable: true);
			if (registryKey?.GetValue(D) is string text && text != Command)
			{
				registryKey.SetValue(D, Command);
			}
			return false;
		}
	}
}

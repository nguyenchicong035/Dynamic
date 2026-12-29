using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using Microsoft.Win32;
using a;

namespace B
{
	internal sealed class S(string AllLabel, Geometry AllGlyph, string AllCount, IReadOnlyList<r> Folders, string? Selected, bool AllSelected) : IEquatable<S>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly Geometry m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly IReadOnlyList<r> m_A;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private readonly string? c;

		[CompilerGenerated]
		private readonly (string Label, string Text, double Fraction, bool Full)? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(S);
			}
		}

		public string AllLabel
		{
			[CompilerGenerated]
			get
			{
				return this.AllLabel;
			}
			[CompilerGenerated]
			init
			{
				this.AllLabel = text;
			}
		}

		public Geometry AllGlyph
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

		public string AllCount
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

		public IReadOnlyList<r> Folders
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

		public string? Selected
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

		public bool AllSelected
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

		public string? Cap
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

		public bool CapFull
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

		public bool AllCountFull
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

		public string? Upsell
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

		public string? FullTip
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

		public (string Label, string Text, double Fraction, bool Full)? Meter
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

		public S(string AllLabel, Geometry AllGlyph, string AllCount, IReadOnlyList<r> Folders, string? Selected, bool AllSelected)
		{
			this.m_A = AllLabel;
			this.m_A = AllGlyph;
			this.a = AllCount;
			this.m_A = Folders;
			this.B = Selected;
			this.m_A = AllSelected;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFN());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFn());
			P_0.Append((object?)AllLabel);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFO());
			P_0.Append(AllGlyph);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFo());
			P_0.Append((object?)AllCount);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cr());
			P_0.Append(Folders);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFP());
			P_0.Append((object?)Selected);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFp());
			P_0.Append(AllSelected.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFQ());
			P_0.Append((object?)Cap);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFq());
			P_0.Append(CapFull.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFR());
			P_0.Append(AllCountFull.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFr());
			P_0.Append((object?)Upsell);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFS());
			P_0.Append((object?)FullTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFs());
			P_0.Append(Meter.ToString());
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
			return (((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.AllLabel)) * -1521134295 + EqualityComparer<Geometry>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<IReadOnlyList<r>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<(string, string, double, bool)?>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.AllLabel, other.AllLabel) && EqualityComparer<Geometry>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<IReadOnlyList<r>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<string>.Default.Equals(c, other.c))
				{
					return EqualityComparer<(string, string, double, bool)?>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.B = original.B;
			this.m_A = original.m_A;
			b = original.b;
			a = original.a;
			B = original.B;
			C = original.C;
			c = original.c;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out Geometry P_1, out string P_2, out IReadOnlyList<r> P_3, out string? Selected, out bool P_5)
		{
			P_0 = AllLabel;
			P_1 = AllGlyph;
			P_2 = AllCount;
			P_3 = Folders;
			Selected = this.Selected;
			P_5 = AllSelected;
		}
	}
	internal sealed class s(r Entry, bool Selected, FolderRowMode Mode) : IEquatable<s>
	{
		[CompilerGenerated]
		private readonly r m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly FolderRowMode m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(s);
			}
		}

		public r Entry
		{
			[CompilerGenerated]
			get
			{
				return this.Entry;
			}
			[CompilerGenerated]
			init
			{
				this.Entry = r2;
			}
		}

		public bool Selected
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

		public FolderRowMode Mode
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = folderRowMode;
			}
		}

		public string Name => Entry.Name;

		public System.Windows.Media.Brush Color => Entry.Color;

		public string Count => Entry.Count;

		public Visibility NormalVisibility
		{
			get
			{
				if (Mode != FolderRowMode.Normal)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility EditVisibility
		{
			get
			{
				if (Mode != FolderRowMode.Editing)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public Visibility ConfirmVisibility
		{
			get
			{
				if (Mode != FolderRowMode.Confirm)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public string DeleteAsk => global::a.A.A(global::a.A.Bm_DeleteAsk, Entry.Name);

		public string RenameTip => global::a.A.Bm_Rename;

		public string DeleteTip => global::a.A.Bm_Delete;

		public string SaveTip => global::a.A.Bm_SaveName;

		public string CancelTip => global::a.A.Bm_Cancel;

		public string NameLabel => global::a.A.Bm_FolderName;

		public s(r Entry, bool Selected, FolderRowMode Mode)
		{
			this.m_A = Entry;
			this.m_A = Selected;
			this.m_A = Mode;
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFT());
			P_0.Append(Entry);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFP());
			P_0.Append(Selected.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFt());
			P_0.Append(Mode.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Em());
			P_0.Append(Color);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ev());
			P_0.Append((object?)Count);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFU());
			P_0.Append(NormalVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFu());
			P_0.Append(EditVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFV());
			P_0.Append(ConfirmVisibility.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFv());
			P_0.Append((object?)DeleteAsk);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFW());
			P_0.Append((object?)RenameTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DM());
			P_0.Append((object?)DeleteTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFw());
			P_0.Append((object?)SaveTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFX());
			P_0.Append((object?)CancelTip);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFx());
			P_0.Append((object?)NameLabel);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(s? P_0, s? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(s? P_0, s? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<r>.Default.GetHashCode(this.Entry)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<FolderRowMode>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as s);
		}

		[CompilerGenerated]
		public bool Equals(s? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<r>.Default.Equals(this.Entry, other.Entry) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<FolderRowMode>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public s A()
		{
			return new s(this);
		}

		[CompilerGenerated]
		private s(s original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out r P_0, out bool P_1, out FolderRowMode P_2)
		{
			P_0 = Entry;
			P_1 = Selected;
			P_2 = Mode;
		}
	}
}
namespace b
{
	internal sealed class S : Window
	{
		private enum ChipState
		{
			None,
			Ready,
			Downloading,
			Installing,
			Failed
		}

		private sealed class a(StackPanel root, Path icon, Border fill, TextBlock text)
		{
			[CompilerGenerated]
			private readonly StackPanel A = root;

			[CompilerGenerated]
			private readonly Path A = icon;

			[CompilerGenerated]
			private readonly Border A = fill;

			[CompilerGenerated]
			private readonly TextBlock A = text;

			[CompilerGenerated]
			private readonly List<Border> A = new List<Border>();

			[CompilerGenerated]
			private global::B.L A;

			[CompilerGenerated]
			private bool A;

			[CompilerGenerated]
			private bool a;

			public StackPanel Root
			{
				[CompilerGenerated]
				get
				{
					return this.root;
				}
			}

			public Path Icon
			{
				[CompilerGenerated]
				get
				{
					return this.icon;
				}
			}

			public Border Fill
			{
				[CompilerGenerated]
				get
				{
					return this.fill;
				}
			}

			public TextBlock Text
			{
				[CompilerGenerated]
				get
				{
					return this.text;
				}
			}

			public List<Border> Body
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
			}

			public global::B.L Device
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
				[CompilerGenerated]
				set
				{
					this.A = l2;
				}
			}

			public bool Leaving
			{
				[CompilerGenerated]
				get
				{
					return A;
				}
				[CompilerGenerated]
				set
				{
					A = flag;
				}
			}

			public bool Squeezed
			{
				[CompilerGenerated]
				get
				{
					return a;
				}
				[CompilerGenerated]
				set
				{
					a = flag;
				}
			}
		}

		private struct B
		{
			public int A;

			public int a;
		}

		private sealed class b(Button button, Grid face)
		{
			[CompilerGenerated]
			private readonly Button A = button;

			[CompilerGenerated]
			private readonly Grid A = face;

			[CompilerGenerated]
			private readonly Path A = new Path();

			[CompilerGenerated]
			private Border? A;

			[CompilerGenerated]
			private readonly SolidColorBrush A = new SolidColorBrush(Colors.Transparent);

			[CompilerGenerated]
			private readonly ScaleTransform A = new ScaleTransform(1.0, 1.0);

			[CompilerGenerated]
			private (string Text, string? Keys) A = (Text: string.Empty, Keys: null);

			[CompilerGenerated]
			private bool A;

			[CompilerGenerated]
			private bool a;

			[CompilerGenerated]
			private bool B;

			[CompilerGenerated]
			private bool b;

			[CompilerGenerated]
			private bool C;

			public Button Button
			{
				[CompilerGenerated]
				get
				{
					return this.button;
				}
			}

			public Grid Face
			{
				[CompilerGenerated]
				get
				{
					return this.face;
				}
			}

			public Path Icon
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
				[CompilerGenerated]
				init
				{
					this.A = path;
				}
			}

			public Border? Stop
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
				[CompilerGenerated]
				set
				{
					this.A = border;
				}
			}

			public SolidColorBrush Fill
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
			}

			public ScaleTransform Press
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
			}

			public (string Text, string? Keys) Tip
			{
				[CompilerGenerated]
				get
				{
					return this.A;
				}
				[CompilerGenerated]
				set
				{
					this.A = value;
				}
			}

			public bool Hovered
			{
				[CompilerGenerated]
				get
				{
					return A;
				}
				[CompilerGenerated]
				set
				{
					A = flag;
				}
			}

			public bool Pressed
			{
				[CompilerGenerated]
				get
				{
					return a;
				}
				[CompilerGenerated]
				set
				{
					a = flag;
				}
			}

			public bool Washed
			{
				[CompilerGenerated]
				get
				{
					return B;
				}
				[CompilerGenerated]
				set
				{
					B = flag;
				}
			}

			public bool Open
			{
				[CompilerGenerated]
				get
				{
					return b;
				}
				[CompilerGenerated]
				set
				{
					b = flag;
				}
			}

			public bool Resting
			{
				[CompilerGenerated]
				get
				{
					return C;
				}
				[CompilerGenerated]
				set
				{
					C = flag;
				}
			}
		}

		private sealed class C(System.Windows.Media.Color Tint, System.Windows.Media.Color Edge, System.Windows.Media.Color Icon, System.Windows.Media.Color Ink, System.Windows.Media.Color Muted, System.Windows.Media.Color Hover, System.Windows.Media.Color Press, System.Windows.Media.Color Track, System.Windows.Media.Color Sky, System.Windows.Media.Color Ok, System.Windows.Media.Color Badge, System.Windows.Media.Color BadgeInk, System.Windows.Media.Color Rec) : IEquatable<C>
		{
			[CompilerGenerated]
			private readonly System.Windows.Media.Color m_A;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color a;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color B;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color b;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color m_C;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color c;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color D;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color d;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color E;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color e;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color F;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color f;

			[CompilerGenerated]
			private readonly System.Windows.Media.Color G;

			public static readonly C A = new C(global::b.S.A(0.3, (byte)22, (byte)22, (byte)28), global::b.S.A(0.1, byte.MaxValue, byte.MaxValue, byte.MaxValue), global::b.S.A(0.9, byte.MaxValue, byte.MaxValue, byte.MaxValue), Colors.White, global::b.S.A(0.66, byte.MaxValue, byte.MaxValue, byte.MaxValue), global::b.S.A(0.18, byte.MaxValue, byte.MaxValue, byte.MaxValue), global::b.S.A(0.26, byte.MaxValue, byte.MaxValue, byte.MaxValue), global::b.S.A(0.3, byte.MaxValue, byte.MaxValue, byte.MaxValue), a(11126527), a(6022532), Colors.White, a(1118484), a(16739169));

			public static readonly C a = new C(global::b.S.A(0.46, byte.MaxValue, byte.MaxValue, byte.MaxValue), global::b.S.A(0.08, (byte)0, (byte)0, (byte)0), global::b.S.A(0.78, (byte)0, (byte)0, (byte)0), a(1907999), global::b.S.A(0.52, (byte)0, (byte)0, (byte)0), global::b.S.A(0.08, (byte)0, (byte)0, (byte)0), global::b.S.A(0.14, (byte)0, (byte)0, (byte)0), global::b.S.A(0.16, (byte)0, (byte)0, (byte)0), a(2381765), a(2067006), a(2381765), Colors.White, a(14232864));

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return typeof(C);
				}
			}

			public System.Windows.Media.Color Tint
			{
				[CompilerGenerated]
				get
				{
					return this.Tint;
				}
				[CompilerGenerated]
				init
				{
					this.Tint = color;
				}
			}

			public System.Windows.Media.Color Edge
			{
				[CompilerGenerated]
				get
				{
					return this.a;
				}
				[CompilerGenerated]
				init
				{
					this.a = color;
				}
			}

			public System.Windows.Media.Color Icon
			{
				[CompilerGenerated]
				get
				{
					return B;
				}
				[CompilerGenerated]
				init
				{
					B = color;
				}
			}

			public System.Windows.Media.Color Ink
			{
				[CompilerGenerated]
				get
				{
					return b;
				}
				[CompilerGenerated]
				init
				{
					b = color;
				}
			}

			public System.Windows.Media.Color Muted
			{
				[CompilerGenerated]
				get
				{
					return m_C;
				}
				[CompilerGenerated]
				init
				{
					m_C = color;
				}
			}

			public System.Windows.Media.Color Hover
			{
				[CompilerGenerated]
				get
				{
					return c;
				}
				[CompilerGenerated]
				init
				{
					c = color;
				}
			}

			public System.Windows.Media.Color Press
			{
				[CompilerGenerated]
				get
				{
					return D;
				}
				[CompilerGenerated]
				init
				{
					D = color;
				}
			}

			public System.Windows.Media.Color Track
			{
				[CompilerGenerated]
				get
				{
					return d;
				}
				[CompilerGenerated]
				init
				{
					d = color;
				}
			}

			public System.Windows.Media.Color Sky
			{
				[CompilerGenerated]
				get
				{
					return E;
				}
				[CompilerGenerated]
				init
				{
					E = color;
				}
			}

			public System.Windows.Media.Color Ok
			{
				[CompilerGenerated]
				get
				{
					return e;
				}
				[CompilerGenerated]
				init
				{
					e = color;
				}
			}

			public System.Windows.Media.Color Badge
			{
				[CompilerGenerated]
				get
				{
					return F;
				}
				[CompilerGenerated]
				init
				{
					F = color;
				}
			}

			public System.Windows.Media.Color BadgeInk
			{
				[CompilerGenerated]
				get
				{
					return f;
				}
				[CompilerGenerated]
				init
				{
					f = color;
				}
			}

			public System.Windows.Media.Color Rec
			{
				[CompilerGenerated]
				get
				{
					return G;
				}
				[CompilerGenerated]
				init
				{
					G = color;
				}
			}

			public C(System.Windows.Media.Color Tint, System.Windows.Media.Color Edge, System.Windows.Media.Color Icon, System.Windows.Media.Color Ink, System.Windows.Media.Color Muted, System.Windows.Media.Color Hover, System.Windows.Media.Color Press, System.Windows.Media.Color Track, System.Windows.Media.Color Sky, System.Windows.Media.Color Ok, System.Windows.Media.Color Badge, System.Windows.Media.Color BadgeInk, System.Windows.Media.Color Rec)
			{
				this.m_A = Tint;
				this.a = Edge;
				B = Icon;
				b = Ink;
				m_C = Muted;
				c = Hover;
				D = Press;
				d = Track;
				E = Sky;
				e = Ok;
				F = Badge;
				f = BadgeInk;
				G = Rec;
				base._002Ector();
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asC());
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
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asc());
				P_0.Append(Tint.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGc());
				P_0.Append(Edge.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCy());
				P_0.Append(Icon.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asD());
				P_0.Append(Ink.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOd());
				P_0.Append(Muted.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asd());
				P_0.Append(Hover.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asE());
				P_0.Append(Press.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ase());
				P_0.Append(Track.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIO());
				P_0.Append(Sky.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asF());
				P_0.Append(Ok.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cy());
				P_0.Append(Badge.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asf());
				P_0.Append(BadgeInk.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asG());
				P_0.Append(Rec.ToString());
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
				return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(this.Tint)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(m_C)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(e)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(F)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(f)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(G);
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
					if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<System.Windows.Media.Color>.Default.Equals(this.Tint, other.Tint) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(this.a, other.a) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(B, other.B) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(b, other.b) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(m_C, other.m_C) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(c, other.c) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(D, other.D) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(d, other.d) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(E, other.E) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(e, other.e) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(F, other.F) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(f, other.f))
					{
						return EqualityComparer<System.Windows.Media.Color>.Default.Equals(G, other.G);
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
				this.a = original.a;
				B = original.B;
				b = original.b;
				m_C = original.m_C;
				c = original.c;
				D = original.D;
				d = original.d;
				E = original.E;
				e = original.e;
				F = original.F;
				f = original.f;
				G = original.G;
			}

			[CompilerGenerated]
			public void A(out System.Windows.Media.Color P_0, out System.Windows.Media.Color P_1, out System.Windows.Media.Color P_2, out System.Windows.Media.Color P_3, out System.Windows.Media.Color P_4, out System.Windows.Media.Color P_5, out System.Windows.Media.Color P_6, out System.Windows.Media.Color P_7, out System.Windows.Media.Color P_8, out System.Windows.Media.Color P_9, out System.Windows.Media.Color P_10, out System.Windows.Media.Color P_11, out System.Windows.Media.Color P_12)
			{
				P_0 = Tint;
				P_1 = Edge;
				P_2 = Icon;
				P_3 = Ink;
				P_4 = Muted;
				P_5 = Hover;
				P_6 = Press;
				P_7 = Track;
				P_8 = Sky;
				P_9 = Ok;
				P_10 = Badge;
				P_11 = BadgeInk;
				P_12 = Rec;
			}
		}

		private struct c
		{
			public nint A;

			public nint a;

			public int A;

			public int a;

			public int B;

			public int b;

			public uint A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class D
		{
			public static readonly D A = new D();

			public static Func<global::B.L, int> A;

			public static Func<global::B.L, string> A;

			public static Func<global::B.L, string> a;

			public static Func<a, bool> A;

			public static Func<a, bool> a;

			public static Func<FrameworkElement, double> A;

			public static Func<b, bool> A;

			public static Func<FrameworkElement, bool> A;

			public static Func<UIElement, IEnumerable<Button>> A;

			public static Func<Button, bool> A;

			internal int A(global::B.L P_0)
			{
				return P_0.Percent;
			}

			internal string a(global::B.L P_0)
			{
				return P_0.Name;
			}

			internal string B(global::B.L P_0)
			{
				return global::a.A.A(global::a.A.Battery_AriaDevice, P_0.Name, global::B.k.A(P_0));
			}

			internal bool A(a P_0)
			{
				return P_0.Leaving;
			}

			internal bool a(a P_0)
			{
				return !P_0.Leaving;
			}

			internal double A(FrameworkElement P_0)
			{
				return P_0.DesiredSize.Width;
			}

			internal bool A(b P_0)
			{
				return P_0.Button.Visibility == Visibility.Visible;
			}

			internal bool a(FrameworkElement P_0)
			{
				return P_0.Visibility == Visibility.Visible;
			}

			internal IEnumerable<Button> A(UIElement P_0)
			{
				if (!(P_0 is StackPanel stackPanel))
				{
					if (!(P_0 is Button item))
					{
						return Enumerable.Empty<Button>();
					}
					return new global::A.f<Button>(item);
				}
				return stackPanel.Children.OfType<Button>();
			}

			internal bool A(Button P_0)
			{
				return P_0.Visibility == Visibility.Visible;
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public nint A;

			public System.Drawing.Rectangle A;

			internal void A()
			{
				global::b.S.A(this.A, IntPtr.Zero, this.A.X, this.A.Y, this.A.Width, this.A.Height, 20u);
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public b A;

			public S A;

			public Action A;

			internal void A(object P_0, MouseEventArgs P_1)
			{
				this.A.Hovered = true;
				this.A.A(this.A, true);
				this.A.m_f = this.A;
				this.A.a(true);
				this.A.m_a.Stop();
				this.A.m_a.Start();
			}

			internal void a(object P_0, MouseEventArgs P_1)
			{
				b obj = this.A;
				bool hovered = (this.A.Pressed = false);
				obj.Hovered = hovered;
				this.A.A(this.A, true);
				global::b.S.A(this.A, 1.0);
				if (this.A.m_f == this.A)
				{
					this.A.a(false);
				}
			}

			internal void A(object P_0, MouseButtonEventArgs P_1)
			{
				this.A.Pressed = true;
				this.A.A(this.A, false);
				global::b.S.A(this.A, 0.94);
			}

			internal void a(object P_0, MouseButtonEventArgs P_1)
			{
				this.A.Pressed = false;
				this.A.A(this.A, false);
				global::b.S.A(this.A, 1.0);
			}

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A.a(false);
				this.A();
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public StackPanel A;

			internal void A(object? _, EventArgs P_1)
			{
				if (this.A.Tag == null)
				{
					this.A.Children.Clear();
				}
			}
		}

		[CompilerGenerated]
		private sealed class F
		{
			public S A;

			public ToolsBarButton A;

			internal bool A()
			{
				if (this.A.m_B.IsOpen)
				{
					return !this.A.m_G;
				}
				return false;
			}

			internal void a()
			{
				this.A.A((bool?)null);
			}

			internal void A(object? _, EventArgs P_1)
			{
				global::b.f.A(this.A.m_B, !this.A.ShowInCapture);
			}

			internal void a(object? _, EventArgs P_1)
			{
				InputManager.Current.PreProcessInput -= this.A.OnToolsOutsideInput;
				this.A.m_G = false;
				this.A.m_g.Open = false;
				this.A.A(this.A.m_g, false);
				this.A.A();
				global::b.f.b(new WindowInteropHelper(this.A).Handle, false);
			}

			internal void B(object? _, EventArgs P_1)
			{
				this.A.p();
			}
		}

		[CompilerGenerated]
		private sealed class f
		{
			public List<global::B.L> A;

			public Func<a, bool> A;

			internal bool A(a P_0)
			{
				G g2 = new G
				{
					A = P_0
				};
				if (!g2.A.Leaving)
				{
					return this.A.All(g2.A);
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class G
		{
			public a A;

			internal bool A(global::B.L P_0)
			{
				return P_0.Id != this.A.Device.Id;
			}
		}

		[CompilerGenerated]
		private sealed class g
		{
			public global::B.L A;

			internal bool A(a P_0)
			{
				return P_0.Device.Id == this.A.Id;
			}
		}

		[CompilerGenerated]
		private sealed class H
		{
			public a A;

			public S A;

			internal void A()
			{
				if (this.A.Leaving)
				{
					this.A.m_A.Remove(this.A);
					this.A.m_a.Children.Remove(this.A.Root);
					if (this.A.m_A.Count == 0)
					{
						this.A.m_b.Button.Visibility = Visibility.Collapsed;
						this.A.m_b.Button.BeginAnimation(UIElement.OpacityProperty, null);
						this.A.m_b.Button.Opacity = 1.0;
						this.A.m_b.Button.RenderTransform = this.A.m_b.Press;
					}
					this.A.F();
				}
			}

			internal void A(object? _, EventArgs P_1)
			{
				A();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct h
		{
			public double A;

			public double a;
		}

		[CompilerGenerated]
		private sealed class I
		{
			public SolidColorBrush A;

			public Action<Border> A;

			internal void A(Border P_0)
			{
				P_0.Background = this.A;
			}
		}

		[CompilerGenerated]
		private sealed class i
		{
			public S A;

			public Action A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A.m_A.IsOpen = false;
				this.A();
			}
		}

		[CompilerGenerated]
		private sealed class J
		{
			public Border A;

			public System.Windows.Media.Color A;

			internal void A(object P_0, MouseEventArgs P_1)
			{
				this.A.Background = new SolidColorBrush(this.A);
			}

			internal void a(object P_0, MouseEventArgs P_1)
			{
				this.A.Background = System.Windows.Media.Brushes.Transparent;
			}
		}

		private const double m_A = 10.0;

		private const string m_A = "M12 20.5V12M12 12C12 8.2 9.4 5.5 5 5.5c0 3.8 2.7 6.5 7 6.5zM12 14.5c0-3.4 2.4-6 6.5-6 0 3.5-2.4 6-6.5 6zM7 20.5h10";

		private static readonly ControlTemplate m_A = (ControlTemplate)XamlReader.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKB());

		private readonly Path m_A = new Path
		{
			Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aju()),
			StrokeThickness = 2.0,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round
		};

		private readonly ScaleTransform m_A = new ScaleTransform(1.0, 1.0);

		private readonly TranslateTransform m_A = new TranslateTransform();

		private readonly Button m_A = new Button
		{
			Template = global::b.S.m_A,
			Height = 22.0,
			Focusable = false,
			Cursor = Cursors.Arrow,
			Visibility = Visibility.Collapsed,
			RenderTransformOrigin = new System.Windows.Point(0.5, 0.5)
		};

		private readonly Grid m_A = new Grid();

		private readonly Border m_A = new Border
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(66, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Width = 0.0
		};

		private readonly StackPanel m_A = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly Path m_a = new Path
		{
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};

		private readonly RotateTransform m_A = new RotateTransform(0.0, 12.0, 12.0);

		private readonly TextBlock m_A = new TextBlock
		{
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(5.0, 0.0, 0.0, 0.0)
		};

		private readonly ScaleTransform m_a = new ScaleTransform(1.0, 1.0);

		private b m_A;

		private b m_a;

		private StripGarden m_A;

		private ChipState m_A;

		private string m_a = string.Empty;

		private int m_A;

		private bool m_A;

		private bool m_a;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action<StripGarden>? m_A;

		[CompilerGenerated]
		private Action? m_a;

		[CompilerGenerated]
		private Action? m_B;

		private b m_B;

		private const double m_a = 280.0;

		private const double m_B = 48.5;

		private const double m_b = 8.0;

		private const double m_C = 15.0;

		private const double m_c = 16.0;

		private b m_b;

		private readonly StackPanel m_a = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};

		private readonly List<a> m_A = new List<a>();

		private bool m_B;

		private readonly Popup m_A = new Popup
		{
			AllowsTransparency = true,
			Placement = PlacementMode.Relative,
			StaysOpen = true,
			Focusable = false
		};

		private DispatcherTimer m_A;

		private bool m_b;

		private IReadOnlyList<global::B.L> m_A = Array.Empty<global::B.L>();

		private DateTime m_A;

		[CompilerGenerated]
		private Action? m_b;

		[CompilerGenerated]
		private Action? m_C;

		private static readonly ControlTemplate m_a = (ControlTemplate)XamlReader.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKb());

		public const double D = 37.0;

		private const double m_d = 174.0;

		private const double m_E = 26.0;

		private const double m_e = 43.0;

		private static readonly ControlTemplate m_B = (ControlTemplate)XamlReader.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKC());

		private static readonly CubicBezierEase m_A = A(new CubicBezierEase(0.4, 0.0, 1.0, 1.0));

		private static readonly double m_F = 17.135959928671596;

		private readonly Grid m_a = new Grid();

		private readonly TranslateTransform m_a = new TranslateTransform();

		private readonly Border m_a = new Border
		{
			BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0)
		};

		private readonly Canvas m_A = new Canvas();

		private readonly StackPanel m_B = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};

		private readonly b m_C;

		private readonly b m_c;

		private readonly b m_D;

		private readonly b m_d;

		private readonly b m_E;

		private readonly b m_e;

		private readonly b m_F;

		private readonly Ellipse m_A = K();

		private readonly Ellipse m_a = K();

		private readonly Path m_B = new Path
		{
			Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajV())
		};

		private bool m_C;

		private readonly Run m_A = new Run
		{
			FontWeight = FontWeights.SemiBold
		};

		private readonly Run m_a = new Run
		{
			FontWeight = FontWeights.Medium
		};

		private readonly Ellipse m_B = new Ellipse
		{
			Width = 6.0,
			Height = 6.0,
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 3.0, 4.0, 0.0),
			Visibility = Visibility.Collapsed,
			RenderTransformOrigin = new System.Windows.Point(0.5, 0.5)
		};

		private readonly TextBlock m_a = new TextBlock
		{
			FontSize = 9.5,
			FontWeight = FontWeights.ExtraBold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly Border m_B;

		private readonly Popup m_a = new Popup
		{
			AllowsTransparency = true,
			Placement = PlacementMode.Relative,
			StaysOpen = true,
			Focusable = false
		};

		private readonly Border m_b = new Border
		{
			CornerRadius = new CornerRadius(7.0),
			Height = 26.0,
			Padding = new Thickness(9.0, 0.0, 9.0, 0.0),
			Margin = new Thickness(10.0),
			BorderThickness = new Thickness(1.0)
		};

		private readonly TextBlock m_B = new TextBlock
		{
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly Border m_C = new Border
		{
			CornerRadius = new CornerRadius(5.0),
			Padding = new Thickness(6.0, 1.0, 6.0, 1.0),
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
			Opacity = 0.85,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly TextBlock m_b = new TextBlock
		{
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold
		};

		private readonly TranslateTransform m_B = new TranslateTransform();

		private readonly DispatcherTimer m_a;

		private readonly DispatcherTimer m_B;

		private s? m_A;

		private C m_A = global::b.S.C.A;

		private bool m_c;

		private double m_f;

		private b? m_f;

		private bool m_D;

		private System.Drawing.Rectangle m_A;

		private System.Drawing.Rectangle m_a;

		private int m_a;

		private int m_B;

		private bool? m_A;

		private readonly System.Windows.Controls.Image m_A = new System.Windows.Controls.Image
		{
			Stretch = Stretch.Fill,
			IsHitTestVisible = false
		};

		private bool m_d;

		[CompilerGenerated]
		private Action? m_c;

		[CompilerGenerated]
		private Action? m_D;

		[CompilerGenerated]
		private Action? m_d;

		[CompilerGenerated]
		private Action? m_E;

		[CompilerGenerated]
		private Action? m_e;

		[CompilerGenerated]
		private Action? m_F;

		[CompilerGenerated]
		private Action? m_f;

		[CompilerGenerated]
		private bool m_E;

		private nint m_A;

		private const uint m_A = 1u;

		private const uint m_a = 2u;

		private const uint m_B = 4u;

		private const uint m_b = 16u;

		private const uint m_C = 2u;

		private const int m_b = 70;

		private const double m_G = 560.0;

		private readonly o m_A = new o();

		private readonly System.Windows.Shapes.Rectangle m_A = new System.Windows.Shapes.Rectangle
		{
			Width = 1.0,
			Height = 14.0,
			Opacity = 0.4,
			Visibility = Visibility.Collapsed
		};

		private readonly System.Windows.Shapes.Rectangle m_a = new System.Windows.Shapes.Rectangle
		{
			Width = 1.0,
			Height = 14.0,
			Opacity = 0.4
		};

		private const double m_g = 50.0;

		private const double m_H = 7.0;

		private readonly Grid m_B = new Grid();

		private readonly StackPanel m_b = O();

		private readonly StackPanel m_C = O();

		private double m_h = 560.0;

		private readonly StackPanel m_c = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			Visibility = Visibility.Collapsed
		};

		private readonly TextBlock m_C = new TextBlock
		{
			Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CM(),
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly Ellipse[] m_A = new Ellipse[3]
		{
			new Ellipse(),
			new Ellipse(),
			new Ellipse()
		};

		private b m_G;

		private string m_B = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();

		private (System.Windows.Media.Color A, System.Windows.Media.Color B) m_A = (A: Colors.White, B: Colors.White);

		private bool m_e;

		private string? m_b;

		private bool m_F;

		[CompilerGenerated]
		private Action? m_G;

		private readonly Border m_c = new Border
		{
			IsHitTestVisible = false,
			Opacity = 0.0
		};

		private bool m_f;

		private static readonly System.Windows.Media.Brush m_A = A(new LinearGradientBrush(System.Windows.Media.Color.FromArgb(102, 0, 0, 0), System.Windows.Media.Color.FromArgb(140, 0, 0, 0), 90.0));

		private static readonly System.Windows.Media.Brush m_a = A(new LinearGradientBrush(System.Windows.Media.Color.FromArgb(148, 0, 0, 0), System.Windows.Media.Color.FromArgb(184, 0, 0, 0), 90.0));

		private static readonly DropShadowEffect m_A = A(new DropShadowEffect
		{
			BlurRadius = 8.0,
			ShadowDepth = 0.0,
			Opacity = 0.55,
			Color = Colors.Black
		});

		private TimeSpan m_A;

		private b m_g;

		private readonly Popup m_B = new Popup
		{
			AllowsTransparency = true,
			StaysOpen = true,
			Placement = PlacementMode.Relative,
			AllowDrop = false
		};

		private readonly Border m_D = global::b.T.A();

		private bool m_G;

		[CompilerGenerated]
		private Action<string?>? m_A;

		public bool ShowInCapture
		{
			[CompilerGenerated]
			get
			{
				return this.m_E;
			}
			[CompilerGenerated]
			set
			{
				this.m_E = flag;
			}
		}

		public bool MusicSettled => this.m_A.Settled;

		private bool LightLook
		{
			get
			{
				if (this.m_c)
				{
					return !this.m_f;
				}
				return false;
			}
		}

		public event Action? SettingsClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<StripGarden>? GardenClicked
		{
			[CompilerGenerated]
			add
			{
				Action<StripGarden> action = this.m_A;
				Action<StripGarden> action2;
				do
				{
					action2 = action;
					Action<StripGarden> value2 = (Action<StripGarden>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<StripGarden> action = this.m_A;
				Action<StripGarden> action2;
				do
				{
					action2 = action;
					Action<StripGarden> value2 = (Action<StripGarden>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? UpdateClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? UpdateLater
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_B;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_B;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? BluetoothSettingsClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? ChooseBatteriesClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? ClipboardClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_c;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_c;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? ScreenshotClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_D;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_D;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? RecordClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_d;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_d;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? NoteClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_E;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_E, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_E;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_E, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? HubClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_e;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_e, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_e;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_e, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? PhoneClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_F;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_F, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_F;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_F, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? WaterClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_f;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_f, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_f;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_f, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? LyricsClicked
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_G;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_G, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_G;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_G, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<string?>? ToolsClicked
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.m_A;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.m_A;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		private void A()
		{
			this.m_A = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajS(), delegate
			{
				this.m_A?.Invoke();
			});
			this.m_A.Tip = (Text: global::a.A.TopBar_Settings, Keys: null);
			this.m_a = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajs(), delegate
			{
				this.m_A?.Invoke(this.m_A);
			});
			this.m_a.Icon.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)this.m_A,
					(Transform)this.m_A
				}
			};
			((Canvas)((Viewbox)this.m_a.Face.Children[0]).Child).Children.Add(this.m_A);
			this.m_a.RenderTransform = this.m_A;
			Viewbox element = new Viewbox
			{
				Width = 14.0,
				Height = 14.0,
				Child = new Canvas
				{
					Width = 24.0,
					Height = 24.0,
					Children = { (UIElement)this.m_a }
				}
			};
			this.m_A.Children.Add(element);
			this.m_A.Children.Add(this.m_A);
			this.m_A.Children.Add(this.m_A);
			this.m_A.Children.Add(this.m_A);
			this.m_A.SizeChanged += delegate(object P_0, SizeChangedEventArgs P_1)
			{
				this.m_A.Clip = new RectangleGeometry(new Rect(P_1.NewSize), 11.0, 11.0);
			};
			this.m_A.Content = this.m_A;
			this.m_A.RenderTransform = this.m_a;
			this.m_B = new b(this.m_A, this.m_A);
			this.m_A.Click += delegate
			{
				a(false);
				ChipState chipState = this.m_A;
				if ((chipState == ChipState.Ready || chipState == ChipState.Failed) ? true : false)
				{
					this.m_a?.Invoke();
				}
			};
			this.m_A.MouseEnter += delegate
			{
				this.m_a = true;
				b();
				D();
			};
			this.m_A.MouseLeave += delegate
			{
				bool flag = (this.m_B.Hovered = false);
				this.m_a = flag;
				b();
				A(1.0);
				a(false);
			};
			this.m_A.PreviewMouseLeftButtonDown += delegate
			{
				A(0.96);
			};
			this.m_A.PreviewMouseLeftButtonUp += delegate
			{
				A(1.0);
			};
			this.m_A.SizeChanged += delegate
			{
				C();
			};
			this.m_A.Children.Add(this.m_A);
			Canvas.SetTop(this.m_A, 7.5);
		}

		private void A(s P_0, s? before)
		{
			this.m_A = P_0.Garden;
			Button button = this.m_a.Button;
			StripGarden garden = P_0.Garden;
			bool flag = (uint)(garden - 2) <= 1u;
			button.Visibility = A(flag);
			bool flag2 = P_0.Garden == StripGarden.New;
			this.m_A.Visibility = A(flag2);
			ScaleTransform scaleTransform = this.m_A;
			double scaleX = (this.m_A.ScaleY = (flag2 ? 0.88 : 1.0));
			scaleTransform.ScaleX = scaleX;
			TranslateTransform translateTransform = this.m_A;
			TranslateTransform translateTransform2 = this.m_A;
			if (!flag2)
			{
				translateTransform.X = 0.0;
				translateTransform2.Y = 0.0;
			}
			else
			{
				scaleX = -1.6;
				double num2 = 1.9;
				translateTransform.X = scaleX;
				translateTransform2.Y = num2;
			}
			this.m_a.Resting = P_0.Garden == StripGarden.Off;
			this.m_a.Tip = (Text: flag2 ? global::a.A.TopBar_GardenNew : global::a.A.TopBar_GardenOff, Keys: null);
			AutomationProperties.SetName(this.m_a.Button, this.m_a.Tip.Text);
			AutomationProperties.SetName(this.m_A.Button, this.m_A.Tip.Text);
			if ((object)before != null)
			{
				garden = before.Garden;
				if ((uint)(garden - 2) <= 1u)
				{
					flag = true;
					goto IL_0174;
				}
			}
			flag = false;
			goto IL_0174;
			IL_0174:
			if (flag && P_0.Garden == StripGarden.On)
			{
				A((FrameworkElement)this.m_F.Button);
			}
			int num3;
			if (P_0.UpdateVersion != null)
			{
				if (!P_0.UpdateFailed)
				{
					int? updateProgress = P_0.UpdateProgress;
					num3 = ((updateProgress.HasValue && updateProgress.GetValueOrDefault() >= 100) ? 3 : ((!P_0.UpdateProgress.HasValue) ? 1 : 2));
				}
				else
				{
					num3 = 4;
				}
			}
			else
			{
				num3 = 0;
			}
			ChipState chipState = (ChipState)num3;
			bool num4 = this.m_A == ChipState.None && chipState != ChipState.None;
			bool flag3 = this.m_A != ChipState.None && chipState == ChipState.None;
			this.m_A = chipState;
			this.m_a = P_0.UpdateVersion ?? this.m_a;
			this.m_A = Math.Clamp(P_0.UpdateProgress.GetValueOrDefault(), 0, 100);
			a();
			if (num4)
			{
				this.m_A.Visibility = Visibility.Visible;
				A((FrameworkElement)this.m_A);
			}
			else if (flag3)
			{
				c();
			}
		}

		private void a()
		{
			if (this.m_A == ChipState.None)
			{
				return;
			}
			TextBlock textBlock = this.m_A;
			textBlock.Text = this.m_A switch
			{
				ChipState.Downloading => global::a.A.A(global::a.A.TopBar_UpdateDownloading, this.m_A), 
				ChipState.Installing => global::a.A.TopBar_UpdateInstalling, 
				ChipState.Failed => global::a.A.A(global::a.A.TopBar_UpdateRetry, this.m_a), 
				_ => global::a.A.A(global::a.A.TopBar_UpdateChip, this.m_a), 
			};
			Path path = this.m_a;
			path.Data = Geometry.Parse(this.m_A switch
			{
				ChipState.Installing => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajT(), 
				ChipState.Failed => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajt(), 
				_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajU(), 
			});
			this.m_a.StrokeThickness = ((this.m_A == ChipState.Installing) ? 2.6 : 2.4);
			Motion.WhileVisible(this.m_a, null, null);
			if (this.m_A == ChipState.Installing && Motion.Enabled)
			{
				Motion.WhileVisible(this.m_a, delegate
				{
					this.m_A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, Motion.Ms(900.0))
					{
						RepeatBehavior = RepeatBehavior.Forever
					}));
				}, delegate
				{
					this.m_A.BeginAnimation(RotateTransform.AngleProperty, null);
				});
			}
			else
			{
				this.m_A.BeginAnimation(RotateTransform.AngleProperty, null);
			}
			Border border = this.m_A;
			ChipState chipState = this.m_A;
			bool flag = (uint)(chipState - 2) <= 1u;
			border.Visibility = A(flag);
			this.m_A.Width = ((this.m_A == ChipState.Installing) ? 1.0 : ((double)this.m_A / 100.0)) * Math.Max(0.0, this.m_A.ActualWidth);
			AutomationProperties.SetName(this.m_A, this.m_A.Text);
			Button button = this.m_A;
			chipState = this.m_A;
			flag = ((chipState == ChipState.Ready || chipState == ChipState.Failed) ? true : false);
			button.ContextMenu = (flag ? B() : null);
			b();
			C();
		}

		private ContextMenu B()
		{
			MenuItem menuItem = new MenuItem
			{
				Header = ((this.m_A == ChipState.Failed) ? global::a.A.TopBar_UpdateTryAgain : global::a.A.TopBar_UpdateNow)
			};
			menuItem.Click += delegate
			{
				this.m_a?.Invoke();
			};
			MenuItem menuItem2 = new MenuItem
			{
				Header = global::a.A.TopBar_UpdateLater
			};
			menuItem2.Click += delegate
			{
				this.m_B?.Invoke();
			};
			MenuItem newItem = new MenuItem
			{
				Header = global::a.A.TopBar_UpdateLaterNote,
				IsEnabled = false,
				FontSize = 11.5
			};
			return new ContextMenu
			{
				Items = 
				{
					(object)menuItem,
					(object)menuItem2,
					(object)new Separator(),
					(object)newItem
				}
			};
		}

		private void b()
		{
			bool flag = this.m_A == ChipState.Failed;
			System.Windows.Media.Color color = (flag ? System.Windows.Media.Color.FromRgb(byte.MaxValue, 168, 38) : (LightLook ? System.Windows.Media.Color.FromRgb(36, 87, 197) : System.Windows.Media.Color.FromRgb(47, 98, 224)));
			bool flag2 = this.m_a;
			if (flag2)
			{
				ChipState chipState = this.m_A;
				bool flag3 = ((chipState == ChipState.Ready || chipState == ChipState.Failed) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				color = System.Windows.Media.Color.FromRgb((byte)((double)(int)color.R + (double)(255 - color.R) * 0.1), (byte)((double)(int)color.G + (double)(255 - color.G) * 0.1), (byte)((double)(int)color.B + (double)(255 - color.B) * 0.1));
			}
			this.m_A.Background = new SolidColorBrush(color);
			SolidColorBrush solidColorBrush = new SolidColorBrush(flag ? System.Windows.Media.Color.FromRgb(29, 29, 31) : Colors.White);
			this.m_A.Foreground = solidColorBrush;
			this.m_a.Stroke = solidColorBrush;
		}

		private void C()
		{
			if (this.m_A != ChipState.None || this.m_A.Visibility == Visibility.Visible)
			{
				double num = ((this.m_a.ActualWidth > 0.0) ? this.m_a.ActualWidth : base.ActualWidth);
				double num2 = Canvas.GetLeft(this.m_B) + this.m_B.ActualWidth;
				double num3 = 26.0 + A(this.m_A.Text, 12.5, FontWeights.SemiBold) + 10.0;
				bool flag = this.m_B || num - 10.0 - num3 - num2 < 16.0;
				if (flag != this.m_A)
				{
					this.m_A = flag;
					this.m_A.Visibility = A(!flag);
				}
				this.m_A.Margin = (flag ? new Thickness(4.0, 0.0, 4.0, 0.0) : new Thickness(7.0, 0.0, 10.0, 0.0));
				double num4 = (flag ? 22.0 : num3);
				this.m_A.Width = num4;
				Canvas.SetLeft(this.m_A, Math.Round(num - 10.0 - num4));
				this.m_A.Width = ((this.m_A == ChipState.Installing) ? 1.0 : ((double)this.m_A / 100.0)) * num4;
			}
		}

		private void c()
		{
			a(false);
			this.m_A.ContextMenu = null;
			if (!Motion.Enabled)
			{
				this.m_A.Visibility = Visibility.Collapsed;
				return;
			}
			ScaleTransform scaleTransform = new ScaleTransform(1.0, 1.0);
			this.m_A.RenderTransform = scaleTransform;
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(0.85, 150.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(0.85, 150.0));
			DoubleAnimation doubleAnimation = Motion.To(0.0, 150.0);
			doubleAnimation.Completed += delegate
			{
				if (this.m_A == ChipState.None)
				{
					this.m_A.Visibility = Visibility.Collapsed;
					this.m_A.BeginAnimation(UIElement.OpacityProperty, null);
					this.m_A.Opacity = 1.0;
					this.m_A.RenderTransform = this.m_a;
				}
			};
			this.m_A.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		private void A(double P_0)
		{
			this.m_a.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(P_0, 80.0));
			this.m_a.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(P_0, 80.0));
		}

		private void D()
		{
			string item = this.m_A switch
			{
				ChipState.Downloading => global::a.A.A(global::a.A.TopBar_UpdateDownloadingTip, this.m_a, this.m_A), 
				ChipState.Installing => global::a.A.A(global::a.A.TopBar_UpdateInstallingTip, this.m_a), 
				ChipState.Failed => global::a.A.A(global::a.A.TopBar_UpdateFailedTip, this.m_a), 
				_ => global::a.A.A(global::a.A.TopBar_UpdateReadyTip, this.m_a), 
			};
			this.m_B.Tip = (Text: item, Keys: null);
			this.m_B.Hovered = true;
			this.m_f = this.m_B;
			this.m_a.Stop();
			this.m_a.Start();
		}

		private void d()
		{
			this.m_b = new b(new Button
			{
				Template = global::b.S.m_B,
				Height = 26.0,
				Padding = new Thickness(7.0, 0.0, 8.0, 0.0),
				Focusable = false,
				Cursor = Cursors.Hand,
				Content = this.m_a,
				Visibility = Visibility.Collapsed
			}, new Grid());
			A(this.m_b, G);
			this.m_A.PlacementTarget = this.m_a;
			this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(40L), DispatcherPriority.Input, delegate
			{
				H();
			}, base.Dispatcher);
			this.m_A.Stop();
			this.m_A.Closed += delegate
			{
				this.m_A = DateTime.UtcNow;
				this.m_b.Open = false;
				A(this.m_b, true);
			};
			this.m_a.SizeChanged += delegate
			{
				J();
			};
		}

		private a E()
		{
			Path path = new Path
			{
				StrokeThickness = 2.0,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			Viewbox element = new Viewbox
			{
				Width = 16.0,
				Height = 16.0,
				Child = new Canvas
				{
					Width = 24.0,
					Height = 24.0,
					Children = { (UIElement)path }
				}
			};
			Border border = new Border
			{
				HorizontalAlignment = HorizontalAlignment.Left
			};
			TextBlock textBlock = new TextBlock
			{
				FontSize = 9.5,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock.SetValue(Typography.NumeralAlignmentProperty, FontNumeralAlignment.Tabular);
			Border border2 = new Border
			{
				Width = 25.0,
				Height = 12.0,
				CornerRadius = new CornerRadius(4.0),
				Clip = new RectangleGeometry(new Rect(0.0, 0.0, 25.0, 12.0), 4.0, 4.0),
				Child = new Grid
				{
					Children = 
					{
						(UIElement)border,
						(UIElement)textBlock
					}
				}
			};
			Border border3 = new Border
			{
				Width = 1.5,
				Height = 4.0,
				CornerRadius = new CornerRadius(0.0, 1.0, 1.0, 0.0),
				Margin = new Thickness(1.0, 0.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			StackPanel element2 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				Children = 
				{
					(UIElement)border2,
					(UIElement)border3
				}
			};
			return new a(new StackPanel
			{
				Orientation = Orientation.Horizontal,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				Children = 
				{
					(UIElement)element,
					(UIElement)new Border
					{
						Width = 5.0
					},
					(UIElement)element2
				}
			}, path, border, textBlock)
			{
				Body = { border2, border3 }
			};
		}

		public void e()
		{
			if (this.m_A.Count > 0 && !this.m_A.IsOpen)
			{
				g();
			}
		}

		private void a(s P_0, s? before)
		{
			this.m_A = P_0.Batteries ?? Array.Empty<global::B.L>();
			if ((object)before != null && (before.Batteries ?? Array.Empty<global::B.L>()).SequenceEqual(this.m_A))
			{
				if (this.m_A.IsOpen && before.IslandLight != P_0.IslandLight)
				{
					g();
				}
				F();
				return;
			}
			List<global::B.L> A = this.m_A.OrderBy((global::B.L l3) => l3.Percent).ThenBy<global::B.L, string>((global::B.L l3) => l3.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
			foreach (a item in this.m_A.Where(delegate(a a3)
			{
				G g2 = new G();
				g2.A = a3;
				return !g2.A.Leaving && A.All(g2.A);
			}).ToList())
			{
				this.A(item);
			}
			bool flag = this.m_b.Button.Visibility != Visibility.Visible && A.Count > 0;
			for (int num = 0; num < A.Count; num++)
			{
				global::B.L A2 = A[num];
				a a2 = this.m_A.FirstOrDefault((a a3) => a3.Device.Id == A2.Id);
				bool num2 = a2 == null;
				if (a2 == null)
				{
					a2 = E();
					this.m_A.Add(a2);
				}
				else if (a2.Leaving)
				{
					a2.Leaving = false;
					a2.Root.BeginAnimation(UIElement.OpacityProperty, null);
					a2.Root.Opacity = 1.0;
					a2.Root.RenderTransform = null;
				}
				a2.Device = A2;
				a2.Icon.Data = Geometry.Parse(global::B.k.a(A2));
				a2.Text.Text = A2.Percent.ToString(CultureInfo.InvariantCulture);
				a2.Fill.Width = (double)(25 * A2.Percent) / 100.0;
				int num3 = this.m_a.Children.IndexOf(a2.Root);
				if (num3 != num)
				{
					if (num3 >= 0)
					{
						this.m_a.Children.RemoveAt(num3);
					}
					this.m_a.Children.Insert(Math.Min(num, this.m_a.Children.Count), a2.Root);
				}
				if (num2 && (object)before != null && !flag)
				{
					global::b.S.A((FrameworkElement)a2.Root);
				}
			}
			if (A.Count > 0 && !flag && this.m_b.Button.Opacity < 1.0)
			{
				this.m_b.Button.BeginAnimation(UIElement.OpacityProperty, null);
				this.m_b.Button.Opacity = 1.0;
				this.m_b.Button.RenderTransform = this.m_b.Press;
			}
			if (A.Count > 0)
			{
				global::B.L l2 = A[0];
				this.m_b.Tip = (Text: (A.Count == 1) ? global::a.A.A(global::a.A.Battery_One, l2.Name, global::B.k.A(l2)) : global::a.A.A(global::a.A.Battery_Many, A.Count, l2.Name, global::B.k.A(l2)), Keys: null);
				AutomationProperties.SetName(this.m_b.Button, global::a.A.A(global::a.A.Battery_Aria, string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU(), A.Select((global::B.L l3) => global::a.A.A(global::a.A.Battery_AriaDevice, l3.Name, global::B.k.A(l3))))));
				if (flag)
				{
					this.m_b.Button.BeginAnimation(UIElement.OpacityProperty, null);
					this.m_b.Button.Opacity = 1.0;
					this.m_b.Button.RenderTransform = this.m_b.Press;
					this.m_b.Button.Visibility = Visibility.Visible;
					if ((object)before != null)
					{
						global::b.S.A((FrameworkElement)this.m_b.Button);
					}
				}
			}
			if (A.Count == 0)
			{
				this.m_A.IsOpen = false;
			}
			else if (this.m_A.IsOpen)
			{
				g();
			}
			F();
		}

		private void A(a P_0)
		{
			H CS_0024_003C_003E8__locals6 = new H();
			CS_0024_003C_003E8__locals6.A = P_0;
			CS_0024_003C_003E8__locals6.A = this;
			CS_0024_003C_003E8__locals6.A.Leaving = true;
			bool num = this.m_A.All((a a2) => a2.Leaving);
			FrameworkElement frameworkElement = (num ? ((FrameworkElement)this.m_b.Button) : ((FrameworkElement)CS_0024_003C_003E8__locals6.A.Root));
			if (num && this.m_f == this.m_b)
			{
				a(false);
			}
			if (!Motion.Enabled || !frameworkElement.IsVisible)
			{
				CS_0024_003C_003E8__locals6.A();
				return;
			}
			ScaleTransform scaleTransform = (ScaleTransform)(frameworkElement.RenderTransform = new ScaleTransform(1.0, 1.0));
			frameworkElement.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(0.85, 150.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(0.85, 150.0));
			DoubleAnimation doubleAnimation = Motion.To(0.0, 150.0);
			doubleAnimation.Completed += delegate
			{
				CS_0024_003C_003E8__locals6.A();
			};
			frameworkElement.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		private void F()
		{
			List<a> list = (from P_0 in this.m_A
				where !P_0.Leaving
				orderby this.m_a.Children.IndexOf(P_0.Root)
				select P_0).ToList();
			double num = ((this.m_a.ActualWidth > 0.0) ? this.m_a.ActualWidth : base.ActualWidth);
			int num2 = list.Count;
			if (num > 0.0 && list.Count > 1)
			{
				h h2 = default(h);
				h2.a = (from P_0 in this.m_B.Children.OfType<FrameworkElement>()
					where P_0 != this.m_b.Button && P_0.Visibility == Visibility.Visible
					select P_0).Sum((FrameworkElement P_0) => P_0.DesiredSize.Width);
				h2.A = Canvas.GetLeft(this.m_B);
				double num3 = num - 16.0 - ((this.m_A == ChipState.None) ? 0.0 : 32.0);
				while (num2 > 1 && A(num2, ref h2) > num3)
				{
					num2--;
				}
			}
			this.m_B = num2 < list.Count;
			int num4 = 0;
			foreach (a item in this.m_A.OrderBy((a P_0) => this.m_a.Children.IndexOf(P_0.Root)))
			{
				item.Squeezed = !item.Leaving && list.IndexOf(item) >= num2;
				item.Root.Visibility = A(!item.Squeezed);
				item.Root.Margin = new Thickness((num4 > 0 && !item.Squeezed) ? 8.0 : 0.0, 0.0, 0.0, 0.0);
				num4 += ((!item.Squeezed) ? 1 : 0);
			}
		}

		private void f()
		{
			C c2 = this.m_A;
			bool lightLook = LightLook;
			SolidColorBrush A = new SolidColorBrush(global::b.S.A(c2.Icon, (double)(int)c2.Icon.A / 255.0 * (lightLook ? 0.5 : 0.38)));
			SolidColorBrush foreground = new SolidColorBrush(lightLook ? System.Windows.Media.Color.FromRgb(245, 245, 247) : System.Windows.Media.Color.FromRgb(29, 29, 31));
			SolidColorBrush stroke = new SolidColorBrush(this.m_b.Hovered ? c2.Ink : c2.Icon);
			foreach (a item in this.m_A)
			{
				item.Icon.Stroke = stroke;
				item.Body.ForEach(delegate(Border P_0)
				{
					P_0.Background = A;
				});
				item.Fill.Background = new SolidColorBrush(item.Device.Low ? global::B.k.a(!lightLook) : c2.Ink);
				item.Text.Foreground = foreground;
			}
		}

		private void G()
		{
			if (this.m_A.IsOpen || DateTime.UtcNow - this.m_A < TimeSpan.FromMilliseconds(250L))
			{
				this.m_A.IsOpen = false;
			}
			else
			{
				g();
			}
		}

		private void g()
		{
			bool flag = this.m_A?.IslandLight ?? false;
			System.Windows.Media.Color color = (flag ? a(728113) : a(16053493));
			System.Windows.Media.Color color2 = (flag ? a(5991296) : a(10592682));
			System.Windows.Media.Color color3 = (flag ? a(15856888) : System.Windows.Media.Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(new TextBlock
			{
				Text = global::a.A.Battery_MenuTitle,
				FontSize = 12.0,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(color2),
				Margin = new Thickness(10.0, 4.0, 10.0, 4.0)
			});
			foreach (global::B.L item in this.m_A)
			{
				TextBlock textBlock = new TextBlock
				{
					Text = global::B.k.A(item) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx(),
					FontSize = 13.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center,
					Foreground = new SolidColorBrush(item.Low ? global::B.k.B(!flag) : color2)
				};
				textBlock.SetValue(Typography.NumeralAlignmentProperty, FontNumeralAlignment.Tabular);
				DockPanel.SetDock(textBlock, Dock.Right);
				Grid grid = global::B.k.A(item, 30.0, color, !flag);
				grid.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
				DockPanel.SetDock(grid, Dock.Left);
				Border border = new Border
				{
					Height = 44.0,
					CornerRadius = new CornerRadius(9.0),
					Padding = new Thickness(7.0, 0.0, 10.0, 0.0),
					Background = System.Windows.Media.Brushes.Transparent,
					Child = new DockPanel
					{
						LastChildFill = true,
						Children = 
						{
							(UIElement)grid,
							(UIElement)textBlock,
							(UIElement)new TextBlock
							{
								Text = item.Name,
								FontSize = 13.0,
								FontWeight = FontWeights.SemiBold,
								Foreground = new SolidColorBrush(color),
								VerticalAlignment = VerticalAlignment.Center,
								TextTrimming = TextTrimming.CharacterEllipsis,
								Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
							}
						}
					}
				};
				AutomationProperties.SetName(border, global::a.A.A(global::a.A.Battery_AriaDevice, item.Name, global::B.k.A(item)));
				A(border, color3);
				stackPanel.Children.Add(border);
			}
			stackPanel.Children.Add(new Border
			{
				Height = 1.0,
				Margin = new Thickness(8.0, 5.0, 8.0, 5.0),
				Background = new SolidColorBrush(color3)
			});
			stackPanel.Children.Add(A(global::a.A.Battery_MenuBluetooth, color, color3, delegate
			{
				this.m_b?.Invoke();
			}));
			stackPanel.Children.Add(A(global::a.A.Battery_MenuChoose, color, color3, delegate
			{
				this.m_C?.Invoke();
			}));
			Border border2 = new Border
			{
				Width = 280.0,
				CornerRadius = new CornerRadius(14.0),
				Padding = new Thickness(6.0),
				Margin = new Thickness(12.0),
				Background = new SolidColorBrush(flag ? Colors.White : a(2500139)),
				BorderBrush = new SolidColorBrush(flag ? System.Windows.Media.Color.FromArgb(26, 11, 28, 49) : System.Windows.Media.Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				BorderThickness = new Thickness(1.0),
				Effect = new DropShadowEffect
				{
					BlurRadius = 34.0,
					ShadowDepth = 10.0,
					Direction = 270.0,
					Opacity = 0.45,
					Color = Colors.Black
				},
				Child = stackPanel
			};
			TextElement.SetFontFamily(border2, base.FontFamily);
			this.m_A.Child = border2;
			double val = this.m_b.Button.TranslatePoint(new System.Windows.Point(0.0, 0.0), this.m_a).X - 6.0;
			double num = ((this.m_a.ActualWidth > 0.0) ? this.m_a.ActualWidth : base.ActualWidth);
			this.m_A.HorizontalOffset = Math.Max(8.0, Math.Min(val, num - 280.0 - 8.0)) - border2.Margin.Left;
			this.m_A.VerticalOffset = 43.0 - border2.Margin.Top;
			a(false);
			this.m_b.Open = true;
			A(this.m_b, false);
			if (!this.m_A.IsOpen)
			{
				this.m_A.IsOpen = true;
				this.m_b = h();
				this.m_A.Start();
				if (Motion.Enabled)
				{
					TranslateTransform translateTransform = (TranslateTransform)(border2.RenderTransform = new TranslateTransform(0.0, -4.0));
					translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.To(0.0, 160.0, Motion.EaseOut));
					border2.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 160.0, Motion.EaseOut));
				}
			}
		}

		private void H()
		{
			if (!this.m_A.IsOpen || !(this.m_A.Child is FrameworkElement frameworkElement))
			{
				this.m_A.Stop();
				return;
			}
			if ((A(27) & 0x8000) != 0)
			{
				this.m_A.IsOpen = false;
				return;
			}
			bool flag = h();
			if (flag && !this.m_b && A(out var b2) && frameworkElement.IsVisible)
			{
				System.Windows.Point point = frameworkElement.PointToScreen(new System.Windows.Point(0.0, 0.0));
				System.Windows.Point point2 = frameworkElement.PointToScreen(new System.Windows.Point(frameworkElement.ActualWidth, frameworkElement.ActualHeight));
				if ((double)b2.A < point.X || (double)b2.A > point2.X || (double)b2.a < point.Y || (double)b2.a > point2.Y)
				{
					this.m_A.IsOpen = false;
				}
			}
			this.m_b = flag;
		}

		private static bool h()
		{
			if ((A(1) & 0x8000) == 0 && (A(2) & 0x8000) == 0)
			{
				return (A(4) & 0x8000) != 0;
			}
			return true;
		}

		[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
		private static extern short A(int P_0);

		[DllImport("user32.dll", EntryPoint = "GetCursorPos")]
		private static extern bool A(out B P_0);

		private Button A(string P_0, System.Windows.Media.Color P_1, System.Windows.Media.Color P_2, Action P_3)
		{
			Border border = new Border
			{
				Height = 30.0,
				CornerRadius = new CornerRadius(8.0),
				Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
				Background = System.Windows.Media.Brushes.Transparent,
				Child = new TextBlock
				{
					Text = P_0,
					FontSize = 13.0,
					Foreground = new SolidColorBrush(P_1),
					VerticalAlignment = VerticalAlignment.Center
				}
			};
			A(border, P_2);
			Button obj = new Button
			{
				Template = global::b.S.m_a,
				Content = border,
				Focusable = false,
				Cursor = Cursors.Hand
			};
			AutomationProperties.SetName(obj, P_0);
			obj.Click += delegate
			{
				this.m_A.IsOpen = false;
				P_3();
			};
			return obj;
		}

		private static void A(Border P_0, System.Windows.Media.Color P_1)
		{
			P_0.MouseEnter += delegate
			{
				P_0.Background = new SolidColorBrush(P_1);
			};
			P_0.MouseLeave += delegate
			{
				P_0.Background = System.Windows.Media.Brushes.Transparent;
			};
		}

		public S()
		{
			base.Title = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajv();
			base.WindowStyle = WindowStyle.None;
			base.AllowsTransparency = true;
			base.Background = System.Windows.Media.Brushes.Transparent;
			base.ResizeMode = ResizeMode.NoResize;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.Topmost = true;
			base.Focusable = false;
			double left = -32000.0;
			double top = -32000.0;
			double width = 1.0;
			double height = 1.0;
			base.Left = left;
			base.Top = top;
			base.Width = width;
			base.Height = height;
			this.m_C = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajW(), delegate
			{
				this.m_c?.Invoke();
			});
			this.m_c = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajw(), delegate
			{
				this.m_D?.Invoke();
			});
			this.m_D = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajX(), delegate
			{
				this.m_d?.Invoke();
			});
			this.m_d = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajx(), delegate
			{
				this.m_E?.Invoke();
			});
			this.m_E = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajY(), delegate
			{
				this.m_e?.Invoke();
			});
			this.m_e = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajy(), delegate
			{
				this.m_F?.Invoke();
			});
			this.m_D.Stop = new Border
			{
				Width = 9.0,
				Height = 9.0,
				CornerRadius = new CornerRadius(2.0),
				Visibility = Visibility.Collapsed
			};
			this.m_D.Face.Children.Add(this.m_D.Stop);
			this.m_B = new Border
			{
				Height = 14.0,
				MinWidth = 14.0,
				CornerRadius = new CornerRadius(7.0),
				Padding = new Thickness(4.0, 0.0, 4.0, 0.0),
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Visibility = Visibility.Collapsed,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				Child = this.m_a
			};
			this.m_E.Face.Children.Add(this.m_B);
			this.m_E.Face.Children.Add(this.m_B);
			this.m_E.Face.Width = 30.0;
			this.m_E.Face.Height = 26.0;
			this.m_a.StrokeDashCap = PenLineCap.Round;
			this.m_a.StrokeDashArray = new DoubleCollection
			{
				0.0,
				global::b.S.m_F * 2.0
			};
			this.m_a.RenderTransform = new RotateTransform(-90.0, 7.1, 7.1);
			Viewbox content = new Viewbox
			{
				Width = 18.0,
				Height = 18.0,
				Child = new Canvas
				{
					Width = 16.0,
					Height = 16.0,
					Children = 
					{
						(UIElement)this.m_A,
						(UIElement)this.m_a,
						(UIElement)this.m_B
					}
				}
			};
			this.m_F = new b(new Button
			{
				Template = global::b.S.m_B,
				Width = 30.0,
				Height = 26.0,
				Focusable = false,
				Cursor = Cursors.Hand
			}, new Grid());
			this.m_F.Button.Content = content;
			A(this.m_F, delegate
			{
				this.m_f?.Invoke();
			});
			A();
			o();
			d();
			UIElement[] array = new UIElement[13]
			{
				this.m_E.Button,
				this.m_e.Button,
				this.m_C.Button,
				this.m_c.Button,
				this.m_D.Button,
				this.m_d.Button,
				this.m_g.Button,
				this.m_A,
				this.m_F.Button,
				this.m_a.Button,
				this.m_b.Button,
				this.m_a,
				this.m_A.Button
			};
			foreach (UIElement element in array)
			{
				this.m_B.Children.Add(element);
			}
			Canvas.SetTop(this.m_B, 5.5);
			this.m_A.Children.Add(this.m_B);
			this.m_B.SizeChanged += delegate
			{
				J();
			};
			this.m_a.RenderTransform = this.m_a;
			this.m_a.Children.Add(this.m_A);
			this.m_a.Children.Add(this.m_a);
			this.m_a.Children.Add(this.m_c);
			this.m_a.Children.Add(this.m_A.Root);
			this.m_a.Children.Add(this.m_A);
			M();
			base.Content = this.m_a;
			this.m_C.Child = this.m_b;
			this.m_b.Child = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Children = 
				{
					(UIElement)this.m_B,
					(UIElement)this.m_C
				}
			};
			this.m_b.RenderTransform = this.m_B;
			this.m_b.Effect = new DropShadowEffect
			{
				BlurRadius = 18.0,
				ShadowDepth = 4.0,
				Direction = 270.0,
				Opacity = 0.3,
				Color = Colors.Black
			};
			this.m_a.Child = this.m_b;
			this.m_a.PlacementTarget = this.m_a;
			this.m_a = new DispatcherTimer(TimeSpan.FromMilliseconds(500L), DispatcherPriority.Normal, delegate
			{
				l();
			}, base.Dispatcher);
			this.m_a.Stop();
			this.m_B = new DispatcherTimer(TimeSpan.FromSeconds(60L), DispatcherPriority.Background, delegate
			{
				L();
			}, base.Dispatcher);
			this.m_B.Stop();
			SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
			k();
		}

		public void A(System.Drawing.Rectangle P_0, System.Drawing.Rectangle P_1)
		{
			d CS_0024_003C_003E8__locals15 = new d();
			CS_0024_003C_003E8__locals15.A = P_0;
			bool num = !base.IsVisible || this.m_D;
			this.m_D = false;
			bool flag = false;
			if (!base.IsVisible)
			{
				Show();
				flag = true;
			}
			CS_0024_003C_003E8__locals15.A = new WindowInteropHelper(this).Handle;
			if (this.m_A != ShowInCapture)
			{
				this.m_A = ShowInCapture;
				global::b.f.A(CS_0024_003C_003E8__locals15.A, !ShowInCapture);
			}
			if (CS_0024_003C_003E8__locals15.A != this.m_a || flag)
			{
				this.m_a = CS_0024_003C_003E8__locals15.A;
				CS_0024_003C_003E8__locals15.A();
				if (flag)
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, (Action)delegate
					{
						A(CS_0024_003C_003E8__locals15.A, IntPtr.Zero, CS_0024_003C_003E8__locals15.A.X, CS_0024_003C_003E8__locals15.A.Y, CS_0024_003C_003E8__locals15.A.Width, CS_0024_003C_003E8__locals15.A.Height, 20u);
					});
				}
			}
			if (P_1 != this.m_A || CS_0024_003C_003E8__locals15.A.Height != this.m_a || CS_0024_003C_003E8__locals15.A.Y - P_1.Y != this.m_B)
			{
				this.m_A = P_1;
				this.m_a = CS_0024_003C_003E8__locals15.A.Height;
				this.m_B = CS_0024_003C_003E8__locals15.A.Y - P_1.Y;
				L();
			}
			this.m_B.Start();
			if (num)
			{
				j();
			}
		}

		public void A(nint P_0)
		{
			this.m_A = P_0;
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero && P_0 != IntPtr.Zero && A(P_0, 2u) != handle)
			{
				A(handle, P_0, 0, 0, 0, 0, 19u);
			}
		}

		public void I()
		{
			if (!base.IsVisible || this.m_D)
			{
				return;
			}
			this.m_D = true;
			this.m_B.IsOpen = false;
			this.m_B.Stop();
			a(false);
			this.m_A.IsOpen = false;
			if (!Motion.Enabled)
			{
				Hide();
				return;
			}
			foreach (b item in i())
			{
				item.Button.BeginAnimation(UIElement.OpacityProperty, Motion.To(0.0, 120.0));
			}
			DoubleAnimation doubleAnimation = Motion.To(-37.0, 200.0, global::b.S.m_A, 100.0);
			doubleAnimation.Completed += delegate
			{
				if (this.m_D)
				{
					Hide();
				}
			};
			this.m_a.BeginAnimation(TranslateTransform.YProperty, doubleAnimation);
		}

		public void a(double P_0)
		{
			if (!(Math.Abs(P_0 - this.m_f) < 0.25))
			{
				this.m_f = P_0;
				J();
			}
		}

		public void A(s P_0)
		{
			if (P_0 == this.m_A)
			{
				return;
			}
			s s2 = this.m_A;
			this.m_A = P_0;
			this.m_C.Button.Visibility = A(P_0.Clipboard);
			this.m_c.Button.Visibility = A(P_0.Screenshot);
			this.m_D.Button.Visibility = A(P_0.Record || P_0.Recording);
			this.m_d.Button.Visibility = A(P_0.Note);
			this.m_E.Button.Visibility = A(P_0.Hub);
			this.m_e.Button.Visibility = A(P_0.Phone);
			this.m_F.Button.Visibility = A(P_0.Water);
			System.Windows.Shapes.Rectangle rectangle = this.m_A;
			bool flag = P_0.Hub || P_0.Phone || P_0.Clipboard || P_0.Screenshot || P_0.Record || P_0.Recording || P_0.Note;
			if (flag)
			{
				bool flag2 = P_0.Water;
				if (!flag2)
				{
					StripGarden garden = P_0.Garden;
					bool flag3 = (uint)(garden - 2) <= 1u;
					flag2 = flag3;
				}
				int num;
				if (!flag2)
				{
					IReadOnlyList<global::B.L> batteries = P_0.Batteries;
					num = ((batteries != null && batteries.Count > 0) ? 1 : 0);
				}
				else
				{
					num = 1;
				}
				flag = (byte)num != 0;
			}
			rectangle.Visibility = A(flag);
			A(P_0, s2);
			a(P_0, s2);
			this.m_C.Tip = (Text: global::a.A.TopBar_Clipboard, Keys: null);
			this.m_c.Tip = (Text: global::a.A.TopBar_Screenshot, Keys: P_0.ScreenshotKeys);
			this.m_D.Tip = (P_0.Recording ? (Text: global::a.A.TopBar_StopRecording, Keys: null) : (Text: global::a.A.TopBar_Record, Keys: P_0.RecordKeys));
			this.m_g.Tip = (Text: global::a.A.Tools_BarTip, Keys: null);
			AutomationProperties.SetName(this.m_g.Button, global::a.A.Tools_Title);
			this.m_d.Tip = (Text: global::a.A.TopBar_NewNote, Keys: null);
			this.m_e.Tip = (Text: global::a.A.Phone_Title, Keys: null);
			this.m_D.Icon.Visibility = A(!P_0.Recording);
			this.m_D.Stop.Visibility = A(P_0.Recording);
			this.m_D.Washed = P_0.Recording;
			int num2 = ((!P_0.HubOpen) ? P_0.Waiting : 0);
			b b2 = this.m_E;
			b2.Tip = (Text: num2 switch
			{
				0 => global::a.A.TopBar_SendReceive, 
				1 => global::a.A.TopBar_FileWaiting, 
				_ => global::a.A.A(global::a.A.TopBar_FilesWaiting, num2), 
			}, Keys: null);
			A(num2, ((object)s2 != null) ? ((!s2.HubOpen) ? s2.Waiting : 0) : 0);
			B(P_0, s2);
			b[] array = new b[7] { this.m_C, this.m_c, this.m_D, this.m_d, this.m_E, this.m_e, this.m_F };
			foreach (b b3 in array)
			{
				Button button = b3.Button;
				string item = b3.Tip.Keys;
				AutomationProperties.SetName(button, (item != null) ? (b3.Tip.Text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cj() + item + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CK()) : b3.Tip.Text);
			}
			b b4 = this.m_f;
			if (b4 != null)
			{
				A(b4);
			}
			k();
		}

		protected override void OnSourceInitialized(EventArgs e)
		{
			base.OnSourceInitialized(e);
			nint handle = new WindowInteropHelper(this).Handle;
			global::b.f.A(handle, false, false);
			this.m_A = ShowInCapture;
			global::b.f.A(handle, !ShowInCapture);
			HwndSource.FromHwnd(handle)?.AddHook(A);
		}

		private nint A(nint P_0, int P_1, nint P_2, nint P_3, ref bool P_4)
		{
			if (P_1 == 70 && this.m_A != IntPtr.Zero)
			{
				c structure = Marshal.PtrToStructure<c>(P_3);
				if ((structure.A & 4) == 0 && structure.a != this.m_A)
				{
					structure.a = this.m_A;
					Marshal.StructureToPtr(structure, P_3, fDeleteOld: false);
				}
			}
			return IntPtr.Zero;
		}

		protected override void OnClosed(EventArgs e)
		{
			SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
			this.m_B.Stop();
			this.m_a.Stop();
			this.m_a.IsOpen = false;
			this.m_B.IsOpen = false;
			this.m_A.IsOpen = false;
			base.OnClosed(e);
		}

		private static Visibility A(bool P_0)
		{
			if (!P_0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}

		private IEnumerable<b> i()
		{
			return new b[11]
			{
				this.m_E, this.m_e, this.m_F, this.m_a, this.m_b, this.m_C, this.m_c, this.m_D, this.m_d, this.m_g,
				this.m_A
			}.Where((b P_0) => P_0.Button.Visibility == Visibility.Visible);
		}

		private void J()
		{
			A(this.m_B);
			Canvas.SetLeft(this.m_B, Math.Round(this.m_f + 174.0));
			F();
			n();
			C();
		}

		private static void A(StackPanel P_0)
		{
			List<FrameworkElement> list = (from frameworkElement in P_0.Children.OfType<FrameworkElement>()
				where frameworkElement.Visibility == Visibility.Visible
				select frameworkElement).ToList();
			foreach (FrameworkElement item in list)
			{
				int num = ((item != list[list.Count - 1]) ? 2 : 0);
				item.Margin = ((item is System.Windows.Shapes.Rectangle) ? new Thickness(5.0, 0.0, 5 + num, 0.0) : new Thickness(0.0, 0.0, num, 0.0));
			}
		}

		private void j()
		{
			this.m_a.BeginAnimation(TranslateTransform.YProperty, null);
			if (!Motion.Enabled)
			{
				this.m_a.Y = 0.0;
				{
					foreach (b item2 in i())
					{
						item2.Button.BeginAnimation(UIElement.OpacityProperty, null);
						item2.Button.Opacity = 1.0;
					}
					return;
				}
			}
			this.m_a.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-37.0, 0.0, 260.0, Motion.EaseOut));
			A(from P_0 in this.m_B.Children.OfType<UIElement>().SelectMany((UIElement P_0) => (!(P_0 is StackPanel stackPanel)) ? ((!(P_0 is Button item)) ? Enumerable.Empty<Button>() : new global::A.f<Button>(item)) : stackPanel.Children.OfType<Button>())
				where P_0.Visibility == Visibility.Visible
				select P_0, -8.0);
		}

		private static void A(IEnumerable<Button> P_0, double P_1)
		{
			double num = 120.0;
			foreach (Button item in P_0)
			{
				TranslateTransform translateTransform = new TranslateTransform(P_1, 0.0);
				item.RenderTransform = new TransformGroup
				{
					Children = 
					{
						(Transform)((b)item.Tag).Press,
						(Transform)translateTransform
					}
				};
				item.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 220.0, Motion.EaseOut, num));
				translateTransform.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(P_1, 0.0, 220.0, Motion.EaseOut, num));
				num += 30.0;
			}
		}

		private b A(string P_0, Action P_1)
		{
			Path path = new Path
			{
				Data = Geometry.Parse(P_0),
				StrokeThickness = 2.0,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			};
			Viewbox element = new Viewbox
			{
				Width = 16.0,
				Height = 16.0,
				Child = new Canvas
				{
					Width = 24.0,
					Height = 24.0,
					Children = { (UIElement)path }
				}
			};
			Grid grid = new Grid
			{
				Children = { (UIElement)element }
			};
			b b2 = new b(new Button
			{
				Template = global::b.S.m_B,
				Width = 30.0,
				Height = 26.0,
				Focusable = false,
				Cursor = Cursors.Hand,
				Content = grid
			}, grid)
			{
				Icon = path
			};
			A(b2, P_1);
			return b2;
		}

		private void A(b P_0, Action P_1)
		{
			Button button = P_0.Button;
			button.Tag = P_0;
			button.Background = P_0.Fill;
			button.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
			button.RenderTransform = P_0.Press;
			button.MouseEnter += delegate
			{
				P_0.Hovered = true;
				A(P_0, true);
				this.m_f = P_0;
				a(true);
				this.m_a.Stop();
				this.m_a.Start();
			};
			button.MouseLeave += delegate
			{
				b obj = P_0;
				bool hovered = (P_0.Pressed = false);
				obj.Hovered = hovered;
				A(P_0, true);
				A(P_0, 1.0);
				if (this.m_f == P_0)
				{
					a(false);
				}
			};
			button.PreviewMouseLeftButtonDown += delegate
			{
				P_0.Pressed = true;
				A(P_0, false);
				A(P_0, 0.94);
			};
			button.PreviewMouseLeftButtonUp += delegate
			{
				P_0.Pressed = false;
				A(P_0, false);
				A(P_0, 1.0);
			};
			button.Click += delegate
			{
				a(false);
				P_1();
			};
		}

		private static void A(b P_0, double P_1)
		{
			P_0.Press.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(P_1, 80.0));
			P_0.Press.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(P_1, 80.0));
		}

		private void A(int P_0, int P_1)
		{
			this.m_B.Visibility = A(P_0 == 1);
			this.m_B.Visibility = A(P_0 > 1);
			this.m_a.Text = ((P_0 > 9) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajZ() : P_0.ToString(CultureInfo.CurrentCulture));
			if ((P_0 > 0 && P_1 == 0) || (P_0 > 1 && P_1 == 1))
			{
				A((P_0 == 1) ? ((FrameworkElement)this.m_B) : ((FrameworkElement)this.m_B));
			}
		}

		private static void A(FrameworkElement P_0)
		{
			if (Motion.Enabled)
			{
				ScaleTransform scaleTransform = (ScaleTransform)(P_0.RenderTransform = new ScaleTransform(0.4, 0.4));
				CubicBezierEase ease = A(new CubicBezierEase(0.34, 1.56, 0.64, 1.0));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.4, 1.0, 300.0, ease));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.4, 1.0, 300.0, ease));
				P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 300.0, ease));
			}
		}

		private void B(s P_0, s? before)
		{
			CultureInfo cultureInfo = global::a.A.Culture ?? CultureInfo.CurrentCulture;
			string text = ((double)P_0.WaterMl / 1000.0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajz(), cultureInfo);
			string text2 = ((double)P_0.GoalMl / 1000.0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajz(), cultureInfo);
			bool flag = P_0.GoalMl > 0 && P_0.WaterMl >= P_0.GoalMl;
			this.m_A.Text = text;
			this.m_a.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afb() + text2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFI();
			this.m_F.Tip = (Text: flag ? global::a.A.A(global::a.A.TopBar_WaterDone, text, text2) : global::a.A.A(global::a.A.TopBar_Water, text, text2), Keys: null);
			AutomationProperties.SetHelpText(this.m_F.Button, global::a.A.A(global::a.A.TopBar_WaterLog, P_0.CupMl));
			double num = ((P_0.GoalMl > 0) ? Math.Min(1.0, (double)P_0.WaterMl / (double)P_0.GoalMl) : 0.0);
			this.m_C = flag;
			this.m_a.Visibility = A(num > 0.0);
			this.m_a.StrokeDashArray = new DoubleCollection
			{
				global::b.S.m_F,
				global::b.S.m_F
			};
			double num2 = global::b.S.m_F * (1.0 - num);
			bool flag2 = (object)before != null && before.WaterMl != P_0.WaterMl;
			this.m_a.BeginAnimation(Shape.StrokeDashOffsetProperty, flag2 ? Motion.To(num2, 400.0, Motion.EaseOut) : null);
			if (!flag2)
			{
				this.m_a.StrokeDashOffset = num2;
			}
		}

		private static System.Windows.Media.Color A(double P_0, byte P_1, byte P_2, byte P_3)
		{
			return System.Windows.Media.Color.FromArgb((byte)Math.Round(P_0 * 255.0), P_1, P_2, P_3);
		}

		private static System.Windows.Media.Color a(int P_0)
		{
			return System.Windows.Media.Color.FromRgb((byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0);
		}

		private static System.Windows.Media.Color A(System.Windows.Media.Color P_0, double P_1)
		{
			return System.Windows.Media.Color.FromArgb((byte)Math.Round(P_1 * 255.0), P_0.R, P_0.G, P_0.B);
		}

		private static Ellipse K()
		{
			Ellipse obj = new Ellipse
			{
				Width = 14.2,
				Height = 14.2,
				StrokeThickness = 2.2
			};
			Canvas.SetLeft(obj, 0.9);
			Canvas.SetTop(obj, 0.9);
			return obj;
		}

		private void k()
		{
			C c2 = this.m_A;
			this.m_a.Background = new SolidColorBrush(this.m_d ? c2.Tint : A(c2.Tint, LightLook ? 0.72 : 0.55));
			this.m_a.BorderBrush = new SolidColorBrush(c2.Edge);
			b[] array = new b[11]
			{
				this.m_C, this.m_c, this.m_D, this.m_d, this.m_E, this.m_e, this.m_F, this.m_a, this.m_b, this.m_g,
				this.m_A
			};
			foreach (b b2 in array)
			{
				A(b2, false);
			}
			b();
			f();
			this.m_D.Stop.Background = new SolidColorBrush(c2.Rec);
			this.m_B.Fill = new SolidColorBrush(c2.Badge);
			this.m_B.Background = new SolidColorBrush(c2.Badge);
			this.m_a.Foreground = new SolidColorBrush(c2.BadgeInk);
			bool flag = this.m_C;
			this.m_A.Stroke = new SolidColorBrush(c2.Track);
			this.m_a.Stroke = new SolidColorBrush(flag ? c2.Ok : c2.Sky);
			this.m_B.Fill = new SolidColorBrush(flag ? c2.Ok : c2.Sky);
			this.m_A.Foreground = new SolidColorBrush(flag ? c2.Ok : c2.Ink);
			this.m_a.Foreground = new SolidColorBrush(flag ? c2.Ok : c2.Muted);
			m();
		}

		private void A(b P_0, bool P_1)
		{
			C c2 = this.m_A;
			System.Windows.Media.Color color = ((P_0.Pressed || (P_0 == this.m_g && P_0.Open)) ? c2.Press : ((P_0.Hovered || P_0.Open) ? c2.Hover : (P_0.Washed ? A(c2.Rec, 0.22) : Colors.Transparent)));
			P_0.Fill.BeginAnimation(SolidColorBrush.ColorProperty, (P_1 && Motion.Enabled) ? new ColorAnimation(color, Motion.Ms(120.0)) : null);
			if (!P_1 || !Motion.Enabled)
			{
				P_0.Fill.Color = color;
			}
			P_0.Icon.Stroke = new SolidColorBrush(P_0.Hovered ? c2.Ink : c2.Icon);
			P_0.Face.Opacity = ((!P_0.Resting) ? 1.0 : (P_0.Hovered ? 0.8 : 0.55));
			if (P_0 == this.m_a)
			{
				this.m_A.Stroke = P_0.Icon.Stroke;
			}
			if (P_0 == this.m_b)
			{
				f();
			}
		}

		private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			UserPreferenceCategory category = e.Category;
			if ((uint)(category - 3) <= 1u)
			{
				base.Dispatcher.BeginInvoke(new Action(L));
			}
		}

		private void L()
		{
			if (!this.m_A.IsEmpty)
			{
				if (!base.IsVisible)
				{
					this.m_A = default(System.Drawing.Rectangle);
					return;
				}
				v v2 = global::b.W.A(this.m_A, this.m_B, this.m_a);
				this.m_A.Source = v2?.Picture;
				this.m_d = (object)v2 != null;
				bool flag = (((object)v2 == null) ? this.m_c : global::b.W.A(v2.Luminance, this.m_c));
				this.m_c = flag;
				this.m_A = (LightLook ? global::b.S.C.a : global::b.S.C.A);
				k();
			}
		}

		private void l()
		{
			this.m_a.Stop();
			b b2 = this.m_f;
			if (b2 != null && b2.Hovered)
			{
				A(b2);
				bool flag = this.m_A?.IslandLight ?? false;
				this.m_b.Background = new SolidColorBrush(flag ? Colors.White : a(2500139));
				this.m_b.BorderBrush = new SolidColorBrush(flag ? System.Windows.Media.Color.FromArgb(26, 11, 28, 49) : System.Windows.Media.Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				TextBlock textBlock = this.m_B;
				System.Windows.Media.Brush foreground = (this.m_b.Foreground = new SolidColorBrush(flag ? a(728113) : a(16053493)));
				textBlock.Foreground = foreground;
				this.m_C.Background = new SolidColorBrush(flag ? a(15659767) : System.Windows.Media.Color.FromArgb(31, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				TextElement.SetFontFamily(this.m_b, base.FontFamily);
				this.m_b.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
				double num = b2.Button.TranslatePoint(new System.Windows.Point(b2.Button.ActualWidth / 2.0, 0.0), this.m_a).X;
				this.m_a.HorizontalOffset = ((b2 == this.m_G) ? (this.m_f - 174.0 - this.m_b.DesiredSize.Width + this.m_b.Margin.Right) : ((b2 == this.m_B) ? (Canvas.GetLeft(this.m_A) + this.m_A.ActualWidth - this.m_b.DesiredSize.Width + this.m_b.Margin.Right) : (num - this.m_b.DesiredSize.Width / 2.0)));
				this.m_a.VerticalOffset = 43.0 - this.m_b.Margin.Top;
				this.m_a.IsOpen = true;
				this.m_b.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 120.0));
				this.m_B.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(-3.0, 0.0, 120.0));
			}
		}

		private void A(b P_0)
		{
			this.m_B.Text = P_0.Tip.Text;
			this.m_b.Text = P_0.Tip.Keys ?? string.Empty;
			this.m_C.Visibility = A(!string.IsNullOrEmpty(P_0.Tip.Keys));
		}

		private void a(bool P_0 = false)
		{
			this.m_a.Stop();
			this.m_a.IsOpen = false;
			if (!P_0)
			{
				this.m_f = null;
			}
		}

		private static T A<T>(T P_0) where T : Freezable
		{
			P_0.Freeze();
			return P_0;
		}

		[DllImport("user32.dll", EntryPoint = "GetWindow")]
		private static extern nint A(nint P_0, uint P_1);

		[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
		private static extern bool A(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

		private void M()
		{
			this.m_A.Root.HorizontalAlignment = HorizontalAlignment.Left;
			this.m_a.SizeChanged += delegate
			{
				n();
			};
			Ellipse[] array = this.m_A;
			foreach (Ellipse ellipse in array)
			{
				double width = (ellipse.Height = 5.0);
				ellipse.Width = width;
				ellipse.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
				this.m_c.Children.Add(ellipse);
			}
			this.m_A[^1].Margin = new Thickness(0.0);
			this.m_c.Children.Insert(0, this.m_C);
			this.m_B.Children.Add(this.m_b);
			this.m_B.Children.Add(this.m_C);
			this.m_B.Children.Add(this.m_c);
			Button button = new Button
			{
				Template = global::b.S.m_B,
				Height = 37.0,
				Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
				Focusable = false,
				Cursor = Cursors.Hand,
				Content = this.m_B,
				Visibility = Visibility.Collapsed
			};
			this.m_G = new b(button, this.m_B)
			{
				Tip = (Text: global::a.A.TopBar_OpenLyrics, Keys: null)
			};
			A(this.m_G, delegate
			{
				this.m_G?.Invoke();
			});
			Canvas.SetTop(button, 0.0);
			this.m_A.Children.Add(button);
			button.SizeChanged += delegate
			{
				n();
			};
		}

		public void A(string theme, (System.Windows.Media.Color A, System.Windows.Media.Color B) cover)
		{
			this.m_B = theme;
			this.m_A = cover;
			m();
		}

		public void A(double P_0, global::B.I P_1, StripPlay P_2, bool P_3, double P_4)
		{
			this.m_A.NotchWidth = P_4;
			this.m_A.Lyrics = N();
			this.m_A.A(P_0, P_1, P_2, P_3);
			bool flag = this.m_B != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl() && P_2 != StripPlay.Stopped;
			this.m_c.Opacity = Math.Min(1.0, this.m_A.Root.Opacity / 0.85);
			if (flag != this.m_f)
			{
				this.m_f = flag;
				this.m_A = (LightLook ? global::b.S.C.a : global::b.S.C.A);
				k();
			}
		}

		public void A(bool P_0, p P_1, bool P_2)
		{
			if (P_0 != this.m_e)
			{
				this.m_e = P_0;
				this.m_G.Button.Visibility = A(P_0);
				this.m_G.Button.BeginAnimation(UIElement.OpacityProperty, P_0 ? Motion.FromTo(0.0, 1.0, 260.0, Motion.EaseOut) : null);
				n();
			}
			if (!P_0)
			{
				this.m_b = null;
				return;
			}
			this.m_B.Opacity = (P_2 ? 0.6 : 1.0);
			A(P_1);
		}

		private void m()
		{
			this.m_c.Background = (this.m_d ? global::b.S.m_A : global::b.S.m_a);
			if (this.m_G != null)
			{
				C c2 = this.m_A;
				O o2 = (LightLook ? new O(System.Windows.Media.Color.FromRgb(36, 87, 197), A(this.m_A.A), A(this.m_A.B), System.Windows.Media.Color.FromRgb(199, 122, 0), System.Windows.Media.Color.FromRgb(109, 63, 224), System.Windows.Media.Color.FromRgb(36, 87, 197), 0.85) : new O(System.Windows.Media.Color.FromRgb(159, 192, byte.MaxValue), this.m_A.A, this.m_A.B, System.Windows.Media.Color.FromRgb(byte.MaxValue, 231, 163), Colors.White, System.Windows.Media.Color.FromRgb(234, 241, byte.MaxValue), 1.0));
				this.m_A.A(this.m_B, o2);
				System.Windows.Shapes.Rectangle rectangle = this.m_A;
				System.Windows.Media.Brush fill = (this.m_a.Fill = new SolidColorBrush(c2.Muted));
				rectangle.Fill = fill;
				SolidColorBrush value = new SolidColorBrush(c2.Ink);
				TextElement.SetForeground(this.m_b, value);
				TextElement.SetForeground(this.m_C, value);
				this.m_C.Foreground = new SolidColorBrush(c2.Muted);
				this.m_B.Effect = ((this.m_B == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()) ? global::b.S.m_A : null);
				Ellipse[] array = this.m_A;
				for (int num = 0; num < array.Length; num++)
				{
					array[num].Fill = new SolidColorBrush(c2.Ink);
				}
				A(this.m_G, false);
			}
		}

		private (double Left, double Right)? N()
		{
			Button button = this.m_G.Button;
			double left = Canvas.GetLeft(button);
			if (!this.m_e || double.IsNaN(left) || !(button.ActualWidth > 16.0))
			{
				return null;
			}
			return (left + 8.0, left + button.ActualWidth - 8.0);
		}

		private static System.Windows.Media.Color A(System.Windows.Media.Color P_0)
		{
			return System.Windows.Media.Color.FromRgb((byte)((double)(int)P_0.R * 0.62), (byte)((double)(int)P_0.G * 0.62), (byte)((double)(int)P_0.B * 0.62));
		}

		private void n()
		{
			if (this.m_G != null)
			{
				this.m_A.A((this.m_a.ActualWidth > 0.0) ? this.m_a.ActualWidth : base.ActualWidth, this.m_f);
				this.m_h = Math.Max(80.0, Math.Min(560.0, this.m_f - 190.0));
				StackPanel stackPanel = this.m_b;
				double maxWidth = (this.m_C.MaxWidth = this.m_h);
				stackPanel.MaxWidth = maxWidth;
				Button button = this.m_G.Button;
				Canvas.SetLeft(button, Math.Round(this.m_f - 174.0 + 8.0 - button.ActualWidth));
			}
		}

		private void A(p P_0)
		{
			string text = P_0.Text;
			double num = 14.0;
			if (text != null)
			{
				double num2 = this.m_h;
				if (this.A(text, 14.0) > num2)
				{
					num = 12.5;
					if (this.A(text, 12.5) > num2)
					{
						(string First, string Second) tuple = global::b.Q.A(text);
						string item = tuple.First;
						string item2 = tuple.Second;
						TimeSpan timeSpan = P_0.Start + TimeSpan.FromTicks((P_0.End - P_0.Start).Ticks / 2);
						text = ((this.m_A < timeSpan) ? item : item2);
					}
				}
			}
			this.m_c.Visibility = global::b.S.A(text == null && P_0.Dots >= 0);
			for (int num3 = 0; num3 < this.m_A.Length; num3++)
			{
				this.m_A[num3].Opacity = ((num3 < P_0.Dots) ? 0.9 : 0.25);
			}
			string text2 = text ?? string.Empty;
			if (text2 == this.m_b)
			{
				return;
			}
			this.m_b = text2;
			AutomationProperties.SetName(this.m_G.Button, global::a.A.A(global::a.A.TopBar_LyricsName, text2));
			StackPanel stackPanel3;
			StackPanel A;
			if (!this.m_F)
			{
				StackPanel stackPanel = this.m_b;
				StackPanel stackPanel2 = this.m_C;
				stackPanel3 = stackPanel2;
				A = stackPanel;
			}
			else
			{
				StackPanel stackPanel2 = this.m_C;
				StackPanel stackPanel = this.m_b;
				stackPanel3 = stackPanel;
				A = stackPanel2;
			}
			this.m_F = !this.m_F;
			List<TextBlock> list = global::b.S.A(stackPanel3, text2, num);
			A.Tag = null;
			stackPanel3.Tag = text2;
			if (!Motion.Enabled)
			{
				A.BeginAnimation(UIElement.OpacityProperty, null);
				A.Opacity = 0.0;
				A.Children.Clear();
				stackPanel3.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 150.0));
				return;
			}
			DoubleAnimation doubleAnimation = Motion.To(0.0, 160.0);
			doubleAnimation.Completed += delegate
			{
				if (A.Tag == null)
				{
					A.Children.Clear();
				}
			};
			A.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
			((TranslateTransform)A.RenderTransform).BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(0.0, -6.0, 160.0));
			stackPanel3.BeginAnimation(UIElement.OpacityProperty, null);
			stackPanel3.Opacity = 1.0;
			((TranslateTransform)stackPanel3.RenderTransform).BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(7.0, 0.0, 260.0, Motion.EaseOut, 120.0));
			double num4 = 120.0;
			foreach (TextBlock item3 in list)
			{
				item3.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 250.0, Motion.EaseOut, num4));
				((TranslateTransform)item3.RenderTransform).BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(7.0, 0.0, 250.0, Motion.EaseOut, num4));
				num4 += 50.0;
			}
		}

		private static StackPanel O()
		{
			return new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				HorizontalAlignment = HorizontalAlignment.Right,
				RenderTransform = new TranslateTransform(),
				ClipToBounds = true
			};
		}

		private static List<TextBlock> A(StackPanel P_0, string P_1, double P_2)
		{
			P_0.Children.Clear();
			List<TextBlock> list = new List<TextBlock>();
			string[] array = P_1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			for (int num = 0; num < array.Length; num++)
			{
				TextBlock textBlock = new TextBlock
				{
					Text = array[num],
					FontSize = P_2,
					FontWeight = FontWeights.Bold,
					Margin = new Thickness(0.0, 0.0, (num == array.Length - 1) ? 0.0 : Math.Round(P_2 * 0.28, 1), 0.0),
					RenderTransform = new TranslateTransform(),
					Opacity = ((!Motion.Enabled) ? 1 : 0)
				};
				P_0.Children.Add(textBlock);
				list.Add(textBlock);
			}
			return list;
		}

		public void A(TimeSpan P_0)
		{
			this.m_A = P_0;
		}

		private double A(string P_0, double P_1)
		{
			return A(P_0, P_1, FontWeights.Bold);
		}

		private double A(string P_0, double P_1, FontWeight P_2)
		{
			TextBlock textBlock = new TextBlock();
			textBlock.Text = P_0;
			textBlock.FontSize = P_1;
			textBlock.FontWeight = P_2;
			textBlock.FontFamily = base.FontFamily;
			textBlock.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
			return textBlock.DesiredSize.Width;
		}

		private void o()
		{
			this.m_g = this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKA(), P);
			this.m_g.Button.Content = null;
			ToolsBarButton A = new ToolsBarButton
			{
				Template = global::b.S.m_B,
				Width = 30.0,
				Height = 26.0,
				Content = this.m_g.Face,
				Cursor = Cursors.Hand,
				Focusable = false,
				Expanded = () => this.m_B.IsOpen && !this.m_G,
				ExpandMenu = delegate
				{
					this.A((bool?)null);
				},
				CollapseMenu = p
			};
			this.m_g = new b(A, this.m_g.Face)
			{
				Icon = this.m_g.Icon
			};
			this.A(this.m_g, P);
			A.Template = (ControlTemplate)XamlReader.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKa());
			this.m_B.PlacementTarget = this.m_a;
			this.m_B.Child = this.m_D;
			this.m_B.Opened += delegate
			{
				global::b.f.A(this.m_B, !ShowInCapture);
			};
			this.m_B.Closed += delegate
			{
				InputManager.Current.PreProcessInput -= OnToolsOutsideInput;
				this.m_G = false;
				this.m_g.Open = false;
				this.A(this.m_g, false);
				A.A();
				global::b.f.b(new WindowInteropHelper(this).Handle, false);
			};
			this.m_D.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			base.Deactivated += delegate
			{
				p();
			};
		}

		private void P()
		{
			if (this.m_B.IsOpen && !this.m_G)
			{
				p();
			}
			else
			{
				A((bool?)null);
			}
		}

		private void OnToolsOutsideInput(object sender, PreProcessInputEventArgs e)
		{
			if (e.StagingItem.Input is MouseButtonEventArgs { ButtonState: MouseButtonState.Pressed } && !this.m_D.IsMouseOver && !this.m_g.Button.IsMouseOver)
			{
				p();
			}
		}

		internal void A(bool? P_0 = null)
		{
			a(false);
			this.m_A.IsOpen = false;
			global::b.f.b(new WindowInteropHelper(this).Handle, true);
			Activate();
			this.m_G = false;
			Z.a();
			this.m_D.Child = global::b.T.A(P_0, this.m_A?.IslandLight ?? false, delegate(string? obj)
			{
				p();
				this.m_A?.Invoke(obj);
			});
			this.m_D.UpdateLayout();
			double num = this.m_g.Button.TranslatePoint(new System.Windows.Point(15.0, 0.0), this.m_a).X;
			this.m_B.HorizontalOffset = Math.Clamp(num - 260.0, 8.0, Math.Max(8.0, base.Width - 528.0)) - 20.0;
			this.m_B.VerticalOffset = 23.0;
			this.m_g.Open = true;
			A(this.m_g, false);
			InputManager.Current.PreProcessInput -= OnToolsOutsideInput;
			InputManager.Current.PreProcessInput += OnToolsOutsideInput;
			this.m_B.IsOpen = true;
			((ToolsBarButton)this.m_g.Button).A();
			global::b.T.A(this.m_D, Math.Clamp((num - this.m_B.HorizontalOffset) / 560.0, 0.0, 1.0));
		}

		private void p()
		{
			if (!this.m_B.IsOpen || this.m_G)
			{
				return;
			}
			this.m_G = true;
			this.m_g.Open = false;
			A(this.m_g, false);
			((ToolsBarButton)this.m_g.Button).A();
			DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(120L));
			doubleAnimation.Completed += delegate
			{
				if (this.m_G)
				{
					this.m_B.IsOpen = false;
				}
			};
			this.m_D.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		[CompilerGenerated]
		private void Q()
		{
			this.m_A?.Invoke();
		}

		[CompilerGenerated]
		private void q()
		{
			this.m_A?.Invoke(this.m_A);
		}

		[CompilerGenerated]
		private void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.m_A.Clip = new RectangleGeometry(new Rect(P_1.NewSize), 11.0, 11.0);
		}

		[CompilerGenerated]
		private void A(object P_0, RoutedEventArgs P_1)
		{
			a(false);
			ChipState chipState = this.m_A;
			if ((chipState == ChipState.Ready || chipState == ChipState.Failed) ? true : false)
			{
				this.m_a?.Invoke();
			}
		}

		[CompilerGenerated]
		private void A(object P_0, MouseEventArgs P_1)
		{
			this.m_a = true;
			b();
			D();
		}

		[CompilerGenerated]
		private void a(object P_0, MouseEventArgs P_1)
		{
			bool flag = (this.m_B.Hovered = false);
			this.m_a = flag;
			b();
			A(1.0);
			a(false);
		}

		[CompilerGenerated]
		private void A(object P_0, MouseButtonEventArgs P_1)
		{
			A(0.96);
		}

		[CompilerGenerated]
		private void a(object P_0, MouseButtonEventArgs P_1)
		{
			A(1.0);
		}

		[CompilerGenerated]
		private void a(object P_0, SizeChangedEventArgs P_1)
		{
			C();
		}

		[CompilerGenerated]
		private void R()
		{
			this.m_A.BeginAnimation(RotateTransform.AngleProperty, Motion.Ambient(new DoubleAnimation(0.0, 360.0, Motion.Ms(900.0))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
		}

		[CompilerGenerated]
		private void r()
		{
			this.m_A.BeginAnimation(RotateTransform.AngleProperty, null);
		}

		[CompilerGenerated]
		private void a(object P_0, RoutedEventArgs P_1)
		{
			this.m_a?.Invoke();
		}

		[CompilerGenerated]
		private void B(object P_0, RoutedEventArgs P_1)
		{
			this.m_B?.Invoke();
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			if (this.m_A == ChipState.None)
			{
				this.m_A.Visibility = Visibility.Collapsed;
				this.m_A.BeginAnimation(UIElement.OpacityProperty, null);
				this.m_A.Opacity = 1.0;
				this.m_A.RenderTransform = this.m_a;
			}
		}

		[CompilerGenerated]
		private void a(object? _, EventArgs P_1)
		{
			H();
		}

		[CompilerGenerated]
		private void B(object? _, EventArgs P_1)
		{
			this.m_A = DateTime.UtcNow;
			this.m_b.Open = false;
			A(this.m_b, true);
		}

		[CompilerGenerated]
		private void B(object P_0, SizeChangedEventArgs P_1)
		{
			J();
		}

		[CompilerGenerated]
		private int a(a P_0)
		{
			return this.m_a.Children.IndexOf(P_0.Root);
		}

		[CompilerGenerated]
		private bool a(FrameworkElement P_0)
		{
			if (P_0 != this.m_b.Button)
			{
				return P_0.Visibility == Visibility.Visible;
			}
			return false;
		}

		[CompilerGenerated]
		internal static double A(int P_0, ref h P_1)
		{
			return P_1.A + P_1.a + 15.0 + (double)P_0 * 48.5 + (double)(P_0 - 1) * 8.0 + 2.0;
		}

		[CompilerGenerated]
		private int B(a P_0)
		{
			return this.m_a.Children.IndexOf(P_0.Root);
		}

		[CompilerGenerated]
		private void S()
		{
			this.m_b?.Invoke();
		}

		[CompilerGenerated]
		private void s()
		{
			this.m_C?.Invoke();
		}

		[CompilerGenerated]
		private void T()
		{
			this.m_c?.Invoke();
		}

		[CompilerGenerated]
		private void t()
		{
			this.m_D?.Invoke();
		}

		[CompilerGenerated]
		private void U()
		{
			this.m_d?.Invoke();
		}

		[CompilerGenerated]
		private void u()
		{
			this.m_E?.Invoke();
		}

		[CompilerGenerated]
		private void V()
		{
			this.m_e?.Invoke();
		}

		[CompilerGenerated]
		private void v()
		{
			this.m_F?.Invoke();
		}

		[CompilerGenerated]
		private void W()
		{
			this.m_f?.Invoke();
		}

		[CompilerGenerated]
		private void b(object P_0, SizeChangedEventArgs P_1)
		{
			J();
		}

		[CompilerGenerated]
		private void b(object? _, EventArgs P_1)
		{
			l();
		}

		[CompilerGenerated]
		private void C(object? _, EventArgs P_1)
		{
			L();
		}

		[CompilerGenerated]
		private void c(object? _, EventArgs P_1)
		{
			if (this.m_D)
			{
				Hide();
			}
		}

		[CompilerGenerated]
		private void C(object P_0, SizeChangedEventArgs P_1)
		{
			n();
		}

		[CompilerGenerated]
		private void w()
		{
			this.m_G?.Invoke();
		}

		[CompilerGenerated]
		private void c(object P_0, SizeChangedEventArgs P_1)
		{
			n();
		}

		[CompilerGenerated]
		private void A(string? P_0)
		{
			p();
			this.m_A?.Invoke(P_0);
		}

		[CompilerGenerated]
		private void D(object? _, EventArgs P_1)
		{
			if (this.m_G)
			{
				this.m_B.IsOpen = false;
			}
		}
	}
	internal sealed class s(bool Clipboard, bool Screenshot, bool Record, bool Note, bool Hub, bool Recording, int Waiting, bool HubOpen, bool Water, int WaterMl, int GoalMl, int CupMl, string? ScreenshotKeys, string? RecordKeys, bool IslandLight, StripGarden Garden = StripGarden.Hidden, string? UpdateVersion = null, int? UpdateProgress = null, bool UpdateFailed = false, bool Phone = false, IReadOnlyList<global::B.L>? Batteries = null) : IEquatable<s>
	{
		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly bool b;

		[CompilerGenerated]
		private readonly bool C;

		[CompilerGenerated]
		private readonly bool c;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly bool D;

		[CompilerGenerated]
		private readonly bool d;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly int B;

		[CompilerGenerated]
		private readonly int b;

		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly bool E;

		[CompilerGenerated]
		private readonly StripGarden m_A;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly int? m_A;

		[CompilerGenerated]
		private readonly bool e;

		[CompilerGenerated]
		private readonly bool F;

		[CompilerGenerated]
		private readonly IReadOnlyList<global::B.L>? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(s);
			}
		}

		public bool Clipboard
		{
			[CompilerGenerated]
			get
			{
				return this.Clipboard;
			}
			[CompilerGenerated]
			init
			{
				this.Clipboard = flag;
			}
		}

		public bool Screenshot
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

		public bool Record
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

		public bool Note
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

		public bool Hub
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = flag;
			}
		}

		public bool Recording
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = flag;
			}
		}

		public int Waiting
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

		public bool HubOpen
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

		public bool Water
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

		public int WaterMl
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

		public int GoalMl
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = num;
			}
		}

		public int CupMl
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = num;
			}
		}

		public string? ScreenshotKeys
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

		public string? RecordKeys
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

		public bool IslandLight
		{
			[CompilerGenerated]
			get
			{
				return E;
			}
			[CompilerGenerated]
			init
			{
				E = flag;
			}
		}

		public StripGarden Garden
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = stripGarden;
			}
		}

		public string? UpdateVersion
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

		public int? UpdateProgress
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

		public bool UpdateFailed
		{
			[CompilerGenerated]
			get
			{
				return e;
			}
			[CompilerGenerated]
			init
			{
				e = flag;
			}
		}

		public bool Phone
		{
			[CompilerGenerated]
			get
			{
				return F;
			}
			[CompilerGenerated]
			init
			{
				F = flag;
			}
		}

		public IReadOnlyList<global::B.L>? Batteries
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

		public s(bool Clipboard, bool Screenshot, bool Record, bool Note, bool Hub, bool Recording, int Waiting, bool HubOpen, bool Water, int WaterMl, int GoalMl, int CupMl, string? ScreenshotKeys, string? RecordKeys, bool IslandLight, StripGarden Garden = StripGarden.Hidden, string? UpdateVersion = null, int? UpdateProgress = null, bool UpdateFailed = false, bool Phone = false, IReadOnlyList<global::B.L>? Batteries = null)
		{
			this.m_A = Clipboard;
			this.a = Screenshot;
			this.B = Record;
			this.b = Note;
			C = Hub;
			c = Recording;
			this.m_A = Waiting;
			D = HubOpen;
			d = Water;
			this.a = WaterMl;
			this.B = GoalMl;
			b = CupMl;
			this.m_A = ScreenshotKeys;
			a = RecordKeys;
			E = IslandLight;
			this.m_A = Garden;
			B = UpdateVersion;
			this.m_A = UpdateProgress;
			e = UpdateFailed;
			F = Phone;
			this.m_A = Batteries;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKc());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKD());
			P_0.Append(Clipboard.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cS());
			P_0.Append(Screenshot.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKd());
			P_0.Append(Record.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cE());
			P_0.Append(Note.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKE());
			P_0.Append(Hub.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cT());
			P_0.Append(Recording.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cD());
			P_0.Append(Waiting.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKe());
			P_0.Append(HubOpen.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKF());
			P_0.Append(Water.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKf());
			P_0.Append(WaterMl.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKG());
			P_0.Append(GoalMl.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKg());
			P_0.Append(CupMl.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKH());
			P_0.Append((object?)ScreenshotKeys);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKh());
			P_0.Append((object?)RecordKeys);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DA());
			P_0.Append(IslandLight.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKI());
			P_0.Append(Garden.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKi());
			P_0.Append((object?)UpdateVersion);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKJ());
			P_0.Append(UpdateProgress.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKj());
			P_0.Append(UpdateFailed.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Er());
			P_0.Append(Phone.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKK());
			P_0.Append(Batteries);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(s? P_0, s? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(s? P_0, s? P_1)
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
			return ((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Clipboard)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<StripGarden>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(e)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(F)) * -1521134295 + EqualityComparer<IReadOnlyList<global::B.L>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as s);
		}

		[CompilerGenerated]
		public bool Equals(s? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.Clipboard, other.Clipboard) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.B, other.B) && EqualityComparer<bool>.Default.Equals(this.b, other.b) && EqualityComparer<bool>.Default.Equals(C, other.C) && EqualityComparer<bool>.Default.Equals(c, other.c) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(D, other.D) && EqualityComparer<bool>.Default.Equals(d, other.d) && EqualityComparer<int>.Default.Equals(this.a, other.a) && EqualityComparer<int>.Default.Equals(this.B, other.B) && EqualityComparer<int>.Default.Equals(b, other.b) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(E, other.E) && EqualityComparer<StripGarden>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(e, other.e) && EqualityComparer<bool>.Default.Equals(F, other.F))
				{
					return EqualityComparer<IReadOnlyList<global::B.L>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public s A()
		{
			return new s(this);
		}

		[CompilerGenerated]
		private s(s original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			this.b = original.b;
			C = original.C;
			c = original.c;
			this.m_A = original.m_A;
			D = original.D;
			d = original.d;
			this.a = original.a;
			this.B = original.B;
			b = original.b;
			this.m_A = original.m_A;
			a = original.a;
			E = original.E;
			this.m_A = original.m_A;
			B = original.B;
			this.m_A = original.m_A;
			e = original.e;
			F = original.F;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out bool P_0, out bool P_1, out bool P_2, out bool P_3, out bool P_4, out bool P_5, out int P_6, out bool P_7, out bool P_8, out int P_9, out int P_10, out int P_11, out string? P_12, out string? P_13, out bool P_14, out StripGarden P_15, out string? P_16, out int? P_17, out bool P_18, out bool P_19, out IReadOnlyList<global::B.L>? Batteries)
		{
			P_0 = Clipboard;
			P_1 = Screenshot;
			P_2 = Record;
			P_3 = Note;
			P_4 = Hub;
			P_5 = Recording;
			P_6 = Waiting;
			P_7 = HubOpen;
			P_8 = Water;
			P_9 = WaterMl;
			P_10 = GoalMl;
			P_11 = CupMl;
			P_12 = ScreenshotKeys;
			P_13 = RecordKeys;
			P_14 = IslandLight;
			P_15 = Garden;
			P_16 = UpdateVersion;
			P_17 = UpdateProgress;
			P_18 = UpdateFailed;
			P_19 = Phone;
			Batteries = this.Batteries;
		}
	}
}

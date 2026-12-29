using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.App.Garden;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using CBoard.Windows.App.Notes;
using CBoard.Windows.App.Recording;
using CBoard.Windows.App.Remote;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.App.Share;
using CBoard.Windows.Core.Companion;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Remote;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Core.Storage;
using J;
using Microsoft.Win32;
using a;
using b;
using c;

namespace CBoard.Windows.App.Views;

internal sealed class MainWindow : Window, IComponentConnector, IStyleConnector
{
	private enum FeedbackPhase
	{
		Idle,
		Uploading,
		Sending
	}

	private sealed class a(string name, global::A.Q image, ImageSource? thumb)
	{
		[CompilerGenerated]
		private readonly string A = name;

		[CompilerGenerated]
		private readonly global::A.Q A = image;

		[CompilerGenerated]
		private readonly ImageSource? A = thumb;

		[CompilerGenerated]
		private Uri? A;

		[CompilerGenerated]
		private bool A;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.name;
			}
		}

		public global::A.Q Image
		{
			[CompilerGenerated]
			get
			{
				return this.image;
			}
		}

		public ImageSource? Thumb
		{
			[CompilerGenerated]
			get
			{
				return this.thumb;
			}
		}

		public Uri? Url
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = a;
			}
		}

		public bool Failed
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = a;
			}
		}
	}

	private sealed class B(string Id, Func<string> Name, Func<string> Sub, System.Windows.Controls.RadioButton Button, TextBlock NameText, TextBlock SubText, FrameworkElement Pill, PremiumBadge? Badge) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly Func<string> m_A;

		[CompilerGenerated]
		private readonly Func<string> a;

		[CompilerGenerated]
		private readonly System.Windows.Controls.RadioButton m_A;

		[CompilerGenerated]
		private readonly TextBlock m_A;

		[CompilerGenerated]
		private readonly TextBlock a;

		[CompilerGenerated]
		private readonly FrameworkElement m_A;

		[CompilerGenerated]
		private readonly PremiumBadge? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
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

		public Func<string> Name
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = func;
			}
		}

		public Func<string> Sub
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = func;
			}
		}

		public System.Windows.Controls.RadioButton Button
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = radioButton;
			}
		}

		public TextBlock NameText
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = textBlock;
			}
		}

		public TextBlock SubText
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = textBlock;
			}
		}

		public FrameworkElement Pill
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = frameworkElement;
			}
		}

		public PremiumBadge? Badge
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = premiumBadge;
			}
		}

		public B(string Id, Func<string> Name, Func<string> Sub, System.Windows.Controls.RadioButton Button, TextBlock NameText, TextBlock SubText, FrameworkElement Pill, PremiumBadge? Badge)
		{
			this.m_A = Id;
			this.m_A = Name;
			this.a = Sub;
			this.m_A = Button;
			this.m_A = NameText;
			a = SubText;
			this.m_A = Pill;
			this.m_A = Badge;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQC());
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
			P_0.Append(Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acu());
			P_0.Append(Sub);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ex());
			P_0.Append(Button);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQc());
			P_0.Append(NameText);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQD());
			P_0.Append(SubText);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQd());
			P_0.Append(Pill);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cy());
			P_0.Append(Badge);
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<Func<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Func<string>>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<System.Windows.Controls.RadioButton>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TextBlock>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TextBlock>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<FrameworkElement>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<PremiumBadge>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<Func<string>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Func<string>>.Default.Equals(this.a, other.a) && EqualityComparer<System.Windows.Controls.RadioButton>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TextBlock>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TextBlock>.Default.Equals(a, other.a) && EqualityComparer<FrameworkElement>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<PremiumBadge>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out Func<string> P_1, out Func<string> P_2, out System.Windows.Controls.RadioButton P_3, out TextBlock P_4, out TextBlock P_5, out FrameworkElement P_6, out PremiumBadge? Badge)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Sub;
			P_3 = Button;
			P_4 = NameText;
			P_5 = SubText;
			P_6 = Pill;
			Badge = this.Badge;
		}
	}

	private enum MeStage
	{
		Live,
		Expired,
		Failed,
		Done
	}

	private sealed class C(global::b.c Theme, System.Windows.Controls.RadioButton Button, global::b.C Fx, Grid Island, TextBlock Name, TextBlock Sub, StackPanel? Dots) : IEquatable<C>
	{
		[CompilerGenerated]
		private readonly global::b.c m_A;

		[CompilerGenerated]
		private readonly System.Windows.Controls.RadioButton m_A;

		[CompilerGenerated]
		private readonly global::b.C m_A;

		[CompilerGenerated]
		private readonly Grid m_A;

		[CompilerGenerated]
		private readonly TextBlock m_A;

		[CompilerGenerated]
		private readonly TextBlock a;

		[CompilerGenerated]
		private readonly StackPanel? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(C);
			}
		}

		public global::b.c Theme
		{
			[CompilerGenerated]
			get
			{
				return this.Theme;
			}
			[CompilerGenerated]
			init
			{
				this.Theme = c;
			}
		}

		public System.Windows.Controls.RadioButton Button
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = radioButton;
			}
		}

		public global::b.C Fx
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = c;
			}
		}

		public Grid Island
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = grid;
			}
		}

		public TextBlock Name
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = textBlock;
			}
		}

		public TextBlock Sub
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = textBlock;
			}
		}

		public StackPanel? Dots
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = stackPanel;
			}
		}

		public C(global::b.c Theme, System.Windows.Controls.RadioButton Button, global::b.C Fx, Grid Island, TextBlock Name, TextBlock Sub, StackPanel? Dots)
		{
			this.m_A = Theme;
			this.m_A = Button;
			this.m_A = Fx;
			this.m_A = Island;
			this.m_A = Name;
			a = Sub;
			this.m_A = Dots;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQE());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQe());
			P_0.Append(Theme);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ex());
			P_0.Append(Button);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGd());
			P_0.Append(Fx);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQF());
			P_0.Append(Island);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append(Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acu());
			P_0.Append(Sub);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajo());
			P_0.Append(Dots);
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<global::b.c>.Default.GetHashCode(this.Theme)) * -1521134295 + EqualityComparer<System.Windows.Controls.RadioButton>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<global::b.C>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Grid>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TextBlock>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TextBlock>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<StackPanel>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<global::b.c>.Default.Equals(this.Theme, other.Theme) && EqualityComparer<System.Windows.Controls.RadioButton>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<global::b.C>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Grid>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TextBlock>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TextBlock>.Default.Equals(a, other.a))
				{
					return EqualityComparer<StackPanel>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out global::b.c P_0, out System.Windows.Controls.RadioButton P_1, out global::b.C P_2, out Grid P_3, out TextBlock P_4, out TextBlock P_5, out StackPanel? Dots)
		{
			P_0 = Theme;
			P_1 = Button;
			P_2 = Fx;
			P_3 = Island;
			P_4 = Name;
			P_5 = Sub;
			Dots = this.Dots;
		}
	}

	internal sealed class c(string Device, int Number, System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Pixels, int Scale, bool Main) : IEquatable<c>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly System.Drawing.Rectangle m_A;

		[CompilerGenerated]
		private readonly System.Drawing.Rectangle a;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(c);
			}
		}

		public string Device
		{
			[CompilerGenerated]
			get
			{
				return this.Device;
			}
			[CompilerGenerated]
			init
			{
				this.Device = text;
			}
		}

		public int Number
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

		public System.Drawing.Rectangle Bounds
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = rectangle;
			}
		}

		public System.Drawing.Rectangle Pixels
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = rectangle;
			}
		}

		public int Scale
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

		public bool Main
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

		public c(string Device, int Number, System.Drawing.Rectangle Bounds, System.Drawing.Rectangle Pixels, int Scale, bool Main)
		{
			this.m_A = Device;
			this.m_A = Number;
			this.m_A = Bounds;
			this.a = Pixels;
			a = Scale;
			this.m_A = Main;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQf());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQG());
			P_0.Append((object?)Device);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQg());
			P_0.Append(Number.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eE());
			P_0.Append(Bounds.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQH());
			P_0.Append(Pixels.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQh());
			P_0.Append(Scale.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQI());
			P_0.Append(Main.ToString());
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Device)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<System.Drawing.Rectangle>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<System.Drawing.Rectangle>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Device, other.Device) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<System.Drawing.Rectangle>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<System.Drawing.Rectangle>.Default.Equals(this.a, other.a) && EqualityComparer<int>.Default.Equals(a, other.a))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out int P_1, out System.Drawing.Rectangle P_2, out System.Drawing.Rectangle P_3, out int P_4, out bool P_5)
		{
			P_0 = Device;
			P_1 = Number;
			P_2 = Bounds;
			P_3 = Pixels;
			P_4 = Scale;
			P_5 = Main;
		}
	}

	private delegate bool D(nint P_0, nint P_1, nint P_2, nint P_3);

	private struct d
	{
		public int A;

		public int a;

		public int B;

		public int b;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct E
	{
		public int A;

		public d A;

		public d a;

		public uint A;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string A;
	}

	[CompilerGenerated]
	private static class e
	{
		public static Func<char, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class F
	{
		public static readonly F A = new F();

		public static Func<ContentControl, object> A;

		public static Func<Border, IEnumerable<AvatarView>> A;

		public static Func<AvatarView, bool> A;

		public static Func<global::B.L, bool> A;

		public static Func<global::A.k, bool> A;

		public static Func<global::A.k, bool> a;

		public static Func<a, bool> A;

		public static Func<a, bool> a;

		public static Func<a, Uri> A;

		public static Func<a, bool> B;

		public static CustomPopupPlacementCallback A;

		public static Func<string> A;

		public static Func<string> a;

		public static Func<string> B;

		public static Func<string> b;

		public static Func<string> C;

		public static Func<global::B.v, bool> A;

		public static Func<string> c;

		public static Func<System.Windows.Controls.RadioButton, bool> A;

		public static Func<RemoteSessionInfo, bool> A;

		public static Func<global::a.e, bool> A;

		public static Func<RemoteSessionInfo, bool> a;

		public static Func<c, string> A;

		public static Func<c, bool> A;

		public static Func<c, string> a;

		public static Func<c, Rect> A;

		public static Func<string, bool> A;

		public static Func<c, int> A;

		public static Func<Rect, double> A;

		public static Func<Rect, double> a;

		public static Func<Rect, double> B;

		public static Func<Rect, double> b;

		public static Func<global::C.X, string> A;

		public static Func<System.Windows.Controls.RadioButton, bool> a;

		public static Predicate<System.Windows.Controls.RadioButton> A;

		internal object A(ContentControl P_0)
		{
			return P_0.Content;
		}

		internal IEnumerable<AvatarView> A(Border P_0)
		{
			return MainWindow.A((DependencyObject)P_0).OfType<AvatarView>();
		}

		internal bool A(AvatarView P_0)
		{
			return AvatarView.A(P_0.Avatar);
		}

		internal bool A(global::B.L P_0)
		{
			return P_0.Connected;
		}

		internal bool A(global::A.k P_0)
		{
			return P_0.IsNew;
		}

		internal bool a(global::A.k P_0)
		{
			if (P_0.Badge != null)
			{
				return !P_0.IsNew;
			}
			return false;
		}

		internal bool A(a P_0)
		{
			return (object)P_0.Url == null;
		}

		internal bool a(a P_0)
		{
			return P_0.Failed;
		}

		internal Uri B(a P_0)
		{
			return P_0.Url;
		}

		internal bool b(a P_0)
		{
			return P_0.Failed;
		}

		internal CustomPopupPlacement[] A(System.Windows.Size P_0, System.Windows.Size P_1, System.Windows.Point P_2)
		{
			return new CustomPopupPlacement[1]
			{
				new CustomPopupPlacement(new System.Windows.Point(P_1.Width - P_0.Width + 12.0, P_1.Height - 4.0), PopupPrimaryAxis.Horizontal)
			};
		}

		internal string A()
		{
			return global::a.A.IslandSkin_GroupScenery;
		}

		internal string a()
		{
			return global::a.A.IslandSkin_GroupCharacters;
		}

		internal string B()
		{
			return global::a.A.IslandSkin_GroupAfterDark;
		}

		internal string b()
		{
			return global::a.A.IslandSkin_None;
		}

		internal string C()
		{
			return global::a.A.IslandSkin_NoneSub;
		}

		internal bool A(global::B.v P_0)
		{
			return P_0.Id != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGg();
		}

		internal string c()
		{
			return global::a.A.Features_New;
		}

		internal bool A(System.Windows.Controls.RadioButton P_0)
		{
			return P_0.IsChecked == true;
		}

		internal bool A(RemoteSessionInfo P_0)
		{
			return P_0.Approved;
		}

		internal bool A(global::a.e P_0)
		{
			return P_0.What == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CB();
		}

		internal bool a(RemoteSessionInfo P_0)
		{
			return P_0.Approved;
		}

		internal string A(c P_0)
		{
			return P_0.Device;
		}

		internal bool a(c P_0)
		{
			return P_0.Main;
		}

		internal string B(c P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Device);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Pixels);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Scale);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Main);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal Rect b(c P_0)
		{
			return new Rect(P_0.Pixels.X, P_0.Pixels.Y, P_0.Pixels.Width, P_0.Pixels.Height);
		}

		internal bool A(string P_0)
		{
			return P_0.Length > 0;
		}

		internal int C(c P_0)
		{
			return P_0.Number;
		}

		internal double A(Rect P_0)
		{
			return P_0.Left;
		}

		internal double a(Rect P_0)
		{
			return P_0.Top;
		}

		internal double B(Rect P_0)
		{
			return P_0.Right;
		}

		internal double b(Rect P_0)
		{
			return P_0.Bottom;
		}

		internal string A(global::C.X P_0)
		{
			return P_0.Id;
		}

		internal bool a(System.Windows.Controls.RadioButton P_0)
		{
			return P_0.IsChecked == true;
		}

		internal bool B(System.Windows.Controls.RadioButton P_0)
		{
			return P_0.IsChecked == true;
		}

		internal void A(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((MainWindow)P_0).A.Width = new GridLength(Math.Max(0.0, (double)P_1.NewValue));
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public int A;

		internal bool A(global::B.v P_0)
		{
			return P_0.Set == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public global::B.v A;

		internal string A()
		{
			if (!(this.A.Id == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGg()))
			{
				return global::a.A.IslandSkin_Premium;
			}
			return global::a.A.MusicTheme_Free;
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public global::B.v A;

		public ImageBrush A;

		internal void A(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			if ((bool)P_1.NewValue)
			{
				ImageBrush imageBrush = this.A;
				if (imageBrush.ImageSource == null)
				{
					ImageSource imageSource = (imageBrush.ImageSource = global::B.v.A(this.A.Picture, 480));
				}
			}
		}

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.Viewbox = MainWindow.A(this.A, P_1.NewSize.Width);
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public bool A;

		public MainWindow A;

		public string A;

		internal async void A(object P_0, RoutedEventArgs P_1)
		{
			if (this.A)
			{
				this.A.x();
			}
			else
			{
				await this.A.m_A.E(this.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public System.Windows.Shapes.Rectangle A;

		public bool A;

		public bool a;

		public System.Windows.Shapes.Path A;

		public MainWindow A;

		internal void A(bool P_0)
		{
			this.A.StrokeDashArray = ((P_0 && !this.A) ? null : new DoubleCollection { 3.0, 2.0 });
			if (this.a)
			{
				this.A.Fill = (P_0 ? System.Windows.Media.Brushes.White : MainWindow.A(2365587455u));
				this.A.Stroke = (P_0 ? MainWindow.A(4287257106u) : MainWindow.A(1463626248u));
				this.A.Stroke = (P_0 ? MainWindow.A(4282198536u) : MainWindow.A(4287257106u));
			}
			else
			{
				this.A.SetResourceReference(Shape.FillProperty, (P_0 && !this.A) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
				this.A.SetResourceReference(Shape.StrokeProperty, (P_0 && !this.A) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg());
				this.A.SetResourceReference(Shape.StrokeProperty, this.A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw() : (P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()));
			}
		}

		internal void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
		{
			A(true);
		}

		internal void a(object P_0, System.Windows.Input.MouseEventArgs P_1)
		{
			A(false);
		}

		internal void A(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			A(true);
		}

		internal void a(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			A(false);
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			if (this.A)
			{
				this.A.x();
			}
			else
			{
				this.A.b();
			}
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public Grid A;

		public global::b.b A;

		public global::b.C A;

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			MainWindow.A(this.A, this.A, P_1.NewSize.Width);
			MainWindow.A(this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public (System.Windows.Media.Color A, System.Windows.Media.Color B) A;

		public Func<C, bool> A;

		internal bool A(C P_0)
		{
			if (P_0.Dots != null)
			{
				(System.Windows.Media.Color, System.Windows.Media.Color) cover = P_0.Fx.Cover;
				(System.Windows.Media.Color, System.Windows.Media.Color) tuple = this.A;
				if (!(cover.Item1 != tuple.Item1))
				{
					return cover.Item2 != tuple.Item2;
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public MainWindow A;

		public global::C.G A;

		public DependencyPropertyChangedEventHandler A;

		internal void A()
		{
			this.A.Dispatcher.BeginInvoke((Action)delegate
			{
				this.A.C(false);
			});
		}

		internal void a()
		{
			this.A.C(false);
		}

		internal void A(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			if (this.A.e.IsVisible)
			{
				this.A.A();
			}
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Changed -= delegate
			{
				this.A.Dispatcher.BeginInvoke((Action)delegate
				{
					this.A.C(false);
				});
			};
			this.A.e.IsVisibleChanged -= this.A;
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public MainWindow A;

		public global::a.d A;

		public Action A;

		public PowerModeChangedEventHandler A;

		internal void A()
		{
			this.A.Dispatcher.BeginInvoke(new Action(this.A.R));
		}

		internal void A(object P_0, PowerModeChangedEventArgs P_1)
		{
			if (P_1.Mode == PowerModes.StatusChange)
			{
				this.A.Dispatcher.BeginInvoke(new Action(this.A.R));
			}
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Changed -= this.A;
			SystemEvents.PowerModeChanged -= this.A;
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public global::a.d A;
	}

	[CompilerGenerated]
	private sealed class k
	{
		public string A;

		public K A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A.b(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class L
	{
		public global::a.d A;
	}

	[CompilerGenerated]
	private sealed class l
	{
		public string A;

		public L A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A.C(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class M
	{
		public MainWindow A;

		public global::a.d A;

		internal void A()
		{
			string text = RemotePinDialog.A(this.A, RemotePinDialog.Mode.TurnOn);
			if (text != null)
			{
				this.A.A(text);
				this.A.d(global::a.A.Remote_IsOn);
			}
			this.A.R();
		}
	}

	[CompilerGenerated]
	private sealed class m
	{
		public MainWindow A;

		public EventHandler A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Dispatcher.BeginInvoke(new Action(this.A.U));
		}

		internal void a(object? _, EventArgs P_1)
		{
			SystemEvents.DisplaySettingsChanged -= this.A;
		}

		internal void A(object P_0, System.Windows.Input.KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape && this.A.m_A.Count > 0)
			{
				this.A.u();
				P_1.Handled = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public MainWindow A;

		public c A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.F(this.A.Device);
		}
	}

	[CompilerGenerated]
	private sealed class n
	{
		public double A;

		public MainWindow A;

		internal CustomPopupPlacement[] A(System.Windows.Size P_0, System.Windows.Size P_1, System.Windows.Point P_2)
		{
			return new CustomPopupPlacement[1]
			{
				new CustomPopupPlacement(new System.Windows.Point(P_1.Width - P_0.Width + 12.0 * this.A, P_1.Height - 2.0 * this.A), PopupPrimaryAxis.Horizontal)
			};
		}

		internal bool A(c P_0)
		{
			return P_0.Device != this.A.m_c;
		}
	}

	[CompilerGenerated]
	private sealed class O
	{
		public MainWindow A;

		public string A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.F(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class o
	{
		public Window A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Close();
		}
	}

	[CompilerGenerated]
	private sealed class P
	{
		public MainWindow A;

		public Window A;

		public c A;

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			this.A.u();
		}

		internal void A(object? _, EventArgs P_1)
		{
			nint num = global::b.f.A(this.A);
			global::b.f.A(num, false, false);
			System.Windows.Point point = new System.Windows.Point((double)this.A.Bounds.X + (double)this.A.Bounds.Width / 2.0, (double)this.A.Bounds.Y + (double)this.A.Bounds.Height / 2.0);
			global::b.f.A(num, point, true);
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public DispatcherTimer A;

		public Action A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Stop();
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public Dictionary<string, (System.Drawing.Rectangle Pixels, int Scale)> A;

		internal c A(Screen P_0, int P_1)
		{
			System.Drawing.Rectangle pixels;
			int scale;
			if (this.A.TryGetValue(P_0.DeviceName, out (System.Drawing.Rectangle, int) value))
			{
				(pixels, scale) = value;
			}
			else
			{
				System.Drawing.Rectangle bounds = P_0.Bounds;
				scale = 100;
				pixels = bounds;
			}
			return new c(P_0.DeviceName, MainWindow.A(P_0.DeviceName, P_1 + 1), P_0.Bounds, pixels, scale, P_0.Primary);
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public Dictionary<string, (System.Drawing.Rectangle, int)> A;

		internal bool A(nint P_0, nint P_1, nint P_2, nint P_3)
		{
			E e = new E
			{
				A = Marshal.SizeOf<E>()
			};
			if (MainWindow.A(P_0, ref e))
			{
				uint num;
				uint num2;
				int item = ((MainWindow.A(P_0, 0, out num, out num2) == 0) ? ((int)Math.Round((double)(num * 100) / 96.0)) : 100);
				d a = e.A;
				this.A[e.A] = (System.Drawing.Rectangle.FromLTRB(a.A, a.a, a.B, a.b), item);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public double A;

		public double a;

		public double B;

		public double b;

		public double C;

		internal Rect A(Rect P_0)
		{
			return new Rect(MainWindow.A(this.A + (P_0.X - a) * B) + 1.0, MainWindow.A(b + (P_0.Y - C) * B) + 1.0, Math.Max(0.0, MainWindow.A(P_0.Width * B) - 2.0), Math.Max(0.0, MainWindow.A(P_0.Height * B) - 2.0));
		}
	}

	[CompilerGenerated]
	private sealed class r
	{
		public MainWindow A;

		public global::C.R A;

		public Action A;

		internal void A()
		{
			this.A.Dispatcher.BeginInvoke(new Action(this.A.w));
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Changed -= this.A;
			global::C.e.Changed -= this.A;
		}
	}

	[CompilerGenerated]
	private sealed class S
	{
		public global::C.n A;

		public bool A;

		internal bool A(System.Windows.Controls.RadioButton P_0)
		{
			return int.Parse((string)P_0.Tag, CultureInfo.InvariantCulture) == this.A.CupMl;
		}

		internal string A(string P_0)
		{
			return global::C.o.a(P_0, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class s
	{
		public global::B.M A;

		public MainWindow A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Changed -= this.A.E;
		}
	}

	[CompilerGenerated]
	private sealed class T
	{
		public int A;

		internal void A(global::C.n P_0)
		{
			P_0.GoalMl = Math.Clamp(this.A / 100 * 100, 1000, 5000);
		}
	}

	[CompilerGenerated]
	private sealed class t
	{
		public int? A;

		internal void A(global::C.n P_0)
		{
			P_0.WeightKg = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class U
	{
		public int A;

		internal void A(global::C.n P_0)
		{
			P_0.GoalMl = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class u
	{
		public int A;

		internal void A(global::C.n P_0)
		{
			P_0.CupMl = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class V
	{
		public int A;

		internal void A(global::C.n P_0)
		{
			P_0.CupMl = Math.Clamp(this.A / 50 * 50, 100, 1000);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public int A;

		public MainWindow A;

		public Action<global::C.n> A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A(delegate(global::C.n n)
			{
				n.DayStartHour = this.A;
			});
		}

		internal void A(global::C.n P_0)
		{
			P_0.DayStartHour = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public IReadOnlyDictionary<string, int> A;

		public HashSet<string> A;

		public IReadOnlyList<global::C.X> A;

		public global::C.X A;

		public MainWindow A;

		internal global::A.N A(global::C.X P_0, int P_1)
		{
			return new global::A.N(P_0.Id, P_0.Name, global::a.A.Folders_Delete, MainWindow.A(this.A, P_0.Id), P_1 == 0);
		}

		internal bool A(global::C.X P_0)
		{
			return !this.A.Contains(P_0.Id);
		}

		internal void A()
		{
			int index = this.A.ToList().IndexOf(this.A);
			if (this.A.B.ItemContainerGenerator.ContainerFromIndex(index) is UIElement uIElement)
			{
				MainWindow.A(uIElement, -8.0, 450.0, (IEasingFunction)Motion.RowIn, 0.97);
			}
		}
	}

	[CompilerGenerated]
	private sealed class w
	{
		public MainWindow A;

		public global::a.M A;

		internal void A()
		{
			this.A.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public System.Windows.Controls.CheckBox A;

		public MainWindow A;

		public global::B.L A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			bool valueOrDefault = this.A.IsChecked == true;
			if (valueOrDefault == this.A.m_A.Contains(this.A.Id))
			{
				this.A.m_A.A(this.A.Id, valueOrDefault);
			}
		}
	}

	[CompilerGenerated]
	private sealed class x
	{
		public MainWindow A;

		public UniformGrid A;

		public RoutedEventHandler A;

		internal void A(object P_0, SizeChangedEventArgs P_1)
		{
			this.A.A(this.A, P_1.PreviousSize.Width > 0.0);
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class Y
	{
		public int A;

		public ScaleTransform A;

		internal void A()
		{
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.Ambient(new DoubleAnimation(0.3, 1.0, TimeSpan.FromMilliseconds(450L))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				BeginTime = TimeSpan.FromMilliseconds(this.A),
				EasingFunction = new SineEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			}));
		}

		internal void a()
		{
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		}
	}

	[CompilerGenerated]
	private sealed class y
	{
		public Version A;

		public string A;

		public MainWindow A;

		internal global::A.k A(global::A.j P_0)
		{
			FeatureBadge featureBadge = P_0.A(this.A);
			string text = featureBadge switch
			{
				FeatureBadge.New => global::a.A.Features_New, 
				FeatureBadge.Updated => global::a.A.Features_Updated, 
				_ => null, 
			};
			IReadOnlyList<string> readOnlyList2;
			IReadOnlyList<string> readOnlyList;
			if (featureBadge != FeatureBadge.Updated)
			{
				readOnlyList = Array.Empty<string>();
				readOnlyList2 = readOnlyList;
			}
			else
			{
				readOnlyList2 = P_0.ChangeList;
			}
			IReadOnlyList<string> readOnlyList3 = readOnlyList2;
			string text2;
			if (text != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Title);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Description);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = P_0.Title + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + P_0.Description;
			}
			string text3 = text2;
			if (readOnlyList3.Count > 0)
			{
				text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + string.Format(global::a.A.Features_ChangesSpoken, this.A, string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), readOnlyList3));
			}
			Geometry icon = (Geometry)this.A.FindResource(P_0.Icon);
			bool strokeIcon = P_0.Icon == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bp();
			string title = P_0.Title;
			string description = P_0.Description;
			string badge = text;
			bool isNew = featureBadge == FeatureBadge.New;
			if (readOnlyList3.Count > 0)
			{
				string text4 = string.Format(global::a.A.Features_ChangesIn, this.A);
				IReadOnlyList<string> readOnlyList4 = readOnlyList3;
				int num = 0;
				string[] array = new string[1 + readOnlyList4.Count];
				array[num] = text4;
				num++;
				foreach (string item in readOnlyList4)
				{
					array[num] = item;
					num++;
				}
				readOnlyList = new e<string>(array);
			}
			else
			{
				readOnlyList = Array.Empty<string>();
			}
			return new global::A.k(icon, strokeIcon, title, description, badge, isNew, readOnlyList, text3);
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public ScaleTransform A;

		public TranslateTransform A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			MainWindow.A(this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class z
	{
		public string A;

		internal bool A(global::b.H P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aA
	{
		public Action<string> A;
	}

	[CompilerGenerated]
	private sealed class aa
	{
		public global::a.g A;

		public aA A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A(this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class aB
	{
		public string A;

		internal bool A(global::C.X P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class ab
	{
		public string A;

		internal bool A(global::C.X P_0)
		{
			return P_0.Id == this.A;
		}

		internal bool a(global::C.X P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aC
	{
		public string A;

		internal bool A(global::C.X P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class ac
	{
		public string A;

		internal (global::A.Q Image, UploadFailure Failure) A()
		{
			return global::A.q.a(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class aD
	{
		public DispatcherTimer A;

		public Action A;

		public MainWindow A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Stop();
			this.A();
			this.A.G();
		}
	}

	[CompilerGenerated]
	private sealed class ad
	{
		public MainWindow A;

		public a A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_A.Remove(this.A);
			this.A.m_D = false;
			this.A.G();
			if (this.A.IsActive)
			{
				this.A.c.Focus();
			}
		}
	}

	[CompilerGenerated]
	private sealed class aE
	{
		public MainWindow A;

		public global::J.p A;

		public Action<global::C.S> A;

		internal void A(global::C.S P_0)
		{
			bool num = this.A.m_A.A(P_0);
			this.A.m_A = P_0;
			this.A.l();
			if (!num)
			{
				this.A.i();
				this.A.w();
			}
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.Changed -= this.A;
		}

		internal void A(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			this.A.K();
		}
	}

	[CompilerGenerated]
	private sealed class ae
	{
		public FriendInfo A;

		public System.Windows.Controls.Button A;

		public bool A;

		public MainWindow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A(this.A, this.A.Uid, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class aF
	{
		public MainWindow A;

		public string A;

		public bool A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_A?.B(this.A, !this.A);
		}

		internal void a(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_B = this.A;
			this.A.i();
		}
	}

	[CompilerGenerated]
	private sealed class af
	{
		public MainWindow A;

		public System.Windows.Controls.Button A;

		public string A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_B = null;
			this.A.i();
		}

		internal async void a(object P_0, RoutedEventArgs P_1)
		{
			this.A.IsEnabled = false;
			try
			{
				await this.A.m_A.f(this.A);
				this.A.m_B = null;
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
			{
				this.A.IsEnabled = true;
			}
			this.A.i();
		}
	}

	[CompilerGenerated]
	private sealed class aG
	{
		public string A;

		public MainWindow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_a = this.A;
			this.A.j();
		}
	}

	[CompilerGenerated]
	private sealed class ag
	{
		public Border A;

		public UIElement A;

		public bool A;

		public Border a;

		public MainWindow A;

		internal void A(bool P_0)
		{
			this.A.Visibility = ((!P_0) ? Visibility.Collapsed : Visibility.Visible);
			this.A.Opacity = (P_0 ? 0.25 : 1.0);
		}

		internal void A(object P_0, System.Windows.DragEventArgs P_1)
		{
			bool dataPresent = P_1.Data.GetDataPresent(System.Windows.DataFormats.FileDrop);
			P_1.Effects = ((dataPresent & this.A) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
			A(dataPresent);
			P_1.Handled = true;
		}

		internal void a(object P_0, System.Windows.DragEventArgs P_1)
		{
			P_1.Effects = ((P_1.Data.GetDataPresent(System.Windows.DataFormats.FileDrop) & this.A) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
			P_1.Handled = true;
		}

		internal void B(object P_0, System.Windows.DragEventArgs P_1)
		{
			System.Windows.Point position = P_1.GetPosition(this.a);
			if (position.X <= 0.0 || position.Y <= 0.0 || position.X >= this.a.ActualWidth || position.Y >= this.a.ActualHeight)
			{
				A(false);
			}
		}

		internal void b(object P_0, System.Windows.DragEventArgs P_1)
		{
			A(false);
			if (this.A && P_1.Data.GetData(System.Windows.DataFormats.FileDrop) is string[] array && array.Length > 0)
			{
				this.A.B(array[0]);
			}
			P_1.Handled = true;
		}
	}

	private bool m_A;

	private bool m_a;

	private global::B.M? m_A;

	private bool m_B = true;

	private bool m_b;

	private bool m_C;

	private bool m_c;

	private HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal);

	internal const int A = 3;

	private readonly List<a> m_A = new List<a>();

	private FeedbackPhase m_A;

	private a? m_A;

	private bool? m_A;

	private bool m_D;

	private string? m_A;

	private bool m_d;

	private DispatcherTimer? m_A;

	private DispatcherTimer? m_a;

	private global::J.p? m_A;

	private global::C.S m_A = new global::C.S();

	private string? m_a;

	private string? m_B;

	private bool m_E;

	private bool m_e;

	private const double m_A = 26.0;

	private static readonly DateTime m_A = new DateTime(2026, 12, 2);

	private readonly List<B> m_A = new List<B>();

	private readonly List<(TextBlock Text, Func<string> Name)> m_A = new List<(TextBlock, Func<string>)>();

	private const int m_a = 3;

	private bool m_F;

	private MeStage m_A;

	private PairCode? m_A;

	private DateTimeOffset m_A;

	private int m_B;

	private int m_b;

	private DispatcherTimer? m_B;

	private const double m_a = 38.0;

	private static readonly (System.Windows.Media.Color A, System.Windows.Media.Color B) m_A = (A: System.Windows.Media.Color.FromRgb(167, 139, 250), B: System.Windows.Media.Color.FromRgb(249, 115, 22));

	private readonly List<C> m_A = new List<C>();

	private bool m_f;

	private static readonly System.Windows.Media.Color m_A = System.Windows.Media.Color.FromRgb(43, 51, 65);

	private readonly StackPanel m_A = A(MainWindow.m_A);

	private readonly TextBlock m_A = new TextBlock();

	private readonly TextBlock m_a = new TextBlock();

	private readonly Border m_A = new Border
	{
		Width = 14.0,
		Height = 14.0,
		CornerRadius = new CornerRadius(4.0),
		BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
		BorderThickness = new Thickness(1.0),
		Child = new TextBlock
		{
			Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CM(),
			FontSize = 9.0,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(204, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		}
	};

	public static readonly DependencyProperty A = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cu(), typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

	private static readonly DependencyProperty m_a = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CV(), typeof(double), typeof(MainWindow), new PropertyMetadata(248.0, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((MainWindow)P_0).A.Width = new GridLength(Math.Max(0.0, (double)P_1.NewValue));
	}));

	private global::C.G? m_A;

	private StoreLinks? m_A;

	private bool m_G;

	private const string m_b = "M20 14.5A8 8 0 1 1 9.5 4a6.5 6.5 0 0 0 10.5 10.5z";

	private const string m_C = "M3 8h15v8H3zM21 11v2M6 11v2";

	private global::a.d? m_A;

	private bool m_g;

	private bool m_H;

	private const double m_B = 360.0;

	private const double m_b = 104.0;

	private const double m_C = 10.0;

	private readonly Dictionary<string, c> m_A = new Dictionary<string, c>();

	private readonly HashSet<string> m_a = new HashSet<string>();

	private readonly HashSet<string> m_B = new HashSet<string>();

	private readonly List<Window> m_A = new List<Window>();

	private HashSet<string>? m_b;

	private DispatcherTimer? m_b;

	private DispatcherTimer? m_C;

	private DispatcherTimer? m_c;

	private string? m_c;

	private string? m_D;

	private string? m_d;

	private string? m_E;

	private bool m_h;

	private const int m_C = 0;

	private static readonly nint m_A = new IntPtr(-4);

	private global::C.R? m_A;

	private Action? m_A;

	private bool m_I;

	private readonly global::C.k m_A = new global::C.k(28.0, decorated: false);

	private Action? m_a;

	private readonly global::A.l m_A;

	private readonly DispatcherTimer m_D;

	private IReadOnlyList<global::C.X>? m_A;

	private IPairingCode? m_A;

	private global::A.m? m_A;

	private bool m_i;

	private bool m_J;

	private global::C.I m_A = new global::C.I();

	private global::A.M m_A = new global::A.M();

	private bool m_j;

	private IReadOnlyDictionary<string, int>? m_A;

	private bool m_K;

	private bool m_k;

	private bool m_L;

	private readonly Dictionary<UniformGrid, Border> m_A = new Dictionary<UniformGrid, Border>();

	private readonly Dictionary<UniformGrid, double> m_A = new Dictionary<UniformGrid, double>();

	private static readonly ImageSource m_A = BitmapFrame.Create(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cv()));

	private static readonly ImageSource m_a = A(BitmapFrame.Create(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CW())));

	private static readonly ImageSource m_B = BitmapFrame.Create(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cw()));

	private static readonly ImageSource m_b = BitmapFrame.Create(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CX()));

	private global::A.n.A? m_A;

	private bool m_l;

	private readonly Dictionary<string, (FrameworkElement Picture, System.Windows.Controls.Image Grey, PremiumBadge Badge)> m_A = new Dictionary<string, (FrameworkElement, System.Windows.Controls.Image, PremiumBadge)>();

	private global::A.m? m_a;

	private bool m_M;

	private bool m_m = true;

	internal Grid A;

	internal ColumnDefinition A;

	internal System.Windows.Controls.Button A;

	internal System.Windows.Controls.Button a;

	internal System.Windows.Controls.Button B;

	internal System.Windows.Controls.Image A;

	internal DockPanel A;

	internal StackPanel a;

	internal System.Windows.Controls.Button b;

	internal TextBlock B;

	internal DockPanel a;

	internal System.Windows.Controls.Image a;

	internal StackPanel B;

	internal TextBlock b;

	internal StackPanel b;

	internal Ellipse A;

	internal TextBlock C;

	internal ContentControl A;

	internal TranslateTransform A;

	internal StackPanel C;

	internal System.Windows.Controls.RadioButton A;

	internal TextBlock c;

	internal System.Windows.Controls.RadioButton a;

	internal System.Windows.Controls.RadioButton B;

	internal System.Windows.Controls.RadioButton b;

	internal System.Windows.Controls.RadioButton C;

	internal System.Windows.Controls.RadioButton c;

	internal System.Windows.Controls.RadioButton D;

	internal System.Windows.Controls.RadioButton d;

	internal System.Windows.Controls.RadioButton E;

	internal System.Windows.Controls.RadioButton e;

	internal System.Windows.Controls.RadioButton F;

	internal System.Windows.Controls.RadioButton f;

	internal System.Windows.Controls.RadioButton G;

	internal System.Windows.Controls.RadioButton g;

	internal System.Windows.Controls.RadioButton H;

	internal ScrollViewer A;

	internal Border a;

	internal TextBlock D;

	internal StackPanel c;

	internal TextBlock d;

	internal StackPanel D;

	internal TextBlock E;

	internal TextBlock e;

	internal System.Windows.Controls.Button C;

	internal StackPanel d;

	internal TextBlock F;

	internal TextBlock f;

	internal System.Windows.Controls.Image B;

	internal TextBlock G;

	internal System.Windows.Controls.Button c;

	internal StackPanel E;

	internal TextBlock g;

	internal TextBlock H;

	internal System.Windows.Controls.Button D;

	internal System.Windows.Controls.Button d;

	internal StackPanel e;

	internal TextBlock h;

	internal TextBlock I;

	internal TextBlock i;

	internal TextBlock J;

	internal ContentControl a;

	internal ContentControl B;

	internal ContentControl b;

	internal TextBlock j;

	internal TextBlock K;

	internal Border B;

	internal DockPanel B;

	internal System.Windows.Controls.Button E;

	internal TextBlock k;

	internal TextBlock L;

	internal Border b;

	internal TextBlock l;

	internal DockPanel b;

	internal System.Windows.Controls.Button e;

	internal TextBlock M;

	internal TextBlock m;

	internal Border C;

	internal Border c;

	internal TextBlock N;

	internal System.Windows.Controls.Image b;

	internal Border D;

	internal TextBlock n;

	internal Border d;

	internal TextBlock O;

	internal StackPanel F;

	internal TextBlock o;

	internal TextBlock P;

	internal TextBlock p;

	internal StackPanel f;

	internal TextBlock Q;

	internal System.Windows.Controls.Button F;

	internal TextBlock q;

	internal TextBlock R;

	internal System.Windows.Controls.Button f;

	internal Border E;

	internal System.Windows.Controls.CheckBox A;

	internal System.Windows.Controls.Button G;

	internal TextBlock r;

	internal TextBlock S;

	internal Border e;

	internal TextBlock s;

	internal StackPanel G;

	internal TextBlock T;

	internal TextBlock t;

	internal Border F;

	internal System.Windows.Shapes.Path A;

	internal TextBlock U;

	internal StackPanel g;

	internal System.Windows.Controls.Button g;

	internal System.Windows.Controls.Button H;

	internal TextBlock u;

	internal ItemsControl A;

	internal StackPanel H;

	internal TextBlock V;

	internal TextBlock v;

	internal ShadowBorder A;

	internal UniformGrid A;

	internal System.Windows.Controls.RadioButton h;

	internal System.Windows.Controls.RadioButton I;

	internal System.Windows.Controls.RadioButton i;

	internal TextBlock W;

	internal ShadowBorder a;

	internal UniformGrid a;

	internal System.Windows.Controls.RadioButton J;

	internal System.Windows.Controls.RadioButton j;

	internal System.Windows.Controls.RadioButton K;

	internal TextBlock w;

	internal TextBlock X;

	internal TextBlock x;

	internal ItemsControl a;

	internal TextBlock Y;

	internal System.Windows.Controls.CheckBox a;

	internal TextBlock y;

	internal TextBlock Z;

	internal System.Windows.Controls.CheckBox B;

	internal TextBlock z;

	internal TextBlock aA;

	internal TextBlock aa;

	internal System.Windows.Controls.CheckBox b;

	internal TextBlock aB;

	internal TextBlock ab;

	internal System.Windows.Controls.CheckBox C;

	internal TextBlock aC;

	internal TextBlock ac;

	internal StackPanel h;

	internal System.Windows.Controls.Button h;

	internal TextBlock aD;

	internal System.Windows.Controls.CheckBox c;

	internal TextBlock ad;

	internal TextBlock aE;

	internal StackPanel I;

	internal TextBlock ae;

	internal TextBlock aF;

	internal StackPanel i;

	internal StackPanel J;

	internal TextBlock af;

	internal TextBlock aG;

	internal System.Windows.Controls.Button I;

	internal DockPanel C;

	internal System.Windows.Controls.Button i;

	internal TextBlock ag;

	internal TextBlock aH;

	internal System.Windows.Controls.CheckBox D;

	internal TextBlock ah;

	internal TextBlock aI;

	internal TextBlock ai;

	internal Border f;

	internal System.Windows.Shapes.Path a;

	internal TextBlock aJ;

	internal System.Windows.Controls.Button J;

	internal TextBlock aj;

	internal TextBlock aK;

	internal TextBlock ak;

	internal System.Windows.Controls.Button j;

	internal TextBlock aL;

	internal StackPanel j;

	internal StackPanel K;

	internal TextBlock al;

	internal TextBlock aM;

	internal System.Windows.Controls.Button K;

	internal System.Windows.Shapes.Path B;

	internal RotateTransform A;

	internal TextBlock am;

	internal TextBlock aN;

	internal StackPanel k;

	internal TextBlock an;

	internal TextBlock aO;

	internal TextBlock ao;

	internal StackPanel L;

	internal StackPanel l;

	internal TextBlock aP;

	internal TextBlock ap;

	internal ScaleTransform A;

	internal StackPanel M;

	internal ShadowBorder B;

	internal UniformGrid B;

	internal System.Windows.Controls.RadioButton k;

	internal System.Windows.Controls.RadioButton L;

	internal TextBlock aQ;

	internal ShadowBorder b;

	internal UniformGrid b;

	internal System.Windows.Controls.RadioButton l;

	internal System.Windows.Controls.RadioButton M;

	internal TextBlock aq;

	internal DockPanel c;

	internal System.Windows.Controls.CheckBox d;

	internal TextBlock aR;

	internal TextBlock ar;

	internal StackPanel m;

	internal Slider A;

	internal TextBlock aS;

	internal System.Windows.Controls.Button k;

	internal TextBlock @as;

	internal TextBlock aT;

	internal TextBlock at;

	internal System.Windows.Controls.CheckBox E;

	internal TextBlock aU;

	internal TextBlock au;

	internal ContentControl C;

	internal System.Windows.Controls.CheckBox e;

	internal TextBlock aV;

	internal TextBlock av;

	internal Border G;

	internal System.Windows.Controls.Button L;

	internal TextBlock aW;

	internal StackPanel N;

	internal DockPanel D;

	internal System.Windows.Controls.Button l;

	internal Border g;

	internal TextBlock aw;

	internal TextBlock aX;

	internal TextBlock ax;

	internal TextBlock aY;

	internal DockPanel d;

	internal Canvas A;

	internal Border H;

	internal System.Windows.Controls.Button M;

	internal TextBlock ay;

	internal TextBlock aZ;

	internal DockPanel E;

	internal Viewbox A;

	internal Viewbox a;

	internal TextBlock az;

	internal DockPanel e;

	internal System.Windows.Controls.CheckBox F;

	internal TextBlock BA;

	internal TextBlock Ba;

	internal System.Windows.Controls.CheckBox f;

	internal TextBlock BB;

	internal TextBlock Bb;

	internal System.Windows.Controls.CheckBox G;

	internal TextBlock BC;

	internal TextBlock Bc;

	internal System.Windows.Controls.CheckBox g;

	internal TextBlock BD;

	internal TextBlock Bd;

	internal System.Windows.Controls.CheckBox H;

	internal TextBlock BE;

	internal TextBlock Be;

	internal ContentControl c;

	internal TextBlock BF;

	internal TextBlock Bf;

	internal Border h;

	internal System.Windows.Controls.Button m;

	internal TextBlock BG;

	internal StackPanel n;

	internal ContentControl D;

	internal TextBlock Bg;

	internal TextBlock BH;

	internal Border I;

	internal StackPanel O;

	internal System.Windows.Controls.RadioButton m;

	internal System.Windows.Controls.RadioButton N;

	internal TextBlock Bh;

	internal TextBlock BI;

	internal TextBlock Bi;

	internal TextBlock BJ;

	internal TextBlock Bj;

	internal UniformGrid C;

	internal DockPanel F;

	internal System.Windows.Controls.CheckBox h;

	internal TextBlock BK;

	internal TextBlock Bk;

	internal System.Windows.Controls.CheckBox I;

	internal TextBlock BL;

	internal TextBlock Bl;

	internal TextBlock BM;

	internal Run A;

	internal Run a;

	internal TextBlock Bm;

	internal StackPanel o;

	internal TextBlock BN;

	internal TextBlock Bn;

	internal TextBlock BO;

	internal TextBlock Bo;

	internal WrapPanel A;

	internal System.Windows.Controls.CheckBox i;

	internal TextBlock BP;

	internal TextBlock Bp;

	internal System.Windows.Controls.CheckBox J;

	internal TextBlock BQ;

	internal TextBlock Bq;

	internal System.Windows.Controls.CheckBox j;

	internal TextBlock BR;

	internal TextBlock Br;

	internal StackPanel P;

	internal TextBlock BS;

	internal TextBlock Bs;

	internal ContentControl d;

	internal System.Windows.Controls.Image C;

	internal TextBlock BT;

	internal TextBlock Bt;

	internal System.Windows.Controls.Button N;

	internal TextBlock BU;

	internal StackPanel p;

	internal System.Windows.Controls.CheckBox K;

	internal TextBlock Bu;

	internal TextBlock BV;

	internal System.Windows.Controls.CheckBox k;

	internal TextBlock Bv;

	internal TextBlock BW;

	internal System.Windows.Controls.CheckBox L;

	internal System.Windows.Controls.Button n;

	internal TextBlock Bw;

	internal TextBlock BX;

	internal StackPanel Q;

	internal TextBlock Bx;

	internal System.Windows.Controls.TextBox A;

	internal System.Windows.Controls.TextBox a;

	internal System.Windows.Controls.Button O;

	internal TextBlock BY;

	internal TextBlock By;

	internal System.Windows.Controls.TextBox B;

	internal ShadowBorder C;

	internal UniformGrid c;

	internal System.Windows.Controls.RadioButton n;

	internal System.Windows.Controls.RadioButton O;

	internal System.Windows.Controls.RadioButton o;

	internal System.Windows.Controls.RadioButton P;

	internal System.Windows.Controls.RadioButton p;

	internal TextBlock BZ;

	internal TextBlock Bz;

	internal System.Windows.Controls.Button o;

	internal TextBlock bA;

	internal TextBlock ba;

	internal TextBlock bB;

	internal Grid a;

	internal System.Windows.Controls.Button P;

	internal TextBlock bb;

	internal TextBlock bC;

	internal System.Windows.Controls.Button p;

	internal StackPanel q;

	internal TextBlock bc;

	internal TextBlock bD;

	internal ContentControl E;

	internal System.Windows.Controls.Button Q;

	internal TextBlock bd;

	internal TextBlock bE;

	internal StackPanel R;

	internal Border i;

	internal System.Windows.Controls.Button q;

	internal TextBlock be;

	internal Grid B;

	internal TextBlock bF;

	internal TextBlock bf;

	internal System.Windows.Controls.Button R;

	internal TextBlock bG;

	internal TextBlock bg;

	internal Border J;

	internal TextBlock bH;

	internal System.Windows.Controls.Button r;

	internal System.Windows.Controls.Button S;

	internal DockPanel f;

	internal System.Windows.Controls.Button s;

	internal TextBlock bh;

	internal TextBlock bI;

	internal System.Windows.Controls.Button T;

	internal System.Windows.Shapes.Path b;

	internal TextBlock bi;

	internal System.Windows.Controls.TextBox b;

	internal Border j;

	internal System.Windows.Controls.Button t;

	internal TextBlock bJ;

	internal TextBlock bj;

	internal ContentControl e;

	internal System.Windows.Controls.Button U;

	internal System.Windows.Shapes.Path C;

	internal TextBlock bK;

	internal TextBlock bk;

	internal TextBlock bL;

	internal WrapPanel a;

	internal Border K;

	internal TextBlock bl;

	internal TextBlock bM;

	internal TextBlock bm;

	internal TextBlock bN;

	internal StackPanel r;

	internal System.Windows.Controls.Image c;

	internal TextBlock bn;

	internal TextBlock bO;

	internal System.Windows.Controls.Button u;

	internal StackPanel S;

	internal System.Windows.Controls.CheckBox l;

	internal TextBlock bo;

	internal TextBlock bP;

	internal System.Windows.Controls.CheckBox M;

	internal TextBlock bp;

	internal Ellipse a;

	internal TextBlock bQ;

	internal StackPanel s;

	internal TextBlock bq;

	internal TextBlock bR;

	internal System.Windows.Controls.CheckBox m;

	internal TextBlock br;

	internal TextBlock bS;

	internal ShortcutPicker A;

	internal System.Windows.Controls.Button V;

	internal System.Windows.Controls.Button v;

	internal TextBlock bs;

	internal TextBlock bT;

	internal System.Windows.Controls.Button W;

	internal StackPanel T;

	internal TextBlock bt;

	internal TextBlock bU;

	internal System.Windows.Controls.CheckBox N;

	internal TextBlock bu;

	internal TextBlock bV;

	internal System.Windows.Controls.CheckBox n;

	internal TextBlock bv;

	internal TextBlock bW;

	internal System.Windows.Controls.CheckBox O;

	internal TextBlock bw;

	internal TextBlock bX;

	internal ShortcutPicker a;

	internal System.Windows.Controls.Button w;

	internal System.Windows.Controls.Button X;

	internal TextBlock bx;

	internal ShadowBorder c;

	internal UniformGrid D;

	internal System.Windows.Controls.RadioButton Q;

	internal System.Windows.Controls.RadioButton q;

	internal TextBlock bY;

	internal ShadowBorder D;

	internal UniformGrid d;

	internal System.Windows.Controls.RadioButton R;

	internal System.Windows.Controls.RadioButton r;

	internal System.Windows.Controls.RadioButton S;

	internal TextBlock by;

	internal System.Windows.Controls.Button x;

	internal System.Windows.Controls.Button Y;

	internal TextBlock bZ;

	internal TextBlock bz;

	internal TextBlock CA;

	internal TextBlock Ca;

	internal System.Windows.Controls.CheckBox o;

	internal System.Windows.Controls.Button y;

	internal TextBlock CB;

	internal TextBlock Cb;

	internal TextBlock CC;

	internal System.Windows.Controls.CheckBox P;

	internal System.Windows.Controls.Button Z;

	internal TextBlock Cc;

	internal TextBlock CD;

	internal TextBlock Cd;

	internal System.Windows.Controls.Button z;

	internal TextBlock CE;

	internal StackPanel t;

	internal TextBlock Ce;

	internal TextBlock CF;

	internal System.Windows.Controls.Button aA;

	internal System.Windows.Controls.TextBox C;

	internal TextBlock Cf;

	internal TextBlock CG;

	internal ItemsControl B;

	internal StackPanel U;

	internal TextBlock Cg;

	internal TextBlock CH;

	internal System.Windows.Controls.CheckBox p;

	internal TextBlock Ch;

	internal TextBlock CI;

	internal System.Windows.Controls.CheckBox Q;

	internal TextBlock Ci;

	internal TextBlock CJ;

	internal Border k;

	internal System.Windows.Controls.Button aa;

	internal TextBlock Cj;

	internal System.Windows.Controls.CheckBox q;

	internal TextBlock CK;

	internal TextBlock Ck;

	internal StackPanel u;

	internal TextBlock CL;

	internal TextBlock Cl;

	internal Grid b;

	internal ContentControl F;

	internal System.Windows.Controls.Image D;

	internal TextBlock CM;

	internal TextBlock Cm;

	internal System.Windows.Controls.Button aB;

	internal System.Windows.Shapes.Path c;

	internal TextBlock CN;

	internal System.Windows.Controls.Button ab;

	internal TextBlock Cn;

	internal ContentControl f;

	internal AvatarView A;

	internal System.Windows.Controls.Button aC;

	internal System.Windows.Controls.Button ac;

	internal System.Windows.Shapes.Path D;

	internal TextBlock CO;

	internal System.Windows.Controls.Button aD;

	internal TextBlock Co;

	internal TextBlock CP;

	internal ContentControl G;

	internal System.Windows.Controls.Button ad;

	internal TextBlock Cp;

	internal TextBlock CQ;

	internal ContentControl g;

	internal AvatarView a;

	internal System.Windows.Controls.Button aE;

	internal TextBlock Cq;

	internal TextBlock CR;

	internal TextBlock Cr;

	internal TextBlock CS;

	internal System.Windows.Controls.Button ae;

	internal System.Windows.Controls.Button aF;

	internal System.Windows.Shapes.Path d;

	internal TextBlock Cs;

	internal System.Windows.Controls.Button af;

	internal ContentControl H;

	internal TextBlock CT;

	internal TextBlock Ct;

	internal StackPanel V;

	internal TextBlock CU;

	internal TextBlock Cu;

	internal TextBlock CV;

	internal TextBlock Cv;

	internal TextBlock CW;

	internal TextBlock Cw;

	internal TextBlock CX;

	internal TextBlock Cx;

	internal TextBlock CY;

	internal TextBlock Cy;

	internal TextBlock CZ;

	internal TextBlock Cz;

	internal System.Windows.Controls.Button aG;

	internal StackPanel v;

	internal TextBlock cA;

	internal System.Windows.Controls.Image d;

	internal TextBlock ca;

	internal System.Windows.Controls.Button ag;

	internal System.Windows.Controls.Button aH;

	internal System.Windows.Shapes.Path E;

	internal TextBlock cB;

	internal StackPanel W;

	internal TextBlock cb;

	internal TextBlock cC;

	internal Grid C;

	internal Border L;

	internal TextBlock cc;

	internal TextBlock cD;

	internal System.Windows.Controls.Label A;

	internal System.Windows.Controls.TextBox c;

	internal TextBlock cd;

	internal StackPanel w;

	internal System.Windows.Controls.Button ah;

	internal TextBlock cE;

	internal TextBlock ce;

	internal System.Windows.Controls.Button aI;

	internal System.Windows.Shapes.Path e;

	internal TextBlock cF;

	internal TextBlock cf;

	internal TextBlock cG;

	internal Run B;

	internal Run b;

	internal Run C;

	internal ContentControl h;

	internal AvatarCropDialog A;

	private bool m_N;

	private bool FeedbackBusy => this.m_A != FeedbackPhase.Idle;

	public bool PdfWorkspaceActive => (bool)GetValue(MainWindow.A);

	public bool CanRelease
	{
		get
		{
			bool flag = !base.IsVisible && base.OwnedWindows.Count == 0 && !this.m_K && !FeedbackBusy && this.c.Text.Length == 0 && this.m_A.Count == 0;
			if (flag)
			{
				object content = this.h.Content;
				bool flag2 = ((content == null || content is global::a.M { IsIdle: not false }) ? true : false);
				flag = flag2;
			}
			return flag;
		}
	}

	public string? CurrentPage
	{
		get
		{
			return this.C.Children.OfType<System.Windows.Controls.RadioButton>().FirstOrDefault((System.Windows.Controls.RadioButton P_0) => P_0.IsChecked == true)?.Name;
		}
		set
		{
			if (text != null && FindName(text) is System.Windows.Controls.RadioButton { Visibility: Visibility.Visible } radioButton)
			{
				radioButton.IsChecked = true;
			}
		}
	}

	private (System.Windows.Controls.RadioButton Nav, System.Windows.Controls.Panel Page)[] NavPages => new(System.Windows.Controls.RadioButton, System.Windows.Controls.Panel)[14]
	{
		(this.a, this.c),
		(this.B, this.H),
		(this.b, this.e),
		(this.C, this.l),
		(this.c, this.o),
		(this.D, this.P),
		(this.d, this.q),
		(this.E, this.s),
		(this.e, this.T),
		(this.F, this.t),
		(this.f, this.U),
		(this.G, this.u),
		(this.g, this.V),
		(this.H, this.v)
	};

	internal static string? A(global::A.M P_0)
	{
		if (P_0.Email != null)
		{
			string avatar = P_0.Avatar;
			if (avatar != null && (!A(avatar) || P_0.Premium))
			{
				return avatar;
			}
		}
		return null;
	}

	private static bool A(string P_0)
	{
		if (!P_0.EndsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BQ(), StringComparison.Ordinal))
		{
			return AvatarView.A(P_0);
		}
		return true;
	}

	private void A()
	{
		string nameText = this.m_A.Name ?? this.m_A.Email;
		AvatarView[] array = new AvatarView[2] { this.A, this.a };
		foreach (AvatarView obj in array)
		{
			obj.Avatar = A(this.m_A);
			obj.NameText = nameText;
			obj.Seed = this.m_A.Uid ?? this.m_A.Email;
		}
		System.Windows.Controls.Button[] array2 = new System.Windows.Controls.Button[2] { this.aC, this.aE };
		foreach (System.Windows.Controls.Button obj2 in array2)
		{
			obj2.ToolTip = global::a.A.Account_ChangeAvatar;
			AutomationProperties.SetName(obj2, global::a.A.Account_ChangeAvatar);
		}
		a();
	}

	private void OnAvatarEdit(object sender, RoutedEventArgs e)
	{
		this.m_A = !this.m_A;
		a();
	}

	private void a()
	{
		ContentControl contentControl = this.G;
		object content = (this.H.Content = null);
		contentControl.Content = content;
		this.G.Visibility = E(this.m_A && !this.m_A.Premium);
		this.H.Visibility = E(this.m_A && this.m_A.Premium);
		if (this.m_A && this.m_A.Email != null)
		{
			(this.m_A.Premium ? this.H : this.G).Content = B();
		}
	}

	private Border B()
	{
		bool premium = this.m_A.Premium;
		TextBlock element = new TextBlock
		{
			Text = global::a.A.Account_ChooseAvatar,
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = (premium ? A(4282198536u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())))
		};
		TextBlock element2 = new TextBlock
		{
			Text = (premium ? global::a.A.Account_GoldUnlocked : global::a.A.Account_GoldLocked),
			FontSize = 12.5,
			Foreground = (premium ? A(4285222422u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()))),
			VerticalAlignment = VerticalAlignment.Center
		};
		DockPanel.SetDock(element2, Dock.Right);
		WrapPanel wrapPanel = new WrapPanel();
		AutomationProperties.SetName(wrapPanel, global::a.A.Account_ChooseAvatar);
		wrapPanel.Children.Add(a((string?)null));
		bool flag = AvatarView.A(this.m_A.Avatar);
		if (flag)
		{
			wrapPanel.Children.Add(a(this.m_A.Avatar));
		}
		wrapPanel.Children.Add(a(flag));
		foreach (string id in AvatarView.Ids)
		{
			wrapPanel.Children.Add(a(id));
		}
		TextBlock element3 = new TextBlock
		{
			Text = ((flag && !premium) ? global::a.A.Account_AvatarHidden : global::a.A.Account_AvatarFoot),
			FontSize = 12.0,
			LineHeight = 18.0,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 6.0, 8.0, 8.0),
			Foreground = (premium ? A(4285222422u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq())))
		};
		StackPanel stackPanel = new StackPanel
		{
			Children = 
			{
				(UIElement)new DockPanel
				{
					Margin = new Thickness(0.0, 0.0, 8.0, 14.0),
					Children = 
					{
						(UIElement)element2,
						(UIElement)element
					}
				},
				(UIElement)wrapPanel,
				(UIElement)element3
			}
		};
		Border border = A(premium);
		Border border2 = new Border
		{
			CornerRadius = new CornerRadius(16.0),
			Padding = new Thickness(18.0, 18.0, 10.0, 10.0),
			Background = (premium ? A(2583691263u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR()))),
			AllowDrop = true,
			Child = new Grid
			{
				Children = 
				{
					(UIElement)stackPanel,
					(UIElement)border
				}
			}
		};
		A(border2, stackPanel, border, premium);
		return border2;
	}

	private Border A(bool P_0)
	{
		System.Windows.Media.Brush brush = (P_0 ? A(4282198536u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br())));
		System.Windows.Shapes.Path element = new System.Windows.Shapes.Path
		{
			Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BS()),
			Stroke = brush,
			StrokeThickness = 1.8,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};
		Viewbox element2 = new Viewbox
		{
			Width = 26.0,
			Height = 26.0,
			Child = new Canvas
			{
				Width = 24.0,
				Height = 24.0,
				Children = { (UIElement)element }
			}
		};
		TextBlock element3 = new TextBlock
		{
			Text = (P_0 ? global::a.A.Account_DropPhoto : global::a.A.Crop_PremiumOnly),
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = brush,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		TextBlock element4 = new TextBlock
		{
			Text = (P_0 ? global::a.A.Account_DropPhotoKinds : global::a.A.Account_DropPremium),
			FontSize = 12.5,
			Foreground = (P_0 ? A(4285222422u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()))),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		System.Windows.Shapes.Rectangle element5 = new System.Windows.Shapes.Rectangle
		{
			RadiusX = 16.0,
			RadiusY = 16.0,
			StrokeThickness = 2.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			Stroke = (P_0 ? A(4287257106u) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs())))
		};
		return new Border
		{
			Margin = new Thickness(-18.0, -18.0, -10.0, -10.0),
			CornerRadius = new CornerRadius(16.0),
			Background = (P_0 ? A(4076861670u) : A((SolidColorBrush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT()), 240)),
			Visibility = Visibility.Collapsed,
			IsHitTestVisible = false,
			Child = new Grid
			{
				Children = 
				{
					(UIElement)element5,
					(UIElement)new StackPanel
					{
						VerticalAlignment = VerticalAlignment.Center,
						Children = 
						{
							(UIElement)element2,
							(UIElement)element3,
							(UIElement)element4
						}
					}
				}
			}
		};
	}

	private static SolidColorBrush A(SolidColorBrush P_0, byte P_1)
	{
		return new SolidColorBrush(System.Windows.Media.Color.FromArgb(P_1, P_0.Color.R, P_0.Color.G, P_0.Color.B));
	}

	private void A(Border P_0, UIElement P_1, Border P_2, bool P_3)
	{
		ag CS_0024_003C_003E8__locals19 = new ag();
		CS_0024_003C_003E8__locals19.A = P_2;
		CS_0024_003C_003E8__locals19.A = P_1;
		CS_0024_003C_003E8__locals19.A = P_3;
		CS_0024_003C_003E8__locals19.a = P_0;
		CS_0024_003C_003E8__locals19.A = this;
		CS_0024_003C_003E8__locals19.a.DragEnter += delegate(object obj, System.Windows.DragEventArgs e)
		{
			bool dataPresent = e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop);
			e.Effects = ((dataPresent & CS_0024_003C_003E8__locals19.A) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
			CS_0024_003C_003E8__locals19.A(dataPresent);
			e.Handled = true;
		};
		CS_0024_003C_003E8__locals19.a.DragOver += delegate(object obj, System.Windows.DragEventArgs e)
		{
			e.Effects = ((e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop) & CS_0024_003C_003E8__locals19.A) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
			e.Handled = true;
		};
		CS_0024_003C_003E8__locals19.a.DragLeave += delegate(object obj, System.Windows.DragEventArgs e)
		{
			System.Windows.Point position = e.GetPosition(CS_0024_003C_003E8__locals19.a);
			if (position.X <= 0.0 || position.Y <= 0.0 || position.X >= CS_0024_003C_003E8__locals19.a.ActualWidth || position.Y >= CS_0024_003C_003E8__locals19.a.ActualHeight)
			{
				CS_0024_003C_003E8__locals19.A(false);
			}
		};
		CS_0024_003C_003E8__locals19.a.Drop += delegate(object obj, System.Windows.DragEventArgs e)
		{
			CS_0024_003C_003E8__locals19.A(false);
			if (CS_0024_003C_003E8__locals19.A && e.Data.GetData(System.Windows.DataFormats.FileDrop) is string[] array && array.Length > 0)
			{
				CS_0024_003C_003E8__locals19.A.B(array[0]);
			}
			e.Handled = true;
		};
	}

	private static SolidColorBrush A(uint P_0)
	{
		return new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)(P_0 >> 24), (byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0));
	}

	private System.Windows.Controls.Button a(string? id)
	{
		bool A = id != null && MainWindow.A(id) && !this.m_A.Premium;
		bool flag = id == MainWindow.A(this.m_A);
		string text = ((id == null) ? global::a.A.Account_AvatarInitial : (AvatarView.A(id) ? global::a.A.Account_AvatarPhoto : global::a.A.A(id))) + (A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bt() : string.Empty);
		Grid grid = new Grid();
		grid.Children.Add(new AvatarView
		{
			Avatar = id,
			NameText = (this.m_A.Name ?? this.m_A.Email),
			Seed = (this.m_A.Uid ?? this.m_A.Email),
			Size = 54.0,
			Opacity = (A ? 0.45 : 1.0)
		});
		if (A)
		{
			grid.Children.Add(new PremiumBadge
			{
				Width = 22.0,
				Height = 21.0,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, -4.0, -4.0, 0.0)
			});
		}
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BU()),
			Content = grid,
			ToolTip = text
		};
		if (flag)
		{
			button.SetResourceReference(System.Windows.Controls.Control.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
		}
		AutomationProperties.SetName(button, text);
		AutomationProperties.SetItemStatus(button, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bu() : string.Empty);
		button.Click += async delegate
		{
			if (A)
			{
				x();
			}
			else
			{
				await this.m_A.E(id);
			}
		};
		return button;
	}

	private System.Windows.Controls.Button a(bool P_0)
	{
		h CS_0024_003C_003E8__locals18 = new h();
		CS_0024_003C_003E8__locals18.A = this;
		CS_0024_003C_003E8__locals18.A = !this.m_A.Premium;
		CS_0024_003C_003E8__locals18.a = this.m_A.Premium;
		string text = (CS_0024_003C_003E8__locals18.A ? global::a.A.Account_UploadAvatarLocked : (P_0 ? global::a.A.Account_UploadAvatarReplace : global::a.A.Account_UploadAvatar));
		CS_0024_003C_003E8__locals18.A = new System.Windows.Shapes.Path
		{
			Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BV()),
			StrokeThickness = 2.0,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round
		};
		Viewbox element = new Viewbox
		{
			Width = 19.0,
			Height = 19.0,
			Opacity = (CS_0024_003C_003E8__locals18.A ? 0.6 : 1.0),
			Child = new Canvas
			{
				Width = 24.0,
				Height = 24.0,
				Children = { (UIElement)CS_0024_003C_003E8__locals18.A }
			}
		};
		CS_0024_003C_003E8__locals18.A = new System.Windows.Shapes.Rectangle
		{
			RadiusX = 15.0,
			RadiusY = 15.0,
			StrokeThickness = 1.5
		};
		CS_0024_003C_003E8__locals18.A(false);
		Grid grid = new Grid
		{
			Width = 54.0,
			Height = 54.0,
			Children = 
			{
				(UIElement)CS_0024_003C_003E8__locals18.A,
				(UIElement)element
			}
		};
		if (CS_0024_003C_003E8__locals18.A)
		{
			grid.Children.Add(new PremiumBadge
			{
				Width = 22.0,
				Height = 21.0,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, -4.0, -4.0, 0.0)
			});
		}
		System.Windows.Controls.Button button = new System.Windows.Controls.Button();
		button.Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BU());
		button.Content = grid;
		button.ToolTip = text;
		button.MouseEnter += delegate
		{
			CS_0024_003C_003E8__locals18.A(true);
		};
		button.MouseLeave += delegate
		{
			CS_0024_003C_003E8__locals18.A(false);
		};
		button.GotKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals18.A(true);
		};
		button.LostKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals18.A(false);
		};
		AutomationProperties.SetName(button, text);
		button.Click += delegate
		{
			if (CS_0024_003C_003E8__locals18.A)
			{
				CS_0024_003C_003E8__locals18.A.x();
			}
			else
			{
				CS_0024_003C_003E8__locals18.A.b();
			}
		};
		return button;
	}

	private void b()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = global::a.A.Account_UploadAvatar,
			CheckFileExists = true,
			Filter = global::a.A.Photo_Filter + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bv()
		};
		if (openFileDialog.ShowDialog(this) == true)
		{
			B(openFileDialog.FileName);
		}
	}

	private void B(string P_0)
	{
		if (!this.m_a)
		{
			this.m_a = true;
			this.A.ChooseWanted += b;
			this.A.PremiumWanted += x;
			this.A.Closed += delegate(bool flag)
			{
				if (flag)
				{
					C();
				}
			};
		}
		this.A.A(P_0, this.m_A.A);
	}

	private void C()
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.Add(this.A);
		list.Add(this.a);
		list.AddRange(c());
		foreach (FrameworkElement item in (IEnumerable<FrameworkElement>)new F<FrameworkElement>(list))
		{
			item.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(Motion.Enabled ? 0.15 : 0.0, 1.0, Motion.Ms(Motion.Enabled ? 450 : 200)));
			if (Motion.Enabled)
			{
				ScaleTransform scaleTransform = new ScaleTransform();
				item.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
				item.RenderTransform = scaleTransform;
				DoubleAnimation animation = new DoubleAnimation(0.9, 1.0, Motion.Ms(450.0))
				{
					EasingFunction = Motion.Bounce
				};
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			}
		}
	}

	private IEnumerable<FrameworkElement> c()
	{
		return from P_0 in new ContentControl[2] { this.G, this.H }.Select((ContentControl P_0) => P_0.Content).OfType<Border>().SelectMany((Border P_0) => A(P_0).OfType<AvatarView>())
			where AvatarView.A(P_0.Avatar)
			select P_0;
	}

	private static IEnumerable<DependencyObject> A(DependencyObject P_0)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(P_0); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(P_0, i);
			yield return child;
			foreach (DependencyObject item in A(child))
			{
				yield return item;
			}
		}
	}

	public void A(global::B.M P_0)
	{
		this.m_A = P_0;
		P_0.Changed += E;
		base.Closed += delegate
		{
			P_0.Changed -= E;
		};
		E();
	}

	public void D()
	{
		Y();
		this.C.IsChecked = true;
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			this.C.BringIntoView();
		}, DispatcherPriority.Loaded);
	}

	private void d()
	{
		aV.Text = global::a.A.Battery_SettingsTitle;
		av.Text = global::a.A.Battery_SettingsDesc;
		this.L.Content = global::a.A.Battery_UseNotch;
		AutomationProperties.SetName(this.e, global::a.A.Battery_SettingsTitle);
		E();
	}

	private void A(global::A.m P_0)
	{
		this.m_B = P_0.DeviceBatteries;
		this.m_b = IslandWindow.a(P_0.IslandNotch, P_0.IslandTopBar);
		this.m_C = !P_0.IslandTopBar;
		this.m_c = global::C.g.A(P_0.Theme);
		this.m_A = new HashSet<string>(P_0.BatteryHidden ?? Array.Empty<string>(), StringComparer.Ordinal);
		E();
	}

	private void E()
	{
		this.e.IsChecked = this.m_B;
		this.e.IsEnabled = this.m_b;
		this.e.Opacity = (this.m_b ? 1.0 : 0.45);
		this.G.Visibility = (this.m_b ? Visibility.Collapsed : Visibility.Visible);
		aW.Text = (this.m_C ? global::a.A.Battery_TopBarOffNote : global::a.A.Battery_PillNote);
		this.L.Visibility = (this.m_C ? Visibility.Collapsed : Visibility.Visible);
		this.N.Children.Clear();
		this.N.Opacity = (this.m_b ? 1.0 : 0.45);
		this.N.IsHitTestVisible = this.m_b;
		if (!this.m_B)
		{
			return;
		}
		this.N.Children.Add(new Border
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BW())
		});
		List<global::B.L> list = (this.m_A?.Devices ?? Array.Empty<global::B.L>()).OrderByDescending((global::B.L P_0) => P_0.Connected).ToList();
		if (list.Count == 0)
		{
			this.N.Children.Add(e());
			return;
		}
		this.N.Children.Add(new TextBlock
		{
			Text = global::a.A.Battery_SettingsDevices,
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()),
			Margin = new Thickness(20.0, 10.0, 20.0, 2.0)
		});
		for (int num = 0; num < list.Count; num++)
		{
			if (num > 0)
			{
				this.N.Children.Add(new Border
				{
					Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BW()),
					Margin = new Thickness(20.0, 0.0, 20.0, 0.0)
				});
			}
			this.N.Children.Add(A(list[num]));
		}
		this.N.Children.Add(new TextBlock
		{
			Text = global::a.A.Battery_Footer,
			FontSize = 12.0,
			LineHeight = 18.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw()),
			Margin = new Thickness(20.0, 6.0, 20.0, 14.0)
		});
	}

	private DockPanel A(global::B.L P_0)
	{
		System.Windows.Controls.CheckBox A = new System.Windows.Controls.CheckBox
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BX()),
			IsChecked = !this.m_A.Contains(P_0.Id)
		};
		AutomationProperties.SetName(A, global::a.A.A(global::a.A.Battery_ShowOnBar, P_0.Name));
		RoutedEventHandler value = delegate
		{
			bool valueOrDefault = A.IsChecked == true;
			if (valueOrDefault == this.m_A.Contains(P_0.Id))
			{
				this.m_A.A(P_0.Id, valueOrDefault);
			}
		};
		A.Checked += value;
		A.Unchecked += value;
		DockPanel.SetDock(A, Dock.Right);
		Grid grid = global::B.k.A(P_0, 32.0, b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()).Color, this.m_c, P_0.Connected);
		grid.Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		DockPanel.SetDock(grid, Dock.Left);
		TextBlock textBlock = new TextBlock
		{
			Text = (P_0.Connected ? (global::B.k.A(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx()) : global::a.A.Battery_NotConnected),
			FontSize = 12.5,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0),
			Foreground = ((P_0.Connected && P_0.Low) ? b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar()) : b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()))
		};
		textBlock.SetValue(Typography.NumeralAlignmentProperty, FontNumeralAlignment.Tabular);
		return new DockPanel
		{
			Margin = new Thickness(20.0, 8.0, 20.0, 8.0),
			LastChildFill = true,
			Children = 
			{
				(UIElement)A,
				(UIElement)grid,
				(UIElement)new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(0.0, 0.0, 14.0, 0.0),
					Children = 
					{
						(UIElement)new TextBlock
						{
							Text = P_0.Name,
							FontSize = 14.0,
							FontWeight = FontWeights.SemiBold,
							Foreground = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()),
							TextTrimming = TextTrimming.CharacterEllipsis
						},
						(UIElement)textBlock
					}
				}
			}
		};
	}

	private StackPanel e()
	{
		return new StackPanel
		{
			Margin = new Thickness(40.0, 22.0, 40.0, 24.0),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			Children = 
			{
				(UIElement)new Grid
				{
					Width = 44.0,
					Height = 44.0,
					Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
					Children = 
					{
						(UIElement)new Ellipse
						{
							Fill = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR())
						},
						(UIElement)new System.Windows.Shapes.Path
						{
							Data = (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BY()),
							Width = 20.0,
							Height = 20.0,
							Stretch = Stretch.Uniform,
							Fill = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq())
						}
					}
				},
				(UIElement)new TextBlock
				{
					Text = global::a.A.Battery_EmptyTitle,
					FontSize = 15.0,
					FontWeight = FontWeights.SemiBold,
					Foreground = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()),
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center
				},
				(UIElement)new TextBlock
				{
					Text = global::a.A.Battery_EmptyBody,
					FontSize = 13.0,
					LineHeight = 19.5,
					MaxWidth = 420.0,
					TextAlignment = TextAlignment.Center,
					TextWrapping = TextWrapping.Wrap,
					Foreground = b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()),
					Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
				}
			}
		};
	}

	private SolidColorBrush b(string P_0)
	{
		return (FindResource(P_0) as SolidColorBrush) ?? System.Windows.Media.Brushes.Gray;
	}

	private void OnBatteryToggle(object sender, RoutedEventArgs e)
	{
		if (this.e.IsChecked == true != this.m_B)
		{
			this.m_A.k(this.e.IsChecked == true);
		}
	}

	private void OnBatteryUseNotch(object sender, RoutedEventArgs e)
	{
		this.m_A.K(true);
	}

	private void F()
	{
		Version A = global::C.H.Version;
		string A2 = A.ToString(2);
		List<global::A.k> list = global::A.K.A().Select(delegate(global::A.j P_0)
		{
			FeatureBadge featureBadge = P_0.A(A);
			string text = featureBadge switch
			{
				FeatureBadge.New => global::a.A.Features_New, 
				FeatureBadge.Updated => global::a.A.Features_Updated, 
				_ => null, 
			};
			IReadOnlyList<string> readOnlyList2;
			IReadOnlyList<string> readOnlyList;
			if (featureBadge != FeatureBadge.Updated)
			{
				readOnlyList = Array.Empty<string>();
				readOnlyList2 = readOnlyList;
			}
			else
			{
				readOnlyList2 = P_0.ChangeList;
			}
			IReadOnlyList<string> readOnlyList3 = readOnlyList2;
			string text2;
			if (text != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Title);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.Description);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = P_0.Title + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + P_0.Description;
			}
			string text3 = text2;
			if (readOnlyList3.Count > 0)
			{
				text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + string.Format(global::a.A.Features_ChangesSpoken, A2, string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), readOnlyList3));
			}
			Geometry icon = (Geometry)FindResource(P_0.Icon);
			bool strokeIcon = P_0.Icon == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bp();
			string title = P_0.Title;
			string description = P_0.Description;
			string badge = text;
			bool isNew = featureBadge == FeatureBadge.New;
			if (readOnlyList3.Count > 0)
			{
				string text4 = string.Format(global::a.A.Features_ChangesIn, A2);
				IReadOnlyList<string> readOnlyList4 = readOnlyList3;
				int num = 0;
				string[] array = new string[1 + readOnlyList4.Count];
				array[num] = text4;
				num++;
				foreach (string item in readOnlyList4)
				{
					array[num] = item;
					num++;
				}
				readOnlyList = new e<string>(array);
			}
			else
			{
				readOnlyList = Array.Empty<string>();
			}
			return new global::A.k(icon, strokeIcon, title, description, badge, isNew, readOnlyList, text3);
		}).ToList();
		this.x.Text = global::a.A.Features_Group;
		this.X.Text = global::A.K.A(global::C.H.VersionText, list.Count((global::A.k P_0) => P_0.IsNew), list.Count((global::A.k P_0) => P_0.Badge != null && !P_0.IsNew));
		AutomationProperties.SetName(this.a, string.Format(global::a.A.Features_ListName, global::C.H.VersionText));
		this.a.ItemsSource = list;
	}

	private void OnFeedbackTextChanged(object sender, TextChangedEventArgs e)
	{
		if (!FeedbackBusy)
		{
			this.m_A = null;
		}
		G();
	}

	private void OnFeedbackKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (((e.Key != Key.V || Keyboard.Modifiers != ModifierKeys.Control) && (e.Key != Key.Insert || Keyboard.Modifiers != ModifierKeys.Shift)) || !NoteEditor.L())
		{
			return;
		}
		e.Handled = true;
		if (FeedbackBusy)
		{
			return;
		}
		global::C.z z;
		try
		{
			System.Windows.IDataObject dataObject = System.Windows.Clipboard.GetDataObject();
			z = ((dataObject != null) ? global::c.A.a(dataObject) : null);
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
		{
			z = null;
		}
		if ((object)z == null)
		{
			return;
		}
		switch (z.Kind)
		{
		case ClipboardKind.Files:
		{
			IReadOnlyList<string> files = z.Files;
			if (files != null)
			{
				A(files);
			}
			break;
		}
		case ClipboardKind.Image:
		{
			BitmapSource bitmap = z.Bitmap;
			if (bitmap != null && !f())
			{
				var (image, uploadFailure) = global::A.q.A(bitmap);
				A(global::a.A.Feedback_PastedName, image, uploadFailure);
			}
			break;
		}
		}
	}

	private void OnAddFeedbackPicture(object sender, RoutedEventArgs e)
	{
		if (!FeedbackBusy && !f())
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = global::a.A.Detail_PickTitle,
				Multiselect = true,
				CheckFileExists = true,
				Filter = global::a.A.Detail_PickPictures + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.By(),
				InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
			};
			if (openFileDialog.ShowDialog(this) == true)
			{
				A(openFileDialog.FileNames);
			}
		}
	}

	private async Task A(IReadOnlyList<string> P_0)
	{
		foreach (string A in P_0)
		{
			if (f())
			{
				return;
			}
			string fileName = System.IO.Path.GetFileName(A);
			if (!global::A.q.A(A))
			{
				C(global::a.A.A(global::a.A.Feedback_NotPicture, fileName));
				continue;
			}
			var (image, uploadFailure) = await Task.Run(() => global::A.q.a(A));
			if (FeedbackBusy || f())
			{
				return;
			}
			this.A(fileName, image, uploadFailure);
		}
	}

	private void A(string P_0, global::A.Q? image, UploadFailure P_2)
	{
		if ((object)image == null)
		{
			C((P_2 == UploadFailure.TooLarge) ? global::a.A.A(global::a.A.Upload_TooLarge, global::C.e.ImageBytes / 1048576) : global::a.A.A(global::a.A.Feedback_Unreadable, P_0));
		}
		else
		{
			this.m_A.Add(new a(P_0, image, A(image.Bytes)));
			this.m_A = null;
			this.m_D = false;
			G();
		}
	}

	private bool f()
	{
		if (this.m_A.Count < 3)
		{
			return false;
		}
		this.m_d = true;
		if (this.m_a == null)
		{
			this.m_a = A(TimeSpan.FromSeconds(4L), delegate
			{
				this.m_d = false;
			});
		}
		this.m_a.Stop();
		this.m_a.Start();
		G();
		return true;
	}

	private void C(string P_0)
	{
		this.m_A = P_0;
		if (this.m_A == null)
		{
			this.m_A = A(TimeSpan.FromSeconds(6L), delegate
			{
				this.m_A = null;
			});
		}
		this.m_A.Stop();
		this.m_A.Start();
		G();
	}

	private DispatcherTimer A(TimeSpan P_0, Action P_1)
	{
		DispatcherTimer A = new DispatcherTimer
		{
			Interval = P_0
		};
		A.Tick += delegate
		{
			A.Stop();
			P_1();
			G();
		};
		return A;
	}

	private static ImageSource? A(byte[] P_0)
	{
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.DecodePixelWidth = 128;
			bitmapImage.StreamSource = new MemoryStream(P_0, writable: false);
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is FileFormatException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException || ex is COMException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private void OnSendFeedback(object sender, RoutedEventArgs e)
	{
		B(true);
	}

	private void OnSendFeedbackWithoutPictures(object sender, RoutedEventArgs e)
	{
		B(false);
	}

	private async Task B(bool P_0)
	{
		if (FeedbackBusy || this.m_A == true || string.IsNullOrWhiteSpace(this.c.Text))
		{
			return;
		}
		this.m_A = null;
		this.m_D = false;
		this.m_A = null;
		List<a> source = (P_0 ? this.m_A.ToList() : new List<a>());
		try
		{
			this.m_A = FeedbackPhase.Uploading;
			foreach (a item in source.Where((a a3) => (object)a3.Url == null))
			{
				a a = (this.m_A = item);
				a.Failed = false;
				G();
				try
				{
					a a2 = a;
					a2.Url = await A(a);
				}
				catch (ShareException ex) when (global::A.r.A(ex) == UploadFailure.DailyLimit)
				{
					this.m_D = true;
					break;
				}
				catch (Exception)
				{
					a.Failed = true;
				}
			}
			this.m_A = null;
			if (!this.m_D && !source.Any((a a3) => a3.Failed))
			{
				this.m_A = FeedbackPhase.Sending;
				G();
				this.m_A = await A(this.c.Text, source.Select((a a3) => a3.Url).ToList());
				if (this.m_A == true)
				{
					this.c.Clear();
					this.m_A.Clear();
				}
			}
		}
		catch (Exception)
		{
			this.m_A = false;
		}
		finally
		{
			this.m_A = null;
			this.m_A = FeedbackPhase.Idle;
			G();
		}
	}

	private Task<Uri> A(a P_0)
	{
		return this.m_A.A(P_0.Image.Bytes, P_0.Image.ContentType);
	}

	private Task<bool> A(string P_0, IReadOnlyList<Uri> P_1)
	{
		return this.m_A.A(P_0, P_1);
	}

	private void G()
	{
		if (this.aI == null)
		{
			return;
		}
		bool feedbackBusy = FeedbackBusy;
		int num = this.m_A.Count((a P_0) => P_0.Failed);
		int count = this.m_A.Count;
		this.c.IsReadOnly = feedbackBusy;
		this.c.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, feedbackBusy ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
		cd.Visibility = ((this.c.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		this.w.Children.Clear();
		foreach (a item in this.m_A)
		{
			this.w.Children.Add(A(item, feedbackBusy));
		}
		this.ah.Visibility = ((count >= 3) ? Visibility.Collapsed : Visibility.Visible);
		this.ah.IsEnabled = !feedbackBusy;
		ce.Text = ((feedbackBusy && count > 0) ? global::a.A.Feedback_UploadFirst : (count switch
		{
			3 => global::a.A.A(global::a.A.Feedback_PicturesFull, 3), 
			0 => global::a.A.Feedback_Prompt, 
			_ => global::a.A.A(global::a.A.Feedback_PictureCount, count, 3), 
		}));
		ce.SetResourceReference(TextBlock.ForegroundProperty, (count == 3 && this.m_d && !feedbackBusy) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR() : ((count == 0) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw()));
		a a = this.m_A;
		int num2 = ((a != null) ? (this.m_A.IndexOf(a) + 1) : 0);
		this.e.Visibility = ((!feedbackBusy) ? Visibility.Collapsed : Visibility.Visible);
		cF.Text = ((this.m_A == FeedbackPhase.Uploading && num2 > 0) ? global::a.A.A(global::a.A.Feedback_Uploading, num2, count) : (feedbackBusy ? global::a.A.Feedback_Sending : ((this.m_A == true) ? global::a.A.Feedback_SentButton : ((num > 0) ? global::a.A.Feedback_TryAgain : global::a.A.Feedback_Send))));
		this.aI.IsEnabled = feedbackBusy || (this.m_A != true && !string.IsNullOrWhiteSpace(this.c.Text));
		CultureInfo cultureInfo = global::a.A.Culture ?? CultureInfo.CurrentCulture;
		cf.Inlines.Clear();
		string text = this.m_A;
		string name;
		string text3;
		if (text == null)
		{
			if (!this.m_D)
			{
				if (num <= 0)
				{
					if (this.m_A != true)
					{
						if (this.m_A != false)
						{
							string text2 = global::a.A.A(global::a.A.Feedback_Counter, this.c.Text.Length.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), cultureInfo), 2000.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), cultureInfo));
							name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw();
							text3 = text2;
						}
						else
						{
							string feedback_Failed = global::a.A.Feedback_Failed;
							name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar();
							text3 = feedback_Failed;
						}
					}
					else
					{
						string feedback_Sent = global::a.A.Feedback_Sent;
						name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz();
						text3 = feedback_Sent;
					}
				}
				else
				{
					string text4 = global::a.A.A((num == 1) ? global::a.A.Feedback_UploadFailedOne : global::a.A.Feedback_UploadFailedMany, num);
					name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar();
					text3 = text4;
				}
			}
			else
			{
				string text5 = global::a.A.A(global::a.A.Feedback_DailyLimit, global::C.e.ImagesPerDay);
				name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar();
				text3 = text5;
			}
		}
		else
		{
			name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR();
			text3 = text;
		}
		cf.Inlines.Add(new Run(text3));
		if (this.m_A == null && this.m_D)
		{
			Hyperlink hyperlink = new Hyperlink(new Run(global::a.A.Feedback_SendWithoutPictures))
			{
				Cursor = System.Windows.Input.Cursors.Hand
			};
			hyperlink.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br());
			hyperlink.Click += OnSendFeedbackWithoutPictures;
			cf.Inlines.Add(new Run(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA()));
			cf.Inlines.Add(hyperlink);
		}
		cf.SetResourceReference(TextBlock.ForegroundProperty, name);
	}

	private FrameworkElement A(a P_0, bool P_1)
	{
		Grid grid = new Grid
		{
			Width = 64.0,
			Height = 64.0,
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
			ToolTip = P_0.Name
		};
		Border border = new Border
		{
			CornerRadius = new CornerRadius(10.0),
			BorderThickness = new Thickness((!P_0.Failed) ? 1 : 2)
		};
		border.SetResourceReference(Border.BorderBrushProperty, P_0.Failed ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
		ImageSource thumb = P_0.Thumb;
		if (thumb != null)
		{
			border.Background = new ImageBrush(thumb)
			{
				Stretch = Stretch.UniformToFill
			};
		}
		else
		{
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bB()),
				Data = (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bb()),
				Width = 20.0,
				Height = 20.0,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center
			};
			path.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
			border.Child = path;
		}
		grid.Children.Add(border);
		if (P_1 && (object)P_0.Url == null)
		{
			bool num = P_0 == this.m_A;
			Border border2 = new Border
			{
				CornerRadius = new CornerRadius(10.0)
			};
			if (num)
			{
				border2.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, 0, 0, 0));
				System.Windows.Shapes.Path child = new System.Windows.Shapes.Path
				{
					Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.an()),
					Margin = new Thickness(0.0),
					Width = 22.0,
					Height = 22.0,
					Stroke = System.Windows.Media.Brushes.White,
					StrokeThickness = 2.5
				};
				border2.Child = child;
			}
			else
			{
				border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
				border2.Opacity = 0.55;
			}
			grid.Children.Add(border2);
		}
		if ((object)P_0.Url != null || P_0.Failed)
		{
			Border border3 = A(P_0.Failed ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC(), System.Windows.HorizontalAlignment.Right, VerticalAlignment.Bottom);
			if (P_0.Failed)
			{
				border3.Child = new TextBlock
				{
					Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bc(),
					FontSize = 11.0,
					FontWeight = FontWeights.Bold,
					Foreground = System.Windows.Media.Brushes.White,
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				};
			}
			else
			{
				border3.Child = new System.Windows.Shapes.Path
				{
					Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bB()),
					Data = (Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bD()),
					Width = 9.0,
					Height = 9.0,
					Fill = System.Windows.Media.Brushes.White
				};
			}
			grid.Children.Add(border3);
		}
		if (!P_1)
		{
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Width = 20.0,
				Height = 20.0,
				Margin = new Thickness(0.0, -5.0, -5.0, 0.0),
				Cursor = System.Windows.Input.Cursors.Hand,
				Focusable = true,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				ToolTip = global::a.A.Feedback_RemovePicture,
				FocusVisualStyle = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bd()),
				Template = g()
			};
			AutomationProperties.SetName(button, global::a.A.Feedback_RemovePicture + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + P_0.Name);
			button.Click += delegate
			{
				this.m_A.Remove(P_0);
				this.m_D = false;
				G();
				if (base.IsActive)
				{
					this.c.Focus();
				}
			};
			grid.Children.Add(button);
		}
		return grid;
	}

	private static Border A(string P_0, System.Windows.HorizontalAlignment P_1, VerticalAlignment P_2)
	{
		Border border = new Border();
		border.Width = 18.0;
		border.Height = 18.0;
		border.CornerRadius = new CornerRadius(9.0);
		border.BorderThickness = new Thickness(2.0);
		border.Margin = new Thickness(0.0, 0.0, -5.0, -5.0);
		border.HorizontalAlignment = P_1;
		border.VerticalAlignment = P_2;
		border.SetResourceReference(Border.BackgroundProperty, P_0);
		border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		return border;
	}

	private static ControlTemplate g()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(10.0));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(2.0));
		frameworkElementFactory.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
		frameworkElementFactory.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(System.Windows.Shapes.Path));
		frameworkElementFactory2.SetValue(System.Windows.Shapes.Path.DataProperty, Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bE()));
		frameworkElementFactory2.SetValue(Shape.StretchProperty, Stretch.Fill);
		frameworkElementFactory2.SetValue(FrameworkElement.WidthProperty, 8.0);
		frameworkElementFactory2.SetValue(FrameworkElement.HeightProperty, 8.0);
		frameworkElementFactory2.SetValue(Shape.StrokeThicknessProperty, 1.6);
		frameworkElementFactory2.SetValue(Shape.StrokeStartLineCapProperty, PenLineCap.Round);
		frameworkElementFactory2.SetValue(Shape.StrokeEndLineCapProperty, PenLineCap.Round);
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory2.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		return new ControlTemplate(typeof(System.Windows.Controls.Button))
		{
			VisualTree = frameworkElementFactory
		};
	}

	public void A(global::J.p P_0)
	{
		this.m_A = P_0;
		Action<global::C.S> A = delegate(global::C.S s)
		{
			bool num = this.m_A.A(s);
			this.m_A = s;
			l();
			if (!num)
			{
				i();
				w();
			}
		};
		P_0.Changed += A;
		base.Closed += delegate
		{
			P_0.Changed -= A;
		};
		this.m_A = P_0.State;
		base.IsVisibleChanged += delegate
		{
			K();
		};
		i();
	}

	public void H()
	{
		Y();
		this.G.IsChecked = true;
	}

	public void h()
	{
		Y();
		this.d.IsChecked = true;
	}

	private void I()
	{
		System.Windows.Controls.RadioButton radioButton = this.d;
		string content = (bc.Text = global::a.A.Nav_Friends);
		radioButton.Content = content;
		bD.Text = global::a.A.Page_Friends;
		bd.Text = global::a.A.Friends_SignInTitle;
		bE.Text = global::a.A.Friends_SignInBody;
		this.Q.Content = global::a.A.Friends_GoToAccount;
		be.Text = global::a.A.Friends_Offline;
		this.q.Content = global::a.A.Friends_Retry;
		bF.Text = global::a.A.Friends_CodeTitle;
		bg.Text = global::a.A.Friends_CodeHint;
		AutomationProperties.SetName(this.R, global::a.A.Friends_CopyCode);
		this.R.ToolTip = global::a.A.Friends_CopyCode;
		bG.Text = global::a.A.Friends_Copied;
		bH.Text = global::a.A.Friends_ChangeConfirm;
		this.r.Content = global::a.A.Friends_Cancel;
		System.Windows.Controls.Button button = this.S;
		object content2 = (this.s.Content = global::a.A.Friends_ChangeCode);
		button.Content = content2;
		bh.Text = global::a.A.Friends_Changed;
		bI.Text = global::a.A.Friends_EnterTitle;
		bi.Text = global::a.A.Friends_Add;
		AutomationProperties.SetName(this.b, global::a.A.Friends_EnterTitle);
		bj.Text = global::a.A.Friends_EnterHint;
		this.t.Content = global::a.A.Friends_GetPremium;
		bk.Text = global::a.A.Friends_InviteTitle;
		bL.Text = global::a.A.Friends_InviteBody;
		bK.Text = global::a.A.Friends_CopyInvite;
		this.u.Content = global::a.A.Friends_CopyInvite;
		bM.Text = global::a.A.Friends_InviteCopied;
		bN.Text = global::a.A.Friends_ListTitle;
		bn.Text = global::a.A.Friends_EmptyTitle;
		bO.Text = global::a.A.Friends_EmptyBody;
		A(this.l, bo, global::a.A.Friends_ShowInvite);
		bP.Text = global::a.A.Friends_ShowInviteHelp;
		A(this.M, bp, global::a.A.Friends_ShowActive);
		bQ.Text = global::a.A.Friends_ShowActiveHelp;
		this.c.Source = global::b.h.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bF());
		J();
		i();
	}

	private void i()
	{
		global::C.S s = this.m_A;
		this.d.Visibility = this.G.Visibility;
		this.E.Visibility = E(!s.SignedIn);
		this.R.Visibility = E(s.SignedIn);
		if (s.SignedIn)
		{
			this.i.Visibility = E(!s.Connected);
			bf.Text = s.Code ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bf();
			System.Windows.Controls.Button button = this.R;
			bool isEnabled = (this.s.IsEnabled = s.Code != null);
			button.IsEnabled = isEnabled;
			bool flag2 = !s.Premium && s.List.Count >= 20;
			this.b.IsEnabled = !flag2 && !this.m_E;
			this.T.IsEnabled = !flag2 && !this.m_E && this.b.Text.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bG(), string.Empty).Length == 8;
			this.b.Visibility = E(this.m_E);
			System.Windows.Controls.Button button2 = this.U;
			isEnabled = (this.u.IsEnabled = !this.m_e);
			button2.IsEnabled = isEnabled;
			this.C.Visibility = E(this.m_e);
			bm.Text = global::a.A.A(s.Premium, s.List.Count);
			bm.Foreground = (flag2 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 138, 44)) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq())));
			this.r.Visibility = E(s.List.Count == 0);
			this.m_j = true;
			this.l.IsChecked = s.ShowInvite;
			this.M.IsChecked = s.ShowActive;
			this.m_j = false;
			this.a.Fill = (s.ShowActive ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC())) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg())));
			A(s);
		}
	}

	private void A(global::C.S P_0)
	{
		this.S.Children.Clear();
		foreach (FriendInfo A in P_0.ByNewestStatus)
		{
			string text = A.Name ?? global::a.A.Friends_Unnamed;
			bool A2 = P_0.a(A.Uid);
			AvatarView element = new AvatarView
			{
				Avatar = A.Avatar,
				NameText = text,
				Seed = A.Uid,
				Size = 40.0
			};
			Ellipse element2 = new Ellipse
			{
				Width = 11.0,
				Height = 11.0,
				Fill = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC()),
				Stroke = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS()),
				StrokeThickness = 2.5,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Bottom,
				Margin = new Thickness(0.0, 0.0, -3.0, -3.0),
				Visibility = E(P_0.A(A.Uid)),
				ToolTip = global::a.A.Friends_ActiveNow
			};
			AutomationProperties.SetName(element2, global::a.A.Friends_ActiveNow);
			StackPanel stackPanel = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = text,
				FontSize = 14.5,
				FontWeight = FontWeights.SemiBold,
				Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())
			});
			if (A2)
			{
				stackPanel.Children.Add(new Border
				{
					Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
					Padding = new Thickness(8.0, 1.0, 8.0, 1.0),
					CornerRadius = new CornerRadius(999.0),
					Background = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR()),
					VerticalAlignment = VerticalAlignment.Center,
					Child = new TextBlock
					{
						Text = global::a.A.Friends_Muted,
						FontSize = 11.5,
						FontWeight = FontWeights.SemiBold,
						Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq())
					}
				});
			}
			System.Windows.Controls.Button A3 = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bH()),
				Content = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bh(),
				Tag = A.Uid
			};
			AutomationProperties.SetName(A3, global::a.A.A(global::a.A.Friends_More, text));
			A3.Click += delegate
			{
				this.A(A3, A.Uid, A2);
			};
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(20.0, 10.0, 14.0, 10.0),
				Opacity = (A2 ? 0.6 : 1.0)
			};
			Grid grid = new Grid
			{
				Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
			};
			grid.Children.Add(element);
			grid.Children.Add(element2);
			DockPanel.SetDock(grid, Dock.Left);
			DockPanel.SetDock(A3, Dock.Right);
			dockPanel.Children.Add(grid);
			dockPanel.Children.Add(A3);
			dockPanel.Children.Add(new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center,
				Children = 
				{
					(UIElement)stackPanel,
					(UIElement)new TextBlock
					{
						Text = MainWindow.A(A),
						FontSize = 13.0,
						Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()),
						TextTrimming = TextTrimming.CharacterEllipsis,
						Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
					}
				}
			});
			this.S.Children.Add(new Border
			{
				BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0),
				BorderBrush = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba()),
				Child = dockPanel
			});
			if (this.m_B == A.Uid)
			{
				this.S.Children.Add(this.A(A.Uid, text));
			}
		}
	}

	private static string A(FriendInfo P_0)
	{
		if (P_0.HasStatus)
		{
			DateTimeOffset? statusAt = P_0.StatusAt;
			if (statusAt.HasValue)
			{
				DateTimeOffset valueOrDefault = statusAt.GetValueOrDefault();
				string text = (P_0.Video ? global::a.A.Video_Posted : (P_0.Photo ? global::a.A.Photo_Posted : P_0.Status));
				TimeSpan timeSpan = DateTimeOffset.UtcNow - valueOrDefault;
				string text2 = ((timeSpan < TimeSpan.FromMinutes(1L)) ? global::a.A.Friends_JustNow : ((timeSpan < TimeSpan.FromHours(1)) ? global::a.A.A(global::a.A.Friends_Minutes, (int)timeSpan.TotalMinutes) : global::a.A.A(global::a.A.Friends_Hours, (int)timeSpan.TotalHours)));
				return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text2;
			}
		}
		return global::a.A.Friends_NoStatus;
	}

	private void A(System.Windows.Controls.Button P_0, string P_1, bool P_2)
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem
		{
			Header = (P_2 ? global::a.A.Friends_Unmute : global::a.A.Friends_Mute)
		};
		menuItem.Click += delegate
		{
			this.m_A?.B(P_1, !P_2);
		};
		System.Windows.Controls.MenuItem menuItem2 = new System.Windows.Controls.MenuItem
		{
			Header = global::a.A.Friends_Remove,
			Tag = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bI()
		};
		menuItem2.Click += delegate
		{
			this.m_B = P_1;
			i();
		};
		P_0.ContextMenu = new System.Windows.Controls.ContextMenu
		{
			Items = 
			{
				(object)menuItem,
				(object)menuItem2
			},
			PlacementTarget = P_0,
			Placement = PlacementMode.Custom,
			HorizontalOffset = 0.0,
			VerticalOffset = 0.0,
			CustomPopupPlacementCallback = (System.Windows.Size size2, System.Windows.Size size, System.Windows.Point point) => new CustomPopupPlacement[1]
			{
				new CustomPopupPlacement(new System.Windows.Point(size.Width - size2.Width + 12.0, size.Height - 4.0), PopupPrimaryAxis.Horizontal)
			}
		};
		P_0.ContextMenu.IsOpen = true;
	}

	private Border A(string P_0, string P_1)
	{
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi()),
			Height = 30.0,
			Content = global::a.A.Friends_Cancel
		};
		button.Click += delegate
		{
			this.m_B = null;
			i();
		};
		System.Windows.Controls.Button A = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bf()),
			Height = 30.0,
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
			Content = global::a.A.Friends_RemoveButton
		};
		A.Click += async delegate
		{
			A.IsEnabled = false;
			try
			{
				await this.m_A.f(P_0);
				this.m_B = null;
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
			{
				A.IsEnabled = true;
			}
			i();
		};
		StackPanel element = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Children = 
			{
				(UIElement)button,
				(UIElement)A
			}
		};
		DockPanel.SetDock(element, Dock.Right);
		Border border = new Border();
		border.Margin = new Thickness(16.0, 0.0, 16.0, 14.0);
		border.Padding = new Thickness(14.0, 10.0, 14.0, 10.0);
		border.CornerRadius = new CornerRadius(14.0);
		border.Background = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aq());
		border.Child = new DockPanel
		{
			Children = 
			{
				(UIElement)element,
				(UIElement)new TextBlock
				{
					Text = global::a.A.A(global::a.A.Friends_RemoveConfirm, P_1),
					FontSize = 13.0,
					Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()),
					TextWrapping = TextWrapping.Wrap,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(0.0, 0.0, 12.0, 0.0)
				}
			}
		};
		return border;
	}

	private void J()
	{
		this.a.Children.Clear();
		string text = ((!global::C.e.A(this.m_A?.PetId ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be())) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be() : (this.m_A?.PetId ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be()));
		foreach (string A in new string[1].Concat(global::b.h.StickerFaces))
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			if (A != null)
			{
				stackPanel.Children.Add(new System.Windows.Controls.Image
				{
					Source = global::b.h.A(text, A),
					Height = 24.0,
					Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
				});
			}
			stackPanel.Children.Add(new TextBlock
			{
				Text = ((A == null) ? global::a.A.Friends_NoSticker : global::a.A.a(A)),
				VerticalAlignment = VerticalAlignment.Center
			});
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi()),
				Height = 36.0,
				Padding = new Thickness(10.0, 0.0, 12.0, 0.0),
				Margin = new Thickness(0.0, 0.0, 8.0, 8.0),
				Content = stackPanel,
				Tag = A
			};
			button.Click += delegate
			{
				this.m_a = A;
				j();
			};
			this.a.Children.Add(button);
		}
		j();
	}

	private void j()
	{
		foreach (System.Windows.Controls.Button child in this.a.Children)
		{
			bool flag = (string)child.Tag == this.m_a;
			child.Background = (flag ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT())) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR())));
			child.Foreground = (flag ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br())) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())));
			AutomationProperties.SetItemStatus(child, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bu() : string.Empty);
		}
	}

	private void K()
	{
		bool flag = base.IsVisible && base.WindowState != WindowState.Minimized && this.q.Visibility == Visibility.Visible;
		this.m_A?.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bJ(), flag);
		if (flag)
		{
			this.m_A?.e();
		}
	}

	private void OnFriendsToAccount(object sender, RoutedEventArgs e)
	{
		this.G.IsChecked = true;
	}

	private async void OnFriendsRetry(object sender, RoutedEventArgs e)
	{
		if (this.m_A != null)
		{
			await this.m_A.a();
		}
	}

	private void OnFriendsCopyCode(object sender, RoutedEventArgs e)
	{
		string code = this.m_A.Code;
		if (code != null && global::c.a.A(code))
		{
			bG.Visibility = Visibility.Visible;
		}
	}

	private void OnFriendsAskRotate(object sender, RoutedEventArgs e)
	{
		this.J.Visibility = Visibility.Visible;
		this.f.Visibility = Visibility.Collapsed;
	}

	private void OnFriendsRotateCancel(object sender, RoutedEventArgs e)
	{
		this.J.Visibility = Visibility.Collapsed;
		this.f.Visibility = Visibility.Visible;
	}

	private async void OnFriendsRotate(object sender, RoutedEventArgs e)
	{
		if (this.m_A != null)
		{
			this.S.IsEnabled = false;
			try
			{
				await this.m_A.b();
				bh.Text = global::a.A.Friends_Changed;
				bG.Visibility = Visibility.Collapsed;
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
			{
				bh.Text = ((ex is FriendsException ex2 && ex2.Error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK()) ? global::a.A.Friends_RateLimited : global::a.A.Friends_Failed);
			}
			this.S.IsEnabled = true;
			bh.Visibility = Visibility.Visible;
			OnFriendsRotateCancel(sender, e);
		}
	}

	private void OnFriendsCodeTyped(object sender, TextChangedEventArgs e)
	{
		string text = new string(this.b.Text.ToUpperInvariant().Where(char.IsLetterOrDigit).Take(8)
			.ToArray());
		string text2 = ((text.Length > 4) ? (text.Substring(0, 4) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bG() + text.Substring(4)) : text);
		if (text2 != this.b.Text)
		{
			this.b.Text = text2;
			this.b.CaretIndex = text2.Length;
		}
		i();
	}

	private void OnFriendsCodeKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Return && this.T.IsEnabled)
		{
			OnFriendsAdd(sender, e);
		}
	}

	private async void OnFriendsAdd(object sender, RoutedEventArgs e)
	{
		if (this.m_A == null || this.m_E)
		{
			return;
		}
		this.m_E = true;
		i();
		try
		{
			FriendInfo friendInfo = await this.m_A.F(this.b.Text);
			a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bj(), global::a.A.A(global::a.A.Friends_Added, friendInfo.Name ?? global::a.A.Friends_Unnamed));
			this.b.Text = string.Empty;
		}
		catch (FriendsException ex)
		{
			string error = ex.Error;
			if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQi()))
			{
				if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQJ()))
				{
					if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQj()))
					{
						if (error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK())
						{
							a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQL(), global::a.A.Friends_RateLimited);
						}
						else
						{
							a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQL(), global::a.A.Friends_Failed);
						}
					}
					else
					{
						a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQL(), global::a.A.Friends_Wrong);
					}
				}
				else if (ex.Who == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQk())
				{
					a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bk(), global::a.A.Friends_LimitYou);
				}
				else
				{
					a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQL(), global::a.A.Friends_LimitThem);
				}
			}
			else
			{
				a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK(), global::a.A.Friends_Already);
			}
		}
		catch (ShareException)
		{
			a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQL(), global::a.A.Friends_Failed);
		}
		finally
		{
			this.m_E = false;
			i();
		}
	}

	private void a(string P_0, string P_1)
	{
		this.j.Visibility = Visibility.Visible;
		bj.Visibility = Visibility.Collapsed;
		bJ.Text = P_1;
		(this.j.Background, bJ.Foreground) = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bj()) ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bL()), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz())) : ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bK()) ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT()), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())) : ((!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bk())) ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aq()), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar())) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ()), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR())))));
		this.t.Visibility = E(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bk());
	}

	private void OnFriendsPremium(object sender, RoutedEventArgs e)
	{
		x();
	}

	private async void OnFriendsInvite(object sender, RoutedEventArgs e)
	{
		if (this.m_A == null || this.m_e)
		{
			return;
		}
		this.m_e = true;
		i();
		try
		{
			FriendInvite friendInvite = await this.m_A.e(this.m_a);
			bool flag = global::c.a.A(friendInvite.Url.AbsoluteUri);
			this.K.Visibility = Visibility.Visible;
			this.K.Background = (System.Windows.Media.Brush)FindResource(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bL() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT());
			bM.Foreground = (System.Windows.Media.Brush)FindResource(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
			bM.Text = (flag ? global::a.A.Friends_InviteCopied : string.Empty);
			bl.Text = friendInvite.Url.Host + friendInvite.Url.AbsolutePath;
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
		{
			this.K.Visibility = Visibility.Visible;
			this.K.Background = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aq());
			bM.Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar());
			bM.Text = ((ex is FriendsException ex2 && ex2.Error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK()) ? global::a.A.Friends_RateLimited : global::a.A.Friends_Failed);
			bl.Text = string.Empty;
		}
		finally
		{
			this.m_e = false;
			i();
		}
	}

	private async void OnFriendsShowInvite(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && this.m_A != null)
		{
			try
			{
				await this.m_A.b(this.l.IsChecked == true);
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
			{
			}
		}
	}

	private async void OnFriendsShowActive(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && this.m_A != null)
		{
			await this.m_A.C(this.M.IsChecked == true);
		}
	}

	private void k()
	{
		(Func<string>, int)[] array = new(Func<string>, int)[3]
		{
			(() => global::a.A.IslandSkin_GroupScenery, 1),
			(() => global::a.A.IslandSkin_GroupCharacters, 2),
			(() => global::a.A.IslandSkin_GroupAfterDark, 3)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(Func<string>, int) tuple = array[num];
			Func<string> item = tuple.Item1;
			int A = tuple.Item2;
			List<global::B.v> list = global::B.W.A.Where((global::B.v P_0) => P_0.Set == A).ToList();
			this.A(item, list.Count, A == 3 && DateTime.Today < MainWindow.m_A, A == 1);
			UniformGrid uniformGrid = new UniformGrid
			{
				Columns = 5
			};
			this.n.Children.Add(uniformGrid);
			if (A == 1)
			{
				this.A(uniformGrid, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl(), () => global::a.A.IslandSkin_None, () => global::a.A.IslandSkin_NoneSub, null);
			}
			foreach (global::B.v A2 in list.OrderBy((global::B.v P_0) => P_0.Id != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGg()))
			{
				this.A(uniformGrid, A2.Id, A2.Name, () => (!(A2.Id == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGg())) ? global::a.A.IslandSkin_Premium : global::a.A.MusicTheme_Free, A2);
			}
		}
	}

	private void A(Func<string> P_0, int P_1, bool P_2, bool P_3)
	{
		TextBlock textBlock = new TextBlock
		{
			FontSize = 12.0,
			FontWeight = FontWeights.Bold,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock textBlock2 = new TextBlock
		{
			Text = P_1.ToString(CultureInfo.CurrentCulture),
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			Opacity = 0.75,
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Margin = new Thickness(0.0, (!P_3) ? 6 : 0, 0.0, 10.0),
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)textBlock2
			}
		};
		if (P_2)
		{
			Border border = new Border
			{
				Padding = new Thickness(7.0, 1.0, 7.0, 1.0),
				CornerRadius = new CornerRadius(8.0),
				Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			TextBlock item = (TextBlock)(border.Child = new TextBlock
			{
				FontSize = 10.5,
				FontWeight = FontWeights.Bold,
				Foreground = System.Windows.Media.Brushes.White
			});
			stackPanel.Children.Add(border);
			this.m_A.Add((item, () => global::a.A.Features_New));
		}
		this.m_A.Add((textBlock, P_0));
		this.n.Children.Add(stackPanel);
	}

	private void OnIslandSkinGetPremium(object sender, RoutedEventArgs e)
	{
		aH();
	}

	private void A(System.Windows.Controls.Panel P_0, string P_1, Func<string> P_2, Func<string> P_3, global::B.v? skin)
	{
		Border border = new Border
		{
			Height = 26.0,
			CornerRadius = new CornerRadius(13.0),
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Top,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(17, 17, 20)),
			Child = new Grid
			{
				Children = 
				{
					(UIElement)new Border
					{
						Width = 30.0,
						Height = 4.0,
						CornerRadius = new CornerRadius(2.0),
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(191, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
						HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
						Margin = new Thickness(10.0, 0.0, 0.0, 0.0)
					},
					(UIElement)new Border
					{
						Width = 14.0,
						Height = 4.0,
						CornerRadius = new CornerRadius(2.0),
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
						HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
						Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
					}
				}
			}
		};
		if ((object)skin != null)
		{
			ImageBrush A = new ImageBrush
			{
				Stretch = Stretch.Fill
			};
			border.IsVisibleChanged += delegate(object obj, DependencyPropertyChangedEventArgs e)
			{
				if ((bool)e.NewValue)
				{
					ImageBrush imageBrush = A;
					if (imageBrush.ImageSource == null)
					{
						ImageSource imageSource = (imageBrush.ImageSource = global::B.v.A(skin.Picture, 480));
					}
				}
			};
			border.Background = A;
			((Grid)border.Child).Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)Math.Round(255.0 * skin.PillScrim), 17, 17, 20));
			border.SizeChanged += delegate(object obj, SizeChangedEventArgs e)
			{
				A.Viewbox = MainWindow.A(skin, e.NewSize.Width);
			};
		}
		TextBlock textBlock = new TextBlock
		{
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		TextBlock textBlock2 = new TextBlock
		{
			FontSize = 11.5,
			Margin = new Thickness(0.0, 3.0, 0.0, 0.0),
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
		FrameworkElement element = textBlock2;
		if ((object)skin != null)
		{
			StackPanel stackPanel = MainWindow.A(skin.Neon);
			stackPanel.Margin = new Thickness(0.0, 3.0, 5.0, 0.0);
			stackPanel.ToolTip = string.Format(CultureInfo.CurrentCulture, global::a.A.ThemeColors_SkinColors, skin.Name());
			element = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal,
				Children = 
				{
					(UIElement)stackPanel,
					(UIElement)textBlock2
				}
			};
		}
		Grid grid = new Grid
		{
			Children = 
			{
				(UIElement)border,
				(UIElement)new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Bottom,
					Children = 
					{
						(UIElement)textBlock,
						(UIElement)element
					}
				}
			}
		};
		PremiumBadge premiumBadge = null;
		if ((object)skin != null)
		{
			premiumBadge = new PremiumBadge
			{
				Width = 22.0,
				Height = 21.0,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Bottom
			};
			grid.Children.Add(premiumBadge);
		}
		System.Windows.Controls.RadioButton radioButton = new System.Windows.Controls.RadioButton
		{
			GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bM(),
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bm()),
			Tag = P_1,
			Content = grid
		};
		radioButton.Checked += OnIslandSkinChecked;
		P_0.Children.Add(radioButton);
		this.m_A.Add(new B(P_1, P_2, P_3, radioButton, textBlock, textBlock2, border, premiumBadge));
	}

	private static Rect A(global::B.v P_0, double P_1)
	{
		double num = P_1 * 38.0 / 26.0;
		var (num2, num3, num4, num5) = global::B.W.A(P_0.Aspect, num, 38.0, P_0.PillAnchor, P_0.PillZoom);
		return new Rect((0.0 - num4) / num2, (0.0 - num5) / num3, num / num2, 38.0 / num3);
	}

	private void L()
	{
		BF.Text = global::a.A.IslandSkin_Title;
		Bf.Text = global::a.A.IslandSkin_Text;
		BG.Text = string.Format(CultureInfo.CurrentCulture, global::a.A.IslandSkin_FreeNote, global::B.W.A.Count - 1);
		this.m.Content = global::a.A.Account_GetPremium;
		foreach (var item3 in this.m_A)
		{
			TextBlock item = item3.Text;
			Func<string> item2 = item3.Name;
			item.Text = item2();
		}
		foreach (B item4 in this.m_A)
		{
			item4.NameText.Text = item4.Name();
			item4.SubText.Text = item4.Sub();
			AutomationProperties.SetName(item4.Button, item4.Name());
		}
	}

	private void a(global::A.m P_0)
	{
		this.h.Visibility = (global::C.e.IsPremium ? Visibility.Collapsed : Visibility.Visible);
		string text = global::B.W.A(P_0.IslandSkin, global::C.e.IsPremium)?.Id ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();
		foreach (B item in this.m_A)
		{
			item.Button.IsChecked = item.Id == text;
			bool flag = !global::B.W.a(item.Id, global::C.e.IsPremium);
			item.Pill.Opacity = (flag ? 0.6 : 1.0);
			item.Button.ToolTip = (flag ? global::a.A.IslandSkin_PremiumLock : null);
			if (item.Badge != null)
			{
				item.Badge.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	private void OnIslandSkinChecked(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { Tag: string tag })
		{
			if (!global::B.W.a(tag, global::C.e.IsPremium))
			{
				aH();
			}
			this.m_A.b(tag);
		}
	}

	private void l()
	{
		bool flag = this.m_A.Email != null;
		if (!flag && this.m_F)
		{
			n();
		}
		if (this.m_F && this.m_A == MeStage.Live)
		{
			DateTimeOffset? pairedAt = this.m_A.PairedAt;
			if (pairedAt.HasValue)
			{
				DateTimeOffset valueOrDefault = pairedAt.GetValueOrDefault();
				if (valueOrDefault >= this.m_A)
				{
					this.m_A = MeStage.Done;
					this.m_B?.Stop();
				}
			}
		}
		bool flag2 = flag && this.m_A.Phone && !this.m_F;
		this.B.Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
		this.b.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		TextBlock textBlock = this.k;
		string text = (this.M.Text = global::a.A.Me_Title);
		textBlock.Text = text;
		this.L.Text = global::a.A.Me_Desc;
		this.b.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		this.l.Text = global::a.A.Me_SignInFirst;
		this.m.Text = global::a.A.A(global::a.A.Me_InUse, N());
		this.E.Content = ((!flag) ? global::a.A.Account_SignIn : (this.m_F ? global::a.A.Me_HideCode : global::a.A.Me_SignIn));
		this.e.Content = global::a.A.Me_SignInAnother;
		this.C.Visibility = ((!this.m_F) ? Visibility.Collapsed : Visibility.Visible);
		C(false);
		if (this.m_F)
		{
			M();
		}
	}

	private void M()
	{
		bool flag = this.m_A == MeStage.Live;
		this.c.Visibility = ((this.m_A == MeStage.Failed) ? Visibility.Collapsed : Visibility.Visible);
		this.d.Visibility = ((this.m_A != MeStage.Failed) ? Visibility.Collapsed : Visibility.Visible);
		this.c.SetResourceReference(Border.BackgroundProperty, (this.m_A == MeStage.Expired) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
		this.N.Text = global::a.A.Me_CodeLabel;
		this.N.Foreground = System.Windows.Media.Brushes.White;
		if (this.m_A == MeStage.Expired)
		{
			this.N.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
		}
		System.Windows.Controls.Image image = this.b;
		MeStage meStage = this.m_A;
		bool flag2 = ((meStage == MeStage.Expired || meStage == MeStage.Done) ? true : false);
		image.Opacity = ((flag2 || (flag && (object)this.m_A == null)) ? 0.18 : 1.0);
		this.D.Visibility = ((this.m_A != MeStage.Done) ? Visibility.Collapsed : Visibility.Visible);
		this.n.Visibility = ((this.m_A != MeStage.Expired) ? Visibility.Collapsed : Visibility.Visible);
		this.n.Text = global::a.A.Me_Expired;
		DependencyObject element = this.b;
		AutomationProperties.SetName(element, this.m_A switch
		{
			MeStage.Expired => global::a.A.Me_CodeExpiredName, 
			MeStage.Done => global::a.A.Me_CodeUsedName, 
			_ => global::a.A.Me_CodeName, 
		});
		this.F.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		TextBlock textBlock = this.R;
		Visibility visibility = (this.f.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible));
		textBlock.Visibility = visibility;
		this.f.Style = (Style)FindResource((this.m_A == MeStage.Done) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bN());
		switch (this.m_A)
		{
		case MeStage.Live:
			this.O.Text = global::a.A.Me_Title;
			this.o.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bn() + global::a.A.Me_LoginStep1;
			A(this.P, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bO(), global::a.A.Me_LoginStep2, global::a.A.Me_ScanQr);
			A(this.p, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bo(), global::a.A.Me_LoginStep3, this.m_A.Email ?? string.Empty);
			this.F.Content = global::a.A.Me_Refresh;
			this.q.Text = global::a.A.Me_CodeFoot;
			m();
			break;
		case MeStage.Expired:
			this.O.Text = global::a.A.Me_ExpiredTitle;
			this.R.Text = global::a.A.Me_ExpiredBody;
			this.f.Content = global::a.A.Me_ShowNewCode;
			break;
		case MeStage.Failed:
			this.O.Text = global::a.A.Me_CodeFailed;
			this.R.Text = global::a.A.Me_CodeFailedBody;
			this.f.Content = global::a.A.Feedback_TryAgain;
			break;
		case MeStage.Done:
			this.O.Text = global::a.A.A(global::a.A.Me_DoneTitle, N());
			this.R.Text = global::a.A.A(global::a.A.Me_DoneBody, N());
			this.f.Content = global::a.A.Me_Done;
			break;
		}
	}

	private void m()
	{
		int num = (((object)this.m_A == null) ? 60 : ((int)Math.Ceiling(Math.Max(0.0, (this.m_A.ExpiresAt - DateTimeOffset.UtcNow).TotalSeconds))));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num / 60);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
		defaultInterpolatedStringHandler.AppendFormatted(num % 60, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string me_NewCodeIn = global::a.A.Me_NewCodeIn;
		int num2 = me_NewCodeIn.IndexOf(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bQ(), StringComparison.Ordinal);
		this.Q.Inlines.Clear();
		this.Q.Inlines.Add(new Run(me_NewCodeIn.Substring(0, num2)));
		this.Q.Inlines.Add(new Bold(new Run(text))
		{
			Foreground = (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())
		});
		this.Q.Inlines.Add(new Run(me_NewCodeIn.Substring(num2 + 3)));
		AutomationProperties.SetName(this.Q, global::a.A.A(global::a.A.Me_NewCodeInName, num));
	}

	private static void A(TextBlock P_0, string P_1, string P_2, string P_3)
	{
		int num = P_2.IndexOf(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bQ(), StringComparison.Ordinal);
		P_0.Inlines.Clear();
		P_0.Inlines.Add(new Run(P_1 + P_2.Substring(0, num)));
		P_0.Inlines.Add(new Bold(new Run(P_3)));
		P_0.Inlines.Add(new Run(P_2.Substring(num + 3)));
	}

	private string N()
	{
		string phoneName = this.m_A.PhoneName;
		if (phoneName == null || phoneName.Length <= 0)
		{
			return global::a.A.Capture_YourPhone;
		}
		return phoneName;
	}

	private void OnMeAction(object sender, RoutedEventArgs e)
	{
		if (this.m_A.Email == null)
		{
			this.G.IsChecked = true;
			OnSignIn(sender, e);
			return;
		}
		if (this.m_F && sender == this.E)
		{
			n();
		}
		else
		{
			this.m_F = true;
			this.m_B = 0;
			O();
		}
		l();
	}

	private void OnMeNewCode(object sender, RoutedEventArgs e)
	{
		this.m_B = 0;
		O();
	}

	private void OnMeQrButton(object sender, RoutedEventArgs e)
	{
		if (this.m_A == MeStage.Done)
		{
			n();
			l();
		}
		else
		{
			this.m_B = 0;
			O();
		}
	}

	private void n()
	{
		this.m_F = false;
		this.m_A = null;
		this.m_b++;
		this.m_B?.Stop();
	}

	private async Task O()
	{
		int num = ++this.m_b;
		this.m_A = MeStage.Live;
		this.m_A = null;
		this.m_B++;
		l();
		PairCode pairCode = null;
		try
		{
			global::J.p p = this.m_A;
			PairCode pairCode2 = ((p == null) ? null : (await p.D()));
			pairCode = pairCode2;
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
		{
		}
		if (num != this.m_b || !this.m_F)
		{
			return;
		}
		if ((object)pairCode == null)
		{
			this.m_A = MeStage.Failed;
			l();
			return;
		}
		this.m_A = pairCode;
		this.m_A = DateTimeOffset.UtcNow;
		this.b.Source = global::a.k.A(pairCode.Link.AbsoluteUri);
		if (this.m_B == null)
		{
			this.m_B = o();
		}
		this.m_B.Start();
		l();
	}

	private DispatcherTimer o()
	{
		DispatcherTimer dispatcherTimer = new DispatcherTimer(DispatcherPriority.Background, base.Dispatcher);
		dispatcherTimer.Interval = TimeSpan.FromSeconds(1L);
		dispatcherTimer.Tick += delegate
		{
			if (!base.IsVisible)
			{
				n();
				l();
			}
			else if ((object)this.m_A != null && this.m_A == MeStage.Live)
			{
				if (this.m_A.ExpiresAt > DateTimeOffset.UtcNow)
				{
					m();
				}
				else if (this.m_B < 3)
				{
					O();
				}
				else
				{
					this.m_B.Stop();
					this.m_A = MeStage.Expired;
					l();
				}
			}
		};
		return dispatcherTimer;
	}

	private void P()
	{
		foreach (global::b.c item in global::b.D.A)
		{
			(Grid, global::b.C, global::b.b) tuple = c(item.Id);
			Grid A = tuple.Item1;
			global::b.C A2 = tuple.Item2;
			global::b.b A3 = tuple.Item3;
			Viewbox element = new Viewbox
			{
				Height = 24.0,
				Stretch = Stretch.Uniform,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
				Child = A
			};
			TextBlock textBlock = new TextBlock
			{
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold,
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			TextBlock textBlock2 = new TextBlock
			{
				FontSize = 11.5,
				Margin = new Thickness(0.0, 3.0, 0.0, 0.0),
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
			StackPanel stackPanel = (global::b.E.A.Contains(item.Id) ? MainWindow.A(MainWindow.m_A) : null);
			FrameworkElement element2 = textBlock;
			if (stackPanel != null)
			{
				stackPanel.Margin = new Thickness(5.0, 1.0, 0.0, 0.0);
				element2 = new StackPanel
				{
					Orientation = System.Windows.Controls.Orientation.Horizontal,
					Children = 
					{
						(UIElement)textBlock,
						(UIElement)stackPanel
					}
				};
			}
			StackPanel element3 = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Bottom,
				Children = 
				{
					(UIElement)element2,
					(UIElement)textBlock2
				}
			};
			Grid grid = new Grid
			{
				Children = 
				{
					(UIElement)element,
					(UIElement)element3
				}
			};
			System.Windows.Controls.RadioButton radioButton = new System.Windows.Controls.RadioButton
			{
				GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bq(),
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bm()),
				Tag = item.Id,
				Content = grid
			};
			grid.SizeChanged += delegate(object P_0, SizeChangedEventArgs P_1)
			{
				MainWindow.A(A, A3, P_1.NewSize.Width);
				MainWindow.A(A2, A);
			};
			radioButton.Checked += OnMusicThemeChecked;
			this.C.Children.Add(radioButton);
			this.m_A.Add(new C(item, radioButton, A2, A, textBlock, textBlock2, stackPanel));
			MainWindow.A(A2, A);
		}
		StackPanel stackPanel2 = this.m_A;
		Thickness margin = (this.m_A.Margin = new Thickness(0.0, 0.0, 7.0, 0.0));
		stackPanel2.Margin = margin;
		this.m.Content = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Children = 
			{
				(UIElement)this.m_A,
				(UIElement)this.m_A
			}
		};
		this.N.Content = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Children = 
			{
				(UIElement)this.m_A,
				(UIElement)this.m_a
			}
		};
	}

	private static StackPanel A((System.Windows.Media.Color A, System.Windows.Media.Color B) tones)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		System.Windows.Media.Color[] array = new System.Windows.Media.Color[2] { tones.A, tones.B };
		foreach (System.Windows.Media.Color color in array)
		{
			stackPanel.Children.Add(new Ellipse
			{
				Width = 8.0,
				Height = 8.0,
				Margin = new Thickness(stackPanel.Children.Count * 3, 0.0, 0.0, 0.0),
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(31, 0, 0, 0)),
				StrokeThickness = 1.0
			});
		}
		return stackPanel;
	}

	private static void A(StackPanel dots, (System.Windows.Media.Color A, System.Windows.Media.Color B) tones)
	{
		((Shape)dots.Children[0]).Fill = new SolidColorBrush(tones.A);
		((Shape)dots.Children[1]).Fill = new SolidColorBrush(tones.B);
	}

	private static (Grid Island, global::b.C Fx, global::b.b Parts) c(string P_0)
	{
		global::b.b b = new global::b.b();
		b.InnerTint.Visibility = Visibility.Collapsed;
		ShadowBorder bgFill = b.BgFill;
		ShadowBorder bgFill2 = b.BgFill;
		ShadowBorder bgFill3 = b.BgFill;
		double shadowBlur = 16.0;
		double shadowDepth = 6.0;
		double shadowOpacity = 0.5;
		bgFill.ShadowBlur = shadowBlur;
		bgFill2.ShadowDepth = shadowDepth;
		bgFill3.ShadowOpacity = shadowOpacity;
		global::b.C item = new global::b.C(b)
		{
			Theme = P_0,
			Palette = global::b.d.A,
			Cover = MainWindow.m_A
		};
		Border element = new Border
		{
			Width = 26.0,
			Height = 26.0,
			CornerRadius = new CornerRadius(8.0),
			Margin = new Thickness(6.0, 0.0, 8.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Background = new LinearGradientBrush(System.Windows.Media.Color.FromRgb(139, 92, 246), System.Windows.Media.Color.FromRgb(249, 115, 22), 45.0)
		};
		Border element2 = new Border
		{
			Height = 6.0,
			MaxWidth = 95.0,
			CornerRadius = new CornerRadius(3.0),
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			VerticalAlignment = VerticalAlignment.Center
		};
		DockPanel.SetDock(element, Dock.Left);
		DockPanel.SetDock(b.Indicator, Dock.Right);
		b.Indicator.Margin = new Thickness(8.0, 0.0, 13.0, 0.0);
		DockPanel element3 = new DockPanel
		{
			Children = 
			{
				(UIElement)element,
				(UIElement)b.Indicator,
				(UIElement)element2
			}
		};
		return (Island: new Grid
		{
			Width = 222.0,
			Height = 38.0,
			Children = 
			{
				(UIElement)b.Outer,
				(UIElement)b.Inner,
				(UIElement)element3,
				(UIElement)b.Top
			}
		}, Fx: item, Parts: b);
	}

	private static void A(Grid P_0, global::b.b P_1, double P_2)
	{
		if (P_2 > 0.0)
		{
			P_0.Width = Math.Round(P_2 * 38.0 / 24.0);
			P_1.Inner.Clip = new RectangleGeometry(new Rect(0.0, 0.0, P_0.Width, 38.0), 19.0, 19.0);
		}
	}

	private void p()
	{
		Bg.Text = global::a.A.MusicTheme_Title;
		BH.Text = global::a.A.MusicTheme_Text;
		BJ.Text = global::a.A.MusicTheme_EdgeNote;
		Bh.Text = global::a.A.ThemeColors_Title;
		this.m_A.Text = global::a.A.ThemeColors_Skin;
		this.m_a.Text = global::a.A.ThemeColors_Cover;
		AutomationProperties.SetName(this.O, global::a.A.ThemeColors_Title);
		Bj.Text = global::a.A.Settings_MusicTheme_Notch;
		Bk.Text = global::a.A.Settings_TopBarLyrics_Text;
		A(this.h, BK, global::a.A.Settings_TopBarLyrics);
		foreach (C item in this.m_A)
		{
			item.Name.Text = item.Theme.Name();
		}
	}

	private void B(global::A.m P_0)
	{
		this.m_f = !P_0.MusicIsland;
		string text = global::b.D.a(P_0.MusicTheme);
		Bi.Text = (this.m_f ? global::a.A.MusicTheme_NeedsNowPlaying : string.Empty);
		Bi.Visibility = ((Bi.Text.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		global::B.v v = global::B.W.A(P_0.IslandSkin, global::C.e.IsPremium);
		BJ.Visibility = (((object)v == null) ? Visibility.Collapsed : Visibility.Visible);
		A(P_0, v);
		TextBlock textBlock = Bj;
		Visibility visibility = (this.F.Visibility = ((!IslandWindow.a(P_0.IslandNotch, P_0.IslandTopBar)) ? Visibility.Collapsed : Visibility.Visible));
		textBlock.Visibility = visibility;
		this.h.IsChecked = P_0.TopBarLyrics;
		this.C.Opacity = (this.m_f ? 0.45 : 1.0);
		this.C.IsEnabled = !this.m_f;
		foreach (C item in this.m_A)
		{
			string id = item.Theme.Id;
			item.Button.IsChecked = id == text;
			item.Sub.Text = ((id == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR()) ? global::a.A.MusicTheme_Default : global::a.A.MusicTheme_Free);
			AutomationProperties.SetName(item.Button, item.Theme.Name());
		}
	}

	private void A(global::A.m P_0, global::B.v? skin)
	{
		(System.Windows.Media.Color, System.Windows.Media.Color)? tuple = global::b.E.A(P_0.MusicThemeCoverTones);
		(System.Windows.Media.Color A, System.Windows.Media.Color B) A = global::b.E.A(P_0.MusicThemeColors, skin, tuple ?? (global::b.d.A.Sky, global::b.d.A.Accent));
		bool flag = (object)skin != null && P_0.MusicThemeColors != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.br();
		this.I.Visibility = (((object)skin == null) ? Visibility.Collapsed : Visibility.Visible);
		this.m.IsChecked = flag;
		this.N.IsChecked = !flag;
		BI.Text = (flag ? string.Format(CultureInfo.CurrentCulture, global::a.A.ThemeColors_HelpSkin, skin.Name()) : (global::a.A.ThemeColors_HelpCover + ((!tuple.HasValue) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.ThemeColors_NoArt) : string.Empty)));
		if ((object)skin != null)
		{
			MainWindow.A(this.m_A, skin.Neon);
		}
		BitmapSource coverArt = P_0.CoverArt;
		this.m_A.Background = ((coverArt == null) ? ((System.Windows.Media.Brush)new SolidColorBrush(MainWindow.m_A)) : ((System.Windows.Media.Brush)new ImageBrush(coverArt)
		{
			Stretch = Stretch.UniformToFill
		}));
		this.m_A.Child.Visibility = ((coverArt != null) ? Visibility.Collapsed : Visibility.Visible);
		foreach (C item in this.m_A.Where(delegate(C c)
		{
			if (c.Dots != null)
			{
				(System.Windows.Media.Color, System.Windows.Media.Color) cover = c.Fx.Cover;
				(System.Windows.Media.Color, System.Windows.Media.Color) tuple2 = A;
				if (!(cover.Item1 != tuple2.Item1))
				{
					return cover.Item2 != tuple2.Item2;
				}
				return true;
			}
			return false;
		}))
		{
			item.Fx.Cover = A;
			MainWindow.A(item.Dots, A);
			MainWindow.A(item.Fx, item.Island);
		}
	}

	private void OnThemeColorsChecked(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { Tag: string tag })
		{
			this.m_A.C(tag);
		}
	}

	private void OnMusicThemeChecked(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { Tag: string tag })
		{
			this.m_A.B(tag);
		}
	}

	private void OnTopBarLyricsChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.M(this.h.IsChecked == true);
		}
	}

	private static void A(global::b.C P_0, Grid P_1)
	{
		global::B.J j = new global::B.J();
		System.Windows.Size size = new System.Windows.Size(P_1.Width, 38.0);
		P_0.A(0.0);
		for (int i = 0; i < 40; i++)
		{
			P_0.A(1.0 / 60.0, j.A(1.0 / 60.0), true);
			P_0.A(size, new CornerRadius(19.0), size);
		}
	}

	internal void b(bool P_0)
	{
		if (PdfWorkspaceActive != P_0)
		{
			SetValue(MainWindow.A, P_0);
			this.A.Margin = new Thickness(P_0 ? 6 : 14, 8.0, P_0 ? 6 : 14, 18.0);
			this.a.Margin = new Thickness(P_0 ? 4 : 6, 0.0, 0.0, 18.0);
			this.a.Margin = new Thickness(0.0, 0.0, (!P_0) ? 10 : 0, 0.0);
			StackPanel stackPanel = this.B;
			StackPanel stackPanel2 = this.a;
			Visibility visibility = (this.c.Visibility = (P_0 ? Visibility.Collapsed : Visibility.Visible));
			Visibility visibility3 = (stackPanel2.Visibility = visibility);
			stackPanel.Visibility = visibility3;
			this.A.Height = (P_0 ? 44 : 36);
			Q();
			double num = (P_0 ? 64.0 : 248.0);
			BeginAnimation(MainWindow.m_a, Motion.Enabled ? Motion.To(num, 500.0, Motion.SpringIsland) : null);
			SetValue(MainWindow.m_a, num);
			System.Windows.Controls.RadioButton radioButton = this.C.Children.OfType<System.Windows.Controls.RadioButton>().FirstOrDefault((System.Windows.Controls.RadioButton radioButton2) => radioButton2.IsChecked == true);
			if (radioButton != null)
			{
				A(radioButton, false);
			}
		}
	}

	private void Q()
	{
		foreach (System.Windows.Controls.RadioButton item in this.C.Children.OfType<System.Windows.Controls.RadioButton>())
		{
			item.ToolTip = (PdfWorkspaceActive ? item.Content : null);
			ToolTipService.SetShowsToolTipOnKeyboardFocus(item, PdfWorkspaceActive);
			if (item != this.A)
			{
				AutomationProperties.SetName(item, (item.Content as string) ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			}
		}
	}

	public void A(global::C.G P_0)
	{
		this.m_A = P_0;
		DependencyPropertyChangedEventHandler A = delegate
		{
			if (this.e.IsVisible)
			{
				P_0.A();
			}
		};
		P_0.Changed += delegate
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				C(false);
			});
		};
		this.e.IsVisibleChanged += A;
		base.Closed += delegate
		{
			P_0.Changed -= delegate
			{
				base.Dispatcher.BeginInvoke((Action)delegate
				{
					C(false);
				});
			};
			this.e.IsVisibleChanged -= A;
		};
		C(false);
	}

	private void q()
	{
		System.Windows.Controls.RadioButton radioButton = this.b;
		string content = (this.h.Text = global::a.A.Nav_Phone);
		radioButton.Content = content;
		this.I.Text = global::a.A.Phone_Subtitle;
		this.J.Text = global::a.A.Phone_GetApp;
		this.i.Text = global::a.A.Phone_ScanHint;
		this.K.Text = global::a.A.Phone_Connect;
		this.u.Text = global::a.A.Phone_Features;
		this.j.Text = global::a.A.Phone_Foot;
		this.A.ItemsSource = new global::A.k[5]
		{
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BM(), global::a.A.Phone_SendTitle, global::a.A.Phone_SendDesc),
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bS(), global::a.A.Phone_FoldersTitle, global::a.A.Phone_FoldersDesc),
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bs(), global::a.A.Phone_AgentsTitle, global::a.A.Phone_AgentsDesc),
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bT(), global::a.A.Phone_ShareTitle, global::a.A.Phone_ShareDesc, true),
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bt(), global::a.A.Phone_NotifyTitle, global::a.A.Phone_NotifyDesc)
		};
		C(true);
	}

	private global::A.k A(string P_0, string P_1, string P_2, bool P_3 = false)
	{
		return new global::A.k((Geometry)FindResource(P_0), P_3, P_1, P_2, null, IsNew: false, Array.Empty<string>(), P_1 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + P_2);
	}

	private void C(bool P_0 = false)
	{
		StoreLinks storeLinks = this.m_A?.Links ?? StoreLinks.Default;
		bool flag = this.m_F && this.m_A != MeStage.Failed;
		if (P_0 || !(storeLinks == this.m_A) || flag != this.m_G)
		{
			bool num = (object)this.m_A != null && flag != this.m_G && this.a.IsVisible && Motion.Enabled;
			double actualHeight = this.a.ActualHeight;
			this.a.BeginAnimation(FrameworkElement.HeightProperty, null);
			this.m_A = storeLinks;
			this.m_G = flag;
			this.a.Padding = new Thickness(flag ? 8 : 12);
			this.j.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
			this.B.Content = new global::A.L(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bu(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bV(), storeLinks.Ios, flag);
			this.b.Content = new global::A.L(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bW(), storeLinks.Android, flag);
			if (num)
			{
				this.a.UpdateLayout();
				this.a.Measure(new System.Windows.Size(this.a.ActualWidth, double.PositiveInfinity));
				DoubleAnimation doubleAnimation = Motion.FromTo(actualHeight, this.a.DesiredSize.Height, 220.0, Motion.EaseOut);
				doubleAnimation.FillBehavior = FillBehavior.Stop;
				this.a.BeginAnimation(FrameworkElement.HeightProperty, doubleAnimation);
			}
		}
	}

	public void A(global::a.d P_0)
	{
		this.m_A = P_0;
		Action A = delegate
		{
			base.Dispatcher.BeginInvoke(new Action(R));
		};
		PowerModeChangedEventHandler A2 = delegate(object obj, PowerModeChangedEventArgs e)
		{
			if (e.Mode == PowerModes.StatusChange)
			{
				base.Dispatcher.BeginInvoke(new Action(R));
			}
		};
		P_0.Changed += A;
		SystemEvents.PowerModeChanged += A2;
		base.Closed += delegate
		{
			P_0.Changed -= A;
			SystemEvents.PowerModeChanged -= A2;
		};
		R();
	}

	private void R()
	{
		this.m_H = true;
		try
		{
			r();
		}
		finally
		{
			this.m_H = false;
		}
	}

	private void r()
	{
		global::a.d d = this.m_A;
		bool flag = this.m_A.Email != null;
		this.E.Visibility = ((!(d != null && flag)) ? Visibility.Collapsed : Visibility.Visible);
		if (d != null)
		{
			if (!flag && this.h.Visibility == Visibility.Visible)
			{
				A(this.b);
			}
			global::a.E settings = d.Settings;
			bool flag2 = settings.Enabled && d.Pin.State.Disabled;
			bool enabled = d.Enabled;
			var (sleepHint, num) = global::a.B.A().A(settings.KeepAwake);
			this.S.Text = global::a.A.Remote_Title;
			this.t.Text = (flag2 ? global::a.A.A(global::a.A.Remote_TurnedOffDesc, A(settings)) : global::a.A.Remote_Desc);
			this.t.Visibility = E(!enabled);
			this.e.Visibility = E(flag2);
			this.s.Text = global::a.A.Remote_TurnedOff;
			this.G.Visibility = E(enabled);
			this.T.Text = global::a.A.Remote_On + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + a(d);
			this.F.Visibility = E(enabled && sleepHint != SleepHint.None);
			this.U.Text = ((sleepHint == SleepHint.Battery) ? global::a.A.Remote_BatterySleep : global::a.A.Remote_MaySleep);
			this.A.Data = Geometry.Parse((sleepHint == SleepHint.Battery) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bX() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bw());
			this.G.Visibility = E(enabled);
			this.r.Text = global::a.A.Remote_Manage;
			this.A.Visibility = E(!flag2);
			this.A.IsChecked = enabled;
			AutomationProperties.SetName(this.A, global::a.A.Remote_Toggle);
			this.g.Visibility = E(flag2);
			this.g.Content = global::a.A.Remote_TurnOnAgain;
			this.H.Content = global::a.A.Remote_SeeLog;
			this.h.Content = global::a.A.Nav_Phone;
			this.aD.Text = global::a.A.Remote_Title;
			this.ad.Text = global::a.A.Remote_Toggle;
			this.aE.Text = global::a.A.Remote_Desc;
			this.c.IsChecked = enabled;
			AutomationProperties.SetName(this.c, global::a.A.Remote_Toggle);
			this.I.Visibility = E(enabled);
			this.ae.Text = global::a.A.A(global::a.A.Remote_Reachable, Environment.MachineName);
			this.aF.Text = global::a.A.Remote_SharedFolders;
			B(d);
			System.Windows.Controls.Button button = this.i;
			object content = (this.I.Content = global::a.A.Remote_AddFolder);
			button.Content = content;
			this.ag.Text = global::a.A.Remote_ReadOnly;
			this.af.Text = global::a.A.Remote_NoFoldersTitle;
			this.aG.Text = global::a.A.Remote_NoFoldersDesc;
			this.aH.Text = global::a.A.Remote_Reaching;
			this.ah.Text = global::a.A.Remote_KeepAwake;
			this.aI.Text = global::a.A.Remote_KeepAwakeDesc;
			this.D.IsChecked = settings.KeepAwake;
			AutomationProperties.SetName(this.D, global::a.A.Remote_KeepAwake);
			this.ai.Text = global::a.A.Remote_Paused;
			this.ai.Visibility = E(sleepHint == SleepHint.Battery);
			this.f.Visibility = E(sleepHint != SleepHint.None);
			this.a.Data = Geometry.Parse((sleepHint == SleepHint.Battery) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bX() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bw());
			TextBlock textBlock = this.aJ;
			textBlock.Text = sleepHint switch
			{
				SleepHint.Sleep => global::a.A.A(global::a.A.Remote_HintSleep, num), 
				SleepHint.Standby => global::a.A.A(global::a.A.Remote_HintStandby, num), 
				SleepHint.Battery => global::a.A.Remote_HintBattery, 
				_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 
			};
			this.aj.Text = global::a.A.Remote_Pin;
			this.aK.Text = (d.Pin.IsSet ? global::a.A.A(global::a.A.Remote_PinSet, settings.Pin.SetAt.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bx(), CultureInfo.CurrentUICulture)) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			this.ak.Text = global::a.A.Remote_PinDesc;
			this.J.Content = global::a.A.Remote_ChangePin;
			this.aL.Text = global::a.A.Remote_PhonesTitle;
			this.j.Content = global::a.A.Remote_SignOutAll;
			b(d);
			this.am.Text = global::a.A.Remote_Log;
			this.an.Text = global::a.A.Remote_LogTime;
			this.aO.Text = global::a.A.Remote_LogPhone;
			this.ao.Text = global::a.A.Remote_LogWhat;
			TextBlock textBlock2 = this.aN;
			string text;
			if (settings.Log.Count != 0)
			{
				string remote_LogLatest = global::a.A.Remote_LogLatest;
				object[] array = new object[1];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(A(settings.Log[0].At));
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
				defaultInterpolatedStringHandler.AppendFormatted(settings.Log[0].Phone);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
				defaultInterpolatedStringHandler.AppendFormatted(A(settings.Log[0]));
				array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
				text = global::a.A.A(remote_LogLatest, array);
			}
			else
			{
				text = global::a.A.Remote_LogEmpty;
			}
			textBlock2.Text = text;
			this.k.Visibility = E(this.m_g);
			AutomationProperties.SetName(this.K, global::a.A.Remote_Log);
			a(settings);
		}
	}

	private static string a(global::a.d P_0)
	{
		int count = P_0.Settings.Roots.Count;
		string text = count switch
		{
			0 => global::a.A.Remote_NoFolders, 
			1 => global::a.A.Remote_Folders1, 
			_ => global::a.A.A(global::a.A.Remote_Folders, count), 
		};
		int num = P_0.Sessions.Count((RemoteSessionInfo remoteSessionInfo) => remoteSessionInfo.Approved);
		string text2 = num switch
		{
			0 => global::a.A.Remote_NoPhones, 
			1 => global::a.A.Remote_Phones1, 
			_ => global::a.A.A(global::a.A.Remote_Phones, num), 
		};
		return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text2;
	}

	private static string A(global::a.E P_0)
	{
		global::a.e e = P_0.Log.FirstOrDefault((global::a.e e2) => e2.What == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CB());
		if ((object)e != null)
		{
			string phone = e.Phone;
			if (phone != null && phone.Length > 0)
			{
				return e.Phone;
			}
		}
		return global::a.A.Remote_APhone;
	}

	private void B(global::a.d P_0)
	{
		this.i.Children.Clear();
		List<RemoteRoot> roots = P_0.Settings.Roots;
		this.J.Visibility = E(roots.Count == 0);
		this.C.Visibility = E(roots.Count > 0);
		foreach (RemoteRoot item in roots)
		{
			string text = global::a.d.c(item.Path);
			StackPanel stackPanel = new StackPanel
			{
				Margin = new Thickness(0.0, 0.0, 16.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			stackPanel2.Children.Add(B(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bY()));
			if (item.IsDrive)
			{
				stackPanel2.Children.Add(new Border
				{
					Height = 20.0,
					Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
					Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
					CornerRadius = new CornerRadius(10.0),
					VerticalAlignment = VerticalAlignment.Center,
					Background = D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ()),
					Child = new TextBlock
					{
						Text = global::a.A.Remote_WholeDrive,
						FontSize = 11.5,
						FontWeight = FontWeights.Bold,
						Foreground = D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR()),
						VerticalAlignment = VerticalAlignment.Center
					}
				});
			}
			stackPanel.Children.Add(stackPanel2);
			stackPanel.Children.Add(B(item.Path, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.by()));
			if (item.IsDrive)
			{
				stackPanel.Children.Add(new Border
				{
					Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
					Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
					CornerRadius = new CornerRadius(10.0),
					Background = D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ()),
					Child = new TextBlock
					{
						Text = global::a.A.A(global::a.A.Remote_DriveWarn, text),
						FontSize = 12.5,
						TextWrapping = TextWrapping.Wrap,
						Foreground = D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ())
					}
				});
			}
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Content = global::a.A.Remote_Remove,
				VerticalAlignment = VerticalAlignment.Center,
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi())
			};
			AutomationProperties.SetName(button, global::a.A.A(global::a.A.Remote_RemoveName, text));
			string A = item.Id;
			button.Click += delegate
			{
				P_0.b(A);
			};
			this.i.Children.Add(this.A(this.A(item.IsDrive ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CA() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bz(), item.IsDrive), stackPanel, button));
			this.i.Children.Add(new Border
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BW())
			});
		}
	}

	private void b(global::a.d P_0)
	{
		this.j.Children.Clear();
		List<RemoteSessionInfo> list = P_0.Sessions.Where((RemoteSessionInfo remoteSessionInfo2) => remoteSessionInfo2.Approved).ToList();
		this.K.Visibility = E(list.Count == 0);
		this.j.Visibility = E(list.Count > 0);
		this.al.Text = global::a.A.Remote_NoPhonesTitle;
		this.aM.Text = global::a.A.Remote_NoPhonesDesc;
		for (int num = 0; num < list.Count; num++)
		{
			RemoteSessionInfo remoteSessionInfo = list[num];
			string text = (string.IsNullOrEmpty(remoteSessionInfo.Browser) ? remoteSessionInfo.Kind : (remoteSessionInfo.Kind + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + remoteSessionInfo.Browser));
			StackPanel stackPanel = new StackPanel
			{
				Margin = new Thickness(0.0, 0.0, 16.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel.Children.Add(B(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bY()));
			stackPanel.Children.Add(B(global::a.A.A(global::a.A.Remote_Allowed, remoteSessionInfo.CreatedAt.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bx(), CultureInfo.CurrentUICulture)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.A.A(global::a.A.Remote_LastUsed, MainWindow.A(remoteSessionInfo.LastAt)), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.by()));
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Content = global::a.A.Remote_Remove,
				VerticalAlignment = VerticalAlignment.Center,
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi())
			};
			AutomationProperties.SetName(button, global::a.A.A(global::a.A.Remote_RemoveName, text));
			string A = remoteSessionInfo.Sref;
			button.Click += delegate
			{
				P_0.C(A);
			};
			this.j.Children.Add(this.A(this.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ca(), false), stackPanel, button));
			if (num < list.Count - 1)
			{
				this.j.Children.Add(new Border
				{
					Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BW())
				});
			}
		}
	}

	private void a(global::a.E P_0)
	{
		this.L.Children.Clear();
		foreach (global::a.e item in P_0.Log)
		{
			Grid grid = new Grid
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 5.0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(130.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(90.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.Children.Add(new TextBlock
			{
				Text = A(item.At),
				FontSize = 13.0,
				Foreground = D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq())
			});
			TextBlock element = new TextBlock
			{
				Text = item.Phone,
				FontSize = 13.0,
				Foreground = D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as())
			};
			Grid.SetColumn(element, 1);
			grid.Children.Add(element);
			TextBlock textBlock = new TextBlock
			{
				Text = A(item),
				FontSize = 13.0,
				TextTrimming = TextTrimming.CharacterEllipsis,
				ToolTip = item.Item
			};
			textBlock.Foreground = ((item.What == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CB()) ? D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR()) : D(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()));
			Grid.SetColumn(textBlock, 2);
			grid.Children.Add(textBlock);
			this.L.Children.Add(grid);
		}
	}

	private static string A(global::a.e P_0)
	{
		string what = P_0.What;
		if (!(what == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cb()))
		{
			if (what == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CC())
			{
				return global::a.A.A(global::a.A.Remote_LogOpened, P_0.Item ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			}
			return global::a.A.Remote_LogWrongPin;
		}
		return global::a.A.A(global::a.A.Remote_LogDownloaded, P_0.Item ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
	}

	private static string A(DateTimeOffset P_0)
	{
		DateTimeOffset dateTimeOffset = P_0.ToLocalTime();
		string text = dateTimeOffset.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.CurrentUICulture);
		if (!(dateTimeOffset.Date == DateTime.Today))
		{
			if (!(dateTimeOffset.Date == DateTime.Today.AddDays(-1.0)))
			{
				return dateTimeOffset.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CD(), CultureInfo.CurrentUICulture);
			}
			return global::a.A.A(global::a.A.Remote_Yesterday, text);
		}
		return text;
	}

	private DockPanel A(UIElement P_0, UIElement P_1, UIElement P_2)
	{
		DockPanel obj = new DockPanel
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cd())
		};
		DockPanel.SetDock(P_0, Dock.Left);
		DockPanel.SetDock(P_2, Dock.Right);
		obj.Children.Add(P_0);
		obj.Children.Add(P_2);
		obj.Children.Add(P_1);
		return obj;
	}

	private Border A(string P_0, bool P_1)
	{
		return new Border
		{
			Width = 36.0,
			Height = 36.0,
			CornerRadius = new CornerRadius(11.0),
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0),
			VerticalAlignment = VerticalAlignment.Top,
			Background = D(P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR()),
			Child = new System.Windows.Shapes.Path
			{
				Data = Geometry.Parse(P_0),
				Stroke = D(P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()),
				StrokeThickness = 1.8,
				Width = 18.0,
				Height = 18.0,
				Stretch = Stretch.Uniform,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			}
		};
	}

	private TextBlock B(string P_0, string P_1)
	{
		return new TextBlock
		{
			Text = P_0,
			Style = (Style)FindResource(P_1)
		};
	}

	private System.Windows.Media.Brush D(string P_0)
	{
		return (System.Windows.Media.Brush)FindResource(P_0);
	}

	private void S()
	{
		(System.Windows.Controls.RadioButton, System.Windows.Controls.Panel)[] navPages = NavPages;
		for (int i = 0; i < navPages.Length; i++)
		{
			navPages[i].Item2.Visibility = Visibility.Collapsed;
		}
		this.h.Visibility = Visibility.Visible;
		this.A.ScrollToTop();
		this.m_A?.a();
	}

	private void OnRemoteManage(object sender, RoutedEventArgs e)
	{
		S();
	}

	public void s()
	{
		Y();
		if (this.b.IsChecked == true)
		{
			A(this.b);
		}
		else
		{
			this.b.IsChecked = true;
		}
		this.E.BringIntoView();
	}

	private void OnRemoteBack(object sender, RoutedEventArgs e)
	{
		A(this.b);
		this.E.BringIntoView();
	}

	private void OnRemoteSeeLog(object sender, RoutedEventArgs e)
	{
		this.m_g = true;
		R();
		S();
	}

	private void OnRemoteToggle(object sender, RoutedEventArgs e)
	{
		if (this.m_H)
		{
			return;
		}
		global::a.d A = this.m_A;
		if (A == null)
		{
			return;
		}
		if (A.Enabled)
		{
			A.A();
			return;
		}
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			string text = RemotePinDialog.A(this, RemotePinDialog.Mode.TurnOn);
			if (text != null)
			{
				A.A(text);
				d(global::a.A.Remote_IsOn);
			}
			R();
		});
	}

	private void OnRemoteAgain(object sender, RoutedEventArgs e)
	{
		global::a.d d = this.m_A;
		if (d != null)
		{
			string text = RemotePinDialog.A(this, RemotePinDialog.Mode.Again);
			if (text != null)
			{
				d.A(text);
				this.d(global::a.A.Remote_IsOn);
			}
		}
	}

	private void OnRemoteChangePin(object sender, RoutedEventArgs e)
	{
		global::a.d d = this.m_A;
		if (d != null)
		{
			string text = RemotePinDialog.A(this, RemotePinDialog.Mode.Change);
			if (text != null)
			{
				d.a(text);
			}
		}
	}

	private void OnRemoteAddFolder(object sender, RoutedEventArgs e)
	{
		global::a.d d = this.m_A;
		if (d == null)
		{
			return;
		}
		OpenFolderDialog openFolderDialog = new OpenFolderDialog
		{
			Multiselect = false
		};
		if (openFolderDialog.ShowDialog(this) == true)
		{
			string folderName = openFolderDialog.FolderName;
			if (!RemoteRoots.IsDriveRoot(folderName) || RemoteDriveDialog.A(this, System.IO.Path.GetPathRoot(folderName)))
			{
				d.B(folderName);
			}
		}
	}

	private void OnRemoteAwake(object sender, RoutedEventArgs e)
	{
		if (!this.m_H)
		{
			this.m_A?.A(this.D.IsChecked == true);
		}
	}

	private void OnRemoteSignOutAll(object sender, RoutedEventArgs e)
	{
		global::a.d d = this.m_A;
		if (d != null && ConfirmDialog.A(this, global::a.A.Remote_SignOutAllAsk, global::a.A.Remote_SignOutAllBody, global::a.A.Remote_SignOutAll))
		{
			d.C(null);
		}
	}

	private void OnRemoteLogToggle(object sender, RoutedEventArgs e)
	{
		this.m_g = !this.m_g;
		this.k.Visibility = E(this.m_g);
		AutomationProperties.SetItemStatus(this.K, this.m_g ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ce() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CE());
		DoubleAnimation animation = new DoubleAnimation(this.m_g ? 180 : 0, (!Motion.Enabled) ? TimeSpan.Zero : TimeSpan.FromMilliseconds(250L));
		this.A.BeginAnimation(RotateTransform.AngleProperty, animation);
	}

	private void d(string P_0)
	{
		AutomationPeer automationPeer = UIElementAutomationPeer.FromElement(this.E);
		if (automationPeer != null)
		{
			AutomationProperties.SetName(this.E, P_0);
			automationPeer.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
		}
	}

	private void T()
	{
		EventHandler A = delegate
		{
			base.Dispatcher.BeginInvoke(new Action(U));
		};
		SystemEvents.DisplaySettingsChanged += A;
		base.Closed += delegate
		{
			SystemEvents.DisplaySettingsChanged -= A;
		};
		base.PreviewKeyDown += delegate(object P_0, System.Windows.Input.KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape && this.m_A.Count > 0)
			{
				u();
				P_1.Handled = true;
			}
		};
	}

	private void t()
	{
		ax.Text = global::a.A.Screen_Title;
		aY.Text = global::a.A.Screen_Text;
		aw.Text = global::a.A.Screen_NotConnected;
		AutomationProperties.SetName(this.A, global::a.A.Screen_MapLabel);
		this.m_E = null;
		U();
	}

	private void E(string? P_0)
	{
		this.m_c = P_0;
		U();
	}

	public void e(string P_0)
	{
		A(global::a.A.A(global::a.A.Screen_Dragged, A(P_0, 0)), 3.2);
	}

	private void U()
	{
		List<c> list = V();
		if (list.Count == 0)
		{
			return;
		}
		HashSet<string> first = list.Select((c P_0) => P_0.Device).ToHashSet();
		if (this.m_b != null)
		{
			List<string> list2 = first.Except(this.m_b).ToList();
			if (list2 != null && list2.Count > 0)
			{
				this.m_a.UnionWith(list2);
				this.m_B.UnionWith(list2);
				this.m_c?.Stop();
				this.m_c = A(3.0, delegate
				{
					this.m_a.Clear();
					U();
				});
			}
		}
		this.m_b = first;
		foreach (c item in list)
		{
			this.m_A[item.Device] = item;
		}
		c c = list.FirstOrDefault((c P_0) => P_0.Main) ?? list[0];
		c c2 = ((this.m_c == null) ? null : list.FirstOrDefault((c P_0) => P_0.Device == this.m_c));
		c c3 = ((this.m_c != null && (object)c2 == null) ? (this.m_A.GetValueOrDefault(this.m_c) ?? new c(this.m_c, A(this.m_c, 0), default(System.Drawing.Rectangle), default(System.Drawing.Rectangle), 100, Main: false)) : null);
		c c4 = c2 ?? c;
		this.m_D = c4.Device;
		bool flag = list.Count == 1 && (object)c3 == null;
		string text = ((this.m_c == null) ? global::a.A.Screen_Follow : a(c2 ?? c3));
		aX.Text = text;
		AutomationProperties.SetName(this.l, global::a.A.Screen_Title + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CF() + text);
		this.g.Visibility = (((object)c3 == null) ? Visibility.Collapsed : Visibility.Visible);
		this.D.Opacity = (flag ? 0.55 : 1.0);
		this.l.IsEnabled = !flag;
		this.d.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		string text2 = (flag ? global::a.A.Screen_Single : (((object)c3 != null) ? global::a.A.A(global::a.A.Screen_GoneNote, c3.Number) : this.m_d));
		this.E.Visibility = ((text2 == null) ? Visibility.Collapsed : Visibility.Visible);
		az.Text = text2 ?? string.Empty;
		this.A.Visibility = ((flag || (object)c3 != null || text2 == null) ? Visibility.Collapsed : Visibility.Visible);
		this.a.Visibility = ((flag || (object)c3 == null) ? Visibility.Collapsed : Visibility.Visible);
		bool flag2 = this.m_A.Count > 0;
		ay.Text = (flag2 ? global::a.A.Screen_Identifying : global::a.A.Screen_Identify);
		aZ.Text = (flag2 ? global::a.A.Screen_IdentifyNote : global::a.A.Screen_MapNote);
		if (!flag)
		{
			A(list, c3, c4, flag2);
		}
	}

	private void A(List<c> P_0, c? gone, c P_2, bool P_3)
	{
		List<c> list;
		if ((object)gone == null || gone.Pixels.IsEmpty)
		{
			list = P_0;
		}
		else
		{
			int num = 1 + P_0.Count;
			list = new List<c>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<c> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			Span<c> span2 = CollectionsMarshal.AsSpan(P_0);
			span2.CopyTo(span.Slice(num2, span2.Length));
			num2 += span2.Length;
			span[num2] = gone;
		}
		List<c> list2 = list;
		string text = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf(), list2.Select(delegate(c c)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler2.AppendFormatted(c.Device);
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler2.AppendFormatted(c.Pixels);
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler2.AppendFormatted(c.Scale);
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG());
			defaultInterpolatedStringHandler2.AppendFormatted(c.Main);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
		defaultInterpolatedStringHandler.AppendFormatted(gone?.Device);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
		defaultInterpolatedStringHandler.AppendFormatted(this.m_c);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
		defaultInterpolatedStringHandler.AppendFormatted(P_3);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG(), this.m_a));
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf());
		defaultInterpolatedStringHandler.AppendFormatted(global::a.A.Screen_Main);
		string text2 = text + defaultInterpolatedStringHandler.ToStringAndClear();
		if (text2 == this.m_E)
		{
			return;
		}
		this.m_E = text2;
		for (int num3 = this.A.Children.Count - 1; num3 >= 0; num3--)
		{
			if (this.A.Children[num3] != this.H)
			{
				this.A.Children.RemoveAt(num3);
			}
		}
		List<Rect> list3 = A(list2.Select((c c) => new Rect(c.Pixels.X, c.Pixels.Y, c.Pixels.Width, c.Pixels.Height)).ToList(), new System.Windows.Size(360.0, 104.0), 10.0);
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			this.A.Children.Add(A(list2[num4], list3[num4], (object)list2[num4] == gone, P_3));
		}
		Rect rect = list3[list2.IndexOf(P_2)];
		double num5 = Math.Clamp(Math.Round(rect.Width * 0.24), 12.0, 30.0);
		double num6 = rect.X + Math.Round((rect.Width - num5) / 2.0);
		double num7 = rect.Y + 4.0;
		if (!this.m_h)
		{
			this.m_h = true;
			this.H.Width = num5;
			Canvas.SetLeft(this.H, num6);
			Canvas.SetTop(this.H, num7);
		}
		else
		{
			this.H.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(num5, 380.0, Motion.SpringIsland));
			this.H.BeginAnimation(Canvas.LeftProperty, Motion.To(num6, 380.0, Motion.SpringIsland));
			this.H.BeginAnimation(Canvas.TopProperty, Motion.To(num7, 380.0, Motion.SpringIsland));
		}
	}

	private System.Windows.Controls.Button A(c P_0, Rect P_1, bool P_2, bool P_3)
	{
		TextBlock textBlock = new TextBlock
		{
			Text = P_0.Number.ToString(CultureInfo.CurrentCulture),
			FontSize = 15.0,
			FontWeight = FontWeights.ExtraBold,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center
		};
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)textBlock }
		};
		string text = (P_2 ? global::a.A.Screen_NotConnected : (P_0.Main ? global::a.A.Screen_Main : ((P_0.Scale != 100) ? (P_0.Scale + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx()) : string.Empty)));
		if (text.Length > 0 && P_1.Height >= 40.0 && P_1.Width >= 44.0)
		{
			TextBlock textBlock2 = new TextBlock
			{
				Text = text,
				FontSize = 10.0,
				Margin = new Thickness(0.0, 1.0, 0.0, 0.0),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center
			};
			textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
			stackPanel.Children.Add(textBlock2);
		}
		Grid grid = new Grid
		{
			Children = { (UIElement)stackPanel }
		};
		if (this.m_a.Contains(P_0.Device))
		{
			Border border = new Border
			{
				Height = 14.0,
				Padding = new Thickness(5.0, 0.0, 5.0, 0.0),
				CornerRadius = new CornerRadius(7.0),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 4.0, 4.0, 0.0)
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			border.Child = new TextBlock
			{
				Text = global::a.A.Screen_New,
				FontSize = 9.0,
				FontWeight = FontWeights.Bold,
				Foreground = System.Windows.Media.Brushes.White,
				VerticalAlignment = VerticalAlignment.Center
			};
			grid.Children.Add(border);
		}
		if (P_3 && !P_2)
		{
			Border border2 = new Border
			{
				Margin = new Thickness(3.0),
				CornerRadius = new CornerRadius(5.0),
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				RenderTransform = new ScaleTransform()
			};
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as());
			TextBlock textBlock3 = new TextBlock
			{
				Text = textBlock.Text,
				FontSize = 22.0,
				FontWeight = FontWeights.ExtraBold,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock3.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS());
			border2.Child = textBlock3;
			grid.Children.Add(border2);
			A(border2, 0.85, 180.0, Motion.EaseOut);
		}
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cg()),
			Width = P_1.Width,
			Height = P_1.Height,
			Content = grid,
			Tag = (P_2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ch() : ((P_0.Device == this.m_c) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CH() : null)),
			IsEnabled = !P_2
		};
		AutomationProperties.SetName(button, global::a.A.A(global::a.A.Screen_Name, P_0.Number) + (P_0.Main ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Screen_Main) : string.Empty) + (P_2 ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Screen_NotConnected) : string.Empty));
		Canvas.SetLeft(button, P_1.X);
		Canvas.SetTop(button, P_1.Y);
		button.Click += delegate
		{
			F(P_0.Device);
		};
		if (this.m_B.Remove(P_0.Device))
		{
			button.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
			button.RenderTransform = new ScaleTransform();
			A(button, 0.6, 350.0, Motion.Bounce);
		}
		return button;
	}

	private static void A(UIElement P_0, double P_1, double P_2, IEasingFunction P_3)
	{
		ScaleTransform obj = (ScaleTransform)P_0.RenderTransform;
		obj.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(P_1, 1.0, P_2, P_3));
		obj.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(P_1, 1.0, P_2, P_3));
		P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, P_2, P_3));
	}

	private void OnScreenFieldClick(object sender, RoutedEventArgs e)
	{
		List<c> list = V();
		System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu
		{
			PlacementTarget = this.l,
			Placement = PlacementMode.Custom,
			MinWidth = 344.0,
			HorizontalOffset = 0.0,
			VerticalOffset = 0.0
		};
		double A = VisualTreeHelper.GetDpi(this.l).DpiScaleX;
		contextMenu.CustomPopupPlacementCallback = (System.Windows.Size P_0, System.Windows.Size P_1, System.Windows.Point P_2) => new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(new System.Windows.Point(P_1.Width - P_0.Width + 12.0 * A, P_1.Height - 2.0 * A), PopupPrimaryAxis.Horizontal)
		};
		contextMenu.Items.Add(a(null, global::a.A.Screen_Follow, global::a.A.Screen_FollowSub, true));
		foreach (c item in list)
		{
			contextMenu.Items.Add(a(item.Device, global::a.A.A(global::a.A.Screen_Name, item.Number), B(item), true));
		}
		if (this.m_c != null && list.All((c P_0) => P_0.Device != this.m_c))
		{
			contextMenu.Items.Add(a(this.m_c, global::a.A.A(global::a.A.Screen_Name, MainWindow.A(this.m_c, 0)), global::a.A.Screen_NotConnected, false));
		}
		contextMenu.IsOpen = true;
	}

	private System.Windows.Controls.MenuItem a(string? device, string P_1, string P_2, bool P_3)
	{
		TextBlock textBlock = new TextBlock
		{
			Text = P_2,
			FontSize = 12.0,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ci());
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = new StackPanel
		{
			Margin = new Thickness(0.0, 8.0, 0.0, 8.0),
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = P_1,
					FontSize = 13.5,
					FontWeight = FontWeights.SemiBold
				},
				(UIElement)textBlock
			}
		};
		menuItem.IsChecked = device == this.m_c;
		menuItem.IsEnabled = P_3;
		menuItem.Click += delegate
		{
			F(device);
		};
		return menuItem;
	}

	private void F(string? P_0)
	{
		if (!(P_0 == this.m_c))
		{
			this.m_A.d(P_0);
			Screen screen = Screen.PrimaryScreen ?? Screen.AllScreens[0];
			A((P_0 == null) ? global::a.A.A(global::a.A.Screen_Follows, A(screen.DeviceName, 1)) : global::a.A.A(global::a.A.Screen_Moved, A(P_0, 0)), 2.6);
		}
	}

	private void A(string P_0, double P_1)
	{
		this.m_d = P_0;
		this.m_C?.Stop();
		this.m_C = A(P_1, delegate
		{
			this.m_d = null;
			U();
		});
		U();
	}

	private void OnScreenIdentify(object sender, RoutedEventArgs e)
	{
		u();
		foreach (c item in V())
		{
			this.m_A.Add(A(item, item.Device == this.m_D));
		}
		this.m_b = A(3.0, u);
		U();
	}

	private void u()
	{
		this.m_b?.Stop();
		if (this.m_A.Count == 0)
		{
			return;
		}
		foreach (Window A in this.m_A)
		{
			DoubleAnimation doubleAnimation = Motion.To(0.0, 300.0);
			doubleAnimation.Completed += delegate
			{
				A.Close();
			};
			A.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}
		this.m_A.Clear();
		U();
	}

	private Window A(c P_0, bool P_1)
	{
		Border border = new Border
		{
			Width = 180.0,
			Height = 180.0,
			CornerRadius = new CornerRadius(32.0),
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 17, 17, 20)),
			BorderThickness = new Thickness(P_1 ? 3 : 0),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Cursor = System.Windows.Input.Cursors.Hand,
			Child = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center,
				Children = 
				{
					(UIElement)new TextBlock
					{
						Text = P_0.Number.ToString(CultureInfo.CurrentCulture),
						FontSize = 112.0,
						FontWeight = FontWeights.ExtraBold,
						Foreground = System.Windows.Media.Brushes.White,
						HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
						LineHeight = 112.0,
						LineStackingStrategy = LineStackingStrategy.BlockLineHeight
					},
					(UIElement)new TextBlock
					{
						Text = MainWindow.A(P_0),
						FontSize = 15.0,
						FontWeight = FontWeights.SemiBold,
						Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(161, 161, 170)),
						HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
						Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
					}
				}
			}
		};
		border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
		border.MouseLeftButtonDown += delegate
		{
			u();
		};
		Window A = new Window
		{
			WindowStyle = WindowStyle.None,
			AllowsTransparency = true,
			Background = System.Windows.Media.Brushes.Transparent,
			Topmost = true,
			ShowInTaskbar = false,
			ShowActivated = false,
			ResizeMode = ResizeMode.NoResize,
			FontFamily = base.FontFamily,
			Width = 180.0,
			Height = 180.0,
			Opacity = 0.0,
			Content = border
		};
		A.SourceInitialized += delegate
		{
			nint num = global::b.f.A(A);
			global::b.f.A(num, false, false);
			System.Windows.Point point = new System.Windows.Point((double)P_0.Bounds.X + (double)P_0.Bounds.Width / 2.0, (double)P_0.Bounds.Y + (double)P_0.Bounds.Height / 2.0);
			global::b.f.A(num, point, true);
		};
		A.Show();
		A.BeginAnimation(UIElement.OpacityProperty, Motion.To(1.0, 150.0, Motion.EaseOut));
		return A;
	}

	private DispatcherTimer A(double P_0, Action P_1)
	{
		DispatcherTimer A = new DispatcherTimer(DispatcherPriority.Normal, base.Dispatcher)
		{
			Interval = TimeSpan.FromSeconds(P_0)
		};
		A.Tick += delegate
		{
			A.Stop();
			P_1();
		};
		A.Start();
		return A;
	}

	private static string A(c P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Pixels.Width);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CJ());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Pixels.Height);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string a(c P_0)
	{
		return global::a.A.A(global::a.A.Screen_Name, P_0.Number) + (P_0.Pixels.IsEmpty ? string.Empty : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + A(P_0))) + (P_0.Main ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cj() + global::a.A.Screen_Main + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CK()) : string.Empty);
	}

	private static string B(c P_0)
	{
		return string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO(), new string[3]
		{
			A(P_0),
			(P_0.Scale != 100) ? (P_0.Scale + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx()) : string.Empty,
			P_0.Main ? global::a.A.Screen_Main : string.Empty
		}.Where((string text) => text.Length > 0));
	}

	private static List<c> V()
	{
		Dictionary<string, (System.Drawing.Rectangle Pixels, int Scale)> A = v();
		return (from P_0 in Screen.AllScreens.Select(delegate(Screen P_0, int P_1)
			{
				System.Drawing.Rectangle pixels;
				int scale;
				if (A.TryGetValue(P_0.DeviceName, out (System.Drawing.Rectangle, int) value))
				{
					(pixels, scale) = value;
				}
				else
				{
					System.Drawing.Rectangle bounds = P_0.Bounds;
					scale = 100;
					pixels = bounds;
				}
				return new c(P_0.DeviceName, MainWindow.A(P_0.DeviceName, P_1 + 1), P_0.Bounds, pixels, scale, P_0.Primary);
			})
			orderby P_0.Number
			select P_0).ToList();
	}

	private static Dictionary<string, (System.Drawing.Rectangle Pixels, int Scale)> v()
	{
		Dictionary<string, (System.Drawing.Rectangle, int)> A = new Dictionary<string, (System.Drawing.Rectangle, int)>();
		nint num = MainWindow.A(MainWindow.m_A);
		try
		{
			MainWindow.A(IntPtr.Zero, IntPtr.Zero, delegate(nint P_0, nint P_1, nint P_2, nint P_3)
			{
				E e = new E
				{
					A = Marshal.SizeOf<E>()
				};
				if (MainWindow.A(P_0, ref e))
				{
					uint num2;
					uint num3;
					int item = ((MainWindow.A(P_0, 0, out num2, out num3) == 0) ? ((int)Math.Round((double)(num2 * 100) / 96.0)) : 100);
					d d = e.A;
					A[e.A] = (System.Drawing.Rectangle.FromLTRB(d.A, d.a, d.B, d.b), item);
				}
				return true;
			}, IntPtr.Zero);
		}
		finally
		{
			MainWindow.A(num);
		}
		return A;
	}

	internal static int A(string P_0, int P_1)
	{
		int num = P_0.Length;
		while (num > 0 && char.IsAsciiDigit(P_0[num - 1]))
		{
			num--;
		}
		if (!int.TryParse(P_0.AsSpan(num), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return P_1;
		}
		return result;
	}

	internal static List<Rect> A(IReadOnlyList<Rect> P_0, System.Windows.Size P_1, double P_2)
	{
		double a = P_0.Min((Rect rect) => rect.Left);
		double C = P_0.Min((Rect rect) => rect.Top);
		double num = P_0.Max((Rect rect) => rect.Right) - a;
		double num2 = P_0.Max((Rect rect) => rect.Bottom) - C;
		double B = Math.Min((P_1.Width - 2.0 * P_2) / num, (P_1.Height - 2.0 * P_2) / num2);
		double A = (P_1.Width - num * B) / 2.0;
		double b = (P_1.Height - num2 * B) / 2.0;
		return P_0.Select((Rect rect) => new Rect(MainWindow.A(A + (rect.X - a) * B) + 1.0, MainWindow.A(b + (rect.Y - C) * B) + 1.0, Math.Max(0.0, MainWindow.A(rect.Width * B) - 2.0), Math.Max(0.0, MainWindow.A(rect.Height * B) - 2.0))).ToList();
	}

	private static double A(double P_0)
	{
		return Math.Round(P_0, MidpointRounding.AwayFromZero);
	}

	[DllImport("user32.dll", EntryPoint = "SetThreadDpiAwarenessContext")]
	private static extern nint A(nint P_0);

	[DllImport("user32.dll", EntryPoint = "EnumDisplayMonitors")]
	private static extern bool A(nint P_0, nint P_1, D P_2, nint P_3);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")]
	private static extern bool A(nint P_0, ref E P_1);

	[DllImport("shcore.dll", EntryPoint = "GetDpiForMonitor")]
	private static extern int A(nint P_0, int P_1, out uint P_2, out uint P_3);

	public void A(global::C.R P_0, Action P_1, Action P_2)
	{
		this.m_A = P_0;
		this.m_A = P_1;
		this.m_a = P_2;
		Action A = delegate
		{
			base.Dispatcher.BeginInvoke(new Action(w));
		};
		P_0.Changed += A;
		global::C.e.Changed += A;
		base.Closed += delegate
		{
			P_0.Changed -= A;
			global::C.e.Changed -= A;
		};
		this.A(this.C, this.c);
		this.C.Source = global::C.P.A(new global::C.M
		{
			State = PlotState.Growing
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck());
		this.m_A.LayoutTransform = new ScaleTransform(0.5, 0.5);
		this.a.Children.Add(this.m_A);
		w();
	}

	private void W()
	{
		System.Windows.Controls.RadioButton radioButton = this.D;
		string content = (BS.Text = global::a.A.Nav_Water);
		radioButton.Content = content;
		Bs.Text = global::a.A.Water_Subtitle;
		BT.Text = global::a.A.Water_SetupTitle;
		Bt.Text = global::a.A.Water_SetupBody;
		this.N.Content = global::a.A.Water_SetupInIsland;
		BU.Text = global::a.A.Water_SetupFoot;
		A(this.K, Bu, global::a.A.Water_Garden);
		A(this.k, Bv, global::a.A.Water_Reminders);
		A(this.L, Bw, global::a.A.Water_Share);
		this.n.Content = global::a.A.Water_ShareSignIn;
		Bx.Text = global::a.A.Water_YourDay;
		BY.Text = global::a.A.Garden_Goal;
		this.O.Content = global::a.A.Garden_Use;
		BZ.Text = global::a.A.Garden_Cup;
		Bz.Text = global::a.A.Water_CupHelp;
		this.p.Content = global::a.A.Garden_Custom;
		bA.Text = global::a.A.Water_DayStart;
		ba.Text = global::a.A.Water_DayStartHelp;
		bB.Text = global::a.A.Water_YourGarden;
		bC.Text = global::a.A.Water_Pages;
		this.P.Content = global::a.A.Water_NewGarden;
		AutomationProperties.SetName(this.A, global::a.A.Garden_Goal);
		AutomationProperties.SetName(this.a, global::a.A.Garden_Weight);
		AutomationProperties.SetName(this.B, global::a.A.Garden_Cup);
		w();
	}

	private void w()
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			this.m_I = true;
			global::C.O data = r.Data;
			global::C.n A = r.Settings;
			this.d.Visibility = E(!data.SetUp);
			this.p.Visibility = E(data.SetUp);
			this.K.IsChecked = A.Enabled;
			BV.Text = (A.Enabled ? global::a.A.Water_GardenOn : global::a.A.Water_GardenOff);
			this.k.IsChecked = A.Reminders;
			this.k.IsEnabled = A.Enabled;
			BW.Text = (A.Enabled ? global::a.A.Water_RemindersText : global::a.A.Water_RemindersNeed);
			bool flag = this.m_A?.SignedIn ?? false;
			this.L.IsChecked = A.ShareWithFriends && flag;
			this.L.IsEnabled = flag && A.Enabled;
			this.n.Visibility = E(!flag);
			BX.Text = ((!flag) ? global::a.A.Water_ShareSignedOut : (A.ShareWithFriends ? global::a.A.Water_ShareOn : global::a.A.Water_ShareOff));
			this.Q.Opacity = (A.Enabled ? 1.0 : 0.45);
			this.Q.IsEnabled = A.Enabled;
			if (!this.A.IsKeyboardFocused)
			{
				this.A.Text = A.GoalMl.ToString(CultureInfo.InvariantCulture);
			}
			if (!this.a.IsKeyboardFocused)
			{
				this.a.Text = A.WeightKg?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
			}
			X();
			System.Windows.Controls.RadioButton radioButton = new System.Windows.Controls.RadioButton[4] { this.n, this.O, this.o, this.P }.FirstOrDefault((System.Windows.Controls.RadioButton P_0) => int.Parse((string)P_0.Tag, CultureInfo.InvariantCulture) == A.CupMl);
			(radioButton ?? this.p).IsChecked = true;
			this.B.Visibility = E(radioButton == null);
			if (!this.B.IsKeyboardFocused)
			{
				this.B.Text = A.CupMl.ToString(CultureInfo.InvariantCulture);
			}
			System.Windows.Controls.Button button = this.o;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(A.DayStartHour, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CL());
			button.Content = defaultInterpolatedStringHandler.ToStringAndClear();
			int num = Math.Max(1, data.Pages.Count);
			bb.Text = global::a.A.A(global::a.A.Garden_Page, data.CurrentPage + 1, num);
			bool A2 = global::C.e.IsPremium;
			string text = global::C.o.B(A.Ground, A2);
			this.m_A.A(text, false);
			this.m_A.A((data.CurrentPage < data.Pages.Count) ? data.Pages[data.CurrentPage] : null, data.SetUp ? data.CurrentPlot : 0, (string P_0) => global::C.o.a(P_0, A2));
			this.m_A.A(0.0, false, new global::C.L(Thirsty: false));
			this.p.Content = global::a.A.A(global::a.A.Water_GroundLine, (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl()) ? global::a.A.Garden_Ground_sunset : global::a.A.Garden_Ground_meadow);
			this.m_I = false;
		}
	}

	private void X()
	{
		if (int.TryParse(this.a.Text, CultureInfo.InvariantCulture, out var result) && result >= 20 && result <= 300)
		{
			int num = global::C.o.A(result);
			By.Text = global::a.A.A(global::a.A.Water_Suggested, num, result);
			System.Windows.Controls.Button button = this.O;
			global::C.R? obj = this.m_A;
			button.Visibility = E(obj == null || obj.Settings.GoalMl != num);
			this.O.Tag = num;
		}
		else
		{
			By.Text = global::a.A.Garden_NoWeight;
			this.O.Visibility = Visibility.Collapsed;
		}
	}

	private void A(Action<global::C.n> P_0)
	{
		if (!this.m_I)
		{
			this.m_A?.A(P_0);
		}
	}

	private void OnWaterSetup(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke();
	}

	private void OnWaterEnabledChanged(object sender, RoutedEventArgs e)
	{
		A(delegate(global::C.n P_0)
		{
			P_0.Enabled = this.K.IsChecked == true;
		});
	}

	private void OnWaterRemindersChanged(object sender, RoutedEventArgs e)
	{
		A(delegate(global::C.n P_0)
		{
			P_0.Reminders = this.k.IsChecked == true;
		});
	}

	private void OnWaterShareChanged(object sender, RoutedEventArgs e)
	{
		A(delegate(global::C.n P_0)
		{
			P_0.ShareWithFriends = this.L.IsChecked == true;
		});
	}

	private void OnWaterShareSignIn(object sender, RoutedEventArgs e)
	{
		this.G.IsChecked = true;
	}

	private void OnWaterFieldKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			Keyboard.ClearFocus();
		}
	}

	private void OnWaterGoalCommit(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (int.TryParse(this.A.Text, CultureInfo.InvariantCulture, out var A))
		{
			this.A(delegate(global::C.n P_0)
			{
				P_0.GoalMl = Math.Clamp(A / 100 * 100, 1000, 5000);
			});
		}
		w();
	}

	private void OnWaterWeightChanged(object sender, TextChangedEventArgs e)
	{
		if (!this.m_I)
		{
			X();
		}
	}

	private void OnWaterWeightCommit(object sender, KeyboardFocusChangedEventArgs e)
	{
		string text = this.a.Text.Trim();
		int result;
		int? A = ((int.TryParse(text, CultureInfo.InvariantCulture, out result) && result >= 20 && result <= 300) ? new int?(result) : ((int?)null));
		if (A.HasValue || text.Length == 0)
		{
			this.A(delegate(global::C.n P_0)
			{
				P_0.WeightKg = A;
			});
		}
		w();
	}

	private void OnWaterUseSuggestion(object sender, RoutedEventArgs e)
	{
		object tag = this.O.Tag;
		if (tag is int)
		{
			int A = (int)tag;
			this.A(delegate(global::C.n P_0)
			{
				P_0.GoalMl = A;
			});
		}
	}

	private void OnWaterCupChanged(object sender, RoutedEventArgs e)
	{
		if (this.m_I || !(sender is System.Windows.Controls.RadioButton { Tag: string tag }))
		{
			return;
		}
		int A = int.Parse(tag, CultureInfo.InvariantCulture);
		this.B.Visibility = E(A == 0);
		if (A != 0)
		{
			this.A(delegate(global::C.n P_0)
			{
				P_0.CupMl = A;
			});
		}
		else
		{
			this.B.Focus();
		}
	}

	private void OnWaterCupCommit(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (int.TryParse(this.B.Text, CultureInfo.InvariantCulture, out var A))
		{
			this.A(delegate(global::C.n P_0)
			{
				P_0.CupMl = Math.Clamp(A / 50 * 50, 100, 1000);
			});
		}
		w();
	}

	private void OnWaterDayStartClick(object sender, RoutedEventArgs e)
	{
		System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu
		{
			PlacementTarget = this.o,
			Placement = PlacementMode.Bottom
		};
		for (int i = 0; i <= 6; i++)
		{
			int A = i;
			System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(A, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CL());
			menuItem.Header = defaultInterpolatedStringHandler.ToStringAndClear();
			menuItem.IsCheckable = true;
			global::C.R? obj = this.m_A;
			menuItem.IsChecked = obj != null && obj.Settings.DayStartHour == A;
			System.Windows.Controls.MenuItem menuItem2 = menuItem;
			menuItem2.Click += delegate
			{
				this.A(delegate(global::C.n n)
				{
					n.DayStartHour = A;
				});
			};
			contextMenu.Items.Add(menuItem2);
		}
		contextMenu.IsOpen = true;
	}

	private void OnWaterGround(object sender, RoutedEventArgs e)
	{
		this.m_a?.Invoke();
	}

	private void OnWaterNewGarden(object sender, RoutedEventArgs e)
	{
		global::C.R r = this.m_A;
		if (r != null && ConfirmDialog.A(this, global::a.A.Water_NewGardenTitle, global::a.A.Water_NewGardenBody, global::a.A.Water_NewGarden, false))
		{
			r.A(DateTime.Now);
		}
	}

	public MainWindow(global::A.l commands)
	{
		this.m_A = commands;
		InitializeComponent();
		this.c.MaxLength = 2000;
		aG();
		P();
		k();
		T();
		aI();
		A(this.A, this.A);
		A(this.a, this.a);
		A(this.B, this.B);
		A(this.b, this.b);
		A(this.c, this.D);
		A(this.D, this.d);
		af();
		base.StateChanged += delegate
		{
			K();
		};
		ab();
		if (global::C.H.A)
		{
			A(this.a);
		}
		else
		{
			this.a.Visibility = (this.b.Visibility = Visibility.Collapsed);
			this.B.IsChecked = true;
			A(this.B);
		}
		this.m_D = new DispatcherTimer(TimeSpan.FromSeconds(1L), DispatcherPriority.Normal, delegate
		{
			aa();
		}, base.Dispatcher);
	}

	public void b(global::A.m P_0)
	{
		bool num = this.m_A?.PetId != P_0.PetId;
		this.m_A = P_0;
		if (num)
		{
			J();
		}
		CompanionSnapshot snapshot = P_0.Snapshot;
		var (text, color) = global::A.O.A(snapshot);
		this.C.Text = text;
		this.A.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(color.R, color.G, color.B));
		this.D.Visibility = E(snapshot.Mode == CompanionMode.Unpaired);
		this.d.Visibility = E(snapshot.Mode == CompanionMode.Pairing);
		this.E.Visibility = E(snapshot.Mode == CompanionMode.Paired);
		string text2 = (string.IsNullOrWhiteSpace(snapshot.PairedDeviceName) ? global::a.A.Paired_DefaultDevice : snapshot.PairedDeviceName);
		this.g.Text = global::a.A.A(global::a.A.Paired_Title, text2);
		A(snapshot.PendingQr);
		this.a.Visibility = E(!string.IsNullOrEmpty(P_0.Message));
		this.D.Text = P_0.Message ?? string.Empty;
		this.m_j = true;
		try
		{
			this.a.IsChecked = P_0.Autostart;
			this.B.IsChecked = P_0.Notifications;
			this.b.IsChecked = P_0.CrashReporting;
			this.C.IsChecked = P_0.UsageTracking;
			this.f.IsChecked = P_0.MusicIsland;
			this.p.IsChecked = P_0.ClaudeIsland;
			this.Q.IsChecked = P_0.CodexIsland;
			this.q.IsChecked = P_0.AntigravityIsland;
			d(P_0.CodexIsland);
			this.i.IsChecked = P_0.Pet;
			this.I.IsChecked = P_0.Incense && P_0.IncenseSignedIn;
			this.I.IsEnabled = P_0.IncenseSignedIn;
			TextBlock textBlock = BL;
			double opacity = (Bl.Opacity = (P_0.IncenseSignedIn ? 1.0 : 0.45));
			textBlock.Opacity = opacity;
			BM.Visibility = (P_0.IncenseSignedIn ? Visibility.Collapsed : Visibility.Visible);
			Bm.Visibility = ((!P_0.Incense || !P_0.IncenseSignedIn) ? Visibility.Collapsed : Visibility.Visible);
			this.J.IsChecked = P_0.PetRoam;
			this.J.IsEnabled = P_0.Pet;
			this.j.IsChecked = P_0.PetMusic;
			this.j.IsEnabled = P_0.Pet;
			foreach (System.Windows.Controls.RadioButton item in this.A.Children.OfType<System.Windows.Controls.RadioButton>())
			{
				item.IsChecked = (string)item.Tag == P_0.PetId;
			}
			ag();
			B(P_0);
			a(P_0);
			this.G.IsChecked = P_0.ClipboardIsland;
			this.g.IsChecked = P_0.QuickPaste;
			this.g.IsEnabled = P_0.ClipboardIsland;
			this.H.IsChecked = P_0.LanReceive;
			this.m.IsChecked = P_0.Screenshot;
			this.N.IsChecked = P_0.Recording;
			this.Q.IsChecked = P_0.RecordingArea == RecordingArea.Screen;
			this.q.IsChecked = P_0.RecordingArea == RecordingArea.Region;
			this.R.IsChecked = P_0.RecordingFps == 24;
			this.r.IsChecked = P_0.RecordingFps == 30;
			this.S.IsChecked = P_0.RecordingFps == 60;
			this.n.IsChecked = P_0.RecordingCursor;
			this.O.IsChecked = P_0.RecordingCursorHighlight;
			this.O.IsEnabled = P_0.RecordingCursor;
			this.E.IsChecked = P_0.IslandInCapture;
			bz.Text = P_0.RecordingFolder;
			C(P_0);
			this.h.IsChecked = P_0.Theme == ThemePreference.System;
			this.I.IsChecked = P_0.Theme == ThemePreference.Light;
			this.i.IsChecked = P_0.Theme == ThemePreference.Dark;
			this.k.IsChecked = !P_0.IslandLight;
			this.L.IsChecked = P_0.IslandLight;
			this.l.IsChecked = !P_0.IslandNotch;
			this.M.IsChecked = P_0.IslandNotch;
			this.F.IsChecked = P_0.IslandYield;
			this.A.Value = P_0.IslandScale;
			A(P_0.IslandScale);
			this.m_m = P_0.IslandTopBar;
			this.d.IsChecked = P_0.IslandTopBar;
			e(P_0.IslandNotch);
			A(P_0);
			E(P_0.IslandScreen);
			this.J.IsChecked = P_0.Language == LanguagePreference.System;
			this.j.IsChecked = P_0.Language == LanguagePreference.English;
			this.K.IsChecked = P_0.Language == LanguagePreference.Vietnamese;
		}
		finally
		{
			this.m_j = false;
		}
		UniformGrid[] array = new UniformGrid[6] { this.A, this.a, this.B, this.b, this.D, this.d };
		foreach (UniformGrid uniformGrid in array)
		{
			A(uniformGrid);
		}
		ac();
		ah();
		this.a.Value = P_0.RecordingShortcut;
		this.X.IsEnabled = P_0.RecordingShortcut != global::A.z.RecordingDefault;
		System.Windows.Controls.Button button = this.C;
		System.Windows.Controls.Button button2 = this.D;
		System.Windows.Controls.Button button3 = this.d;
		bool flag = (this.c.IsEnabled = !P_0.Busy);
		bool flag3 = (button3.IsEnabled = flag);
		bool isEnabled = (button2.IsEnabled = flag3);
		button.IsEnabled = isEnabled;
		A(P_0.Folders, false, P_0.FolderCounts);
	}

	private void A(IReadOnlyList<global::C.X> P_0, bool P_1 = false, IReadOnlyDictionary<string, int>? counts = null)
	{
		if (counts == null)
		{
			counts = this.m_A;
		}
		if (!P_1 && this.m_A != null && this.m_A.SequenceEqual(P_0) && (counts == null || (this.m_A != null && counts.SequenceEqual(this.m_A))))
		{
			return;
		}
		HashSet<string> A = this.m_A?.Select((global::C.X x) => x.Id).ToHashSet();
		this.m_A = P_0;
		this.m_A = counts;
		this.B.ItemsSource = P_0.Select((global::C.X x, int num) => new global::A.N(x.Id, x.Name, global::a.A.Folders_Delete, MainWindow.A(counts, x.Id), num == 0)).ToList();
		CG.Visibility = E(P_0.Count == 0);
		if (A == null)
		{
			return;
		}
		global::C.X A2 = P_0.FirstOrDefault((global::C.X x) => !A.Contains(x.Id));
		if ((object)A2 == null)
		{
			return;
		}
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			int index = P_0.ToList().IndexOf(A2);
			if (this.B.ItemContainerGenerator.ContainerFromIndex(index) is UIElement uIElement)
			{
				MainWindow.A(uIElement, -8.0, 450.0, Motion.RowIn, 0.97);
			}
		}, DispatcherPriority.Loaded);
	}

	private static string A(IReadOnlyDictionary<string, int>? counts, string P_1)
	{
		if (counts != null && counts.TryGetValue(P_1, out var value))
		{
			if (value != 1)
			{
				return global::a.A.A(global::a.A.Folders_Items, value);
			}
			return global::a.A.Folders_OneItem;
		}
		return string.Empty;
	}

	public void x()
	{
		if (this.G.Visibility == Visibility.Visible)
		{
			Y();
			this.G.IsChecked = true;
		}
		else
		{
			b(global::C.H.PremiumUrl, global::a.A.About_OpenFailed);
		}
	}

	public void c(bool P_0)
	{
		this.m_J = P_0;
		global::C.g.A(this, P_0);
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		global::C.g.A(this, this.m_J);
		A(global::C.e.IsPremium, this.m_J);
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == Window.WindowStateProperty && this.A != null)
		{
			aA();
		}
	}

	public void Y()
	{
		if (!base.IsVisible || base.WindowState == WindowState.Minimized)
		{
			base.WindowState = WindowState.Maximized;
		}
		Show();
		Activate();
	}

	public void y()
	{
		this.m_i = true;
		this.m_D.Stop();
		Close();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (!this.m_k)
		{
			object content = this.h.Content;
			global::a.M A = content as global::a.M;
			if (A != null && A.HasUnsavedPdfChanges)
			{
				e.Cancel = true;
				base.OnClosing(e);
				if (!this.m_K)
				{
					this.m_K = true;
					base.Dispatcher.BeginInvoke((Action)delegate
					{
						this.A(A);
					});
				}
				return;
			}
		}
		if (!this.m_i)
		{
			e.Cancel = true;
			Hide();
		}
		base.OnClosing(e);
	}

	public ValueTask Z()
	{
		if (!(this.h.Content is IAsyncDisposable asyncDisposable))
		{
			return ValueTask.CompletedTask;
		}
		return asyncDisposable.DisposeAsync();
	}

	public Task<bool> z()
	{
		if (!(this.h.Content is global::a.M m))
		{
			return Task.FromResult(result: true);
		}
		return m.A();
	}

	protected override void OnClosed(EventArgs e)
	{
		(this.h.Content as IDisposable)?.Dispose();
		base.OnClosed(e);
	}

	private async Task A(global::a.M P_0)
	{
		this.m_K = true;
		try
		{
			if (!(await P_0.A()))
			{
				return;
			}
			P_0.a();
			this.m_k = true;
			try
			{
				Close();
			}
			finally
			{
				this.m_k = false;
			}
		}
		finally
		{
			this.m_K = false;
		}
	}

	private void A(IPairingCode? P_0)
	{
		if (P_0 != this.m_A)
		{
			this.m_A = P_0;
			this.B.Source = ((P_0 == null) ? null : global::a.k.A(P_0.ToJson()));
			if (P_0 == null)
			{
				this.m_D.Stop();
				return;
			}
			aa();
			this.m_D.Start();
		}
	}

	private void OnMinimize(object sender, RoutedEventArgs e)
	{
		base.WindowState = WindowState.Minimized;
	}

	private void OnMaximize(object sender, RoutedEventArgs e)
	{
		base.WindowState = ((base.WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
	}

	private void OnCloseWindow(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void aA()
	{
		bool flag = base.WindowState == WindowState.Maximized;
		this.A.Margin = (flag ? new Thickness(7.0) : new Thickness(0.0));
		this.a.Content = (flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CN() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cm());
	}

	private void aa()
	{
		if (this.m_A != null)
		{
			TimeSpan timeSpan = this.m_A.ExpiresAt - DateTimeOffset.UtcNow;
			if (timeSpan < TimeSpan.Zero)
			{
				timeSpan = TimeSpan.Zero;
			}
			this.G.Text = global::a.A.A(global::a.A.Pairing_ExpiresIn, timeSpan.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cn()));
		}
	}

	public void aB()
	{
		ab();
	}

	private void ab()
	{
		this.A.Content = global::a.A.Tools_Title;
		this.c.Text = global::a.A.Tools_Settings;
		aF();
		(this.h.Content as global::a.M)?.B();
		base.Title = global::a.A.AppTitle;
		this.E.Text = global::a.A.Unpaired_Title;
		this.e.Text = global::a.A.Unpaired_Body;
		this.C.Content = global::a.A.Unpaired_ShowQr;
		this.F.Text = global::a.A.Pairing_Title;
		this.f.Text = global::a.A.Pairing_Instructions;
		this.c.Content = global::a.A.Pairing_Cancel;
		this.H.Text = global::a.A.Paired_Body;
		this.D.Content = global::a.A.Paired_Repair;
		this.d.Content = global::a.A.Paired_Unpair;
		this.Z.Text = global::a.A.Desc_Autostart;
		this.aA.Text = global::a.A.Desc_Notifications;
		this.ab.Text = global::a.A.Desc_Crash;
		this.ac.Text = global::a.A.Desc_Usage;
		Bb.Text = global::a.A.Desc_Music;
		p();
		L();
		CI.Text = global::a.A.Desc_Claude;
		CJ.Text = global::a.A.Desc_Codex;
		Ck.Text = global::a.A.Desc_Antigravity;
		this.aa.Content = global::a.A.Agents_OpenHooks;
		Cj.Text = global::a.A.Agents_TrustOnce;
		this.Y.Text = global::a.A.Settings_Group_Startup;
		this.aa.Text = global::a.A.Settings_Group_Reports;
		Bp.Text = global::a.A.Desc_Pet;
		Bq.Text = global::a.A.Desc_PetRoam;
		Br.Text = global::a.A.Desc_PetMusic;
		Bc.Text = global::a.A.Desc_Clipboard;
		Bd.Text = global::a.A.Desc_QuickPaste;
		Be.Text = global::a.A.Desc_Lan;
		this.W.Text = global::a.A.Settings_Theme;
		this.h.Content = global::a.A.Settings_Theme_System;
		this.I.Content = global::a.A.Settings_Theme_Light;
		System.Windows.Controls.RadioButton radioButton = this.i;
		object content = (this.k.Content = global::a.A.Settings_Theme_Dark);
		radioButton.Content = content;
		this.L.Content = global::a.A.Settings_Theme_Light;
		this.aQ.Text = global::a.A.Settings_IslandTheme;
		this.aq.Text = global::a.A.Settings_IslandShape;
		this.l.Content = global::a.A.Settings_IslandShape_Pill;
		this.M.Content = global::a.A.Settings_IslandShape_Notch;
		aT.Text = global::a.A.Settings_IslandSize;
		e(this.M.IsChecked == true);
		this.k.Content = global::a.A.Settings_IslandSize_Reset;
		@as.Text = global::a.A.Settings_IslandSize_Default;
		AutomationProperties.SetName(this.A, global::a.A.Settings_IslandSize);
		this.w.Text = global::a.A.Settings_Language;
		System.Windows.Controls.RadioButton radioButton2 = this.a;
		string content2 = (this.d.Text = global::a.A.Nav_Pairing);
		radioButton2.Content = content2;
		System.Windows.Controls.RadioButton radioButton3 = this.B;
		content2 = (this.V.Text = global::a.A.Nav_General);
		radioButton3.Content = content2;
		System.Windows.Controls.RadioButton radioButton4 = this.C;
		content2 = (this.aP.Text = global::a.A.Nav_Island);
		radioButton4.Content = content2;
		BL.Text = global::a.A.Incense_Rooms;
		Bl.Text = global::a.A.Incense_Setting_Text;
		this.A.Text = global::a.A.Incense_Setting_NeedsGoogle + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA();
		this.a.Text = global::a.A.Incense_Setting_SignIn;
		Bm.Text = global::a.A.Incense_Setting_On;
		System.Windows.Controls.RadioButton radioButton5 = this.c;
		content2 = (BN.Text = global::a.A.Nav_Pets);
		radioButton5.Content = content2;
		System.Windows.Controls.RadioButton radioButton6 = this.f;
		content2 = (Cg.Text = global::a.A.Nav_Agents);
		radioButton6.Content = content2;
		System.Windows.Controls.RadioButton radioButton7 = this.F;
		content2 = (Ce.Text = global::a.A.Nav_Folders);
		radioButton7.Content = content2;
		System.Windows.Controls.RadioButton radioButton8 = this.E;
		content2 = (bq.Text = global::a.A.Nav_Screenshot);
		radioButton8.Content = content2;
		bS.Text = global::a.A.Desc_Screenshot;
		bs.Text = global::a.A.Row_ScreenshotHotkey;
		bT.Text = global::a.A.Desc_Hotkey;
		this.v.Content = global::a.A.Screenshot_Reset;
		System.Windows.Controls.Button button = this.V;
		content = (this.w.Content = global::a.A.Screenshot_Change);
		button.Content = content;
		ah();
		System.Windows.Controls.RadioButton radioButton9 = this.e;
		content2 = (bt.Text = global::a.A.Nav_Recording);
		radioButton9.Content = content2;
		bV.Text = global::a.A.Desc_Recording;
		bx.Text = global::a.A.Row_ScreenshotHotkey;
		this.X.Content = global::a.A.Screenshot_Reset.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CO(), global::A.z.RecordingDefault.Label);
		this.a.A();
		bY.Text = global::a.A.Rec_Area;
		this.Q.Content = global::a.A.Rec_Area_Screen;
		this.q.Content = global::a.A.Rec_Area_Region;
		by.Text = global::a.A.Rec_Fps;
		this.R.Content = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Co();
		this.r.Content = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CP();
		this.S.Content = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cp();
		bZ.Text = global::a.A.Rec_Folder;
		this.x.Content = global::a.A.Rec_ChooseFolder;
		this.Y.Content = global::a.A.Rec_OpenFolder;
		CE.Text = global::a.A.Rec_StartNow;
		this.W.Content = global::a.A.Screenshot_TakeNow;
		CF.Text = global::a.A.Page_Folders;
		CG.Text = global::a.A.Folders_Empty;
		this.aA.Content = global::a.A.Folders_Add;
		AutomationProperties.SetName(this.C, global::a.A.Folders_NewName);
		Cf.Text = global::a.A.Folders_NewName;
		if (this.m_A != null)
		{
			A(this.m_A, true);
		}
		ad();
		aC();
		t();
		A(this.a, this.y, global::a.A.Row_Autostart);
		A(this.B, this.z, global::a.A.Row_Notifications);
		A(this.b, this.aB, global::a.A.Row_CrashReporting);
		A(this.C, this.aC, global::a.A.Row_UsageTracking);
		A(this.f, BB, global::a.A.Row_Music);
		A(this.F, BA, global::a.A.Row_IslandYield);
		A(this.d, this.aR, global::a.A.Row_IslandTopBar);
		A(this.i, BP, global::a.A.Row_Pet);
		Bo.Text = global::a.A.Row_PetSkin;
		ag();
		A(this.J, BQ, global::a.A.Row_PetRoam);
		A(this.j, BR, global::a.A.Row_PetMusic);
		A(this.G, BC, global::a.A.Row_Clipboard);
		A(this.g, BD, global::a.A.Row_QuickPaste);
		A(this.H, BE, global::a.A.Row_LanReceive);
		A(this.m, br, global::a.A.Row_Screenshot);
		A(this.N, bu, global::a.A.Row_Recording);
		A(this.n, bv, global::a.A.Rec_Cursor);
		bW.Text = global::a.A.Desc_Cursor;
		A(this.O, bw, global::a.A.Rec_HighlightCursor);
		bX.Text = global::a.A.Rec_HighlightCursorHint;
		A(this.E, aU, global::a.A.Row_IslandInCapture);
		au.Text = global::a.A.Desc_IslandInCapture;
		CA.Text = global::a.A.Rec_Audio;
		Ca.Text = global::a.A.Rec_AudioHint;
		A(this.o, Cb, global::a.A.RecSetup_System);
		CC.Text = global::a.A.Rec_SystemDesc;
		A(this.P, CD, global::a.A.RecSetup_Mic);
		Cd.Text = global::a.A.Rec_MicDesc;
		this.v.Text = global::a.A.Page_General;
		l();
		q();
		R();
		this.ap.Text = global::a.A.Page_Island;
		Bn.Text = global::a.A.Page_Pets;
		bR.Text = global::a.A.Page_Screenshot;
		bU.Text = global::a.A.Page_Recording;
		CH.Text = global::a.A.Page_Agents;
		Cl.Text = global::a.A.Page_Account;
		A(this.p, Ch, global::a.A.Row_Claude);
		A(this.Q, Ci, global::a.A.Row_Codex);
		A(this.q, CK, global::a.A.Row_Antigravity);
		this.J.Content = global::a.A.Settings_Language_System;
		this.j.Content = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CQ();
		this.K.Content = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cq();
		this.B.Text = global::a.A.Footer_CloseHint;
		this.b.Content = global::a.A.Footer_Exit;
		AutomationProperties.SetName(this.A, global::a.A.Window_Minimize);
		AutomationProperties.SetName(this.a, global::a.A.Window_Maximize);
		AutomationProperties.SetName(this.B, global::a.A.Window_Close);
		I();
		W();
		d();
		F();
		Q();
		ac();
	}

	private void aC()
	{
		System.Windows.Controls.RadioButton radioButton = this.G;
		string content = (CL.Text = global::a.A.Nav_Account);
		radioButton.Content = content;
		CM.Text = global::a.A.Account_SignedOutTitle;
		Cm.Text = global::a.A.Account_SignedOutBody;
		this.ab.Content = global::a.A.Account_Cancel;
		System.Windows.Controls.Button button = this.aD;
		object content2 = (this.af.Content = global::a.A.Account_SignOut);
		button.Content = content2;
		Cp.Text = global::a.A.Account_PremiumTitle;
		CQ.Text = global::a.A.Account_PremiumBlurb;
		this.ad.Content = global::a.A.Account_GetPremium;
		this.ae.Content = global::a.A.Account_Manage;
		Cq.Text = global::a.A.Account_Premium.ToUpper(global::a.A.Culture ?? CultureInfo.CurrentCulture);
		Ct.Text = global::a.A.Account_IphoneNote;
		aD();
	}

	public void D(bool P_0)
	{
		this.G.Visibility = E(P_0);
		i();
		ac();
	}

	public void a(global::A.M P_0)
	{
		int num = B(this.m_A);
		this.m_A = P_0;
		l();
		R();
		aD();
		ac();
		if (B(P_0) != num && this.u.IsVisible)
		{
			A(this.b, 12.0, 350.0, Motion.EaseOut, 1.0);
		}
	}

	private static int B(global::A.M P_0)
	{
		if (P_0.Email != null)
		{
			if (!P_0.Premium)
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	private void ac()
	{
		this.b.Visibility = E(this.G.Visibility == Visibility.Visible);
		this.b.Text = ((this.m_A.Email == null) ? global::a.A.Account_NotSignedIn : (this.m_A.Premium ? global::a.A.Account_Premium : global::a.A.Account_Free));
	}

	private void aD()
	{
		this.m_A.A(out string text, out bool flag, out DateTimeOffset? dateTimeOffset, out bool flag2, out bool flag3, out string text2, out string _, out string _, out string text5);
		string text6 = text;
		bool flag4 = flag;
		DateTimeOffset? dateTimeOffset2 = dateTimeOffset;
		bool flag5 = flag2;
		bool flag6 = flag3;
		string text7 = text2;
		this.F.Visibility = E(text6 == null);
		this.f.Visibility = E(text6 != null && !flag4);
		this.g.Visibility = E(text6 != null && flag4);
		this.aB.IsEnabled = !flag6;
		this.c.Visibility = E(flag6);
		CN.Text = (flag6 ? global::a.A.Account_Waiting : global::a.A.Account_SignIn);
		this.ab.Visibility = E(flag6);
		A();
		string text8 = (string.IsNullOrWhiteSpace(this.m_A.Name) ? null : this.m_A.Name);
		TextBlock co = Co;
		text5 = (CR.Text = text8 ?? text6 ?? string.Empty);
		co.Text = text5;
		CP.Text = ((text8 != null && text6 != null) ? global::a.A.A(global::a.A.Account_FreeWithEmail, text6) : global::a.A.Account_Free);
		Cr.Text = ((text8 != null && text6 != null) ? global::a.A.A(global::a.A.Account_EmailPrivate, text6) : string.Empty);
		Cr.Visibility = E(text8 != null && text6 != null);
		TextBlock cS = CS;
		string text10;
		if (dateTimeOffset2.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset2.GetValueOrDefault();
			text10 = global::a.A.A(global::a.A.Account_RenewsOn, valueOrDefault.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CR(), global::a.A.Culture ?? CultureInfo.CurrentCulture));
		}
		else
		{
			text10 = string.Empty;
		}
		cS.Text = text10;
		CS.Visibility = E(dateTimeOffset2.HasValue);
		System.Windows.Controls.Button button = this.ac;
		System.Windows.Controls.Button button2 = this.aF;
		System.Windows.Controls.Button button3 = this.aD;
		flag = (this.af.IsEnabled = !flag5);
		flag2 = (button3.IsEnabled = flag);
		flag3 = (button2.IsEnabled = flag2);
		button.IsEnabled = flag3;
		System.Windows.Shapes.Path path = this.D;
		Visibility visibility = (this.d.Visibility = E(flag5));
		path.Visibility = visibility;
		TextBlock cO = CO;
		text5 = (Cs.Text = (flag5 ? global::a.A.Account_Refreshing : global::a.A.Account_Refresh));
		cO.Text = text5;
		Ct.Visibility = E(global::C.H.A && text6 != null);
		Cn.Visibility = E(text6 == null && text7 != null);
		Cn.Text = ((text7 == global::a.A.Account_SignInFailed) ? global::a.A.Account_SignInFailedShort : (text7 ?? string.Empty));
		CT.Visibility = E(text6 != null && text7 != null);
		CT.Text = text7 ?? string.Empty;
	}

	private async void OnSignIn(object sender, RoutedEventArgs e)
	{
		await this.m_A.f();
	}

	private void OnCancelSignIn(object sender, RoutedEventArgs e)
	{
		this.m_A.G();
	}

	private void OnPremium(object sender, RoutedEventArgs e)
	{
		b(global::C.H.PremiumUrl, global::a.A.About_OpenFailed);
	}

	private async void OnRefreshAccount(object sender, RoutedEventArgs e)
	{
		await this.m_A.H();
	}

	private async void OnSignOut(object sender, RoutedEventArgs e)
	{
		string text = global::a.A.A(global::a.A.Account_SignOutConfirm, this.m_A.Email ?? string.Empty);
		if (ConfirmDialog.A(this, global::a.A.Account_SignOut, text, global::a.A.Account_SignOut))
		{
			await this.m_A.g();
		}
	}

	private void ad()
	{
		System.Windows.Controls.RadioButton radioButton = this.g;
		string content = (CU.Text = global::a.A.Nav_Privacy);
		radioButton.Content = content;
		System.Windows.Controls.RadioButton radioButton2 = this.H;
		content = (cA.Text = global::a.A.Nav_About);
		radioButton2.Content = content;
		Cu.Text = global::a.A.Privacy_Intro;
		CV.Text = global::a.A.Privacy_Clipboard_Title;
		Cv.Text = global::a.A.Privacy_Clipboard_Body;
		CW.Text = global::a.A.Privacy_Local_Title;
		Cw.Text = global::a.A.Privacy_Local_Body;
		CX.Text = global::a.A.Privacy_Agents_Title;
		Cx.Text = global::a.A.Privacy_Agents_Body;
		CY.Text = global::a.A.Privacy_Network_Title;
		Cy.Text = global::a.A.Privacy_Network_Body;
		CZ.Text = global::a.A.Privacy_Feedback_Title;
		Cz.Text = global::a.A.Privacy_Feedback_Body;
		this.aG.Content = global::a.A.Privacy_OpenData;
		ca.Text = global::a.A.A(global::a.A.About_Version, global::C.H.VersionText) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.A.About_Tagline;
		cG.Text = global::a.A.A(global::a.A.About_Copyright, DateTime.Now.Year);
		this.B.Text = global::a.A.About_Website;
		this.b.Text = global::a.A.About_Releases;
		this.C.Text = global::a.A.About_ReplayIntro;
		this.ag.Content = global::a.A.Island_Update_Later;
		cc.Text = global::a.A.Feedback_Title;
		cD.Text = global::a.A.Desc_Feedback;
		this.A.Content = global::a.A.Feedback_Message;
		AutomationProperties.SetHelpText(this.c, global::a.A.Feedback_Hint);
		cd.Text = global::a.A.Feedback_Placeholder;
		cE.Text = global::a.A.Feedback_AddPicture;
		AutomationProperties.SetName(this.ah, global::a.A.Feedback_AddPicture);
		G();
		ae();
	}

	private async void OnUpdateAction(object sender, RoutedEventArgs e)
	{
		global::C.h result = this.m_A.Result;
		if ((object)result != null && result.Outcome == UpdateOutcome.Available && !this.m_L)
		{
			await this.m_A.c();
			return;
		}
		this.m_L = false;
		await this.m_A.C();
	}

	private void OnUpdateLater(object sender, RoutedEventArgs e)
	{
		this.m_L = true;
		ae();
	}

	public void aE()
	{
		Y();
		this.H.IsChecked = true;
	}

	public void A(global::C.I P_0)
	{
		int num = a(this.m_A);
		this.m_A = P_0;
		if (P_0.Busy)
		{
			this.m_L = false;
		}
		ae();
		if (a(P_0) != num && this.v.IsVisible)
		{
			this.W.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0));
			this.C.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0));
		}
	}

	private static int a(global::C.I P_0)
	{
		if ((object)P_0 != null)
		{
			if (P_0.Progress.HasValue)
			{
				return 3;
			}
			if (P_0.Busy)
			{
				return 1;
			}
			global::C.h result = P_0.Result;
			if ((object)result != null)
			{
				return (int)(4 + result.Outcome);
			}
		}
		return 0;
	}

	private void ae()
	{
		this.m_A.A(out bool flag, out global::C.h h, out int? num);
		bool flag2 = flag;
		global::C.h h2 = h;
		int? num2 = num;
		bool flag3 = (object)h2 != null && h2.Outcome == UpdateOutcome.Available && !this.m_L;
		UpdateOutcome? updateOutcome = (this.m_L ? ((UpdateOutcome?)null) : h2?.Outcome);
		TextBlock textBlock = cb;
		object text;
		if (!num2.HasValue)
		{
			text = (flag3 ? global::a.A.A(global::a.A.About_UpdateAvailable, h2.LatestVersion ?? string.Empty) : ((updateOutcome == UpdateOutcome.UpToDate && !flag2) ? global::a.A.About_UpToDateTitle : global::a.A.About_UpdatesTitle));
		}
		else
		{
			int valueOrDefault = num2.GetValueOrDefault();
			text = global::a.A.A(global::a.A.About_Downloading, valueOrDefault);
		}
		textBlock.Text = (string)text;
		TextBlock textBlock2 = cC;
		string text2;
		if (num2.HasValue)
		{
			text2 = global::a.A.About_KeepUsing;
		}
		else
		{
			string text3;
			if (flag2)
			{
				text3 = global::a.A.About_Looking;
			}
			else
			{
				string text4 = ((!flag3) ? (updateOutcome switch
				{
					UpdateOutcome.UpToDate => global::a.A.A(global::a.A.About_CheckedNow, global::C.H.VersionText), 
					UpdateOutcome.NotInstalled => global::a.A.About_NotInstalled, 
					UpdateOutcome.Failed => global::a.A.About_CheckFailed, 
					UpdateOutcome.InstallFailed => global::a.A.About_UpdateFailed, 
					_ => global::a.A.About_UpdateNote, 
				}) : global::a.A.A(global::a.A.About_YouHave, global::C.H.VersionText));
				text3 = text4;
			}
			text2 = text3;
		}
		textBlock2.Text = text2;
		this.aH.IsEnabled = !flag2;
		this.E.Visibility = E(flag2);
		cB.Text = (num2.HasValue ? global::a.A.About_DownloadingButton : (flag2 ? global::a.A.About_Checking : (flag3 ? global::a.A.About_Install : global::a.A.About_CheckUpdate)));
		this.ag.Visibility = E(flag3 && !flag2);
		this.C.Visibility = E(num2.HasValue);
		double num3 = ((this.C.ActualWidth > 0.0) ? this.C.ActualWidth : 0.0);
		this.L.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(num3 * Math.Clamp((double)num2.GetValueOrDefault() / 100.0, 0.0, 1.0), 300.0));
	}

	private void OnOpenWebsite(object sender, RoutedEventArgs e)
	{
		b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cr(), global::a.A.About_OpenFailed);
	}

	private void OnOpenReleases(object sender, RoutedEventArgs e)
	{
		b(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CS(), global::a.A.About_OpenFailed);
	}

	private void OnReplayIntro(object sender, RoutedEventArgs e)
	{
		this.m_A.a();
	}

	private void OnOpenDataFolder(object sender, RoutedEventArgs e)
	{
		string rootDirectory = LocalFiles.ForCurrentUser().RootDirectory;
		Directory.CreateDirectory(rootDirectory);
		b(rootDirectory, global::a.A.Privacy_OpenFailed);
	}

	private void b(string P_0, string P_1)
	{
		try
		{
			Process.Start(new ProcessStartInfo(P_0)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is IOException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			ConfirmDialog.A(this, global::a.A.AppTitle, P_1);
		}
	}

	private static void A(System.Windows.Controls.CheckBox P_0, TextBlock P_1, string P_2)
	{
		P_1.Text = P_2;
		AutomationProperties.SetName(P_0, P_2);
	}

	private void OnNavChecked(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && isChecked.HasValue && isChecked == true && this.U != null)
		{
			A(radioButton);
		}
	}

	private void A(System.Windows.Controls.RadioButton P_0)
	{
		bool flag = P_0 == this.A;
		this.A.Visibility = E(!flag);
		this.h.Visibility = E(flag);
		if (flag && this.h.Content == null)
		{
			this.h.Content = global::a.y.A(this.m_A.A, this.m_A.A, this.m_A.OfficeDataFolder, this.m_A.PdfSharing, x);
		}
		b(flag && ((this.h.Content as global::a.M)?.IsPdfWorkspace ?? false));
		aF();
		this.h.Visibility = Visibility.Collapsed;
		(System.Windows.Controls.RadioButton, System.Windows.Controls.Panel)[] navPages = NavPages;
		for (int i = 0; i < navPages.Length; i++)
		{
			(System.Windows.Controls.RadioButton, System.Windows.Controls.Panel) tuple = navPages[i];
			var (radioButton, _) = tuple;
			tuple.Item2.Visibility = E(radioButton == P_0);
		}
		A(P_0, base.IsLoaded);
		this.A.ScrollToTop();
		K();
	}

	private void A(System.Windows.Controls.RadioButton P_0, bool P_1)
	{
		this.C.UpdateLayout();
		double to = P_0.TranslatePoint(default(System.Windows.Point), this.C).Y;
		this.A.BeginAnimation(TranslateTransform.YProperty, P_1 ? Motion.To(to, 500.0, Motion.SpringIsland) : null);
		this.A.Y = to;
	}

	public void A(string? P_0 = null, IReadOnlyList<string>? files = null, bool P_2 = false)
	{
		Y();
		this.A.IsChecked = true;
		A(this.A);
		((global::a.M)this.h.Content).A(P_0, files, P_2);
	}

	private void aF()
	{
		AutomationProperties.SetName(this.A, (this.A.IsChecked == true) ? global::a.A.A(global::a.A.Tools_CurrentPage, global::a.A.Tools_Title) : global::a.A.Tools_Title);
	}

	private static void A(UIElement P_0, double P_1, double P_2, IEasingFunction P_3, double P_4 = 1.0)
	{
		TranslateTransform translateTransform = new TranslateTransform(0.0, P_1);
		ScaleTransform scaleTransform = new ScaleTransform(P_4, P_4);
		P_0.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		P_0.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)scaleTransform,
				(Transform)translateTransform
			}
		};
		P_0.Opacity = 0.0;
		P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, P_2, Motion.EaseOut));
		translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(P_1, 0.0, P_2, P_3));
		if (P_4 != 1.0)
		{
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(P_4, 1.0, P_2, P_3));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(P_4, 1.0, P_2, P_3));
		}
	}

	private void A(Border P_0, UniformGrid P_1)
	{
		this.m_A[P_1] = P_0;
		P_0.RenderTransform = new TranslateTransform();
		P_1.SizeChanged += delegate(object obj, SizeChangedEventArgs e)
		{
			A(P_1, e.PreviousSize.Width > 0.0);
		};
		foreach (System.Windows.Controls.RadioButton item in P_1.Children.OfType<System.Windows.Controls.RadioButton>())
		{
			item.Checked += delegate
			{
				A(P_1);
			};
		}
	}

	private void A(UniformGrid P_0, bool P_1 = true)
	{
		List<System.Windows.Controls.RadioButton> list = P_0.Children.OfType<System.Windows.Controls.RadioButton>().ToList();
		int num = list.FindIndex((System.Windows.Controls.RadioButton radioButton) => radioButton.IsChecked == true);
		Border border = this.m_A[P_0];
		border.Visibility = E(num >= 0);
		if (num < 0 || P_0.ActualWidth <= 0.0)
		{
			return;
		}
		double num2 = (border.Width = P_0.ActualWidth / (double)list.Count);
		TranslateTransform translateTransform = (TranslateTransform)border.RenderTransform;
		double num4 = (double)num * num2;
		if (!this.m_A.TryGetValue(P_0, out var value) || !(Math.Abs(value - num4) < 0.5))
		{
			this.m_A[P_0] = num4;
			if (P_1 && base.IsVisible)
			{
				translateTransform.BeginAnimation(TranslateTransform.XProperty, Motion.To(num4, 450.0, Motion.SpringIsland));
				return;
			}
			translateTransform.BeginAnimation(TranslateTransform.XProperty, null);
			translateTransform.X = num4;
		}
	}

	private void d(bool P_0)
	{
		bool flag = this.k.Visibility == Visibility.Visible;
		this.k.Visibility = E(P_0);
		if (P_0 && !flag && base.IsVisible)
		{
			A(this.k, 12.0, 350.0, Motion.EaseOut, 1.0);
		}
	}

	private void af()
	{
		int[] array = new int[4] { 0, 250, 500, 120 };
		foreach (int A in array)
		{
			ScaleTransform A2 = new ScaleTransform(1.0, 0.3);
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
			{
				Width = 3.0,
				Height = 14.0,
				RadiusX = 1.5,
				RadiusY = 1.5,
				Margin = new Thickness(1.0, 0.0, 1.0, 0.0),
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				RenderTransform = A2
			};
			rectangle.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			this.M.Children.Add(rectangle);
			if (Motion.Enabled)
			{
				Motion.WhileVisible(rectangle, delegate
				{
					A2.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.Ambient(new DoubleAnimation(0.3, 1.0, TimeSpan.FromMilliseconds(450L))
					{
						AutoReverse = true,
						RepeatBehavior = RepeatBehavior.Forever,
						BeginTime = TimeSpan.FromMilliseconds(A),
						EasingFunction = new SineEase
						{
							EasingMode = EasingMode.EaseInOut
						}
					}));
				}, delegate
				{
					A2.BeginAnimation(ScaleTransform.ScaleYProperty, null);
				});
			}
		}
	}

	private static Visibility E(bool P_0)
	{
		if (!P_0)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	private async void OnShowQr(object sender, RoutedEventArgs e)
	{
		await this.m_A.A();
	}

	private async void OnRepair(object sender, RoutedEventArgs e)
	{
		await this.m_A.A();
	}

	private async void OnCancelPairing(object sender, RoutedEventArgs e)
	{
		await this.m_A.B();
	}

	private async void OnUnpair(object sender, RoutedEventArgs e)
	{
		string text = this.m_A?.Snapshot.PairedDeviceName;
		string text2 = global::a.A.A(global::a.A.Paired_UnpairConfirm, string.IsNullOrWhiteSpace(text) ? global::a.A.Paired_DefaultDevice : text);
		if (ConfirmDialog.A(this, global::a.A.Paired_Unpair, text2, global::a.A.Paired_Unpair))
		{
			await this.m_A.b();
		}
	}

	private void OnAutostartChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.A(this.a.IsChecked == true);
		}
	}

	private void OnNotificationsChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.a(this.B.IsChecked == true);
		}
	}

	private void OnCrashReportingChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.B(this.b.IsChecked == true);
		}
	}

	private void OnUsageTrackingChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.b(this.C.IsChecked == true);
		}
	}

	private async void OnMusicChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			await this.m_A.C(this.f.IsChecked == true);
		}
	}

	private async void OnIslandChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			await this.m_A.c(this.p.IsChecked == true);
		}
	}

	private async void OnAntigravityChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			await this.m_A.d(this.q.IsChecked == true);
		}
	}

	private async void OnCodexChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			await this.m_A.D(this.Q.IsChecked == true);
		}
	}

	private void OnIncenseChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.j(this.I.IsChecked == true);
		}
	}

	private void OnPetChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.E(this.i.IsChecked == true);
		}
	}

	private static ImageSource A(ImageSource P_0)
	{
		double num = ((P_0.Width > 0.0) ? (512.0 * P_0.Height / P_0.Width) : 512.0);
		DrawingImage drawingImage = new DrawingImage(new DrawingGroup
		{
			Children = 
			{
				(Drawing)new GeometryDrawing(System.Windows.Media.Brushes.Transparent, null, new RectangleGeometry(new Rect(0.0, 0.0, 512.0, 512.0))),
				(Drawing)new ImageDrawing(P_0, new Rect(0.0, (512.0 - num) / 2.0, 512.0, num))
			}
		});
		drawingImage.Freeze();
		return drawingImage;
	}

	public void A(bool P_0, bool P_1)
	{
		bool flag = !P_0 && P_1;
		base.Icon = (P_0 ? MainWindow.m_a : (flag ? MainWindow.m_B : MainWindow.m_A));
		System.Windows.Controls.Image image = this.A;
		System.Windows.Controls.Image image2 = this.a;
		System.Windows.Controls.Image image3 = this.D;
		ImageSource imageSource = (this.d.Source = (flag ? MainWindow.m_B : MainWindow.m_b));
		ImageSource imageSource3 = (image3.Source = imageSource);
		ImageSource source = (image2.Source = imageSource3);
		image.Source = source;
		nint handle = new WindowInteropHelper(this).Handle;
		global::A.n.A? a = (P_0 ? new global::A.n.A?(global::A.n.A) : (flag ? new global::A.n.A?(global::A.n.a) : ((global::A.n.A?)null)));
		if (handle != IntPtr.Zero && (!this.m_l || !(this.m_A == a)))
		{
			this.m_l = true;
			this.m_A = a;
			global::A.n.A(handle, a);
		}
	}

	private void aG()
	{
		foreach (global::b.H skin in global::b.h.Skins)
		{
			ImageSource imageSource = global::b.h.A(skin);
			TranslateTransform A = new TranslateTransform();
			ScaleTransform A2 = new ScaleTransform();
			System.Windows.Controls.Image element = new System.Windows.Controls.Image
			{
				Source = imageSource,
				Height = 64.0,
				Stretch = Stretch.Uniform
			};
			System.Windows.Controls.Image image = new System.Windows.Controls.Image
			{
				Source = a(imageSource),
				Height = 64.0,
				Stretch = Stretch.Uniform,
				OpacityMask = new ImageBrush(imageSource)
				{
					Stretch = Stretch.Uniform
				},
				Opacity = 0.35
			};
			Grid grid = new Grid
			{
				Children = 
				{
					(UIElement)element,
					(UIElement)image
				},
				RenderTransformOrigin = new System.Windows.Point(0.5, 1.0),
				RenderTransform = new TransformGroup
				{
					Children = 
					{
						(Transform)A2,
						(Transform)A
					}
				}
			};
			PremiumBadge premiumBadge = new PremiumBadge
			{
				Width = 22.0,
				Height = 21.0,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, -6.0, 0.0, 0.0)
			};
			Grid grid2 = new Grid();
			grid2.Children.Add(new StackPanel
			{
				Children = 
				{
					(UIElement)grid,
					(UIElement)new TextBlock
					{
						Text = skin.Name,
						FontSize = 13.0,
						Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
						HorizontalAlignment = System.Windows.HorizontalAlignment.Center
					}
				}
			});
			grid2.Children.Add(premiumBadge);
			System.Windows.Controls.RadioButton radioButton = new System.Windows.Controls.RadioButton
			{
				GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CT(),
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ct()),
				Tag = skin.Id,
				Content = grid2
			};
			AutomationProperties.SetName(radioButton, skin.Name);
			radioButton.Checked += OnPetSkinChanged;
			radioButton.Checked += delegate
			{
				MainWindow.A(A2, A);
			};
			this.A.Children.Add(radioButton);
			this.m_A[skin.Id] = (grid, image, premiumBadge);
		}
	}

	private static void A(ScaleTransform P_0, TranslateTransform P_1)
	{
		if (Motion.Enabled)
		{
			P_1.BeginAnimation(TranslateTransform.YProperty, A(0.0, -8.0));
			P_0.BeginAnimation(ScaleTransform.ScaleXProperty, A(1.0, 1.05));
			P_0.BeginAnimation(ScaleTransform.ScaleYProperty, A(1.0, 1.05));
		}
	}

	private static ImageSource? a(ImageSource P_0)
	{
		if (!(P_0 is BitmapSource source))
		{
			return null;
		}
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(source, PixelFormats.Gray8, null, 0.0);
		formatConvertedBitmap.Freeze();
		return formatConvertedBitmap;
	}

	private void ag()
	{
		List<string> list = new List<string>();
		foreach (System.Windows.Controls.RadioButton item4 in this.A.Children.OfType<System.Windows.Controls.RadioButton>())
		{
			string A = (string)item4.Tag;
			bool flag = !global::C.e.A(A);
			(FrameworkElement Picture, System.Windows.Controls.Image Grey, PremiumBadge Badge) tuple = this.m_A[A];
			FrameworkElement item = tuple.Picture;
			System.Windows.Controls.Image item2 = tuple.Grey;
			PremiumBadge item3 = tuple.Badge;
			item.Opacity = (flag ? 0.6 : 1.0);
			Visibility visibility = (item3.Visibility = E(flag));
			item2.Visibility = visibility;
			item4.ToolTip = (flag ? global::a.A.Pet_PremiumLock : null);
			if (flag)
			{
				list.Add(global::b.h.Skins.First((global::b.H P_0) => P_0.Id == A).Name);
			}
		}
		TextBlock textBlock = BO;
		string text2;
		if (list.Count != 0)
		{
			string pets_PremiumHint = global::a.A.Pets_PremiumHint;
			object[] array = new object[1];
			string text;
			if (list.Count != 1)
			{
				string separator = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI();
				List<string> list2 = list;
				text = string.Join(separator, list2.Slice(0, list2.Count - 1)) + global::a.A.Pets_And + list[list.Count - 1];
			}
			else
			{
				text = list[0];
			}
			array[0] = text;
			text2 = global::a.A.A(pets_PremiumHint, array);
		}
		else
		{
			text2 = global::a.A.Pets_AllUnlocked;
		}
		textBlock.Text = text2;
	}

	private void OnPetSkinChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { Tag: string tag })
		{
			if (!global::C.e.A(tag))
			{
				aH();
			}
			this.m_A.a(tag);
		}
	}

	private void aH()
	{
		if (this.G.Visibility == Visibility.Visible)
		{
			base.Dispatcher.BeginInvoke((Func<bool?>)(() => this.G.IsChecked = true));
		}
		else
		{
			b(global::C.H.PremiumUrl, global::a.A.About_OpenFailed);
		}
	}

	private void OnIslandTopBarChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_m = this.d.IsChecked == true;
			this.m_A.l(this.m_m);
			this.e(this.M.IsChecked == true);
		}
	}

	private void OnIslandYieldChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.L(this.F.IsChecked == true);
		}
	}

	private void OnIslandInCaptureChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.m(((System.Windows.Controls.CheckBox)sender).IsChecked == true);
		}
	}

	private void OnPetRoamChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.e(this.J.IsChecked == true);
		}
	}

	private void OnPetMusicChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.F(this.j.IsChecked == true);
		}
	}

	private void OnClipboardChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.f(this.G.IsChecked == true);
		}
	}

	private void OnQuickPasteChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.G(this.g.IsChecked == true);
		}
	}

	private void OnLanReceiveChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.g(this.H.IsChecked == true);
		}
	}

	private void OnScreenshotChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.H(this.m.IsChecked == true);
		}
	}

	private void ah()
	{
		this.A.Value = this.m_A?.ScreenshotShortcut ?? global::A.z.Default;
		this.A.A();
		bT.Text = global::a.A.Desc_Hotkey;
		this.v.IsEnabled = (object)this.m_A == null || this.m_A.ScreenshotShortcut != global::A.z.Default;
	}

	private void aI()
	{
		this.A.Committed += delegate(global::A.z P_0)
		{
			this.m_A.A(P_0);
		};
		this.A.Rejected += delegate(bool P_0)
		{
			bT.Text = (P_0 ? global::a.A.Desc_Hotkey : global::a.A.Screenshot_NeedsModifier);
		};
		this.a.Committed += delegate(global::A.z P_0)
		{
			this.m_A.a(P_0);
		};
	}

	private void OnChangeShortcut(object sender, RoutedEventArgs e)
	{
		A(this.A);
	}

	private void OnChangeRecShortcut(object sender, RoutedEventArgs e)
	{
		A(this.a);
	}

	private static void A(ShortcutPicker P_0)
	{
		P_0.Focus();
		P_0.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, P_0));
	}

	private void OnResetShortcut(object sender, RoutedEventArgs e)
	{
		this.m_A.A(global::A.z.Default);
	}

	private void OnResetRecShortcut(object sender, RoutedEventArgs e)
	{
		this.m_A.a(global::A.z.RecordingDefault);
	}

	private void OnRecordingChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.h(this.N.IsChecked == true);
		}
	}

	private void OnRecAreaChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A.A((radioButton == this.q) ? RecordingArea.Region : RecordingArea.Screen);
		}
	}

	private void OnRecFpsChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A.A((radioButton == this.R) ? 24 : ((radioButton == this.S) ? 60 : 30));
		}
	}

	private void OnRecCursorChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.I(this.n.IsChecked == true);
		}
	}

	private void OnRecHighlightChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.i(this.O.IsChecked == true);
		}
	}

	private void OnRecSystemChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.a(this.o.IsChecked == true, null);
		}
	}

	private void OnRecMicChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j)
		{
			this.m_A.A(this.P.IsChecked == true, null);
		}
	}

	private void OnRecSystemSource(object sender, RoutedEventArgs e)
	{
		A(this.y, false, this.m_a?.RecordingSpeakerDevice, delegate(string P_0)
		{
			this.m_A.a(true, P_0);
		});
	}

	private void OnRecMicSource(object sender, RoutedEventArgs e)
	{
		A(this.Z, true, this.m_a?.RecordingMicrophoneDevice, delegate(string P_0)
		{
			this.m_A.A(true, P_0);
		});
	}

	private static void A(System.Windows.Controls.Button P_0, bool P_1, string? savedId, Action<string> P_3)
	{
		IReadOnlyList<global::a.g> readOnlyList = global::a.H.B(P_1);
		global::a.g g = global::a.H.A(readOnlyList, savedId);
		System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu
		{
			PlacementTarget = P_0,
			Placement = PlacementMode.Bottom,
			MinWidth = P_0.ActualWidth
		};
		foreach (global::a.g A in readOnlyList)
		{
			DockPanel dockPanel = new DockPanel
			{
				LastChildFill = true
			};
			if (A.IsDefault)
			{
				TextBlock textBlock = new TextBlock
				{
					Text = global::a.A.RecSetup_Default,
					FontSize = 12.0,
					Margin = new Thickness(16.0, 0.0, 0.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center
				};
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ci());
				DockPanel.SetDock(textBlock, Dock.Right);
				dockPanel.Children.Add(textBlock);
			}
			dockPanel.Children.Add(new TextBlock
			{
				Text = A.Name,
				VerticalAlignment = VerticalAlignment.Center
			});
			System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem
			{
				Header = dockPanel,
				IsChecked = (A == g)
			};
			menuItem.Click += delegate
			{
				P_3(A.Id);
			};
			contextMenu.Items.Add(menuItem);
		}
		contextMenu.IsOpen = readOnlyList.Count > 0;
	}

	private void C(global::A.m P_0)
	{
		this.o.IsChecked = P_0.RecordingSystemAudio;
		this.P.IsChecked = P_0.RecordingMicrophone;
		this.y.IsEnabled = P_0.RecordingSystemAudio;
		if ((object)this.m_a == null || this.m_a.RecordingSpeakerDevice != P_0.RecordingSpeakerDevice || this.m_a.RecordingMicrophoneDevice != P_0.RecordingMicrophoneDevice)
		{
			CB.Text = global::a.H.A(global::a.H.B(false), P_0.RecordingSpeakerDevice)?.Name ?? global::a.A.RecSetup_AllSound;
			global::a.g g = global::a.H.A(global::a.H.B(true), P_0.RecordingMicrophoneDevice);
			Cc.Text = g?.Name ?? global::a.A.RecSetup_NoMicShort;
			this.m_M = (object)g != null;
		}
		this.P.IsEnabled = this.m_M;
		this.Z.IsEnabled = this.m_M && P_0.RecordingMicrophone;
		AutomationProperties.SetName(this.y, global::a.A.A(global::a.A.RecSetup_SystemSource, CB.Text));
		AutomationProperties.SetName(this.Z, global::a.A.A(global::a.A.RecSetup_MicSource, Cc.Text));
		this.m_a = P_0;
	}

	private void OnRecChooseFolder(object sender, RoutedEventArgs e)
	{
		this.m_A.E();
	}

	private void OnRecOpenFolder(object sender, RoutedEventArgs e)
	{
		this.m_A.e();
	}

	private void OnCodexTrust(object sender, RoutedEventArgs e)
	{
		this.m_A.D();
	}

	private void OnStartRecording(object sender, RoutedEventArgs e)
	{
		this.m_A.F();
	}

	private void OnTakeScreenshot(object sender, RoutedEventArgs e)
	{
		this.m_A.d();
	}

	private void OnAddFolder(object sender, RoutedEventArgs e)
	{
		ai();
	}

	private void OnNewFolderTextChanged(object sender, TextChangedEventArgs e)
	{
		this.aA.IsEnabled = !string.IsNullOrWhiteSpace(this.C.Text);
		Cf.Visibility = E(this.C.Text.Length == 0);
	}

	private void OnNewFolderKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			e.Handled = true;
			ai();
		}
	}

	private void ai()
	{
		string text = this.C.Text.Trim();
		if (text.Length != 0)
		{
			int num = this.m_A?.Folders.Count ?? 0;
			this.m_A.c(text);
			if ((this.m_A?.Folders.Count ?? 0) > num)
			{
				this.C.Clear();
			}
			this.C.Focus();
		}
	}

	private void OnFolderNameKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			e.Handled = true;
			this.A((System.Windows.Controls.TextBox)sender);
		}
		else
		{
			if (e.Key != Key.Escape || !(sender is System.Windows.Controls.TextBox { Tag: var tag } textBox))
			{
				return;
			}
			string A = tag as string;
			if (A != null)
			{
				e.Handled = true;
				textBox.Text = this.m_A?.Folders.FirstOrDefault((global::C.X P_0) => P_0.Id == A)?.Name ?? textBox.Text;
				Keyboard.ClearFocus();
			}
		}
	}

	private void OnFolderNameLostFocus(object sender, RoutedEventArgs e)
	{
		A((System.Windows.Controls.TextBox)sender);
	}

	private void A(System.Windows.Controls.TextBox P_0)
	{
		object tag = P_0.Tag;
		string A = tag as string;
		if (A == null)
		{
			return;
		}
		global::C.X x = this.m_A?.Folders.FirstOrDefault((global::C.X x2) => x2.Id == A);
		if ((object)x != null)
		{
			string text = P_0.Text.Trim();
			if (text != x.Name)
			{
				this.m_A.a(A, text);
			}
			P_0.Text = this.m_A?.Folders.FirstOrDefault((global::C.X x2) => x2.Id == A)?.Name ?? P_0.Text;
		}
	}

	private void OnDeleteFolder(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }))
		{
			return;
		}
		string A = tag as string;
		if (A == null)
		{
			return;
		}
		global::C.X x = this.m_A?.Folders.FirstOrDefault((global::C.X P_0) => P_0.Id == A);
		if ((object)x != null)
		{
			string text = global::a.A.A(global::a.A.Folders_DeleteConfirm, x.Name);
			if (ConfirmDialog.A(this, global::a.A.Folders_Delete, text, global::a.A.Folders_Delete))
			{
				this.m_A.D(A);
			}
		}
	}

	private void OnThemeChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A.A((radioButton == this.i) ? ThemePreference.Dark : ((radioButton == this.I) ? ThemePreference.Light : ThemePreference.System));
		}
	}

	private void OnIslandThemeChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A.J(radioButton == this.L);
		}
	}

	private void OnIslandSizeChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (base.IsInitialized)
		{
			int num = (int)Math.Round(e.NewValue);
			A(num);
			if (!this.m_j)
			{
				this.m_A.a(num);
			}
		}
	}

	private void OnIslandSizeReset(object sender, RoutedEventArgs e)
	{
		this.A.Value = 85.0;
	}

	private void A(int P_0)
	{
		this.aS.Text = P_0.ToString(CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx();
		this.k.Visibility = ((P_0 == 85) ? Visibility.Collapsed : Visibility.Visible);
		@as.Visibility = ((P_0 != 85) ? Visibility.Collapsed : Visibility.Visible);
		ScaleTransform scaleTransform = this.A;
		double scaleX = (this.A.ScaleY = (double)P_0 / 100.0);
		scaleTransform.ScaleX = scaleX;
	}

	private void OnIslandShapeChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A.K(radioButton == this.M);
			this.e(radioButton == this.M);
		}
	}

	private void e(bool P_0)
	{
		this.m.IsEnabled = !P_0;
		this.m.Opacity = (P_0 ? 0.45 : 1.0);
		at.Text = (P_0 ? global::a.A.Settings_IslandSize_Notch : global::a.A.Settings_IslandSize_Text);
		this.d.IsEnabled = P_0;
		this.c.Opacity = (P_0 ? 1.0 : 0.45);
		this.ar.Text = (P_0 ? global::a.A.Desc_IslandTopBar : global::a.A.Desc_IslandTopBar_Pill);
		bool flag = IslandWindow.a(P_0, this.m_m);
		this.F.IsEnabled = !flag;
		this.e.Opacity = (flag ? 0.45 : 1.0);
		Ba.Text = (flag ? global::a.A.Desc_IslandYield_TopBar : global::a.A.Desc_IslandYield);
	}

	private void OnLanguageChanged(object sender, RoutedEventArgs e)
	{
		if (!this.m_j && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A.A((radioButton == this.K) ? LanguagePreference.Vietnamese : ((radioButton == this.j) ? LanguagePreference.English : LanguagePreference.System));
		}
	}

	private void OnExit(object sender, RoutedEventArgs e)
	{
		this.m_A.h();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_N)
		{
			this.m_N = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CU(), UriKind.Relative);
			System.Windows.Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	internal Delegate A(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void A(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 1:
			this.A = (Grid)P_1;
			break;
		case 2:
			this.A = (ColumnDefinition)P_1;
			break;
		case 3:
			this.A = (System.Windows.Controls.Button)P_1;
			this.A.Click += OnMinimize;
			break;
		case 4:
			this.a = (System.Windows.Controls.Button)P_1;
			this.a.Click += OnMaximize;
			break;
		case 5:
			this.B = (System.Windows.Controls.Button)P_1;
			this.B.Click += OnCloseWindow;
			break;
		case 6:
			this.A = (System.Windows.Controls.Image)P_1;
			break;
		case 7:
			this.A = (DockPanel)P_1;
			break;
		case 8:
			this.a = (StackPanel)P_1;
			break;
		case 9:
			this.b = (System.Windows.Controls.Button)P_1;
			this.b.Click += OnExit;
			break;
		case 10:
			this.B = (TextBlock)P_1;
			break;
		case 11:
			this.a = (DockPanel)P_1;
			break;
		case 12:
			this.a = (System.Windows.Controls.Image)P_1;
			break;
		case 13:
			this.B = (StackPanel)P_1;
			break;
		case 14:
			this.b = (TextBlock)P_1;
			break;
		case 15:
			this.b = (StackPanel)P_1;
			break;
		case 16:
			this.A = (Ellipse)P_1;
			break;
		case 17:
			this.C = (TextBlock)P_1;
			break;
		case 18:
			this.A = (ContentControl)P_1;
			break;
		case 19:
			this.A = (TranslateTransform)P_1;
			break;
		case 20:
			this.C = (StackPanel)P_1;
			break;
		case 21:
			this.A = (System.Windows.Controls.RadioButton)P_1;
			this.A.Checked += OnNavChecked;
			break;
		case 22:
			this.c = (TextBlock)P_1;
			break;
		case 23:
			this.a = (System.Windows.Controls.RadioButton)P_1;
			this.a.Checked += OnNavChecked;
			break;
		case 24:
			this.B = (System.Windows.Controls.RadioButton)P_1;
			this.B.Checked += OnNavChecked;
			break;
		case 25:
			this.b = (System.Windows.Controls.RadioButton)P_1;
			this.b.Checked += OnNavChecked;
			break;
		case 26:
			this.C = (System.Windows.Controls.RadioButton)P_1;
			this.C.Checked += OnNavChecked;
			break;
		case 27:
			this.c = (System.Windows.Controls.RadioButton)P_1;
			this.c.Checked += OnNavChecked;
			break;
		case 28:
			this.D = (System.Windows.Controls.RadioButton)P_1;
			this.D.Checked += OnNavChecked;
			break;
		case 29:
			this.d = (System.Windows.Controls.RadioButton)P_1;
			this.d.Checked += OnNavChecked;
			break;
		case 30:
			this.E = (System.Windows.Controls.RadioButton)P_1;
			this.E.Checked += OnNavChecked;
			break;
		case 31:
			this.e = (System.Windows.Controls.RadioButton)P_1;
			this.e.Checked += OnNavChecked;
			break;
		case 32:
			this.F = (System.Windows.Controls.RadioButton)P_1;
			this.F.Checked += OnNavChecked;
			break;
		case 33:
			this.f = (System.Windows.Controls.RadioButton)P_1;
			this.f.Checked += OnNavChecked;
			break;
		case 34:
			this.G = (System.Windows.Controls.RadioButton)P_1;
			this.G.Checked += OnNavChecked;
			break;
		case 35:
			this.g = (System.Windows.Controls.RadioButton)P_1;
			this.g.Checked += OnNavChecked;
			break;
		case 36:
			this.H = (System.Windows.Controls.RadioButton)P_1;
			this.H.Checked += OnNavChecked;
			break;
		case 37:
			this.A = (ScrollViewer)P_1;
			break;
		case 38:
			this.a = (Border)P_1;
			break;
		case 39:
			this.D = (TextBlock)P_1;
			break;
		case 40:
			this.c = (StackPanel)P_1;
			break;
		case 41:
			this.d = (TextBlock)P_1;
			break;
		case 42:
			this.D = (StackPanel)P_1;
			break;
		case 43:
			this.E = (TextBlock)P_1;
			break;
		case 44:
			this.e = (TextBlock)P_1;
			break;
		case 45:
			this.C = (System.Windows.Controls.Button)P_1;
			this.C.Click += OnShowQr;
			break;
		case 46:
			this.d = (StackPanel)P_1;
			break;
		case 47:
			this.F = (TextBlock)P_1;
			break;
		case 48:
			this.f = (TextBlock)P_1;
			break;
		case 49:
			this.B = (System.Windows.Controls.Image)P_1;
			break;
		case 50:
			this.G = (TextBlock)P_1;
			break;
		case 51:
			this.c = (System.Windows.Controls.Button)P_1;
			this.c.Click += OnCancelPairing;
			break;
		case 52:
			this.E = (StackPanel)P_1;
			break;
		case 53:
			this.g = (TextBlock)P_1;
			break;
		case 54:
			this.H = (TextBlock)P_1;
			break;
		case 55:
			this.D = (System.Windows.Controls.Button)P_1;
			this.D.Click += OnRepair;
			break;
		case 56:
			this.d = (System.Windows.Controls.Button)P_1;
			this.d.Click += OnUnpair;
			break;
		case 57:
			this.e = (StackPanel)P_1;
			break;
		case 58:
			this.h = (TextBlock)P_1;
			break;
		case 59:
			this.I = (TextBlock)P_1;
			break;
		case 60:
			this.i = (TextBlock)P_1;
			break;
		case 61:
			this.J = (TextBlock)P_1;
			break;
		case 62:
			this.a = (ContentControl)P_1;
			break;
		case 63:
			this.B = (ContentControl)P_1;
			break;
		case 64:
			this.b = (ContentControl)P_1;
			break;
		case 65:
			this.j = (TextBlock)P_1;
			break;
		case 66:
			this.K = (TextBlock)P_1;
			break;
		case 67:
			this.B = (Border)P_1;
			break;
		case 68:
			this.B = (DockPanel)P_1;
			break;
		case 69:
			this.E = (System.Windows.Controls.Button)P_1;
			this.E.Click += OnMeAction;
			break;
		case 70:
			this.k = (TextBlock)P_1;
			break;
		case 71:
			this.L = (TextBlock)P_1;
			break;
		case 72:
			this.b = (Border)P_1;
			break;
		case 73:
			this.l = (TextBlock)P_1;
			break;
		case 74:
			this.b = (DockPanel)P_1;
			break;
		case 75:
			this.e = (System.Windows.Controls.Button)P_1;
			this.e.Click += OnMeAction;
			break;
		case 76:
			this.M = (TextBlock)P_1;
			break;
		case 77:
			this.m = (TextBlock)P_1;
			break;
		case 78:
			this.C = (Border)P_1;
			break;
		case 79:
			this.c = (Border)P_1;
			break;
		case 80:
			this.N = (TextBlock)P_1;
			break;
		case 81:
			this.b = (System.Windows.Controls.Image)P_1;
			break;
		case 82:
			this.D = (Border)P_1;
			break;
		case 83:
			this.n = (TextBlock)P_1;
			break;
		case 84:
			this.d = (Border)P_1;
			break;
		case 85:
			this.O = (TextBlock)P_1;
			break;
		case 86:
			this.F = (StackPanel)P_1;
			break;
		case 87:
			this.o = (TextBlock)P_1;
			break;
		case 88:
			this.P = (TextBlock)P_1;
			break;
		case 89:
			this.p = (TextBlock)P_1;
			break;
		case 90:
			this.f = (StackPanel)P_1;
			break;
		case 91:
			this.Q = (TextBlock)P_1;
			break;
		case 92:
			this.F = (System.Windows.Controls.Button)P_1;
			this.F.Click += OnMeNewCode;
			break;
		case 93:
			this.q = (TextBlock)P_1;
			break;
		case 94:
			this.R = (TextBlock)P_1;
			break;
		case 95:
			this.f = (System.Windows.Controls.Button)P_1;
			this.f.Click += OnMeQrButton;
			break;
		case 96:
			this.E = (Border)P_1;
			break;
		case 97:
			this.A = (System.Windows.Controls.CheckBox)P_1;
			this.A.Checked += OnRemoteToggle;
			this.A.Unchecked += OnRemoteToggle;
			break;
		case 98:
			this.G = (System.Windows.Controls.Button)P_1;
			this.G.Click += OnRemoteManage;
			break;
		case 99:
			this.r = (TextBlock)P_1;
			break;
		case 100:
			this.S = (TextBlock)P_1;
			break;
		case 101:
			this.e = (Border)P_1;
			break;
		case 102:
			this.s = (TextBlock)P_1;
			break;
		case 103:
			this.G = (StackPanel)P_1;
			break;
		case 104:
			this.T = (TextBlock)P_1;
			break;
		case 105:
			this.t = (TextBlock)P_1;
			break;
		case 106:
			this.F = (Border)P_1;
			break;
		case 107:
			this.A = (System.Windows.Shapes.Path)P_1;
			break;
		case 108:
			this.U = (TextBlock)P_1;
			break;
		case 109:
			this.g = (StackPanel)P_1;
			break;
		case 110:
			this.g = (System.Windows.Controls.Button)P_1;
			this.g.Click += OnRemoteAgain;
			break;
		case 111:
			this.H = (System.Windows.Controls.Button)P_1;
			this.H.Click += OnRemoteSeeLog;
			break;
		case 112:
			this.u = (TextBlock)P_1;
			break;
		case 113:
			this.A = (ItemsControl)P_1;
			break;
		case 114:
			this.H = (StackPanel)P_1;
			break;
		case 115:
			this.V = (TextBlock)P_1;
			break;
		case 116:
			this.v = (TextBlock)P_1;
			break;
		case 117:
			this.A = (ShadowBorder)P_1;
			break;
		case 118:
			this.A = (UniformGrid)P_1;
			break;
		case 119:
			this.h = (System.Windows.Controls.RadioButton)P_1;
			this.h.Checked += OnThemeChanged;
			break;
		case 120:
			this.I = (System.Windows.Controls.RadioButton)P_1;
			this.I.Checked += OnThemeChanged;
			break;
		case 121:
			this.i = (System.Windows.Controls.RadioButton)P_1;
			this.i.Checked += OnThemeChanged;
			break;
		case 122:
			this.W = (TextBlock)P_1;
			break;
		case 123:
			this.a = (ShadowBorder)P_1;
			break;
		case 124:
			this.a = (UniformGrid)P_1;
			break;
		case 125:
			this.J = (System.Windows.Controls.RadioButton)P_1;
			this.J.Checked += OnLanguageChanged;
			break;
		case 126:
			this.j = (System.Windows.Controls.RadioButton)P_1;
			this.j.Checked += OnLanguageChanged;
			break;
		case 127:
			this.K = (System.Windows.Controls.RadioButton)P_1;
			this.K.Checked += OnLanguageChanged;
			break;
		case 128:
			this.w = (TextBlock)P_1;
			break;
		case 129:
			this.X = (TextBlock)P_1;
			break;
		case 130:
			this.x = (TextBlock)P_1;
			break;
		case 131:
			this.a = (ItemsControl)P_1;
			break;
		case 132:
			this.Y = (TextBlock)P_1;
			break;
		case 133:
			this.a = (System.Windows.Controls.CheckBox)P_1;
			this.a.Checked += OnAutostartChanged;
			this.a.Unchecked += OnAutostartChanged;
			break;
		case 134:
			this.y = (TextBlock)P_1;
			break;
		case 135:
			this.Z = (TextBlock)P_1;
			break;
		case 136:
			this.B = (System.Windows.Controls.CheckBox)P_1;
			this.B.Checked += OnNotificationsChanged;
			this.B.Unchecked += OnNotificationsChanged;
			break;
		case 137:
			this.z = (TextBlock)P_1;
			break;
		case 138:
			this.aA = (TextBlock)P_1;
			break;
		case 139:
			this.aa = (TextBlock)P_1;
			break;
		case 140:
			this.b = (System.Windows.Controls.CheckBox)P_1;
			this.b.Checked += OnCrashReportingChanged;
			this.b.Unchecked += OnCrashReportingChanged;
			break;
		case 141:
			this.aB = (TextBlock)P_1;
			break;
		case 142:
			this.ab = (TextBlock)P_1;
			break;
		case 143:
			this.C = (System.Windows.Controls.CheckBox)P_1;
			this.C.Checked += OnUsageTrackingChanged;
			this.C.Unchecked += OnUsageTrackingChanged;
			break;
		case 144:
			this.aC = (TextBlock)P_1;
			break;
		case 145:
			this.ac = (TextBlock)P_1;
			break;
		case 146:
			this.h = (StackPanel)P_1;
			break;
		case 147:
			this.h = (System.Windows.Controls.Button)P_1;
			this.h.Click += OnRemoteBack;
			break;
		case 148:
			this.aD = (TextBlock)P_1;
			break;
		case 149:
			this.c = (System.Windows.Controls.CheckBox)P_1;
			this.c.Checked += OnRemoteToggle;
			this.c.Unchecked += OnRemoteToggle;
			break;
		case 150:
			this.ad = (TextBlock)P_1;
			break;
		case 151:
			this.aE = (TextBlock)P_1;
			break;
		case 152:
			this.I = (StackPanel)P_1;
			break;
		case 153:
			this.ae = (TextBlock)P_1;
			break;
		case 154:
			this.aF = (TextBlock)P_1;
			break;
		case 155:
			this.i = (StackPanel)P_1;
			break;
		case 156:
			this.J = (StackPanel)P_1;
			break;
		case 157:
			this.af = (TextBlock)P_1;
			break;
		case 158:
			this.aG = (TextBlock)P_1;
			break;
		case 159:
			this.I = (System.Windows.Controls.Button)P_1;
			this.I.Click += OnRemoteAddFolder;
			break;
		case 160:
			this.C = (DockPanel)P_1;
			break;
		case 161:
			this.i = (System.Windows.Controls.Button)P_1;
			this.i.Click += OnRemoteAddFolder;
			break;
		case 162:
			this.ag = (TextBlock)P_1;
			break;
		case 163:
			this.aH = (TextBlock)P_1;
			break;
		case 164:
			this.D = (System.Windows.Controls.CheckBox)P_1;
			this.D.Checked += OnRemoteAwake;
			this.D.Unchecked += OnRemoteAwake;
			break;
		case 165:
			this.ah = (TextBlock)P_1;
			break;
		case 166:
			this.aI = (TextBlock)P_1;
			break;
		case 167:
			this.ai = (TextBlock)P_1;
			break;
		case 168:
			this.f = (Border)P_1;
			break;
		case 169:
			this.a = (System.Windows.Shapes.Path)P_1;
			break;
		case 170:
			this.aJ = (TextBlock)P_1;
			break;
		case 171:
			this.J = (System.Windows.Controls.Button)P_1;
			this.J.Click += OnRemoteChangePin;
			break;
		case 172:
			this.aj = (TextBlock)P_1;
			break;
		case 173:
			this.aK = (TextBlock)P_1;
			break;
		case 174:
			this.ak = (TextBlock)P_1;
			break;
		case 175:
			this.j = (System.Windows.Controls.Button)P_1;
			this.j.Click += OnRemoteSignOutAll;
			break;
		case 176:
			this.aL = (TextBlock)P_1;
			break;
		case 177:
			this.j = (StackPanel)P_1;
			break;
		case 178:
			this.K = (StackPanel)P_1;
			break;
		case 179:
			this.al = (TextBlock)P_1;
			break;
		case 180:
			this.aM = (TextBlock)P_1;
			break;
		case 181:
			this.K = (System.Windows.Controls.Button)P_1;
			this.K.Click += OnRemoteLogToggle;
			break;
		case 182:
			this.B = (System.Windows.Shapes.Path)P_1;
			break;
		case 183:
			this.A = (RotateTransform)P_1;
			break;
		case 184:
			this.am = (TextBlock)P_1;
			break;
		case 185:
			this.aN = (TextBlock)P_1;
			break;
		case 186:
			this.k = (StackPanel)P_1;
			break;
		case 187:
			this.an = (TextBlock)P_1;
			break;
		case 188:
			this.aO = (TextBlock)P_1;
			break;
		case 189:
			this.ao = (TextBlock)P_1;
			break;
		case 190:
			this.L = (StackPanel)P_1;
			break;
		case 191:
			this.l = (StackPanel)P_1;
			break;
		case 192:
			this.aP = (TextBlock)P_1;
			break;
		case 193:
			this.ap = (TextBlock)P_1;
			break;
		case 194:
			this.A = (ScaleTransform)P_1;
			break;
		case 195:
			this.M = (StackPanel)P_1;
			break;
		case 196:
			this.B = (ShadowBorder)P_1;
			break;
		case 197:
			this.B = (UniformGrid)P_1;
			break;
		case 198:
			this.k = (System.Windows.Controls.RadioButton)P_1;
			this.k.Checked += OnIslandThemeChanged;
			break;
		case 199:
			this.L = (System.Windows.Controls.RadioButton)P_1;
			this.L.Checked += OnIslandThemeChanged;
			break;
		case 200:
			this.aQ = (TextBlock)P_1;
			break;
		case 201:
			this.b = (ShadowBorder)P_1;
			break;
		case 202:
			this.b = (UniformGrid)P_1;
			break;
		case 203:
			this.l = (System.Windows.Controls.RadioButton)P_1;
			this.l.Checked += OnIslandShapeChanged;
			break;
		case 204:
			this.M = (System.Windows.Controls.RadioButton)P_1;
			this.M.Checked += OnIslandShapeChanged;
			break;
		case 205:
			this.aq = (TextBlock)P_1;
			break;
		case 206:
			this.c = (DockPanel)P_1;
			break;
		case 207:
			this.d = (System.Windows.Controls.CheckBox)P_1;
			this.d.Checked += OnIslandTopBarChanged;
			this.d.Unchecked += OnIslandTopBarChanged;
			break;
		case 208:
			this.aR = (TextBlock)P_1;
			break;
		case 209:
			this.ar = (TextBlock)P_1;
			break;
		case 210:
			this.m = (StackPanel)P_1;
			break;
		case 211:
			this.A = (Slider)P_1;
			this.A.ValueChanged += OnIslandSizeChanged;
			break;
		case 212:
			this.aS = (TextBlock)P_1;
			break;
		case 213:
			this.k = (System.Windows.Controls.Button)P_1;
			this.k.Click += OnIslandSizeReset;
			break;
		case 214:
			@as = (TextBlock)P_1;
			break;
		case 215:
			aT = (TextBlock)P_1;
			break;
		case 216:
			at = (TextBlock)P_1;
			break;
		case 217:
			this.E = (System.Windows.Controls.CheckBox)P_1;
			this.E.Checked += OnIslandInCaptureChanged;
			this.E.Unchecked += OnIslandInCaptureChanged;
			break;
		case 218:
			aU = (TextBlock)P_1;
			break;
		case 219:
			au = (TextBlock)P_1;
			break;
		case 220:
			this.C = (ContentControl)P_1;
			break;
		case 221:
			this.e = (System.Windows.Controls.CheckBox)P_1;
			this.e.Checked += OnBatteryToggle;
			this.e.Unchecked += OnBatteryToggle;
			break;
		case 222:
			aV = (TextBlock)P_1;
			break;
		case 223:
			av = (TextBlock)P_1;
			break;
		case 224:
			this.G = (Border)P_1;
			break;
		case 225:
			this.L = (System.Windows.Controls.Button)P_1;
			this.L.Click += OnBatteryUseNotch;
			break;
		case 226:
			aW = (TextBlock)P_1;
			break;
		case 227:
			this.N = (StackPanel)P_1;
			break;
		case 228:
			this.D = (DockPanel)P_1;
			break;
		case 229:
			this.l = (System.Windows.Controls.Button)P_1;
			this.l.Click += OnScreenFieldClick;
			break;
		case 230:
			this.g = (Border)P_1;
			break;
		case 231:
			aw = (TextBlock)P_1;
			break;
		case 232:
			aX = (TextBlock)P_1;
			break;
		case 233:
			ax = (TextBlock)P_1;
			break;
		case 234:
			aY = (TextBlock)P_1;
			break;
		case 235:
			this.d = (DockPanel)P_1;
			break;
		case 236:
			this.A = (Canvas)P_1;
			break;
		case 237:
			this.H = (Border)P_1;
			break;
		case 238:
			this.M = (System.Windows.Controls.Button)P_1;
			this.M.Click += OnScreenIdentify;
			break;
		case 239:
			ay = (TextBlock)P_1;
			break;
		case 240:
			aZ = (TextBlock)P_1;
			break;
		case 241:
			this.E = (DockPanel)P_1;
			break;
		case 242:
			this.A = (Viewbox)P_1;
			break;
		case 243:
			this.a = (Viewbox)P_1;
			break;
		case 244:
			az = (TextBlock)P_1;
			break;
		case 245:
			this.e = (DockPanel)P_1;
			break;
		case 246:
			this.F = (System.Windows.Controls.CheckBox)P_1;
			this.F.Checked += OnIslandYieldChanged;
			this.F.Unchecked += OnIslandYieldChanged;
			break;
		case 247:
			BA = (TextBlock)P_1;
			break;
		case 248:
			Ba = (TextBlock)P_1;
			break;
		case 249:
			this.f = (System.Windows.Controls.CheckBox)P_1;
			this.f.Checked += OnMusicChanged;
			this.f.Unchecked += OnMusicChanged;
			break;
		case 250:
			BB = (TextBlock)P_1;
			break;
		case 251:
			Bb = (TextBlock)P_1;
			break;
		case 252:
			this.G = (System.Windows.Controls.CheckBox)P_1;
			this.G.Checked += OnClipboardChanged;
			this.G.Unchecked += OnClipboardChanged;
			break;
		case 253:
			BC = (TextBlock)P_1;
			break;
		case 254:
			Bc = (TextBlock)P_1;
			break;
		case 255:
			this.g = (System.Windows.Controls.CheckBox)P_1;
			this.g.Checked += OnQuickPasteChanged;
			this.g.Unchecked += OnQuickPasteChanged;
			break;
		case 256:
			BD = (TextBlock)P_1;
			break;
		case 257:
			Bd = (TextBlock)P_1;
			break;
		case 258:
			this.H = (System.Windows.Controls.CheckBox)P_1;
			this.H.Checked += OnLanReceiveChanged;
			this.H.Unchecked += OnLanReceiveChanged;
			break;
		case 259:
			BE = (TextBlock)P_1;
			break;
		case 260:
			Be = (TextBlock)P_1;
			break;
		case 261:
			this.c = (ContentControl)P_1;
			break;
		case 262:
			BF = (TextBlock)P_1;
			break;
		case 263:
			Bf = (TextBlock)P_1;
			break;
		case 264:
			this.h = (Border)P_1;
			break;
		case 265:
			this.m = (System.Windows.Controls.Button)P_1;
			this.m.Click += OnIslandSkinGetPremium;
			break;
		case 266:
			BG = (TextBlock)P_1;
			break;
		case 267:
			this.n = (StackPanel)P_1;
			break;
		case 268:
			this.D = (ContentControl)P_1;
			break;
		case 269:
			Bg = (TextBlock)P_1;
			break;
		case 270:
			BH = (TextBlock)P_1;
			break;
		case 271:
			this.I = (Border)P_1;
			break;
		case 272:
			this.O = (StackPanel)P_1;
			break;
		case 273:
			this.m = (System.Windows.Controls.RadioButton)P_1;
			this.m.Checked += OnThemeColorsChecked;
			break;
		case 274:
			this.N = (System.Windows.Controls.RadioButton)P_1;
			this.N.Checked += OnThemeColorsChecked;
			break;
		case 275:
			Bh = (TextBlock)P_1;
			break;
		case 276:
			BI = (TextBlock)P_1;
			break;
		case 277:
			Bi = (TextBlock)P_1;
			break;
		case 278:
			BJ = (TextBlock)P_1;
			break;
		case 279:
			Bj = (TextBlock)P_1;
			break;
		case 280:
			this.C = (UniformGrid)P_1;
			break;
		case 281:
			this.F = (DockPanel)P_1;
			break;
		case 282:
			this.h = (System.Windows.Controls.CheckBox)P_1;
			this.h.Checked += OnTopBarLyricsChanged;
			this.h.Unchecked += OnTopBarLyricsChanged;
			break;
		case 283:
			BK = (TextBlock)P_1;
			break;
		case 284:
			Bk = (TextBlock)P_1;
			break;
		case 285:
			this.I = (System.Windows.Controls.CheckBox)P_1;
			this.I.Checked += OnIncenseChanged;
			this.I.Unchecked += OnIncenseChanged;
			break;
		case 286:
			BL = (TextBlock)P_1;
			break;
		case 287:
			Bl = (TextBlock)P_1;
			break;
		case 288:
			BM = (TextBlock)P_1;
			break;
		case 289:
			this.A = (Run)P_1;
			break;
		case 290:
			((Hyperlink)P_1).Click += OnFriendsToAccount;
			break;
		case 291:
			this.a = (Run)P_1;
			break;
		case 292:
			Bm = (TextBlock)P_1;
			break;
		case 293:
			this.o = (StackPanel)P_1;
			break;
		case 294:
			BN = (TextBlock)P_1;
			break;
		case 295:
			Bn = (TextBlock)P_1;
			break;
		case 296:
			BO = (TextBlock)P_1;
			break;
		case 297:
			Bo = (TextBlock)P_1;
			break;
		case 298:
			this.A = (WrapPanel)P_1;
			break;
		case 299:
			this.i = (System.Windows.Controls.CheckBox)P_1;
			this.i.Checked += OnPetChanged;
			this.i.Unchecked += OnPetChanged;
			break;
		case 300:
			BP = (TextBlock)P_1;
			break;
		case 301:
			Bp = (TextBlock)P_1;
			break;
		case 302:
			this.J = (System.Windows.Controls.CheckBox)P_1;
			this.J.Checked += OnPetRoamChanged;
			this.J.Unchecked += OnPetRoamChanged;
			break;
		case 303:
			BQ = (TextBlock)P_1;
			break;
		case 304:
			Bq = (TextBlock)P_1;
			break;
		case 305:
			this.j = (System.Windows.Controls.CheckBox)P_1;
			this.j.Checked += OnPetMusicChanged;
			this.j.Unchecked += OnPetMusicChanged;
			break;
		case 306:
			BR = (TextBlock)P_1;
			break;
		case 307:
			Br = (TextBlock)P_1;
			break;
		case 308:
			this.P = (StackPanel)P_1;
			break;
		case 309:
			BS = (TextBlock)P_1;
			break;
		case 310:
			Bs = (TextBlock)P_1;
			break;
		case 311:
			this.d = (ContentControl)P_1;
			break;
		case 312:
			this.C = (System.Windows.Controls.Image)P_1;
			break;
		case 313:
			BT = (TextBlock)P_1;
			break;
		case 314:
			Bt = (TextBlock)P_1;
			break;
		case 315:
			this.N = (System.Windows.Controls.Button)P_1;
			this.N.Click += OnWaterSetup;
			break;
		case 316:
			BU = (TextBlock)P_1;
			break;
		case 317:
			this.p = (StackPanel)P_1;
			break;
		case 318:
			this.K = (System.Windows.Controls.CheckBox)P_1;
			this.K.Checked += OnWaterEnabledChanged;
			this.K.Unchecked += OnWaterEnabledChanged;
			break;
		case 319:
			Bu = (TextBlock)P_1;
			break;
		case 320:
			BV = (TextBlock)P_1;
			break;
		case 321:
			this.k = (System.Windows.Controls.CheckBox)P_1;
			this.k.Checked += OnWaterRemindersChanged;
			this.k.Unchecked += OnWaterRemindersChanged;
			break;
		case 322:
			Bv = (TextBlock)P_1;
			break;
		case 323:
			BW = (TextBlock)P_1;
			break;
		case 324:
			this.L = (System.Windows.Controls.CheckBox)P_1;
			this.L.Checked += OnWaterShareChanged;
			this.L.Unchecked += OnWaterShareChanged;
			break;
		case 325:
			this.n = (System.Windows.Controls.Button)P_1;
			this.n.Click += OnWaterShareSignIn;
			break;
		case 326:
			Bw = (TextBlock)P_1;
			break;
		case 327:
			BX = (TextBlock)P_1;
			break;
		case 328:
			this.Q = (StackPanel)P_1;
			break;
		case 329:
			Bx = (TextBlock)P_1;
			break;
		case 330:
			this.A = (System.Windows.Controls.TextBox)P_1;
			this.A.LostKeyboardFocus += OnWaterGoalCommit;
			this.A.KeyDown += OnWaterFieldKey;
			break;
		case 331:
			this.a = (System.Windows.Controls.TextBox)P_1;
			this.a.TextChanged += OnWaterWeightChanged;
			this.a.LostKeyboardFocus += OnWaterWeightCommit;
			this.a.KeyDown += OnWaterFieldKey;
			break;
		case 332:
			this.O = (System.Windows.Controls.Button)P_1;
			this.O.Click += OnWaterUseSuggestion;
			break;
		case 333:
			BY = (TextBlock)P_1;
			break;
		case 334:
			By = (TextBlock)P_1;
			break;
		case 335:
			this.B = (System.Windows.Controls.TextBox)P_1;
			this.B.LostKeyboardFocus += OnWaterCupCommit;
			this.B.KeyDown += OnWaterFieldKey;
			break;
		case 336:
			this.C = (ShadowBorder)P_1;
			break;
		case 337:
			this.c = (UniformGrid)P_1;
			break;
		case 338:
			this.n = (System.Windows.Controls.RadioButton)P_1;
			this.n.Checked += OnWaterCupChanged;
			break;
		case 339:
			this.O = (System.Windows.Controls.RadioButton)P_1;
			this.O.Checked += OnWaterCupChanged;
			break;
		case 340:
			this.o = (System.Windows.Controls.RadioButton)P_1;
			this.o.Checked += OnWaterCupChanged;
			break;
		case 341:
			this.P = (System.Windows.Controls.RadioButton)P_1;
			this.P.Checked += OnWaterCupChanged;
			break;
		case 342:
			this.p = (System.Windows.Controls.RadioButton)P_1;
			this.p.Checked += OnWaterCupChanged;
			break;
		case 343:
			BZ = (TextBlock)P_1;
			break;
		case 344:
			Bz = (TextBlock)P_1;
			break;
		case 345:
			this.o = (System.Windows.Controls.Button)P_1;
			this.o.Click += OnWaterDayStartClick;
			break;
		case 346:
			bA = (TextBlock)P_1;
			break;
		case 347:
			ba = (TextBlock)P_1;
			break;
		case 348:
			bB = (TextBlock)P_1;
			break;
		case 349:
			this.a = (Grid)P_1;
			break;
		case 350:
			this.P = (System.Windows.Controls.Button)P_1;
			this.P.Click += OnWaterNewGarden;
			break;
		case 351:
			bb = (TextBlock)P_1;
			break;
		case 352:
			bC = (TextBlock)P_1;
			break;
		case 353:
			this.p = (System.Windows.Controls.Button)P_1;
			this.p.Click += OnWaterGround;
			break;
		case 354:
			this.q = (StackPanel)P_1;
			break;
		case 355:
			bc = (TextBlock)P_1;
			break;
		case 356:
			bD = (TextBlock)P_1;
			break;
		case 357:
			this.E = (ContentControl)P_1;
			break;
		case 358:
			this.Q = (System.Windows.Controls.Button)P_1;
			this.Q.Click += OnFriendsToAccount;
			break;
		case 359:
			bd = (TextBlock)P_1;
			break;
		case 360:
			bE = (TextBlock)P_1;
			break;
		case 361:
			this.R = (StackPanel)P_1;
			break;
		case 362:
			this.i = (Border)P_1;
			break;
		case 363:
			this.q = (System.Windows.Controls.Button)P_1;
			this.q.Click += OnFriendsRetry;
			break;
		case 364:
			be = (TextBlock)P_1;
			break;
		case 365:
			this.B = (Grid)P_1;
			break;
		case 366:
			bF = (TextBlock)P_1;
			break;
		case 367:
			bf = (TextBlock)P_1;
			break;
		case 368:
			this.R = (System.Windows.Controls.Button)P_1;
			this.R.Click += OnFriendsCopyCode;
			break;
		case 369:
			bG = (TextBlock)P_1;
			break;
		case 370:
			bg = (TextBlock)P_1;
			break;
		case 371:
			this.J = (Border)P_1;
			break;
		case 372:
			bH = (TextBlock)P_1;
			break;
		case 373:
			this.r = (System.Windows.Controls.Button)P_1;
			this.r.Click += OnFriendsRotateCancel;
			break;
		case 374:
			this.S = (System.Windows.Controls.Button)P_1;
			this.S.Click += OnFriendsRotate;
			break;
		case 375:
			this.f = (DockPanel)P_1;
			break;
		case 376:
			this.s = (System.Windows.Controls.Button)P_1;
			this.s.Click += OnFriendsAskRotate;
			break;
		case 377:
			bh = (TextBlock)P_1;
			break;
		case 378:
			bI = (TextBlock)P_1;
			break;
		case 379:
			this.T = (System.Windows.Controls.Button)P_1;
			this.T.Click += OnFriendsAdd;
			break;
		case 380:
			this.b = (System.Windows.Shapes.Path)P_1;
			break;
		case 381:
			bi = (TextBlock)P_1;
			break;
		case 382:
			this.b = (System.Windows.Controls.TextBox)P_1;
			this.b.TextChanged += OnFriendsCodeTyped;
			this.b.KeyDown += OnFriendsCodeKey;
			break;
		case 383:
			this.j = (Border)P_1;
			break;
		case 384:
			this.t = (System.Windows.Controls.Button)P_1;
			this.t.Click += OnFriendsPremium;
			break;
		case 385:
			bJ = (TextBlock)P_1;
			break;
		case 386:
			bj = (TextBlock)P_1;
			break;
		case 387:
			this.e = (ContentControl)P_1;
			break;
		case 388:
			this.U = (System.Windows.Controls.Button)P_1;
			this.U.Click += OnFriendsInvite;
			break;
		case 389:
			this.C = (System.Windows.Shapes.Path)P_1;
			break;
		case 390:
			bK = (TextBlock)P_1;
			break;
		case 391:
			bk = (TextBlock)P_1;
			break;
		case 392:
			bL = (TextBlock)P_1;
			break;
		case 393:
			this.a = (WrapPanel)P_1;
			break;
		case 394:
			this.K = (Border)P_1;
			break;
		case 395:
			bl = (TextBlock)P_1;
			break;
		case 396:
			bM = (TextBlock)P_1;
			break;
		case 397:
			bm = (TextBlock)P_1;
			break;
		case 398:
			bN = (TextBlock)P_1;
			break;
		case 399:
			this.r = (StackPanel)P_1;
			break;
		case 400:
			this.c = (System.Windows.Controls.Image)P_1;
			break;
		case 401:
			bn = (TextBlock)P_1;
			break;
		case 402:
			bO = (TextBlock)P_1;
			break;
		case 403:
			this.u = (System.Windows.Controls.Button)P_1;
			this.u.Click += OnFriendsInvite;
			break;
		case 404:
			this.S = (StackPanel)P_1;
			break;
		case 405:
			this.l = (System.Windows.Controls.CheckBox)P_1;
			this.l.Checked += OnFriendsShowInvite;
			this.l.Unchecked += OnFriendsShowInvite;
			break;
		case 406:
			bo = (TextBlock)P_1;
			break;
		case 407:
			bP = (TextBlock)P_1;
			break;
		case 408:
			this.M = (System.Windows.Controls.CheckBox)P_1;
			this.M.Checked += OnFriendsShowActive;
			this.M.Unchecked += OnFriendsShowActive;
			break;
		case 409:
			bp = (TextBlock)P_1;
			break;
		case 410:
			this.a = (Ellipse)P_1;
			break;
		case 411:
			bQ = (TextBlock)P_1;
			break;
		case 412:
			this.s = (StackPanel)P_1;
			break;
		case 413:
			bq = (TextBlock)P_1;
			break;
		case 414:
			bR = (TextBlock)P_1;
			break;
		case 415:
			this.m = (System.Windows.Controls.CheckBox)P_1;
			this.m.Checked += OnScreenshotChanged;
			this.m.Unchecked += OnScreenshotChanged;
			break;
		case 416:
			br = (TextBlock)P_1;
			break;
		case 417:
			bS = (TextBlock)P_1;
			break;
		case 418:
			this.A = (ShortcutPicker)P_1;
			break;
		case 419:
			this.V = (System.Windows.Controls.Button)P_1;
			this.V.Click += OnChangeShortcut;
			break;
		case 420:
			this.v = (System.Windows.Controls.Button)P_1;
			this.v.Click += OnResetShortcut;
			break;
		case 421:
			bs = (TextBlock)P_1;
			break;
		case 422:
			bT = (TextBlock)P_1;
			break;
		case 423:
			this.W = (System.Windows.Controls.Button)P_1;
			this.W.Click += OnTakeScreenshot;
			break;
		case 424:
			this.T = (StackPanel)P_1;
			break;
		case 425:
			bt = (TextBlock)P_1;
			break;
		case 426:
			bU = (TextBlock)P_1;
			break;
		case 427:
			this.N = (System.Windows.Controls.CheckBox)P_1;
			this.N.Checked += OnRecordingChanged;
			this.N.Unchecked += OnRecordingChanged;
			break;
		case 428:
			bu = (TextBlock)P_1;
			break;
		case 429:
			bV = (TextBlock)P_1;
			break;
		case 430:
			this.n = (System.Windows.Controls.CheckBox)P_1;
			this.n.Checked += OnRecCursorChanged;
			this.n.Unchecked += OnRecCursorChanged;
			break;
		case 431:
			bv = (TextBlock)P_1;
			break;
		case 432:
			bW = (TextBlock)P_1;
			break;
		case 433:
			this.O = (System.Windows.Controls.CheckBox)P_1;
			this.O.Checked += OnRecHighlightChanged;
			this.O.Unchecked += OnRecHighlightChanged;
			break;
		case 434:
			bw = (TextBlock)P_1;
			break;
		case 435:
			bX = (TextBlock)P_1;
			break;
		case 436:
			this.a = (ShortcutPicker)P_1;
			break;
		case 437:
			this.w = (System.Windows.Controls.Button)P_1;
			this.w.Click += OnChangeRecShortcut;
			break;
		case 438:
			this.X = (System.Windows.Controls.Button)P_1;
			this.X.Click += OnResetRecShortcut;
			break;
		case 439:
			bx = (TextBlock)P_1;
			break;
		case 440:
			this.c = (ShadowBorder)P_1;
			break;
		case 441:
			this.D = (UniformGrid)P_1;
			break;
		case 442:
			this.Q = (System.Windows.Controls.RadioButton)P_1;
			this.Q.Checked += OnRecAreaChanged;
			break;
		case 443:
			this.q = (System.Windows.Controls.RadioButton)P_1;
			this.q.Checked += OnRecAreaChanged;
			break;
		case 444:
			bY = (TextBlock)P_1;
			break;
		case 445:
			this.D = (ShadowBorder)P_1;
			break;
		case 446:
			this.d = (UniformGrid)P_1;
			break;
		case 447:
			this.R = (System.Windows.Controls.RadioButton)P_1;
			this.R.Checked += OnRecFpsChanged;
			break;
		case 448:
			this.r = (System.Windows.Controls.RadioButton)P_1;
			this.r.Checked += OnRecFpsChanged;
			break;
		case 449:
			this.S = (System.Windows.Controls.RadioButton)P_1;
			this.S.Checked += OnRecFpsChanged;
			break;
		case 450:
			by = (TextBlock)P_1;
			break;
		case 451:
			this.x = (System.Windows.Controls.Button)P_1;
			this.x.Click += OnRecChooseFolder;
			break;
		case 452:
			this.Y = (System.Windows.Controls.Button)P_1;
			this.Y.Click += OnRecOpenFolder;
			break;
		case 453:
			bZ = (TextBlock)P_1;
			break;
		case 454:
			bz = (TextBlock)P_1;
			break;
		case 455:
			CA = (TextBlock)P_1;
			break;
		case 456:
			Ca = (TextBlock)P_1;
			break;
		case 457:
			this.o = (System.Windows.Controls.CheckBox)P_1;
			this.o.Checked += OnRecSystemChanged;
			this.o.Unchecked += OnRecSystemChanged;
			break;
		case 458:
			this.y = (System.Windows.Controls.Button)P_1;
			this.y.Click += OnRecSystemSource;
			break;
		case 459:
			CB = (TextBlock)P_1;
			break;
		case 460:
			Cb = (TextBlock)P_1;
			break;
		case 461:
			CC = (TextBlock)P_1;
			break;
		case 462:
			this.P = (System.Windows.Controls.CheckBox)P_1;
			this.P.Checked += OnRecMicChanged;
			this.P.Unchecked += OnRecMicChanged;
			break;
		case 463:
			this.Z = (System.Windows.Controls.Button)P_1;
			this.Z.Click += OnRecMicSource;
			break;
		case 464:
			Cc = (TextBlock)P_1;
			break;
		case 465:
			CD = (TextBlock)P_1;
			break;
		case 466:
			Cd = (TextBlock)P_1;
			break;
		case 467:
			this.z = (System.Windows.Controls.Button)P_1;
			this.z.Click += OnStartRecording;
			break;
		case 468:
			CE = (TextBlock)P_1;
			break;
		case 469:
			this.t = (StackPanel)P_1;
			break;
		case 470:
			Ce = (TextBlock)P_1;
			break;
		case 471:
			CF = (TextBlock)P_1;
			break;
		case 472:
			this.aA = (System.Windows.Controls.Button)P_1;
			this.aA.Click += OnAddFolder;
			break;
		case 473:
			this.C = (System.Windows.Controls.TextBox)P_1;
			this.C.KeyDown += OnNewFolderKeyDown;
			this.C.TextChanged += OnNewFolderTextChanged;
			break;
		case 474:
			Cf = (TextBlock)P_1;
			break;
		case 475:
			CG = (TextBlock)P_1;
			break;
		case 476:
			this.B = (ItemsControl)P_1;
			break;
		case 479:
			this.U = (StackPanel)P_1;
			break;
		case 480:
			Cg = (TextBlock)P_1;
			break;
		case 481:
			CH = (TextBlock)P_1;
			break;
		case 482:
			this.p = (System.Windows.Controls.CheckBox)P_1;
			this.p.Checked += OnIslandChanged;
			this.p.Unchecked += OnIslandChanged;
			break;
		case 483:
			Ch = (TextBlock)P_1;
			break;
		case 484:
			CI = (TextBlock)P_1;
			break;
		case 485:
			this.Q = (System.Windows.Controls.CheckBox)P_1;
			this.Q.Checked += OnCodexChanged;
			this.Q.Unchecked += OnCodexChanged;
			break;
		case 486:
			Ci = (TextBlock)P_1;
			break;
		case 487:
			CJ = (TextBlock)P_1;
			break;
		case 488:
			this.k = (Border)P_1;
			break;
		case 489:
			this.aa = (System.Windows.Controls.Button)P_1;
			this.aa.Click += OnCodexTrust;
			break;
		case 490:
			Cj = (TextBlock)P_1;
			break;
		case 491:
			this.q = (System.Windows.Controls.CheckBox)P_1;
			this.q.Checked += OnAntigravityChanged;
			this.q.Unchecked += OnAntigravityChanged;
			break;
		case 492:
			CK = (TextBlock)P_1;
			break;
		case 493:
			Ck = (TextBlock)P_1;
			break;
		case 494:
			this.u = (StackPanel)P_1;
			break;
		case 495:
			CL = (TextBlock)P_1;
			break;
		case 496:
			Cl = (TextBlock)P_1;
			break;
		case 497:
			this.b = (Grid)P_1;
			break;
		case 498:
			this.F = (ContentControl)P_1;
			break;
		case 499:
			this.D = (System.Windows.Controls.Image)P_1;
			break;
		case 500:
			CM = (TextBlock)P_1;
			break;
		case 501:
			Cm = (TextBlock)P_1;
			break;
		case 502:
			this.aB = (System.Windows.Controls.Button)P_1;
			this.aB.Click += OnSignIn;
			break;
		case 503:
			this.c = (System.Windows.Shapes.Path)P_1;
			break;
		case 504:
			CN = (TextBlock)P_1;
			break;
		case 505:
			this.ab = (System.Windows.Controls.Button)P_1;
			this.ab.Click += OnCancelSignIn;
			break;
		case 506:
			Cn = (TextBlock)P_1;
			break;
		case 507:
			this.f = (ContentControl)P_1;
			break;
		case 508:
			this.A = (AvatarView)P_1;
			break;
		case 509:
			this.aC = (System.Windows.Controls.Button)P_1;
			this.aC.Click += OnAvatarEdit;
			break;
		case 510:
			this.ac = (System.Windows.Controls.Button)P_1;
			this.ac.Click += OnRefreshAccount;
			break;
		case 511:
			this.D = (System.Windows.Shapes.Path)P_1;
			break;
		case 512:
			CO = (TextBlock)P_1;
			break;
		case 513:
			this.aD = (System.Windows.Controls.Button)P_1;
			this.aD.Click += OnSignOut;
			break;
		case 514:
			Co = (TextBlock)P_1;
			break;
		case 515:
			CP = (TextBlock)P_1;
			break;
		case 516:
			this.G = (ContentControl)P_1;
			break;
		case 517:
			this.ad = (System.Windows.Controls.Button)P_1;
			this.ad.Click += OnPremium;
			break;
		case 518:
			Cp = (TextBlock)P_1;
			break;
		case 519:
			CQ = (TextBlock)P_1;
			break;
		case 520:
			this.g = (ContentControl)P_1;
			break;
		case 521:
			this.a = (AvatarView)P_1;
			break;
		case 522:
			this.aE = (System.Windows.Controls.Button)P_1;
			this.aE.Click += OnAvatarEdit;
			break;
		case 523:
			Cq = (TextBlock)P_1;
			break;
		case 524:
			CR = (TextBlock)P_1;
			break;
		case 525:
			Cr = (TextBlock)P_1;
			break;
		case 526:
			CS = (TextBlock)P_1;
			break;
		case 527:
			this.ae = (System.Windows.Controls.Button)P_1;
			this.ae.Click += OnPremium;
			break;
		case 528:
			this.aF = (System.Windows.Controls.Button)P_1;
			this.aF.Click += OnRefreshAccount;
			break;
		case 529:
			this.d = (System.Windows.Shapes.Path)P_1;
			break;
		case 530:
			Cs = (TextBlock)P_1;
			break;
		case 531:
			this.af = (System.Windows.Controls.Button)P_1;
			this.af.Click += OnSignOut;
			break;
		case 532:
			this.H = (ContentControl)P_1;
			break;
		case 533:
			CT = (TextBlock)P_1;
			break;
		case 534:
			Ct = (TextBlock)P_1;
			break;
		case 535:
			this.V = (StackPanel)P_1;
			break;
		case 536:
			CU = (TextBlock)P_1;
			break;
		case 537:
			Cu = (TextBlock)P_1;
			break;
		case 538:
			CV = (TextBlock)P_1;
			break;
		case 539:
			Cv = (TextBlock)P_1;
			break;
		case 540:
			CW = (TextBlock)P_1;
			break;
		case 541:
			Cw = (TextBlock)P_1;
			break;
		case 542:
			CX = (TextBlock)P_1;
			break;
		case 543:
			Cx = (TextBlock)P_1;
			break;
		case 544:
			CY = (TextBlock)P_1;
			break;
		case 545:
			Cy = (TextBlock)P_1;
			break;
		case 546:
			CZ = (TextBlock)P_1;
			break;
		case 547:
			Cz = (TextBlock)P_1;
			break;
		case 548:
			this.aG = (System.Windows.Controls.Button)P_1;
			this.aG.Click += OnOpenDataFolder;
			break;
		case 549:
			this.v = (StackPanel)P_1;
			break;
		case 550:
			cA = (TextBlock)P_1;
			break;
		case 551:
			this.d = (System.Windows.Controls.Image)P_1;
			break;
		case 552:
			ca = (TextBlock)P_1;
			break;
		case 553:
			this.ag = (System.Windows.Controls.Button)P_1;
			this.ag.Click += OnUpdateLater;
			break;
		case 554:
			this.aH = (System.Windows.Controls.Button)P_1;
			this.aH.Click += OnUpdateAction;
			break;
		case 555:
			this.E = (System.Windows.Shapes.Path)P_1;
			break;
		case 556:
			cB = (TextBlock)P_1;
			break;
		case 557:
			this.W = (StackPanel)P_1;
			break;
		case 558:
			cb = (TextBlock)P_1;
			break;
		case 559:
			cC = (TextBlock)P_1;
			break;
		case 560:
			this.C = (Grid)P_1;
			break;
		case 561:
			this.L = (Border)P_1;
			break;
		case 562:
			cc = (TextBlock)P_1;
			break;
		case 563:
			cD = (TextBlock)P_1;
			break;
		case 564:
			this.A = (System.Windows.Controls.Label)P_1;
			break;
		case 565:
			this.c = (System.Windows.Controls.TextBox)P_1;
			this.c.TextChanged += OnFeedbackTextChanged;
			this.c.PreviewKeyDown += OnFeedbackKeyDown;
			break;
		case 566:
			cd = (TextBlock)P_1;
			break;
		case 567:
			this.w = (StackPanel)P_1;
			break;
		case 568:
			this.ah = (System.Windows.Controls.Button)P_1;
			this.ah.Click += OnAddFeedbackPicture;
			break;
		case 569:
			cE = (TextBlock)P_1;
			break;
		case 570:
			ce = (TextBlock)P_1;
			break;
		case 571:
			this.aI = (System.Windows.Controls.Button)P_1;
			this.aI.Click += OnSendFeedback;
			break;
		case 572:
			this.e = (System.Windows.Shapes.Path)P_1;
			break;
		case 573:
			cF = (TextBlock)P_1;
			break;
		case 574:
			cf = (TextBlock)P_1;
			break;
		case 575:
			cG = (TextBlock)P_1;
			break;
		case 576:
			((Hyperlink)P_1).Click += OnOpenWebsite;
			break;
		case 577:
			this.B = (Run)P_1;
			break;
		case 578:
			((Hyperlink)P_1).Click += OnOpenReleases;
			break;
		case 579:
			this.b = (Run)P_1;
			break;
		case 580:
			((Hyperlink)P_1).Click += OnReplayIntro;
			break;
		case 581:
			this.C = (Run)P_1;
			break;
		case 582:
			this.h = (ContentControl)P_1;
			break;
		case 583:
			this.A = (AvatarCropDialog)P_1;
			break;
		default:
			this.m_N = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void a(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 477:
			((System.Windows.Controls.Button)P_1).Click += OnDeleteFolder;
			break;
		case 478:
			((System.Windows.Controls.TextBox)P_1).LostFocus += OnFolderNameLostFocus;
			((System.Windows.Controls.TextBox)P_1).KeyDown += OnFolderNameKeyDown;
			break;
		}
	}

	void IStyleConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		this.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void F(bool P_0)
	{
		if (P_0)
		{
			C();
		}
	}

	[CompilerGenerated]
	private void aJ()
	{
		this.C.BringIntoView();
	}

	[CompilerGenerated]
	private void aj()
	{
		this.m_d = false;
	}

	[CompilerGenerated]
	private void aK()
	{
		this.m_A = null;
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		if (!base.IsVisible)
		{
			n();
			l();
		}
		else if ((object)this.m_A != null && this.m_A == MeStage.Live)
		{
			if (this.m_A.ExpiresAt > DateTimeOffset.UtcNow)
			{
				m();
				return;
			}
			if (this.m_B < 3)
			{
				O();
				return;
			}
			this.m_B.Stop();
			this.m_A = MeStage.Expired;
			l();
		}
	}

	[CompilerGenerated]
	private void ak()
	{
		this.m_a.Clear();
		U();
	}

	[CompilerGenerated]
	private bool b(c P_0)
	{
		return P_0.Device == this.m_c;
	}

	[CompilerGenerated]
	private void aL()
	{
		this.m_d = null;
		U();
	}

	[CompilerGenerated]
	private void A(global::C.n P_0)
	{
		P_0.Enabled = this.K.IsChecked == true;
	}

	[CompilerGenerated]
	private void a(global::C.n P_0)
	{
		P_0.Reminders = this.k.IsChecked == true;
	}

	[CompilerGenerated]
	private void B(global::C.n P_0)
	{
		P_0.ShareWithFriends = this.L.IsChecked == true;
	}

	[CompilerGenerated]
	private void a(object? _, EventArgs P_1)
	{
		K();
	}

	[CompilerGenerated]
	private void B(object? _, EventArgs P_1)
	{
		aa();
	}

	[CompilerGenerated]
	internal static DoubleAnimationUsingKeyFrames A(double P_0, double P_1)
	{
		return new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromMilliseconds(600L),
			KeyFrames = 
			{
				(DoubleKeyFrame)new EasingDoubleKeyFrame(P_0, KeyTime.FromPercent(0.0)),
				(DoubleKeyFrame)new EasingDoubleKeyFrame(P_1, KeyTime.FromPercent(0.4))
				{
					EasingFunction = Motion.EaseOut
				},
				(DoubleKeyFrame)new EasingDoubleKeyFrame(P_0, KeyTime.FromPercent(1.0))
				{
					EasingFunction = Motion.Bounce
				}
			}
		};
	}

	[CompilerGenerated]
	private bool? al()
	{
		return this.G.IsChecked = true;
	}

	[CompilerGenerated]
	private void A(global::A.z P_0)
	{
		this.m_A.A(P_0);
	}

	[CompilerGenerated]
	private void f(bool P_0)
	{
		bT.Text = (P_0 ? global::a.A.Desc_Hotkey : global::a.A.Screenshot_NeedsModifier);
	}

	[CompilerGenerated]
	private void a(global::A.z P_0)
	{
		this.m_A.a(P_0);
	}

	[CompilerGenerated]
	private void f(string P_0)
	{
		this.m_A.a(true, P_0);
	}

	[CompilerGenerated]
	private void G(string P_0)
	{
		this.m_A.A(true, P_0);
	}
}

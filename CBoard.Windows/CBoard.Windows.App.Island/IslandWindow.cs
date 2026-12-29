using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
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
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.App.Friends;
using CBoard.Windows.App.Garden;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Notes;
using CBoard.Windows.App.Recording;
using CBoard.Windows.App.Share;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Island;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Core.Storage;
using CBoard.Windows.Office.Engines;
using J;
using Microsoft.Win32;
using Windows.Storage;
using Windows.Storage.FileProperties;
using Windows.System.Power;
using a;
using b;
using c;

namespace CBoard.Windows.App.Island;

internal sealed class IslandWindow : Window, global::B.F, global::B.Q, global::b.K, IComponentConnector, IStyleConnector
{
	private enum IslandTab
	{
		Now,
		Clipboard,
		Notes,
		Bookmarks,
		Friends,
		Garden,
		Incense
	}

	private enum CommentsLoad
	{
		Loading,
		Ready,
		Failed
	}

	private sealed class B(string Nonce, string Text, DateTimeOffset At, bool Failed = false) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		public string Nonce
		{
			[CompilerGenerated]
			get
			{
				return this.Nonce;
			}
			[CompilerGenerated]
			init
			{
				this.Nonce = text;
			}
		}

		public string Text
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

		public DateTimeOffset At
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

		public bool Failed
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

		public B(string Nonce, string Text, DateTimeOffset At, bool Failed = false)
		{
			this.m_A = Nonce;
			a = Text;
			this.m_A = At;
			this.m_A = Failed;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTx());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTY());
			P_0.Append((object?)Nonce);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EO());
			P_0.Append((object?)Text);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTy());
			P_0.Append(At.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTZ());
			P_0.Append(Failed.ToString());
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Nonce)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Nonce, other.Nonce) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out DateTimeOffset P_2, out bool P_3)
		{
			P_0 = Nonce;
			P_1 = Text;
			P_2 = At;
			P_3 = Failed;
		}
	}

	private sealed class b(StoryComment Comment, string Owner, DispatcherTimer Timer) : IEquatable<b>
	{
		[CompilerGenerated]
		private readonly StoryComment m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly DispatcherTimer m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(b);
			}
		}

		public StoryComment Comment
		{
			[CompilerGenerated]
			get
			{
				return this.Comment;
			}
			[CompilerGenerated]
			init
			{
				this.Comment = a;
			}
		}

		public string Owner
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

		public DispatcherTimer Timer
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

		public b(StoryComment Comment, string Owner, DispatcherTimer Timer)
		{
			this.m_A = Comment;
			this.m_A = Owner;
			this.m_A = Timer;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTz());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atA());
			P_0.Append(Comment);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ata());
			P_0.Append((object?)Owner);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atB());
			P_0.Append(Timer);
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<StoryComment>.Default.GetHashCode(this.Comment)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DispatcherTimer>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<StoryComment>.Default.Equals(this.Comment, other.Comment) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<DispatcherTimer>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out StoryComment P_0, out string P_1, out DispatcherTimer P_2)
		{
			P_0 = Comment;
			P_1 = Owner;
			P_2 = Timer;
		}
	}

	internal enum StatusPost
	{
		None,
		Posting,
		Posted,
		Failed
	}

	private enum WaterPill
	{
		None,
		Reminder,
		Drinking,
		After,
		Report,
		TurnedOn
	}

	private enum IncenseScreen
	{
		List,
		Create,
		Created,
		Join,
		Room
	}

	private enum IncensePane
	{
		Wishes,
		People,
		Code
	}

	private sealed class E(IslandWindow island) : global::B.Q
	{
		[CompilerGenerated]
		private IslandWindow m_A = island;

		private global::B.Q Island => this.island;

		public global::B.p A()
		{
			return Island.A();
		}

		public void a()
		{
			Island.a();
		}

		public void B()
		{
			Island.B();
		}

		public void b()
		{
		}

		public void C()
		{
		}
	}

	private enum StorySent
	{
		None,
		Posted,
		Removed,
		Failed
	}

	private enum QrState
	{
		Wait,
		Scanned,
		Uploading,
		Expired
	}

	private enum PhotoTrouble
	{
		None,
		Limit,
		Bad,
		Offline,
		Premium,
		TooLong,
		BadVideo
	}

	private sealed class G(string Name, string Path, long Length, byte[]? Bytes, global::C.t? Video) : IEquatable<G>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly byte[]? m_A;

		[CompilerGenerated]
		private readonly global::C.t? m_A;

		[CompilerGenerated]
		private ImageSource? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(G);
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.Name;
			}
			[CompilerGenerated]
			init
			{
				this.Name = text;
			}
		}

		public string Path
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

		public long Length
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

		public byte[]? Bytes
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

		public global::C.t? Video
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = t;
			}
		}

		public ImageSource? Preview
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = imageSource;
			}
		}

		public G(string Name, string Path, long Length, byte[]? Bytes, global::C.t? Video)
		{
			this.m_A = Name;
			a = Path;
			this.m_A = Length;
			this.m_A = Bytes;
			this.m_A = Video;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atb());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EJ());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPP());
			P_0.Append((object?)Path);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atC());
			P_0.Append(Length.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adb());
			P_0.Append(Bytes);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ek());
			P_0.Append(Video);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHP());
			P_0.Append(Preview);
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<global::C.t>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<ImageSource>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<long>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<global::C.t>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<ImageSource>.Default.Equals(this.m_A, other.m_A);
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
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out long P_2, out byte[]? Bytes, out global::C.t? Video)
		{
			P_0 = Name;
			P_1 = Path;
			P_2 = Length;
			Bytes = this.Bytes;
			Video = this.Video;
		}
	}

	private sealed class g(DateTimeOffset? At, ImageSource? Image = null, int? Seconds = null) : IEquatable<g>
	{
		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private readonly ImageSource? m_A;

		[CompilerGenerated]
		private readonly int? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(g);
			}
		}

		public DateTimeOffset? At
		{
			[CompilerGenerated]
			get
			{
				return this.At;
			}
			[CompilerGenerated]
			init
			{
				this.At = a;
			}
		}

		public ImageSource? Image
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

		public int? Seconds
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

		public g(DateTimeOffset? At, ImageSource? Image = null, int? Seconds = null)
		{
			this.m_A = At;
			this.m_A = Image;
			this.m_A = Seconds;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atc());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAw());
			P_0.Append(At.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atD());
			P_0.Append(Image);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afw());
			P_0.Append(Seconds.ToString());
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.At)) * -1521134295 + EqualityComparer<ImageSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DateTimeOffset?>.Default.Equals(this.At, other.At) && EqualityComparer<ImageSource>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<int?>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out DateTimeOffset? P_0, out ImageSource? P_1, out int? P_2)
		{
			P_0 = At;
			P_1 = Image;
			P_2 = Seconds;
		}
	}

	private sealed class H(AgentQuestion Question, List<ToggleButton> Options, System.Windows.Controls.TextBox Other) : IEquatable<H>
	{
		[CompilerGenerated]
		private readonly AgentQuestion m_A;

		[CompilerGenerated]
		private readonly List<ToggleButton> m_A;

		[CompilerGenerated]
		private readonly System.Windows.Controls.TextBox m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(H);
			}
		}

		public AgentQuestion Question
		{
			[CompilerGenerated]
			get
			{
				return this.Question;
			}
			[CompilerGenerated]
			init
			{
				this.Question = a;
			}
		}

		public List<ToggleButton> Options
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

		public System.Windows.Controls.TextBox Other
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

		public H(AgentQuestion Question, List<ToggleButton> Options, System.Windows.Controls.TextBox Other)
		{
			this.m_A = Question;
			this.m_A = Options;
			this.m_A = Other;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atd());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atE());
			P_0.Append(Question);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ate());
			P_0.Append(Options);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atF());
			P_0.Append(Other);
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<AgentQuestion>.Default.GetHashCode(this.Question)) * -1521134295 + EqualityComparer<List<ToggleButton>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<System.Windows.Controls.TextBox>.Default.GetHashCode(this.m_A);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<AgentQuestion>.Default.Equals(this.Question, other.Question) && EqualityComparer<List<ToggleButton>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<System.Windows.Controls.TextBox>.Default.Equals(this.m_A, other.m_A);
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
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out AgentQuestion P_0, out List<ToggleButton> P_1, out System.Windows.Controls.TextBox P_2)
		{
			P_0 = Question;
			P_1 = Options;
			P_2 = Other;
		}
	}

	private enum SkinAnchor
	{
		Pill,
		Panel,
		Note
	}

	private enum SkinMotion
	{
		Off,
		Still,
		Pill,
		Panel
	}

	private readonly struct i : IEquatable<i>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct A
		{
			public double A;
		}

		[CompilerGenerated]
		private readonly System.Windows.Point m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly double B;

		public System.Windows.Point Anchor
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = point;
			}
		}

		public double Zoom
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

		public double Scrim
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

		public double Head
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

		public i(System.Windows.Point Anchor, double Zoom, double Scrim, double Head)
		{
			this.m_A = Anchor;
			this.m_A = Zoom;
			a = Scrim;
			B = Head;
		}

		public static i A(global::B.v P_0, SkinAnchor P_1)
		{
			if (P_1 != SkinAnchor.Pill)
			{
				return new i((P_1 == SkinAnchor.Note) ? P_0.NoteAnchor : P_0.PanelAnchor, 1.0, P_0.PanelScrim, 1.0);
			}
			return new i(P_0.PillAnchor, P_0.PillZoom, P_0.PillScrim, 0.0);
		}

		public static i A(i P_0, i P_1, double P_2)
		{
			A a = default(A);
			a.A = P_2;
			return new i(new System.Windows.Point(A(P_0.Anchor.X, P_1.Anchor.X, ref a), A(P_0.Anchor.Y, P_1.Anchor.Y, ref a)), A(P_0.Zoom, P_1.Zoom, ref a), A(P_0.Scrim, P_1.Scrim, ref a), A(P_0.Head, P_1.Head, ref a));
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atf());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atG());
			P_0.Append(Anchor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anz());
			P_0.Append(Zoom.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atg());
			P_0.Append(Scrim.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aGE());
			P_0.Append(Head.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(i P_0, i P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(i P_0, i P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<System.Windows.Point>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(B);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is i)
			{
				return Equals((i)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(i other)
		{
			if (EqualityComparer<System.Windows.Point>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(a, other.a))
			{
				return EqualityComparer<double>.Default.Equals(B, other.B);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out System.Windows.Point P_0, out double P_1, out double P_2, out double P_3)
		{
			P_0 = Anchor;
			P_1 = Zoom;
			P_2 = Scrim;
			P_3 = Head;
		}

		[CompilerGenerated]
		internal static double A(double P_0, double P_1, ref A P_2)
		{
			return P_0 + (P_1 - P_0) * P_2.A;
		}
	}

	private struct J
	{
		public int A;

		public int a;
	}

	private enum VisitView
	{
		Opening,
		Offline,
		Failed,
		NotShared,
		NoGarden,
		Shown
	}

	internal enum IslandView
	{
		Bar,
		Rest,
		Working,
		Needs,
		Done,
		PhoneAnswer,
		Music,
		Expanded,
		Note,
		Permission,
		Question,
		RecordSetup,
		Countdown,
		Recording,
		Hub,
		Phone,
		Drop,
		Pick,
		Sending,
		Sent,
		Toast,
		Sticker,
		FriendPick,
		Water,
		EditHeif
	}

	[CompilerGenerated]
	private static class L
	{
		public static Func<string, string> A;

		public static Func<string, bool> A;

		public static Func<string, bool> a;

		public static Action<string> A;

		public static Func<string, long> A;

		public static Func<AgentSession, global::b.B> A;

		public static Func<GardenPlotView, global::C.M> A;

		public static Func<string, string> a;

		public static Action A;

		public static Func<string, bool> B;

		public static Func<OfficeFamily, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class l
	{
		public static readonly l A = new l();

		public static Func<global::c.e, string> A;

		public static Func<global::c.e, string> a;

		public static Func<global::c.F, string> A;

		public static Func<(string Path, ImageSource Image), bool> A;

		public static Action<string?, System.Windows.DragEventArgs> A;

		public static Func<global::c.F, string> a;

		public static Func<global::B.X, string> A;

		public static Func<global::B.X, string> a;

		public static Func<string, bool> A;

		public static Func<LanPeer, global::A.v> A;

		public static Func<global::A.v, bool> A;

		public static Func<global::A.v, bool> a;

		public static Func<global::A.v, bool> B;

		public static Func<(global::A.v r, CaptureOutcome), bool> A;

		public static Func<(global::A.v To, CaptureOutcome Outcome), bool> a;

		public static Func<(global::A.v To, CaptureOutcome Outcome), string> A;

		public static Func<(global::A.v To, CaptureOutcome Outcome), bool> B;

		public static Func<global::C.x, DateTimeOffset> A;

		public static Func<PetView, bool> A;

		public static Func<UIElement, bool> A;

		public static Func<UIElement, bool> a;

		public static Func<global::C.X, string> A;

		public static Func<global::C.X, string> a;

		public static Func<global::C.x, bool> A;

		public static Func<global::C.V, ImageSource> A;

		public static DataObjectPastingEventHandler A;

		public static Func<string, bool> a;

		public static Func<StoryComment, long> A;

		public static Func<StoryComment, string> A;

		public static Func<CommentRow, string> A;

		public static Func<CommentRow, string> a;

		public static Action<BitmapSource> A;

		public static Func<FriendInfo, DateTimeOffset?> A;

		public static Func<FriendInfo, string> A;

		public static Func<AgentSession, bool> A;

		public static Func<KeyValuePair<string, DateTimeOffset>, DateTimeOffset> A;

		public static Action<global::C.n> A;

		public static Func<List<global::C.M>, int, IEnumerable<(global::C.M plot, int p, int i)>> A;

		public static Func<(global::C.M plot, int p, int i), bool> A;

		public static Func<(global::C.M plot, int p, int i), DateOnly?> A;

		public static Func<List<global::C.M>, IEnumerable<global::C.M>> A;

		public static Func<global::C.M, bool> A;

		public static Func<global::C.M, DateOnly?> A;

		public static Action<global::C.n> a;

		public static Func<global::C.m, DateTimeOffset> A;

		public static Func<global::C.m, DateTimeOffset> a;

		public static Func<System.Windows.Controls.RadioButton, bool> A;

		public static Predicate<System.Windows.Controls.Button> A;

		public static Func<IncensePerson, DateTimeOffset> A;

		public static Func<IncensePerson, string> A;

		public static Func<IncenseStick, long> A;

		public static Func<IncensePerson, DateTimeOffset> a;

		public static Func<IncensePerson, DateTimeOffset> B;

		public static Func<IncensePerson, string> a;

		public static Func<string, bool> B;

		public static Func<long, bool> A;

		public static Func<LanPeer, string> A;

		public static Func<LanPeer, (LanPeer p, string Lan_Waiting, bool)> A;

		public static Func<(LanPeer p, string Lan_Waiting, bool), bool> A;

		public static Func<(LanPeer p, string Lan_Waiting, bool), string> A;

		public static Func<(LanPeer Peer, string Status, bool Finished), global::B.y> A;

		public static Func<global::B.y, string> A;

		public static Func<global::B.y, string> a;

		public static Func<(string Name, Rect Area), double> A;

		public static Func<(string Name, Rect Area), double> a;

		public static Func<global::C.X, string> B;

		public static Func<global::C.X, string> b;

		public static Func<global::B.D, DateTimeOffset> A;

		public static Func<global::B.c, bool> A;

		public static Func<(FriendInfo Friend, DateTimeOffset At), string> A;

		public static Func<OpenerRow, string> A;

		public static Func<string, bool> b;

		public static Func<AgentSession, bool> a;

		public static Func<AgentSession, bool> B;

		public static Func<AgentSession, bool> b;

		public static Func<AgentSession, DateTimeOffset> A;

		public static Func<global::b.B, bool> A;

		public static Func<global::b.B, global::b.B> A;

		public static Func<global::b.B, DateTimeOffset> A;

		public static Action<ToggleButton> A;

		public static Func<ToggleButton, bool> A;

		public static Func<ToggleButton, string> A;

		public static Func<H, bool> A;

		public static Predicate<(RemoteApproval Approval, bool Away)> A;

		public static Func<global::b.m, string> A;

		public static Func<(LanPeer peer, LanSendResult result), bool> A;

		public static Func<(LanPeer peer, LanSendResult result), (global::A.v, CaptureOutcome)> A;

		public static Func<string, bool> C;

		public static Func<string, bool> c;

		public static Func<string, bool> D;

		public static Func<string, bool> d;

		public static Func<string, bool> E;

		public static Func<string, bool> e;

		public static Func<string, bool> F;

		public static Func<string, string> A;

		public static Func<string, bool> f;

		public static Func<global::A.R, bool> A;

		public static Func<global::A.R, string> A;

		public static Action<int> A;

		public static Func<LanFileOffer, bool> A;

		public static Func<global::b.A, string> A;

		public static Func<GardenPlotView, bool> A;

		public static Func<string, string> a;

		public static Func<AgentSession, bool> C;

		public static Func<AgentSession, bool> c;

		public static Func<AgentSession, bool> D;

		public static Func<AgentSession, bool> d;

		public static Func<AgentSession, bool> E;

		public static Func<AgentSession, bool> e;

		public static Func<AgentSession, DateTimeOffset> a;

		public static Func<AgentSession, bool> F;

		internal string A(global::c.e P_0)
		{
			return P_0.Id;
		}

		internal string a(global::c.e P_0)
		{
			return P_0.Name;
		}

		internal string A(global::c.F P_0)
		{
			return P_0.Path;
		}

		internal bool A((string Path, ImageSource Image) p)
		{
			return p.Image != null;
		}

		internal void A(string? id, System.Windows.DragEventArgs P_1)
		{
			if (id != null && P_1.Data.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa()))
			{
				P_1.Effects = System.Windows.DragDropEffects.Copy;
			}
		}

		internal string a(global::c.F P_0)
		{
			return P_0.Id;
		}

		internal string A(global::B.X P_0)
		{
			return P_0.Peer?.Id;
		}

		internal string a(global::B.X P_0)
		{
			return P_0.Peer?.Id;
		}

		internal bool A(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal global::A.v A(LanPeer P_0)
		{
			return new global::A.v(P_0.Id, P_0.Name, Pc: true, P_0.Avatar, Active: false);
		}

		internal bool A(global::A.v P_0)
		{
			return P_0.Pc;
		}

		internal bool a(global::A.v P_0)
		{
			if (!P_0.Pc)
			{
				return !P_0.Phone;
			}
			return false;
		}

		internal bool B(global::A.v P_0)
		{
			if (P_0.Phone)
			{
				return !P_0.Off;
			}
			return false;
		}

		internal bool A((global::A.v r, CaptureOutcome) o)
		{
			return o.Item2 == CaptureOutcome.Delivered;
		}

		internal bool a((global::A.v To, CaptureOutcome Outcome) o)
		{
			return o.Outcome == CaptureOutcome.Delivered;
		}

		internal string B((global::A.v To, CaptureOutcome Outcome) o)
		{
			return IslandWindow.A(o.To);
		}

		internal bool b((global::A.v To, CaptureOutcome Outcome) o)
		{
			return o.Outcome != CaptureOutcome.Delivered;
		}

		internal DateTimeOffset A(global::C.x P_0)
		{
			return P_0.CopiedAt;
		}

		internal bool A(PetView P_0)
		{
			return P_0.IsVisible;
		}

		internal bool A(UIElement P_0)
		{
			return P_0.Visibility == Visibility.Visible;
		}

		internal bool a(UIElement P_0)
		{
			return P_0.Visibility == Visibility.Visible;
		}

		internal string A(global::C.X P_0)
		{
			return P_0.Id;
		}

		internal string a(global::C.X P_0)
		{
			return P_0.Name;
		}

		internal bool a(global::C.x P_0)
		{
			if (!P_0.Pinned)
			{
				return P_0.FolderId == null;
			}
			return false;
		}

		internal ImageSource A(global::C.V P_0)
		{
			return P_0.Thumbnail;
		}

		internal void A(object P_0, DataObjectPastingEventArgs P_1)
		{
			if (P_1.DataObject.GetData(System.Windows.DataFormats.UnicodeText) is string text)
			{
				P_1.DataObject = new System.Windows.DataObject(System.Windows.DataFormats.UnicodeText, IslandWindow.e(text));
			}
		}

		internal bool a(string P_0)
		{
			return P_0.Length > 0;
		}

		internal long A(StoryComment P_0)
		{
			return P_0.Id;
		}

		internal string a(StoryComment P_0)
		{
			return P_0.Uid;
		}

		internal string A(CommentRow P_0)
		{
			return P_0.Key;
		}

		internal string a(CommentRow P_0)
		{
			return P_0.Key;
		}

		internal void A(BitmapSource P_0)
		{
		}

		internal DateTimeOffset? A(FriendInfo P_0)
		{
			return P_0.StatusAt;
		}

		internal string a(FriendInfo P_0)
		{
			return P_0.Uid;
		}

		internal bool A(AgentSession P_0)
		{
			return P_0.State == AgentSessionState.Working;
		}

		internal DateTimeOffset A(KeyValuePair<string, DateTimeOffset> P_0)
		{
			return P_0.Value;
		}

		internal void A(global::C.n P_0)
		{
			P_0.Enabled = true;
		}

		internal IEnumerable<(global::C.M plot, int p, int i)> A(List<global::C.M> P_0, int P_1)
		{
			return P_0.Select(new az
			{
				A = P_1
			}.A);
		}

		internal bool A((global::C.M plot, int p, int i) x)
		{
			return x.plot.State == PlotState.Bloomed;
		}

		internal DateOnly? a((global::C.M plot, int p, int i) x)
		{
			return x.plot.EndedOn;
		}

		internal IEnumerable<global::C.M> A(List<global::C.M> P_0)
		{
			return P_0;
		}

		internal bool A(global::C.M P_0)
		{
			return P_0.EndedOn.HasValue;
		}

		internal DateOnly? a(global::C.M P_0)
		{
			return P_0.EndedOn;
		}

		internal void a(global::C.n P_0)
		{
			P_0.Enabled = false;
		}

		internal DateTimeOffset A(global::C.m P_0)
		{
			return P_0.At;
		}

		internal DateTimeOffset a(global::C.m P_0)
		{
			return P_0.At;
		}

		internal bool A(System.Windows.Controls.RadioButton P_0)
		{
			return P_0.IsChecked == true;
		}

		internal bool A(System.Windows.Controls.Button P_0)
		{
			return P_0.IsKeyboardFocused;
		}

		internal DateTimeOffset A(IncensePerson P_0)
		{
			return P_0.LastAt;
		}

		internal string a(IncensePerson P_0)
		{
			return P_0.Uid;
		}

		internal long A(IncenseStick P_0)
		{
			return P_0.Id;
		}

		internal DateTimeOffset B(IncensePerson P_0)
		{
			return P_0.LastAt;
		}

		internal DateTimeOffset b(IncensePerson P_0)
		{
			return P_0.LastAt;
		}

		internal string C(IncensePerson P_0)
		{
			return P_0.Uid;
		}

		internal bool B(string P_0)
		{
			return N(P_0) <= global::C.e.LanFileBytes;
		}

		internal bool A(long P_0)
		{
			return P_0 != long.MaxValue;
		}

		internal string a(LanPeer P_0)
		{
			return P_0.Id;
		}

		internal (LanPeer p, string Lan_Waiting, bool) B(LanPeer P_0)
		{
			return (p: P_0, Lan_Waiting: global::a.A.Lan_Waiting, false);
		}

		internal bool A((LanPeer p, string Lan_Waiting, bool) s)
		{
			return s.Lan_Waiting == global::a.A.Lan_Delivered;
		}

		internal string a((LanPeer p, string Lan_Waiting, bool) s)
		{
			return s.p.Name;
		}

		internal global::B.y B((LanPeer Peer, string Status, bool Finished) s)
		{
			return new global::B.y(s.Peer, s.Peer.Name, Chosen: false, Visibility.Collapsed, s.Status);
		}

		internal string A(global::B.y P_0)
		{
			return P_0.Peer.Id;
		}

		internal string a(global::B.y P_0)
		{
			return P_0.Peer.Id;
		}

		internal double A((string Name, Rect Area) s)
		{
			return s.Area.Left;
		}

		internal double a((string Name, Rect Area) s)
		{
			return s.Area.Right;
		}

		internal string B(global::C.X P_0)
		{
			return P_0.Id;
		}

		internal string b(global::C.X P_0)
		{
			return P_0.Name;
		}

		internal DateTimeOffset A(global::B.D P_0)
		{
			return P_0.UpdatedAt;
		}

		internal bool A(global::B.c P_0)
		{
			return P_0.Done;
		}

		internal string A((FriendInfo Friend, DateTimeOffset At) r)
		{
			return r.Friend.Uid;
		}

		internal string A(OpenerRow P_0)
		{
			return P_0.Uid;
		}

		internal bool b(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool a(AgentSession P_0)
		{
			PhoneAgentInfo phone = P_0.Phone;
			if ((object)phone != null)
			{
				return phone.End == null;
			}
			return false;
		}

		internal bool B(AgentSession P_0)
		{
			return (object)P_0.Phone == null;
		}

		internal bool b(AgentSession P_0)
		{
			PhoneAgentInfo phone = P_0.Phone;
			if ((object)phone != null)
			{
				return phone.End == null;
			}
			return false;
		}

		internal DateTimeOffset C(AgentSession P_0)
		{
			return P_0.UpdatedAt;
		}

		internal bool A(global::b.B P_0)
		{
			return P_0.IsPhone;
		}

		internal global::b.B a(global::b.B P_0)
		{
			global::b.B obj = P_0.A();
			obj.Leaving = true;
			return obj;
		}

		internal DateTimeOffset B(global::b.B P_0)
		{
			return P_0.Session.UpdatedAt;
		}

		internal void A(ToggleButton P_0)
		{
			P_0.IsChecked = false;
		}

		internal bool a(ToggleButton P_0)
		{
			return P_0.IsChecked == true;
		}

		internal string B(ToggleButton P_0)
		{
			return (string)P_0.Tag;
		}

		internal bool A(H P_0)
		{
			return IslandWindow.A(P_0).Length > 0;
		}

		internal bool A((RemoteApproval Approval, bool Away) a)
		{
			return a.Approval.ExpiresAt <= DateTimeOffset.UtcNow;
		}

		internal string A(global::b.m P_0)
		{
			return P_0.From.Name;
		}

		internal bool A((LanPeer peer, LanSendResult result) r)
		{
			return r.result == LanSendResult.Delivered;
		}

		internal (global::A.v, CaptureOutcome) a((LanPeer peer, LanSendResult result) r)
		{
			global::A.v item = new global::A.v(r.peer.Id, r.peer.Name, Pc: true, r.peer.Avatar, Active: false);
			return (item, r.result switch
			{
				LanSendResult.Delivered => CaptureOutcome.Delivered, 
				LanSendResult.Declined => CaptureOutcome.Declined, 
				_ => CaptureOutcome.Failed, 
			});
		}

		internal bool C(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool c(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool D(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool d(string P_0)
		{
			return System.IO.Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(), StringComparison.OrdinalIgnoreCase);
		}

		internal bool E(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool e(string P_0)
		{
			return N(P_0) > global::C.e.LanFileBytes;
		}

		internal bool F(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal string f(string P_0)
		{
			return P_0;
		}

		internal bool G(string P_0)
		{
			if (!File.Exists(P_0))
			{
				return Directory.Exists(P_0);
			}
			return true;
		}

		internal bool A(global::A.R P_0)
		{
			return (object)P_0.Url != null;
		}

		internal string a(global::A.R P_0)
		{
			return P_0.Url.AbsoluteUri;
		}

		internal void A(int P_0)
		{
		}

		internal bool A(LanFileOffer P_0)
		{
			return P_0.ViaQr;
		}

		internal string A(global::b.A P_0)
		{
			return P_0?.ToString() + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP() + string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atH(), P_0.Gauges);
		}

		internal bool A(GardenPlotView P_0)
		{
			return P_0.State == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ath();
		}

		internal string g(string P_0)
		{
			return global::C.o.a(P_0, true);
		}

		internal bool c(AgentSession P_0)
		{
			AgentSessionState state = P_0.State;
			if ((uint)(state - 1) <= 2u)
			{
				return true;
			}
			return false;
		}

		internal bool D(AgentSession P_0)
		{
			return P_0.State == AgentSessionState.Working;
		}

		internal bool d(AgentSession P_0)
		{
			PhoneAgentInfo phone = P_0.Phone;
			if ((object)phone != null)
			{
				return phone.End == null;
			}
			return false;
		}

		internal bool E(AgentSession P_0)
		{
			return P_0.State == AgentSessionState.Working;
		}

		internal bool e(AgentSession P_0)
		{
			AgentSessionState state = P_0.State;
			if ((uint)(state - 2) <= 1u)
			{
				return true;
			}
			return false;
		}

		internal bool F(AgentSession P_0)
		{
			return P_0.State == AgentSessionState.Done;
		}

		internal DateTimeOffset f(AgentSession P_0)
		{
			return P_0.UpdatedAt;
		}

		internal bool G(AgentSession P_0)
		{
			return P_0.State == AgentSessionState.Working;
		}

		internal void A(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((IslandWindow)P_0).Left = (double)P_1.NewValue;
		}

		internal void a(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((IslandWindow)P_0).OnShellRadiusChanged((double)P_1.NewValue);
		}
	}

	[CompilerGenerated]
	private sealed class M
	{
		public IslandWindow A;

		public Dictionary<string, string> A;

		internal bool A(global::C.X P_0)
		{
			return P_0.Id != this.A.m_Y;
		}

		internal bool A(global::B.D P_0)
		{
			if (this.A.m_Y != null)
			{
				return P_0.FolderId == this.A.m_Y;
			}
			return true;
		}

		internal global::B.Z a(global::B.D P_0)
		{
			IslandWindow islandWindow = this.A;
			string folderId = P_0.FolderId;
			string value;
			return islandWindow.A(P_0, (folderId != null && this.A.TryGetValue(folderId, out value)) ? value : global::a.A.Note_General);
		}
	}

	[CompilerGenerated]
	private sealed class m
	{
		public global::c.F A;

		public IslandWindow A;

		public global::B.w A;

		internal bool A(global::c.e P_0)
		{
			return P_0.Id != this.A.FolderId;
		}

		internal (string Name, Action) a(global::c.e P_0)
		{
			N n = new N
			{
				A = this,
				A = P_0
			};
			return (Name: n.A.Name, n.A);
		}

		internal void A()
		{
			this.A.m_A?.A(this.A.Id, null);
		}

		internal void a()
		{
			this.A.m_A?.B(this.A.Id);
		}

		internal void B()
		{
			this.A.A(this.A);
		}

		internal void b()
		{
			this.A.C(this.A.Path);
		}

		internal void C()
		{
			this.A.A((object)this.A.Path, (System.Windows.Controls.Button?)null);
		}

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_A?.B(this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public global::c.e A;

		public m A;

		internal void A()
		{
			this.A.A.m_A?.A(this.A.A.Id, this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class n
	{
		public Action A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class O
	{
		public Action A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class o
	{
		public ScrollViewer A;

		public IslandWindow A;

		internal void A(object P_0, ScrollChangedEventArgs P_1)
		{
			if (this.A.VerticalOffset <= 4.0 && this.A.m_j > 0)
			{
				this.A.m_j = 0;
				this.A.aF.Visibility = Visibility.Collapsed;
			}
		}
	}

	[CompilerGenerated]
	private sealed class P
	{
		public string A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public HashSet<string> A;

		internal bool A((FriendInfo Friend, DateTimeOffset At) r)
		{
			return !this.A.Contains(r.Friend.Uid);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public UIElement A;

		internal void A()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(0.5, 1.0, Motion.Ms(1200.0))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			}));
		}

		internal void a()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public global::c.G A;

		internal global::B.X A(global::c.e P_0)
		{
			return new global::B.X(P_0, P_0.Name, a(this.A.A(P_0.Id)), IslandWindow.A(P_0), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRB()));
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string A;

		internal global::C.t A()
		{
			using FileStream fileStream = File.OpenRead(this.A);
			return global::C.U.A(fileStream);
		}
	}

	[CompilerGenerated]
	private sealed class r
	{
		public byte[] A;

		internal BitmapSource A()
		{
			return global::C.T.A(this.A, 120);
		}
	}

	[CompilerGenerated]
	private sealed class S
	{
		public IslandWindow A;

		public string A;

		internal void A(double P_0)
		{
			this.A.m_Q = (int)(P_0 * 100.0);
			this.A.Cu();
		}

		internal global::C.t A()
		{
			using FileStream fileStream = File.OpenRead(this.A);
			return global::C.U.A(fileStream);
		}

		internal void a(double P_0)
		{
			A(P_0 / 2.0);
		}
	}

	[CompilerGenerated]
	private sealed class s
	{
		public byte[] A;

		internal byte[] A()
		{
			return global::C.T.B(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class T
	{
		public IslandWindow A;

		public bool A;

		internal void A()
		{
			if (this.A.m_A != IslandMode.Hidden)
			{
				this.A.cc();
			}
			if (!this.A)
			{
				PetView[] array = new PetView[4]
				{
					this.A.A,
					this.A.a,
					this.A.C,
					this.A.b
				};
				for (int i = 0; i < array.Length; i++)
				{
					array[i].BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(220L)));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class t
	{
		public List<global::b.B> A;

		public IslandWindow A;

		public Func<global::b.B, bool> A;

		internal bool A(global::b.B P_0)
		{
			U u = new U
			{
				A = P_0
			};
			return this.A.All(u.A);
		}

		internal bool a(global::b.B P_0)
		{
			return this.A.m_C.Contains(P_0.Session.Id);
		}

		internal bool B(global::b.B P_0)
		{
			if (!(P_0.Session.Id != this.A.m_aa))
			{
				return P_0.Leaving;
			}
			return true;
		}

		internal global::b.B b(global::b.B P_0)
		{
			global::b.B obj = P_0.A();
			obj.Confirm = P_0.Session.Id == this.A.m_aa;
			return obj;
		}
	}

	[CompilerGenerated]
	private sealed class U
	{
		public global::b.B A;

		internal bool A(global::b.B P_0)
		{
			return P_0.Session.Id != this.A.Session.Id;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct u
	{
		public System.Windows.DragEventArgs A;
	}

	[CompilerGenerated]
	private sealed class V
	{
		public byte[] A;

		public IslandWindow A;

		internal byte[] A()
		{
			return global::C.T.B(this.A);
		}

		internal void A(double P_0)
		{
			this.A.m_M = (int)(P_0 * 100.0);
			this.A.bp();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public IslandWindow A;

		public AgentQuestion A;

		public TextBlock A;

		public System.Windows.Controls.TextBox A;

		public List<ToggleButton> A;

		public RoutedEventHandler A;

		public RoutedEventHandler a;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.OnOptionChecked(this.A);
		}

		internal void a(object P_0, RoutedEventArgs P_1)
		{
			this.A.bU();
		}

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			this.A.bu();
		}

		internal void A(object P_0, TextChangedEventArgs P_1)
		{
			this.A.Visibility = p(this.A.Text.Length == 0);
			if (!this.A.MultiSelect && this.A.Text.Length > 0)
			{
				this.A.ForEach(IslandWindow.l.A.A);
			}
			this.A.bU();
		}

		internal void A(object P_0, System.Windows.Input.KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return && this.A.M.IsEnabled)
			{
				P_1.Handled = true;
				this.A.OnAllow(this.A, P_1);
			}
		}
	}

	[CompilerGenerated]
	private sealed class w
	{
		public AgentQuestion A;

		internal bool A(H P_0)
		{
			return P_0.Question == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public IReadOnlyList<global::A.v> A;

		public double[] A;

		public bool A;

		public IslandWindow A;

		public LanFileService A;

		public string A;

		public List<LanPeer> A;

		public LanSendResult[] A;

		public SentFile A;

		internal bool A(LanPeer P_0)
		{
			x x = new x
			{
				A = P_0
			};
			return this.A.Any(x.A);
		}

		internal void A(int P_0, double P_1)
		{
			this.A[P_0] = P_1;
			int num = (int)(this.A.Average() * 100.0);
			if (this.A && num != this.A.m_Q)
			{
				this.A.m_Q = num;
				this.A.Cu();
			}
		}

		internal Task<LanSendResult> A(LanPeer P_0, int P_1)
		{
			Y y = new Y
			{
				A = this,
				A = P_1
			};
			return this.A.SendAsync(P_0, new global::A.f<string>(this.A), new Progress<double>(y.A), CancellationToken.None);
		}

		internal void A(double P_0)
		{
			A(this.A.Count, P_0);
		}

		internal (global::A.v r, CaptureOutcome) A(global::A.v P_0)
		{
			y y = new y
			{
				A = P_0
			};
			global::A.v item = y.A;
			CaptureOutcome item2;
			if (y.A.Pc)
			{
				int num = this.A.FindIndex(y.A);
				CaptureOutcome captureOutcome = ((num < 0 || num >= this.A.Length) ? CaptureOutcome.Failed : (this.A[num] switch
				{
					LanSendResult.Delivered => CaptureOutcome.Delivered, 
					LanSendResult.Declined => CaptureOutcome.Declined, 
					_ => CaptureOutcome.Failed, 
				}));
				item2 = captureOutcome;
			}
			else
			{
				item2 = (((object)this.A == null) ? CaptureOutcome.Failed : CaptureOutcome.Delivered);
			}
			return (r: item, item2);
		}
	}

	[CompilerGenerated]
	private sealed class x
	{
		public LanPeer A;

		internal bool A(global::A.v P_0)
		{
			if (P_0.Pc)
			{
				return P_0.Id == this.A.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Y
	{
		public int A;

		public X A;

		internal void A(double P_0)
		{
			this.A.A(this.A, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class y
	{
		public global::A.v A;

		internal bool A(LanPeer P_0)
		{
			return P_0.Id == this.A.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public RemoteApproval A;

		internal bool A((RemoteApproval Approval, bool Away) a)
		{
			return a.Approval.Sref == this.A.Sref;
		}
	}

	[CompilerGenerated]
	private sealed class z
	{
		public string A;

		internal bool A((RemoteApproval Approval, bool Away) a)
		{
			return a.Approval.Sref == this.A;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct aA
	{
		public System.Windows.Media.Color A;
	}

	[CompilerGenerated]
	private sealed class aa
	{
		public TimeSpan A;

		public global::B.V A;

		public FrameworkElement A;

		public TranslateTransform A;

		public ScaleTransform A;

		internal DoubleAnimation A(double P_0, double P_1, double P_2)
		{
			return IslandWindow.A(new DoubleAnimation(P_0, P_1, TimeSpan.FromSeconds(P_2))
			{
				BeginTime = this.A,
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = IslandWindow.m_A
			}, 15);
		}

		internal void A()
		{
			switch (this.A.Kind)
			{
			case SkinFxKind.Mote:
			{
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = IslandWindow.A(IslandWindow.A(this.A, this.A.Seconds, (0.0, 0.0), (0.2, 0.9), (1.0, 0.0)), 15);
				doubleAnimationUsingKeyFrames.RepeatBehavior = RepeatBehavior.Forever;
				this.A.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = IslandWindow.A(IslandWindow.A(this.A, this.A.Seconds, (0.0, 0.0), (1.0, -16.0)), 15);
				doubleAnimationUsingKeyFrames2.RepeatBehavior = RepeatBehavior.Forever;
				this.A.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames2);
				break;
			}
			case SkinFxKind.Star:
				this.A.BeginAnimation(UIElement.OpacityProperty, A(0.35, 1.0, this.A.Seconds));
				this.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(0.75, 1.15, this.A.Seconds));
				this.A.BeginAnimation(ScaleTransform.ScaleYProperty, A(0.75, 1.15, this.A.Seconds));
				break;
			case SkinFxKind.Glint:
				this.A.BeginAnimation(UIElement.OpacityProperty, A(0.1, 0.85, this.A.Seconds));
				this.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(0.6, 1.1, this.A.Seconds));
				break;
			case SkinFxKind.Glow:
				this.A.BeginAnimation(UIElement.OpacityProperty, A(0.35, 0.7, 6.0));
				this.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(0.94, 1.06, 6.0));
				this.A.BeginAnimation(ScaleTransform.ScaleYProperty, A(0.94, 1.06, 6.0));
				break;
			case SkinFxKind.Cloud:
				this.A.Opacity = 0.7;
				this.A.BeginAnimation(TranslateTransform.XProperty, A(0.0, 18.0, this.A.Seconds));
				break;
			}
		}

		internal void a()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.BeginAnimation(TranslateTransform.XProperty, null);
			this.A.BeginAnimation(TranslateTransform.YProperty, null);
			ScaleTransform scaleTransform = this.A;
			double scaleX = (this.A.ScaleY = 1.0);
			scaleTransform.ScaleX = scaleX;
			TranslateTransform translateTransform = this.A;
			scaleX = (this.A.Y = 0.0);
			translateTransform.X = scaleX;
			this.A.Opacity = 0.0;
		}
	}

	[CompilerGenerated]
	private sealed class aB
	{
		public LanFileService A;

		public string A;

		public Dictionary<string, (LanPeer Peer, string Status, bool Finished)> A;

		public IslandWindow A;

		internal async Task<(LanPeer peer, LanSendResult result)> A(LanPeer P_0)
		{
			LanSendResult lanSendResult = await this.A.SendTextAsync(P_0, this.A, CancellationToken.None);
			Dictionary<string, (LanPeer, string, bool)> sends = this.A;
			string id = P_0.Id;
			string text = lanSendResult switch
			{
				LanSendResult.Delivered => global::a.A.Text_Copied, 
				LanSendResult.Declined => global::a.A.Lan_Declined, 
				_ => global::a.A.Lan_Failed, 
			};
			this.A.A(sends, id, text, true);
			return (peer: P_0, result: lanSendResult);
		}
	}

	[CompilerGenerated]
	private sealed class ab
	{
		public string A;

		internal bool A(global::a.u P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aC
	{
		public System.Windows.DragEventArgs A;

		internal bool A((Border Card, Border Art, TextBlock Sub) c)
		{
			System.Windows.Point position = this.A.GetPosition(c.Card);
			if (position.X >= 0.0 && position.Y >= 0.0 && position.X <= c.Card.ActualWidth)
			{
				return position.Y <= c.Card.ActualHeight;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class ac
	{
		public IReadOnlyList<string> A;

		public CancellationTokenSource A;

		public Dictionary<string, long> A;

		public Func<string, long> A;

		internal Dictionary<string, long> A()
		{
			return this.A.Where(Directory.Exists).ToDictionary<string, string, long>(IslandWindow.l.A.f, (string P_0) => global::A.p.A(P_0, this.A.Token).Bytes, StringComparer.OrdinalIgnoreCase);
		}

		internal long A(string P_0)
		{
			return global::A.p.A(P_0, this.A.Token).Bytes;
		}

		internal bool a(string P_0)
		{
			long value;
			return (this.A.TryGetValue(P_0, out value) ? value : N(P_0)) > global::C.e.LanFileBytes;
		}
	}

	[CompilerGenerated]
	private sealed class aD
	{
		public ShareClient A;

		public IslandWindow A;

		internal Task<Uri> A(byte[] P_0, string P_1)
		{
			return this.A.UploadAsync(P_0, P_1, CancellationToken.None);
		}

		internal void A(int P_0)
		{
			this.A.m_A = (P_0, this.A.m_A?.Total ?? P_0);
			this.A.Cu();
		}
	}

	[CompilerGenerated]
	private sealed class ad
	{
		public IslandWindow A;

		public string A;

		internal async Task A()
		{
			try
			{
				await this.A.U(this.A);
			}
			finally
			{
				c(this.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class aE
	{
		public string A;

		internal global::A.P A()
		{
			return global::A.p.A(this.A, default(CancellationToken));
		}
	}

	[CompilerGenerated]
	private sealed class ae
	{
		public global::B.Y A;

		internal void A(double P_0)
		{
			this.A.Value = P_0;
		}
	}

	[CompilerGenerated]
	private sealed class aF
	{
		public ShareClient A;

		public IProgress<double> A;

		public IslandWindow A;

		internal async Task<(global::C.Y?, string?)> A(string P_0)
		{
			global::A.R r = (await global::A.r.A(new global::A.f<string>(P_0), (byte[] image, string contentType) => this.A.UploadAsync(image, contentType, CancellationToken.None, this.A), IslandWindow.l.A.A))[0];
			if ((object)r.Url == null)
			{
				return (null, new global::b.V(r).Detail);
			}
			this.A.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atw());
			return (IslandWindow.A(r.Url), null);
		}

		internal Task<Uri> A(byte[] P_0, string P_1)
		{
			return this.A.UploadAsync(P_0, P_1, CancellationToken.None, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class af
	{
		public DateTimeOffset A;

		internal bool A(SentFile P_0)
		{
			return P_0.ExpiresAt <= this.A - TimeSpan.FromHours(1);
		}
	}

	[CompilerGenerated]
	private sealed class aG
	{
		public DateTimeOffset A;

		internal AgentUsage A()
		{
			return CodexUsage.Read(CodexUsage.DefaultHome, this.A);
		}

		internal Task<AgentUsage>? a()
		{
			return AntigravityUsage.FetchAsync(IslandWindow.m_a, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), this.A);
		}
	}

	[CompilerGenerated]
	private sealed class ag
	{
		public AgentUsage A;

		internal bool A(AgentSession P_0)
		{
			bool flag = P_0.Agent == this.A.Agent;
			if (flag)
			{
				AgentSessionState state = P_0.State;
				bool flag2 = (uint)(state - 1) <= 2u;
				flag = flag2;
			}
			return flag;
		}
	}

	[CompilerGenerated]
	private sealed class aH
	{
		public IslandWindow A;

		public FriendInfo A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.C(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class ah
	{
		public GardenSnapshot A;

		internal bool A(GardenPlotView P_0, int P_1)
		{
			return P_1 != this.A.Current;
		}
	}

	[CompilerGenerated]
	private sealed class aI
	{
		public FrameworkElement A;

		public BlurEffect A;

		internal void A(object? _, EventArgs P_1)
		{
			if (this.A.Effect == this.A)
			{
				this.A.Effect = null;
			}
		}
	}

	[CompilerGenerated]
	private sealed class ai
	{
		public TextBlock A;

		public TimeSpan A;

		public TranslateTransform A;

		public ScaleTransform A;

		public QuadraticEase A;

		internal void A()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, A(this.A, (0.0, 0.0), (0.3, 1.0), (1.0, 0.0)));
			this.A.BeginAnimation(TranslateTransform.XProperty, A(this.A, (0.0, 0.0), (1.0, 8.0)));
			this.A.BeginAnimation(TranslateTransform.YProperty, A(this.A, (0.0, 4.0), (1.0, -12.0)));
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, A(this.A, (0.0, 0.7), (1.0, 1.1)));
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, A(this.A, (0.0, 0.7), (1.0, 1.1)));
		}

		internal void a()
		{
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.Opacity = 0.0;
			this.A.BeginAnimation(TranslateTransform.XProperty, null);
			this.A.BeginAnimation(TranslateTransform.YProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		}

		internal DoubleAnimationUsingKeyFrames A(TimeSpan P_0, params (double At, double Value)[] frames)
		{
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = Motion.Ambient(new DoubleAnimationUsingKeyFrames
			{
				Duration = TimeSpan.FromMilliseconds(2400L),
				RepeatBehavior = RepeatBehavior.Forever,
				BeginTime = P_0
			}, 15);
			for (int i = 0; i < frames.Length; i++)
			{
				var (percent, value) = frames[i];
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromPercent(percent), this.A));
			}
			return doubleAnimationUsingKeyFrames;
		}
	}

	[CompilerGenerated]
	private sealed class aJ
	{
		public ScaleTransform A;

		public ScaleTransform a;

		public IslandWindow A;

		internal void A()
		{
			DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 1.18, TimeSpan.FromMilliseconds(700L))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			});
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		}

		internal void a()
		{
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		}

		internal void B()
		{
			DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 1.6, TimeSpan.FromMilliseconds(1400L))
			{
				RepeatBehavior = RepeatBehavior.Forever
			});
			this.a.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.a.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			this.A.A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(0.55, 0.0, TimeSpan.FromMilliseconds(1400L))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
		}

		internal void b()
		{
			this.a.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.a.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.A.Opacity = 0.0;
		}
	}

	[CompilerGenerated]
	private sealed class aj
	{
		public PendingPermission A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A.SessionId;
		}
	}

	[CompilerGenerated]
	private sealed class aK
	{
		public Action A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class ak
	{
		public ItemsControl A;

		public double A;

		internal void A()
		{
			for (int i = 0; i < this.A.Items.Count; i++)
			{
				if (this.A.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement)
				{
					IslandWindow.A(uIElement, 8.0, 400.0, Math.Min((double)i * this.A, 400.0));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class aL
	{
		public long A;

		internal bool A(global::B.x P_0)
		{
			return P_0.Entry.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class al
	{
		public IslandWindow A;

		public DateTimeOffset A;

		public bool A;

		public Dictionary<string, string> A;

		internal bool A(global::C.X P_0)
		{
			return P_0.Id != this.A.m_C;
		}

		internal global::B.x A(global::C.x P_0)
		{
			global::B.x x = IslandWindow.A(P_0, this.A, this.A ? null : this.A.GetValueOrDefault(P_0.FolderId ?? string.Empty), this.A.m_A != null).A();
			x.Progress = this.A.m_A.GetValueOrDefault(P_0.Id);
			return x;
		}
	}

	[CompilerGenerated]
	private sealed class aM
	{
		public Func<string, int> A;

		internal global::B.r A(global::C.X P_0, int P_1)
		{
			return new global::B.r(P_0.Id, P_0.Name, IslandWindow.A(P_1), this.A(P_0.Id).ToString(CultureInfo.CurrentCulture));
		}
	}

	[CompilerGenerated]
	private sealed class am
	{
		public (IslandTab Tab, string Name) A;

		internal bool A(global::C.X P_0)
		{
			return string.Equals(P_0.Name, this.A.Name, StringComparison.CurrentCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class aN
	{
		public IslandWindow A;

		public IslandTab A;

		internal void A()
		{
			this.A.B(true);
		}

		internal void A(string P_0)
		{
			this.A.m_A = (this.A, P_0);
			this.A.m_A?.Invoke(P_0);
		}

		internal void A(string P_0, string P_1)
		{
			this.A.m_A?.Invoke(P_0, P_1);
		}

		internal void a(string P_0)
		{
			this.A.m_a?.Invoke(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class an
	{
		public long A;

		public string A;

		internal bool A(global::C.x P_0)
		{
			return P_0.Id == this.A;
		}

		internal bool A(global::C.X P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aO
	{
		public int A;

		public IslandWindow A;

		public string A;

		internal async Task A()
		{
			await Task.Delay(IslandWindow.m_B);
			if (this.A == this.A.m_b && this.A.m_A == CommentsLoad.Loading && this.A.m_aF == this.A)
			{
				this.A.m_A = CommentsLoad.Failed;
				this.A.X();
			}
		}
	}

	[CompilerGenerated]
	private sealed class ao
	{
		public CommentAdded A;

		public CommentRemoved A;

		public string A;

		internal bool A(B P_0)
		{
			return P_0.Nonce == this.A.Nonce;
		}

		internal bool A(StoryComment P_0)
		{
			return P_0.Id == this.A.Comment.Id;
		}

		internal bool a(StoryComment P_0)
		{
			return P_0.Id != this.A.Id;
		}

		internal bool a(B P_0)
		{
			return P_0.Nonce == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aP
	{
		public string A;

		internal bool A(StoryComment P_0)
		{
			return P_0.Uid != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class ap
	{
		public StoryComment A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A.Uid;
		}
	}

	[CompilerGenerated]
	private sealed class aQ
	{
		public HashSet<string> A;

		public IslandWindow A;

		public string A;

		public bool A;

		public Func<CommentRow, bool> A;

		internal bool A(CommentRow P_0)
		{
			return !this.A.Contains(P_0.Key);
		}

		internal void A()
		{
			this.A.m_a?.ScrollToEnd();
		}

		internal bool a(CommentRow P_0)
		{
			return P_0.Uid != this.A;
		}

		internal bool B(CommentRow P_0)
		{
			return this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aq
	{
		public IslandWindow A;

		public B A;

		public string A;

		internal async Task A()
		{
			await Task.Delay(IslandWindow.m_b);
			int num = this.A.m_A.FindIndex((B P_0) => P_0.Nonce == this.A.Nonce);
			if (num >= 0 && this.A.m_aF == this.A)
			{
				List<B> a = this.A.m_A;
				B b = this.A.m_A[num].A();
				b.Failed = true;
				a[num] = b;
				this.A.X();
			}
		}

		internal bool A(B P_0)
		{
			return P_0.Nonce == this.A.Nonce;
		}
	}

	[CompilerGenerated]
	private sealed class aR
	{
		public string A;

		internal bool A(B P_0)
		{
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRj() + P_0.Nonce == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class ar
	{
		public string A;

		internal bool A(B P_0)
		{
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRj() + P_0.Nonce == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aS
	{
		public long A;

		public IslandWindow A;

		public DispatcherTimer A;

		public StoryComment A;

		public string A;

		public ListBoxItem A;

		internal bool A(StoryComment P_0)
		{
			return P_0.Id == this.A;
		}

		internal void A(object? _, EventArgs P_1)
		{
			if (this.A.m_A?.Timer == this.A)
			{
				this.A.z();
			}
		}

		internal void A()
		{
			this.A.z();
			this.A.m_A = new b(this.A, this.A, this.A);
			this.A.Start();
			this.A.X();
			this.A.ag.Focus();
			this.A.aK.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 200.0));
		}

		internal void a(object? _, EventArgs P_1)
		{
			this.A.BeginAnimation(FrameworkElement.MaxHeightProperty, null);
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
			A();
		}
	}

	[CompilerGenerated]
	private sealed class @as
	{
		public global::B.N A;

		internal bool A(global::B.N P_0)
		{
			return P_0.Kind == this.A.Kind;
		}
	}

	[CompilerGenerated]
	private sealed class aT
	{
		public string A;

		internal (BitmapSource Picture, bool NeedsHeif) A()
		{
			return global::A.q.B(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class at
	{
		public global::C.S A;

		internal bool A(FriendInfo P_0)
		{
			return !this.A.a(P_0.Uid);
		}

		internal bool a(FriendInfo P_0)
		{
			return this.A.A(P_0.Uid);
		}
	}

	[CompilerGenerated]
	private sealed class aU
	{
		public IslandWindow A;

		public FriendInfo A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			if (!this.A.m_a.Remove(this.A.Uid))
			{
				this.A.m_a.Add(this.A.Uid);
			}
			this.A.aH();
		}
	}

	[CompilerGenerated]
	private sealed class au
	{
		public global::C.S A;

		internal bool A(FriendInfo P_0)
		{
			if (P_0.HasStatus)
			{
				return !this.A.a(P_0.Uid);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class aV
	{
		public string A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class av
	{
		public FriendInfo A;

		public bool A;

		public IslandWindow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			if (this.A)
			{
				this.A.q(this.A.Uid);
				return;
			}
			this.A.m_F = this.A.Uid;
			this.A.m_A = IslandTab.Friends;
			this.A.cc();
		}
	}

	[CompilerGenerated]
	private sealed class aW
	{
		public string A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aw
	{
		public IslandWindow A;

		public FriendInfo A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.m_F = this.A.Uid;
			this.A.ai();
		}
	}

	[CompilerGenerated]
	private sealed class aX
	{
		public IslandWindow A;

		public System.Windows.Controls.Button A;

		public string A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			ax ax = new ax
			{
				A = this.A.m_F
			};
			if (ax.A == null)
			{
				return;
			}
			if (Motion.Enabled && this.A.RenderTransform is ScaleTransform scaleTransform)
			{
				DoubleAnimation animation = Motion.FromTo(0.9, 1.0, 450.0, Motion.Bounce);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			}
			global::C.S? a = this.A.m_A;
			object obj;
			if ((object)a == null)
			{
				obj = null;
			}
			else
			{
				FriendInfo? friendInfo = a.List.FirstOrDefault(ax.A);
				if ((object)friendInfo == null)
				{
					obj = null;
				}
				else
				{
					string? name = friendInfo.Name;
					obj = ((name != null) ? name.Split(' ')[0] : null);
				}
			}
			if (obj == null)
			{
				obj = global::a.A.Friends_Unnamed;
			}
			string text = (string)obj;
			this.A.A(ax.A, global::a.A.A(global::a.A.Friends_SentTo, text), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRN());
			this.A.aJ();
			this.A.m_B?.Invoke(ax.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class ax
	{
		public string A;

		internal bool A(FriendInfo P_0)
		{
			return P_0.Uid == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aY
	{
		public List<AgentSession> A;

		public Func<string, bool> A;

		internal bool A(string P_0)
		{
			ay ay = new ay
			{
				A = P_0
			};
			return this.A.All(ay.A);
		}
	}

	[CompilerGenerated]
	private sealed class ay
	{
		public string A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class aZ
	{
		public string A;

		internal bool A(AgentSession P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class az
	{
		public int A;

		internal (global::C.M plot, int p, int i) A(global::C.M P_0, int P_1)
		{
			return (plot: P_0, p: this.A, i: P_1);
		}
	}

	[CompilerGenerated]
	private sealed class BA
	{
		public DateTimeOffset A;

		internal double? A(DateTimeOffset? P_0)
		{
			if (P_0.HasValue)
			{
				DateTimeOffset valueOrDefault = P_0.GetValueOrDefault();
				return (this.A - valueOrDefault).TotalMilliseconds;
			}
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class Ba
	{
		public global::C.R A;
	}

	[CompilerGenerated]
	private sealed class BB
	{
		public global::C.m A;

		public Ba A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.A.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class Bb
	{
		public global::C.n A;

		internal bool A(System.Windows.Controls.RadioButton P_0)
		{
			return (int)P_0.Tag == this.A.CupMl;
		}
	}

	[CompilerGenerated]
	private sealed class BC
	{
		public IslandWindow A;

		public int A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.c.Text = this.A.ToString(CultureInfo.InvariantCulture);
		}
	}

	[CompilerGenerated]
	private sealed class Bc
	{
		public IslandWindow A;

		public string A;

		public System.Windows.Controls.Button A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.OnSeedTile(this.A);
		}

		internal void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
		{
			this.A.A(this.A, true);
		}

		internal void a(object P_0, System.Windows.Input.MouseEventArgs P_1)
		{
			this.A.A(this.A, false);
		}
	}

	[CompilerGenerated]
	private sealed class BD
	{
		public IslandWindow A;

		public global::c.G A;

		public string A;

		public bool A;

		public Dictionary<string, string> A;

		public bool a;

		public List<string> A;

		internal bool A(global::c.e P_0)
		{
			return P_0.Id != this.A.m_a;
		}

		internal global::B.r a(global::c.e P_0)
		{
			return new global::B.r(P_0.Id, P_0.Name, IslandWindow.A(P_0), this.A.A(P_0.Id).ToString(CultureInfo.CurrentCulture));
		}

		internal bool A(global::c.F P_0)
		{
			if (!System.IO.Path.GetFileName(P_0.Path).Contains(this.A, StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Path.Contains(this.A, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}

		internal global::B.w a(global::c.F P_0)
		{
			IslandWindow islandWindow = this.A;
			bool num = this.A;
			string folderId = P_0.FolderId;
			string value;
			return islandWindow.A(P_0, num, (folderId != null && this.A.TryGetValue(folderId, out value)) ? value : global::a.A.Bm_Unsorted);
		}

		internal void A()
		{
			this.A.A(this.a, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class Bd
	{
		public IslandWindow A;

		public string A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.OnGroundCard(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class BE
	{
		public string A;

		internal void A(global::C.n P_0)
		{
			P_0.Ground = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class Be
	{
		public Action A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class BF
	{
		public Action A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A();
		}
	}

	[CompilerGenerated]
	private sealed class Bf
	{
		public IslandWindow A;

		public List<string> A;

		internal bool A(global::c.F P_0)
		{
			if (IslandWindow.a(P_0) && !this.A.m_A.ContainsKey(P_0.Path) && this.A.m_A.TryGetValue(P_0.Path, out (bool, string) value))
			{
				return value.Item1;
			}
			return false;
		}

		internal async Task A()
		{
			List<(string, ImageSource)> list = await Task.Run(async delegate
			{
				List<(string Path, ImageSource? Image)> list2 = new List<(string, ImageSource)>();
				foreach (string item2 in this.A)
				{
					List<(string Path, ImageSource? Image)> list3 = list2;
					string item = item2;
					list3.Add((item, await IslandWindow.a(item2)));
				}
				return list2;
			});
			this.A.m_b = false;
			foreach (var (key, value) in list)
			{
				this.A.m_A[key] = value;
			}
			if (this.A.m_a && list.Any(IslandWindow.l.A.A))
			{
				this.A.a();
			}
		}

		internal async Task<List<(string Path, ImageSource Image)>>? a()
		{
			List<(string Path, ImageSource? Image)> list = new List<(string, ImageSource)>();
			foreach (string item2 in this.A)
			{
				List<(string Path, ImageSource? Image)> list2 = list;
				string item = item2;
				list2.Add((item, await IslandWindow.a(item2)));
			}
			return list;
		}
	}

	[CompilerGenerated]
	private sealed class BG
	{
		public Action<string> A;

		public System.Windows.Controls.TextBox A;

		public Action A;

		public Border A;

		public IslandWindow A;

		internal void A(object P_0, TextChangedEventArgs P_1)
		{
			this.A(this.A.Text);
		}

		internal void A(object P_0, System.Windows.Input.KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				this.A();
				P_1.Handled = true;
			}
		}

		internal void A(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			this.A.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
		}

		internal void a(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			this.A.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
		}

		internal void A(object P_0, MouseButtonEventArgs P_1)
		{
			this.A.B(true);
		}
	}

	[CompilerGenerated]
	private sealed class Bg
	{
		public IslandWindow A;

		public string A;

		internal async Task A()
		{
			await Task.Delay(1500);
			if (this.A.m_R == this.A)
			{
				this.A.m_R = null;
				this.A.az();
			}
		}
	}

	[CompilerGenerated]
	private sealed class BH
	{
		public IslandWindow A;

		public string A;

		internal void A()
		{
			this.A.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ara(), this.A);
		}
	}

	[CompilerGenerated]
	private sealed class Bh
	{
		public IslandWindow A;

		public string A;

		internal void A()
		{
			this.A.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abz(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atI() + this.A);
		}
	}

	[CompilerGenerated]
	private sealed class BI
	{
		public IslandWindow A;

		public IncenseRoomRow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.B(this.A.Code, this.A.Name);
		}
	}

	[CompilerGenerated]
	private sealed class Bi
	{
		public IslandWindow A;

		public TextBlock A;

		public System.Windows.Controls.Button A;

		public System.Windows.Controls.TextBox A;

		internal void A(string P_0)
		{
			this.A.m_p = P_0;
			TextBlock textBlock = this.A;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arE());
			textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (this.A != null)
			{
				this.A.IsEnabled = P_0.Trim().Length > 0 && !this.A.m_s;
			}
		}

		internal void A()
		{
			this.A.BD();
		}

		internal void a()
		{
			this.A.A(IncenseScreen.List);
		}

		internal void B()
		{
			this.A.BD();
		}
	}

	[CompilerGenerated]
	private sealed class BJ
	{
		public string A;

		public Bi A;

		internal void A()
		{
			this.A.A.Text = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class Bj
	{
		public IslandWindow A;

		public string A;

		public string a;

		internal void A()
		{
			this.A.B(this.A, a);
		}
	}

	[CompilerGenerated]
	private sealed class BK
	{
		public IslandWindow A;

		public Border A;

		public System.Windows.Controls.Button A;

		public TextBlock A;

		internal void A(string P_0)
		{
			this.A.m_q = P_0;
			this.A.m_a = null;
			if (this.A != null)
			{
				this.A.Visibility = Visibility.Collapsed;
			}
			if (this.A != null)
			{
				this.A.IsEnabled = P_0.Trim().Length > 0 && !this.A.m_s;
			}
			if (this.A != null)
			{
				this.A.A(this.A);
			}
		}

		internal void A()
		{
			this.A.Be();
		}

		internal void a()
		{
			this.A.Be();
		}
	}

	[CompilerGenerated]
	private sealed class Bk
	{
		public IslandWindow A;

		public IncenseRoomSocket A;

		internal void A(RoomMessage P_0)
		{
			BL bL = new BL
			{
				A = this,
				A = P_0
			};
			this.A.Dispatcher.BeginInvoke(new Action(bL.A));
		}

		internal void A(bool P_0)
		{
			Bl bl = new Bl
			{
				A = this,
				A = P_0
			};
			this.A.Dispatcher.BeginInvoke(new Action(bl.A));
		}
	}

	[CompilerGenerated]
	private sealed class BL
	{
		public RoomMessage A;

		public Bk A;

		internal void A()
		{
			if (this.A.A == this.A.A.m_A)
			{
				this.A.A.OnRoomMessage(this.A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Bl
	{
		public bool A;

		public Bk A;

		internal void A()
		{
			if (this.A.A == this.A.A.m_A && this.A.A.m_t == this.A)
			{
				this.A.A.m_t = !this.A;
				this.A.A.H(false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class BM
	{
		public RoomRemoved A;

		internal bool A(IncenseStick P_0)
		{
			return P_0.Uid == this.A.Uid;
		}
	}

	[CompilerGenerated]
	private sealed class Bm
	{
		public IncenseStick A;

		internal bool A(IncenseStick P_0)
		{
			return P_0.Id != this.A.Id;
		}
	}

	[CompilerGenerated]
	private sealed class BN
	{
		public Border A;

		internal void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
		{
			this.A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}

		internal void a(object P_0, System.Windows.Input.MouseEventArgs P_1)
		{
			this.A.Background = System.Windows.Media.Brushes.Transparent;
		}
	}

	[CompilerGenerated]
	private sealed class Bn
	{
		public string A;

		public Border A;

		internal bool A(IncenseStick P_0)
		{
			return P_0.Uid == this.A;
		}

		internal async Task A()
		{
			await Task.Delay(2600);
			this.A.Background = System.Windows.Media.Brushes.Transparent;
			this.A.BorderThickness = new Thickness(0.0);
		}
	}

	[CompilerGenerated]
	private sealed class BO
	{
		public ScrollViewer A;

		public double A;

		public IslandWindow A;

		internal void A(object P_0, RoutedEventArgs P_1)
		{
			this.A.ScrollToVerticalOffset(this.A);
		}

		internal void A()
		{
			this.A.A(IncensePane.Wishes);
		}
	}

	[CompilerGenerated]
	private sealed class Bo
	{
		public IncensePerson A;

		public IslandWindow A;

		internal bool A(IncenseStick P_0)
		{
			if (P_0.Uid == this.A.Uid)
			{
				return IncenseScene.IsBurning(P_0, this.A.IncNow, this.A.m_i);
			}
			return false;
		}

		internal void A()
		{
			this.A.m_t = this.A.Uid;
			this.A.h(false);
		}

		internal void a()
		{
			this.A.m_t = null;
			this.A.h(false);
		}

		internal void B()
		{
			this.A.m(this.A.Uid);
		}
	}

	[CompilerGenerated]
	private sealed class BP
	{
		public bool A;

		public IslandWindow A;

		internal void A()
		{
			this.A.m_U = false;
			this.A.m_a = this.A;
			this.A.BL();
		}
	}

	[CompilerGenerated]
	private sealed class Bp
	{
		public string A;

		internal bool A(IncenseRoomRow P_0)
		{
			return P_0.Code == IncenseCodes.Format(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class BQ
	{
		public CancellationTokenSource A;

		public IslandWindow A;

		public Action<double> A;

		internal void A(double P_0)
		{
			if (this.A == this.A.m_A)
			{
				this.A.m_g = (int)(P_0 * 100.0);
				this.A.BR();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Bq
	{
		public string A;

		internal global::A.P A()
		{
			return global::A.p.A(this.A, default(CancellationToken));
		}
	}

	[CompilerGenerated]
	private sealed class BR
	{
		public IslandWindow A;

		public LanFileService A;

		public List<string> A;

		public Dictionary<string, (LanPeer p, string Lan_Waiting, bool)> A;

		internal bool A(LanPeer P_0)
		{
			return this.A.m_b.Contains(P_0.Id);
		}

		internal Task a(LanPeer P_0)
		{
			return this.A.A(this.A, P_0, this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class Br
	{
		public IslandWindow A;

		public Dictionary<string, (LanPeer, string, bool)> A;

		public LanPeer A;

		internal void A(double P_0)
		{
			IslandWindow islandWindow = this.A;
			Dictionary<string, (LanPeer, string, bool)> sends = this.A;
			string id = this.A.Id;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)(P_0 * 100.0));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
			islandWindow.A(sends, id, defaultInterpolatedStringHandler.ToStringAndClear(), false);
		}
	}

	[CompilerGenerated]
	private sealed class BS
	{
		public ScaleTransform A;

		public IslandWindow A;

		internal void A()
		{
			DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 3.0, TimeSpan.FromMilliseconds(1600L))
			{
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new QuadraticEase
				{
					EasingMode = EasingMode.EaseOut
				}
			});
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			this.A.F.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(1600L))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
		}

		internal void a()
		{
			this.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.F.BeginAnimation(UIElement.OpacityProperty, null);
		}
	}

	[CompilerGenerated]
	private sealed class Bs
	{
		public IslandWindow A;

		public LanFileOffer A;

		public Action A;

		internal void A()
		{
			this.A.Dispatcher.BeginInvoke((Action)delegate
			{
				this.A.m_A.Remove(this.A);
				this.A.m_A?.B(this.A);
			});
		}

		internal void a()
		{
			this.A.m_A.Remove(this.A);
			this.A.m_A?.B(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class BT
	{
		public string A;

		public IslandWindow A;

		internal void A(Task P_0)
		{
			if (this.A == this.A.m_W)
			{
				this.A.m_W = null;
				this.A.cc();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Bt
	{
		public IslandWindow A;

		public double A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.BeginAnimation(IslandWindow.m_A, null);
			this.A.Left = this.A;
		}
	}

	[CompilerGenerated]
	private sealed class BU
	{
		public double A;

		internal bool A((string Name, Rect Area) s)
		{
			if (s.Area.Left <= this.A)
			{
				return this.A < s.Area.Right;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Bu
	{
		public HashSet<string> A;

		public Func<global::c.F, bool> A;

		internal bool A(global::c.F P_0)
		{
			return !this.A.Contains(P_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class BV
	{
		public global::B.L A;

		internal bool A(global::B.L P_0)
		{
			return P_0.Id == this.A.Id;
		}
	}

	private static readonly TimeSpan m_A = TimeSpan.FromSeconds(4L);

	private IReadOnlyList<global::B.L> m_A = Array.Empty<global::B.L>();

	private readonly Queue<global::B.L> m_A = new Queue<global::B.L>();

	private global::B.L? m_A;

	[CompilerGenerated]
	private Action? m_A;

	private const double m_A = 346.0;

	private const double m_a = 40.0;

	private const double m_B = 8.0;

	private static readonly System.Windows.Media.Brush m_A = A(226, 176, 74, byte.MaxValue);

	private static readonly System.Windows.Media.Brush m_a = A(127, 166, 245, 46);

	private static readonly Dictionary<string, System.Windows.Media.Color> m_A = new Dictionary<string, System.Windows.Media.Color>(StringComparer.OrdinalIgnoreCase)
	{
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBZ()] = System.Windows.Media.Color.FromRgb(byte.MaxValue, 69, 58),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aST()] = System.Windows.Media.Color.FromRgb(139, 92, 246),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSt()] = System.Windows.Media.Color.FromRgb(226, 176, 74),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS()] = System.Windows.Media.Color.FromRgb(34, 211, 238),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs()] = System.Windows.Media.Color.FromRgb(34, 211, 238),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSU()] = System.Windows.Media.Color.FromRgb(36, 87, 197),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSu()] = System.Windows.Media.Color.FromRgb(48, 209, 88)
	};

	private static readonly Dictionary<string, string> m_A = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSV()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSU(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSv()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSu(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSW()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBs()
	};

	private const string m_A = "CiiboardBookmarkId";

	private global::c.G? m_A;

	private bool m_A = true;

	private bool m_a;

	private string? m_a;

	private bool m_B;

	private string m_B = string.Empty;

	private readonly HashSet<string> m_A = new HashSet<string>();

	private readonly Dictionary<string, (bool Exists, string Meta)> m_A = new Dictionary<string, (bool, string)>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, ImageSource?> m_A = new Dictionary<string, ImageSource>(StringComparer.OrdinalIgnoreCase);

	private bool m_b;

	private bool m_C;

	private bool m_c;

	private global::B.w? m_A;

	private System.Windows.Point m_A;

	private bool m_D;

	private bool m_d;

	private global::B.X? m_A;

	private FrameworkElement? m_A;

	private DropStrip m_A;

	private int m_A;

	private DispatcherTimer? m_A;

	private ScrollViewer? m_A;

	private DispatcherTimer? m_a;

	[CompilerGenerated]
	private Action? m_a;

	private const long m_A = 350L;

	private (DropStrip Strip, long Since, bool Down) m_A;

	private System.Windows.Point m_a;

	private string? m_b;

	private DateTimeOffset? m_A;

	private static readonly TimeSpan m_a = TimeSpan.FromSeconds(30L);

	private const double m_b = 440.0;

	private const double m_C = 440.0;

	private readonly DispatcherTimer m_B;

	private global::C.y? m_A;

	private global::C.Z? m_A;

	private IslandTab m_A;

	private bool m_E = true;

	private bool m_e;

	private bool m_F = true;

	private bool m_f;

	private long? m_A;

	private string? m_C;

	private global::B.x? m_A;

	private System.Windows.Point m_B;

	private DateTimeOffset m_A;

	private string? m_c = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSm();

	internal static readonly System.Windows.Media.Brush B = A(127, 166, 245);

	internal static readonly System.Windows.Media.Brush b = A(161, 161, 170);

	[CompilerGenerated]
	private Action<string>? m_A;

	[CompilerGenerated]
	private Action<string, string>? m_A;

	[CompilerGenerated]
	private Action<string>? m_a;

	private (IslandTab Tab, string Name)? m_A;

	[CompilerGenerated]
	private Action? m_B;

	[CompilerGenerated]
	private Action<string>? m_B;

	private bool m_G = true;

	[CompilerGenerated]
	private Action? m_b;

	private global::B.P? m_A;

	private bool m_g;

	private global::b.R? m_A;

	private const int m_a = 200;

	private const int m_B = 180;

	private static readonly TimeSpan m_B = TimeSpan.FromSeconds(8L);

	private static readonly TimeSpan m_b = TimeSpan.FromSeconds(10L);

	private static readonly TimeSpan m_C = TimeSpan.FromSeconds(4L);

	private static readonly System.Windows.Media.Brush m_C = a(System.Windows.Media.Color.FromRgb(127, 166, 245));

	private readonly ObservableCollection<CommentRow> m_A = new ObservableCollection<CommentRow>();

	private readonly List<B> m_A = new List<B>();

	private readonly HashSet<long> m_A = new HashSet<long>();

	private readonly Dictionary<string, string> m_a = new Dictionary<string, string>();

	private ScrollViewer? m_a;

	private bool m_H;

	private bool m_h;

	private CommentsLoad m_A;

	private IReadOnlyList<StoryComment>? m_A;

	private int m_b;

	private bool m_I;

	private b? m_A;

	private DateOnly? m_A;

	private int m_C;

	private string? m_D;

	private bool m_i;

	private bool m_J;

	private global::B.m? m_A;

	private readonly List<global::B.N> m_A = new List<global::B.N>();

	private bool m_j;

	private const double m_c = 680.0;

	private const double m_D = 110.0;

	private const double m_d = 12.0;

	private bool m_K;

	private bool m_k;

	private string? m_d;

	private DispatcherTimer? m_b;

	private DateTimeOffset? m_a;

	private string? m_E;

	private bool? m_A;

	private static readonly TimeSpan m_c = TimeSpan.FromMilliseconds(80L);

	private double m_E;

	private bool m_L;

	private bool m_l;

	private bool m_M;

	private string? m_e;

	private readonly HashSet<string> m_a = new HashSet<string>(StringComparer.Ordinal);

	[CompilerGenerated]
	private Action<string, string>? m_a;

	private static readonly TimeSpan m_D = TimeSpan.FromMinutes(1L);

	private global::C.S? m_A;

	private string? m_F;

	private readonly HashSet<string> m_B = new HashSet<string>();

	private DateTimeOffset? m_B;

	private (string To, string Text, string Kind)? m_A;

	private DispatcherTimer? m_C;

	private static readonly TimeSpan m_d = TimeSpan.FromSeconds(8L);

	private static readonly TimeSpan m_E = TimeSpan.FromMilliseconds(2400L);

	private static readonly Geometry m_A = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFz());

	private static readonly Geometry m_a = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSw());

	private (string Text, bool Ok)? m_A;

	private DispatcherTimer? m_c;

	private string m_f = string.Empty;

	private string m_G = string.Empty;

	private DispatcherTimer? m_D;

	[CompilerGenerated]
	private StatusPost m_A;

	[CompilerGenerated]
	private Action<string, string>? m_B;

	[CompilerGenerated]
	private Action<string>? m_b;

	[CompilerGenerated]
	private Action? m_C;

	[CompilerGenerated]
	private Action? m_c;

	[CompilerGenerated]
	private Action<bool>? m_A;

	[CompilerGenerated]
	private Action? m_D;

	internal const double e = 52.0;

	private (string Pet, bool Enabled, string Language) m_A;

	private readonly Dictionary<string, (object From, UIElement Row)> m_A = new Dictionary<string, (object, UIElement)>(StringComparer.Ordinal);

	private static readonly TimeSpan m_e = TimeSpan.FromSeconds(4L);

	private const double m_F = 208.0;

	private const int m_c = 800;

	private const int m_D = 420;

	private static readonly TimeSpan m_F = TimeSpan.FromSeconds(30L);

	private static readonly TimeSpan m_f = TimeSpan.FromSeconds(10L);

	private static readonly TimeSpan m_G = TimeSpan.FromSeconds(60L);

	private static readonly TimeSpan m_g = TimeSpan.FromSeconds(4L);

	private static readonly TimeSpan m_H = TimeSpan.FromMinutes(2L);

	private static readonly int[] m_A = new int[4] { 200, 250, 330, 500 };

	private global::C.R? m_A;

	private DispatcherTimer? m_d;

	private static readonly TimeSpan m_h = TimeSpan.FromMinutes(1L);

	private DispatcherTimer? m_E;

	private DateTimeOffset m_a;

	private DateTimeOffset m_B = DateTimeOffset.UtcNow;

	private readonly Dictionary<string, DateTimeOffset> m_A = new Dictionary<string, DateTimeOffset>(StringComparer.Ordinal);

	private DateTimeOffset m_b;

	private int? m_A;

	private bool m_m;

	private bool m_N;

	private (global::C.m Cup, DateTimeOffset Until)? m_A;

	private DateTimeOffset? m_b;

	private (int Page, int Plot, DateTimeOffset Since)? m_A;

	private readonly global::C.k m_A = new global::C.k();

	private readonly List<System.Windows.Controls.RadioButton> m_A = new List<System.Windows.Controls.RadioButton>();

	private bool m_n;

	private bool m_O;

	private bool m_o;

	private bool m_P;

	private bool m_p;

	private string m_g = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck();

	private bool m_Q;

	private readonly List<System.Windows.Controls.Button> m_A = new List<System.Windows.Controls.Button>();

	private readonly List<System.Windows.Controls.Button> m_a = new List<System.Windows.Controls.Button>();

	private (int Page, int Plot, DateTimeOffset Since, bool Landed)? m_A;

	private WaterPill m_A;

	private DateTimeOffset m_C;

	private DateTimeOffset m_c;

	private global::C.m? m_A;

	private GardenReport m_A;

	private string? m_H;

	private DateTimeOffset? m_C;

	private (bool, bool, int, bool) m_A;

	private bool m_q = true;

	private const string m_h = "M15 6l-6 6 6 6";

	private const string m_I = "M12 5v14M5 12h14";

	private const string m_i = "M10 14a4 4 0 0 0 5.7 0l3-3a4 4 0 0 0-5.7-5.7l-1 1M14 10a4 4 0 0 0-5.7 0l-3 3a4 4 0 0 0 5.7 5.7l1-1";

	private const string m_J = "M8 8h12v12H8zM16 8V5a1 1 0 0 0-1-1H5a1 1 0 0 0-1 1v10a1 1 0 0 0 1 1h3";

	private const string m_j = "M6 6l12 12M18 6L6 18";

	private const string m_K = "M12 3a9 9 0 1 0 0 18 9 9 0 0 0 0-18zM12 8v5M12 16h.01";

	private const string m_k = "M9 6l6 6-6 6";

	private const string m_L = "M5 12h.01M12 12h.01M19 12h.01";

	private const string m_l = "M4 7h16M10 11v6M14 11v6M6 7l1 12a2 2 0 0 0 2 2h6a2 2 0 0 0 2-2l1-12M9 7V4h6v3";

	private const string m_M = "M14 4h4a2 2 0 0 1 2 2v12a2 2 0 0 1-2 2h-4M9 16l-4-4 4-4M5 12h10";

	private const string m_m = "M9 11a3.5 3.5 0 1 0 0-7 3.5 3.5 0 0 0 0 7zM2.5 20a6.5 6.5 0 0 1 13 0M16 11.5h6";

	private const string m_N = "M4.5 13h15l-1.4 5.2a2 2 0 0 1-1.9 1.5H7.8a2 2 0 0 1-1.9-1.5zM9 13V7.5M12 13V5M15 13V8M8 19.7v1.3M16 19.7v1.3";

	private const string m_n = "M12 21.5V10.5M10.2 21.5h3.6M12 8c-1.6-1.4 1.6-2.4 0-4.3";

	private const string m_O = "M5 12.5l4.5 4.5L19 7.5";

	private static readonly System.Windows.Media.Color m_A = System.Windows.Media.Color.FromRgb(127, 166, 245);

	private bool m_R;

	private bool m_r;

	private Uri? m_A;

	private bool m_S;

	private string m_o = string.Empty;

	private IncenseScreen m_A;

	private List<IncenseRoomRow>? m_A;

	private TimeSpan m_I;

	private TimeSpan m_i = TimeSpan.FromMinutes(45L);

	private (string Title, string Name)? m_A;

	private (string Title, string Body)? m_a;

	private DateTimeOffset m_D = DateTimeOffset.MinValue;

	private static readonly TimeSpan m_J = TimeSpan.FromSeconds(60L);

	private string? m_P;

	private int m_d;

	private string m_p = string.Empty;

	private bool m_s;

	private string? m_Q;

	private string m_q = string.Empty;

	private (string Code, string Name, bool Admin)? m_A;

	private string? m_R;

	private string m_r = string.Empty;

	private string m_S = string.Empty;

	private string m_s = string.Empty;

	private string m_T = string.Empty;

	private readonly List<IncenseStick> m_A = new List<IncenseStick>();

	private readonly Dictionary<string, IncensePerson> m_A = new Dictionary<string, IncensePerson>(StringComparer.Ordinal);

	private bool m_T;

	private bool m_t;

	private IncensePane m_A;

	private bool m_U;

	private bool? m_a;

	private string? m_t;

	private DateTimeOffset? m_c;

	private string? m_U;

	private int m_E;

	private IncenseRoomSocket? m_A;

	private DispatcherTimer? m_e;

	private global::C.K? m_A;

	private Grid? m_A;

	private Grid? m_a;

	private Grid? m_B;

	private ScrollViewer? m_B;

	private ScrollViewer? m_b;

	private StackPanel? m_A;

	private System.Windows.Controls.Button? m_A;

	private System.Windows.Controls.TextBox? m_A;

	private TextBlock? m_A;

	private Grid? m_b;

	private TextBlock? m_a;

	private readonly Dictionary<long, (FrameworkElement Row, TextBlock When)> m_A = new Dictionary<long, (FrameworkElement, TextBlock)>();

	private (string Title, string Body, bool Error)? m_a;

	private const int m_e = 30;

	private const double m_f = 660.0;

	private const double m_G = 192.0;

	private const int m_F = 3;

	private static readonly System.Windows.Media.Brush m_c = A(3507556628u);

	private static readonly System.Windows.Media.Brush m_D = A(4279308564u);

	private DispatcherTimer? m_F;

	private (byte[] Png, string File, bool Copied)? m_A;

	private System.Windows.Controls.Button? m_a;

	private System.Windows.Shapes.Path? m_A;

	private Border? m_A;

	private Border? m_a;

	private static readonly System.Windows.Media.Color m_a = System.Windows.Media.Color.FromRgb(58, 111, 224);

	private static readonly TimeSpan m_j = TimeSpan.FromSeconds(2.5);

	private LanFileService? m_A;

	private bool m_u;

	private bool m_V;

	private bool m_v;

	private bool m_W;

	private bool m_w;

	private List<string>? m_A;

	private int m_f;

	private int m_G;

	private string? m_u;

	private int m_g;

	private CancellationTokenSource? m_A;

	private List<string>? m_a;

	private readonly HashSet<string> m_b = new HashSet<string>(StringComparer.Ordinal);

	private Dictionary<string, (LanPeer Peer, string Status, bool Finished)>? m_A;

	private DispatcherTimer? m_f;

	private LanOfferWindow? m_A;

	private readonly List<LanFileOffer> m_A = new List<LanFileOffer>();

	private string? m_V;

	private string m_v = string.Empty;

	private static readonly System.Windows.Media.Brush m_d = A(226, 176, 74, 128);

	private const double m_g = 30.0;

	private static readonly TimeSpan m_K = TimeSpan.FromSeconds(30L);

	private static readonly global::B.G m_A = new global::B.G(Bs(), LocalFiles.ForCurrentUser().PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSX()));

	private DispatcherTimer? m_G;

	private string? m_W;

	private IReadOnlyList<global::B.f>? m_A;

	private int m_H = -2;

	private const double m_H = 60.0;

	private static readonly DependencyProperty m_A = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSx(), typeof(double), typeof(IslandWindow), new PropertyMetadata(0.0, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((IslandWindow)P_0).Left = (double)P_1.NewValue;
	}));

	private double m_h;

	private double? m_A;

	private double? m_a;

	private (string? Name, string Device) m_A;

	private string? m_w;

	[CompilerGenerated]
	private Action<string>? m_C;

	private const double m_I = 0.2;

	private static readonly System.Windows.Media.Brush m_E = bA();

	private readonly global::b.b m_A = new global::b.b();

	private readonly global::B.R m_A = new global::B.R();

	private bool m_X;

	private TimeSpan m_k;

	private readonly global::B.h m_A = new global::B.h();

	private global::b.C m_A;

	private string m_X = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR();

	private bool m_x;

	private TimeSpan m_L;

	private BitmapSource? m_A;

	private bool m_Y;

	private (System.Windows.Media.Color A, System.Windows.Media.Color B) m_A;

	private string m_x = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afL();

	private bool m_y;

	private (System.Windows.Media.Color A, System.Windows.Media.Color B) m_a;

	private (System.Windows.Media.Color A, System.Windows.Media.Color B) m_B;

	private double m_i;

	private readonly Stopwatch m_A = new Stopwatch();

	private DispatcherTimer? m_g;

	private bool m_Z;

	private bool m_z;

	private int m_h;

	private int m_I;

	private int m_i;

	private int m_J;

	private const double m_J = 10.0;

	internal const double j = 32.0;

	internal const double K = 0.8421052631578947;

	internal const double k = 230.0;

	private readonly TranslateTransform m_A = new TranslateTransform();

	private readonly TranslateTransform m_a = new TranslateTransform();

	private bool m_aA;

	private double m_L = E(85);

	private const double m_l = 300.0;

	private static readonly System.Windows.Media.Color m_B = System.Windows.Media.Color.FromRgb(245, 158, 11);

	private global::B.d? m_A;

	private bool m_aa = true;

	private string? m_Y;

	private string? m_y = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSm();

	private NoteEditor? m_A;

	private ReminderWindow? m_A;

	private readonly Dictionary<string, (DateTimeOffset At, string Text)> m_A = new Dictionary<string, (DateTimeOffset, string)>();

	private const double m_M = 40.0;

	private static readonly TimeSpan m_l = TimeSpan.FromSeconds(8L);

	private readonly ObservableCollection<OpenerRow> m_A = new ObservableCollection<OpenerRow>();

	private ScrollViewer? m_C;

	private bool m_aB;

	private bool m_ab;

	private bool m_aC;

	private int m_j;

	private bool m_ac;

	private nint m_A;

	private DateTimeOffset? m_D;

	private bool m_aD;

	private const int m_K = 5;

	private static readonly Geometry m_B = a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSY(), 1.8);

	private static readonly Geometry m_b = a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ca(), 1.8);

	private static readonly Geometry m_C = a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSy(), 2.6);

	private static readonly System.Windows.Media.Brush m_e = A(226, 176, 74, 128);

	private static readonly System.Windows.Media.Brush m_F = A(System.Windows.Media.Color.FromArgb(41, 243, 207, 122), System.Windows.Media.Color.FromArgb(15, 217, 164, 65));

	private bool m_ad;

	private bool m_aE;

	private PersonalCard m_A;

	private string? m_Z;

	private bool m_ae;

	private ImageSource? m_A;

	private string? m_z;

	private string? m_aA;

	private bool m_aF;

	private bool m_af;

	private int m_k;

	private bool m_aG;

	private StorySent m_A;

	private ImageSource? m_a;

	private (string Path, bool Video, ImageSource? Thumb)? m_A;

	private DispatcherTimer? m_H;

	private int m_L;

	private DateTimeOffset? m_d;

	private double m_m;

	[CompilerGenerated]
	private Action<string>? m_c;

	[CompilerGenerated]
	private Action? m_d;

	private static readonly TimeSpan m_M = bK();

	private global::b.g? m_A;

	private DateTimeOffset? m_E;

	private bool m_ag;

	private bool m_aH;

	private bool m_ah = true;

	private bool m_aI = true;

	private string? m_aa;

	private readonly Dictionary<string, global::b.B> m_A = new Dictionary<string, global::b.B>();

	private readonly HashSet<string> m_C = new HashSet<string>();

	[CompilerGenerated]
	private Action<string>? m_D;

	private DateTimeOffset m_d;

	private string m_aB = string.Empty;

	private DispatcherTimer? m_h;

	private static readonly string[] m_A = new string[7]
	{
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dK(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dj(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dL(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dl(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dk(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dM()
	};

	private const string m_ab = "M7,4.5 L7,19.5 L19.5,12 Z";

	private const string m_aC = "M6.5,4.5 L10.5,4.5 L10.5,19.5 L6.5,19.5 Z M13.5,4.5 L17.5,4.5 L17.5,19.5 L13.5,19.5 Z";

	private const string m_ac = "M12,5 A7,7 0 1 1 5.4,9.7 M5,4 L5,9 L10,9";

	private const string m_aD = "M11,5 L6,9 L3,9 L3,15 L6,15 L11,19 Z M22,9 L16,15 M16,9 L22,15";

	private const string m_ad = "M11,5 L6,9 L3,9 L3,15 L6,15 L11,19 Z M15.5,8.5 A5,5 0 0 1 15.5,15.5 M18.5,5.5 A9,9 0 0 1 18.5,18.5";

	[CompilerGenerated]
	private global::C.s? m_A;

	private bool m_ai;

	private PhotoCode? m_A;

	private QrState m_A;

	private int m_l;

	private bool m_aJ;

	private PhotoTrouble m_A;

	private G? m_A;

	private string m_aE = string.Empty;

	private bool m_aj;

	private string? m_ae;

	private int m_M;

	private DispatcherTimer? m_I;

	private ImageSource? m_B;

	private bool m_aK;

	private ImageSource? m_b;

	private bool m_ak;

	private string? m_aF;

	private int m_m;

	private byte[]? m_A;

	private PhotoZoomWindow? m_A;

	private string m_af = string.Empty;

	private string m_aG = string.Empty;

	private string? m_ag;

	private bool m_aL;

	private bool m_al;

	private DispatcherTimer? m_i;

	private readonly Dictionary<string, g> m_A = new Dictionary<string, g>();

	private readonly ScaleTransform m_A = new ScaleTransform(1.0, 1.0, 0.5, 0.5);

	private List<H>? m_A;

	private bool m_aM;

	private bool m_am;

	private bool m_aN;

	private const double m_N = 28.27;

	private int m_N;

	private global::B.z m_A;

	private RecordingPhase m_A;

	private DispatcherTimer? m_J;

	private bool m_an = true;

	private bool m_aO;

	private RecordSetupPanel? m_A;

	[CompilerGenerated]
	private Action? m_E;

	[CompilerGenerated]
	private Action? m_e;

	[CompilerGenerated]
	private Action? m_F;

	[CompilerGenerated]
	private Action? m_f;

	private static readonly TimeSpan m_m = TimeSpan.FromSeconds(3L);

	private static readonly TimeSpan m_N = TimeSpan.FromSeconds(4L);

	private static readonly System.Windows.Media.Brush m_f = new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 209, 88));

	private static readonly System.Windows.Media.Brush m_G = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 159, 10));

	private readonly List<(RemoteApproval Approval, bool Away)> m_A = new List<(RemoteApproval, bool)>();

	private RemoteAskWindow? m_A;

	private string? m_aH;

	[CompilerGenerated]
	private Action<string, bool?>? m_A;

	[CompilerGenerated]
	private Action? m_G;

	private const double m_n = 720.0;

	private static readonly System.Windows.Media.Color m_b = System.Windows.Media.Color.FromRgb(17, 17, 20);

	private static readonly TimeSpan m_n = TimeSpan.FromSeconds(2L);

	private static readonly TimeSpan m_O = TimeSpan.FromMinutes(2L);

	private readonly Canvas m_A = new Canvas
	{
		IsHitTestVisible = false,
		Visibility = Visibility.Collapsed
	};

	private readonly Canvas m_a = new Canvas();

	private readonly System.Windows.Controls.Image m_A = new System.Windows.Controls.Image
	{
		Stretch = Stretch.Fill
	};

	private readonly ScaleTransform m_a = new ScaleTransform();

	private readonly TranslateTransform m_B = new TranslateTransform();

	private readonly System.Windows.Shapes.Rectangle m_A = new System.Windows.Shapes.Rectangle
	{
		Fill = a(IslandWindow.m_b)
	};

	private readonly System.Windows.Shapes.Rectangle m_a = new System.Windows.Shapes.Rectangle
	{
		Height = 64.0
	};

	private readonly Canvas m_B = new Canvas();

	private readonly System.Windows.Controls.Image m_a = new System.Windows.Controls.Image
	{
		Stretch = Stretch.Fill
	};

	private readonly System.Windows.Shapes.Rectangle m_B = new System.Windows.Shapes.Rectangle();

	private readonly System.Windows.Shapes.Rectangle m_b = new System.Windows.Shapes.Rectangle
	{
		Stroke = A(byte.MaxValue, byte.MaxValue, byte.MaxValue, 26),
		StrokeThickness = 1.0,
		IsHitTestVisible = false,
		Visibility = Visibility.Collapsed
	};

	private System.Windows.Media.Brush? m_g;

	private readonly List<(global::B.V Fx, FrameworkElement Element)> m_A = new List<(global::B.V, FrameworkElement)>();

	private readonly ImageDrawing m_A = new ImageDrawing();

	private readonly SolidColorBrush m_A = new SolidColorBrush(IslandWindow.m_b);

	private DrawingBrush? m_A;

	private DrawingBrush? m_a;

	private string m_ah = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();

	private global::B.v? m_A;

	private SkinAnchor m_A;

	private i m_A;

	private (i Pose, double W, double H)? m_A;

	private SkinMotion m_A;

	private DispatcherTimer? m_j;

	private int m_n;

	private bool m_ao;

	private List<(Rect Rect, double Radius)> m_A = new List<(Rect, double)>();

	private (IslandView View, IslandTab Tab)? m_A;

	private const int m_O = 15;

	private static readonly IEasingFunction m_A = A(new SineEase
	{
		EasingMode = EasingMode.EaseInOut
	});

	private static readonly TimeSpan m_o = TimeSpan.FromSeconds(3L);

	private static readonly System.Windows.Media.Brush m_H = A(4281389400u);

	private static readonly System.Windows.Media.Brush m_h = A(3523215359u);

	private static readonly System.Windows.Media.Brush m_I = A(uint.MaxValue);

	private static readonly System.Windows.Media.Brush m_i = A(4278918193u);

	private static readonly System.Windows.Media.Brush m_J = A(uint.MaxValue);

	private DispatcherTimer? m_K;

	private (byte[] Png, string File)? m_A;

	private bool m_aP;

	private readonly global::b.n m_A = new global::b.n();

	private DispatcherTimer? m_k;

	private bool m_ap;

	private int m_o = -1;

	private bool m_aQ = true;

	private bool m_aq;

	private StripPlay m_A = StripPlay.Stopped;

	private DispatcherTimer? m_L;

	private bool m_aR;

	private string? m_aI;

	private string? m_ai;

	private string? m_aJ;

	private const double m_O = 229.0;

	private global::a.W? m_A;

	private IReadOnlyList<string> m_A = Array.Empty<string>();

	private bool m_ar;

	private int m_P = -1;

	private readonly List<(Border Card, Border Art, TextBlock Sub)> m_A = new List<(Border, Border, TextBlock)>();

	private DateTimeOffset? m_e;

	private bool m_aS;

	[CompilerGenerated]
	private Func<string?, IReadOnlyList<string>?, bool, bool>? m_A;

	[CompilerGenerated]
	private Action? m_g;

	private Border? m_B;

	private Grid? m_C;

	private global::b.r? m_A;

	private global::b.S? m_A;

	private (string? Screenshot, string? Record) m_a;

	private bool m_as = true;

	private string? m_aj;

	private int? m_a;

	private bool m_aT;

	[CompilerGenerated]
	private Action? m_H;

	[CompilerGenerated]
	private Action? m_h;

	private ShareClient? m_A;

	private UploadResultWindow? m_A;

	private FileShareWindow? m_A;

	private bool m_at;

	private int m_p;

	private (int Done, int Total)? m_A;

	private bool m_aU;

	private bool m_au;

	private bool m_aV;

	private CancellationTokenSource? m_a;

	private bool m_av;

	private bool m_aW;

	private int m_Q;

	private bool m_aw;

	private string? m_aK;

	private readonly List<SentFile> m_A = new List<SentFile>();

	[CompilerGenerated]
	private readonly Func<Task<Inbox>>? m_A;

	private (string Title, string Size, DateTimeOffset Until)? m_A;

	private DispatcherTimer? m_l;

	private int m_q;

	private static readonly TimeSpan m_P = TimeSpan.FromDays(29);

	private readonly Dictionary<long, global::B.Y> m_A = new Dictionary<long, global::B.Y>();

	[CompilerGenerated]
	private Action<BitmapSource, Action<BitmapSource>>? m_A;

	private HubPanel? m_A;

	private const double m_o = 18.85;

	private PhonePanel? m_A;

	internal const double P = 76.0;

	private static readonly TimeSpan m_p = TimeSpan.FromSeconds(5L);

	private static readonly TimeSpan m_Q = TimeSpan.FromSeconds(30L);

	private static readonly TimeSpan m_q = TimeSpan.FromMinutes(1L);

	private static readonly HttpClient m_A = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(10L)
	};

	private static readonly HttpClient m_a = new HttpClient(AntigravityUsage.CreateHandler())
	{
		Timeout = TimeSpan.FromSeconds(5L)
	};

	private static readonly double m_p = Math.PI * 8.0;

	private AgentUsage? m_A;

	private AgentUsage? m_a;

	private AgentUsage? m_B;

	private DateTimeOffset m_E = DateTimeOffset.MinValue;

	private DateTimeOffset m_e = DateTimeOffset.MinValue;

	private DateTimeOffset m_F = DateTimeOffset.MinValue;

	private bool m_aX;

	private bool m_ax;

	private bool m_aY;

	private string? m_ak;

	private static readonly TimeSpan m_R = TimeSpan.FromSeconds(8L);

	private static readonly TimeSpan m_r = TimeSpan.FromSeconds(4L);

	private static readonly TimeSpan m_S = TimeSpan.FromMinutes(5L);

	private (string Uid, string Name, string? Avatar)? m_a;

	private GardenVisit? m_A;

	private DateTimeOffset m_f;

	private bool m_ay;

	private bool m_aZ;

	private (string Kind, DateTimeOffset Until)? m_A;

	[CompilerGenerated]
	private Action<string>? m_d;

	[CompilerGenerated]
	private Action<string>? m_E;

	private GardenSnapshot? m_A;

	internal static readonly IReadOnlyDictionary<IslandView, (double W, double H, double R)> A = new Dictionary<IslandView, (double, double, double)>
	{
		[IslandView.Bar] = (150.0, 8.0, 4.0),
		[IslandView.Rest] = (184.0, 38.0, 19.0),
		[IslandView.Working] = (290.0, 38.0, 19.0),
		[IslandView.Needs] = (290.0, 38.0, 19.0),
		[IslandView.Done] = (290.0, 38.0, 19.0),
		[IslandView.PhoneAnswer] = (300.0, 38.0, 19.0),
		[IslandView.Music] = (300.0, 38.0, 19.0),
		[IslandView.Expanded] = (640.0, 330.0, 34.0),
		[IslandView.Note] = (540.0, 590.0, 32.0),
		[IslandView.Permission] = (600.0, 236.0, 32.0),
		[IslandView.Question] = (600.0, 300.0, 32.0),
		[IslandView.RecordSetup] = (520.0, 278.0, 32.0),
		[IslandView.Countdown] = (38.0, 38.0, 19.0),
		[IslandView.Recording] = (266.0, 38.0, 19.0),
		[IslandView.Hub] = (600.0, 456.0, 32.0),
		[IslandView.Phone] = (600.0, 278.0, 32.0),
		[IslandView.Drop] = (600.0, 214.0, 32.0),
		[IslandView.Pick] = (480.0, 300.0, 32.0),
		[IslandView.Sending] = (290.0, 38.0, 19.0),
		[IslandView.Sent] = (290.0, 38.0, 19.0),
		[IslandView.Toast] = (270.0, 38.0, 19.0),
		[IslandView.Sticker] = (290.0, 38.0, 19.0),
		[IslandView.FriendPick] = (480.0, 300.0, 32.0),
		[IslandView.Water] = (290.0, 38.0, 19.0),
		[IslandView.EditHeif] = (560.0, 56.0, 28.0)
	};

	internal const double Q = 70.0;

	private static readonly TimeSpan m_s = TimeSpan.FromMilliseconds(700L);

	private const double m_q = 480.0;

	private static readonly TimeSpan m_T = TimeSpan.FromMilliseconds(450L);

	private static readonly TimeSpan m_t = TimeSpan.FromMilliseconds(2200L);

	private const int m_R = 8;

	private static readonly System.Windows.Media.Brush m_j = A(127, 166, 245, byte.MaxValue);

	private static readonly System.Windows.Media.Brush m_K = A(249, 115, 22, byte.MaxValue);

	private static readonly System.Windows.Media.Brush m_k = A(48, 209, 88, byte.MaxValue);

	private static readonly System.Windows.Media.Brush m_L = A(161, 161, 170, byte.MaxValue);

	private static readonly System.Windows.Media.Brush m_l = A(127, 166, 245, 46);

	private static readonly System.Windows.Media.Brush m_M = A(249, 115, 22, 46);

	private static readonly System.Windows.Media.Brush m_m = A(48, 209, 88, 41);

	private static readonly System.Windows.Media.Brush m_N = A(161, 161, 170, 36);

	private static readonly DependencyProperty m_a = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSZ(), typeof(double), typeof(IslandWindow), new PropertyMetadata(4.0, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((IslandWindow)P_0).OnShellRadiusChanged((double)P_1.NewValue);
	}));

	private readonly DispatcherTimer m_M;

	private readonly DispatcherTimer m_m;

	private readonly DispatcherTimer m_N;

	private readonly DispatcherTimer m_n;

	private readonly DispatcherTimer m_O;

	private readonly Dictionary<IslandView, FrameworkElement> m_A;

	private IslandSnapshot m_A = IslandSnapshot.Empty;

	private global::B.g? m_A;

	private BitmapSource? m_a;

	private ImageBrush? m_A;

	private IslandMode m_A;

	private IslandView? m_A;

	private (double W, double H, double R) m_A = IslandWindow.A[IslandView.Bar];

	private double? m_B;

	private string? m_aL;

	private bool m_az;

	private bool m_BA;

	private bool m_Ba;

	private bool m_BB;

	private DateTimeOffset? m_F;

	[CompilerGenerated]
	private Action<string, PermissionReply>? m_A;

	[CompilerGenerated]
	private Action<AgentSession>? m_A;

	[CompilerGenerated]
	private Action<string>? m_e;

	[CompilerGenerated]
	private Action<MediaCommand>? m_A;

	private bool m_Bb;

	private bool m_BC;

	private static readonly TimeSpan m_U = TimeSpan.FromMinutes(1L);

	private DispatcherTimer? m_o;

	private static readonly System.Windows.Media.Color[] m_A = new System.Windows.Media.Color[6]
	{
		System.Windows.Media.Color.FromRgb(127, 166, 245),
		System.Windows.Media.Color.FromRgb(249, 115, 22),
		System.Windows.Media.Color.FromRgb(48, 209, 88),
		System.Windows.Media.Color.FromRgb(byte.MaxValue, 214, 10),
		System.Windows.Media.Color.FromRgb(byte.MaxValue, 107, 154),
		System.Windows.Media.Color.FromRgb(226, 176, 74)
	};

	private bool m_Bc;

	private const int m_r = 2;

	private const int m_S = 3;

	private const int m_s = 4;

	private static readonly TimeSpan m_u = TimeSpan.FromMilliseconds(300L);

	private static readonly TimeSpan m_V = TimeSpan.FromMilliseconds(600L);

	private const double m_R = 3.0;

	private bool m_BD;

	private DispatcherTimer? m_P;

	private bool m_Bd;

	private bool m_BE;

	private bool m_Be;

	private DateTimeOffset m_G;

	private DateTimeOffset? m_f;

	private bool m_BF;

	internal Grid c;

	internal ScaleTransform B;

	internal ScaleTransform b;

	internal Border b;

	internal System.Windows.Shapes.Path a;

	internal System.Windows.Shapes.Path B;

	internal Border C;

	internal DropShadowEffect A;

	internal Canvas b;

	internal Canvas C;

	internal Border c;

	internal ScaleTransform C;

	internal Canvas c;

	internal Grid D;

	internal DockPanel A;

	internal PetView A;

	internal Canvas D;

	internal System.Windows.Controls.Button B;

	internal TextBlock B;

	internal DockPanel a;

	internal AgentLogo A;

	internal Border D;

	internal Border d;

	internal TextBlock b;

	internal System.Windows.Controls.Button b;

	internal PetView a;

	internal TextBlock C;

	internal TextBlock c;

	internal DockPanel B;

	internal AgentLogo a;

	internal Ellipse A;

	internal Grid d;

	internal TextBlock D;

	internal TextBlock d;

	internal DockPanel b;

	internal Border E;

	internal TextBlock E;

	internal Ellipse a;

	internal System.Windows.Shapes.Path b;

	internal TextBlock e;

	internal DockPanel C;

	internal Grid E;

	internal System.Windows.Shapes.Path C;

	internal PetView B;

	internal TextBlock F;

	internal TextBlock f;

	internal Grid e;

	internal Border e;

	internal Border F;

	internal System.Windows.Controls.Button C;

	internal Border f;

	internal TextBlock G;

	internal AgentLogo B;

	internal TextBlock g;

	internal TextBlock H;

	internal Border G;

	internal Border g;

	internal DockPanel c;

	internal Grid F;

	internal Ellipse B;

	internal System.Windows.Shapes.Path c;

	internal ContentControl A;

	internal TextBlock h;

	internal TextBlock I;

	internal DockPanel D;

	internal AvatarView A;

	internal StackPanel a;

	internal Border H;

	internal TextBlock i;

	internal TextBlock J;

	internal TextBlock j;

	internal DockPanel d;

	internal System.Windows.Controls.Image B;

	internal AgentLogo b;

	internal System.Windows.Controls.Button c;

	internal System.Windows.Controls.Button D;

	internal System.Windows.Controls.Button d;

	internal TextBlock K;

	internal TextBlock k;

	internal Grid f;

	internal Ellipse b;

	internal TextBlock L;

	internal DockPanel E;

	internal Ellipse C;

	internal System.Windows.Controls.Button E;

	internal System.Windows.Controls.Button e;

	internal System.Windows.Shapes.Path D;

	internal System.Windows.Controls.Button F;

	internal System.Windows.Shapes.Path d;

	internal System.Windows.Controls.Button f;

	internal System.Windows.Shapes.Path E;

	internal TextBlock l;

	internal DockPanel e;

	internal Ellipse c;

	internal Ellipse D;

	internal TextBlock M;

	internal TextBlock m;

	internal DockPanel F;

	internal Grid G;

	internal Border h;

	internal Ellipse d;

	internal Ellipse E;

	internal Grid g;

	internal System.Windows.Shapes.Path e;

	internal TextBlock N;

	internal System.Windows.Shapes.Path F;

	internal System.Windows.Controls.Button G;

	internal TextBlock n;

	internal Ellipse e;

	internal TextBlock O;

	internal System.Windows.Controls.Button g;

	internal TextBlock o;

	internal TextBlock P;

	internal DockPanel f;

	internal Grid H;

	internal System.Windows.Controls.Button H;

	internal System.Windows.Controls.Button h;

	internal TextBlock p;

	internal TextBlock Q;

	internal TextBlock q;

	internal DockPanel G;

	internal TextBlock R;

	internal TextBlock r;

	internal Viewbox A;

	internal TextBlock S;

	internal Border I;

	internal TextBlock s;

	internal ScrollViewer c;

	internal Grid h;

	internal ColumnDefinition A;

	internal ColumnDefinition a;

	internal ColumnDefinition B;

	internal ColumnDefinition b;

	internal ColumnDefinition C;

	internal ColumnDefinition c;

	internal ColumnDefinition D;

	internal Grid I;

	internal Border i;

	internal System.Windows.Shapes.Rectangle C;

	internal Border J;

	internal PremiumBadge A;

	internal System.Windows.Shapes.Path f;

	internal TextBlock T;

	internal TextBlock t;

	internal Border j;

	internal TextBlock U;

	internal Grid i;

	internal Border K;

	internal System.Windows.Shapes.Rectangle c;

	internal Border k;

	internal PremiumBadge a;

	internal Grid J;

	internal Ellipse F;

	internal TextBlock u;

	internal TextBlock V;

	internal Border L;

	internal TextBlock v;

	internal Grid j;

	internal Border l;

	internal System.Windows.Shapes.Rectangle D;

	internal Border M;

	internal System.Windows.Shapes.Path G;

	internal TextBlock W;

	internal TextBlock w;

	internal Grid K;

	internal Border m;

	internal System.Windows.Shapes.Rectangle d;

	internal Border N;

	internal StackPanel B;

	internal System.Windows.Shapes.Path g;

	internal TextBlock X;

	internal TextBlock x;

	internal Border n;

	internal System.Windows.Shapes.Path H;

	internal TextBlock Y;

	internal Grid k;

	internal Border O;

	internal System.Windows.Shapes.Rectangle E;

	internal Border o;

	internal StackPanel b;

	internal System.Windows.Shapes.Path h;

	internal TextBlock y;

	internal TextBlock Z;

	internal Grid L;

	internal Border P;

	internal System.Windows.Shapes.Rectangle e;

	internal Border p;

	internal StackPanel C;

	internal System.Windows.Shapes.Path I;

	internal TextBlock z;

	internal TextBlock aA;

	internal StackPanel c;

	internal TextBlock aa;

	internal TextBlock aB;

	internal TextBlock ab;

	internal Grid l;

	internal Border Q;

	internal System.Windows.Shapes.Rectangle F;

	internal Grid M;

	internal System.Windows.Shapes.Path i;

	internal TextBlock aC;

	internal TextBlock ac;

	internal DockPanel g;

	internal TextBlock aD;

	internal TextBlock ad;

	internal ScrollViewer D;

	internal Grid m;

	internal Grid N;

	internal Border q;

	internal Border R;

	internal System.Windows.Shapes.Path J;

	internal TextBlock aE;

	internal TextBlock ae;

	internal Border r;

	internal Grid n;

	internal Ellipse f;

	internal Border S;

	internal TextBlock aF;

	internal TextBlock af;

	internal TextBlock aG;

	internal Border s;

	internal TextBlock ag;

	internal ScrollViewer d;

	internal ItemsControl A;

	internal DockPanel H;

	internal TextBlock aH;

	internal TextBlock ah;

	internal System.Windows.Controls.Button I;

	internal System.Windows.Controls.Button i;

	internal StackPanel D;

	internal DockPanel h;

	internal TextBlock aI;

	internal TextBlock ai;

	internal System.Windows.Controls.Button J;

	internal System.Windows.Controls.Button j;

	internal System.Windows.Controls.Button K;

	internal DockPanel I;

	internal TextBlock aJ;

	internal ItemsControl a;

	internal TextBlock aj;

	internal DockPanel i;

	internal AgentLogo C;

	internal Border T;

	internal TextBlock aK;

	internal TextBlock ak;

	internal TextBlock aL;

	internal Border t;

	internal TextBlock al;

	internal DockPanel J;

	internal TextBlock aM;

	internal System.Windows.Controls.Button k;

	internal System.Windows.Controls.Button L;

	internal System.Windows.Controls.Button l;

	internal Border U;

	internal TextBlock am;

	internal DockPanel j;

	internal AgentLogo c;

	internal TextBlock aN;

	internal TextBlock an;

	internal TextBlock aO;

	internal System.Windows.Controls.Button M;

	internal System.Windows.Controls.Button m;

	internal Grid O;

	internal StackPanel d;

	internal ContentControl a;

	internal ContentControl B;

	internal ContentControl b;

	internal ContentControl C;

	internal DockPanel K;

	internal DockPanel k;

	internal System.Windows.Controls.Button N;

	internal System.Windows.Controls.Button n;

	internal System.Windows.Controls.Button O;

	internal System.Windows.Controls.Button o;

	internal ToolsBarButton A;

	internal Popup A;

	internal Border u;

	internal System.Windows.Controls.Button P;

	internal Border V;

	internal StackPanel E;

	internal System.Windows.Controls.RadioButton A;

	internal System.Windows.Controls.RadioButton a;

	internal System.Windows.Controls.RadioButton B;

	internal System.Windows.Controls.RadioButton b;

	internal System.Windows.Controls.RadioButton C;

	internal System.Windows.Controls.RadioButton c;

	internal Grid o;

	internal System.Windows.Controls.RadioButton D;

	internal Border v;

	internal StackPanel e;

	internal System.Windows.Controls.Button p;

	internal System.Windows.Controls.Button Q;

	internal TextBlock ao;

	internal Grid P;

	internal Grid p;

	internal ColumnDefinition d;

	internal DockPanel L;

	internal TextBlock aP;

	internal ScrollViewer E;

	internal StackPanel F;

	internal ItemsControl B;

	internal Border W;

	internal Border w;

	internal System.Windows.Shapes.Path j;

	internal PetView b;

	internal TextBlock ap;

	internal TextBlock aQ;

	internal Border X;

	internal TextBlock aq;

	internal TextBlock aR;

	internal System.Windows.Controls.Button q;

	internal System.Windows.Controls.Button R;

	internal System.Windows.Controls.Button r;

	internal DockPanel l;

	internal TextBlock ar;

	internal TextBlock aS;

	internal ItemsControl b;

	internal DockPanel M;

	internal TextBlock @as;

	internal Grid Q;

	internal StackPanel f;

	internal TranslateTransform b;

	internal TextBlock aT;

	internal StackPanel G;

	internal PetView C;

	internal TextBlock at;

	internal Grid q;

	internal FolderColumn A;

	internal TextBlock aU;

	internal System.Windows.Controls.Button S;

	internal System.Windows.Controls.Button s;

	internal TextBlock au;

	internal ScrollViewer e;

	internal ItemsControl C;

	internal TextBlock aV;

	internal Grid R;

	internal FolderColumn a;

	internal ItemsControl c;

	internal Grid r;

	internal StackPanel g;

	internal System.Windows.Controls.Image b;

	internal TextBlock av;

	internal TextBlock aW;

	internal System.Windows.Controls.Button T;

	internal Border x;

	internal TextBlock aw;

	internal Grid S;

	internal Border Y;

	internal AvatarView a;

	internal System.Windows.Controls.Button t;

	internal Border y;

	internal Border Z;

	internal TextBlock aX;

	internal System.Windows.Controls.Button U;

	internal System.Windows.Controls.Button u;

	internal System.Windows.Controls.Button V;

	internal TextBlock ax;

	internal System.Windows.Controls.Button v;

	internal ContentControl c;

	internal System.Windows.Shapes.Path K;

	internal TextBlock aY;

	internal System.Windows.Controls.TextBox a;

	internal System.Windows.Controls.Button W;

	internal TextBlock ay;

	internal StackPanel H;

	internal DockPanel m;

	internal System.Windows.Controls.Button w;

	internal TextBlock aZ;

	internal TextBlock az;

	internal Border z;

	internal System.Windows.Controls.Button X;

	internal TextBlock BA;

	internal Grid s;

	internal System.Windows.Controls.Button x;

	internal TextBlock Ba;

	internal TextBlock BB;

	internal Border aA;

	internal TextBlock Bb;

	internal Border aa;

	internal System.Windows.Controls.Image C;

	internal Border aB;

	internal TextBlock BC;

	internal Border ab;

	internal TextBlock Bc;

	internal TextBlock BD;

	internal TextBlock Bd;

	internal Border aC;

	internal System.Windows.Shapes.Path k;

	internal TextBlock BE;

	internal Border ac;

	internal Border aD;

	internal System.Windows.Controls.Button Y;

	internal Grid T;

	internal Border ad;

	internal Border aE;

	internal Border ae;

	internal TextBlock Be;

	internal TextBlock BF;

	internal TextBlock Bf;

	internal TextBlock BG;

	internal StackPanel h;

	internal TextBlock Bg;

	internal Border aF;

	internal StackPanel I;

	internal System.Windows.Controls.Button y;

	internal System.Windows.Controls.Button Z;

	internal DockPanel N;

	internal AvatarView B;

	internal Ellipse G;

	internal System.Windows.Controls.Button z;

	internal Grid t;

	internal System.Windows.Controls.Button aA;

	internal TextBlock BH;

	internal Grid U;

	internal System.Windows.Controls.Button aa;

	internal Border af;

	internal System.Windows.Shapes.Path L;

	internal Grid u;

	internal Border aG;

	internal TextBlock Bh;

	internal TextBlock BI;

	internal TextBlock Bi;

	internal Border ag;

	internal TextBlock BJ;

	internal Border aH;

	internal TextBlock Bj;

	internal TextBlock BK;

	internal UniformGrid A;

	internal Grid V;

	internal FolderColumn B;

	internal Border ah;

	internal System.Windows.Controls.Button aB;

	internal System.Windows.Controls.TextBox B;

	internal Run A;

	internal Run a;

	internal ScrollViewer F;

	internal ItemsControl D;

	internal TextBlock Bk;

	internal DockPanel n;

	internal System.Windows.Controls.Button ab;

	internal System.Windows.Controls.Button aC;

	internal System.Windows.Controls.Button ac;

	internal StackPanel i;

	internal TextBlock BL;

	internal AvatarView b;

	internal TextBlock Bl;

	internal TextBlock BM;

	internal Grid v;

	internal StackPanel J;

	internal Grid W;

	internal System.Windows.Controls.Button aD;

	internal StackPanel j;

	internal TextBlock Bm;

	internal System.Windows.Shapes.Path l;

	internal RotateTransform A;

	internal TextBlock BN;

	internal StackPanel K;

	internal TextBlock Bn;

	internal StackPanel k;

	internal TextBlock BO;

	internal System.Windows.Controls.Button ad;

	internal TextBlock Bo;

	internal StackPanel L;

	internal TextBlock BP;

	internal Border aI;

	internal TranslateTransform C;

	internal System.Windows.Controls.Button aE;

	internal TextBlock Bp;

	internal TextBlock BQ;

	internal StackPanel l;

	internal StackPanel M;

	internal TextBlock Bq;

	internal TextBlock BR;

	internal System.Windows.Controls.Button ae;

	internal System.Windows.Controls.ListBox A;

	internal System.Windows.Controls.Button aF;

	internal TextBlock Br;

	internal Border ai;

	internal TranslateTransform c;

	internal Border aJ;

	internal TextBlock BS;

	internal TextBlock Bs;

	internal StackPanel m;

	internal Border aj;

	internal System.Windows.Controls.Button af;

	internal TextBlock BT;

	internal System.Windows.Controls.TextBox b;

	internal DockPanel O;

	internal TextBlock Bt;

	internal TextBlock BU;

	internal StackPanel N;

	internal TextBlock Bu;

	internal StackPanel n;

	internal TextBlock BV;

	internal TextBlock Bv;

	internal System.Windows.Controls.Button aG;

	internal System.Windows.Controls.ListBox a;

	internal Border aK;

	internal System.Windows.Controls.Button ag;

	internal TextBlock BW;

	internal System.Windows.Controls.Button aH;

	internal TextBlock Bw;

	internal TextBlock BX;

	internal System.Windows.Controls.Button ah;

	internal System.Windows.Controls.Image c;

	internal Grid w;

	internal MediaElement A;

	internal Border ak;

	internal System.Windows.Shapes.Path M;

	internal Border aL;

	internal System.Windows.Controls.Button aI;

	internal System.Windows.Shapes.Path m;

	internal TextBlock Bx;

	internal System.Windows.Controls.Button ai;

	internal System.Windows.Shapes.Path N;

	internal Border al;

	internal Border aM;

	internal StackPanel O;

	internal System.Windows.Shapes.Path n;

	internal TextBlock BY;

	internal TextBlock By;

	internal TextBlock BZ;

	internal System.Windows.Controls.Button aJ;

	internal System.Windows.Controls.Button aj;

	internal Grid X;

	internal Grid x;

	internal Border am;

	internal Grid Y;

	internal Border aN;

	internal System.Windows.Controls.Button aK;

	internal TextBlock Bz;

	internal System.Windows.Controls.Button ak;

	internal Grid y;

	internal AvatarView C;

	internal TextBlock bA;

	internal Border an;

	internal System.Windows.Shapes.Path O;

	internal TextBlock ba;

	internal Border aO;

	internal Border ao;

	internal TextBlock bB;

	internal System.Windows.Controls.Button aL;

	internal ScaleTransform c;

	internal System.Windows.Shapes.Path o;

	internal System.Windows.Controls.Button al;

	internal System.Windows.Shapes.Path P;

	internal Border aP;

	internal TextBlock bb;

	internal TextBlock bC;

	internal UniformGrid a;

	internal Grid Z;

	internal System.Windows.Controls.Button aM;

	internal TextBlock bc;

	internal TextBlock bD;

	internal UniformGrid B;

	internal Border ap;

	internal System.Windows.Shapes.Path p;

	internal TextBlock bd;

	internal System.Windows.Controls.Button am;

	internal DockPanel o;

	internal AvatarView c;

	internal TextBlock bE;

	internal TextBlock be;

	internal System.Windows.Controls.Button aN;

	internal TextBlock bF;

	internal Border aQ;

	internal Border aq;

	internal Border aR;

	internal System.Windows.Shapes.Path Q;

	internal TextBlock bf;

	internal TextBlock bG;

	internal TextBlock bg;

	internal TextBlock bH;

	internal System.Windows.Controls.Button an;

	internal TextBlock bh;

	internal Border ar;

	internal System.Windows.Shapes.Path q;

	internal TextBlock bI;

	internal StackPanel o;

	internal System.Windows.Controls.Button aO;

	internal TextBlock bi;

	internal TextBlock bJ;

	internal System.Windows.Controls.Button ao;

	internal Border aS;

	internal TextBlock bj;

	internal TextBlock bK;

	internal TextBlock bk;

	internal TextBlock bL;

	internal System.Windows.Controls.TextBox C;

	internal System.Windows.Controls.TextBox c;

	internal TextBlock bl;

	internal System.Windows.Controls.TextBox D;

	internal TextBlock bM;

	internal UniformGrid b;

	internal System.Windows.Controls.Button aP;

	internal StackPanel P;

	internal TextBlock bm;

	internal TextBlock bN;

	internal Border @as;

	internal Border aT;

	internal Border at;

	internal System.Windows.Shapes.Path R;

	internal TextBlock bn;

	internal TextBlock bO;

	internal System.Windows.Controls.Button ap;

	internal System.Windows.Shapes.Path r;

	internal TextBlock bo;

	internal TextBlock bP;

	internal System.Windows.Controls.Button aQ;

	internal TextBlock bp;

	internal Border aU;

	internal System.Windows.Controls.Button aq;

	internal TextBlock bQ;

	internal TextBlock bq;

	internal TextBlock bR;

	internal StackPanel p;

	internal TextBlock br;

	internal TextBlock bS;

	internal TextBlock bs;

	internal TextBlock bT;

	internal System.Windows.Controls.Button aR;

	internal TextBlock bt;

	internal System.Windows.Controls.Button ar;

	internal TextBlock bU;

	internal Border au;

	internal System.Windows.Controls.Button aS;

	internal TextBlock bu;

	internal TextBlock bV;

	internal StackPanel Q;

	internal Canvas d;

	internal Canvas E;

	internal Canvas e;

	internal StackPanel q;

	internal StickerStage A;

	internal Ellipse g;

	private bool m_Bf;

	private bool BookmarksActive => this.m_A != null;

	private bool BookmarkStripOpen
	{
		get
		{
			if (this.m_at && this.m_D && this.m_d)
			{
				(int, int)? tuple = this.m_A;
				if (!tuple.HasValue)
				{
					return !BookmarksLocked;
				}
			}
			return false;
		}
	}

	private DropStrip StripOpen
	{
		get
		{
			if (!BookmarkStripOpen)
			{
				if (!LanStripOpen)
				{
					if (!PersonalStripOpen)
					{
						if (!ToolsStripOpen)
						{
							return DropStrip.None;
						}
						return DropStrip.Tools;
					}
					return DropStrip.Personal;
				}
				return DropStrip.Lan;
			}
			return DropStrip.Bookmarks;
		}
	}

	private bool BookmarksLocked => this.m_A?.IsFull ?? false;

	private bool BookmarkTyping
	{
		get
		{
			if (this.m_C && Keyboard.FocusedElement is System.Windows.Controls.TextBox descendant)
			{
				return this.P.IsAncestorOf(descendant);
			}
			return false;
		}
	}

	private bool Searching
	{
		get
		{
			if (this.m_B)
			{
				return this.m_B.Trim().Length > 0;
			}
			return false;
		}
	}

	internal bool CaptureSignedIn
	{
		get
		{
			if ((object)this.m_A != null)
			{
				return this.m_A.SignedIn;
			}
			return true;
		}
	}

	private static Geometry BundleGlyph => global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRc());

	private static Geometry AllGlyph => global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRD());

	private static Geometry FolderGlyph => global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRB());

	private bool DetailOpening
	{
		get
		{
			UploadResultWindow? uploadResultWindow = this.m_A;
			if (uploadResultWindow == null || !uploadResultWindow.IsOpening)
			{
				return this.m_A?.IsOpening ?? false;
			}
			return true;
		}
	}

	public bool ScreenshotButtonEnabled
	{
		get
		{
			return this.m_G;
		}
		set
		{
			if (this.m_G != flag)
			{
				this.m_G = flag;
				if (this.m_A != IslandMode.Hidden)
				{
					cc();
				}
			}
		}
	}

	private bool ClipboardActive => this.m_A != null;

	public bool PetEnabled
	{
		get
		{
			return this.m_E;
		}
		set
		{
			if (this.m_E != flag)
			{
				this.m_E = flag;
				this.m_A = IslandMode.Hidden;
				cc();
			}
		}
	}

	private bool MusicListening
	{
		get
		{
			if (this.m_aI)
			{
				return this.m_A?.IsPlaying ?? false;
			}
			return false;
		}
	}

	private bool PetListensOnCard
	{
		get
		{
			if (this.m_E && (object)this.m_A != null)
			{
				return L() == PetMood.Listening;
			}
			return false;
		}
	}

	internal bool NowHasContent
	{
		get
		{
			if (this.m_A.Sessions.Count <= 0 && (object)this.m_A == null)
			{
				return LiveStatuses.Count > 0;
			}
			return true;
		}
	}

	private bool ViewingMine
	{
		get
		{
			if (this.m_aF != null)
			{
				return this.m_aF == this.m_A?.MyUid;
			}
			return false;
		}
	}

	private string DraftKey
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(this.m_aF);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
			defaultInterpolatedStringHandler.AppendFormatted(this.m_D?.ToUnixTimeMilliseconds());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	private bool HeifShowing
	{
		get
		{
			if (this.m_d != null && !this.m_at)
			{
				(int, int)? tuple = this.m_A;
				if (!tuple.HasValue && !LanPicking)
				{
					return !FriendPicking;
				}
			}
			return false;
		}
	}

	private bool SentError
	{
		get
		{
			(string, string, DateTimeOffset)? tuple = this.m_A;
			if (tuple.HasValue)
			{
				DateTimeOffset item = tuple.GetValueOrDefault().Item3;
				DateTimeOffset? dateTimeOffset = this.m_a;
				return item == dateTimeOffset;
			}
			return false;
		}
	}

	private bool EditZoneShown
	{
		get
		{
			if (this.m_at && this.m_K && !this.m_aR)
			{
				return !ToolsZoneShown;
			}
			return false;
		}
	}

	private int DropZoneCount => ((!this.m_at || this.m_u) ? 1 : 0) + ((this.m_at && this.m_V && LanAvailable) ? 1 : 0) + ((this.m_at && this.m_l) ? 1 : 0) + (PersonalZoneShown ? 1 : 0) + (ToolsZoneShown ? 1 : 0) + ((this.m_A != null && (!this.m_at || this.m_D)) ? 1 : 0) + (EditZoneShown ? 1 : 0);

	private double DropWidth
	{
		get
		{
			if (DropZoneCount < 6)
			{
				if (DropZoneCount < 5)
				{
					return IslandWindow.A[IslandView.Drop].W;
				}
				return 680.0;
			}
			return 760.0;
		}
	}

	private bool EdgeWanted
	{
		get
		{
			if (!this.m_aA && this.m_A == IslandView.Expanded && this.m_A != IslandMode.Hidden && (object)bz() != null && (object)this.m_A != null && global::b.D.a(this.m_X) != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl())
			{
				return !Cc();
			}
			return false;
		}
	}

	private bool EdgeHoldsSkin
	{
		get
		{
			if (EdgeWanted)
			{
				return !this.m_A.Settled;
			}
			return false;
		}
	}

	private bool FriendsReady
	{
		get
		{
			global::C.S s = this.m_A;
			if ((object)s != null && s.SignedIn && s.Connected)
			{
				return s.List.Count > 0;
			}
			return false;
		}
	}

	private bool FriendPicking
	{
		get
		{
			if (this.m_e == null)
			{
				return this.m_aJ != null;
			}
			return true;
		}
	}

	private IReadOnlyList<FriendInfo> Pickable
	{
		get
		{
			global::C.S A = this.m_A;
			if ((object)A == null)
			{
				return new List<FriendInfo>();
			}
			return (from P_0 in A.List
				where !A.a(P_0.Uid)
				orderby A.A(P_0.Uid) descending
				select P_0).ToList();
		}
	}

	internal StatusPost Post
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = statusPost;
		}
	}

	private bool FriendsAvailable => (object)this.m_A != null;

	private IReadOnlyList<FriendInfo> LiveStatuses
	{
		get
		{
			global::C.S A = this.m_A;
			if ((object)A == null || !A.SignedIn)
			{
				return new List<FriendInfo>();
			}
			return (from P_0 in A.List
				where P_0.HasStatus && !A.a(P_0.Uid)
				orderby P_0.StatusAt descending
				select P_0).ToList();
		}
	}

	private bool NowFriendsShown
	{
		get
		{
			if (this.m_A == IslandTab.Now)
			{
				return LiveStatuses.Count > 0;
			}
			return false;
		}
	}

	private bool GardenAvailable
	{
		get
		{
			global::C.R r = this.m_A;
			if (r == null || (r.Data.SetUp && !r.Settings.Enabled))
			{
				return Visiting;
			}
			return true;
		}
	}

	private bool WaterShowing => this.m_A != WaterPill.None;

	private bool GardenWaiting
	{
		get
		{
			global::C.R r = this.m_A;
			if (r != null && r.Active)
			{
				return global::C.o.a(r.Data);
			}
			return false;
		}
	}

	public bool IncenseEnabled
	{
		set
		{
			this.m_R = flag;
			if (this.m_A != IslandMode.Hidden)
			{
				cc();
			}
		}
	}

	public Uri? ShareOrigin
	{
		set
		{
			this.m_A = uri;
		}
	}

	private bool IncenseAvailable
	{
		get
		{
			if (!this.m_r)
			{
				if (this.m_R && this.m_A != null && (object)this.m_A != null)
				{
					return this.m_A?.SignedIn ?? false;
				}
				return false;
			}
			return true;
		}
	}

	private DateTimeOffset IncNow => DateTimeOffset.UtcNow + this.m_I;

	private Style IncScrollStyle => (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRw());

	public LanFileService? LanFiles
	{
		set
		{
			this.m_A = lanFileService;
		}
	}

	internal LanOfferWindow? OfferCard => this.m_A;

	private IReadOnlyList<LanPeer> Peers => this.m_A?.Peers ?? Array.Empty<LanPeer>();

	private bool LanAvailable => Peers.Count > 0;

	private bool LanPicking => this.m_A != null;

	private bool LanStripOpen
	{
		get
		{
			if (this.m_at && this.m_V && LanAvailable && this.m_W && !this.m_d)
			{
				(int, int)? tuple = this.m_A;
				if (!tuple.HasValue && !this.m_au)
				{
					return !TextTooLong;
				}
			}
			return false;
		}
	}

	private bool UserCardOpen
	{
		get
		{
			UploadResultWindow? uploadResultWindow = this.m_A;
			if (uploadResultWindow == null || !uploadResultWindow.IsOpen)
			{
				FileShareWindow? fileShareWindow = this.m_A;
				if ((fileShareWindow == null || !fileShareWindow.IsOpen) && !NoteOpen && !HubOpen)
				{
					return PhoneOpen;
				}
			}
			return true;
		}
	}

	private bool CloudLocked
	{
		get
		{
			if (this.m_at && (this.m_aU || this.m_aV))
			{
				(int, int)? tuple = this.m_A;
				return !tuple.HasValue;
			}
			return false;
		}
	}

	public string? ScreenName
	{
		get
		{
			return this.m_w;
		}
		set
		{
			this.m_w = text;
			this.m_h = 0.0;
			if (base.IsLoaded)
			{
				Bu();
				CN();
			}
		}
	}

	private Screen IslandScreen => Screen.AllScreens.FirstOrDefault((Screen P_0) => P_0.DeviceName == this.m_w) ?? Screen.PrimaryScreen ?? Screen.AllScreens[0];

	private Rect WorkArea => A(IslandScreen.WorkingArea);

	public ICompanionLog? Log
	{
		get
		{
			return this.m_A.Log;
		}
		init
		{
			this.m_A.Log = log;
		}
	}

	public string MusicTheme
	{
		get
		{
			return this.m_X;
		}
		set
		{
			this.m_X = text;
			Bw();
		}
	}

	public string MusicColorSource
	{
		get
		{
			return this.m_x;
		}
		set
		{
			this.m_x = text;
			Bw();
		}
	}

	public bool Notch
	{
		get
		{
			return this.m_aA;
		}
		set
		{
			if (this.m_aA != flag)
			{
				this.m_aA = flag;
				ba();
				if (base.IsLoaded)
				{
					Bu();
				}
				CN();
				cJ();
				System.Windows.Shapes.Path path = this.a;
				Visibility visibility = (this.B.Visibility = p(flag));
				path.Visibility = visibility;
				J(false);
				OnShellRadiusChanged(ShellRadius);
				if (base.IsVisible)
				{
					cc();
				}
			}
		}
	}

	public double Scale
	{
		get
		{
			return this.b.ScaleX;
		}
		set
		{
			this.m_L = num;
			J(false);
			ba();
			CN();
		}
	}

	private static double PillHeight => IslandWindow.A[IslandView.Rest].H;

	private bool NotesActive => this.m_A != null;

	internal NoteEditor? NoteCard => this.m_A;

	internal ReminderWindow? ReminderCard => this.m_A;

	private bool OtherCardOpen
	{
		get
		{
			if (!UserCardOpen)
			{
				return this.m_A?.IsOpen ?? false;
			}
			return true;
		}
	}

	private bool NoteOpen => this.m_A?.IsOpen ?? false;

	private bool NoteHasChanges => this.m_A?.IsDirty ?? false;

	private double NoteExtraHeight
	{
		get
		{
			NoteEditor? noteEditor = this.m_A;
			if (noteEditor == null || !noteEditor.HasPictures)
			{
				return 0.0;
			}
			return 70.0;
		}
	}

	private bool PersonalSignedIn => this.m_A?.SignedIn ?? false;

	private bool PhoneReady
	{
		get
		{
			global::C.S s = this.m_A;
			if ((object)s != null && s.SignedIn && s.Connected)
			{
				return s.Phone;
			}
			return false;
		}
	}

	private bool PersonalZoneShown
	{
		get
		{
			if (this.m_at)
			{
				return this.m_ad;
			}
			return false;
		}
	}

	private bool PersonalStripOpen
	{
		get
		{
			if (PersonalZoneShown && this.m_aE && PersonalSignedIn)
			{
				(int, int)? tuple = this.m_A;
				if (!tuple.HasValue)
				{
					return !TextTooLong;
				}
			}
			return false;
		}
	}

	private bool StoryOffered
	{
		get
		{
			if (!this.m_aR)
			{
				return this.m_Z != null;
			}
			return false;
		}
	}

	private bool StoryLocked
	{
		get
		{
			if (this.m_aA == null)
			{
				return this.m_aF;
			}
			return true;
		}
	}

	private double? SentWide
	{
		get
		{
			(string, string, DateTimeOffset)? tuple = this.m_A;
			if (tuple.HasValue)
			{
				DateTimeOffset item = tuple.GetValueOrDefault().Item3;
				DateTimeOffset? dateTimeOffset = this.m_d;
				if (item == dateTimeOffset)
				{
					return this.m_m;
				}
			}
			return null;
		}
	}

	private System.Windows.Media.Brush WhyInk
	{
		get
		{
			if (!(TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: { R: <128 } }))
			{
				return A(180, 83, 9, byte.MaxValue);
			}
			return A(byte.MaxValue, 159, 10, byte.MaxValue);
		}
	}

	public bool PetRoamEnabled
	{
		get
		{
			return this.m_ah;
		}
		set
		{
			if (this.m_ah != flag)
			{
				this.m_ah = flag;
				if (this.m_A != IslandMode.Hidden)
				{
					bl();
				}
			}
		}
	}

	public bool PetMusicEnabled
	{
		get
		{
			return this.m_aI;
		}
		set
		{
			if (this.m_aI != flag)
			{
				this.m_aI = flag;
				if (this.m_A != IslandMode.Hidden)
				{
					bl();
				}
			}
		}
	}

	private int LivePhoneCount => this.m_A.Sessions.Count(delegate(AgentSession P_0)
	{
		PhoneAgentInfo phone = P_0.Phone;
		return (object)phone != null && phone.End == null;
	});

	private bool PhoneAnswerShowing => DateTimeOffset.UtcNow < this.m_d;

	internal global::C.s? Photos
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = s;
		}
	}

	private bool Premium => this.m_A?.Premium ?? false;

	private bool PhotoPaneShown
	{
		get
		{
			if (this.m_ai && this.m_A == IslandView.Expanded)
			{
				return this.m_A == IslandTab.Friends;
			}
			return false;
		}
	}

	public bool RecordButtonEnabled
	{
		get
		{
			return this.m_an;
		}
		set
		{
			if (this.m_an != flag)
			{
				this.m_an = flag;
				if (this.m_A != IslandMode.Hidden)
				{
					cc();
				}
			}
		}
	}

	public string Skin
	{
		get
		{
			return this.m_ah;
		}
		set
		{
			this.m_ah = text;
			if (base.IsVisible)
			{
				CA();
			}
		}
	}

	private bool CanSnapshot
	{
		get
		{
			if (!Visiting)
			{
				return this.m_A?.Data.SetUp ?? false;
			}
			return CY() == VisitView.Shown;
		}
	}

	private bool StickerShowing => (object)this.m_A.Current != null;

	public bool StripLyricsEnabled
	{
		get
		{
			return this.m_aQ;
		}
		set
		{
			this.m_aQ = flag;
			Cn();
		}
	}

	private bool StripDim
	{
		get
		{
			IslandView? islandView = this.m_A;
			if (islandView.HasValue)
			{
				IslandView valueOrDefault = islandView.GetValueOrDefault();
				return !A(valueOrDefault);
			}
			return false;
		}
	}

	private bool TextTooLong
	{
		get
		{
			if (this.m_at && this.m_aR)
			{
				string text = this.m_aI;
				if (text != null)
				{
					return text.Length > 10000;
				}
				return false;
			}
			return false;
		}
	}

	private bool ToolsNotice
	{
		get
		{
			(string, string, DateTimeOffset)? tuple = this.m_A;
			if (tuple.HasValue)
			{
				DateTimeOffset item = tuple.GetValueOrDefault().Item3;
				DateTimeOffset? dateTimeOffset = this.m_e;
				return item == dateTimeOffset;
			}
			return false;
		}
	}

	private bool ToolsZoneShown
	{
		get
		{
			if (this.m_at && !this.m_aR)
			{
				return (object)this.m_A != null;
			}
			return false;
		}
	}

	private bool ToolsStripOpen
	{
		get
		{
			if (ToolsZoneShown && this.m_ar)
			{
				(int, int)? tuple = this.m_A;
				return !tuple.HasValue;
			}
			return false;
		}
	}

	private bool ToolsMenuOpen => this.A.IsOpen;

	private bool PointerOnToolsMenu
	{
		get
		{
			if (ToolsMenuOpen)
			{
				return this.m_C?.IsMouseOver ?? false;
			}
			return false;
		}
	}

	private bool Strip => a(this.m_aA, this.m_as);

	public bool TopBarEnabled
	{
		get
		{
			return this.m_as;
		}
		set
		{
			if (this.m_as != flag)
			{
				this.m_as = flag;
				CN();
				cJ();
			}
		}
	}

	private double RowTop
	{
		get
		{
			System.Drawing.Rectangle? rectangle = this.m_A?.Reserved;
			if (rectangle.HasValue)
			{
				System.Drawing.Rectangle valueOrDefault = rectangle.GetValueOrDefault();
				if (IslandScreen.Bounds.Contains(valueOrDefault.Location))
				{
					return A(valueOrDefault).Top;
				}
			}
			return WorkArea.Top;
		}
	}

	public ShareClient? Share
	{
		set
		{
			this.m_A = shareClient;
			if (this.m_A != IslandMode.Hidden)
			{
				cc();
			}
		}
	}

	public Func<Task<Inbox>>? OpenInbox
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

	private bool Uploading
	{
		get
		{
			if (!this.m_at)
			{
				(int, int)? tuple = this.m_A;
				if (!tuple.HasValue && !LanPicking && !FriendPicking && !SentShowing)
				{
					return HeifShowing;
				}
			}
			return true;
		}
	}

	private bool SentShowing
	{
		get
		{
			(string, string, DateTimeOffset)? tuple = this.m_A;
			if (tuple.HasValue)
			{
				(string, string, DateTimeOffset) valueOrDefault = tuple.GetValueOrDefault();
				if (DateTimeOffset.UtcNow < valueOrDefault.Item3 && !this.m_at)
				{
					(int, int)? tuple2 = this.m_A;
					if (!tuple2.HasValue)
					{
						return !LanPicking;
					}
				}
			}
			return false;
		}
	}

	public Action<BitmapSource, Action<BitmapSource>>? PictureEditor
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = value;
		}
	}

	private bool HubOpen => this.m_A?.IsOpen ?? false;

	private bool PhoneOpen => this.m_A?.IsOpen ?? false;

	private IReadOnlyList<AgentUsage> Usage => new AgentUsage[3] { this.m_A, this.m_a, this.m_B }.OfType<AgentUsage>().ToList();

	private bool UsageShown
	{
		get
		{
			if (this.m_A == IslandTab.Now)
			{
				return Usage.Count > 0;
			}
			return false;
		}
	}

	private bool Visiting
	{
		get
		{
			(string, string, string)? tuple = this.m_a;
			return tuple.HasValue;
		}
	}

	private string VisitFirstName
	{
		get
		{
			ref(string Uid, string Name, string? Avatar)? reference = ref this.m_a;
			return (reference.HasValue ? reference.GetValueOrDefault().Name.Split(' ')[0] : null) ?? string.Empty;
		}
	}

	internal string? PerfViewName
	{
		get
		{
			IslandView? islandView = this.m_A;
			if (islandView.HasValue)
			{
				IslandView valueOrDefault = islandView.GetValueOrDefault();
				return this.m_A[valueOrDefault].Name;
			}
			return null;
		}
	}

	private double ShellRadius
	{
		get
		{
			return (double)GetValue(IslandWindow.m_a);
		}
		set
		{
			SetValue(IslandWindow.m_a, num);
		}
	}

	public bool ShowInCapture
	{
		get
		{
			return this.m_Bb;
		}
		set
		{
			this.m_Bb = flag;
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				global::b.f.A(handle, !flag);
			}
			Cn();
		}
	}

	private bool ToastShowing
	{
		get
		{
			DateTimeOffset? dateTimeOffset = this.m_F;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				return DateTimeOffset.UtcNow < valueOrDefault;
			}
			return false;
		}
	}

	public bool IsOpen => this.m_A == IslandView.Expanded;

	private bool PointerOnIsland
	{
		get
		{
			if (!this.c.IsMouseOver && !this.b.IsMouseOver)
			{
				return PointerOnToolsMenu;
			}
			return true;
		}
	}

	private bool StickyView
	{
		get
		{
			switch (this.m_A)
			{
			case IslandView.Note:
			case IslandView.Hub:
			case IslandView.Phone:
			case IslandView.Pick:
				return true;
			default:
				return false;
			}
		}
	}

	public bool YieldEnabled
	{
		get
		{
			return this.m_Bd;
		}
		set
		{
			if (this.m_Bd != flag)
			{
				this.m_Bd = flag;
				cJ();
			}
		}
	}

	private bool Yielding => B(this.m_Bd, Strip);

	private bool AgentWorking => this.m_A.Sessions.Any((AgentSession P_0) => P_0.State == AgentSessionState.Working);

	private bool Shown
	{
		get
		{
			if (!(DateTimeOffset.UtcNow < this.m_G) && !this.m_Be && !this.m_az && !this.m_BB && !this.m_BA && !this.m_f)
			{
				global::B.m? obj = this.m_A;
				if ((obj == null || !obj.IsPlaying) && !OtherCardOpen)
				{
					return DetailOpening;
				}
			}
			return true;
		}
	}

	public event Action? BatterySettingsRequested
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

	public event Action? PremiumRequested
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

	public event Action<string>? FolderCreateRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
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
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, string>? FolderRenameRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string, string> action = this.m_A;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string> action = this.m_A;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? FolderDeleteRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? ScreenshotRequested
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

	public event Action<string>? ActivityCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_B;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_B;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? SettingsRequested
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

	public event Action<string, string>? FriendFileSendRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string, string> action = this.m_a;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string> action = this.m_a;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, string>? StickerSendRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string, string> action = this.m_B;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string> action = this.m_B;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? StatusRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_b;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_b;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? FriendsSettingsRequested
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

	public event Action? InviteRequested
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

	public event Action<bool>? FriendsWatched
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? StatusesSeen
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

	public event Action<string>? ScreenChosen
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_C;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_C;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? PhoneFileSendRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_c;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_c;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_c, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? AccountRequested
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

	public event Action<string>? PhoneAgentStopRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_D;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_D;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_D, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? RecordingStopRequested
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

	public event Action? RecordingPauseToggled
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

	public event Action? CountdownCancelled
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

	public event Action? RecordRequested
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

	public event Action<string, bool?>? RemoteApprovalAnswered
	{
		[CompilerGenerated]
		add
		{
			Action<string, bool?> action = this.m_A;
			Action<string, bool?> action2;
			do
			{
				action2 = action;
				Action<string, bool?> value2 = (Action<string, bool?>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, bool?> action = this.m_A;
			Action<string, bool?> action2;
			do
			{
				action2 = action;
				Action<string, bool?> value2 = (Action<string, bool?>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? RemoteSettingsRequested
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

	public event Func<string?, IReadOnlyList<string>?, bool, bool>? ToolsRequested
	{
		[CompilerGenerated]
		add
		{
			Func<string, IReadOnlyList<string>, bool, bool> func = this.m_A;
			Func<string, IReadOnlyList<string>, bool, bool> func2;
			do
			{
				func2 = func;
				Func<string, IReadOnlyList<string>, bool, bool> value2 = (Func<string, IReadOnlyList<string>, bool, bool>)Delegate.Combine(func2, value);
				func = Interlocked.CompareExchange(ref this.m_A, value2, func2);
			}
			while ((object)func != func2);
		}
		[CompilerGenerated]
		remove
		{
			Func<string, IReadOnlyList<string>, bool, bool> func = this.m_A;
			Func<string, IReadOnlyList<string>, bool, bool> func2;
			do
			{
				func2 = func;
				Func<string, IReadOnlyList<string>, bool, bool> value2 = (Func<string, IReadOnlyList<string>, bool, bool>)Delegate.Remove(func2, value);
				func = Interlocked.CompareExchange(ref this.m_A, value2, func2);
			}
			while ((object)func != func2);
		}
	}

	public event Action? ToolsWindowRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_g;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_g, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_g;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_g, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? UpdateRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_H;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_H, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_H;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_H, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? UpdateDismissed
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_h;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_h, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_h;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_h, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? GardenVisitRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_d;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_d;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_d, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? NudgeRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_E;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_E, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_E;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_E, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, PermissionReply>? DecisionMade
	{
		[CompilerGenerated]
		add
		{
			Action<string, PermissionReply> action = this.m_A;
			Action<string, PermissionReply> action2;
			do
			{
				action2 = action;
				Action<string, PermissionReply> value2 = (Action<string, PermissionReply>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, PermissionReply> action = this.m_A;
			Action<string, PermissionReply> action2;
			do
			{
				action2 = action;
				Action<string, PermissionReply> value2 = (Action<string, PermissionReply>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<AgentSession>? SessionActivated
	{
		[CompilerGenerated]
		add
		{
			Action<AgentSession> action = this.m_A;
			Action<AgentSession> action2;
			do
			{
				action2 = action;
				Action<AgentSession> value2 = (Action<AgentSession>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AgentSession> action = this.m_A;
			Action<AgentSession> action2;
			do
			{
				action2 = action;
				Action<AgentSession> value2 = (Action<AgentSession>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? SessionDismissed
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_e;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_e, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_e;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_e, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<MediaCommand>? MediaCommandRequested
	{
		[CompilerGenerated]
		add
		{
			Action<MediaCommand> action = this.m_A;
			Action<MediaCommand> action2;
			do
			{
				action2 = action;
				Action<MediaCommand> value2 = (Action<MediaCommand>)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MediaCommand> action = this.m_A;
			Action<MediaCommand> action2;
			do
			{
				action2 = action;
				Action<MediaCommand> value2 = (Action<MediaCommand>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void A(IReadOnlyList<global::B.L> P_0)
	{
		this.m_A = P_0;
		Cn();
	}

	public void A(global::B.L P_0)
	{
		this.m_A.Enqueue(P_0);
		c();
	}

	private void c()
	{
		if (this.m_A.Count != 0 && !this.m_Ba && !ToastShowing && Strip)
		{
			global::B.L A = this.m_A.Dequeue();
			global::B.L l = this.m_A.FirstOrDefault((global::B.L P_0) => P_0.Id == A.Id);
			if ((object)l == null || !l.Low)
			{
				c();
				return;
			}
			bool flag = !(TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: var color }) || !(global::b.W.A(System.Drawing.Color.FromArgb(color.R, color.G, color.B)) > 0.5);
			System.Windows.Media.Color color2 = ((TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()) is SolidColorBrush { Color: var color3 }) ? color3 : Colors.White);
			string text = global::B.k.A(l) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx();
			this.A(ToastKind.Copied, l.Name, text, null, IslandWindow.m_A);
			this.m_A = l;
			Ellipse ellipse = this.B;
			Visibility visibility = (this.c.Visibility = Visibility.Collapsed);
			ellipse.Visibility = visibility;
			this.A.Content = global::B.k.A(l, 22.0, color2, flag);
			this.A.Visibility = Visibility.Visible;
			this.I.Foreground = new SolidColorBrush(global::B.k.B(flag));
			AutomationProperties.SetName(this.c, global::a.A.A(global::a.A.Battery_LowAria, l.Name, global::B.k.A(l)));
		}
	}

	private static void D()
	{
		try
		{
			Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqZ())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
	}

	public void A(global::c.G P_0)
	{
		global::c.G g = this.m_A;
		if (g != null)
		{
			g.Changed -= OnBookmarksChanged;
		}
		this.m_A = P_0;
		this.m_A = true;
		P_0.Changed += OnBookmarksChanged;
		cc();
	}

	private void OnBookmarksChanged()
	{
		this.m_A = true;
		if (this.m_A == IslandMode.Expanded)
		{
			cc();
		}
	}

	private void d()
	{
		this.b.Content = global::a.A.Island_Tab_Bookmarks;
		this.C.Content = global::a.A.Nav_Friends;
		this.B.Tag = global::a.A.Bm_Search;
		this.aB.ToolTip = global::a.A.Bm_Search;
		AutomationProperties.SetName(this.aB, global::a.A.Bm_Search);
		AutomationProperties.SetName(this.B, global::a.A.Bm_Search);
		this.z.Text = global::a.A.Bm_Zone;
		this.aA.Text = global::a.A.Bm_ZoneHint;
		this.aa.Text = global::a.A.Bm_ZoneFull;
		this.aB.Text = global::a.A.A(global::a.A.Bm_ZoneFullHint, 100);
		TextBlock textBlock = this.ab;
		TextBlock textBlock2 = this.U;
		string text = (this.v.Text = global::a.A.Bm_Upgrade);
		string text2 = (textBlock2.Text = text);
		textBlock.Text = text2;
		this.ad.Text = global::a.A.Bm_DropOnFolder;
		this.m_A = true;
	}

	private void A(bool P_0)
	{
		if (!P_0)
		{
			if (this.m_a)
			{
				E();
			}
			this.m_a = false;
			return;
		}
		bool flag = !this.m_a;
		this.m_a = true;
		if (flag)
		{
			this.m_A.Clear();
			this.m_A.Clear();
		}
		if (flag || this.m_A)
		{
			a(flag);
		}
	}

	private void E()
	{
		this.B.A();
		G();
		B(false);
		this.m_A = true;
	}

	private void a(bool P_0 = false)
	{
		global::c.G A = this.m_A;
		if (A != null)
		{
			this.m_A = false;
			if (this.m_a != null && A.Folders.All((global::c.e e) => e.Id != this.m_a))
			{
				this.m_a = null;
			}
			bool flag = global::C.e.MaxBookmarks.HasValue;
			int count = A.Count;
			bool isFull = A.IsFull;
			bool foldersFull = A.FoldersFull;
			bool searching = Searching;
			FolderColumn folderColumn = this.B;
			string bm_AllBookmarks = global::a.A.Bm_AllBookmarks;
			Geometry allGlyph = global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPo());
			string allCount;
			if (!flag)
			{
				allCount = count.ToString(CultureInfo.CurrentCulture);
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(count);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dT());
				defaultInterpolatedStringHandler.AppendFormatted(100);
				allCount = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			global::B.S s = new global::B.S(bm_AllBookmarks, allGlyph, allCount, A.Folders.Select((global::c.e e) => new global::B.r(e.Id, e.Name, IslandWindow.A(e), A.A(e.Id).ToString(CultureInfo.CurrentCulture))).ToList(), searching ? null : this.m_a, this.m_a == null && !searching);
			object cap;
			if (!flag)
			{
				cap = null;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler2.AppendFormatted(A.Folders.Count);
				defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dT());
				defaultInterpolatedStringHandler2.AppendFormatted(5);
				cap = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			s.Cap = (string?)cap;
			s.CapFull = foldersFull;
			s.AllCountFull = isFull;
			s.Upsell = (foldersFull ? global::a.A.A(global::a.A.Bm_FreeFolders, 5) : null);
			s.FullTip = global::a.A.A(global::a.A.Bm_FoldersFullTip, 5);
			(string, string, double, bool)? meter;
			if (!flag)
			{
				meter = null;
			}
			else
			{
				string bm_FilesOnFree = global::a.A.Bm_FilesOnFree;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler3.AppendFormatted(count);
				defaultInterpolatedStringHandler3.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afb());
				defaultInterpolatedStringHandler3.AppendFormatted(100);
				meter = (bm_FilesOnFree, defaultInterpolatedStringHandler3.ToStringAndClear(), (double)count / 100.0, isFull);
			}
			s.Meter = meter;
			folderColumn.A(s);
			Dictionary<string, string> A2 = A.Folders.ToDictionary((global::c.e e) => e.Id, (global::c.e e) => e.Name);
			string A3 = this.m_B.Trim();
			List<global::c.F> list = (searching ? A.Bookmarks.Where((global::c.F f) => System.IO.Path.GetFileName(f.Path).Contains(A3, StringComparison.OrdinalIgnoreCase) || f.Path.Contains(A3, StringComparison.OrdinalIgnoreCase)).ToList() : ((this.m_a == null) ? A.Bookmarks.ToList() : A.a(this.m_a).ToList()));
			if (searching)
			{
				this.A.Text = global::a.A.Bm_Results;
				this.a.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.A(global::a.A.Bm_ResultsFor, list.Count, A3);
			}
			else
			{
				Run run = this.A;
				string text = this.m_a;
				run.Text = ((text != null && A2.TryGetValue(text, out var value)) ? value : global::a.A.Bm_AllBookmarks);
				this.a.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + a(list.Count);
			}
			List<global::B.w> list2 = new List<global::B.w>();
			if (!searching)
			{
				list2.Add(isFull ? new global::B.w(BmCardKind.Locked, null, global::a.A.Bm_Full, global::a.A.A(global::a.A.Bm_FullHint, 100), global::a.A.Bm_Full + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Bm_GetPremium) : new global::B.w(BmCardKind.Add, null, global::a.A.Bm_AddFiles, global::a.A.Bm_AddHint, global::a.A.Bm_AddFiles));
			}
			bool A4 = searching || this.m_a == null;
			list2.AddRange(list.Select(delegate(global::c.F f)
			{
				IslandWindow islandWindow = this;
				bool num = A4;
				string folderId = f.FolderId;
				string value2;
				return islandWindow.A(f, num, (folderId != null && A2.TryGetValue(folderId, out value2)) ? value2 : global::a.A.Bm_Unsorted);
			}));
			this.D.ItemsSource = list2;
			this.A((IEnumerable<global::c.F>)list);
			this.Bk.Visibility = p(list.Count == 0);
			this.Bk.Text = (searching ? global::a.A.A(global::a.A.Bm_NoMatch, A3) : global::a.A.Bm_Empty);
			List<string> A5 = this.m_A.ToList();
			this.m_A.Clear();
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				this.A(P_0, A5);
			});
		}
	}

	private static System.Windows.Media.Brush A(global::c.e P_0)
	{
		return A(global::c.G.A(P_0));
	}

	private static System.Windows.Media.Brush A(int P_0)
	{
		return A(global::c.G.A[P_0 % global::c.G.A.Count]);
	}

	private static System.Windows.Media.Brush A(string P_0)
	{
		return a((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(P_0));
	}

	private static string a(int P_0)
	{
		if (P_0 != 1)
		{
			return global::a.A.A(global::a.A.Bm_Items, P_0);
		}
		return global::a.A.Bm_OneItem;
	}

	private global::B.w A(global::c.F P_0, bool P_1, string P_2)
	{
		if (!this.m_A.TryGetValue(P_0.Path, out (bool, string) value))
		{
			value = A(P_0);
			this.m_A[P_0.Path] = value;
		}
		string text = System.IO.Path.GetFileName(P_0.Path.TrimEnd('\\', '/'));
		if (text.Length == 0)
		{
			text = P_0.Path;
		}
		string text2 = (P_0.IsDirectory ? string.Empty : B(P_0.Path));
		System.Windows.Media.Color value2;
		System.Windows.Media.Color color = (IslandWindow.m_A.TryGetValue(text2, out value2) ? value2 : System.Windows.Media.Color.FromRgb(127, 166, 245));
		string text3 = (value.Item1 ? value.Item2 : global::a.A.Bm_Missing);
		if (P_1)
		{
			text3 = text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + P_2;
		}
		string value3 = (P_0.IsDirectory ? global::a.A.Bm_Folder : text2);
		string name = text;
		string meta = text3;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI());
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		return new global::B.w(BmCardKind.Item, P_0, name, meta, defaultInterpolatedStringHandler.ToStringAndClear())
		{
			Ext = text2,
			Preview = (value.Item1 ? this.m_A.GetValueOrDefault(P_0.Path) : null),
			IsVideo = (!P_0.IsDirectory && global::A.o.A(P_0.Path)),
			TileInk = a(color),
			TileBg = (P_0.IsDirectory ? IslandWindow.m_a : a(System.Windows.Media.Color.FromArgb(38, color.R, color.G, color.B))),
			Missing = !value.Item1
		};
	}

	private static (bool Exists, string Meta) A(global::c.F P_0)
	{
		try
		{
			if (P_0.IsDirectory)
			{
				if (!Directory.Exists(P_0.Path))
				{
					return (Exists: false, Meta: string.Empty);
				}
				int num = Directory.EnumerateFileSystemEntries(P_0.Path).Take(10000).Count();
				return (Exists: true, Meta: global::a.A.Bm_Folder + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + a(num));
			}
			FileInfo fileInfo = new FileInfo(P_0.Path);
			return fileInfo.Exists ? (Exists: true, Meta: B(P_0.Path) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + A(fileInfo.Length)) : (Exists: false, Meta: string.Empty);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException) ? 1 : 0) != 0)
		{
			return (Exists: true, Meta: P_0.IsDirectory ? global::a.A.Bm_Folder : B(P_0.Path));
		}
	}

	private static bool a(global::c.F P_0)
	{
		if (!P_0.IsDirectory)
		{
			if (!global::A.q.A(P_0.Path))
			{
				return global::A.o.A(P_0.Path);
			}
			return true;
		}
		return false;
	}

	private void A(IEnumerable<global::c.F> P_0)
	{
		Bf CS_0024_003C_003E8__locals6 = new Bf();
		CS_0024_003C_003E8__locals6.A = this;
		if (!this.m_b)
		{
			CS_0024_003C_003E8__locals6.A = (from f in P_0
				where a(f) && !CS_0024_003C_003E8__locals6.A.m_A.ContainsKey(f.Path) && CS_0024_003C_003E8__locals6.A.m_A.TryGetValue(f.Path, out (bool, string) value) && value.Item1
				select f.Path).Distinct<string>(StringComparer.OrdinalIgnoreCase).Take(48).ToList();
			if (CS_0024_003C_003E8__locals6.A.Count != 0)
			{
				this.m_b = true;
				CS_0024_003C_003E8__locals6.A();
			}
		}
	}

	private static async Task<ImageSource?> a(string P_0)
	{
		_ = 2;
		try
		{
			using StorageItemThumbnail storageItemThumbnail = await (await StorageFile.GetFileFromPathAsync(P_0)).GetThumbnailAsync(ThumbnailMode.SingleItem, 256u, ThumbnailOptions.ResizeThumbnail);
			if ((object)storageItemThumbnail == null || storageItemThumbnail.Type != ThumbnailType.Image)
			{
				return null;
			}
			using Stream stream = storageItemThumbnail.AsStreamForRead();
			MemoryStream memoryStream = new MemoryStream();
			await stream.CopyToAsync(memoryStream);
			memoryStream.Position = 0L;
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.DecodePixelWidth = 320;
			bitmapImage.StreamSource = memoryStream;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal static string B(string P_0)
	{
		string text = System.IO.Path.GetExtension(P_0).TrimStart('.');
		if (IslandWindow.m_A.TryGetValue(text, out string value))
		{
			return value;
		}
		text = text.ToUpperInvariant();
		if (text.Length != 0)
		{
			if (text.Length <= 4)
			{
				return text;
			}
			return text.Substring(0, 4);
		}
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aff();
	}

	internal static string A(long P_0)
	{
		if (P_0 < 1000000)
		{
			if (P_0 < 1000)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqz());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((double)P_0 / 1000.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN());
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDE());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		IFormatProvider currentCulture;
		if (P_0 < 1000000000)
		{
			currentCulture = CultureInfo.CurrentCulture;
			IFormatProvider provider = currentCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, currentCulture);
			handler.AppendFormatted((double)P_0 / 1000000.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
			handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDF());
			return string.Create(provider, ref handler);
		}
		currentCulture = CultureInfo.CurrentCulture;
		IFormatProvider provider2 = currentCulture;
		DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(3, 1, currentCulture);
		handler2.AppendFormatted((double)P_0 / 1000000000.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
		handler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amE());
		return string.Create(provider2, ref handler2);
	}

	private void A(bool P_0, IReadOnlyCollection<string> P_1)
	{
		for (int i = 0; i < this.D.Items.Count; i++)
		{
			if (this.D.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement && this.D.Items[i] is global::B.w w)
			{
				global::c.F bookmark = w.Bookmark;
				if ((object)bookmark != null && P_1.Contains(bookmark.Id))
				{
					ScaleTransform scaleTransform = new ScaleTransform(0.0, 0.0);
					uIElement.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
					uIElement.RenderTransform = scaleTransform;
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop));
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 450.0, Motion.Pop));
				}
				else if (P_0)
				{
					A(uIElement, 8.0, 400.0, Math.Min(i * 35, 600));
				}
			}
		}
	}

	private void OnBookmarksPanelPress(object sender, MouseButtonEventArgs e)
	{
		B(true);
	}

	private void B(bool P_0)
	{
		if (this.m_C == P_0)
		{
			return;
		}
		this.m_C = P_0;
		nint handle = new WindowInteropHelper(this).Handle;
		if (handle != IntPtr.Zero)
		{
			global::b.f.b(handle, P_0 || this.m_aN || this.m_Bc || this.m_ac);
			if (P_0)
			{
				Activate();
			}
		}
	}

	private bool e()
	{
		if (!this.m_C)
		{
			return false;
		}
		if (this.q.IsVisible)
		{
			return this.A.a();
		}
		if (this.R.IsVisible)
		{
			return this.a.a();
		}
		if (!this.m_a)
		{
			return false;
		}
		if (!this.m_B)
		{
			return this.B.a();
		}
		G();
		a();
		return true;
	}

	private void F()
	{
		this.B.Picked += b;
		this.B.KeyboardWanted += delegate
		{
			B(true);
		};
		this.B.PremiumRequested += f;
		this.B.CreateRequested += delegate(string P_0)
		{
			global::c.e e = this.m_A?.b(P_0);
			if ((object)e != null)
			{
				this.m_a = e.Id;
				G();
				a(true);
			}
			else
			{
				global::c.G? obj = this.m_A;
				if (obj != null && obj.FoldersFull)
				{
					this.B.B();
				}
			}
		};
		this.B.RenameRequested += delegate(string P_0, string P_1)
		{
			this.m_A?.a(P_0, P_1);
		};
		this.B.DeleteRequested += delegate(string P_0)
		{
			if (this.m_a == P_0)
			{
				this.m_a = null;
			}
			this.m_A?.C(P_0);
		};
		this.B.FolderDragOver += delegate(string? id, System.Windows.DragEventArgs P_1)
		{
			if (id != null && P_1.Data.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa()))
			{
				P_1.Effects = System.Windows.DragDropEffects.Copy;
			}
		};
		this.B.FolderDrop += delegate(string? id, System.Windows.DragEventArgs P_1)
		{
			if (id != null && P_1.Data.GetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa()) is string text)
			{
				this.m_A?.A(text, id);
			}
		};
		u();
		bE();
	}

	private void b(string? P_0)
	{
		bool flag = P_0 != this.m_a || this.m_B;
		this.m_a = P_0;
		G();
		a(flag);
	}

	private void OnBmGetPremium(object sender, RoutedEventArgs e)
	{
		f();
	}

	private void f()
	{
		this.m_az = false;
		B(false);
		cc();
		this.m_a?.Invoke();
	}

	private void OnBmSearchClick(object sender, RoutedEventArgs e)
	{
		if (this.m_B)
		{
			G();
			a();
			return;
		}
		B(true);
		this.m_B = true;
		this.ah.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(220.0, 400.0, Motion.SpringSoft));
		this.ah.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Func<bool>)(() => this.B.Focus()));
	}

	private void G()
	{
		this.m_a?.Stop();
		bool num = this.m_B;
		this.m_B = false;
		this.m_B = string.Empty;
		if (this.B.Text.Length > 0)
		{
			this.B.Text = string.Empty;
		}
		if (num)
		{
			this.ah.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(34.0, 400.0, Motion.SpringSoft));
			this.ah.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		}
	}

	private void OnBmSearchText(object sender, TextChangedEventArgs e)
	{
		if (this.m_B && !(this.m_B == this.B.Text))
		{
			this.m_B = this.B.Text;
			a();
		}
	}

	private void OnBmSearchKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			G();
			a();
		}
	}

	private void OnBmSearchBlur(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (this.B.Text.Trim().Length > 0)
		{
			return;
		}
		if (this.m_a == null)
		{
			this.m_a = A(TimeSpan.FromMilliseconds(150L), delegate
			{
				this.m_a.Stop();
				if (this.m_B && this.B.Text.Trim().Length == 0 && !this.B.IsKeyboardFocused)
				{
					G();
					a();
				}
			});
		}
		this.m_a.Stop();
		this.m_a.Start();
	}

	private void OnBmAddClick(object sender, MouseButtonEventArgs e)
	{
		b(false);
	}

	private void OnBmAddKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		Key key = e.Key;
		if ((key == Key.Return || key == Key.Space) ? true : false)
		{
			e.Handled = true;
			b(false);
		}
	}

	private void OnBmAddMenu(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		A((FrameworkElement)sender, new e<(string, Action)>(new(string, Action)[2]
		{
			(global::a.A.Bm_AddFilesMenu, delegate
			{
				b(false);
			}),
			(global::a.A.Bm_AddFolderMenu, delegate
			{
				b(true);
			})
		}));
	}

	private void b(bool P_0)
	{
		this.m_c = true;
		string[] array = Array.Empty<string>();
		try
		{
			if (P_0)
			{
				OpenFolderDialog openFolderDialog = new OpenFolderDialog
				{
					Multiselect = true
				};
				if (openFolderDialog.ShowDialog(this) == true)
				{
					array = openFolderDialog.FolderNames;
				}
			}
			else
			{
				Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
				{
					Multiselect = true
				};
				if (openFileDialog.ShowDialog(this) == true)
				{
					array = openFileDialog.FileNames;
				}
			}
		}
		finally
		{
			this.m_c = false;
		}
		A((IReadOnlyList<string>)array);
		q();
	}

	private void A(IReadOnlyList<string> P_0)
	{
		global::c.G g = this.m_A;
		if (g != null && P_0.Count != 0)
		{
			A(g, P_0, this.m_a).A(out var num, out var num2);
			int num3 = num;
			int num4 = num2;
			if (num4 > 0)
			{
				A(global::a.A.A(global::a.A.Bm_SavedPartial, num3, num3 + num4), true);
			}
		}
	}

	private global::c.f A(global::c.G P_0, IReadOnlyList<string> P_1, string? folderId)
	{
		HashSet<string> A = P_0.Bookmarks.Select((global::c.F f) => f.Id).ToHashSet<string>(StringComparer.Ordinal);
		global::c.f result = P_0.A(P_1, folderId, DateTimeOffset.UtcNow);
		foreach (global::c.F item in P_0.Bookmarks.Where((global::c.F f) => !A.Contains(f.Id)))
		{
			this.m_A.Add(item.Id);
		}
		if (result.Added > 0)
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRA());
		}
		return result;
	}

	private void OnBmGridDragOver(object sender, System.Windows.DragEventArgs e)
	{
		bool flag = !e.Data.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa()) && a(e.Data).Count > 0 && !BookmarksLocked;
		e.Effects = (flag ? (System.Windows.DragDropEffects.Copy | System.Windows.DragDropEffects.Link) : System.Windows.DragDropEffects.None);
		e.Handled = true;
	}

	private void OnBmGridDrop(object sender, System.Windows.DragEventArgs e)
	{
		e.Handled = true;
		if (!e.Data.GetDataPresent(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa()))
		{
			A(a(e.Data));
		}
	}

	private void OnBmCardDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.w tag } frameworkElement && !A(e.OriginalSource as DependencyObject, frameworkElement))
		{
			this.m_A = tag;
			this.m_A = e.GetPosition(this);
		}
	}

	private void OnBmCardMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		global::B.w w = this.m_A;
		if ((object)w == null)
		{
			return;
		}
		global::c.F bookmark = w.Bookmark;
		if ((object)bookmark == null || e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		Vector vector = e.GetPosition(this) - this.m_A;
		if (Math.Abs(vector.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(vector.Y) < SystemParameters.MinimumVerticalDragDistance)
		{
			return;
		}
		this.m_A = null;
		bool flag = File.Exists(bookmark.Path) || Directory.Exists(bookmark.Path);
		System.Windows.DataObject dataObject = new System.Windows.DataObject();
		dataObject.SetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa(), bookmark.Id);
		if (flag)
		{
			dataObject.SetFileDropList(new StringCollection { bookmark.Path });
		}
		this.m_f = true;
		this.m_m.Stop();
		this.m_M.Stop();
		if (this.m_A == null)
		{
			this.m_A = new global::B.P();
		}
		ImageSource preview = w.Preview;
		if (preview != null)
		{
			this.m_A.A(new global::A.f<ImageSource>(preview));
		}
		else
		{
			this.m_A.A(global::A.J.A(bookmark.IsDirectory ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRB() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ais()), w.Name);
		}
		DependencyObject dependencyObject = (DependencyObject)sender;
		System.Windows.GiveFeedbackEventHandler handler = delegate(object P_0, System.Windows.GiveFeedbackEventArgs P_1)
		{
			this.m_A.A(P_1);
		};
		DragDrop.AddGiveFeedbackHandler(dependencyObject, handler);
		try
		{
			if (DragDrop.DoDragDrop(dependencyObject, dataObject, System.Windows.DragDropEffects.Copy) != System.Windows.DragDropEffects.None && flag)
			{
				this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRb());
			}
		}
		catch (COMException)
		{
			A(global::a.A.Clip_DragFailed, true);
		}
		finally
		{
			DragDrop.RemoveGiveFeedbackHandler(dependencyObject, handler);
			this.m_A.A();
			this.m_f = false;
			q();
		}
	}

	private void OnBmCardUp(object sender, MouseButtonEventArgs e)
	{
		global::B.w w = this.m_A;
		if ((object)w != null)
		{
			this.m_A = null;
			A(w);
		}
	}

	private void OnBmCardLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			this.m_A = null;
		}
	}

	private void OnBmCardKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: global::B.w tag }))
		{
			return;
		}
		global::c.F bookmark = tag.Bookmark;
		if ((object)bookmark != null && e.OriginalSource == sender)
		{
			if (e.Key == Key.Return)
			{
				e.Handled = true;
				A(tag);
			}
			else if (e.Key == Key.Delete)
			{
				e.Handled = true;
				this.m_A?.B(bookmark.Id);
			}
		}
	}

	private void OnBmCardMenu(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag } frameworkElement))
		{
			return;
		}
		global::B.w A = tag as global::B.w;
		if ((object)A == null)
		{
			return;
		}
		global::c.F A2 = A.Bookmark;
		if ((object)A2 == null)
		{
			return;
		}
		e.Handled = true;
		m CS_0024_003C_003E8__locals0;
		List<(string, Action)> list = (this.m_A?.Folders ?? Array.Empty<global::c.e>()).Where((global::c.e P_0) => P_0.Id != A2.FolderId).Select(delegate(global::c.e P_0)
		{
			N n = new N();
			n.A = CS_0024_003C_003E8__locals0;
			n.A = P_0;
			return ((string Name, Action))(Name: n.A.Name, n.A);
		}).ToList();
		if (A2.FolderId != null)
		{
			list.Add((global::a.A.Bm_Unsorted, delegate
			{
				this.m_A?.A(A2.Id, null);
			}));
		}
		IReadOnlyList<(string, Action)> items;
		if (!A.Missing)
		{
			IReadOnlyList<(string, Action)> readOnlyList = new e<(string, Action)>(new(string, Action)[3]
			{
				(global::a.A.Bm_Open, delegate
				{
					this.A(A);
				}),
				(global::a.A.Bm_ShowInFolder, delegate
				{
					C(A2.Path);
				}),
				(global::a.A.Bm_CopyPath, delegate
				{
					this.A((object)A2.Path, (System.Windows.Controls.Button?)null);
				})
			});
			items = readOnlyList;
		}
		else
		{
			IReadOnlyList<(string, Action)> readOnlyList = new global::A.f<(string, Action)>((global::a.A.Bm_Remove, delegate
			{
				this.m_A?.B(A2.Id);
			}));
			items = readOnlyList;
		}
		System.Windows.Controls.ContextMenu contextMenu = this.A(frameworkElement, items);
		if (A.Missing)
		{
			return;
		}
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem
		{
			Header = global::a.A.Bm_MoveTo,
			IsEnabled = (list.Count > 0)
		};
		foreach (var item2 in list)
		{
			string item = item2.Item1;
			Action A3 = item2.Item2;
			System.Windows.Controls.MenuItem menuItem2 = new System.Windows.Controls.MenuItem
			{
				Header = item
			};
			menuItem2.Click += delegate
			{
				A3();
			};
			menuItem.Items.Add(menuItem2);
		}
		contextMenu.Items.Add(menuItem);
		System.Windows.Controls.MenuItem menuItem3 = new System.Windows.Controls.MenuItem
		{
			Header = global::a.A.Bm_Remove,
			Tag = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bI()
		};
		menuItem3.Click += delegate
		{
			this.m_A?.B(A2.Id);
		};
		contextMenu.Items.Add(menuItem3);
	}

	private System.Windows.Controls.ContextMenu A(FrameworkElement P_0, IReadOnlyList<(string Header, Action Act)> items)
	{
		System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu
		{
			PlacementTarget = P_0,
			Placement = PlacementMode.MousePoint
		};
		global::C.g.A(contextMenu.Resources, System.Windows.Application.Current?.Resources, true);
		foreach (var item2 in items)
		{
			string item = item2.Header;
			Action A = item2.Act;
			System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem
			{
				Header = item
			};
			menuItem.Click += delegate
			{
				A();
			};
			contextMenu.Items.Add(menuItem);
		}
		this.m_c = true;
		contextMenu.Closed += delegate
		{
			this.m_c = false;
			q();
		};
		contextMenu.IsOpen = true;
		return contextMenu;
	}

	private void OnBmCopy(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.Button { Tag: global::B.w tag } button)
		{
			global::c.F bookmark = tag.Bookmark;
			if ((object)bookmark != null)
			{
				System.Windows.DataObject dataObject = new System.Windows.DataObject();
				dataObject.SetFileDropList(new StringCollection { bookmark.Path });
				A(dataObject, button);
			}
		}
	}

	private void A(object P_0, System.Windows.Controls.Button? button)
	{
		this.m_A?.B();
		bool flag = global::c.a.A(P_0);
		c(flag);
		if (flag && button != null)
		{
			global::B.o.A(button, IslandWindow.m_k);
		}
		else if (!flag)
		{
			A(global::a.A.Clip_CopyFailed, true);
		}
	}

	private void OnBmRemove(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.w tag })
		{
			global::c.F bookmark = tag.Bookmark;
			if ((object)bookmark != null)
			{
				this.m_A?.B(bookmark.Id);
			}
		}
	}

	private void A(global::B.w P_0)
	{
		if (P_0.Missing)
		{
			return;
		}
		global::c.F bookmark = P_0.Bookmark;
		if ((object)bookmark == null)
		{
			return;
		}
		if (!File.Exists(bookmark.Path) && !Directory.Exists(bookmark.Path))
		{
			this.m_A.Remove(bookmark.Path);
			a();
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(bookmark.Path)
			{
				UseShellExecute = true
			});
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRC());
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is IOException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			A(global::a.A.A(global::a.A.Bm_OpenFailed, P_0.Name), true);
		}
	}

	private void C(string P_0)
	{
		try
		{
			Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dc(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dD() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is IOException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			A(global::a.A.A(global::a.A.Bm_OpenFailed, System.IO.Path.GetDirectoryName(P_0) ?? P_0), true);
		}
	}

	private void g()
	{
		bool flag = !this.m_at || this.m_u;
		bool flag2 = this.m_at && this.m_V && LanAvailable;
		bool flag3 = this.m_A != null && (!this.m_at || this.m_D);
		this.A.Width = (flag ? new GridLength(1.0, GridUnitType.Star) : new GridLength(0.0));
		this.D.Width = (flag3 ? new GridLength(1.0, GridUnitType.Star) : new GridLength(0.0));
		this.L.Visibility = p(flag3);
		bool flag4 = this.m_at && this.m_l;
		bool personalZoneShown = PersonalZoneShown;
		bool toolsZoneShown = ToolsZoneShown;
		this.k.Margin = new Thickness((flag || flag2 || flag4 || personalZoneShown) ? 12 : 0, 0.0, 0.0, 0.0);
		this.i.Margin = new Thickness(flag ? 12 : 0, 0.0, 0.0, 0.0);
		this.j.Margin = new Thickness((flag || flag2) ? 12 : 0, 0.0, 0.0, 0.0);
		this.K.Margin = new Thickness((flag || flag2 || flag4) ? 12 : 0, 0.0, 0.0, 0.0);
		this.l.Margin = new Thickness((flag || flag2 || flag4 || personalZoneShown || toolsZoneShown) ? 12 : 0, 0.0, 0.0, 0.0);
		this.L.Margin = new Thickness((flag || flag2 || flag4 || personalZoneShown || toolsZoneShown || EditZoneShown) ? 12 : 0, 0.0, 0.0, 0.0);
		bool bookmarksLocked = BookmarksLocked;
		bool flag5 = this.m_at && this.m_D && this.m_d;
		this.C.Visibility = p(!bookmarksLocked);
		this.c.Visibility = p(bookmarksLocked);
		A(this.L, this.P, this.e, this.p, this.I, bookmarksLocked, flag5);
		H();
	}

	private void H()
	{
		DropStrip stripOpen = StripOpen;
		this.G.Height = ((stripOpen != DropStrip.None) ? 346.0 : (TextTooLong ? 229.0 : IslandWindow.A[IslandView.Drop].H));
		this.h.Height = (TextTooLong ? 120 : 150);
		this.N.Visibility = p(stripOpen == DropStrip.Personal);
		this.D.Visibility = p(stripOpen == DropStrip.Tools);
		ScrollViewer scrollViewer = this.d;
		bool flag = (uint)(stripOpen - 3) <= 1u;
		scrollViewer.Visibility = p(!flag);
		List<global::B.X> list;
		switch (stripOpen)
		{
		case DropStrip.Tools:
		{
			bool flag3 = this.m_A != stripOpen;
			this.m_A = stripOpen;
			A((global::B.X?)null, (FrameworkElement?)null);
			m(flag3);
			return;
		}
		case DropStrip.Personal:
		{
			bool flag2 = this.m_A != DropStrip.Personal;
			this.m_A = stripOpen;
			A((global::B.X?)null, (FrameworkElement?)null);
			k(flag2);
			return;
		}
		case DropStrip.Bookmarks:
			list = a(this.m_A);
			break;
		case DropStrip.Lan:
			list = Peers.Select((LanPeer P_0) => new global::B.X(null, P_0.Name, P_0.EndPoint.Address.ToString(), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs()), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSz()), P_0)).ToList();
			break;
		default:
			list = null;
			break;
		}
		List<global::B.X> list2 = list;
		if (stripOpen == this.m_A && (stripOpen != DropStrip.Lan || (this.A.ItemsSource is IEnumerable<global::B.X> source && source.Select((global::B.X P_0) => P_0.Peer?.Id).SequenceEqual(list2.Select((global::B.X P_0) => P_0.Peer?.Id)))))
		{
			return;
		}
		bool flag4 = stripOpen == this.m_A;
		this.m_A = stripOpen;
		A((global::B.X?)null, (FrameworkElement?)null);
		if (list2 == null)
		{
			A(0, null);
			DoubleAnimation doubleAnimation = Motion.To(0.0, 200.0, Motion.EaseOut);
			doubleAnimation.Completed += delegate
			{
				if (this.m_A == DropStrip.None)
				{
					this.g.Visibility = Visibility.Collapsed;
				}
			};
			this.g.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
			return;
		}
		this.A.ItemsSource = list2;
		this.ad.Text = ((stripOpen == DropStrip.Lan) ? global::a.A.Lan_DropOnPc : global::a.A.Bm_DropOnFolder);
		this.aD.Text = ((list2.Count >= 4) ? global::a.A.Bm_ScrollMore : string.Empty);
		if (flag4)
		{
			return;
		}
		this.d.ScrollToHorizontalOffset(0.0);
		this.g.Visibility = Visibility.Visible;
		A(this.g, 8.0, 400.0);
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			for (int i = 0; i < this.A.Items.Count; i++)
			{
				if (this.A.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement)
				{
					A(uIElement, (double)(i * 35));
				}
			}
		});
	}

	private List<global::B.X> a(global::c.G P_0)
	{
		if (P_0.Folders.Count != 0)
		{
			return P_0.Folders.Select((global::c.e e) => new global::B.X(e, e.Name, a(P_0.A(e.Id)), A(e), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRB()))).ToList();
		}
		int num = 1;
		List<global::B.X> list = new List<global::B.X>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = new global::B.X(null, global::a.A.Bm_Unsorted, a(P_0.A((string?)null)), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs()), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPo()));
		return list;
	}

	private static void A(UIElement P_0, double P_1)
	{
		TranslateTransform translateTransform = new TranslateTransform(24.0, 0.0);
		ScaleTransform scaleTransform = new ScaleTransform(0.92, 0.92);
		P_0.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		P_0.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)scaleTransform,
				(Transform)translateTransform
			}
		};
		if (Motion.Enabled)
		{
			P_0.Opacity = 0.0;
		}
		P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 500.0, Motion.SpringIsland, P_1));
		translateTransform.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(24.0, 0.0, 500.0, Motion.SpringIsland, P_1));
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.92, 1.0, 500.0, Motion.SpringIsland, P_1));
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.92, 1.0, 500.0, Motion.SpringIsland, P_1));
	}

	private void A(System.Windows.DragEventArgs P_0)
	{
		(int, int)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			return;
		}
		bool flag = this.m_A != DropStrip.None && P_0.GetPosition(this.h).Y > this.h.ActualHeight;
		bool flag2 = P_0.GetPosition(this.h).Y >= 0.0;
		DropStrip dropStrip = ((flag2 && !flag) ? a(P_0) : this.m_A);
		System.Windows.Point position = P_0.GetPosition(this.h);
		if (dropStrip != this.m_A.Strip)
		{
			this.m_A = (Strip: dropStrip, Since: Environment.TickCount64, Down: A(position - this.m_a));
		}
		this.m_a = position;
		if (this.m_A.Down && A(this.m_A, dropStrip, Environment.TickCount64 - this.m_A.Since))
		{
			return;
		}
		bool flag3 = flag2 && this.L.IsVisible && P_0.GetPosition(this.L).X >= 0.0;
		bool flag4 = flag2 && !flag && !flag3 && this.l.IsVisible && P_0.GetPosition(this.l).X >= 0.0;
		if (this.m_K && flag4 != this.m_k)
		{
			this.m_k = flag4;
			cc();
		}
		bool flag5 = flag2 && !flag3 && !flag4 && this.k.IsVisible && P_0.GetPosition(this.k).X >= 0.0;
		bool flag6 = ToolsZoneShown && (flag ? (this.m_A == DropStrip.Tools) : flag5);
		if (flag6 != this.m_ar)
		{
			this.m_ar = flag6;
			this.m_P = -1;
			if (flag6)
			{
				this.m_d = (this.m_W = (this.m_aE = (this.m_M = (this.m_k = false))));
			}
			cc();
		}
		bool flag7 = flag2 && !flag5 && !flag3 && !flag4 && this.K.IsVisible && P_0.GetPosition(this.K).X >= 0.0;
		bool flag8 = flag2 && !flag5 && !flag3 && !flag7 && !flag4 && this.j.IsVisible && P_0.GetPosition(this.j).X >= 0.0;
		bool flag9 = flag2 && !flag5 && !flag3 && !flag7 && !flag8 && !flag4 && this.i.IsVisible && P_0.GetPosition(this.i).X >= 0.0;
		bool flag10 = this.m_ad && (flag ? (this.m_A == DropStrip.Personal) : flag7);
		if (flag10 != this.m_aE)
		{
			this.m_aE = flag10;
			this.m_A = PersonalCard.None;
			cc();
		}
		if (this.m_A == DropStrip.Tools && flag)
		{
			b(P_0);
			return;
		}
		if (this.m_A == this.D)
		{
			A(0, null);
		}
		if (this.m_P != -1)
		{
			this.m_P = -1;
			cc();
		}
		if (this.m_A == DropStrip.Personal && flag && B(P_0))
		{
			return;
		}
		if (this.m_A != PersonalCard.None)
		{
			this.m_A = PersonalCard.None;
			cc();
		}
		if (this.m_l && !flag && flag8 != this.m_M)
		{
			this.m_M = flag8;
			cc();
		}
		bool flag11 = this.m_D && (flag ? (this.m_A == DropStrip.Bookmarks) : flag3);
		bool flag12 = this.m_V && (flag ? (this.m_A == DropStrip.Lan) : flag9);
		if (flag11 != this.m_d || flag12 != this.m_W)
		{
			this.m_d = flag11;
			this.m_W = flag12;
			cc();
		}
		if (this.m_A == DropStrip.None || !flag)
		{
			A((global::B.X?)null, (FrameworkElement?)null);
			double num = P_0.GetPosition(this.c).X;
			int num2 = ((flag2 && !flag && this.c.ScrollableWidth > 0.0) ? ((num < 40.0) ? (-1) : ((num > this.c.ActualWidth - 40.0) ? 1 : 0)) : 0);
			A(num2, this.c);
			return;
		}
		global::B.X x = null;
		FrameworkElement frameworkElement = null;
		foreach (object item in (IEnumerable)this.A.Items)
		{
			if (this.A.ItemContainerGenerator.ContainerFromItem(item) is FrameworkElement frameworkElement2)
			{
				System.Windows.Point position2 = P_0.GetPosition(frameworkElement2);
				if (position2.X >= 0.0 && position2.Y >= 0.0 && position2.X <= frameworkElement2.ActualWidth && position2.Y <= frameworkElement2.ActualHeight)
				{
					global::B.X obj = (global::B.X)item;
					frameworkElement = frameworkElement2;
					x = obj;
					break;
				}
			}
		}
		A(x, frameworkElement);
		double num3 = P_0.GetPosition(this.d).X;
		A((num3 < 40.0) ? (-1) : ((num3 > this.d.ActualWidth - 40.0) ? 1 : 0), null);
	}

	internal static bool A(Vector P_0)
	{
		if (P_0.Y > 0.5)
		{
			return P_0.Y * 3.0 >= Math.Abs(P_0.X);
		}
		return false;
	}

	internal static bool A(DropStrip P_0, DropStrip P_1, long P_2)
	{
		if (P_0 != DropStrip.None && P_1 != P_0)
		{
			return P_2 < 350;
		}
		return false;
	}

	private DropStrip a(System.Windows.DragEventArgs P_0)
	{
		u u = default(u);
		u.A = P_0;
		if (A(this.L, ref u))
		{
			return DropStrip.Bookmarks;
		}
		if (A(this.l, ref u))
		{
			return DropStrip.None;
		}
		if (A(this.k, ref u))
		{
			return DropStrip.Tools;
		}
		if (A(this.K, ref u))
		{
			return DropStrip.Personal;
		}
		if (A(this.j, ref u))
		{
			return DropStrip.None;
		}
		if (!A(this.i, ref u))
		{
			return DropStrip.None;
		}
		return DropStrip.Lan;
	}

	private void A(global::B.X? P_0, FrameworkElement? P_1)
	{
		if ((object)P_0 != this.m_A)
		{
			A(this.m_A, false);
			this.m_A = P_0;
			this.m_A = P_1;
			A(P_1, true);
		}
	}

	private void A(int P_0, ScrollViewer? P_1 = null)
	{
		this.m_A = P_0;
		this.m_A = P_1 ?? this.d;
		if (P_0 == 0)
		{
			this.m_A?.Stop();
			return;
		}
		if (this.m_A == null)
		{
			this.m_A = A(TimeSpan.FromMilliseconds(16L), delegate
			{
				if (this.m_A == 0 || !this.m_at || (this.m_A == this.d && this.m_A == DropStrip.None))
				{
					this.m_A.Stop();
				}
				else
				{
					this.m_A.ScrollToHorizontalOffset(this.m_A.HorizontalOffset + (double)this.m_A * 8.0);
				}
			});
		}
		if (!this.m_A.IsEnabled)
		{
			this.m_A.Start();
		}
	}

	private void OnStripWheel(object sender, MouseWheelEventArgs e)
	{
		ScrollViewer obj = (ScrollViewer)sender;
		obj.ScrollToHorizontalOffset(obj.HorizontalOffset - (double)e.Delta);
		e.Handled = true;
	}

	private bool a(IReadOnlyList<string> P_0)
	{
		if (this.m_D && this.m_d)
		{
			(int, int)? tuple = this.m_A;
			if (!tuple.HasValue)
			{
				global::c.G g = this.m_A;
				if (g != null)
				{
					global::c.e e = this.m_A?.Folder;
					this.m_d = false;
					A((global::B.X?)null, (FrameworkElement?)null);
					A(0, null);
					if (g.IsFull)
					{
						this.m_aK = null;
						cc();
						this.m_a?.Invoke();
						return true;
					}
					int num = P_0.Count((string path) => File.Exists(path) || Directory.Exists(path));
					A(g, P_0, e?.Id).A(out var num2, out var num3);
					int num4 = num2;
					int num5 = num3;
					this.m_aK = null;
					if (num5 > 0)
					{
						string text = global::a.A.A(global::a.A.Bm_SavedPartial, num4, num4 + num5);
						int num6 = text.IndexOf(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO(), StringComparison.Ordinal);
						A(ToastKind.Bookmark, (num6 < 0) ? text : text.Substring(0, num6), (num6 < 0) ? null : text.Substring(num6 + 3), IslandWindow.m_A);
					}
					else
					{
						string title = ((num > 1) ? global::a.A.A(global::a.A.Bm_SavedMany, num) : global::a.A.Bm_Saved);
						A(ToastKind.Bookmark, title, ((object)e == null) ? global::a.A.Bm_Unsorted : global::a.A.A(global::a.A.Bm_SavedIn, e.Name));
					}
					cc();
					return true;
				}
			}
		}
		return false;
	}

	private void OnBookmarkZoneClick(object sender, MouseButtonEventArgs e)
	{
		if (BookmarksLocked)
		{
			f();
		}
	}

	internal IReadOnlyList<global::A.v> h()
	{
		List<global::A.v> list = new List<global::A.v>();
		global::A.v[] array;
		if (!PersonalSignedIn || this.m_A == null)
		{
			array = Array.Empty<global::A.v>();
		}
		else
		{
			array = new global::A.v[1];
			global::A.v[] obj = array;
			string id = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJD();
			string personal_Phone = global::a.A.Personal_Phone;
			bool off = !PhoneReady;
			object side;
			if (!PhoneReady)
			{
				side = global::a.A.Capture_NotSetUp;
			}
			else
			{
				string text = this.m_A?.PhoneName;
				side = ((text != null && text.Length > 0) ? text : null);
			}
			obj[0] = new global::A.v(id, personal_Phone, Pc: false, null, Active: false, Phone: true, off, (string?)side);
		}
		list.AddRange(array);
		list.AddRange(Peers.Select((LanPeer P_0) => new global::A.v(P_0.Id, P_0.Name, Pc: true, P_0.Avatar, Active: false)));
		IReadOnlyList<FriendInfo> source;
		if (!FriendsReady || this.m_A == null)
		{
			IReadOnlyList<FriendInfo> readOnlyList = Array.Empty<FriendInfo>();
			source = readOnlyList;
		}
		else
		{
			source = Pickable;
		}
		list.AddRange(source.Select((FriendInfo P_0) => new global::A.v(P_0.Uid, P_0.Name ?? global::a.A.Friends_Unnamed, Pc: false, P_0.Avatar, this.m_A.A(P_0.Uid))));
		return new F<global::A.v>(list);
	}

	internal async void A(string P_0, IReadOnlyList<global::A.v> P_1)
	{
		X CS_0024_003C_003E8__locals42 = new X();
		CS_0024_003C_003E8__locals42.A = P_1;
		CS_0024_003C_003E8__locals42.A = this;
		CS_0024_003C_003E8__locals42.A = P_0;
		bool flag = CS_0024_003C_003E8__locals42.A.Any((global::A.v v) => v.Pc) && N(CS_0024_003C_003E8__locals42.A) > global::C.e.LanFileBytes;
		CS_0024_003C_003E8__locals42.A = (flag ? new List<LanPeer>() : Peers.Where(delegate(LanPeer lanPeer)
		{
			x x = new x();
			x.A = lanPeer;
			return CS_0024_003C_003E8__locals42.A.Any(x.A);
		}).ToList());
		List<global::A.v> list = CS_0024_003C_003E8__locals42.A.Where((global::A.v v) => !v.Pc && !v.Phone).ToList();
		bool flag2 = CS_0024_003C_003E8__locals42.A.Any((global::A.v v) => v.Phone && !v.Off);
		bool flag3 = list.Count > 0 || flag2;
		CS_0024_003C_003E8__locals42.A = new double[CS_0024_003C_003E8__locals42.A.Count + (flag3 ? 1 : 0)];
		if (CS_0024_003C_003E8__locals42.A.Count == 0)
		{
			c(CS_0024_003C_003E8__locals42.A);
			return;
		}
		int num;
		if (CS_0024_003C_003E8__locals42.A.Length != 0)
		{
			(int, int)? tuple = this.m_A;
			if (!tuple.HasValue && !LanPicking)
			{
				num = ((!FriendPicking) ? 1 : 0);
				goto IL_01ef;
			}
		}
		num = 0;
		goto IL_01ef;
		IL_01ef:
		CS_0024_003C_003E8__locals42.A = (byte)num != 0;
		if (CS_0024_003C_003E8__locals42.A)
		{
			this.m_aK = CS_0024_003C_003E8__locals42.A;
			this.m_b = global::a.A.A(global::a.A.Shot_SendingTo, CS_0024_003C_003E8__locals42.A.Count);
			this.m_av = false;
			this.m_aW = false;
			this.m_Q = 0;
			this.m_aw = false;
			this.m_A = (0, 1);
			cc();
		}
		CS_0024_003C_003E8__locals42.A = this.m_A;
		List<Task<LanSendResult>> tasks = ((CS_0024_003C_003E8__locals42.A != null) ? CS_0024_003C_003E8__locals42.A.Select(delegate(LanPeer peer, int num3)
		{
			Y y = new Y();
			y.A = CS_0024_003C_003E8__locals42;
			y.A = num3;
			return CS_0024_003C_003E8__locals42.A.SendAsync(peer, new global::A.f<string>(CS_0024_003C_003E8__locals42.A), new Progress<double>(y.A), CancellationToken.None);
		}).ToList() : new List<Task<LanSendResult>>());
		object obj;
		if (flag3)
		{
			ShareClient shareClient = this.m_A;
			if (shareClient != null)
			{
				obj = A(shareClient, CS_0024_003C_003E8__locals42.A, new Progress<double>(delegate(double num3)
				{
					CS_0024_003C_003E8__locals42.A(CS_0024_003C_003E8__locals42.A.Count, num3);
				}), null);
				goto IL_02f8;
			}
		}
		obj = null;
		goto IL_02f8;
		IL_02f8:
		Task<(SentFile? Sent, string? Failure)> task = (Task<(SentFile? Sent, string? Failure)>)obj;
		CS_0024_003C_003E8__locals42.A = await Task.WhenAll(tasks);
		string text;
		if (task != null)
		{
			(CS_0024_003C_003E8__locals42.A, text) = await task;
		}
		else
		{
			CS_0024_003C_003E8__locals42.A = null;
			text = null;
		}
		c(CS_0024_003C_003E8__locals42.A);
		List<(global::A.v, CaptureOutcome)> list2 = CS_0024_003C_003E8__locals42.A.Select(delegate(global::A.v v)
		{
			y y = new y();
			y.A = v;
			global::A.v item3 = y.A;
			CaptureOutcome item4;
			if (y.A.Pc)
			{
				int num3 = CS_0024_003C_003E8__locals42.A.FindIndex(y.A);
				CaptureOutcome captureOutcome = ((num3 < 0 || num3 >= CS_0024_003C_003E8__locals42.A.Length) ? CaptureOutcome.Failed : (CS_0024_003C_003E8__locals42.A[num3] switch
				{
					LanSendResult.Delivered => CaptureOutcome.Delivered, 
					LanSendResult.Declined => CaptureOutcome.Declined, 
					_ => CaptureOutcome.Failed, 
				}));
				item4 = captureOutcome;
			}
			else
			{
				item4 = (((object)CS_0024_003C_003E8__locals42.A == null) ? CaptureOutcome.Failed : CaptureOutcome.Delivered);
			}
			return (r: item3, item4);
		}).ToList();
		if ((object)CS_0024_003C_003E8__locals42.A != null)
		{
			foreach (global::A.v item5 in list)
			{
				this.m_a?.Invoke(item5.Id, CS_0024_003C_003E8__locals42.A.Code);
			}
			if (flag2)
			{
				this.m_c?.Invoke(CS_0024_003C_003E8__locals42.A.Code);
				this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atQ());
			}
			if (list.Count > 0)
			{
				this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atq());
			}
		}
		if (MemoryExtensions.Contains(CS_0024_003C_003E8__locals42.A, LanSendResult.Delivered, null))
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atR());
		}
		(string Title, bool Warn) tuple3 = A(list2, text, flag ? global::a.A.Premium_TooBig : null);
		string item = tuple3.Title;
		bool item2 = tuple3.Warn;
		int num2 = list2.Count<(global::A.v, CaptureOutcome)>(((global::A.v r, CaptureOutcome) o) => o.Item2 == CaptureOutcome.Delivered);
		ICompanionLog? log = Log;
		if (log != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atr());
			defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals42.A.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atS());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ats());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			log.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		this.m_A = (item, string.Empty, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.6));
		this.m_A = (item2 ? new DateTimeOffset?(this.m_A.Value.Until) : ((DateTimeOffset?)null));
		if (num2 > 0)
		{
			N();
		}
		if (CS_0024_003C_003E8__locals42.A)
		{
			this.m_aw = true;
			this.m_b = null;
			CU();
		}
		else
		{
			cc();
		}
	}

	internal static (string Title, bool Warn) A(IReadOnlyList<(global::A.v To, CaptureOutcome Outcome)> outcomes, string? P_1, string? P_2 = null)
	{
		if (outcomes != null && outcomes.Count == 1)
		{
			(global::A.v, CaptureOutcome) tuple = outcomes[0];
			var (v, _) = tuple;
			if ((object)v != null && v.Phone && tuple.Item2 == CaptureOutcome.Delivered)
			{
				return (Title: global::a.A.ToPhone_Sent, Warn: false);
			}
		}
		List<string> list = (from o in outcomes
			where o.Outcome == CaptureOutcome.Delivered
			select A(o.To)).ToList();
		(global::A.v, CaptureOutcome) tuple3 = outcomes.FirstOrDefault<(global::A.v, CaptureOutcome)>(((global::A.v To, CaptureOutcome Outcome) o) => o.Outcome != CaptureOutcome.Delivered);
		var (v2, _) = tuple3;
		if ((object)v2 == null)
		{
			return (Title: list.Count switch
			{
				1 => global::a.A.A(global::a.A.Island_SentTo, list[0]), 
				2 => global::a.A.A(global::a.A.Shot_SentToTwo, list[0], list[1]), 
				_ => global::a.A.A(global::a.A.Shot_SentToMore, list[0], list.Count - 1), 
			}, Warn: false);
		}
		if (list.Count == 0)
		{
			return (Title: (v2.Pc ? P_2 : P_1) ?? global::a.A.A(global::a.A.Shot_SendFailed, v2.Name), Warn: true);
		}
		return (Title: global::a.A.A((tuple3.Item2 == CaptureOutcome.Declined) ? global::a.A.Shot_SentPartly : global::a.A.Shot_SentPartlyFailed, v2.Name, list.Count), Warn: true);
	}

	internal static void c(string P_0)
	{
		try
		{
			Directory.Delete(System.IO.Path.GetDirectoryName(P_0), recursive: true);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}

	private static System.Windows.Media.Brush A(byte P_0, byte P_1, byte P_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(P_0, P_1, P_2));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	internal static bool D(string? P_0)
	{
		if (P_0 != null && P_0.Length > 0)
		{
			if (!P_0.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRd(), StringComparison.Ordinal) && !P_0.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRE(), StringComparison.Ordinal) && !P_0.TrimEnd().EndsWith(';') && (!P_0.Contains('{') || !P_0.Contains('}')) && !P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRe(), StringComparison.Ordinal) && !P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRF(), StringComparison.Ordinal) && !P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRf(), StringComparison.Ordinal))
			{
				return P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRG(), StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	private void OnScreenshotClick(object sender, RoutedEventArgs e)
	{
		this.m_B?.Invoke();
	}

	private void OnSettingsClick(object sender, RoutedEventArgs e)
	{
		this.m_m.Stop();
		this.m_M.Stop();
		this.m_az = false;
		this.m_BB = false;
		cc();
		this.m_b?.Invoke();
	}

	public void A(global::C.y P_0, global::C.Z P_1)
	{
		I();
		this.m_A = P_0;
		this.m_A = P_1;
		this.m_F = true;
		P_0.Changed += OnHistoryChanged;
		P_1.Captured += OnClipboardCaptured;
		cc();
	}

	public void I()
	{
		global::C.y y = this.m_A;
		if (y != null)
		{
			y.Changed -= OnHistoryChanged;
		}
		global::C.Z z = this.m_A;
		if (z != null)
		{
			z.Captured -= OnClipboardCaptured;
		}
		this.m_A = null;
		this.m_A = null;
		this.m_A = IslandTab.Now;
		this.m_C = null;
		this.C.ItemsSource = null;
		cc();
	}

	private void i()
	{
		this.A.Content = global::a.A.Island_Tab_Now;
		this.n.ToolTip = global::a.A.Island_Screenshot;
		AutomationProperties.SetName(this.n, global::a.A.Island_Screenshot);
		this.n.Content = global::a.A.Island_Screenshot_Short;
		this.N.Content = global::a.A.Island_SendReceive;
		this.N.ToolTip = global::a.A.File_HubTitle;
		AutomationProperties.SetName(this.N, global::a.A.File_HubTitle);
		this.o.Content = global::a.A.Phone_Button;
		this.o.ToolTip = global::a.A.Phone_Title;
		AutomationProperties.SetName(this.o, global::a.A.Phone_Title);
		this.A.Content = global::a.A.Tools_Title;
		this.A.ToolTip = global::a.A.Tools_BarTip;
		AutomationProperties.SetName(this.A, global::a.A.Tools_Title);
		this.P.Content = global::a.A.Island_Settings;
		this.a.Content = global::a.A.Island_Tab_Clipboard;
		this.au.Text = global::a.A.Clip_Hint;
		this.aV.Text = global::a.A.Clip_Empty;
		this.s.Content = global::a.A.Clip_Clear;
	}

	private void OnClipboardCaptured()
	{
		if (base.IsVisible && this.m_A != IslandMode.Hidden)
		{
			J();
		}
	}

	private void J()
	{
		global::C.x x = this.m_A?.Items.MaxBy((global::C.x P_0) => P_0.CopiedAt);
		if ((object)x != null)
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			string text = x.Kind switch
			{
				ClipboardKind.Text => global::a.A.A(global::a.A.Toast_CopiedText, (x.Text?.Length ?? 0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), currentCulture)), 
				ClipboardKind.Image => global::a.A.A(global::a.A.Toast_CopiedPicture, x.PixelWidth, x.PixelHeight), 
				ClipboardKind.Files => global::a.A.A(global::a.A.Toast_CopiedFiles, x.Files?.Count ?? 0), 
				_ => null, 
			};
			A(ToastKind.Copied, global::a.A.Toast_Copied, text);
		}
	}

	private global::B.p j()
	{
		System.Windows.Point point = this.c.PointToScreen(new System.Windows.Point(0.0, 0.0));
		System.Windows.Point point2 = this.c.PointToScreen(new System.Windows.Point(this.c.ActualWidth, this.c.ActualHeight));
		System.Windows.Point bottomCenter = new System.Windows.Point((point.X + point2.X) / 2.0, point2.Y);
		double halfFlat = Math.Max(2.0, this.c.ActualWidth / 2.0 - ShellRadius) * Scale * VisualTreeHelper.GetDpi(this.c).DpiScaleX;
		return new global::B.p(bottomCenter, halfFlat, new Rect(point, point2));
	}

	private void K()
	{
		double num = Math.Min(0.3, 14.0 / Math.Max(this.c.ActualWidth, 1.0));
		double num2 = Math.Min(0.3, 9.0 / Math.Max(this.c.ActualHeight, 1.0));
		this.C.BeginAnimation(ScaleTransform.ScaleXProperty, A(num));
		this.C.BeginAnimation(ScaleTransform.ScaleYProperty, A(num2));
	}

	private void k()
	{
		double num = Math.Min(0.3, 14.0 / Math.Max(this.c.ActualWidth, 1.0));
		double num2 = Math.Min(0.3, 9.0 / Math.Max(this.c.ActualHeight, 1.0));
		this.C.BeginAnimation(ScaleTransform.ScaleXProperty, A(num, 0.5));
		this.C.BeginAnimation(ScaleTransform.ScaleYProperty, A(num2, -0.8));
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0, double P_1)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		SineEase easingFunction = new SineEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		(int, double)[] array = new(int, double)[5]
		{
			(0, 1.0),
			(70, 1.0 + P_0 * P_1),
			(170, 1.0 - P_0 * P_1 * 0.45),
			(260, 1.0 + P_0 * P_1 * 0.15),
			(340, 1.0)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, value) = array[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(num)), easingFunction));
		}
		return doubleAnimationUsingKeyFrames;
	}

	private static DoubleAnimationUsingKeyFrames A(double P_0)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
		SineEase easingFunction = new SineEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		(int, double)[] array = new(int, double)[5]
		{
			(0, 1.0),
			(300, 1.0 + P_0),
			(430, 1.0 - P_0 * 0.3),
			(540, 1.0 + P_0 * 0.12),
			(660, 1.0)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, value) = array[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(num)), easingFunction));
		}
		return doubleAnimationUsingKeyFrames;
	}

	private PetMood L()
	{
		return global::b.I.A(this.m_A, DateTimeOffset.UtcNow, MusicListening);
	}

	private void l()
	{
		this.A.Mood = PetMood.Sleeping;
		Visibility visibility = (this.m_ag ? Visibility.Hidden : Visibility.Visible);
		this.A.Visibility = visibility;
		this.D.Visibility = ((!this.m_E) ? Visibility.Hidden : visibility);
		this.a.Visibility = ((this.m_E && LivePhoneCount == 0) ? visibility : Visibility.Collapsed);
		this.B.Visibility = (this.m_E ? visibility : Visibility.Collapsed);
		this.C.Visibility = (this.m_E ? visibility : Visibility.Collapsed);
		M();
		if (this.m_E)
		{
			PetMood petMood = L();
			this.G.Visibility = p(this.m_A.Sessions.Count == 0 && (object)this.m_A == null);
			this.a.Mood = petMood;
			this.B.Mood = PetMood.Happy;
			this.C.Mood = petMood;
			this.b.Mood = petMood;
			TextBlock textBlock = this.at;
			textBlock.Text = petMood switch
			{
				PetMood.Working => global::a.A.Pet_Working, 
				PetMood.NeedsApproval => global::a.A.Pet_NeedsApproval, 
				PetMood.NeedsInput => global::a.A.Pet_NeedsInput, 
				PetMood.Happy => global::a.A.Pet_Done, 
				_ => global::a.A.Pet_Sleeping, 
			};
		}
	}

	private void M()
	{
		ImageBrush imageBrush = A(this.m_A?.Artwork);
		bool flag = PetListensOnCard && !this.m_ag;
		if (flag)
		{
			this.w.Background = System.Windows.Media.Brushes.Transparent;
		}
		else
		{
			A(this.w, imageBrush);
		}
		this.j.Visibility = p(!flag && imageBrush == null);
		this.b.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void m()
	{
		if (this.m_E)
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				l();
				this.B.a();
				this.C.a();
				A(System.Windows.Media.Color.FromRgb(48, 209, 88));
			});
		}
	}

	private void N()
	{
		if (this.m_E)
		{
			this.m_g = true;
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(n));
		}
	}

	private void n()
	{
		if (!this.m_g || !this.m_E)
		{
			return;
		}
		if (this.m_ag)
		{
			global::b.g g = this.m_A;
			if (g != null && g.IsVisible)
			{
				g.A();
				goto IL_008e;
			}
		}
		PetView petView = new PetView[4] { this.A, this.a, this.B, this.C }.FirstOrDefault((PetView P_0) => P_0.IsVisible);
		if (petView != null)
		{
			petView.a();
			goto IL_008e;
		}
		return;
		IL_008e:
		this.m_g = false;
		A(System.Windows.Media.Color.FromRgb(48, 209, 88));
	}

	private void A(System.Windows.Media.Color P_0)
	{
		if (!this.m_aA)
		{
			this.C.Visibility = Visibility.Visible;
		}
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(1600L);
		CubicEase easingFunction = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation(0.95, 0.25, timeSpan)
		{
			EasingFunction = easingFunction
		};
		doubleAnimation.Completed += delegate
		{
			IslandView? islandView = this.m_A;
			if (islandView.HasValue)
			{
				IslandView valueOrDefault = islandView.GetValueOrDefault();
				if (A(valueOrDefault))
				{
					this.C.Visibility = Visibility.Collapsed;
				}
			}
		};
		this.A.BeginAnimation(DropShadowEffect.ColorProperty, new ColorAnimation(P_0, System.Windows.Media.Color.FromRgb(11, 28, 49), timeSpan)
		{
			EasingFunction = easingFunction
		});
		this.A.BeginAnimation(DropShadowEffect.OpacityProperty, doubleAnimation);
		this.A.BeginAnimation(DropShadowEffect.BlurRadiusProperty, new DoubleAnimation(48.0, 36.0, timeSpan)
		{
			EasingFunction = easingFunction
		});
	}

	private IslandTab O()
	{
		if (this.m_A.Pending.Count > 0)
		{
			return IslandTab.Now;
		}
		IslandTab islandTab;
		switch (this.m_A)
		{
		case IslandTab.Clipboard:
			if (!ClipboardActive)
			{
				islandTab = IslandTab.Now;
				break;
			}
			goto default;
		case IslandTab.Notes:
			if (!NotesActive)
			{
				islandTab = IslandTab.Now;
				break;
			}
			goto default;
		case IslandTab.Bookmarks:
			if (!BookmarksActive)
			{
				islandTab = IslandTab.Now;
				break;
			}
			goto default;
		case IslandTab.Friends:
			if (!FriendsAvailable)
			{
				islandTab = IslandTab.Now;
				break;
			}
			goto default;
		case IslandTab.Garden:
			if (!GardenAvailable)
			{
				islandTab = IslandTab.Now;
				break;
			}
			goto default;
		case IslandTab.Incense:
			if (!IncenseAvailable)
			{
				islandTab = IslandTab.Now;
				break;
			}
			goto default;
		default:
			islandTab = this.m_A;
			break;
		}
		IslandTab islandTab2 = islandTab;
		if (islandTab2 != IslandTab.Now || NowHasContent)
		{
			return islandTab2;
		}
		if (!ClipboardActive)
		{
			if (!NotesActive)
			{
				if (!BookmarksActive)
				{
					if (!GardenAvailable)
					{
						return IslandTab.Now;
					}
					return IslandTab.Garden;
				}
				return IslandTab.Bookmarks;
			}
			return IslandTab.Notes;
		}
		return IslandTab.Clipboard;
	}

	private void o()
	{
		bool clipboardActive = ClipboardActive;
		IslandTab islandTab = O();
		this.V.Visibility = p(clipboardActive || NotesActive || BookmarksActive || FriendsAvailable || GardenAvailable || IncenseAvailable);
		this.A.Visibility = p(islandTab == IslandTab.Now || NowHasContent);
		this.a.Visibility = p(clipboardActive);
		this.B.Visibility = p(NotesActive);
		this.b.Visibility = p(BookmarksActive);
		this.C.Visibility = p(FriendsAvailable);
		this.c.Visibility = p(GardenAvailable);
		this.D.Visibility = p(IncenseAvailable);
		bool flag = GardenAvailable && aq();
		this.o.Visibility = p(flag);
		AutomationProperties.SetHelpText(this.c, flag ? global::a.A.Garden_Behind : string.Empty);
		this.n.Visibility = p(this.m_G);
		this.O.Visibility = p(this.m_an);
		this.N.Visibility = p(this.m_A != null);
		this.o.Visibility = p(this.m_A != null && OpenInbox != null);
		this.u.Visibility = Visibility.Visible;
		this.d.Width = new GridLength(((object)this.m_A != null) ? 262 : 0);
		UIElement[] source = new UIElement[7] { this.p, this.q, this.R, this.V, this.r, this.x, this.X };
		UIElement uIElement = source.FirstOrDefault((UIElement P_0) => P_0.Visibility == Visibility.Visible);
		this.p.Visibility = p(islandTab == IslandTab.Now);
		this.q.Visibility = p(islandTab == IslandTab.Clipboard);
		this.R.Visibility = p(islandTab == IslandTab.Notes);
		this.V.Visibility = p(islandTab == IslandTab.Bookmarks);
		this.r.Visibility = p(islandTab == IslandTab.Friends);
		this.x.Visibility = p(islandTab == IslandTab.Garden);
		this.X.Visibility = p(islandTab == IslandTab.Incense);
		this.m_e = true;
		try
		{
			this.A.IsChecked = islandTab == IslandTab.Now;
			this.a.IsChecked = islandTab == IslandTab.Clipboard;
			this.B.IsChecked = islandTab == IslandTab.Notes;
			this.b.IsChecked = islandTab == IslandTab.Bookmarks;
			this.C.IsChecked = islandTab == IslandTab.Friends;
			this.c.IsChecked = islandTab == IslandTab.Garden;
			this.D.IsChecked = islandTab == IslandTab.Incense;
		}
		finally
		{
			this.m_e = false;
		}
		if (clipboardActive && this.m_F && !this.m_f)
		{
			p();
		}
		if (NotesActive && this.m_aa)
		{
			bd();
		}
		bool flag2 = cb() == IslandMode.Expanded;
		A(islandTab == IslandTab.Bookmarks && flag2);
		aI();
		if (islandTab == IslandTab.Friends && flag2)
		{
			ai();
		}
		else
		{
			this.m_A?.Invoke(obj: false);
		}
		F(islandTab == IslandTab.Garden && flag2);
		g(islandTab == IslandTab.Incense && flag2);
		if (!flag2 || islandTab != IslandTab.Clipboard)
		{
			this.A.A();
		}
		if (!flag2 || islandTab != IslandTab.Notes)
		{
			this.a.A();
		}
		if (!flag2)
		{
			B(false);
		}
		UIElement uIElement2 = source.First((UIElement P_0) => P_0.Visibility == Visibility.Visible);
		if (uIElement != null && uIElement2 != uIElement)
		{
			A(uIElement2, 8.0, 400.0);
		}
	}

	private static void A(UIElement P_0, double P_1, double P_2, double P_3 = 0.0)
	{
		TranslateTransform translateTransform = (TranslateTransform)(P_0.RenderTransform = new TranslateTransform(0.0, P_1));
		P_0.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, P_2, Motion.EaseOut, P_3));
		translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(P_1, 0.0, P_2, Motion.EaseOut, P_3));
	}

	private void A(ItemsControl P_0, double P_1 = 45.0)
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			for (int i = 0; i < P_0.Items.Count; i++)
			{
				if (P_0.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement)
				{
					A(uIElement, 8.0, 400.0, Math.Min((double)i * P_1, 400.0));
				}
			}
		});
	}

	private void OnTabChecked(object sender, RoutedEventArgs e)
	{
		if (!this.m_e && sender is System.Windows.Controls.RadioButton { IsChecked: var isChecked } radioButton && (isChecked ?? false))
		{
			this.m_A = ((radioButton == this.a) ? IslandTab.Clipboard : ((radioButton == this.B) ? IslandTab.Notes : ((radioButton == this.b) ? IslandTab.Bookmarks : ((radioButton == this.C) ? IslandTab.Friends : ((radioButton == this.c) ? IslandTab.Garden : ((radioButton == this.D) ? IslandTab.Incense : IslandTab.Now))))));
			cc();
		}
	}

	private void OnHistoryChanged()
	{
		this.m_F = true;
		if (this.m_A == IslandMode.Expanded && !this.m_f)
		{
			cc();
		}
	}

	private void P()
	{
		this.m_F = true;
		if (this.q.Visibility == Visibility.Visible && !this.m_f)
		{
			p();
		}
	}

	private System.Windows.Controls.Button? a(long P_0)
	{
		if (this.C.ItemsSource is IEnumerable<global::B.x> source)
		{
			global::B.x x = source.FirstOrDefault((global::B.x x2) => x2.Entry.Id == P_0);
			if ((object)x != null)
			{
				this.C.UpdateLayout();
				if (!(this.C.ItemContainerGenerator.ContainerFromItem(x) is ContentPresenter contentPresenter))
				{
					return null;
				}
				return contentPresenter.ContentTemplate?.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRg(), contentPresenter) as System.Windows.Controls.Button;
			}
		}
		return null;
	}

	private void p()
	{
		global::C.y y = this.m_A;
		if (y != null)
		{
			this.m_F = false;
			DateTimeOffset A = DateTimeOffset.UtcNow;
			this.m_A = A;
			IReadOnlyList<global::C.X> folders = y.Folders;
			string text = this.A(IslandTab.Clipboard, folders);
			if (text != null)
			{
				this.m_C = text;
			}
			if (this.m_C != null && folders.All((global::C.X P_0) => P_0.Id != this.m_C))
			{
				this.m_C = null;
			}
			Dictionary<string, string> A2 = folders.ToDictionary((global::C.X P_0) => P_0.Id, (global::C.X P_0) => P_0.Name);
			bool A3 = this.m_C != null;
			List<global::B.x> list = y.A(this.m_C).Select(delegate(global::C.x P_0)
			{
				global::B.x obj = IslandWindow.A(P_0, A, A3 ? null : A2.GetValueOrDefault(P_0.FolderId ?? string.Empty), this.m_A != null).A();
				obj.Progress = this.m_A.GetValueOrDefault(P_0.Id);
				return obj;
			}).ToList();
			bool num = this.m_c != this.m_C;
			this.m_c = this.m_C;
			this.C.ItemsSource = list;
			this.A.A(new global::B.S(global::a.A.Clip_AllItems, AllGlyph, y.Count.ToString(CultureInfo.CurrentCulture), IslandWindow.A(folders, y.a), this.m_C, this.m_C == null));
			if (num)
			{
				this.A(this.C);
			}
			this.aV.Visibility = p(list.Count == 0);
			this.aV.Text = (A3 ? global::a.A.Clip_FolderEmpty : global::a.A.Clip_Empty);
			this.s.Visibility = p(!A3);
			this.s.IsEnabled = y.Items.Any((global::C.x P_0) => !P_0.Pinned && P_0.FolderId == null);
			bool flag = this.m_A?.Paused ?? false;
			this.S.Content = global::A.J.A(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRh() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRH());
			this.S.ToolTip = (flag ? global::a.A.Clip_Resume : global::a.A.Clip_Pause);
			AutomationProperties.SetName(this.S, flag ? global::a.A.Clip_Resume : global::a.A.Clip_Pause);
			this.au.Text = (flag ? global::a.A.Clip_PausedNote : global::a.A.Clip_Hint);
			this.au.SetResourceReference(TextBlock.ForegroundProperty, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		}
	}

	private void Q()
	{
		if (this.q.Visibility == Visibility.Visible && !this.m_f && DateTimeOffset.UtcNow - this.m_A > IslandWindow.m_a)
		{
			this.m_F = true;
			p();
		}
	}

	internal unsafe static global::B.x A(global::C.x P_0, DateTimeOffset P_1, string? folderName, bool P_3 = false)
	{
		object obj = P_0.Kind switch
		{
			ClipboardKind.Text => (d(P_0.Text ?? string.Empty), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ais())), 
			ClipboardKind.Bundle => (a(P_0), BundleGlyph), 
			ClipboardKind.Files => (B(P_0.Files), FolderGlyph), 
			_ => (global::a.A.A(global::a.A.Clip_Image, P_0.PixelWidth, P_0.PixelHeight), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKM())), 
		};
		string item = ((ValueTuple<string, Geometry>*)(&obj))->Item1;
		Geometry item2 = ((ValueTuple<string, Geometry>*)(&obj))->Item2;
		List<string> list = new List<string>();
		if (P_0.Saved)
		{
			list.Add(global::a.A.Clip_Saved);
		}
		bool flag = P_0.Kind == ClipboardKind.Bundle && !string.IsNullOrWhiteSpace(P_0.Text);
		if (flag)
		{
			IReadOnlyList<global::C.V> images = P_0.Images;
			if (images != null && images.Count > 0)
			{
				list.Add(global::a.A.A(global::a.A.Clip_Images, images.Count));
			}
		}
		IReadOnlyList<global::C.V> images2;
		if (P_0.Kind == ClipboardKind.Bundle)
		{
			IReadOnlyList<string> files = P_0.Files;
			if (files != null && files.Count > 0)
			{
				if (!flag)
				{
					images2 = P_0.Images;
					if (images2 == null || images2.Count <= 0)
					{
						goto IL_0190;
					}
				}
				list.Add(global::a.A.A(global::a.A.Clip_Files, files.Count));
			}
		}
		goto IL_0190;
		IL_0315:
		object meta;
		object thumbnail;
		int pinned;
		object pinGlyph;
		string pinTip;
		object clip_Delete;
		object clip_Copy;
		int shareable;
		int copyable;
		return new global::B.x(P_0, item, (string)meta, item2, (ImageSource?)thumbnail, (byte)pinned != 0, (Geometry)pinGlyph, pinTip, (string)clip_Delete, (string)clip_Copy, (byte)shareable != 0, (byte)copyable != 0);
		IL_0190:
		if (!string.IsNullOrEmpty(P_0.SourceApp))
		{
			list.Add(P_0.SourceApp);
		}
		list.Add(A(P_1 - P_0.CopiedAt));
		if (P_0.Kind == ClipboardKind.Text)
		{
			string text = P_0.Text;
			if (text != null && text.Length > 140)
			{
				list.Add(global::a.A.A(global::a.A.Clip_Chars, text.Length.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), CultureInfo.CurrentCulture)));
				goto IL_025b;
			}
		}
		if (P_0.Kind == ClipboardKind.Files)
		{
			IReadOnlyList<string> files2 = P_0.Files;
			if (files2 != null && files2.Count > 1)
			{
				list.Add(global::a.A.A(global::a.A.Clip_Files, files2.Count));
			}
		}
		goto IL_025b;
		IL_025b:
		if (!string.IsNullOrEmpty(folderName))
		{
			list.Add(folderName);
		}
		pinTip = (P_0.Pinned ? global::a.A.Clip_Unpin : global::a.A.Clip_Pin);
		meta = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO(), list);
		thumbnail = P_0.Thumbnail;
		pinned = (P_0.Pinned ? 1 : 0);
		pinGlyph = global::A.J.A(P_0.Pinned ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRi() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRI());
		clip_Delete = global::a.A.Clip_Delete;
		clip_Copy = global::a.A.Clip_Copy;
		shareable = ((P_3 && A(P_0).HasValue) ? 1 : 0);
		images2 = P_0.Images;
		if (images2 == null || images2.Count <= 0)
		{
			IReadOnlyList<string> files3 = P_0.Files;
			if (files3 == null || files3.Count <= 0)
			{
				copyable = ((P_0.Kind != ClipboardKind.Image) ? 1 : 0);
				goto IL_0315;
			}
		}
		copyable = 0;
		goto IL_0315;
	}

	internal static (byte[]? Png, string? Path)? A(global::C.x P_0)
	{
		if (P_0.Kind == ClipboardKind.Image)
		{
			byte[] pngBytes = P_0.PngBytes;
			if (pngBytes == null)
			{
				return null;
			}
			return (pngBytes, null);
		}
		if (!string.IsNullOrWhiteSpace(P_0.Text))
		{
			return null;
		}
		IReadOnlyList<global::C.V> readOnlyList = P_0.Images ?? Array.Empty<global::C.V>();
		IReadOnlyList<string> readOnlyList2 = P_0.Files ?? Array.Empty<string>();
		int count = readOnlyList.Count;
		int count2 = readOnlyList2.Count;
		switch (count)
		{
		case 1:
			if (count2 != 0)
			{
				break;
			}
			return (readOnlyList[0].Png, null);
		case 0:
			if (count2 != 1)
			{
				break;
			}
			return (null, readOnlyList2[0]);
		}
		return null;
	}

	private static string a(global::C.x P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0.Text))
		{
			return d(P_0.Text);
		}
		IReadOnlyList<global::C.V> images = P_0.Images;
		if (images != null)
		{
			int count = images.Count;
			if (count > 1)
			{
				IReadOnlyList<global::C.V> readOnlyList = images;
				return global::a.A.A(global::a.A.Clip_Images, readOnlyList.Count);
			}
			if (count == 1)
			{
				return global::a.A.A(global::a.A.Clip_Image, images[0].PixelWidth, images[0].PixelHeight);
			}
		}
		return B(P_0.Files);
	}

	internal static string d(string P_0)
	{
		string text = ((P_0.Length > 400) ? P_0.Substring(0, 400) : P_0);
		return string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
	}

	private static string B(IReadOnlyList<string>? files)
	{
		if (files == null || files.Count <= 0)
		{
			return string.Empty;
		}
		string fileName = System.IO.Path.GetFileName(files[0].TrimEnd('\\', '/'));
		if (files.Count != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(fileName);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBG());
			defaultInterpolatedStringHandler.AppendFormatted(files.Count - 1);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return fileName;
	}

	internal static string A(TimeSpan P_0)
	{
		if (P_0 < TimeSpan.FromMinutes(1L))
		{
			return global::a.A.Clip_Ago_Now;
		}
		if (P_0 < TimeSpan.FromHours(1))
		{
			return global::a.A.A(global::a.A.Clip_Ago_Minutes, (int)P_0.TotalMinutes);
		}
		if (!(P_0 < TimeSpan.FromDays(1)))
		{
			return global::a.A.A(global::a.A.Clip_Ago_Days, (int)P_0.TotalDays);
		}
		return global::a.A.A(global::a.A.Clip_Ago_Hours, (int)P_0.TotalHours);
	}

	private void OnClipRowDown(object sender, MouseButtonEventArgs e)
	{
		if (!A(e.OriginalSource as DependencyObject, (DependencyObject)sender) && sender is FrameworkElement { Tag: global::B.x tag })
		{
			this.m_A = tag;
			this.m_B = e.GetPosition(this);
		}
	}

	private void OnClipRowMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		global::B.x x = this.m_A;
		if ((object)x != null && e.LeftButton == MouseButtonState.Pressed)
		{
			Vector vector = e.GetPosition(this) - this.m_B;
			if (!(Math.Abs(vector.X) < SystemParameters.MinimumHorizontalDragDistance) || !(Math.Abs(vector.Y) < SystemParameters.MinimumVerticalDragDistance))
			{
				this.m_A = null;
				A((DependencyObject)sender, x);
			}
		}
	}

	private void OnClipRowUp(object sender, MouseButtonEventArgs e)
	{
		global::B.x x = this.m_A;
		if ((object)x != null)
		{
			this.m_A = null;
			A(x);
		}
	}

	private void OnClipRowLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		this.m_A = null;
	}

	private void OnClipCopy(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.x tag })
		{
			global::B.o.A(A(tag), sender);
		}
	}

	private void A(DependencyObject P_0, global::B.x P_1)
	{
		System.Windows.DataObject dataObject = global::c.B.A(P_1.Entry, TimeProvider.System);
		if (dataObject == null)
		{
			A(global::a.A.Clip_DragFailed, true);
			return;
		}
		this.m_f = true;
		this.m_A = P_1.Entry.Id;
		this.m_m.Stop();
		this.m_M.Stop();
		if (this.m_A == null)
		{
			this.m_A = new global::B.P();
		}
		A(this.m_A, P_1);
		System.Windows.GiveFeedbackEventHandler handler = delegate(object obj, System.Windows.GiveFeedbackEventArgs e)
		{
			this.m_A.A(e);
		};
		DragDrop.AddGiveFeedbackHandler(P_0, handler);
		try
		{
			if (DragDrop.DoDragDrop(P_0, dataObject, System.Windows.DragDropEffects.Copy) != System.Windows.DragDropEffects.None)
			{
				this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akl());
			}
		}
		catch (COMException)
		{
			A(global::a.A.Clip_DragFailed, true);
		}
		finally
		{
			DragDrop.RemoveGiveFeedbackHandler(P_0, handler);
			this.m_A.A();
			this.m_f = false;
			this.m_A = null;
			q();
			if (this.m_F)
			{
				cc();
			}
		}
	}

	private static void A(global::B.P P_0, global::B.x P_1)
	{
		global::C.x entry = P_1.Entry;
		if (entry.Kind == ClipboardKind.Bundle && string.IsNullOrWhiteSpace(entry.Text))
		{
			IReadOnlyList<global::C.V> images = entry.Images;
			if (images != null && images.Count > 0)
			{
				P_0.A(images.Select((global::C.V v) => v.Thumbnail).ToList());
				return;
			}
		}
		if (entry.Kind == ClipboardKind.Image)
		{
			P_0.A(new global::A.f<ImageSource>(P_1.Thumbnail));
		}
		else
		{
			P_0.A(P_1.Glyph, P_1.Preview);
		}
	}

	private void q()
	{
		this.m_BA = PointerOnIsland;
		if (!this.m_BA && !this.m_f && !DetailOpening && this.m_A == null)
		{
			this.m_m.Interval = IslandWindow.m_T;
			this.m_m.Start();
		}
	}

	private bool A(global::B.x P_0)
	{
		this.m_A?.B();
		bool flag = global::c.B.a(P_0.Entry, TimeProvider.System);
		c(flag);
		A(flag ? global::a.A.Clip_Copied : global::a.A.Clip_CopyFailed, !flag);
		return flag;
	}

	public void R()
	{
		A(global::a.A.Detail_SaveFailed, true);
	}

	private global::B.p r()
	{
		return j();
	}

	global::B.p global::B.Q.A()
	{
		//ILSpy generated this explicit interface implementation from .override directive in r
		return this.r();
	}

	private void S()
	{
		this.m_A?.B();
	}

	void global::B.F.A()
	{
		//ILSpy generated this explicit interface implementation from .override directive in S
		this.S();
	}

	private void C(bool P_0)
	{
		c(P_0);
	}

	void global::B.F.A(bool P_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in C
		this.C(P_0);
	}

	private void c(bool P_0)
	{
		if (P_0)
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akL());
		}
	}

	private void s()
	{
		k();
	}

	void global::B.Q.a()
	{
		//ILSpy generated this explicit interface implementation from .override directive in s
		this.s();
	}

	private void T()
	{
		K();
	}

	void global::B.Q.B()
	{
		//ILSpy generated this explicit interface implementation from .override directive in T
		this.T();
	}

	private void t()
	{
		CU();
		this.m_m.Stop();
		this.m_M.Stop();
		this.m_BA = PointerOnIsland;
		if (this.m_az)
		{
			this.m_az = false;
			cc();
		}
	}

	void global::B.Q.b()
	{
		//ILSpy generated this explicit interface implementation from .override directive in t
		this.t();
	}

	private void U()
	{
		q();
	}

	void global::B.Q.C()
	{
		//ILSpy generated this explicit interface implementation from .override directive in U
		this.U();
	}

	private void A(string P_0, bool P_1)
	{
		if (P_1)
		{
			(this.m_A ?? (this.m_A = new global::b.R(bL))).A(P_0);
			return;
		}
		this.aU.Text = P_0;
		this.aU.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		this.m_B.Stop();
		this.m_B.Start();
	}

	private void OnClipPin(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.x tag })
		{
			this.m_A?.a(tag.Entry.Id);
		}
	}

	private void OnClipDelete(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.x tag })
		{
			this.m_A?.B(tag.Entry.Id);
		}
	}

	private void OnClipClear(object sender, RoutedEventArgs e)
	{
		this.m_A?.a();
	}

	private static List<global::B.r> A(IEnumerable<global::C.X> P_0, Func<string, int> P_1)
	{
		return P_0.Select((global::C.X x, int num) => new global::B.r(x.Id, x.Name, A(num), P_1(x.Id).ToString(CultureInfo.CurrentCulture))).ToList();
	}

	private string? A(IslandTab P_0, IEnumerable<global::C.X> P_1)
	{
		(IslandTab, string)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(IslandTab Tab, string Name) A = tuple.GetValueOrDefault();
			if (A.Tab == P_0)
			{
				global::C.X x = P_1.FirstOrDefault((global::C.X x2) => string.Equals(x2.Name, A.Name, StringComparison.CurrentCultureIgnoreCase));
				if ((object)x != null)
				{
					this.m_A = null;
					return x.Id;
				}
			}
		}
		return null;
	}

	private void A(FolderColumn P_0, IslandTab P_1)
	{
		P_0.KeyboardWanted += delegate
		{
			B(true);
		};
		P_0.CreateRequested += delegate(string text)
		{
			this.m_A = (P_1, text);
			this.m_A?.Invoke(text);
		};
		P_0.RenameRequested += delegate(string arg, string arg2)
		{
			this.m_A?.Invoke(arg, arg2);
		};
		P_0.DeleteRequested += delegate(string obj)
		{
			this.m_a?.Invoke(obj);
		};
	}

	private void u()
	{
		A(this.A, IslandTab.Clipboard);
		this.A.Picked += delegate(string? P_0)
		{
			if (P_0 != this.m_C)
			{
				this.m_C = P_0;
				this.m_F = true;
				cc();
			}
		};
		this.A.FolderDragOver += delegate(string? _, System.Windows.DragEventArgs P_1)
		{
			long? num = this.m_A;
			if (num.HasValue)
			{
				P_1.Effects = System.Windows.DragDropEffects.Copy;
			}
		};
		this.A.FolderDrop += delegate(string? folderId, System.Windows.DragEventArgs P_1)
		{
			global::C.y y = this.m_A;
			if (y != null)
			{
				long? num = this.m_A;
				if (num.HasValue)
				{
					long A = num.GetValueOrDefault();
					global::C.x x = y.Items.FirstOrDefault((global::C.x x2) => x2.Id == A);
					if ((object)x != null && !(x.FolderId == folderId))
					{
						string text = ((folderId == null) ? null : y.Folders.FirstOrDefault((global::C.X x2) => x2.Id == folderId)?.Name);
						if (y.A(A, folderId))
						{
							this.A((text == null) ? global::a.A.Clip_RemovedFromFolder : global::a.A.A(global::a.A.Clip_SavedToFolder, text), false);
						}
						else
						{
							this.A(global::a.A.A(global::a.A.Clip_FoldersFull, 100), true);
						}
					}
				}
			}
		};
	}

	public void E(string P_0)
	{
		this.m_A = null;
		A(P_0, true);
	}

	private void OnClipPause(object sender, RoutedEventArgs e)
	{
		global::C.Z z = this.m_A;
		if (z != null)
		{
			z.Paused = !z.Paused;
			this.m_F = true;
			cc();
		}
	}

	private static bool A(DependencyObject? node, DependencyObject P_1)
	{
		while (node != null && node != P_1)
		{
			if (node is System.Windows.Controls.Primitives.ButtonBase)
			{
				return true;
			}
			node = ((node is Visual) ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node));
		}
		return false;
	}

	private void OnCommentsListLoaded(object sender, RoutedEventArgs e)
	{
		this.a.ItemsSource = this.m_A;
		this.a.ApplyTemplate();
		this.m_a = this.a.Template.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRJ(), this.a) as ScrollViewer;
		ScrollViewer scrollViewer = this.m_a;
		if (scrollViewer != null)
		{
			scrollViewer.ScrollChanged += delegate
			{
				if (Y() && this.m_C > 0)
				{
					this.m_C = 0;
					this.aH.Visibility = Visibility.Collapsed;
				}
			};
		}
		if (this.m_i)
		{
			return;
		}
		this.m_i = true;
		System.Windows.DataObject.AddPastingHandler(this.b, delegate(object P_0, DataObjectPastingEventArgs P_1)
		{
			if (P_1.DataObject.GetData(System.Windows.DataFormats.UnicodeText) is string text)
			{
				P_1.DataObject = new System.Windows.DataObject(System.Windows.DataFormats.UnicodeText, IslandWindow.e(text));
			}
		});
	}

	private void D(bool P_0)
	{
		z();
		this.m_A.Clear();
		this.m_A.Clear();
		this.m_A = null;
		this.m_C = 0;
		this.m_D = null;
		this.m_I = false;
		this.b.Text = this.m_a.GetValueOrDefault(DraftKey) ?? string.Empty;
		this.m_A = CommentsLoad.Ready;
		if (!P_0)
		{
			V();
		}
	}

	private void V()
	{
		aO aO = new aO();
		aO.A = this;
		global::C.s photos = Photos;
		if (photos == null)
		{
			return;
		}
		aO.A = this.m_aF;
		if (aO.A != null)
		{
			this.m_A = CommentsLoad.Loading;
			aO.A = ++this.m_b;
			global::C.S? obj = this.m_A;
			if ((object)obj == null || !obj.Connected)
			{
				this.m_A = CommentsLoad.Failed;
				return;
			}
			photos.a(aO.A);
			aO.A();
		}
	}

	public void OnComments(FriendsMessage message)
	{
		string text = this.m_aF;
		if (text == null)
		{
			return;
		}
		bool viewingMine = ViewingMine;
		if (!(message is CommentsLoaded commentsLoaded))
		{
			CommentAdded A = message as CommentAdded;
			if ((object)A != null)
			{
				if (!A.Mine || !(A.Uid == text))
				{
					return;
				}
				this.m_A.RemoveAll((B P_0) => P_0.Nonce == A.Nonce);
				if (!viewingMine)
				{
					IReadOnlyList<StoryComment>? readOnlyList = this.m_A;
					if (readOnlyList == null || !readOnlyList.Any((StoryComment P_0) => P_0.Id == A.Comment.Id))
					{
						IReadOnlyList<StoryComment> readOnlyList2 = this.m_A ?? Array.Empty<StoryComment>();
						int num = 0;
						StoryComment[] array = new StoryComment[1 + readOnlyList2.Count];
						foreach (StoryComment item in readOnlyList2)
						{
							array[num] = item;
							num++;
						}
						array[num] = A.Comment;
						this.m_A = new e<StoryComment>(array);
					}
				}
			}
			else
			{
				CommentRemoved A2 = message as CommentRemoved;
				if ((object)A2 == null)
				{
					if (!(message is CommentRefused commentRefused))
					{
						return;
					}
					if (commentRefused.Uid == text)
					{
						string A3 = commentRefused.Nonce;
						if (A3 != null)
						{
							int num2 = this.m_A.FindIndex((B P_0) => P_0.Nonce == A3);
							if (num2 >= 0)
							{
								if (commentRefused.Code == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQj())
								{
									this.m_D = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA(), new string[2]
									{
										this.m_A[num2].Text,
										this.b.Text.Trim()
									}.Where((string P_0) => P_0.Length > 0));
									this.m_A.RemoveAt(num2);
									bH();
									return;
								}
								if (commentRefused.Code == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK())
								{
									this.m_A = DateOnly.FromDateTime(DateTime.UtcNow);
								}
								List<B> list = this.m_A;
								B obj = this.m_A[num2].A();
								obj.Failed = true;
								list[num2] = obj;
								goto IL_0315;
							}
						}
					}
					if (commentRefused.Nonce != null || !(commentRefused.Uid == text) || this.m_A != CommentsLoad.Loading)
					{
						return;
					}
					this.m_A = CommentsLoad.Failed;
				}
				else
				{
					if (!(A2.Uid == text) || viewingMine)
					{
						return;
					}
					this.m_A = this.m_A?.Where((StoryComment P_0) => P_0.Id != A2.Id).ToList();
				}
			}
		}
		else
		{
			if (!(commentsLoaded.Uid == text) || viewingMine)
			{
				return;
			}
			this.m_A = commentsLoaded.Comments;
			this.m_A = CommentsLoad.Ready;
		}
		goto IL_0315;
		IL_0315:
		X();
	}

	private void OnCommentsToggle(object sender, RoutedEventArgs e)
	{
		this.m_H = !this.m_H;
		if (this.m_H)
		{
			this.m_aB = false;
		}
		j(true);
		bh();
	}

	private void v()
	{
		this.m_H = false;
		bh();
		this.ac.Focus();
	}

	private void OnCommentsRetry(object sender, RoutedEventArgs e)
	{
		W();
	}

	private async Task W()
	{
		global::C.s photos = Photos;
		if (photos == null)
		{
			return;
		}
		if (this.m_A?.Connected ?? false)
		{
			V();
			X();
			return;
		}
		this.m_A = CommentsLoad.Loading;
		this.m_I = !ViewingMine;
		int num = ++this.m_b;
		X();
		await photos.a();
		await Task.Delay(IslandWindow.m_l);
		if (num == this.m_b && this.m_A == CommentsLoad.Loading)
		{
			global::C.S? obj = this.m_A;
			if ((object)obj == null || !obj.Connected)
			{
				this.m_A = CommentsLoad.Failed;
				X();
			}
		}
	}

	private void OnCommentsToEnd(object sender, RoutedEventArgs e)
	{
		this.m_a?.ScrollToEnd();
	}

	private IReadOnlyList<StoryComment> w()
	{
		return (from P_0 in (!ViewingMine) ? (this.m_A ?? Array.Empty<StoryComment>()) : (this.m_A?.Comments ?? Array.Empty<StoryComment>())
			where !this.m_A.Contains(P_0.Id) && P_0.Id != this.m_A?.Comment.Id
			orderby P_0.Id
			select P_0).ToList();
	}

	private void X()
	{
		global::C.S s = this.m_A;
		bool viewingMine = ViewingMine;
		bool flag = this.m_aF != null && this.v.Visibility == Visibility.Visible;
		bool flag2 = flag && this.BX.Visibility != Visibility.Visible;
		if (this.m_I && (object)s != null && s.Connected)
		{
			this.m_I = false;
			V();
		}
		if (viewingMine)
		{
			this.m_A = (((object)s != null && s.Connected) ? CommentsLoad.Ready : ((this.m_A != CommentsLoad.Loading) ? CommentsLoad.Failed : CommentsLoad.Loading));
		}
		CommentsLoad commentsLoad = this.m_A;
		this.ac.Visibility = p(flag2);
		this.v.MinHeight = ((viewingMine && flag) ? 28 : 0);
		this.L.HorizontalAlignment = ((!(viewingMine && flag)) ? System.Windows.HorizontalAlignment.Center : System.Windows.HorizontalAlignment.Right);
		if (!flag2)
		{
			d(false);
			return;
		}
		IReadOnlyList<StoryComment> readOnlyList = w();
		int count = readOnlyList.Count;
		string text = ((commentsLoad != CommentsLoad.Ready) ? global::a.A.Comments_Label : (count switch
		{
			1 => global::a.A.Comments_One, 
			0 => viewingMine ? global::a.A.Comments_None : global::a.A.Comments_Zero, 
			_ => global::a.A.A(global::a.A.Comments_Many, count), 
		}));
		this.BL.Text = text;
		A(readOnlyList, commentsLoad == CommentsLoad.Ready, viewingMine);
		AutomationProperties.SetName(this.ac, global::a.A.A(this.m_H ? global::a.A.Comments_Hide : global::a.A.Comments_Show, text));
		d(this.m_H);
		if (this.m_h)
		{
			string text2 = ab();
			AutomationProperties.SetName(this.ai, viewingMine ? global::a.A.Comments_ColumnMine : global::a.A.A(global::a.A.Comments_Column, text2));
			this.N.Visibility = p(commentsLoad == CommentsLoad.Loading);
			a(this.N, commentsLoad == CommentsLoad.Loading);
			this.Bu.Text = global::a.A.Comments_Loading;
			bool flag3 = commentsLoad == CommentsLoad.Ready && count == 0 && this.m_A.Count == 0;
			this.n.Visibility = p(commentsLoad == CommentsLoad.Failed || flag3);
			this.BV.Text = ((commentsLoad == CommentsLoad.Failed) ? global::a.A.Comments_LoadFailed : global::a.A.Comments_None);
			this.Bv.Text = ((commentsLoad != CommentsLoad.Failed) ? (viewingMine ? global::a.A.Comments_EmptyMine : global::a.A.A(this.m_aD ? global::a.A.Comments_EmptyVideo : global::a.A.Comments_EmptyPhoto, text2)) : (this.m_aD ? global::a.A.Comments_LoadFailedVideo : global::a.A.Comments_LoadFailedPhoto));
			this.aG.Visibility = p(commentsLoad == CommentsLoad.Failed);
			this.aG.Content = global::a.A.Opened_Retry;
			bool flag4 = commentsLoad == CommentsLoad.Ready && (count > 0 || this.m_A.Count > 0);
			this.a.Visibility = p(flag4);
			AutomationProperties.SetName(this.a, global::a.A.A(global::a.A.Comments_ListLabel, count));
			A(flag4 ? A(readOnlyList) : new List<CommentRow>());
			this.aK.Visibility = p((object)this.m_A != null);
			this.BW.Text = global::a.A.Comments_Deleted;
			this.ag.Content = global::a.A.Comments_Undo;
			this.Bw.Text = global::a.A.A(global::a.A.Opened_New, this.m_C);
			AutomationProperties.SetName(this.aH, this.Bw.Text);
			this.aH.Visibility = p(this.m_C > 0 && (object)this.m_A == null);
			this.m_J = commentsLoad == CommentsLoad.Ready;
			x();
		}
	}

	private void A(IReadOnlyList<StoryComment> P_0, bool P_1, bool P_2)
	{
		bool flag = P_1 && !this.m_H && P_0.Count > 0;
		string name = (this.m_H ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY() : (flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ams() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()));
		this.ac.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, name);
		this.ac.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT() : ((P_1 && P_2 && P_0.Count == 0 && !this.m_H) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
		this.ac.BorderBrush = (flag ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(36, 0, 0, 0)) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY())));
		this.BL.FontWeight = ((P_1 && P_2 && P_0.Count == 0) ? FontWeights.SemiBold : FontWeights.Bold);
		string A = this.m_A?.MyUid;
		List<StoryComment> list = (flag ? (from storyComment in P_0.Reverse()
			where storyComment.Uid != A
			select storyComment).DistinctBy((StoryComment storyComment) => storyComment.Uid).Take(2).ToList() : new List<StoryComment>());
		this.i.Children.Clear();
		this.i.Visibility = p(list.Count > 0);
		this.ac.Padding = new Thickness((list.Count > 0) ? 5 : 12, 0.0, 12.0, 0.0);
		foreach (StoryComment item in list)
		{
			CommentRow commentRow = this.A(item);
			Border border = new Border
			{
				CornerRadius = new CornerRadius(7.6),
				BorderThickness = new Thickness(2.0),
				Margin = new Thickness((this.i.Children.Count != 0) ? (-6) : 0, 0.0, 0.0, 0.0)
			};
			System.Windows.Controls.Panel.SetZIndex(border, 2 - this.i.Children.Count);
			border.SetResourceReference(Border.BorderBrushProperty, name);
			border.SetResourceReference(Border.BackgroundProperty, name);
			border.Child = new AvatarView
			{
				Avatar = commentRow.Avatar,
				NameText = commentRow.Initial,
				Seed = commentRow.Uid,
				Size = 20.0
			};
			this.i.Children.Add(border);
		}
	}

	private void x()
	{
		bool viewingMine = ViewingMine;
		string text = ab();
		bool flag = this.m_A == DateOnly.FromDateTime(DateTime.UtcNow);
		this.aJ.Visibility = p(this.m_J && flag);
		this.m.Visibility = p(this.m_J && !flag);
		this.BS.Text = global::a.A.Comments_Limit;
		this.Bs.Text = global::a.A.Comments_LimitBody;
		string text2 = this.b.Text;
		bool flag2 = text2.Length >= 200;
		this.BT.Text = global::a.A.Comments_Placeholder;
		this.BT.Visibility = p(text2.Length == 0);
		bool isKeyboardFocused = this.b.IsKeyboardFocused;
		this.aj.BorderThickness = new Thickness((isKeyboardFocused || flag2) ? 1.5 : 1.0);
		if (flag2)
		{
			this.aj.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amu());
		}
		else if (isKeyboardFocused)
		{
			this.aj.BorderBrush = IslandWindow.m_C;
		}
		else
		{
			this.aj.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
		}
		bool flag3 = text2.Trim().Length > 0;
		this.af.IsEnabled = flag3;
		this.af.Opacity = (flag3 ? 1.0 : 0.3);
		this.af.ToolTip = global::a.A.Comments_SendTip;
		AutomationProperties.SetName(this.af, global::a.A.Comments_Send);
		string text3 = (viewingMine ? global::a.A.Comments_NoticeMine : global::a.A.A(global::a.A.Comments_Notice, text));
		string text4;
		if (!viewingMine)
		{
			global::C.s? photos = Photos;
			if (photos == null || !photos.CommentedOnce)
			{
				text4 = text3;
				goto IL_01fc;
			}
		}
		text4 = string.Empty;
		goto IL_01fc;
		IL_01fc:
		string text5 = text4;
		this.BU.Text = text5;
		this.b.ToolTip = ((text5.Length == 0) ? text3 : null);
		AutomationProperties.SetName(this.b, viewingMine ? global::a.A.Comments_InputLabelMine : global::a.A.A(global::a.A.Comments_InputLabel, text));
		this.Bt.Text = ((text2.Length >= 180) ? global::a.A.A(global::a.A.Comments_Count, text2.Length) : string.Empty);
		this.Bt.SetResourceReference(TextBlock.ForegroundProperty, flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amu() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		this.O.Visibility = p(text5.Length > 0 || this.Bt.Text.Length > 0);
	}

	private void d(bool P_0)
	{
		if (P_0 == this.m_h)
		{
			return;
		}
		this.m_h = P_0;
		this.ai.Visibility = p(P_0);
		if (!P_0)
		{
			this.m_C = 0;
			return;
		}
		this.m_A.Clear();
		this.m_C = 0;
		this.c.BeginAnimation(TranslateTransform.XProperty, Motion.Enabled ? Motion.FromTo(12.0, 0.0, 260.0, Motion.ListIn) : null);
		this.ai.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, Motion.Enabled ? 260 : 200, Motion.ListIn));
		base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			this.m_a?.ScrollToEnd();
		});
	}

	private List<CommentRow> A(IReadOnlyList<StoryComment> P_0)
	{
		List<CommentRow> list = ((IEnumerable<StoryComment>)P_0).Select((Func<StoryComment, CommentRow>)A).ToList();
		string uid = this.m_A?.MyUid ?? string.Empty;
		foreach (B item in this.m_A)
		{
			CommentRow commentRow = A(new StoryComment(0L, uid, null, null, item.Text, item.At));
			CommentRow commentRow2 = commentRow._003CClone_003E_0024();
			commentRow2.Key = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRj() + item.Nonce;
			commentRow2.Id = null;
			commentRow2.When = (item.Failed ? string.Empty : global::a.A.Comments_Sending);
			commentRow2.Opacity = (item.Failed ? 1.0 : 0.6);
			commentRow2.FailedShown = p(item.Failed);
			commentRow2.DeleteShown = Visibility.Collapsed;
			list.Add(commentRow2);
		}
		return list;
	}

	private CommentRow A(StoryComment P_0)
	{
		global::C.S s = this.m_A;
		bool flag = P_0.Uid == s?.MyUid;
		FriendInfo friendInfo = s?.List.FirstOrDefault((FriendInfo friendInfo2) => friendInfo2.Uid == P_0.Uid);
		string text = ((!flag) ? (P_0.Name ?? friendInfo?.Name) : s?.MyName);
		string avatar = ((!flag) ? (P_0.Avatar ?? friendInfo?.Avatar) : s?.MyAvatar);
		string text2 = (flag ? global::a.A.Comments_You : (text ?? global::a.A.Friends_Unnamed));
		string text3 = ((DateTimeOffset.UtcNow - P_0.At < TimeSpan.FromMinutes(1L)) ? global::a.A.Opened_JustNow : global::a.A.A(global::a.A.Opened_Ago, c(P_0.At)));
		bool flag2 = F(P_0.Text);
		bool flag3 = flag || ViewingMine;
		string deleteLabel = (flag ? global::a.A.Comments_DeleteMine : global::a.A.A(global::a.A.Comments_DeleteTheirs, (text ?? global::a.A.Friends_Unnamed).Split(' ')[0]));
		return new CommentRow(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRK() + P_0.Id, P_0.Id, P_0.Uid, text2, text, avatar, text3, P_0.Text, flag2 ? 20.0 : 12.5, flag2 ? 26.0 : 17.5, 1.0, Visibility.Collapsed, global::a.A.Comments_SendFailed, global::a.A.Opened_Retry, global::a.A.Comments_Discard, p(flag3), global::a.A.Comments_Delete, deleteLabel, global::a.A.A(global::a.A.Comments_Row, text ?? text2, text3, P_0.Text));
	}

	private void A(List<CommentRow> P_0)
	{
		HashSet<string> hashSet = P_0.Select((CommentRow commentRow) => commentRow.Key).ToHashSet();
		HashSet<string> A = this.m_A.Select((CommentRow commentRow) => commentRow.Key).ToHashSet();
		bool flag = this.m_A.Count == 0;
		bool A2 = Y();
		for (int num = this.m_A.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(this.m_A[num].Key))
			{
				this.m_A.RemoveAt(num);
			}
		}
		for (int num2 = 0; num2 < P_0.Count; num2++)
		{
			if (num2 < this.m_A.Count && this.m_A[num2].Key == P_0[num2].Key)
			{
				if (this.m_A[num2] != P_0[num2])
				{
					this.m_A[num2] = P_0[num2];
				}
			}
			else
			{
				this.m_A.Insert(num2, P_0[num2]);
			}
		}
		List<CommentRow> list = P_0.Where((CommentRow commentRow) => !A.Contains(commentRow.Key)).ToList();
		if (flag || list.Count == 0)
		{
			if (flag && P_0.Count > 0)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
				{
					this.m_a?.ScrollToEnd();
				});
			}
			return;
		}
		string A3 = this.m_A?.MyUid;
		List<CommentRow> list2 = list.Where((CommentRow commentRow) => commentRow.Uid != A3).ToList();
		if (list2.Count > 0 && !A2)
		{
			this.m_C += list2.Count;
			this.Bw.Text = global::a.A.A(global::a.A.Opened_New, this.m_C);
			this.aH.Visibility = Visibility.Visible;
			if (list2.Count == list.Count)
			{
				return;
			}
		}
		this.a.UpdateLayout();
		this.m_a?.ScrollToEnd();
		foreach (CommentRow item in list2.Where((CommentRow commentRow) => A2))
		{
			if (this.a.ItemContainerGenerator.ContainerFromItem(item) is ListBoxItem listBoxItem)
			{
				if (Motion.Enabled)
				{
					listBoxItem.BeginAnimation(FrameworkElement.MaxHeightProperty, Motion.FromTo(0.0, Math.Max(listBoxItem.ActualHeight, 30.0), 220.0, Motion.ListIn));
					listBoxItem.ApplyTemplate();
					(listBoxItem.Template.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRk(), listBoxItem) as Border)?.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(1.0, 0.0, 1400.0, null, 220.0));
				}
				listBoxItem.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, Motion.Enabled ? 220 : 200, Motion.ListIn));
			}
		}
	}

	private bool Y()
	{
		ScrollViewer scrollViewer = this.m_a;
		if (scrollViewer != null)
		{
			return scrollViewer.VerticalOffset >= scrollViewer.ScrollableHeight - 4.0;
		}
		return true;
	}

	private void OnCommentTextChanged(object sender, TextChangedEventArgs e)
	{
		if (this.b.Text.Contains('\n') || this.b.Text.Contains('\r'))
		{
			int caretIndex = this.b.CaretIndex;
			this.b.Text = IslandWindow.e(this.b.Text);
			this.b.CaretIndex = Math.Min(caretIndex, this.b.Text.Length);
		}
		y();
		x();
	}

	private void y()
	{
		if (this.m_aF != null)
		{
			if (this.b.Text.Length > 0)
			{
				this.m_a[DraftKey] = this.b.Text;
			}
			else
			{
				this.m_a.Remove(DraftKey);
			}
		}
	}

	private void OnCommentFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		x();
	}

	private void OnCommentKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			e.Handled = true;
			if (Keyboard.Modifiers == ModifierKeys.None)
			{
				Z();
			}
		}
	}

	private void OnCommentSend(object sender, RoutedEventArgs e)
	{
		Z();
	}

	private void Z()
	{
		string text = e(this.b.Text).Trim();
		if (text.Length != 0 && Photos != null && this.m_aF != null && !(this.m_A == DateOnly.FromDateTime(DateTime.UtcNow)))
		{
			this.b.Text = string.Empty;
			A(new B(Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS()), text, DateTimeOffset.UtcNow));
			X();
			this.m_a?.ScrollToEnd();
		}
	}

	private void A(B P_0)
	{
		aq aq = new aq();
		aq.A = this;
		aq.A = P_0;
		aq.A = this.m_aF;
		this.m_A.Add(aq.A);
		global::C.S? obj = this.m_A;
		if ((object)obj == null || !obj.Connected)
		{
			List<B> list = this.m_A;
			int index = list.Count - 1;
			B obj2 = aq.A.A();
			obj2.Failed = true;
			list[index] = obj2;
		}
		else
		{
			Photos.A(aq.A, aq.A.Text, aq.A.Nonce);
			aq.A();
		}
	}

	private void OnCommentRetry(object sender, RoutedEventArgs e)
	{
		CommentRow commentRow = IslandWindow.A(sender);
		if ((object)commentRow != null)
		{
			string A = commentRow.Key;
			B b = this.m_A.Find((B P_0) => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRj() + P_0.Nonce == A);
			if ((object)b != null)
			{
				this.m_A.Remove(b);
				B obj = b.A();
				obj.Nonce = Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
				obj.Failed = false;
				this.A(obj);
				X();
			}
		}
	}

	private void OnCommentDiscard(object sender, RoutedEventArgs e)
	{
		CommentRow commentRow = IslandWindow.A(sender);
		if ((object)commentRow != null)
		{
			string A = commentRow.Key;
			this.m_A.RemoveAll((B P_0) => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRj() + P_0.Nonce == A);
			X();
		}
	}

	private void OnCommentDelete(object sender, RoutedEventArgs e)
	{
		CommentRow commentRow = A(sender);
		if ((object)commentRow != null)
		{
			A(commentRow);
		}
	}

	private void OnCommentsListKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Delete && Keyboard.FocusedElement is ListBoxItem { DataContext: CommentRow { DeleteShown: Visibility.Visible } dataContext })
		{
			e.Handled = true;
			A(dataContext);
		}
	}

	private void A(CommentRow P_0)
	{
		aS CS_0024_003C_003E8__locals21 = new aS();
		CS_0024_003C_003E8__locals21.A = this;
		long? id = P_0.Id;
		if (!id.HasValue)
		{
			return;
		}
		CS_0024_003C_003E8__locals21.A = id.GetValueOrDefault();
		CS_0024_003C_003E8__locals21.A = this.m_aF;
		if (CS_0024_003C_003E8__locals21.A == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals21.A = w().FirstOrDefault((StoryComment storyComment) => storyComment.Id == CS_0024_003C_003E8__locals21.A);
		if ((object)CS_0024_003C_003E8__locals21.A == null)
		{
			return;
		}
		z();
		CS_0024_003C_003E8__locals21.A = null;
		CS_0024_003C_003E8__locals21.A = new DispatcherTimer(IslandWindow.m_C, DispatcherPriority.Normal, delegate
		{
			if (CS_0024_003C_003E8__locals21.A.m_A?.Timer == CS_0024_003C_003E8__locals21.A)
			{
				CS_0024_003C_003E8__locals21.A.z();
			}
		}, base.Dispatcher);
		DependencyObject dependencyObject = this.a.ItemContainerGenerator.ContainerFromItem(P_0);
		CS_0024_003C_003E8__locals21.A = dependencyObject as ListBoxItem;
		if (CS_0024_003C_003E8__locals21.A != null)
		{
			DoubleAnimation doubleAnimation = (Motion.Enabled ? Motion.FromTo(CS_0024_003C_003E8__locals21.A.ActualHeight, 0.0, 200.0) : null);
			DoubleAnimation doubleAnimation2 = Motion.FromTo(1.0, 0.0, 200.0);
			doubleAnimation2.Completed += delegate
			{
				CS_0024_003C_003E8__locals21.A.BeginAnimation(FrameworkElement.MaxHeightProperty, null);
				CS_0024_003C_003E8__locals21.A.BeginAnimation(UIElement.OpacityProperty, null);
				CS_0024_003C_003E8__locals21.A();
			};
			if (doubleAnimation != null)
			{
				CS_0024_003C_003E8__locals21.A.BeginAnimation(FrameworkElement.MaxHeightProperty, doubleAnimation);
			}
			CS_0024_003C_003E8__locals21.A.BeginAnimation(UIElement.OpacityProperty, doubleAnimation2);
		}
		else
		{
			CS_0024_003C_003E8__locals21.A();
		}
	}

	private void OnCommentUndo(object sender, RoutedEventArgs e)
	{
		b b = this.m_A;
		if ((object)b != null)
		{
			b.Timer.Stop();
			this.m_A = null;
			X();
			this.a.Focus();
		}
	}

	private void z()
	{
		b b = this.m_A;
		if ((object)b != null)
		{
			b.Timer.Stop();
			this.m_A = null;
			this.m_A.Add(b.Comment.Id);
			Photos?.A(b.Owner, b.Comment.Id);
			if (this.m_aF == b.Owner)
			{
				X();
			}
		}
	}

	private bool aA()
	{
		if (this.b.IsKeyboardFocused && this.b.Text.Length > 0)
		{
			if (this.a.Visibility == Visibility.Visible)
			{
				this.a.Focus();
			}
			else
			{
				this.ac.Focus();
			}
			return true;
		}
		if (this.m_H)
		{
			v();
			return true;
		}
		return false;
	}

	private void aa()
	{
		TextBlock textBlock = this.BZ;
		System.Windows.Controls.Button button = this.aJ;
		string text = this.m_D;
		Visibility visibility = (button.Visibility = p(text != null && text.Length > 0));
		textBlock.Visibility = visibility;
		this.BZ.Text = global::a.A.Comments_Lost;
		this.aJ.Content = global::a.A.Comments_CopyIt;
	}

	private void OnCommentLostCopy(object sender, RoutedEventArgs e)
	{
		string text = this.m_D;
		if (text != null && text.Length > 0)
		{
			try
			{
				System.Windows.Clipboard.SetText(text);
				this.aJ.Content = global::a.A.Friends_Copied;
			}
			catch (COMException)
			{
			}
		}
	}

	private void aB()
	{
		y();
		z();
		this.m_H = false;
		this.m_b++;
		d(false);
	}

	private static string A(string P_0, global::C.S P_1)
	{
		int num = (P_1.Connected ? P_1.Comments.Count : 0);
		if (num != 0)
		{
			return P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + ((num == 1) ? global::a.A.Comments_One : global::a.A.A(global::a.A.Comments_Many, num));
		}
		return P_0;
	}

	private string ab()
	{
		string? obj = ((!ViewingMine) ? (this.m_A?.List.FirstOrDefault((FriendInfo P_0) => P_0.Uid == this.m_aF)?.Name ?? global::a.A.Friends_Unnamed) : this.m_A?.MyName);
		return ((obj != null) ? obj.Split(' ')[0] : null) ?? global::a.A.Friends_Unnamed;
	}

	private static CommentRow? A(object P_0)
	{
		return (P_0 as FrameworkElement)?.DataContext as CommentRow;
	}

	internal static string e(string P_0)
	{
		return Regex.Replace(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.f(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
	}

	internal static bool F(string P_0)
	{
		int num = 0;
		TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(P_0.Trim());
		while (textElementEnumerator.MoveNext())
		{
			string text = (string)textElementEnumerator.Current;
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			Rune runeAt = Rune.GetRuneAt(text, 0);
			if (runeAt.Value < 126976)
			{
				int value = runeAt.Value;
				if ((value < 9728 || value > 10175) && Rune.GetUnicodeCategory(runeAt) != UnicodeCategory.OtherSymbol)
				{
					goto IL_006c;
				}
			}
			if (++num <= 8)
			{
				continue;
			}
			goto IL_006c;
			IL_006c:
			return false;
		}
		return num > 0;
	}

	public bool aC()
	{
		if (!base.IsVisible || this.m_A == IslandMode.Hidden)
		{
			return false;
		}
		global::B.m m = ac();
		if (m.IsPlaying)
		{
			this.m_j = true;
		}
		else
		{
			m.A();
			cc();
		}
		return true;
	}

	public void A(global::B.N P_0)
	{
		if (!base.IsVisible || this.m_A == IslandMode.Hidden)
		{
			return;
		}
		global::B.m m = ac();
		if (m.IsPlaying)
		{
			this.m_A.RemoveAll((global::B.N n) => n.Kind == P_0.Kind);
			this.m_A.Add(P_0);
		}
		else
		{
			m.A(P_0);
			cc();
		}
	}

	private global::B.m ac()
	{
		if (this.m_A == null)
		{
			this.m_A = new global::B.m(bL);
			this.m_A.Touched += K;
			this.m_A.Snapped += k;
			this.m_A.Finished += aD;
		}
		return this.m_A;
	}

	private void aD()
	{
		if (this.m_j)
		{
			this.m_j = false;
			aC();
		}
		else if (this.m_A.Count != 0)
		{
			global::B.N n = this.m_A[0];
			this.m_A.RemoveAt(0);
			A(n);
		}
	}

	private void ad()
	{
		this.m_A.Clear();
		this.m_j = false;
		this.m_A?.a();
	}

	private bool b(IReadOnlyList<string> P_0)
	{
		if (PictureEditor != null && P_0 != null && P_0.Count == 1)
		{
			string text = P_0[0];
			if (global::A.q.A(text))
			{
				return File.Exists(text);
			}
		}
		return false;
	}

	private void aE()
	{
		bool editZoneShown = EditZoneShown;
		this.l.Visibility = p(editZoneShown);
		this.c.Width = (editZoneShown ? new GridLength(1.0, GridUnitType.Star) : new GridLength(0.0));
		this.G.Width = DropWidth;
		B(DropZoneCount);
		this.aC.Text = global::a.A.Drop_Edit;
		this.ac.Text = global::a.A.Drop_EditHint;
		if (editZoneShown)
		{
			string text = this.m_E;
			if (text != null)
			{
				AutomationProperties.SetName(this.l, global::a.A.A(global::a.A.Drop_EditName, text));
			}
		}
		A(this.l, this.Q, this.F, this.i, editZoneShown && this.m_k);
		E(DropZoneCount >= 5 || (this.m_aR && DropZoneCount >= 4));
	}

	private void B(int P_0)
	{
		bool flag = P_0 > 6;
		this.c.HorizontalScrollBarVisibility = (flag ? ScrollBarVisibility.Hidden : ScrollBarVisibility.Disabled);
		this.h.Width = (flag ? ((double)P_0 * 110.0 + (double)(P_0 - 1) * 12.0) : double.NaN);
		if (!flag || !this.m_at)
		{
			this.c.ScrollToHorizontalOffset(0.0);
		}
	}

	private void OnZonesScrolled(object sender, ScrollChangedEventArgs e)
	{
		ScrollViewer scrollViewer = (ScrollViewer)sender;
		double actualWidth = scrollViewer.ActualWidth;
		bool flag = scrollViewer.HorizontalOffset > 0.5;
		bool flag2 = scrollViewer.HorizontalOffset < scrollViewer.ScrollableWidth - 0.5;
		if (actualWidth <= 0.0 || (!flag && !flag2))
		{
			scrollViewer.OpacityMask = null;
			return;
		}
		double num = Math.Min(0.3, 40.0 / actualWidth);
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush
		{
			StartPoint = new System.Windows.Point(0.0, 0.0),
			EndPoint = new System.Windows.Point(1.0, 0.0)
		};
		linearGradientBrush.GradientStops.Add(new GradientStop(flag ? Colors.Transparent : Colors.Black, 0.0));
		linearGradientBrush.GradientStops.Add(new GradientStop(Colors.Black, num));
		linearGradientBrush.GradientStops.Add(new GradientStop(Colors.Black, 1.0 - num));
		linearGradientBrush.GradientStops.Add(new GradientStop(flag2 ? Colors.Transparent : Colors.Black, 1.0));
		linearGradientBrush.Freeze();
		scrollViewer.OpacityMask = linearGradientBrush;
	}

	private void E(bool P_0)
	{
		TextBlock textBlock = this.ab;
		TextBlock textBlock2 = this.U;
		string text = (this.v.Text = (P_0 ? global::a.A.Drop_UpgradeShort : global::a.A.Bm_Upgrade));
		string text3 = (textBlock2.Text = text);
		textBlock.Text = text3;
		if (P_0 != this.m_A)
		{
			this.m_A = P_0;
			TextBlock[] array = new TextBlock[8] { this.T, this.u, this.W, this.X, this.y, this.z, this.aa, this.aC };
			foreach (TextBlock textBlock3 in array)
			{
				textBlock3.TextWrapping = ((!P_0) ? TextWrapping.NoWrap : TextWrapping.Wrap);
				textBlock3.TextAlignment = TextAlignment.Center;
				textBlock3.MaxHeight = (P_0 ? 36.45 : double.PositiveInfinity);
				textBlock3.Margin = new Thickness(0.0, (P_0 || textBlock3 == this.aa) ? 6 : 8, 0.0, 0.0);
			}
			array = new TextBlock[8] { this.t, this.V, this.w, this.x, this.Z, this.aA, this.aB, this.ac };
			foreach (TextBlock obj in array)
			{
				obj.MaxHeight = (P_0 ? 32.400000000000006 : double.PositiveInfinity);
				obj.TextTrimming = TextTrimming.CharacterEllipsis;
			}
		}
	}

	private async Task f(string P_0)
	{
		this.m_at = true;
		if (this.l.IsVisible)
		{
			ae();
		}
		Task<(BitmapSource Picture, bool NeedsHeif)> task = Task.Run(() => global::A.q.B(P_0));
		InlineArray2<Task> buffer = default(InlineArray2<Task>);
		global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 0) = task;
		global::c.g.a<InlineArray2<Task>, Task>(ref buffer, 1) = Task.Delay(Motion.Enabled ? 120 : 0);
		await Task.WhenAll(global::c.g.A<InlineArray2<Task>, Task>(in buffer, 2));
		this.m_at = (this.m_k = (this.m_K = false));
		this.m_aK = null;
		(BitmapSource Picture, bool NeedsHeif) result = task.Result;
		BitmapSource item = result.Picture;
		bool item2 = result.NeedsHeif;
		string fileName = System.IO.Path.GetFileName(P_0);
		if (item == null)
		{
			ICompanionLog? log = Log;
			if (log != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ati());
				defaultInterpolatedStringHandler.AppendFormatted(item2);
				log.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (item2)
			{
				g(fileName);
			}
			else
			{
				G(fileName);
			}
		}
		else
		{
			cc();
			q();
			PictureEditor?.Invoke(item, delegate
			{
			});
		}
	}

	private void ae()
	{
		if (Motion.Enabled)
		{
			TransformGroup obj = (TransformGroup)this.M.RenderTransform;
			ScaleTransform scaleTransform = (ScaleTransform)obj.Children[0];
			RotateTransform obj2 = (RotateTransform)obj.Children[1];
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, B(1.2, 1.0));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, B(1.2, 1.0));
			obj2.BeginAnimation(RotateTransform.AngleProperty, B(-8.0, 0.0));
		}
	}

	private void G(string P_0)
	{
		this.m_A = (global::a.A.Edit_CantOpen, P_0, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(3L));
		this.m_A = null;
		this.m_a = this.m_A.Value.Until;
		AutomationProperties.SetName(this.F, global::a.A.A(global::a.A.Edit_CantOpenSpoken, P_0));
		cc();
	}

	private void g(string P_0)
	{
		this.m_d = P_0;
		this.Q.Text = global::a.A.Edit_NeedsHeif;
		this.q.Text = global::a.A.A(global::a.A.Edit_HeifDetail, P_0);
		this.p.Text = global::a.A.Edit_GetHeif;
		this.h.IsEnabled = true;
		AutomationProperties.SetName(this.H, global::a.A.Edit_Dismiss);
		AutomationProperties.SetName(this.f, global::a.A.A(global::a.A.Edit_HeifSpoken, P_0));
		if (this.m_b == null)
		{
			this.m_b = new DispatcherTimer();
			this.m_b.Tick += delegate
			{
				aF();
			};
		}
		a(TimeSpan.FromSeconds(8L));
		cc();
		A(this.H, 0.0);
	}

	private void a(TimeSpan P_0)
	{
		this.m_b.Stop();
		this.m_b.Interval = P_0;
		this.m_b.Start();
	}

	private void OnHeifHover(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (this.m_d != null && this.h.IsEnabled)
		{
			if (this.f.IsMouseOver)
			{
				this.m_b?.Stop();
			}
			else
			{
				a(TimeSpan.FromSeconds(8L));
			}
		}
	}

	private void OnHeifClose(object sender, RoutedEventArgs e)
	{
		aF();
	}

	private void OnHeifStore(object sender, RoutedEventArgs e)
	{
		global::C.T.A();
		this.p.Text = global::a.A.Edit_OpeningStore;
		this.h.IsEnabled = false;
		a(TimeSpan.FromSeconds(1.2));
	}

	private void aF()
	{
		this.m_b?.Stop();
		if (this.m_d != null)
		{
			this.m_d = null;
			cc();
			q();
		}
	}

	private void af()
	{
		this.m_A.Theme = global::b.D.a(this.m_X);
		this.m_A.Tones = this.m_B;
		bool flag = EdgeWanted && this.m_A.Animates;
		if (flag && !this.m_X)
		{
			this.m_A.A();
			this.m_A.Visible = 0.0;
			this.m_A.a();
			this.m_k = TimeSpan.MaxValue;
		}
		this.m_X = flag;
		Canvas canvas = this.C;
		Visibility visibility = (this.d.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible));
		canvas.Visibility = visibility;
		if (flag && !Motion.Enabled)
		{
			aG();
		}
	}

	private void aG()
	{
		if (this.m_X && !this.m_x)
		{
			System.Windows.Size size = By();
			bool flag = Math.Abs(size.Width - this.m_A.W) <= 0.5 && Math.Abs(size.Height - this.m_A.H) <= 0.5;
			this.m_A.Visible = (flag ? 1 : 0);
			if (flag)
			{
				this.m_A.A(size.Width, size.Height, ShellRadius, this.m_aA);
			}
			this.m_A.A(true);
		}
	}

	private void A(double P_0, TimeSpan P_1, global::B.I P_2, bool P_3)
	{
		if ((this.m_E += P_0) >= 2.0)
		{
			this.m_E = 0.0;
			if (Cc())
			{
				af();
				CA();
				return;
			}
		}
		System.Windows.Size size = By();
		int num;
		if (!(Math.Abs(size.Width - this.m_A.W) > 0.5))
		{
			num = ((Math.Abs(size.Height - this.m_A.H) > 0.5) ? 1 : 0);
			if (num == 0 && !(this.m_k == TimeSpan.MaxValue))
			{
				goto IL_00ab;
			}
		}
		else
		{
			num = 1;
		}
		this.m_k = P_1;
		goto IL_00ab;
		IL_00ab:
		bool flag = num == 0 && P_1 - this.m_k >= IslandWindow.m_c;
		if (flag)
		{
			this.m_A.A(size.Width, size.Height, ShellRadius, this.m_aA);
		}
		this.m_A.Visible = (flag ? (this.m_A.Visible + (1.0 - this.m_A.Visible) * Math.Min(1.0, P_0 / 0.08)) : 0.0);
		this.m_A.A(P_0, P_2, P_3);
		if (this.m_A.A(P_0))
		{
			this.m_A.A(false);
		}
		else
		{
			this.m_A.a();
		}
		if (this.m_A.Settled && !this.m_L)
		{
			this.m_L = true;
			CA();
		}
		this.m_L = this.m_A.Settled;
	}

	private void A(string P_0, string? to = null)
	{
		this.m_e = P_0;
		this.m_a.Clear();
		if (to != null)
		{
			this.m_a.Add(to);
		}
		this.m_A?.A();
		this.m_A?.A();
		this.m_m.Stop();
		cc();
	}

	private void ag()
	{
		bool flag = this.m_at && this.m_l;
		this.j.Visibility = p(flag);
		this.B.Width = (flag ? new GridLength(1.0, GridUnitType.Star) : new GridLength(0.0));
		this.W.Text = global::a.A.Drop_Friend;
		this.w.Text = global::a.A.A(this.m_aR ? global::a.A.Text_FriendHint : global::a.A.Drop_FriendHint, Pickable.Count);
		A(this.j, this.l, this.D, this.M, this.G, false, flag && this.m_M && !this.m_aE && !this.m_ar && !this.m_d && !this.m_k);
		aH();
	}

	private void aH()
	{
		if (this.m_e == null && this.m_aJ == null)
		{
			return;
		}
		this.aH.Text = global::a.A.FriendPick_Title;
		TextBlock textBlock = this.ah;
		string text = this.m_aJ;
		textBlock.Text = ((text != null) ? global::a.A.A(global::a.A.Text_FriendPickLine, e(text.Length)) : (Directory.Exists(this.m_e) ? global::A.p.A(this.m_e) : (System.IO.Path.GetFileName(this.m_e) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::C.e.A(N(this.m_e)))));
		this.I.Content = global::a.A.Lan_Cancel;
		int num = Pickable.Count((FriendInfo P_0) => this.m_a.Contains(P_0.Uid));
		this.i.Content = ((num >= 2) ? global::a.A.A(global::a.A.FriendPick_SendTo, num) : global::a.A.FriendPick_Send);
		this.i.IsEnabled = num > 0;
		this.D.Children.Clear();
		foreach (FriendInfo item in Pickable)
		{
			this.D.Children.Add(A(item));
		}
	}

	private System.Windows.Controls.Button A(FriendInfo P_0)
	{
		string text = P_0.Name ?? global::a.A.Friends_Unnamed;
		bool flag = this.m_a.Contains(P_0.Uid);
		Grid grid = new Grid
		{
			Width = 20.0,
			Height = 20.0,
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		Border border = new Border
		{
			CornerRadius = new CornerRadius(6.0),
			BorderThickness = new Thickness(flag ? 0.0 : 1.5)
		};
		border.SetResourceReference(Border.BackgroundProperty, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adz() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		grid.Children.Add(border);
		if (flag)
		{
			grid.Children.Add(new System.Windows.Shapes.Path
			{
				Data = global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adz()),
				Fill = System.Windows.Media.Brushes.White,
				Width = 10.0,
				Height = 10.0,
				Stretch = Stretch.Uniform
			});
		}
		Grid grid2 = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		grid2.Children.Add(new AvatarView
		{
			Avatar = P_0.Avatar,
			NameText = text,
			Seed = P_0.Uid,
			Size = 32.0
		});
		global::C.S? obj = this.m_A;
		if ((object)obj != null && obj.A(P_0.Uid))
		{
			grid2.Children.Add(A(9.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC(), new Thickness(0.0, 0.0, -2.0, -2.0), System.Windows.HorizontalAlignment.Right, VerticalAlignment.Bottom));
		}
		TextBlock textBlock = new TextBlock
		{
			Text = text,
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		TextBlock textBlock2 = new TextBlock
		{
			Text = A(P_0, false),
			FontSize = 11.5,
			TextTrimming = TextTrimming.CharacterEllipsis,
			Margin = new Thickness(0.0, 1.0, 0.0, 0.0)
		};
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		DockPanel content = new DockPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)grid2,
				(UIElement)new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center,
					Children = 
					{
						(UIElement)textBlock,
						(UIElement)textBlock2
					}
				}
			}
		};
		DockPanel.SetDock(grid, Dock.Left);
		DockPanel.SetDock(grid2, Dock.Left);
		System.Windows.Controls.Button obj2 = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRL()),
			Content = content,
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
		};
		AutomationProperties.SetName(obj2, text);
		AutomationProperties.SetItemStatus(obj2, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bu() : string.Empty);
		obj2.Click += delegate
		{
			if (!this.m_a.Remove(P_0.Uid))
			{
				this.m_a.Add(P_0.Uid);
			}
			aH();
		};
		return obj2;
	}

	private void OnFriendPickCancel(object sender, RoutedEventArgs e)
	{
		this.m_e = null;
		this.m_aJ = null;
		cc();
		q();
	}

	private void OnFriendPickSend(object sender, RoutedEventArgs e)
	{
		List<FriendInfo> list = Pickable.Where((FriendInfo P_0) => this.m_a.Contains(P_0.Uid)).ToList();
		string text = this.m_aJ;
		if (text != null)
		{
			this.m_aJ = null;
			if (list.Count > 0)
			{
				a(text, list);
			}
			else
			{
				cc();
			}
			return;
		}
		string text2 = this.m_e;
		if (text2 != null)
		{
			this.m_e = null;
			if (list.Count > 0)
			{
				A(text2, list);
			}
		}
	}

	private async Task A(string P_0, IReadOnlyList<FriendInfo> P_1)
	{
		string text = (Directory.Exists(P_0) ? (global::A.p.A(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ds()) : System.IO.Path.GetFileName(P_0));
		this.m_aK = P_0;
		this.m_av = false;
		this.m_aW = Directory.Exists(P_0);
		this.m_Q = 0;
		this.m_aw = false;
		this.m_A = (0, 1);
		cc();
		Progress<double> progress = new Progress<double>(delegate(double num)
		{
			this.m_Q = (int)(num * 100.0);
			Cu();
		});
		(SentFile, string) obj = await A(this.m_A, P_0, progress, delegate
		{
			this.m_aW = false;
			this.m_Q = 0;
			Cu();
		});
		SentFile item = obj.Item1;
		string item2 = obj.Item2;
		this.m_aW = false;
		this.m_aw = true;
		if ((object)item == null)
		{
			Ct().A(text, item2 ?? global::a.A.Upload_Failed);
			return;
		}
		foreach (FriendInfo item4 in P_1)
		{
			this.m_a?.Invoke(item4.Uid, item.Code);
		}
		this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atq());
		string item3 = ((P_1.Count == 1) ? global::a.A.A(global::a.A.Island_SentTo, (P_1[0].Name ?? global::a.A.Friends_Unnamed).Split(' ')[0]) : global::a.A.A(global::a.A.Friends_SentToMany, P_1.Count));
		this.m_A = (item3, File.Exists(P_0) ? global::C.e.A(N(P_0)) : string.Empty, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.6));
		N();
		CU();
	}

	private void OnFriendsSendFile(object sender, RoutedEventArgs e)
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = global::a.A.Friends_SendFile,
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == true)
		{
			A(openFileDialog.FileName, this.m_F);
		}
	}

	private void A(IslandMode P_0)
	{
		if (P_0 != IslandMode.Expanded || this.m_A == IslandMode.Expanded)
		{
			return;
		}
		IReadOnlyList<string> readOnlyList = this.m_A?.Unseen;
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			this.m_A = IslandTab.Now;
			o();
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				this.m_D?.Invoke();
			});
		}
	}

	private void a(IslandMode P_0)
	{
		IReadOnlyList<string> readOnlyList = this.m_A?.Unseen ?? Array.Empty<string>();
		bool flag = (((uint)(P_0 - 1) <= 2u || (uint)(P_0 - 10) <= 1u) ? true : false);
		bool flag2 = flag && readOnlyList.Count > 0;
		string text = (flag2 ? string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG(), readOnlyList) : null);
		if (text == (string)this.q.Tag)
		{
			ah();
			return;
		}
		this.q.Tag = text;
		this.q.Children.Clear();
		this.q.Visibility = p(flag2);
		if (!flag2)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (string A in readOnlyList)
		{
			FriendInfo friendInfo = this.m_A.List.First((FriendInfo friendInfo2) => friendInfo2.Uid == A);
			list.Add((friendInfo.Name ?? global::a.A.Friends_Unnamed).Split(' ')[0]);
			if (this.q.Children.Count < 2)
			{
				Border border = new Border
				{
					Width = 24.0,
					Height = 24.0,
					CornerRadius = new CornerRadius(8.0),
					BorderThickness = new Thickness(2.0),
					Margin = new Thickness((this.q.Children.Count != 0) ? (-7) : 0, 0.0, 0.0, 0.0)
				};
				border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
				border.Child = new AvatarView
				{
					Avatar = friendInfo.Avatar,
					NameText = (friendInfo.Name ?? global::a.A.Friends_Unnamed),
					Seed = A,
					Size = 20.0
				};
				this.q.Children.Add(border);
			}
		}
		if (readOnlyList.Count > 2)
		{
			Border border2 = new Border
			{
				MinWidth = 16.0,
				Height = 16.0,
				CornerRadius = new CornerRadius(8.0),
				Padding = new Thickness(4.0, 0.0, 4.0, 0.0),
				Margin = new Thickness(3.0, 0.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			border2.Child = new TextBlock
			{
				Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI() + (readOnlyList.Count - 2),
				FontSize = 10.0,
				FontWeight = FontWeights.ExtraBold,
				Foreground = System.Windows.Media.Brushes.White,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center
			};
			this.q.Children.Add(border2);
		}
		AutomationProperties.SetName(this.q, string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), list));
		ah();
		IslandWindow.A((Border)this.q.Children[0]);
	}

	private static void A(Border P_0)
	{
		if (Motion.Enabled && P_0.Child is AvatarView element)
		{
			Border border = new Border
			{
				CornerRadius = new CornerRadius(8.0),
				BorderThickness = new Thickness(2.0),
				Margin = new Thickness(-2.0),
				IsHitTestVisible = false,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5)
			};
			border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			ScaleTransform scaleTransform = (ScaleTransform)(border.RenderTransform = new ScaleTransform(1.0, 1.0));
			P_0.Child = null;
			P_0.Child = new Grid
			{
				Children = 
				{
					(UIElement)element,
					(UIElement)border
				}
			};
			RepeatBehavior repeatBehavior = new RepeatBehavior(3.0);
			DoubleAnimation doubleAnimation = Motion.FromTo(1.0, 1.9, 1800.0, Motion.EaseOut);
			doubleAnimation.RepeatBehavior = repeatBehavior;
			DoubleAnimation doubleAnimation2 = Motion.FromTo(1.0, 0.0, 1800.0, Motion.EaseOut);
			doubleAnimation2.RepeatBehavior = repeatBehavior;
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, doubleAnimation);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, doubleAnimation);
			border.BeginAnimation(UIElement.OpacityProperty, doubleAnimation2);
		}
	}

	private void ah()
	{
		if (this.q.Visibility == Visibility.Visible)
		{
			this.q.UpdateLayout();
			double num = ((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width);
			this.q.RenderTransform = new TranslateTransform(num / 2.0 + 6.0 - this.q.ActualWidth / 2.0, this.c.Margin.Top - 6.0);
		}
	}

	private void aI()
	{
		IReadOnlyList<FriendInfo> liveStatuses = LiveStatuses;
		this.L.Visibility = p(NowFriendsShown);
		this.aP.Text = global::a.A.Nav_Friends;
		this.F.Children.Clear();
		foreach (FriendInfo A in liveStatuses)
		{
			string text = A.Name ?? global::a.A.Friends_Unnamed;
			TextBlock textBlock = new TextBlock
			{
				Text = text.Split(' ')[0],
				FontSize = 12.5,
				FontWeight = FontWeights.Bold,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(8.0, 0.0, 6.0, 0.0)
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			bool A2 = A.Photo || A.Video;
			TextBlock textBlock2 = new TextBlock
			{
				Text = (A.Video ? global::a.A.Video_Posted : (A.Photo ? global::a.A.Photo_Posted : A.Status)),
				FontSize = 12.5,
				MaxWidth = 180.0,
				TextTrimming = TextTrimming.CharacterEllipsis,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			TextBlock textBlock3 = new TextBlock
			{
				Text = B(A),
				FontSize = 11.5,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
			};
			textBlock3.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			StackPanel stackPanel = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			stackPanel.Children.Add(new AvatarView
			{
				Avatar = A.Avatar,
				NameText = text,
				Seed = A.Uid,
				Size = 26.0
			});
			stackPanel.Children.Add(textBlock);
			if (A2)
			{
				stackPanel.Children.Add(this.A(A.Video, 12.0));
			}
			stackPanel.Children.Add(textBlock2);
			if (A2)
			{
				ImageSource imageSource = b(A)?.Image;
				if (imageSource != null)
				{
					Border border = new Border
					{
						Width = 26.0,
						Height = 26.0,
						CornerRadius = new CornerRadius(7.0),
						BorderThickness = new Thickness(1.0),
						Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
						VerticalAlignment = VerticalAlignment.Center,
						Background = new ImageBrush(imageSource)
						{
							Stretch = Stretch.UniformToFill
						}
					};
					border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
					stackPanel.Children.Add(border);
				}
			}
			DateTimeOffset? statusAt = A.StatusAt;
			if (statusAt.HasValue)
			{
				DateTimeOffset valueOrDefault = statusAt.GetValueOrDefault();
				if (DateTimeOffset.UtcNow - valueOrDefault < TimeSpan.FromHours(1))
				{
					Ellipse ellipse = new Ellipse
					{
						Width = 7.0,
						Height = 7.0,
						Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
						VerticalAlignment = VerticalAlignment.Center
					};
					ellipse.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
					stackPanel.Children.Add(ellipse);
				}
			}
			stackPanel.Children.Add(textBlock3);
			string text2 = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CF() + textBlock2.Text;
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRl()),
				Content = stackPanel,
				ToolTip = text2
			};
			AutomationProperties.SetName(button, text2);
			button.Click += delegate
			{
				if (A2)
				{
					q(A.Uid);
				}
				else
				{
					this.m_F = A.Uid;
					this.m_A = IslandTab.Friends;
					cc();
				}
			};
			this.F.Children.Add(button);
		}
	}

	public void A(global::C.S? P_0)
	{
		global::C.S s = this.m_A;
		this.m_A = P_0;
		a(P_0);
		if (this.m_aF != null)
		{
			bg();
			bh();
		}
		if ((object)P_0 != null && (object)s != null && s.A(P_0))
		{
			B(P_0);
			if (this.m_ai)
			{
				bp();
			}
			return;
		}
		string text = P_0?.MyStatus ?? string.Empty;
		StatusPost post = Post;
		bool flag = ((post == StatusPost.Posting || post == StatusPost.Failed) ? true : false);
		if (flag && (text == this.m_f || text != this.m_G))
		{
			A(StatusPost.Posted);
		}
		if (this.m_A == IslandMode.Expanded && this.m_A == IslandTab.Friends)
		{
			ai();
		}
		else
		{
			cc();
		}
	}

	public void OnFriendsAnswer(FriendsMessage message)
	{
		if (message is FriendsError && Post == StatusPost.Posting)
		{
			A(StatusPost.Failed);
		}
		Func<string, string> func = delegate(string text3)
		{
			global::C.S? obj = this.m_A;
			object obj2;
			if ((object)obj == null)
			{
				obj2 = null;
			}
			else
			{
				FriendInfo? friendInfo = obj.List.FirstOrDefault((FriendInfo P_0) => P_0.Uid == text3);
				if ((object)friendInfo == null)
				{
					obj2 = null;
				}
				else
				{
					string? name = friendInfo.Name;
					obj2 = ((name != null) ? name.Split(' ')[0] : null);
				}
			}
			if (obj2 == null)
			{
				obj2 = global::a.A.Friends_Unnamed;
			}
			return (string)obj2;
		};
		if (message is Delivered delivered)
		{
			string to = delivered.To;
			bool? seen = delivered.Seen;
			if (seen.HasValue)
			{
				if (seen == true)
				{
					A(to, global::a.A.A(global::a.A.Friends_SawIt, func(to)), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRM());
				}
				else
				{
					string text = to;
					A(text, global::a.A.A(global::a.A.Friends_Away, func(text)), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRm());
				}
			}
			else
			{
				string text2 = to;
				A(text2, global::a.A.A(global::a.A.Friends_SentTo, func(text2)), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRN());
			}
		}
		else
		{
			if (!(message is FriendsError friendsError) || !(friendsError.Code == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK()))
			{
				return;
			}
			this.m_B = DateTimeOffset.UtcNow + IslandWindow.m_D;
		}
		if (this.m_A == IslandMode.Expanded && this.m_A == IslandTab.Friends)
		{
			ai();
		}
	}

	private void ai()
	{
		global::C.S s = this.m_A;
		bool flag = s?.SignedIn ?? false;
		IReadOnlyList<FriendInfo> readOnlyList = s?.List ?? Array.Empty<FriendInfo>();
		this.g.Visibility = p(!flag || readOnlyList.Count == 0);
		this.S.Visibility = p(flag && readOnlyList.Count > 0);
		this.b.Source = (flag ? global::b.h.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bF()) : null);
		this.b.Visibility = p(flag);
		this.av.Text = (flag ? global::a.A.Friends_EmptyTitle : global::a.A.Friends_IslandSignInTitle);
		this.aW.Text = (flag ? global::a.A.Friends_IslandEmptyBody : global::a.A.Friends_IslandSignInBody);
		this.T.Content = (flag ? global::a.A.Friends_InviteTitle : global::a.A.Friends_OpenSettings);
		this.m_A?.Invoke(flag && readOnlyList.Count > 0);
		if ((object)s == null || !flag || readOnlyList.Count == 0)
		{
			return;
		}
		this.a.Avatar = s.MyAvatar;
		this.a.NameText = s.MyName;
		this.a.Seed = s.MyUid;
		this.a.Tag = ((s.MyPhoto || s.MyVideo) ? global::a.A.Photo_Placeholder : global::a.A.Friends_StatusPlaceholder);
		AutomationProperties.SetName(this.a, global::a.A.Friends_YourStatus);
		if (!this.a.IsKeyboardFocused)
		{
			this.a.Text = s.MyStatus ?? string.Empty;
		}
		ak();
		b(s);
		this.u.ToolTip = global::a.A.Friends_ClearStatus;
		AutomationProperties.SetName(this.u, global::a.A.Friends_ClearStatus);
		AutomationProperties.SetName(this.W, global::a.A.Friends_InviteTitle);
		this.W.ToolTip = global::a.A.Friends_InviteTitle;
		this.ay.Text = global::a.A.A(s.Premium, readOnlyList.Count);
		List<FriendInfo> list = s.ByNewestStatus.ToList();
		this.m_F = (list.Any((FriendInfo P_0) => P_0.Uid == this.m_F) ? this.m_F : list[0].Uid);
		this.m_B.Remove(this.m_F);
		A(s, list);
		FriendInfo friendInfo = list.First((FriendInfo P_0) => P_0.Uid == this.m_F);
		string text = friendInfo.Name ?? global::a.A.Friends_Unnamed;
		this.B.Avatar = friendInfo.Avatar;
		this.B.NameText = text;
		this.B.Seed = friendInfo.Uid;
		this.G.Visibility = p(s.A(friendInfo.Uid));
		this.BI.Text = text;
		this.z.Content = global::a.A.Friends_SendFile;
		this.z.IsEnabled = s.Connected && !s.a(friendInfo.Uid);
		this.Bi.Text = (s.a(friendInfo.Uid) ? global::a.A.Friends_Muted : A(friendInfo, true));
		a(friendInfo, (friendInfo.Photo || friendInfo.Video) && !s.a(friendInfo.Uid));
		c(friendInfo);
		DateTimeOffset? dateTimeOffset = this.m_B;
		int num;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			num = ((DateTimeOffset.UtcNow < valueOrDefault) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		this.ag.Visibility = p(flag2 || !s.Connected);
		this.BJ.Text = (flag2 ? global::a.A.Friends_SlowDown : global::a.A.Friends_IslandOffline);
		this.ag.Background = new SolidColorBrush(flag2 ? System.Windows.Media.Color.FromArgb(41, byte.MaxValue, 159, 10) : System.Windows.Media.Color.FromArgb(36, byte.MaxValue, 69, 58));
		this.BJ.Foreground = new SolidColorBrush(flag2 ? System.Windows.Media.Color.FromRgb(byte.MaxValue, 159, 10) : System.Windows.Media.Color.FromRgb(byte.MaxValue, 107, 97));
		global::b.H skin = global::b.h.Current.Skin;
		this.BK.Text = global::a.A.A(global::a.A.Friends_TrayLabel, skin.Name);
		aJ();
		(string, bool, string) tuple = (skin.Id, !flag2 && s.Connected, CultureInfo.CurrentUICulture.Name);
		(string, bool, string) tuple2 = tuple;
		(string, bool, string) tuple3 = this.m_A;
		if (tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2 || tuple2.Item3 != tuple3.Item3)
		{
			this.m_A = tuple;
			this.A.Children.Clear();
			foreach (string stickerFace in global::b.h.StickerFaces)
			{
				this.A.Children.Add(A(skin.Id, stickerFace, !flag2 && s.Connected));
			}
		}
		bp();
	}

	private void A(global::C.S P_0, List<FriendInfo> P_1)
	{
		UIElementCollection children = this.H.Children;
		for (int i = 0; i < P_1.Count; i++)
		{
			FriendInfo friendInfo = P_1[i];
			bool flag = P_0.a(friendInfo.Uid);
			object obj = (friendInfo, flag, P_0.A(friendInfo.Uid), this.m_B.Contains(friendInfo.Uid), friendInfo.Uid == this.m_F, B(friendInfo), A(friendInfo, false), AvatarView.a(friendInfo.Avatar), CultureInfo.CurrentUICulture.Name);
			if (!this.m_A.TryGetValue(friendInfo.Uid, out (object, UIElement) value) || !value.Item1.Equals(obj))
			{
				if (value.Item2 != null)
				{
					children.Remove(value.Item2);
				}
				UIElement uIElement = A(P_0, friendInfo);
				FriendGarden garden = friendInfo.Garden;
				if ((object)garden != null)
				{
					uIElement = new Grid
					{
						Children = 
						{
							uIElement,
							(UIElement)A(friendInfo, garden, flag)
						}
					};
				}
				value = (this.m_A[friendInfo.Uid] = (obj, uIElement));
			}
			if (i >= children.Count || children[i] != value.Item2)
			{
				children.Remove(value.Item2);
				children.Insert(i, value.Item2);
			}
		}
		while (children.Count > P_1.Count)
		{
			children.RemoveAt(children.Count - 1);
		}
		foreach (string item in this.m_A.Keys.Except(P_1.Select((FriendInfo friendInfo2) => friendInfo2.Uid)).ToList())
		{
			this.m_A.Remove(item);
		}
	}

	private Shape A(bool P_0, double P_1)
	{
		System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
		path.Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRn());
		path.Data = (Geometry)FindResource(P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRo() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRO());
		path.Width = P_1;
		path.Height = P_1;
		path.Margin = new Thickness(0.0, 0.0, 4.0, 0.0);
		path.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
		return path;
	}

	private System.Windows.Controls.Button A(global::C.S P_0, FriendInfo P_1)
	{
		string text = P_1.Name ?? global::a.A.Friends_Unnamed;
		bool flag = P_0.a(P_1.Uid);
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 9.0, 0.0)
		};
		grid.Children.Add(new AvatarView
		{
			Avatar = P_1.Avatar,
			NameText = text,
			Seed = P_1.Uid,
			Size = 32.0
		});
		if (P_0.A(P_1.Uid))
		{
			grid.Children.Add(A(9.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC(), new Thickness(0.0, 0.0, -2.0, -2.0), System.Windows.HorizontalAlignment.Right, VerticalAlignment.Bottom));
		}
		if (this.m_B.Contains(P_1.Uid))
		{
			grid.Children.Add(A(9.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amy(), new Thickness(0.0, -2.0, -2.0, 0.0), System.Windows.HorizontalAlignment.Right, VerticalAlignment.Top));
		}
		TextBlock textBlock = new TextBlock
		{
			Text = B(P_1),
			FontSize = 11.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, ((object)P_1.Garden != null) ? 28 : 0, 0.0)
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		TextBlock textBlock2 = new TextBlock
		{
			Text = text,
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		TextBlock textBlock3 = new TextBlock
		{
			Text = (flag ? global::a.A.Friends_Muted : A(P_1, false)),
			FontSize = 11.5,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		textBlock3.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		if ((P_1.Photo || P_1.Video) && !flag)
		{
			stackPanel.Children.Add(A(P_1.Video, 11.0));
		}
		stackPanel.Children.Add(textBlock3);
		DockPanel content = new DockPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)textBlock,
				(UIElement)new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center,
					Children = 
					{
						(UIElement)textBlock2,
						(UIElement)stackPanel
					}
				}
			}
		};
		DockPanel.SetDock(grid, Dock.Left);
		DockPanel.SetDock(textBlock, Dock.Right);
		bool flag2 = P_1.Uid == this.m_F;
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRL()),
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0),
			Content = content,
			Opacity = (flag ? 0.55 : 1.0)
		};
		if (flag2)
		{
			button.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		}
		else
		{
			button.Background = System.Windows.Media.Brushes.Transparent;
		}
		AutomationProperties.SetName(button, text);
		AutomationProperties.SetItemStatus(button, flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bu() : string.Empty);
		button.Click += delegate
		{
			this.m_F = P_1.Uid;
			ai();
		};
		return button;
	}

	private System.Windows.Controls.Button A(string P_0, string P_1, bool P_2)
	{
		string text = global::a.A.a(P_1);
		TextBlock textBlock = new TextBlock
		{
			Text = text,
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		System.Windows.Controls.Button A = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRP()),
			Height = 80.0,
			Margin = new Thickness(0.0, 0.0, 8.0, 8.0),
			IsEnabled = P_2,
			RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
			RenderTransform = new ScaleTransform(1.0, 1.0),
			Content = new StackPanel
			{
				Children = 
				{
					(UIElement)new System.Windows.Controls.Image
					{
						Source = global::b.h.A(P_0, P_1),
						Height = 46.0,
						Margin = new Thickness(0.0, 0.0, 0.0, 3.0)
					},
					(UIElement)textBlock
				}
			},
			ToolTip = text
		};
		AutomationProperties.SetName(A, global::a.A.A(global::a.A.Friends_SendSticker, text));
		A.Click += delegate
		{
			ax ax = new ax();
			ax.A = this.m_F;
			if (ax.A != null)
			{
				if (Motion.Enabled && A.RenderTransform is ScaleTransform scaleTransform)
				{
					DoubleAnimation animation = Motion.FromTo(0.9, 1.0, 450.0, Motion.Bounce);
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
				}
				global::C.S? obj = this.m_A;
				object obj2;
				if ((object)obj == null)
				{
					obj2 = null;
				}
				else
				{
					FriendInfo? friendInfo = obj.List.FirstOrDefault(ax.A);
					if ((object)friendInfo == null)
					{
						obj2 = null;
					}
					else
					{
						string? name = friendInfo.Name;
						obj2 = ((name != null) ? name.Split(' ')[0] : null);
					}
				}
				if (obj2 == null)
				{
					obj2 = global::a.A.Friends_Unnamed;
				}
				string text2 = (string)obj2;
				this.A(ax.A, global::a.A.A(global::a.A.Friends_SentTo, text2), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRN());
				aJ();
				this.m_B?.Invoke(ax.A, P_1);
			}
		};
		return A;
	}

	private void A(string P_0, string P_1, string P_2)
	{
		this.m_A = (P_0, P_1, P_2);
		if (this.m_C == null)
		{
			this.m_C = new DispatcherTimer(TimeSpan.FromSeconds(4L), DispatcherPriority.Normal, delegate
			{
				this.m_C.Stop();
				this.m_A = null;
				aJ();
			}, base.Dispatcher);
		}
		this.m_C.Stop();
		this.m_C.Start();
	}

	private void aJ()
	{
		(string, bool)? tuple = this.m_A;
		string text2;
		string text3;
		if (tuple.HasValue)
		{
			(string, bool) valueOrDefault = tuple.GetValueOrDefault();
			string item = valueOrDefault.Item1;
			string text = (valueOrDefault.Item2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRM() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRN());
			text2 = text;
			text3 = item;
			goto IL_0099;
		}
		(string, string, string)? tuple2 = this.m_A;
		(string, string) valueTuple;
		if (tuple2.HasValue)
		{
			(string, string, string) valueOrDefault2 = tuple2.GetValueOrDefault();
			if (valueOrDefault2.Item1 == this.m_F)
			{
				valueTuple = (valueOrDefault2.Item2, valueOrDefault2.Item3);
				goto IL_0061;
			}
		}
		valueTuple = (null, null);
		goto IL_0061;
		IL_0099:
		this.aH.Visibility = p(text3 != null);
		if (text3 != null)
		{
			this.Bj.Text = text3;
			A(this.aH, this.Bj, text2);
		}
		return;
		IL_0061:
		(text3, text2) = valueTuple;
		goto IL_0099;
	}

	private static void A(Border P_0, TextBlock P_1, string P_2)
	{
		if (P_2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRM())
		{
			P_0.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(41, 48, 209, 88));
			P_1.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 209, 88));
		}
		else
		{
			P_0.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			P_1.SetResourceReference(TextBlock.ForegroundProperty, (P_2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRm()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		}
	}

	public void e(bool P_0)
	{
		string text = (P_0 ? global::a.A.Friends_InviteCopied : global::a.A.Friends_Failed);
		if (this.m_A != IslandMode.Expanded || this.m_A != IslandTab.Friends)
		{
			A(ToastKind.Copied, text, null);
			return;
		}
		this.m_A = (text, P_0);
		if (this.m_c == null)
		{
			this.m_c = new DispatcherTimer(TimeSpan.FromMilliseconds(2200L), DispatcherPriority.Normal, delegate
			{
				this.m_c.Stop();
				this.m_A = null;
				aj();
			}, base.Dispatcher);
		}
		this.m_c.Stop();
		this.m_c.Start();
		aj();
	}

	private void aj()
	{
		aJ();
		(string, bool)? tuple = this.m_A;
		int num;
		if (tuple.HasValue)
		{
			global::C.S s = this.m_A;
			if ((object)s != null)
			{
				IReadOnlyList<FriendInfo> list = s.List;
				if (list != null)
				{
					num = ((list.Count > 0) ? 1 : 0);
					goto IL_0036;
				}
			}
			num = 0;
			goto IL_0036;
		}
		int num2 = 0;
		goto IL_003c;
		IL_003c:
		bool flag = (byte)num2 != 0;
		this.x.Visibility = p(flag);
		if (flag)
		{
			this.aw.Text = this.m_A.Value.Text;
			A(this.x, this.aw, this.m_A.Value.Ok ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRM() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRN());
		}
		return;
		IL_0036:
		num2 = ((num == 0) ? 1 : 0);
		goto IL_003c;
	}

	private FrameworkElement A(double P_0, string P_1, Thickness P_2, System.Windows.HorizontalAlignment P_3, VerticalAlignment P_4)
	{
		Ellipse ellipse = new Ellipse();
		ellipse.Width = P_0;
		ellipse.Height = P_0;
		ellipse.StrokeThickness = 2.0;
		ellipse.Margin = P_2;
		ellipse.HorizontalAlignment = P_3;
		ellipse.VerticalAlignment = P_4;
		ellipse.SetResourceReference(Shape.FillProperty, P_1);
		ellipse.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
		return ellipse;
	}

	private static string a(FriendInfo P_0)
	{
		if (!P_0.Video)
		{
			return global::a.A.Photo_Posted;
		}
		return global::a.A.Video_Posted;
	}

	private static string A(FriendInfo P_0, bool P_1)
	{
		if ((!P_0.Photo && !P_0.Video) || !P_0.HasStatus)
		{
			string status = P_0.Status;
			if (status == null || status.Length <= 0)
			{
				return global::a.A.Friends_NoStatus;
			}
			if (!P_1)
			{
				return status;
			}
			return status + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + B(P_0);
		}
		if (!P_1)
		{
			return a(P_0);
		}
		return a(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + B(P_0);
	}

	private static string B(FriendInfo P_0)
	{
		if (P_0.HasStatus)
		{
			DateTimeOffset? statusAt = P_0.StatusAt;
			if (statusAt.HasValue)
			{
				DateTimeOffset valueOrDefault = statusAt.GetValueOrDefault();
				return c(valueOrDefault);
			}
		}
		return string.Empty;
	}

	private void OnFriendsPanelPress(object sender, MouseButtonEventArgs e)
	{
		B(true);
	}

	private void OnFriendsStatusKey(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			aK();
			e.Handled = true;
		}
		else if (e.Key == Key.Escape)
		{
			this.a.Text = this.m_A?.MyStatus ?? string.Empty;
			A(StatusPost.None);
			Keyboard.ClearFocus();
			e.Handled = true;
		}
	}

	private void OnFriendsPost(object sender, RoutedEventArgs e)
	{
		aK();
	}

	private void aK()
	{
		H(this.a.Text.Trim());
		Keyboard.ClearFocus();
	}

	private void OnFriendsStatusTyped(object sender, TextChangedEventArgs e)
	{
		if (Post == StatusPost.Posted && this.a.IsKeyboardFocused)
		{
			A(StatusPost.None);
		}
		ak();
	}

	private void OnFriendsStatusFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		ak();
	}

	private void OnFriendsClearStatus(object sender, RoutedEventArgs e)
	{
		this.a.Text = string.Empty;
		H(string.Empty);
	}

	private void OnFriendsPostRetry(object sender, RoutedEventArgs e)
	{
		if (Post == StatusPost.Failed)
		{
			H(this.m_f);
		}
	}

	internal void H(string P_0)
	{
		global::C.S s = this.m_A;
		if ((object)s == null)
		{
			return;
		}
		if (P_0 == (s.MyStatus ?? string.Empty) && ((!s.MyPhoto && !s.MyVideo) || P_0.Length != 0) && Post != StatusPost.Failed)
		{
			A(StatusPost.None);
			return;
		}
		this.m_f = P_0;
		this.m_G = s.MyStatus ?? string.Empty;
		if (!s.Connected)
		{
			A(StatusPost.Failed);
			return;
		}
		A(StatusPost.Posting);
		this.m_b?.Invoke(P_0);
	}

	private void A(StatusPost P_0)
	{
		Post = P_0;
		this.m_D?.Stop();
		TimeSpan? timeSpan = P_0 switch
		{
			StatusPost.Posting => IslandWindow.m_d, 
			StatusPost.Posted => IslandWindow.m_E, 
			_ => null, 
		};
		if (timeSpan.HasValue)
		{
			TimeSpan valueOrDefault = timeSpan.GetValueOrDefault();
			this.m_D = new DispatcherTimer(valueOrDefault, DispatcherPriority.Normal, delegate
			{
				this.m_D.Stop();
				A((Post == StatusPost.Posting) ? StatusPost.Failed : StatusPost.None);
			}, base.Dispatcher);
		}
		ak();
		if (P_0 == StatusPost.Posted)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 209, 88));
			this.Y.BorderBrush = solidColorBrush;
			if (Motion.Enabled)
			{
				solidColorBrush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(System.Windows.Media.Color.FromArgb(0, 48, 209, 88), Motion.Ms(1200.0))
				{
					EasingFunction = Motion.EaseOut
				});
			}
		}
	}

	private void ak()
	{
		string text = this.a.Text.Trim();
		bool flag = Post == StatusPost.None && text != (this.m_A?.MyStatus ?? string.Empty);
		this.V.Visibility = p(flag);
		this.ax.Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRp() + global::a.A.Friends_Post;
		this.V.ToolTip = global::a.A.Friends_PostHint;
		AutomationProperties.SetName(this.V, global::a.A.Friends_Post);
		this.u.Visibility = p(Post == StatusPost.None && !flag && this.a.Text.Length > 0);
		this.a.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, (Post == StatusPost.Posting) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		this.v.Visibility = p(Post != StatusPost.None);
		this.v.IsHitTestVisible = Post == StatusPost.Failed;
		this.c.Visibility = p(Post == StatusPost.Posting);
		System.Windows.Shapes.Path path = this.K;
		StatusPost post = Post;
		bool flag2 = (uint)(post - 2) <= 1u;
		path.Visibility = p(flag2);
		this.K.Data = ((Post == StatusPost.Failed) ? IslandWindow.m_a : IslandWindow.m_A);
		this.K.StrokeThickness = ((Post == StatusPost.Failed) ? 1.6 : 2.4);
		var (name, name2, text2) = Post switch
		{
			StatusPost.Posting => (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), global::a.A.Friends_Posting), 
			StatusPost.Posted => (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amt(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA(), (this.m_f.Length > 0) ? global::a.A.Friends_Posted : global::a.A.Friends_StatusCleared), 
			StatusPost.Failed => (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amU(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa(), global::a.A.Friends_Retry), 
			_ => (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), string.Empty), 
		};
		this.v.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, name);
		this.v.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, name2);
		this.aY.Text = text2;
		this.v.ToolTip = ((Post == StatusPost.Failed) ? global::a.A.Friends_PostFailed : null);
		AutomationProperties.SetName(this.v, (Post == StatusPost.Failed) ? global::a.A.Friends_PostFailed : text2);
		AutomationProperties.SetLiveSetting(this.v, AutomationLiveSetting.Polite);
		if (Post == StatusPost.Failed)
		{
			this.Y.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa());
		}
		else if (Post != StatusPost.Posted)
		{
			this.Y.SetResourceReference(Border.BorderBrushProperty, this.a.IsKeyboardFocused ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRQ());
		}
	}

	private void OnFriendsIslandInvite(object sender, RoutedEventArgs e)
	{
		this.m_c?.Invoke();
	}

	private void OnFriendsIslandSettings(object sender, RoutedEventArgs e)
	{
		global::C.S s = this.m_A;
		if ((object)s != null && s.SignedIn)
		{
			this.m_c?.Invoke();
		}
		else
		{
			this.m_C?.Invoke();
		}
	}

	private (bool Active, bool Thirsty, int Stage, bool Waiting) aL()
	{
		return (Active: this.m_A?.Active ?? false, Thirsty: aq(), Stage: (this.m_A?.Data.Current?.Stage).GetValueOrDefault(), Waiting: GardenWaiting);
	}

	private bool al()
	{
		if (TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: var color })
		{
			return color.R + color.G + color.B < 384;
		}
		return false;
	}

	private static string h(string P_0)
	{
		return global::C.o.a(P_0, global::C.e.IsPremium);
	}

	public void A(global::C.R P_0)
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			r.Changed -= OnGardenChanged;
		}
		this.m_A = P_0;
		P_0.Changed += OnGardenChanged;
		this.m_n = false;
		this.m_q = true;
		aU();
		cc();
	}

	public void aM()
	{
		this.m_A = IslandTab.Garden;
		this.m_m = false;
		this.m_q = true;
		this.m_az = true;
		cc();
	}

	public void am()
	{
		aM();
		this.m_Q = true;
		aY();
		cc();
	}

	private void OnGardenChanged()
	{
		this.m_q = true;
		if (this.m_A != IslandMode.Hidden)
		{
			cc();
		}
	}

	private void aN()
	{
		this.c.Content = global::a.A.Garden_Tab;
		this.D.Content = global::a.A.Incense_Tab;
		this.bj.Text = global::a.A.Garden_Step1;
		this.bK.Text = global::a.A.Garden_SetupTitle;
		this.bk.Text = global::a.A.Garden_SetupBody;
		this.bL.Text = global::a.A.Garden_Goal;
		this.bM.Text = global::a.A.Garden_Cup;
		this.aP.Content = global::a.A.Garden_Start;
		this.bP.Text = string.Empty;
		TextBlock textBlock = this.bQ;
		string text = (this.K.Text = global::a.A.Garden_Undo);
		textBlock.Text = text;
		this.D.Content = global::a.A.Garden_Later;
		this.bc.Text = global::a.A.Garden_PickTitle;
		this.bs.Text = global::a.A.Garden_SpeciesLine;
		this.bb.Text = global::a.A.Garden_Ground;
		this.bC.Text = global::a.A.Garden_GroundSub;
		this.al.ToolTip = global::a.A.Garden_Ground;
		AutomationProperties.SetName(this.aM, global::a.A.Garden_Close);
		AutomationProperties.SetName(this.B, global::a.A.Garden_PickTitle);
		AutomationProperties.SetName(this.aK, global::a.A.Garden_PrevPage);
		AutomationProperties.SetName(this.ak, global::a.A.Garden_NextPage);
		AutomationProperties.SetName(this.aS, global::a.A.Garden_Back);
		AutomationProperties.SetName(this.C, global::a.A.Garden_Weight);
		AutomationProperties.SetName(this.c, global::a.A.Garden_Goal);
		AutomationProperties.SetName(this.D, global::a.A.Garden_Cup);
		if (this.m_A.Count == 0)
		{
			foreach (int item in IslandWindow.m_A.Append(0))
			{
				System.Windows.Controls.RadioButton radioButton = new System.Windows.Controls.RadioButton
				{
					Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRq()),
					GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRR(),
					Tag = item
				};
				radioButton.Checked += OnGardenCupChecked;
				this.m_A.Add(radioButton);
				this.b.Children.Add(radioButton);
			}
			this.Y.Children.Add(this.m_A);
			this.m_A.WaitingClicked += OnWaitingPlot;
			this.B.Content = aQ();
			this.b.Content = aQ();
			this.C.Content = aQ();
			string[] array = global::C.o.A;
			foreach (string text2 in array)
			{
				this.m_A.Add(J(text2));
			}
			array = new string[2]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl()
			};
			foreach (string text3 in array)
			{
				this.m_a.Add(K(text3));
			}
			global::C.e.Changed += delegate
			{
				base.Dispatcher.BeginInvoke((Action)delegate
				{
					this.m_q = true;
					cc();
				});
			};
		}
		this.m_q = true;
		foreach (System.Windows.Controls.RadioButton item2 in this.m_A)
		{
			item2.Content = (((int)item2.Tag == 0) ? global::a.A.Garden_Custom : ((int)item2.Tag).ToString(CultureInfo.CurrentCulture));
		}
	}

	private void an()
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		a(utcNow);
		D(utcNow);
		IslandMode islandMode = this.m_A;
		if (((uint)islandMode > 3u && islandMode != IslandMode.Water) || 1 == 0)
		{
			this.m_b = utcNow;
		}
		if (this.m_A == WaterPill.Reminder && (this.m_A.Pending.Count > 0 || this.m_A != RecordingPhase.None))
		{
			r.Data.LastReminderAt = this.m_C;
			ao();
		}
		else if (this.m_A != WaterPill.None && utcNow >= this.m_c)
		{
			ao();
		}
		(global::C.m, DateTimeOffset)? tuple = this.m_A;
		if (tuple.HasValue && utcNow >= tuple.GetValueOrDefault().Item2)
		{
			this.m_A = null;
			aS();
		}
		else
		{
			tuple = this.m_A;
			if (tuple.HasValue && this.x.IsVisible)
			{
				aS();
			}
		}
		if (utcNow - this.m_a < IslandWindow.m_F)
		{
			return;
		}
		this.m_a = utcNow;
		TimeSpan timeSpan = global::J.p.G();
		r.A(utcNow, timeSpan);
		if (this.m_A == WaterPill.None && A(utcNow))
		{
			string text;
			if (r.Active && timeSpan < global::C.o.A && r.Data.Report != GardenReport.None)
			{
				A(r.a(), utcNow);
			}
			else if (global::C.o.A(r.Data, DateTime.Now, utcNow, timeSpan, A(utcNow, out text)))
			{
				this.m_C = r.Data.LastReminderAt;
				r.a(utcNow);
				this.m_H = ((A(utcNow, out string _) >= global::C.o.b && !GardenWaiting) ? text : null);
				A(WaterPill.Reminder, utcNow, IslandWindow.m_G);
			}
		}
		if (this.m_A != IslandMode.Hidden)
		{
			(bool, bool, int, bool) tuple2 = aL();
			(bool, bool, int, bool) tuple3 = this.m_A;
			if (tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2 || tuple2.Item3 != tuple3.Item3 || tuple2.Item4 != tuple3.Item4)
			{
				cc();
				return;
			}
		}
		if (this.m_N)
		{
			aS();
			B(utcNow);
		}
	}

	private bool A(DateTimeOffset P_0)
	{
		if (aO())
		{
			return P_0 - this.m_b >= IslandWindow.m_H;
		}
		return false;
	}

	private bool aO()
	{
		IslandMode islandMode = this.m_A;
		bool flag = (uint)(islandMode - 1) <= 2u;
		if (flag && !this.m_az && !StickerShowing && !ToastShowing && this.m_A == RecordingPhase.None && !this.m_Ba)
		{
			return this.m_A.Pending.Count == 0;
		}
		return false;
	}

	private void a(DateTimeOffset P_0)
	{
		List<AgentSession> A = this.m_A.Sessions.Where((AgentSession agentSession) => agentSession.State == AgentSessionState.Working).ToList();
		foreach (string item in this.m_A.Keys.Where(delegate(string text)
		{
			ay ay = new ay();
			ay.A = text;
			return A.All(ay.A);
		}).ToList())
		{
			this.m_A.Remove(item);
		}
		foreach (AgentSession item2 in A)
		{
			this.m_A.TryAdd(item2.Id, P_0);
		}
	}

	private TimeSpan A(DateTimeOffset P_0, out string? P_1)
	{
		P_1 = null;
		if (this.m_A.Count == 0)
		{
			return TimeSpan.Zero;
		}
		this.m_A.MinBy<KeyValuePair<string, DateTimeOffset>, DateTimeOffset>((KeyValuePair<string, DateTimeOffset> keyValuePair) => keyValuePair.Value).Deconstruct(out var key, out var value);
		string A = key;
		DateTimeOffset dateTimeOffset = value;
		P_1 = this.m_A.Sessions.FirstOrDefault((AgentSession agentSession) => agentSession.Id == A)?.Agent;
		return P_0 - dateTimeOffset;
	}

	private void A(WaterPill P_0, DateTimeOffset P_1, TimeSpan P_2)
	{
		this.m_A = P_0;
		this.m_C = P_1;
		this.m_c = P_1 + P_2;
		ap();
		aT();
		cc();
	}

	private void ao()
	{
		this.m_A = WaterPill.None;
		this.m_A = null;
		cc();
	}

	private void aP()
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			r.A(delegate(global::C.n P_0)
			{
				P_0.Enabled = true;
			});
			this.m_A = null;
			A(WaterPill.TurnedOn, DateTimeOffset.UtcNow, IslandWindow.m_e);
		}
	}

	public void A(global::b.M P_0, string P_1)
	{
		global::C.R r = this.m_A;
		string status = ((r != null && global::C.o.C(r.Data)) ? global::a.A.Garden_Nudge : global::a.A.Garden_NudgeDone);
		global::b.M obj = P_0.A();
		obj.Status = status;
		A(obj, P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiC());
	}

	private void A(GardenReport P_0, DateTimeOffset P_1)
	{
		if (P_0 == GardenReport.None)
		{
			return;
		}
		this.m_A = P_0;
		if (P_0 == GardenReport.Bloomed)
		{
			global::C.O o = this.m_A?.Data;
			if (o != null)
			{
				(global::C.M, int, int) tuple = (from x in o.Pages.SelectMany(delegate(List<global::C.M> source, int num)
					{
						az az = new az();
						az.A = num;
						return source.Select(az.A);
					})
					where x.plot.State == PlotState.Bloomed
					select x).MaxBy(((global::C.M plot, int p, int i) x) => x.plot.EndedOn);
				this.m_A = ((tuple.Item1 == null) ? (((int, int, DateTimeOffset)?)null) : new(int, int, DateTimeOffset)?((tuple.Item2, tuple.Item3, DateTimeOffset.MinValue)));
			}
		}
		A(WaterPill.Report, P_1, IslandWindow.m_g);
	}

	private void ap()
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			int num = r.Data.Current?.Stage ?? 0;
			bool gardenWaiting = GardenWaiting;
			bool flag = this.m_A == WaterPill.Reminder;
			bool flag2 = this.m_A == WaterPill.Drinking;
			this.b.Visibility = p((flag || flag2) && this.m_H != null);
			this.b.Agent = this.m_H;
			System.Windows.Controls.Button button = this.c;
			Visibility visibility = (this.D.Visibility = p(flag));
			button.Visibility = visibility;
			this.c.Content = (gardenWaiting ? global::a.A.Garden_ChooseSeed : global::a.A.Garden_DrankIt);
			System.Windows.Controls.Button button2 = this.d;
			WaterPill waterPill = this.m_A;
			bool flag3 = ((waterPill == WaterPill.After || waterPill == WaterPill.TurnedOn) ? true : false);
			button2.Visibility = p(flag3);
			this.k.Inlines.Clear();
			this.k.SetResourceReference(TextBlock.ForegroundProperty, flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			switch (this.m_A)
			{
			case WaterPill.Reminder:
			case WaterPill.Drinking:
				this.k.Text = (gardenWaiting ? global::a.A.Garden_RemindNoTree : ((this.m_H != null) ? global::a.A.Garden_RemindAgent : global::a.A.Garden_RemindFallback));
				this.B.Source = (flag2 ? global::C.P.C() : (gardenWaiting ? global::C.P.D() : global::C.P.A(num, true)));
				break;
			case WaterPill.After:
			{
				global::C.N today = r.Data.Today;
				this.k.Inlines.Add(new Run(global::a.A.A(global::a.A.Garden_PlusMl, this.m_A?.Ml ?? r.Settings.CupMl)));
				Run run2 = new Run(global::a.A.A(global::a.A.Garden_AfterCup, today.Ml, r.Settings.GoalMl))
				{
					FontWeight = FontWeights.Medium
				};
				run2.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
				this.k.Inlines.Add(run2);
				this.B.Source = global::C.P.A(num, false);
				break;
			}
			case WaterPill.TurnedOn:
			{
				this.k.Inlines.Add(new Run(global::a.A.Garden_TurnedOn));
				Run run = new Run(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.A.A(global::a.A.Garden_TurnedOnToday, b(r.Data.Today.Ml), b(r.Settings.GoalMl)))
				{
					FontWeight = FontWeights.Medium
				};
				run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
				this.k.Inlines.Add(run);
				this.B.Source = (gardenWaiting ? global::C.P.D() : global::C.P.A(num, false));
				break;
			}
			case WaterPill.Report:
			{
				TextBlock textBlock = this.k;
				textBlock.Text = this.m_A switch
				{
					GardenReport.Bloomed => global::a.A.Garden_ReportBloom, 
					GardenReport.Thirsty => global::a.A.Garden_ReportThirsty, 
					GardenReport.Died => global::a.A.Garden_ReportDied, 
					_ => global::a.A.Garden_ReportGrew, 
				};
				this.k.SetResourceReference(TextBlock.ForegroundProperty, (this.m_A == GardenReport.Bloomed) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amY() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
				System.Windows.Controls.Image image = this.B;
				image.Source = this.m_A switch
				{
					GardenReport.Bloomed => global::C.P.A(5, false), 
					GardenReport.Died => global::C.P.B(A(r.Data)), 
					_ => global::C.P.A(num, this.m_A == GardenReport.Thirsty), 
				};
				break;
			}
			}
		}
	}

	private static string A(global::C.O P_0)
	{
		return h((from m in P_0.Pages.SelectMany((List<global::C.M> result) => result)
			where m.EndedOn.HasValue
			select m).MaxBy((global::C.M m) => m.EndedOn)?.Species ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck());
	}

	private double A(IslandView P_0, double P_1)
	{
		this.m_A = aL();
		(bool, bool, int, bool) tuple = this.m_A;
		bool item = tuple.Item1;
		bool item2 = tuple.Item2;
		int item3 = tuple.Item3;
		bool item4 = tuple.Item4;
		string text = (item4 ? global::a.A.Garden_ChooseSeed : global::a.A.A(global::a.A.Garden_PotTip, this.m_A?.Settings.CupMl ?? 250));
		(System.Windows.Controls.Button, bool, FrameworkElement)[] array = new(System.Windows.Controls.Button, bool, FrameworkElement)[3]
		{
			(this.B, item && P_0 == IslandView.Rest, this.B),
			(this.b, LivePhoneCount == 0 && (item2 || item4) && P_0 == IslandView.Working, this.a),
			(this.C, (item2 || item4) && P_0 == IslandView.Music, this.f)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(System.Windows.Controls.Button, bool, FrameworkElement) tuple2 = array[i];
			System.Windows.Controls.Button item5 = tuple2.Item1;
			bool item6 = tuple2.Item2;
			FrameworkElement item7 = tuple2.Item3;
			item5.Visibility = p(item6);
			item5.ToolTip = text;
			AutomationProperties.SetName(item5, text);
			if (item6 && item5.Content is Grid { Children: { Count: 2 } children } && children[0] is System.Windows.Controls.Image image && children[1] is FrameworkElement frameworkElement)
			{
				image.Source = (item4 ? global::C.P.D() : global::C.P.A(item3, item2));
				frameworkElement.Visibility = p(item4);
			}
			Thickness margin = item7.Margin;
			item7.Margin = new Thickness(margin.Left, margin.Top, item6 ? 6 : 14, margin.Bottom);
		}
		switch (P_0)
		{
		case IslandView.Rest:
			if (item)
			{
				return P_1 + 38.0;
			}
			break;
		case IslandView.Working:
			if (LivePhoneCount == 0 && (item2 || item4))
			{
				return P_1 + 36.0;
			}
			break;
		case IslandView.Music:
			if (item2 || item4)
			{
				return P_1 + 36.0;
			}
			break;
		case IslandView.Water:
		{
			WaterPill waterPill = this.m_A;
			if ((uint)(waterPill - 1) <= 1u)
			{
				return item4 ? 476 : ((this.m_H != null) ? 500 : 372);
			}
			if (this.m_A == WaterPill.TurnedOn)
			{
				return 360.0;
			}
			if (this.m_A == WaterPill.Report)
			{
				return this.m_A switch
				{
					GardenReport.Bloomed => 340.0, 
					GardenReport.Died => 270.0, 
					_ => P_1, 
				};
			}
			break;
		}
		}
		return P_1;
	}

	private static Grid aQ()
	{
		System.Windows.Controls.Image image = new System.Windows.Controls.Image
		{
			Width = 21.0,
			Height = 38.0,
			Stretch = Stretch.Fill,
			VerticalAlignment = VerticalAlignment.Bottom
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		Border element = new Border
		{
			Width = 12.0,
			Height = 12.0,
			CornerRadius = new CornerRadius(6.0),
			Background = System.Windows.Media.Brushes.White,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 2.0, 1.0, 0.0),
			Visibility = Visibility.Collapsed,
			Effect = new DropShadowEffect
			{
				BlurRadius = 3.0,
				ShadowDepth = 1.0,
				Direction = 270.0,
				Opacity = 0.3
			},
			Child = new TextBlock
			{
				Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI(),
				FontSize = 11.0,
				FontWeight = FontWeights.ExtraBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(31, 138, 62)),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, -2.0, 0.0, 0.0)
			}
		};
		return new Grid
		{
			Width = 36.0,
			Height = 38.0,
			Children = 
			{
				(UIElement)image,
				(UIElement)element
			}
		};
	}

	private bool aq()
	{
		global::C.R r = this.m_A;
		if (r == null || !r.Active)
		{
			return false;
		}
		global::C.n settings = r.Settings;
		return global::C.o.A(r.Data.Today.Ml, global::C.o.A(DateTime.Now, settings.DayStartHour, settings.GoalMl), settings.CupMl, settings.GoalMl);
	}

	private void OnPotClick(object sender, RoutedEventArgs e)
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			if (GardenWaiting)
			{
				f(false);
				return;
			}
			this.m_A = r.A(DateTimeOffset.UtcNow);
			this.m_H = null;
			A(WaterPill.After, DateTimeOffset.UtcNow, IslandWindow.m_f);
		}
	}

	private void OnWaterDrank(object sender, RoutedEventArgs e)
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		if (GardenWaiting)
		{
			this.m_A = WaterPill.None;
			f(false);
			return;
		}
		this.m_A = r.A(DateTimeOffset.UtcNow);
		if (!Motion.Enabled)
		{
			A(WaterPill.After, DateTimeOffset.UtcNow, IslandWindow.m_f);
		}
		else
		{
			A(WaterPill.Drinking, DateTimeOffset.UtcNow, IslandWindow.m_f);
		}
	}

	private void OnWaterLater(object sender, RoutedEventArgs e)
	{
		ao();
	}

	private static string b(int P_0)
	{
		return ((double)P_0 / 1000.0).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajz(), global::a.A.Culture ?? CultureInfo.CurrentCulture);
	}

	private void OnWaterUndo(object sender, RoutedEventArgs e)
	{
		if (this.m_A == WaterPill.TurnedOn)
		{
			this.m_A?.A(delegate(global::C.n P_0)
			{
				P_0.Enabled = false;
			});
		}
		global::C.m m = this.m_A;
		if (m != null)
		{
			this.m_A?.A(m);
		}
		ao();
	}

	private void OnWaterClick(object sender, MouseButtonEventArgs e)
	{
		if (this.m_A == WaterPill.Report)
		{
			this.m_A = WaterPill.None;
			aM();
		}
	}

	private void F(bool P_0)
	{
		bool flag = P_0 && !this.m_N;
		if (P_0)
		{
			this.m_E?.Stop();
		}
		else if (this.m_N)
		{
			if (this.m_E == null)
			{
				this.m_E = A(IslandWindow.m_h, aR);
			}
			this.m_E.Start();
		}
		this.m_N = P_0;
		if (P_0)
		{
			global::C.R r = this.m_A;
			if (r != null)
			{
				if (flag)
				{
					(int, int, DateTimeOffset)? tuple = this.m_A;
					if (tuple.HasValue)
					{
						(int, int, DateTimeOffset) valueOrDefault = tuple.GetValueOrDefault();
						(int, int, DateTimeOffset) value = valueOrDefault;
						value.Item3 = DateTimeOffset.UtcNow;
						this.m_A = value;
					}
				}
				bool setUp = r.Data.SetUp;
				bool flag2 = !Visiting;
				bool flag3 = flag2 && this.m_P;
				this.aS.Visibility = p(flag2 && !setUp && !flag3);
				this.P.Visibility = p(flag2 && setUp && !this.m_m && !flag3);
				this.au.Visibility = p(flag2 && setUp && this.m_m && !flag3);
				StackPanel stackPanel = this.p;
				Visibility visibility = (this.Z.Visibility = p(flag3));
				stackPanel.Visibility = visibility;
				this.al.Visibility = p(flag2 && !flag3);
				this.aP.Visibility = p(flag2 && this.m_Q && !flag3);
				if (!setUp && flag)
				{
					aU();
				}
				if (flag || this.m_q || al() != this.m_O)
				{
					this.m_q = false;
					ar();
					aS();
					Cy();
					if (this.m_Q)
					{
						aY();
					}
					if (this.m_P)
					{
						aW();
					}
					if (this.m_m)
					{
						@as();
					}
				}
				aT();
				return;
			}
		}
		if (!P_0)
		{
			Cx();
			av();
			this.m_Q = false;
			this.m_A = null;
			this.m_m = false;
		}
		aT();
	}

	private void aR()
	{
		this.m_E?.Stop();
		this.m_A.A();
		foreach (System.Windows.Controls.Button item in this.m_A)
		{
			A(item).Source = null;
		}
		foreach (System.Windows.Controls.Button item2 in this.m_a)
		{
			a(item2).Background = null;
		}
		global::C.P.A();
		global::b.z.A();
	}

	private void ar()
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		this.m_O = al();
		ax();
		if (Visiting)
		{
			this.m_A = null;
			B(DateTimeOffset.UtcNow);
			return;
		}
		global::C.O data = r.Data;
		this.m_A.A(global::C.o.B(r.Settings.Ground, global::C.e.IsPremium), this.m_N && Motion.Enabled);
		int num = Math.Max(1, data.Pages.Count);
		int num2 = Math.Clamp(this.m_A ?? data.CurrentPage, 0, num - 1);
		IReadOnlyList<global::C.M> readOnlyList = ((data.SetUp && num2 < data.Pages.Count) ? data.Pages[num2] : null);
		int num3 = (data.SetUp ? ((num2 == data.CurrentPage) ? data.CurrentPlot : (-1)) : 0);
		(int, int, DateTimeOffset, bool)? tuple = this.m_A;
		int num4;
		if (tuple.HasValue)
		{
			(int, int, DateTimeOffset, bool) valueOrDefault = tuple.GetValueOrDefault();
			if (!valueOrDefault.Item4 && valueOrDefault.Item1 == num2)
			{
				num4 = valueOrDefault.Item2;
				goto IL_0128;
			}
		}
		num4 = -1;
		goto IL_0128;
		IL_0128:
		int num5 = num4;
		this.m_A.A(readOnlyList, num3, h, num5);
		for (int i = 0; i < 32; i++)
		{
			global::C.M plot = ((readOnlyList != null && i < readOnlyList.Count) ? readOnlyList[i] : null);
			this.m_A.A(i, A(plot, i, i == num3));
		}
		this.aN.Visibility = p(data.Pages.Count > 1 && !Visiting);
		this.Bz.Text = global::a.A.A(global::a.A.Garden_Page, num2 + 1, num);
		this.aK.IsEnabled = num2 > 0;
		this.ak.IsEnabled = num2 < num - 1;
		B(DateTimeOffset.UtcNow);
	}

	private void B(DateTimeOffset P_0)
	{
		if (Visiting)
		{
			E(P_0);
			return;
		}
		global::C.R r = this.m_A;
		if (r == null || this.m_P || this.m_Q)
		{
			return;
		}
		global::C.O data = r.Data;
		int num = Math.Clamp(this.m_A ?? data.CurrentPage, 0, Math.Max(0, data.Pages.Count - 1));
		bool flag = data.SetUp && num == data.CurrentPage;
		double num2 = (Motion.Enabled ? (P_0 - this.m_B).TotalMilliseconds : 0.0);
		Func<DateTimeOffset?, double?> func = delegate(DateTimeOffset? dateTimeOffset)
		{
			if (!dateTimeOffset.HasValue)
			{
				return (double?)null;
			}
			DateTimeOffset valueOrDefault3 = dateTimeOffset.GetValueOrDefault();
			return (P_0 - valueOrDefault3).TotalMilliseconds;
		};
		(int, int, DateTimeOffset)? tuple = this.m_A;
		(int, int, DateTimeOffset)? obj;
		if (tuple.HasValue)
		{
			(int, int, DateTimeOffset) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == num && valueOrDefault.Item3 != DateTimeOffset.MinValue)
			{
				obj = valueOrDefault;
				goto IL_011a;
			}
		}
		obj = null;
		goto IL_011a;
		IL_011a:
		(int, int, DateTimeOffset)? tuple2 = obj;
		(int, int, DateTimeOffset, bool)? tuple3 = this.m_A;
		(int, int, DateTimeOffset, bool)? obj2;
		if (tuple3.HasValue)
		{
			(int, int, DateTimeOffset, bool) valueOrDefault2 = tuple3.GetValueOrDefault();
			if (valueOrDefault2.Item1 == num)
			{
				obj2 = valueOrDefault2;
				goto IL_0153;
			}
		}
		obj2 = null;
		goto IL_0153;
		IL_0153:
		(int, int, DateTimeOffset, bool)? tuple4 = obj2;
		this.m_A.A(num2, Motion.Enabled, new global::C.L(flag && aq(), flag ? func(this.m_b) : ((double?)null), func(tuple2?.Item3), tuple2?.Item2 ?? (-1), func(tuple4?.Item3), tuple4?.Item2 ?? (-1)));
	}

	private static string A(global::C.M? plot, int P_1, bool P_2)
	{
		if ((plot == null || plot.State == PlotState.Empty) ? true : false)
		{
			if (!P_2)
			{
				return global::a.A.A(global::a.A.Garden_Plot, P_1 + 1, global::a.A.Garden_EmptyPlot);
			}
			return global::a.A.A(global::a.A.Garden_PlotWaiting, P_1 + 1);
		}
		string text = plot.State switch
		{
			PlotState.Stump => global::a.A.Garden_Stump, 
			PlotState.Bloomed => C(5), 
			_ => C(plot.Stage), 
		};
		string text2 = I(h(plot.Species));
		return global::a.A.A(P_2 ? global::a.A.Garden_PlotCurrent : global::a.A.Garden_Plot, P_1 + 1, text2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text);
	}

	private static string C(int P_0)
	{
		return P_0 switch
		{
			0 => global::a.A.Garden_Stage0, 
			1 => global::a.A.Garden_Stage1, 
			2 => global::a.A.Garden_Stage2, 
			3 => global::a.A.Garden_Stage3, 
			4 => global::a.A.Garden_Stage4, 
			_ => global::a.A.Garden_Stage5, 
		};
	}

	private static string I(string P_0)
	{
		if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNZ()))
		{
			if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNY()))
			{
				if (P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNy())
				{
					return global::a.A.Garden_Species_peach;
				}
				return global::a.A.Garden_Species_basic;
			}
			return global::a.A.Garden_Species_rose;
		}
		return global::a.A.Garden_Species_xmas;
	}

	private static string i(string P_0)
	{
		string garden_Plant = global::a.A.Garden_Plant;
		string text = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNZ()) ? global::a.A.Garden_PlantName_xmas : ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNY()) ? global::a.A.Garden_PlantName_rose : ((!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNy())) ? global::a.A.Garden_PlantName_basic : global::a.A.Garden_PlantName_peach)));
		return global::a.A.A(garden_Plant, text);
	}

	private void aS()
	{
		global::C.R r = this.m_A;
		if (r == null || !r.Data.SetUp)
		{
			return;
		}
		global::C.O data = r.Data;
		global::C.n settings = r.Settings;
		int ml = data.Today.Ml;
		bool flag = ml >= settings.GoalMl;
		bool flag2 = global::C.o.a(data);
		int num = global::C.o.A(DateTime.Now, settings.DayStartHour, settings.GoalMl);
		bool flag3 = aq();
		this.bm.Text = ml.ToString(CultureInfo.CurrentCulture);
		this.bN.Text = global::a.A.A(global::a.A.Garden_OfGoal, settings.GoalMl);
		this.@as.Width = 208.0 * Math.Min(1.0, (double)ml / (double)settings.GoalMl);
		this.@as.SetResourceReference(Border.BackgroundProperty, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
		this.@as.Opacity = (flag2 ? 0.45 : 1.0);
		this.aT.Visibility = p(!flag2);
		this.aT.Margin = new Thickness(Math.Clamp(208.0 * (double)num / (double)settings.GoalMl - 1.0, 0.0, 206.0), -3.0, 0.0, -3.0);
		string name;
		string name2;
		string text;
		string text2;
		if (!flag2)
		{
			if (!flag)
			{
				if (!flag3)
				{
					(name, name2, text, text2) = ((data.Today.Cups.Count == 0) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), null, global::a.A.Garden_NewDay) : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amt(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRr(), global::a.A.Garden_OnTrack));
				}
				else
				{
					string garden_Behind = global::a.A.Garden_Behind;
					text2 = garden_Behind;
					text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRS();
					name2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs();
					name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY();
				}
			}
			else
			{
				string garden_Behind = global::a.A.Garden_GoalReached;
				text2 = garden_Behind;
				text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRr();
				name2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA();
				name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amt();
			}
		}
		else
		{
			string garden_Behind = global::a.A.A(global::a.A.Garden_PlotEmpty, data.CurrentPlot + 1);
			text2 = garden_Behind;
			text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRs();
			name2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv();
			name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY();
		}
		this.at.SetResourceReference(Border.BackgroundProperty, name);
		this.bn.SetResourceReference(TextBlock.ForegroundProperty, name2);
		this.R.SetResourceReference(Shape.StrokeProperty, name2);
		this.R.Visibility = p(text != null);
		this.R.Data = ((text == null) ? null : ((Geometry)FindResource(text)));
		this.bn.Text = text2;
		A(data, flag3);
		this.bo.Text = (flag2 ? global::a.A.Garden_ChooseSeed : (flag ? global::a.A.Garden_GoalReached : global::a.A.Garden_Drank));
		this.bP.Text = (flag2 ? string.Empty : global::a.A.A(global::a.A.Garden_PlusMl, settings.CupMl));
		this.r.Data = (Geometry)FindResource(flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRT());
		if (flag && !flag2)
		{
			this.ap.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amt());
			this.ap.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA());
		}
		else
		{
			this.ap.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ams());
			this.ap.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT());
		}
		List<global::C.m> cups = data.Today.Cups;
		this.bp.Inlines.Clear();
		this.bp.Inlines.Add(new Run((cups.Count == 1) ? global::a.A.Garden_CupsOne : global::a.A.A(global::a.A.Garden_CupsMany, cups.Count))
		{
			FontWeight = FontWeights.Bold
		});
		Run run = new Run((cups.Count == 0) ? global::a.A.Garden_NoCupsYet : global::a.A.A(global::a.A.Garden_LastCup, b(cups.Max((global::C.m P_0) => P_0.At))));
		run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		this.bp.Inlines.Add(run);
		(global::C.m, DateTimeOffset)? tuple2 = this.m_A;
		this.aU.Visibility = p(tuple2.HasValue);
		this.aQ.Visibility = p(!tuple2.HasValue);
		if (tuple2.HasValue)
		{
			(global::C.m, DateTimeOffset) valueOrDefault = tuple2.GetValueOrDefault();
			this.bR.Inlines.Clear();
			this.bR.Inlines.Add(new Run(global::a.A.A(global::a.A.Garden_PlusMl, valueOrDefault.Item1.Ml))
			{
				FontWeight = FontWeights.Bold
			});
			Run run2 = new Run(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + b(valueOrDefault.Item1.At));
			run2.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			this.bR.Inlines.Add(run2);
			this.bq.Text = Math.Max(1, (int)Math.Ceiling((valueOrDefault.Item2 - DateTimeOffset.UtcNow).TotalSeconds)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajk();
		}
	}

	private void A(global::C.O P_0, bool P_1)
	{
		this.bO.Inlines.Clear();
		global::C.M current = P_0.Current;
		if (current == null)
		{
			return;
		}
		if (current.State == PlotState.Empty)
		{
			this.bO.Inlines.Add(new Run(global::a.A.Garden_NoTree));
			return;
		}
		global::C.M m = current;
		if (m == null)
		{
			goto IL_007e;
		}
		int wilt = m.Wilt;
		(string, string) tuple;
		if (wilt < 2)
		{
			if (wilt != 1)
			{
				goto IL_007e;
			}
			tuple = (global::a.A.Garden_Yellowing, global::a.A.Garden_HealsLine);
		}
		else
		{
			tuple = (global::a.A.Garden_Drooping, global::a.A.Garden_HealsLine);
		}
		goto IL_00da;
		IL_007e:
		tuple = ((!P_1) ? (C(current.Stage), (global::C.o.A(current) == 1) ? global::a.A.Garden_ToBloomOne : global::a.A.A(global::a.A.Garden_ToBloomMany, global::C.o.A(current))) : (C(current.Stage), global::a.A.Garden_ThirstyLine));
		goto IL_00da;
		IL_00da:
		(string, string) tuple2 = tuple;
		string item = tuple2.Item1;
		string item2 = tuple2.Item2;
		string text = I(h(current.Species));
		int? num = this.m_A;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault != P_0.CurrentPage)
			{
				text = global::a.A.A(global::a.A.Garden_PagePrefix, P_0.CurrentPage + 1, text);
			}
		}
		Run run = new Run(text)
		{
			FontWeight = FontWeights.Bold
		};
		run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		this.bO.Inlines.Add(run);
		this.bO.Inlines.Add(new Run(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + item + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + item2));
	}

	private void @as()
	{
		global::C.R A = this.m_A;
		if (A == null)
		{
			return;
		}
		List<global::C.m> list = A.Data.Today.Cups.OrderByDescending((global::C.m P_0) => P_0.At).ToList();
		this.bu.Text = global::a.A.A(global::a.A.Garden_CupsHeader, list.Count);
		TextBlock textBlock = this.bV;
		string garden_DayEnds = global::a.A.Garden_DayEnds;
		object[] array = new object[1];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendFormatted(A.Settings.DayStartHour, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CL());
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		textBlock.Text = global::a.A.A(garden_DayEnds, array);
		this.Q.Children.Clear();
		if (list.Count == 0)
		{
			this.Q.Children.Add(new TextBlock
			{
				Text = global::a.A.Garden_NoCups,
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRt()),
				Margin = new Thickness(6.0, 4.0, 6.0, 0.0)
			});
			return;
		}
		for (int num = 0; num < list.Count; num++)
		{
			global::C.m A2 = list[num];
			DockPanel dockPanel = new DockPanel
			{
				Height = 28.0,
				Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
			};
			Border border = new Border
			{
				CornerRadius = new CornerRadius(10.0),
				Padding = new Thickness(10.0, 0.0, 4.0, 0.0),
				Child = dockPanel
			};
			if (num % 2 == 0)
			{
				border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			}
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRU()),
				Width = 24.0,
				Height = 24.0,
				Tag = FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRu()),
				VerticalAlignment = VerticalAlignment.Center
			};
			button.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			AutomationProperties.SetName(button, global::a.A.A(global::a.A.Garden_RemoveCup, b(A2.At)));
			button.Click += delegate
			{
				A.A(A2);
			};
			DockPanel.SetDock(button, Dock.Right);
			dockPanel.Children.Add(button);
			TextBlock textBlock2 = new TextBlock
			{
				Text = b(A2.At),
				Width = 40.0,
				FontSize = 12.5,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			dockPanel.Children.Add(textBlock2);
			TextBlock textBlock3 = new TextBlock();
			textBlock3.Text = global::a.A.A(global::a.A.Garden_Ml, A2.Ml);
			textBlock3.FontSize = 12.5;
			textBlock3.FontWeight = FontWeights.SemiBold;
			textBlock3.VerticalAlignment = VerticalAlignment.Center;
			TextBlock textBlock4 = textBlock3;
			textBlock4.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			dockPanel.Children.Add(textBlock4);
			this.Q.Children.Add(border);
		}
	}

	private static string b(DateTimeOffset P_0)
	{
		return P_0.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.InvariantCulture);
	}

	private void OnGardenDrink(object sender, RoutedEventArgs e)
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			if (GardenWaiting)
			{
				f(false);
				return;
			}
			int ml = r.Data.Today.Ml;
			global::C.m item = r.A(DateTimeOffset.UtcNow);
			this.m_A = (item, DateTimeOffset.UtcNow + IslandWindow.m_f);
			this.m_b = ((ml < r.Settings.GoalMl * 3 / 2) ? new DateTimeOffset?(DateTimeOffset.UtcNow) : ((DateTimeOffset?)null));
			aT();
			aS();
		}
	}

	private void OnGardenUndo(object sender, RoutedEventArgs e)
	{
		(global::C.m, DateTimeOffset)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(global::C.m, DateTimeOffset) valueOrDefault = tuple.GetValueOrDefault();
			this.m_A = null;
			this.m_b = null;
			this.m_A?.A(valueOrDefault.Item1);
		}
	}

	private void OnGardenCupsOpen(object sender, RoutedEventArgs e)
	{
		this.m_m = true;
		this.m_q = true;
		cc();
	}

	private void OnGardenCupsBack(object sender, RoutedEventArgs e)
	{
		this.m_m = false;
		this.m_q = true;
		cc();
	}

	private void OnGardenPrev(object sender, RoutedEventArgs e)
	{
		c(-1);
	}

	private void OnGardenNext(object sender, RoutedEventArgs e)
	{
		c(1);
	}

	private void c(int P_0)
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			int num = Math.Clamp((this.m_A ?? r.Data.CurrentPage) + P_0, 0, Math.Max(0, r.Data.Pages.Count - 1));
			this.m_A = ((num == r.Data.CurrentPage) ? ((int?)null) : new int?(num));
			ar();
			aS();
		}
	}

	private void aT()
	{
		if (!Motion.Enabled || (!this.m_N && this.m_A != WaterPill.Drinking))
		{
			(int, int, DateTimeOffset, bool)? tuple = this.m_A;
			if (!tuple.HasValue || tuple.GetValueOrDefault().Item4)
			{
				this.m_d?.Stop();
				return;
			}
		}
		if (this.m_d == null)
		{
			this.m_d = new DispatcherTimer(TimeSpan.FromMilliseconds(50L), DispatcherPriority.Render, delegate
			{
				OnGardenFrame();
			}, base.Dispatcher);
			this.m_B = DateTimeOffset.UtcNow;
		}
		this.m_d.Start();
	}

	private void OnGardenFrame()
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		(int, int, DateTimeOffset, bool)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(int, int, DateTimeOffset, bool) valueOrDefault = tuple.GetValueOrDefault();
			if (!valueOrDefault.Item4 && (utcNow - valueOrDefault.Item3).TotalMilliseconds >= 420.0)
			{
				(int, int, DateTimeOffset, bool) value = valueOrDefault;
				value.Item4 = true;
				this.m_A = value;
				ar();
				at();
			}
		}
		if (this.m_N)
		{
			B(utcNow);
		}
		if (this.m_A == WaterPill.Drinking && (utcNow - this.m_C).TotalMilliseconds >= 800.0)
		{
			this.m_A = WaterPill.After;
			this.m_c = utcNow + IslandWindow.m_f;
			ap();
			cc();
		}
		aT();
	}

	private void at()
	{
		TimeSpan value = TimeSpan.FromMilliseconds(200L);
		DoubleAnimation animation = new DoubleAnimation(0.4, 1.0, TimeSpan.FromMilliseconds(Motion.Enabled ? 450 : 200))
		{
			BeginTime = value
		};
		this.ap.BeginAnimation(UIElement.OpacityProperty, animation);
		if (Motion.Enabled)
		{
			ScaleTransform scaleTransform = new ScaleTransform();
			this.ap.RenderTransform = scaleTransform;
			DoubleAnimation animation2 = new DoubleAnimation(0.92, 1.0, TimeSpan.FromMilliseconds(450L))
			{
				BeginTime = value,
				EasingFunction = new BackEase
				{
					Amplitude = 0.5,
					EasingMode = EasingMode.EaseOut
				}
			};
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation2);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation2);
		}
	}

	private void aU()
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			this.m_o = true;
			global::C.n A = r.Settings;
			this.c.Text = A.GoalMl.ToString(CultureInfo.InvariantCulture);
			this.C.Text = A.WeightKg?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
			System.Windows.Controls.RadioButton radioButton = this.m_A.FirstOrDefault((System.Windows.Controls.RadioButton P_0) => (int)P_0.Tag == A.CupMl) ?? this.m_A.LastOrDefault();
			if (radioButton != null)
			{
				radioButton.IsChecked = true;
			}
			this.D.Text = A.CupMl.ToString(CultureInfo.InvariantCulture);
			this.D.Visibility = p(radioButton != null && (int)radioButton.Tag == 0);
			this.m_o = false;
			au();
		}
	}

	private void au()
	{
		this.bl.Inlines.Clear();
		int result;
		bool flag = !int.TryParse(this.C.Text, CultureInfo.InvariantCulture, out result);
		if (!flag)
		{
			bool flag2 = ((result < 20 || result > 300) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			this.bl.Text = global::a.A.Garden_NoWeight;
			return;
		}
		int A = global::C.o.A(result);
		this.bl.Inlines.Add(new Run(global::a.A.A(global::a.A.Garden_WeightHint, result, A) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO()));
		if (aV() == A)
		{
			Run run = new Run(global::a.A.Garden_Using)
			{
				FontWeight = FontWeights.SemiBold
			};
			run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA());
			this.bl.Inlines.Add(run);
			return;
		}
		Hyperlink hyperlink = new Hyperlink(new Run(global::a.A.Garden_Use))
		{
			FontWeight = FontWeights.SemiBold,
			TextDecorations = null,
			Cursor = System.Windows.Input.Cursors.Hand
		};
		hyperlink.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiW());
		hyperlink.Click += delegate
		{
			this.c.Text = A.ToString(CultureInfo.InvariantCulture);
		};
		this.bl.Inlines.Add(hyperlink);
	}

	private int? aV()
	{
		if (!int.TryParse(this.c.Text, CultureInfo.InvariantCulture, out var result) || result < 1000 || result > 5000)
		{
			return null;
		}
		return result;
	}

	private void OnGardenGoalChanged(object sender, TextChangedEventArgs e)
	{
		if (!this.m_o)
		{
			this.m_n = true;
			au();
		}
	}

	private void OnGardenWeightChanged(object sender, TextChangedEventArgs e)
	{
		if (!this.m_o)
		{
			if (!this.m_n && int.TryParse(this.C.Text, CultureInfo.InvariantCulture, out var result) && result >= 20 && result <= 300)
			{
				this.m_o = true;
				this.c.Text = global::C.o.A(result).ToString(CultureInfo.InvariantCulture);
				this.m_o = false;
			}
			au();
		}
	}

	private void OnGardenCupChecked(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.RadioButton { Tag: var tag } && tag is int num)
		{
			this.D.Visibility = p(num == 0);
		}
	}

	private void OnGardenFieldPress(object sender, MouseButtonEventArgs e)
	{
		B(true);
	}

	private void OnGardenStart(object sender, RoutedEventArgs e)
	{
		if (this.m_A != null)
		{
			B(false);
			f(true);
		}
	}

	private void a(global::C.R P_0)
	{
		int num = aV() ?? P_0.Settings.GoalMl;
		int num2 = (this.m_A.FirstOrDefault((System.Windows.Controls.RadioButton radioButton) => radioButton.IsChecked == true)?.Tag as int?) ?? 250;
		int result;
		int num3 = ((num2 != 0) ? num2 : (int.TryParse(this.D.Text, CultureInfo.InvariantCulture, out result) ? Math.Clamp(result / 50 * 50, 100, 1000) : 250));
		int result2;
		int? num4 = ((int.TryParse(this.C.Text, CultureInfo.InvariantCulture, out result2) && result2 >= 20 && result2 <= 300) ? new int?(result2) : ((int?)null));
		P_0.A(num / 100 * 100, num3, num4, DateTime.Now);
	}

	private void OnWaitingPlot()
	{
		global::C.R r = this.m_A;
		if (r != null && !r.Data.SetUp)
		{
			OnGardenStart(this, new RoutedEventArgs());
		}
		else
		{
			f(false);
		}
	}

	private void f(bool P_0)
	{
		global::C.R r = this.m_A;
		if (r != null)
		{
			string text = global::C.o.B(r.Data);
			this.m_g = (global::C.o.A(text, global::C.e.IsPremium) ? text : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck());
			this.m_P = true;
			this.m_p = P_0;
			this.m_Q = false;
			this.m_m = false;
			this.m_A = null;
			this.m_A = IslandTab.Garden;
			this.m_az = true;
			this.m_q = true;
			B(true);
			cc();
		}
	}

	private void av()
	{
		if (this.m_P)
		{
			this.m_P = false;
			this.m_p = false;
			B(false);
			this.m_q = true;
		}
	}

	private void aW()
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		bool isPremium = global::C.e.IsPremium;
		if (!global::C.o.A(this.m_g, isPremium))
		{
			this.m_g = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ck();
		}
		if (this.B.Children.Count == 0)
		{
			foreach (System.Windows.Controls.Button item in this.m_A)
			{
				this.B.Children.Add(item);
			}
		}
		int num = (this.m_p ? 1 : (r.Data.CurrentPlot + 1));
		this.bD.Text = (this.m_p ? global::a.A.Garden_PickSubSetup : global::a.A.A(global::a.A.Garden_PickSub, num));
		this.br.Text = global::a.A.Garden_Step2;
		this.br.Visibility = p(this.m_p);
		this.bS.Text = I(this.m_g);
		this.bT.Text = global::a.A.A(global::a.A.Garden_PickKeys, num);
		this.bt.Text = i(this.m_g);
		this.bU.Text = (this.m_p ? global::a.A.Garden_BackStep : global::a.A.Garden_Cancel);
		bool flag = al();
		foreach (System.Windows.Controls.Button item2 in this.m_A)
		{
			A(item2, (string)item2.CommandParameter, isPremium, flag);
		}
	}

	private System.Windows.Controls.Button J(string P_0)
	{
		Border border = new Border
		{
			Height = 104.0,
			CornerRadius = new CornerRadius(11.0),
			ClipToBounds = true
		};
		border.Child = new System.Windows.Controls.Image
		{
			Width = 84.0,
			Height = 168.0,
			VerticalAlignment = VerticalAlignment.Bottom,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 0.0, -2.0),
			Stretch = Stretch.Fill
		};
		RenderOptions.SetBitmapScalingMode(border.Child, BitmapScalingMode.HighQuality);
		TextBlock textBlock = new TextBlock
		{
			FontSize = 12.5,
			LineHeight = 15.0,
			FontWeight = FontWeights.Bold,
			TextWrapping = TextWrapping.Wrap,
			Height = 30.0,
			Margin = new Thickness(3.0, 6.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Bottom
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		TextBlock textBlock2 = new TextBlock
		{
			FontSize = 11.0,
			Margin = new Thickness(3.0, 1.0, 0.0, 0.0)
		};
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		Grid element = new Grid
		{
			Width = 22.0,
			Height = 21.0,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 4.0, 4.0, 0.0)
		};
		System.Windows.Controls.Button A = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRV()),
			Tag = new CornerRadius(16.0),
			Width = 88.0,
			Height = 172.0,
			Padding = new Thickness(4.0, 4.0, 4.0, 7.0),
			VerticalAlignment = VerticalAlignment.Top,
			CommandParameter = P_0,
			Content = new Grid
			{
				Children = 
				{
					(UIElement)new StackPanel
					{
						Children = 
						{
							(UIElement)border,
							(UIElement)textBlock,
							(UIElement)textBlock2
						}
					},
					(UIElement)element
				}
			},
			RenderTransform = new TranslateTransform()
		};
		A.Click += delegate
		{
			OnSeedTile(P_0);
		};
		A.MouseEnter += delegate
		{
			this.A(A, true);
		};
		A.MouseLeave += delegate
		{
			this.A(A, false);
		};
		return A;
	}

	private static System.Windows.Controls.Image A(System.Windows.Controls.Button P_0)
	{
		return (System.Windows.Controls.Image)((Border)((StackPanel)((Grid)P_0.Content).Children[0]).Children[0]).Child;
	}

	private static Border a(System.Windows.Controls.Button P_0)
	{
		return (Border)((StackPanel)((Grid)P_0.Content).Children[0]).Children[0];
	}

	private void A(System.Windows.Controls.Button P_0, string P_1, bool P_2, bool P_3)
	{
		bool flag = !global::C.o.A(P_1, P_2);
		bool flag2 = P_1 == this.m_g;
		Grid obj = (Grid)P_0.Content;
		StackPanel obj2 = (StackPanel)obj.Children[0];
		Border obj3 = (Border)obj2.Children[0];
		System.Windows.Controls.Image image = A(P_0);
		obj3.Background = new LinearGradientBrush(P_3 ? System.Windows.Media.Color.FromArgb(26, 127, 166, 245) : System.Windows.Media.Color.FromRgb(234, 241, 253), P_3 ? System.Windows.Media.Color.FromArgb(36, 48, 209, 88) : System.Windows.Media.Color.FromRgb(227, 243, 225), 90.0);
		image.Source = (flag ? global::C.P.a(P_1) : global::C.P.A(P_1));
		image.Opacity = (flag ? 0.7 : 1.0);
		((TextBlock)obj2.Children[1]).Text = I(P_1);
		((TextBlock)obj2.Children[2]).Text = (global::C.o.A(P_1) ? global::a.A.Garden_PremiumTag : global::a.A.Garden_Free);
		A((Grid)obj.Children[1], flag, flag2, P_3);
		P_0.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT() : (P_0.IsMouseOver ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()));
		P_0.BorderBrush = (flag2 ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs())) : System.Windows.Media.Brushes.Transparent);
		AutomationProperties.SetName(P_0, flag ? global::a.A.A(global::a.A.Garden_LockedSeed, I(P_1)) : (flag2 ? global::a.A.A(global::a.A.Garden_Selected, I(P_1)) : I(P_1)));
	}

	private void A(System.Windows.Controls.Button P_0, bool P_1)
	{
		if ((string)P_0.CommandParameter != this.m_g)
		{
			P_0.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		}
		if (Motion.Enabled && P_0.RenderTransform is TranslateTransform translateTransform)
		{
			translateTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(P_1 ? (-2) : 0, TimeSpan.FromMilliseconds(300L))
			{
				EasingFunction = new BackEase
				{
					Amplitude = 0.45,
					EasingMode = EasingMode.EaseOut
				}
			});
		}
	}

	private void OnSeedTile(string species)
	{
		if (!global::C.o.A(species, global::C.e.IsPremium))
		{
			this.m_a?.Invoke();
			return;
		}
		this.m_g = species;
		aW();
	}

	private void D(int P_0)
	{
		int num = this.m_A.FindIndex((System.Windows.Controls.Button button) => button.IsKeyboardFocused);
		int num2 = (((num >= 0) ? num : Array.IndexOf(global::C.o.A, this.m_g)) + P_0 + this.m_A.Count) % this.m_A.Count;
		string text = global::C.o.A[num2];
		if (global::C.o.A(text, global::C.e.IsPremium))
		{
			this.m_g = text;
			aW();
		}
		this.m_A[num2].Focus();
	}

	private void OnPlant(object sender, RoutedEventArgs e)
	{
		aw();
	}

	private void aw()
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		if (!global::C.o.A(this.m_g, global::C.e.IsPremium))
		{
			this.m_a?.Invoke();
			return;
		}
		if (this.m_p && !r.Data.SetUp)
		{
			a(r);
		}
		string text = this.m_g;
		av();
		if (r.A(text, DateTime.Now))
		{
			this.m_A = (r.Data.CurrentPage, r.Data.CurrentPlot, DateTimeOffset.UtcNow, false);
		}
		this.m_q = true;
		cc();
		aT();
	}

	private void OnPickCancel(object sender, RoutedEventArgs e)
	{
		av();
		cc();
	}

	private bool aX()
	{
		if (this.m_Q)
		{
			this.m_Q = false;
			cc();
			return true;
		}
		if (this.m_P && this.x.IsVisible)
		{
			av();
			cc();
			return true;
		}
		return false;
	}

	private bool A(Key P_0)
	{
		if (!this.m_P || !this.x.IsVisible)
		{
			return false;
		}
		switch (P_0)
		{
		case Key.Left:
		case Key.Right:
			D((P_0 == Key.Right) ? 1 : (-1));
			return true;
		case Key.Return:
			if (!(Keyboard.FocusedElement is System.Windows.Controls.Primitives.ButtonBase value) || this.m_A.Contains(value))
			{
				aw();
				return true;
			}
			break;
		}
		return false;
	}

	private static void A(Grid P_0, bool P_1, bool P_2, bool P_3)
	{
		P_0.Children.Clear();
		if (P_1)
		{
			P_0.Children.Add(new PremiumBadge
			{
				Width = 22.0,
				Height = 21.0,
				Still = true
			});
		}
		else if (P_2)
		{
			P_0.Children.Add(G(P_3));
		}
	}

	private static Border G(bool P_0)
	{
		return new Border
		{
			Width = 20.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(10.0),
			Margin = new Thickness(0.0, 1.0, 1.0, 0.0),
			Background = new SolidColorBrush(P_0 ? System.Windows.Media.Color.FromRgb(127, 166, 245) : System.Windows.Media.Color.FromRgb(36, 87, 197)),
			Child = new System.Windows.Shapes.Path
			{
				Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFz()),
				Stroke = System.Windows.Media.Brushes.White,
				StrokeThickness = 3.0,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round,
				Width = 12.0,
				Height = 12.0,
				Stretch = Stretch.Uniform
			}
		};
	}

	private void OnGroundButton(object sender, RoutedEventArgs e)
	{
		this.m_Q = !this.m_Q;
		aY();
		cc();
	}

	private void OnGroundHover(object sender, System.Windows.Input.MouseEventArgs e)
	{
		ax();
	}

	private void ax()
	{
		bool isMouseOver = this.al.IsMouseOver;
		if (this.m_Q)
		{
			this.al.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ams());
			this.P.SetResourceReference(Shape.StrokeProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT());
		}
		else
		{
			this.al.Background = (isMouseOver ? IslandWindow.m_I : IslandWindow.m_h);
			this.P.Stroke = IslandWindow.m_i;
		}
		global::C.R r = this.m_A;
		string text = j((r != null) ? global::C.o.B(r.Settings.Ground, global::C.e.IsPremium) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx());
		AutomationProperties.SetName(this.al, global::a.A.A(global::a.A.Garden_GroundButton, text));
	}

	private static string j(string P_0)
	{
		if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl()))
		{
			return global::a.A.Garden_Ground_meadow;
		}
		return global::a.A.Garden_Ground_sunset;
	}

	private System.Windows.Controls.Button K(string P_0)
	{
		Border element = new Border
		{
			Height = 58.0,
			CornerRadius = new CornerRadius(8.0)
		};
		TextBlock textBlock = new TextBlock
		{
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(2.0, 5.0, 0.0, 0.0)
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		Grid element2 = new Grid
		{
			Width = 22.0,
			Height = 21.0,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 4.0, 4.0, 0.0)
		};
		System.Windows.Controls.Button button = new System.Windows.Controls.Button();
		button.Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRV());
		button.Tag = new CornerRadius(12.0);
		button.Padding = new Thickness(4.0, 4.0, 4.0, 6.0);
		button.Margin = new Thickness(4.0, 0.0, 4.0, 0.0);
		button.CommandParameter = P_0;
		button.Content = new Grid
		{
			Children = 
			{
				(UIElement)new StackPanel
				{
					Children = 
					{
						(UIElement)element,
						(UIElement)textBlock
					}
				},
				(UIElement)element2
			}
		};
		button.Click += delegate
		{
			OnGroundCard(P_0);
		};
		return button;
	}

	private void aY()
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		if (this.a.Children.Count == 0)
		{
			foreach (System.Windows.Controls.Button item in this.m_a)
			{
				this.a.Children.Add(item);
			}
		}
		bool isPremium = global::C.e.IsPremium;
		bool flag = al();
		string text = global::C.o.B(r.Settings.Ground, isPremium);
		foreach (System.Windows.Controls.Button item2 in this.m_a)
		{
			string text2 = (string)item2.CommandParameter;
			bool flag2 = !global::C.o.A(text2, isPremium);
			bool flag3 = text2 == text;
			Grid grid = (Grid)item2.Content;
			StackPanel stackPanel = (StackPanel)grid.Children[0];
			Border border = a(item2);
			border.Background = new ImageBrush(global::C.P.b(text2))
			{
				Stretch = Stretch.UniformToFill,
				AlignmentY = AlignmentY.Top
			};
			border.Opacity = (flag2 ? 0.7 : 1.0);
			((TextBlock)stackPanel.Children[1]).Text = j(text2);
			A((Grid)grid.Children[1], flag2, flag3, flag);
			item2.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			item2.BorderBrush = (flag3 ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs())) : System.Windows.Media.Brushes.Transparent);
			AutomationProperties.SetName(item2, flag2 ? global::a.A.A(global::a.A.Garden_GroundLocked, j(text2)) : (flag3 ? global::a.A.A(global::a.A.Garden_GroundInUse, j(text2)) : j(text2)));
		}
		ax();
	}

	private void OnGroundCard(string ground)
	{
		global::C.R r = this.m_A;
		if (r == null)
		{
			return;
		}
		if (!global::C.o.A(ground, global::C.e.IsPremium))
		{
			this.m_a?.Invoke();
		}
		else if (r.Settings.Ground != ground)
		{
			r.A(delegate(global::C.n P_0)
			{
				P_0.Ground = ground;
			});
		}
	}

	private void g(bool P_0)
	{
		string name = CultureInfo.CurrentUICulture.Name;
		bool flag = this.m_S;
		this.m_S = P_0;
		bool flag2;
		if (P_0 && (!flag || name != this.m_o))
		{
			flag2 = name == this.m_o;
			this.m_o = name;
			this.D.Content = global::a.A.Incense_Tab;
			if (this.m_A == IncenseScreen.List)
			{
				if (this.m_A != null)
				{
					(string, string)? tuple = this.m_a;
					if (!tuple.HasValue && !(DateTimeOffset.UtcNow - this.m_D >= IslandWindow.m_J))
					{
						goto IL_009b;
					}
				}
				Bb();
			}
			goto IL_009b;
		}
		goto IL_00eb;
		IL_00eb:
		if (!P_0 && flag)
		{
			Bf();
		}
		global::C.K k = this.m_A;
		if (k != null)
		{
			k.A(al());
			k.Running = P_0;
		}
		if (P_0)
		{
			if (this.m_e == null)
			{
				this.m_e = new DispatcherTimer(TimeSpan.FromSeconds(10L), DispatcherPriority.Normal, delegate
				{
					OnIncenseClock();
				}, base.Dispatcher);
			}
			this.m_e.Start();
		}
		else
		{
			this.m_e?.Stop();
		}
		return;
		IL_009b:
		if (this.m_A == IncenseScreen.Room)
		{
			if (flag2 && this.m_A != null)
			{
				this.m_B?.ScrollToTop();
				d(30);
				H(false);
				Bg();
			}
			else
			{
				BG();
			}
			BF();
		}
		else
		{
			BA();
		}
		goto IL_00eb;
	}

	private void a(global::C.S? P_0)
	{
		if (this.m_r)
		{
			return;
		}
		if ((object)P_0 == null || !P_0.SignedIn)
		{
			this.m_P = null;
			ay();
			return;
		}
		string myUid = P_0.MyUid;
		if (myUid != null)
		{
			if (this.m_P != null && this.m_P != myUid)
			{
				ay();
			}
			this.m_P = myUid;
		}
	}

	private void ay()
	{
		if (this.m_A != null || this.m_A != IncenseScreen.List || this.m_A.Count != 0)
		{
			this.m_d++;
			Bf();
			this.m_A = null;
			this.m_D = DateTimeOffset.MinValue;
			this.m_a = null;
			this.m_A = null;
			this.m_a = null;
			this.m_A = null;
			this.m_Q = null;
			this.m_A = IncenseScreen.List;
			this.m_A.Clear();
			this.m_A.Clear();
			this.m_A = null;
			this.m_U = null;
			this.m_A = IncensePane.Wishes;
			Ba();
			this.X.Children.Clear();
			if (this.m_S)
			{
				BA();
				Bb();
			}
		}
	}

	private void OnIncenseClock()
	{
		if (this.m_A == IncenseScreen.Room && this.m_A != null)
		{
			H(true);
			Bg();
		}
		else if (this.m_A == IncenseScreen.List)
		{
			BA();
		}
	}

	private void OnIncensePress(object sender, MouseButtonEventArgs e)
	{
		B(true);
	}

	private static TextBlock A(string P_0, double P_1 = 13.0, FontWeight? P_2 = null, string P_3 = "IslandInk", bool P_4 = false)
	{
		TextBlock textBlock = new TextBlock
		{
			Text = P_0,
			FontSize = P_1,
			FontWeight = (P_2 ?? FontWeights.Normal),
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, P_3);
		if (P_4)
		{
			textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
			textBlock.TextWrapping = TextWrapping.NoWrap;
		}
		return textBlock;
	}

	private static System.Windows.Shapes.Path A(string P_0, double P_1, double P_2 = 2.2, string P_3 = "IslandMuted")
	{
		System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
		path.Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDc() + P_0);
		path.Width = P_1;
		path.Height = P_1;
		path.Stretch = Stretch.Uniform;
		path.StrokeThickness = P_2 * P_1 / 24.0;
		path.StrokeStartLineCap = PenLineCap.Round;
		path.StrokeEndLineCap = PenLineCap.Round;
		path.StrokeLineJoin = PenLineJoin.Round;
		path.VerticalAlignment = VerticalAlignment.Center;
		path.SetResourceReference(Shape.StrokeProperty, P_3);
		return path;
	}

	private System.Windows.Controls.Button A(string P_0, Action P_1, string P_2 = "Ib", string? icon = null, bool P_4 = false, bool P_5 = false)
	{
		string text = ((P_2 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		System.Windows.Shapes.Path path = ((icon == null) ? null : A(icon, P_4 ? 13 : 14, 2.3, text));
		if (path != null && !P_5)
		{
			path.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
			stackPanel.Children.Add(path);
		}
		stackPanel.Children.Add(A(P_0, P_4 ? 12.5 : 13.0, FontWeights.SemiBold, text));
		if (path != null && P_5)
		{
			path.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(path);
		}
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(P_2),
			Content = stackPanel
		};
		if (P_4)
		{
			button.Height = 28.0;
			button.Padding = new Thickness(12.0, 0.0, 12.0, 0.0);
		}
		button.Click += delegate
		{
			P_1();
		};
		AutomationProperties.SetName(button, P_0);
		return button;
	}

	private System.Windows.Controls.Button A(string P_0, string P_1, Action P_2, double P_3 = 30.0, double P_4 = 15.0)
	{
		System.Windows.Controls.Button button = new System.Windows.Controls.Button();
		button.Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRW());
		button.Width = P_3;
		button.Height = P_3;
		button.Background = System.Windows.Media.Brushes.Transparent;
		button.Content = A(P_0, P_4, 2.4, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		button.ToolTip = P_1;
		button.Click += delegate
		{
			P_2();
		};
		AutomationProperties.SetName(button, P_1);
		return button;
	}

	private static Border k(string P_0)
	{
		Border border = new Border();
		border.Height = 18.0;
		border.Padding = new Thickness(7.0, 0.0, 7.0, 0.0);
		border.CornerRadius = new CornerRadius(9.0);
		border.VerticalAlignment = VerticalAlignment.Center;
		border.Child = A(P_0, 10.5, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		return border;
	}

	private static Border A(double P_0, UIElement? child = null, string P_2 = "IslandFill")
	{
		Border border = new Border();
		border.CornerRadius = new CornerRadius(P_0);
		border.Child = child;
		border.SetResourceReference(Border.BackgroundProperty, P_2);
		return border;
	}

	private static ScrollViewer A(UIElement P_0, Style P_1)
	{
		return new ScrollViewer
		{
			Style = P_1,
			Content = P_0,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		};
	}

	private string a(string P_0, bool P_1 = true)
	{
		if (P_1 && P_0 == this.m_T)
		{
			return global::a.A.Incense_You;
		}
		if (this.m_A.TryGetValue(P_0, out IncensePerson value))
		{
			string name = value.Name;
			if (name != null && name.Length > 0)
			{
				return name;
			}
		}
		return global::a.A.Friends_Unnamed;
	}

	private AvatarView A(string P_0, double P_1)
	{
		this.m_A.TryGetValue(P_0, out IncensePerson value);
		return new AvatarView
		{
			Avatar = value?.Avatar,
			NameText = (value?.Name ?? global::a.A.Friends_Unnamed),
			Seed = P_0,
			Size = P_1,
			VerticalAlignment = VerticalAlignment.Top
		};
	}

	private static string B(TimeSpan P_0)
	{
		if (P_0.TotalMinutes < 1.0)
		{
			return global::a.A.Incense_JustNow;
		}
		if (!(P_0.TotalMinutes < 60.0))
		{
			if (!(P_0.TotalHours < 24.0))
			{
				return string.Format(CultureInfo.CurrentCulture, global::a.A.Incense_AgoDays, Math.Floor(P_0.TotalDays));
			}
			return string.Format(CultureInfo.CurrentCulture, global::a.A.Incense_AgoHours, Math.Floor(P_0.TotalHours));
		}
		return string.Format(CultureInfo.CurrentCulture, global::a.A.Incense_AgoMinutes, Math.Round(P_0.TotalMinutes));
	}

	private static string A(string P_0, params object[] args)
	{
		return string.Format(CultureInfo.CurrentCulture, P_0, args);
	}

	private static (string Title, string Body) A(Exception P_0)
	{
		if (P_0 is FriendsException ex)
		{
			string error = ex.Error;
			if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ch()))
			{
				if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRX()))
				{
					if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRx()))
					{
						if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRY()))
						{
							if (!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQK()))
							{
								HttpStatusCode? statusCode = ex.StatusCode;
								if (statusCode.HasValue && statusCode.GetValueOrDefault() >= HttpStatusCode.InternalServerError)
								{
									return aZ();
								}
								return (Title: global::a.A.Incense_ErrBad, Body: global::a.A.Incense_ErrBadSub);
							}
							return (Title: global::a.A.Incense_ErrSlow, Body: string.Empty);
						}
						return (Title: global::a.A.Incense_ErrLimit, Body: string.Empty);
					}
					return (Title: global::a.A.Incense_ErrFull, Body: string.Empty);
				}
				return (Title: global::a.A.Incense_Kicked + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB(), Body: global::a.A.Incense_ErrKickSub);
			}
			return (Title: global::a.A.Incense_Gone + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB(), Body: global::a.A.Incense_ErrGoneSub);
		}
		return a(P_0);
	}

	private static (string Title, string Body) a(Exception P_0)
	{
		bool flag;
		if (P_0 is ShareException)
		{
			string message = P_0.Message;
			if (message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRy() || message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRZ())
			{
				flag = true;
				goto IL_002f;
			}
		}
		flag = false;
		goto IL_002f;
		IL_002f:
		if (!flag)
		{
			return aZ();
		}
		return (Title: global::a.A.Incense_ErrOff, Body: global::a.A.Incense_ErrOffSub);
	}

	private static (string Title, string Body) aZ()
	{
		return (Title: global::a.A.Incense_ErrServer, Body: global::a.A.Incense_ErrServerSub);
	}

	private (Border Box, System.Windows.Controls.TextBox Input) A(string P_0, int P_1, double P_2, Action<string> P_3, Action P_4, string? text = null, TextBlock? counter = null)
	{
		System.Windows.Controls.TextBox A = new System.Windows.Controls.TextBox
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRz()),
			MaxLength = P_1,
			Tag = P_0,
			FontSize = 13.0,
			Text = (text ?? string.Empty),
			VerticalAlignment = VerticalAlignment.Center
		};
		AutomationProperties.SetName(A, P_0);
		A.TextChanged += delegate
		{
			P_3(A.Text);
		};
		A.KeyDown += delegate(object obj, System.Windows.Input.KeyEventArgs e)
		{
			if (e.Key == Key.Return)
			{
				P_4();
				e.Handled = true;
			}
		};
		DockPanel dockPanel = new DockPanel();
		if (counter != null)
		{
			DockPanel.SetDock(counter, Dock.Right);
			counter.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			dockPanel.Children.Add(counter);
		}
		dockPanel.Children.Add(A);
		Border A2 = IslandWindow.A(12.0, dockPanel, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		A2.Height = P_2;
		A2.Padding = new Thickness(12.0, 0.0, 12.0, 0.0);
		A2.BorderThickness = new Thickness(1.0);
		A2.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
		A.GotKeyboardFocus += delegate
		{
			A2.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
		};
		A.LostKeyboardFocus += delegate
		{
			A2.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
		};
		A.PreviewMouseLeftButtonDown += delegate
		{
			B(true);
		};
		return (Box: A2, Input: A);
	}

	private static Border a(string P_0, string P_1, bool P_2)
	{
		TextBlock textBlock = new TextBlock
		{
			FontSize = 12.5,
			TextWrapping = TextWrapping.Wrap
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		textBlock.Inlines.Add(new Run(P_0)
		{
			FontWeight = FontWeights.Bold
		});
		textBlock.Inlines.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + P_1);
		System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arA(), 15.0, 2.2, P_2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		path.Margin = new Thickness(0.0, 1.0, 9.0, 0.0);
		path.VerticalAlignment = VerticalAlignment.Top;
		DockPanel dockPanel = new DockPanel();
		DockPanel.SetDock(path, Dock.Left);
		dockPanel.Children.Add(path);
		dockPanel.Children.Add(textBlock);
		Border border = new Border
		{
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(12.0, 9.0, 12.0, 9.0),
			Child = dockPanel
		};
		if (P_2)
		{
			border.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(31, byte.MaxValue, 69, 58));
		}
		else
		{
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		}
		return border;
	}

	private void a(string P_0, string P_1)
	{
		if (!global::c.a.A(P_1))
		{
			return;
		}
		this.m_R = P_0;
		string A = P_0;
		base.Dispatcher.InvokeAsync((Func<Task>)async delegate
		{
			await Task.Delay(1500);
			if (this.m_R == A)
			{
				this.m_R = null;
				az();
			}
		});
		az();
	}

	private void az()
	{
		if (this.m_A == IncenseScreen.Room)
		{
			h(false);
		}
		else
		{
			BA();
		}
	}

	private Border A(string P_0, double P_1, string P_2)
	{
		bool flag = this.m_R == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ara();
		DockPanel dockPanel = new DockPanel();
		System.Windows.Controls.Button element = A(flag ? global::a.A.Incense_Copied : global::a.A.Incense_Copy, delegate
		{
			a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ara(), P_0);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIk(), true);
		DockPanel.SetDock(element, Dock.Right);
		dockPanel.Children.Add(element);
		dockPanel.Children.Add(A(P_0, P_1, FontWeights.ExtraBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
		Border border = A(14.0, dockPanel, P_2);
		border.Padding = new Thickness(14.0, 8.0, 8.0, 8.0);
		return border;
	}

	private Border A(string P_0, string P_1, double P_2 = 12.5)
	{
		string A = IncenseCodes.Link(this.m_A ?? new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amH()), P_0);
		bool flag = this.m_R == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abz();
		DockPanel dockPanel = new DockPanel();
		System.Windows.Controls.Button element = this.A(flag ? global::a.A.Incense_Copied : global::a.A.Incense_CopyLink, delegate
		{
			a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abz(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atI() + A);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIk(), true);
		DockPanel.SetDock(element, Dock.Right);
		dockPanel.Children.Add(element);
		System.Windows.Shapes.Path path = IslandWindow.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFL(), 14.0, 2.2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		path.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
		DockPanel.SetDock(path, Dock.Left);
		dockPanel.Children.Add(path);
		dockPanel.Children.Add(IslandWindow.A(A, P_2, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true));
		Border border = IslandWindow.A(14.0, dockPanel, P_1);
		border.Padding = new Thickness(14.0, 8.0, 8.0, 8.0);
		return border;
	}

	private void BA()
	{
		Ba();
		this.X.Children.Clear();
		switch (this.m_A)
		{
		case IncenseScreen.List:
		{
			List<IncenseRoomRow> list = this.m_A;
			if ((list != null && list.Count <= 0) || 1 == 0)
			{
				(string, string)? tuple = this.m_A;
				if (!tuple.HasValue)
				{
					(string, string)? tuple2 = this.m_a;
					if (!tuple2.HasValue)
					{
						this.X.Children.Add(A(BB(), false));
						break;
					}
				}
			}
			this.X.Children.Add(BC());
			break;
		}
		case IncenseScreen.Create:
			this.X.Children.Add(A(Bc(), false));
			break;
		case IncenseScreen.Created:
			this.X.Children.Add(A(Bd(), true));
			break;
		case IncenseScreen.Join:
			this.X.Children.Add(A(BE(), false));
			break;
		case IncenseScreen.Room:
			BG();
			break;
		}
	}

	private void Ba()
	{
		global::C.K k = this.m_A;
		if (k != null)
		{
			k.Running = false;
		}
		this.m_A = null;
		this.m_a = null;
		this.m_A = null;
		this.m_A = null;
		this.m_a = null;
		this.m_A = (this.m_a = (this.m_B = (this.m_b = null)));
		this.m_B = null;
		this.m_A = null;
		this.m_A = null;
		this.m_A = null;
		this.m_A = null;
		this.m_a = null;
		this.m_A.Clear();
	}

	private UIElement A(UIElement P_0, bool P_1)
	{
		global::C.K k = new global::C.K(236.0, 258.0);
		k.A(al());
		k.a(P_1);
		k.Running = P_1 && this.m_S;
		this.m_A = (P_1 ? k : null);
		Grid obj = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(236.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(16.0)
				},
				new ColumnDefinition()
			},
			Children = { (UIElement)k }
		};
		ContentControl element = new ContentControl
		{
			Content = P_0,
			VerticalAlignment = VerticalAlignment.Center,
			Focusable = false
		};
		Grid.SetColumn(element, 2);
		obj.Children.Add(element);
		return obj;
	}

	private UIElement BB()
	{
		StackPanel obj = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		TextBlock element = A(global::a.A.Incense_EmptyTitle, 19.0, FontWeights.ExtraBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		TextBlock textBlock = A(global::a.A.Incense_EmptyBody, 13.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		textBlock.LineHeight = 19.5;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		stackPanel.Children.Add(A(global::a.A.Incense_Create, delegate
		{
			A(IncenseScreen.Create);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arb()));
		System.Windows.Controls.Button button = A(global::a.A.Incense_Join, delegate
		{
			A(IncenseScreen.Join);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFL());
		button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		stackPanel.Children.Add(button);
		TextBlock textBlock2 = A(global::a.A.Incense_EmptyFoot, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock2.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		obj.Children.Add(element);
		obj.Children.Add(textBlock);
		obj.Children.Add(stackPanel);
		obj.Children.Add(textBlock2);
		return obj;
	}

	private void A(IncenseScreen P_0)
	{
		Bf();
		this.m_A = P_0;
		this.m_Q = null;
		this.m_a = null;
		this.m_s = false;
		this.m_A = IncensePane.Wishes;
		this.m_U = false;
		this.m_a = null;
		this.m_t = null;
		if (P_0 == IncenseScreen.Create)
		{
			this.m_p = string.Empty;
		}
		if (P_0 == IncenseScreen.Join)
		{
			this.m_q = string.Empty;
		}
		BA();
		if (P_0 == IncenseScreen.List)
		{
			Bb();
		}
	}

	private async Task Bb()
	{
		if (this.m_r || this.m_A == null)
		{
			return;
		}
		int num = this.m_d;
		try
		{
			IncenseRoomList incenseRoomList = await this.m_A.ListIncenseRoomsAsync(CancellationToken.None);
			if (num != this.m_d)
			{
				return;
			}
			this.m_D = DateTimeOffset.UtcNow;
			this.m_A = incenseRoomList.Rooms.ToList();
			this.m_I = incenseRoomList.Now - DateTimeOffset.UtcNow;
			this.m_i = incenseRoomList.Burn;
			this.m_a = null;
		}
		catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
		{
			if (num != this.m_d)
			{
				return;
			}
			this.m_a = a(ex);
			if (this.m_A == null)
			{
				this.m_A = new List<IncenseRoomRow>();
			}
		}
		if (this.m_A == IncenseScreen.List)
		{
			BA();
		}
	}

	private UIElement BC()
	{
		List<IncenseRoomRow>? obj = this.m_A ?? new List<IncenseRoomRow>();
		DockPanel dockPanel = new DockPanel();
		DockPanel dockPanel2 = new DockPanel
		{
			Height = 30.0,
			Margin = new Thickness(4.0, 0.0, 0.0, 8.0)
		};
		System.Windows.Controls.Button button = A(global::a.A.Incense_Create, delegate
		{
			A(IncenseScreen.Create);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arb(), true);
		button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		DockPanel.SetDock(button, Dock.Right);
		System.Windows.Controls.Button element = A(global::a.A.Incense_Join, delegate
		{
			A(IncenseScreen.Join);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFL(), true);
		DockPanel.SetDock(element, Dock.Right);
		dockPanel2.Children.Add(button);
		dockPanel2.Children.Add(element);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		stackPanel.Children.Add(A(global::a.A.Incense_Rooms, 14.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
		TextBlock textBlock = A(obj.Count.ToString(CultureInfo.CurrentCulture), 14.0, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		dockPanel2.Children.Add(stackPanel);
		DockPanel.SetDock(dockPanel2, Dock.Top);
		dockPanel.Children.Add(dockPanel2);
		(string, string)? tuple = this.m_A ?? this.m_a;
		if (tuple.HasValue)
		{
			(string, string) valueOrDefault = tuple.GetValueOrDefault();
			string item = valueOrDefault.Item1;
			string item2 = valueOrDefault.Item2;
			DockPanel dockPanel3 = new DockPanel();
			System.Windows.Controls.Button element2 = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arC(), global::a.A.Incense_Close, delegate
			{
				this.m_A = null;
				this.m_a = null;
				BA();
			}, 30.0, 13.0);
			DockPanel.SetDock(element2, Dock.Right);
			dockPanel3.Children.Add(element2);
			System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arA(), 15.0, 2.2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			path.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
			DockPanel.SetDock(path, Dock.Left);
			dockPanel3.Children.Add(path);
			TextBlock textBlock2 = new TextBlock
			{
				FontSize = 12.5,
				VerticalAlignment = VerticalAlignment.Center,
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			textBlock2.Inlines.Add(new Run(item)
			{
				FontWeight = FontWeights.Bold
			});
			Run run = new Run(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + item2);
			run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			textBlock2.Inlines.Add(run);
			dockPanel3.Children.Add(textBlock2);
			Border border = A(12.0, dockPanel3, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			border.MinHeight = 38.0;
			border.Padding = new Thickness(12.0, 0.0, 4.0, 0.0);
			border.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
			DockPanel.SetDock(border, Dock.Top);
			dockPanel.Children.Add(border);
		}
		StackPanel stackPanel2 = new StackPanel();
		foreach (IncenseRoomRow item3 in obj)
		{
			stackPanel2.Children.Add(A(item3));
		}
		dockPanel.Children.Add(A(stackPanel2, IncScrollStyle));
		return dockPanel;
	}

	private System.Windows.Controls.Button A(IncenseRoomRow P_0)
	{
		string text = ((P_0.People == 1) ? global::a.A.Incense_People1 : A(global::a.A.Incense_PeopleN, new object[1] { P_0.People })) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + ((P_0.Burning > 0) ? A(global::a.A.Incense_BurningN, new object[1] { P_0.Burning }) : global::a.A.Incense_NothingBurning);
		Grid grid = new Grid
		{
			Width = 38.0,
			Height = 38.0
		};
		Border element = A(12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		grid.Children.Add(element);
		System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arc(), 22.0, 1.9, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		path.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
		if (P_0.Burning > 0)
		{
			path.Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(195, 140, 54));
			FrameworkElement frameworkElement = global::C.K.A(new Thickness(0.0, 9.0, 0.0, 0.0));
			frameworkElement.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
			frameworkElement.VerticalAlignment = VerticalAlignment.Top;
			grid.Children.Add(frameworkElement);
		}
		grid.Children.Add(path);
		Grid grid2 = new Grid();
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition());
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.Children.Add(grid);
		DateTimeOffset? mineLitAt = P_0.MineLitAt;
		int num;
		if (mineLitAt.HasValue)
		{
			DateTimeOffset valueOrDefault = mineLitAt.GetValueOrDefault();
			num = (IncenseScene.IsBurning(new IncenseStick(0L, string.Empty, valueOrDefault, null), IncNow, this.m_i) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		TextBlock textBlock = A(P_0.Name, 13.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true);
		textBlock.MaxWidth = (flag ? 370 : 520) - (P_0.Admin ? 76 : 0);
		stackPanel.Children.Add(textBlock);
		if (P_0.Admin)
		{
			Border border = k(global::a.A.Incense_Admin);
			border.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(border);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Margin = new Thickness(12.0, 0.0, 12.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel2.Children.Add(stackPanel);
		TextBlock textBlock2 = A(text, 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), true);
		textBlock2.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		stackPanel2.Children.Add(textBlock2);
		Grid.SetColumn(stackPanel2, 1);
		grid2.Children.Add(stackPanel2);
		mineLitAt = P_0.MineLitAt;
		if (mineLitAt.HasValue)
		{
			DateTimeOffset valueOrDefault2 = mineLitAt.GetValueOrDefault();
			if (IncenseScene.IsBurning(new IncenseStick(0L, string.Empty, valueOrDefault2, null), IncNow, this.m_i))
			{
				StackPanel stackPanel3 = new StackPanel
				{
					Orientation = System.Windows.Controls.Orientation.Horizontal
				};
				stackPanel3.Children.Add(global::C.K.A(new Thickness(0.0, 0.0, 6.0, 0.0)));
				stackPanel3.Children.Add(A(A(global::a.A.Incense_Yours, new object[1] { IncenseScene.MinutesLeft(valueOrDefault2, IncNow, this.m_i) }), 11.5, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
				Border border2 = A(11.0, stackPanel3, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
				border2.Height = 22.0;
				border2.Padding = new Thickness(9.0, 0.0, 9.0, 0.0);
				border2.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
				border2.VerticalAlignment = VerticalAlignment.Center;
				Grid.SetColumn(border2, 2);
				grid2.Children.Add(border2);
			}
		}
		System.Windows.Shapes.Path element2 = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arD(), 14.0, 2.2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		Grid.SetColumn(element2, 3);
		grid2.Children.Add(element2);
		System.Windows.Controls.Button obj = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ard()),
			Content = grid2,
			Height = 50.0,
			Padding = new Thickness(6.0, 0.0, 10.0, 0.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
		};
		AutomationProperties.SetName(obj, P_0.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text + (P_0.Admin ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Incense_Admin) : string.Empty));
		obj.Click += delegate
		{
			B(P_0.Code, P_0.Name);
		};
		return obj;
	}

	private UIElement Bc()
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(L(global::a.A.Incense_CreateTitle));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendFormatted(this.m_p.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arE());
		TextBlock A = IslandWindow.A(defaultInterpolatedStringHandler.ToStringAndClear(), 11.0, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		System.Windows.Controls.Button A2 = null;
		var (border, A3) = this.A(global::a.A.Incense_NamePlaceholder, 40, 38.0, delegate(string P_0)
		{
			this.m_p = P_0;
			TextBlock textBlock3 = A;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(P_0.Length);
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arE());
			textBlock3.Text = defaultInterpolatedStringHandler2.ToStringAndClear();
			if (A2 != null)
			{
				A2.IsEnabled = P_0.Trim().Length > 0 && !this.m_s;
			}
		}, delegate
		{
			BD();
		}, this.m_p, A);
		A3.IsEnabled = !this.m_s;
		border.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		stackPanel.Children.Add(border);
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		TextBlock textBlock = IslandWindow.A(global::a.A.Incense_Ideas, 11.5, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
		wrapPanel.Children.Add(textBlock);
		string[] array = new string[3]
		{
			global::a.A.Incense_Idea1,
			global::a.A.Incense_Idea2,
			global::a.A.Incense_Idea3
		};
		foreach (string A4 in array)
		{
			System.Windows.Controls.Button button = this.A(A4, delegate
			{
				A3.Text = A4;
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), null, true);
			button.Height = 24.0;
			button.Padding = new Thickness(9.0, 0.0, 9.0, 0.0);
			button.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			wrapPanel.Children.Add(button);
		}
		stackPanel.Children.Add(wrapPanel);
		TextBlock textBlock2 = IslandWindow.A(global::a.A.Incense_CreateNote, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock2.TextWrapping = TextWrapping.Wrap;
		textBlock2.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock2);
		string text = this.m_Q;
		if (text != null)
		{
			Border border2 = a(text, string.Empty, true);
			border2.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			stackPanel.Children.Add(border2);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		stackPanel2.Children.Add(this.A(global::a.A.Incense_Cancel, delegate
		{
			this.A(IncenseScreen.List);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB()));
		A2 = this.A(this.m_s ? global::a.A.Incense_Creating : global::a.A.Incense_CreateButton, delegate
		{
			BD();
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv());
		A2.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		A2.IsEnabled = this.m_p.Trim().Length > 0 && !this.m_s;
		stackPanel2.Children.Add(A2);
		stackPanel.Children.Add(stackPanel2);
		return stackPanel;
	}

	private Grid L(string P_0)
	{
		Grid obj = new Grid
		{
			MinHeight = 30.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition()
			}
		};
		System.Windows.Controls.Button button = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.are(), global::a.A.Incense_Back, delegate
		{
			A(IncenseScreen.List);
		});
		button.Margin = new Thickness(-6.0, 0.0, 6.0, 0.0);
		obj.Children.Add(button);
		TextBlock element = A(P_0, 14.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true);
		Grid.SetColumn(element, 1);
		obj.Children.Add(element);
		return obj;
	}

	private async Task BD()
	{
		string text = this.m_p.Trim();
		if (text.Length != 0 && !this.m_s && this.m_A != null && !this.m_r)
		{
			this.m_s = true;
			this.m_Q = null;
			BA();
			try
			{
				(string, string) tuple = await this.m_A.CreateIncenseRoomAsync(text, CancellationToken.None);
				this.m_A = (tuple.Item1, tuple.Item2, true);
				this.m_A = IncenseScreen.Created;
			}
			catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
			{
				this.m_Q = A(ex).Title;
			}
			this.m_s = false;
			BA();
		}
	}

	private UIElement Bd()
	{
		(string, string, bool) tuple = this.m_A ?? (string.Empty, string.Empty, true);
		string A = tuple.Item1;
		string a = tuple.Item2;
		StackPanel stackPanel = new StackPanel();
		Border border = new Border
		{
			Width = 22.0,
			Height = 22.0,
			CornerRadius = new CornerRadius(11.0),
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
			Child = IslandWindow.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDH(), 14.0, 3.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT())
		};
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA());
		((System.Windows.Shapes.Path)border.Child).Stroke = System.Windows.Media.Brushes.White;
		DockPanel dockPanel = new DockPanel
		{
			MinHeight = 30.0
		};
		DockPanel.SetDock(border, Dock.Left);
		dockPanel.Children.Add(border);
		dockPanel.Children.Add(IslandWindow.A(IslandWindow.A(global::a.A.Incense_Ready, new object[1] { a }), 14.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true));
		stackPanel.Children.Add(dockPanel);
		TextBlock textBlock = IslandWindow.A(global::a.A.Incense_ReadySub, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.Margin = new Thickness(0.0, 6.0, 0.0, 10.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(this.A(A, 24.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()));
		Border border2 = this.A(A, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu(), 12.5);
		border2.Margin = new Thickness(0.0, 10.0, 0.0, 10.0);
		stackPanel.Children.Add(border2);
		System.Windows.Controls.Button button = this.A(global::a.A.Incense_OpenRoom, delegate
		{
			B(A, a);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arD(), false, true);
		button.HorizontalAlignment = System.Windows.HorizontalAlignment.Right;
		stackPanel.Children.Add(button);
		return stackPanel;
	}

	private UIElement BE()
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(L(global::a.A.Incense_Join));
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		System.Windows.Controls.Button A = null;
		TextBlock A2 = null;
		Border A3 = null;
		(Border Box, System.Windows.Controls.TextBox Input) tuple = this.A(global::a.A.Incense_JoinPlaceholder, 200, 38.0, delegate(string P_0)
		{
			this.m_q = P_0;
			this.m_a = null;
			if (A3 != null)
			{
				A3.Visibility = Visibility.Collapsed;
			}
			if (A != null)
			{
				A.IsEnabled = P_0.Trim().Length > 0 && !this.m_s;
			}
			if (A2 != null)
			{
				this.A(A2);
			}
		}, delegate
		{
			Be();
		}, this.m_q);
		var (element, _) = tuple;
		tuple.Input.IsEnabled = !this.m_s;
		A = this.A(this.m_s ? global::a.A.Incense_Joining : global::a.A.Incense_JoinButton, delegate
		{
			Be();
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv());
		A.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		A.IsEnabled = this.m_q.Trim().Length > 0 && !this.m_s;
		DockPanel.SetDock(A, Dock.Right);
		dockPanel.Children.Add(A);
		dockPanel.Children.Add(element);
		stackPanel.Children.Add(dockPanel);
		A2 = IslandWindow.A(string.Empty, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		A2.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		this.A(A2);
		stackPanel.Children.Add(A2);
		(string, string, bool)? tuple3 = this.m_a;
		if (tuple3.HasValue)
		{
			(string, string, bool) valueOrDefault = tuple3.GetValueOrDefault();
			A3 = a(valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3);
			A3.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			stackPanel.Children.Add(A3);
		}
		TextBlock textBlock = IslandWindow.A(global::a.A.Incense_JoinNote, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		return stackPanel;
	}

	private void A(TextBlock P_0)
	{
		int num;
		if (IncenseCodes.IsLink(this.m_q) && IncenseCodes.Parse(this.m_q) != null)
		{
			(string, string, bool)? tuple = this.m_a;
			num = ((!tuple.HasValue) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		P_0.Text = (flag ? A(global::a.A.Incense_LinkOk, new object[1] { IncenseCodes.Format(IncenseCodes.Parse(this.m_q)) }) : string.Empty);
		P_0.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async Task Be()
	{
		if (this.m_s || this.m_A == null || this.m_r || this.m_q.Trim().Length == 0)
		{
			return;
		}
		string text = IncenseCodes.Parse(this.m_q);
		if (text == null)
		{
			this.m_a = (global::a.A.Incense_ErrBad, global::a.A.Incense_ErrBadSub, false);
			BA();
			return;
		}
		this.m_s = true;
		this.m_a = null;
		BA();
		try
		{
			(string, string) tuple = await this.m_A.JoinIncenseRoomAsync(text, CancellationToken.None);
			this.m_s = false;
			B(tuple.Item1, tuple.Item2);
			return;
		}
		catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
		{
			(string Title, string Body) tuple2 = A(ex);
			string item = tuple2.Title;
			string item2 = tuple2.Body;
			string item3 = item;
			string item4 = item2;
			bool item5;
			if (ex is FriendsException ex2)
			{
				string error = ex2.Error;
				if (error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ch() || error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRX())
				{
					item5 = true;
					goto IL_01a1;
				}
			}
			item5 = false;
			goto IL_01a1;
			IL_01a1:
			this.m_a = (item3, item4, item5);
		}
		this.m_s = false;
		BA();
	}

	private void B(string P_0, string P_1)
	{
		Bf();
		this.m_r = P_0.Replace(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bG(), string.Empty, StringComparison.Ordinal);
		this.m_S = P_1;
		this.m_s = string.Empty;
		this.m_T = string.Empty;
		this.m_A.Clear();
		this.m_A.Clear();
		this.m_T = true;
		this.m_t = false;
		this.m_A = IncensePane.Wishes;
		this.m_U = false;
		this.m_a = null;
		this.m_t = null;
		this.m_U = null;
		this.m_A = null;
		this.m_E = 0;
		this.m_c = null;
		this.m_A = null;
		this.m_A = IncenseScreen.Room;
		BG();
		BF();
	}

	private void BF()
	{
		if (!this.m_r && this.m_A != null && (object)this.m_A != null && this.m_A == null)
		{
			IncenseRoomSocket A = new IncenseRoomSocket(this.m_A, this.m_A, this.m_r, TimeProvider.System);
			Bk CS_0024_003C_003E8__locals1;
			A.Received += delegate(RoomMessage P_0)
			{
				BL bL = new BL();
				bL.A = CS_0024_003C_003E8__locals1;
				bL.A = P_0;
				base.Dispatcher.BeginInvoke(new Action(bL.A));
			};
			A.ConnectionChanged += delegate(bool P_0)
			{
				Bl bl = new Bl();
				bl.A = CS_0024_003C_003E8__locals1;
				bl.A = P_0;
				base.Dispatcher.BeginInvoke(new Action(bl.A));
			};
			this.m_A = A;
			A.Start();
		}
	}

	private void Bf()
	{
		IncenseRoomSocket incenseRoomSocket = this.m_A;
		if (incenseRoomSocket != null)
		{
			this.m_A = null;
			incenseRoomSocket.DisposeAsync().AsTask();
		}
	}

	private void OnRoomMessage(RoomMessage message)
	{
		if (!(message is RoomHello roomHello))
		{
			if (!(message is RoomLit roomLit))
			{
				RoomRemoved A = message as RoomRemoved;
				if ((object)A == null)
				{
					if (!(message is RoomKicked))
					{
						if (message is RoomGone)
						{
							l(global::a.A.Incense_Gone);
						}
					}
					else
					{
						l(global::a.A.Incense_Kicked);
					}
					return;
				}
				this.m_A.RemoveAll((IncenseStick P_0) => P_0.Uid == A.Uid);
				this.m_A.Remove(A.Uid);
				if (this.m_t == A.Uid)
				{
					this.m_t = null;
				}
				BG();
			}
			else
			{
				this.A(roomLit.Stick, roomLit.Person);
			}
			return;
		}
		bool flag = this.m_A != null && !this.m_T && roomHello.Me == this.m_T && roomHello.People.All(delegate(IncensePerson P_0)
		{
			if (this.m_A.TryGetValue(P_0.Uid, out IncensePerson value))
			{
				string? name = P_0.Name;
				string avatar = P_0.Avatar;
				string name2 = value.Name;
				string avatar2 = value.Avatar;
				if (name == name2)
				{
					return avatar == avatar2;
				}
				return false;
			}
			return true;
		});
		this.m_I = roomHello.Now - DateTimeOffset.UtcNow;
		this.m_i = roomHello.Burn;
		this.m_S = roomHello.Name;
		this.m_s = roomHello.Admin;
		this.m_T = roomHello.Me;
		this.m_A.Clear();
		this.m_A.AddRange(roomHello.Sticks);
		this.m_A.Clear();
		foreach (IncensePerson person in roomHello.People)
		{
			this.m_A[person.Uid] = person;
		}
		this.m_T = false;
		this.m_t = false;
		if (flag)
		{
			BH();
			d(Math.Max(30, this.m_A.Count));
			H(false);
			Bg();
		}
		else
		{
			BG();
		}
	}

	private void A(IncenseStick P_0, IncensePerson P_1)
	{
		this.m_A[P_1.Uid] = P_1;
		if (this.m_A.All((IncenseStick incenseStick) => incenseStick.Id != P_0.Id))
		{
			this.m_A.Insert(0, P_0);
			a(P_0);
		}
		BH();
		H(true);
		Bg();
	}

	private void l(string P_0)
	{
		Bf();
		this.m_A = (P_0, this.m_S);
		this.m_A?.RemoveAll((IncenseRoomRow incenseRoomRow) => incenseRoomRow.Code == IncenseCodes.Format(this.m_r));
		this.m_A = IncenseScreen.List;
		this.m_A = IncensePane.Wishes;
		BA();
		Bb();
	}

	private void BG()
	{
		this.m_U = this.m_A?.Text ?? this.m_U;
		Ba();
		this.X.Children.Clear();
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(30.0)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(10.0)
		});
		grid.RowDefinitions.Add(new RowDefinition());
		this.m_A = new Grid();
		grid.Children.Add(this.m_A);
		Grid grid2 = new Grid();
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(320.0)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(12.0)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition());
		Grid.SetRow(grid2, 2);
		grid.Children.Add(grid2);
		global::C.K k = new global::C.K(320.0, 218.0);
		k.A(global::a.A.Incense_CenserEmpty, global::a.A.Incense_CenserEmptySub);
		k.A(al());
		k.StickPicked += M;
		AutomationProperties.SetName(k, this.m_S);
		this.m_A = k;
		grid2.Children.Add(A(k));
		this.m_a = new Grid();
		Grid.SetColumn(this.m_a, 2);
		grid2.Children.Add(this.m_a);
		this.m_B = new Grid
		{
			Margin = new Thickness(-4.0)
		};
		Grid.SetRowSpan(this.m_B, 3);
		grid.Children.Add(this.m_B);
		this.X.Children.Add(grid);
		BH();
		h(false);
		H(false);
		BL();
		BM();
		k.Running = this.m_S;
	}

	private void H(bool P_0)
	{
		global::C.K k = this.m_A;
		if (k == null)
		{
			return;
		}
		IncenseScene.Arrangement arrangement = IncenseScene.Arrange(this.m_A, this.m_T, IncNow, this.m_i);
		k.A(this.m_t, this.m_T, this.m_T ? global::a.A.Incense_Loading : (this.m_t ? global::a.A.Incense_Offline : null));
		k.A(arrangement, A, global::a.A.Incense_You, (arrangement.More > 0) ? A(global::a.A.Incense_MoreBurning, new object[1] { arrangement.More }) : null, !this.m_T && this.m_A.Count == 0, P_0);
		A(arrangement);
		foreach (IncenseStick item in this.m_A)
		{
			if (this.m_A.TryGetValue(item.Id, out (FrameworkElement, TextBlock) value))
			{
				value.Item2.Text = B(IncNow - item.LitAt);
			}
		}
	}

	private void Bg()
	{
		if (this.m_A == IncensePane.People && this.m_t == null)
		{
			Grid? grid = this.m_a;
			if (grid == null || !grid.IsKeyboardFocusWithin)
			{
				h(false);
			}
		}
	}

	private global::C.j A(IncenseScene.PlacedStick P_0)
	{
		string text = a(P_0.Stick.Uid, true);
		this.m_A.TryGetValue(P_0.Stick.Uid, out IncensePerson value);
		return new global::C.j(value?.Name ?? text, value?.Avatar, P_0.Stick.Uid, text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + A(global::a.A.Incense_MinLeft, new object[1] { P_0.MinutesLeft }), A(global::a.A.Incense_StickAria, new object[2] { text, P_0.MinutesLeft }));
	}

	private void BH()
	{
		Grid grid = this.m_A;
		if (grid == null)
		{
			return;
		}
		grid.Children.Clear();
		DockPanel dockPanel = new DockPanel();
		System.Windows.Controls.Button button = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.are(), global::a.A.Incense_Back, delegate
		{
			A(IncenseScreen.List);
		});
		button.Margin = new Thickness(-6.0, 0.0, 6.0, 0.0);
		DockPanel.SetDock(button, Dock.Left);
		dockPanel.Children.Add(button);
		System.Windows.Controls.Button element = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arF(), global::a.A.Incense_More, delegate
		{
			this.m_U = !this.m_U;
			BL();
		}, 30.0, 16.0);
		DockPanel.SetDock(element, Dock.Right);
		dockPanel.Children.Add(element);
		System.Windows.Controls.Button button2 = A(global::a.A.Incense_CodeButton, delegate
		{
			A((this.m_A != IncensePane.Code) ? IncensePane.Code : IncensePane.Wishes);
		}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFL(), true);
		if (this.m_A == IncensePane.Code)
		{
			button2.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}
		button2.Margin = new Thickness(6.0, 0.0, 6.0, 0.0);
		DockPanel.SetDock(button2, Dock.Right);
		dockPanel.Children.Add(button2);
		if (this.m_T)
		{
			Border border = A(6.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			border.Width = 150.0;
			border.Height = 12.0;
			DockPanel.SetDock(border, Dock.Right);
			dockPanel.Children.Add(border);
		}
		else if (this.m_A.Count == 0)
		{
			TextBlock element2 = A(global::a.A.Incense_LitZero, 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			DockPanel.SetDock(element2, Dock.Right);
			dockPanel.Children.Add(element2);
		}
		else
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			int num = 0;
			foreach (string item in from P_0 in this.m_A.Values.OrderByDescending((IncensePerson P_0) => P_0.LastAt).Take(3)
				select P_0.Uid)
			{
				AvatarView avatarView = A(item, 20.0);
				avatarView.VerticalAlignment = VerticalAlignment.Center;
				avatarView.Margin = new Thickness((num++ != 0) ? (-6) : 0, 0.0, 0.0, 0.0);
				stackPanel.Children.Add(avatarView);
			}
			TextBlock textBlock = A((this.m_A.Count == 1) ? global::a.A.Incense_Lit1 : A(global::a.A.Incense_LitN, new object[1] { this.m_A.Count }), 12.5, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			textBlock.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock);
			System.Windows.Controls.Button button3 = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ard()),
				Content = stackPanel,
				Height = 28.0,
				Padding = new Thickness(4.0, 0.0, 10.0, 0.0)
			};
			if (this.m_A == IncensePane.People)
			{
				button3.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			}
			button3.Click += delegate
			{
				A((this.m_A != IncensePane.People) ? IncensePane.People : IncensePane.Wishes);
			};
			AutomationProperties.SetName(button3, textBlock.Text);
			DockPanel.SetDock(button3, Dock.Right);
			dockPanel.Children.Add(button3);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		TextBlock textBlock2 = A(this.m_S, 14.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true);
		textBlock2.MaxWidth = ((this.m_s == this.m_T && this.m_T.Length > 0) ? 240 : 310);
		stackPanel2.Children.Add(textBlock2);
		if (this.m_s == this.m_T && this.m_T.Length > 0)
		{
			Border border2 = k(global::a.A.Incense_Admin);
			border2.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			stackPanel2.Children.Add(border2);
		}
		dockPanel.Children.Add(stackPanel2);
		grid.Children.Add(dockPanel);
	}

	private void A(IncensePane P_0)
	{
		this.m_b = null;
		this.m_A = P_0;
		this.m_U = false;
		this.m_t = null;
		BH();
		h(P_0 != IncensePane.Wishes);
		BL();
		H(false);
	}

	private void h(bool P_0)
	{
		Grid grid = this.m_a;
		if (grid == null)
		{
			return;
		}
		string text = this.m_A?.Text ?? this.m_U;
		grid.Children.Clear();
		this.m_A.Clear();
		this.m_B = null;
		this.m_A = null;
		this.m_A = null;
		this.m_A = null;
		this.m_A = null;
		this.m_b = null;
		this.m_a = null;
		this.m_U = text;
		UIElement uIElement = this.m_A switch
		{
			IncensePane.People => BK(), 
			IncensePane.Code => Bk(), 
			_ => Bh(), 
		};
		grid.Children.Add(uIElement);
		if (P_0 && this.m_A != IncensePane.Wishes && uIElement is FrameworkElement frameworkElement)
		{
			if (Motion.Enabled)
			{
				TranslateTransform translateTransform = (TranslateTransform)(frameworkElement.RenderTransform = new TranslateTransform(12.0, 0.0));
				translateTransform.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(12.0, 0.0, TimeSpan.FromMilliseconds(260L))
				{
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseOut
					}
				});
			}
			frameworkElement.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(Motion.Enabled ? 260 : 150)));
		}
	}

	private Grid Bh()
	{
		Grid obj = new Grid
		{
			RowDefinitions = 
			{
				new RowDefinition(),
				new RowDefinition
				{
					Height = new GridLength(8.0)
				},
				new RowDefinition
				{
					Height = new GridLength(34.0)
				}
			}
		};
		Grid grid = new Grid
		{
			Children = { (UIElement)A(18.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()) }
		};
		this.m_A = new StackPanel
		{
			Margin = new Thickness(6.0)
		};
		ScrollViewer scrollViewer = A(this.m_A, IncScrollStyle);
		scrollViewer.ScrollChanged += delegate(object P_0, ScrollChangedEventArgs P_1)
		{
			if (P_1.VerticalOffset <= 4.0 && this.m_E > 0)
			{
				this.m_E = 0;
				BI();
			}
			if (P_1.ViewportHeight > 0.0 && P_1.VerticalOffset + 2.0 * P_1.ViewportHeight > P_1.ExtentHeight && this.m_A.Count < this.m_A.Count)
			{
				d(this.m_A.Count + 30);
			}
		};
		this.m_B = scrollViewer;
		grid.Children.Add(scrollViewer);
		this.m_a = A(this.m_T ? string.Empty : global::a.A.Incense_WishEmpty, 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		this.m_a.TextWrapping = TextWrapping.Wrap;
		this.m_a.TextAlignment = TextAlignment.Center;
		this.m_a.Margin = new Thickness(20.0, 0.0, 20.0, 0.0);
		this.m_a.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
		grid.Children.Add(this.m_a);
		d(30);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arf(), 12.0, 2.6, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT());
		path.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
		stackPanel.Children.Add(path);
		stackPanel.Children.Add(A(string.Empty, 11.5, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT()));
		this.m_A = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv()),
			Height = 26.0,
			Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
			Content = stackPanel,
			VerticalAlignment = VerticalAlignment.Top,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
			Visibility = Visibility.Collapsed
		};
		this.m_A.Click += delegate
		{
			this.m_B?.ScrollToTop();
			this.m_E = 0;
			BI();
		};
		grid.Children.Add(this.m_A);
		obj.Children.Add(grid);
		this.m_b = new Grid();
		Grid.SetRow(this.m_b, 2);
		obj.Children.Add(this.m_b);
		return obj;
	}

	private void BI()
	{
		System.Windows.Controls.Button button = this.m_A;
		if (button != null)
		{
			button.Visibility = ((this.m_E <= 0) ? Visibility.Collapsed : Visibility.Visible);
			((TextBlock)((StackPanel)button.Content).Children[1]).Text = A(global::a.A.Incense_NewN, new object[1] { this.m_E });
		}
	}

	private void d(int P_0)
	{
		StackPanel stackPanel = this.m_A;
		if (stackPanel == null)
		{
			return;
		}
		List<IncenseStick> list = this.m_A.Take(P_0).ToList();
		foreach (long item in this.m_A.Keys.Except(list.Select((IncenseStick incenseStick) => incenseStick.Id)).ToList())
		{
			stackPanel.Children.Remove(this.m_A[item].Row);
			this.m_A.Remove(item);
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (!this.m_A.ContainsKey(list[num].Id))
			{
				stackPanel.Children.Insert(num, A(list[num]));
			}
		}
		this.m_a.Visibility = p(this.m_A.Count == 0);
	}

	private FrameworkElement A(IncenseStick P_0)
	{
		bool flag = string.IsNullOrEmpty(P_0.Wish);
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		AvatarView avatarView = this.A(P_0.Uid, (double)(flag ? 18 : 22));
		avatarView.Margin = new Thickness(0.0, 1.0, 8.0, 0.0);
		grid.Children.Add(avatarView);
		DockPanel dockPanel = new DockPanel();
		TextBlock textBlock = IslandWindow.A(B(IncNow - P_0.LitAt), 11.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		DockPanel.SetDock(textBlock, Dock.Right);
		dockPanel.Children.Add(textBlock);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		TextBlock textBlock2 = IslandWindow.A(a(P_0.Uid, true), 12.0, FontWeights.Bold, (P_0.Uid == this.m_T) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiW() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true);
		textBlock2.MaxWidth = (flag ? 150 : 200);
		stackPanel.Children.Add(textBlock2);
		if (flag)
		{
			TextBlock textBlock3 = IslandWindow.A(global::a.A.Incense_LitText, 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			textBlock3.Margin = new Thickness(5.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock3);
		}
		dockPanel.Children.Add(stackPanel);
		StackPanel stackPanel2 = new StackPanel();
		stackPanel2.Children.Add(dockPanel);
		if (!flag)
		{
			TextBlock textBlock4 = IslandWindow.A(P_0.Wish, 12.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			textBlock4.TextWrapping = TextWrapping.Wrap;
			textBlock4.Margin = new Thickness(0.0, 1.0, 0.0, 0.0);
			textBlock4.LineHeight = 17.25;
			stackPanel2.Children.Add(textBlock4);
		}
		Grid.SetColumn(stackPanel2, 1);
		grid.Children.Add(stackPanel2);
		Border A = new Border
		{
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(6.0, flag ? 4 : 6, 6.0, flag ? 4 : 6),
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0),
			Child = grid,
			Focusable = true,
			Background = System.Windows.Media.Brushes.Transparent
		};
		A.SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNS());
		A.MouseEnter += delegate
		{
			A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		};
		A.MouseLeave += delegate
		{
			A.Background = System.Windows.Media.Brushes.Transparent;
		};
		AutomationProperties.SetName(A, a(P_0.Uid, true) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + (flag ? global::a.A.Incense_LitText : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arG() + P_0.Wish + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arg())) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + textBlock.Text);
		this.m_A[P_0.Id] = (A, textBlock);
		return A;
	}

	private void a(IncenseStick P_0)
	{
		StackPanel stackPanel = this.m_A;
		if (stackPanel == null)
		{
			return;
		}
		ScrollViewer scrollViewer = this.m_B;
		if (scrollViewer == null)
		{
			return;
		}
		if (this.m_a != null)
		{
			this.m_a.Visibility = Visibility.Collapsed;
		}
		FrameworkElement frameworkElement = A(P_0);
		bool num = scrollViewer.VerticalOffset > 4.0;
		double extentHeight = scrollViewer.ExtentHeight;
		stackPanel.Children.Insert(0, frameworkElement);
		if (num)
		{
			scrollViewer.UpdateLayout();
			scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + (scrollViewer.ExtentHeight - extentHeight));
			this.m_E++;
			BI();
			return;
		}
		if (Motion.Enabled)
		{
			frameworkElement.Measure(new System.Windows.Size(stackPanel.ActualWidth, double.PositiveInfinity));
			double height = frameworkElement.DesiredSize.Height;
			frameworkElement.BeginAnimation(FrameworkElement.HeightProperty, new DoubleAnimation(0.0, height, TimeSpan.FromMilliseconds(260L))
			{
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				},
				FillBehavior = FillBehavior.Stop
			});
		}
		frameworkElement.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(Motion.Enabled ? 260 : 200)));
	}

	private void M(string P_0)
	{
		if (this.m_A != IncensePane.Wishes)
		{
			this.A(IncensePane.Wishes);
		}
		int num = this.m_A.FindIndex((IncenseStick incenseStick) => incenseStick.Uid == P_0);
		d(Math.Max(this.m_A.Count, num + 1));
		if (num < 0 || !this.m_A.TryGetValue(this.m_A[num].Id, out (FrameworkElement, TextBlock) value))
		{
			return;
		}
		FrameworkElement item = value.Item1;
		Border A = item as Border;
		if (A != null)
		{
			A.BringIntoView();
			A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			A.BorderBrush = new SolidColorBrush(IslandWindow.m_A);
			A.BorderThickness = new Thickness(1.5);
			base.Dispatcher.InvokeAsync((Func<Task>)async delegate
			{
				await Task.Delay(2600);
				A.Background = System.Windows.Media.Brushes.Transparent;
				A.BorderThickness = new Thickness(0.0);
			});
		}
	}

	private void A(IncenseScene.Arrangement P_0)
	{
		Grid grid = this.m_b;
		if (grid == null)
		{
			return;
		}
		if (!this.m_T && (object)P_0.Mine != null)
		{
			this.m_U = null;
			this.m_A = null;
			this.m_A = null;
			grid.Children.Clear();
			grid.ColumnDefinitions.Clear();
			grid.Children.Add(a(P_0.Mine));
			return;
		}
		if (this.m_A == null)
		{
			grid.Children.Clear();
			grid.ColumnDefinitions.Clear();
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			this.m_A = A(string.Empty, 11.0, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			(Border Box, System.Windows.Controls.TextBox Input) tuple = A(global::a.A.Incense_WishPlaceholder, 80, 34.0, delegate
			{
				Bi();
			}, delegate
			{
				BJ();
			}, this.m_U, this.m_A);
			Border item = tuple.Box;
			System.Windows.Controls.TextBox item2 = tuple.Input;
			item.Padding = new Thickness(10.0, 0.0, 10.0, 0.0);
			this.m_A = item2;
			grid.Children.Add(item);
			bool flag = this.m_A.Any((IncenseStick incenseStick) => incenseStick.Uid == this.m_T);
			System.Windows.Controls.Button button = A(flag ? global::a.A.Incense_LightAgain : global::a.A.Incense_Light, delegate
			{
				BJ();
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arH());
			button.Padding = new Thickness(14.0, 0.0, 14.0, 0.0);
			button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			Grid.SetColumn(button, 1);
			grid.Children.Add(button);
			Bi();
		}
		bool isEnabled = !this.m_t && !this.m_T;
		foreach (UIElement child in grid.Children)
		{
			child.IsEnabled = isEnabled;
		}
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox != null)
		{
			textBox.Tag = (this.m_t ? global::a.A.Incense_OffPlaceholder : global::a.A.Incense_WishPlaceholder);
		}
	}

	private void Bi()
	{
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox == null)
		{
			return;
		}
		TextBlock textBlock = this.m_A;
		if (textBlock != null)
		{
			int length = textBox.Text.Length;
			textBlock.Text = ((length == 0) ? string.Empty : (length + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arh()));
			if (length >= 80)
			{
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam());
			}
			else if (length >= 70)
			{
				textBlock.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 159, 10));
			}
			else
			{
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			}
		}
	}

	private Grid a(IncenseScene.PlacedStick P_0)
	{
		DateTimeOffset incNow = IncNow;
		TimeSpan timeSpan = P_0.Stick.LitAt + this.m_i - incNow;
		double num = Math.Clamp(timeSpan / this.m_i, 0.0, 1.0);
		DateTimeOffset? dateTimeOffset = this.m_c;
		int num2;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			num2 = ((DateTimeOffset.UtcNow < valueOrDefault) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		bool flag = (byte)num2 != 0;
		bool flag2 = timeSpan.TotalMinutes < 1.0;
		string text = (flag ? A(global::a.A.Incense_LitNow, new object[1] { (int)this.m_i.TotalMinutes }) : (flag2 ? global::a.A.Incense_AlmostOut : A(global::a.A.Incense_BurnsOut, new object[1] { P_0.MinutesLeft })));
		Grid grid = new Grid
		{
			Height = 34.0
		};
		RectangleGeometry clip = new RectangleGeometry(new Rect(0.0, 0.0, 316.0, 34.0), 17.0, 17.0);
		grid.Clip = clip;
		grid.Children.Add(A(17.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()));
		Border border = A(17.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		border.Width = 316.0 * (flag ? 1.0 : num);
		border.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
		grid.Children.Add(border);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center
		};
		if (flag)
		{
			System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDH(), 14.0, 3.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA());
			path.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
			stackPanel.Children.Add(path);
		}
		else
		{
			stackPanel.Children.Add(global::C.K.A(new Thickness(0.0, 0.0, 8.0, 0.0)));
		}
		stackPanel.Children.Add(A(text, 12.5, FontWeights.SemiBold, flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv()));
		grid.Children.Add(stackPanel);
		grid.ToolTip = global::a.A.Incense_BurnTip;
		AutomationProperties.SetName(grid, global::a.A.Incense_Light + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Incense_BurnTip);
		return grid;
	}

	private async Task BJ()
	{
		System.Windows.Controls.TextBox textBox = this.m_A;
		if (textBox == null || this.m_t || this.m_T || this.m_A == null || this.m_r)
		{
			return;
		}
		string text = textBox.Text.Trim();
		string text2 = this.m_r;
		textBox.IsEnabled = false;
		try
		{
			var (incenseStick, incensePerson) = await this.m_A.LightIncenseAsync(text2, (text.Length == 0) ? null : text, CancellationToken.None);
			if (this.m_A == IncenseScreen.Room && !(this.m_r != text2))
			{
				Bj();
				A(incenseStick, incensePerson);
			}
		}
		catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
		{
			textBox.IsEnabled = true;
		}
	}

	private void Bj()
	{
		this.m_c = DateTimeOffset.UtcNow.AddSeconds(1.5);
		base.Dispatcher.InvokeAsync((Func<Task>)async delegate
		{
			await Task.Delay(1600);
			H(true);
		});
	}

	private Grid A(string P_0, string? count, Action P_2, UIElement P_3)
	{
		Grid obj = new Grid
		{
			Children = { (UIElement)A(18.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()) }
		};
		DockPanel dockPanel = new DockPanel();
		DockPanel dockPanel2 = new DockPanel
		{
			Height = 38.0,
			Margin = new Thickness(12.0, 0.0, 4.0, 0.0)
		};
		System.Windows.Controls.Button element = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arC(), global::a.A.Incense_Close, P_2, 26.0, 12.0);
		DockPanel.SetDock(element, Dock.Right);
		dockPanel2.Children.Add(element);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		stackPanel.Children.Add(A(P_0, 13.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
		if (count != null)
		{
			TextBlock textBlock = A(count, 13.0, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			textBlock.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock);
		}
		dockPanel2.Children.Add(stackPanel);
		DockPanel.SetDock(dockPanel2, Dock.Top);
		dockPanel.Children.Add(dockPanel2);
		dockPanel.Children.Add(P_3);
		obj.Children.Add(dockPanel);
		return obj;
	}

	private Grid BK()
	{
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(6.0, 0.0, 6.0, 8.0)
		};
		foreach (IncensePerson item in this.m_A.Values.OrderByDescending((IncensePerson P_0) => P_0.LastAt))
		{
			stackPanel.Children.Add(this.A(item));
		}
		ScrollViewer A = IslandWindow.A(stackPanel, IncScrollStyle);
		double A2 = this.m_b?.VerticalOffset ?? 0.0;
		A.Loaded += delegate
		{
			A.ScrollToVerticalOffset(A2);
		};
		this.m_b = A;
		return this.A(global::a.A.Incense_PeopleTitle, this.m_A.Count.ToString(CultureInfo.CurrentCulture), delegate
		{
			this.A(IncensePane.Wishes);
		}, A);
	}

	private FrameworkElement A(IncensePerson P_0)
	{
		string text = a(P_0.Uid, true);
		string text2 = a(P_0.Uid, false);
		IncenseStick incenseStick = this.m_A.FirstOrDefault((IncenseStick incenseStick2) => incenseStick2.Uid == P_0.Uid && IncenseScene.IsBurning(incenseStick2, IncNow, this.m_i));
		string text3 = ((P_0.Sticks == 1) ? global::a.A.Incense_Sticks1 : A(global::a.A.Incense_SticksN, new object[1] { P_0.Sticks }));
		string text4 = (((object)incenseStick != null) ? A(global::a.A.Incense_BurningLeft, new object[1] { IncenseScene.MinutesLeft(incenseStick.LitAt, IncNow, this.m_i) }) : A(global::a.A.Incense_LastAgo, new object[2]
		{
			text3,
			B(IncNow - P_0.LastAt)
		}));
		Grid grid = new Grid
		{
			Height = 44.0,
			Margin = new Thickness(6.0, 0.0, 4.0, 0.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		AvatarView avatarView = A(P_0.Uid, 26.0);
		avatarView.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(avatarView);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal
		};
		TextBlock textBlock = A(text, 12.5, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true);
		textBlock.MaxWidth = ((P_0.Uid == this.m_s) ? 150 : 220);
		stackPanel.Children.Add(textBlock);
		if (P_0.Uid == this.m_s)
		{
			Border border = k(global::a.A.Incense_Admin);
			border.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(border);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Margin = new Thickness(0.0, 1.0, 0.0, 0.0)
		};
		if ((object)incenseStick != null)
		{
			stackPanel2.Children.Add(global::C.K.A(new Thickness(0.0, 0.0, 6.0, 0.0)));
		}
		stackPanel2.Children.Add(A(text4, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), true));
		StackPanel stackPanel3 = new StackPanel
		{
			Margin = new Thickness(9.0, 0.0, 4.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel3.Children.Add(stackPanel);
		stackPanel3.Children.Add(stackPanel2);
		Grid.SetColumn(stackPanel3, 1);
		grid.Children.Add(stackPanel3);
		if (this.m_s == this.m_T && P_0.Uid != this.m_T)
		{
			System.Windows.Controls.Button element = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arI(), global::a.A.Incense_Kick + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CF() + text2, delegate
			{
				this.m_t = P_0.Uid;
				h(false);
			}, 28.0, 14.0);
			Grid.SetColumn(element, 2);
			grid.Children.Add(element);
		}
		StackPanel stackPanel4 = new StackPanel();
		stackPanel4.Children.Add(grid);
		bool flag = this.m_t == P_0.Uid;
		if (flag)
		{
			string text5 = text2.Split(' ')[0];
			StackPanel stackPanel5 = new StackPanel
			{
				Margin = new Thickness(41.0, 0.0, 10.0, 10.0)
			};
			stackPanel5.Children.Add(A(A(global::a.A.Incense_KickQuestion, new object[1] { text5 }), 12.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
			TextBlock textBlock2 = A(global::a.A.Incense_KickBody, 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			textBlock2.TextWrapping = TextWrapping.Wrap;
			textBlock2.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
			stackPanel5.Children.Add(textBlock2);
			StackPanel stackPanel6 = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
			};
			stackPanel6.Children.Add(A(global::a.A.Incense_Cancel, delegate
			{
				this.m_t = null;
				h(false);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), null, true));
			System.Windows.Controls.Button button = A(global::a.A.Incense_Kick, delegate
			{
				m(P_0.Uid);
			}, true);
			button.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			stackPanel6.Children.Add(button);
			stackPanel5.Children.Add(stackPanel6);
			stackPanel4.Children.Add(stackPanel5);
		}
		Border border2 = new Border
		{
			CornerRadius = new CornerRadius(12.0),
			Child = stackPanel4,
			Focusable = true,
			Background = System.Windows.Media.Brushes.Transparent
		};
		border2.SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNS());
		if (flag)
		{
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}
		AutomationProperties.SetName(border2, text + ((P_0.Uid == this.m_s) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Incense_Admin) : string.Empty) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text4);
		return border2;
	}

	private System.Windows.Controls.Button A(string P_0, Action P_1, bool P_2 = false)
	{
		System.Windows.Controls.Button button = A(P_0, P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), null, P_2);
		button.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam());
		button.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(36, 0, 0, 0));
		foreach (TextBlock item in ((StackPanel)button.Content).Children.OfType<TextBlock>())
		{
			item.Foreground = System.Windows.Media.Brushes.White;
		}
		return button;
	}

	private async Task m(string P_0)
	{
		if (this.m_A == null || this.m_r)
		{
			return;
		}
		try
		{
			await this.m_A.KickFromIncenseRoomAsync(this.m_r, P_0, CancellationToken.None);
		}
		catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
		{
		}
	}

	private Grid Bk()
	{
		string text = IncenseCodes.Format(this.m_r);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(12.0, 2.0, 12.0, 12.0)
		};
		stackPanel.Children.Add(A(text, 20.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()));
		Border border = A(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV(), 12.0);
		border.Margin = new Thickness(0.0, 8.0, 0.0, 8.0);
		stackPanel.Children.Add(border);
		TextBlock textBlock = A((this.m_s == this.m_T) ? global::a.A.Incense_CodeNoteAdmin : global::a.A.Incense_CodeNote, 11.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.TextWrapping = TextWrapping.Wrap;
		stackPanel.Children.Add(textBlock);
		return A(global::a.A.Incense_CodeTitle, null, delegate
		{
			A(IncensePane.Wishes);
		}, stackPanel);
	}

	private void BL()
	{
		Grid grid = this.m_B;
		if (grid == null)
		{
			return;
		}
		grid.Children.Clear();
		int isHitTestVisible;
		bool? flag;
		if (!this.m_U)
		{
			flag = this.m_a;
			isHitTestVisible = (flag.HasValue ? 1 : 0);
		}
		else
		{
			isHitTestVisible = 1;
		}
		grid.IsHitTestVisible = (byte)isHitTestVisible != 0;
		if (this.m_U)
		{
			bool A = this.m_s == this.m_T;
			System.Windows.Controls.Button button = this.A(A ? global::a.A.Incense_DeleteRoom : global::a.A.Incense_LeaveRoom, delegate
			{
				this.m_U = false;
				this.m_a = A;
				BL();
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ard(), A ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arJ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ari(), true);
			button.Height = 34.0;
			button.Padding = new Thickness(10.0, 0.0, 10.0, 0.0);
			button.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left;
			if (A)
			{
				foreach (FrameworkElement item in ((StackPanel)button.Content).Children.OfType<FrameworkElement>())
				{
					item.SetResourceReference((item is System.Windows.Shapes.Path) ? Shape.StrokeProperty : TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam());
				}
			}
			Border border = new Border
			{
				MinWidth = 170.0,
				Padding = new Thickness(5.0),
				CornerRadius = new CornerRadius(14.0),
				BorderThickness = new Thickness(1.0),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 38.0, 4.0, 0.0),
				Child = button
			};
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
			grid.Children.Add(border);
		}
		flag = this.m_a;
		if (flag.HasValue)
		{
			bool valueOrDefault = flag == true;
			Border border2 = new Border
			{
				CornerRadius = new CornerRadius(20.0)
			};
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border2.Opacity = 0.78;
			grid.Children.Add(border2);
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(IslandWindow.A(IslandWindow.A(valueOrDefault ? global::a.A.Incense_DeleteQuestion : global::a.A.Incense_LeaveQuestion, new object[1] { this.m_S }), 15.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true));
			TextBlock textBlock = IslandWindow.A(valueOrDefault ? global::a.A.Incense_DeleteBody : global::a.A.Incense_LeaveBody, 12.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			textBlock.TextWrapping = TextWrapping.Wrap;
			textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			textBlock.LineHeight = 18.75;
			stackPanel.Children.Add(textBlock);
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
				Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
			};
			stackPanel2.Children.Add(this.A(global::a.A.Incense_Cancel, delegate
			{
				this.m_a = null;
				BL();
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB()));
			System.Windows.Controls.Button button2 = (valueOrDefault ? this.A(global::a.A.Incense_DeleteRoom, delegate
			{
				I(true);
			}, false) : this.A(global::a.A.Incense_LeaveRoom, delegate
			{
				I(false);
			}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv()));
			button2.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			stackPanel2.Children.Add(button2);
			stackPanel.Children.Add(stackPanel2);
			Border border3 = new Border
			{
				Width = 380.0,
				Padding = new Thickness(18.0, 18.0, 18.0, 16.0),
				CornerRadius = new CornerRadius(20.0),
				BorderThickness = new Thickness(1.0),
				Child = stackPanel,
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			border3.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border3.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC());
			grid.Children.Add(border3);
		}
	}

	private async Task I(bool P_0)
	{
		if (this.m_A == null || this.m_r)
		{
			return;
		}
		string A = this.m_r;
		try
		{
			Bf();
			if (!P_0)
			{
				await this.m_A.LeaveIncenseRoomAsync(A, CancellationToken.None);
			}
			else
			{
				await this.m_A.DeleteIncenseRoomAsync(A, CancellationToken.None);
			}
			this.m_a = null;
			this.m_A?.RemoveAll((IncenseRoomRow incenseRoomRow) => incenseRoomRow.Code == IncenseCodes.Format(A));
			this.A(IncenseScreen.List);
		}
		catch (Exception ex) when (((ex is ShareException || ex is FriendsException) ? 1 : 0) != 0)
		{
			this.m_a = null;
			BL();
			BF();
		}
	}

	private bool Bl()
	{
		if (this.X.Visibility != Visibility.Visible || this.m_A != IncenseScreen.Room)
		{
			return false;
		}
		if (this.m_U)
		{
			this.m_U = false;
			BL();
		}
		else
		{
			bool? flag = this.m_a;
			if (flag.HasValue)
			{
				this.m_a = null;
				BL();
			}
			else if (this.m_t != null)
			{
				this.m_t = null;
				h(false);
			}
			else
			{
				if (this.m_A == IncensePane.Wishes)
				{
					return false;
				}
				A(IncensePane.Wishes);
			}
		}
		return true;
	}

	private Grid A(global::C.K P_0)
	{
		Grid obj = new Grid
		{
			Width = 320.0,
			Children = { (UIElement)P_0 }
		};
		this.m_A = new Border
		{
			CornerRadius = new CornerRadius(20.0),
			Background = System.Windows.Media.Brushes.White,
			Opacity = 0.0,
			IsHitTestVisible = false
		};
		obj.Children.Add(this.m_A);
		this.m_A = new System.Windows.Shapes.Path
		{
			Width = 15.0,
			Height = 15.0,
			Stretch = Stretch.Uniform,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};
		this.m_a = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arj()),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 8.0, 8.0, 0.0),
			Content = this.m_A,
			ToolTip = global::a.A.Incense_Snap
		};
		this.m_a.Click += delegate
		{
			Bm();
		};
		this.m_a.MouseEnter += delegate
		{
			BM();
		};
		this.m_a.MouseLeave += delegate
		{
			BM();
		};
		obj.Children.Add(this.m_a);
		this.m_a = new Border
		{
			Height = 28.0,
			CornerRadius = new CornerRadius(14.0),
			Padding = new Thickness(10.0, 0.0, 6.0, 0.0),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(0.0, 0.0, 0.0, 52.0),
			Visibility = Visibility.Collapsed,
			Effect = new DropShadowEffect
			{
				BlurRadius = 14.0,
				ShadowDepth = 4.0,
				Direction = 270.0,
				Opacity = 0.22,
				Color = Colors.Black
			}
		};
		this.m_a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
		obj.Children.Add(this.m_a);
		return obj;
	}

	private void BM()
	{
		System.Windows.Controls.Button button = this.m_a;
		if (button == null)
		{
			return;
		}
		System.Windows.Shapes.Path path = this.m_A;
		if (path == null)
		{
			return;
		}
		Border border = this.m_a;
		if (border == null)
		{
			return;
		}
		bool flag = this.m_A?.Copied ?? false;
		bool flag2 = al();
		button.IsEnabled = !this.m_T;
		button.Opacity = (this.m_T ? 0.4 : 1.0);
		button.Background = (flag ? IslandWindow.m_H : ((!flag2) ? (button.IsMouseOver ? IslandWindow.m_I : IslandWindow.m_h) : (button.IsMouseOver ? IslandWindow.m_D : IslandWindow.m_c)));
		path.Stroke = ((flag || flag2) ? IslandWindow.m_J : IslandWindow.m_i);
		path.Data = (Geometry)FindResource(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ark() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arK());
		path.StrokeThickness = (flag ? 3.0 : 2.1);
		double width = (path.Height = (flag ? 14 : 15));
		path.Width = width;
		AutomationProperties.SetName(button, flag ? global::a.A.Incense_SnapCopied : global::a.A.Incense_Snap);
		(byte[], string, bool)? tuple = this.m_A;
		border.Visibility = ((!tuple.HasValue) ? Visibility.Collapsed : Visibility.Visible);
		tuple = this.m_A;
		if (tuple.HasValue)
		{
			(byte[], string, bool) valueOrDefault = tuple.GetValueOrDefault();
			StackPanel stackPanel = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			if (valueOrDefault.Item3)
			{
				System.Windows.Shapes.Path path2 = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDH(), 13.0, 3.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA());
				path2.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
				stackPanel.Children.Add(path2);
			}
			stackPanel.Children.Add(A(valueOrDefault.Item3 ? global::a.A.Incense_SnapCopied : global::a.A.Snap_CopyFailed, 12.0, FontWeights.SemiBold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()));
			TextBlock textBlock = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arL(), 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			textBlock.Margin = new Thickness(6.0, 0.0, 6.0, 0.0);
			stackPanel.Children.Add(textBlock);
			System.Windows.Controls.Button button2 = A(global::a.A.Snap_Save, Bn, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB(), null, true);
			button2.Height = 22.0;
			button2.Padding = new Thickness(8.0, 0.0, 8.0, 0.0);
			button2.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			stackPanel.Children.Add(button2);
			border.Child = stackPanel;
		}
		else
		{
			border.Child = null;
		}
	}

	private void Bm()
	{
		if (this.m_T || this.m_A == null)
		{
			return;
		}
		RenderTargetBitmap renderTargetBitmap = BO();
		byte[] array = global::C.l.A(renderTargetBitmap);
		bool flag = true;
		System.Windows.DataObject dataObject = new System.Windows.DataObject();
		dataObject.SetImage(global::C.l.OnWhite(renderTargetBitmap));
		dataObject.SetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS(), new MemoryStream(array));
		flag = global::c.a.A(dataObject);
		this.m_A = (array, IncenseScene.PictureFileName(this.m_S, DateTime.Now), flag);
		if (Motion.Enabled)
		{
			Border border = this.m_A;
			if (border != null)
			{
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.9, KeyTime.FromTimeSpan(TimeSpan.Zero)));
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(120L))));
				border.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
			}
		}
		BM();
		if (this.m_F == null)
		{
			this.m_F = new DispatcherTimer(IslandWindow.m_o, DispatcherPriority.Normal, delegate
			{
				BN();
			}, base.Dispatcher);
		}
		this.m_F.Stop();
		this.m_F.Start();
	}

	private void BN()
	{
		this.m_F?.Stop();
		this.m_A = null;
		BM();
	}

	private void Bn()
	{
		(byte[], string, bool)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(byte[], string, bool) valueOrDefault = tuple.GetValueOrDefault();
			BN();
			A(valueOrDefault.Item1, valueOrDefault.Item2, global::a.A.Incense_SnapSaveTitle);
		}
	}

	private RenderTargetBitmap BO()
	{
		global::C.K k = new global::C.K(320.0, 218.0, still: true);
		DateTimeOffset incNow = IncNow;
		IncenseScene.Arrangement arrangement = IncenseScene.Arrange(this.m_A, this.m_T, incNow, this.m_i);
		k.A(al());
		k.A(arrangement, A, string.Empty, (arrangement.More > 0) ? A(global::a.A.Incense_MoreBurning, new object[1] { arrangement.More }) : null, false, false);
		DockPanel dockPanel = new DockPanel
		{
			Height = 24.0
		};
		System.Windows.Shapes.Path path = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arc(), 18.0, 2.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		path.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		DockPanel.SetDock(path, Dock.Left);
		dockPanel.Children.Add(path);
		TextBlock textBlock = A(DateTime.Now.ToString(global::a.A.Incense_SnapDate, CultureInfo.InvariantCulture), 12.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		DockPanel.SetDock(textBlock, Dock.Right);
		dockPanel.Children.Add(textBlock);
		dockPanel.Children.Add(A(this.m_S, 16.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true));
		DockPanel dockPanel2 = new DockPanel
		{
			LastChildFill = false
		};
		TextBlock textBlock2 = A(global::a.A.Incense_SnapFoot, 11.0, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		textBlock2.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		DockPanel.SetDock(textBlock2, Dock.Bottom);
		dockPanel2.Children.Add(textBlock2);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
		};
		int num = 0;
		foreach (string item in from P_0 in this.m_A.Values.OrderByDescending((IncensePerson P_0) => P_0.LastAt).Take(3)
			select P_0.Uid)
		{
			AvatarView avatarView = A(item, 20.0);
			avatarView.VerticalAlignment = VerticalAlignment.Center;
			avatarView.Margin = new Thickness((num++ != 0) ? (-6) : 0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(avatarView);
		}
		TextBlock textBlock3 = A((this.m_A.Count == 1) ? global::a.A.Incense_Lit1 : A(global::a.A.Incense_LitN, new object[1] { this.m_A.Count }), 13.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		textBlock3.Margin = new Thickness((num > 0) ? 8 : 0, 0.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock3);
		DockPanel.SetDock(stackPanel, Dock.Top);
		dockPanel2.Children.Add(stackPanel);
		foreach (IncenseStick item2 in IncenseScene.PictureWishes(this.m_A, 3))
		{
			Border element = B(item2);
			DockPanel.SetDock(element, Dock.Top);
			dockPanel2.Children.Add(element);
		}
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(320.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(16.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		k.VerticalAlignment = VerticalAlignment.Top;
		grid.Children.Add(k);
		Grid.SetColumn(dockPanel2, 2);
		grid.Children.Add(dockPanel2);
		StackPanel stackPanel2 = new StackPanel();
		dockPanel.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
		stackPanel2.Children.Add(dockPanel);
		stackPanel2.Children.Add(grid);
		Border border = new Border
		{
			Width = 660.0,
			CornerRadius = new CornerRadius(24.0),
			Padding = new Thickness(20.0, 18.0, 20.0, 16.0),
			Child = stackPanel2
		};
		border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
		TextElement.SetFontFamily(border, TextElement.GetFontFamily(this.X));
		TextOptions.SetTextFormattingMode(border, TextFormattingMode.Ideal);
		border.Measure(new System.Windows.Size(660.0, double.PositiveInfinity));
		double num2 = Math.Ceiling(border.DesiredSize.Height);
		border.Arrange(new Rect(0.0, 0.0, 660.0, num2));
		border.UpdateLayout();
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(1320, (int)(num2 * 2.0), 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(border);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	private Border B(IncenseStick P_0)
	{
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		AvatarView avatarView = A(P_0.Uid, 22.0);
		avatarView.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		grid.Children.Add(avatarView);
		StackPanel stackPanel = new StackPanel();
		TextBlock textBlock = A(a(P_0.Uid, false), 12.0, FontWeights.Bold, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), true);
		textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 1.0);
		stackPanel.Children.Add(textBlock);
		TextBlock textBlock2 = A(P_0.Wish, 12.5, null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		textBlock2.TextWrapping = TextWrapping.Wrap;
		textBlock2.LineHeight = 17.5;
		stackPanel.Children.Add(textBlock2);
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		Border border = A(14.0, grid, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		border.Padding = new Thickness(10.0, 8.0, 10.0, 8.0);
		border.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		return border;
	}

	public void Bo()
	{
		if (LanPicking || this.m_at)
		{
			cc();
		}
	}

	private void A(IReadOnlyList<string> P_0, LanPeer? to = null)
	{
		List<string> list = P_0.Where(File.Exists).ToList();
		List<string> list2 = list.Where((string text) => N(text) <= global::C.e.LanFileBytes).Take(100).ToList();
		this.m_f = list.Count - list2.Count;
		this.m_G = 0;
		this.m_A = list2;
		this.m_b.Clear();
		if ((object)to != null)
		{
			this.m_b.Add(to.Id);
		}
		this.m_w = (object)to != null;
		this.m_A = null;
		this.m_A?.A();
		this.m_A?.A();
		this.m_m.Stop();
		List<string> list3 = P_0.Where(Directory.Exists).ToList();
		if (list3.Count > 0)
		{
			A(list3, list2);
		}
		cc();
		BP();
	}

	private void BP()
	{
		if (this.m_w && BQ())
		{
			this.m_w = false;
			OnLanSend(this, new RoutedEventArgs());
		}
	}

	private async Task A(List<string> P_0, List<string> P_1)
	{
		CancellationTokenSource A = new CancellationTokenSource();
		List<string> list = new List<string>();
		this.m_A = A;
		this.m_a = list;
		foreach (string A2 in P_0)
		{
			if (A.IsCancellationRequested)
			{
				break;
			}
			this.m_u = global::A.p.A(A2);
			this.m_g = 0;
			cc();
			try
			{
				global::A.P p = await Task.Run(() => global::A.p.A(A2, default(CancellationToken)), A.Token);
				if (A.IsCancellationRequested)
				{
					break;
				}
				if (p.Files == 0)
				{
					this.m_G++;
					continue;
				}
				if (p.Bytes > global::C.e.LanFileBytes)
				{
					this.m_f++;
					continue;
				}
				Progress<double> progress = new Progress<double>(delegate(double num)
				{
					if (A == this.m_A)
					{
						this.m_g = (int)(num * 100.0);
						BR();
					}
				});
				string item = await global::A.p.A(A2, p.Bytes, progress, A.Token);
				list.Add(item);
				if (A.IsCancellationRequested)
				{
					break;
				}
				P_1.Add(item);
				continue;
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is SecurityException) ? 1 : 0) != 0)
			{
				this.m_G++;
				continue;
			}
			break;
		}
		if (A.IsCancellationRequested)
		{
			list.ForEach(global::A.p.a);
		}
		else if (A == this.m_A)
		{
			this.m_u = null;
			cc();
			BP();
		}
		if (A == this.m_A)
		{
			this.m_A = null;
		}
		A.Dispose();
	}

	private static long N(string P_0)
	{
		try
		{
			return new FileInfo(P_0).Length;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return long.MaxValue;
		}
	}

	internal static long A(IEnumerable<string> P_0)
	{
		return (from num in P_0.Select(N)
			where num != long.MaxValue
			select num).Sum();
	}

	private void OnLanPeerClick(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.CheckBox { Tag: global::B.y tag, IsChecked: var isChecked })
		{
			if (isChecked == true)
			{
				this.m_b.Add(tag.Peer.Id);
			}
			else
			{
				this.m_b.Remove(tag.Peer.Id);
			}
			Bp();
		}
	}

	private void OnLanPeerRowClick(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.y { BoxVisibility: Visibility.Visible } tag } && !(e.OriginalSource is System.Windows.Controls.CheckBox) && this.m_A == null)
		{
			if (!this.m_b.Remove(tag.Peer.Id))
			{
				this.m_b.Add(tag.Peer.Id);
			}
			BR();
		}
	}

	private void OnPickAll(object sender, RoutedEventArgs e)
	{
		IReadOnlyList<LanPeer> peers = Peers;
		if (peers.All((LanPeer P_0) => this.m_b.Contains(P_0.Id)))
		{
			this.m_b.Clear();
		}
		else
		{
			peers.ToList().ForEach(delegate(LanPeer P_0)
			{
				this.m_b.Add(P_0.Id);
			});
		}
		BR();
	}

	private void Bp()
	{
		int num = Peers.Count((LanPeer P_0) => this.m_b.Contains(P_0.Id));
		this.K.Content = ((num >= 2) ? global::a.A.A(global::a.A.Lan_SendTo, num) : global::a.A.Lan_Send);
		this.K.IsEnabled = BQ();
		IReadOnlyList<LanPeer> peers = Peers;
		this.J.Content = ((peers.Count > 0 && peers.All((LanPeer P_0) => this.m_b.Contains(P_0.Id))) ? global::a.A.Lan_ClearPick : global::a.A.Lan_SelectAll);
		this.J.Visibility = p(this.m_A == null && peers.Count > 1);
	}

	private bool BQ()
	{
		List<string> list = this.m_A;
		if (((list != null && list.Count > 0) || this.m_ai != null) && this.m_u == null && this.m_A == null)
		{
			return Peers.Any((LanPeer P_0) => this.m_b.Contains(P_0.Id));
		}
		return false;
	}

	private async void OnLanSend(object sender, RoutedEventArgs e)
	{
		if (!BQ())
		{
			return;
		}
		LanFileService A = this.m_A;
		if (A == null)
		{
			return;
		}
		List<string> A2 = this.m_A;
		if (A2 == null)
		{
			return;
		}
		List<LanPeer> list = A.Peers.Where((LanPeer P_0) => this.m_b.Contains(P_0.Id)).ToList();
		Dictionary<string, (LanPeer p, string Lan_Waiting, bool)> A3 = list.ToDictionary((LanPeer P_0) => P_0.Id, (LanPeer P_0) => (p: P_0, Lan_Waiting: global::a.A.Lan_Waiting, false));
		string text = this.m_ai;
		if (text != null)
		{
			this.m_A = A3;
			cc();
			await this.A(A, list, text, A3);
			return;
		}
		List<string> list2 = this.m_a;
		long num = IslandWindow.A((IEnumerable<string>)A2);
		this.m_A = A3;
		cc();
		await Task.WhenAll(list.Select((LanPeer P_0) => this.A(A, P_0, A2, A3)));
		list2?.ForEach(global::A.p.a);
		if (A3 == this.m_A)
		{
			List<string> list3 = (from s in A3.Values
				where s.Lan_Waiting == global::a.A.Lan_Delivered
				select s.p.Name).ToList();
			this.m_V = ((list3.Count != list.Count) ? null : ((list3.Count == 1) ? global::a.A.A(global::a.A.Island_SentTo, list3[0]) : global::a.A.A(global::a.A.Island_SentToMany, list3.Count)));
			this.m_v = global::C.e.A(num);
			if (list3.Count > 0)
			{
				N();
			}
			if (this.m_f == null)
			{
				this.m_f = this.A(IslandWindow.m_j, Bq);
			}
			this.m_f.Start();
		}
	}

	private async Task A(LanFileService P_0, LanPeer P_1, List<string> P_2, Dictionary<string, (LanPeer, string, bool)> sends)
	{
		Progress<double> progress = new Progress<double>(delegate(double num)
		{
			IslandWindow islandWindow = this;
			Dictionary<string, (LanPeer, string, bool)> sends3 = sends;
			string id2 = P_1.Id;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)(num * 100.0));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
			islandWindow.A(sends3, id2, defaultInterpolatedStringHandler.ToStringAndClear(), false);
		});
		LanSendResult lanSendResult = await P_0.SendAsync(P_1, P_2, progress, CancellationToken.None);
		if (lanSendResult == LanSendResult.Delivered)
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atR());
		}
		Dictionary<string, (LanPeer, string, bool)> sends2 = sends;
		string id = P_1.Id;
		A(sends2, id, lanSendResult switch
		{
			LanSendResult.Delivered => global::a.A.Lan_Delivered, 
			LanSendResult.Declined => global::a.A.Lan_Declined, 
			_ => global::a.A.Lan_Failed, 
		}, true);
	}

	private void A(Dictionary<string, (LanPeer Peer, string Status, bool Finished)> sends, string P_1, string P_2, bool P_3)
	{
		if (sends.TryGetValue(P_1, out (LanPeer, string, bool) value) && !value.Item3 && !(value.Item2 == P_2))
		{
			sends[P_1] = (value.Item1, P_2, P_3);
			if (sends == this.m_A)
			{
				cc();
			}
		}
	}

	private void OnLanCancel(object sender, RoutedEventArgs e)
	{
		Bq();
	}

	private void Bq()
	{
		this.m_f?.Stop();
		string text = this.m_V;
		if (text != null)
		{
			this.m_V = null;
			this.m_A = (text, this.m_v, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.6));
		}
		this.m_A?.Cancel();
		this.m_A = null;
		this.m_u = null;
		this.m_w = false;
		if (this.m_A == null)
		{
			this.m_a?.ForEach(global::A.p.a);
		}
		this.m_a = null;
		this.m_A = null;
		this.m_ai = null;
		this.m_A = null;
		this.m_b.Clear();
		cc();
		q();
	}

	private void BR()
	{
		bool flag = this.m_at && this.m_V && LanAvailable;
		this.i.Visibility = p(flag);
		this.a.Width = (flag ? new GridLength(1.0, GridUnitType.Star) : new GridLength(0.0));
		this.I.Visibility = p(!this.m_at || this.m_u);
		bool flag2 = this.m_D && this.m_d;
		bool cloudLocked = CloudLocked;
		PremiumBadge premiumBadge = this.A;
		Visibility visibility = (this.j.Visibility = p(cloudLocked));
		premiumBadge.Visibility = visibility;
		this.f.Visibility = p(!cloudLocked);
		A(this.I, this.i, this.C, this.J, this.f, cloudLocked, this.m_at && this.m_u && (!flag || !this.m_v) && !flag2 && !this.m_M && !this.m_aE && !this.m_ar && !this.m_k);
		bool flag3 = this.m_at && this.m_au;
		A(this.i, this.K, this.c, this.k, this.J, flag3, flag && (this.m_v || !this.m_u) && !flag2 && !this.m_M && !this.m_aE && !this.m_ar && !this.m_k);
		ag();
		bi();
		Ck();
		Cj();
		g();
		aE();
		i(flag);
		long num = 500L;
		int count = Peers.Count;
		bool flag4 = this.m_at && this.m_au;
		PremiumBadge premiumBadge2 = this.a;
		visibility = (this.L.Visibility = p(flag4));
		premiumBadge2.Visibility = visibility;
		this.J.Visibility = p(!flag4);
		if (flag4)
		{
			this.u.Text = global::a.A.Premium_TooBig;
			this.V.Text = global::a.A.A(global::a.A.Premium_LanLimit, global::C.e.A(500000000L));
		}
		else
		{
			this.u.Text = global::a.A.Drop_Lan;
			this.V.Text = ((count == 1) ? global::a.A.Drop_OnePeer : global::a.A.A(global::a.A.Drop_Peers, count));
		}
		this.aI.Text = global::a.A.Lan_DropTitle;
		this.I.Visibility = p(LanPicking && (this.m_f > 0 || this.m_G > 0));
		this.aJ.Text = string.Join(Environment.NewLine, new string[2]
		{
			(this.m_f > 0) ? global::a.A.A(global::a.A.Lan_Skipped, this.m_f, num) : null,
			(this.m_G > 0) ? global::a.A.A(global::a.A.Lan_FolderFailed, this.m_G) : null
		}.OfType<string>());
		this.aj.Text = global::a.A.Lan_NoPeers;
		this.aj.Visibility = Visibility.Collapsed;
		List<string> list = this.m_A;
		if (list == null)
		{
			return;
		}
		string text = FileShareWindow.A(((IEnumerable<string>)list).Sum((Func<string, long>)N));
		TextBlock textBlock = this.ai;
		string text2 = this.m_ai;
		object text4;
		if (text2 == null)
		{
			string text3 = this.m_u;
			if (text3 == null)
			{
				text4 = ((list.Count == 1) ? global::a.A.A(global::a.A.Lan_OneFile, System.IO.Path.GetFileName(list[0]), text) : global::a.A.A(global::a.A.Lan_ManyFiles, list.Count, text));
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler.AppendFormatted(global::a.A.A(global::a.A.Folder_Zipping, text3));
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
				defaultInterpolatedStringHandler.AppendFormatted(this.m_g);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
				text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		else
		{
			text4 = global::a.A.A(global::a.A.Text_PickLine, e(text2.Length));
		}
		textBlock.Text = (string)text4;
		Dictionary<string, (LanPeer, string, bool)> dictionary = this.m_A;
		if (dictionary != null)
		{
			this.a.ItemsSource = dictionary.Values.Select<(LanPeer, string, bool), global::B.y>(((LanPeer Peer, string Status, bool Finished) s) => new global::B.y(s.Peer, s.Peer.Name, Chosen: false, Visibility.Collapsed, s.Status)).ToList();
			this.j.Content = global::a.A.Lan_Close;
			this.K.Visibility = Visibility.Collapsed;
			this.J.Visibility = Visibility.Collapsed;
			return;
		}
		IReadOnlyList<LanPeer> peers = Peers;
		List<global::B.y> list2 = peers.Select((LanPeer P_0) => new global::B.y(P_0, P_0.Name, this.m_b.Contains(P_0.Id), Visibility.Visible, string.Empty)).ToList();
		bool num2 = !(this.a.ItemsSource is IEnumerable<global::B.y> source) || !source.Select((global::B.y P_0) => P_0.Peer.Id).SequenceEqual(list2.Select((global::B.y P_0) => P_0.Peer.Id));
		this.a.ItemsSource = list2;
		if (num2)
		{
			A(this.a);
		}
		this.aj.Visibility = p(peers.Count == 0);
		this.j.Content = global::a.A.Lan_Cancel;
		this.K.Visibility = Visibility.Visible;
		Bp();
	}

	private void A(Grid P_0, Border P_1, System.Windows.Shapes.Rectangle P_2, FrameworkElement P_3, bool P_4)
	{
		if (!(P_0.Tag is bool flag) || flag != P_4)
		{
			P_0.Tag = P_4;
			P_2.SetResourceReference(Shape.StrokeProperty, P_4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			P_1.SetResourceReference(Border.BackgroundProperty, P_4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			ScaleTransform obj = (ScaleTransform)P_0.RenderTransform;
			obj.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(P_4 ? 1.03 : 1.0, 400.0, Motion.Bounce));
			obj.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(P_4 ? 1.03 : 1.0, 400.0, Motion.Bounce));
			if (P_4 && Motion.Enabled && P_3.RenderTransform is TranslateTransform translateTransform)
			{
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
				{
					Duration = TimeSpan.FromMilliseconds(600L)
				};
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(-5.0, KeyTime.FromPercent(0.4), Motion.Bounce));
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, KeyTime.FromPercent(1.0), Motion.Bounce));
				translateTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames);
			}
		}
	}

	private void A(Grid P_0, Border P_1, System.Windows.Shapes.Rectangle P_2, Border P_3, FrameworkElement P_4, bool P_5, bool P_6)
	{
		Visibility visibility = (P_2.Visibility = p(!P_5));
		P_1.Visibility = visibility;
		P_3.Visibility = p(P_5);
		if (!P_5)
		{
			A(P_0, P_1, P_2, P_4, P_6);
			return;
		}
		P_3.BorderBrush = (P_6 ? IslandWindow.m_A : IslandWindow.m_d);
		if (P_0.Tag is ITuple { Length: 2 } tuple)
		{
			object obj = tuple[0];
			if (obj is bool && (bool)obj && tuple[1] is bool flag && flag == P_6)
			{
				return;
			}
		}
		P_0.Tag = (true, P_6);
		ScaleTransform obj2 = (ScaleTransform)P_0.RenderTransform;
		obj2.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(P_6 ? 1.02 : 1.0, 400.0, Motion.Bounce));
		obj2.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(P_6 ? 1.02 : 1.0, 400.0, Motion.Bounce));
	}

	private void i(bool P_0)
	{
		ScaleTransform A = (ScaleTransform)this.F.RenderTransform;
		if (!P_0 || !Motion.Enabled)
		{
			Motion.WhileVisible(this.F, null, null);
			A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.F.BeginAnimation(UIElement.OpacityProperty, null);
		}
		else if (!this.F.HasAnimatedProperties)
		{
			Motion.WhileVisible(this.F, delegate
			{
				DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 3.0, TimeSpan.FromMilliseconds(1600L))
				{
					RepeatBehavior = RepeatBehavior.Forever,
					EasingFunction = new QuadraticEase
					{
						EasingMode = EasingMode.EaseOut
					}
				});
				A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
				A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
				this.F.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(1600L))
				{
					RepeatBehavior = RepeatBehavior.Forever
				}));
			}, delegate
			{
				A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
				A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
				this.F.BeginAnimation(UIElement.OpacityProperty, null);
			});
		}
	}

	public void A(LanFileOffer P_0)
	{
		if (P_0.ViaQr && PhoneOpen)
		{
			this.m_A.A(P_0);
			return;
		}
		P_0.Expired += delegate
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				this.m_A.Remove(P_0);
				this.m_A?.B(P_0);
			});
		};
		this.m_A.Add(P_0);
		Br();
	}

	private void Br()
	{
		LanOfferWindow lanOfferWindow = this.m_A;
		if (lanOfferWindow != null && lanOfferWindow.IsOpen)
		{
			if (!lanOfferWindow.IsClosing && (UserCardOpen || this.m_A == IslandMode.Hidden))
			{
				lanOfferWindow.A();
			}
		}
		else if (this.m_A.Count != 0 && !UserCardOpen && this.m_A != IslandMode.Hidden && base.IsVisible)
		{
			this.m_A?.a();
			BS().a(this.m_A[0]);
			A(IslandWindow.m_a);
		}
	}

	private LanOfferWindow BS()
	{
		if (this.m_A == null)
		{
			this.m_A = new LanOfferWindow(new E(this), this);
			this.m_A.Done += delegate(LanFileOffer P_0)
			{
				this.m_A.Remove(P_0);
			};
		}
		return this.m_A;
	}

	private static HttpClient Bs()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(10L);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arl());
		return httpClient;
	}

	private void B(IslandMode P_0)
	{
		bool flag = (object)this.m_A != null && this.m_A.Sessions.Count == 0;
		this.M.Visibility = p(flag);
		if (!flag || P_0 != IslandMode.Expanded)
		{
			this.m_G?.Stop();
			return;
		}
		global::B.g g = this.m_A;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(g.Title);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq());
		defaultInterpolatedStringHandler.AppendFormatted(g.Artist);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq());
		defaultInterpolatedStringHandler.AppendFormatted((int)g.Duration.TotalSeconds);
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (text != this.m_W)
		{
			this.m_W = text;
			A((IReadOnlyList<global::B.f>?)null);
			A(text, g);
		}
		if (this.m_G == null)
		{
			this.m_G = A(TimeSpan.FromMilliseconds(100L), BT);
			this.Q.SizeChanged += delegate
			{
				this.m_H = -2;
				BT();
			};
		}
		this.aT.Text = ((this.m_A == null) ? global::a.A.Island_LyricsSearching : ((this.m_A.Count == 0) ? global::a.A.Island_LyricsNotFound : string.Empty));
		DispatcherTimer? dispatcherTimer = this.m_G;
		IReadOnlyList<global::B.f> readOnlyList = this.m_A;
		dispatcherTimer.IsEnabled = readOnlyList != null && readOnlyList.Count > 0;
		BT();
	}

	private async void A(string P_0, global::B.g P_1)
	{
		IReadOnlyList<global::B.f> lines;
		try
		{
			lines = await IslandWindow.m_A.A(P_1.Title, P_1.Artist, P_1.Duration);
		}
		catch (Exception)
		{
			lines = Array.Empty<global::B.f>();
			Task.Delay(IslandWindow.m_K).ContinueWith(delegate
			{
				if (P_0 == this.m_W)
				{
					this.m_W = null;
					cc();
				}
			}, TaskScheduler.FromCurrentSynchronizationContext());
		}
		if (P_0 == this.m_W)
		{
			A(lines);
			cc();
		}
	}

	private void A(IReadOnlyList<global::B.f>? lines)
	{
		this.m_A = lines;
		this.m_H = -2;
		this.f.Children.Clear();
		foreach (global::B.f item in lines ?? Array.Empty<global::B.f>())
		{
			TextBlock textBlock = new TextBlock
			{
				Text = item.Text,
				FontSize = 15.0,
				FontWeight = FontWeights.SemiBold,
				TextTrimming = TextTrimming.CharacterEllipsis,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			this.f.Children.Add(new Border
			{
				Height = 30.0,
				Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
				Opacity = 0.28,
				Child = textBlock,
				RenderTransformOrigin = new System.Windows.Point(0.0, 0.5),
				RenderTransform = new ScaleTransform()
			});
		}
	}

	private void BT()
	{
		IReadOnlyList<global::B.f> readOnlyList = this.m_A;
		if (readOnlyList == null || readOnlyList.Count <= 0)
		{
			return;
		}
		global::B.g g = this.m_A;
		if ((object)g != null)
		{
			int num = global::B.G.A(readOnlyList, g.A(DateTimeOffset.UtcNow));
			if (num != this.m_H)
			{
				bool flag = this.m_H == -2;
				this.m_H = num;
				A(num, flag);
			}
		}
	}

	private void A(int P_0, bool P_1)
	{
		for (int i = 0; i < this.f.Children.Count; i++)
		{
			Border border = (Border)this.f.Children[i];
			TextBlock obj = (TextBlock)border.Child;
			bool flag = i == P_0;
			obj.FontSize = (flag ? 16.5 : 15.0);
			obj.FontWeight = (flag ? FontWeights.ExtraBold : FontWeights.SemiBold);
			double num = (flag ? 1.0 : ((Math.Abs(i - P_0) == 1) ? 0.5 : 0.28));
			double num2 = (flag ? 1.02 : 1.0);
			ScaleTransform scaleTransform = (ScaleTransform)border.RenderTransform;
			if (!(Math.Abs(border.Opacity - num) < 0.001) || !(Math.Abs(scaleTransform.ScaleX - num2) < 0.001))
			{
				if (P_1)
				{
					border.BeginAnimation(UIElement.OpacityProperty, null);
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);
					border.Opacity = num;
					double scaleX = (scaleTransform.ScaleY = num2);
					scaleTransform.ScaleX = scaleX;
				}
				else
				{
					border.BeginAnimation(UIElement.OpacityProperty, Motion.To(num, 500.0));
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(num2, 500.0, Motion.EaseOut));
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(num2, 500.0, Motion.EaseOut));
				}
			}
		}
		double to = this.Q.ActualHeight / 2.0 - 15.0 - (double)Math.Max(P_0, 0) * 30.0;
		if (P_1)
		{
			this.b.BeginAnimation(TranslateTransform.YProperty, null);
			this.b.Y = to;
		}
		else
		{
			this.b.BeginAnimation(TranslateTransform.YProperty, Motion.To(to, 600.0, Motion.EaseOut));
		}
	}

	private void OnShellLeftDown(object sender, MouseButtonEventArgs e)
	{
		if ((object)this.m_A == null)
		{
			this.m_A = e.GetPosition(this).X;
			Mouse.Capture(this.c, CaptureMode.SubTree);
		}
	}

	private void OnShellMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			Bt();
			return;
		}
		double num = e.GetPosition(this).X;
		double? num2 = this.m_a;
		if (num2.HasValue)
		{
			double valueOrDefault = num2.GetValueOrDefault();
			a(base.Left + num - valueOrDefault);
			return;
		}
		num2 = this.m_A;
		if (num2.HasValue)
		{
			double valueOrDefault2 = num2.GetValueOrDefault();
			if (!(Math.Abs(num - valueOrDefault2) < SystemParameters.MinimumHorizontalDragDistance))
			{
				BU();
				this.m_A = null;
				this.m_a = valueOrDefault2;
				this.m_A = (Name: this.m_w, Device: IslandScreen.DeviceName);
				a(base.Left + num - valueOrDefault2);
			}
		}
	}

	private void OnShellLeftUp(object sender, MouseButtonEventArgs e)
	{
		double? num = this.m_a;
		int num2;
		if (!num.HasValue)
		{
			num = this.m_A;
			num2 = (num.HasValue ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		num = this.m_a;
		if (num.HasValue)
		{
			e.Handled = true;
		}
		Bt();
		if (num2 != 0)
		{
			OnIslandClick();
		}
	}

	private void OnShellLostCapture(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (e.OriginalSource == this.c)
		{
			Bt();
		}
	}

	private void Bt()
	{
		double? num = this.m_a;
		bool num2 = num.HasValue;
		int num3;
		if (!num2)
		{
			num = this.m_A;
			num3 = (num.HasValue ? 1 : 0);
		}
		else
		{
			num3 = 1;
		}
		this.m_A = null;
		this.m_a = null;
		if (num3 != 0 && Mouse.Captured == this.c)
		{
			this.c.ReleaseMouseCapture();
		}
		if (!num2)
		{
			return;
		}
		if (IslandScreen.DeviceName == this.m_A.Device)
		{
			this.m_w = this.m_A.Name;
		}
		else
		{
			this.m_C?.Invoke(IslandScreen.DeviceName);
		}
		CN();
		double A = IslandWindow.A(B(base.Left), BV(), this.m_aA);
		if (!this.m_aA)
		{
			this.m_h = A - BV();
		}
		if (!(Math.Abs(A - base.Left) < 0.5))
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation(base.Left, A, TimeSpan.FromMilliseconds(220L))
			{
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			doubleAnimation.Completed += delegate
			{
				BeginAnimation(IslandWindow.m_A, null);
				base.Left = A;
			};
			BeginAnimation(IslandWindow.m_A, doubleAnimation);
		}
	}

	internal static double A(double P_0, double P_1, bool P_2)
	{
		if (!P_2 && !(Math.Abs(P_0 - P_1) <= 60.0))
		{
			return P_0;
		}
		return P_1;
	}

	private void BU()
	{
		double left = base.Left;
		BeginAnimation(IslandWindow.m_A, null);
		base.Left = left;
	}

	private void a(double P_0)
	{
		var (left, text) = A(Screen.AllScreens.Select((Screen screen) => (DeviceName: screen.DeviceName, A(screen.WorkingArea))).ToList(), P_0, base.Width);
		if (text != null && text != IslandScreen.DeviceName)
		{
			this.m_w = text;
			base.Top = RowTop;
		}
		base.Left = left;
	}

	internal static (double Left, string? Screen) A(IReadOnlyList<(string Name, Rect Area)> screens, double P_1, double P_2)
	{
		P_1 = Math.Max(screens.Min<(string, Rect)>(((string Name, Rect Area) s) => s.Area.Left), Math.Min(P_1, screens.Max<(string, Rect)>(((string Name, Rect Area) s) => s.Area.Right) - P_2));
		double A = P_1 + P_2 / 2.0;
		return (Left: P_1, Screen: screens.FirstOrDefault<(string, Rect)>(((string Name, Rect Area) s) => s.Area.Left <= A && A < s.Area.Right).Item1);
	}

	private void Bu()
	{
		base.Left = B(BV() + (this.m_aA ? 0.0 : this.m_h));
		base.Top = RowTop;
	}

	private double BV()
	{
		Rect workArea = WorkArea;
		return workArea.Left + (workArea.Width - base.Width) / 2.0;
	}

	private double B(double P_0)
	{
		Rect workArea = WorkArea;
		return Math.Max(workArea.Left, Math.Min(P_0, workArea.Right - base.Width));
	}

	private Rect A(System.Drawing.Rectangle P_0)
	{
		double dpiScaleX = VisualTreeHelper.GetDpi(this).DpiScaleX;
		return new Rect((double)P_0.X / dpiScaleX, (double)P_0.Y / dpiScaleX, (double)P_0.Width / dpiScaleX, (double)P_0.Height / dpiScaleX);
	}

	private void OnDisplaysChanged(object? sender, EventArgs e)
	{
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			double? num = this.m_a;
			if (!num.HasValue && base.IsLoaded)
			{
				Bu();
				CN();
			}
		});
	}

	private void A((System.Windows.Media.Color A, System.Windows.Media.Color B) to, double P_1)
	{
		if (this.m_y)
		{
			(System.Windows.Media.Color, System.Windows.Media.Color) tuple = to;
			(System.Windows.Media.Color, System.Windows.Media.Color) tuple2 = this.m_B;
			if (tuple.Item1 == tuple2.Item1 && tuple.Item2 == tuple2.Item2)
			{
				return;
			}
		}
		bool num = !this.m_y;
		this.m_y = true;
		this.m_a = this.m_A.Cover;
		this.m_B = to;
		this.m_i = P_1;
		this.m_A.Restart();
		if (num || !Motion.Enabled)
		{
			A(to);
			return;
		}
		if (this.m_g == null)
		{
			this.m_g = new DispatcherTimer(TimeSpan.FromMilliseconds(33L), DispatcherPriority.Render, delegate
			{
				Bv();
			}, base.Dispatcher);
		}
		this.m_g.Start();
	}

	private void Bv()
	{
		double num = Math.Min(1.0, this.m_A.Elapsed.TotalMilliseconds / this.m_i);
		double num2 = ((num < 0.5) ? (2.0 * num * num) : (1.0 - Math.Pow(-2.0 * num + 2.0, 2.0) / 2.0));
		A((A: A(this.m_a.A, this.m_B.A, num2), B: A(this.m_a.B, this.m_B.B, num2)));
		if (num >= 1.0)
		{
			this.m_g.Stop();
		}
	}

	private void A((System.Windows.Media.Color A, System.Windows.Media.Color B) tones)
	{
		this.m_A.Cover = tones;
		if (!this.m_x)
		{
			this.m_A.A(By(), this.c.CornerRadius, BZ(), true);
		}
	}

	private void BW()
	{
		this.b.Children.Add(this.m_A.Outer);
		this.E.Children.Add(this.m_A.Top);
		this.e.Child = this.m_A.Inner;
		this.f.Child = this.m_A.Indicator;
		this.m_A.Title = this.g;
		this.m_A.Artist = this.H;
		this.m_A = new global::b.C(this.m_A);
		this.m_A.PetBeat += delegate(double P_0)
		{
			this.m_A?.A(P_0);
		};
		this.C.Children.Add(this.m_A.Outer);
		this.d.Children.Add(this.m_A.Inner);
		Canvas canvas = this.b;
		Visibility visibility = (this.E.Visibility = Visibility.Collapsed);
		canvas.Visibility = visibility;
	}

	private void Bw()
	{
		if (this.m_A == null)
		{
			return;
		}
		bool flag = !Strip && this.m_A == IslandView.Music && this.m_A != IslandMode.Hidden;
		this.m_A.Theme = global::b.D.a(this.m_X);
		this.m_A.Palette = Bz();
		bool flag2 = false;
		if (!this.m_Y || this.m_A?.Artwork != this.m_A)
		{
			this.m_A = this.m_A?.Artwork;
			flag2 = this.m_Y;
			if (this.m_A != null || !this.m_Y)
			{
				this.m_A = global::b.e.A(this.m_A, this.m_A.Palette);
			}
			this.m_Y = true;
		}
		A(global::b.E.A(this.m_x, global::B.W.A(this.m_ah, global::C.e.IsPremium), this.m_A), (double)(flag2 ? 600 : 400));
		this.m_A?.A(Strip ? this.m_A.Theme : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl(), this.m_B);
		this.m_A.Halo.OpacityMask = (this.m_Z ? IslandWindow.m_E : null);
		af();
		Visibility visibility;
		if (!this.m_A.Animates)
		{
			BY();
			Canvas canvas = this.b;
			visibility = (this.E.Visibility = Visibility.Collapsed);
			canvas.Visibility = visibility;
			this.m_A.A(By(), this.c.CornerRadius, BZ(), true);
			return;
		}
		Canvas canvas2 = this.b;
		visibility = (this.E.Visibility = ((!flag && (!this.m_x || this.m_A.Settled)) ? Visibility.Collapsed : Visibility.Visible));
		canvas2.Visibility = visibility;
		int num;
		if (this.m_X && Motion.Enabled)
		{
			global::B.g g = this.m_A;
			num = ((((object)g != null && g.IsPlaying) || !this.m_A.Settled) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag3 = (byte)num != 0;
		int num2;
		if (Strip)
		{
			global::b.S s = this.m_A;
			if (s != null && s.IsVisible)
			{
				num2 = ((Ch() == StripPlay.Playing) ? 1 : 0);
				goto IL_0243;
			}
		}
		num2 = 0;
		goto IL_0243;
		IL_0243:
		bool flag4 = (byte)num2 != 0;
		if (((flag && (this.m_A?.IsPlaying ?? false)) || flag3 || flag4) && !this.m_x)
		{
			if (flag)
			{
				this.m_A.A(this.m_z ? 0.0 : 0.2);
			}
			Bx();
		}
		else if (!flag && !this.m_x)
		{
			this.m_A.A(false);
		}
		this.m_z = flag;
		if (flag && !this.m_x)
		{
			this.m_A.A(By(), this.c.CornerRadius, BZ(), true);
		}
	}

	private void BX()
	{
		if (this.m_A != null && !this.m_x && this.b.Visibility == Visibility.Visible)
		{
			this.m_A.A(By(), this.c.CornerRadius, BZ(), true);
		}
	}

	private void Bx()
	{
		ICompanionLog? log = Log;
		if (log != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arM());
			defaultInterpolatedStringHandler.AppendFormatted(this.m_A.Theme);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arm());
			defaultInterpolatedStringHandler.AppendFormatted(Motion.Enabled);
			log.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		this.m_x = true;
		this.m_L = default(TimeSpan);
		CompositionTarget.Rendering -= OnMusicFxFrame;
		CompositionTarget.Rendering += OnMusicFxFrame;
	}

	private void BY()
	{
		if (this.m_x)
		{
			this.m_x = false;
			CompositionTarget.Rendering -= OnMusicFxFrame;
			Log?.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arN());
		}
		this.m_A.A(false);
	}

	private void OnMusicFxFrame(object? sender, EventArgs e)
	{
		TimeSpan timeSpan = ((e is RenderingEventArgs e2) ? e2.RenderingTime : TimeSpan.Zero);
		if (timeSpan == this.m_L)
		{
			return;
		}
		double num = ((this.m_L == default(TimeSpan)) ? (1.0 / 60.0) : Math.Clamp((timeSpan - this.m_L).TotalSeconds, 0.0, 0.05));
		this.m_L = timeSpan;
		bool flag = !Strip && this.m_A == IslandView.Music && this.m_A != IslandMode.Hidden;
		int num2;
		if (Strip)
		{
			global::b.S s = this.m_A;
			if (s != null && s.IsVisible)
			{
				num2 = (int)Ch();
				goto IL_00c6;
			}
		}
		num2 = 2;
		goto IL_00c6;
		IL_00c6:
		StripPlay stripPlay = (StripPlay)num2;
		bool flag2 = (flag || this.m_X || stripPlay == StripPlay.Playing) && (this.m_A?.IsPlaying ?? false);
		bool flag3 = flag2 && Motion.Enabled;
		this.m_A.A(flag3);
		global::B.I i = this.m_A.A(num, !flag3);
		A(i, flag3);
		if (flag || !this.m_A.Settled)
		{
			this.m_A.A(num, i, flag && flag2, !flag);
			this.m_A.A(By(), this.c.CornerRadius, BZ());
		}
		else if (this.b.Visibility == Visibility.Visible)
		{
			Canvas canvas = this.b;
			Visibility visibility = (this.E.Visibility = Visibility.Collapsed);
			canvas.Visibility = visibility;
		}
		if (this.m_X)
		{
			A(num, timeSpan, i, flag2);
		}
		global::b.S s2 = this.m_A;
		if (s2 != null && (Strip || !s2.MusicSettled))
		{
			s2.A(num, i, stripPlay, StripDim, this.c.ActualWidth);
		}
		if (!this.m_A.Settled || (this.m_X && !this.m_A.Settled))
		{
			return;
		}
		global::b.S? obj = this.m_A;
		if (obj == null || obj.MusicSettled)
		{
			BY();
			if (!flag)
			{
				Canvas canvas2 = this.b;
				Visibility visibility = (this.E.Visibility = Visibility.Collapsed);
				canvas2.Visibility = visibility;
			}
		}
	}

	private void A(global::B.I P_0, bool P_1)
	{
		if (P_0.Fake)
		{
			this.m_I++;
		}
		else
		{
			this.m_h++;
		}
		this.m_i += ((P_0.Beat > 0.0) ? 1 : 0);
		if (++this.m_J >= 1800)
		{
			ICompanionLog? log = Log;
			if (log != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arn());
				defaultInterpolatedStringHandler.AppendFormatted(P_1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arO());
				defaultInterpolatedStringHandler.AppendFormatted(this.m_h);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aro());
				defaultInterpolatedStringHandler.AppendFormatted(this.m_I);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arP());
				defaultInterpolatedStringHandler.AppendFormatted(this.m_i);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
				defaultInterpolatedStringHandler.AppendFormatted(this.m_A.A());
				log.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			this.m_h = (this.m_I = (this.m_i = (this.m_J = 0)));
		}
	}

	private System.Windows.Size By()
	{
		return new System.Windows.Size((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width, (this.c.ActualHeight > 0.0) ? this.c.ActualHeight : this.c.Height);
	}

	private System.Windows.Size BZ()
	{
		return new System.Windows.Size(this.e.Width, this.e.Height);
	}

	private global::b.d Bz()
	{
		System.Windows.Media.Color color = (TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) as SolidColorBrush)?.Color ?? global::b.d.A.Bg;
		System.Windows.Media.Color fill = (TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY()) as SolidColorBrush)?.Color ?? global::b.d.A.Fill2;
		return new global::b.d((0.2126 * (double)(int)color.R + 0.7152 * (double)(int)color.G + 0.0722 * (double)(int)color.B) / 255.0 > 0.5, color, fill);
	}

	private static System.Windows.Media.Brush bA()
	{
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
		linearGradientBrush.MappingMode = BrushMappingMode.Absolute;
		linearGradientBrush.StartPoint = new System.Windows.Point(0.0, 0.0);
		linearGradientBrush.EndPoint = new System.Windows.Point(64.0, 0.0);
		linearGradientBrush.GradientStops.Add(new GradientStop(Colors.Transparent, 0.0));
		linearGradientBrush.GradientStops.Add(new GradientStop(Colors.Transparent, 0.25));
		linearGradientBrush.GradientStops.Add(new GradientStop(Colors.Black, 1.0));
		linearGradientBrush.Freeze();
		return linearGradientBrush;
	}

	internal static double A(IslandView P_0, bool P_1, double P_2)
	{
		bool flag = P_1 && A(P_0);
		if (flag)
		{
			bool flag2 = (((uint)P_0 <= 1u || P_0 == IslandView.Countdown || P_0 == IslandView.Water) ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			return P_2;
		}
		return 230.0;
	}

	internal static double E(int P_0)
	{
		return (double)((P_0 >= 70 && P_0 <= 100 && P_0 % 5 == 0) ? P_0 : 85) / 100.0;
	}

	internal static bool A(IslandView P_0)
	{
		return IslandWindow.A[P_0].H <= PillHeight;
	}

	internal static double a(IslandView P_0, bool P_1, double P_2)
	{
		if (P_1)
		{
			if (!A(P_0))
			{
				return E(85);
			}
			return 0.8421052631578947;
		}
		return P_2;
	}

	internal static (double W, double H, double R) A((double W, double H, double R) dims, bool P_1)
	{
		if (!P_1 || dims.H > PillHeight)
		{
			return dims;
		}
		int num = ((dims.W <= IslandWindow.A[IslandView.Rest].W) ? 10 : 14);
		return (W: dims.W, H: PillHeight, R: (double)num / 0.8421052631578947);
	}

	internal static double b(double P_0)
	{
		if (P_0 <= 14.0)
		{
			return Math.Max(8.0, 8.0 + (P_0 - 10.0) / 2.0);
		}
		return Math.Min(36.0, P_0 - 4.0 * Math.Max(0.0, 1.0 - (P_0 - 14.0) / 10.0));
	}

	internal static double a(double P_0, double P_1)
	{
		return Math.Round(b(P_0 * P_1) / P_1, 1);
	}

	private (double Ms, IEasingFunction Ease) C(double P_0)
	{
		(double, CubicBezierEase) tuple = ((this.m_A == IslandView.PhoneAnswer || this.m_aS || ToolsStripOpen) ? (620.0, Motion.SpringIsland) : ((this.m_aA && P_0 <= PillHeight + 0.5 && this.m_A.H > PillHeight + 0.5) ? (300.0, Motion.Standard) : (480.0, Motion.SpringIsland)));
		return (Ms: tuple.Item1, Ease: tuple.Item2);
	}

	internal static double a(bool P_0, double P_1)
	{
		if (!P_0)
		{
			return 10.0 / P_1;
		}
		return 0.0;
	}

	private void ba()
	{
		this.c.Margin = new Thickness(0.0, a(this.m_aA, this.m_L), 0.0, 0.0);
	}

	private void J(bool P_0)
	{
		double num;
		if (this.m_A != IslandView.Sent || !ToolsNotice)
		{
			IslandView? islandView = this.m_A;
			if (!islandView.HasValue)
			{
				num = (this.m_aA ? 0.8421052631578947 : this.m_L);
			}
			else
			{
				IslandView valueOrDefault = islandView.GetValueOrDefault();
				num = a(valueOrDefault, this.m_aA, this.m_L);
			}
		}
		else
		{
			num = 1.0;
		}
		double num2 = num;
		if (P_0 && Motion.Enabled && Math.Abs(this.b.ScaleX - num2) > 0.001)
		{
			IslandView? islandView = this.m_A;
			double num3;
			if (islandView.HasValue)
			{
				IslandView valueOrDefault2 = islandView.GetValueOrDefault();
				num3 = IslandWindow.A[valueOrDefault2].H;
			}
			else
			{
				num3 = PillHeight;
			}
			var (milliseconds, ease) = C(num3);
			this.b.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(num2, milliseconds, ease));
			this.b.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(num2, milliseconds, ease));
		}
		else
		{
			this.b.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			this.b.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			ScaleTransform scaleTransform = this.b;
			double scaleX = (this.b.ScaleY = num2);
			scaleTransform.ScaleX = scaleX;
		}
	}

	private void bB()
	{
		this.a.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)this.m_A,
				(Transform)this.C
			}
		};
		this.B.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)this.m_a,
				(Transform)this.C
			}
		};
		this.b.Changed += delegate
		{
			bb();
		};
	}

	private void bb()
	{
		if (this.m_aA)
		{
			double num = ((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width);
			if (!(this.c.ActualHeight > 0.0))
			{
				_ = this.c.Height;
			}
			else
			{
				_ = this.c.ActualHeight;
			}
			double num2 = a(ShellRadius, this.b.ScaleX);
			System.Windows.Shapes.Path path = this.a;
			System.Windows.Shapes.Path path2 = this.a;
			System.Windows.Shapes.Path path3 = this.B;
			double num3 = (this.B.Height = num2);
			double num5 = (path3.Width = num3);
			double width = (path2.Height = num5);
			path.Width = width;
			this.m_A.X = (0.0 - (num + num2)) / 2.0;
			this.m_a.X = (num + num2) / 2.0;
		}
	}

	public void A(global::B.d P_0)
	{
		global::B.d d = this.m_A;
		if (d != null)
		{
			d.Changed -= OnNotesChanged;
		}
		this.m_A = P_0;
		this.m_aa = true;
		P_0.Changed += OnNotesChanged;
		cc();
	}

	private void bC()
	{
		this.B.Content = global::a.A.Island_Tab_Notes;
		this.m_A?.C();
	}

	private void OnNotesChanged()
	{
		this.m_aa = true;
		bc();
		if (this.m_A == IslandMode.Expanded)
		{
			cc();
		}
	}

	private void bc()
	{
		global::B.D d = this.m_A?.A(DateTimeOffset.UtcNow);
		ReminderWindow reminderWindow = this.m_A;
		if (reminderWindow != null && reminderWindow.IsOpen)
		{
			if (!reminderWindow.IsClosing)
			{
				if (OtherCardOpen || this.m_A == IslandMode.Hidden)
				{
					reminderWindow.a();
				}
				else if ((object)d == null || d.Id != reminderWindow.NoteId)
				{
					reminderWindow.A();
				}
				else
				{
					reminderWindow.a(d, B(d));
				}
			}
		}
		else if ((object)d != null && !OtherCardOpen && this.m_A != IslandMode.Hidden && base.IsVisible)
		{
			bD().A(d, B(d));
			A(IslandWindow.m_B);
		}
	}

	private ReminderWindow bD()
	{
		if (this.m_A == null)
		{
			this.m_A = new ReminderWindow(new E(this));
			this.m_A.OpenRequested += delegate(string P_0)
			{
				this.m_A.a();
				this.m_A?.a(P_0, DateTimeOffset.UtcNow);
				A(this.m_A?.A(P_0));
			};
			this.m_A.Snoozed += delegate(string P_0)
			{
				this.m_A?.A(P_0, DateTimeOffset.UtcNow);
			};
			this.m_A.Dismissed += delegate(string P_0)
			{
				this.m_A?.a(P_0, DateTimeOffset.UtcNow);
			};
		}
		return this.m_A;
	}

	internal void A(global::B.D? P_0)
	{
		global::B.d d = this.m_A;
		if (d != null)
		{
			this.m_A?.A();
			this.m_A?.A();
			this.m_A?.a();
			this.m_m.Stop();
			if (this.m_A == null)
			{
				this.m_A = new NoteEditor(this);
				this.m_A.Closed += OnNoteClosed;
				this.m_A.PicturesChanged += cc;
				this.a.Content = this.m_A;
			}
			this.m_A.A(d, P_0, ((object)P_0 == null) ? this.m_Y : P_0.FolderId);
			cc();
		}
	}

	private void OnNoteClosed(bool saved)
	{
		if (saved)
		{
			this.m_A = IslandTab.Notes;
			this.m_az = true;
		}
		cc();
		q();
	}

	private void bd()
	{
		global::B.d d = this.m_A;
		if (d != null)
		{
			this.m_aa = false;
			string text = this.A(IslandTab.Notes, d.Folders);
			if (text != null)
			{
				this.m_Y = text;
			}
			if (this.m_Y != null && d.Folders.All((global::C.X P_0) => P_0.Id != this.m_Y))
			{
				this.m_Y = null;
			}
			Dictionary<string, string> A = d.Folders.ToDictionary((global::C.X P_0) => P_0.Id, (global::C.X P_0) => P_0.Name);
			List<global::B.Z> list = (from P_0 in d.Notes
				where this.m_Y == null || P_0.FolderId == this.m_Y
				orderby P_0.UpdatedAt descending
				select P_0).Select(delegate(global::B.D P_0)
			{
				IslandWindow islandWindow = this;
				string folderId = P_0.FolderId;
				string value;
				return islandWindow.A(P_0, (folderId != null && A.TryGetValue(folderId, out value)) ? value : global::a.A.Note_General);
			}).ToList();
			bool isFull = d.IsFull;
			list.Insert(0, isFull ? new global::B.Z(null, global::a.A.Note_Full, global::a.A.A(global::a.A.Note_FullHint, 20), string.Empty, Enabled: false)
			{
				Locked = true
			} : new global::B.Z(null, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arp() + global::a.A.Note_New, string.Empty, string.Empty));
			this.c.ItemsSource = list;
			if (this.m_y != this.m_Y)
			{
				this.m_y = this.m_Y;
				this.A(this.c);
			}
			int count = d.Notes.Count;
			FolderColumn folderColumn = this.a;
			string note_AllNotes = global::a.A.Note_AllNotes;
			Geometry allGlyph = AllGlyph;
			int? maxNotes = global::C.e.MaxNotes;
			string allCount;
			if (maxNotes.HasValue)
			{
				int valueOrDefault = maxNotes.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(count);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dT());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				allCount = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				allCount = count.ToString(CultureInfo.CurrentCulture);
			}
			global::B.S obj = new global::B.S(note_AllNotes, allGlyph, allCount, IslandWindow.A(d.Folders, d.B), this.m_Y, this.m_Y == null)
			{
				AllCountFull = isFull
			};
			maxNotes = global::C.e.MaxNotes;
			(string, string, double, bool)? meter;
			if (maxNotes.HasValue)
			{
				int valueOrDefault2 = maxNotes.GetValueOrDefault();
				string note_OnFree = global::a.A.Note_OnFree;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler2.AppendFormatted(count);
				defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afb());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2);
				meter = (note_OnFree, defaultInterpolatedStringHandler2.ToStringAndClear(), (double)count / (double)valueOrDefault2, isFull);
			}
			else
			{
				meter = null;
			}
			obj.Meter = meter;
			folderColumn.A(obj);
		}
	}

	private global::B.Z A(global::B.D P_0, string P_1)
	{
		List<string> list = new List<string> { P_1 };
		if (P_0.Checklist.Count > 0)
		{
			list.Add(global::a.A.A(global::a.A.Note_Progress, P_0.Checklist.Count((global::B.c c) => c.Done), P_0.Checklist.Count));
		}
		if (P_0.DailyAt.HasValue && P_0.RemindAt.HasValue)
		{
			list.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arQ() + global::a.A.A(global::a.A.Note_Daily, B(P_0)));
		}
		else
		{
			DateTimeOffset? remindAt = P_0.RemindAt;
			if (remindAt.HasValue)
			{
				DateTimeOffset valueOrDefault = remindAt.GetValueOrDefault();
				list.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arQ() + C(valueOrDefault));
			}
		}
		return new global::B.Z(P_0, string.IsNullOrWhiteSpace(P_0.Title) ? global::a.A.Note_Untitled : P_0.Title, a(P_0), string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO(), list));
	}

	private string a(global::B.D P_0)
	{
		if (this.m_A.TryGetValue(P_0.Id, out (DateTimeOffset, string) value) && value.Item1 == P_0.UpdatedAt)
		{
			return value.Item2;
		}
		string text = string.Empty;
		if (!string.IsNullOrWhiteSpace(P_0.Body))
		{
			try
			{
				FlowDocument flowDocument = new FlowDocument();
				TextRange textRange = new TextRange(flowDocument.ContentStart, flowDocument.ContentEnd);
				using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(P_0.Body));
				textRange.Load(stream, System.Windows.DataFormats.Xaml);
				text = d(textRange.Text);
			}
			catch (Exception ex) when (((ex is ArgumentException || ex is XmlException || ex is XamlParseException || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
			}
		}
		this.m_A[P_0.Id] = (P_0.UpdatedAt, text);
		return text;
	}

	private static string B(global::B.D P_0)
	{
		TimeSpan? dailyAt = P_0.DailyAt;
		if (dailyAt.HasValue)
		{
			TimeSpan valueOrDefault = dailyAt.GetValueOrDefault();
			return DateTime.Today.Add(valueOrDefault).ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adw(), CultureInfo.CurrentCulture);
		}
		return C(P_0.RemindAt.Value);
	}

	private static string C(DateTimeOffset P_0)
	{
		DateTimeOffset dateTimeOffset = P_0.ToLocalTime();
		if (!(dateTimeOffset.Date == DateTimeOffset.Now.Date))
		{
			return dateTimeOffset.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arq(), CultureInfo.CurrentCulture);
		}
		return dateTimeOffset.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adw(), CultureInfo.CurrentCulture);
	}

	private void bE()
	{
		A(this.a, IslandTab.Notes);
		this.a.Picked += delegate(string? P_0)
		{
			if (P_0 != this.m_Y)
			{
				this.m_Y = P_0;
				bd();
			}
		};
	}

	private void OnNoteClick(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::B.Z tag, IsEnabled: not false })
		{
			global::B.D note = tag.Note;
			A(((object)note == null) ? null : this.m_A?.A(note.Id));
		}
	}

	private void be()
	{
		this.m_A?.a();
	}

	private void OnOpenersListLoaded(object sender, RoutedEventArgs e)
	{
		this.A.ItemsSource = this.m_A;
		this.A.ApplyTemplate();
		this.m_C = this.A.Template.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRJ(), this.A) as ScrollViewer;
		ScrollViewer A = this.m_C;
		if (A == null)
		{
			return;
		}
		A.ScrollChanged += delegate
		{
			if (A.VerticalOffset <= 4.0 && this.m_j > 0)
			{
				this.m_j = 0;
				this.aF.Visibility = Visibility.Collapsed;
			}
		};
	}

	private void OnOpenersToggle(object sender, RoutedEventArgs e)
	{
		this.m_aB = !this.m_aB;
		if (this.m_aB)
		{
			this.m_H = false;
		}
		j(true);
		bh();
	}

	private void OnOpenersClose(object sender, RoutedEventArgs e)
	{
		bF();
	}

	private void bF()
	{
		this.m_aB = false;
		bh();
		this.aD.Focus();
	}

	private void OnOpenersRetry(object sender, RoutedEventArgs e)
	{
		bf();
	}

	private void OnOpenersToTop(object sender, RoutedEventArgs e)
	{
		this.m_C?.ScrollToVerticalOffset(0.0);
	}

	private async Task bf()
	{
		global::C.s photos = Photos;
		if (photos != null)
		{
			this.m_aC = true;
			bh();
			await photos.a();
			await Task.Delay(IslandWindow.m_l);
			this.m_aC = false;
			bh();
		}
	}

	private bool bG()
	{
		if (!this.m_ac)
		{
			return false;
		}
		if (aA())
		{
			return true;
		}
		if (this.m_aB)
		{
			bF();
		}
		else
		{
			bs();
		}
		return true;
	}

	private void j(bool P_0)
	{
		if (this.m_ac == P_0)
		{
			return;
		}
		this.m_ac = P_0;
		nint handle = new WindowInteropHelper(this).Handle;
		if (handle != IntPtr.Zero)
		{
			global::b.f.b(handle, P_0 || this.m_aN || this.m_Bc || this.m_C);
			if (P_0)
			{
				this.m_A = global::b.f.B();
				Activate();
			}
			else if (global::b.f.B() == handle)
			{
				global::b.f.b(this.m_A);
			}
		}
	}

	private void bg()
	{
		string A = this.m_aF;
		if (A == null)
		{
			return;
		}
		global::C.S s = this.m_A;
		if ((object)s != null && this.v.Visibility == Visibility.Visible)
		{
			FriendInfo friendInfo = s.List.FirstOrDefault((FriendInfo P_0) => P_0.Uid == A);
			bool flag2;
			DateTimeOffset? dateTimeOffset;
			if (A == s.MyUid)
			{
				DateTimeOffset? myStatusAt = s.MyStatusAt;
				bool flag = s.MyPhoto || s.MyVideo;
				flag2 = flag;
				dateTimeOffset = myStatusAt;
			}
			else
			{
				DateTimeOffset? dateTimeOffset2 = friendInfo?.StatusAt;
				bool flag = (((object)friendInfo != null && (friendInfo.Photo || friendInfo.Video)) ? true : false);
				bool flag3 = flag;
				flag2 = flag3;
				dateTimeOffset = dateTimeOffset2;
			}
			if (!(dateTimeOffset == this.m_D && flag2))
			{
				string text = this.b.Text.Trim();
				this.m_D = ((text != null && text.Length > 0) ? text : this.m_A.LastOrDefault()?.Text);
				bH();
			}
		}
	}

	private void bH()
	{
		this.m_m++;
		bq();
		this.m_A?.A();
		this.m_A = null;
		this.c.Source = null;
		this.ah.Visibility = Visibility.Collapsed;
		this.aC.Visibility = Visibility.Collapsed;
		this.m_aB = false;
		this.m_H = false;
		this.b.Text = string.Empty;
		A(this.m_aD, false);
	}

	private void bh()
	{
		bI();
		X();
	}

	private void bI()
	{
		global::C.S s = this.m_A;
		bool flag = this.m_aF != null && this.m_aF == s?.MyUid;
		bool flag2 = this.v.Visibility == Visibility.Visible;
		this.W.Visibility = p(flag && flag2);
		if (!flag || !flag2)
		{
			K(false);
			return;
		}
		bool flag3 = !s.Connected;
		bool flag4 = flag3 && this.m_aC;
		IReadOnlyList<(FriendInfo, DateTimeOffset)> openers = s.Openers;
		int count = openers.Count;
		this.aD.Visibility = p(!flag3 && count > 0);
		this.BN.Visibility = p(!flag3 && count == 0);
		this.K.Visibility = p(flag4);
		this.k.Visibility = p(flag3 && !flag4);
		a(this.K, flag4);
		this.BN.Text = global::a.A.Opened_None;
		this.BO.Text = global::a.A.Opened_Offline;
		this.Bo.Text = global::a.A.Opened_Retry;
		AutomationProperties.SetName(this.ad, global::a.A.Opened_Retry);
		this.Bn.Text = global::a.A.Opened_Loading;
		if (count > 0)
		{
			A(openers);
			string text = openers[0].Item1.Name ?? global::a.A.Friends_Unnamed;
			this.Bm.Text = ((count == 1) ? global::a.A.A(global::a.A.Opened_ByOne, text.Split(' ')[0]) : global::a.A.A(global::a.A.Opened_ByMany, count));
			this.aD.ToolTip = global::a.A.Opened_Tip;
			AutomationProperties.SetName(this.aD, global::a.A.A(this.m_aB ? global::a.A.Opened_HideList : global::a.A.Opened_ShowList, (count == 1) ? global::a.A.A(global::a.A.Opened_ByOne, text) : global::a.A.A(global::a.A.Opened_ByMany, count)));
		}
		this.aD.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, this.m_aB ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRQ());
		DoubleAnimation animation = Motion.To(this.m_aB ? 180 : 0, 250.0);
		this.A.BeginAnimation(RotateTransform.AngleProperty, animation);
		K(this.m_aB && this.BX.Visibility != Visibility.Visible);
		if (this.m_ab)
		{
			this.Bp.Text = global::a.A.Opened_ListTitle;
			this.BQ.Text = (flag3 ? string.Empty : count.ToString(CultureInfo.CurrentCulture));
			this.aE.ToolTip = global::a.A.Opened_CloseTip;
			AutomationProperties.SetName(this.aE, global::a.A.Opened_Close);
			AutomationProperties.SetName(this.A, global::a.A.A(global::a.A.Opened_ListLabel, count));
			this.l.Visibility = p(flag4);
			a(this.l, flag4);
			this.M.Visibility = p(!flag4 && (flag3 || count == 0));
			this.Bq.Text = (flag3 ? global::a.A.Opened_OfflineTitle : global::a.A.Opened_None);
			this.BR.Text = (flag3 ? global::a.A.Opened_OfflineBody : global::a.A.Opened_EmptyBody);
			this.ae.Visibility = p(flag3);
			this.ae.Content = global::a.A.Opened_TryAgain;
			this.A.Visibility = p(!flag3 && count > 0);
			a(openers);
			this.Br.Text = global::a.A.A(global::a.A.Opened_New, this.m_j);
			AutomationProperties.SetName(this.aF, this.Br.Text);
			this.aF.Visibility = p(!flag3 && this.m_j > 0);
		}
	}

	private void A(IReadOnlyList<(FriendInfo Friend, DateTimeOffset At)> rows)
	{
		this.j.Children.Clear();
		foreach (var item2 in rows.Take(3))
		{
			FriendInfo item = item2.Friend;
			Border border = new Border
			{
				Width = 24.0,
				Height = 24.0,
				CornerRadius = new CornerRadius(7.6),
				BorderThickness = new Thickness(2.0),
				Margin = new Thickness((this.j.Children.Count != 0) ? (-10) : 0, 0.0, 0.0, 0.0)
			};
			border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border.Child = new AvatarView
			{
				Avatar = item.Avatar,
				NameText = item.Name,
				Seed = item.Uid,
				Size = 20.0
			};
			this.j.Children.Add(border);
		}
		if (rows.Count > 3)
		{
			Border border2 = new Border
			{
				MinWidth = 24.0,
				Height = 24.0,
				CornerRadius = new CornerRadius(9.0),
				BorderThickness = new Thickness(2.0),
				Margin = new Thickness(-10.0, 0.0, 0.0, 0.0)
			};
			border2.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			border2.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			TextBlock textBlock = new TextBlock
			{
				Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI() + (rows.Count - 3),
				FontSize = 10.5,
				FontWeight = FontWeights.Bold,
				Margin = new Thickness(5.0, 0.0, 5.0, 0.0),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			border2.Child = textBlock;
			this.j.Children.Add(border2);
		}
	}

	private void K(bool P_0)
	{
		if (P_0 == this.m_ab)
		{
			return;
		}
		this.m_ab = P_0;
		this.aI.Visibility = p(P_0);
		if (!P_0)
		{
			this.m_j = 0;
			return;
		}
		this.m_A.Clear();
		this.m_j = 0;
		foreach (var item in this.m_A?.Openers ?? Array.Empty<(FriendInfo, DateTimeOffset)>())
		{
			this.m_A.Add(A(item));
		}
		this.m_C?.ScrollToVerticalOffset(0.0);
		this.C.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(12.0, 0.0, 260.0, Motion.ListIn));
		this.aI.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 260.0, Motion.ListIn));
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Func<bool>)(() => this.A.Focus()));
	}

	private void a(IReadOnlyList<(FriendInfo Friend, DateTimeOffset At)> rows)
	{
		HashSet<string> hashSet = rows.Select<(FriendInfo, DateTimeOffset), string>(((FriendInfo Friend, DateTimeOffset At) r) => r.Friend.Uid).ToHashSet();
		for (int num = this.m_A.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(this.m_A[num].Uid))
			{
				this.m_A.RemoveAt(num);
			}
		}
		HashSet<string> A = this.m_A.Select((OpenerRow P_0) => P_0.Uid).ToHashSet();
		List<(FriendInfo, DateTimeOffset)> list = rows.Where<(FriendInfo, DateTimeOffset)>(((FriendInfo Friend, DateTimeOffset At) r) => !A.Contains(r.Friend.Uid)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num2 = this.m_C?.VerticalOffset ?? 0.0;
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			this.m_A.Insert(0, IslandWindow.A(list[num3]));
		}
		if (num2 > 4.0)
		{
			this.m_C?.ScrollToVerticalOffset(num2 + (double)list.Count * 40.0);
			this.m_j += list.Count;
		}
		else
		{
			if (!Motion.Enabled)
			{
				return;
			}
			this.A.UpdateLayout();
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				if (this.A.ItemContainerGenerator.ContainerFromIndex(num4) is ListBoxItem listBoxItem)
				{
					listBoxItem.BeginAnimation(FrameworkElement.HeightProperty, Motion.FromTo(0.0, 40.0, 220.0, Motion.ListIn));
					listBoxItem.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 220.0, Motion.ListIn));
					listBoxItem.ApplyTemplate();
					(listBoxItem.Template.FindName(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRk(), listBoxItem) as Border)?.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(1.0, 0.0, 1400.0, null, 220.0));
				}
			}
		}
	}

	private static OpenerRow A((FriendInfo Friend, DateTimeOffset At) opener)
	{
		string text = opener.Friend.Name ?? global::a.A.Friends_Unnamed;
		string text2 = ((DateTimeOffset.UtcNow - opener.At < TimeSpan.FromMinutes(1L)) ? global::a.A.Opened_JustNow : global::a.A.A(global::a.A.Opened_Ago, c(opener.At)));
		return new OpenerRow(opener.Friend.Uid, text, opener.Friend.Name, opener.Friend.Avatar, text2, global::a.A.A(global::a.A.Opened_Row, text, text2));
	}

	private static void a(UIElement P_0, bool P_1)
	{
		Motion.WhileVisible(P_0, null, null);
		if (P_1 && Motion.Enabled)
		{
			Motion.WhileVisible(P_0, delegate
			{
				P_0.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(0.5, 1.0, Motion.Ms(1200.0))
				{
					AutoReverse = true,
					RepeatBehavior = RepeatBehavior.Forever,
					EasingFunction = new SineEase
					{
						EasingMode = EasingMode.EaseInOut
					}
				}));
			}, delegate
			{
				P_0.BeginAnimation(UIElement.OpacityProperty, null);
			});
		}
		else
		{
			P_0.BeginAnimation(UIElement.OpacityProperty, null);
		}
	}

	private void B(global::C.S P_0)
	{
		int num = (P_0.Connected ? P_0.Openers.Count : 0);
		this.Z.Visibility = p(num > 0);
		this.aX.Text = ((num > 99) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arR() : num.ToString(CultureInfo.CurrentCulture));
		string text = (P_0.MyVideo ? global::a.A.Video_Yours : global::a.A.Photo_Yours);
		this.t.ToolTip = A((num > 0) ? global::a.A.A(P_0.MyVideo ? global::a.A.Opened_ThumbVideo : global::a.A.Opened_ThumbPhoto, num) : text, P_0);
		AutomationProperties.SetName(this.t, A((num > 0) ? global::a.A.A(global::a.A.Opened_ThumbLabel, text, num) : text, P_0));
	}

	private async Task<bool> A(string? path, string? text, IProgress<double> P_2)
	{
		ShareClient shareClient = this.m_A;
		if (shareClient == null)
		{
			return false;
		}
		SentFile sentFile = ((path == null) ? (await A(shareClient, text ?? string.Empty)).Item1 : (await A(shareClient, path, P_2, null)).Item1);
		if ((object)sentFile == null)
		{
			return false;
		}
		this.m_c?.Invoke(sentFile.Code);
		this.m_B?.Invoke((path == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atU() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atu());
		return true;
	}

	private static Geometry a(string P_0, double P_1)
	{
		System.Windows.Media.Pen pen = new System.Windows.Media.Pen(System.Windows.Media.Brushes.Black, P_1)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		};
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.AddGeometry(Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arr()));
		pathGeometry.AddGeometry(Geometry.Parse(P_0).GetWidenedPathGeometry(pen));
		pathGeometry.Freeze();
		return pathGeometry;
	}

	private static System.Windows.Media.Brush A(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1)
	{
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush(P_0, P_1, new System.Windows.Point(0.0, 0.0), new System.Windows.Point(1.0, 1.0));
		linearGradientBrush.Freeze();
		return linearGradientBrush;
	}

	private void bi()
	{
		bool personalZoneShown = PersonalZoneShown;
		bool personalSignedIn = PersonalSignedIn;
		this.K.Visibility = p(personalZoneShown);
		this.b.Width = (personalZoneShown ? new GridLength(1.0, GridUnitType.Star) : new GridLength(0.0));
		this.g.Data = IslandWindow.m_B;
		this.X.Text = global::a.A.Personal_Title;
		this.x.Text = global::a.A.Personal_Hint;
		this.B.Opacity = (personalSignedIn ? 1.0 : 0.35);
		this.n.Visibility = p(!personalSignedIn);
		this.H.Data = IslandWindow.m_C;
		this.Y.Text = ((DropZoneCount >= 5) ? global::a.A.Personal_SignInShort : global::a.A.Personal_SignIn);
		this.d.StrokeDashArray = (personalSignedIn ? new DoubleCollection { 4.0, 3.0 } : null);
		object obj;
		if (!this.m_aR)
		{
			string text = this.m_aK;
			if (text == null)
			{
				string text2 = this.m_Z;
				obj = ((text2 != null) ? System.IO.Path.GetFileName(text2) : string.Empty);
			}
			else
			{
				obj = System.IO.Path.GetFileName(text);
			}
		}
		else
		{
			obj = global::a.A.Text_Link;
		}
		string text3 = (string)obj;
		AutomationProperties.SetName(this.K, personalSignedIn ? global::a.A.A(global::a.A.Personal_Name, text3) : global::a.A.Personal_NameOut);
		A(this.K, this.m, this.d, this.N, this.g, false, personalZoneShown && personalSignedIn && this.m_aE && !this.m_d && !this.m_ar && !this.m_k);
	}

	private void C(IReadOnlyList<string> P_0)
	{
		int num = ++this.m_k;
		this.m_Z = null;
		this.m_A = null;
		this.m_z = null;
		this.m_aA = null;
		this.m_aF = (this.m_af = false);
		if (P_0 == null || P_0.Count != 1)
		{
			return;
		}
		string text = P_0[0];
		if (File.Exists(text))
		{
			bool num2 = global::A.q.A(text);
			bool flag = !num2 && global::A.o.A(text);
			if (num2 || flag)
			{
				this.m_Z = text;
				this.m_ae = flag;
				this.m_aF = flag && !global::C.e.IsPremium;
				A(text, flag, num);
			}
		}
	}

	private async Task A(string P_0, bool P_1, int P_2)
	{
		try
		{
			if (P_1)
			{
				long length = new FileInfo(P_0).Length;
				global::C.t t = await Task.Run(delegate
				{
					using FileStream fileStream = File.OpenRead(P_0);
					return global::C.U.A(fileStream);
				});
				VideoCheck videoCheck = global::C.U.A(t, length);
				BitmapSource bitmapSource = (((object)t != null) ? (await global::C.U.A(P_0, 120)) : null);
				BitmapSource bitmapSource2 = bitmapSource;
				if (P_2 != this.m_k)
				{
					return;
				}
				this.m_A = bitmapSource2;
				this.m_z = (((object)t == null) ? null : c(t.Seconds));
				this.m_aA = videoCheck switch
				{
					VideoCheck.Bad => global::a.A.Video_Bad, 
					VideoCheck.TooLong => global::a.A.A(global::a.A.Personal_TooLong, c(t.Seconds)), 
					_ => null, 
				};
				this.m_af = videoCheck == VideoCheck.Compress;
			}
			else
			{
				byte[] A = await File.ReadAllBytesAsync(P_0);
				BitmapSource bitmapSource3 = await Task.Run(() => global::C.T.A(A, 120));
				if (P_2 != this.m_k)
				{
					return;
				}
				this.m_A = bitmapSource3;
				string text = System.IO.Path.GetExtension(P_0).ToLowerInvariant();
				bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ee()) ? true : false);
				bool flag2 = flag;
				this.m_aA = ((bitmapSource3 != null) ? null : (flag2 ? global::a.A.Personal_NeedsHeif : global::a.A.Personal_Unreadable));
				this.m_af = A.Length > 10485760;
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException) ? 1 : 0) != 0)
		{
			if (P_2 == this.m_k)
			{
				this.m_aA = (this.m_ae ? global::a.A.Video_Bad : global::a.A.Personal_Unreadable);
			}
		}
		if (P_2 == this.m_k && this.m_at)
		{
			cc();
		}
	}

	private static string c(double P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted((int)P_0 / 60);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
		defaultInterpolatedStringHandler.AppendFormatted((int)P_0 % 60, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void k(bool P_0)
	{
		this.ad.Text = global::a.A.Personal_DropOnOne;
		this.aD.Text = ((this.m_A == PersonalCard.None) ? global::a.A.Personal_DropOnCard : string.Empty);
		bool phoneReady = PhoneReady;
		this.J.Data = IslandWindow.m_b;
		this.aE.Text = global::a.A.Personal_Phone;
		TextBlock textBlock = this.ae;
		object text2;
		if (phoneReady)
		{
			string text = this.m_A?.PhoneName;
			text2 = ((text != null && text.Length > 0) ? global::a.A.A(global::a.A.Personal_PhoneReady, text) : global::a.A.Personal_PhoneReadyAny);
		}
		else
		{
			text2 = global::a.A.Personal_NoPhone;
		}
		textBlock.Text = (string)text2;
		A(this.ae, !phoneReady);
		A(this.q, this.R, this.m_A == PersonalCard.Phone && phoneReady, !phoneReady, false);
		AutomationProperties.SetName(this.q, phoneReady ? global::a.A.Personal_Phone : (global::a.A.Personal_Phone + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Personal_NoPhone));
		bool storyOffered = StoryOffered;
		this.r.Visibility = p(storyOffered);
		if (storyOffered)
		{
			this.af.Text = global::a.A.Personal_Story;
			Ellipse ellipse = this.f;
			ImageSource imageSource = this.m_A;
			ellipse.Fill = ((imageSource != null) ? new ImageBrush(imageSource)
			{
				Stretch = Stretch.UniformToFill
			} : null);
			this.S.Visibility = p(this.m_ae && this.m_z != null);
			this.aF.Text = this.m_z ?? string.Empty;
			this.s.Visibility = p(this.m_aF);
			this.ag.Text = global::a.A.Personal_Upgrade;
			this.aG.Text = (this.m_aF ? global::a.A.Personal_StoryPremium : (this.m_aA ?? (this.m_af ? global::a.A.Personal_Resize : global::a.A.Personal_StorySub)));
			A(this.aG, this.m_aA != null && !this.m_aF);
			A(this.r, this.n, this.m_A == PersonalCard.Story && !StoryLocked, this.m_aA != null && !this.m_aF, this.m_aF);
			AutomationProperties.SetName(this.r, global::a.A.Personal_Story + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + this.aG.Text);
		}
		if (P_0)
		{
			this.g.Visibility = Visibility.Visible;
			A(this.g, 8.0, 400.0);
			A((UIElement)this.q, 0.0);
			A((UIElement)this.r, 60.0);
		}
	}

	private void A(TextBlock P_0, bool P_1)
	{
		if (P_1)
		{
			P_0.Foreground = WhyInk;
			P_0.FontWeight = FontWeights.SemiBold;
		}
		else
		{
			P_0.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			P_0.FontWeight = FontWeights.Normal;
		}
	}

	private void A(Border P_0, FrameworkElement P_1, bool P_2, bool P_3, bool P_4)
	{
		P_1.Opacity = (P_3 ? 0.4 : 1.0);
		if (P_4)
		{
			P_0.BorderBrush = (P_2 ? IslandWindow.m_A : IslandWindow.m_e);
			P_0.Background = IslandWindow.m_F;
		}
		else if (P_2)
		{
			P_0.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
			P_0.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}
		else
		{
			P_0.BorderBrush = System.Windows.Media.Brushes.Transparent;
			P_0.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		}
		if (!(P_0.Tag is bool flag) || flag != P_2)
		{
			P_0.Tag = P_2;
			ScaleTransform scaleTransform = (P_0.RenderTransform as ScaleTransform) ?? (P_0.RenderTransform as TransformGroup)?.Children.OfType<ScaleTransform>().FirstOrDefault();
			if (scaleTransform != null && Motion.Enabled)
			{
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(P_2 ? 1.03 : 1.0, 350.0, Motion.Bounce));
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(P_2 ? 1.03 : 1.0, 350.0, Motion.Bounce));
			}
		}
	}

	private bool B(System.Windows.DragEventArgs P_0)
	{
		PersonalCard personalCard = (A(P_0, this.q) ? PersonalCard.Phone : (A(P_0, this.r) ? PersonalCard.Story : PersonalCard.None));
		if (personalCard != this.m_A)
		{
			this.m_A = personalCard;
			cc();
		}
		return true;
	}

	private void c(IReadOnlyList<string> P_0)
	{
		PersonalCard personalCard = this.m_A;
		this.m_aE = false;
		this.m_A = PersonalCard.None;
		this.m_aK = null;
		string text = P_0.FirstOrDefault((string path) => File.Exists(path) || Directory.Exists(path));
		if (PersonalSignedIn && text != null && personalCard == PersonalCard.Phone && PhoneReady)
		{
			O(text);
		}
		else if (PersonalSignedIn && personalCard == PersonalCard.Story && StoryOffered && this.m_aF)
		{
			cc();
			f();
		}
		else if (PersonalSignedIn && personalCard == PersonalCard.Story && StoryOffered && !StoryLocked && text != null && text == this.m_Z)
		{
			A(text, this.m_ae, this.m_A);
		}
		else
		{
			cc();
			q();
		}
	}

	private bool n(string P_0)
	{
		if (!this.m_ad || !this.m_aE)
		{
			return false;
		}
		PersonalCard personalCard = this.m_A;
		this.m_aE = false;
		this.m_A = PersonalCard.None;
		if (PersonalSignedIn && personalCard == PersonalCard.Phone && PhoneReady)
		{
			o(P_0);
		}
		else
		{
			cc();
			q();
		}
		return true;
	}

	private async Task O(string P_0)
	{
		string text = (Directory.Exists(P_0) ? (global::A.p.A(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ds()) : System.IO.Path.GetFileName(P_0));
		this.m_aK = P_0;
		this.m_av = false;
		this.m_aW = Directory.Exists(P_0);
		this.m_b = global::a.A.A(global::a.A.ToPhone_Sending, text);
		this.m_Q = 0;
		this.m_aw = false;
		this.m_A = (0, 1);
		cc();
		Progress<double> progress = new Progress<double>(delegate(double num)
		{
			this.m_Q = (int)(num * 100.0);
			Cu();
		});
		(SentFile, string) obj = await A(this.m_A, P_0, progress, delegate
		{
			this.m_aW = false;
			this.m_Q = 0;
			Cu();
		});
		SentFile item = obj.Item1;
		string item2 = obj.Item2;
		this.m_aW = false;
		this.m_b = null;
		this.m_aw = true;
		if ((object)item == null)
		{
			Ct().A(text, item2 ?? global::a.A.Upload_Failed);
			return;
		}
		this.m_c?.Invoke(item.Code);
		this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atu());
		A(global::a.A.ToPhone_Sent, global::a.A.ToPhone_SentMeta, 340.0, TimeSpan.FromSeconds(3L));
		N();
		CU();
	}

	private async Task o(string P_0)
	{
		this.m_aK = null;
		this.m_b = global::a.A.A(global::a.A.ToPhone_Sending, a(P_0, 22));
		this.m_Q = 0;
		this.m_aw = false;
		this.m_A = (0, 1);
		cc();
		(SentFile, string) obj = await A(this.m_A, P_0);
		SentFile item = obj.Item1;
		string item2 = obj.Item2;
		this.m_b = null;
		this.m_aw = true;
		if ((object)item == null)
		{
			Ct().A(a(P_0, 20), item2 ?? global::a.A.Upload_Failed);
			return;
		}
		this.m_c?.Invoke(item.Code);
		this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atU());
		A(global::a.A.ToPhone_TextSent, global::a.A.ToPhone_SentMeta, 380.0, TimeSpan.FromSeconds(3L));
		N();
		CU();
	}

	private void A(string P_0, string P_1, double P_2, TimeSpan P_3)
	{
		this.m_H?.Stop();
		this.m_A = StorySent.None;
		DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow + P_3;
		this.m_d = dateTimeOffset;
		this.m_m = P_2;
		this.m_A = (P_0, P_1, dateTimeOffset);
	}

	private async Task A(string P_0, bool P_1, ImageSource? thumb)
	{
		S CS_0024_003C_003E8__locals13 = new S();
		CS_0024_003C_003E8__locals13.A = this;
		CS_0024_003C_003E8__locals13.A = P_0;
		global::C.s photos = Photos;
		if (photos == null)
		{
			cc();
			return;
		}
		this.m_A = (CS_0024_003C_003E8__locals13.A, P_1, thumb);
		this.m_a = thumb;
		this.m_aK = null;
		this.m_aG = true;
		this.m_b = global::a.A.Story_Posting;
		this.m_Q = 0;
		this.m_aw = false;
		this.m_A = (0, 1);
		cc();
		string text = null;
		bool flag = false;
		try
		{
			byte[] thumb2 = global::C.T.A(thumb as BitmapSource);
			if (P_1)
			{
				string text2 = CS_0024_003C_003E8__locals13.A;
				if (new FileInfo(CS_0024_003C_003E8__locals13.A).Length > 52428800)
				{
					global::C.t t = await Task.Run(delegate
					{
						using FileStream fileStream = File.OpenRead(CS_0024_003C_003E8__locals13.A);
						return global::C.U.A(fileStream);
					});
					string tempPath = System.IO.Path.GetTempPath();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atN());
					defaultInterpolatedStringHandler.AppendFormatted(Guid.NewGuid(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ());
					text = System.IO.Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
					bool flag2 = (object)t == null;
					if (!flag2)
					{
						flag2 = !(await global::C.U.A(CS_0024_003C_003E8__locals13.A, text, t, new Progress<double>(delegate(double num)
						{
							CS_0024_003C_003E8__locals13.A(num / 2.0);
						}), CancellationToken.None));
					}
					if (flag2 || new FileInfo(text).Length > 52428800)
					{
						throw new IOException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acF());
					}
					text2 = text;
				}
				await photos.A(text2, thumb2, new Progress<double>(delegate(double num)
				{
					CS_0024_003C_003E8__locals13.A.m_Q = (int)(num * 100.0);
					CS_0024_003C_003E8__locals13.A.Cu();
				}), true);
			}
			else
			{
				byte[] A = await File.ReadAllBytesAsync(CS_0024_003C_003E8__locals13.A);
				if (A.Length > 10485760)
				{
					A = (await Task.Run(() => global::C.T.B(A))) ?? throw new IOException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ary());
				}
				await photos.A(A, thumb2, new Progress<double>(delegate(double num)
				{
					CS_0024_003C_003E8__locals13.A.m_Q = (int)(num * 100.0);
					CS_0024_003C_003E8__locals13.A.Cu();
				}), true);
			}
			flag = true;
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException || ex is IOException || ex is UnauthorizedAccessException || ex is TaskCanceledException) ? 1 : 0) != 0)
		{
			Log?.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atn(), ex);
		}
		finally
		{
			if (text != null)
			{
				try
				{
					File.Delete(text);
				}
				catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
		}
		this.m_aG = false;
		this.m_b = null;
		this.m_aw = true;
		if (flag)
		{
			this.m_B?.Invoke(P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ato() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atO());
			this.A(StorySent.Posted);
			N();
		}
		else
		{
			this.A(StorySent.Failed);
		}
		CU();
	}

	private void A(StorySent P_0)
	{
		var (text, num, timeSpan) = P_0 switch
		{
			StorySent.Posted => (global::a.A.Story_Posted, 290.0, TimeSpan.FromSeconds(5.3)), 
			StorySent.Removed => (global::a.A.Story_Removed, 220.0, TimeSpan.FromSeconds(2.4)), 
			_ => (global::a.A.Story_Failed, 300.0, TimeSpan.FromSeconds(8L)), 
		};
		A(text, string.Empty, num, timeSpan);
		this.m_A = P_0;
		this.m_a = ((P_0 == StorySent.Failed) ? new DateTimeOffset?(this.m_A.Value.Until) : ((DateTimeOffset?)null));
		if (P_0 == StorySent.Posted)
		{
			this.m_L = 5;
			if (this.m_H == null)
			{
				this.m_H = new DispatcherTimer(TimeSpan.FromSeconds(1L), DispatcherPriority.Normal, delegate
				{
					OnUndoTick();
				}, base.Dispatcher);
			}
			this.m_H.Start();
		}
		cc();
	}

	private void OnUndoTick()
	{
		if (--this.m_L > 0 && this.m_A == StorySent.Posted)
		{
			Cu();
			return;
		}
		this.m_H?.Stop();
		if (this.m_A == StorySent.Posted)
		{
			this.m_A = StorySent.None;
			this.m_A = null;
			cc();
			q();
		}
	}

	private void OnStoryUndo(object sender, RoutedEventArgs e)
	{
		bJ();
	}

	private async Task bJ()
	{
		if (this.m_A != StorySent.Posted)
		{
			return;
		}
		global::C.s photos = Photos;
		if (photos != null)
		{
			this.m_H?.Stop();
			this.G.IsEnabled = false;
			bool flag;
			try
			{
				flag = await photos.b();
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException || ex is TaskCanceledException) ? 1 : 0) != 0)
			{
				Log?.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atv(), ex);
				flag = false;
			}
			this.G.IsEnabled = true;
			if (flag)
			{
				this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atW());
				A(StorySent.Removed);
				return;
			}
			this.m_A = StorySent.None;
			this.m_A = null;
			cc();
			q();
		}
	}

	private void OnStoryRetry(object sender, RoutedEventArgs e)
	{
		(string, bool, ImageSource)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(string, bool, ImageSource) valueOrDefault = tuple.GetValueOrDefault();
			(int, int)? tuple2 = this.m_A;
			if (!tuple2.HasValue)
			{
				this.m_A = StorySent.None;
				this.m_A = null;
				A(valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3);
			}
		}
	}

	private void bj()
	{
		this.c.Visibility = p(this.m_aG && this.m_a != null);
		Ellipse ellipse = this.c;
		object fill;
		if (this.m_aG)
		{
			ImageSource imageSource = this.m_a;
			if (imageSource != null)
			{
				fill = new ImageBrush(imageSource)
				{
					Stretch = Stretch.UniformToFill
				};
				goto IL_004f;
			}
		}
		fill = null;
		goto IL_004f;
		IL_00e2:
		object ellipse2;
		object fill2;
		((Shape)ellipse2).Fill = (System.Windows.Media.Brush)fill2;
		bool flag;
		this.e.Visibility = p(flag);
		bool flag2;
		this.G.Visibility = p(flag2);
		StorySent storySent;
		this.g.Visibility = p(storySent == StorySent.Failed);
		this.g.Content = global::a.A.Story_TryAgain;
		if (flag2 && this.m_a != null)
		{
			this.d.Visibility = Visibility.Hidden;
			this.F.Visibility = Visibility.Collapsed;
		}
		else
		{
			this.d.Visibility = Visibility.Visible;
		}
		if (flag)
		{
			this.d.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			this.F.Visibility = Visibility.Collapsed;
		}
		if (flag2)
		{
			this.n.Text = global::a.A.Story_Undo;
			this.O.Text = this.m_L.ToString(CultureInfo.CurrentCulture);
			AutomationProperties.SetName(this.G, global::a.A.A(global::a.A.Story_UndoName, this.m_L));
			this.e.StrokeDashArray = new DoubleCollection { 25.13, 25.13 };
			this.e.BeginAnimation(Shape.StrokeDashOffsetProperty, new DoubleAnimation(25.13 * (1.0 - (double)this.m_L / 5.0), 25.13 * (1.0 - (double)(this.m_L - 1) / 5.0), TimeSpan.FromSeconds(1L)));
		}
		return;
		IL_004f:
		ellipse.Fill = (System.Windows.Media.Brush)fill;
		(string, string, DateTimeOffset)? tuple = this.m_A;
		storySent = ((tuple.HasValue && SentWide.HasValue) ? this.m_A : StorySent.None);
		flag2 = storySent == StorySent.Posted;
		flag = storySent == StorySent.Removed;
		Ellipse ellipse3 = this.E;
		Visibility visibility = (this.g.Visibility = p(flag2 && this.m_a != null));
		ellipse3.Visibility = visibility;
		ellipse2 = this.E;
		if (flag2)
		{
			ImageSource imageSource2 = this.m_a;
			if (imageSource2 != null)
			{
				fill2 = new ImageBrush(imageSource2)
				{
					Stretch = Stretch.UniformToFill
				};
				goto IL_00e2;
			}
		}
		fill2 = null;
		goto IL_00e2;
	}

	private static TimeSpan bK()
	{
		return TimeSpan.FromSeconds(30L);
	}

	private global::b.g bk()
	{
		if (this.m_A == null)
		{
			this.m_A = new global::b.g(bL);
			this.m_A.Touched += K;
			this.m_A.Snapped += k;
			this.m_A.Departed += delegate
			{
				l(true);
			};
			this.m_A.Returning += delegate
			{
				L(true);
			};
			this.m_A.Arrived += delegate
			{
				l(false);
			};
		}
		return this.m_A;
	}

	private global::b.G bL()
	{
		System.Windows.Point point = this.c.PointToScreen(new System.Windows.Point(0.0, 0.0));
		System.Windows.Point point2 = this.c.PointToScreen(new System.Windows.Point(this.c.ActualWidth, this.c.ActualHeight));
		double num = Math.Min(ShellRadius, this.c.ActualHeight / 2.0);
		var (num2, num3, _) = this.m_A;
		return new global::b.G(Morphing: Math.Abs(this.c.Width - num2) > 0.5 || Math.Abs(this.c.Height - num3) > 0.5, Bounds: new Rect(point, point2), CornerRadius: num * Scale * VisualTreeHelper.GetDpi(this.c).DpiScaleX, Size: Scale);
	}

	private void L(bool P_0)
	{
		if (this.m_aH == P_0)
		{
			return;
		}
		this.m_aH = P_0;
		base.Dispatcher.BeginInvoke(DispatcherPriority.Render, (Action)delegate
		{
			if (this.m_A != IslandMode.Hidden)
			{
				cc();
			}
		});
	}

	private void l(bool P_0)
	{
		if (!P_0)
		{
			this.m_aH = false;
		}
		if (this.m_ag == P_0)
		{
			return;
		}
		this.m_ag = P_0;
		base.Dispatcher.BeginInvoke(DispatcherPriority.Render, (Action)delegate
		{
			if (this.m_A != IslandMode.Hidden)
			{
				cc();
			}
			if (!P_0)
			{
				PetView[] array = new PetView[4] { this.A, this.a, this.C, this.b };
				for (int i = 0; i < array.Length; i++)
				{
					array[i].BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(220L)));
				}
			}
		});
	}

	private void bl()
	{
		this.m_Z = false;
		if (!this.m_E || this.m_A == IslandMode.Hidden || !base.IsVisible || this.m_BF)
		{
			this.m_A?.a();
			return;
		}
		bool flag = (object)this.m_A != null && this.m_A.Sessions.Count == 0 && this.m_A.Pending.Count == 0;
		PetGoal petGoal;
		if (A(this.m_A, this.m_BE, false, AgentWorking))
		{
			petGoal = PetGoal.Docked;
		}
		else if (this.m_aI && !this.m_aA && (this.m_A == IslandMode.Music || (this.m_A == IslandMode.Expanded && flag && !MusicListening)))
		{
			petGoal = PetGoal.Beside;
		}
		else
		{
			if (this.m_ah && this.m_A == IslandMode.Bar)
			{
				DateTimeOffset? dateTimeOffset = this.m_E;
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
					if (DateTimeOffset.UtcNow - valueOrDefault >= IslandWindow.m_M)
					{
						petGoal = PetGoal.Roam;
						goto IL_0102;
					}
				}
			}
			petGoal = PetGoal.Docked;
		}
		goto IL_0102;
		IL_0102:
		this.m_Z = petGoal == PetGoal.Beside;
		if (petGoal != PetGoal.Docked || this.m_A != null)
		{
			bk().A(petGoal);
		}
	}

	private void bM()
	{
		this.m_A?.a();
		this.m_E = null;
	}

	private void b(IslandMode P_0)
	{
		this.m_E = ((P_0 == IslandMode.Bar) ? new DateTimeOffset?(DateTimeOffset.UtcNow) : ((DateTimeOffset?)null));
	}

	private void A(AgentSession? P_0)
	{
		int livePhoneCount = LivePhoneCount;
		this.a.Width = ((livePhoneCount > 0) ? 330 : 290);
		this.d.Visibility = p(livePhoneCount > 0);
		Border border = this.D;
		PhoneAgentInfo phoneAgentInfo = P_0?.Phone;
		border.Visibility = p((object)phoneAgentInfo != null && phoneAgentInfo.End == null);
		this.D.ToolTip = global::a.A.PhoneAgent_Badge;
		this.b.Text = livePhoneCount.ToString(CultureInfo.CurrentCulture);
		if (livePhoneCount > 0)
		{
			this.C.Text = global::a.A.A(global::a.A.Island_Sessions, this.m_A.Sessions.Count);
			this.C.Visibility = Visibility.Visible;
			AutomationProperties.SetName(this.a, global::a.A.Island_State_Working + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + this.C.Text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.A(global::a.A.PhoneAgent_Count, livePhoneCount));
		}
	}

	private void A(AgentSession? session, PendingPermission P_1)
	{
		PhoneAgentInfo phoneAgentInfo = session?.Phone;
		this.i.Height = (((object)phoneAgentInfo == null) ? 236 : 200);
		Border border = this.T;
		Border border2 = this.t;
		Visibility visibility = (this.aM.Visibility = p((object)phoneAgentInfo != null));
		Visibility visibility3 = (border2.Visibility = visibility);
		border.Visibility = visibility3;
		this.al.Text = global::a.A.A(global::a.A.PhoneAgent_Opened, phoneAgentInfo?.Kind ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		this.aM.Text = global::a.A.A(global::a.A.PhoneAgent_Also, phoneAgentInfo?.Kind ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		if ((object)phoneAgentInfo != null)
		{
			this.aK.Text = P_1.ReceivedAt.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adw(), CultureInfo.CurrentCulture);
		}
		this.k.Visibility = p((object)phoneAgentInfo == null);
	}

	private void bm()
	{
		List<global::b.B> A = (from P_0 in this.m_A.Sessions.Where((AgentSession P_0) => (object)P_0.Phone == null).Take(8).Concat(this.m_A.Sessions.Where(delegate(AgentSession P_0)
			{
				PhoneAgentInfo phone = P_0.Phone;
				return (object)phone != null && phone.End == null;
			}))
			orderby P_0.UpdatedAt descending
			select P_0).Select(a).ToList();
		global::b.B[] array = this.m_A.Values.Where(delegate(global::b.B P_0)
		{
			U u = new U();
			u.A = P_0;
			return A.All(u.A);
		}).ToArray();
		foreach (global::b.B b in array)
		{
			if (this.m_C.Add(b.Session.Id))
			{
				P(b.Session.Id);
			}
		}
		foreach (global::b.B item in A.Where((global::b.B P_0) => P_0.IsPhone))
		{
			this.m_A[item.Session.Id] = item;
		}
		A.AddRange(this.m_A.Values.Where((global::b.B P_0) => this.m_C.Contains(P_0.Session.Id)).Select(delegate(global::b.B P_0)
		{
			global::b.B obj = P_0.A();
			obj.Leaving = true;
			return obj;
		}));
		if (A.All((global::b.B P_0) => P_0.Session.Id != this.m_aa || P_0.Leaving))
		{
			this.m_aa = null;
		}
		this.b.ItemsSource = A.OrderByDescending((global::b.B P_0) => P_0.Session.UpdatedAt).Select(delegate(global::b.B P_0)
		{
			global::b.B obj = P_0.A();
			obj.Confirm = P_0.Session.Id == this.m_aa;
			return obj;
		}).ToList();
	}

	private async Task P(string P_0)
	{
		await Task.Delay(240);
		this.m_A.Remove(P_0);
		this.m_C.Remove(P_0);
		if (!this.m_BC)
		{
			cg();
		}
	}

	private void OnPhoneStopAsk(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::b.B tag })
		{
			this.m_aa = tag.Session.Id;
			cg();
			P(true);
			Focus();
		}
		e.Handled = true;
	}

	private void bN()
	{
		this.m_aa = null;
		cg();
		P(false);
	}

	private void OnPhoneStopCancel(object sender, RoutedEventArgs e)
	{
		bN();
		e.Handled = true;
	}

	private void OnPhoneStopConfirm(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::b.B tag })
		{
			bN();
			this.m_D?.Invoke(tag.Session.Id);
		}
		e.Handled = true;
	}

	private void OnPhoneDeactivated(object? sender, EventArgs e)
	{
		if (this.m_aa != null)
		{
			bN();
		}
	}

	private void OnPhoneOutsidePress(object sender, MouseButtonEventArgs e)
	{
		if (this.m_aa == null)
		{
			return;
		}
		for (DependencyObject dependencyObject = e.OriginalSource as DependencyObject; dependencyObject != null; dependencyObject = ((dependencyObject is FrameworkContentElement frameworkContentElement) ? frameworkContentElement.Parent : VisualTreeHelper.GetParent(dependencyObject)))
		{
			if (dependencyObject is Border border && border.Name == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arS())
			{
				return;
			}
		}
		bN();
	}

	public void A(PendingPermission P_0, string P_1, string P_2, PermissionReply P_3)
	{
		string text = ((P_3.Answers != null) ? global::a.A.Island_PhoneAnswered : ((P_3.Decision == PermissionDecision.Allow) ? global::a.A.Island_PhoneAllowed : global::a.A.Island_PhoneDenied));
		this.e.Text = global::a.A.A(text, string.IsNullOrEmpty(P_2) ? global::a.A.Island_Phone : P_2);
		TextBlock textBlock = this.E;
		string text2 = ((P_1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ars() : ((!(P_1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.art() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arT()));
		textBlock.Text = text2;
		Border border = this.E;
		System.Windows.Media.Brush background = ((P_1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()) ? IslandWindow.m_j : ((!(P_1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 119, 87)) : AgentLogo.a));
		border.Background = background;
		this.a.Fill = ((P_3.Decision == PermissionDecision.Deny) ? IslandWindow.m_L : IslandWindow.m_k);
		this.b.Data = Geometry.Parse((P_3.Decision == PermissionDecision.Deny) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aru() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arU());
		this.m_aB = w(P_1) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + this.e.Text;
		AutomationProperties.SetName(this.b, this.m_aB);
		AutomationProperties.SetName(this.e, this.m_aB);
		this.m_az = false;
		this.m_M.Stop();
		this.m_d = DateTimeOffset.UtcNow.AddMilliseconds(3020.0);
		this.m_h?.Stop();
		this.m_h = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(3020L)
		};
		this.m_h.Tick += delegate
		{
			this.m_h.Stop();
			this.m_d = default(DateTimeOffset);
			this.m_az = false;
			this.m_M.Stop();
			cc();
		};
		this.m_h.Start();
		cc();
		(UIElementAutomationPeer.FromElement(this.e) ?? UIElementAutomationPeer.CreatePeerForElement(this.e))?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
	}

	private void OnFriendsPhotoButton(object sender, RoutedEventArgs e)
	{
		if (this.m_ai)
		{
			bO();
		}
		else
		{
			bn();
		}
	}

	internal void bn()
	{
		this.m_ai = true;
		this.m_A = null;
		this.m_ae = null;
		global::C.S s = this.m_A;
		this.m_A = (((object)s != null && !s.Connected) ? PhotoTrouble.Offline : PhotoTrouble.None);
		bp();
		bo();
	}

	private void bO()
	{
		this.m_ai = false;
		this.m_A = null;
		this.m_I?.Stop();
		bp();
	}

	private void OnPhotoPaneClose(object sender, RoutedEventArgs e)
	{
		bO();
	}

	private void OnPhotoNewCode(object sender, RoutedEventArgs e)
	{
		bo();
	}

	private async Task bo()
	{
		global::C.s photos = Photos;
		if (photos == null)
		{
			return;
		}
		this.m_A = null;
		this.m_A = QrState.Wait;
		this.m_l = 0;
		this.C.Source = null;
		bp();
		try
		{
			PhotoCode photoCode = await photos.B();
			if (!this.m_ai)
			{
				return;
			}
			this.m_A = photoCode;
			this.C.Source = global::a.k.A(photoCode.Url.AbsoluteUri, true);
			if (this.m_I == null)
			{
				this.m_I = new DispatcherTimer(TimeSpan.FromSeconds(1L), DispatcherPriority.Normal, delegate
				{
					OnQrTick();
				}, base.Dispatcher);
			}
			this.m_I.Start();
		}
		catch (FriendsException ex) when (ex.Error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atl())
		{
			this.m_aJ = true;
		}
		catch (Exception ex2) when (((ex2 is FriendsException || ex2 is ShareException || ex2 is HttpRequestException) ? 1 : 0) != 0)
		{
			this.m_A = QrState.Expired;
			this.m_A = PhotoTrouble.Offline;
		}
		bp();
	}

	private void OnQrTick()
	{
		PhotoCode photoCode = this.m_A;
		bool flag = (object)photoCode != null;
		if (flag)
		{
			QrState qrState = this.m_A;
			bool flag2 = (uint)qrState <= 1u;
			flag = flag2;
		}
		if (flag && photoCode.ExpiresAt <= DateTimeOffset.UtcNow)
		{
			this.m_A = QrState.Expired;
		}
		if (!this.m_ai || this.m_A == QrState.Expired)
		{
			this.m_I?.Stop();
		}
		bp();
	}

	public void OnPhotoCode(PhotoCodeProgress progress)
	{
		if (!this.m_ai || (object)this.m_A == null)
		{
			return;
		}
		string state = progress.State;
		if (!(state == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arV()))
		{
			if (!(state == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arv()))
			{
				if (state == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arW())
				{
					this.m_B = null;
					this.m_aK = false;
					this.m_b = null;
					this.m_ak = false;
					bO();
					this.m_f = (this.m_aj ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arX() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arw());
					A(StatusPost.Posted);
					return;
				}
			}
			else
			{
				this.m_A = QrState.Uploading;
				this.m_l = progress.Progress ?? this.m_l;
				this.m_aj = progress.Video;
			}
		}
		else
		{
			this.m_A = QrState.Scanned;
		}
		bp();
	}

	private void OnPhotoChoosePc(object sender, RoutedEventArgs e)
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = global::a.A.Photo_Choose,
			CheckFileExists = true,
			Filter = global::a.A.Video_Filter + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arx()
		};
		if (openFileDialog.ShowDialog() == true)
		{
			p(openFileDialog.FileName);
		}
	}

	private void OnPhotoAnother(object sender, RoutedEventArgs e)
	{
		this.m_A = null;
		this.m_A = PhotoTrouble.None;
		bp();
	}

	private void OnPhotoDragOver(object sender, System.Windows.DragEventArgs e)
	{
		e.Effects = ((a(e.Data).Count > 0 && this.m_ae == null) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
		e.Handled = true;
	}

	private void OnPhotoDrop(object sender, System.Windows.DragEventArgs e)
	{
		e.Handled = true;
		if (this.m_ae == null)
		{
			IReadOnlyList<string> readOnlyList = a(e.Data);
			if (readOnlyList != null && readOnlyList.Count >= 1)
			{
				string text = readOnlyList[0];
				p(text);
			}
		}
	}

	internal void p(string P_0)
	{
		byte[] array = new byte[16];
		long num = 0L;
		try
		{
			using FileStream fileStream = File.OpenRead(P_0);
			num = fileStream.Length;
			array = array[..fileStream.Read(array)];
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			array = Array.Empty<byte>();
		}
		if (global::C.U.A(array) || ((ReadOnlySpan<string>)IslandWindow.m_A).Contains(System.IO.Path.GetExtension(P_0).ToLowerInvariant()))
		{
			A(P_0, num);
			return;
		}
		byte[] array2;
		try
		{
			if (new FileInfo(P_0).Length > 209715200)
			{
				throw new IOException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arY());
			}
			array2 = File.ReadAllBytes(P_0);
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			array2 = Array.Empty<byte>();
		}
		if (!global::C.T.A((ReadOnlySpan<byte>)array2))
		{
			this.m_A = null;
			this.m_A = PhotoTrouble.Bad;
			bp();
		}
		else
		{
			this.m_A = new G(System.IO.Path.GetFileName(P_0), P_0, array2.Length, array2, null)
			{
				Preview = A(array2, 300)
			};
			this.m_A = PhotoTrouble.None;
			bp();
		}
	}

	private void A(string P_0, long P_1)
	{
		this.m_A = null;
		if (!Premium)
		{
			this.m_A = PhotoTrouble.Premium;
			bp();
			return;
		}
		global::C.t t = null;
		try
		{
			using FileStream fileStream = File.OpenRead(P_0);
			t = global::C.U.A(fileStream);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			t = null;
		}
		switch (global::C.U.A(t, P_1))
		{
		case VideoCheck.TooLong:
			this.m_aE = D(t.Seconds);
			this.m_A = PhotoTrouble.TooLong;
			break;
		case VideoCheck.Bad:
			this.m_A = PhotoTrouble.BadVideo;
			break;
		default:
			this.m_A = PhotoTrouble.None;
			this.m_A = new G(System.IO.Path.GetFileName(P_0), P_0, P_1, null, t);
			A(this.m_A);
			break;
		}
		bp();
	}

	private async Task A(G P_0)
	{
		BitmapSource preview = await global::C.U.A(P_0.Path, 300);
		if (this.m_A == P_0)
		{
			P_0.Preview = preview;
			bp();
		}
	}

	private static string D(double P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted((int)P_0 / 60);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
		defaultInterpolatedStringHandler.AppendFormatted((int)P_0 % 60, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void OnPhotoGetPremium(object sender, RoutedEventArgs e)
	{
		this.m_a?.Invoke();
	}

	private static ImageSource? A(byte[] P_0, int P_1)
	{
		return global::C.T.A(P_0, P_1);
	}

	private void OnPhotoPost(object sender, RoutedEventArgs e)
	{
		bP();
	}

	internal async Task bP()
	{
		G g = this.m_A;
		if ((object)g == null)
		{
			return;
		}
		global::C.s photos = Photos;
		if (photos == null || this.m_ae != null)
		{
			return;
		}
		global::C.t video = g.Video;
		if ((object)video != null)
		{
			await this.A(g, video, photos);
			return;
		}
		byte[] A = g.Bytes;
		this.m_A = PhotoTrouble.None;
		if (A.Length > 10485760)
		{
			this.m_ae = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ary();
			this.m_M = 0;
			bp();
			byte[] array = await Task.Run(() => global::C.T.B(A));
			if (array == null)
			{
				this.m_ae = null;
				this.m_A = PhotoTrouble.Bad;
				bp();
				return;
			}
			A = array;
		}
		this.m_ae = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atm();
		this.m_M = 0;
		bp();
		try
		{
			await photos.A(A, global::C.T.A(g.Preview as BitmapSource), new Progress<double>(delegate(double P_0)
			{
				this.m_M = (int)(P_0 * 100.0);
				bp();
			}));
			this.m_B = IslandWindow.A(A, 52);
			this.m_aK = true;
			this.m_ae = null;
			bO();
			this.m_f = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arw();
			this.A(StatusPost.Posted);
			return;
		}
		catch (FriendsException ex)
		{
			string error = ex.Error;
			PhotoTrouble photoTrouble = ((error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atl()) ? PhotoTrouble.Limit : ((!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTT()) && !(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQw())) ? PhotoTrouble.Offline : PhotoTrouble.Bad));
			this.m_A = photoTrouble;
		}
		catch (Exception ex2) when (((ex2 is ShareException || ex2 is HttpRequestException) ? 1 : 0) != 0)
		{
			this.m_A = PhotoTrouble.Offline;
		}
		this.m_ae = null;
		bp();
	}

	private async Task A(G P_0, global::C.t P_1, global::C.s P_2)
	{
		string text = P_0.Path;
		string text2 = null;
		this.m_A = PhotoTrouble.None;
		try
		{
			if (P_0.Length > 52428800)
			{
				this.m_ae = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acF();
				this.m_M = 0;
				bp();
				string tempPath = System.IO.Path.GetTempPath();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atN());
				defaultInterpolatedStringHandler.AppendFormatted(Guid.NewGuid(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ());
				text2 = System.IO.Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
				if (!(await global::C.U.A(text, text2, P_1, new Progress<double>(delegate(double num)
				{
					this.m_M = (int)(num * 100.0);
					bp();
				}), CancellationToken.None)) || new FileInfo(text2).Length > 52428800)
				{
					this.m_A = PhotoTrouble.BadVideo;
					return;
				}
				text = text2;
			}
			this.m_ae = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atm();
			this.m_M = 0;
			bp();
			await P_2.A(text, global::C.T.A(P_0.Preview as BitmapSource), new Progress<double>(delegate(double num)
			{
				this.m_M = (int)(num * 100.0);
				bp();
			}));
			this.m_b = P_0.Preview;
			this.m_ak = true;
			this.m_ae = null;
			bO();
			this.m_f = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arX();
			A(StatusPost.Posted);
		}
		catch (FriendsException ex)
		{
			string error = ex.Error;
			PhotoTrouble photoTrouble = ((error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTS()) ? PhotoTrouble.Premium : ((error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atP()) ? PhotoTrouble.TooLong : ((!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atp()) && !(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQw())) ? PhotoTrouble.Offline : PhotoTrouble.BadVideo)));
			this.m_A = photoTrouble;
		}
		catch (Exception ex2) when (((ex2 is ShareException || ex2 is HttpRequestException || ex2 is IOException) ? 1 : 0) != 0)
		{
			this.m_A = PhotoTrouble.Offline;
		}
		finally
		{
			if (text2 != null)
			{
				Q(text2);
			}
			if (this.m_ae != null)
			{
				this.m_ae = null;
				bp();
			}
		}
	}

	private static void Q(string P_0)
	{
		try
		{
			File.Delete(P_0);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}

	private void bp()
	{
		this.m.Visibility = p(this.m_ai);
		this.N.Visibility = p(!this.m_ai);
		this.U.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, this.m_ai ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRQ());
		this.U.ToolTip = global::a.A.Photo_Post;
		AutomationProperties.SetName(this.U, global::a.A.Photo_Post);
		AutomationProperties.SetItemStatus(this.U, this.m_ai ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ce() : string.Empty);
		if (!this.m_ai)
		{
			return;
		}
		string text = (this.m_A?.MyName ?? global::a.A.Friends_Unnamed).Split(' ')[0];
		this.aZ.Text = global::a.A.Photo_PaneTitle;
		this.az.Text = global::a.A.Photo_PaneBody;
		this.az.ToolTip = global::a.A.A(global::a.A.Video_PaneTip, text);
		this.w.ToolTip = global::a.A.Photo_Close;
		AutomationProperties.SetName(this.w, global::a.A.Photo_Close);
		bool flag = this.m_aJ;
		if (flag)
		{
			PhotoTrouble photoTrouble = this.m_A;
			bool flag2 = ((photoTrouble == PhotoTrouble.None || photoTrouble == PhotoTrouble.Offline) ? true : false);
			flag = flag2;
		}
		PhotoTrouble photoTrouble2 = (flag ? PhotoTrouble.Limit : this.m_A);
		this.z.Visibility = p(photoTrouble2 != PhotoTrouble.None);
		TextBlock textBlock = this.BA;
		textBlock.Text = photoTrouble2 switch
		{
			PhotoTrouble.Limit => Premium ? global::a.A.Video_Limit : global::a.A.Photo_Limit, 
			PhotoTrouble.Bad => global::a.A.Photo_Bad, 
			PhotoTrouble.Premium => global::a.A.Video_Premium, 
			PhotoTrouble.TooLong => global::a.A.A(global::a.A.Video_TooLong, this.m_aE), 
			PhotoTrouble.BadVideo => global::a.A.Video_Bad, 
			_ => global::a.A.Photo_Offline, 
		};
		bool flag3 = photoTrouble2 == PhotoTrouble.Limit;
		bool flag4 = photoTrouble2 == PhotoTrouble.Premium;
		this.z.Background = (flag4 ? ((System.Windows.Media.Brush)new LinearGradientBrush(System.Windows.Media.Color.FromArgb(56, 243, 207, 122), System.Windows.Media.Color.FromArgb(36, 217, 164, 65), 45.0)) : ((System.Windows.Media.Brush)new SolidColorBrush(flag3 ? System.Windows.Media.Color.FromArgb(41, byte.MaxValue, 159, 10) : System.Windows.Media.Color.FromArgb(36, byte.MaxValue, 69, 58))));
		this.BA.SetResourceReference(TextBlock.ForegroundProperty, flag4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV() : (flag3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa()));
		this.X.Visibility = p(flag4);
		this.X.Content = global::a.A.Bm_GetPremium;
		this.s.Visibility = p((object)this.m_A == null);
		this.T.Visibility = p((object)this.m_A != null);
		this.x.IsEnabled = !this.m_aJ || Premium;
		this.Ba.Text = global::a.A.Photo_ChoosePc;
		this.BB.Text = global::a.A.Photo_DropHint + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq() + global::a.A.Photo_Formats;
		this.x.ToolTip = global::a.A.Video_FormatsTip;
		this.aA.Visibility = p(!Premium && photoTrouble2 == PhotoTrouble.None);
		this.Bb.Text = global::a.A.Video_Pill;
		AutomationProperties.SetName(this.x, global::a.A.Photo_ChoosePc);
		bQ();
		G g = this.m_A;
		if ((object)g != null)
		{
			global::C.t video = g.Video;
			Border border = this.ad;
			ImageSource preview = g.Preview;
			border.Background = ((preview != null) ? new ImageBrush(preview)
			{
				Stretch = Stretch.UniformToFill
			} : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu())));
			AutomationProperties.SetName(this.ad, ((object)video == null) ? global::a.A.Photo_Picked : global::a.A.Video_Picked);
			this.aE.Visibility = p((object)video != null);
			this.ae.Visibility = p((object)video != null);
			this.Be.Text = (((object)video == null) ? string.Empty : D(video.Seconds));
			this.BF.Text = g.Name;
			double value = (double)g.Length / 1024.0 / 1024.0;
			TextBlock textBlock2 = this.Bf;
			string text2;
			if ((object)video != null)
			{
				string obj = ((g.Length > 52428800) ? global::a.A.Video_SizeBig : global::a.A.Video_SizeSmall);
				object[] obj2 = new object[3]
				{
					D(video.Seconds),
					null,
					null
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted(value, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCN());
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDF());
				obj2[1] = defaultInterpolatedStringHandler.ToStringAndClear();
				obj2[2] = video.Label;
				text2 = global::a.A.A(obj, obj2);
			}
			else
			{
				string obj3 = ((g.Length > 10485760) ? global::a.A.Photo_SizeBig : global::a.A.Photo_SizeSmall);
				object[] array = new object[1];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(value, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFK());
				defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDF());
				array[0] = defaultInterpolatedStringHandler2.ToStringAndClear();
				text2 = global::a.A.A(obj3, array);
			}
			textBlock2.Text = text2;
			global::C.S s = this.m_A;
			flag = (((object)s != null && (s.MyPhoto || s.MyVideo)) ? true : false);
			bool num = flag;
			int num2 = (num ? this.m_A.Openers.Count : 0);
			int num3 = ((num && this.m_A.Connected) ? this.m_A.Comments.Count : 0);
			string text3 = ((num3 == 1) ? global::a.A.Comments_One : global::a.A.A(global::a.A.Comments_Many, num3));
			bool flag5 = this.m_A?.MyVideo ?? false;
			this.BG.Visibility = p(num2 > 0 || num3 > 0);
			this.BG.Text = ((num3 == 0) ? global::a.A.A(flag5 ? global::a.A.Opened_ClearVideo : global::a.A.Opened_ClearPhoto, num2) : ((num2 == 0) ? global::a.A.A(flag5 ? global::a.A.Comments_ClearVideoOnly : global::a.A.Comments_ClearPhotoOnly, text3) : global::a.A.A(flag5 ? global::a.A.Comments_ClearVideo : global::a.A.Comments_ClearPhoto, text3, num2)));
			this.h.Visibility = p(this.m_ae != null);
			this.I.Visibility = p(this.m_ae == null);
			textBlock = this.Bg;
			string text4 = this.m_ae;
			string text5 = ((text4 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ary()) ? global::a.A.Photo_Compressing : ((!(text4 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acF())) ? global::a.A.A(global::a.A.Photo_Posting, this.m_M) : global::a.A.A(global::a.A.Video_Compressing, this.m_M)));
			textBlock.Text = text5;
			this.aF.Width = ((this.m_ae == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ary()) ? 0.0 : ((double)Math.Clamp(this.m_M, 0, 100) / 100.0 * Math.Max(0.0, this.h.ActualWidth)));
			this.y.Content = global::a.A.Photo_Another;
			this.Z.Content = (((object)video == null) ? global::a.A.Photo_PostPhoto : global::a.A.Video_PostVideo);
			this.Z.IsEnabled = (object)video != null || !this.m_aJ;
		}
	}

	private void bQ()
	{
		bool flag = this.m_aJ && !Premium;
		this.ab.Visibility = p(flag);
		this.Bc.Text = global::a.A.Photo_NoCode;
		this.aa.Visibility = p(!flag);
		AutomationProperties.SetName(this.aa, Premium ? global::a.A.Video_QrLabel : global::a.A.Photo_QrLabel);
		bool flag2 = this.m_A != QrState.Wait || (object)this.m_A == null;
		this.C.Opacity = (flag2 ? 0.35 : 1.0);
		this.aB.Visibility = p(!flag && this.m_A != QrState.Wait);
		TextBlock textBlock = this.BC;
		textBlock.Text = this.m_A switch
		{
			QrState.Scanned => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arZ() + global::a.A.Photo_Scanned, 
			QrState.Uploading => global::a.A.Photo_Uploading, 
			_ => global::a.A.Photo_Expired, 
		};
		textBlock = this.BD;
		TextBlock textBlock2 = this.Bd;
		if (!flag)
		{
			(textBlock.Text, textBlock2.Text) = this.m_A switch
			{
				QrState.Scanned => (global::a.A.Photo_QrScannedTitle, Premium ? global::a.A.Video_QrScannedBody : global::a.A.Photo_QrScannedBody), 
				QrState.Uploading => (this.m_aj ? global::a.A.Video_QrUploadTitle : global::a.A.Photo_QrUploadTitle, global::a.A.Photo_QrUploadBody), 
				QrState.Expired => (global::a.A.Photo_QrExpiredTitle, global::a.A.Photo_QrExpiredBody), 
				_ => (global::a.A.Photo_QrWaitTitle, (!Premium) ? global::a.A.Photo_QrWaitBody : (this.m_aJ ? global::a.A.Video_QrWaitBodyOnly : global::a.A.Video_QrWaitBody)), 
			};
		}
		else
		{
			string photo_QrLimitTitle = global::a.A.Photo_QrLimitTitle;
			string photo_QrLimitBody = global::a.A.Photo_QrLimitBody;
			textBlock.Text = photo_QrLimitTitle;
			textBlock2.Text = photo_QrLimitBody;
		}
		bool flag3 = !flag && (object)this.m_A != null;
		if (flag3)
		{
			QrState qrState = this.m_A;
			bool flag4 = (uint)qrState <= 1u;
			flag3 = flag4;
		}
		bool flag5 = flag3;
		this.aC.Visibility = p(flag5);
		PhotoCode photoCode = this.m_A;
		if ((object)photoCode != null)
		{
			int num = Math.Max(0, (int)Math.Ceiling((photoCode.ExpiresAt - DateTimeOffset.UtcNow).TotalSeconds));
			TextBlock textBlock3 = this.BE;
			string photo_Left = global::a.A.Photo_Left;
			object[] array = new object[1];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num / 60);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
			defaultInterpolatedStringHandler.AppendFormatted(num % 60, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
			array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
			textBlock3.Text = global::a.A.A(photo_Left, array);
			bool flag6 = num <= 30;
			this.aC.Background = (flag6 ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(41, byte.MaxValue, 159, 10)) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY())));
			this.BE.SetResourceReference(TextBlock.ForegroundProperty, flag6 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			this.k.SetResourceReference(Shape.StrokeProperty, flag6 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		}
		this.ac.Visibility = p(!flag && this.m_A == QrState.Uploading);
		this.aD.Width = (double)Math.Clamp(this.m_l, 0, 100) / 100.0 * Math.Max(0.0, this.ac.ActualWidth);
		this.Y.Visibility = p(!flag && this.m_A == QrState.Expired);
		this.Y.Content = global::a.A.Photo_NewCode;
	}

	private void b(global::C.S P_0)
	{
		this.t.Visibility = p(P_0.MyPhoto || P_0.MyVideo);
		this.y.Visibility = p(P_0.MyVideo);
		B(P_0);
		if (!P_0.MyVideo)
		{
			this.m_b = null;
			this.m_ak = false;
		}
		else
		{
			System.Windows.Controls.Button button = this.t;
			ImageSource imageSource = this.m_b;
			button.Background = ((imageSource != null) ? new ImageBrush(imageSource)
			{
				Stretch = Stretch.UniformToFill
			} : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY())));
			if (this.m_b == null && !this.m_ak)
			{
				global::C.s photos = Photos;
				if (photos != null)
				{
					string myUid = P_0.MyUid;
					if (myUid != null)
					{
						this.m_ak = true;
						a(photos, myUid);
					}
				}
			}
		}
		if (!P_0.MyPhoto)
		{
			this.m_B = null;
			this.m_aK = false;
			return;
		}
		System.Windows.Controls.Button button2 = this.t;
		ImageSource imageSource2 = this.m_B;
		button2.Background = ((imageSource2 != null) ? new ImageBrush(imageSource2)
		{
			Stretch = Stretch.UniformToFill
		} : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY())));
		if (this.m_B != null || this.m_aK)
		{
			return;
		}
		global::C.s photos2 = Photos;
		if (photos2 != null)
		{
			string myUid2 = P_0.MyUid;
			if (myUid2 != null)
			{
				this.m_aK = true;
				A(photos2, myUid2);
			}
		}
	}

	private async Task A(global::C.s P_0, string P_1)
	{
		try
		{
			byte[] array = await P_0.B(P_1);
			this.m_B = ((array != null) ? A(array, 52) : null);
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException) ? 1 : 0) != 0)
		{
			this.m_aK = false;
			return;
		}
		global::C.S s = this.m_A;
		if ((object)s != null)
		{
			b(s);
		}
	}

	private async Task a(global::C.s P_0, string P_1)
	{
		string tempPath = System.IO.Path.GetTempPath();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atJ());
		defaultInterpolatedStringHandler.AppendFormatted(Guid.NewGuid(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ());
		string text = System.IO.Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			BitmapSource bitmapSource = ((!(await P_0.A(P_1, text))) ? null : (await global::C.U.A(text, 52)));
			this.m_b = bitmapSource;
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException || ex is IOException) ? 1 : 0) != 0)
		{
			this.m_ak = false;
			return;
		}
		finally
		{
			Q(text);
		}
		global::C.S s = this.m_A;
		if ((object)s != null && this.m_b != null)
		{
			b(s);
		}
	}

	private void OnFriendsMePhoto(object sender, RoutedEventArgs e)
	{
		string text = this.m_A?.MyUid;
		if (text != null)
		{
			this.m_H = this.m_A.Connected && this.m_A.Comments.Count > 0;
			this.m_aB = !this.m_H && this.m_A.Connected && this.m_A.Openers.Count > 0;
			q(text);
		}
	}

	private void OnFriendsViewPhoto(object sender, RoutedEventArgs e)
	{
		string text = this.m_F;
		if (text != null)
		{
			q(text);
		}
	}

	private g? b(FriendInfo P_0)
	{
		if (this.m_A.TryGetValue(P_0.Uid, out g value) && value.At == P_0.StatusAt)
		{
			return value;
		}
		global::C.s photos = Photos;
		if (photos == null)
		{
			return null;
		}
		g g = new g(P_0.StatusAt);
		this.m_A[P_0.Uid] = g;
		A(photos, P_0.Uid, g);
		return g;
	}

	private async Task A(global::C.s P_0, string P_1, g P_2)
	{
		MediaThumb mediaThumb;
		try
		{
			mediaThumb = await P_0.b(P_1);
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException) ? 1 : 0) != 0)
		{
			if ((object)this.m_A.GetValueOrDefault(P_1) == P_2)
			{
				this.m_A.Remove(P_1);
			}
			return;
		}
		if ((object)this.m_A.GetValueOrDefault(P_1) == P_2 && (object)mediaThumb != null)
		{
			Dictionary<string, g> dictionary = this.m_A;
			g obj = P_2.A();
			obj.Image = global::C.T.A(mediaThumb.Image, 168);
			obj.Seconds = mediaThumb.Seconds;
			dictionary[P_1] = obj;
			aI();
			if (this.m_A == IslandMode.Expanded && this.m_A == IslandTab.Friends)
			{
				ai();
			}
		}
	}

	private void a(FriendInfo P_0, bool P_1)
	{
		this.aa.Visibility = p(P_1);
		if (P_1)
		{
			string text = (P_0.Video ? global::a.A.Video_Play : global::a.A.Photo_View);
			this.aa.ToolTip = text;
			AutomationProperties.SetName(this.aa, text);
			this.aa.Cursor = global::b.J.In;
			g g = b(P_0);
			ImageSource imageSource = g?.Image;
			if (imageSource != null)
			{
				this.af.Background = new ImageBrush(imageSource)
				{
					Stretch = Stretch.UniformToFill,
					RelativeTransform = this.m_A
				};
			}
			else
			{
				this.af.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			}
			this.L.Visibility = p(g?.Image == null);
			this.L.Data = (Geometry)FindResource(P_0.Video ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRo() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRO());
			this.u.Visibility = p(P_0.Video && g?.Image != null);
			this.aG.Visibility = p(P_0.Video && (g?.Seconds).HasValue);
			TextBlock textBlock = this.Bh;
			int? num = g?.Seconds;
			string text2;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				text2 = D((double)valueOrDefault);
			}
			else
			{
				text2 = string.Empty;
			}
			textBlock.Text = text2;
		}
	}

	private void OnMediaThumbHover(object sender, System.Windows.Input.MouseEventArgs e)
	{
		double num = (this.aa.IsMouseOver ? 1.06 : 1.0);
		DoubleAnimation doubleAnimation = (Motion.Enabled ? Motion.To(num, 300.0, Motion.EaseOut) : null);
		this.m_A.BeginAnimation(ScaleTransform.ScaleXProperty, doubleAnimation);
		this.m_A.BeginAnimation(ScaleTransform.ScaleYProperty, doubleAnimation);
		if (doubleAnimation == null)
		{
			ScaleTransform scaleTransform = this.m_A;
			double scaleX = (this.m_A.ScaleY = num);
			scaleTransform.ScaleX = scaleX;
		}
	}

	internal async Task q(string P_0)
	{
		global::C.S s = this.m_A;
		if ((object)s == null)
		{
			return;
		}
		global::C.s photos = Photos;
		if (photos == null)
		{
			return;
		}
		bq();
		bool flag = P_0 == s.MyUid;
		FriendInfo friendInfo = s.List.FirstOrDefault((FriendInfo friendInfo2) => friendInfo2.Uid == P_0);
		bool flag2 = (flag ? s.MyVideo : (friendInfo?.Video ?? false));
		string text = (flag ? s.MyName : friendInfo?.Name);
		string text2 = (text ?? global::a.A.Friends_Unnamed).Split(' ')[0];
		this.m_aF = P_0;
		int num = ++this.m_m;
		this.n.Visibility = Visibility.Visible;
		CA();
		this.b.Avatar = (flag ? s.MyAvatar : friendInfo?.Avatar);
		this.b.NameText = text;
		this.b.Seed = P_0;
		this.Bl.Text = ((!flag) ? (text ?? global::a.A.Friends_Unnamed) : (flag2 ? global::a.A.Video_Yours : global::a.A.Photo_Yours));
		AutomationProperties.SetName(this.n, flag ? this.Bl.Text : global::a.A.A(flag2 ? global::a.A.Video_Theirs : global::a.A.Photo_Theirs, text ?? global::a.A.Friends_Unnamed));
		DateTimeOffset? dateTimeOffset = (flag ? s.MyStatusAt : friendInfo?.StatusAt);
		int num2;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			num2 = Math.Max(1, (int)Math.Ceiling(24.0 - (DateTimeOffset.UtcNow - valueOrDefault).TotalHours));
		}
		else
		{
			num2 = 24;
		}
		int num3 = num2;
		string text3;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
			text3 = c(valueOrDefault2);
		}
		else
		{
			text3 = global::a.A.Friends_JustNow;
		}
		string text4 = text3;
		this.BM.Text = (flag ? global::a.A.A(global::a.A.Photo_MetaMine, text4, num3) : global::a.A.A(global::a.A.Photo_MetaFriend, text4, num3));
		this.BP.Text = (flag ? global::a.A.Photo_CapMine : global::a.A.A(global::a.A.Photo_CapFriend, text2));
		this.ab.ToolTip = global::a.A.Photo_Close;
		AutomationProperties.SetName(this.ab, global::a.A.Photo_Close);
		this.aC.Content = global::a.A.Photo_Remove;
		this.aC.Visibility = Visibility.Collapsed;
		this.c.Source = null;
		this.ah.Visibility = Visibility.Collapsed;
		this.m_A = null;
		this.m_af = global::a.A.A(flag ? global::a.A.Photo_ZoomMetaMine : global::a.A.Photo_ZoomMetaFriend, text4);
		this.m_aG = (flag ? global::a.A.Photo_ZoomLabelMine : global::a.A.A(global::a.A.Photo_ZoomLabelFriend, text ?? global::a.A.Friends_Unnamed));
		this.O.Visibility = Visibility.Collapsed;
		this.v.Visibility = Visibility.Visible;
		this.BX.Visibility = Visibility.Visible;
		this.BX.Text = (flag2 ? global::a.A.Video_Loading : global::a.A.Photo_Loading);
		this.n.Data = (Geometry)FindResource(flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRo() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRO());
		this.m_D = dateTimeOffset;
		this.m_aD = flag2;
		D(flag);
		bh();
		j(flag);
		if (flag2)
		{
			await A(P_0, flag, photos, num);
			return;
		}
		byte[] array;
		try
		{
			array = await photos.B(P_0);
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException) ? 1 : 0) != 0)
		{
			array = null;
		}
		if (num == this.m_m && this.n.Visibility == Visibility.Visible)
		{
			this.BX.Visibility = Visibility.Collapsed;
			ImageSource imageSource = ((array == null) ? null : A(array, 1200));
			if (imageSource == null)
			{
				A(false, false);
				return;
			}
			this.c.Source = imageSource;
			AutomationProperties.SetName(this.c, this.Bl.Text);
			this.aC.Visibility = p(flag);
			this.m_A = array;
			this.ah.Visibility = Visibility.Visible;
			this.ah.Cursor = global::b.J.In;
			this.ah.ToolTip = global::a.A.Photo_ZoomTip;
			AutomationProperties.SetName(this.ah, global::a.A.Photo_ZoomOpen);
			bh();
		}
	}

	private void OnPhotoZoom(object sender, RoutedEventArgs e)
	{
		byte[] array = this.m_A;
		if (array != null && this.m_A == null)
		{
			ImageSource photo = global::C.T.A(array, null) ?? this.c.Source;
			this.m_m.Stop();
			this.m_M.Stop();
			this.m_A = new PhotoZoomWindow(this, photo, this.Bl.Text, this.m_af, this.m_aG, this.c.ActualHeight);
			this.m_A.Closed += delegate
			{
				this.m_A = null;
				q();
			};
			this.m_A.Show();
		}
	}

	private void A(bool P_0, bool P_1 = false)
	{
		this.BX.Visibility = Visibility.Collapsed;
		this.w.Visibility = Visibility.Collapsed;
		if (!P_1)
		{
			this.BM.Text = (P_0 ? global::a.A.Video_MetaGone : global::a.A.Photo_MetaGone);
			this.v.Visibility = Visibility.Collapsed;
		}
		this.O.Visibility = Visibility.Visible;
		this.BY.Text = (P_1 ? global::a.A.Video_CantPlayTitle : (P_0 ? global::a.A.Video_GoneTitle : global::a.A.Photo_GoneTitle));
		this.By.Text = (P_1 ? global::a.A.Video_CantPlayBody : global::a.A.Photo_GoneBody);
		this.aj.Content = global::a.A.Photo_Close;
		aa();
		bh();
	}

	private async Task A(string P_0, bool P_1, global::C.s P_2, int P_3)
	{
		string tempPath = System.IO.Path.GetTempPath();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atM());
		defaultInterpolatedStringHandler.AppendFormatted(Guid.NewGuid(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ());
		string text = System.IO.Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
		bool flag;
		try
		{
			flag = await P_2.A(P_0, text);
		}
		catch (Exception ex) when (((ex is FriendsException || ex is ShareException || ex is HttpRequestException || ex is IOException) ? 1 : 0) != 0)
		{
			flag = false;
		}
		if (P_3 != this.m_m || this.n.Visibility != Visibility.Visible || !flag)
		{
			Q(text);
			if (P_3 == this.m_m && this.n.Visibility == Visibility.Visible)
			{
				A(true, false);
			}
			return;
		}
		this.BX.Visibility = Visibility.Collapsed;
		this.m_ag = text;
		this.w.Visibility = Visibility.Visible;
		AutomationProperties.SetName(this.w, this.Bl.Text);
		int num;
		await using (FileStream fileStream = File.OpenRead(text))
		{
			num = global::C.U.A(fileStream)?.Rotation ?? 0;
		}
		this.A.LayoutTransform = ((num == 0) ? Transform.Identity : new RotateTransform(num));
		this.A.Source = new Uri(text);
		this.A.Play();
		this.m_aL = true;
		this.m_al = false;
		if (this.m_i == null)
		{
			this.m_i = new DispatcherTimer(TimeSpan.FromMilliseconds(250L), DispatcherPriority.Normal, delegate
			{
				bS();
			}, base.Dispatcher);
		}
		this.m_i.Start();
		this.aC.Visibility = p(P_1);
		bS();
		bh();
	}

	private void bq()
	{
		this.m_i?.Stop();
		this.m_aL = false;
		this.A.Stop();
		this.A.Source = null;
		this.A.Close();
		this.w.Visibility = Visibility.Collapsed;
		string text = this.m_ag;
		if (text != null)
		{
			this.m_ag = null;
			Q(text);
		}
	}

	private void bR()
	{
		if (this.m_aL)
		{
			this.A.Pause();
			this.m_aL = false;
		}
		else
		{
			if (this.m_al)
			{
				this.A.Position = TimeSpan.Zero;
				this.m_al = false;
			}
			this.A.Play();
			this.m_aL = true;
		}
		bS();
	}

	private void br()
	{
		if (this.m_aL)
		{
			bR();
		}
	}

	private void OnVideoClick(object sender, MouseButtonEventArgs e)
	{
		bR();
	}

	private void OnVideoBarClick(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void OnVideoPlayButton(object sender, RoutedEventArgs e)
	{
		bR();
	}

	private void OnVideoMute(object sender, RoutedEventArgs e)
	{
		this.A.IsMuted = !this.A.IsMuted;
		bS();
	}

	private void OnVideoOpened(object sender, RoutedEventArgs e)
	{
		bS();
	}

	private void OnVideoEnded(object sender, RoutedEventArgs e)
	{
		this.m_aL = false;
		this.m_al = true;
		bS();
	}

	private void OnVideoFailed(object? sender, ExceptionRoutedEventArgs e)
	{
		this.m_i?.Stop();
		A(true, true);
	}

	private void bS()
	{
		TimeSpan timeSpan = (this.A.NaturalDuration.HasTimeSpan ? this.A.NaturalDuration.TimeSpan : TimeSpan.Zero);
		TimeSpan timeSpan2 = (this.m_al ? timeSpan : this.A.Position);
		this.ak.Visibility = p(!this.m_aL);
		A(this.M, this.m_al ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSA() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arz(), this.m_al);
		A(this.m, this.m_aL ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSa() : (this.m_al ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSA() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arz()), this.m_al && !this.m_aL);
		string text = (this.m_aL ? global::a.A.Video_Pause : (this.m_al ? global::a.A.Video_Replay : global::a.A.Video_PlayLabel));
		this.aI.ToolTip = text;
		AutomationProperties.SetName(this.aI, text);
		this.Bx.Text = D(timeSpan2.TotalSeconds) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afb() + D(timeSpan.TotalSeconds);
		this.aM.Width = ((timeSpan > TimeSpan.Zero) ? (Math.Clamp(timeSpan2 / timeSpan, 0.0, 1.0) * Math.Max(0.0, this.al.ActualWidth)) : 0.0);
		this.N.Data = Geometry.Parse(this.A.IsMuted ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSB());
		string text2 = (this.A.IsMuted ? global::a.A.Video_Unmute : global::a.A.Video_Mute);
		this.ai.ToolTip = text2;
		AutomationProperties.SetName(this.ai, text2);
		if (!this.m_aL)
		{
			this.m_i?.Stop();
		}
		else
		{
			this.m_i?.Start();
		}
	}

	private static void A(System.Windows.Shapes.Path P_0, string P_1, bool P_2)
	{
		P_0.Data = Geometry.Parse(P_1);
		P_0.Fill = (P_2 ? System.Windows.Media.Brushes.Transparent : System.Windows.Media.Brushes.White);
		P_0.Stroke = (P_2 ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.Transparent);
	}

	private static string c(DateTimeOffset P_0)
	{
		TimeSpan timeSpan = DateTimeOffset.UtcNow - P_0;
		if (!(timeSpan < TimeSpan.FromMinutes(1L)))
		{
			if (!(timeSpan < TimeSpan.FromHours(1)))
			{
				return global::a.A.A(global::a.A.Friends_Hours, (int)timeSpan.TotalHours);
			}
			return global::a.A.A(global::a.A.Friends_Minutes, (int)timeSpan.TotalMinutes);
		}
		return global::a.A.Friends_JustNow;
	}

	private void OnPhotoViewerClose(object sender, RoutedEventArgs e)
	{
		bs();
	}

	private void bs()
	{
		aB();
		this.m_aF = null;
		this.m_m++;
		bq();
		this.m_A?.A();
		this.m_A = null;
		this.n.Visibility = Visibility.Collapsed;
		CA();
		this.c.Source = null;
		this.c.Arrange(LayoutInformation.GetLayoutSlot(this.c));
		this.ah.Visibility = Visibility.Collapsed;
		this.m_aB = false;
		K(false);
		j(false);
	}

	private void OnPhotoViewerRemove(object sender, RoutedEventArgs e)
	{
		bs();
		this.m_B = null;
		this.m_b = null;
		H(string.Empty);
	}

	private void A(IReadOnlyList<AgentQuestion>? questions)
	{
		bV();
		this.d.Children.Clear();
		this.O.Children.Clear();
		this.m_aM = questions != null && questions.Count == 1;
		this.m_A = questions?.Select((Func<AgentQuestion, int, H>)A).ToList();
		this.d.Visibility = p(this.m_A != null);
	}

	private H A(AgentQuestion P_0, int P_1)
	{
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, (P_1 != 0) ? 12 : 0, 0.0, 0.0)
		};
		if (!this.m_aM)
		{
			TextBlock textBlock = new TextBlock
			{
				Text = P_0.Question,
				TextWrapping = TextWrapping.Wrap,
				FontWeight = FontWeights.SemiBold,
				Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			stackPanel.Children.Add(textBlock);
		}
		List<ToggleButton> A = new List<ToggleButton>();
		foreach (AgentQuestionOption option in P_0.Options)
		{
			ToggleButton toggleButton = (P_0.MultiSelect ? ((ToggleButton)new System.Windows.Controls.CheckBox()) : ((ToggleButton)new System.Windows.Controls.RadioButton
			{
				GroupName = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSC() + P_1
			}));
			toggleButton.Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSc());
			toggleButton.Tag = option.Label;
			toggleButton.Content = IslandWindow.A(option);
			toggleButton.Checked += delegate
			{
				OnOptionChecked(P_0);
			};
			toggleButton.Unchecked += delegate
			{
				bU();
			};
			A.Add(toggleButton);
			stackPanel.Children.Add(toggleButton);
		}
		System.Windows.Controls.TextBox A2 = new System.Windows.Controls.TextBox
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSD())
		};
		TextBlock A3 = new TextBlock
		{
			Text = global::a.A.Island_Question_Other,
			IsHitTestVisible = false,
			Margin = new Thickness(16.0, 0.0, 14.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		A3.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		A2.PreviewMouseLeftButtonDown += delegate
		{
			bu();
		};
		A2.TextChanged += delegate
		{
			A3.Visibility = p(A2.Text.Length == 0);
			if (!P_0.MultiSelect && A2.Text.Length > 0)
			{
				A.ForEach(IslandWindow.l.A.A);
			}
			bU();
		};
		A2.KeyDown += delegate(object obj, System.Windows.Input.KeyEventArgs e)
		{
			if (e.Key == Key.Return && this.M.IsEnabled)
			{
				e.Handled = true;
				OnAllow(A2, e);
			}
		};
		Grid element = new Grid
		{
			Children = 
			{
				(UIElement)A2,
				(UIElement)A3
			}
		};
		if (this.m_aM)
		{
			this.O.Children.Add(element);
		}
		else
		{
			stackPanel.Children.Add(element);
		}
		this.d.Children.Add(stackPanel);
		return new H(P_0, A, A2);
	}

	private static DockPanel A(AgentQuestionOption P_0)
	{
		DockPanel dockPanel = new DockPanel();
		if (!string.IsNullOrWhiteSpace(P_0.Description))
		{
			TextBlock textBlock = new TextBlock
			{
				Text = P_0.Description,
				TextWrapping = TextWrapping.Wrap,
				FontSize = 12.0,
				MaxWidth = 240.0,
				TextAlignment = TextAlignment.Right,
				Margin = new Thickness(12.0, 1.0, 0.0, 0.0)
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			DockPanel.SetDock(textBlock, Dock.Right);
			dockPanel.Children.Add(textBlock);
		}
		TextBlock textBlock2 = new TextBlock
		{
			Text = P_0.Label,
			TextWrapping = TextWrapping.Wrap,
			FontSize = 13.5
		};
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		dockPanel.Children.Add(textBlock2);
		return dockPanel;
	}

	private void OnOptionChecked(AgentQuestion question)
	{
		H h = this.m_A?.FirstOrDefault((H P_0) => P_0.Question == question);
		if ((object)h != null && !question.MultiSelect)
		{
			h.Other.Text = string.Empty;
		}
		bU();
	}

	private static string A(H P_0)
	{
		List<string> list = (from toggleButton in P_0.Options
			where toggleButton.IsChecked == true
			select (string)toggleButton.Tag).ToList();
		if (!string.IsNullOrWhiteSpace(P_0.Other.Text))
		{
			list.Add(P_0.Other.Text.Trim());
		}
		return string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), list);
	}

	private bool bT()
	{
		if (this.m_A != null)
		{
			return this.m_A.All((H P_0) => A(P_0).Length > 0);
		}
		return true;
	}

	private string bt()
	{
		JsonObject jsonObject = new JsonObject();
		foreach (H item in this.m_A)
		{
			jsonObject[item.Question.Question] = A(item);
		}
		return jsonObject.ToJsonString();
	}

	private void bU()
	{
		o(this.m_am);
	}

	private void bu()
	{
		if (!this.m_aN)
		{
			this.m_aN = true;
			global::b.f.b(new WindowInteropHelper(this).Handle, true);
			Activate();
		}
	}

	private void bV()
	{
		if (this.m_aN)
		{
			this.m_aN = false;
			global::b.f.b(new WindowInteropHelper(this).Handle, this.m_Bc || this.m_C || this.m_ac);
		}
	}

	public void A(global::B.z P_0)
	{
		this.m_A = P_0;
		this.m_A = P_0.Phase;
		a(P_0);
		A(P_0.Audio);
		if (P_0.Phase == RecordingPhase.None)
		{
			this.m_J?.Stop();
			bx();
		}
		else
		{
			if (this.m_J == null)
			{
				this.m_J = new DispatcherTimer(DispatcherPriority.Normal, base.Dispatcher);
			}
			this.m_J.Interval = TimeSpan.FromMilliseconds((P_0.Phase == RecordingPhase.Countdown) ? 33 : 200);
			this.m_J.Tick -= OnRecordingTick;
			this.m_J.Tick += OnRecordingTick;
			this.m_J.Start();
			bW();
		}
		cc();
	}

	private void bv()
	{
		this.O.Content = global::a.A.Island_Record_Short;
		this.O.ToolTip = global::a.A.Island_Record;
		AutomationProperties.SetName(this.O, global::a.A.Island_Record);
		this.E.ToolTip = global::a.A.Rec_Stop;
		AutomationProperties.SetName(this.E, global::a.A.Rec_Stop);
		string text = (this.m_A.Paused ? global::a.A.Rec_Resume : global::a.A.Rec_Pause);
		this.e.ToolTip = text;
		AutomationProperties.SetName(this.e, text);
		this.f.ToolTip = global::a.A.Rec_CancelCountdown;
	}

	private void OnRecordingTick(object? sender, EventArgs e)
	{
		bW();
	}

	private void bW()
	{
		bv();
		if (this.m_A.Phase == RecordingPhase.Countdown)
		{
			int num = Math.Max(1, (int)Math.Ceiling((this.m_A.CountdownEnds - DateTimeOffset.UtcNow).TotalSeconds));
			if (num != this.m_N)
			{
				this.m_N = num;
				this.L.Text = num.ToString(CultureInfo.CurrentCulture);
				bw();
			}
		}
		else if (this.m_A.Phase == RecordingPhase.Recording)
		{
			this.m_N = 0;
			string text = b(this.m_A.Elapsed?.Invoke() ?? TimeSpan.Zero);
			this.l.Text = (this.m_A.Paused ? (global::a.A.Rec_Paused + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + text) : text);
			this.D.Data = global::A.J.A(this.m_A.Paused ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRh() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRH());
			if (this.m_A.Paused)
			{
				bx();
				this.C.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amZ());
			}
			else
			{
				this.C.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam());
				bX();
			}
		}
	}

	internal static string b(TimeSpan P_0)
	{
		if (!(P_0.TotalHours >= 1.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Minutes, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Seconds, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler2.AppendFormatted((int)P_0.TotalHours, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Minutes, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Seconds, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	private void bw()
	{
		this.b.BeginAnimation(Shape.StrokeDashOffsetProperty, Motion.Enabled ? new DoubleAnimation(28.27, 0.0, TimeSpan.FromMilliseconds(1000L)) : null);
		if (!Motion.Enabled)
		{
			this.b.StrokeDashOffset = 0.0;
			return;
		}
		ScaleTransform scaleTransform = (ScaleTransform)this.L.RenderTransform;
		DoubleAnimationUsingKeyFrames animation = A((0.0, 1.6), (0.25, 1.0), (0.85, 1.0), (1.0, 0.7));
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		this.L.BeginAnimation(UIElement.OpacityProperty, A((0.0, 0.0), (0.25, 1.0), (0.85, 1.0), (1.0, 0.0)));
	}

	private void bX()
	{
		if (!this.m_aO)
		{
			this.m_aO = true;
			Motion.WhileVisible(this.C, delegate
			{
				this.C.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.35, TimeSpan.FromMilliseconds(600L))
				{
					AutoReverse = true,
					RepeatBehavior = RepeatBehavior.Forever
				}));
			}, delegate
			{
				this.C.BeginAnimation(UIElement.OpacityProperty, null);
				this.C.Opacity = 1.0;
			});
		}
	}

	private void bx()
	{
		if (this.m_aO)
		{
			this.m_aO = false;
			Motion.WhileVisible(this.C, null, null);
			this.C.BeginAnimation(UIElement.OpacityProperty, null);
			this.C.Opacity = 1.0;
		}
	}

	private void a(global::B.z P_0)
	{
		global::a.H audio = P_0.Audio;
		if (audio != null)
		{
			global::a.I setup = P_0.Setup;
			if ((object)setup != null)
			{
				if (this.m_A == null)
				{
					this.m_A = new RecordSetupPanel();
					this.m_A.HeightChanged += cc;
					this.b.Content = this.m_A;
				}
				this.m_A.A(audio, setup);
				return;
			}
		}
		this.m_A?.A();
	}

	private void A(global::a.H? P_0)
	{
		this.f.Visibility = ((P_0 == null || P_0.MicState != MicState.Ok) ? Visibility.Collapsed : Visibility.Visible);
		this.F.Visibility = ((P_0 == null) ? Visibility.Collapsed : Visibility.Visible);
		if (P_0 != null)
		{
			A(this.f, this.E, P_0.MicOn, P_0.MicOn ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiZ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiy(), P_0.MicOn ? global::a.A.Rec_MuteMic : global::a.A.Rec_UnmuteMic);
			A(this.F, this.d, P_0.SystemOn, P_0.SystemOn ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJA() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiz(), P_0.SystemOn ? global::a.A.Rec_MuteSystem : global::a.A.Rec_UnmuteSystem);
		}
	}

	private void OnRecMicMute(object sender, RoutedEventArgs e)
	{
		this.m_A.Audio?.A(!this.m_A.Audio.MicOn);
	}

	private void OnRecSysMute(object sender, RoutedEventArgs e)
	{
		this.m_A.Audio?.a(!this.m_A.Audio.SystemOn);
	}

	private void OnCountdownClick(object sender, MouseButtonEventArgs e)
	{
		this.m_F?.Invoke();
	}

	private void OnRecPause(object sender, RoutedEventArgs e)
	{
		this.m_e?.Invoke();
	}

	private void OnRecStop(object sender, RoutedEventArgs e)
	{
		this.m_E?.Invoke();
	}

	private void OnRecordClick(object sender, RoutedEventArgs e)
	{
		this.m_f?.Invoke();
	}

	public void A(RemoteApproval P_0)
	{
		if (!this.m_A.Any<(RemoteApproval, bool)>(((RemoteApproval Approval, bool Away) a) => a.Approval.Sref == P_0.Sref) && !(this.m_A?.Approval?.Sref == P_0.Sref))
		{
			bool item = this.m_ap || DateTimeOffset.UtcNow - P_0.At > TimeSpan.FromSeconds(15L);
			this.m_A.Add((P_0, item));
			bY();
		}
	}

	public void A(string P_0, bool P_1, string P_2)
	{
		this.m_A.RemoveAll(((RemoteApproval Approval, bool Away) a) => a.Approval.Sref == P_0);
		if (this.m_A?.Approval?.Sref == P_0)
		{
			this.m_A.A();
		}
		string text = (string.IsNullOrEmpty(P_2) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJD() : P_2);
		A(ToastKind.RemoteDone, global::a.A.A(P_1 ? global::a.A.Remote_AllowedPill : global::a.A.Remote_DeniedPill, text), P_1 ? global::a.A.Remote_AllowedSub : global::a.A.Remote_DeniedSub, P_1 ? IslandWindow.m_f : null, IslandWindow.m_m);
	}

	public void R(string P_0)
	{
		this.m_aH = P_0;
		bY();
	}

	public void A(global::a.c P_0)
	{
		string text = (string.IsNullOrEmpty(P_0.Phone) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJD() : P_0.Phone);
		if (P_0.Done)
		{
			if (P_0.Error == null)
			{
				A(ToastKind.RemoteDone, global::a.A.A(global::a.A.Remote_SentTo, text), P_0.Name, IslandWindow.m_f, IslandWindow.m_m);
			}
			return;
		}
		string title = (P_0.Zipping ? global::a.A.A(global::a.A.Remote_ZippingFor, System.IO.Path.GetFileNameWithoutExtension(P_0.Name), text) : global::a.A.A(global::a.A.Remote_Downloading, text, P_0.Name));
		string text2;
		if (P_0.Waiting <= 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Percent);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(P_0.Percent);
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSd());
			defaultInterpolatedStringHandler2.AppendFormatted(global::a.A.A(global::a.A.Remote_MoreFiles, P_0.Waiting));
			text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		string text3 = text2;
		A(ToastKind.RemoteUpload, title, text3, null, IslandWindow.m_m);
	}

	public void A(global::a.D P_0)
	{
		string text = (string.IsNullOrEmpty(P_0.Phone) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJD() : P_0.Phone);
		if (P_0.TurnedOff)
		{
			R(string.IsNullOrEmpty(P_0.Browser) ? text : (text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cj() + P_0.Browser + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CK()));
			return;
		}
		DateTimeOffset? lockedUntil = P_0.LockedUntil;
		if (lockedUntil.HasValue)
		{
			DateTimeOffset valueOrDefault = lockedUntil.GetValueOrDefault();
			A(ToastKind.RemoteLock, global::a.A.Remote_LockedPill, global::a.A.A(global::a.A.Remote_LockedUntil, valueOrDefault.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.CurrentUICulture)), IslandWindow.m_G, IslandWindow.m_N);
		}
		else
		{
			A(ToastKind.RemoteLock, global::a.A.A(global::a.A.Remote_WrongPinPill, text, P_0.Tries), null, IslandWindow.m_G, IslandWindow.m_N);
		}
	}

	private void bY()
	{
		RemoteAskWindow remoteAskWindow = this.m_A;
		if (remoteAskWindow != null && remoteAskWindow.IsOpen)
		{
			if (!remoteAskWindow.IsClosing && (UserCardOpen || this.m_A == IslandMode.Hidden))
			{
				remoteAskWindow.a();
			}
		}
		else
		{
			if (UserCardOpen || this.m_A == IslandMode.Hidden || !base.IsVisible)
			{
				return;
			}
			LanOfferWindow lanOfferWindow = this.m_A;
			if (lanOfferWindow != null && lanOfferWindow.IsOpen)
			{
				return;
			}
			string text = this.m_aH;
			if (text != null)
			{
				by().A(text);
				return;
			}
			this.m_A.RemoveAll(((RemoteApproval Approval, bool Away) a) => a.Approval.ExpiresAt <= DateTimeOffset.UtcNow);
			if (this.m_A.Count > 0)
			{
				var (remoteApproval, flag) = this.m_A[0];
				this.m_A.RemoveAt(0);
				by().A(remoteApproval, flag);
			}
		}
	}

	private RemoteAskWindow by()
	{
		if (this.m_A == null)
		{
			this.m_A = new RemoteAskWindow(new E(this));
			this.m_A.Answered += delegate(RemoteApproval P_0, bool? P_1)
			{
				this.m_A?.Invoke(P_0.Sref, P_1);
				base.Dispatcher.BeginInvoke(new Action(bY));
			};
			this.m_A.SettingsRequested += delegate
			{
				this.m_G?.Invoke();
			};
			this.m_A.Closed += delegate
			{
				this.m_A = null;
			};
			this.m_A.IsVisibleChanged += delegate(object P_0, DependencyPropertyChangedEventArgs P_1)
			{
				object newValue = P_1.NewValue;
				if (newValue is bool && !(bool)newValue)
				{
					RemoteAskWindow? remoteAskWindow = this.m_A;
					if (remoteAskWindow != null && !remoteAskWindow.ShowsTurnedOff)
					{
						this.m_aH = null;
					}
				}
			};
		}
		return this.m_A;
	}

	private void bZ()
	{
		this.m_a.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)this.m_a,
				(Transform)this.m_B
			}
		};
		this.m_a.Children.Add(this.m_A);
		this.m_a.RenderTransform = this.m_a.RenderTransform;
		RenderOptions.SetBitmapScalingMode(this.m_a, BitmapScalingMode.LowQuality);
		this.m_B.Children.Add(this.m_a);
		this.m_B.Fill = A(new LinearGradientBrush(new GradientStopCollection
		{
			new GradientStop(Colors.Transparent, 0.0),
			new GradientStop(System.Windows.Media.Color.FromArgb(36, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.45),
			new GradientStop(System.Windows.Media.Color.FromArgb(56, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.5),
			new GradientStop(System.Windows.Media.Color.FromArgb(36, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.55),
			new GradientStop(Colors.Transparent, 1.0)
		}, 0.0));
		this.m_B.RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)new SkewTransform(-18.0, 0.0),
				(Transform)new TranslateTransform()
			}
		};
		this.m_B.Opacity = 0.0;
		this.m_A.Children.Add(this.m_a);
		this.m_A.Children.Add(this.m_A);
		this.m_A.Children.Add(this.m_a);
		this.m_A.Children.Add(this.m_B);
		this.m_A.Children.Add(this.m_B);
		this.c.Children.Insert(0, this.m_A);
		this.c.Children.Add(this.m_b);
		this.c.LayoutUpdated += delegate
		{
			CB();
		};
		DrawingGroup drawing = new DrawingGroup
		{
			Children = 
			{
				(Drawing)this.m_A,
				(Drawing)new GeometryDrawing(this.m_A, null, new RectangleGeometry(new Rect(-4000.0, -4000.0, 8000.0, 8000.0)))
			}
		};
		this.m_A = new DrawingBrush(drawing)
		{
			ViewboxUnits = BrushMappingMode.Absolute,
			Stretch = Stretch.Fill
		};
		this.m_a = new DrawingBrush(drawing)
		{
			ViewboxUnits = BrushMappingMode.Absolute,
			Stretch = Stretch.Fill
		};
	}

	private global::B.v? bz()
	{
		IslandView? islandView = this.m_A;
		bool flag = ((!islandView.HasValue || islandView.GetValueOrDefault() == IslandView.Bar) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = this.m_A == IslandView.Expanded;
			if (flag3)
			{
				IslandTab islandTab = this.m_A;
				bool flag4 = (uint)(islandTab - 5) <= 1u;
				flag3 = flag4 || this.n.Visibility == Visibility.Visible;
			}
			flag2 = flag3;
		}
		if (!flag2)
		{
			return global::B.W.A(this.m_ah, global::C.e.IsPremium);
		}
		return null;
	}

	private static SkinAnchor a(IslandView P_0)
	{
		if (P_0 != IslandView.Note)
		{
			if (!(IslandWindow.A[P_0].H > PillHeight))
			{
				return SkinAnchor.Pill;
			}
			return SkinAnchor.Panel;
		}
		return SkinAnchor.Note;
	}

	private void CA()
	{
		global::B.v v = bz();
		if ((object)v != this.m_A)
		{
			A(v);
		}
		if ((object)v == null)
		{
			return;
		}
		IslandView? islandView = this.m_A;
		if (!islandView.HasValue)
		{
			return;
		}
		IslandView valueOrDefault = islandView.GetValueOrDefault();
		a(v);
		SkinAnchor skinAnchor = a(valueOrDefault);
		IslandView islandView2 = valueOrDefault;
		IslandTab islandTab = this.m_A;
		(IslandView, IslandTab)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(IslandView, IslandTab) valueOrDefault2 = tuple.GetValueOrDefault();
			if (islandView2 == valueOrDefault2.Item1 && islandTab == valueOrDefault2.Item2)
			{
				goto IL_0095;
			}
		}
		this.m_B.Visibility = Visibility.Collapsed;
		goto IL_0095;
		IL_0095:
		if (skinAnchor != this.m_A)
		{
			this.m_A = (this.m_A, this.c.ActualWidth, this.c.ActualHeight);
			this.m_A = skinAnchor;
		}
		A((!Motion.Enabled) ? SkinMotion.Still : ((skinAnchor == SkinAnchor.Pill) ? SkinMotion.Pill : (EdgeHoldsSkin ? SkinMotion.Still : SkinMotion.Panel)));
		Ca();
		CB();
	}

	private void A(global::B.v? P_0)
	{
		A(SkinMotion.Off);
		this.m_A = P_0;
		this.m_a.Children.RemoveRange(1, this.m_a.Children.Count - 1);
		this.m_A.Clear();
		System.Windows.Shapes.Rectangle rectangle = this.m_b;
		Visibility visibility = (this.m_A.Visibility = (((object)P_0 == null) ? Visibility.Collapsed : Visibility.Visible));
		rectangle.Visibility = visibility;
		if ((object)P_0 == null)
		{
			System.Windows.Controls.Image image = this.m_A;
			ImageSource source = (this.m_a.Source = null);
			image.Source = source;
			this.m_A.ImageSource = null;
			this.c.Resources = new ResourceDictionary();
			this.c.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			this.a.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			this.B.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			return;
		}
		double num = 720.0 / P_0.Aspect;
		a(P_0);
		System.Windows.Controls.Image image2 = this.m_A;
		double width = (this.m_a.Width = 720.0);
		image2.Width = width;
		System.Windows.Controls.Image image3 = this.m_A;
		width = (this.m_a.Height = num);
		image3.Height = width;
		foreach (global::B.V item3 in P_0.Fx)
		{
			FrameworkElement frameworkElement = A(item3);
			Canvas.SetLeft(frameworkElement, item3.X / 100.0 * 720.0 - frameworkElement.Width / 2.0);
			Canvas.SetTop(frameworkElement, item3.Y / 100.0 * num - frameworkElement.Height / 2.0);
			this.m_a.Children.Add(frameworkElement);
			this.m_A.Add((item3, frameworkElement));
		}
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		foreach (var item4 in global::C.g.A())
		{
			string item = item4.Key;
			System.Windows.Media.Color item2 = item4.Color;
			resourceDictionary[item] = A(new SolidColorBrush(item2));
		}
		resourceDictionary[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv()] = A(244, 244, 245, 199);
		this.m_g = A(new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)Math.Round(255.0 * P_0.CardScrim), 17, 17, 20)));
		this.m_a.Fill = A(new LinearGradientBrush(System.Windows.Media.Color.FromArgb((byte)Math.Round(255.0 * P_0.Head), 17, 17, 20), System.Windows.Media.Color.FromArgb(0, 17, 17, 20), 90.0));
		resourceDictionary[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()] = this.m_g;
		this.c.Resources = resourceDictionary;
		this.c.Background = A(new SolidColorBrush(P_0.Edge));
		this.a.Fill = this.m_A;
		this.B.Fill = this.m_a;
		IslandView? islandView = this.m_A;
		int num4;
		if (islandView.HasValue)
		{
			IslandView valueOrDefault = islandView.GetValueOrDefault();
			num4 = (int)a(valueOrDefault);
		}
		else
		{
			num4 = 0;
		}
		this.m_A = (SkinAnchor)num4;
		this.m_A = null;
		this.m_a.BeginAnimation(UIElement.OpacityProperty, Motion.Enabled ? Motion.FromTo(0.0, 1.0, 300.0, Motion.EaseOut) : null);
	}

	private void a(global::B.v P_0)
	{
		var (bitmapSource, source) = P_0.A((int)Math.Ceiling(global::B.W.A(P_0.Aspect) * this.m_L * VisualTreeHelper.GetDpi(this).DpiScaleX));
		if (this.m_A.Source != bitmapSource)
		{
			this.m_A.Source = bitmapSource;
			this.m_a.Source = source;
			this.m_A.ImageSource = bitmapSource;
		}
	}

	internal static (Rect Left, Rect Right) A(double P_0, double P_1, double P_2, double P_3, double P_4)
	{
		double num = Math.Max(0.0, P_1);
		double num2 = Math.Max(0.0 - P_4, P_0);
		return new ValueTuple<Rect, Rect>(item2: new Rect(Math.Min(P_3, P_0 + P_2 - P_4), num, P_4, P_4), item1: new Rect(num2, num, P_4, P_4));
	}

	private void Ca()
	{
		global::B.v v = this.m_A;
		if ((object)v != null)
		{
			double num = ((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width);
			double num2 = ((this.c.ActualHeight > 0.0) ? this.c.ActualHeight : this.c.Height);
			this.m_A = IslandWindow.i.A(v, this.m_A);
			(i, double, double)? tuple = this.m_A;
			if (tuple.HasValue)
			{
				(i, double, double) valueOrDefault = tuple.GetValueOrDefault();
				double num3 = A(valueOrDefault.Item2, valueOrDefault.Item3, num, num2);
				this.m_A = ((num3 >= 1.0) ? this.m_A : IslandWindow.i.A(valueOrDefault.Item1, this.m_A, num3));
				this.m_A = ((num3 >= 1.0) ? (((i, double, double)?)null) : this.m_A);
			}
			(double Width, double Height, double Left, double Top) tuple2 = global::B.W.A(v.Aspect, num, num2, this.m_A.Anchor, this.m_A.Zoom);
			double item = tuple2.Width;
			double item2 = tuple2.Left;
			double item3 = tuple2.Top;
			ScaleTransform scaleTransform = this.m_a;
			double scaleX = (this.m_a.ScaleY = item / 720.0);
			scaleTransform.ScaleX = scaleX;
			this.m_B.X = item2;
			this.m_B.Y = item3;
			double scrim = this.m_A.Scrim;
			this.m_A.Opacity = scrim;
			this.m_a.Opacity = this.m_A.Head;
			System.Windows.Shapes.Rectangle rectangle = this.m_A;
			System.Windows.Shapes.Rectangle rectangle2 = this.m_a;
			double num5 = (this.m_B.Width = num);
			scaleX = (rectangle2.Width = num5);
			rectangle.Width = scaleX;
			System.Windows.Shapes.Rectangle rectangle3 = this.m_A;
			scaleX = (this.m_B.Height = num2);
			rectangle3.Height = scaleX;
			this.m_B.Width = num * 0.34;
			this.m_B.Height = num2 * 1.2;
			Canvas.SetTop(this.m_B, (0.0 - num2) * 0.1);
			this.m_b.Visibility = (this.m_aA ? Visibility.Collapsed : Visibility.Visible);
			double num9 = Math.Min(ShellRadius, Math.Min(num, num2) / 2.0);
			System.Windows.Shapes.Rectangle rectangle4 = this.m_b;
			scaleX = (this.m_b.RadiusY = num9);
			rectangle4.RadiusX = scaleX;
			this.m_b.Width = Math.Max(0.0, num - 1.0);
			this.m_b.Height = Math.Max(0.0, num2 - 1.0 + (this.m_aA ? (num9 + 1.0) : 0.0));
			Canvas.SetLeft(this.m_b, 0.5);
			Canvas.SetTop(this.m_b, this.m_aA ? (0.0 - num9 - 1.0) : 0.5);
			if (this.m_aA && this.m_A != null && this.m_a != null)
			{
				double num11 = ((this.a.Width > 0.0) ? this.a.Width : a(ShellRadius, this.b.ScaleX));
				this.m_A.Rect = new Rect(item2, item3, item, item / v.Aspect);
				this.m_A.Opacity = scrim;
				(this.m_A.Viewbox, this.m_a.Viewbox) = A(item2, item3, item, num, num11);
			}
		}
	}

	private double A(double P_0, double P_1, double P_2, double P_3)
	{
		double num = this.m_A.W - P_0;
		double num2 = this.m_A.H - P_1;
		double num3 = num;
		if (Math.Max(Math.Abs(num3), Math.Abs(num2)) < 1.0)
		{
			return 1.0;
		}
		return Math.Clamp((Math.Abs(num2) >= Math.Abs(num3)) ? ((P_3 - P_1) / num2) : ((P_2 - P_0) / num3), 0.0, 1.0);
	}

	private void CB()
	{
		if (!this.m_ao && (object)this.m_A != null)
		{
			if (this.m_A == SkinAnchor.Pill)
			{
				this.m_B.Visibility = Visibility.Collapsed;
				return;
			}
			this.m_ao = true;
			base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(Cb));
		}
	}

	private void Cb()
	{
		this.m_ao = false;
		IslandView valueOrDefault;
		if ((object)this.m_A != null)
		{
			IslandView? islandView = this.m_A;
			if (islandView.HasValue)
			{
				valueOrDefault = islandView.GetValueOrDefault();
				if (a(valueOrDefault) != SkinAnchor.Pill)
				{
					IslandView islandView2 = valueOrDefault;
					IslandTab islandTab = this.m_A;
					(IslandView, IslandTab)? tuple = this.m_A;
					if (tuple.HasValue)
					{
						(IslandView, IslandTab) valueOrDefault2 = tuple.GetValueOrDefault();
						if (islandView2 == valueOrDefault2.Item1 && islandTab == valueOrDefault2.Item2)
						{
							goto IL_00a6;
						}
					}
					this.m_A = (valueOrDefault, this.m_A);
					this.m_B.Visibility = Visibility.Collapsed;
					goto IL_00a6;
				}
			}
		}
		this.m_B.Visibility = Visibility.Collapsed;
		return;
		IL_00a6:
		if (Math.Abs(this.c.ActualWidth - this.m_A.W) > 0.5 || Math.Abs(this.c.ActualHeight - this.m_A.H) > 0.5)
		{
			this.m_B.Visibility = Visibility.Collapsed;
			return;
		}
		List<(Rect, double)> list = new List<(Rect, double)>();
		FrameworkElement frameworkElement = this.m_A[valueOrDefault];
		A(frameworkElement, frameworkElement, VisualTreeHelper.GetOffset(frameworkElement), new Rect(0.0, 0.0, this.m_B.Width, this.m_B.Height), list);
		if (this.m_B.Visibility != Visibility.Visible)
		{
			this.m_B.Visibility = Visibility.Visible;
			this.m_B.BeginAnimation(UIElement.OpacityProperty, Motion.Enabled ? Motion.FromTo(0.0, 1.0, 200.0, Motion.EaseOut) : null);
		}
		if (list.SequenceEqual<(Rect, double)>(this.m_A))
		{
			return;
		}
		this.m_A = list;
		GeometryGroup geometryGroup = new GeometryGroup();
		foreach (var (rect, num) in list)
		{
			geometryGroup.Children.Add(new RectangleGeometry(rect, num, num));
		}
		geometryGroup.Freeze();
		this.m_B.Clip = geometryGroup;
	}

	private void A(DependencyObject P_0, Visual P_1, Vector P_2, Rect P_3, List<(Rect Rect, double Radius)> into)
	{
		if (P_0 is UIElement { IsVisible: false } || P_3.IsEmpty)
		{
			return;
		}
		bool flag = ((P_0 is Border border) ? (border.Background == this.m_g) : (P_0 is System.Windows.Controls.Panel panel && panel.Background == this.m_g));
		if (P_0 is FrameworkElement frameworkElement && (flag || frameworkElement is ScrollContentPresenter) && frameworkElement.ActualWidth > 0.0 && frameworkElement.ActualHeight > 0.0)
		{
			Rect rect;
			try
			{
				rect = frameworkElement.TransformToAncestor(P_1).TransformBounds(new Rect(frameworkElement.RenderSize));
				rect.Offset(P_2);
			}
			catch (InvalidOperationException)
			{
				return;
			}
			if (frameworkElement is ScrollContentPresenter)
			{
				P_3.Intersect(rect);
			}
			else
			{
				double item = (frameworkElement as Border)?.CornerRadius.TopLeft ?? 0.0;
				Rect item2 = Rect.Intersect(rect, P_3);
				if (!item2.IsEmpty)
				{
					into.Add((item2, item));
				}
			}
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(P_0); i++)
		{
			A(VisualTreeHelper.GetChild(P_0, i), P_1, P_2, P_3, into);
		}
	}

	private static FrameworkElement A(global::B.V P_0)
	{
		aA aA = default(aA);
		aA.A = P_0.Color;
		object obj = P_0.Kind switch
		{
			SkinFxKind.Mote => new Ellipse
			{
				Width = P_0.Size * 3.0,
				Height = P_0.Size * 3.0,
				Fill = A(new RadialGradientBrush(new GradientStopCollection
				{
					new GradientStop(Colors.White, 0.0),
					new GradientStop(aA.A, 0.14),
					new GradientStop(A(0.45, ref aA), 0.3),
					new GradientStop(A(0.0, ref aA), 1.0)
				}))
			}, 
			SkinFxKind.Glint => new System.Windows.Shapes.Rectangle
			{
				Width = P_0.Size,
				Height = 2.0,
				RadiusX = 1.0,
				RadiusY = 1.0,
				Fill = A(new LinearGradientBrush(new GradientStopCollection
				{
					new GradientStop(A(0.0, ref aA), 0.0),
					new GradientStop(aA.A, 0.5),
					new GradientStop(A(0.0, ref aA), 1.0)
				}, 0.0))
			}, 
			SkinFxKind.Glow => new Ellipse
			{
				Width = P_0.Size * 2.0,
				Height = P_0.Size * 2.0,
				Fill = A(new RadialGradientBrush(new GradientStopCollection
				{
					new GradientStop(A(0.7, ref aA), 0.0),
					new GradientStop(A(0.0, ref aA), 0.68)
				}))
			}, 
			SkinFxKind.Cloud => new Ellipse
			{
				Width = P_0.Size,
				Height = P_0.Size * 0.32,
				Fill = A(new RadialGradientBrush(System.Windows.Media.Color.FromArgb(107, byte.MaxValue, byte.MaxValue, byte.MaxValue), System.Windows.Media.Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue)))
			}, 
			_ => A(P_0.Size, aA.A), 
		};
		((UIElement)obj).IsHitTestVisible = false;
		((UIElement)obj).RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		((UIElement)obj).RenderTransform = new TransformGroup
		{
			Children = 
			{
				(Transform)new ScaleTransform(),
				(Transform)new TranslateTransform()
			}
		};
		return (FrameworkElement)obj;
	}

	private static FrameworkElement A(double P_0, System.Windows.Media.Color P_1)
	{
		SolidColorBrush fill = A(new SolidColorBrush(P_1));
		return new Grid
		{
			Width = P_0,
			Height = P_0,
			OpacityMask = A(new RadialGradientBrush(new GradientStopCollection
			{
				new GradientStop(Colors.Black, 0.2),
				new GradientStop(Colors.Transparent, 0.7)
			})),
			Children = 
			{
				(UIElement)new System.Windows.Shapes.Rectangle
				{
					Height = 1.0,
					Fill = fill,
					VerticalAlignment = VerticalAlignment.Center
				},
				(UIElement)new System.Windows.Shapes.Rectangle
				{
					Width = 1.0,
					Fill = fill,
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center
				},
				(UIElement)new Ellipse
				{
					Width = P_0 * 0.18,
					Height = P_0 * 0.18,
					Fill = System.Windows.Media.Brushes.White
				}
			}
		};
	}

	private void A(SkinMotion P_0)
	{
		if (P_0 == this.m_A)
		{
			return;
		}
		this.m_A = P_0;
		this.m_j?.Stop();
		this.m_B.BeginAnimation(UIElement.OpacityProperty, null);
		this.m_B.Opacity = 0.0;
		foreach (var (v, frameworkElement) in this.m_A)
		{
			Motion.WhileVisible(frameworkElement, null, null);
			var (scaleTransform, translateTransform) = A(frameworkElement);
			frameworkElement.BeginAnimation(UIElement.OpacityProperty, null);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			translateTransform.BeginAnimation(TranslateTransform.XProperty, null);
			translateTransform.BeginAnimation(TranslateTransform.YProperty, null);
			double scaleX = (scaleTransform.ScaleY = 1.0);
			scaleTransform.ScaleX = scaleX;
			scaleX = (translateTransform.Y = 0.0);
			translateTransform.X = scaleX;
			frameworkElement.Visibility = ((P_0 != SkinMotion.Panel && (P_0 == SkinMotion.Off || v.Layer != 1)) ? Visibility.Collapsed : Visibility.Visible);
			FrameworkElement frameworkElement2 = frameworkElement;
			switch (P_0)
			{
			case SkinMotion.Panel:
				scaleX = 0.0;
				break;
			case SkinMotion.Pill:
			{
				double num3;
				switch (v.Kind)
				{
				case SkinFxKind.Star:
					num3 = 0.4;
					break;
				case SkinFxKind.Glint:
				case SkinFxKind.Glow:
					num3 = 0.5;
					break;
				default:
					num3 = 0.0;
					break;
				}
				scaleX = num3;
				break;
			}
			default:
				scaleX = v.Kind switch
				{
					SkinFxKind.Star => 0.7, 
					SkinFxKind.Cloud => 0.7, 
					SkinFxKind.Glow => 0.5, 
					_ => 0.45, 
				};
				break;
			}
			frameworkElement2.Opacity = scaleX;
			if (P_0 == SkinMotion.Panel)
			{
				A(v, frameworkElement);
			}
		}
		if ((uint)(P_0 - 2) <= 1u)
		{
			this.m_n = 0;
			if (this.m_j == null)
			{
				this.m_j = new DispatcherTimer(IslandWindow.m_n, DispatcherPriority.Background, OnSkinTick, base.Dispatcher);
			}
			this.m_j.Start();
			if (P_0 == SkinMotion.Pill)
			{
				CD();
			}
		}
	}

	private static (ScaleTransform Scale, TranslateTransform Shift) A(FrameworkElement P_0)
	{
		TransformGroup transformGroup = (TransformGroup)P_0.RenderTransform;
		return (Scale: (ScaleTransform)transformGroup.Children[0], Shift: (TranslateTransform)transformGroup.Children[1]);
	}

	private void OnSkinTick(object? sender, EventArgs e)
	{
		this.m_n++;
		if (this.m_A == SkinMotion.Pill)
		{
			if (!CC())
			{
				if (this.m_n % 5 == 0)
				{
					CD();
				}
				if (this.m_n % 6 == 1)
				{
					Cd();
				}
			}
		}
		else if (this.m_n % 5 == 0)
		{
			Cd();
		}
	}

	private bool CC()
	{
		if (!this.m_x && !this.m_Ba && this.m_A == RecordingPhase.None && !(global::J.p.G() > IslandWindow.m_O))
		{
			return Cc();
		}
		return true;
	}

	private static bool Cc()
	{
		try
		{
			return PowerManager.EnergySaverStatus == EnergySaverStatus.On;
		}
		catch (Exception ex) when (((ex is InvalidOperationException || ex is COMException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private void CD()
	{
		foreach (var (v, frameworkElement) in this.m_A)
		{
			if (v.Layer == 1)
			{
				(ScaleTransform Scale, TranslateTransform Shift) tuple2 = A(frameworkElement);
				ScaleTransform item = tuple2.Scale;
				TranslateTransform item2 = tuple2.Shift;
				TimeSpan timeSpan = TimeSpan.FromSeconds(v.Delay * 0.25);
				if (v.Kind == SkinFxKind.Star)
				{
					frameworkElement.BeginAnimation(UIElement.OpacityProperty, A(timeSpan, 3.0, (0.0, 0.4), (0.4, 1.0), (1.0, 0.4)));
					DoubleAnimationUsingKeyFrames animation = A(timeSpan, 3.0, (0.0, 0.8), (0.4, 1.15), (1.0, 0.8));
					item.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
					item.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
				}
				else if (v.Kind == SkinFxKind.Mote)
				{
					frameworkElement.BeginAnimation(UIElement.OpacityProperty, A(timeSpan, 3.0, (0.0, 0.0), (0.2, 0.9), (1.0, 0.0)));
					item2.BeginAnimation(TranslateTransform.YProperty, A(timeSpan, 3.0, (0.0, 0.0), (1.0, -9.0)));
				}
			}
		}
	}

	private void Cd()
	{
		global::B.v v = this.m_A;
		if ((object)v != null && v.Sweep)
		{
			double num = this.m_B.Width / 0.34;
			((TranslateTransform)((TransformGroup)this.m_B.RenderTransform).Children[1]).BeginAnimation(TranslateTransform.XProperty, A(new DoubleAnimation((0.0 - this.m_B.Width) * 1.4, num + this.m_B.Width, TimeSpan.FromMilliseconds(900L))
			{
				EasingFunction = Motion.EaseOut
			}, 30));
			this.m_B.BeginAnimation(UIElement.OpacityProperty, A(TimeSpan.Zero, 0.9, (0.0, 1.0), (0.9, 1.0), (1.0, 0.0)));
		}
	}

	private static void A(global::B.V P_0, FrameworkElement P_1)
	{
		aa CS_0024_003C_003E8__locals50 = new aa();
		CS_0024_003C_003E8__locals50.A = P_0;
		CS_0024_003C_003E8__locals50.A = P_1;
		(ScaleTransform, TranslateTransform) tuple = A(CS_0024_003C_003E8__locals50.A);
		CS_0024_003C_003E8__locals50.A = tuple.Item1;
		CS_0024_003C_003E8__locals50.A = tuple.Item2;
		CS_0024_003C_003E8__locals50.A = TimeSpan.FromSeconds(CS_0024_003C_003E8__locals50.A.Delay);
		Motion.WhileVisible(CS_0024_003C_003E8__locals50.A, delegate
		{
			switch (CS_0024_003C_003E8__locals50.A.Kind)
			{
			case SkinFxKind.Mote:
			{
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = A(A(CS_0024_003C_003E8__locals50.A, CS_0024_003C_003E8__locals50.A.Seconds, (0.0, 0.0), (0.2, 0.9), (1.0, 0.0)), 15);
				doubleAnimationUsingKeyFrames.RepeatBehavior = RepeatBehavior.Forever;
				CS_0024_003C_003E8__locals50.A.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = A(A(CS_0024_003C_003E8__locals50.A, CS_0024_003C_003E8__locals50.A.Seconds, (0.0, 0.0), (1.0, -16.0)), 15);
				doubleAnimationUsingKeyFrames2.RepeatBehavior = RepeatBehavior.Forever;
				CS_0024_003C_003E8__locals50.A.BeginAnimation(TranslateTransform.YProperty, doubleAnimationUsingKeyFrames2);
				break;
			}
			case SkinFxKind.Star:
				CS_0024_003C_003E8__locals50.A.BeginAnimation(UIElement.OpacityProperty, CS_0024_003C_003E8__locals50.A(0.35, 1.0, CS_0024_003C_003E8__locals50.A.Seconds));
				CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleXProperty, CS_0024_003C_003E8__locals50.A(0.75, 1.15, CS_0024_003C_003E8__locals50.A.Seconds));
				CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleYProperty, CS_0024_003C_003E8__locals50.A(0.75, 1.15, CS_0024_003C_003E8__locals50.A.Seconds));
				break;
			case SkinFxKind.Glint:
				CS_0024_003C_003E8__locals50.A.BeginAnimation(UIElement.OpacityProperty, CS_0024_003C_003E8__locals50.A(0.1, 0.85, CS_0024_003C_003E8__locals50.A.Seconds));
				CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleXProperty, CS_0024_003C_003E8__locals50.A(0.6, 1.1, CS_0024_003C_003E8__locals50.A.Seconds));
				break;
			case SkinFxKind.Glow:
				CS_0024_003C_003E8__locals50.A.BeginAnimation(UIElement.OpacityProperty, CS_0024_003C_003E8__locals50.A(0.35, 0.7, 6.0));
				CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleXProperty, CS_0024_003C_003E8__locals50.A(0.94, 1.06, 6.0));
				CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleYProperty, CS_0024_003C_003E8__locals50.A(0.94, 1.06, 6.0));
				break;
			case SkinFxKind.Cloud:
				CS_0024_003C_003E8__locals50.A.Opacity = 0.7;
				CS_0024_003C_003E8__locals50.A.BeginAnimation(TranslateTransform.XProperty, CS_0024_003C_003E8__locals50.A(0.0, 18.0, CS_0024_003C_003E8__locals50.A.Seconds));
				break;
			}
		}, delegate
		{
			CS_0024_003C_003E8__locals50.A.BeginAnimation(UIElement.OpacityProperty, null);
			CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			CS_0024_003C_003E8__locals50.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			CS_0024_003C_003E8__locals50.A.BeginAnimation(TranslateTransform.XProperty, null);
			CS_0024_003C_003E8__locals50.A.BeginAnimation(TranslateTransform.YProperty, null);
			ScaleTransform scaleTransform = CS_0024_003C_003E8__locals50.A;
			double scaleX = (CS_0024_003C_003E8__locals50.A.ScaleY = 1.0);
			scaleTransform.ScaleX = scaleX;
			TranslateTransform translateTransform = CS_0024_003C_003E8__locals50.A;
			scaleX = (CS_0024_003C_003E8__locals50.A.Y = 0.0);
			translateTransform.X = scaleX;
			CS_0024_003C_003E8__locals50.A.Opacity = 0.0;
		});
	}

	private static DoubleAnimationUsingKeyFrames A(TimeSpan P_0, double P_1, params (double At, double Value)[] keys)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
		{
			BeginTime = P_0,
			Duration = TimeSpan.FromSeconds(P_1)
		};
		for (int i = 0; i < keys.Length; i++)
		{
			var (percent, value) = keys[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromPercent(percent), IslandWindow.m_A));
		}
		return A(doubleAnimationUsingKeyFrames, 30);
	}

	private static T A<T>(T P_0, int P_1 = 30) where T : Timeline
	{
		Timeline.SetDesiredFrameRate(P_0, P_1);
		return P_0;
	}

	private static T A<T>(T P_0) where T : Freezable
	{
		P_0.Freeze();
		return P_0;
	}

	private void CE()
	{
		this.aL.Visibility = p(CanSnapshot);
		string text = (Visiting ? global::a.A.A(global::a.A.Snap_Theirs, global::a.A.A(global::a.A.Visit_Title, VisitFirstName)) : global::a.A.Snap_Mine);
		this.aL.ToolTip = global::a.A.Snap_Tooltip;
		this.bB.Text = global::a.A.Snap_Tip;
		this.am.Content = global::a.A.Snap_Save;
		System.Windows.Controls.Button element = this.aL;
		(byte[], string)? tuple = this.m_A;
		AutomationProperties.SetName(element, (tuple.HasValue && this.m_aP) ? global::a.A.Snap_Copied : text);
		Ce();
	}

	private void Ce()
	{
		(byte[], string)? tuple = this.m_A;
		bool flag = tuple.HasValue && this.m_aP;
		bool isMouseOver = this.aL.IsMouseOver;
		this.aL.Background = (flag ? IslandWindow.m_H : (isMouseOver ? IslandWindow.m_I : IslandWindow.m_h));
		this.o.Stroke = (flag ? IslandWindow.m_J : IslandWindow.m_i);
		this.o.Data = (Geometry)FindResource(flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ark() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arK());
		this.o.StrokeThickness = (flag ? 3.0 : 2.1);
		System.Windows.Shapes.Path path = this.o;
		double width = (this.o.Height = (flag ? 14 : 15));
		path.Width = width;
		this.ao.Visibility = p(isMouseOver && !flag);
	}

	private void OnSnapshotHover(object sender, System.Windows.Input.MouseEventArgs e)
	{
		double to = (this.aL.IsMouseOver ? 1.06 : 1.0);
		this.c.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(to, 250.0, Motion.Bounce));
		this.c.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(to, 250.0, Motion.Bounce));
		Ce();
	}

	private void OnGardenSnapshot(object sender, RoutedEventArgs e)
	{
		if (!CanSnapshot)
		{
			return;
		}
		BitmapSource bitmapSource = global::C.l.A(Cf());
		byte[] array = global::C.l.A(bitmapSource);
		System.Windows.DataObject dataObject = new System.Windows.DataObject();
		dataObject.SetImage(global::C.l.OnWhite(bitmapSource));
		dataObject.SetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS(), new MemoryStream(array));
		this.m_aP = global::c.a.A(dataObject);
		this.m_A = (array, global::C.l.A(Visiting ? VisitFirstName : null, DateTime.Now));
		if (Motion.Enabled)
		{
			this.aO.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.55, 0.0, 120.0));
		}
		this.ap.Visibility = Visibility.Visible;
		this.p.Visibility = p(this.m_aP);
		this.bd.Text = (this.m_aP ? global::a.A.Snap_Copied : global::a.A.Snap_CopyFailed);
		CE();
		if (this.m_K == null)
		{
			this.m_K = new DispatcherTimer(IslandWindow.m_o, DispatcherPriority.Normal, delegate
			{
				CF();
			}, base.Dispatcher);
		}
		this.m_K.Stop();
		this.m_K.Start();
	}

	private void CF()
	{
		this.m_K?.Stop();
		this.m_A = null;
		this.ap.Visibility = Visibility.Collapsed;
		CE();
	}

	private void OnSnapshotSave(object sender, RoutedEventArgs e)
	{
		(byte[], string)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(byte[], string) valueOrDefault = tuple.GetValueOrDefault();
			CF();
			A(valueOrDefault.Item1, valueOrDefault.Item2, global::a.A.Snap_SaveTitle);
		}
	}

	private void A(byte[] P_0, string P_1, string P_2)
	{
		string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DY());
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Title = P_2,
			FileName = P_1,
			DefaultExt = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW(),
			Filter = global::a.A.Snap_Filter + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSE()
		};
		try
		{
			Directory.CreateDirectory(text);
			saveFileDialog.InitialDirectory = text;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			File.WriteAllBytes(saveFileDialog.FileName, P_0);
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			A(global::a.A.Detail_SaveFailed, true);
		}
	}

	private global::C.l.A Cf()
	{
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		string text = DateTime.Now.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bx(), currentUICulture);
		(string, string, string)? tuple = this.m_a;
		if (tuple.HasValue)
		{
			(string, string, string) valueOrDefault = tuple.GetValueOrDefault();
			List<global::C.M> plots = ((IEnumerable<GardenPlotView>)this.m_A?.Garden?.Plots).Select((Func<GardenPlotView, global::C.M>)A).ToList() ?? new List<global::C.M>();
			string text2 = global::a.A.A(global::a.A.Visit_Title, VisitFirstName);
			GardenSnapshot gardenSnapshot = this.m_A?.Garden;
			return new global::C.l.A(text2, global::a.A.A(global::a.A.Snap_Visited, text), valueOrDefault.Item3, valueOrDefault.Item2, valueOrDefault.Item1, text2, plots, text, gardenSnapshot?.Current ?? (-1), gardenSnapshot?.Ground ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx(), Premium: true);
		}
		global::C.O data = this.m_A.Data;
		int num = Math.Clamp(this.m_A ?? data.CurrentPage, 0, Math.Max(0, data.Pages.Count - 1));
		int goodDays = data.GoodDays;
		string line = goodDays switch
		{
			0 => text, 
			1 => global::a.A.Snap_OneGoodDay, 
			_ => global::a.A.A(global::a.A.Snap_GoodDays, goodDays), 
		};
		return new global::C.l.A(global::a.A.Snap_MyGarden, line, this.m_A?.MyAvatar, this.m_A?.MyName ?? global::a.A.Snap_MyGarden, this.m_A?.MyUid, null, data.Pages[num], text, (num == data.CurrentPage) ? data.CurrentPlot : (-1), global::C.o.B(data.Settings.Ground, global::C.e.IsPremium), global::C.e.IsPremium);
	}

	private static SolidColorBrush A(uint P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)(P_0 >> 24), (byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	public void A(global::b.M P_0, string P_1, string P_2, int P_3 = 1)
	{
		this.m_A.A(P_0, P_1, P_2, DateTimeOffset.UtcNow, P_3);
		this.m_B.Add(P_0.Uid);
		Cg();
	}

	public void M(bool P_0)
	{
		this.m_ap = P_0;
		CG();
		Cg();
	}

	public void r(string P_0)
	{
		this.m_A.A(P_0);
	}

	private void CG()
	{
		bool flag = this.m_ap || this.m_A != RecordingPhase.None || this.m_Ba || this.m_A.Pending.Count > 0;
		if (flag != this.m_A.Held)
		{
			this.m_A.A(flag, DateTimeOffset.UtcNow);
			CH();
		}
	}

	private void Cg()
	{
		this.m_A.A(DateTimeOffset.UtcNow);
		CH();
		if (this.m_A != IslandMode.Hidden || StickerShowing)
		{
			cc();
		}
	}

	private void CH()
	{
		this.m_k?.Stop();
		global::b.N current = this.m_A.Current;
		if ((object)current == null)
		{
			return;
		}
		DateTimeOffset? ends = this.m_A.Ends;
		if (ends.HasValue)
		{
			DateTimeOffset valueOrDefault = ends.GetValueOrDefault();
			A(current);
			if (current.Version != this.m_o)
			{
				this.m_o = current.Version;
				IslandMode islandMode = this.m_A;
				bool flag = (((uint)islandMode <= 3u || (uint)(islandMode - 10) <= 1u) ? true : false);
				bool flag2 = !flag;
				this.A.A(current, valueOrDefault - current.Started, flag2);
			}
			if (this.m_k == null)
			{
				this.m_k = new DispatcherTimer(DispatcherPriority.Normal, base.Dispatcher);
			}
			this.m_k.Tick -= OnStickerTurnEnd;
			this.m_k.Tick += OnStickerTurnEnd;
			this.m_k.Interval = TimeSpan.FromMilliseconds(Math.Max(1.0, (valueOrDefault - DateTimeOffset.UtcNow).TotalMilliseconds));
			this.m_k.Start();
		}
	}

	private void OnStickerTurnEnd(object? sender, EventArgs e)
	{
		Cg();
	}

	private void A(global::b.N P_0)
	{
		global::b.m m = P_0.Pets[0];
		this.A.Avatar = m.From.Avatar;
		this.A.NameText = m.From.Name;
		this.A.Seed = m.From.Uid;
		if (P_0.Burst)
		{
			string text = string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), from m2 in P_0.Pets.Take(2)
				select m2.From.Name);
			int num = P_0.Pets.Count - 2 + P_0.More;
			TextBlock textBlock = this.J;
			string sticker_Burst = global::a.A.Sticker_Burst;
			object[] array = new object[1];
			string text2;
			if (num <= 0)
			{
				text2 = text;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBG());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			array[0] = text2;
			textBlock.Text = global::a.A.A(sticker_Burst, array);
			this.j.Text = string.Empty;
			this.H.Visibility = Visibility.Collapsed;
		}
		else
		{
			this.J.Text = m.From.Name;
			TextBlock textBlock2 = this.j;
			object text3;
			if (m.Count <= 1)
			{
				string status = m.From.Status;
				text3 = ((status != null && status.Length > 0) ? status : global::a.A.Sticker_SentOne);
			}
			else
			{
				text3 = global::a.A.A(global::a.A.Sticker_SentMany, m.Count);
			}
			textBlock2.Text = (string)text3;
			this.H.Visibility = p(m.Count > 1);
			this.i.Text = m.Count.ToString(CultureInfo.CurrentCulture);
		}
		this.a.Children.Clear();
		foreach (global::b.m item in this.m_A.Waiting.Take(2))
		{
			this.a.Children.Add(new AvatarView
			{
				Avatar = item.From.Avatar,
				NameText = item.From.Name,
				Seed = item.From.Uid,
				Size = 18.0,
				Margin = new Thickness((this.a.Children.Count != 0) ? (-5) : 0, 0.0, 0.0, 0.0)
			});
		}
		if (this.m_A.Waiting.Count > 2)
		{
			TextBlock element = new TextBlock
			{
				Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI() + (this.m_A.Waiting.Count - 2),
				Margin = new Thickness(4.0, 0.0, 0.0, 0.0),
				Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSe())
			};
			this.a.Children.Add(element);
		}
	}

	private void d(double P_0)
	{
		this.A.Margin = new Thickness(0.0, this.c.Margin.Top + P_0 - 6.0, 0.0, 0.0);
	}

	private StripPlay Ch()
	{
		if (Strip)
		{
			global::B.g g = this.m_A;
			if ((object)g != null && this.m_A != IslandMode.Hidden)
			{
				if (!g.IsPlaying)
				{
					DateTimeOffset? pausedAt = g.PausedAt;
					if (pausedAt.HasValue)
					{
						DateTimeOffset valueOrDefault = pausedAt.GetValueOrDefault();
						if (DateTimeOffset.UtcNow - valueOrDefault > global::B.u.A)
						{
							return StripPlay.Stopped;
						}
					}
					return StripPlay.Paused;
				}
				return StripPlay.Playing;
			}
		}
		return StripPlay.Stopped;
	}

	private void A(global::b.S P_0)
	{
		StripPlay stripPlay = Ch();
		if (stripPlay != this.m_A)
		{
			this.m_A = stripPlay;
			if (this.m_A != null && this.m_A.Animates && !this.m_x)
			{
				Bx();
			}
		}
		int num;
		if (this.m_aQ && stripPlay != StripPlay.Stopped)
		{
			num = (((object)this.m_A != null) ? 1 : 0);
			if (num != 0)
			{
				A(this.m_A);
			}
		}
		else
		{
			num = 0;
		}
		int num2;
		if (num != 0)
		{
			IReadOnlyList<global::B.f> readOnlyList = this.m_A;
			num2 = ((readOnlyList != null && readOnlyList.Count > 0) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		bool flag = (byte)num2 != 0;
		if (flag != this.m_aq)
		{
			this.m_aq = flag;
			base.Dispatcher.BeginInvoke(new Action(cc));
		}
		a(P_0);
		Ci();
		bool flag2 = flag && stripPlay == StripPlay.Playing;
		if (flag2 && this.m_L == null)
		{
			this.m_L = new DispatcherTimer(TimeSpan.FromMilliseconds(100L), DispatcherPriority.Normal, delegate
			{
				global::b.S s = this.m_A;
				if (s != null)
				{
					a(s);
				}
			}, base.Dispatcher);
		}
		DispatcherTimer dispatcherTimer = this.m_L;
		if (dispatcherTimer != null && dispatcherTimer.IsEnabled != flag2)
		{
			dispatcherTimer.IsEnabled = flag2;
		}
	}

	private void a(global::b.S P_0)
	{
		if (this.m_aq)
		{
			global::B.g g = this.m_A;
			if ((object)g != null)
			{
				IReadOnlyList<global::B.f> readOnlyList = this.m_A;
				if (readOnlyList != null && readOnlyList.Count > 0)
				{
					TimeSpan timeSpan = g.A(DateTimeOffset.UtcNow);
					P_0.A(timeSpan + global::b.Q.A);
					P_0.A(true, global::b.Q.A(readOnlyList, timeSpan, g.Duration), !g.IsPlaying);
					return;
				}
			}
		}
		P_0.A(false, global::b.p.A, false);
	}

	private void A(global::B.g P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Title);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Artist);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq());
		defaultInterpolatedStringHandler.AppendFormatted((int)P_0.Duration.TotalSeconds);
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (text != this.m_W)
		{
			this.m_W = text;
			A((IReadOnlyList<global::B.f>?)null);
			A(text, P_0);
		}
	}

	private void CI()
	{
		this.f.Visibility = p(!Strip);
		this.G.Visibility = p(Strip);
		TextBlock textBlock = this.G;
		int num;
		if (Strip)
		{
			global::B.g g = this.m_A;
			num = (((object)g != null && !g.IsPlaying) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		textBlock.Visibility = p((byte)num != 0);
		this.G.Text = global::a.A.TopBar_Paused;
		AgentLogo agentLogo = this.B;
		int num2;
		if (Strip)
		{
			global::B.g g = this.m_A;
			if ((object)g != null && g.IsPlaying)
			{
				num2 = 14;
				goto IL_00a7;
			}
		}
		num2 = 0;
		goto IL_00a7;
		IL_00a7:
		agentLogo.Margin = new Thickness(10.0, 0.0, num2, 0.0);
		this.H.Visibility = p(!Strip || !this.m_aq);
		Ci();
	}

	private void Ci()
	{
		if (Strip)
		{
			global::B.g g = this.m_A;
			if ((object)g != null && g.Duration.TotalSeconds > 0.0)
			{
				double num = Math.Clamp(g.A(DateTimeOffset.UtcNow).TotalSeconds / g.Duration.TotalSeconds, 0.0, 1.0);
				this.g.Width = Math.Max(0.0, this.G.ActualWidth * num);
			}
		}
	}

	private static bool A(System.Windows.IDataObject P_0, out string? text)
	{
		text = null;
		try
		{
			if (!P_0.GetDataPresent(System.Windows.DataFormats.UnicodeText, autoConvert: true))
			{
				return false;
			}
			text = P_0.GetData(System.Windows.DataFormats.UnicodeText, autoConvert: true) as string;
			return true;
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
		{
			return true;
		}
	}

	private void A(string? text, System.Windows.DragEventArgs P_1)
	{
		bool flag = this.m_A != null;
		bool lanAvailable = LanAvailable;
		bool flag2 = this.m_A != null && FriendsReady;
		if (!flag && !lanAvailable && !flag2)
		{
			return;
		}
		(int, int)? tuple = this.m_A;
		P_1.Effects = ((!tuple.HasValue) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
		P_1.Handled = true;
		if (!this.m_at)
		{
			this.m_at = true;
			this.m_aR = true;
			this.m_aI = text;
			this.m_u = flag;
			this.m_V = lanAvailable;
			this.m_D = false;
			this.m_l = flag2;
			this.m_A = null;
			this.m_ar = false;
			this.m_P = -1;
			this.m_ad = flag;
			this.m_A = PersonalCard.None;
			C(Array.Empty<string>());
			this.m_d = (this.m_W = (this.m_M = (this.m_aE = false)));
			this.m_aV = (this.m_aU = (this.m_au = false));
			this.m_v = !flag;
			tuple = this.m_A;
			if (!tuple.HasValue)
			{
				this.m_aK = null;
			}
			this.m_m.Stop();
			cc();
		}
	}

	private void A(System.Windows.IDataObject P_0)
	{
		this.m_aR = false;
		string text2;
		string text = ((A(P_0, out text2) && text2 != null) ? text2 : this.m_aI);
		this.m_aI = null;
		if (!string.IsNullOrWhiteSpace(text))
		{
			(int, int)? tuple = this.m_A;
			if (!tuple.HasValue)
			{
				if (text.Length > 10000)
				{
					this.m_A = (global::a.A.A(global::a.A.Text_TooLongDropped, e(10000)), string.Empty, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.4));
					this.m_A = this.m_A.Value.Until;
					cc();
					q();
				}
				else if (!n(text))
				{
					if (this.m_l && this.m_M)
					{
						this.m_M = false;
						s(text);
					}
					else if (this.m_V && this.m_v)
					{
						LanPeer to = ((!this.m_W) ? null : this.m_A?.Peer);
						this.m_W = false;
						A(text, to);
					}
					else if (this.m_u)
					{
						S(text);
					}
					else
					{
						cc();
						q();
					}
				}
				return;
			}
		}
		cc();
		q();
	}

	private void CJ()
	{
		object obj;
		if (this.m_aR)
		{
			string text = this.m_aI;
			if (text != null)
			{
				obj = T(text);
				goto IL_001b;
			}
		}
		obj = null;
		goto IL_001b;
		IL_001b:
		Uri uri = (Uri)obj;
		Viewbox viewbox = this.A;
		Visibility visibility = (this.S.Visibility = p((object)uri != null));
		viewbox.Visibility = visibility;
		this.I.Visibility = p(TextTooLong);
		this.R.SetResourceReference(TextBlock.ForegroundProperty, TextTooLong ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		this.R.FontWeight = (TextTooLong ? FontWeights.SemiBold : FontWeights.Normal);
		if (this.m_aR)
		{
			string text2 = this.m_aI;
			if (text2 == null)
			{
				this.r.Text = global::a.A.Text_DropHeaderUnknown;
				this.R.Text = string.Empty;
			}
			else if ((object)uri != null)
			{
				this.r.Text = global::a.A.A(global::a.A.Text_DropHeaderLink, string.Empty).TrimEnd();
				this.S.Text = uri.Host;
				this.R.Text = global::a.A.Text_Link;
			}
			else
			{
				this.r.Text = global::a.A.A(global::a.A.Text_DropHeader, A(text2, 34));
				this.R.Text = global::a.A.A(global::a.A.Text_Characters, e(text2.Length));
			}
			this.s.Text = global::a.A.A(global::a.A.Text_TooLong, e(10000));
		}
	}

	private void Cj()
	{
		bool textTooLong = TextTooLong;
		(Grid, Border, System.Windows.Shapes.Rectangle, bool)[] array = new(Grid, Border, System.Windows.Shapes.Rectangle, bool)[4]
		{
			(this.I, this.i, this.C, this.m_u && (!this.m_V || !this.m_v) && !this.m_M),
			(this.i, this.K, this.c, this.m_V && this.m_v && !this.m_M),
			(this.j, this.l, this.D, this.m_M),
			(this.K, this.m, this.d, this.m_aE)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(Grid, Border, System.Windows.Shapes.Rectangle, bool) tuple = array[i];
			Grid item = tuple.Item1;
			Border item2 = tuple.Item2;
			System.Windows.Shapes.Rectangle item3 = tuple.Item3;
			bool item4 = tuple.Item4;
			item.Opacity = ((textTooLong && !item4) ? 0.42 : 1.0);
			if (textTooLong)
			{
				item3.StrokeDashArray = (item4 ? null : new DoubleCollection { 4.0, 3.0 });
				item3.SetResourceReference(Shape.StrokeProperty, item4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
				item2.SetResourceReference(Border.BackgroundProperty, item4 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amU() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
				ScaleTransform obj = (ScaleTransform)item.RenderTransform;
				obj.BeginAnimation(ScaleTransform.ScaleXProperty, null);
				obj.BeginAnimation(ScaleTransform.ScaleYProperty, null);
				item.Tag = null;
			}
		}
		if (!textTooLong)
		{
			System.Windows.Shapes.Rectangle[] array2 = new System.Windows.Shapes.Rectangle[3] { this.C, this.c, this.D };
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].StrokeDashArray = new DoubleCollection { 4.0, 3.0 };
			}
			array2 = ((!PersonalSignedIn) ? Array.Empty<System.Windows.Shapes.Rectangle>() : new System.Windows.Shapes.Rectangle[1] { this.d });
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].StrokeDashArray = new DoubleCollection { 4.0, 3.0 };
			}
		}
	}

	private async Task S(string P_0)
	{
		ShareClient shareClient = this.m_A;
		cc();
		q();
		var (sentFile, text) = await A(shareClient, P_0);
		if ((object)sentFile == null)
		{
			Ct().A(a(P_0, 20), text ?? global::a.A.Upload_Failed);
			return;
		}
		bool flag = global::c.a.A(sentFile.Url.AbsoluteUri);
		this.m_A.Add(sentFile);
		CT();
		this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atV());
		C(global::a.A.Text_Ready, global::a.A.A(global::a.A.Text_Characters, e(P_0.Length)));
		N();
		Ct().A(sentFile, flag);
	}

	private static async Task<(SentFile? Sent, string? Failure)> A(ShareClient P_0, string P_1)
	{
		try
		{
			return (Sent: await P_0.SendTextAsync(P_1, CancellationToken.None), Failure: null);
		}
		catch (ShareException ex)
		{
			return (Sent: null, Failure: (ex.StatusCode == HttpStatusCode.TooManyRequests) ? global::a.A.Upload_RateLimited : global::a.A.Upload_Failed);
		}
		catch (CryptographicException)
		{
			return (Sent: null, Failure: global::a.A.Upload_Failed);
		}
	}

	private void A(string P_0, LanPeer? to)
	{
		this.m_ai = P_0;
		this.m_f = (this.m_G = 0);
		this.m_A = new List<string>();
		this.m_b.Clear();
		if ((object)to != null)
		{
			this.m_b.Add(to.Id);
		}
		this.m_w = (object)to != null;
		this.m_A = null;
		this.m_A?.A();
		this.m_A?.A();
		this.m_m.Stop();
		cc();
		BP();
	}

	private async Task A(LanFileService P_0, List<LanPeer> P_1, string P_2, Dictionary<string, (LanPeer Peer, string Status, bool Finished)> sends)
	{
		(LanPeer, LanSendResult)[] array = await Task.WhenAll(P_1.Select(async delegate(LanPeer lanPeer)
		{
			LanSendResult lanSendResult = await P_0.SendTextAsync(lanPeer, P_2, CancellationToken.None);
			Dictionary<string, (LanPeer, string, bool)> sends2 = sends;
			string id = lanPeer.Id;
			string text = lanSendResult switch
			{
				LanSendResult.Delivered => global::a.A.Text_Copied, 
				LanSendResult.Declined => global::a.A.Lan_Declined, 
				_ => global::a.A.Lan_Failed, 
			};
			A(sends2, id, text, true);
			return (peer: lanPeer, result: lanSendResult);
		}));
		if (sends != this.m_A && this.m_A != null)
		{
			return;
		}
		if (array.Any(((LanPeer peer, LanSendResult result) r) => r.result == LanSendResult.Delivered))
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.att());
			N();
		}
		string item;
		bool flag;
		if (array == null || array.Length != 1)
		{
			(item, flag) = A(array.Select(delegate((LanPeer peer, LanSendResult result) r)
			{
				global::A.v item2 = new global::A.v(r.peer.Id, r.peer.Name, Pc: true, r.peer.Avatar, Active: false);
				return (item2, r.result switch
				{
					LanSendResult.Delivered => CaptureOutcome.Delivered, 
					LanSendResult.Declined => CaptureOutcome.Declined, 
					_ => CaptureOutcome.Failed, 
				});
			}).ToList(), null);
		}
		else
		{
			(LanPeer, LanSendResult) tuple2 = array[0];
			(item, flag) = tuple2.Item2 switch
			{
				LanSendResult.Delivered => (global::a.A.A(global::a.A.Text_CopiedBy, tuple2.Item1.Name), false), 
				LanSendResult.Declined => (global::a.A.A(global::a.A.Text_DeclinedBy, tuple2.Item1.Name), true), 
				_ => (global::a.A.A(global::a.A.Shot_SendFailed, tuple2.Item1.Name), true), 
			};
		}
		this.m_A = (item, a(P_2, 14), DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.6));
		this.m_A = (flag ? new DateTimeOffset?(this.m_A.Value.Until) : ((DateTimeOffset?)null));
		if (sends == this.m_A)
		{
			Bq();
		}
		else
		{
			cc();
		}
	}

	private void s(string P_0)
	{
		this.m_aJ = P_0;
		this.m_e = null;
		this.m_a.Clear();
		this.m_A?.A();
		this.m_A?.A();
		this.m_m.Stop();
		cc();
	}

	private async Task a(string P_0, IReadOnlyList<FriendInfo> P_1)
	{
		cc();
		var (sentFile, text) = await A(this.m_A, P_0);
		if ((object)sentFile == null)
		{
			Ct().A(a(P_0, 20), text ?? global::a.A.Upload_Failed);
			return;
		}
		foreach (FriendInfo item in P_1)
		{
			this.m_a?.Invoke(item.Uid, sentFile.Code);
		}
		this.m_A.Add(sentFile);
		CT();
		this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atT());
		string text2 = ((P_1.Count == 1) ? global::a.A.A(global::a.A.Island_SentTo, (P_1[0].Name ?? global::a.A.Friends_Unnamed).Split(' ')[0]) : global::a.A.A(global::a.A.Friends_SentToMany, P_1.Count));
		C(text2, a(P_0, 14));
		N();
	}

	internal static string A(string P_0, int P_1)
	{
		string text = Regex.Replace(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.f(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA()).Trim();
		if (text.Length > P_1)
		{
			return text.Substring(0, P_1 - 1).TrimEnd() + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS();
		}
		return text;
	}

	internal static string a(string P_0, int P_1)
	{
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arG() + A(P_0, P_1) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arg();
	}

	internal static string e(int P_0)
	{
		return P_0.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BZ(), global::a.A.Culture ?? CultureInfo.CurrentUICulture);
	}

	internal static Uri? T(string P_0)
	{
		if (!Regex.IsMatch(P_0.Trim(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSF(), RegexOptions.IgnoreCase) || !Uri.TryCreate(P_0.Trim(), UriKind.Absolute, out Uri result))
		{
			return null;
		}
		return result;
	}

	private void CK()
	{
		this.F.MouseLeftButtonUp += delegate(object P_0, MouseButtonEventArgs P_1)
		{
			if (ToolsNotice)
			{
				this.m_g?.Invoke();
				P_1.Handled = true;
			}
		};
	}

	private void Ck()
	{
		bool toolsZoneShown = ToolsZoneShown;
		this.k.Visibility = p(toolsZoneShown);
		this.C.Width = new GridLength(toolsZoneShown ? 1 : 0, GridUnitType.Star);
		this.h.Data = global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSf());
		this.y.Text = global::a.A.Tools_Title;
		this.Z.Text = this.m_A?.Hint ?? string.Empty;
		AutomationProperties.SetName(this.k, ToolsStripOpen ? global::a.A.A(global::a.A.Tools_Options, this.m_A.Targets.Count) : global::a.A.A(global::a.A.Tools_ZoneName, string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), this.m_A.Select(System.IO.Path.GetFileName))));
		A(this.k, this.O, this.E, this.h, toolsZoneShown && this.m_ar);
	}

	private void m(bool P_0)
	{
		global::a.W w = this.m_A;
		if ((object)w == null)
		{
			return;
		}
		this.ad.Text = global::a.A.Tools_DropOnOne;
		this.aD.Text = global::a.A.Tools_OpensInWindow;
		AutomationProperties.SetName(this.m, global::a.A.A(global::a.A.Tools_Options, w.Targets.Count));
		if (P_0 || this.m_A.Count != w.Targets.Count)
		{
			int count = w.Targets.Count;
			int num = ((count >= 4) ? 174 : ((count == 3) ? 236 : 0));
			this.m.Width = Math.Max(DropWidth - 36.0, count * num + (count - 1) * 10);
			this.D.ScrollToHorizontalOffset(0.0);
			this.m.Children.Clear();
			this.m.ColumnDefinitions.Clear();
			this.m_A.Clear();
			global::b.Z.a();
			DateTimeOffset now = DateTimeOffset.Now;
			for (int i = 0; i < w.Targets.Count; i++)
			{
				global::a.v v = w.Targets[i];
				bool flag = global::b.Z.Limited && global::b.Z.A(v.Id) && !v.Locked;
				bool flag2 = flag && global::b.Z.Offline;
				bool flag3 = flag && !flag2 && global::b.Z.a(v.Id);
				bool flag4 = w.Targets.Count == 4;
				this.m.ColumnDefinitions.Add(new ColumnDefinition());
				Border border = new Border
				{
					Height = 88.0,
					CornerRadius = new CornerRadius(18.0),
					Padding = new Thickness(flag4 ? 10 : 12),
					Margin = new Thickness((i != 0) ? 5 : 0, 0.0, (i != w.Targets.Count - 1) ? 5 : 0, 0.0),
					BorderThickness = new Thickness(1.5),
					RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
					RenderTransform = new ScaleTransform()
				};
				string A = v.Id;
				Border border2 = IslandWindow.A((A == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDM() : (global::a.V.All.FirstOrDefault((global::a.u u) => u.Id == A)?.Icon ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acd()), flag4 ? 40 : 56, flag4 ? 12 : 16, v.Id == null, flag4 ? 20 : 26);
				border2.Margin = new Thickness(0.0, 0.0, flag4 ? 8 : 12, 0.0);
				DockPanel.SetDock(border2, Dock.Left);
				StackPanel stackPanel = new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center
				};
				TextBlock textBlock = global::a.Z.A(v.Name, flag4 ? 13.0 : 13.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), FontWeights.Bold);
				TextBlock textBlock2 = global::a.Z.A(v.Sub, 11.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv(), null);
				textBlock2.Margin = new Thickness(0.0, 3.0, 0.0, 0.0);
				textBlock2.MaxHeight = 32.0;
				textBlock2.TextTrimming = TextTrimming.CharacterEllipsis;
				stackPanel.Children.Add(textBlock);
				if (flag3 || flag2)
				{
					TextBlock textBlock3 = global::a.Z.A(flag2 ? global::a.A.Tools_NeedsConnection : global::a.A.A(global::a.A.Tools_FreeAgain, global::b.Z.A(now, true)), 11.5, flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKk(), FontWeights.SemiBold);
					textBlock3.MaxHeight = 32.0;
					textBlock3.TextTrimming = TextTrimming.CharacterEllipsis;
					Border border3 = global::a.Z.A(flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acy() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCw(), flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKk(), 12.0, 2.0);
					border3.VerticalAlignment = VerticalAlignment.Top;
					border3.Margin = new Thickness(0.0, 2.0, 5.0, 0.0);
					stackPanel.Children.Add(new DockPanel
					{
						Margin = new Thickness(0.0, 3.0, 0.0, 0.0),
						Children = 
						{
							(UIElement)border3,
							(UIElement)textBlock3
						}
					});
				}
				else
				{
					stackPanel.Children.Add(textBlock2);
				}
				if (v.Start && !v.Locked && !flag3 && !flag2)
				{
					System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
					{
						Data = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSG()),
						Width = 8.0,
						Height = 8.0,
						Stretch = Stretch.Uniform,
						Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
						VerticalAlignment = VerticalAlignment.Center
					};
					path.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiW());
					TextBlock textBlock4 = global::a.Z.A(global::a.A.Tools_StartsNow, 11.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiW(), FontWeights.Bold);
					textBlock4.TextWrapping = TextWrapping.NoWrap;
					stackPanel.Children.Add(new StackPanel
					{
						Orientation = System.Windows.Controls.Orientation.Horizontal,
						Margin = new Thickness(0.0, 3.0, 0.0, 0.0),
						Children = 
						{
							(UIElement)path,
							(UIElement)textBlock4
						}
					});
					textBlock2.MaxHeight = 16.0;
				}
				DockPanel dockPanel = new DockPanel
				{
					IsHitTestVisible = false,
					Children = 
					{
						(UIElement)border2,
						(UIElement)stackPanel
					}
				};
				if (flag)
				{
					textBlock.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
					double num2 = 6.5 - border.Padding.Top;
					border.Child = new Grid
					{
						IsHitTestVisible = false,
						Children = 
						{
							(UIElement)dockPanel,
							(UIElement)new PremiumBadge
							{
								Width = 16.0,
								Height = 15.0,
								Still = true,
								HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
								VerticalAlignment = VerticalAlignment.Top,
								Margin = new Thickness(0.0, num2, num2, 0.0)
							}
						}
					};
				}
				else
				{
					border.Child = dockPanel;
				}
				Grid.SetColumn(border, i);
				this.m.Children.Add(border);
				this.m_A.Add((border, border2, textBlock2));
				AutomationProperties.SetName(border, v.Locked ? global::a.A.A(global::a.A.Tools_Unavailable, v.Name, v.Sub) : (flag2 ? global::a.A.A(global::a.A.Tools_PremiumOfflineName, v.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + v.Sub) : (flag3 ? (global::a.A.A(global::a.A.Tools_PremiumUsedName, v.Name, global::b.Z.A(now)) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + global::a.A.Tools_PremiumDropName) : ((flag ? global::a.A.A(global::a.A.Tools_PremiumLeft, v.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + v.Sub) : (v.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CF() + v.Sub)) + (v.Start ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Tools_StartsNow) : string.Empty)))));
			}
			if (w.Targets.Count == 1)
			{
				this.m.ColumnDefinitions.Add(new ColumnDefinition());
			}
		}
		for (int num3 = 0; num3 < this.m_A.Count; num3++)
		{
			(Border Card, Border Art, TextBlock Sub) tuple = this.m_A[num3];
			Border item = tuple.Card;
			Border item2 = tuple.Art;
			TextBlock item3 = tuple.Sub;
			bool locked = w.Targets[num3].Locked;
			this.A(item3, locked);
			this.A(item, item2, this.m_P == num3 && !locked, locked, false);
		}
		if (!P_0)
		{
			return;
		}
		this.g.Visibility = Visibility.Visible;
		global::a.Z.A(this.g, 0.0, 8.0, 400.0);
		for (int num4 = 0; num4 < this.m_A.Count; num4++)
		{
			if (Motion.Enabled)
			{
				IslandWindow.A((UIElement)this.m_A[num4].Card, (double)(num4 * 60));
			}
			else
			{
				this.m_A[num4].Card.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(200L)));
			}
		}
	}

	internal static Border A(string P_0, double P_1, double P_2, bool P_3 = false, double P_4 = 20.0, double P_5 = 1.8)
	{
		Border border = global::a.Z.A(P_0, P_1, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV(), P_4, P_5);
		border.CornerRadius = new CornerRadius(P_2);
		border.Margin = new Thickness(0.0);
		border.SetResourceReference(Border.BackgroundProperty, P_3 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRQ() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		if (P_3)
		{
			border.Background = System.Windows.Media.Brushes.Transparent;
			border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
			border.BorderThickness = new Thickness(1.5);
		}
		return border;
	}

	private void b(System.Windows.DragEventArgs P_0)
	{
		double num = P_0.GetPosition(this.D).X;
		A((!(this.D.ScrollableWidth <= 0.0)) ? ((num < 40.0) ? (-1) : ((num > this.D.ActualWidth - 40.0) ? 1 : 0)) : 0, this.D);
		int num2 = this.m_A.FindIndex(delegate((Border Card, Border Art, TextBlock Sub) c)
		{
			System.Windows.Point position = P_0.GetPosition(c.Card);
			return position.X >= 0.0 && position.Y >= 0.0 && position.X <= c.Card.ActualWidth && position.Y <= c.Card.ActualHeight;
		});
		if (num2 != this.m_P)
		{
			this.m_P = num2;
			cc();
		}
	}

	private void D(IReadOnlyList<string> P_0)
	{
		global::a.v v = ((this.m_P < 0) ? null : this.m_A?.Targets[this.m_P]);
		ICompanionLog? log = Log;
		if (log != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSg());
			defaultInterpolatedStringHandler.AppendFormatted(v?.Id ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDM());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSH());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Count);
			log.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Border border = ((this.m_P >= 0 && this.m_P < this.m_A.Count) ? this.m_A[this.m_P].Card : null);
		this.m_ar = false;
		this.m_P = -1;
		if ((object)v != null && v.Id == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acX() && !v.Locked)
		{
			(int, int)? tuple = this.m_A;
			if (!tuple.HasValue && P_0 != null && P_0.Count == 1)
			{
				string text = P_0[0];
				ScaleTransform scaleTransform = (border?.RenderTransform as ScaleTransform) ?? (border?.RenderTransform as TransformGroup)?.Children.OfType<ScaleTransform>().FirstOrDefault();
				if (border != null && scaleTransform != null && Motion.Enabled)
				{
					border.SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs());
					DoubleAnimation animation = new DoubleAnimation(0.96, 1.0, TimeSpan.FromMilliseconds(120L))
					{
						EasingFunction = Motion.EaseOut
					};
					scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
					scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
				}
				f(text).ContinueWith(delegate(Task task)
				{
					Log?.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asA(), task.Exception.GetBaseException());
				}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.FromCurrentSynchronizationContext());
				return;
			}
		}
		this.m_aK = null;
		this.m_az = false;
		this.m_BB = true;
		this.m_aS = true;
		cc();
		q();
		if ((object)v == null || !v.Locked)
		{
			Func<string?, IReadOnlyList<string>?, bool, bool>? func = this.m_A;
			if (func != null && !func(v?.Id, P_0, v?.Start ?? false))
			{
				CL();
			}
		}
	}

	private void CL()
	{
		this.m_A = (global::a.A.Tools_OpenedIn, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSh() + global::a.A.Tools_Title, DateTimeOffset.UtcNow.AddSeconds(1.6));
		this.m_e = (this.m_d = this.m_A.Value.Until);
		this.m_m = 300.0;
		this.m_aS = true;
		cc();
	}

	private void Cl()
	{
		bool toolsNotice = ToolsNotice;
		this.h.Visibility = p(toolsNotice);
		System.Windows.Shapes.Path path = this.a;
		Visibility visibility = (this.B.Visibility = p(this.m_aA && !toolsNotice));
		path.Visibility = visibility;
		this.F.Cursor = (toolsNotice ? System.Windows.Input.Cursors.Hand : System.Windows.Input.Cursors.Arrow);
		if (toolsNotice)
		{
			Ellipse ellipse = this.d;
			System.Windows.Shapes.Path path2 = this.F;
			Visibility visibility3 = (this.N.Visibility = Visibility.Collapsed);
			visibility = (path2.Visibility = visibility3);
			ellipse.Visibility = visibility;
			AutomationProperties.SetName(this.F, global::a.A.Tools_OpenedIn + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + global::a.A.Tools_Title);
		}
	}

	private void OnToolsMenuClick(object sender, RoutedEventArgs e)
	{
		if (ToolsMenuOpen)
		{
			Cm();
		}
		else
		{
			CM();
		}
	}

	private void CM()
	{
		if (this.m_B == null)
		{
			this.m_B = global::b.T.A();
			this.m_B.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			this.m_C = new Grid
			{
				Background = System.Windows.Media.Brushes.Transparent,
				Children = { (UIElement)this.m_B }
			};
			this.m_C.MouseEnter += OnShellMouseEnter;
			this.m_C.MouseLeave += OnShellMouseLeave;
			this.A.Child = this.m_C;
			this.A.PlacementTarget = this.K;
			this.A.Opened += delegate
			{
				global::b.f.A(this.A, !this.m_Bb);
			};
			this.A.Expanded = () => ToolsMenuOpen;
			this.A.ExpandMenu = CM;
			this.A.CollapseMenu = Cm;
			base.PreviewMouseDown += delegate
			{
				if (ToolsMenuOpen && !this.A.IsMouseOver && !PointerOnToolsMenu)
				{
					Cm();
				}
			};
		}
		global::b.Z.a();
		bool flag = TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: var color } && global::b.W.A(System.Drawing.Color.FromArgb(color.R, color.G, color.B)) > 0.5;
		this.m_B.Child = global::b.T.A(null, flag, delegate(string? P_0)
		{
			Cm();
			this.m_A?.Invoke(P_0, null, arg3: false);
		});
		this.m_B.UpdateLayout();
		System.Windows.Point point = this.A.TranslatePoint(new System.Windows.Point(0.0, 0.0), this.K);
		double num = point.X + this.A.ActualWidth / 2.0;
		this.A.HorizontalOffset = Math.Clamp(num - 260.0, 8.0, Math.Max(8.0, this.K.ActualWidth - 528.0)) - 20.0;
		this.A.VerticalOffset = point.Y + this.A.ActualHeight + 8.0 - 20.0;
		this.A.IsOpen = true;
		this.A.A();
		global::b.T.A(this.m_B, Math.Clamp((num - this.A.HorizontalOffset - 20.0) / 520.0, 0.0, 1.0));
	}

	private void Cm()
	{
		if (ToolsMenuOpen)
		{
			this.A.IsOpen = false;
		}
	}

	private void OnToolsMenuClosed(object? sender, EventArgs e)
	{
		this.A.A();
		if (this.m_A == IslandMode.Expanded)
		{
			q();
		}
	}

	internal static bool a(bool P_0, bool P_1)
	{
		return P_0 && P_1;
	}

	internal static int E(double P_0)
	{
		return (int)Math.Ceiling(37.0 * P_0 - 0.001);
	}

	public void b(string? P_0, string? P_1)
	{
		this.m_a = (Screenshot: P_0, Record: P_1);
		Cn();
	}

	private void CN()
	{
		if (!Strip || this.m_BC || !base.IsLoaded)
		{
			this.m_A?.A();
		}
		else
		{
			if (this.m_A == null)
			{
				this.m_A = new global::b.r();
				this.m_A.Changed += delegate
				{
					double? num2 = this.m_a;
					if (!num2.HasValue)
					{
						base.Top = RowTop;
					}
					Cn();
				};
			}
			Screen islandScreen = IslandScreen;
			this.m_A.A(islandScreen.Bounds, E(A(islandScreen)));
		}
		if (base.IsLoaded)
		{
			double? num = this.m_a;
			if (!num.HasValue)
			{
				base.Top = RowTop;
			}
		}
		Cn();
	}

	private void Cn()
	{
		System.Drawing.Rectangle? rectangle = this.m_A?.Reserved;
		if (rectangle.HasValue)
		{
			System.Drawing.Rectangle valueOrDefault = rectangle.GetValueOrDefault();
			if (Strip && !this.m_BC && base.IsVisible && this.m_A != IslandMode.Hidden)
			{
				if (this.m_A == null)
				{
					this.m_A = Co();
				}
				this.m_A.ShowInCapture = this.m_Bb;
				this.m_A.A(valueOrDefault, Screen.FromRectangle(valueOrDefault).Bounds);
				this.m_A.A(new WindowInteropHelper(this).Handle);
				CO();
				global::C.R r = this.m_A;
				global::C.R r2 = ((r != null && r.Active) ? r : null);
				global::b.S s = this.m_A;
				bool clipboardActive = ClipboardActive;
				bool screenshot = this.m_G;
				bool record = this.m_an;
				bool notesActive = NotesActive;
				bool hub = this.m_A != null;
				RecordingPhase recordingPhase = this.m_A;
				bool flag = (uint)(recordingPhase - 2) <= 1u;
				bool recording = flag;
				int count = this.m_A.Count;
				bool hubOpen = HubOpen;
				bool water = r2 != null;
				int waterMl = r2?.Data.Today.Ml ?? 0;
				int goalMl = r2?.Settings.GoalMl ?? 0;
				int cupMl = r2?.Settings.CupMl ?? 0;
				string item = this.m_a.Screenshot;
				string item2 = this.m_a.Record;
				bool islandLight = TryFindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()) is SolidColorBrush { Color: var color } && global::b.W.A(System.Drawing.Color.FromArgb(color.R, color.G, color.B)) > 0.5;
				global::C.R r3 = this.m_A;
				StripGarden garden;
				if (r3 != null)
				{
					if (!r3.Active)
					{
						global::C.O data = r3.Data;
						garden = ((data == null || data.SetUp) ? StripGarden.Off : StripGarden.New);
					}
					else
					{
						garden = StripGarden.On;
					}
				}
				else
				{
					garden = StripGarden.Hidden;
				}
				s.A(new global::b.s(clipboardActive, screenshot, record, notesActive, hub, recording, count, hubOpen, water, waterMl, goalMl, cupMl, item, item2, islandLight, garden, this.m_aj, this.m_a, this.m_aT, this.m_A != null && OpenInbox != null, this.m_A));
				A(this.m_A);
				return;
			}
		}
		this.m_A?.I();
		this.m_L?.Stop();
		this.m_A = StripPlay.Stopped;
	}

	private void CO()
	{
		if (this.m_A == null)
		{
			return;
		}
		System.Drawing.Rectangle? rectangle = this.m_A?.Reserved;
		if (rectangle.HasValue)
		{
			System.Drawing.Rectangle valueOrDefault = rectangle.GetValueOrDefault();
			if (IslandScreen.Bounds.Contains(valueOrDefault.Location))
			{
				double dpiScaleX = VisualTreeHelper.GetDpi(this).DpiScaleX;
				this.m_A.a(((base.Left + base.Width / 2.0) * dpiScaleX - (double)valueOrDefault.X) / dpiScaleX);
			}
		}
	}

	private global::b.S Co()
	{
		global::b.S obj = new global::b.S();
		obj.ClipboardClicked += delegate
		{
			this.m_A = IslandTab.Clipboard;
			CP();
		};
		obj.ScreenshotClicked += delegate
		{
			this.m_B?.Invoke();
		};
		obj.RecordClicked += delegate
		{
			RecordingPhase recordingPhase = this.m_A;
			bool flag = (uint)(recordingPhase - 2) <= 1u;
			(flag ? this.m_E : this.m_f)?.Invoke();
		};
		obj.ToolsClicked += delegate(string? P_0)
		{
			this.m_A?.Invoke(P_0, null, arg3: false);
		};
		obj.NoteClicked += delegate
		{
			A((global::B.D?)null);
		};
		obj.HubClicked += delegate
		{
			OnReceiveClick(this, new RoutedEventArgs());
		};
		obj.PhoneClicked += delegate
		{
			OnPhoneClick(this, new RoutedEventArgs());
		};
		obj.WaterClicked += delegate
		{
			OnPotClick(this, new RoutedEventArgs());
		};
		obj.SettingsClicked += delegate
		{
			this.m_b?.Invoke();
		};
		obj.GardenClicked += delegate(StripGarden P_0)
		{
			switch (P_0)
			{
			case StripGarden.New:
				aM();
				break;
			case StripGarden.Off:
				aP();
				break;
			}
		};
		obj.UpdateClicked += delegate
		{
			this.m_H?.Invoke();
		};
		obj.UpdateLater += delegate
		{
			this.m_h?.Invoke();
		};
		obj.BluetoothSettingsClicked += D;
		obj.ChooseBatteriesClicked += delegate
		{
			this.m_A?.Invoke();
		};
		obj.LyricsClicked += delegate
		{
			this.m_A = IslandTab.Now;
			CP();
		};
		obj.A(Strip ? global::b.D.a(this.m_X) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl(), this.m_A?.Cover ?? (Colors.White, Colors.White));
		return obj;
	}

	private void CP()
	{
		this.m_M.Stop();
		this.m_BB = false;
		this.m_az = true;
		cc();
		this.m_m.Stop();
		this.m_m.Interval = TimeSpan.FromSeconds(3L);
		this.m_m.Start();
	}

	private void Cp()
	{
		this.m_A?.Close();
		this.m_A = null;
		this.m_A?.Dispose();
		this.m_A = null;
	}

	private static double A(Screen P_0)
	{
		if (A(A(new J
		{
			A = P_0.Bounds.X + P_0.Bounds.Width / 2,
			a = P_0.Bounds.Y + P_0.Bounds.Height / 2
		}, 2u), 0, out var num, out var _) != 0)
		{
			return 1.0;
		}
		return (double)num / 96.0;
	}

	[DllImport("user32.dll", EntryPoint = "MonitorFromPoint")]
	private static extern nint A(J P_0, uint P_1);

	[DllImport("shcore.dll", EntryPoint = "GetDpiForMonitor")]
	private static extern int A(nint P_0, int P_1, out uint P_2, out uint P_3);

	public void A(string? P_0, int? P_1, bool P_2 = false)
	{
		this.m_aj = P_0;
		this.m_a = P_1;
		this.m_aT = P_2;
		Cn();
		if (this.m_A != IslandMode.Hidden)
		{
			cc();
		}
	}

	private void C(IslandMode P_0)
	{
		bool flag = this.m_aj != null;
		Ellipse ellipse = this.g;
		bool flag2 = flag;
		if (flag2)
		{
			bool flag3 = (uint)(P_0 - 1) <= 2u;
			flag2 = flag3;
		}
		ellipse.Visibility = p(flag2);
		CQ();
		this.v.Visibility = p(flag);
		if (flag)
		{
			int? num = this.m_a;
			bool flag4 = num.HasValue;
			this.e.Visibility = p(!flag4);
			TextBlock textBlock = this.ao;
			num = this.m_a;
			string text;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				text = global::a.A.A(global::a.A.About_Downloading, valueOrDefault);
			}
			else
			{
				text = global::a.A.A(global::a.A.Island_Update_Ready, this.m_aj);
			}
			textBlock.Text = text;
		}
	}

	private void CQ()
	{
		double num = ((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width);
		double num2 = ((this.c.ActualHeight > 0.0) ? this.c.ActualHeight : this.c.Height);
		this.g.RenderTransform = new TranslateTransform(num / 2.0 - 9.0, this.c.Margin.Top + (num2 - this.g.Height) / 2.0);
	}

	private void Cq()
	{
		this.Q.Content = global::a.A.Island_Update_Now;
		this.p.Content = global::a.A.Island_Update_Later;
	}

	private void OnUpdateNow(object sender, RoutedEventArgs e)
	{
		this.m_H?.Invoke();
	}

	private void OnUpdateLater(object sender, RoutedEventArgs e)
	{
		this.m_h?.Invoke();
	}

	private void C(string P_0, string P_1)
	{
		this.m_A = (P_0, P_1, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.6));
		cc();
	}

	private void OnShellDragEnter(object sender, System.Windows.DragEventArgs e)
	{
		this.m_p++;
		if (this.m_f)
		{
			return;
		}
		long? num = this.m_A;
		if (num.HasValue || (!this.m_at && this.m_A == IslandView.Expanded && (this.m_a || PhotoPaneShown)))
		{
			return;
		}
		if (LanPicking || FriendPicking)
		{
			e.Effects = System.Windows.DragDropEffects.None;
			e.Handled = true;
			return;
		}
		if (!this.m_at && !A(e.GetPosition(this.c)))
		{
			e.Effects = System.Windows.DragDropEffects.None;
			e.Handled = true;
			return;
		}
		(int, int)? tuple;
		if (this.m_at && !this.m_aR)
		{
			tuple = this.m_A;
			e.Effects = ((!tuple.HasValue) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
			e.Handled = true;
			return;
		}
		IReadOnlyList<string> readOnlyList = a(e.Data);
		if (readOnlyList.Count == 0 && A(e.Data, out string text))
		{
			A(text, e);
			return;
		}
		bool flag = readOnlyList.Any(global::A.q.A);
		string text2 = (flag ? null : global::A.o.B(readOnlyList));
		string text3 = (flag ? null : (text2 ?? global::A.o.a(readOnlyList)));
		bool flag2 = this.m_A != null && (flag || text3 != null);
		bool flag3 = LanAvailable && readOnlyList.Any((string P_0) => File.Exists(P_0) || Directory.Exists(P_0));
		bool flag4 = this.m_A != null && readOnlyList.Any((string P_0) => File.Exists(P_0) || Directory.Exists(P_0));
		bool flag5 = this.m_A != null && FriendsReady && readOnlyList.Any((string P_0) => File.Exists(P_0) || Directory.Exists(P_0));
		bool flag6 = b(readOnlyList);
		global::a.W w = global::a.w.A(readOnlyList, global::a.Y.A, Directory.Exists, global::a.x.A(readOnlyList), null, flag6, !readOnlyList.Any((string P_0) => System.IO.Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(), StringComparison.OrdinalIgnoreCase)) || global::a.X.Readable);
		bool flag7 = this.m_A != null && readOnlyList.Any((string P_0) => File.Exists(P_0) || Directory.Exists(P_0));
		if (!flag2 && !flag3 && !flag4 && !flag5 && !flag7 && !flag6 && (object)w == null)
		{
			return;
		}
		tuple = this.m_A;
		e.Effects = ((!tuple.HasValue) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
		e.Handled = true;
		if (!this.m_at)
		{
			this.m_at = true;
			this.m_u = flag2;
			this.m_V = flag3;
			this.m_D = flag4;
			this.m_l = flag5;
			this.m_A = w;
			this.m_A = readOnlyList.ToArray();
			this.m_ar = false;
			this.m_P = -1;
			this.m_ad = flag7;
			this.m_A = PersonalCard.None;
			C(readOnlyList);
			this.m_K = flag6;
			this.m_E = (flag6 ? System.IO.Path.GetFileName(readOnlyList[0]) : null);
			this.m_d = null;
			this.m_d = (this.m_W = (this.m_M = (this.m_aE = (this.m_k = false))));
			this.m_aV = !global::C.e.IsPremium && text2 != null;
			this.m_aU = !global::C.e.IsPremium && text2 == null && text3 != null && !Directory.Exists(text3) && N(text3) > global::C.e.CloudFileBytes;
			List<string> list = readOnlyList.Where(File.Exists).ToList();
			this.m_au = !global::C.e.IsPremium && list.Count > 0 && !readOnlyList.Any(Directory.Exists) && list.All((string P_0) => N(P_0) > global::C.e.LanFileBytes);
			this.m_v = !flag2;
			tuple = this.m_A;
			if (!tuple.HasValue)
			{
				this.m_aK = text3;
				this.m_av = text2 != null;
			}
			if (!global::C.e.IsPremium && readOnlyList.Any(Directory.Exists))
			{
				A(readOnlyList, text3);
			}
			this.m_m.Stop();
			cc();
		}
	}

	private void OnShellDragOver(object sender, System.Windows.DragEventArgs e)
	{
		this.m_p++;
		if (!this.m_at)
		{
			OnShellDragEnter(sender, e);
			return;
		}
		(int, int)? tuple = this.m_A;
		e.Effects = ((!tuple.HasValue) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None);
		e.Handled = true;
		A(e);
		if (this.m_ar && this.m_P >= 0 && this.m_A.Targets[this.m_P].Locked)
		{
			e.Effects = System.Windows.DragDropEffects.None;
		}
		if (this.m_u && this.m_V && LanAvailable && (this.m_W || e.GetPosition(this.i).X >= 0.0) != this.m_v)
		{
			this.m_v = !this.m_v;
			BR();
		}
	}

	private bool A(System.Windows.Point P_0)
	{
		(double W, double H, double R) tuple = this.m_A;
		double item = tuple.W;
		double item2 = tuple.H;
		double num = (this.c.ActualWidth - item) / 2.0;
		if (P_0.X >= num && P_0.X <= num + item && P_0.Y >= 0.0)
		{
			return P_0.Y <= item2;
		}
		return false;
	}

	private void OnShellDragLeave(object sender, System.Windows.DragEventArgs e)
	{
		if (!this.m_at)
		{
			return;
		}
		this.m_q = this.m_p;
		if (this.m_l == null)
		{
			this.m_l = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(100L)
			};
			this.m_l.Tick += delegate
			{
				CR();
			};
		}
		this.m_l.Stop();
		this.m_l.Start();
	}

	private void CR()
	{
		if (!this.m_at || this.m_p != this.m_q)
		{
			this.m_l.Stop();
		}
		else if (!Cr() || !global::b.f.a())
		{
			this.m_l.Stop();
			this.m_at = false;
			this.m_aR = false;
			this.m_aI = null;
			this.m_d = (this.m_W = (this.m_M = (this.m_aE = (this.m_ar = (this.m_k = (this.m_K = false))))));
			this.m_a?.Cancel();
			(int, int)? tuple = this.m_A;
			if (!tuple.HasValue)
			{
				this.m_aK = null;
			}
			cc();
			q();
		}
	}

	private bool Cr()
	{
		if (!global::b.f.A(out System.Windows.Point point))
		{
			return false;
		}
		System.Windows.Point point2 = this.c.PointFromScreen(point);
		if (point2.X >= 0.0 && point2.Y >= 0.0 && point2.X <= this.c.ActualWidth)
		{
			return point2.Y <= this.c.ActualHeight;
		}
		return false;
	}

	private void OnShellDrop(object sender, System.Windows.DragEventArgs e)
	{
		if (!this.m_at)
		{
			return;
		}
		e.Handled = true;
		this.m_at = false;
		this.m_a?.Cancel();
		if (this.m_aR)
		{
			A(e.Data);
			return;
		}
		IReadOnlyList<string> readOnlyList = a(e.Data);
		(int, int)? tuple = this.m_A;
		if (!tuple.HasValue && this.m_K && this.m_k && readOnlyList != null && readOnlyList.Count == 1)
		{
			string text = readOnlyList[0];
			f(text);
			return;
		}
		this.m_K = (this.m_k = false);
		if (this.m_ar && (object)this.m_A != null)
		{
			D(readOnlyList);
			return;
		}
		if (a(readOnlyList))
		{
			q();
			return;
		}
		List<string> list = readOnlyList.Where(global::A.q.A).ToList();
		tuple = this.m_A;
		if (!tuple.HasValue && this.m_ad && this.m_aE)
		{
			c(readOnlyList);
			return;
		}
		tuple = this.m_A;
		if (!tuple.HasValue && this.m_l && this.m_M)
		{
			string text2 = readOnlyList.FirstOrDefault((string P_0) => File.Exists(P_0) || Directory.Exists(P_0));
			if (text2 != null)
			{
				this.m_M = false;
				this.m_aK = null;
				A(text2, (string?)null);
				return;
			}
		}
		tuple = this.m_A;
		if (!tuple.HasValue)
		{
			bool num;
			if (!this.m_V || !this.m_v)
			{
				if (this.m_aU)
				{
					goto IL_01ad;
				}
				num = this.m_aV;
			}
			else
			{
				num = this.m_au;
			}
			if (num)
			{
				goto IL_01ad;
			}
		}
		tuple = this.m_A;
		if (!tuple.HasValue && this.m_V && this.m_v)
		{
			LanPeer to = ((!this.m_W) ? null : this.m_A?.Peer);
			this.m_W = false;
			this.m_aK = null;
			A(readOnlyList, to);
			return;
		}
		tuple = this.m_A;
		if (!tuple.HasValue && !this.m_u)
		{
			this.m_aK = null;
			cc();
			return;
		}
		tuple = this.m_A;
		if (!tuple.HasValue && list.Count > 0)
		{
			this.m_aK = null;
			d(list);
			return;
		}
		tuple = this.m_A;
		if (!tuple.HasValue)
		{
			string text3 = global::A.o.B(readOnlyList);
			if (text3 != null)
			{
				t(text3);
				return;
			}
		}
		tuple = this.m_A;
		if (!tuple.HasValue)
		{
			string text4 = global::A.o.a(readOnlyList);
			if (text4 != null)
			{
				U(text4);
				return;
			}
		}
		tuple = this.m_A;
		if (!tuple.HasValue)
		{
			this.m_aK = null;
		}
		cc();
		return;
		IL_01ad:
		this.m_aK = null;
		cc();
		q();
	}

	private async Task A(IReadOnlyList<string> P_0, string? cloudItem)
	{
		this.m_a?.Cancel();
		CancellationTokenSource A = new CancellationTokenSource();
		this.m_a = A;
		Dictionary<string, long> A2;
		try
		{
			A2 = await Task.Run(() => P_0.Where(Directory.Exists).ToDictionary<string, string, long>(IslandWindow.l.A.f, (string text) => global::A.p.A(text, A.Token).Bytes, StringComparer.OrdinalIgnoreCase), A.Token);
		}
		catch (Exception ex) when (((ex is OperationCanceledException || ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException) ? 1 : 0) != 0)
		{
			return;
		}
		if (A == this.m_a && this.m_at)
		{
			if (cloudItem != null && A2.TryGetValue(cloudItem, out var value))
			{
				this.m_aU = value > global::C.e.CloudFileBytes;
			}
			List<string> list = P_0.Where((string path) => File.Exists(path) || Directory.Exists(path)).ToList();
			this.m_au = list.Count > 0 && list.All((string text) => (A2.TryGetValue(text, out var value2) ? value2 : N(text)) > global::C.e.LanFileBytes);
			cc();
		}
	}

	private static IReadOnlyList<string> a(System.Windows.IDataObject P_0)
	{
		try
		{
			return (P_0.GetData(System.Windows.DataFormats.FileDrop) as string[]) ?? Array.Empty<string>();
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
		{
			return Array.Empty<string>();
		}
	}

	private async Task d(IReadOnlyList<string> P_0)
	{
		ShareClient A = this.m_A;
		this.m_aw = false;
		this.m_A = (0, Math.Min(P_0.Count, 20));
		this.m_A?.A();
		cc();
		IReadOnlyList<global::A.R> readOnlyList = await global::A.r.A(P_0, (byte[] image, string contentType) => A.UploadAsync(image, contentType, CancellationToken.None), delegate(int num)
		{
			this.m_A = (num, this.m_A?.Total ?? num);
			Cu();
		});
		List<string> list = (from r2 in readOnlyList
			where (object)r2.Url != null
			select r2.Url.AbsoluteUri).ToList();
		if (list.Count > 0)
		{
			N();
		}
		bool flag = list.Count > 0 && global::c.a.A(string.Join(Environment.NewLine, list));
		if (flag)
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atw());
		}
		this.m_aw = true;
		if (readOnlyList != null && readOnlyList.Count == 1)
		{
			global::A.R r = readOnlyList[0];
			if ((object)r != null)
			{
				Uri url = r.Url;
				if ((object)url != null)
				{
					this.m_A?.A();
					Ct().A(url, false, flag);
					return;
				}
			}
		}
		if (this.m_A == null)
		{
			this.m_A = new UploadResultWindow(this);
		}
		this.m_A.A(readOnlyList, flag);
	}

	private async Task t(string P_0)
	{
		ShareClient? shareClient = this.m_A;
		this.m_aK = P_0;
		this.m_av = true;
		this.m_Q = 0;
		this.m_aw = false;
		this.m_A = (0, 1);
		this.m_A?.A();
		cc();
		Progress<double> progress = new Progress<double>(delegate(double num)
		{
			this.m_Q = (int)(num * 100.0);
			Cu();
		});
		(Uri, UploadFailure) obj = await A(shareClient, P_0, progress);
		Uri item = obj.Item1;
		UploadFailure item2 = obj.Item2;
		bool flag = (object)item != null && global::c.a.A(item.AbsoluteUri);
		if (flag)
		{
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atk());
		}
		if ((object)item != null)
		{
			N();
		}
		this.m_aw = true;
		if ((object)item != null)
		{
			this.m_A?.A();
			Ct().A(item, true, flag);
			return;
		}
		if (this.m_A == null)
		{
			this.m_A = new UploadResultWindow(this);
		}
		this.m_A.A(new global::A.f<global::A.R>(new global::A.R(System.IO.Path.GetFileName(P_0), item, item2, Video: true)), flag);
	}

	private static async Task<(Uri? Url, UploadFailure Failure)> A(ShareClient P_0, string P_1, IProgress<double>? progress)
	{
		try
		{
			return (new FileInfo(P_1).Length <= 500000000) ? (Url: await P_0.UploadVideoAsync(P_1, progress, CancellationToken.None), Failure: UploadFailure.None) : (Url: null, Failure: UploadFailure.TooLarge);
		}
		catch (ShareException ex)
		{
			return (Url: null, Failure: global::A.r.A(ex));
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is SecurityException || ex2 is CryptographicException) ? 1 : 0) != 0)
		{
			return (Url: null, Failure: UploadFailure.Failed);
		}
	}

	private async Task U(string P_0)
	{
		ShareClient? shareClient = this.m_A;
		bool flag = Directory.Exists(P_0);
		string text = (flag ? (global::A.p.A(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ds()) : System.IO.Path.GetFileName(P_0));
		this.m_aK = P_0;
		this.m_av = false;
		this.m_aW = flag;
		this.m_Q = 0;
		this.m_aw = false;
		this.m_A = (0, 1);
		this.m_A?.A();
		cc();
		Progress<double> progress = new Progress<double>(delegate(double num)
		{
			this.m_Q = (int)(num * 100.0);
			Cu();
		});
		(SentFile, string) obj = await A(shareClient, P_0, progress, delegate
		{
			this.m_aW = false;
			this.m_Q = 0;
			Cu();
		});
		SentFile item = obj.Item1;
		string item2 = obj.Item2;
		this.m_aW = false;
		bool flag2 = (object)item != null && global::c.a.A(item.Url.AbsoluteUri);
		if ((object)item != null)
		{
			this.m_A.Add(item);
			CT();
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atL());
			this.m_A = (global::a.A.Island_Uploaded, File.Exists(P_0) ? global::C.e.A(N(P_0)) : string.Empty, DateTimeOffset.UtcNow + TimeSpan.FromSeconds(2.6));
			N();
		}
		this.m_aw = true;
		FileShareWindow fileShareWindow = Ct();
		if ((object)item != null)
		{
			fileShareWindow.A(item, flag2);
		}
		else
		{
			fileShareWindow.A(text, item2 ?? global::a.A.Upload_Failed);
		}
	}

	internal bool u(string P_0)
	{
		ad ad = new ad();
		ad.A = this;
		ad.A = P_0;
		if (this.m_A != null)
		{
			(int, int)? tuple = this.m_A;
			if (!tuple.HasValue)
			{
				ad.A();
				return true;
			}
		}
		return false;
	}

	private static async Task<(SentFile? Sent, string? Failure)> A(ShareClient P_0, string P_1, IProgress<double>? progress, Action? zipped)
	{
		bool flag = Directory.Exists(P_1);
		string text = null;
		SentFile item = null;
		string text2 = null;
		string text3 = (global::C.e.IsPremium ? global::a.A.A(global::a.A.File_TooLarge, global::C.e.A(global::C.e.CloudFileBytes)) : global::a.A.A(global::a.A.File_PremiumOnly, global::C.e.A(500000000L), global::C.e.A(2000000000L)));
		try
		{
			if (flag)
			{
				global::A.P p = await Task.Run(() => global::A.p.A(P_1, default(CancellationToken)));
				if (p.Files == 0)
				{
					text2 = global::a.A.Folder_Empty;
				}
				else if (p.Bytes > global::C.e.CloudFileBytes)
				{
					text2 = text3;
				}
				else
				{
					text = await global::A.p.A(P_1, p.Bytes, progress, CancellationToken.None);
					zipped?.Invoke();
				}
			}
			if (text2 == null && new FileInfo(text ?? P_1).Length > global::C.e.CloudFileBytes)
			{
				text2 = text3;
			}
			if (text2 == null)
			{
				item = await P_0.SendFileAsync(text ?? P_1, progress, CancellationToken.None);
			}
		}
		catch (ShareException ex)
		{
			string text4;
			switch (ex.StatusCode)
			{
			case HttpStatusCode.TooManyRequests:
				text4 = global::a.A.Upload_RateLimited;
				break;
			case HttpStatusCode.Forbidden:
			case HttpStatusCode.RequestEntityTooLarge:
				text4 = text3;
				break;
			default:
				text4 = global::a.A.Upload_Failed;
				break;
			}
			text2 = text4;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is SecurityException) ? 1 : 0) != 0)
		{
			text2 = (flag ? global::a.A.Folder_Unreadable : global::a.A.File_Unreadable);
		}
		catch (CryptographicException)
		{
			text2 = global::a.A.Upload_Failed;
		}
		finally
		{
			if (text != null)
			{
				global::A.p.a(text);
			}
		}
		return (Sent: item, Failure: text2);
	}

	private async void OnClipLink(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: global::B.x tag }))
		{
			return;
		}
		ShareClient shareClient = this.m_A;
		if (shareClient == null)
		{
			return;
		}
		global::C.x x = this.m_A?.A(tag.Entry.Id);
		if ((object)x == null)
		{
			return;
		}
		(byte[], string)? tuple = IslandWindow.A(x);
		if (!tuple.HasValue)
		{
			return;
		}
		(byte[], string) valueOrDefault = tuple.GetValueOrDefault();
		global::C.Y y = x.Link;
		if ((object)y == null || y.ExpiresAt <= DateTimeOffset.UtcNow)
		{
			global::B.Y A = new global::B.Y();
			this.m_A[x.Id] = A;
			P();
			string text;
			(y, text) = await this.A(shareClient, valueOrDefault.Item1, valueOrDefault.Item2, new Progress<double>(delegate(double P_0)
			{
				A.Value = P_0;
			}));
			this.m_A.Remove(x.Id);
			P();
			if ((object)y == null)
			{
				this.A(text ?? global::a.A.Upload_Failed, true);
				return;
			}
			this.m_A?.A(x.Id, y);
		}
		this.m_A?.B();
		bool flag = global::c.a.A(y.Url.AbsoluteUri);
		global::B.o.A(flag, a(x.Id) ?? sender);
		this.A(flag ? global::a.A.Clip_LinkCopied : global::a.A.Clip_CopyFailed, !flag);
	}

	private async Task<(global::C.Y? Link, string? Failure)> A(ShareClient P_0, byte[]? png, string? path, IProgress<double> P_3)
	{
		aF aF = new aF();
		aF.A = P_0;
		aF.A = P_3;
		aF.A = this;
		if (png != null)
		{
			DirectoryInfo directoryInfo = null;
			try
			{
				directoryInfo = Directory.CreateTempSubdirectory(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atj());
				string text = System.IO.Path.Combine(directoryInfo.FullName, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atK());
				await File.WriteAllBytesAsync(text, png);
				return await aF.A(text);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return (Link: null, Failure: global::a.A.Upload_Failed);
			}
			finally
			{
				try
				{
					directoryInfo?.Delete(recursive: true);
				}
				catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
		}
		if (path == null || (!File.Exists(path) && !Directory.Exists(path)))
		{
			return (Link: null, Failure: global::a.A.File_Unreadable);
		}
		if (global::A.q.A(path))
		{
			return await aF.A(path);
		}
		string text2 = global::A.o.B(new global::A.f<string>(path));
		if (text2 != null)
		{
			if (!global::C.e.IsPremium)
			{
				return (Link: null, Failure: global::a.A.Premium_VideoOnly);
			}
			var (uri, failure) = await A(aF.A, text2, aF.A);
			if ((object)uri == null)
			{
				return (Link: null, Failure: new global::b.V(new global::A.R(System.IO.Path.GetFileName(text2), null, failure, Video: true)).Detail);
			}
			this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atk());
			return (Link: A(uri), Failure: null);
		}
		var (sentFile, item) = await A(aF.A, path, aF.A, null);
		if ((object)sentFile == null)
		{
			return (Link: null, Failure: item);
		}
		this.m_A.Add(sentFile);
		CT();
		this.m_B?.Invoke(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atL());
		return (Link: new global::C.Y(sentFile.Url, sentFile.ExpiresAt), Failure: null);
	}

	private Task<(global::C.Y? Link, string? Failure)> A(string P_0, IProgress<double> P_1)
	{
		ShareClient shareClient = this.m_A;
		if (shareClient == null)
		{
			return Task.FromResult<(global::C.Y, string)>((null, global::a.A.Upload_Failed));
		}
		return A(shareClient, null, P_0, P_1);
	}

	Task<(global::C.Y? Link, string? Failure)> global::b.K.A(string P_0, IProgress<double> P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		return this.A(P_0, P_1);
	}

	private void CS()
	{
		this.m_A?.B();
	}

	void global::b.K.A()
	{
		//ILSpy generated this explicit interface implementation from .override directive in CS
		this.CS();
	}

	private void Cs()
	{
		f();
	}

	void global::b.K.a()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Cs
		this.Cs();
	}

	private void A(BitmapSource P_0, Action<BitmapSource> P_1)
	{
		PictureEditor?.Invoke(P_0, P_1);
	}

	void global::b.K.A(BitmapSource P_0, Action<BitmapSource> P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	private void OnReceiveClick(object sender, RoutedEventArgs e)
	{
		ShareClient shareClient = this.m_A;
		if (shareClient == null)
		{
			return;
		}
		this.m_A?.A();
		this.m_A?.A();
		this.m_m.Stop();
		if (this.m_A == null)
		{
			this.m_A = new HubPanel();
			this.m_A.Activity += delegate(string P_0)
			{
				this.m_B?.Invoke(P_0);
			};
			this.m_A.SendToPhone = A;
			this.m_A.SignInRequested += delegate
			{
				this.m_d?.Invoke();
			};
			this.m_A.QrChanged += cc;
			this.m_A.TextFound += delegate(LanFileOffer P_0)
			{
				CW();
				cc();
				A(P_0);
			};
			this.m_A.Closed += delegate
			{
				CW();
				this.m_az = true;
				cc();
				q();
			};
			this.B.Content = this.m_A;
		}
		CT();
		this.m_A.A(shareClient, this.m_A);
		cc();
	}

	private void CT()
	{
		DateTimeOffset A = DateTimeOffset.UtcNow;
		this.m_A.RemoveAll((SentFile P_0) => P_0.ExpiresAt <= A - TimeSpan.FromHours(1));
	}

	private FileShareWindow Ct()
	{
		if (this.m_A == null)
		{
			this.m_A = new FileShareWindow(this);
		}
		return this.m_A;
	}

	private void CU()
	{
		if (this.m_aw)
		{
			this.m_aw = false;
			this.m_A = null;
			this.m_aK = null;
			cc();
		}
	}

	private void Cu()
	{
		BR();
		bool cloudLocked = CloudLocked;
		TextBlock textBlock = this.r;
		string text = this.m_aK;
		textBlock.Text = ((text != null) ? global::a.A.A(global::a.A.Drop_Header, Directory.Exists(text) ? global::A.p.A(text) : System.IO.Path.GetFileName(text)) : global::a.A.Upload_DropTitle);
		TextBlock textBlock2 = this.R;
		string text2 = this.m_aK;
		textBlock2.Text = ((text2 != null && File.Exists(text2)) ? global::C.e.A(N(text2)) : string.Empty);
		CJ();
		if (this.m_aR)
		{
			this.T.Text = global::a.A.Drop_ShareCode;
			this.t.Text = global::a.A.Text_ShareHint;
		}
		else if (cloudLocked && this.m_aV)
		{
			this.T.Text = global::a.A.Premium_VideoOnly;
			this.t.Text = global::a.A.Premium_VideoLinks;
		}
		else if (cloudLocked)
		{
			this.T.Text = global::a.A.Premium_TooBig;
			this.t.Text = global::a.A.A(global::a.A.Premium_CloudLimit, global::C.e.A(500000000L), global::C.e.A(2000000000L));
		}
		else if (this.m_aK != null && this.m_av)
		{
			this.T.Text = global::a.A.Video_DropTitle;
			this.t.Text = global::a.A.A(global::a.A.Video_DropHint, global::C.e.A(500000000L));
		}
		else if (this.m_aK != null)
		{
			this.T.Text = global::a.A.Drop_ShareCode;
			this.t.Text = global::a.A.A(global::a.A.Drop_ShareLimit, global::C.e.A(500000000L), global::C.e.A(2000000000L));
		}
		else
		{
			this.T.Text = global::a.A.Upload_DropZone;
			this.t.Text = global::a.A.A(global::a.A.Upload_DropHint, 20, global::C.e.ImageBytes / 1048576);
		}
		(int, int)? tuple = this.m_A;
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			double num = ((this.m_aK != null || this.m_aG) ? ((double)this.m_Q / 100.0) : ((valueOrDefault.Item2 == 0) ? 0.0 : ((double)valueOrDefault.Item1 / (double)valueOrDefault.Item2)));
			TextBlock textBlock3 = this.m;
			object obj = this.m_b;
			if (obj == null)
			{
				string text3 = this.m_aK;
				obj = ((text3 != null) ? global::a.A.A(this.m_aW ? global::a.A.Folder_Zipping : global::a.A.File_Sending, this.m_aW ? global::A.p.A(text3) : System.IO.Path.GetFileName(text3)) : global::a.A.A(global::a.A.Upload_Progress, Math.Min(valueOrDefault.Item1 + 1, valueOrDefault.Item2), valueOrDefault.Item2));
			}
			textBlock3.Text = (string)obj;
			TextBlock textBlock4 = this.M;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)Math.Round(num * 100.0));
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx());
			textBlock4.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			this.D.BeginAnimation(Shape.StrokeDashOffsetProperty, Motion.To(18.85 * (1.0 - Math.Clamp(num, 0.0, 1.0)), 200.0));
		}
		(string, string, DateTimeOffset)? tuple2 = this.m_A;
		if (tuple2.HasValue)
		{
			(string, string, DateTimeOffset) valueOrDefault2 = tuple2.GetValueOrDefault();
			this.o.Text = valueOrDefault2.Item1;
			this.P.Text = valueOrDefault2.Item2;
			DateTimeOffset item = valueOrDefault2.Item3;
			DateTimeOffset? dateTimeOffset = this.m_A;
			bool flag = item == dateTimeOffset;
			bool sentError = SentError;
			this.d.SetResourceReference(Shape.FillProperty, sentError ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amU() : (flag ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC()));
			if (sentError)
			{
				this.N.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa());
			}
			else
			{
				this.N.Foreground = System.Windows.Media.Brushes.White;
				AutomationProperties.SetName(this.F, string.Empty);
			}
			this.P.HorizontalAlignment = ((!sentError) ? System.Windows.HorizontalAlignment.Right : System.Windows.HorizontalAlignment.Left);
			this.F.Visibility = p(!flag && !sentError);
			this.N.Visibility = p(flag || sentError);
		}
		bj();
		Cl();
	}

	private void CV()
	{
		this.m_A?.B();
		this.m_A?.A();
	}

	private void Cv()
	{
		this.m_A?.c();
		if (PhoneOpen)
		{
			this.m_A.B();
		}
	}

	private void CW()
	{
		this.m_A?.b();
	}

	private void OnPhoneClick(object sender, RoutedEventArgs e)
	{
		if (this.m_A != null)
		{
			Func<Task<Inbox>> openInbox = OpenInbox;
			if (openInbox != null)
			{
				A(openInbox);
			}
		}
	}

	private void A(Func<Task<Inbox>> P_0)
	{
		this.m_A?.A();
		this.m_A?.A();
		this.m_A?.A();
		this.m_m.Stop();
		if (this.m_A == null)
		{
			this.m_A = new PhonePanel
			{
				ReceivedHost = this
			};
			this.m_A.Activity += delegate(string obj)
			{
				this.m_B?.Invoke(obj);
			};
			this.m_A.Closed += delegate
			{
				Cw();
				this.m_az = true;
				cc();
				q();
			};
			this.C.Content = this.m_A;
		}
		this.m_A.A(P_0);
		foreach (LanFileOffer item in this.m_A.Where((LanFileOffer lanFileOffer) => lanFileOffer.ViaQr).ToList())
		{
			this.m_A.Remove(item);
			this.m_A.A(item);
		}
		cc();
	}

	private void Cw()
	{
		PhonePanel phonePanel = this.m_A;
		if (phonePanel == null || !phonePanel.IsOpen)
		{
			return;
		}
		foreach (LanFileOffer item in phonePanel.a())
		{
			A(item);
		}
	}

	public void V(string? P_0)
	{
		this.m_A?.A(P_0);
	}

	private async void N(bool P_0)
	{
		DateTimeOffset A = DateTimeOffset.UtcNow;
		Task<AgentUsage> task = null;
		Task<AgentUsage?> task2 = null;
		Task<AgentUsage?> task3 = null;
		if (!this.m_ax && A - this.m_e >= (P_0 ? IslandWindow.m_p : IslandWindow.m_Q))
		{
			this.m_ax = true;
			task = Task.Run(() => CodexUsage.Read(CodexUsage.DefaultHome, A));
		}
		if (!this.m_aX && A - this.m_E >= IslandWindow.m_q)
		{
			this.m_aX = true;
			task2 = ClaudeUsage.FetchAsync(IslandWindow.m_A, ClaudeUsage.DefaultCredentials, A);
		}
		if (!this.m_aY && A - this.m_F >= (P_0 ? IslandWindow.m_p : IslandWindow.m_Q))
		{
			this.m_aY = true;
			task3 = Task.Run(() => AntigravityUsage.FetchAsync(IslandWindow.m_a, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), A));
		}
		if (task != null)
		{
			AgentUsage agentUsage = await IslandWindow.A(task);
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			this.m_ax = false;
			this.m_e = utcNow;
			if (agentUsage != this.m_a)
			{
				this.m_a = agentUsage;
				cc();
			}
		}
		if (task2 != null)
		{
			AgentUsage agentUsage2 = await IslandWindow.A(task2);
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			this.m_aX = false;
			this.m_E = utcNow;
			if (agentUsage2 != this.m_A)
			{
				this.m_A = agentUsage2;
				cc();
			}
		}
		if (task3 != null)
		{
			AgentUsage agentUsage3 = await IslandWindow.A(task3);
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			this.m_aY = false;
			this.m_F = utcNow;
			if (agentUsage3 != this.m_B)
			{
				this.m_B = agentUsage3;
				cc();
			}
		}
	}

	private static async Task<AgentUsage?> A(Task<AgentUsage?> read)
	{
		try
		{
			return await read;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void CX()
	{
		List<global::b.A> list = Usage.Select((AgentUsage P_0) => A(P_0, DateTimeOffset.Now)).ToList();
		this.B.Visibility = p(list.Count > 0);
		string text = A((IEnumerable<global::b.A>)list);
		if (text != this.m_ak)
		{
			this.m_ak = text;
			this.B.ItemsSource = list;
		}
	}

	internal static string A(IEnumerable<global::b.A> P_0)
	{
		return string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf(), P_0.Select((global::b.A a) => a?.ToString() + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bP() + string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atH(), a.Gauges)));
	}

	private global::b.A A(AgentUsage P_0, DateTimeOffset P_1)
	{
		string text = v(P_0.Agent);
		int num = this.m_A.Sessions.Count(delegate(AgentSession agentSession)
		{
			bool flag = agentSession.Agent == P_0.Agent;
			if (flag)
			{
				AgentSessionState state = agentSession.State;
				bool flag2 = (uint)(state - 1) <= 2u;
				flag = flag2;
			}
			return flag;
		});
		List<global::b.a> list = new List<global::b.a>();
		UsageWindow fiveHour = P_0.FiveHour;
		if ((object)fiveHour != null)
		{
			list.Add(A(text, global::a.A.Usage_FiveHour, global::a.A.Usage_FiveHourLong, fiveHour, P_1));
		}
		UsageWindow week = P_0.Week;
		if ((object)week != null)
		{
			list.Add(A(text, global::a.A.Usage_Week, global::a.A.Usage_WeekLong, week, P_1));
		}
		return new global::b.A(P_0.Agent, text, (num > 0) ? global::a.A.A(global::a.A.Usage_Active, num) : string.Empty, list);
	}

	private global::b.a A(string P_0, string P_1, string P_2, UsageWindow P_3, DateTimeOffset P_4)
	{
		int num = (int)Math.Round(P_3.LeftPercent);
		TimeSpan timeSpan = P_3.ResetsAt - P_4;
		string text = A(timeSpan, P_3.ResetsAt.ToLocalTime(), CultureInfo.CurrentCulture);
		string text2 = ((timeSpan < TimeSpan.FromDays(1)) ? global::a.A.A(global::a.A.Usage_ResetsIn, text) : text);
		return new global::b.a(P_1, text, num.ToString(CultureInfo.CurrentCulture) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bx(), new DoubleCollection
		{
			IslandWindow.m_p * (double)num / 100.0,
			IslandWindow.m_p + 1.0
		}, (System.Windows.Media.Brush)FindResource(F(num)), global::a.A.A(global::a.A.Usage_Tip, P_0, P_2, num, text2));
	}

	internal static string F(int P_0)
	{
		if (P_0 >= 10)
		{
			if (P_0 >= 30)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs();
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amy();
		}
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam();
	}

	internal static string A(TimeSpan P_0, DateTimeOffset P_1, CultureInfo P_2)
	{
		if (!(P_0 >= TimeSpan.FromDays(1)))
		{
			IFormatProvider formatProvider;
			if (!(P_0.TotalHours >= 1.0))
			{
				formatProvider = P_2;
				IFormatProvider provider = formatProvider;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 1, formatProvider);
				handler.AppendFormatted(Math.Max(1, P_0.Minutes));
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSI());
				return string.Create(provider, ref handler);
			}
			formatProvider = P_2;
			IFormatProvider provider2 = formatProvider;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(3, 2, formatProvider);
			handler2.AppendFormatted((int)P_0.TotalHours);
			handler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSi());
			handler2.AppendFormatted(P_0.Minutes, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bp());
			handler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSI());
			return string.Create(provider2, ref handler2);
		}
		return P_1.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSJ(), P_2);
	}

	private void C(FriendInfo P_0)
	{
		this.m_a = (P_0.Uid, P_0.Name ?? global::a.A.Friends_Unnamed, P_0.Avatar);
		this.m_A = null;
		this.m_ay = false;
		this.m_A = null;
		this.m_aZ = false;
		this.m_f = DateTimeOffset.UtcNow;
		this.m_A = IslandTab.Garden;
		this.m_q = true;
		this.m_d?.Invoke(P_0.Uid);
		cc();
	}

	public void A(GardenVisit P_0)
	{
		if (!(this.m_a?.Uid != P_0.Uid))
		{
			this.m_A = P_0;
			this.m_ay = false;
			this.m_q = true;
			cc();
		}
	}

	public void OnNudgeAnswer(FriendsMessage message)
	{
		(string, string, string)? tuple = this.m_a;
		if (!tuple.HasValue)
		{
			return;
		}
		(string, string, string) valueOrDefault = tuple.GetValueOrDefault();
		if (!(message is NudgeResult nudgeResult))
		{
			if (!(message is FriendsError friendsError))
			{
				return;
			}
			if (friendsError.Code == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSj() && friendsError.To == valueOrDefault.Item1)
			{
				this.m_aZ = false;
				this.m_A = new GardenVisit(valueOrDefault.Item1, null, null, Off: false, this.m_A?.NudgedAt);
			}
			else
			{
				if (!(friendsError.To == valueOrDefault.Item1))
				{
					return;
				}
				this.m_aZ = false;
			}
		}
		else
		{
			if (!(nudgeResult.To == valueOrDefault.Item1))
			{
				return;
			}
			this.m_aZ = false;
			GardenVisit gardenVisit = this.m_A;
			if ((object)gardenVisit != null)
			{
				this.m_A = gardenVisit with
				{
					NudgedAt = nudgeResult.At
				};
			}
			(string, DateTimeOffset)? tuple2;
			if (nudgeResult.Sent)
			{
				bool? seen = nudgeResult.Seen;
				string item = ((!seen.HasValue) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRN() : ((seen != true) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRm() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRM()));
				tuple2 = (item, DateTimeOffset.UtcNow + IslandWindow.m_r);
			}
			else
			{
				tuple2 = null;
			}
			this.m_A = tuple2;
		}
		this.m_q = true;
		cc();
	}

	private void D(DateTimeOffset P_0)
	{
		if (!Visiting)
		{
			return;
		}
		bool flag = false;
		if ((object)this.m_A == null && !this.m_ay && P_0 - this.m_f >= IslandWindow.m_R)
		{
			this.m_ay = true;
			flag = true;
		}
		(string, DateTimeOffset)? tuple = this.m_A;
		if (tuple.HasValue && P_0 >= tuple.GetValueOrDefault().Item2)
		{
			this.m_A = null;
			flag = true;
		}
		DateTimeOffset? dateTimeOffset = this.m_A?.NudgedAt;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			if (P_0 - valueOrDefault >= IslandWindow.m_S && P_0 - valueOrDefault < IslandWindow.m_S + TimeSpan.FromSeconds(1L))
			{
				flag = true;
			}
		}
		if (flag && this.m_N)
		{
			Cy();
		}
	}

	private void Cx()
	{
		if (Visiting)
		{
			this.m_a = null;
			this.m_A = null;
			this.m_A = null;
			CF();
			this.c.Content = global::a.A.Garden_Tab;
			this.m_q = true;
		}
	}

	private void OnVisitBack(object sender, RoutedEventArgs e)
	{
		Cx();
		cc();
	}

	private void OnVisitRetry(object sender, RoutedEventArgs e)
	{
		(string, string, string)? tuple = this.m_a;
		if (tuple.HasValue)
		{
			(string, string, string) valueOrDefault = tuple.GetValueOrDefault();
			this.m_ay = false;
			this.m_f = DateTimeOffset.UtcNow;
			this.m_d?.Invoke(valueOrDefault.Item1);
			Cy();
		}
	}

	private void OnVisitRemind(object sender, RoutedEventArgs e)
	{
		(string, string, string)? tuple = this.m_a;
		if (tuple.HasValue)
		{
			(string, string, string) valueOrDefault = tuple.GetValueOrDefault();
			if (!this.m_aZ)
			{
				this.m_aZ = true;
				this.m_E?.Invoke(valueOrDefault.Item1);
				Cy();
			}
		}
	}

	private void OnFriendsGarden(object sender, RoutedEventArgs e)
	{
		FriendInfo friendInfo = this.m_A?.List.FirstOrDefault((FriendInfo P_0) => P_0.Uid == this.m_F);
		if ((object)friendInfo != null && (object)friendInfo.Garden != null)
		{
			C(friendInfo);
		}
	}

	private System.Windows.Controls.Button A(FriendInfo P_0, FriendGarden P_1, bool P_2)
	{
		bool flag = P_1.Today == GardenPace.Thirsty;
		string text = (P_0.Name ?? global::a.A.Friends_Unnamed).Split(' ')[0];
		string text2 = global::a.A.A(flag ? global::a.A.Visit_TipThirsty : global::a.A.Visit_Tip, text);
		System.Windows.Controls.Image image = new System.Windows.Controls.Image
		{
			Source = global::C.P.A(P_1.Stage, flag),
			Width = 20.0,
			Height = 20.0
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		System.Windows.Controls.Button obj = new System.Windows.Controls.Button
		{
			Style = (Style)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSK()),
			Content = image,
			ToolTip = text2,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 6.0, 2.0),
			Opacity = (P_2 ? 0.55 : 1.0)
		};
		AutomationProperties.SetName(obj, text2);
		obj.Click += delegate
		{
			C(P_0);
		};
		return obj;
	}

	private void c(FriendInfo P_0)
	{
		this.t.Visibility = p((object)P_0.Garden != null);
		FriendGarden garden = P_0.Garden;
		if ((object)garden != null)
		{
			bool flag = garden.Today == GardenPace.Thirsty;
			string text = global::a.A.A(flag ? global::a.A.Visit_TipThirsty : global::a.A.Visit_Tip, (P_0.Name ?? global::a.A.Friends_Unnamed).Split(' ')[0]);
			this.BH.Text = global::a.A.Visit_Button;
			this.aA.ToolTip = text;
			AutomationProperties.SetName(this.aA, text);
			this.U.Visibility = p(flag);
		}
	}

	private VisitView CY()
	{
		GardenVisit gardenVisit = this.m_A;
		if ((object)gardenVisit == null || (object)gardenVisit.Garden == null)
		{
			gardenVisit = this.m_A;
			if ((object)gardenVisit == null || !gardenVisit.Off)
			{
				if ((object)this.m_A == null)
				{
					global::C.S s = this.m_A;
					if ((object)s == null || s.Connected)
					{
						if (!this.m_ay)
						{
							return VisitView.Opening;
						}
						return VisitView.Failed;
					}
					return VisitView.Offline;
				}
				return VisitView.NoGarden;
			}
			return VisitView.NotShared;
		}
		return VisitView.Shown;
	}

	private void Cy()
	{
		CE();
		bool visiting = Visiting;
		this.o.Visibility = p(visiting);
		this.y.Visibility = p(visiting);
		if (visiting)
		{
			(string, string, string)? tuple = this.m_a;
			if (tuple.HasValue)
			{
				(string, string, string) valueOrDefault = tuple.GetValueOrDefault();
				string visitFirstName = VisitFirstName;
				string text = global::a.A.A(global::a.A.Visit_Title, visitFirstName);
				this.c.Content = text;
				AvatarView[] array = new AvatarView[2] { this.c, this.C };
				foreach (AvatarView obj in array)
				{
					obj.Avatar = valueOrDefault.Item3;
					obj.NameText = valueOrDefault.Item2;
					obj.Seed = valueOrDefault.Item1;
				}
				TextBlock textBlock = this.bE;
				string text2 = (this.bA.Text = text);
				textBlock.Text = text2;
				this.bF.Text = global::a.A.Visit_Back;
				this.ao.Content = global::a.A.Visit_TryAgain;
				this.aN.Visibility = Visibility.Collapsed;
				VisitView visitView = CY();
				bool flag = visitView == VisitView.Shown;
				this.Y.Opacity = (flag ? 1.0 : 0.45);
				this.an.Visibility = p(!flag);
				System.Windows.Shapes.Path path = this.O;
				TextBlock textBlock2 = this.ba;
				(Geometry, string) tuple2 = visitView switch
				{
					VisitView.Opening => ((Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSk()), global::a.A.A(global::a.A.Visit_Loading, visitFirstName)), 
					VisitView.NotShared => ((Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSL()), global::a.A.A(global::a.A.Visit_NotShared, visitFirstName)), 
					VisitView.NoGarden => ((Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSl()), global::a.A.A(global::a.A.Visit_NoGarden, visitFirstName)), 
					VisitView.Offline => ((Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRu()), global::a.A.Visit_Offline), 
					VisitView.Failed => ((Geometry)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRu()), global::a.A.Visit_Failed), 
					_ => (this.O.Data, string.Empty), 
				};
				path.Data = tuple2.Item1;
				textBlock2.Text = tuple2.Item2;
				textBlock2 = this.be;
				textBlock2.Text = visitView switch
				{
					VisitView.Opening => global::a.A.Visit_LineOpening, 
					VisitView.NotShared => global::a.A.Visit_LineNotShared, 
					VisitView.NoGarden => global::a.A.Visit_LineNoGarden, 
					VisitView.Offline => global::a.A.Visit_LineOffline, 
					VisitView.Failed => global::a.A.Visit_LineFailed, 
					_ => global::a.A.A(global::a.A.Visit_Updated, Math.Max(1, (int)(DateTimeOffset.UtcNow - (this.m_A?.At ?? DateTimeOffset.UtcNow)).TotalMinutes)), 
				};
				System.Windows.Controls.Button button = this.aN;
				bool flag2 = ((visitView == VisitView.Opening || visitView == VisitView.Shown) ? true : false);
				button.Style = (Style)FindResource(flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.arB() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRv());
				this.aQ.Visibility = p(visitView == VisitView.Opening);
				this.ao.Visibility = p(visitView == VisitView.Failed);
				this.aq.Visibility = p(flag);
				this.bH.Visibility = Visibility.Collapsed;
				System.Windows.Controls.Button button2 = this.an;
				Border border = this.ar;
				Visibility visibility = (this.o.Visibility = Visibility.Collapsed);
				Visibility visibility3 = (border.Visibility = visibility);
				button2.Visibility = visibility3;
				if (visitView == VisitView.NotShared)
				{
					this.bH.Text = global::a.A.Visit_NotSharedSub;
					this.bH.Visibility = Visibility.Visible;
				}
				if (!flag)
				{
					return;
				}
				GardenSnapshot gardenSnapshot = this.m_A?.Garden;
				if ((object)gardenSnapshot == null)
				{
					return;
				}
				A(gardenSnapshot, visitFirstName);
				if (gardenSnapshot.Today != GardenPace.Thirsty)
				{
					return;
				}
				(string, DateTimeOffset)? tuple3 = this.m_A;
				if (tuple3.HasValue)
				{
					c(tuple3.GetValueOrDefault().Item1, visitFirstName);
					return;
				}
				DateTimeOffset? nudgedAt = this.m_A.NudgedAt;
				if (nudgedAt.HasValue)
				{
					DateTimeOffset valueOrDefault2 = nudgedAt.GetValueOrDefault();
					if (DateTimeOffset.UtcNow - valueOrDefault2 < IslandWindow.m_S)
					{
						this.o.Visibility = Visibility.Visible;
						this.bi.Text = global::a.A.A(global::a.A.Visit_RemindedAt, d(valueOrDefault2));
						this.bJ.Text = global::a.A.A(global::a.A.Visit_AgainAt, visitFirstName, d(valueOrDefault2 + IslandWindow.m_S));
						return;
					}
				}
				this.an.Visibility = Visibility.Visible;
				this.an.IsEnabled = !this.m_aZ && (this.m_A?.Connected ?? false);
				this.bh.Text = global::a.A.Visit_Remind;
				return;
			}
		}
		this.an.Visibility = Visibility.Collapsed;
		this.Y.Opacity = 1.0;
	}

	private static string d(DateTimeOffset P_0)
	{
		return P_0.ToLocalTime().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.CurrentCulture);
	}

	private void A(GardenSnapshot P_0, string P_1)
	{
		GardenPlotView gardenPlotView = P_0.Plots[P_0.Current];
		bool flag = gardenPlotView.Stage == 0 && P_0.Plots.Where((GardenPlotView gardenPlotView2, int num) => num != P_0.Current).All((GardenPlotView gardenPlotView2) => gardenPlotView2.State == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ath());
		bool flag2 = P_0.Today == GardenPace.Thirsty;
		this.aR.Background = (flag2 ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY())) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(41, 48, 209, 88)));
		System.Windows.Media.Brush brush = (System.Windows.Media.Brush)FindResource(flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC());
		this.bf.Foreground = brush;
		this.Q.Stroke = brush;
		this.Q.Data = (Geometry)FindResource(flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRS() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ark());
		TextBlock textBlock = this.bf;
		textBlock.Text = P_0.Today switch
		{
			GardenPace.Thirsty => global::a.A.Visit_ChipThirsty, 
			GardenPace.Goal => global::a.A.Visit_ChipGoal, 
			_ => global::a.A.Visit_ChipOnTrack, 
		};
		textBlock = this.bG;
		TextBlock textBlock2 = this.bH;
		GardenPace today = P_0.Today;
		(textBlock.Text, textBlock2.Text) = ((gardenPlotView.Wilt > 0) ? (global::a.A.A(global::a.A.Visit_Drooping, P_1), string.Empty) : (today switch
		{
			GardenPace.Thirsty => (global::a.A.A(global::a.A.Visit_Thirsty, P_1), string.Empty), 
			GardenPace.Goal => (global::a.A.A(global::a.A.Visit_Goal, P_1), global::a.A.Visit_GoalSub), 
			_ => (!flag) ? (global::a.A.A(global::a.A.Visit_Fine, P_1), global::a.A.Visit_FineSub) : (global::a.A.A(global::a.A.Visit_New, P_1), global::a.A.Visit_NewSub), 
		}));
		this.bH.Visibility = p(this.bH.Text.Length > 0);
		string text = C(gardenPlotView.Stage);
		int wilt = gardenPlotView.Wilt;
		string text2 = ((wilt >= 2) ? global::a.A.A(global::a.A.Visit_DroopingStage, text) : ((wilt != 1) ? text : global::a.A.A(global::a.A.Visit_Yellowing, text)));
		text = text2;
		this.bg.Inlines.Clear();
		this.bg.Inlines.Add(new Run(global::a.A.Visit_GrowingNow));
		Run run = new Run(text)
		{
			FontWeight = FontWeights.SemiBold
		};
		run.SetResourceReference(TextElement.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		this.bg.Inlines.Add(run);
	}

	private void c(string P_0, string P_1)
	{
		this.ar.Visibility = Visibility.Visible;
		var (background, brush, resourceKey, text) = ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRM()) ? (new SolidColorBrush(System.Windows.Media.Color.FromArgb(41, 48, 209, 88)), new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 209, 88)), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSk(), global::a.A.A(global::a.A.Friends_SawIt, P_1)) : ((!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRm())) ? ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ark(), global::a.A.A(global::a.A.Friends_SentTo, P_1)) : ((System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv()), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSM(), global::a.A.A(global::a.A.Visit_RemindAway, P_1))));
		this.ar.Background = background;
		this.bI.Foreground = brush;
		this.q.Stroke = brush;
		this.q.Data = (Geometry)FindResource(resourceKey);
		this.bI.Text = text;
	}

	private static global::C.M A(GardenPlotView P_0)
	{
		PlotState result;
		return new global::C.M
		{
			State = (Enum.TryParse<PlotState>(P_0.State, ignoreCase: true, out result) ? result : PlotState.Empty),
			Stage = P_0.Stage,
			Wilt = P_0.Wilt,
			Species = P_0.Species
		};
	}

	private void E(DateTimeOffset P_0)
	{
		GardenSnapshot gardenSnapshot = this.m_A?.Garden;
		if ((object)gardenSnapshot != this.m_A)
		{
			this.m_A = gardenSnapshot;
			List<global::C.M> list = ((IEnumerable<GardenPlotView>)gardenSnapshot?.Plots).Select((Func<GardenPlotView, global::C.M>)A).ToList();
			this.m_A.A(gardenSnapshot?.Ground ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNx(), false);
			this.m_A.A(list, gardenSnapshot?.Current ?? (-1), (string text) => global::C.o.a(text, true), -1, false);
			for (int num = 0; num < 32; num++)
			{
				this.m_A.A(num, A((list != null && num < list.Count) ? list[num] : null, num, false));
			}
		}
		double num2 = (Motion.Enabled ? (P_0 - this.m_B).TotalMilliseconds : 0.0);
		this.m_A.A(num2, Motion.Enabled, new global::C.L((object)gardenSnapshot != null && gardenSnapshot.Today == GardenPace.Thirsty));
	}

	private double A(TextBlock P_0, string P_1)
	{
		return new FormattedText(P_1, CultureInfo.CurrentUICulture, System.Windows.FlowDirection.LeftToRight, new Typeface(P_0.FontFamily, P_0.FontStyle, P_0.FontWeight, P_0.FontStretch), P_0.FontSize, System.Windows.Media.Brushes.Black, VisualTreeHelper.GetDpi(this).PixelsPerDip).WidthIncludingTrailingWhitespace;
	}

	public IslandWindow()
	{
		InitializeComponent();
		CK();
		global::C.g.A(base.Resources, System.Windows.Application.Current?.Resources, true);
		this.m_A = new Dictionary<IslandView, FrameworkElement>
		{
			[IslandView.Bar] = this.D,
			[IslandView.Rest] = this.A,
			[IslandView.Working] = this.a,
			[IslandView.Needs] = this.B,
			[IslandView.Done] = this.C,
			[IslandView.PhoneAnswer] = this.b,
			[IslandView.Music] = this.e,
			[IslandView.Expanded] = this.K,
			[IslandView.Note] = this.a,
			[IslandView.Permission] = this.i,
			[IslandView.Question] = this.j,
			[IslandView.RecordSetup] = this.b,
			[IslandView.Countdown] = this.f,
			[IslandView.Recording] = this.E,
			[IslandView.Hub] = this.B,
			[IslandView.Phone] = this.C,
			[IslandView.Drop] = this.G,
			[IslandView.Pick] = this.h,
			[IslandView.Sending] = this.e,
			[IslandView.Sent] = this.F,
			[IslandView.Toast] = this.c,
			[IslandView.Sticker] = this.D,
			[IslandView.FriendPick] = this.H,
			[IslandView.Water] = this.d,
			[IslandView.EditHeif] = this.f
		};
		foreach (KeyValuePair<IslandView, FrameworkElement> item in this.m_A)
		{
			item.Deconstruct(out var key, out var value);
			IslandView key2 = key;
			FrameworkElement frameworkElement = value;
			frameworkElement.Width = IslandWindow.A[key2].W;
			frameworkElement.Height = IslandWindow.A[key2].H;
			frameworkElement.Visibility = Visibility.Collapsed;
		}
		bB();
		bZ();
		BW();
		cA();
		F();
		cF();
		this.m_M = A(TimeSpan.FromMilliseconds(220L), delegate
		{
			this.m_M.Stop();
			this.m_az = true;
			cc();
		});
		this.m_m = A(IslandWindow.m_T, delegate
		{
			this.m_m.Stop();
			this.m_az = false;
			this.m_BB = false;
			cc();
		});
		this.m_n = A(IslandWindow.m_s, delegate
		{
			this.m_n.Stop();
			o(true);
		});
		this.m_O = A(TimeSpan.FromMilliseconds(500L), OnTick);
		this.m_B = A(TimeSpan.FromMilliseconds(1600L), delegate
		{
			this.m_B.Stop();
			this.aU.Text = string.Empty;
		});
		this.m_N = new DispatcherTimer(TimeSpan.FromSeconds(2L), DispatcherPriority.Background, delegate
		{
			ci();
		}, base.Dispatcher);
		base.Loaded += delegate
		{
			Bu();
			CN();
		};
		base.DpiChanged += delegate
		{
			CN();
		};
		this.c.SizeChanged += delegate
		{
			this.b.Width = this.c.ActualWidth;
			this.b.Height = this.c.Margin.Top + this.c.ActualHeight;
			bb();
			cD();
			CZ();
			ah();
			BX();
			aG();
			Ca();
		};
		base.LocationChanged += delegate
		{
			CZ();
			CO();
		};
		base.PreviewKeyDown += OnIslandKeyDown;
		SystemParameters.StaticPropertyChanged += delegate(object? _, PropertyChangedEventArgs P_1)
		{
			if (P_1.PropertyName == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asa())
			{
				Bu();
			}
		};
		SystemEvents.DisplaySettingsChanged += OnDisplaysChanged;
	}

	private void CZ()
	{
		this.m_A?.a();
		this.m_A?.a();
		this.m_A?.B();
		this.m_A?.a();
		this.m_A?.B();
	}

	public void Cz()
	{
		cA();
		this.m_F = true;
		this.m_aa = true;
		this.m_A = true;
		if (this.m_A != IslandMode.Hidden)
		{
			cc();
		}
	}

	private void cA()
	{
		this.L.Content = global::a.A.Island_Deny;
		this.l.Content = global::a.A.Island_Allow;
		this.M.Content = global::a.A.Island_Question_Send;
		this.aS.Text = global::a.A.Island_FocusHint;
		this.ar.Text = global::a.A.Island_AiSessions;
		this.@as.Text = global::a.A.Island_Lyrics;
		this.f.Text = global::a.A.Island_State_Done;
		AutomationProperties.SetName(this.q, global::a.A.Island_Media_Previous);
		AutomationProperties.SetName(this.R, global::a.A.Island_Media_PlayPause);
		AutomationProperties.SetName(this.r, global::a.A.Island_Media_Next);
		i();
		bC();
		CV();
		d();
		aN();
		bv();
		Cq();
	}

	public void ca()
	{
		this.m_N.Start();
		this.m_O.Start();
		cj();
		cc();
	}

	public void cB()
	{
		this.m_h?.Stop();
		this.m_N.Stop();
		this.m_O.Stop();
		this.m_o?.Stop();
		cK();
		this.m_G?.Stop();
		BY();
		bM();
		ad();
		this.m_A?.A();
		this.m_A?.A();
		this.m_A?.A();
		this.m_A?.a();
		this.m_A = IslandMode.Hidden;
		Hide();
	}

	public void A(IslandSnapshot P_0)
	{
		bool num = global::b.I.A(this.m_A, P_0);
		this.m_A = P_0;
		cc();
		if (num)
		{
			m();
		}
	}

	public void a(global::B.g? P_0)
	{
		this.m_A = P_0;
		cc();
	}

	public void A(ToastKind P_0, string title, string? P_2, System.Windows.Media.Brush? P_3 = null, TimeSpan? P_4 = null)
	{
		this.m_A = null;
		bool flag = (uint)(P_0 - 4) <= 2u;
		bool flag2 = flag;
		this.h.MaxWidth = (flag2 ? 420 : 150);
		Ellipse ellipse = this.B;
		Visibility visibility = (this.c.Visibility = Visibility.Visible);
		ellipse.Visibility = visibility;
		this.A.Visibility = Visibility.Collapsed;
		this.I.ClearValue(TextBlock.ForegroundProperty);
		this.c.ClearValue(AutomationProperties.NameProperty);
		this.h.Text = title;
		this.I.Text = P_2 ?? string.Empty;
		this.m_B = null;
		if (flag2)
		{
			double num = A(this.h, title) + (string.IsNullOrEmpty(P_2) ? 0.0 : (10.0 + A(this.I, P_2)));
			this.m_B = Math.Clamp(Math.Ceiling(41.0 + num + 16.0), 180.0, 620.0);
		}
		System.Windows.Shapes.Path path = this.c;
		path.Data = global::A.J.A(P_0 switch
		{
			ToastKind.Screenshot => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSN(), 
			ToastKind.Recording => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKm(), 
			ToastKind.Bookmark => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPo(), 
			ToastKind.RemoteDone => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adz(), 
			ToastKind.RemoteUpload => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSn(), 
			ToastKind.RemoteLock => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSO(), 
			_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSo(), 
		});
		if (P_3 == null)
		{
			this.c.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
		}
		else
		{
			this.c.Fill = P_3;
		}
		this.m_F = DateTimeOffset.UtcNow + (P_4 ?? IslandWindow.m_t);
		if (this.m_A == IslandView.Toast)
		{
			A(this.F, 0.0);
		}
		if (this.m_A != IslandMode.Hidden)
		{
			cc();
		}
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		nint handle = new WindowInteropHelper(this).Handle;
		global::b.f.A(handle, false, false);
		if (this.m_Bb)
		{
			global::b.f.A(handle, false);
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		base.OnClosing(e);
		this.m_BC = !e.Cancel;
	}

	protected override void OnClosed(EventArgs e)
	{
		this.m_h?.Stop();
		this.m_N.Stop();
		this.m_O.Stop();
		cK();
		this.m_G?.Stop();
		this.m_L?.Stop();
		SystemEvents.DisplaySettingsChanged -= OnDisplaysChanged;
		this.m_A?.Close();
		this.m_A?.Close();
		this.m_A?.Close();
		this.m_A?.B();
		this.m_A?.B();
		this.m_A?.B();
		this.m_A?.b();
		this.m_A?.B();
		this.m_A?.b();
		this.m_d?.Stop();
		BY();
		Cp();
		base.OnClosed(e);
	}

	private IslandMode cb()
	{
		IslandMode islandMode = global::B.u.A(this.m_A, this.m_A, this.m_az, this.m_Ba, DateTimeOffset.UtcNow, ClipboardActive, this.m_A, this.m_aj != null, Uploading, NotesActive, NoteOpen, HubOpen || PhoneOpen, ToastShowing, StickerShowing, FriendsAvailable || GardenAvailable || IncenseAvailable, WaterShowing);
		bool flag = PhoneAnswerShowing;
		if (flag)
		{
			bool flag2 = ((islandMode == IslandMode.Hidden || islandMode == IslandMode.Upload) ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			return islandMode;
		}
		return IslandMode.PhoneAnswer;
	}

	private void cC()
	{
		this.m_o?.Stop();
		global::b.z.A();
	}

	private void cc()
	{
		if (this.m_BC)
		{
			return;
		}
		CG();
		IslandMode islandMode = cb();
		if (islandMode == IslandMode.Hidden)
		{
			this.m_A = islandMode;
			br();
			BY();
			Canvas canvas = this.b;
			Visibility visibility = (this.E.Visibility = Visibility.Collapsed);
			canvas.Visibility = visibility;
			A(SkinMotion.Off);
			this.m_G?.Stop();
			bM();
			ad();
			Hide();
			Cn();
			return;
		}
		bool num = !base.IsVisible || this.m_A == IslandMode.Hidden;
		if (!base.IsVisible)
		{
			Show();
			Bu();
		}
		if (num)
		{
			cE();
		}
		ce();
		cg();
		cH();
		B(islandMode);
		A(this.m_A.Pending.FirstOrDefault());
		l();
		o();
		C(islandMode);
		Cu();
		CX();
		if (islandMode == IslandMode.Expanded)
		{
			N(this.m_A != IslandMode.Expanded);
		}
		IslandView islandView = c(islandMode);
		if (islandView != IslandView.Expanded)
		{
			br();
			this.m_A?.A();
		}
		if (islandView != this.m_A)
		{
			IslandView? islandView2 = this.m_A;
			object obj;
			if (islandView2.HasValue)
			{
				IslandView valueOrDefault = islandView2.GetValueOrDefault();
				obj = this.m_A[valueOrDefault];
			}
			else
			{
				obj = null;
			}
			FrameworkElement oldView = (FrameworkElement)obj;
			if (islandView == IslandView.Expanded)
			{
				this.m_o?.Stop();
			}
			else if (this.m_A == IslandView.Expanded)
			{
				if (this.m_o == null)
				{
					this.m_o = A(IslandWindow.m_U, cC);
				}
				this.m_o.Start();
			}
			this.m_A = islandView;
			A(oldView, this.m_A[islandView]);
			OnViewShown(islandView);
		}
		bool flag;
		if (islandMode != this.m_A)
		{
			A(islandMode);
			this.m_A = islandMode;
			flag = (uint)(islandMode - 4) <= 2u;
			if (flag && UserCardOpen)
			{
				global::b.f.A(new WindowInteropHelper(this).Handle);
			}
			b(islandMode);
		}
		if (islandView != IslandView.Expanded && this.m_aa != null)
		{
			bN();
		}
		flag = this.m_aa != null;
		if (!flag)
		{
			bool flag2 = ((islandView == IslandView.Note || islandView == IslandView.RecordSetup || (uint)(islandView - 14) <= 1u) ? true : false);
			flag = flag2;
		}
		P(flag);
		if (islandView != IslandView.Expanded)
		{
			j(false);
		}
		AutomationProperties.SetName(this.c, (islandView == IslandView.PhoneAnswer) ? this.m_aB : ((islandView == IslandView.Working && LivePhoneCount > 0) ? AutomationProperties.GetName(this.a) : global::a.A.A(global::a.A.Island_Automation, B(islandView))));
		(double, double, double) dims = IslandWindow.A[islandView];
		if (islandView == IslandView.Working && LivePhoneCount > 0)
		{
			dims = (330.0, 38.0, 19.0);
		}
		if (islandView == IslandView.Permission && this.m_A.Sessions.Any((AgentSession P_0) => P_0.Id == this.m_A.Pending.FirstOrDefault()?.SessionId && (object)P_0.Phone != null))
		{
			dims = (600.0, 200.0, 32.0);
		}
		double item;
		double num3;
		double num2;
		(num2, num3, item) = A(dims, this.m_aA);
		if (islandView == IslandView.Note)
		{
			num3 += NoteExtraHeight;
		}
		else if (islandView == IslandView.Hub)
		{
			double num4 = num3;
			HubPanel? hubPanel = this.m_A;
			num3 = num4 + ((hubPanel != null && hubPanel.QrOpen) ? 136.0 : 0.0);
			this.m_A?.A(PersonalSignedIn, PhoneReady, this.m_A?.PhoneName);
			num3 += this.m_A?.PhoneExtraHeight ?? 0.0;
			this.B.Height = num3;
		}
		else if (islandView == IslandView.RecordSetup)
		{
			num3 += this.m_A?.ExtraHeight ?? 0.0;
			this.b.Height = num3;
		}
		else if (islandView == IslandView.Expanded)
		{
			num3 += (UsageShown ? 76.0 : 0.0);
			num3 += (NowFriendsShown ? 52.0 : 0.0);
			num3 += (double)((this.p.Visibility == Visibility.Visible) ? (LivePhoneCount * 56) : 0);
			num2 += (double)((FriendsAvailable || GardenAvailable || IncenseAvailable) ? 40 : 0);
			this.K.Height = num3;
			this.K.Width = num2;
		}
		else if (islandView == IslandView.Drop && StripOpen != DropStrip.None)
		{
			num3 = 346.0;
			num2 = DropWidth;
		}
		else if (islandView == IslandView.Drop && TextTooLong)
		{
			num3 = 229.0;
		}
		else if (islandView == IslandView.Drop)
		{
			num2 = DropWidth;
		}
		else if (islandView == IslandView.Toast)
		{
			num2 = this.m_B ?? num2;
			this.c.Width = num2;
		}
		else
		{
			if (islandView == IslandView.Sent)
			{
				double? sentWide = SentWide;
				if (sentWide.HasValue)
				{
					double valueOrDefault2 = sentWide.GetValueOrDefault();
					num2 = valueOrDefault2;
					this.F.Width = num2;
					if (ToolsNotice)
					{
						item = 19.0;
						num3 = 38.0;
						num2 = 300.0;
					}
					goto IL_06d6;
				}
			}
			if (islandView == IslandView.Sending)
			{
				num2 = (this.m_aG ? 300.0 : num2);
				this.e.Width = num2;
			}
			else if (islandView == IslandView.Sent && SentError)
			{
				num2 = 320.0;
				this.F.Width = num2;
			}
			else if (islandView == IslandView.Sent)
			{
				this.F.Width = num2;
			}
			else if (((uint)(islandView - 1) <= 1u || islandView == IslandView.Music || islandView == IslandView.Water) ? true : false)
			{
				if (islandView == IslandView.Music)
				{
					CI();
				}
				num2 = A(islandView, num2);
				this.m_A[islandView].Width = num2;
			}
			else if (islandView == IslandView.Sticker)
			{
				num2 = ((this.j.Text == global::a.A.Garden_Nudge || this.j.Text == global::a.A.Garden_NudgeDone) ? 400.0 : num2);
				this.m_A[islandView].Width = num2;
			}
		}
		goto IL_06d6;
		IL_0730:
		double num5;
		num2 = num5;
		num2 = (this.m_aA ? (num2 / 0.8421052631578947) : num2);
		this.m_A[islandView].Width = num2;
		goto IL_0775;
		IL_06d6:
		flag = A(islandView);
		if (flag)
		{
			bool flag2 = ((islandView == IslandView.Bar || islandView == IslandView.Countdown) ? true : false);
			flag = !flag2;
		}
		if (flag && (islandView != IslandView.Sent || !ToolsNotice))
		{
			if (islandView == IslandView.Toast)
			{
				double? sentWide = this.m_B;
				if (sentWide.HasValue)
				{
					num5 = num2;
					goto IL_0730;
				}
			}
			num5 = A(islandView, this.m_aA, num2);
			goto IL_0730;
		}
		if (this.m_aA && islandView == IslandView.Countdown)
		{
			num2 /= 0.8421052631578947;
		}
		goto IL_0775;
		IL_0775:
		cD();
		J(true);
		this.C.Visibility = (A(islandView) ? Visibility.Collapsed : Visibility.Visible);
		A((W: num2, H: num3, R: item));
		d(num3);
		a(islandMode);
		ch();
		D(islandMode);
		bl();
		CA();
		Bw();
		Cn();
		if (this.m_A != IslandView.Expanded)
		{
			Cm();
		}
	}

	private IslandView c(IslandMode P_0)
	{
		switch (P_0)
		{
		case IslandMode.Bar:
			return (this.m_aA || this.m_E || this.m_BB || this.m_Be) ? IslandView.Rest : IslandView.Bar;
		case IslandMode.Sessions:
			return global::B.u.A(this.m_A, this.m_A, DateTimeOffset.UtcNow);
		case IslandMode.Music:
			return IslandView.Music;
		case IslandMode.Expanded:
			return IslandView.Expanded;
		case IslandMode.Permission:
			return IslandView.Permission;
		case IslandMode.Question:
			return IslandView.Question;
		case IslandMode.PhoneAnswer:
			return IslandView.PhoneAnswer;
		case IslandMode.Note:
			return IslandView.Note;
		case IslandMode.Hub:
			return PhoneOpen ? IslandView.Phone : IslandView.Hub;
		case IslandMode.Toast:
			return IslandView.Toast;
		case IslandMode.Sticker:
			return IslandView.Sticker;
		case IslandMode.Water:
			return IslandView.Water;
		case IslandMode.RecordSetup:
			return IslandView.RecordSetup;
		case IslandMode.Countdown:
			return IslandView.Countdown;
		case IslandMode.Recording:
			return IslandView.Recording;
		case IslandMode.Upload:
		{
			int result;
			if (!FriendPicking)
			{
				if (!LanPicking)
				{
					(int, int)? tuple = this.m_A;
					result = (tuple.HasValue ? 18 : (HeifShowing ? 24 : (SentShowing ? 19 : 16)));
				}
				else
				{
					result = 17;
				}
			}
			else
			{
				result = 22;
			}
			return (IslandView)result;
		}
		default:
			return IslandView.Bar;
		}
	}

	private static string B(IslandView P_0)
	{
		switch (P_0)
		{
		case IslandView.Bar:
		case IslandView.Rest:
			return global::a.A.Island_View_Rest;
		case IslandView.Working:
			return global::a.A.Island_State_Working;
		case IslandView.Needs:
			return global::a.A.Island_State_NeedsInput;
		case IslandView.Done:
			return global::a.A.Island_State_Done;
		case IslandView.Music:
			return global::a.A.Island_View_Music;
		case IslandView.Expanded:
			return global::a.A.Island_View_Expanded;
		case IslandView.Note:
			return global::a.A.Island_Tab_Notes;
		case IslandView.Permission:
		case IslandView.Question:
			return global::a.A.Island_State_NeedsApproval;
		case IslandView.RecordSetup:
			return global::a.A.RecSetup_Title;
		case IslandView.Countdown:
		case IslandView.Recording:
			return global::a.A.Rec_Label;
		case IslandView.Hub:
			return global::a.A.File_HubTitle;
		case IslandView.Phone:
			return global::a.A.Phone_Title;
		case IslandView.Drop:
		case IslandView.Pick:
		case IslandView.Sending:
		case IslandView.Sent:
		case IslandView.FriendPick:
		case IslandView.EditHeif:
			return global::a.A.Island_View_Send;
		case IslandView.Sticker:
			return global::a.A.Nav_Friends;
		case IslandView.Water:
			return global::a.A.Garden_Tab;
		default:
			return global::a.A.Island_View_Rest;
		}
	}

	private void A(FrameworkElement? oldView, FrameworkElement P_1)
	{
		if (oldView != null)
		{
			oldView.BeginAnimation(UIElement.OpacityProperty, null);
			oldView.Visibility = Visibility.Collapsed;
			oldView.Effect = null;
		}
		P_1.Visibility = Visibility.Visible;
		cD();
		if (!Motion.Enabled)
		{
			P_1.BeginAnimation(UIElement.OpacityProperty, null);
			P_1.Opacity = 1.0;
			P_1.RenderTransform = Transform.Identity;
			P_1.Effect = null;
			return;
		}
		P_1.Opacity = 0.0;
		ScaleTransform scaleTransform = new ScaleTransform(0.96, 0.96);
		P_1.RenderTransformOrigin = new System.Windows.Point(0.5, 0.0);
		P_1.RenderTransform = scaleTransform;
		BlurEffect A = new BlurEffect
		{
			Radius = 6.0,
			RenderingBias = RenderingBias.Performance
		};
		P_1.Effect = A;
		P_1.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 420.0, Motion.EaseOut, 120.0));
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.96, 1.0, 420.0, Motion.EaseOut, 120.0));
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.96, 1.0, 420.0, Motion.EaseOut, 120.0));
		DoubleAnimation doubleAnimation = Motion.FromTo(6.0, 0.0, 420.0, Motion.EaseOut, 120.0);
		doubleAnimation.Completed += delegate
		{
			if (P_1.Effect == A)
			{
				P_1.Effect = null;
			}
		};
		A.BeginAnimation(BlurEffect.RadiusProperty, doubleAnimation);
	}

	private void cD()
	{
		double num = ((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width);
		IslandView? islandView = this.m_A;
		if (islandView.HasValue)
		{
			IslandView valueOrDefault = islandView.GetValueOrDefault();
			FrameworkElement frameworkElement = this.m_A[valueOrDefault];
			Canvas.SetLeft(frameworkElement, Math.Round((num - frameworkElement.Width) / 2.0));
			Canvas.SetTop(frameworkElement, 0.0);
		}
		cd();
		CQ();
	}

	private void OnShellRadiusChanged(double radius)
	{
		this.c.CornerRadius = ((this.m_aA && !ToolsNotice) ? new CornerRadius(0.0, 0.0, radius, radius) : new CornerRadius(radius));
		bb();
		cd();
		Ca();
	}

	private void cd()
	{
		double num = ((this.c.ActualWidth > 0.0) ? this.c.ActualWidth : this.c.Width);
		double num2 = ((this.c.ActualHeight > 0.0) ? this.c.ActualHeight : this.c.Height);
		double num3 = Math.Min(ShellRadius, Math.Min(num, num2) / 2.0);
		RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(0.0, 0.0, num, num2), num3, num3);
		this.c.Clip = ((this.m_aA && !ToolsNotice) ? ((Geometry)new CombinedGeometry(GeometryCombineMode.Union, rectangleGeometry, new RectangleGeometry(new Rect(0.0, 0.0, num, num2 / 2.0)))) : ((Geometry)rectangleGeometry));
	}

	private void A((double W, double H, double R) target)
	{
		if (!(Math.Abs(target.W - this.m_A.W) < 0.5) || !(Math.Abs(target.H - this.m_A.H) < 0.5) || !(Math.Abs(target.R - this.m_A.R) < 0.5))
		{
			(double Ms, IEasingFunction Ease) tuple = C(target.H);
			double item = tuple.Ms;
			IEasingFunction item2 = tuple.Ease;
			this.m_aS = false;
			this.m_A = target;
			this.c.BeginAnimation(FrameworkElement.WidthProperty, Motion.To(target.W, item, item2));
			this.c.BeginAnimation(FrameworkElement.HeightProperty, Motion.To(target.H, item, item2));
			BeginAnimation(IslandWindow.m_a, Motion.To(target.R, item, item2));
		}
	}

	private void cE()
	{
		if (Motion.Enabled && !this.m_BF)
		{
			this.B.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(0.35, 1.0, 480.0, Motion.SpringIsland));
			this.B.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(0.35, 1.0, 480.0, Motion.SpringIsland));
			this.c.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 260.0));
		}
	}

	private void OnViewShown(IslandView view)
	{
		n(view == IslandView.Rest);
		O(view == IslandView.Needs);
		switch (view)
		{
		case IslandView.Done:
			A(this.E, this.C);
			cf();
			cG();
			break;
		case IslandView.Sent:
			A(this.G, this.F);
			break;
		case IslandView.Toast:
			A(this.F, 0.0);
			break;
		}
		if (this.m_g)
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(n));
		}
	}

	private void ce()
	{
		this.B.Text = DateTime.Now.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.InvariantCulture);
		IReadOnlyList<AgentSession> sessions = this.m_A.Sessions;
		List<AgentSession> source = sessions.Where(delegate(AgentSession P_0)
		{
			AgentSessionState state = P_0.State;
			return (uint)(state - 1) <= 2u;
		}).ToList();
		AgentSession agentSession = source.FirstOrDefault((AgentSession P_0) => P_0.State == AgentSessionState.Working) ?? sessions.FirstOrDefault(delegate(AgentSession P_0)
		{
			PhoneAgentInfo phone = P_0.Phone;
			return (object)phone != null && phone.End == null;
		});
		if ((object)agentSession != null)
		{
			A(this.A, agentSession.Agent, true);
			this.c.Text = agentSession.ProjectName;
			int num = source.Count((AgentSession P_0) => P_0.State == AgentSessionState.Working);
			this.C.Text = ((num > 1) ? global::a.A.A(global::a.A.Island_Sessions, num) : string.Empty);
			this.C.Visibility = p(num > 1);
		}
		A(agentSession);
		A(this.B, agentSession?.Agent, (object)agentSession != null);
		this.B.Visibility = p((object)agentSession != null);
		List<AgentSession> list = sessions.Where(delegate(AgentSession P_0)
		{
			AgentSessionState state = P_0.State;
			return (uint)(state - 2) <= 1u;
		}).ToList();
		AgentSession agentSession2 = list.FirstOrDefault();
		if ((object)agentSession2 != null)
		{
			A(this.a, agentSession2.Agent);
			this.d.Text = global::a.A.A(global::a.A.Island_NeedsAnswer, v(agentSession2.Agent));
			this.D.Text = list.Count.ToString(CultureInfo.CurrentCulture);
		}
		AgentSession agentSession3 = (from P_0 in sessions
			where P_0.State == AgentSessionState.Done
			orderby P_0.UpdatedAt descending
			select P_0).FirstOrDefault();
		if ((object)agentSession3 != null)
		{
			this.F.Text = agentSession3.ProjectName;
		}
	}

	private static void A(AgentLogo P_0, string? agent, bool P_2 = false)
	{
		P_0.Agent = agent;
		P_0.Spinning = P_2;
	}

	private static string v(string? agent)
	{
		if (!(agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()))
		{
			if (agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
			{
				return global::a.A.Row_Antigravity;
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJF();
		}
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSP();
	}

	private void cF()
	{
		for (int i = 0; i < 2; i++)
		{
			TextBlock textBlock = new TextBlock
			{
				Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJu(),
				FontSize = 10.0,
				FontWeight = FontWeights.Bold,
				Opacity = 0.0,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5)
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			this.D.Children.Add(textBlock);
		}
	}

	private void n(bool P_0)
	{
		for (int i = 0; i < this.D.Children.Count; i++)
		{
			ai CS_0024_003C_003E8__locals33 = new ai();
			CS_0024_003C_003E8__locals33.A = (TextBlock)this.D.Children[i];
			Motion.WhileVisible(CS_0024_003C_003E8__locals33.A, null, null);
			if (!P_0 || !Motion.Enabled)
			{
				CS_0024_003C_003E8__locals33.A.BeginAnimation(UIElement.OpacityProperty, null);
				CS_0024_003C_003E8__locals33.A.Opacity = 0.0;
				continue;
			}
			CS_0024_003C_003E8__locals33.A = TimeSpan.FromMilliseconds(1200 * i);
			CS_0024_003C_003E8__locals33.A = new QuadraticEase
			{
				EasingMode = EasingMode.EaseIn
			};
			CS_0024_003C_003E8__locals33.A = new TranslateTransform();
			CS_0024_003C_003E8__locals33.A = new ScaleTransform();
			CS_0024_003C_003E8__locals33.A.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)CS_0024_003C_003E8__locals33.A,
					(Transform)CS_0024_003C_003E8__locals33.A
				}
			};
			Motion.WhileVisible(CS_0024_003C_003E8__locals33.A, delegate
			{
				CS_0024_003C_003E8__locals33.A.BeginAnimation(UIElement.OpacityProperty, CS_0024_003C_003E8__locals33.A(CS_0024_003C_003E8__locals33.A, (0.0, 0.0), (0.3, 1.0), (1.0, 0.0)));
				CS_0024_003C_003E8__locals33.A.BeginAnimation(TranslateTransform.XProperty, CS_0024_003C_003E8__locals33.A(CS_0024_003C_003E8__locals33.A, (0.0, 0.0), (1.0, 8.0)));
				CS_0024_003C_003E8__locals33.A.BeginAnimation(TranslateTransform.YProperty, CS_0024_003C_003E8__locals33.A(CS_0024_003C_003E8__locals33.A, (0.0, 4.0), (1.0, -12.0)));
				CS_0024_003C_003E8__locals33.A.BeginAnimation(ScaleTransform.ScaleXProperty, CS_0024_003C_003E8__locals33.A(CS_0024_003C_003E8__locals33.A, (0.0, 0.7), (1.0, 1.1)));
				CS_0024_003C_003E8__locals33.A.BeginAnimation(ScaleTransform.ScaleYProperty, CS_0024_003C_003E8__locals33.A(CS_0024_003C_003E8__locals33.A, (0.0, 0.7), (1.0, 1.1)));
			}, delegate
			{
				CS_0024_003C_003E8__locals33.A.BeginAnimation(UIElement.OpacityProperty, null);
				CS_0024_003C_003E8__locals33.A.Opacity = 0.0;
				CS_0024_003C_003E8__locals33.A.BeginAnimation(TranslateTransform.XProperty, null);
				CS_0024_003C_003E8__locals33.A.BeginAnimation(TranslateTransform.YProperty, null);
				CS_0024_003C_003E8__locals33.A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
				CS_0024_003C_003E8__locals33.A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			});
		}
	}

	private void O(bool P_0)
	{
		ScaleTransform A = (ScaleTransform)this.d.RenderTransform;
		ScaleTransform a = (ScaleTransform)this.A.RenderTransform;
		Motion.WhileVisible(this.d, null, null);
		Motion.WhileVisible(this.A, null, null);
		if (!P_0 || !Motion.Enabled)
		{
			A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			a.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			a.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.Opacity = 0.0;
			return;
		}
		Motion.WhileVisible(this.d, delegate
		{
			DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 1.18, TimeSpan.FromMilliseconds(700L))
			{
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			});
			A.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			A.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
		}, delegate
		{
			A.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			A.BeginAnimation(ScaleTransform.ScaleYProperty, null);
		});
		Motion.WhileVisible(this.A, delegate
		{
			DoubleAnimation animation = Motion.Ambient(new DoubleAnimation(1.0, 1.6, TimeSpan.FromMilliseconds(1400L))
			{
				RepeatBehavior = RepeatBehavior.Forever
			});
			a.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			a.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
			this.A.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(0.55, 0.0, TimeSpan.FromMilliseconds(1400L))
			{
				RepeatBehavior = RepeatBehavior.Forever
			}));
		}, delegate
		{
			a.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			a.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			this.A.BeginAnimation(UIElement.OpacityProperty, null);
			this.A.Opacity = 0.0;
		});
	}

	private static void A(FrameworkElement P_0, Shape P_1)
	{
		A(P_0, 200.0);
		P_1.BeginAnimation(Shape.StrokeDashOffsetProperty, Motion.Enabled ? Motion.FromTo(7.5, 0.0, 500.0, Motion.EaseOut, 350.0) : null);
		if (!Motion.Enabled)
		{
			P_1.StrokeDashOffset = 0.0;
		}
	}

	private static void A(FrameworkElement P_0, double P_1)
	{
		if (P_0.RenderTransform is ScaleTransform scaleTransform)
		{
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 550.0, Motion.Pop, P_1));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo((!Motion.Enabled) ? 1 : 0, 1.0, 550.0, Motion.Pop, P_1));
		}
	}

	private void cf()
	{
		if (Motion.Enabled && this.B.RenderTransform is TransformGroup { Children: { Count: 2 } children } && children[0] is RotateTransform rotateTransform && children[1] is TranslateTransform translateTransform)
		{
			translateTransform.BeginAnimation(TranslateTransform.YProperty, a((0.0, 0.0), (0.4, -9.0), (0.7, 0.0), (1.0, 0.0)));
			rotateTransform.BeginAnimation(RotateTransform.AngleProperty, a((0.0, 0.0), (0.4, -6.0), (0.7, 4.0), (1.0, 0.0)));
		}
	}

	private void cG()
	{
		this.e.Children.Clear();
		if (Motion.Enabled)
		{
			(double W, double H, double R) tuple = IslandWindow.A[IslandView.Done];
			double item = tuple.W;
			double item2 = tuple.H;
			item = (this.m_aA ? (A(IslandView.Done, true, item) / 0.8421052631578947) : item);
			double length = (this.c.ActualWidth + item) / 2.0 - 40.0 - 7.0;
			double length2 = this.c.Margin.Top + item2 / 2.0;
			for (int i = 0; i < 14; i++)
			{
				double num = (double)(-160 + 24 * i) * Math.PI / 180.0;
				int num2 = 46 + i % 3 * 18;
				double to = Math.Round(Math.Cos(num) * (double)num2 + 30.0);
				double to2 = Math.Round(Math.Sin(num) * (double)num2 * 0.9 + 20.0);
				TranslateTransform translateTransform = new TranslateTransform();
				RotateTransform rotateTransform = new RotateTransform();
				System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
				{
					Width = 7.0,
					Height = 7.0,
					RadiusX = 2.0,
					RadiusY = 2.0,
					Fill = new SolidColorBrush(IslandWindow.m_A[i % IslandWindow.m_A.Length]),
					Opacity = 0.0,
					RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
					RenderTransform = new TransformGroup
					{
						Children = 
						{
							(Transform)rotateTransform,
							(Transform)translateTransform
						}
					}
				};
				Canvas.SetLeft(rectangle, length);
				Canvas.SetTop(rectangle, length2);
				this.e.Children.Add(rectangle);
				int num3 = 300 + i % 4 * 30;
				rectangle.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(1.0, 0.0, 1100.0, Motion.EaseOut, num3));
				translateTransform.BeginAnimation(TranslateTransform.XProperty, Motion.FromTo(0.0, to, 1100.0, Motion.EaseOut, num3));
				translateTransform.BeginAnimation(TranslateTransform.YProperty, Motion.FromTo(0.0, to2, 1100.0, Motion.EaseOut, num3));
				rotateTransform.BeginAnimation(RotateTransform.AngleProperty, Motion.FromTo(0.0, 53 * i, 1100.0, Motion.EaseOut, num3));
			}
		}
	}

	private void cg()
	{
		IReadOnlyList<AgentSession> sessions = this.m_A.Sessions;
		bm();
		this.l.Visibility = p(sessions.Count > 0);
		this.aS.Visibility = p(sessions.Count > 0);
	}

	private void cH()
	{
		global::B.g g = this.m_A;
		this.W.Visibility = p((object)g != null);
		if ((object)g != null)
		{
			this.g.Text = g.Title;
			this.H.Text = g.Artist;
			this.H.Visibility = p(!string.IsNullOrEmpty(g.Artist));
			A(this.F, A(g.Artwork));
			M();
			this.ap.Text = g.Title;
			this.aQ.Text = (string.IsNullOrEmpty(g.Artist) ? g.Source : (g.Artist + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + g.Source));
			this.R.Content = global::A.J.A(g.IsPlaying ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRH() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRh());
			this.R.IsEnabled = g.CanTogglePlayPause;
			this.q.IsEnabled = g.CanPrevious;
			this.r.IsEnabled = g.CanNext;
		}
	}

	private ImageBrush? A(BitmapSource? P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		if (P_0 != this.m_a)
		{
			ImageBrush imageBrush = new ImageBrush(P_0)
			{
				Stretch = Stretch.UniformToFill
			};
			if (imageBrush.CanFreeze)
			{
				imageBrush.Freeze();
			}
			this.m_A = imageBrush;
			this.m_a = P_0;
		}
		return this.m_A;
	}

	private static void A(Border P_0, System.Windows.Media.Brush? art)
	{
		if (art == null)
		{
			P_0.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY());
		}
		else
		{
			P_0.Background = art;
		}
	}

	private void A(PendingPermission? P_0)
	{
		if ((object)P_0 == null)
		{
			if (this.m_aL != null)
			{
				A((IReadOnlyList<AgentQuestion>?)null);
			}
			this.m_aL = null;
			this.m_n.Stop();
			return;
		}
		bool flag = P_0.ToolName == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afv();
		AgentSession agentSession = this.m_A.Sessions.FirstOrDefault((AgentSession agentSession2) => agentSession2.Id == P_0.SessionId);
		string text = W(agentSession?.Agent);
		string text2 = ((this.m_A.Pending.Count > 1) ? global::a.A.A(global::a.A.Island_Queue, 1, this.m_A.Pending.Count) : string.Empty);
		A(this.C, agentSession?.Agent);
		A(this.c, agentSession?.Agent);
		this.ak.Text = global::a.A.A(global::a.A.Island_Permission_Title, w(agentSession?.Agent), P_0.ToolName);
		this.aL.Text = P_0.ProjectName + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + P_0.ToolName;
		this.am.Text = a(P_0);
		TextBlock textBlock = this.aK;
		string text3 = (this.aN.Text = text2);
		textBlock.Text = text3;
		A(agentSession, P_0);
		this.aO.Text = v(agentSession?.Agent) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO() + P_0.ProjectName;
		System.Windows.Controls.Button button = this.k;
		object content = (this.m.Content = global::a.A.A(global::a.A.Island_AskInAgent, text));
		button.Content = content;
		if (this.m_aL != P_0.RequestId)
		{
			bool flag2 = this.m_aL != null;
			this.m_aL = P_0.RequestId;
			IReadOnlyList<AgentQuestion> readOnlyList = (flag ? AgentQuestion.Parse(P_0.ToolName, P_0.ToolInputJson ?? P_0.ToolInput) : null);
			A(readOnlyList);
			TextBlock textBlock2 = this.an;
			string text6;
			if (readOnlyList != null && readOnlyList.Count == 1)
			{
				AgentQuestion agentQuestion = readOnlyList[0];
				text6 = agentQuestion.Question;
			}
			else
			{
				text6 = global::a.A.A(global::a.A.Island_Question_Title, P_0.ProjectName);
			}
			textBlock2.Text = text6;
			this.M.Visibility = p(readOnlyList != null);
			o(false);
			this.m_n.Stop();
			this.m_n.Start();
			if (flag2)
			{
				this.i.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.EaseOut));
				this.j.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(0.0, 1.0, 350.0, Motion.EaseOut));
			}
		}
	}

	internal static string a(PendingPermission P_0)
	{
		string text = P_0.ToolInput;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
			{
				string[] array = new string[6]
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSp(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSQ(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSq(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSR(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSr(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acz()
				};
				foreach (string propertyName in array)
				{
					if (jsonDocument.RootElement.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
					{
						text = value.GetString() ?? text;
						break;
					}
				}
			}
		}
		catch (JsonException)
		{
		}
		if (P_0.ToolInputTruncated)
		{
			text = text + Environment.NewLine + global::a.A.Island_Truncated;
		}
		if (text.Length <= 4000)
		{
			return text;
		}
		return text.Substring(0, 4000) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaS();
	}

	private void OnTick()
	{
		bc();
		an();
		Br();
		bY();
		c();
		Cn();
		if (this.m_A == IslandMode.Hidden)
		{
			return;
		}
		nint handle = new WindowInteropHelper(this).Handle;
		if (!global::b.f.B(handle))
		{
			Hide();
			cc();
			return;
		}
		if (this.m_A == null)
		{
			global::b.f.a(handle);
		}
		this.B.Text = DateTime.Now.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cc(), CultureInfo.InvariantCulture);
		ch();
		l();
		Q();
		Cv();
		bl();
		bool flag = cb() != this.m_A;
		if (!flag)
		{
			IslandMode islandMode = this.m_A;
			bool flag2 = ((islandMode == IslandMode.Sessions || islandMode == IslandMode.Upload) ? true : false);
			flag = flag2 && c(this.m_A) != this.m_A;
		}
		if (flag)
		{
			cc();
		}
	}

	private void ch()
	{
		global::B.g g = this.m_A;
		if ((object)g == null || this.m_A != IslandMode.Expanded || g.Duration <= TimeSpan.Zero)
		{
			TextBlock textBlock = this.aR;
			string text = (this.aq.Text = string.Empty);
			textBlock.Text = text;
			this.X.Width = 0.0;
		}
		else
		{
			TimeSpan timeSpan = g.A(DateTimeOffset.UtcNow);
			double actualWidth = ((FrameworkElement)this.X.Parent).ActualWidth;
			this.X.Width = actualWidth * Math.Clamp(timeSpan / g.Duration, 0.0, 1.0);
			this.aR.Text = C(timeSpan);
			this.aq.Text = C(g.Duration);
		}
	}

	private void o(bool P_0)
	{
		this.m_am = P_0;
		System.Windows.Controls.Button button = this.l;
		bool isEnabled = (this.M.IsEnabled = P_0 && bT());
		button.IsEnabled = isEnabled;
		this.L.IsEnabled = P_0;
	}

	private void A(PermissionReply P_0)
	{
		string text = this.m_aL;
		if (text != null)
		{
			o(false);
			this.m_A?.Invoke(text, P_0);
		}
	}

	private void OnAllow(object sender, RoutedEventArgs e)
	{
		A((this.m_A == null) ? ((PermissionReply)PermissionDecision.Allow) : new PermissionReply(PermissionDecision.Allow, bt()));
	}

	private void OnDeny(object sender, RoutedEventArgs e)
	{
		A((PermissionReply)PermissionDecision.Deny);
	}

	private void OnAsk(object sender, RoutedEventArgs e)
	{
		A((PermissionReply)PermissionDecision.AskInAgent);
	}

	private void OnPrevious(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke(MediaCommand.Previous);
	}

	private void OnPlayPause(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke(MediaCommand.PlayPause);
	}

	private void OnNext(object sender, RoutedEventArgs e)
	{
		this.m_A?.Invoke(MediaCommand.Next);
	}

	private void OnSessionDismiss(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: global::b.B tag })
		{
			this.m_e?.Invoke(tag.Session.Id);
		}
	}

	private void OnSessionClick(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.Button { Tag: global::b.B tag })
		{
			this.m_A?.Invoke(tag.Session);
		}
	}

	private void OnShellMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (this.m_BA && (this.m_M.IsEnabled || this.m_A == IslandMode.Expanded))
		{
			this.m_m.Stop();
			return;
		}
		this.m_BA = true;
		this.m_m.Stop();
		if (this.m_A != IslandMode.Expanded)
		{
			this.m_M.Stop();
			this.m_M.Start();
		}
	}

	private void OnShellMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)delegate
		{
			if (!PointerOnIsland)
			{
				cI();
			}
		});
	}

	private void cI()
	{
		this.m_BA = false;
		this.m_M.Stop();
		if (!this.m_f && !DetailOpening && !StickyView && !this.m_c && !BookmarkTyping && this.m_A == null)
		{
			this.m_m.Stop();
			this.m_m.Interval = IslandWindow.m_T;
			this.m_m.Start();
		}
	}

	private void OnIslandClick()
	{
		IslandView? islandView = this.m_A;
		if (!islandView.HasValue)
		{
			return;
		}
		switch (islandView.GetValueOrDefault())
		{
		case IslandView.Bar:
			this.m_BB = true;
			cc();
			return;
		case IslandView.Toast:
			if ((object)this.m_A != null)
			{
				this.m_F = null;
				this.m_A = null;
				cc();
				this.m_A?.e();
				return;
			}
			break;
		case IslandView.Rest:
		case IslandView.Working:
		case IslandView.Needs:
		case IslandView.Done:
		case IslandView.Music:
			break;
		default:
			return;
		}
		this.m_M.Stop();
		this.m_F = null;
		this.m_az = true;
		cc();
	}

	private void OnIslandKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		global::a.I setup = this.m_A.Setup;
		if ((object)setup != null && (e.Key == Key.Escape || (e.Key == Key.Return && !(Keyboard.FocusedElement is System.Windows.Controls.Primitives.ButtonBase))))
		{
			e.Handled = true;
			((e.Key == Key.Return) ? setup.Start : setup.Cancel)();
		}
		else if (A(e.Key))
		{
			e.Handled = true;
		}
		else
		{
			if (e.Key != Key.Escape)
			{
				return;
			}
			e.Handled = true;
			if (this.m_aa != null)
			{
				bN();
				e.Handled = true;
			}
			else
			{
				if (bG() || aX() || this.e() || Bl())
				{
					return;
				}
				if (NoteOpen)
				{
					this.m_A.J();
					cc();
					return;
				}
				if (HubOpen)
				{
					CW();
				}
				else if (PhoneOpen)
				{
					Cw();
				}
				else if (LanPicking)
				{
					Bq();
				}
				this.m_az = false;
				this.m_BB = false;
				cc();
			}
		}
	}

	private void P(bool P_0)
	{
		if (P_0 == this.m_Bc)
		{
			return;
		}
		this.m_Bc = P_0;
		nint handle = new WindowInteropHelper(this).Handle;
		if (handle != IntPtr.Zero)
		{
			global::b.f.b(handle, P_0 || this.m_aN || this.m_C || this.m_ac);
			if (P_0)
			{
				Activate();
			}
		}
	}

	protected override void OnDeactivated(EventArgs e)
	{
		base.OnDeactivated(e);
		if (this.m_A == IslandView.Hub)
		{
			CW();
			cc();
		}
		else if (this.m_A == IslandView.Phone)
		{
			Cw();
			cc();
		}
		else
		{
			if (this.m_A == IslandView.Note && !NoteHasChanges)
			{
				NoteEditor? noteEditor = this.m_A;
				if (noteEditor == null || !noteEditor.PickingPictures)
				{
					be();
					cc();
					goto IL_009c;
				}
			}
			if (this.m_C && !this.m_c)
			{
				B(false);
				q();
			}
		}
		goto IL_009c;
		IL_009c:
		j(false);
	}

	private void ci()
	{
		if (this.m_A == null && global::b.f.b())
		{
			return;
		}
		int num = default(int);
		bool flag = this.m_A == null && A(out num) == 0;
		if (flag)
		{
			bool flag2 = num == 4;
			if (!flag2)
			{
				bool flag3 = (uint)(num - 2) <= 1u;
				flag2 = flag3 && global::b.f.C(global::b.f.A(this));
			}
			flag = flag2;
		}
		bool flag4 = flag;
		if (flag4 != this.m_Ba)
		{
			this.m_Ba = flag4;
			cc();
		}
	}

	private DispatcherTimer A(TimeSpan P_0, Action P_1)
	{
		DispatcherTimer dispatcherTimer = new DispatcherTimer(P_0, DispatcherPriority.Normal, delegate
		{
			P_1();
		}, base.Dispatcher);
		dispatcherTimer.Stop();
		return dispatcherTimer;
	}

	private static global::b.B a(AgentSession P_0)
	{
		(System.Windows.Media.Brush, System.Windows.Media.Brush) tuple;
		switch (P_0.State)
		{
		case AgentSessionState.Working:
			tuple = (IslandWindow.m_l, IslandWindow.m_j);
			break;
		case AgentSessionState.NeedsApproval:
		case AgentSessionState.NeedsInput:
			tuple = (IslandWindow.m_M, IslandWindow.m_K);
			break;
		case AgentSessionState.Done:
			tuple = (IslandWindow.m_m, IslandWindow.m_k);
			break;
		default:
			tuple = (IslandWindow.m_N, IslandWindow.m_L);
			break;
		}
		(System.Windows.Media.Brush, System.Windows.Media.Brush) tuple2 = tuple;
		System.Windows.Media.Brush item = tuple2.Item1;
		System.Windows.Media.Brush item2 = tuple2.Item2;
		string projectName = P_0.ProjectName;
		string text = w(P_0.Agent);
		string text2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aO();
		PhoneAgentInfo phone = P_0.Phone;
		return new global::b.B(projectName, text + text2 + (((object)phone != null) ? global::a.A.A(global::a.A.PhoneAgent_Opened, phone.Kind) : B(P_0)), A(P_0.State), item, item2, P_0);
	}

	internal static string B(AgentSession P_0)
	{
		if (P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
		{
			if (P_0.HostProcess != null && !string.Equals(P_0.HostProcess, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJl(), StringComparison.OrdinalIgnoreCase))
			{
				return global::a.A.Island_Host_AntigravityCli;
			}
			return global::a.A.Island_Host_Ide;
		}
		if (string.Equals(P_0.HostProcess, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afi(), StringComparison.OrdinalIgnoreCase))
		{
			return global::a.A.Island_Host_VSCode;
		}
		if (P_0.Agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb())
		{
			if (!string.Equals(P_0.HostProcess, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJk(), StringComparison.OrdinalIgnoreCase))
			{
				return global::a.A.Island_Host_CodexCli;
			}
			return global::a.A.Island_Host_ChatGPT;
		}
		if (!(P_0.Entrypoint == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJL()) && !string.Equals(P_0.HostProcess, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm(), StringComparison.OrdinalIgnoreCase))
		{
			return global::a.A.Island_Host_Terminal;
		}
		return global::a.A.Island_Host_Desktop;
	}

	private static string W(string? agent)
	{
		if (!(agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()))
		{
			if (agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
			{
				return global::a.A.Row_Antigravity;
			}
			return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJF();
		}
		return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJk();
	}

	private static string w(string? agent)
	{
		if (!(agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()))
		{
			if (agent == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC())
			{
				return global::a.A.Row_Antigravity;
			}
			return global::a.A.Row_Claude;
		}
		return global::a.A.Row_Codex;
	}

	private static string A(AgentSessionState P_0)
	{
		return P_0 switch
		{
			AgentSessionState.Idle => global::a.A.Island_State_Idle, 
			AgentSessionState.Working => global::a.A.Island_State_Working, 
			AgentSessionState.NeedsApproval => global::a.A.Island_State_NeedsApproval, 
			AgentSessionState.NeedsInput => global::a.A.Island_State_NeedsInput, 
			_ => global::a.A.Island_State_Done, 
		};
	}

	private static string C(TimeSpan P_0)
	{
		if (!(P_0.TotalHours >= 1.0))
		{
			return P_0.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cn(), CultureInfo.InvariantCulture);
		}
		return P_0.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSS(), CultureInfo.InvariantCulture);
	}

	private static Visibility p(bool P_0)
	{
		if (!P_0)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	private static System.Windows.Media.Brush A(byte P_0, byte P_1, byte P_2, byte P_3 = byte.MaxValue)
	{
		return a(System.Windows.Media.Color.FromArgb(P_3, P_0, P_1, P_2));
	}

	private static System.Windows.Media.Brush a(System.Windows.Media.Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	[DllImport("shell32.dll", EntryPoint = "SHQueryUserNotificationState")]
	private static extern int A(out int P_0);

	internal static bool A(System.Windows.Point P_0, Rect P_1, double P_2)
	{
		if (P_0.X >= P_1.Left && P_0.X < P_1.Right && P_0.Y >= P_1.Top)
		{
			return P_0.Y < P_2;
		}
		return false;
	}

	internal static bool B(bool P_0, bool P_1)
	{
		if (P_0)
		{
			return !P_1;
		}
		return false;
	}

	private void cJ()
	{
		if (Yielding)
		{
			if (this.m_O.IsEnabled)
			{
				cj();
			}
		}
		else
		{
			cK();
			this.m_BE = (this.m_Be = false);
		}
		if (this.m_A != IslandMode.Hidden && base.IsVisible)
		{
			cc();
		}
	}

	internal static bool A(IslandMode P_0, bool P_1, bool P_2, bool P_3 = false)
	{
		if (P_1 && !P_2)
		{
			return P_0 switch
			{
				IslandMode.Music => !P_3, 
				IslandMode.Bar => true, 
				_ => false, 
			};
		}
		return false;
	}

	internal static bool A(Rect P_0, Rect P_1)
	{
		Rect rect = Rect.Intersect(P_0, P_1);
		if (!rect.IsEmpty && rect.Width > 0.0)
		{
			return rect.Height > 0.0;
		}
		return false;
	}

	private void cj()
	{
		if (!Yielding)
		{
			return;
		}
		if (this.m_P == null)
		{
			this.m_P = new DispatcherTimer(TimeSpan.FromMilliseconds(150L), DispatcherPriority.Background, delegate
			{
				cL();
			}, base.Dispatcher);
		}
		this.m_P.Start();
	}

	private void cK()
	{
		this.m_P?.Stop();
	}

	private Rect ck()
	{
		double dpiScaleX = VisualTreeHelper.GetDpi(this).DpiScaleX;
		double num = (this.m_aA ? 230.0 : (IslandWindow.A[IslandView.Music].W * this.m_L)) * dpiScaleX;
		double height = (this.m_aA ? 32.0 : ((a(false, this.m_L) + PillHeight) * this.m_L)) * dpiScaleX;
		return new Rect((base.Left + base.Width / 2.0) * dpiScaleX - num / 2.0, RowTop * dpiScaleX, num, height);
	}

	private void cL()
	{
		if (!Yielding || this.m_BC || this.m_A == IslandMode.Hidden || !base.IsVisible)
		{
			return;
		}
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		Rect rect = ck();
		Rect rect2;
		bool flag = global::b.f.A(out rect2) && A(rect2, rect);
		bool flag2 = global::b.f.C();
		if (this.m_Be && !flag2)
		{
			this.m_G = utcNow + IslandWindow.m_V;
		}
		if (utcNow >= this.m_G)
		{
			this.m_BD = false;
		}
		if (global::b.f.A(out System.Windows.Point point))
		{
			System.Drawing.Rectangle bounds = IslandScreen.Bounds;
			Rect rect3 = new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height);
			bool flag3 = A(point, rect3, rect3.Top + 3.0);
			bool num = !this.m_BF && A(this.b, point);
			bool flag4 = this.m_BD && A(point, rect3, Math.Max(rect.Bottom, rect3.Top + 3.0));
			if (num || flag4)
			{
				this.m_G = utcNow + IslandWindow.m_V;
			}
			else if (flag3 && this.m_BF)
			{
				DateTimeOffset valueOrDefault = this.m_f.GetValueOrDefault();
				if (!this.m_f.HasValue)
				{
					valueOrDefault = utcNow;
					this.m_f = valueOrDefault;
				}
				if (utcNow - this.m_f.Value >= IslandWindow.m_u)
				{
					this.m_G = utcNow + IslandWindow.m_V;
					this.m_BD = true;
				}
			}
			if (!flag3)
			{
				this.m_f = null;
			}
		}
		bool num2 = flag != this.m_BE || flag2 != this.m_Be;
		this.m_BE = flag;
		this.m_Be = flag2;
		if (num2 || A(this.m_A, this.m_BE, Shown, AgentWorking) != this.m_BF)
		{
			cc();
		}
	}

	private static bool A(FrameworkElement P_0, System.Windows.Point P_1)
	{
		System.Windows.Point point = P_0.PointFromScreen(P_1);
		if (point.X >= 0.0 && point.Y >= 0.0 && point.X <= P_0.ActualWidth)
		{
			return point.Y <= P_0.ActualHeight;
		}
		return false;
	}

	private void D(IslandMode P_0)
	{
		bool flag = A(P_0, this.m_BE, Shown, AgentWorking);
		if (flag != this.m_BF)
		{
			this.m_BF = flag;
			global::b.f.B(new WindowInteropHelper(this).Handle, flag);
			this.c.IsHitTestVisible = !flag;
			this.c.BeginAnimation(UIElement.OpacityProperty, null);
			if (!flag)
			{
				this.c.Opacity = 1.0;
				cE();
			}
			else if (!Motion.Enabled)
			{
				this.c.Opacity = 0.0;
			}
			else
			{
				this.c.BeginAnimation(UIElement.OpacityProperty, Motion.FromTo(1.0, 0.0, 180.0, Motion.EaseOut));
				this.B.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.FromTo(1.0, 0.6, 180.0, Motion.EaseOut));
				this.B.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.FromTo(1.0, 0.6, 180.0, Motion.EaseOut));
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_Bf)
		{
			this.m_Bf = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSs(), UriKind.Relative);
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
			((IslandWindow)P_1).PreviewMouseDown += OnPhoneOutsidePress;
			((IslandWindow)P_1).Deactivated += OnPhoneDeactivated;
			break;
		case 2:
			this.c = (Grid)P_1;
			break;
		case 3:
			this.B = (ScaleTransform)P_1;
			break;
		case 4:
			this.b = (ScaleTransform)P_1;
			break;
		case 5:
			this.b = (Border)P_1;
			this.b.MouseEnter += OnShellMouseEnter;
			this.b.MouseLeave += OnShellMouseLeave;
			break;
		case 6:
			this.a = (System.Windows.Shapes.Path)P_1;
			break;
		case 7:
			this.B = (System.Windows.Shapes.Path)P_1;
			break;
		case 8:
			this.C = (Border)P_1;
			break;
		case 9:
			this.A = (DropShadowEffect)P_1;
			break;
		case 10:
			this.b = (Canvas)P_1;
			break;
		case 11:
			this.C = (Canvas)P_1;
			break;
		case 12:
			this.c = (Border)P_1;
			this.c.PreviewDragEnter += OnShellDragEnter;
			this.c.PreviewDragOver += OnShellDragOver;
			this.c.PreviewDragLeave += OnShellDragLeave;
			this.c.PreviewDrop += OnShellDrop;
			this.c.MouseEnter += OnShellMouseEnter;
			this.c.MouseLeave += OnShellMouseLeave;
			this.c.MouseLeftButtonDown += OnShellLeftDown;
			this.c.PreviewMouseLeftButtonUp += OnShellLeftUp;
			this.c.MouseMove += OnShellMouseMove;
			this.c.LostMouseCapture += OnShellLostCapture;
			break;
		case 13:
			this.C = (ScaleTransform)P_1;
			break;
		case 14:
			this.c = (Canvas)P_1;
			break;
		case 15:
			this.D = (Grid)P_1;
			break;
		case 16:
			this.A = (DockPanel)P_1;
			break;
		case 17:
			this.A = (PetView)P_1;
			break;
		case 18:
			this.D = (Canvas)P_1;
			break;
		case 19:
			this.B = (System.Windows.Controls.Button)P_1;
			this.B.Click += OnPotClick;
			break;
		case 20:
			this.B = (TextBlock)P_1;
			break;
		case 21:
			this.a = (DockPanel)P_1;
			break;
		case 22:
			this.A = (AgentLogo)P_1;
			break;
		case 23:
			this.D = (Border)P_1;
			break;
		case 24:
			this.d = (Border)P_1;
			break;
		case 25:
			this.b = (TextBlock)P_1;
			break;
		case 26:
			this.b = (System.Windows.Controls.Button)P_1;
			this.b.Click += OnPotClick;
			break;
		case 27:
			this.a = (PetView)P_1;
			break;
		case 28:
			this.C = (TextBlock)P_1;
			break;
		case 29:
			this.c = (TextBlock)P_1;
			break;
		case 30:
			this.B = (DockPanel)P_1;
			break;
		case 31:
			this.a = (AgentLogo)P_1;
			break;
		case 32:
			this.A = (Ellipse)P_1;
			break;
		case 33:
			this.d = (Grid)P_1;
			break;
		case 34:
			this.D = (TextBlock)P_1;
			break;
		case 35:
			this.d = (TextBlock)P_1;
			break;
		case 36:
			this.b = (DockPanel)P_1;
			break;
		case 37:
			this.E = (Border)P_1;
			break;
		case 38:
			this.E = (TextBlock)P_1;
			break;
		case 39:
			this.a = (Ellipse)P_1;
			break;
		case 40:
			this.b = (System.Windows.Shapes.Path)P_1;
			break;
		case 41:
			this.e = (TextBlock)P_1;
			break;
		case 42:
			this.C = (DockPanel)P_1;
			break;
		case 43:
			this.E = (Grid)P_1;
			break;
		case 44:
			this.C = (System.Windows.Shapes.Path)P_1;
			break;
		case 45:
			this.B = (PetView)P_1;
			break;
		case 46:
			this.F = (TextBlock)P_1;
			break;
		case 47:
			this.f = (TextBlock)P_1;
			break;
		case 48:
			this.e = (Grid)P_1;
			break;
		case 49:
			this.e = (Border)P_1;
			break;
		case 50:
			this.F = (Border)P_1;
			break;
		case 51:
			this.C = (System.Windows.Controls.Button)P_1;
			this.C.Click += OnPotClick;
			break;
		case 52:
			this.f = (Border)P_1;
			break;
		case 53:
			this.G = (TextBlock)P_1;
			break;
		case 54:
			this.B = (AgentLogo)P_1;
			break;
		case 55:
			this.g = (TextBlock)P_1;
			break;
		case 56:
			this.H = (TextBlock)P_1;
			break;
		case 57:
			this.G = (Border)P_1;
			break;
		case 58:
			this.g = (Border)P_1;
			break;
		case 59:
			this.c = (DockPanel)P_1;
			break;
		case 60:
			this.F = (Grid)P_1;
			break;
		case 61:
			this.B = (Ellipse)P_1;
			break;
		case 62:
			this.c = (System.Windows.Shapes.Path)P_1;
			break;
		case 63:
			this.A = (ContentControl)P_1;
			break;
		case 64:
			this.h = (TextBlock)P_1;
			break;
		case 65:
			this.I = (TextBlock)P_1;
			break;
		case 66:
			this.D = (DockPanel)P_1;
			break;
		case 67:
			this.A = (AvatarView)P_1;
			break;
		case 68:
			this.a = (StackPanel)P_1;
			break;
		case 69:
			this.H = (Border)P_1;
			break;
		case 70:
			this.i = (TextBlock)P_1;
			break;
		case 71:
			this.J = (TextBlock)P_1;
			break;
		case 72:
			this.j = (TextBlock)P_1;
			break;
		case 73:
			this.d = (DockPanel)P_1;
			this.d.MouseLeftButtonUp += OnWaterClick;
			break;
		case 74:
			this.B = (System.Windows.Controls.Image)P_1;
			break;
		case 75:
			this.b = (AgentLogo)P_1;
			break;
		case 76:
			this.c = (System.Windows.Controls.Button)P_1;
			this.c.Click += OnWaterDrank;
			break;
		case 77:
			this.D = (System.Windows.Controls.Button)P_1;
			this.D.Click += OnWaterLater;
			break;
		case 78:
			this.d = (System.Windows.Controls.Button)P_1;
			this.d.Click += OnWaterUndo;
			break;
		case 79:
			this.K = (TextBlock)P_1;
			break;
		case 80:
			this.k = (TextBlock)P_1;
			break;
		case 81:
			this.f = (Grid)P_1;
			this.f.MouseLeftButtonUp += OnCountdownClick;
			break;
		case 82:
			this.b = (Ellipse)P_1;
			break;
		case 83:
			this.L = (TextBlock)P_1;
			break;
		case 84:
			this.E = (DockPanel)P_1;
			break;
		case 85:
			this.C = (Ellipse)P_1;
			break;
		case 86:
			this.E = (System.Windows.Controls.Button)P_1;
			this.E.Click += OnRecStop;
			break;
		case 87:
			this.e = (System.Windows.Controls.Button)P_1;
			this.e.Click += OnRecPause;
			break;
		case 88:
			this.D = (System.Windows.Shapes.Path)P_1;
			break;
		case 89:
			this.F = (System.Windows.Controls.Button)P_1;
			this.F.Click += OnRecSysMute;
			break;
		case 90:
			this.d = (System.Windows.Shapes.Path)P_1;
			break;
		case 91:
			this.f = (System.Windows.Controls.Button)P_1;
			this.f.Click += OnRecMicMute;
			break;
		case 92:
			this.E = (System.Windows.Shapes.Path)P_1;
			break;
		case 93:
			this.l = (TextBlock)P_1;
			break;
		case 94:
			this.e = (DockPanel)P_1;
			break;
		case 95:
			this.c = (Ellipse)P_1;
			break;
		case 96:
			this.D = (Ellipse)P_1;
			break;
		case 97:
			this.M = (TextBlock)P_1;
			break;
		case 98:
			this.m = (TextBlock)P_1;
			break;
		case 99:
			this.F = (DockPanel)P_1;
			break;
		case 100:
			this.G = (Grid)P_1;
			break;
		case 101:
			this.h = (Border)P_1;
			break;
		case 102:
			this.d = (Ellipse)P_1;
			break;
		case 103:
			this.E = (Ellipse)P_1;
			break;
		case 104:
			this.g = (Grid)P_1;
			break;
		case 105:
			this.e = (System.Windows.Shapes.Path)P_1;
			break;
		case 106:
			this.N = (TextBlock)P_1;
			break;
		case 107:
			this.F = (System.Windows.Shapes.Path)P_1;
			break;
		case 108:
			this.G = (System.Windows.Controls.Button)P_1;
			this.G.Click += OnStoryUndo;
			break;
		case 109:
			this.n = (TextBlock)P_1;
			break;
		case 110:
			this.e = (Ellipse)P_1;
			break;
		case 111:
			this.O = (TextBlock)P_1;
			break;
		case 112:
			this.g = (System.Windows.Controls.Button)P_1;
			this.g.Click += OnStoryRetry;
			break;
		case 113:
			this.o = (TextBlock)P_1;
			break;
		case 114:
			this.P = (TextBlock)P_1;
			break;
		case 115:
			this.f = (DockPanel)P_1;
			this.f.MouseEnter += OnHeifHover;
			this.f.MouseLeave += OnHeifHover;
			break;
		case 116:
			this.H = (Grid)P_1;
			break;
		case 117:
			this.H = (System.Windows.Controls.Button)P_1;
			this.H.Click += OnHeifClose;
			break;
		case 118:
			this.h = (System.Windows.Controls.Button)P_1;
			this.h.Click += OnHeifStore;
			break;
		case 119:
			this.p = (TextBlock)P_1;
			break;
		case 120:
			this.Q = (TextBlock)P_1;
			break;
		case 121:
			this.q = (TextBlock)P_1;
			break;
		case 122:
			this.G = (DockPanel)P_1;
			break;
		case 123:
			this.R = (TextBlock)P_1;
			break;
		case 124:
			this.r = (TextBlock)P_1;
			break;
		case 125:
			this.A = (Viewbox)P_1;
			break;
		case 126:
			this.S = (TextBlock)P_1;
			break;
		case 127:
			this.I = (Border)P_1;
			break;
		case 128:
			this.s = (TextBlock)P_1;
			break;
		case 129:
			this.c = (ScrollViewer)P_1;
			this.c.PreviewMouseWheel += OnStripWheel;
			this.c.ScrollChanged += OnZonesScrolled;
			break;
		case 130:
			this.h = (Grid)P_1;
			break;
		case 131:
			this.A = (ColumnDefinition)P_1;
			break;
		case 132:
			this.a = (ColumnDefinition)P_1;
			break;
		case 133:
			this.B = (ColumnDefinition)P_1;
			break;
		case 134:
			this.b = (ColumnDefinition)P_1;
			break;
		case 135:
			this.C = (ColumnDefinition)P_1;
			break;
		case 136:
			this.c = (ColumnDefinition)P_1;
			break;
		case 137:
			this.D = (ColumnDefinition)P_1;
			break;
		case 138:
			this.I = (Grid)P_1;
			break;
		case 139:
			this.i = (Border)P_1;
			break;
		case 140:
			this.C = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 141:
			this.J = (Border)P_1;
			break;
		case 142:
			this.A = (PremiumBadge)P_1;
			break;
		case 143:
			this.f = (System.Windows.Shapes.Path)P_1;
			break;
		case 144:
			this.T = (TextBlock)P_1;
			break;
		case 145:
			this.t = (TextBlock)P_1;
			break;
		case 146:
			this.j = (Border)P_1;
			break;
		case 147:
			this.U = (TextBlock)P_1;
			break;
		case 148:
			this.i = (Grid)P_1;
			break;
		case 149:
			this.K = (Border)P_1;
			break;
		case 150:
			this.c = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 151:
			this.k = (Border)P_1;
			break;
		case 152:
			this.a = (PremiumBadge)P_1;
			break;
		case 153:
			this.J = (Grid)P_1;
			break;
		case 154:
			this.F = (Ellipse)P_1;
			break;
		case 155:
			this.u = (TextBlock)P_1;
			break;
		case 156:
			this.V = (TextBlock)P_1;
			break;
		case 157:
			this.L = (Border)P_1;
			break;
		case 158:
			this.v = (TextBlock)P_1;
			break;
		case 159:
			this.j = (Grid)P_1;
			break;
		case 160:
			this.l = (Border)P_1;
			break;
		case 161:
			this.D = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 162:
			this.M = (Border)P_1;
			break;
		case 163:
			this.G = (System.Windows.Shapes.Path)P_1;
			break;
		case 164:
			this.W = (TextBlock)P_1;
			break;
		case 165:
			this.w = (TextBlock)P_1;
			break;
		case 166:
			this.K = (Grid)P_1;
			break;
		case 167:
			this.m = (Border)P_1;
			break;
		case 168:
			this.d = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 169:
			this.N = (Border)P_1;
			break;
		case 170:
			this.B = (StackPanel)P_1;
			break;
		case 171:
			this.g = (System.Windows.Shapes.Path)P_1;
			break;
		case 172:
			this.X = (TextBlock)P_1;
			break;
		case 173:
			this.x = (TextBlock)P_1;
			break;
		case 174:
			this.n = (Border)P_1;
			break;
		case 175:
			this.H = (System.Windows.Shapes.Path)P_1;
			break;
		case 176:
			this.Y = (TextBlock)P_1;
			break;
		case 177:
			this.k = (Grid)P_1;
			break;
		case 178:
			this.O = (Border)P_1;
			break;
		case 179:
			this.E = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 180:
			this.o = (Border)P_1;
			break;
		case 181:
			this.b = (StackPanel)P_1;
			break;
		case 182:
			this.h = (System.Windows.Shapes.Path)P_1;
			break;
		case 183:
			this.y = (TextBlock)P_1;
			break;
		case 184:
			this.Z = (TextBlock)P_1;
			break;
		case 185:
			this.L = (Grid)P_1;
			this.L.MouseLeftButtonUp += OnBookmarkZoneClick;
			break;
		case 186:
			this.P = (Border)P_1;
			break;
		case 187:
			this.e = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 188:
			this.p = (Border)P_1;
			break;
		case 189:
			this.C = (StackPanel)P_1;
			break;
		case 190:
			this.I = (System.Windows.Shapes.Path)P_1;
			break;
		case 191:
			this.z = (TextBlock)P_1;
			break;
		case 192:
			this.aA = (TextBlock)P_1;
			break;
		case 193:
			this.c = (StackPanel)P_1;
			break;
		case 194:
			this.aa = (TextBlock)P_1;
			break;
		case 195:
			this.aB = (TextBlock)P_1;
			break;
		case 196:
			this.ab = (TextBlock)P_1;
			break;
		case 197:
			this.l = (Grid)P_1;
			break;
		case 198:
			this.Q = (Border)P_1;
			break;
		case 199:
			this.F = (System.Windows.Shapes.Rectangle)P_1;
			break;
		case 200:
			this.M = (Grid)P_1;
			break;
		case 201:
			this.i = (System.Windows.Shapes.Path)P_1;
			break;
		case 202:
			this.aC = (TextBlock)P_1;
			break;
		case 203:
			this.ac = (TextBlock)P_1;
			break;
		case 204:
			this.g = (DockPanel)P_1;
			break;
		case 205:
			this.aD = (TextBlock)P_1;
			break;
		case 206:
			this.ad = (TextBlock)P_1;
			break;
		case 207:
			this.D = (ScrollViewer)P_1;
			this.D.PreviewMouseWheel += OnStripWheel;
			this.D.ScrollChanged += OnZonesScrolled;
			break;
		case 208:
			this.m = (Grid)P_1;
			break;
		case 209:
			this.N = (Grid)P_1;
			break;
		case 210:
			this.q = (Border)P_1;
			break;
		case 211:
			this.R = (Border)P_1;
			break;
		case 212:
			this.J = (System.Windows.Shapes.Path)P_1;
			break;
		case 213:
			this.aE = (TextBlock)P_1;
			break;
		case 214:
			this.ae = (TextBlock)P_1;
			break;
		case 215:
			this.r = (Border)P_1;
			break;
		case 216:
			this.n = (Grid)P_1;
			break;
		case 217:
			this.f = (Ellipse)P_1;
			break;
		case 218:
			this.S = (Border)P_1;
			break;
		case 219:
			this.aF = (TextBlock)P_1;
			break;
		case 220:
			this.af = (TextBlock)P_1;
			break;
		case 221:
			this.aG = (TextBlock)P_1;
			break;
		case 222:
			this.s = (Border)P_1;
			break;
		case 223:
			this.ag = (TextBlock)P_1;
			break;
		case 224:
			this.d = (ScrollViewer)P_1;
			this.d.PreviewMouseWheel += OnStripWheel;
			break;
		case 225:
			this.A = (ItemsControl)P_1;
			break;
		case 226:
			this.H = (DockPanel)P_1;
			break;
		case 227:
			this.aH = (TextBlock)P_1;
			break;
		case 228:
			this.ah = (TextBlock)P_1;
			break;
		case 229:
			this.I = (System.Windows.Controls.Button)P_1;
			this.I.Click += OnFriendPickCancel;
			break;
		case 230:
			this.i = (System.Windows.Controls.Button)P_1;
			this.i.Click += OnFriendPickSend;
			break;
		case 231:
			this.D = (StackPanel)P_1;
			break;
		case 232:
			this.h = (DockPanel)P_1;
			break;
		case 233:
			this.aI = (TextBlock)P_1;
			break;
		case 234:
			this.ai = (TextBlock)P_1;
			break;
		case 235:
			this.J = (System.Windows.Controls.Button)P_1;
			this.J.Click += OnPickAll;
			break;
		case 236:
			this.j = (System.Windows.Controls.Button)P_1;
			this.j.Click += OnLanCancel;
			break;
		case 237:
			this.K = (System.Windows.Controls.Button)P_1;
			this.K.Click += OnLanSend;
			break;
		case 238:
			this.I = (DockPanel)P_1;
			break;
		case 239:
			this.aJ = (TextBlock)P_1;
			break;
		case 240:
			this.a = (ItemsControl)P_1;
			break;
		case 243:
			this.aj = (TextBlock)P_1;
			break;
		case 244:
			this.i = (DockPanel)P_1;
			break;
		case 245:
			this.C = (AgentLogo)P_1;
			break;
		case 246:
			this.T = (Border)P_1;
			break;
		case 247:
			this.aK = (TextBlock)P_1;
			break;
		case 248:
			this.ak = (TextBlock)P_1;
			break;
		case 249:
			this.aL = (TextBlock)P_1;
			break;
		case 250:
			this.t = (Border)P_1;
			break;
		case 251:
			this.al = (TextBlock)P_1;
			break;
		case 252:
			this.J = (DockPanel)P_1;
			break;
		case 253:
			this.aM = (TextBlock)P_1;
			break;
		case 254:
			this.k = (System.Windows.Controls.Button)P_1;
			this.k.Click += OnAsk;
			break;
		case 255:
			this.L = (System.Windows.Controls.Button)P_1;
			this.L.Click += OnDeny;
			break;
		case 256:
			this.l = (System.Windows.Controls.Button)P_1;
			this.l.Click += OnAllow;
			break;
		case 257:
			this.U = (Border)P_1;
			break;
		case 258:
			this.am = (TextBlock)P_1;
			break;
		case 259:
			this.j = (DockPanel)P_1;
			break;
		case 260:
			this.c = (AgentLogo)P_1;
			break;
		case 261:
			this.aN = (TextBlock)P_1;
			break;
		case 262:
			this.an = (TextBlock)P_1;
			break;
		case 263:
			this.aO = (TextBlock)P_1;
			break;
		case 264:
			this.M = (System.Windows.Controls.Button)P_1;
			this.M.Click += OnAllow;
			break;
		case 265:
			this.m = (System.Windows.Controls.Button)P_1;
			this.m.Click += OnAsk;
			break;
		case 266:
			this.O = (Grid)P_1;
			break;
		case 267:
			this.d = (StackPanel)P_1;
			break;
		case 268:
			this.a = (ContentControl)P_1;
			break;
		case 269:
			this.B = (ContentControl)P_1;
			break;
		case 270:
			this.b = (ContentControl)P_1;
			break;
		case 271:
			this.C = (ContentControl)P_1;
			break;
		case 272:
			this.K = (DockPanel)P_1;
			break;
		case 273:
			this.k = (DockPanel)P_1;
			break;
		case 274:
			this.N = (System.Windows.Controls.Button)P_1;
			this.N.Click += OnReceiveClick;
			break;
		case 275:
			this.n = (System.Windows.Controls.Button)P_1;
			this.n.Click += OnScreenshotClick;
			break;
		case 276:
			this.O = (System.Windows.Controls.Button)P_1;
			this.O.Click += OnRecordClick;
			break;
		case 277:
			this.o = (System.Windows.Controls.Button)P_1;
			this.o.Click += OnPhoneClick;
			break;
		case 278:
			this.A = (ToolsBarButton)P_1;
			break;
		case 279:
			this.A = (Popup)P_1;
			this.A.Closed += OnToolsMenuClosed;
			break;
		case 280:
			this.u = (Border)P_1;
			break;
		case 281:
			this.P = (System.Windows.Controls.Button)P_1;
			this.P.Click += OnSettingsClick;
			break;
		case 282:
			this.V = (Border)P_1;
			break;
		case 283:
			this.E = (StackPanel)P_1;
			break;
		case 284:
			this.A = (System.Windows.Controls.RadioButton)P_1;
			this.A.Checked += OnTabChecked;
			break;
		case 285:
			this.a = (System.Windows.Controls.RadioButton)P_1;
			this.a.Checked += OnTabChecked;
			break;
		case 286:
			this.B = (System.Windows.Controls.RadioButton)P_1;
			this.B.Checked += OnTabChecked;
			break;
		case 287:
			this.b = (System.Windows.Controls.RadioButton)P_1;
			this.b.Checked += OnTabChecked;
			break;
		case 288:
			this.C = (System.Windows.Controls.RadioButton)P_1;
			this.C.Checked += OnTabChecked;
			break;
		case 289:
			this.c = (System.Windows.Controls.RadioButton)P_1;
			this.c.Checked += OnTabChecked;
			break;
		case 290:
			this.o = (Grid)P_1;
			break;
		case 291:
			this.D = (System.Windows.Controls.RadioButton)P_1;
			this.D.Checked += OnTabChecked;
			break;
		case 292:
			this.v = (Border)P_1;
			break;
		case 293:
			this.e = (StackPanel)P_1;
			break;
		case 294:
			this.p = (System.Windows.Controls.Button)P_1;
			this.p.Click += OnUpdateLater;
			break;
		case 295:
			this.Q = (System.Windows.Controls.Button)P_1;
			this.Q.Click += OnUpdateNow;
			break;
		case 296:
			this.ao = (TextBlock)P_1;
			break;
		case 297:
			this.P = (Grid)P_1;
			break;
		case 298:
			this.p = (Grid)P_1;
			break;
		case 299:
			this.d = (ColumnDefinition)P_1;
			break;
		case 300:
			this.L = (DockPanel)P_1;
			break;
		case 301:
			this.aP = (TextBlock)P_1;
			break;
		case 302:
			this.E = (ScrollViewer)P_1;
			this.E.PreviewMouseWheel += OnStripWheel;
			break;
		case 303:
			this.F = (StackPanel)P_1;
			break;
		case 304:
			this.B = (ItemsControl)P_1;
			break;
		case 305:
			this.W = (Border)P_1;
			break;
		case 306:
			this.w = (Border)P_1;
			break;
		case 307:
			this.j = (System.Windows.Shapes.Path)P_1;
			break;
		case 308:
			this.b = (PetView)P_1;
			break;
		case 309:
			this.ap = (TextBlock)P_1;
			break;
		case 310:
			this.aQ = (TextBlock)P_1;
			break;
		case 311:
			this.X = (Border)P_1;
			break;
		case 312:
			this.aq = (TextBlock)P_1;
			break;
		case 313:
			this.aR = (TextBlock)P_1;
			break;
		case 314:
			this.q = (System.Windows.Controls.Button)P_1;
			this.q.Click += OnPrevious;
			break;
		case 315:
			this.R = (System.Windows.Controls.Button)P_1;
			this.R.Click += OnPlayPause;
			break;
		case 316:
			this.r = (System.Windows.Controls.Button)P_1;
			this.r.Click += OnNext;
			break;
		case 317:
			this.l = (DockPanel)P_1;
			break;
		case 318:
			this.ar = (TextBlock)P_1;
			break;
		case 319:
			this.aS = (TextBlock)P_1;
			break;
		case 320:
			this.b = (ItemsControl)P_1;
			break;
		case 326:
			this.M = (DockPanel)P_1;
			break;
		case 327:
			this.@as = (TextBlock)P_1;
			break;
		case 328:
			this.Q = (Grid)P_1;
			break;
		case 329:
			this.f = (StackPanel)P_1;
			break;
		case 330:
			this.b = (TranslateTransform)P_1;
			break;
		case 331:
			this.aT = (TextBlock)P_1;
			break;
		case 332:
			this.G = (StackPanel)P_1;
			break;
		case 333:
			this.C = (PetView)P_1;
			break;
		case 334:
			this.at = (TextBlock)P_1;
			break;
		case 335:
			this.q = (Grid)P_1;
			break;
		case 336:
			this.A = (FolderColumn)P_1;
			break;
		case 337:
			this.aU = (TextBlock)P_1;
			break;
		case 338:
			this.S = (System.Windows.Controls.Button)P_1;
			this.S.Click += OnClipPause;
			break;
		case 339:
			this.s = (System.Windows.Controls.Button)P_1;
			this.s.Click += OnClipClear;
			break;
		case 340:
			this.au = (TextBlock)P_1;
			break;
		case 341:
			this.e = (ScrollViewer)P_1;
			break;
		case 342:
			this.C = (ItemsControl)P_1;
			break;
		case 348:
			this.aV = (TextBlock)P_1;
			break;
		case 349:
			this.R = (Grid)P_1;
			break;
		case 350:
			this.a = (FolderColumn)P_1;
			break;
		case 351:
			this.c = (ItemsControl)P_1;
			break;
		case 355:
			this.r = (Grid)P_1;
			this.r.PreviewMouseLeftButtonDown += OnFriendsPanelPress;
			break;
		case 356:
			this.g = (StackPanel)P_1;
			break;
		case 357:
			this.b = (System.Windows.Controls.Image)P_1;
			break;
		case 358:
			this.av = (TextBlock)P_1;
			break;
		case 359:
			this.aW = (TextBlock)P_1;
			break;
		case 360:
			this.T = (System.Windows.Controls.Button)P_1;
			this.T.Click += OnFriendsIslandSettings;
			break;
		case 361:
			this.x = (Border)P_1;
			break;
		case 362:
			this.aw = (TextBlock)P_1;
			break;
		case 363:
			this.S = (Grid)P_1;
			break;
		case 364:
			this.Y = (Border)P_1;
			break;
		case 365:
			this.a = (AvatarView)P_1;
			break;
		case 366:
			this.t = (System.Windows.Controls.Button)P_1;
			this.t.Click += OnFriendsMePhoto;
			break;
		case 367:
			this.y = (Border)P_1;
			break;
		case 368:
			this.Z = (Border)P_1;
			break;
		case 369:
			this.aX = (TextBlock)P_1;
			break;
		case 370:
			this.U = (System.Windows.Controls.Button)P_1;
			this.U.Click += OnFriendsPhotoButton;
			break;
		case 371:
			this.u = (System.Windows.Controls.Button)P_1;
			this.u.Click += OnFriendsClearStatus;
			break;
		case 372:
			this.V = (System.Windows.Controls.Button)P_1;
			this.V.Click += OnFriendsPost;
			break;
		case 373:
			this.ax = (TextBlock)P_1;
			break;
		case 374:
			this.v = (System.Windows.Controls.Button)P_1;
			this.v.Click += OnFriendsPostRetry;
			break;
		case 375:
			this.c = (ContentControl)P_1;
			break;
		case 376:
			this.K = (System.Windows.Shapes.Path)P_1;
			break;
		case 377:
			this.aY = (TextBlock)P_1;
			break;
		case 378:
			this.a = (System.Windows.Controls.TextBox)P_1;
			this.a.KeyDown += OnFriendsStatusKey;
			this.a.TextChanged += OnFriendsStatusTyped;
			this.a.GotKeyboardFocus += OnFriendsStatusFocus;
			this.a.LostKeyboardFocus += OnFriendsStatusFocus;
			break;
		case 379:
			this.W = (System.Windows.Controls.Button)P_1;
			this.W.Click += OnFriendsIslandInvite;
			break;
		case 380:
			this.ay = (TextBlock)P_1;
			break;
		case 381:
			this.H = (StackPanel)P_1;
			break;
		case 382:
			this.m = (DockPanel)P_1;
			this.m.DragEnter += OnPhotoDragOver;
			this.m.DragOver += OnPhotoDragOver;
			this.m.Drop += OnPhotoDrop;
			break;
		case 383:
			this.w = (System.Windows.Controls.Button)P_1;
			this.w.Click += OnPhotoPaneClose;
			break;
		case 384:
			this.aZ = (TextBlock)P_1;
			break;
		case 385:
			this.az = (TextBlock)P_1;
			break;
		case 386:
			this.z = (Border)P_1;
			break;
		case 387:
			this.X = (System.Windows.Controls.Button)P_1;
			this.X.Click += OnPhotoGetPremium;
			break;
		case 388:
			this.BA = (TextBlock)P_1;
			break;
		case 389:
			this.s = (Grid)P_1;
			break;
		case 390:
			this.x = (System.Windows.Controls.Button)P_1;
			this.x.Click += OnPhotoChoosePc;
			break;
		case 391:
			this.Ba = (TextBlock)P_1;
			break;
		case 392:
			this.BB = (TextBlock)P_1;
			break;
		case 393:
			this.aA = (Border)P_1;
			break;
		case 394:
			this.Bb = (TextBlock)P_1;
			break;
		case 395:
			this.aa = (Border)P_1;
			break;
		case 396:
			this.C = (System.Windows.Controls.Image)P_1;
			break;
		case 397:
			this.aB = (Border)P_1;
			break;
		case 398:
			this.BC = (TextBlock)P_1;
			break;
		case 399:
			this.ab = (Border)P_1;
			break;
		case 400:
			this.Bc = (TextBlock)P_1;
			break;
		case 401:
			this.BD = (TextBlock)P_1;
			break;
		case 402:
			this.Bd = (TextBlock)P_1;
			break;
		case 403:
			this.aC = (Border)P_1;
			break;
		case 404:
			this.k = (System.Windows.Shapes.Path)P_1;
			break;
		case 405:
			this.BE = (TextBlock)P_1;
			break;
		case 406:
			this.ac = (Border)P_1;
			break;
		case 407:
			this.aD = (Border)P_1;
			break;
		case 408:
			this.Y = (System.Windows.Controls.Button)P_1;
			this.Y.Click += OnPhotoNewCode;
			break;
		case 409:
			this.T = (Grid)P_1;
			break;
		case 410:
			this.ad = (Border)P_1;
			break;
		case 411:
			this.aE = (Border)P_1;
			break;
		case 412:
			this.ae = (Border)P_1;
			break;
		case 413:
			this.Be = (TextBlock)P_1;
			break;
		case 414:
			this.BF = (TextBlock)P_1;
			break;
		case 415:
			this.Bf = (TextBlock)P_1;
			break;
		case 416:
			this.BG = (TextBlock)P_1;
			break;
		case 417:
			this.h = (StackPanel)P_1;
			break;
		case 418:
			this.Bg = (TextBlock)P_1;
			break;
		case 419:
			this.aF = (Border)P_1;
			break;
		case 420:
			this.I = (StackPanel)P_1;
			break;
		case 421:
			this.y = (System.Windows.Controls.Button)P_1;
			this.y.Click += OnPhotoAnother;
			break;
		case 422:
			this.Z = (System.Windows.Controls.Button)P_1;
			this.Z.Click += OnPhotoPost;
			break;
		case 423:
			this.N = (DockPanel)P_1;
			break;
		case 424:
			this.B = (AvatarView)P_1;
			break;
		case 425:
			this.G = (Ellipse)P_1;
			break;
		case 426:
			this.z = (System.Windows.Controls.Button)P_1;
			this.z.Click += OnFriendsSendFile;
			break;
		case 427:
			this.t = (Grid)P_1;
			break;
		case 428:
			this.aA = (System.Windows.Controls.Button)P_1;
			this.aA.Click += OnFriendsGarden;
			break;
		case 429:
			this.BH = (TextBlock)P_1;
			break;
		case 430:
			this.U = (Grid)P_1;
			break;
		case 431:
			this.aa = (System.Windows.Controls.Button)P_1;
			this.aa.Click += OnFriendsViewPhoto;
			this.aa.MouseEnter += OnMediaThumbHover;
			this.aa.MouseLeave += OnMediaThumbHover;
			break;
		case 432:
			this.af = (Border)P_1;
			break;
		case 433:
			this.L = (System.Windows.Shapes.Path)P_1;
			break;
		case 434:
			this.u = (Grid)P_1;
			break;
		case 435:
			this.aG = (Border)P_1;
			break;
		case 436:
			this.Bh = (TextBlock)P_1;
			break;
		case 437:
			this.BI = (TextBlock)P_1;
			break;
		case 438:
			this.Bi = (TextBlock)P_1;
			break;
		case 439:
			this.ag = (Border)P_1;
			break;
		case 440:
			this.BJ = (TextBlock)P_1;
			break;
		case 441:
			this.aH = (Border)P_1;
			break;
		case 442:
			this.Bj = (TextBlock)P_1;
			break;
		case 443:
			this.BK = (TextBlock)P_1;
			break;
		case 444:
			this.A = (UniformGrid)P_1;
			break;
		case 445:
			this.V = (Grid)P_1;
			this.V.PreviewMouseLeftButtonDown += OnBookmarksPanelPress;
			break;
		case 446:
			this.B = (FolderColumn)P_1;
			break;
		case 447:
			this.ah = (Border)P_1;
			break;
		case 448:
			this.aB = (System.Windows.Controls.Button)P_1;
			this.aB.Click += OnBmSearchClick;
			break;
		case 449:
			this.B = (System.Windows.Controls.TextBox)P_1;
			this.B.TextChanged += OnBmSearchText;
			this.B.KeyDown += OnBmSearchKey;
			this.B.LostKeyboardFocus += OnBmSearchBlur;
			break;
		case 450:
			this.A = (Run)P_1;
			break;
		case 451:
			this.a = (Run)P_1;
			break;
		case 452:
			this.F = (ScrollViewer)P_1;
			this.F.DragEnter += OnBmGridDragOver;
			this.F.DragOver += OnBmGridDragOver;
			this.F.Drop += OnBmGridDrop;
			break;
		case 453:
			this.D = (ItemsControl)P_1;
			break;
		case 459:
			this.Bk = (TextBlock)P_1;
			break;
		case 460:
			this.n = (DockPanel)P_1;
			break;
		case 461:
			this.ab = (System.Windows.Controls.Button)P_1;
			this.ab.Click += OnPhotoViewerClose;
			break;
		case 462:
			this.aC = (System.Windows.Controls.Button)P_1;
			this.aC.Click += OnPhotoViewerRemove;
			break;
		case 463:
			this.ac = (System.Windows.Controls.Button)P_1;
			this.ac.Click += OnCommentsToggle;
			break;
		case 464:
			this.i = (StackPanel)P_1;
			break;
		case 465:
			this.BL = (TextBlock)P_1;
			break;
		case 466:
			this.b = (AvatarView)P_1;
			break;
		case 467:
			this.Bl = (TextBlock)P_1;
			break;
		case 468:
			this.BM = (TextBlock)P_1;
			break;
		case 469:
			this.v = (Grid)P_1;
			break;
		case 470:
			this.J = (StackPanel)P_1;
			break;
		case 471:
			this.W = (Grid)P_1;
			break;
		case 472:
			this.aD = (System.Windows.Controls.Button)P_1;
			this.aD.Click += OnOpenersToggle;
			break;
		case 473:
			this.j = (StackPanel)P_1;
			break;
		case 474:
			this.Bm = (TextBlock)P_1;
			break;
		case 475:
			this.l = (System.Windows.Shapes.Path)P_1;
			break;
		case 476:
			this.A = (RotateTransform)P_1;
			break;
		case 477:
			this.BN = (TextBlock)P_1;
			break;
		case 478:
			this.K = (StackPanel)P_1;
			break;
		case 479:
			this.Bn = (TextBlock)P_1;
			break;
		case 480:
			this.k = (StackPanel)P_1;
			break;
		case 481:
			this.BO = (TextBlock)P_1;
			break;
		case 482:
			this.ad = (System.Windows.Controls.Button)P_1;
			this.ad.Click += OnOpenersRetry;
			break;
		case 483:
			this.Bo = (TextBlock)P_1;
			break;
		case 484:
			this.L = (StackPanel)P_1;
			break;
		case 485:
			this.BP = (TextBlock)P_1;
			break;
		case 486:
			this.aI = (Border)P_1;
			break;
		case 487:
			this.C = (TranslateTransform)P_1;
			break;
		case 488:
			this.aE = (System.Windows.Controls.Button)P_1;
			this.aE.Click += OnOpenersClose;
			break;
		case 489:
			this.Bp = (TextBlock)P_1;
			break;
		case 490:
			this.BQ = (TextBlock)P_1;
			break;
		case 491:
			this.l = (StackPanel)P_1;
			break;
		case 492:
			this.M = (StackPanel)P_1;
			break;
		case 493:
			this.Bq = (TextBlock)P_1;
			break;
		case 494:
			this.BR = (TextBlock)P_1;
			break;
		case 495:
			this.ae = (System.Windows.Controls.Button)P_1;
			this.ae.Click += OnOpenersRetry;
			break;
		case 496:
			this.A = (System.Windows.Controls.ListBox)P_1;
			this.A.Loaded += OnOpenersListLoaded;
			break;
		case 497:
			this.aF = (System.Windows.Controls.Button)P_1;
			this.aF.Click += OnOpenersToTop;
			break;
		case 498:
			this.Br = (TextBlock)P_1;
			break;
		case 499:
			this.ai = (Border)P_1;
			break;
		case 500:
			this.c = (TranslateTransform)P_1;
			break;
		case 501:
			this.aJ = (Border)P_1;
			break;
		case 502:
			this.BS = (TextBlock)P_1;
			break;
		case 503:
			this.Bs = (TextBlock)P_1;
			break;
		case 504:
			this.m = (StackPanel)P_1;
			break;
		case 505:
			this.aj = (Border)P_1;
			break;
		case 506:
			this.af = (System.Windows.Controls.Button)P_1;
			this.af.Click += OnCommentSend;
			break;
		case 507:
			this.BT = (TextBlock)P_1;
			break;
		case 508:
			this.b = (System.Windows.Controls.TextBox)P_1;
			this.b.TextChanged += OnCommentTextChanged;
			this.b.PreviewKeyDown += OnCommentKeyDown;
			this.b.GotKeyboardFocus += OnCommentFocus;
			this.b.LostKeyboardFocus += OnCommentFocus;
			break;
		case 509:
			this.O = (DockPanel)P_1;
			break;
		case 510:
			this.Bt = (TextBlock)P_1;
			break;
		case 511:
			this.BU = (TextBlock)P_1;
			break;
		case 512:
			this.N = (StackPanel)P_1;
			break;
		case 513:
			this.Bu = (TextBlock)P_1;
			break;
		case 514:
			this.n = (StackPanel)P_1;
			break;
		case 515:
			this.BV = (TextBlock)P_1;
			break;
		case 516:
			this.Bv = (TextBlock)P_1;
			break;
		case 517:
			this.aG = (System.Windows.Controls.Button)P_1;
			this.aG.Click += OnCommentsRetry;
			break;
		case 518:
			this.a = (System.Windows.Controls.ListBox)P_1;
			this.a.Loaded += OnCommentsListLoaded;
			this.a.PreviewKeyDown += OnCommentsListKey;
			break;
		case 522:
			this.aK = (Border)P_1;
			break;
		case 523:
			this.ag = (System.Windows.Controls.Button)P_1;
			this.ag.Click += OnCommentUndo;
			break;
		case 524:
			this.BW = (TextBlock)P_1;
			break;
		case 525:
			this.aH = (System.Windows.Controls.Button)P_1;
			this.aH.Click += OnCommentsToEnd;
			break;
		case 526:
			this.Bw = (TextBlock)P_1;
			break;
		case 527:
			this.BX = (TextBlock)P_1;
			break;
		case 528:
			this.ah = (System.Windows.Controls.Button)P_1;
			this.ah.Click += OnPhotoZoom;
			break;
		case 529:
			this.c = (System.Windows.Controls.Image)P_1;
			break;
		case 530:
			this.w = (Grid)P_1;
			this.w.MouseLeftButtonUp += OnVideoClick;
			break;
		case 531:
			this.A = (MediaElement)P_1;
			this.A.MediaOpened += OnVideoOpened;
			this.A.MediaEnded += OnVideoEnded;
			this.A.MediaFailed += OnVideoFailed;
			break;
		case 532:
			this.ak = (Border)P_1;
			break;
		case 533:
			this.M = (System.Windows.Shapes.Path)P_1;
			break;
		case 534:
			this.aL = (Border)P_1;
			this.aL.MouseLeftButtonUp += OnVideoBarClick;
			break;
		case 535:
			this.aI = (System.Windows.Controls.Button)P_1;
			this.aI.Click += OnVideoPlayButton;
			break;
		case 536:
			this.m = (System.Windows.Shapes.Path)P_1;
			break;
		case 537:
			this.Bx = (TextBlock)P_1;
			break;
		case 538:
			this.ai = (System.Windows.Controls.Button)P_1;
			this.ai.Click += OnVideoMute;
			break;
		case 539:
			this.N = (System.Windows.Shapes.Path)P_1;
			break;
		case 540:
			this.al = (Border)P_1;
			break;
		case 541:
			this.aM = (Border)P_1;
			break;
		case 542:
			this.O = (StackPanel)P_1;
			break;
		case 543:
			this.n = (System.Windows.Shapes.Path)P_1;
			break;
		case 544:
			this.BY = (TextBlock)P_1;
			break;
		case 545:
			this.By = (TextBlock)P_1;
			break;
		case 546:
			this.BZ = (TextBlock)P_1;
			break;
		case 547:
			this.aJ = (System.Windows.Controls.Button)P_1;
			this.aJ.Click += OnCommentLostCopy;
			break;
		case 548:
			this.aj = (System.Windows.Controls.Button)P_1;
			this.aj.Click += OnPhotoViewerClose;
			break;
		case 549:
			this.X = (Grid)P_1;
			this.X.PreviewMouseLeftButtonDown += OnIncensePress;
			break;
		case 550:
			this.x = (Grid)P_1;
			break;
		case 551:
			this.am = (Border)P_1;
			break;
		case 552:
			this.Y = (Grid)P_1;
			break;
		case 553:
			this.aN = (Border)P_1;
			break;
		case 554:
			this.aK = (System.Windows.Controls.Button)P_1;
			this.aK.Click += OnGardenPrev;
			break;
		case 555:
			this.Bz = (TextBlock)P_1;
			break;
		case 556:
			this.ak = (System.Windows.Controls.Button)P_1;
			this.ak.Click += OnGardenNext;
			break;
		case 557:
			this.y = (Grid)P_1;
			break;
		case 558:
			this.C = (AvatarView)P_1;
			break;
		case 559:
			this.bA = (TextBlock)P_1;
			break;
		case 560:
			this.an = (Border)P_1;
			break;
		case 561:
			this.O = (System.Windows.Shapes.Path)P_1;
			break;
		case 562:
			this.ba = (TextBlock)P_1;
			break;
		case 563:
			this.aO = (Border)P_1;
			break;
		case 564:
			this.ao = (Border)P_1;
			break;
		case 565:
			this.bB = (TextBlock)P_1;
			break;
		case 566:
			this.aL = (System.Windows.Controls.Button)P_1;
			this.aL.Click += OnGardenSnapshot;
			this.aL.MouseEnter += OnSnapshotHover;
			this.aL.MouseLeave += OnSnapshotHover;
			break;
		case 567:
			this.c = (ScaleTransform)P_1;
			break;
		case 568:
			this.o = (System.Windows.Shapes.Path)P_1;
			break;
		case 569:
			this.al = (System.Windows.Controls.Button)P_1;
			this.al.Click += OnGroundButton;
			this.al.MouseEnter += OnGroundHover;
			this.al.MouseLeave += OnGroundHover;
			break;
		case 570:
			this.P = (System.Windows.Shapes.Path)P_1;
			break;
		case 571:
			this.aP = (Border)P_1;
			break;
		case 572:
			this.bb = (TextBlock)P_1;
			break;
		case 573:
			this.bC = (TextBlock)P_1;
			break;
		case 574:
			this.a = (UniformGrid)P_1;
			break;
		case 575:
			this.Z = (Grid)P_1;
			break;
		case 576:
			this.aM = (System.Windows.Controls.Button)P_1;
			this.aM.Click += OnPickCancel;
			break;
		case 577:
			this.bc = (TextBlock)P_1;
			break;
		case 578:
			this.bD = (TextBlock)P_1;
			break;
		case 579:
			this.B = (UniformGrid)P_1;
			break;
		case 580:
			this.ap = (Border)P_1;
			break;
		case 581:
			this.p = (System.Windows.Shapes.Path)P_1;
			break;
		case 582:
			this.bd = (TextBlock)P_1;
			break;
		case 583:
			this.am = (System.Windows.Controls.Button)P_1;
			this.am.Click += OnSnapshotSave;
			break;
		case 584:
			this.o = (DockPanel)P_1;
			break;
		case 585:
			this.c = (AvatarView)P_1;
			break;
		case 586:
			this.bE = (TextBlock)P_1;
			break;
		case 587:
			this.be = (TextBlock)P_1;
			break;
		case 588:
			this.aN = (System.Windows.Controls.Button)P_1;
			this.aN.Click += OnVisitBack;
			break;
		case 589:
			this.bF = (TextBlock)P_1;
			break;
		case 590:
			this.aQ = (Border)P_1;
			break;
		case 591:
			this.aq = (Border)P_1;
			break;
		case 592:
			this.aR = (Border)P_1;
			break;
		case 593:
			this.Q = (System.Windows.Shapes.Path)P_1;
			break;
		case 594:
			this.bf = (TextBlock)P_1;
			break;
		case 595:
			this.bG = (TextBlock)P_1;
			break;
		case 596:
			this.bg = (TextBlock)P_1;
			break;
		case 597:
			this.bH = (TextBlock)P_1;
			break;
		case 598:
			this.an = (System.Windows.Controls.Button)P_1;
			this.an.Click += OnVisitRemind;
			break;
		case 599:
			this.bh = (TextBlock)P_1;
			break;
		case 600:
			this.ar = (Border)P_1;
			break;
		case 601:
			this.q = (System.Windows.Shapes.Path)P_1;
			break;
		case 602:
			this.bI = (TextBlock)P_1;
			break;
		case 603:
			this.o = (StackPanel)P_1;
			break;
		case 604:
			this.aO = (System.Windows.Controls.Button)P_1;
			break;
		case 605:
			this.bi = (TextBlock)P_1;
			break;
		case 606:
			this.bJ = (TextBlock)P_1;
			break;
		case 607:
			this.ao = (System.Windows.Controls.Button)P_1;
			this.ao.Click += OnVisitRetry;
			break;
		case 608:
			this.aS = (Border)P_1;
			break;
		case 609:
			this.bj = (TextBlock)P_1;
			break;
		case 610:
			this.bK = (TextBlock)P_1;
			break;
		case 611:
			this.bk = (TextBlock)P_1;
			break;
		case 612:
			this.bL = (TextBlock)P_1;
			break;
		case 613:
			this.C = (System.Windows.Controls.TextBox)P_1;
			this.C.PreviewMouseLeftButtonDown += OnGardenFieldPress;
			this.C.TextChanged += OnGardenWeightChanged;
			break;
		case 614:
			this.c = (System.Windows.Controls.TextBox)P_1;
			this.c.PreviewMouseLeftButtonDown += OnGardenFieldPress;
			this.c.TextChanged += OnGardenGoalChanged;
			break;
		case 615:
			this.bl = (TextBlock)P_1;
			break;
		case 616:
			this.D = (System.Windows.Controls.TextBox)P_1;
			this.D.PreviewMouseLeftButtonDown += OnGardenFieldPress;
			break;
		case 617:
			this.bM = (TextBlock)P_1;
			break;
		case 618:
			this.b = (UniformGrid)P_1;
			break;
		case 619:
			this.aP = (System.Windows.Controls.Button)P_1;
			this.aP.Click += OnGardenStart;
			break;
		case 620:
			this.P = (StackPanel)P_1;
			break;
		case 621:
			this.bm = (TextBlock)P_1;
			break;
		case 622:
			this.bN = (TextBlock)P_1;
			break;
		case 623:
			this.@as = (Border)P_1;
			break;
		case 624:
			this.aT = (Border)P_1;
			break;
		case 625:
			this.at = (Border)P_1;
			break;
		case 626:
			this.R = (System.Windows.Shapes.Path)P_1;
			break;
		case 627:
			this.bn = (TextBlock)P_1;
			break;
		case 628:
			this.bO = (TextBlock)P_1;
			break;
		case 629:
			this.ap = (System.Windows.Controls.Button)P_1;
			this.ap.Click += OnGardenDrink;
			break;
		case 630:
			this.r = (System.Windows.Shapes.Path)P_1;
			break;
		case 631:
			this.bo = (TextBlock)P_1;
			break;
		case 632:
			this.bP = (TextBlock)P_1;
			break;
		case 633:
			this.aQ = (System.Windows.Controls.Button)P_1;
			this.aQ.Click += OnGardenCupsOpen;
			break;
		case 634:
			this.bp = (TextBlock)P_1;
			break;
		case 635:
			this.aU = (Border)P_1;
			break;
		case 636:
			this.aq = (System.Windows.Controls.Button)P_1;
			this.aq.Click += OnGardenUndo;
			break;
		case 637:
			this.bQ = (TextBlock)P_1;
			break;
		case 638:
			this.bq = (TextBlock)P_1;
			break;
		case 639:
			this.bR = (TextBlock)P_1;
			break;
		case 640:
			this.p = (StackPanel)P_1;
			break;
		case 641:
			this.br = (TextBlock)P_1;
			break;
		case 642:
			this.bS = (TextBlock)P_1;
			break;
		case 643:
			this.bs = (TextBlock)P_1;
			break;
		case 644:
			this.bT = (TextBlock)P_1;
			break;
		case 645:
			this.aR = (System.Windows.Controls.Button)P_1;
			this.aR.Click += OnPlant;
			break;
		case 646:
			this.bt = (TextBlock)P_1;
			break;
		case 647:
			this.ar = (System.Windows.Controls.Button)P_1;
			this.ar.Click += OnPickCancel;
			break;
		case 648:
			this.bU = (TextBlock)P_1;
			break;
		case 649:
			this.au = (Border)P_1;
			break;
		case 650:
			this.aS = (System.Windows.Controls.Button)P_1;
			this.aS.Click += OnGardenCupsBack;
			break;
		case 651:
			this.bu = (TextBlock)P_1;
			break;
		case 652:
			this.bV = (TextBlock)P_1;
			break;
		case 653:
			this.Q = (StackPanel)P_1;
			break;
		case 654:
			this.d = (Canvas)P_1;
			break;
		case 655:
			this.E = (Canvas)P_1;
			break;
		case 656:
			this.e = (Canvas)P_1;
			break;
		case 657:
			this.q = (StackPanel)P_1;
			break;
		case 658:
			this.A = (StickerStage)P_1;
			break;
		case 659:
			this.g = (Ellipse)P_1;
			break;
		default:
			this.m_Bf = true;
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
		case 241:
			((Border)P_1).MouseLeftButtonUp += OnLanPeerRowClick;
			break;
		case 242:
			((System.Windows.Controls.CheckBox)P_1).Click += OnLanPeerClick;
			break;
		case 321:
			((System.Windows.Controls.Button)P_1).Click += OnSessionClick;
			break;
		case 322:
			((System.Windows.Controls.Button)P_1).Click += OnSessionDismiss;
			break;
		case 323:
			((System.Windows.Controls.Button)P_1).Click += OnPhoneStopAsk;
			break;
		case 324:
			((System.Windows.Controls.Button)P_1).Click += OnPhoneStopCancel;
			break;
		case 325:
			((System.Windows.Controls.Button)P_1).Click += OnPhoneStopConfirm;
			break;
		case 343:
			((Border)P_1).PreviewMouseLeftButtonDown += OnClipRowDown;
			((Border)P_1).PreviewMouseMove += OnClipRowMove;
			((Border)P_1).PreviewMouseLeftButtonUp += OnClipRowUp;
			((Border)P_1).MouseLeave += OnClipRowLeave;
			break;
		case 344:
			((System.Windows.Controls.Button)P_1).Click += OnClipCopy;
			break;
		case 345:
			((System.Windows.Controls.Button)P_1).Click += OnClipLink;
			break;
		case 346:
			((System.Windows.Controls.Button)P_1).Click += OnClipDelete;
			break;
		case 347:
			((System.Windows.Controls.Button)P_1).Click += OnClipPin;
			break;
		case 352:
			((Border)P_1).MouseLeftButtonUp += OnNoteClick;
			break;
		case 353:
			((Border)P_1).MouseLeftButtonUp += OnNoteClick;
			break;
		case 354:
			((System.Windows.Controls.Button)P_1).Click += OnBmGetPremium;
			break;
		case 454:
			((Border)P_1).MouseLeftButtonUp += OnBmAddClick;
			((Border)P_1).MouseRightButtonUp += OnBmAddMenu;
			((Border)P_1).KeyDown += OnBmAddKey;
			break;
		case 455:
			((System.Windows.Controls.Button)P_1).Click += OnBmGetPremium;
			break;
		case 456:
			((Border)P_1).PreviewMouseLeftButtonDown += OnBmCardDown;
			((Border)P_1).PreviewMouseMove += OnBmCardMove;
			((Border)P_1).PreviewMouseLeftButtonUp += OnBmCardUp;
			((Border)P_1).MouseLeave += OnBmCardLeave;
			((Border)P_1).MouseRightButtonUp += OnBmCardMenu;
			((Border)P_1).KeyDown += OnBmCardKey;
			break;
		case 457:
			((System.Windows.Controls.Button)P_1).Click += OnBmCopy;
			break;
		case 458:
			((System.Windows.Controls.Button)P_1).Click += OnBmRemove;
			break;
		case 519:
			((System.Windows.Controls.Button)P_1).Click += OnCommentRetry;
			break;
		case 520:
			((System.Windows.Controls.Button)P_1).Click += OnCommentDiscard;
			break;
		case 521:
			((System.Windows.Controls.Button)P_1).Click += OnCommentDelete;
			break;
		}
	}

	void IStyleConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in a
		this.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void cl()
	{
		B(true);
	}

	[CompilerGenerated]
	private void X(string P_0)
	{
		global::c.e e = this.m_A?.b(P_0);
		if ((object)e != null)
		{
			this.m_a = e.Id;
			G();
			a(true);
			return;
		}
		global::c.G? obj = this.m_A;
		if (obj != null && obj.FoldersFull)
		{
			this.B.B();
		}
	}

	[CompilerGenerated]
	private void D(string P_0, string P_1)
	{
		this.m_A?.a(P_0, P_1);
	}

	[CompilerGenerated]
	private void x(string P_0)
	{
		if (this.m_a == P_0)
		{
			this.m_a = null;
		}
		this.m_A?.C(P_0);
	}

	[CompilerGenerated]
	private void a(string? id, System.Windows.DragEventArgs P_1)
	{
		if (id != null && P_1.Data.GetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRa()) is string text)
		{
			this.m_A?.A(text, id);
		}
	}

	[CompilerGenerated]
	private bool cM()
	{
		return this.B.Focus();
	}

	[CompilerGenerated]
	private void cm()
	{
		this.m_a.Stop();
		if (this.m_B && this.B.Text.Trim().Length == 0 && !this.B.IsKeyboardFocused)
		{
			G();
			a();
		}
	}

	[CompilerGenerated]
	private void cN()
	{
		b(false);
	}

	[CompilerGenerated]
	private void cn()
	{
		b(true);
	}

	[CompilerGenerated]
	private void A(object P_0, System.Windows.GiveFeedbackEventArgs P_1)
	{
		this.m_A.A(P_1);
	}

	[CompilerGenerated]
	private void A(object P_0, RoutedEventArgs P_1)
	{
		this.m_c = false;
		q();
	}

	[CompilerGenerated]
	private global::B.X A(LanPeer P_0)
	{
		return new global::B.X(null, P_0.Name, P_0.EndPoint.Address.ToString(), (System.Windows.Media.Brush)FindResource(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs()), global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aSz()), P_0);
	}

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		if (this.m_A == DropStrip.None)
		{
			this.g.Visibility = Visibility.Collapsed;
		}
	}

	[CompilerGenerated]
	private void cO()
	{
		for (int i = 0; i < this.A.Items.Count; i++)
		{
			if (this.A.ItemContainerGenerator.ContainerFromIndex(i) is UIElement uIElement)
			{
				A(uIElement, (double)(i * 35));
			}
		}
	}

	[CompilerGenerated]
	internal static bool A(FrameworkElement P_0, ref u P_1)
	{
		if (P_0.IsVisible)
		{
			return P_1.A.GetPosition(P_0).X >= 0.0;
		}
		return false;
	}

	[CompilerGenerated]
	internal static void A(FrameworkElement? P_0, bool P_1)
	{
		if (P_0 != null && VisualTreeHelper.GetChildrenCount(P_0) != 0 && VisualTreeHelper.GetChild(P_0, 0) is Border border)
		{
			border.SetResourceReference(Border.BorderBrushProperty, P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aRQ());
			if (!P_1)
			{
				border.BorderBrush = System.Windows.Media.Brushes.Transparent;
			}
			border.SetResourceReference(Border.BackgroundProperty, P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			Transform renderTransform = border.RenderTransform;
			ScaleTransform scaleTransform = renderTransform as ScaleTransform;
			if (scaleTransform == null || renderTransform.IsFrozen)
			{
				scaleTransform = (ScaleTransform)(border.RenderTransform = new ScaleTransform());
			}
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, Motion.To(P_1 ? 1.04 : 1.0, 350.0, Motion.Bounce));
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, Motion.To(P_1 ? 1.04 : 1.0, 350.0, Motion.Bounce));
		}
	}

	[CompilerGenerated]
	private void co()
	{
		if (this.m_A == 0 || !this.m_at || (this.m_A == this.d && this.m_A == DropStrip.None))
		{
			this.m_A.Stop();
		}
		else
		{
			this.m_A.ScrollToHorizontalOffset(this.m_A.HorizontalOffset + (double)this.m_A * 8.0);
		}
	}

	[CompilerGenerated]
	private global::A.v D(FriendInfo P_0)
	{
		return new global::A.v(P_0.Uid, P_0.Name ?? global::a.A.Friends_Unnamed, Pc: false, P_0.Avatar, this.m_A.A(P_0.Uid));
	}

	[CompilerGenerated]
	internal static string A(global::A.v P_0)
	{
		if (!P_0.Phone)
		{
			if (!P_0.Pc)
			{
				return P_0.Name.Split(' ')[0];
			}
			return P_0.Name;
		}
		return global::a.A.Capture_YourPhone;
	}

	[CompilerGenerated]
	private void cP()
	{
		l();
		this.B.a();
		this.C.a();
		A(System.Windows.Media.Color.FromRgb(48, 209, 88));
	}

	[CompilerGenerated]
	private void a(object? _, EventArgs P_1)
	{
		IslandView? islandView = this.m_A;
		if (islandView.HasValue)
		{
			IslandView valueOrDefault = islandView.GetValueOrDefault();
			if (A(valueOrDefault))
			{
				this.C.Visibility = Visibility.Collapsed;
			}
		}
	}

	[CompilerGenerated]
	private void a(object P_0, System.Windows.GiveFeedbackEventArgs P_1)
	{
		this.m_A.A(P_1);
	}

	[CompilerGenerated]
	private void Y(string? P_0)
	{
		if (P_0 != this.m_C)
		{
			this.m_C = P_0;
			this.m_F = true;
			cc();
		}
	}

	[CompilerGenerated]
	private void B(string? _, System.Windows.DragEventArgs P_1)
	{
		long? num = this.m_A;
		if (num.HasValue)
		{
			P_1.Effects = System.Windows.DragDropEffects.Copy;
		}
	}

	[CompilerGenerated]
	private void b(string? folderId, System.Windows.DragEventArgs P_1)
	{
		global::C.y y = this.m_A;
		if (y == null)
		{
			return;
		}
		long? num = this.m_A;
		if (!num.HasValue)
		{
			return;
		}
		long A = num.GetValueOrDefault();
		global::C.x x = y.Items.FirstOrDefault((global::C.x x2) => x2.Id == A);
		if ((object)x != null && !(x.FolderId == folderId))
		{
			string text = ((folderId == null) ? null : y.Folders.FirstOrDefault((global::C.X x2) => x2.Id == folderId)?.Name);
			if (y.A(A, folderId))
			{
				this.A((text == null) ? global::a.A.Clip_RemovedFromFolder : global::a.A.A(global::a.A.Clip_SavedToFolder, text), false);
			}
			else
			{
				this.A(global::a.A.A(global::a.A.Clip_FoldersFull, 100), true);
			}
		}
	}

	[CompilerGenerated]
	private void A(object P_0, ScrollChangedEventArgs P_1)
	{
		if (Y() && this.m_C > 0)
		{
			this.m_C = 0;
			this.aH.Visibility = Visibility.Collapsed;
		}
	}

	[CompilerGenerated]
	private bool a(StoryComment P_0)
	{
		if (!this.m_A.Contains(P_0.Id))
		{
			return P_0.Id != this.m_A?.Comment.Id;
		}
		return false;
	}

	[CompilerGenerated]
	private void cp()
	{
		this.m_a?.ScrollToEnd();
	}

	[CompilerGenerated]
	private bool d(FriendInfo P_0)
	{
		return P_0.Uid == this.m_aF;
	}

	[CompilerGenerated]
	internal static DoubleAnimationUsingKeyFrames B(double P_0, double P_1)
	{
		return new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromMilliseconds(240L),
			KeyFrames = 
			{
				(DoubleKeyFrame)new EasingDoubleKeyFrame(P_0, KeyTime.FromPercent(0.5), Motion.Bounce),
				(DoubleKeyFrame)new EasingDoubleKeyFrame(P_1, KeyTime.FromPercent(1.0), Motion.Bounce)
			}
		};
	}

	[CompilerGenerated]
	private void B(object? _, EventArgs P_1)
	{
		aF();
	}

	[CompilerGenerated]
	private bool E(FriendInfo P_0)
	{
		return this.m_a.Contains(P_0.Uid);
	}

	[CompilerGenerated]
	private bool e(FriendInfo P_0)
	{
		return this.m_a.Contains(P_0.Uid);
	}

	[CompilerGenerated]
	private void e(double P_0)
	{
		this.m_Q = (int)(P_0 * 100.0);
		Cu();
	}

	[CompilerGenerated]
	private void cQ()
	{
		this.m_aW = false;
		this.m_Q = 0;
		Cu();
	}

	[CompilerGenerated]
	private void cq()
	{
		this.m_D?.Invoke();
	}

	[CompilerGenerated]
	private string y(string to)
	{
		global::C.S? obj = this.m_A;
		object obj2;
		if ((object)obj == null)
		{
			obj2 = null;
		}
		else
		{
			FriendInfo? friendInfo = obj.List.FirstOrDefault((FriendInfo P_0) => P_0.Uid == to);
			if ((object)friendInfo == null)
			{
				obj2 = null;
			}
			else
			{
				string? name = friendInfo.Name;
				obj2 = ((name != null) ? name.Split(' ')[0] : null);
			}
		}
		if (obj2 == null)
		{
			obj2 = global::a.A.Friends_Unnamed;
		}
		return (string)obj2;
	}

	[CompilerGenerated]
	private bool F(FriendInfo P_0)
	{
		return P_0.Uid == this.m_F;
	}

	[CompilerGenerated]
	private bool f(FriendInfo P_0)
	{
		return P_0.Uid == this.m_F;
	}

	[CompilerGenerated]
	private void b(object? _, EventArgs P_1)
	{
		this.m_C.Stop();
		this.m_A = null;
		aJ();
	}

	[CompilerGenerated]
	private void C(object? _, EventArgs P_1)
	{
		this.m_c.Stop();
		this.m_A = null;
		aj();
	}

	[CompilerGenerated]
	private void c(object? _, EventArgs P_1)
	{
		this.m_D.Stop();
		A((Post == StatusPost.Posting) ? StatusPost.Failed : StatusPost.None);
	}

	[CompilerGenerated]
	private void cR()
	{
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			this.m_q = true;
			cc();
		});
	}

	[CompilerGenerated]
	private void cr()
	{
		this.m_q = true;
		cc();
	}

	[CompilerGenerated]
	private void D(object? _, EventArgs P_1)
	{
		OnGardenFrame();
	}

	[CompilerGenerated]
	private void d(object? _, EventArgs P_1)
	{
		OnIncenseClock();
	}

	[CompilerGenerated]
	private void cS()
	{
		A(IncenseScreen.Create);
	}

	[CompilerGenerated]
	private void cs()
	{
		A(IncenseScreen.Join);
	}

	[CompilerGenerated]
	private void cT()
	{
		A(IncenseScreen.Create);
	}

	[CompilerGenerated]
	private void ct()
	{
		A(IncenseScreen.Join);
	}

	[CompilerGenerated]
	private void cU()
	{
		this.m_A = null;
		this.m_a = null;
		BA();
	}

	[CompilerGenerated]
	private void cu()
	{
		A(IncenseScreen.List);
	}

	[CompilerGenerated]
	private bool a(IncensePerson P_0)
	{
		if (this.m_A.TryGetValue(P_0.Uid, out IncensePerson value))
		{
			string? name = P_0.Name;
			string avatar = P_0.Avatar;
			string name2 = value.Name;
			string avatar2 = value.Avatar;
			if (name == name2)
			{
				return avatar == avatar2;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool a(IncenseRoomRow P_0)
	{
		return P_0.Code == IncenseCodes.Format(this.m_r);
	}

	[CompilerGenerated]
	private void cV()
	{
		A(IncenseScreen.List);
	}

	[CompilerGenerated]
	private void cv()
	{
		this.m_U = !this.m_U;
		BL();
	}

	[CompilerGenerated]
	private void cW()
	{
		A((this.m_A != IncensePane.Code) ? IncensePane.Code : IncensePane.Wishes);
	}

	[CompilerGenerated]
	private void a(object P_0, RoutedEventArgs P_1)
	{
		A((this.m_A != IncensePane.People) ? IncensePane.People : IncensePane.Wishes);
	}

	[CompilerGenerated]
	private void a(object P_0, ScrollChangedEventArgs P_1)
	{
		if (P_1.VerticalOffset <= 4.0 && this.m_E > 0)
		{
			this.m_E = 0;
			BI();
		}
		if (P_1.ViewportHeight > 0.0 && P_1.VerticalOffset + 2.0 * P_1.ViewportHeight > P_1.ExtentHeight && this.m_A.Count < this.m_A.Count)
		{
			d(this.m_A.Count + 30);
		}
	}

	[CompilerGenerated]
	private void B(object P_0, RoutedEventArgs P_1)
	{
		this.m_B?.ScrollToTop();
		this.m_E = 0;
		BI();
	}

	[CompilerGenerated]
	private void Z(string P_0)
	{
		Bi();
	}

	[CompilerGenerated]
	private void cw()
	{
		BJ();
	}

	[CompilerGenerated]
	private bool b(IncenseStick P_0)
	{
		return P_0.Uid == this.m_T;
	}

	[CompilerGenerated]
	private void cX()
	{
		BJ();
	}

	[CompilerGenerated]
	private async Task cx()
	{
		await Task.Delay(1600);
		H(true);
	}

	[CompilerGenerated]
	private void cY()
	{
		A(IncensePane.Wishes);
	}

	[CompilerGenerated]
	private void cy()
	{
		this.m_a = null;
		BL();
	}

	[CompilerGenerated]
	private void cZ()
	{
		I(true);
	}

	[CompilerGenerated]
	private void cz()
	{
		I(false);
	}

	[CompilerGenerated]
	private void b(object P_0, RoutedEventArgs P_1)
	{
		Bm();
	}

	[CompilerGenerated]
	private void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
	{
		BM();
	}

	[CompilerGenerated]
	private void a(object P_0, System.Windows.Input.MouseEventArgs P_1)
	{
		BM();
	}

	[CompilerGenerated]
	private void E(object? _, EventArgs P_1)
	{
		BN();
	}

	[CompilerGenerated]
	private bool a(LanPeer P_0)
	{
		return this.m_b.Contains(P_0.Id);
	}

	[CompilerGenerated]
	private void B(LanPeer P_0)
	{
		this.m_b.Add(P_0.Id);
	}

	[CompilerGenerated]
	private bool b(LanPeer P_0)
	{
		return this.m_b.Contains(P_0.Id);
	}

	[CompilerGenerated]
	private bool C(LanPeer P_0)
	{
		return this.m_b.Contains(P_0.Id);
	}

	[CompilerGenerated]
	private bool c(LanPeer P_0)
	{
		return this.m_b.Contains(P_0.Id);
	}

	[CompilerGenerated]
	private global::B.y D(LanPeer P_0)
	{
		return new global::B.y(P_0, P_0.Name, this.m_b.Contains(P_0.Id), Visibility.Visible, string.Empty);
	}

	[CompilerGenerated]
	private void a(LanFileOffer P_0)
	{
		this.m_A.Remove(P_0);
	}

	[CompilerGenerated]
	private void A(object P_0, SizeChangedEventArgs P_1)
	{
		this.m_H = -2;
		BT();
	}

	[CompilerGenerated]
	private (string DeviceName, Rect) a(Screen P_0)
	{
		return (DeviceName: P_0.DeviceName, A(P_0.WorkingArea));
	}

	[CompilerGenerated]
	private bool B(Screen P_0)
	{
		return P_0.DeviceName == this.m_w;
	}

	[CompilerGenerated]
	private void DA()
	{
		double? num = this.m_a;
		if (!num.HasValue && base.IsLoaded)
		{
			Bu();
			CN();
		}
	}

	[CompilerGenerated]
	private void e(object? _, EventArgs P_1)
	{
		Bv();
	}

	[CompilerGenerated]
	internal static System.Windows.Media.Color A(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1, double P_2)
	{
		return System.Windows.Media.Color.FromRgb((byte)Math.Round((double)(int)P_0.R + (double)(P_1.R - P_0.R) * P_2), (byte)Math.Round((double)(int)P_0.G + (double)(P_1.G - P_0.G) * P_2), (byte)Math.Round((double)(int)P_0.B + (double)(P_1.B - P_0.B) * P_2));
	}

	[CompilerGenerated]
	private void F(double P_0)
	{
		this.m_A?.A(P_0);
	}

	[CompilerGenerated]
	private void F(object? _, EventArgs P_1)
	{
		bb();
	}

	[CompilerGenerated]
	private void z(string P_0)
	{
		this.m_A.a();
		this.m_A?.a(P_0, DateTimeOffset.UtcNow);
		A(this.m_A?.A(P_0));
	}

	[CompilerGenerated]
	private void aA(string P_0)
	{
		this.m_A?.A(P_0, DateTimeOffset.UtcNow);
	}

	[CompilerGenerated]
	private void aa(string P_0)
	{
		this.m_A?.a(P_0, DateTimeOffset.UtcNow);
	}

	[CompilerGenerated]
	private void aB(string? P_0)
	{
		if (P_0 != this.m_Y)
		{
			this.m_Y = P_0;
			bd();
		}
	}

	[CompilerGenerated]
	private bool Da()
	{
		return this.A.Focus();
	}

	[CompilerGenerated]
	internal static bool A(System.Windows.DragEventArgs P_0, FrameworkElement P_1)
	{
		System.Windows.Point position = P_0.GetPosition(P_1);
		if (P_1.IsVisible && position.X >= 0.0 && position.Y >= 0.0 && position.X <= P_1.ActualWidth)
		{
			return position.Y <= P_1.ActualHeight;
		}
		return false;
	}

	[CompilerGenerated]
	private void f(double P_0)
	{
		this.m_Q = (int)(P_0 * 100.0);
		Cu();
	}

	[CompilerGenerated]
	private void DB()
	{
		this.m_aW = false;
		this.m_Q = 0;
		Cu();
	}

	[CompilerGenerated]
	private void f(object? _, EventArgs P_1)
	{
		OnUndoTick();
	}

	[CompilerGenerated]
	private void Db()
	{
		l(true);
	}

	[CompilerGenerated]
	private void DC()
	{
		L(true);
	}

	[CompilerGenerated]
	private void Dc()
	{
		l(false);
	}

	[CompilerGenerated]
	private void DD()
	{
		if (this.m_A != IslandMode.Hidden)
		{
			cc();
		}
	}

	[CompilerGenerated]
	private void G(object? _, EventArgs P_1)
	{
		this.m_h.Stop();
		this.m_d = default(DateTimeOffset);
		this.m_az = false;
		this.m_M.Stop();
		cc();
	}

	[CompilerGenerated]
	private void g(object? _, EventArgs P_1)
	{
		OnQrTick();
	}

	[CompilerGenerated]
	private void G(double P_0)
	{
		this.m_M = (int)(P_0 * 100.0);
		bp();
	}

	[CompilerGenerated]
	private void H(object? _, EventArgs P_1)
	{
		this.m_A = null;
		q();
	}

	[CompilerGenerated]
	private void h(object? _, EventArgs P_1)
	{
		bS();
	}

	[CompilerGenerated]
	internal static DoubleAnimationUsingKeyFrames A(params (double At, double Value)[] frames)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromMilliseconds(1000L)
		};
		for (int i = 0; i < frames.Length; i++)
		{
			var (percent, value) = frames[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromPercent(percent), Motion.Bounce));
		}
		return doubleAnimationUsingKeyFrames;
	}

	[CompilerGenerated]
	private void Dd()
	{
		this.C.BeginAnimation(UIElement.OpacityProperty, Motion.Ambient(new DoubleAnimation(1.0, 0.35, TimeSpan.FromMilliseconds(600L))
		{
			AutoReverse = true,
			RepeatBehavior = RepeatBehavior.Forever
		}));
	}

	[CompilerGenerated]
	private void DE()
	{
		this.C.BeginAnimation(UIElement.OpacityProperty, null);
		this.C.Opacity = 1.0;
	}

	[CompilerGenerated]
	internal static void A(System.Windows.Controls.Button P_0, System.Windows.Shapes.Path P_1, bool P_2, string P_3, string P_4)
	{
		P_1.Data = Geometry.Parse(P_3);
		P_1.SetResourceReference(Shape.StrokeProperty, P_2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
		if (P_2)
		{
			P_0.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
		}
		else
		{
			P_0.Background = System.Windows.Media.Brushes.Transparent;
		}
		P_0.ToolTip = P_4;
		AutomationProperties.SetName(P_0, P_4);
	}

	[CompilerGenerated]
	private void A(RemoteApproval P_0, bool? P_1)
	{
		this.m_A?.Invoke(P_0.Sref, P_1);
		base.Dispatcher.BeginInvoke(new Action(bY));
	}

	[CompilerGenerated]
	private void De()
	{
		this.m_G?.Invoke();
	}

	[CompilerGenerated]
	private void I(object? _, EventArgs P_1)
	{
		this.m_A = null;
	}

	[CompilerGenerated]
	private void A(object P_0, DependencyPropertyChangedEventArgs P_1)
	{
		object newValue = P_1.NewValue;
		if (newValue is bool && !(bool)newValue)
		{
			RemoteAskWindow? remoteAskWindow = this.m_A;
			if (remoteAskWindow != null && !remoteAskWindow.ShowsTurnedOff)
			{
				this.m_aH = null;
			}
		}
	}

	[CompilerGenerated]
	private void i(object? _, EventArgs P_1)
	{
		CB();
	}

	[CompilerGenerated]
	internal static System.Windows.Media.Color A(double P_0, ref aA P_1)
	{
		return System.Windows.Media.Color.FromArgb((byte)Math.Round(255.0 * P_0), P_1.A.R, P_1.A.G, P_1.A.B);
	}

	[CompilerGenerated]
	private void J(object? _, EventArgs P_1)
	{
		CF();
	}

	[CompilerGenerated]
	private void j(object? _, EventArgs P_1)
	{
		global::b.S s = this.m_A;
		if (s != null)
		{
			a(s);
		}
	}

	[CompilerGenerated]
	private void A(object P_0, MouseButtonEventArgs P_1)
	{
		if (ToolsNotice)
		{
			this.m_g?.Invoke();
			P_1.Handled = true;
		}
	}

	[CompilerGenerated]
	private void A(Task P_0)
	{
		Log?.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asA(), P_0.Exception.GetBaseException());
	}

	[CompilerGenerated]
	private void K(object? _, EventArgs P_1)
	{
		global::b.f.A(this.A, !this.m_Bb);
	}

	[CompilerGenerated]
	private bool DF()
	{
		return ToolsMenuOpen;
	}

	[CompilerGenerated]
	private void a(object P_0, MouseButtonEventArgs P_1)
	{
		if (ToolsMenuOpen && !this.A.IsMouseOver && !PointerOnToolsMenu)
		{
			Cm();
		}
	}

	[CompilerGenerated]
	private void ab(string? P_0)
	{
		Cm();
		this.m_A?.Invoke(P_0, null, arg3: false);
	}

	[CompilerGenerated]
	private void Df()
	{
		double? num = this.m_a;
		if (!num.HasValue)
		{
			base.Top = RowTop;
		}
		Cn();
	}

	[CompilerGenerated]
	private void DG()
	{
		this.m_A = IslandTab.Clipboard;
		CP();
	}

	[CompilerGenerated]
	private void Dg()
	{
		this.m_B?.Invoke();
	}

	[CompilerGenerated]
	private void DH()
	{
		RecordingPhase recordingPhase = this.m_A;
		bool flag = (uint)(recordingPhase - 2) <= 1u;
		(flag ? this.m_E : this.m_f)?.Invoke();
	}

	[CompilerGenerated]
	private void aC(string? P_0)
	{
		this.m_A?.Invoke(P_0, null, arg3: false);
	}

	[CompilerGenerated]
	private void Dh()
	{
		A((global::B.D?)null);
	}

	[CompilerGenerated]
	private void DI()
	{
		OnReceiveClick(this, new RoutedEventArgs());
	}

	[CompilerGenerated]
	private void Di()
	{
		OnPhoneClick(this, new RoutedEventArgs());
	}

	[CompilerGenerated]
	private void DJ()
	{
		OnPotClick(this, new RoutedEventArgs());
	}

	[CompilerGenerated]
	private void Dj()
	{
		this.m_b?.Invoke();
	}

	[CompilerGenerated]
	private void A(StripGarden P_0)
	{
		switch (P_0)
		{
		case StripGarden.New:
			aM();
			break;
		case StripGarden.Off:
			aP();
			break;
		}
	}

	[CompilerGenerated]
	private void DK()
	{
		this.m_H?.Invoke();
	}

	[CompilerGenerated]
	private void Dk()
	{
		this.m_h?.Invoke();
	}

	[CompilerGenerated]
	private void DL()
	{
		this.m_A?.Invoke();
	}

	[CompilerGenerated]
	private void Dl()
	{
		this.m_A = IslandTab.Now;
		CP();
	}

	[CompilerGenerated]
	private void k(object? _, EventArgs P_1)
	{
		CR();
	}

	[CompilerGenerated]
	private void g(double P_0)
	{
		this.m_Q = (int)(P_0 * 100.0);
		Cu();
	}

	[CompilerGenerated]
	private void H(double P_0)
	{
		this.m_Q = (int)(P_0 * 100.0);
		Cu();
	}

	[CompilerGenerated]
	private void DM()
	{
		this.m_aW = false;
		this.m_Q = 0;
		Cu();
	}

	[CompilerGenerated]
	internal static global::C.Y A(Uri P_0)
	{
		return new global::C.Y(P_0, DateTimeOffset.UtcNow + IslandWindow.m_P);
	}

	[CompilerGenerated]
	private void ac(string P_0)
	{
		this.m_B?.Invoke(P_0);
	}

	[CompilerGenerated]
	private void Dm()
	{
		this.m_d?.Invoke();
	}

	[CompilerGenerated]
	private void B(LanFileOffer P_0)
	{
		CW();
		cc();
		A(P_0);
	}

	[CompilerGenerated]
	private void DN()
	{
		CW();
		this.m_az = true;
		cc();
		q();
	}

	[CompilerGenerated]
	private void aD(string P_0)
	{
		this.m_B?.Invoke(P_0);
	}

	[CompilerGenerated]
	private void Dn()
	{
		Cw();
		this.m_az = true;
		cc();
		q();
	}

	[CompilerGenerated]
	private global::b.A A(AgentUsage P_0)
	{
		return A(P_0, DateTimeOffset.Now);
	}

	[CompilerGenerated]
	private bool G(FriendInfo P_0)
	{
		return P_0.Uid == this.m_F;
	}

	[CompilerGenerated]
	private void DO()
	{
		this.m_M.Stop();
		this.m_az = true;
		cc();
	}

	[CompilerGenerated]
	private void Do()
	{
		this.m_m.Stop();
		this.m_az = false;
		this.m_BB = false;
		cc();
	}

	[CompilerGenerated]
	private void DP()
	{
		this.m_n.Stop();
		o(true);
	}

	[CompilerGenerated]
	private void Dp()
	{
		this.m_B.Stop();
		this.aU.Text = string.Empty;
	}

	[CompilerGenerated]
	private void L(object? _, EventArgs P_1)
	{
		ci();
	}

	[CompilerGenerated]
	private void C(object P_0, RoutedEventArgs P_1)
	{
		Bu();
		CN();
	}

	[CompilerGenerated]
	private void A(object P_0, System.Windows.DpiChangedEventArgs P_1)
	{
		CN();
	}

	[CompilerGenerated]
	private void a(object P_0, SizeChangedEventArgs P_1)
	{
		this.b.Width = this.c.ActualWidth;
		this.b.Height = this.c.Margin.Top + this.c.ActualHeight;
		bb();
		cD();
		CZ();
		ah();
		BX();
		aG();
		Ca();
	}

	[CompilerGenerated]
	private void l(object? _, EventArgs P_1)
	{
		CZ();
		CO();
	}

	[CompilerGenerated]
	private void A(object? _, PropertyChangedEventArgs P_1)
	{
		if (P_1.PropertyName == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asa())
		{
			Bu();
		}
	}

	[CompilerGenerated]
	private bool b(AgentSession P_0)
	{
		if (P_0.Id == this.m_A.Pending.FirstOrDefault()?.SessionId)
		{
			return (object)P_0.Phone != null;
		}
		return false;
	}

	[CompilerGenerated]
	internal static DoubleAnimationUsingKeyFrames a(params (double At, double Value)[] frames)
	{
		DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromMilliseconds(900L),
			BeginTime = TimeSpan.FromMilliseconds(300L),
			RepeatBehavior = new RepeatBehavior(2.0)
		};
		for (int i = 0; i < frames.Length; i++)
		{
			var (percent, value) = frames[i];
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromPercent(percent), Motion.Bounce));
		}
		return doubleAnimationUsingKeyFrames;
	}

	[CompilerGenerated]
	private void DQ()
	{
		if (!PointerOnIsland)
		{
			cI();
		}
	}

	[CompilerGenerated]
	private void M(object? _, EventArgs P_1)
	{
		cL();
	}
}

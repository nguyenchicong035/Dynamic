using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Office;
using CBoard.Windows.App.Recording;
using CBoard.Windows.Core.Companion;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace A
{
	internal sealed class M(string? Email = null, bool Premium = false, DateTimeOffset? PeriodEnd = null, bool Busy = false, bool SigningIn = false, string? Error = null, string? Avatar = null, string? Name = null, string? Uid = null) : IEquatable<global::A.M>
	{
		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(global::A.M);
			}
		}

		public string? Email
		{
			[CompilerGenerated]
			get
			{
				return this.Email;
			}
			[CompilerGenerated]
			init
			{
				this.Email = text;
			}
		}

		public bool Premium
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

		public DateTimeOffset? PeriodEnd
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

		public bool Busy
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

		public bool SigningIn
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

		public string? Error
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
				B = text;
			}
		}

		public string? Name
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

		public string? Uid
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

		public M(string? Email = null, bool Premium = false, DateTimeOffset? PeriodEnd = null, bool Busy = false, bool SigningIn = false, string? Error = null, string? Avatar = null, string? Name = null, string? Uid = null)
		{
			this.m_A = Email;
			this.m_A = Premium;
			this.m_A = PeriodEnd;
			this.a = Busy;
			this.B = SigningIn;
			a = Error;
			B = Avatar;
			b = Name;
			C = Uid;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cG());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cg());
			P_0.Append((object?)Email);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cH());
			P_0.Append(Premium.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ch());
			P_0.Append(PeriodEnd.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cI());
			P_0.Append(Busy.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ci());
			P_0.Append(SigningIn.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cJ());
			P_0.Append((object?)Error);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
			P_0.Append((object?)Avatar);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ck());
			P_0.Append((object?)Uid);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(global::A.M? P_0, global::A.M? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(global::A.M? P_0, global::A.M? P_1)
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
			return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Email)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as global::A.M);
		}

		[CompilerGenerated]
		public bool Equals(global::A.M? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Email, other.Email) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.B, other.B) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b))
				{
					return EqualityComparer<string>.Default.Equals(C, other.C);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public global::A.M A()
		{
			return new global::A.M(this);
		}

		[CompilerGenerated]
		private M(global::A.M original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			a = original.a;
			B = original.B;
			b = original.b;
			C = original.C;
		}

		[CompilerGenerated]
		public void A(out string? P_0, out bool P_1, out DateTimeOffset? P_2, out bool P_3, out bool P_4, out string? P_5, out string? P_6, out string? P_7, out string? P_8)
		{
			P_0 = Email;
			P_1 = Premium;
			P_2 = PeriodEnd;
			P_3 = Busy;
			P_4 = SigningIn;
			P_5 = Error;
			P_6 = Avatar;
			P_7 = Name;
			P_8 = Uid;
		}
	}
	internal sealed class m(CompanionSnapshot Snapshot, string? Message, bool Autostart, bool Notifications, bool MusicIsland, bool ClaudeIsland, bool CodexIsland, bool AntigravityIsland, bool Pet, bool ClipboardIsland, ThemePreference Theme, LanguagePreference Language, IReadOnlyList<global::C.X> Folders, bool Screenshot, z ScreenshotShortcut, bool Recording, z RecordingShortcut, RecordingArea RecordingArea, int RecordingFps, bool RecordingCursor, string RecordingFolder, bool Busy, bool PetRoam = true, bool PetMusic = true, string PetId = "puff", bool CrashReporting = true, bool UsageTracking = true, bool QuickPaste = true, bool LanReceive = true, IReadOnlyDictionary<string, int>? FolderCounts = null, bool IslandLight = false, bool IslandNotch = false, int IslandScale = 85, bool RecordingMicrophone = false, string? RecordingMicrophoneDevice = null, bool RecordingSystemAudio = true, string? RecordingSpeakerDevice = null, bool RecordingCursorHighlight = false, bool IslandYield = false, bool Incense = false, bool IncenseSignedIn = false, bool IslandInCapture = false, string MusicTheme = "eq", string? IslandScreen = null, string IslandSkin = "none", bool TopBarLyrics = true, string MusicThemeColors = "skin", string? MusicThemeCoverTones = null, BitmapSource? CoverArt = null, bool DeviceBatteries = true, IReadOnlyList<string>? BatteryHidden = null, bool IslandTopBar = true) : IEquatable<m>
	{
		[CompilerGenerated]
		private readonly CompanionSnapshot m_A;

		[CompilerGenerated]
		private readonly string? m_A;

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
		private readonly bool D;

		[CompilerGenerated]
		private readonly bool d;

		[CompilerGenerated]
		private readonly ThemePreference m_A;

		[CompilerGenerated]
		private readonly LanguagePreference m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<global::C.X> m_A;

		[CompilerGenerated]
		private readonly bool E;

		[CompilerGenerated]
		private readonly z m_A;

		[CompilerGenerated]
		private readonly bool e;

		[CompilerGenerated]
		private readonly z a;

		[CompilerGenerated]
		private readonly RecordingArea m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly bool F;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly bool f;

		[CompilerGenerated]
		private readonly bool G;

		[CompilerGenerated]
		private readonly bool g;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly bool H;

		[CompilerGenerated]
		private readonly bool h;

		[CompilerGenerated]
		private readonly bool I;

		[CompilerGenerated]
		private readonly bool i;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, int>? m_A;

		[CompilerGenerated]
		private readonly bool J;

		[CompilerGenerated]
		private readonly bool j;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly bool K;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private readonly bool k;

		[CompilerGenerated]
		private readonly string? C;

		[CompilerGenerated]
		private readonly bool L;

		[CompilerGenerated]
		private readonly bool l;

		[CompilerGenerated]
		private readonly bool M;

		[CompilerGenerated]
		private readonly bool m_m;

		[CompilerGenerated]
		private readonly bool N;

		[CompilerGenerated]
		private readonly string c;

		[CompilerGenerated]
		private readonly string? D;

		[CompilerGenerated]
		private readonly string d;

		[CompilerGenerated]
		private readonly bool n;

		[CompilerGenerated]
		private readonly string E;

		[CompilerGenerated]
		private readonly string? e;

		[CompilerGenerated]
		private readonly BitmapSource? m_A;

		[CompilerGenerated]
		private readonly bool O;

		[CompilerGenerated]
		private readonly IReadOnlyList<string>? m_A;

		[CompilerGenerated]
		private readonly bool o;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(m);
			}
		}

		public CompanionSnapshot Snapshot
		{
			[CompilerGenerated]
			get
			{
				return this.Snapshot;
			}
			[CompilerGenerated]
			init
			{
				this.Snapshot = companionSnapshot;
			}
		}

		public string? Message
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

		public bool Autostart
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

		public bool Notifications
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

		public bool MusicIsland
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

		public bool ClaudeIsland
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

		public bool CodexIsland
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

		public bool AntigravityIsland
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

		public bool Pet
		{
			[CompilerGenerated]
			get
			{
				return this.D;
			}
			[CompilerGenerated]
			init
			{
				this.D = flag;
			}
		}

		public bool ClipboardIsland
		{
			[CompilerGenerated]
			get
			{
				return this.d;
			}
			[CompilerGenerated]
			init
			{
				this.d = flag;
			}
		}

		public ThemePreference Theme
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = themePreference;
			}
		}

		public LanguagePreference Language
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = languagePreference;
			}
		}

		public IReadOnlyList<global::C.X> Folders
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

		public bool Screenshot
		{
			[CompilerGenerated]
			get
			{
				return this.E;
			}
			[CompilerGenerated]
			init
			{
				this.E = flag;
			}
		}

		public z ScreenshotShortcut
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = z2;
			}
		}

		public bool Recording
		{
			[CompilerGenerated]
			get
			{
				return this.e;
			}
			[CompilerGenerated]
			init
			{
				this.e = flag;
			}
		}

		public z RecordingShortcut
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = z2;
			}
		}

		public RecordingArea RecordingArea
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = recordingArea;
			}
		}

		public int RecordingFps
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

		public bool RecordingCursor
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

		public string RecordingFolder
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

		public bool Busy
		{
			[CompilerGenerated]
			get
			{
				return f;
			}
			[CompilerGenerated]
			init
			{
				f = flag;
			}
		}

		public bool PetRoam
		{
			[CompilerGenerated]
			get
			{
				return G;
			}
			[CompilerGenerated]
			init
			{
				G = flag;
			}
		}

		public bool PetMusic
		{
			[CompilerGenerated]
			get
			{
				return g;
			}
			[CompilerGenerated]
			init
			{
				g = flag;
			}
		}

		public string PetId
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

		public bool CrashReporting
		{
			[CompilerGenerated]
			get
			{
				return H;
			}
			[CompilerGenerated]
			init
			{
				H = flag;
			}
		}

		public bool UsageTracking
		{
			[CompilerGenerated]
			get
			{
				return h;
			}
			[CompilerGenerated]
			init
			{
				h = flag;
			}
		}

		public bool QuickPaste
		{
			[CompilerGenerated]
			get
			{
				return I;
			}
			[CompilerGenerated]
			init
			{
				I = flag;
			}
		}

		public bool LanReceive
		{
			[CompilerGenerated]
			get
			{
				return i;
			}
			[CompilerGenerated]
			init
			{
				i = flag;
			}
		}

		public IReadOnlyDictionary<string, int>? FolderCounts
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

		public bool IslandLight
		{
			[CompilerGenerated]
			get
			{
				return J;
			}
			[CompilerGenerated]
			init
			{
				J = flag;
			}
		}

		public bool IslandNotch
		{
			[CompilerGenerated]
			get
			{
				return j;
			}
			[CompilerGenerated]
			init
			{
				j = flag;
			}
		}

		public int IslandScale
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

		public bool RecordingMicrophone
		{
			[CompilerGenerated]
			get
			{
				return K;
			}
			[CompilerGenerated]
			init
			{
				K = flag;
			}
		}

		public string? RecordingMicrophoneDevice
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

		public bool RecordingSystemAudio
		{
			[CompilerGenerated]
			get
			{
				return k;
			}
			[CompilerGenerated]
			init
			{
				k = flag;
			}
		}

		public string? RecordingSpeakerDevice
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

		public bool RecordingCursorHighlight
		{
			[CompilerGenerated]
			get
			{
				return L;
			}
			[CompilerGenerated]
			init
			{
				L = flag;
			}
		}

		public bool IslandYield
		{
			[CompilerGenerated]
			get
			{
				return l;
			}
			[CompilerGenerated]
			init
			{
				l = flag;
			}
		}

		public bool Incense
		{
			[CompilerGenerated]
			get
			{
				return M;
			}
			[CompilerGenerated]
			init
			{
				M = flag;
			}
		}

		public bool IncenseSignedIn
		{
			[CompilerGenerated]
			get
			{
				return m_m;
			}
			[CompilerGenerated]
			init
			{
				m_m = flag;
			}
		}

		public bool IslandInCapture
		{
			[CompilerGenerated]
			get
			{
				return N;
			}
			[CompilerGenerated]
			init
			{
				N = flag;
			}
		}

		public string MusicTheme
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

		public string? IslandScreen
		{
			[CompilerGenerated]
			get
			{
				return D;
			}
			[CompilerGenerated]
			init
			{
				D = text;
			}
		}

		public string IslandSkin
		{
			[CompilerGenerated]
			get
			{
				return d;
			}
			[CompilerGenerated]
			init
			{
				d = text;
			}
		}

		public bool TopBarLyrics
		{
			[CompilerGenerated]
			get
			{
				return n;
			}
			[CompilerGenerated]
			init
			{
				n = flag;
			}
		}

		public string MusicThemeColors
		{
			[CompilerGenerated]
			get
			{
				return E;
			}
			[CompilerGenerated]
			init
			{
				E = text;
			}
		}

		public string? MusicThemeCoverTones
		{
			[CompilerGenerated]
			get
			{
				return e;
			}
			[CompilerGenerated]
			init
			{
				e = text;
			}
		}

		public BitmapSource? CoverArt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = bitmapSource;
			}
		}

		public bool DeviceBatteries
		{
			[CompilerGenerated]
			get
			{
				return O;
			}
			[CompilerGenerated]
			init
			{
				O = flag;
			}
		}

		public IReadOnlyList<string>? BatteryHidden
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

		public bool IslandTopBar
		{
			[CompilerGenerated]
			get
			{
				return o;
			}
			[CompilerGenerated]
			init
			{
				o = flag;
			}
		}

		public m(CompanionSnapshot Snapshot, string? Message, bool Autostart, bool Notifications, bool MusicIsland, bool ClaudeIsland, bool CodexIsland, bool AntigravityIsland, bool Pet, bool ClipboardIsland, ThemePreference Theme, LanguagePreference Language, IReadOnlyList<global::C.X> Folders, bool Screenshot, z ScreenshotShortcut, bool Recording, z RecordingShortcut, RecordingArea RecordingArea, int RecordingFps, bool RecordingCursor, string RecordingFolder, bool Busy, bool PetRoam = true, bool PetMusic = true, string PetId = "puff", bool CrashReporting = true, bool UsageTracking = true, bool QuickPaste = true, bool LanReceive = true, IReadOnlyDictionary<string, int>? FolderCounts = null, bool IslandLight = false, bool IslandNotch = false, int IslandScale = 85, bool RecordingMicrophone = false, string? RecordingMicrophoneDevice = null, bool RecordingSystemAudio = true, string? RecordingSpeakerDevice = null, bool RecordingCursorHighlight = false, bool IslandYield = false, bool Incense = false, bool IncenseSignedIn = false, bool IslandInCapture = false, string MusicTheme = "eq", string? IslandScreen = null, string IslandSkin = "none", bool TopBarLyrics = true, string MusicThemeColors = "skin", string? MusicThemeCoverTones = null, BitmapSource? CoverArt = null, bool DeviceBatteries = true, IReadOnlyList<string>? BatteryHidden = null, bool IslandTopBar = true)
		{
			this.m_A = Snapshot;
			this.m_A = Message;
			this.m_A = Autostart;
			this.a = Notifications;
			this.B = MusicIsland;
			this.b = ClaudeIsland;
			this.C = CodexIsland;
			this.c = AntigravityIsland;
			this.D = Pet;
			this.d = ClipboardIsland;
			this.m_A = Theme;
			this.m_A = Language;
			this.m_A = Folders;
			this.E = Screenshot;
			this.m_A = ScreenshotShortcut;
			this.e = Recording;
			this.a = RecordingShortcut;
			this.m_A = RecordingArea;
			this.m_A = RecordingFps;
			F = RecordingCursor;
			this.a = RecordingFolder;
			f = Busy;
			G = PetRoam;
			g = PetMusic;
			B = PetId;
			H = CrashReporting;
			h = UsageTracking;
			I = QuickPaste;
			i = LanReceive;
			this.m_A = FolderCounts;
			J = IslandLight;
			j = IslandNotch;
			a = IslandScale;
			K = RecordingMicrophone;
			b = RecordingMicrophoneDevice;
			k = RecordingSystemAudio;
			C = RecordingSpeakerDevice;
			L = RecordingCursorHighlight;
			l = IslandYield;
			M = Incense;
			m_m = IncenseSignedIn;
			N = IslandInCapture;
			c = MusicTheme;
			D = IslandScreen;
			d = IslandSkin;
			n = TopBarLyrics;
			E = MusicThemeColors;
			e = MusicThemeCoverTones;
			this.m_A = CoverArt;
			O = DeviceBatteries;
			this.m_A = BatteryHidden;
			o = IslandTopBar;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cL());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cl());
			P_0.Append(Snapshot);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cM());
			P_0.Append((object?)Message);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cm());
			P_0.Append(Autostart.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cN());
			P_0.Append(Notifications.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cn());
			P_0.Append(MusicIsland.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cO());
			P_0.Append(ClaudeIsland.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.co());
			P_0.Append(CodexIsland.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cP());
			P_0.Append(AntigravityIsland.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cp());
			P_0.Append(Pet.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cQ());
			P_0.Append(ClipboardIsland.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cq());
			P_0.Append(Theme.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cR());
			P_0.Append(Language.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cr());
			P_0.Append(Folders);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cS());
			P_0.Append(Screenshot.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cs());
			P_0.Append(ScreenshotShortcut.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cT());
			P_0.Append(Recording.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ct());
			P_0.Append(RecordingShortcut.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cU());
			P_0.Append(RecordingArea.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cu());
			P_0.Append(RecordingFps.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cV());
			P_0.Append(RecordingCursor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cv());
			P_0.Append((object?)RecordingFolder);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cI());
			P_0.Append(Busy.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cW());
			P_0.Append(PetRoam.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cw());
			P_0.Append(PetMusic.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cX());
			P_0.Append((object?)PetId);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cx());
			P_0.Append(CrashReporting.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cY());
			P_0.Append(UsageTracking.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cy());
			P_0.Append(QuickPaste.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cZ());
			P_0.Append(LanReceive.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cz());
			P_0.Append(FolderCounts);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DA());
			P_0.Append(IslandLight.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Da());
			P_0.Append(IslandNotch.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DB());
			P_0.Append(IslandScale.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Db());
			P_0.Append(RecordingMicrophone.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DC());
			P_0.Append((object?)RecordingMicrophoneDevice);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dc());
			P_0.Append(RecordingSystemAudio.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DD());
			P_0.Append((object?)RecordingSpeakerDevice);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dd());
			P_0.Append(RecordingCursorHighlight.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DE());
			P_0.Append(IslandYield.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.De());
			P_0.Append(Incense.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DF());
			P_0.Append(IncenseSignedIn.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Df());
			P_0.Append(IslandInCapture.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DG());
			P_0.Append((object?)MusicTheme);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dg());
			P_0.Append((object?)IslandScreen);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DH());
			P_0.Append((object?)IslandSkin);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dh());
			P_0.Append(TopBarLyrics.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DI());
			P_0.Append((object?)MusicThemeColors);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Di());
			P_0.Append((object?)MusicThemeCoverTones);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DJ());
			P_0.Append(CoverArt);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dj());
			P_0.Append(DeviceBatteries.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.DK());
			P_0.Append(BatteryHidden);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dk());
			P_0.Append(IslandTopBar.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(m? P_0, m? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(m? P_0, m? P_1)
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
			return (((((((((((((((((((((((((((((((((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<CompanionSnapshot>.Default.GetHashCode(this.Snapshot)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.c)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.D)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.d)) * -1521134295 + EqualityComparer<ThemePreference>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<LanguagePreference>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<global::C.X>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.E)) * -1521134295 + EqualityComparer<z>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.e)) * -1521134295 + EqualityComparer<z>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<RecordingArea>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(F)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(f)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(G)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(g)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(H)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(h)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(I)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(i)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, int>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(J)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(j)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(K)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(k)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(L)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(l)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(M)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(m_m)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(N)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(D)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(d)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(n)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(E)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(e)) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(O)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(o);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as m);
		}

		[CompilerGenerated]
		public bool Equals(m? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<CompanionSnapshot>.Default.Equals(this.Snapshot, other.Snapshot) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(this.B, other.B) && EqualityComparer<bool>.Default.Equals(this.b, other.b) && EqualityComparer<bool>.Default.Equals(this.C, other.C) && EqualityComparer<bool>.Default.Equals(this.c, other.c) && EqualityComparer<bool>.Default.Equals(this.D, other.D) && EqualityComparer<bool>.Default.Equals(this.d, other.d) && EqualityComparer<ThemePreference>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<LanguagePreference>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<global::C.X>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.E, other.E) && EqualityComparer<z>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.e, other.e) && EqualityComparer<z>.Default.Equals(this.a, other.a) && EqualityComparer<RecordingArea>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(F, other.F) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(f, other.f) && EqualityComparer<bool>.Default.Equals(G, other.G) && EqualityComparer<bool>.Default.Equals(g, other.g) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(H, other.H) && EqualityComparer<bool>.Default.Equals(h, other.h) && EqualityComparer<bool>.Default.Equals(I, other.I) && EqualityComparer<bool>.Default.Equals(i, other.i) && EqualityComparer<IReadOnlyDictionary<string, int>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(J, other.J) && EqualityComparer<bool>.Default.Equals(j, other.j) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(K, other.K) && EqualityComparer<string>.Default.Equals(b, other.b) && EqualityComparer<bool>.Default.Equals(k, other.k) && EqualityComparer<string>.Default.Equals(C, other.C) && EqualityComparer<bool>.Default.Equals(L, other.L) && EqualityComparer<bool>.Default.Equals(l, other.l) && EqualityComparer<bool>.Default.Equals(M, other.M) && EqualityComparer<bool>.Default.Equals(m_m, other.m_m) && EqualityComparer<bool>.Default.Equals(N, other.N) && EqualityComparer<string>.Default.Equals(c, other.c) && EqualityComparer<string>.Default.Equals(D, other.D) && EqualityComparer<string>.Default.Equals(d, other.d) && EqualityComparer<bool>.Default.Equals(n, other.n) && EqualityComparer<string>.Default.Equals(E, other.E) && EqualityComparer<string>.Default.Equals(e, other.e) && EqualityComparer<BitmapSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(O, other.O) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(o, other.o);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public m A()
		{
			return new m(this);
		}

		[CompilerGenerated]
		private m(m original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			this.b = original.b;
			this.C = original.C;
			this.c = original.c;
			this.D = original.D;
			this.d = original.d;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.E = original.E;
			this.m_A = original.m_A;
			this.e = original.e;
			this.a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			F = original.F;
			this.a = original.a;
			f = original.f;
			G = original.G;
			g = original.g;
			B = original.B;
			H = original.H;
			h = original.h;
			I = original.I;
			i = original.i;
			this.m_A = original.m_A;
			J = original.J;
			j = original.j;
			a = original.a;
			K = original.K;
			b = original.b;
			k = original.k;
			C = original.C;
			L = original.L;
			l = original.l;
			M = original.M;
			m_m = original.m_m;
			N = original.N;
			c = original.c;
			D = original.D;
			d = original.d;
			n = original.n;
			E = original.E;
			e = original.e;
			this.m_A = original.m_A;
			O = original.O;
			this.m_A = original.m_A;
			o = original.o;
		}

		[CompilerGenerated]
		public void A(out CompanionSnapshot P_0, out string? Message, out bool P_2, out bool P_3, out bool P_4, out bool P_5, out bool P_6, out bool P_7, out bool P_8, out bool P_9, out ThemePreference P_10, out LanguagePreference P_11, out IReadOnlyList<global::C.X> P_12, out bool P_13, out z P_14, out bool P_15, out z P_16, out RecordingArea P_17, out int P_18, out bool P_19, out string P_20, out bool P_21, out bool P_22, out bool P_23, out string P_24, out bool P_25, out bool P_26, out bool P_27, out bool P_28, out IReadOnlyDictionary<string, int>? FolderCounts, out bool P_30, out bool P_31, out int P_32, out bool P_33, out string? RecordingMicrophoneDevice, out bool P_35, out string? RecordingSpeakerDevice, out bool P_37, out bool P_38, out bool P_39, out bool P_40, out bool P_41, out string P_42, out string? IslandScreen, out string P_44, out bool P_45, out string P_46, out string? MusicThemeCoverTones, out BitmapSource? CoverArt, out bool P_49, out IReadOnlyList<string>? BatteryHidden, out bool P_51)
		{
			P_0 = Snapshot;
			Message = this.Message;
			P_2 = Autostart;
			P_3 = Notifications;
			P_4 = MusicIsland;
			P_5 = ClaudeIsland;
			P_6 = CodexIsland;
			P_7 = AntigravityIsland;
			P_8 = Pet;
			P_9 = ClipboardIsland;
			P_10 = Theme;
			P_11 = Language;
			P_12 = Folders;
			P_13 = Screenshot;
			P_14 = ScreenshotShortcut;
			P_15 = Recording;
			P_16 = RecordingShortcut;
			P_17 = RecordingArea;
			P_18 = RecordingFps;
			P_19 = RecordingCursor;
			P_20 = RecordingFolder;
			P_21 = Busy;
			P_22 = PetRoam;
			P_23 = PetMusic;
			P_24 = PetId;
			P_25 = CrashReporting;
			P_26 = UsageTracking;
			P_27 = QuickPaste;
			P_28 = LanReceive;
			FolderCounts = this.FolderCounts;
			P_30 = IslandLight;
			P_31 = IslandNotch;
			P_32 = IslandScale;
			P_33 = RecordingMicrophone;
			RecordingMicrophoneDevice = this.RecordingMicrophoneDevice;
			P_35 = RecordingSystemAudio;
			RecordingSpeakerDevice = this.RecordingSpeakerDevice;
			P_37 = RecordingCursorHighlight;
			P_38 = IslandYield;
			P_39 = Incense;
			P_40 = IncenseSignedIn;
			P_41 = IslandInCapture;
			P_42 = MusicTheme;
			IslandScreen = this.IslandScreen;
			P_44 = IslandSkin;
			P_45 = TopBarLyrics;
			P_46 = MusicThemeColors;
			MusicThemeCoverTones = this.MusicThemeCoverTones;
			CoverArt = this.CoverArt;
			P_49 = DeviceBatteries;
			BatteryHidden = this.BatteryHidden;
			P_51 = IslandTopBar;
		}
	}
}
namespace a
{
	internal interface M
	{
		bool IsPdfWorkspace => false;

		bool HasUnsavedPdfChanges => false;

		bool IsIdle => false;

		Task<bool> A()
		{
			return Task.FromResult(result: true);
		}

		void a()
		{
		}

		void A(string? P_0, IReadOnlyList<string>? files, bool P_2);

		void B();
	}
	internal sealed class m : Border
	{
		private sealed class A : FrameworkElementAutomationPeer
		{
			public A(global::a.m owner)
				: base(owner)
			{
			}

			protected override string GetClassNameCore()
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqC();
			}

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.ListItem;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public StackPanel A;

			public global::a.m A;

			internal void A(object P_0, SizeChangedEventArgs P_1)
			{
				this.A.m_B.Width = Math.Min(320.0, this.A.ActualWidth);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public global::a.m A;

			public OfficeJob A;

			internal void A()
			{
				this.A.m_A.Cancel(this.A.Id);
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			public B A;

			internal void A()
			{
				Z.A(this.A, false);
			}

			internal void a()
			{
				Z.A(this.A, true);
			}

			internal void B()
			{
				Z.A(this.A, true);
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public OfficeJob A;

			public b A;

			internal void A()
			{
				this.A.A.A.A(this.A);
			}
		}

		private readonly JobRunner m_A;

		private readonly Action<global::a.m> m_A;

		private readonly TextBlock m_A;

		private readonly TextBlock m_a;

		private readonly Border m_A = Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaU(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz(), 14.0, 2.4);

		private readonly DockPanel m_A = new DockPanel
		{
			Visibility = Visibility.Collapsed
		};

		private readonly TextBlock m_B;

		private readonly StackPanel m_A = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly Border m_a = new Border
		{
			CornerRadius = new CornerRadius(4.0),
			HorizontalAlignment = HorizontalAlignment.Left
		};

		private readonly Border m_B = new Border
		{
			Height = 4.0,
			CornerRadius = new CornerRadius(4.0),
			MaxWidth = 320.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			Visibility = Visibility.Collapsed
		};

		private readonly bool m_A;

		private JobStatus? m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private OfficeJob? m_A;

		internal string FilePath
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal OfficeJob? Job
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = officeJob;
			}
		}

		private string ToolName
		{
			get
			{
				object obj;
				if (!(Job?.ToolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aat()))
				{
					obj = V.All.FirstOrDefault((u P_0) => P_0.Id == Job?.ToolId)?.Name;
					if (obj == null)
					{
						return global::a.A.Tools_ToPdf;
					}
				}
				else
				{
					obj = global::a.A.Tools_ExtractPages;
				}
				return (string)obj;
			}
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}

		internal void A(string P_0, bool P_1 = false)
		{
			this.m_a.Text = P_0;
			this.m_a.SetResourceReference(TextBlock.ForegroundProperty, P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
			AutomationProperties.SetName(this, Path.GetFileName(FilePath) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + P_0);
		}

		private void A(OfficeJob P_0)
		{
			DependencyObject dependencyObject = this;
			while (dependencyObject != null && !(dependencyObject is ToolsHost))
			{
				dependencyObject = VisualTreeHelper.GetParent(dependencyObject) ?? LogicalTreeHelper.GetParent(dependencyObject);
			}
			if (dependencyObject is ToolsHost toolsHost)
			{
				toolsHost.A(P_0);
			}
			else
			{
				this.m_A.Retry(P_0.Id);
			}
		}

		internal m(string file, JobRunner runner, Action<global::a.m> remove, bool compact = false, bool showTool = false)
		{
			this.m_A = file;
			this.m_A = compact;
			this.m_A = runner;
			this.m_A = remove;
			base.Focusable = true;
			KeyboardNavigation.SetIsTabStop(this, isTabStop: true);
			SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bd());
			base.Background = Brushes.Transparent;
			SetResourceReference(Border.BorderBrushProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba());
			base.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
			base.MinHeight = 60.0;
			base.Padding = new Thickness(16.0, 10.0, 16.0, 10.0);
			Grid grid = new Grid
			{
				ColumnDefinitions = 
				{
					new ColumnDefinition
					{
						Width = GridLength.Auto
					},
					new ColumnDefinition(),
					new ColumnDefinition
					{
						Width = GridLength.Auto
					},
					new ColumnDefinition
					{
						Width = GridLength.Auto
					}
				},
				RowDefinitions = 
				{
					new RowDefinition(),
					new RowDefinition
					{
						Height = GridLength.Auto
					}
				}
			};
			Border element = Z.A(file);
			grid.Children.Add(element);
			StackPanel A = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
			};
			TextBlock textBlock = Z.A(Path.GetFileName(file), 14.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), FontWeights.SemiBold);
			textBlock.TextWrapping = TextWrapping.NoWrap;
			textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
			textBlock.ToolTip = file;
			this.m_A = Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), FontWeights.SemiBold);
			Border border = Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aau(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), 13.0, 2.2);
			border.VerticalAlignment = VerticalAlignment.Top;
			border.Margin = new Thickness(0.0, 2.0, 5.0, 0.0);
			this.m_A.Children.Add(border);
			this.m_A.Children.Add(this.m_A);
			this.m_a = Z.A(Z.B(file), 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			this.m_a.VerticalAlignment = VerticalAlignment.Center;
			this.m_A.Visibility = Visibility.Collapsed;
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
			};
			stackPanel.Children.Add(this.m_A);
			stackPanel.Children.Add(this.m_a);
			Grid.SetColumn(stackPanel, 2);
			grid.Children.Add(stackPanel);
			this.m_B = Z.A(global::a.A.Tools_ToPdf, 12.5, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), null);
			this.m_B.Visibility = ((!(compact || showTool)) ? Visibility.Collapsed : Visibility.Visible);
			A.Children.Add(textBlock);
			A.Children.Add(this.m_B);
			A.Children.Add(this.m_A);
			this.m_B.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR());
			this.m_a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs());
			this.m_B.Child = this.m_a;
			this.m_B.SizeChanged += delegate
			{
				this.A();
			};
			A.Children.Add(this.m_B);
			A.SizeChanged += delegate
			{
				this.m_B.Width = Math.Min(320.0, A.ActualWidth);
			};
			Grid.SetColumn(A, 1);
			grid.Children.Add(A);
			Grid.SetColumn(this.m_A, (!compact) ? 3 : 0);
			Grid.SetColumnSpan(this.m_A, (!compact) ? 1 : 4);
			Grid.SetRow(this.m_A, compact ? 1 : 0);
			if (compact)
			{
				this.m_A.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			}
			grid.Children.Add(this.m_A);
			Child = grid;
			base.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
			{
				if (P_1.Key == Key.Delete && P_1.OriginalSource == this)
				{
					OfficeJob? job = Job;
					if (job == null || job.Status != JobStatus.Running)
					{
						b();
						P_1.Handled = true;
					}
				}
			};
			a();
		}

		internal void a(OfficeJob P_0)
		{
			Job = P_0;
			if (this.m_A != P_0.Status)
			{
				B();
				this.m_A = P_0.Status;
			}
			double num = Math.Round(P_0.Progress * 100.0);
			bool flag = P_0.Result is CompressResult compressResult && compressResult.KeptOriginal;
			string text = (flag ? global::a.A.Tools_CompressNoGain : Z.A(P_0.OutputBytes));
			string text2 = V.A(P_0.Error ?? OfficeErrorKind.Unknown, P_0.EncryptedPdfTooLarge);
			TextBlock textBlock = this.m_a;
			textBlock.Text = P_0.Status switch
			{
				JobStatus.Waiting => global::a.A.Tools_Waiting, 
				JobStatus.Running => global::a.A.A(global::a.A.Tools_Converting, num), 
				JobStatus.Done => text, 
				JobStatus.Cancelled => global::a.A.Tools_Cancelled, 
				_ => _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j(), 
			};
			this.m_A.Text = text2;
			this.m_A.Visibility = ((P_0.Status != JobStatus.Failed) ? Visibility.Collapsed : Visibility.Visible);
			bool flag2 = P_0.Status == JobStatus.Done && !flag;
			this.m_A.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			this.m_a.SetResourceReference(TextBlock.ForegroundProperty, flag2 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq());
			this.m_a.FontWeight = (flag2 ? FontWeights.SemiBold : FontWeights.Normal);
			this.m_B.Visibility = ((P_0.Status != JobStatus.Running) ? Visibility.Collapsed : Visibility.Visible);
			A();
			string text3 = P_0.Status switch
			{
				JobStatus.Running => global::a.A.A(global::a.A.Tools_Percent, num), 
				JobStatus.Done => (!(P_0.Result is CompressResult { KeptOriginal: not false })) ? (global::a.A.A(global::a.A.Tools_Done, text) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Tools_Open + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Tools_ShowFolder) : global::a.A.Tools_CompressNoGain, 
				JobStatus.Failed => global::a.A.A(global::a.A.Tools_Failed, text2).TrimEnd('.') + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bU() + global::a.A.Tools_Retry, 
				_ => this.m_a.Text, 
			};
			this.m_B.Text = ToolName;
			AutomationProperties.SetName(this, Path.GetFileName(FilePath) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + ToolName + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + text3);
		}

		private void A()
		{
			this.m_a.Width = Math.Max(0.0, this.m_B.ActualWidth * (Job?.Progress ?? 0.0));
		}

		internal void a()
		{
			B();
			this.m_B.Text = ToolName;
			OfficeJob job = Job;
			if (job != null)
			{
				a(job);
				return;
			}
			AutomationProperties.SetName(this, Path.GetFileName(FilePath) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + global::a.A.Tools_ToPdf + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + this.m_a.Text);
		}

		private void B()
		{
			this.m_A.Children.Clear();
			OfficeJob A = Job;
			bool flag;
			if (A != null)
			{
				JobStatus status = A.Status;
				if ((uint)status <= 1u)
				{
					flag = true;
					goto IL_0047;
				}
			}
			flag = false;
			goto IL_0047;
			IL_0047:
			if (flag)
			{
				this.m_A.Children.Add(Z.A(global::a.A.Tools_Cancel, delegate
				{
					this.m_A.Cancel(A.Id);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
				return;
			}
			OfficeJob job = Job;
			if (job != null && job.Status == JobStatus.Done)
			{
				string A2 = job.Outputs.FirstOrDefault();
				if (A2 != null)
				{
					this.m_A.Children.Add(Z.A(global::a.A.Tools_Open, delegate
					{
						Z.A(A2, false);
					}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
					Button button = (this.m_A ? Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dr(), delegate
					{
						Z.A(A2, true);
					}, global::a.A.Tools_ShowFolder, 16.0, 2.0) : Z.A(global::a.A.Tools_ShowFolder, delegate
					{
						Z.A(A2, true);
					}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
					button.ToolTip = global::a.A.Tools_ShowFolder;
					this.m_A.Children.Add(button);
					return;
				}
			}
			OfficeJob A3 = Job;
			if (A3 != null)
			{
				JobStatus status = A3.Status;
				if ((uint)(status - 3) <= 1u)
				{
					flag = true;
					goto IL_019e;
				}
			}
			flag = false;
			goto IL_019e;
			IL_019e:
			if (flag && B(A3))
			{
				this.m_A.Children.Add(Z.A(global::a.A.Tools_Retry, delegate
				{
					this.A(A3);
				}, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
				return;
			}
			Button button2 = ((Job == null) ? Z.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaV(), b, global::a.A.Tools_Remove) : Z.A(global::a.A.Tools_Remove, b, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bi(), true));
			AutomationProperties.SetName(button2, global::a.A.Tools_Remove + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + Path.GetFileName(FilePath));
			button2.ToolTip = global::a.A.Tools_Remove;
			this.m_A.Children.Add(button2);
		}

		private static bool B(OfficeJob P_0)
		{
			bool flag = P_0.Status == JobStatus.Cancelled;
			if (!flag)
			{
				bool flag2;
				switch (P_0.Error)
				{
				case null:
				case OfficeErrorKind.FileLocked:
				case OfficeErrorKind.EngineMissing:
				case OfficeErrorKind.Timeout:
				case OfficeErrorKind.DiskFull:
				case OfficeErrorKind.Unknown:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			return flag;
		}

		private void b()
		{
			OfficeJob job = Job;
			if (job != null)
			{
				this.m_A.Remove(job.Id);
			}
			this.m_A(this);
		}

		[CompilerGenerated]
		private bool A(u P_0)
		{
			return P_0.Id == Job?.ToolId;
		}

		[CompilerGenerated]
		private void A(object P_0, SizeChangedEventArgs P_1)
		{
			A();
		}

		[CompilerGenerated]
		private void A(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Delete && P_1.OriginalSource == this)
			{
				OfficeJob? job = Job;
				if (job == null || job.Status != JobStatus.Running)
				{
					b();
					P_1.Handled = true;
				}
			}
		}
	}
}

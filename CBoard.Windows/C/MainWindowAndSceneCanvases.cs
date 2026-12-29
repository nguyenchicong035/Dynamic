using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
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
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using C;
using CBoard.Windows.App.Garden;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using CBoard.Windows.App.Recording;
using CBoard.Windows.App.Views;
using CBoard.Windows.Core.Companion;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Core.Storage;
using E;
using J;
using Microsoft.Win32;
using Sentry;
using a;
using b;

namespace c
{
	internal sealed class k : global::A.l
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<long> A;

			public static Func<NudgeReceived, string> A;

			public static Func<IGrouping<string, NudgeReceived>, NudgeReceived> A;

			public static Func<string, string> A;

			public static Func<global::C.X, string> A;

			internal long A()
			{
				return global::C.e.CloudFileBytes;
			}

			internal string A(NudgeReceived P_0)
			{
				return P_0.From;
			}

			internal NudgeReceived A(IGrouping<string, NudgeReceived> P_0)
			{
				return P_0.Last();
			}

			internal string A(string P_0)
			{
				return global::A.o.A(global::A.o.A(), P_0);
			}

			internal string A(global::C.X P_0)
			{
				return P_0.Id;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			internal bool A(global::C.X P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			internal bool A(global::C.X P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			public string a;

			internal bool A(global::C.X P_0)
			{
				if (P_0.Id != this.A)
				{
					return string.Equals(P_0.Name, a, StringComparison.CurrentCultureIgnoreCase);
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public global::c.k A;

			public OnboardingWindow A;

			public Action A;

			internal void A(object? _, EventArgs P_1)
			{
				if (this.A.m_A == this.A)
				{
					this.A.m_A = null;
				}
				this.A?.Invoke();
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public global::c.k A;

			public bool A;

			internal void A()
			{
				this.A.m_A?.A(this.A);
				this.A.m_A?.B(this.A);
				if (!this.A)
				{
					this.A.m_A.F();
				}
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public ShareClient A;

			public global::c.k A;

			internal async Task<string> A(string P_0, IProgress<double> P_1, CancellationToken P_2)
			{
				return (await this.A.SendFileAsync(P_0, P_1, P_2)).Code;
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public global::C.R A;

			public global::J.p A;

			public global::C.q A;

			public global::a.d A;

			public D A;

			internal (GardenSnapshot? Garden, bool Off) A()
			{
				bool item;
				return (Garden: global::C.o.A(this.A.Data, DateTime.Now, global::C.e.IsPremium, out item), Off: item);
			}

			internal bool a()
			{
				return this.A.State.Connected;
			}

			internal void A(global::C.S P_0)
			{
				this.A.A(P_0.SignedIn);
			}

			internal void A(FriendsMessage P_0)
			{
				this.A.A.A(this.A, P_0);
			}

			internal void A(string P_0, bool P_1)
			{
				H h = new H
				{
					A = this,
					A = P_0,
					A = P_1
				};
				this.A.A.OnUi(h.A);
			}

			internal void A(string P_0, bool? P_1)
			{
				if (P_1.HasValue)
				{
					bool valueOrDefault = P_1 == true;
					this.A.A.m_A.A(P_0, valueOrDefault);
					this.A.A(P_0, valueOrDefault);
				}
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public string A;

			public global::c.k A;

			internal void A()
			{
				this.A.c(this.A);
				this.A.n();
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public string A;

			public string a;

			public global::c.k A;

			internal void A()
			{
				this.A.a(this.A, a);
				this.A.n();
			}
		}

		[CompilerGenerated]
		private sealed class F
		{
			public string A;

			public global::c.k A;

			internal void A()
			{
				this.A.D(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class f
		{
			public string A;

			public global::c.k A;

			internal void A()
			{
				this.A.b(global::a.A.Toast_Title, global::a.A.A(global::a.A.Toast_Body, string.IsNullOrWhiteSpace(this.A) ? global::a.A.Paired_DefaultDevice : this.A));
			}
		}

		[CompilerGenerated]
		private sealed class G
		{
			public string A;

			public global::c.k A;

			internal void A()
			{
				this.A.OnPhoneReadyAsync(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class g
		{
			public RemoteApproval A;

			public global::c.k A;

			internal void A()
			{
				this.A.m_A.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class H
		{
			public string A;

			public bool A;

			public d A;

			public Func<RemoteSessionInfo, bool> A;

			internal void A()
			{
				this.A.A.A.m_A.A(this.A, this.A, this.A.A.Sessions.FirstOrDefault((RemoteSessionInfo P_0) => P_0.Sref == this.A)?.Kind ?? string.Empty);
			}

			internal bool A(RemoteSessionInfo P_0)
			{
				return P_0.Sref == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class h
		{
			public global::a.c A;

			public global::c.k A;

			internal void A()
			{
				this.A.m_A.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class I
		{
			public global::a.D A;

			public global::c.k A;

			internal void A()
			{
				this.A.m_A.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class i
		{
			public int A;

			public int a;

			public global::c.k A;

			internal void A()
			{
				global::B.U u = this.A.m_A;
				string toast_Screenshot = global::a.A.Toast_Screenshot;
				IFormatProvider currentCulture = CultureInfo.CurrentCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 2, currentCulture);
				handler.AppendFormatted(this.A);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET());
				handler.AppendFormatted(a);
				u.A(ToastKind.Screenshot, toast_Screenshot, string.Create(currentCulture, ref handler));
			}
		}

		[CompilerGenerated]
		private sealed class J
		{
			public string A;

			public global::c.k A;

			internal void A()
			{
				this.A.m_A.A(ToastKind.Recording, global::a.A.Toast_RecordingSaved, G(System.IO.Path.GetDirectoryName(this.A)));
			}
		}

		[CompilerGenerated]
		private sealed class j
		{
			public BitmapSource A;

			public global::c.k A;

			internal void A()
			{
				this.A.m_A = this.A;
				string text = global::b.E.A(global::b.e.a(this.A, global::b.d.A));
				if (text != this.A.m_A.MusicThemeCoverTones)
				{
					this.A.m_A.MusicThemeCoverTones = text;
					this.A.P();
				}
				this.A.q();
			}
		}

		[CompilerGenerated]
		private sealed class K
		{
			public string A;

			public global::c.k A;

			internal void A()
			{
				this.A.m_A.IslandScreen = this.A;
				this.A.P();
				this.A.m_A?.e(this.A);
				this.A.q();
			}
		}

		[CompilerGenerated]
		private sealed class k
		{
			public global::c.k A;

			public global::C.S A;

			public Func<NudgeReceived, bool> A;

			internal void A(FriendFileOffer P_0)
			{
				this.A.A(this.A, P_0);
			}

			internal bool A(NudgeReceived P_0)
			{
				return !this.A.a(P_0.From);
			}
		}

		[CompilerGenerated]
		private sealed class L
		{
			public global::c.k A;

			public LanFileOffer A;

			internal void A()
			{
				this.A.m_A.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class l
		{
			public string A;

			internal bool A(FriendInfo P_0)
			{
				return P_0.Uid == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class M
		{
			public global::c.k A;

			public string A;

			internal void A(int P_0)
			{
				m m = new m
				{
					A = this,
					A = P_0
				};
				this.A.OnUi(m.A);
			}
		}

		[CompilerGenerated]
		private sealed class m
		{
			public int A;

			public M A;

			internal void A()
			{
				if (this.A.A.m_A.Busy)
				{
					global::c.k obj = this.A.A;
					global::C.I i = this.A.A.m_A.A();
					i.Progress = this.A;
					obj.A(i);
					this.A.A.m_A.A(this.A.A, this.A);
				}
			}
		}

		[CompilerGenerated]
		private sealed class N
		{
			public global::c.k A;

			public DispatcherTimer A;

			public MainWindow A;

			internal void A(object? _, EventArgs P_1)
			{
				this.A.K();
			}

			internal void A(object P_0, DependencyPropertyChangedEventArgs P_1)
			{
				this.A.IsEnabled = !this.A.IsVisible;
			}

			internal void a(object? _, EventArgs P_1)
			{
				this.A.Stop();
			}

			internal void B(object? _, EventArgs P_1)
			{
				if (this.A.WindowState == WindowState.Minimized)
				{
					this.A.k();
				}
			}
		}

		[CompilerGenerated]
		private sealed class n
		{
			public global::c.k A;

			public string A;

			internal void A()
			{
				this.A.Window.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), new global::A.f<string>(this.A));
			}
		}

		private const int m_A = 20;

		private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(350L);

		private static readonly TimeSpan m_a = TimeSpan.FromMilliseconds(250L);

		private static readonly TimeSpan m_B = TimeSpan.FromHours(6);

		private readonly ICompanion m_A;

		private readonly global::b.w m_A;

		private BitmapSource? m_A;

		private readonly global::b.x m_A;

		private readonly global::B.U m_A;

		private readonly LocalFiles m_A;

		private readonly ICompanionLog m_A;

		private readonly global::b.Y m_A;

		private readonly Dispatcher m_A;

		private readonly Action m_A;

		private readonly global::A.O m_A;

		private readonly global::E.K m_A;

		private readonly global::a.i m_A;

		private MainWindow? m_A;

		private global::C.G? m_A;

		private string? m_A;

		private readonly global::C.i m_A;

		private readonly ShareClient? m_A;

		private readonly GoogleSignIn? m_A;

		private readonly global::J.p? m_A;

		private readonly global::a.d? m_A;

		private readonly global::B.K? m_A;

		private readonly global::a.b m_A = new global::a.b();

		private global::A.M m_A = new global::A.M();

		private CancellationTokenSource? m_A;

		private string? m_a;

		private (string DeviceId, string Token, DateTimeOffset ExpiresAt)? m_A;

		private global::C.I m_A = new global::C.I();

		private string? m_B;

		private bool m_A;

		private bool m_a;

		private object? m_A;

		private string? m_b;

		private static readonly TimeSpan m_b = TimeSpan.FromMinutes(1L);

		private OnboardingWindow? m_A;

		private global::C.G MobileStores => this.m_A ?? (this.m_A = new global::C.G(this.m_A, P, this.m_A));

		private MainWindow Window => this.m_A ?? j();

		private string RecordingFolder
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(this.m_A.RecordingFolder))
				{
					return this.m_A.RecordingFolder;
				}
				return global::a.i.DefaultFolder;
			}
		}

		public global::a.t PdfSharing => new global::a.t(this.m_A.A, () => this.m_A.CaptureSignedIn, delegate
		{
			OnUi(delegate
			{
				Window.H();
			});
		}, this.m_A.A, delegate(string P_0)
		{
			if (!this.m_A.B(P_0))
			{
				b(global::a.A.Shot_LinkFailedTitle, (this.m_A == null) ? global::a.A.Upload_Failed : global::a.A.Tools_ShareBusy);
			}
		});

		public string OfficeDataFolder => LocalFiles.ForCurrentUser().RootDirectory;

		internal string I()
		{
			return A(this.m_A.Window?.PerfViewName, this.m_A.IslandSkin, this.m_A.MusicTheme, this.m_A.IsMusicRunning, this.m_A.PetEnabled, this.m_A?.IsVisible ?? false);
		}

		internal static string A(string? P_0, string? P_1, string? P_2, bool P_3, bool P_4, bool P_5)
		{
			string text;
			if (P_0 != null)
			{
				switch (P_0.Length)
				{
				case 7:
				{
					char c2 = P_0[0];
					if (c2 != 'B')
					{
						if (c2 != 'H' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apB()))
						{
							break;
						}
					}
					else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apa()))
					{
						break;
					}
					goto IL_0347;
				}
				case 8:
					switch (P_0[0])
					{
					case 'R':
						break;
					case 'D':
						goto IL_01a7;
					case 'S':
						goto IL_01cc;
					case 'P':
						goto IL_01e1;
					case 'N':
						goto IL_01f6;
					default:
						goto end_IL_0010;
					}
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apb()))
					{
						break;
					}
					goto IL_0347;
				case 11:
				{
					char c2 = P_0[1];
					if (c2 != 'e')
					{
						if (c2 != 'o')
						{
							if (c2 != 't' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apF()))
							{
								break;
							}
						}
						else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ape()))
						{
							break;
						}
					}
					else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apf()))
					{
						break;
					}
					goto IL_0347;
				}
				case 9:
					switch (P_0[0])
					{
					case 'N':
						break;
					case 'M':
						goto IL_025f;
					case 'T':
						goto IL_0274;
					case 'W':
						goto IL_0289;
					case 'P':
						goto IL_029e;
					default:
						goto end_IL_0010;
					}
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apG()))
					{
						break;
					}
					goto IL_0347;
				case 15:
				{
					char c2 = P_0[0];
					if (c2 != 'P')
					{
						if (c2 != 'R' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apJ()))
						{
							break;
						}
					}
					else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.api()))
					{
						break;
					}
					goto IL_0347;
				}
				case 13:
				{
					char c2 = P_0[0];
					if (c2 != 'C')
					{
						if (c2 != 'R' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apK()))
						{
							break;
						}
					}
					else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apj()))
					{
						break;
					}
					goto IL_0347;
				}
				case 12:
				{
					char c2 = P_0[1];
					if (c2 != 'd')
					{
						if (c2 != 'u')
						{
							if (c2 != 'x' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apl()))
							{
								break;
							}
						}
						else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apL()))
						{
							break;
						}
					}
					else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apk()))
					{
						break;
					}
					goto IL_0347;
				}
				case 14:
					{
						char c2 = P_0[0];
						if (c2 != 'F')
						{
							if (c2 != 'P' || !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apm()))
							{
								break;
							}
						}
						else if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apM()))
						{
							break;
						}
						goto IL_0347;
					}
					IL_01cc:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apD()))
					{
						break;
					}
					goto IL_0347;
					IL_029e:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apI()))
					{
						break;
					}
					goto IL_0347;
					IL_0289:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aph()))
					{
						break;
					}
					goto IL_0347;
					IL_025f:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apg()))
					{
						break;
					}
					goto IL_0347;
					IL_01f6:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apE()))
					{
						break;
					}
					goto IL_0347;
					IL_0274:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apH()))
					{
						break;
					}
					goto IL_0347;
					IL_01e1:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apd()))
					{
						break;
					}
					goto IL_0347;
					IL_01a7:
					if (!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apC()) && !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apc()))
					{
						break;
					}
					goto IL_0347;
					IL_0347:
					text = P_0;
					goto IL_0351;
					end_IL_0010:
					break;
				}
			}
			text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apN();
			goto IL_0351;
			IL_0351:
			P_0 = text;
			P_1 = ((P_1 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl() : (global::B.W.a(P_1)?.Id ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apN()));
			P_2 = global::b.D.A(P_2)?.Id ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apN();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apn());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apO());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apo());
			defaultInterpolatedStringHandler.AppendFormatted(P_2);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apP());
			defaultInterpolatedStringHandler.AppendFormatted(P_3 ? 1 : 0);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.app());
			defaultInterpolatedStringHandler.AppendFormatted(P_4 ? 1 : 0);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apQ());
			defaultInterpolatedStringHandler.AppendFormatted(P_5 ? 1 : 0);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		public k(ICompanion service, global::b.w settings, global::b.x autostart, global::B.U island, LocalFiles files, ICompanionLog log, Dispatcher dispatcher, Action shutdown, global::b.Y crashReporting)
		{
			this.m_A = service;
			this.m_A = settings;
			this.m_A = autostart;
			this.m_A = island;
			this.m_A = new global::A.O(autostart.a);
			this.m_A = files;
			this.m_A = log;
			this.m_A = dispatcher;
			this.m_A = shutdown;
			this.m_A = crashReporting;
			Uri uri = R();
			AvatarView.PhotoSource = (((object)uri != null) ? new(Uri, LocalFiles)?((uri, files)) : (((Uri, LocalFiles)?)null));
			this.m_A = new global::C.i(global::C.H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apq(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apR()), log);
			ShareClient A = (this.m_A = global::c.k.A(files));
			if (A != null)
			{
				global::b.Z.A(A.GetToolUsesAsync, A.UseToolAsync);
			}
			this.m_A = ((A == null) ? null : r());
			if (this.m_A != null)
			{
				Uri uri2 = R();
				if ((object)uri2 != null)
				{
					this.m_A = new global::J.p(A, uri2, settings, P, dispatcher);
					this.m_A.Received += OnFriendsMessage;
					this.m_A.AwayChanged += delegate(bool P_0)
					{
						this.m_A.a(P_0);
					};
					this.m_A.Muted += delegate(string P_0)
					{
						this.m_A.A(P_0);
					};
					this.m_A.Changed += this.m_A.A;
					this.m_A.A(this.m_A.State);
					this.m_A.Photos = this.m_A;
					this.m_A.StickerSendRequested += delegate(string P_0, string P_1)
					{
						this.m_A.A(P_0, P_1);
					};
					this.m_A.StatusRequested += delegate(string P_0)
					{
						this.m_A.b(P_0);
					};
					this.m_A.FriendsSettingsRequested += delegate
					{
						OnUi(delegate
						{
							Window.h();
						});
					};
					this.m_A.AccountRequested += delegate
					{
						OnUi(delegate
						{
							Window.H();
						});
					};
					this.m_A.InviteRequested += delegate
					{
						OnUi(delegate
						{
							i();
						});
					};
					this.m_A.FriendsWatched += delegate(bool P_0)
					{
						this.m_A.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQb(), P_0);
					};
					this.m_A.StatusesSeen += this.m_A.e;
					this.m_A.FriendFileSendRequested += delegate(string P_0, string P_1)
					{
						this.m_A.a(P_0, P_1);
					};
					this.m_A.PhoneFileSendRequested += delegate(string P_0)
					{
						this.m_A.c(P_0);
					};
					global::C.R A2 = this.m_A.Garden;
					this.m_A.GardenSource = () => (Garden: global::C.o.A(A2.Data, DateTime.Now, global::C.e.IsPremium, out var item), Off: item);
					A2.Changed += this.m_A.C;
					global::C.e.Changed += delegate
					{
						OnUi(this.m_A.C);
					};
					global::J.p A3 = this.m_A;
					global::C.q A4 = new global::C.q(A2, () => A3.State.Connected, A3.A, log);
					A4.A(A3.State.SignedIn);
					A3.Changed += delegate(global::C.S P_0)
					{
						A4.A(P_0.SignedIn);
					};
					A3.Received += A4.OnMessage;
					this.m_A.GardenVisitRequested += delegate(string P_0)
					{
						GardenVisit gardenVisit = this.m_A.A(P_0, DateTimeOffset.UtcNow);
						if ((object)gardenVisit != null)
						{
							this.m_A.A(gardenVisit);
						}
					};
					this.m_A.NudgeRequested += delegate(string P_0)
					{
						this.m_A.C(P_0);
					};
					this.m_A = new global::a.d(settings.Remote, P, this.m_A, async (string P_0, IProgress<double> P_1, CancellationToken P_2) => (await A.SendFileAsync(P_0, P_1, P_2)).Code, () => global::C.e.CloudFileBytes, files.RootDirectory, TimeProvider.System);
					global::a.d A5 = this.m_A;
					this.m_A = new global::B.K(island, this.m_A, settings, P, log, dispatcher, A5);
					this.m_A.Received += delegate(FriendsMessage P_0)
					{
						this.A(A5, P_0);
					};
					this.m_A.Changed += S;
					this.m_A.ApprovalAsked += delegate(RemoteApproval P_0)
					{
						OnUi(delegate
						{
							this.m_A.A(P_0);
						});
					};
					d CS_0024_003C_003E8__locals0;
					this.m_A.ApprovalClosed += delegate(string P_0, bool P_1)
					{
						H h = new H();
						h.A = CS_0024_003C_003E8__locals0;
						h.A = P_0;
						h.A = P_1;
						OnUi(h.A);
					};
					this.m_A.Download += delegate(global::a.c P_0)
					{
						OnUi(delegate
						{
							this.m_A.A(P_0);
						});
					};
					this.m_A.PinAlert += delegate(global::a.D P_0)
					{
						OnUi(delegate
						{
							this.m_A.A(P_0);
						});
					};
					this.m_A.RemoteApprovalAnswered += delegate(string P_0, bool? P_1)
					{
						if (P_1.HasValue)
						{
							bool valueOrDefault = P_1 == true;
							this.m_A.A(P_0, valueOrDefault);
							A5.A(P_0, valueOrDefault);
						}
					};
					this.m_A.RemoteSettingsRequested += delegate
					{
						OnUi(delegate
						{
							Window.s();
						});
					};
					S();
				}
			}
			this.m_A = new global::E.K(log, () => this.m_A.ScreenshotFolder, delegate(string P_0)
			{
				this.m_A.ScreenshotFolder = P_0;
				P();
			}, b, A);
			this.m_A.A(A);
			this.m_A.RecipientsSource = this.m_A.A;
			this.m_A.SendFile = this.m_A.A;
			this.m_A.SignedInSource = () => this.m_A.CaptureSignedIn;
			this.m_A.SignInRequested = delegate
			{
				OnUi(delegate
				{
					Window.H();
				});
			};
			this.m_A.PictureEditor = delegate(BitmapSource P_0, Action<BitmapSource> P_1)
			{
				this.m_A.A(P_0, P_1);
			};
			this.m_A.Closed += delegate
			{
				a(this.m_A);
			};
			this.m_A.Copied += delegate(int P_0, int P_1)
			{
				OnUi(delegate
				{
					global::B.U obj = this.m_A;
					string toast_Screenshot = global::a.A.Toast_Screenshot;
					IFormatProvider currentCulture = CultureInfo.CurrentCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 2, currentCulture);
					handler.AppendFormatted(P_0);
					handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET());
					handler.AppendFormatted(P_1);
					obj.A(ToastKind.Screenshot, toast_Screenshot, string.Create(currentCulture, ref handler));
				});
			};
			this.m_A = new global::a.i(log, () => new global::a.h(this.m_A.RecordingArea, this.m_A.RecordingFps, this.m_A.RecordingCursor, RecordingFolder, this.m_A.RecordingMicrophone, this.m_A.RecordingMicrophoneDevice, this.m_A.RecordingSystemAudio, this.m_A.RecordingSpeakerDevice, this.m_A.RecordingCursorHighlight), this.A, b, this.m_A.A);
			this.m_A.Changed += delegate
			{
				this.m_A.A(this.m_A.Phase == RecordingPhase.Recording);
				if (this.m_A.Phase == RecordingPhase.None)
				{
					a(this.m_A);
				}
			};
			this.m_A.Saved += delegate(string P_0)
			{
				OnUi(delegate
				{
					this.m_A.A(ToastKind.Recording, global::a.A.Toast_RecordingSaved, G(System.IO.Path.GetDirectoryName(P_0)));
				});
			};
			this.m_A.ArtworkChanged += delegate(BitmapSource P_0)
			{
				OnUi(delegate
				{
					this.m_A = P_0;
					string text = global::b.E.A(global::b.e.a(P_0, global::b.d.A));
					if (text != this.m_A.MusicThemeCoverTones)
					{
						this.m_A.MusicThemeCoverTones = text;
						P();
					}
					q();
				});
			};
			this.m_A.RecordRequested += delegate
			{
				OnUi(delegate
				{
					this.A(global::c.k.m_A);
				});
			};
			this.m_A.RecordingStopRequested += delegate
			{
				OnUi(delegate
				{
					this.m_A.E();
				});
			};
			this.m_A.RecordingPauseToggled += delegate
			{
				OnUi(this.m_A.D);
			};
			this.m_A.CountdownCancelled += delegate
			{
				OnUi(this.m_A.d);
			};
			this.m_A.RecordRequested += delegate
			{
				if (this.m_A.Phase != RecordingPhase.None)
				{
					this.m_A.E();
				}
				else
				{
					this.A(global::c.k.m_a);
				}
			};
			this.m_A.ScreenChosen += delegate(string P_0)
			{
				OnUi(delegate
				{
					this.m_A.IslandScreen = P_0;
					P();
					this.m_A?.e(P_0);
					q();
				});
			};
			this.m_A.FolderCreateRequested += delegate(string P_0)
			{
				OnUi(delegate
				{
					c(P_0);
					n();
				});
			};
			this.m_A.FolderRenameRequested += delegate(string P_0, string P_1)
			{
				OnUi(delegate
				{
					a(P_0, P_1);
					n();
				});
			};
			this.m_A.FolderDeleteRequested += delegate(string P_0)
			{
				OnUi(delegate
				{
					D(P_0);
				});
			};
			this.m_A.PremiumRequested += delegate
			{
				OnUi(delegate
				{
					Window.x();
				});
			};
			this.m_A.ScreenshotRequested += delegate
			{
				OnUi(delegate
				{
					a(global::c.k.m_A);
				});
			};
			this.m_A.SettingsRequested += l;
			this.m_A.BatterySettingsRequested += delegate
			{
				OnUi(delegate
				{
					Window.D();
				});
			};
			this.m_A.OpenRequested += l;
			this.m_A.ToolsRequested += delegate
			{
				Window.A();
			};
			this.m_A.ToolsWindowRequested += l;
			this.m_A.ToolsRequested += delegate(string? P_0, IReadOnlyList<string>? files2, bool P_2)
			{
				Window.A(P_0, files2, P_2);
				return global::b.f.B() == new WindowInteropHelper(Window).Handle;
			};
			this.m_A.ScreenshotRequested += delegate
			{
				a(global::c.k.m_a);
			};
			this.m_A.PairRequested += delegate
			{
				Q();
			};
			this.m_A.AutostartToggled += this.A;
			this.m_A.ExitRequested += h;
			this.m_A.UpdateRequested += delegate
			{
				Window.aE();
			};
			this.m_A.UpdateRequested += delegate
			{
				OnUi(delegate
				{
					c();
				});
			};
			this.m_A.UpdateDismissed += delegate
			{
				OnUi(delegate
				{
					this.m_A.A(null, null, false);
				});
			};
			this.m_A.SnapshotChanged += delegate
			{
				OnUi(q);
			};
			this.m_A.HandoffApplied += delegate
			{
				OnUi(delegate
				{
					this.m_A.A(ToastKind.Copied, global::a.A.Toast_FromIphoneTitle, global::a.A.Toast_FromIphone);
				});
			};
			this.m_A.HandoffApplied += delegate(string P_0)
			{
				OnUi(delegate
				{
					b(global::a.A.Toast_Title, global::a.A.A(global::a.A.Toast_Body, string.IsNullOrWhiteSpace(P_0) ? global::a.A.Paired_DefaultDevice : P_0));
				});
			};
			this.m_A.HandoffFailed += delegate
			{
				OnUi(delegate
				{
					b(global::a.A.Toast_FailedTitle, global::a.A.Toast_FailedBody);
				});
			};
			this.m_A.PairRevoked += delegate
			{
				OnUi(delegate
				{
					b(global::a.A.Toast_RevokedTitle, global::a.A.Toast_RevokedBody);
				});
			};
			this.m_A.PairingFailed += delegate
			{
				OnUi(delegate
				{
					this.m_B = null;
					q();
				});
			};
			this.m_A.PhoneReady += delegate(string P_0)
			{
				OnUi(delegate
				{
					OnPhoneReadyAsync(P_0);
				});
			};
			SystemEvents.PowerModeChanged += OnPowerModeChanged;
			SystemEvents.SessionSwitch += OnSessionSwitch;
			SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
			NetworkChange.NetworkAvailabilityChanged += OnNetworkAvailabilityChanged;
		}

		public async Task N(bool P_0)
		{
			o();
			p();
			N();
			M();
			this.m_A.b(this.m_A.ScreenshotEnabled);
			global::C.e.A((this.m_A != null && this.m_A.SignedInEmail() != null) ? global::C.F.A(this.m_A.PremiumToken, global::C.F.DeviceId, DateTimeOffset.UtcNow, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apr()) : ((DateTimeOffset?)null));
			global::C.e.Changed += OnPlanChanged;
			global::b.Z.A();
			global::b.h.A(global::C.e.A(this.m_A.PetId) ? this.m_A.PetId : null);
			if (this.m_A.A() | this.m_A.a())
			{
				P();
			}
			this.m_A.c(this.m_A.IslandNotch);
			this.m_A.E(this.m_A.IslandTopBar ?? true);
			this.m_A.A(this.m_A.DeviceBatteries, this.m_A.BatteryHidden);
			this.m_A.d(this.m_A.IslandYield);
			this.m_A.C(this.m_A.TopBarLyrics);
			this.m_A.e(this.m_A.IslandInCapture);
			this.m_A.A(this.m_A.IslandScale);
			this.m_A.b(this.m_A.IslandScreen);
			this.m_A.D(this.m_A.PetEnabled);
			this.m_A.A(this.m_A.IncenseEnabled, R());
			this.m_A.F(this.m_A.PetRoamEnabled);
			this.m_A.f(this.m_A.PetMusicEnabled);
			if (global::b.D.A(this.m_A))
			{
				P();
			}
			this.m_A.D(this.m_A.MusicTheme);
			this.m_A.E(this.m_A.IslandSkin);
			this.m_A.d(this.m_A.MusicThemeColors);
			this.m_A.A(this.m_A.ClipboardFolders);
			this.m_A.g(this.m_A.QuickPasteEnabled);
			this.m_A.G(this.m_A.LanReceiveEnabled);
			this.m_A.h();
			if (this.m_A.ClipboardIslandEnabled)
			{
				this.m_A.D();
			}
			if (this.m_A.MusicIslandEnabled)
			{
				await this.m_A.e();
			}
			if (this.m_A.ClaudeIslandEnabled)
			{
				this.m_B = this.m_A.F(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm()) ?? this.m_B;
			}
			if (this.m_A.AntigravityIslandEnabled)
			{
				this.m_B = this.m_A.F(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()) ?? this.m_B;
			}
			if (this.m_A.CodexIslandEnabled)
			{
				this.m_B = this.m_A.F(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()) ?? this.m_B;
			}
			this.m_A.A();
			q();
			if (global::C.H.A)
			{
				try
				{
					await this.m_A.InitializeAsync(CancellationToken.None);
				}
				catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException) ? 1 : 0) != 0)
				{
					this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aki(), ex);
				}
			}
			q();
			o(P_0);
			J();
			if (this.m_A != null)
			{
				A(e(this.m_A.SignedInEmail()));
				this.m_A?.A(this.m_A.Email != null);
				H();
			}
			if (this.m_A.Email == null && this.m_A.Garden.Tied)
			{
				this.m_A.Garden.b();
			}
		}

		public async Task f()
		{
			if (this.m_A == null || this.m_A == null || this.m_A != null)
			{
				return;
			}
			using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			this.m_A = cancellationTokenSource;
			global::c.k obj = this;
			global::A.M obj2 = this.m_A.A();
			obj2.SigningIn = true;
			obj2.Error = null;
			obj.A(obj2);
			try
			{
				string googleIdToken = await this.m_A.SignInAsync(global::a.A.Account_BrowserDone, cancellationTokenSource.Token);
				string email = await this.m_A.SignInWithGoogleAsync(googleIdToken, cancellationTokenSource.Token);
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTp());
				A(e(email));
				this.m_A?.A(true);
				l();
				await H();
			}
			catch (OperationCanceledException)
			{
				global::c.k obj3 = this;
				global::A.M obj4 = this.m_A.A();
				obj4.SigningIn = false;
				obj3.A(obj4);
			}
			catch (ShareException exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTQ(), exception);
				global::c.k obj5 = this;
				global::A.M obj6 = this.m_A.A();
				obj6.SigningIn = false;
				obj6.Error = global::a.A.Account_SignInFailed;
				obj5.A(obj6);
			}
			catch (SocketException exception2)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTq(), exception2);
				global::c.k obj7 = this;
				global::A.M obj8 = this.m_A.A();
				obj8.SigningIn = false;
				obj8.Error = global::a.A.Account_SignInFailed;
				obj7.A(obj8);
			}
			finally
			{
				this.m_A = null;
			}
		}

		public void G()
		{
			this.m_A?.Cancel();
		}

		public async Task g()
		{
			if (this.m_A != null)
			{
				await this.m_A.SignOutAsync();
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTR());
				this.m_A = null;
				A(new global::A.M());
				this.m_A?.A(false);
				this.m_A.Garden.b();
				F(null);
				await this.m_A.SendPremiumAsync(null, CancellationToken.None);
			}
		}

		public async Task H()
		{
			if (this.m_A == null || this.m_A.Email == null || this.m_A.Busy)
			{
				return;
			}
			global::c.k obj = this;
			global::A.M obj2 = this.m_A.A();
			obj2.Busy = true;
			obj2.Error = null;
			obj.A(obj2);
			string text = (global::C.H.A ? this.m_a : null);
			try
			{
				AccountStatus accountStatus = await this.m_A.GetAccountAsync(global::C.F.DeviceId, CancellationToken.None);
				if (!accountStatus.SignedIn)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTO());
					this.m_A = null;
					A(new global::A.M());
					this.m_A?.A(false);
					this.m_A.Garden.b();
					F(null);
				}
				else
				{
					this.m_A?.A(accountStatus);
					A(new global::A.M(accountStatus.Email ?? this.m_A.Email, accountStatus.Premium, accountStatus.PeriodEnd, Busy: false, SigningIn: false, null, accountStatus.Avatar, accountStatus.Name, accountStatus.Uid));
					F(accountStatus.Premium ? accountStatus.DeviceToken : null);
					if (text != null)
					{
						AccountStatus accountStatus2 = ((!accountStatus.Premium) ? null : (await this.m_A.GetAccountAsync(text, CancellationToken.None)));
						AccountStatus accountStatus3 = accountStatus2;
						global::c.k obj3 = this;
						string text2 = accountStatus3?.DeviceToken;
						obj3.m_A = ((text2 != null) ? new(string, string, DateTimeOffset)?((text, text2, accountStatus3.DeviceTokenExpiresAt ?? DateTimeOffset.UtcNow.AddDays(1.0))) : (((string, string, DateTimeOffset)?)null));
					}
				}
				if (text != null)
				{
					await this.m_A.SendPremiumAsync(this.m_A?.Token, CancellationToken.None);
				}
			}
			catch (ShareException exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTo(), exception);
				global::c.k obj4 = this;
				global::A.M obj5 = this.m_A.A();
				obj5.Busy = false;
				obj5.Error = global::a.A.Account_RefreshFailed;
				obj4.A(obj5);
			}
		}

		private async Task OnPhoneReadyAsync(string deviceId)
		{
			this.m_a = deviceId;
			if (this.m_A == null)
			{
				return;
			}
			if (this.m_A.Email == null)
			{
				await this.m_A.SendPremiumAsync(null, CancellationToken.None);
				return;
			}
			(string, string, DateTimeOffset)? tuple = this.m_A;
			if (tuple.HasValue)
			{
				(string, string, DateTimeOffset) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 == deviceId && valueOrDefault.Item3 - DateTimeOffset.UtcNow > TimeSpan.FromDays(1))
				{
					await this.m_A.SendPremiumAsync(valueOrDefault.Item2, CancellationToken.None);
					return;
				}
			}
			await H();
		}

		private global::A.M e(string? email)
		{
			return global::b.X.A(this.m_A.AccountProfile, email, global::C.e.IsPremium);
		}

		private void A(global::A.M P_0)
		{
			bool num = this.m_A.Email == null != (P_0.Email == null);
			this.m_A = P_0;
			if (num)
			{
				q();
			}
			global::b.X x = global::b.X.A(P_0, this.m_A.AccountProfile);
			if (x != this.m_A.AccountProfile)
			{
				this.m_A.AccountProfile = x;
				P();
			}
			this.m_A?.a(P_0);
			this.m_A.a(MainWindow.A(P_0));
		}

		public async Task E(string? avatar)
		{
			if (this.m_A == null || this.m_A.Email == null)
			{
				return;
			}
			string avatar2 = this.m_A.Avatar;
			global::c.k obj = this;
			global::A.M obj2 = this.m_A.A();
			obj2.Avatar = avatar;
			obj2.Error = null;
			obj.A(obj2);
			try
			{
				await this.m_A.SetAvatarAsync(avatar, CancellationToken.None);
				this.m_A?.B(MainWindow.A(this.m_A));
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTP(), ex);
				global::A.M m = A(this.m_A, avatar, avatar2, global::a.A.Account_AvatarFailed);
				if ((object)m != null)
				{
					A(m);
				}
			}
		}

		public async Task<AvatarUpload> A(byte[] P_0)
		{
			if (this.m_A == null || this.m_A.Email == null)
			{
				return AvatarUpload.Offline;
			}
			try
			{
				string avatar = await this.m_A.UploadAvatarAsync(P_0, CancellationToken.None);
				global::c.k obj = this;
				global::A.M obj2 = this.m_A.A();
				obj2.Avatar = avatar;
				obj2.Error = null;
				obj.A(obj2);
				this.m_A?.B(MainWindow.A(this.m_A));
				return AvatarUpload.Saved;
			}
			catch (FriendsException ex)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTr(), ex);
				string error = ex.Error;
				return (error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTS()) ? AvatarUpload.NeedsPremium : ((error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTs()) ? AvatarUpload.DailyLimit : ((!(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTT()) && !(error == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQw())) ? AvatarUpload.Offline : AvatarUpload.Refused));
			}
			catch (ShareException exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTt(), exception);
				return AvatarUpload.Offline;
			}
		}

		internal static global::A.M? A(global::A.M now, string? P_1, string? P_2, string error)
		{
			if (now.Email == null || !(now.Avatar == P_1))
			{
				return null;
			}
			global::A.M obj = now.A();
			obj.Avatar = P_2;
			obj.Error = error;
			return obj;
		}

		private void F(string? P_0)
		{
			if (this.m_A.PremiumToken != P_0)
			{
				this.m_A.PremiumToken = P_0;
				P();
			}
			global::C.e.A(global::C.F.A(P_0, global::C.F.DeviceId, DateTimeOffset.UtcNow, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apr()));
		}

		private void OnPlanChanged()
		{
			global::b.h.A(global::C.e.A(this.m_A.PetId) ? this.m_A.PetId : null);
			this.m_A.a();
			this.m_A.E(this.m_A.IslandSkin);
			q();
		}

		private void OnFriendsMessage(FriendsMessage message)
		{
			global::C.S A = this.m_A.State;
			if (!(message is StickerReceived stickerReceived))
			{
				if (!(message is NudgeReceived nudgeReceived))
				{
					if (!(message is FriendFileOffer friendFileOffer))
					{
						if (!(message is PhoneInboxReady phoneInboxReady))
						{
							if (message is FriendsHello friendsHello)
							{
								friendsHello.Files.ToList().ForEach(delegate(FriendFileOffer P_0)
								{
									this.A(A, P_0);
								});
								foreach (var (text2, readOnlyList2) in friendsHello.Pending)
								{
									if (readOnlyList2.Count > 0 && !A.a(text2))
									{
										this.m_A.A(global::c.k.A(A, text2), readOnlyList2[readOnlyList2.Count - 1].Pet, readOnlyList2[readOnlyList2.Count - 1].Face, readOnlyList2.Count);
									}
								}
								{
									foreach (NudgeReceived item in from P_0 in friendsHello.Nudges ?? Array.Empty<NudgeReceived>()
										where !A.a(P_0.From)
										group P_0 by P_0.From into P_0
										select P_0.Last())
									{
										this.m_A.A(global::c.k.A(A, item.From), item.Pet);
									}
									return;
								}
							}
							if (!(message is FriendRemoved friendRemoved))
							{
								if (!(message is Delivered) && !(message is FriendsError))
								{
									if (!(message is CommentsLoaded) && !(message is CommentAdded) && !(message is CommentRemoved) && !(message is CommentRefused))
									{
										if (!(message is GardenVisit gardenVisit))
										{
											if (!(message is NudgeResult message2))
											{
												if (message is PhotoCodeProgress progress)
												{
													this.m_A.OnPhotoCode(progress);
												}
											}
											else
											{
												this.m_A.OnNudgeAnswer(message2);
											}
										}
										else
										{
											this.m_A.A(gardenVisit);
										}
									}
									else
									{
										this.m_A.OnComments(message);
									}
								}
								else
								{
									this.m_A.OnFriendsAnswer(message);
									this.m_A.OnNudgeAnswer(message);
								}
							}
							else
							{
								this.m_A.A(friendRemoved.Uid);
							}
						}
						else if (phoneInboxReady.Device == global::C.F.DeviceId)
						{
							this.m_A.G(phoneInboxReady.Id);
						}
					}
					else
					{
						this.A(A, friendFileOffer);
					}
				}
				else if (!A.a(nudgeReceived.From))
				{
					this.m_A.A(global::c.k.A(A, nudgeReceived.From), nudgeReceived.Pet);
				}
			}
			else if (!A.a(stickerReceived.From))
			{
				this.m_A.A(global::c.k.A(A, stickerReceived.From), stickerReceived.Sticker.Pet, stickerReceived.Sticker.Face);
			}
		}

		private async Task i()
		{
			try
			{
				FriendInvite friendInvite = await this.m_A.e(null);
				this.m_A.A(global::c.a.A(friendInvite.Url.AbsoluteUri));
			}
			catch (Exception ex) when (((ex is FriendsException || ex is ShareException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTm(), ex);
				this.m_A.A(false);
			}
		}

		private void A(global::C.S P_0, FriendFileOffer P_1)
		{
			if (P_0.a(P_1.From) || P_1.ExpiresAt <= DateTimeOffset.UtcNow || this.m_A == null)
			{
				return;
			}
			global::b.M m = A(P_0, P_1.From);
			if (P_1.IsText)
			{
				A(this.m_A, P_1, m);
				return;
			}
			this.m_A.A(FriendFileReceiver.Offer(this.m_A, P_1, m.Name, m.Avatar, (string text) => global::A.o.A(global::A.o.A(), text), this.m_A));
		}

		private async Task A(ShareClient P_0, FriendFileOffer P_1, global::b.M P_2)
		{
			LanFileOffer A = await FriendFileReceiver.OfferTextAsync(P_0, P_1, P_2.Name, P_2.Avatar, this.m_A);
			if (A != null)
			{
				OnUi(delegate
				{
					this.m_A.A(A);
				});
			}
		}

		private static global::b.M A(global::C.S P_0, string P_1)
		{
			FriendInfo friendInfo = P_0.List.FirstOrDefault((FriendInfo friendInfo2) => friendInfo2.Uid == P_1);
			if ((object)friendInfo == null)
			{
				return new global::b.M(P_1, global::a.A.Friends_Unnamed, null, null);
			}
			return new global::b.M(P_1, friendInfo.Name ?? global::a.A.Friends_Unnamed, friendInfo.Avatar, (friendInfo.Video && friendInfo.HasStatus) ? global::a.A.Video_Posted : ((friendInfo.Photo && friendInfo.HasStatus) ? global::a.A.Photo_Posted : friendInfo.Status));
		}

		public Task C()
		{
			return n(false);
		}

		public async Task c()
		{
			if (!this.m_A.Busy)
			{
				string A = this.m_A.Result?.LatestVersion ?? this.m_b;
				this.m_b = A;
				global::c.k obj = this;
				global::C.I obj2 = this.m_A.A();
				obj2.Busy = true;
				obj2.Progress = 0;
				obj.A(obj2);
				this.m_A.A(A, 0);
				M CS_0024_003C_003E8__locals0;
				if (await this.m_A.A(delegate(int P_0)
				{
					m m = new m();
					m.A = CS_0024_003C_003E8__locals0;
					m.A = P_0;
					OnUi(m.A);
				}, L))
				{
					await O(true);
					return;
				}
				this.A(new global::C.I(Busy: false, new global::C.h(UpdateOutcome.InstallFailed)));
				this.m_A.A(A, null, true);
			}
		}

		private async Task J()
		{
			using PeriodicTimer periodicTimer = new PeriodicTimer(global::c.k.m_B);
			await n(true);
			while (true)
			{
				bool flag = !this.m_a;
				if (flag)
				{
					flag = await periodicTimer.WaitForNextTickAsync();
				}
				if (!flag)
				{
					break;
				}
				await n(true);
				await H();
			}
		}

		private async Task n(bool P_0)
		{
			if (!this.m_A.Busy && !this.m_a)
			{
				global::c.k obj = this;
				global::C.I obj2 = this.m_A.A();
				obj2.Busy = true;
				obj.A(obj2);
				global::C.h h = await this.m_A.A();
				A(new global::C.I(Busy: false, h));
				string text = (((object)h != null && h.Outcome == UpdateOutcome.Available) ? h.LatestVersion : null);
				this.m_A.a(text);
				if (h.Outcome != UpdateOutcome.Failed)
				{
					this.m_b = text ?? this.m_b;
					this.m_A.A(text, null, false);
				}
				if (P_0 && text != null && !this.m_a && !this.m_A.B())
				{
					this.m_A.B(text);
				}
			}
		}

		private void A(global::C.I P_0)
		{
			this.m_A = P_0;
			this.m_A?.A(P_0);
		}

		private MainWindow j()
		{
			MainWindow A = (this.m_A = new MainWindow(this));
			System.Windows.Application.Current.MainWindow = A;
			A.A(MobileStores);
			A.A(this.m_A.Garden, this.m_A.b, this.m_A.C);
			A.A(this.m_A.Batteries);
			A.D(this.m_A != null);
			global::J.p p = this.m_A;
			if (p != null)
			{
				A.A(p);
			}
			global::a.d d2 = this.m_A;
			if (d2 != null)
			{
				A.A(d2);
			}
			A.c(global::C.g.A(this.m_A.Theme));
			A.a(this.m_A);
			A.A(this.m_A);
			q();
			DispatcherTimer A2 = new DispatcherTimer
			{
				Interval = global::c.k.m_b
			};
			A2.Tick += delegate
			{
				K();
			};
			A.IsVisibleChanged += delegate
			{
				A2.IsEnabled = !A.IsVisible;
			};
			A.Closed += delegate
			{
				A2.Stop();
			};
			A.StateChanged += delegate
			{
				if (A.WindowState == WindowState.Minimized)
				{
					k();
				}
			};
			A2.Start();
			return A;
		}

		private void K()
		{
			if (!this.m_a && this.m_A == null)
			{
				MainWindow mainWindow = this.m_A;
				if (mainWindow != null && mainWindow.CanRelease)
				{
					this.m_A = mainWindow.CurrentPage;
					this.m_A = null;
					mainWindow.y();
					global::C.P.A();
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apS());
					k();
				}
			}
		}

		private void k()
		{
			global::b.z.A(delegate
			{
				MainWindow mainWindow = this.m_A;
				return (mainWindow == null || !mainWindow.IsVisible || mainWindow.WindowState == WindowState.Minimized) && !this.m_A.IsOpen && !this.m_A.IsBusy && !this.m_A.IsOpen;
			});
		}

		private Task<bool> L()
		{
			return this.m_A?.z() ?? Task.FromResult(result: true);
		}

		public void l()
		{
			OnUi(delegate
			{
				if (this.m_A == null)
				{
					j().CurrentPage = this.m_A;
				}
				Window.Y();
			});
		}

		public void f(string P_0)
		{
			OnUi(delegate
			{
				Window.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), new global::A.f<string>(P_0));
			});
		}

		public async Task A()
		{
			this.m_B = null;
			this.m_A = true;
			q();
			try
			{
				await this.m_A.StartPairingAsync(CancellationToken.None);
			}
			catch (LanUnavailableException exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akt(), exception);
				this.m_B = global::a.A.Pairing_LanUnavailable;
			}
			finally
			{
				this.m_A = false;
				q();
			}
		}

		public async Task B()
		{
			this.m_B = null;
			await this.m_A.CancelPairingAsync(CancellationToken.None);
			q();
		}

		public async Task b()
		{
			this.m_B = null;
			this.m_A = true;
			q();
			try
			{
				await this.m_A.UnpairAsync(CancellationToken.None);
			}
			finally
			{
				this.m_A = false;
				q();
			}
		}

		public void A(bool P_0)
		{
			try
			{
				this.m_A.A(P_0);
				this.m_A.Info(P_0 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akN() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akn());
			}
			catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akO(), ex);
			}
			q();
		}

		public async Task c(bool P_0)
		{
			string text = ((!P_0) ? (await this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm(), true)) : this.m_A.F(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm()));
			this.m_B = text;
			this.m_A.ClaudeIslandEnabled = this.m_A.e(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm());
			P();
			q();
		}

		public async Task d(bool P_0)
		{
			string text = ((!P_0) ? (await this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC(), true)) : this.m_A.F(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()));
			this.m_B = text;
			this.m_A.AntigravityIslandEnabled = this.m_A.e(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC());
			P();
			q();
		}

		public async Task D(bool P_0)
		{
			string text = ((!P_0) ? (await this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb(), true)) : this.m_A.F(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()));
			this.m_B = text;
			if (P_0 && this.m_B == null)
			{
				this.m_B = global::a.A.Island_Codex_TrustHint;
			}
			this.m_A.CodexIslandEnabled = this.m_A.e(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb());
			P();
			q();
		}

		public void D()
		{
			try
			{
				Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aps())
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akR(), ex);
				this.m_B = global::a.A.Island_Codex_TrustHint;
				q();
			}
		}

		public async Task C(bool P_0)
		{
			if (!P_0)
			{
				await this.m_A.f();
			}
			else
			{
				await this.m_A.e();
			}
			this.m_A.MusicIslandEnabled = this.m_A.IsMusicRunning;
			P();
			q();
		}

		public void a(string P_0)
		{
			if (global::C.e.A(P_0))
			{
				global::b.h.A(P_0);
				this.m_A.PetId = global::b.h.Current.Skin.Id;
				P();
			}
			q();
		}

		public void B(string P_0)
		{
			global::b.c c2 = global::b.D.A(P_0);
			if ((object)c2 != null)
			{
				this.m_A.MusicTheme = c2.Id;
				this.m_A.D(c2.Id);
				P();
			}
			q();
		}

		public void C(string P_0)
		{
			if ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afL() || P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.br()) ? true : false)
			{
				this.m_A.MusicThemeColors = P_0;
				this.m_A.d(P_0);
				P();
			}
			q();
		}

		public void b(string P_0)
		{
			if (global::B.W.a(P_0, global::C.e.IsPremium))
			{
				this.m_A.IslandSkin = P_0;
				this.m_A.E(P_0);
				P();
			}
			q();
		}

		public void e(bool P_0)
		{
			this.m_A.PetRoamEnabled = P_0;
			this.m_A.F(P_0);
			P();
			q();
		}

		public void F(bool P_0)
		{
			this.m_A.PetMusicEnabled = P_0;
			this.m_A.f(P_0);
			P();
			q();
		}

		public void E(bool P_0)
		{
			this.m_A.PetEnabled = P_0;
			this.m_A.D(P_0);
			P();
			q();
		}

		public void H(bool P_0)
		{
			this.m_A.ScreenshotEnabled = P_0;
			P();
			this.m_B = null;
			this.m_A.b(P_0);
			N();
			q();
		}

		public void A(global::A.z P_0)
		{
			this.m_A.ScreenshotShortcut = P_0;
			P();
			this.m_B = null;
			N();
			q();
		}

		public void d()
		{
			A(this.m_A);
			a(global::c.k.m_a);
		}

		private void A(object P_0)
		{
			MainWindow mainWindow = this.m_A;
			this.m_A = ((mainWindow != null && mainWindow.IsVisible) ? P_0 : null);
			this.m_A?.Hide();
		}

		private void a(object P_0)
		{
			k();
			if (this.m_A == P_0 && !this.m_a)
			{
				this.m_A = null;
				Window.Show();
				if (Window.WindowState != WindowState.Minimized)
				{
					Window.Activate();
				}
			}
		}

		public void h(bool P_0)
		{
			this.m_A.RecordingEnabled = P_0;
			P();
			this.m_B = null;
			M();
			q();
		}

		public void a(global::A.z P_0)
		{
			this.m_A.RecordingShortcut = P_0;
			P();
			this.m_B = null;
			M();
			q();
		}

		public void A(RecordingArea P_0)
		{
			this.m_A.RecordingArea = P_0;
			P();
			q();
		}

		public void A(bool P_0, string? P_1)
		{
			this.m_A.RecordingMicrophone = P_0;
			this.m_A.RecordingMicrophoneDevice = P_1 ?? this.m_A.RecordingMicrophoneDevice;
			P();
			q();
		}

		public void a(bool P_0, string? P_1)
		{
			this.m_A.RecordingSystemAudio = P_0;
			this.m_A.RecordingSpeakerDevice = P_1 ?? this.m_A.RecordingSpeakerDevice;
			P();
			q();
		}

		private void A(global::a.h P_0)
		{
			this.m_A.RecordingArea = P_0.Area;
			this.m_A.RecordingCursorHighlight = P_0.HighlightCursor;
			this.m_A.RecordingMicrophone = P_0.Microphone;
			this.m_A.RecordingMicrophoneDevice = P_0.MicrophoneDevice;
			this.m_A.RecordingSystemAudio = P_0.SystemAudio;
			this.m_A.RecordingSpeakerDevice = P_0.SpeakerDevice;
			P();
			q();
		}

		public void A(int P_0)
		{
			this.m_A.RecordingFps = P_0;
			P();
			q();
		}

		public void I(bool P_0)
		{
			this.m_A.RecordingCursor = P_0;
			P();
			q();
			this.m_A.b();
		}

		public void i(bool P_0)
		{
			this.m_A.RecordingCursorHighlight = P_0;
			P();
			q();
			this.m_A.b();
		}

		public void E()
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
			{
				Description = global::a.A.Rec_FolderPickTitle,
				UseDescriptionForTitle = true,
				InitialDirectory = (Directory.Exists(RecordingFolder) ? RecordingFolder : Environment.GetFolderPath(Environment.SpecialFolder.MyVideos))
			};
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				this.m_A.RecordingFolder = folderBrowserDialog.SelectedPath;
				P();
				q();
			}
		}

		public void e()
		{
			try
			{
				Directory.CreateDirectory(RecordingFolder);
				Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dc(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx() + RecordingFolder + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx())
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is Win32Exception) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLQ(), ex);
			}
		}

		public void F()
		{
			A(this.m_A);
			A(global::c.k.m_a);
		}

		private async Task A(TimeSpan P_0)
		{
			await Task.Delay(P_0);
			if (!this.m_a)
			{
				this.m_A.a();
				if (this.m_A.Phase == RecordingPhase.None)
				{
					a(this.m_A);
				}
			}
		}

		private void M()
		{
			this.m_A.B(this.m_A.RecordingEnabled);
			if (!this.m_A.A(this.m_A.RecordingEnabled, this.m_A.RecordingShortcut))
			{
				this.m_B = global::a.A.A(global::a.A.Rec_HotkeyFailed, this.m_A.RecordingShortcut.Label);
			}
			m();
		}

		private void m()
		{
			this.m_A.A(this.m_A.ScreenshotShortcut.Label, this.m_A.RecordingShortcut.Label);
		}

		private async Task a(TimeSpan P_0)
		{
			await Task.Delay(P_0);
			if (!this.m_a && !this.m_A.B())
			{
				a(this.m_A);
			}
		}

		private void N()
		{
			if (!this.m_A.A(this.m_A.ScreenshotEnabled, this.m_A.ScreenshotShortcut))
			{
				this.m_B = global::a.A.A(global::a.A.Screenshot_HotkeyFailed, this.m_A.ScreenshotShortcut.Label);
			}
			m();
		}

		public void f(bool P_0)
		{
			if (P_0)
			{
				this.m_A.D();
			}
			else
			{
				this.m_A.d();
			}
			this.m_A.ClipboardIslandEnabled = this.m_A.IsClipboardRunning;
			P();
			q();
		}

		public void G(bool P_0)
		{
			this.m_A.QuickPasteEnabled = P_0;
			this.m_A.g(P_0);
			P();
			q();
		}

		public void g(bool P_0)
		{
			this.m_A.LanReceiveEnabled = P_0;
			this.m_A.G(P_0);
			P();
			q();
		}

		public void c(string P_0)
		{
			P_0 = P_0.Trim();
			this.m_B = B(P_0, null) ?? ((this.m_A.ClipboardFolders.Count >= 20) ? global::a.A.A(global::a.A.Folders_ErrorLimit, 20) : null);
			if (this.m_B == null)
			{
				this.m_A.ClipboardFolders.Add(new global::C.X(Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS()), P_0));
				O();
			}
			q();
		}

		public void a(string P_0, string P_1)
		{
			P_1 = P_1.Trim();
			int num = this.m_A.ClipboardFolders.FindIndex((global::C.X x) => x.Id == P_0);
			if (num >= 0)
			{
				this.m_B = B(P_1, P_0);
				if (this.m_B == null)
				{
					List<global::C.X> clipboardFolders = this.m_A.ClipboardFolders;
					global::C.X obj = this.m_A.ClipboardFolders[num].A();
					obj.Name = P_1;
					clipboardFolders[num] = obj;
					O();
				}
				q();
			}
		}

		public void D(string P_0)
		{
			this.m_B = null;
			if (this.m_A.ClipboardFolders.RemoveAll((global::C.X x) => x.Id == P_0) > 0)
			{
				O();
			}
			q();
		}

		private string? B(string name, string? P_1)
		{
			if (name.Length == 0)
			{
				return global::a.A.Folders_ErrorEmpty;
			}
			if (!this.m_A.ClipboardFolders.Any((global::C.X x) => x.Id != P_1 && string.Equals(x.Name, name, StringComparison.CurrentCultureIgnoreCase)))
			{
				return null;
			}
			return global::a.A.A(global::a.A.Folders_ErrorDuplicate, name);
		}

		private void n()
		{
			string text = this.m_B;
			if (text != null)
			{
				this.m_A.c(text);
			}
		}

		private void O()
		{
			this.m_A.A(this.m_A.ClipboardFolders);
			P();
		}

		public void A(LanguagePreference P_0)
		{
			this.m_A.Language = P_0;
			P();
			global::C.A.A(P_0);
			this.m_A?.aB();
			this.m_A.a();
			this.m_A.a();
			this.m_B = null;
			q();
		}

		public void A(ThemePreference P_0)
		{
			this.m_A.Theme = P_0;
			P();
			o();
			q();
		}

		public void j(bool P_0)
		{
			this.m_A.IncenseEnabled = P_0;
			P();
			this.m_A.A(P_0, R());
			q();
		}

		public void J(bool P_0)
		{
			this.m_A.IslandLight = P_0;
			P();
			o();
			q();
		}

		public void K(bool P_0)
		{
			this.m_A.IslandNotch = P_0;
			this.m_A.c(P_0);
			P();
			q();
		}

		public void k(bool P_0)
		{
			this.m_A.DeviceBatteries = P_0;
			this.m_A.A(P_0, this.m_A.BatteryHidden);
			P();
			q();
		}

		public void A(string P_0, bool P_1)
		{
			this.m_A.BatteryHidden.Remove(P_0);
			if (!P_1)
			{
				this.m_A.BatteryHidden.Add(P_0);
			}
			this.m_A.A(this.m_A.DeviceBatteries, this.m_A.BatteryHidden);
			P();
			q();
		}

		public void d(string? P_0)
		{
			this.m_A.IslandScreen = P_0;
			this.m_A.b(P_0);
			P();
			q();
		}

		public void L(bool P_0)
		{
			this.m_A.IslandYield = P_0;
			this.m_A.d(P_0);
			P();
			q();
		}

		public void l(bool P_0)
		{
			this.m_A.IslandTopBar = P_0;
			this.m_A.E(P_0);
			P();
			q();
		}

		public void M(bool P_0)
		{
			this.m_A.TopBarLyrics = P_0;
			this.m_A.C(P_0);
			P();
			q();
		}

		public void m(bool P_0)
		{
			this.m_A.IslandInCapture = P_0;
			this.m_A.e(P_0);
			P();
			q();
		}

		public void a(int P_0)
		{
			this.m_A.IslandScale = P_0;
			this.m_A.A(P_0);
			P();
			q();
		}

		private void o()
		{
			bool flag = global::C.g.A(this.m_A.Theme);
			global::C.g.A(System.Windows.Application.Current.Resources, flag, !this.m_A.IslandLight);
			this.m_A?.c(flag);
		}

		private void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
		{
			bool flag = this.m_A.Theme == ThemePreference.System;
			if (flag)
			{
				UserPreferenceCategory category = e.Category;
				bool flag2 = ((category == UserPreferenceCategory.Color || category == UserPreferenceCategory.General) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				OnUi(delegate
				{
					o();
					q();
				});
			}
		}

		public void a(bool P_0)
		{
			this.m_A.NotificationsEnabled = P_0;
			P();
			q();
		}

		public void B(bool P_0)
		{
			this.m_B = null;
			try
			{
				this.m_A.A(P_0);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				this.m_B = global::a.A.CrashReporting_SaveFailed;
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akK(), ex);
			}
			this.m_A.CrashReportingEnabled = this.m_A.PreferenceEnabled;
			P();
			q();
		}

		public void b(bool P_0)
		{
			this.m_B = null;
			try
			{
				this.m_A.a(P_0);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				this.m_B = global::a.A.UsageTracking_SaveFailed;
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akk(), ex);
			}
			this.m_A.UsageTrackingEnabled = this.m_A.UsageEnabled;
			P();
			q();
		}

		public Task<bool> A(string P_0, IReadOnlyList<Uri> P_1)
		{
			return this.m_A.A(P_0, P_1);
		}

		public Task<Uri> A(byte[] P_0, string P_1)
		{
			return this.m_A?.UploadAsync(P_0, P_1, CancellationToken.None) ?? Task.FromException<Uri>(new ShareException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apT()));
		}

		private void P()
		{
			try
			{
				this.m_A.a(this.m_A);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akj(), ex);
			}
		}

		public async void h()
		{
			await O(false);
		}

		private async Task O(bool P_0)
		{
			if (this.m_a)
			{
				return;
			}
			this.m_a = true;
			bool flag = !P_0;
			if (flag)
			{
				flag = !(await L());
			}
			if (flag)
			{
				this.m_a = false;
				return;
			}
			SystemEvents.PowerModeChanged -= OnPowerModeChanged;
			SystemEvents.SessionSwitch -= OnSessionSwitch;
			SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
			this.m_A.Dispose();
			NetworkChange.NetworkAvailabilityChanged -= OnNetworkAvailabilityChanged;
			try
			{
				global::B.K k2 = this.m_A;
				if (k2 != null)
				{
					await k2.B();
				}
				this.m_A.Dispose();
				await this.m_A.DisposeAsync();
				await this.m_A.DisposeAsync();
				this.m_A?.Dispose();
				await this.m_A.DisposeAsync();
			}
			catch (Exception exception)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akJ(), exception);
			}
			try
			{
				MainWindow mainWindow = this.m_A;
				if (mainWindow != null)
				{
					await mainWindow.Z();
				}
			}
			catch (Exception exception2)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTN(), exception2);
			}
			this.m_A.Dispose();
			this.m_A?.y();
			this.m_A();
		}

		private void o(bool P_0)
		{
			Action action = (P_0 ? null : ((Action)delegate
			{
				if (!this.m_a)
				{
					l();
				}
			}));
			try
			{
				string environmentVariable = Environment.GetEnvironmentVariable(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apt());
				if (this.m_a)
				{
					return;
				}
				IReadOnlyList<global::C.B> readOnlyList = global::C.C.A();
				global::C.b b2 = ((environmentVariable == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAs()) ? new global::C.b.A() : ((environmentVariable == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apU()) ? new global::C.b.a() : ((!(environmentVariable == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apu())) ? global::C.C.A(this.m_A.IntroSeen, this.m_A.LastSeenVersion, global::C.H.Version, readOnlyList) : global::C.C.A(true, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apV(), new Version(999, 0, 0), readOnlyList))));
				global::C.b b3 = b2;
				string text = global::C.H.Version.ToString(3);
				if (environmentVariable == null && (!this.m_A.IntroSeen || this.m_A.LastSeenVersion != text))
				{
					this.m_A.IntroSeen = true;
					this.m_A.LastSeenVersion = text;
					P();
				}
				action = global::C.C.A(b3, P_0, delegate
				{
					if (!this.m_a)
					{
						l();
					}
				});
				bool flag = global::C.g.A(this.m_A.Theme);
				if (!(b3 is global::C.b.a))
				{
					if (b3 is global::C.b.B b4)
					{
						this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apW());
						A(OnboardingWindow.A(b4, flag, MobileStores), action);
					}
				}
				else
				{
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apv());
					A(OnboardingWindow.A(flag), action);
				}
				action = null;
			}
			catch (Exception ex) when (((ex is IOException || ex is InvalidOperationException || ex is UnauthorizedAccessException || ex is XamlParseException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apw(), ex);
			}
			finally
			{
				action?.Invoke();
			}
		}

		public void a()
		{
			OnUi(delegate
			{
				A(OnboardingWindow.A(global::C.g.A(this.m_A.Theme)));
			});
		}

		private void A(OnboardingWindow P_0, Action? onClosed = null)
		{
			this.m_A?.Close();
			this.m_A = P_0;
			P_0.Closed += delegate
			{
				if (this.m_A == P_0)
				{
					this.m_A = null;
				}
				onClosed?.Invoke();
			};
			P_0.A(this.m_A.IslandScreen);
			P_0.Show();
			P_0.Activate();
		}

		private void p()
		{
			try
			{
				if (this.m_A.a(!this.m_A.AutostartDefaultApplied))
				{
					this.m_A.AutostartDefaultApplied = true;
					this.m_A.a(this.m_A);
					this.m_B = global::a.A.Autostart_EnabledByDefault;
					this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ako());
				}
			}
			catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akP(), ex);
			}
		}

		private async Task Q()
		{
			l();
			await A();
		}

		private void q()
		{
			if (this.m_a)
			{
				return;
			}
			CompanionSnapshot snapshot = this.m_A.Snapshot;
			bool flag = global::C.g.A(this.m_A.Theme);
			this.m_A.A(snapshot, global::C.e.IsPremium, flag);
			MainWindow mainWindow = this.m_A;
			if (mainWindow != null)
			{
				global::A.m m = new global::A.m(snapshot, this.m_B ?? A(snapshot), this.m_A.a(), this.m_A.NotificationsEnabled, this.m_A.IsMusicRunning, this.m_A.e(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afm()), this.m_A.e(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeb()), this.m_A.e(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeC()), this.m_A.PetEnabled, this.m_A.IsClipboardRunning, this.m_A.Theme, this.m_A.Language, this.m_A.ClipboardFolders.ToList(), this.m_A.ScreenshotEnabled, this.m_A.ScreenshotShortcut, this.m_A.RecordingEnabled, this.m_A.RecordingShortcut, this.m_A.RecordingArea, this.m_A.RecordingFps, this.m_A.RecordingCursor, RecordingFolder, this.m_A, this.m_A.PetRoamEnabled, this.m_A.PetMusicEnabled, global::b.h.Current.Skin.Id, this.m_A.CrashReportingEnabled, this.m_A.UsageTrackingEnabled == true, this.m_A.QuickPasteEnabled, this.m_A.LanReceiveEnabled, this.m_A.ClipboardFolders.ToDictionary((global::C.X P_0) => P_0.Id, (global::C.X P_0) => this.m_A.C(P_0.Id)), this.m_A.IslandLight, this.m_A.IslandNotch, this.m_A.IslandScale, this.m_A.RecordingMicrophone, this.m_A.RecordingMicrophoneDevice, this.m_A.RecordingSystemAudio, this.m_A.RecordingSpeakerDevice, this.m_A.RecordingCursorHighlight, this.m_A.IslandYield, this.m_A.IncenseEnabled, this.m_A.Email != null, this.m_A.IslandInCapture, this.m_A.MusicTheme, this.m_A.IslandScreen, this.m_A.IslandSkin, this.m_A.TopBarLyrics, this.m_A.MusicThemeColors, this.m_A.MusicThemeCoverTones, this.m_A, this.m_A.DeviceBatteries, this.m_A.BatteryHidden, this.m_A.IslandTopBar ?? true);
				mainWindow.A(global::C.e.IsPremium, flag);
				mainWindow.b(m);
			}
		}

		private static string G(string? folder)
		{
			if (string.IsNullOrEmpty(folder))
			{
				return string.Empty;
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			if (!folder.StartsWith(folderPath + System.IO.Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
			{
				return folder;
			}
			return folder.Substring(folderPath.Length + 1);
		}

		private static string? A(CompanionSnapshot P_0)
		{
			if ((object)P_0 != null)
			{
				switch (P_0.Mode)
				{
				case CompanionMode.Unpaired:
					switch (P_0.LastPairingFailure)
					{
					case PairingFailure.VerificationFailed:
						return global::a.A.Pairing_VerificationFailed;
					case PairingFailure.Expired:
						return global::a.A.Pairing_Expired;
					}
					if (P_0.Connection != ConnectionStatus.Revoked)
					{
						break;
					}
					return global::a.A.Paired_Revoked;
				case CompanionMode.Paired:
					if (!P_0.LastHandoffFailed)
					{
						break;
					}
					return global::a.A.Paired_LastFailed;
				}
			}
			return null;
		}

		private static Uri? R()
		{
			if (!Uri.TryCreate(global::C.H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apX(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apx()), UriKind.Absolute, out Uri result))
			{
				return null;
			}
			return result;
		}

		private static ShareClient? A(LocalFiles P_0)
		{
			Uri uri = R();
			if ((object)uri != null)
			{
				string text = global::C.H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apY(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apy());
				if (text != null && text.Length > 0)
				{
					return new ShareClient(new HttpClient
					{
						Timeout = Timeout.InfiniteTimeSpan
					}, uri, text, P_0, TimeProvider.System);
				}
			}
			return null;
		}

		private GoogleSignIn? r()
		{
			string text = global::C.H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apZ(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apz());
			if (text != null && text.Length > 0)
			{
				string text2 = global::C.H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQA(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQa());
				if (text2 != null && text2.Length > 0)
				{
					return new GoogleSignIn(new HttpClient(), text, text2, A);
				}
			}
			return null;
		}

		private void A(Uri P_0)
		{
			try
			{
				Process.Start(new ProcessStartInfo(P_0.AbsoluteUri)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQB(), ex);
			}
		}

		public void A(string P_0, string P_1)
		{
			b(P_0, P_1);
		}

		public void A(string P_0)
		{
			this.m_A.A(P_0, BreadcrumbLevel.Warning);
		}

		private void b(string P_0, string P_1)
		{
			if (this.m_A.NotificationsEnabled && !this.m_a)
			{
				this.m_A.A(P_0, P_1);
			}
		}

		private async Task A(global::a.d P_0, FriendsMessage P_1)
		{
			try
			{
				await P_0.A(P_1);
			}
			catch (Exception exception)
			{
				this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTn(), exception);
			}
		}

		private void S()
		{
			global::a.b obj = this.m_A;
			global::a.d d2 = this.m_A;
			obj.A(d2 != null && d2.Enabled && d2.Settings.KeepAwake && global::a.B.OnAc());
		}

		private void OnSessionSwitch(object? sender, SessionSwitchEventArgs e)
		{
			SessionSwitchReason reason = e.Reason;
			if ((uint)(reason - 7) > 1u)
			{
				return;
			}
			bool A = e.Reason == SessionSwitchReason.SessionLock;
			OnUi(delegate
			{
				this.m_A?.A(A);
				this.m_A?.B(A);
				if (!A)
				{
					this.m_A.F();
				}
			});
		}

		private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
		{
			if (e.Mode == PowerModes.StatusChange)
			{
				OnUi(S);
			}
			if (e.Mode == PowerModes.Resume)
			{
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akp());
				this.m_A.ForceReconnect();
				OnUi(delegate
				{
					this.m_A?.a();
					this.m_A.F();
				});
			}
			else if (e.Mode == PowerModes.Suspend)
			{
				OnUi(delegate
				{
					this.m_A?.B();
				});
			}
		}

		private void OnNetworkAvailabilityChanged(object? sender, NetworkAvailabilityEventArgs e)
		{
			if (e.IsAvailable)
			{
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akQ());
				this.m_A.ForceReconnect();
			}
		}

		private void OnUi(Action action)
		{
			if (this.m_A.CheckAccess())
			{
				action();
			}
			else
			{
				this.m_A.BeginInvoke(action);
			}
		}

		[CompilerGenerated]
		private void P(bool P_0)
		{
			this.m_A.a(P_0);
		}

		[CompilerGenerated]
		private void g(string P_0)
		{
			this.m_A.A(P_0);
		}

		[CompilerGenerated]
		private void C(string P_0, string P_1)
		{
			this.m_A.A(P_0, P_1);
		}

		[CompilerGenerated]
		private void H(string P_0)
		{
			this.m_A.b(P_0);
		}

		[CompilerGenerated]
		private void s()
		{
			OnUi(delegate
			{
				Window.h();
			});
		}

		[CompilerGenerated]
		private void T()
		{
			Window.h();
		}

		[CompilerGenerated]
		private void t()
		{
			OnUi(delegate
			{
				Window.H();
			});
		}

		[CompilerGenerated]
		private void U()
		{
			Window.H();
		}

		[CompilerGenerated]
		private void u()
		{
			OnUi(delegate
			{
				i();
			});
		}

		[CompilerGenerated]
		private void V()
		{
			i();
		}

		[CompilerGenerated]
		private void p(bool P_0)
		{
			this.m_A.a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQb(), P_0);
		}

		[CompilerGenerated]
		private void c(string P_0, string P_1)
		{
			this.m_A.a(P_0, P_1);
		}

		[CompilerGenerated]
		private void h(string P_0)
		{
			this.m_A.c(P_0);
		}

		[CompilerGenerated]
		private void v()
		{
			OnUi(this.m_A.C);
		}

		[CompilerGenerated]
		private void I(string P_0)
		{
			GardenVisit gardenVisit = this.m_A.A(P_0, DateTimeOffset.UtcNow);
			if ((object)gardenVisit != null)
			{
				this.m_A.A(gardenVisit);
			}
		}

		[CompilerGenerated]
		private void i(string P_0)
		{
			this.m_A.C(P_0);
		}

		[CompilerGenerated]
		private void A(RemoteApproval P_0)
		{
			OnUi(delegate
			{
				this.m_A.A(P_0);
			});
		}

		[CompilerGenerated]
		private void A(global::a.c P_0)
		{
			OnUi(delegate
			{
				this.m_A.A(P_0);
			});
		}

		[CompilerGenerated]
		private void A(global::a.D P_0)
		{
			OnUi(delegate
			{
				this.m_A.A(P_0);
			});
		}

		[CompilerGenerated]
		private void W()
		{
			OnUi(delegate
			{
				Window.s();
			});
		}

		[CompilerGenerated]
		private void w()
		{
			Window.s();
		}

		[CompilerGenerated]
		private string? X()
		{
			return this.m_A.ScreenshotFolder;
		}

		[CompilerGenerated]
		private void J(string P_0)
		{
			this.m_A.ScreenshotFolder = P_0;
			P();
		}

		[CompilerGenerated]
		private bool x()
		{
			return this.m_A.CaptureSignedIn;
		}

		[CompilerGenerated]
		private void Y()
		{
			OnUi(delegate
			{
				Window.H();
			});
		}

		[CompilerGenerated]
		private void y()
		{
			Window.H();
		}

		[CompilerGenerated]
		private void A(BitmapSource P_0, Action<BitmapSource> P_1)
		{
			this.m_A.A(P_0, P_1);
		}

		[CompilerGenerated]
		private void Z()
		{
			a(this.m_A);
		}

		[CompilerGenerated]
		private void A(int P_0, int P_1)
		{
			OnUi(delegate
			{
				global::B.U obj = this.m_A;
				string toast_Screenshot = global::a.A.Toast_Screenshot;
				IFormatProvider currentCulture = CultureInfo.CurrentCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 2, currentCulture);
				handler.AppendFormatted(P_0);
				handler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ET());
				handler.AppendFormatted(P_1);
				obj.A(ToastKind.Screenshot, toast_Screenshot, string.Create(currentCulture, ref handler));
			});
		}

		[CompilerGenerated]
		private global::a.h z()
		{
			return new global::a.h(this.m_A.RecordingArea, this.m_A.RecordingFps, this.m_A.RecordingCursor, RecordingFolder, this.m_A.RecordingMicrophone, this.m_A.RecordingMicrophoneDevice, this.m_A.RecordingSystemAudio, this.m_A.RecordingSpeakerDevice, this.m_A.RecordingCursorHighlight);
		}

		[CompilerGenerated]
		private void aA()
		{
			this.m_A.A(this.m_A.Phase == RecordingPhase.Recording);
			if (this.m_A.Phase == RecordingPhase.None)
			{
				a(this.m_A);
			}
		}

		[CompilerGenerated]
		private void j(string P_0)
		{
			OnUi(delegate
			{
				this.m_A.A(ToastKind.Recording, global::a.A.Toast_RecordingSaved, G(System.IO.Path.GetDirectoryName(P_0)));
			});
		}

		[CompilerGenerated]
		private void A(BitmapSource P_0)
		{
			OnUi(delegate
			{
				this.m_A = P_0;
				string text = global::b.E.A(global::b.e.a(P_0, global::b.d.A));
				if (text != this.m_A.MusicThemeCoverTones)
				{
					this.m_A.MusicThemeCoverTones = text;
					P();
				}
				q();
			});
		}

		[CompilerGenerated]
		private void aa()
		{
			OnUi(delegate
			{
				A(global::c.k.m_A);
			});
		}

		[CompilerGenerated]
		private void aB()
		{
			A(global::c.k.m_A);
		}

		[CompilerGenerated]
		private void ab()
		{
			OnUi(delegate
			{
				this.m_A.E();
			});
		}

		[CompilerGenerated]
		private void aC()
		{
			this.m_A.E();
		}

		[CompilerGenerated]
		private void ac()
		{
			OnUi(this.m_A.D);
		}

		[CompilerGenerated]
		private void aD()
		{
			OnUi(this.m_A.d);
		}

		[CompilerGenerated]
		private void ad()
		{
			if (this.m_A.Phase != RecordingPhase.None)
			{
				this.m_A.E();
			}
			else
			{
				A(global::c.k.m_a);
			}
		}

		[CompilerGenerated]
		private void K(string P_0)
		{
			OnUi(delegate
			{
				this.m_A.IslandScreen = P_0;
				P();
				this.m_A?.e(P_0);
				q();
			});
		}

		[CompilerGenerated]
		private void k(string P_0)
		{
			OnUi(delegate
			{
				c(P_0);
				n();
			});
		}

		[CompilerGenerated]
		private void D(string P_0, string P_1)
		{
			OnUi(delegate
			{
				a(P_0, P_1);
				n();
			});
		}

		[CompilerGenerated]
		private void L(string P_0)
		{
			OnUi(delegate
			{
				D(P_0);
			});
		}

		[CompilerGenerated]
		private void aE()
		{
			OnUi(delegate
			{
				Window.x();
			});
		}

		[CompilerGenerated]
		private void ae()
		{
			Window.x();
		}

		[CompilerGenerated]
		private void aF()
		{
			OnUi(delegate
			{
				a(global::c.k.m_A);
			});
		}

		[CompilerGenerated]
		private void af()
		{
			a(global::c.k.m_A);
		}

		[CompilerGenerated]
		private void aG()
		{
			OnUi(delegate
			{
				Window.D();
			});
		}

		[CompilerGenerated]
		private void ag()
		{
			Window.D();
		}

		[CompilerGenerated]
		private void aH()
		{
			Window.A();
		}

		[CompilerGenerated]
		private bool A(string? P_0, IReadOnlyList<string>? files, bool P_2)
		{
			Window.A(P_0, files, P_2);
			return global::b.f.B() == new WindowInteropHelper(Window).Handle;
		}

		[CompilerGenerated]
		private void ah()
		{
			a(global::c.k.m_a);
		}

		[CompilerGenerated]
		private void aI()
		{
			Q();
		}

		[CompilerGenerated]
		private void ai()
		{
			Window.aE();
		}

		[CompilerGenerated]
		private void aJ()
		{
			OnUi(delegate
			{
				c();
			});
		}

		[CompilerGenerated]
		private void aj()
		{
			c();
		}

		[CompilerGenerated]
		private void aK()
		{
			OnUi(delegate
			{
				this.m_A.A(null, null, false);
			});
		}

		[CompilerGenerated]
		private void ak()
		{
			this.m_A.A(null, null, false);
		}

		[CompilerGenerated]
		private void a(CompanionSnapshot P_0)
		{
			OnUi(q);
		}

		[CompilerGenerated]
		private void l(string P_0)
		{
			OnUi(delegate
			{
				this.m_A.A(ToastKind.Copied, global::a.A.Toast_FromIphoneTitle, global::a.A.Toast_FromIphone);
			});
		}

		[CompilerGenerated]
		private void aL()
		{
			this.m_A.A(ToastKind.Copied, global::a.A.Toast_FromIphoneTitle, global::a.A.Toast_FromIphone);
		}

		[CompilerGenerated]
		private void M(string P_0)
		{
			OnUi(delegate
			{
				b(global::a.A.Toast_Title, global::a.A.A(global::a.A.Toast_Body, string.IsNullOrWhiteSpace(P_0) ? global::a.A.Paired_DefaultDevice : P_0));
			});
		}

		[CompilerGenerated]
		private void al()
		{
			OnUi(delegate
			{
				b(global::a.A.Toast_FailedTitle, global::a.A.Toast_FailedBody);
			});
		}

		[CompilerGenerated]
		private void aM()
		{
			b(global::a.A.Toast_FailedTitle, global::a.A.Toast_FailedBody);
		}

		[CompilerGenerated]
		private void am()
		{
			OnUi(delegate
			{
				b(global::a.A.Toast_RevokedTitle, global::a.A.Toast_RevokedBody);
			});
		}

		[CompilerGenerated]
		private void aN()
		{
			b(global::a.A.Toast_RevokedTitle, global::a.A.Toast_RevokedBody);
		}

		[CompilerGenerated]
		private void A(PairingFailure P_0)
		{
			OnUi(delegate
			{
				this.m_B = null;
				q();
			});
		}

		[CompilerGenerated]
		private void an()
		{
			this.m_B = null;
			q();
		}

		[CompilerGenerated]
		private void m(string P_0)
		{
			OnUi(delegate
			{
				OnPhoneReadyAsync(P_0);
			});
		}

		[CompilerGenerated]
		private bool aO()
		{
			MainWindow mainWindow = this.m_A;
			if ((mainWindow == null || !mainWindow.IsVisible || mainWindow.WindowState == WindowState.Minimized) && !this.m_A.IsOpen && !this.m_A.IsBusy)
			{
				return !this.m_A.IsOpen;
			}
			return false;
		}

		[CompilerGenerated]
		private void ao()
		{
			if (this.m_A == null)
			{
				j().CurrentPage = this.m_A;
			}
			Window.Y();
		}

		[CompilerGenerated]
		private void aP()
		{
			o();
			q();
		}

		[CompilerGenerated]
		private void ap()
		{
			if (!this.m_a)
			{
				l();
			}
		}

		[CompilerGenerated]
		private void aQ()
		{
			A(OnboardingWindow.A(global::C.g.A(this.m_A.Theme)));
		}

		[CompilerGenerated]
		private int A(global::C.X P_0)
		{
			return this.m_A.C(P_0.Id);
		}

		[CompilerGenerated]
		private bool aq()
		{
			return this.m_A.CaptureSignedIn;
		}

		[CompilerGenerated]
		private void aR()
		{
			OnUi(delegate
			{
				Window.H();
			});
		}

		[CompilerGenerated]
		private void ar()
		{
			Window.H();
		}

		[CompilerGenerated]
		private void N(string P_0)
		{
			if (!this.m_A.B(P_0))
			{
				b(global::a.A.Shot_LinkFailedTitle, (this.m_A == null) ? global::a.A.Upload_Failed : global::a.A.Tools_ShareBusy);
			}
		}

		[CompilerGenerated]
		private void aS()
		{
			this.m_A?.a();
			this.m_A.F();
		}

		[CompilerGenerated]
		private void @as()
		{
			this.m_A?.B();
		}
	}
}
namespace C
{
	internal sealed class K : Canvas
	{
		private readonly struct A : IEquatable<A>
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
			private readonly int m_A;

			[CompilerGenerated]
			private readonly long m_A;

			public bool Back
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

			public bool Ending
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

			public bool NoSmoke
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

			public bool Art
			{
				[CompilerGenerated]
				get
				{
					return b;
				}
				[CompilerGenerated]
				init
				{
					b = flag;
				}
			}

			public int PhaseMs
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

			public long Ms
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

			public A(bool Back, bool Ending, bool NoSmoke, bool Art, int PhaseMs, long Ms)
			{
				this.m_A = Back;
				a = Ending;
				B = NoSmoke;
				b = Art;
				this.m_A = PhaseMs;
				this.m_A = Ms;
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asV());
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
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asv());
				P_0.Append(Back.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asW());
				P_0.Append(Ending.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asw());
				P_0.Append(NoSmoke.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asX());
				P_0.Append(Art.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asx());
				P_0.Append(PhaseMs.ToString());
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asY());
				P_0.Append(Ms.ToString());
				return true;
			}

			[CompilerGenerated]
			public static bool operator !=(A P_0, A P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(A P_0, A P_1)
			{
				return P_0.Equals(P_1);
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return ((((EqualityComparer<bool>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
			}

			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				if (obj is A)
				{
					return Equals((A)obj);
				}
				return false;
			}

			[CompilerGenerated]
			public bool Equals(A other)
			{
				if (EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(b, other.b) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<long>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}

			[CompilerGenerated]
			public void A(out bool P_0, out bool P_1, out bool P_2, out bool P_3, out int P_4, out long P_5)
			{
				P_0 = Back;
				P_1 = Ending;
				P_2 = NoSmoke;
				P_3 = Art;
				P_4 = PhaseMs;
				P_5 = Ms;
			}
		}

		private static class a
		{
			public readonly struct A : IEquatable<A>
			{
				[CompilerGenerated]
				private readonly int m_A;

				[CompilerGenerated]
				private readonly int a;

				[CompilerGenerated]
				private readonly int B;

				[CompilerGenerated]
				private readonly int b;

				public int X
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

				public int Y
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

				public int W
				{
					[CompilerGenerated]
					get
					{
						return B;
					}
					[CompilerGenerated]
					init
					{
						B = num;
					}
				}

				public int H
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

				public A(int X, int Y, int W, int H)
				{
					this.m_A = X;
					a = Y;
					B = W;
					b = H;
				}

				[CompilerGenerated]
				public override string ToString()
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atX());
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
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atx());
					P_0.Append(X.ToString());
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBB());
					P_0.Append(Y.ToString());
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.atY());
					P_0.Append(W.ToString());
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aty());
					P_0.Append(H.ToString());
					return true;
				}

				[CompilerGenerated]
				public static bool operator !=(A P_0, A P_1)
				{
					return !(P_0 == P_1);
				}

				[CompilerGenerated]
				public static bool operator ==(A P_0, A P_1)
				{
					return P_0.Equals(P_1);
				}

				[CompilerGenerated]
				public override int GetHashCode()
				{
					return ((EqualityComparer<int>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(b);
				}

				[CompilerGenerated]
				public override bool Equals(object obj)
				{
					if (obj is A)
					{
						return Equals((A)obj);
					}
					return false;
				}

				[CompilerGenerated]
				public bool Equals(A other)
				{
					if (EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<int>.Default.Equals(B, other.B))
					{
						return EqualityComparer<int>.Default.Equals(b, other.b);
					}
					return false;
				}

				[CompilerGenerated]
				public void A(out int P_0, out int P_1, out int P_2, out int P_3)
				{
					P_0 = X;
					P_1 = Y;
					P_2 = W;
					P_3 = H;
				}
			}

			public static readonly A A = new A(0, 0, 96, 40);

			public static readonly A a = new A(32, 40, 14, 16);

			public static readonly A B = new A(48, 40, 24, 18);

			private static readonly BitmapSource m_A = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asZ());

			private static readonly BitmapSource m_a = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asz());

			private static readonly BitmapSource m_B = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTA());

			private static readonly BitmapSource b = A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTa());

			private static readonly Dictionary<(A, bool), ImageSource> m_A = new Dictionary<(A, bool), ImageSource>();

			public static A A(int P_0)
			{
				return new A(P_0 * 8, 64, 8, 24);
			}

			public static A a(int P_0)
			{
				return new A(32 + P_0 * 14, 64, 14, 40);
			}

			public static A B(int P_0)
			{
				return new A(88 + P_0 * 7, 64, 7, 7);
			}

			public static ImageSource A(bool P_0)
			{
				if (!P_0)
				{
					return K.a.m_B;
				}
				return b;
			}

			public static ImageSource A(A P_0, bool P_1)
			{
				if (!K.a.m_A.TryGetValue((P_0, P_1), out ImageSource value))
				{
					CroppedBitmap croppedBitmap = new CroppedBitmap(P_1 ? K.a.m_a : K.a.m_A, new Int32Rect(P_0.X, P_0.Y, P_0.W, P_0.H));
					croppedBitmap.Freeze();
					value = (K.a.m_A[(P_0, P_1)] = croppedBitmap);
				}
				return value;
			}

			private static BitmapSource A(string P_0)
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.UriSource = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asy() + P_0);
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class B
		{
			public static readonly B A = new B();

			public static Func<IncenseScene.PlacedStick, long> A;

			public static Func<IncenseScene.PlacedStick, long> a;

			public static Func<KeyValuePair<long, long>, long> A;

			public static Func<KeyValuePair<long, long>, long> a;

			public static Func<(IncenseScene.PlacedStick Stick, long Since), long> A;

			public static Func<(int Z, Action Paint), int> A;

			internal long A(IncenseScene.PlacedStick P_0)
			{
				return P_0.Stick.Id;
			}

			internal long a(IncenseScene.PlacedStick P_0)
			{
				return P_0.Stick.Id;
			}

			internal long A(KeyValuePair<long, long> P_0)
			{
				return P_0.Key;
			}

			internal long a(KeyValuePair<long, long> P_0)
			{
				return P_0.Key;
			}

			internal long A((IncenseScene.PlacedStick Stick, long Since) g)
			{
				return g.Stick.Stick.Id;
			}

			internal int A((int Z, Action Paint) l)
			{
				return l.Z;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public Dictionary<long, IncenseScene.PlacedStick> A;

			public Func<IncenseScene.PlacedStick, bool> A;

			internal bool A(IncenseScene.PlacedStick P_0)
			{
				return !this.A.ContainsKey(P_0.Stick.Id);
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public HashSet<long> A;

			public K A;

			public Func<long, bool> A;

			public System.Windows.Input.MouseEventHandler A;

			public KeyboardFocusChangedEventHandler A;

			internal bool A(long P_0)
			{
				return !this.A.Contains(P_0);
			}

			internal void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
			{
				this.A.B();
			}

			internal void A(object P_0, KeyboardFocusChangedEventArgs P_1)
			{
				this.A.B();
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public long A;

			public string A;

			public C A;

			internal void A(object P_0, System.Windows.Input.MouseEventArgs P_1)
			{
				this.A.A.A(this.A);
			}

			internal void A(object P_0, KeyboardFocusChangedEventArgs P_1)
			{
				this.A.A.A(this.A);
			}

			internal void A(object P_0, MouseButtonEventArgs P_1)
			{
				this.A.A.m_A?.Invoke(this.A);
				P_1.Handled = true;
			}

			internal void A(object P_0, System.Windows.Input.KeyEventArgs P_1)
			{
				Key key = P_1.Key;
				if ((key == Key.Return || key == Key.Space) ? true : false)
				{
					this.A.A.m_A?.Invoke(this.A);
					P_1.Handled = true;
				}
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public long A;

			internal bool A(IncenseScene.PlacedStick P_0)
			{
				return P_0.Stick.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public long A;

			public Func<KeyValuePair<long, long>, bool> A;

			public Func<KeyValuePair<long, long>, bool> a;

			internal bool A(KeyValuePair<long, long> P_0)
			{
				return this.A - P_0.Value >= 1000;
			}

			internal bool a(KeyValuePair<long, long> P_0)
			{
				return this.A - P_0.Value >= 600;
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public HashSet<long> A;

			public K A;

			public DrawingContext A;

			public long A;

			public Func<IncenseScene.PlacedStub, bool> A;

			internal bool A(IncenseScene.PlacedStub P_0)
			{
				return !this.A.Contains(P_0.Stick.Id);
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public IncenseScene.PlacedStub A;

			public E A;

			internal void A()
			{
				this.A.A.A(this.A.A, this.A, this.A.A);
			}
		}

		[CompilerGenerated]
		private sealed class F
		{
			public IncenseScene.PlacedStick A;

			public E A;

			internal void A()
			{
				this.A.A.A(this.A.A, this.A, this.A.A, null);
			}
		}

		[CompilerGenerated]
		private sealed class f
		{
			public IncenseScene.PlacedStick A;

			public long A;

			public E A;

			internal void A()
			{
				this.A.A.A(this.A.A, this.A, this.A.A, Now - this.A);
			}
		}

		private readonly double m_A;

		private readonly bool m_A;

		private readonly DispatcherTimer m_A;

		private readonly Dictionary<long, long> m_A = new Dictionary<long, long>();

		private readonly Dictionary<long, long> m_a = new Dictionary<long, long>();

		private readonly List<(IncenseScene.PlacedStick Stick, long Since)> m_A = new List<(IncenseScene.PlacedStick, long)>();

		private readonly Dictionary<long, Border> m_A = new Dictionary<long, Border>();

		private readonly Border m_A;

		private readonly Border m_a;

		private readonly Border m_B;

		private readonly TextBlock m_A;

		private readonly StackPanel m_A;

		private readonly Border m_b;

		private readonly TextBlock m_a;

		private IncenseScene.Arrangement m_A = new IncenseScene.Arrangement(Array.Empty<IncenseScene.PlacedStick>(), Array.Empty<IncenseScene.PlacedStub>(), 0, Crowd: false, 0.0, null);

		private Func<IncenseScene.PlacedStick, j>? m_A;

		private bool m_a;

		private bool m_B;

		private bool m_b;

		private bool m_C;

		private bool m_c;

		private long m_A = -1L;

		private long m_a = -1L;

		[CompilerGenerated]
		private Action<string>? m_A;

		private static long Now => Environment.TickCount64;

		public bool Running
		{
			set
			{
				if (flag != this.m_A.IsEnabled)
				{
					if (flag)
					{
						this.m_A.Start();
					}
					else
					{
						this.m_A.Stop();
					}
				}
			}
		}

		public event Action<string>? StickPicked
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

		public K(double width, double designHeight, bool still = false)
		{
			this.m_A = still;
			this.m_A = ((!still) ? 6 : 0);
			base.Width = width;
			base.Height = designHeight - this.m_A;
			base.Clip = new RectangleGeometry(new Rect(0.0, 0.0, width, base.Height), 20.0, 20.0);
			SetResourceReference(System.Windows.Controls.Panel.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu());
			RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.NearestNeighbor);
			RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);
			base.SnapsToDevicePixels = true;
			this.m_A = new DispatcherTimer(TimeSpan.FromMilliseconds(50L), DispatcherPriority.Render, delegate
			{
				b();
			}, base.Dispatcher);
			this.m_A.Stop();
			this.m_A = new Border
			{
				Height = 24.0,
				Padding = new Thickness(4.0, 0.0, 9.0, 0.0),
				CornerRadius = new CornerRadius(12.0),
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			this.m_A.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			System.Windows.Controls.Panel.SetZIndex(this.m_A, 900);
			base.Children.Add(this.m_A);
			TextBlock textBlock = new TextBlock
			{
				FontSize = 9.5,
				FontWeight = FontWeights.ExtraBold,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT());
			this.m_a = new Border
			{
				Height = 16.0,
				Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
				CornerRadius = new CornerRadius(8.0),
				Child = textBlock,
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			this.m_a.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ams());
			System.Windows.Controls.Panel.SetZIndex(this.m_a, 800);
			base.Children.Add(this.m_a);
			this.m_A = new TextBlock
			{
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Foreground = Brushes.White,
				VerticalAlignment = VerticalAlignment.Center
			};
			StackPanel stackPanel = new StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal
			};
			stackPanel.Children.Add(A(new Thickness(0.0, 0.0, 6.0, 0.0)));
			stackPanel.Children.Add(this.m_A);
			this.m_B = new Border
			{
				Height = 22.0,
				Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
				CornerRadius = new CornerRadius(11.0),
				Background = new SolidColorBrush(Color.FromArgb(199, 17, 17, 20)),
				Child = stackPanel,
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			System.Windows.Controls.Panel.SetZIndex(this.m_B, 700);
			base.Children.Add(this.m_B);
			this.m_A = new StackPanel
			{
				Width = width - 48.0,
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(this.m_A, 24.0);
			Canvas.SetTop(this.m_A, 28.0 - this.m_A);
			base.Children.Add(this.m_A);
			this.m_a = new TextBlock
			{
				FontSize = 11.5,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center
			};
			this.m_a.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			this.m_b = new Border
			{
				Height = 26.0,
				Padding = new Thickness(11.0, 0.0, 11.0, 0.0),
				CornerRadius = new CornerRadius(13.0),
				Child = this.m_a,
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			this.m_b.SetResourceReference(Border.BackgroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			System.Windows.Controls.Panel.SetZIndex(this.m_b, 950);
			base.Children.Add(this.m_b);
		}

		public static FrameworkElement A(Thickness P_0)
		{
			return new Border
			{
				Width = 6.0,
				Height = 6.0,
				CornerRadius = new CornerRadius(3.0),
				Margin = P_0,
				VerticalAlignment = VerticalAlignment.Center,
				Background = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 138, 61))
			};
		}

		public void A(bool P_0)
		{
			if (P_0 != this.m_a)
			{
				this.m_a = P_0;
				InvalidateVisual();
			}
		}

		public void a(bool P_0)
		{
			this.m_B = true;
			this.m_b = P_0;
			InvalidateVisual();
		}

		public void A(string P_0, string P_1)
		{
			this.m_A.Children.Clear();
			TextBlock textBlock = new TextBlock
			{
				Text = P_0,
				FontSize = 13.5,
				FontWeight = FontWeights.Bold,
				TextAlignment = TextAlignment.Center
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV());
			TextBlock textBlock2 = new TextBlock
			{
				Text = P_1,
				FontSize = 12.0,
				Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
				TextAlignment = TextAlignment.Center
			};
			textBlock2.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv());
			this.m_A.Children.Add(textBlock);
			this.m_A.Children.Add(textBlock2);
		}

		public void A(bool P_0, bool P_1, string? P_2)
		{
			if (P_0 && !this.m_C)
			{
				this.m_A = Now;
			}
			else if (!P_0)
			{
				this.m_A = -1L;
			}
			this.m_C = P_0;
			this.m_c = P_1;
			this.m_a.Text = P_2 ?? string.Empty;
			this.m_b.Visibility = ((P_2 == null) ? Visibility.Collapsed : Visibility.Visible);
			if (P_2 != null)
			{
				this.m_b.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(this.m_b, Math.Round((base.Width - this.m_b.DesiredSize.Width) / 2.0));
				Canvas.SetTop(this.m_b, 10.0 - this.m_A);
			}
			InvalidateVisual();
		}

		public void A(IncenseScene.Arrangement P_0, Func<IncenseScene.PlacedStick, j> P_1, string P_2, string? more, bool P_4, bool P_5)
		{
			long now = Now;
			this.m_B = false;
			if (P_5)
			{
				Dictionary<long, IncenseScene.PlacedStick> A = this.m_A.Sticks.ToDictionary((IncenseScene.PlacedStick placedStick) => placedStick.Stick.Id);
				foreach (IncenseScene.PlacedStick item in P_0.Sticks.Where((IncenseScene.PlacedStick placedStick) => !A.ContainsKey(placedStick.Stick.Id)))
				{
					this.m_A[item.Stick.Id] = now;
				}
				foreach (IncenseScene.PlacedStub stub in P_0.Stubs)
				{
					if (A.TryGetValue(stub.Stick.Id, out var value))
					{
						this.m_A.Add((value, now));
					}
				}
			}
			else
			{
				this.m_A.Clear();
				this.m_A.Clear();
				this.m_a.Clear();
			}
			this.m_A = P_0;
			this.m_A = P_1;
			((TextBlock)this.m_a.Child).Text = P_2;
			this.m_A.Text = more ?? string.Empty;
			this.m_B.Visibility = ((more == null) ? Visibility.Collapsed : Visibility.Visible);
			if (more != null)
			{
				this.m_B.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(this.m_B, Math.Round(160.0 - this.m_B.DesiredSize.Width / 2.0));
				Canvas.SetTop(this.m_B, 150.0 - this.m_A);
			}
			this.m_A.Visibility = ((!P_4) ? Visibility.Collapsed : Visibility.Visible);
			if (!this.m_A)
			{
				this.A();
			}
			InvalidateVisual();
		}

		private static double A(IncenseScene.PlacedStick P_0)
		{
			return 4 + P_0.BodyDip + 24;
		}

		private void A()
		{
			HashSet<long> A = this.m_A.Sticks.Select((IncenseScene.PlacedStick P_0) => P_0.Stick.Id).ToHashSet();
			foreach (long item in this.m_A.Keys.Where((long P_0) => !A.Contains(P_0)).ToList())
			{
				base.Children.Remove(this.m_A[item]);
				this.m_A.Remove(item);
			}
			foreach (IncenseScene.PlacedStick stick in this.m_A.Sticks)
			{
				if (!this.m_A.TryGetValue(stick.Stick.Id, out Border value))
				{
					value = new Border
					{
						Width = 14.0,
						Background = Brushes.Transparent,
						Focusable = true,
						Cursor = System.Windows.Input.Cursors.Arrow
					};
					value.SetResourceReference(FrameworkElement.FocusVisualStyleProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNS());
					long A2 = stick.Stick.Id;
					value.MouseEnter += delegate
					{
						this.A(A2);
					};
					value.MouseLeave += delegate
					{
						B();
					};
					value.GotKeyboardFocus += delegate
					{
						this.A(A2);
					};
					value.LostKeyboardFocus += delegate
					{
						B();
					};
					string A3 = stick.Stick.Uid;
					value.MouseLeftButtonUp += delegate(object P_0, MouseButtonEventArgs P_1)
					{
						this.m_A?.Invoke(A3);
						P_1.Handled = true;
					};
					value.KeyDown += delegate(object P_0, System.Windows.Input.KeyEventArgs P_1)
					{
						Key key = P_1.Key;
						if ((key == Key.Return || key == Key.Space) ? true : false)
						{
							this.m_A?.Invoke(A3);
							P_1.Handled = true;
						}
					};
					this.m_A[A2] = value;
					base.Children.Add(value);
				}
				double num = (double)stick.Y - K.A(stick) - this.m_A;
				value.Height = K.A(stick) + 4.0;
				Canvas.SetLeft(value, stick.X - 6);
				Canvas.SetTop(value, num - 4.0);
				System.Windows.Controls.Panel.SetZIndex(value, stick.Z);
				Func<IncenseScene.PlacedStick, j> func = this.m_A;
				if (func != null)
				{
					AutomationProperties.SetName(value, func(stick).Aria);
				}
			}
			a();
		}

		private void a()
		{
			if (!this.m_A)
			{
				IncenseScene.PlacedStick mine = this.m_A.Mine;
				if ((object)mine != null)
				{
					Canvas.SetLeft(this.m_a, mine.X + 8);
					Canvas.SetTop(this.m_a, (double)mine.Y - A(mine) - this.m_A - 6.0);
					long value;
					bool flag = this.m_A.TryGetValue(mine.Stick.Id, out value) && Now - value < 300;
					this.m_a.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
					return;
				}
			}
			this.m_a.Visibility = Visibility.Collapsed;
		}

		private void A(long P_0)
		{
			IncenseScene.PlacedStick placedStick = this.m_A.Sticks.FirstOrDefault((IncenseScene.PlacedStick placedStick2) => placedStick2.Stick.Id == P_0);
			if ((object)placedStick != null && this.m_A != null)
			{
				j j2 = this.m_A(placedStick);
				TextBlock textBlock = new TextBlock
				{
					Text = j2.Tip,
					FontSize = 11.5,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
				};
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
				StackPanel stackPanel = new StackPanel
				{
					Orientation = System.Windows.Controls.Orientation.Horizontal
				};
				stackPanel.Children.Add(new AvatarView
				{
					Avatar = j2.Avatar,
					NameText = j2.Name,
					Seed = j2.Seed,
					Size = 16.0,
					VerticalAlignment = VerticalAlignment.Center
				});
				stackPanel.Children.Add(textBlock);
				this.m_A.Child = stackPanel;
				this.m_A.Visibility = Visibility.Visible;
				this.m_A.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(this.m_A, Math.Clamp((double)(placedStick.X + 1) - this.m_A.DesiredSize.Width / 2.0, 4.0, base.Width - this.m_A.DesiredSize.Width - 4.0));
				Canvas.SetTop(this.m_A, Math.Max(4.0, (double)placedStick.Y - A(placedStick) - this.m_A - 10.0 - 24.0));
			}
		}

		private void B()
		{
			this.m_A.Visibility = Visibility.Collapsed;
		}

		private void b()
		{
			long A = Now;
			if (this.m_A.Count > 0 || this.m_A.Count > 0 || this.m_a.Count > 0)
			{
				foreach (long item in (from P_0 in this.m_A
					where A - P_0.Value >= 1000
					select P_0.Key).ToList())
				{
					this.m_A.Remove(item);
				}
				for (int num = this.m_A.Count - 1; num >= 0; num--)
				{
					if (A - this.m_A[num].Since >= (Motion.Enabled ? 1200 : 200))
					{
						if (Motion.Enabled)
						{
							this.m_a[this.m_A[num].Stick.Stick.Id] = A;
						}
						this.m_A.RemoveAt(num);
					}
				}
				foreach (long item2 in (from P_0 in this.m_a
					where A - P_0.Value >= 600
					select P_0.Key).ToList())
				{
					this.m_a.Remove(item2);
				}
				a();
				InvalidateVisual();
			}
			else if (Motion.Enabled && this.m_A < 0)
			{
				long num2 = (this.m_A.Crowd ? ((A / 300) ^ (A / 400 << 20)) : (A / 300));
				if (num2 != this.m_a)
				{
					this.m_a = num2;
					InvalidateVisual();
				}
			}
		}

		protected override void OnRender(DrawingContext dc)
		{
			base.OnRender(dc);
			long A = ((this.m_A >= 0) ? this.m_A : Now);
			dc.PushTransform(new TranslateTransform(0.0, 0.0 - this.m_A));
			this.A(dc);
			if (this.m_B)
			{
				this.A(dc, K.a.A, 22.0, 146.0);
				if (this.m_b)
				{
					this.A(dc, 118.0, 166.0, 60, new A(Back: false, Ending: false, NoSmoke: false, Art: true, 0, A), A);
				}
				dc.Pop();
				return;
			}
			double num = (this.m_c ? 0.35 : 1.0);
			if (num < 1.0)
			{
				dc.PushOpacity(num);
			}
			this.A(dc, K.a.a, 16.0, 152.0);
			this.A(dc, K.a.B, 260.0, 148.0);
			this.A(dc, K.a.A, 64.0, 108.0);
			if (num < 1.0)
			{
				dc.Pop();
				dc.Pop();
				return;
			}
			if (this.m_A.Glow > 0.0)
			{
				RadialGradientBrush radialGradientBrush = new RadialGradientBrush(Color.FromArgb(128, byte.MaxValue, 140, 60), Color.FromArgb(0, byte.MaxValue, 140, 60));
				radialGradientBrush.Freeze();
				dc.PushOpacity(this.m_A.Glow);
				dc.DrawEllipse(radialGradientBrush, null, new Point(160.0, 121.0), 78.0, 9.0);
				dc.Pop();
			}
			HashSet<long> A2 = this.m_A.Select<(IncenseScene.PlacedStick, long), long>(((IncenseScene.PlacedStick Stick, long Since) tuple3) => tuple3.Stick.Stick.Id).ToHashSet();
			List<(int, Action)> list = new List<(int, Action)>();
			foreach (IncenseScene.PlacedStub A3 in this.m_A.Stubs.Where((IncenseScene.PlacedStub P_0) => !A2.Contains(P_0.Stick.Id)))
			{
				list.Add((A3.Z, delegate
				{
					this.A(dc, A3, A);
				}));
			}
			foreach (IncenseScene.PlacedStick A4 in this.m_A.Sticks)
			{
				list.Add((A4.Z, delegate
				{
					this.A(dc, A4, A, null);
				}));
			}
			foreach (var item in this.m_A)
			{
				var (A5, A6) = item;
				list.Add((A5.Z, delegate
				{
					this.A(dc, A5, A, Now - A6);
				}));
			}
			foreach (var item2 in list.OrderBy<(int, Action), int>(((int Z, Action Paint) tuple3) => tuple3.Z))
			{
				item2.Item2();
			}
			if (this.m_A.Crowd)
			{
				(int, int, int)[] array = new(int, int, int)[4]
				{
					(104, 6, 0),
					(132, 0, 400),
					(160, 10, 800),
					(188, 2, 1200)
				};
				for (int num2 = 0; num2 < array.Length; num2++)
				{
					var (num3, num4, num5) = array[num2];
					if (this.m_A)
					{
						this.A(dc, K.a.a(0), num3, num4);
						continue;
					}
					if (Motion.Enabled)
					{
						this.A(dc, K.a.a((int)((A + num5) / 400 % 4)), num3, num4);
						continue;
					}
					dc.PushOpacity(0.7);
					this.A(dc, K.a.a(0), num3, num4);
					dc.Pop();
				}
			}
			dc.Pop();
		}

		private void A(DrawingContext P_0, IncenseScene.PlacedStick P_1, long P_2, long? P_3)
		{
			A a2 = new A(P_1.Back, P_1.Ending, this.m_A.Crowd, Art: false, P_1.PhaseMs, P_2);
			if (!Motion.Enabled)
			{
				long value;
				double opacity = (this.m_A.TryGetValue(P_1.Stick.Id, out value) ? Math.Min(1.0, (double)(Now - value) / 200.0) : 1.0);
				P_0.PushOpacity(opacity);
				double num = P_1.X;
				double num2 = P_1.Y;
				int bodyDip = P_1.BodyDip;
				long? num3 = P_3;
				A(P_0, num, num2, bodyDip, a2, P_2, null, num3);
				P_0.Pop();
			}
			else
			{
				int num4 = 0;
				long? num5 = null;
				if (this.m_A.TryGetValue(P_1.Stick.Id, out var value2))
				{
					num5 = Now - value2;
					num4 = ((num5 < 240) ? (-8 + 2 * (int)(num5.Value / 60)) : 0);
				}
				A(P_0, P_1.X, P_1.Y + num4, P_1.BodyDip, a2, P_2, num5, P_3);
			}
		}

		private void A(DrawingContext P_0, double P_1, double P_2, int P_3, A P_4, long P_5, long? P_6 = null, long? P_7 = null)
		{
			double num = P_2 - (double)(4 + P_3 + 24);
			if (!P_4.NoSmoke && (!P_6.HasValue || P_6 >= 600) && (!P_7.HasValue || P_7 < 1200))
			{
				double opacity = ((!this.m_A && !Motion.Enabled) ? 0.7 : (P_4.Ending ? 0.6 : 1.0));
				int num2 = (int)((Motion.Enabled && this.m_A < 0 && !this.m_A) ? ((P_5 + P_4.PhaseMs) / 300 % 4) : 0);
				P_0.PushOpacity(opacity);
				A(P_0, K.a.A(num2), P_1 - 6.0, num - 48.0);
				P_0.Pop();
			}
			double num3 = num;
			if (P_7.HasValue)
			{
				long valueOrDefault = P_7.GetValueOrDefault();
				if (!Motion.Enabled || valueOrDefault >= 750)
				{
					goto IL_01b7;
				}
			}
			int num4;
			if (P_7.HasValue)
			{
				long valueOrDefault2 = P_7.GetValueOrDefault();
				if (valueOrDefault2 >= 300)
				{
					num4 = 2 * Math.Min(3, (int)((valueOrDefault2 - 300) / 150) + 1);
					goto IL_017b;
				}
			}
			num4 = 0;
			goto IL_017b;
			IL_017b:
			int num5 = num4;
			A(P_0, A(184, 178, 168, P_4.Back), P_1, num3 + (double)num5, 2.0, 2.0);
			goto IL_01b7;
			IL_01b7:
			num3 += 2.0;
			var (color, color2) = A(P_4, P_5, P_7);
			if (color2.A > 0)
			{
				A(P_0, color2, P_1 - 2.0, num3 - 2.0, 6.0, 6.0);
			}
			A(P_0, color, P_1, num3, 2.0, 2.0);
			num3 += 2.0;
			int num6 = 0;
			while (num6 < P_3)
			{
				int num7 = Math.Min(6, P_3 - num6);
				A(P_0, A(123, 82, 54, P_4.Back), P_1, num3 + (double)num6, 2.0, num7);
				num6 += num7;
				if (num6 < P_3)
				{
					int num8 = Math.Min(2, P_3 - num6);
					A(P_0, A(103, 67, 48, P_4.Back), P_1, num3 + (double)num6, 2.0, num8);
					num6 += num8;
				}
			}
			num3 += (double)P_3;
			A(P_0, A(216, 69, 47, P_4.Back), P_1, num3, 2.0, 22.0);
			A(P_0, A(166, 46, 34, P_4.Back), P_1, num3 + 22.0, 2.0, 2.0);
			if (P_6.HasValue)
			{
				long valueOrDefault3 = P_6.GetValueOrDefault();
				if (valueOrDefault3 >= 240 && valueOrDefault3 < 600 && Motion.Enabled)
				{
					A(P_0, K.a.B((int)Math.Min(2L, (valueOrDefault3 - 240) / 120)), P_1 - 6.0, num - 6.0);
				}
			}
		}

		private (Color Ember, Color Halo) A(A P_0, long P_1, long? P_2)
		{
			Color color = Color.FromRgb(byte.MaxValue, 138, 61);
			if (P_2.HasValue)
			{
				long valueOrDefault = P_2.GetValueOrDefault();
				if (Motion.Enabled && valueOrDefault < 600)
				{
					if (valueOrDefault < 300)
					{
						return (Ember: color, Halo: Color.FromArgb(97, byte.MaxValue, 138, 61));
					}
					return (Ember: Color.FromRgb(172, 98, 51), Halo: Color.FromArgb(48, byte.MaxValue, 138, 61));
				}
				return (Ember: Color.FromRgb(90, 58, 42), Halo: Colors.Transparent);
			}
			if (P_0.Ending)
			{
				return (Ember: A(Color.FromRgb(224, 122, 58)), Halo: Color.FromArgb(51, byte.MaxValue, 138, 61));
			}
			if (!Motion.Enabled || this.m_A >= 0 || this.m_A || (P_1 + P_0.PhaseMs) / 600 % 2 != 1)
			{
				return (Ember: A(color), Halo: Color.FromArgb(97, byte.MaxValue, 138, 61));
			}
			return (Ember: A(Color.FromRgb(byte.MaxValue, 178, 92)), Halo: Color.FromArgb(51, byte.MaxValue, 138, 61));
		}

		private void A(DrawingContext P_0, IncenseScene.PlacedStub P_1, long P_2)
		{
			double num = P_1.X;
			double num2 = P_1.Y - P_1.HeightDip;
			long value;
			Color color = ((this.m_a.TryGetValue(P_1.Stick.Id, out value) && Now - value < 300) ? Color.FromRgb(byte.MaxValue, 138, 61) : A(43, 33, 28));
			A(P_0, color, num, num2, 2.0, 2.0);
			for (int num3 = 2; num3 < P_1.HeightDip; num3 += 2)
			{
				double num4 = ((P_1.HeightDip <= 2) ? 0.0 : ((double)(num3 - 2) / (double)(P_1.HeightDip - 2)));
				A(P_0, A((byte)(143.0 + num4 * 35.0), (byte)(58.0 + num4 * 11.0), (byte)(46.0 + num4 * 6.0)), num, num2 + (double)num3, 2.0, 2.0);
			}
		}

		private Color A(byte P_0, byte P_1, byte P_2)
		{
			if (!this.m_a)
			{
				return Color.FromRgb(P_0, P_1, P_2);
			}
			return A(P_0, P_1, P_2, 0.82);
		}

		private Color A(byte P_0, byte P_1, byte P_2, bool P_3)
		{
			return A(P_3 ? A(P_0, P_1, P_2, 0.82) : Color.FromRgb(P_0, P_1, P_2));
		}

		private static Color A(byte P_0, byte P_1, byte P_2, double P_3)
		{
			return Color.FromRgb((byte)((double)(int)P_0 * P_3), (byte)((double)(int)P_1 * P_3), (byte)((double)(int)P_2 * P_3));
		}

		private Color A(Color P_0)
		{
			if (!this.m_C)
			{
				return P_0;
			}
			byte b2 = (byte)((double)(int)P_0.R * 0.3 + (double)(int)P_0.G * 0.59 + (double)(int)P_0.B * 0.11);
			return Color.FromRgb((byte)((P_0.R + b2) / 2), (byte)((P_0.G + b2) / 2), (byte)((P_0.B + b2) / 2));
		}

		private static void A(DrawingContext P_0, Color P_1, double P_2, double P_3, double P_4, double P_5)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(P_1);
			solidColorBrush.Freeze();
			P_0.DrawRectangle(solidColorBrush, null, new Rect(P_2, P_3, P_4, P_5));
		}

		private void A(DrawingContext P_0)
		{
			ImageSource imageSource = K.a.A(this.m_a);
			double num = base.Height + this.m_A - 44.0;
			for (double num2 = 0.0; num2 < base.Width; num2 += 64.0)
			{
				P_0.DrawImage(imageSource, new Rect(num2, num, 64.0, 44.0));
			}
		}

		private void A(DrawingContext P_0, a.A P_1, double P_2, double P_3)
		{
			P_0.DrawImage(K.a.A(P_1, this.m_a), new Rect(P_2, P_3, P_1.W * 2, P_1.H * 2));
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			b();
		}
	}
	internal sealed class k : Canvas
	{
		private sealed class A
		{
			[CompilerGenerated]
			private readonly int m_A;

			[CompilerGenerated]
			private readonly Grid m_A;

			[CompilerGenerated]
			private readonly Image m_A;

			[CompilerGenerated]
			private readonly Image a;

			[CompilerGenerated]
			private readonly RotateTransform m_A = new RotateTransform();

			[CompilerGenerated]
			private readonly Ellipse m_A;

			[CompilerGenerated]
			private readonly Border m_A;

			[CompilerGenerated]
			private readonly TranslateTransform m_A = new TranslateTransform();

			[CompilerGenerated]
			private bool m_A;

			public int Index
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public Grid Box
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public Image Soil
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public Image Tree
			{
				[CompilerGenerated]
				get
				{
					return a;
				}
			}

			public RotateTransform Turn
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public Ellipse Dashes
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public Border Badge
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public TranslateTransform BadgeLift
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public bool Sway
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
				[CompilerGenerated]
				set
				{
					this.m_A = flag;
				}
			}

			public A(int index)
			{
				this.m_A = index;
				this.m_A = new Grid
				{
					Width = 52.0,
					Height = 104.0,
					Background = Brushes.Transparent,
					Focusable = false
				};
				this.m_A = new Image
				{
					Width = 52.0,
					Height = 104.0,
					Clip = new RectangleGeometry(new Rect(0.0, 75.92, 52.0, 28.080000000000002))
				};
				a = new Image
				{
					Width = 52.0,
					Height = 104.0,
					Clip = new RectangleGeometry(new Rect(0.0, 0.0, 52.0, 76.44)),
					RenderTransform = Turn,
					RenderTransformOrigin = new Point(0.5, 0.74)
				};
				this.m_A = new Ellipse
				{
					Width = 43.68,
					Height = 31.2,
					Stroke = Brushes.White,
					StrokeThickness = 1.5,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Bottom,
					Margin = new Thickness(0.0, 0.0, 0.0, 1.04),
					IsHitTestVisible = false
				};
				this.m_A = new Border
				{
					Width = 18.0,
					Height = 18.0,
					CornerRadius = new CornerRadius(9.0),
					Background = Brushes.White,
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Top,
					Margin = new Thickness(0.0, 45.76, 0.0, 0.0),
					IsHitTestVisible = false,
					RenderTransform = BadgeLift,
					Child = new Border
					{
						CornerRadius = new CornerRadius(9.0),
						BorderThickness = new Thickness(2.0),
						Margin = new Thickness(-2.0),
						BorderBrush = new SolidColorBrush(Color.FromArgb(140, 48, 209, 88)),
						Child = new TextBlock
						{
							Text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eI(),
							FontSize = 15.0,
							FontWeight = FontWeights.ExtraBold,
							Foreground = new SolidColorBrush(Color.FromRgb(31, 138, 62)),
							HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center,
							Margin = new Thickness(0.0, -3.0, 0.0, 0.0)
						}
					}
				};
				Box.Children.Add(Soil);
				Box.Children.Add(Tree);
				Box.Children.Add(Dashes);
				Box.Children.Add(Badge);
			}

			public void A(ImageSource P_0, bool P_1, bool P_2)
			{
				Image soil = Soil;
				ImageSource source = (Tree.Source = P_0);
				soil.Source = source;
				Box.Opacity = (P_1 ? 0.42 : 1.0);
				Ellipse dashes = Dashes;
				Visibility visibility = (Badge.Visibility = ((!P_2) ? Visibility.Collapsed : Visibility.Visible));
				dashes.Visibility = visibility;
				Box.IsHitTestVisible = P_2;
				Box.Cursor = (P_2 ? System.Windows.Input.Cursors.Hand : null);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public A A;

			public k A;

			internal void A(object P_0, MouseButtonEventArgs P_1)
			{
				if (this.A.Index == this.A.m_a)
				{
					P_1.Handled = true;
					this.A.m_A?.Invoke();
				}
			}
		}

		public const double A = 400.0;

		public const double a = 254.0;

		private const double B = 40.0;

		private const double b = 45.0;

		private static readonly double[] m_A = new double[2] { 12.0, 34.5 };

		private static readonly double[] m_a = new double[4] { 104.0, 150.0, 196.0, 242.0 };

		private static readonly double[] B = new double[6] { 14.0, 22.0, 30.0, 44.0, 62.0, 66.0 };

		private const double C = 125.0;

		private readonly Image m_A = new Image
		{
			Width = 400.0,
			Height = 266.6666666666667,
			Stretch = Stretch.Fill
		};

		private readonly Image m_a = new Image
		{
			Width = 400.0,
			Height = 266.6666666666667,
			Stretch = Stretch.Fill,
			Opacity = 0.0
		};

		private readonly List<A> m_A = new List<A>();

		private readonly Grid m_A;

		private readonly Image B = k.A(24.0, P.b());

		private readonly Image b = k.A(46.0, P.C());

		private readonly Image C = k.A(46.0, P.c());

		private readonly TranslateTransform m_A = new TranslateTransform();

		private readonly TranslateTransform m_a = new TranslateTransform();

		private readonly TranslateTransform B = new TranslateTransform();

		private readonly RotateTransform m_A = new RotateTransform();

		private readonly ScaleTransform m_A = new ScaleTransform();

		private readonly Ellipse m_A;

		private readonly bool m_A;

		private string? m_A;

		private int m_A = -1;

		private int m_a = -1;

		private int B;

		[CompilerGenerated]
		private Action? m_A;

		public event Action? WaitingClicked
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

		public k(double corner = 20.0, bool decorated = true)
		{
			this.m_A = decorated;
			base.Width = 400.0;
			base.Height = 254.0;
			base.Clip = new RectangleGeometry(new Rect(0.0, 0.0, 400.0, 254.0), corner, corner);
			RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
			base.Children.Add(this.m_a);
			base.Children.Add(this.m_A);
			Color color = Color.FromRgb(36, 87, 197);
			this.m_A = new Grid
			{
				Width = 61.0,
				Height = 29.0,
				IsHitTestVisible = false,
				Visibility = Visibility.Collapsed,
				Effect = new DropShadowEffect
				{
					BlurRadius = 10.0,
					ShadowDepth = 0.0,
					Opacity = 0.35,
					Color = color
				},
				Children = 
				{
					(UIElement)new Ellipse
					{
						Stroke = new SolidColorBrush(color),
						StrokeThickness = 1.5
					},
					(UIElement)new Ellipse
					{
						Stroke = Brushes.White,
						StrokeThickness = 2.0,
						Margin = new Thickness(1.5)
					}
				}
			};
			base.Children.Add(this.m_A);
			for (int num = 0; num < 32; num++)
			{
				A A = new A(num);
				var (length, length2) = a(num);
				Canvas.SetLeft(A.Box, length);
				Canvas.SetTop(A.Box, length2);
				A.Box.MouseLeftButtonUp += delegate(object P_0, MouseButtonEventArgs P_1)
				{
					if (A.Index == this.m_a)
					{
						P_1.Handled = true;
						this.m_A?.Invoke();
					}
				};
				base.Children.Add(A.Box);
				this.m_A.Add(A);
			}
			this.m_A = new Ellipse
			{
				Width = 9.0,
				Height = 7.0,
				IsHitTestVisible = false,
				Visibility = Visibility.Collapsed,
				Fill = new RadialGradientBrush(Color.FromRgb(217, 160, 102), Color.FromRgb(139, 90, 43))
				{
					GradientOrigin = new Point(0.35, 0.35),
					Center = new Point(0.35, 0.35)
				}
			};
			this.B.RenderTransform = this.m_A;
			b.RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)this.m_A,
					(Transform)this.m_a
				}
			};
			b.RenderTransformOrigin = new Point(0.7, 0.6);
			C.RenderTransform = this.m_A;
			C.RenderTransformOrigin = new Point(0.5, 0.5);
			this.m_A.RenderTransform = this.B;
			UIElement[] array = new UIElement[4] { this.B, b, C, this.m_A };
			foreach (UIElement element in array)
			{
				base.Children.Add(element);
			}
		}

		public static (double CenterX, double Bottom) A(int P_0)
		{
			return (CenterX: k.m_A[P_0 / 8 % 2] + 20.0 + (double)(P_0 % 8) * 45.0, Bottom: k.m_a[P_0 / 8]);
		}

		public static (double X, double Y) a(int P_0)
		{
			var (num, num2) = A(P_0);
			return (X: num - 26.0, Y: num2 + 2.857142857142857 - 104.0);
		}

		public void A(string P_0, bool P_1)
		{
			if (!(this.m_A == P_0))
			{
				ImageSource source = this.m_A.Source;
				this.m_A = P_0;
				this.m_A.Source = P.b(P_0);
				if (P_1 && source != null)
				{
					this.m_a.Source = source;
					this.m_a.Opacity = 1.0;
					this.m_A.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(300L))
					{
						EasingFunction = new CubicEase
						{
							EasingMode = EasingMode.EaseOut
						}
					});
				}
				else
				{
					this.m_a.Source = null;
				}
			}
		}

		public void A()
		{
			this.m_A = null;
			Image image = this.m_A;
			ImageSource source = (this.m_a.Source = null);
			image.Source = source;
			foreach (A item in this.m_A)
			{
				Image soil = item.Soil;
				source = (item.Tree.Source = null);
				soil.Source = source;
			}
		}

		public void A(IReadOnlyList<M>? page, int P_1, Func<string, string> P_2, int P_3 = -1, bool P_4 = true)
		{
			this.m_A = -1;
			this.m_a = -1;
			for (int num = 0; num < this.m_A.Count; num++)
			{
				M m2 = ((page != null && num < page.Count) ? page[num] : null);
				A a2 = this.m_A[num];
				if (num == P_3)
				{
					a2.Sway = false;
					a2.A(P.a(), false, false);
					continue;
				}
				bool flag = P_4;
				if (flag)
				{
					bool flag2 = ((m2 == null || m2.State == PlotState.Empty) ? true : false);
					flag = flag2;
				}
				bool flag3 = flag && num == P_1;
				bool flag4 = m2 != null && m2.State == PlotState.Growing && num == P_1;
				A a3 = a2;
				if (m2 != null)
				{
					PlotState state = m2.State;
					if (state != PlotState.Growing)
					{
						if (state == PlotState.Bloomed)
						{
							goto IL_00c2;
						}
					}
					else if (m2.Stage > 0 && m2.Wilt == 0)
					{
						goto IL_00c2;
					}
				}
				flag = false;
				goto IL_00ca;
				IL_00c2:
				flag = true;
				goto IL_00ca;
				IL_00ca:
				a3.Sway = flag;
				flag = ((m2 == null || m2.State == PlotState.Empty) ? true : false);
				bool flag5 = flag && !flag3;
				ImageSource imageSource = (flag3 ? P.a() : ((flag5 || m2 == null) ? P.B() : P.A(m2, P_2(m2.Species))));
				a2.A(imageSource, flag5, flag3 && this.m_A);
				if (flag3)
				{
					this.m_a = num;
				}
				else if (flag4)
				{
					this.m_A = num;
					B = m2.Stage;
				}
			}
			this.m_A.Visibility = ((!(this.m_A && P_4) || this.m_A < 0) ? Visibility.Collapsed : Visibility.Visible);
			if (this.m_A >= 0)
			{
				var (num2, num3) = A(this.m_A);
				Canvas.SetLeft(this.m_A, num2 - 27.0 - 3.5);
				Canvas.SetTop(this.m_A, num3 - 20.0 - 3.5);
				base.Children.Remove(this.m_A);
				base.Children.Insert(base.Children.IndexOf(this.m_A[this.m_A].Box), this.m_A);
			}
		}

		public void A(int P_0, string P_1)
		{
			AutomationProperties.SetName(this.m_A[P_0].Box, P_1);
		}

		public void A(double P_0, bool P_1, L P_2)
		{
			double num = Math.Floor(P_0 / 125.0) * 125.0;
			double num2 = (P_1 ? ((1.0 - Math.Cos(num / 1600.0 * 2.0 * Math.PI)) / 2.0) : 0.0);
			foreach (A item in this.m_A)
			{
				item.Turn.Angle = ((P_1 && item.Sway) ? A(num + (double)(item.Index * 137)) : 0.0);
				if (item.Badge.Visibility == Visibility.Visible)
				{
					item.BadgeLift.Y = -3.0 * num2;
					item.Dashes.Opacity = (P_1 ? (0.45 + 0.55 * num2) : 1.0);
				}
			}
			(double, double) tuple = ((this.m_A >= 0) ? A(this.m_A) : default((double, double)));
			double num3 = tuple.Item2 - k.B[Math.Clamp(B, 0, 5)];
			A(this.B, P_2.Thirsty && this.m_A >= 0, tuple.Item1 + 4.0, num3 - 22.0);
			this.m_A.Y = -3.0 * num2;
			double? watering = P_2.Watering;
			double? obj;
			if (watering.HasValue)
			{
				double valueOrDefault = watering.GetValueOrDefault();
				if (this.m_A >= 0 && valueOrDefault < 1500.0)
				{
					obj = valueOrDefault / 1500.0;
					goto IL_0203;
				}
			}
			obj = null;
			goto IL_0203;
			IL_05e7:
			double? obj2;
			double? num4 = (double?)obj2;
			(double, double) tuple2 = ((P_2.SeedPlot >= 0) ? A(P_2.SeedPlot) : default((double, double)));
			A(this.m_A, num4.HasValue, tuple2.Item1 - 4.5, tuple2.Item2 - 16.0);
			if (num4.HasValue)
			{
				double valueOrDefault2 = num4.GetValueOrDefault();
				this.B.Y = (P_1 ? (-46.0 * (1.0 - valueOrDefault2 * valueOrDefault2 * valueOrDefault2)) : 0.0);
				this.m_A.Opacity = (P_1 ? Math.Min(1.0, valueOrDefault2 / 0.2) : valueOrDefault2);
			}
			return;
			IL_0203:
			double? num5 = obj;
			A(b, num5.HasValue, tuple.Item1 - 2.0, num3 - 26.0);
			if (num5.HasValue)
			{
				double valueOrDefault3 = num5.GetValueOrDefault();
				double num6 = ((P_1 && valueOrDefault3 < 0.15) ? (1.0 - valueOrDefault3 / 0.15) : 0.0);
				this.m_A.Angle = ((!P_1 || valueOrDefault3 < 0.15) ? 0.0 : ((valueOrDefault3 < 0.35) ? (-22.0 * a((valueOrDefault3 - 0.15) / 0.2)) : (-22.0)));
				this.m_a.X = 10.0 * num6;
				this.m_a.Y = -8.0 * num6 + ((P_1 && valueOrDefault3 > 0.8) ? (4.0 * (valueOrDefault3 - 0.8) / 0.2) : 0.0);
				b.Opacity = ((!P_1) ? ((valueOrDefault3 > 0.2 && valueOrDefault3 < 0.8) ? 1.0 : ((valueOrDefault3 <= 0.2) ? (valueOrDefault3 / 0.2) : ((1.0 - valueOrDefault3) / 0.2))) : ((valueOrDefault3 < 0.15) ? (valueOrDefault3 / 0.15) : ((valueOrDefault3 < 0.8) ? 1.0 : (1.0 - (valueOrDefault3 - 0.8) / 0.2))));
			}
			watering = P_2.Sparkle;
			double? obj3;
			if (watering.HasValue)
			{
				double valueOrDefault4 = watering.GetValueOrDefault();
				if (P_2.SparklePlot >= 0 && valueOrDefault4 < 1200.0)
				{
					obj3 = valueOrDefault4 % 600.0 / 600.0;
					goto IL_0459;
				}
			}
			obj3 = null;
			goto IL_0459;
			IL_0459:
			double? num7 = obj3;
			(double, double) tuple3 = ((P_2.SparklePlot >= 0) ? A(P_2.SparklePlot) : default((double, double)));
			A(C, num7.HasValue, tuple3.Item1 - 23.0, tuple3.Item2 - k.B[5] - 8.0);
			if (num7.HasValue)
			{
				double valueOrDefault5 = num7.GetValueOrDefault();
				ScaleTransform scaleTransform = this.m_A;
				double scaleX = (this.m_A.ScaleY = ((!P_1) ? 1.0 : ((valueOrDefault5 < 0.5) ? (0.6 + 0.5 * valueOrDefault5 / 0.5) : (1.1 - 0.3 * (valueOrDefault5 - 0.5) / 0.5))));
				scaleTransform.ScaleX = scaleX;
				C.Opacity = ((valueOrDefault5 < 0.5) ? (valueOrDefault5 / 0.5) : (1.0 - (valueOrDefault5 - 0.5) / 0.5));
			}
			watering = P_2.Seed;
			if (watering.HasValue)
			{
				double valueOrDefault6 = watering.GetValueOrDefault();
				if (P_2.SeedPlot >= 0 && valueOrDefault6 < 420.0)
				{
					obj2 = valueOrDefault6 / 420.0;
					goto IL_05e7;
				}
			}
			obj2 = null;
			goto IL_05e7;
		}

		private static double A(double P_0)
		{
			double num = P_0 % 2400.0 / 1200.0;
			double num2 = ((num <= 1.0) ? num : (2.0 - num));
			return -2.0 + 4.0 * (1.0 - Math.Cos(num2 * Math.PI)) / 2.0;
		}

		private static double a(double P_0)
		{
			return 1.0 - Math.Pow(1.0 - P_0, 3.0);
		}

		private static void A(FrameworkElement P_0, bool P_1, double P_2, double P_3)
		{
			P_0.Visibility = ((!P_1) ? Visibility.Collapsed : Visibility.Visible);
			if (P_1)
			{
				Canvas.SetLeft(P_0, P_2);
				Canvas.SetTop(P_0, P_3);
			}
		}

		private static Image A(double P_0, ImageSource P_1)
		{
			return new Image
			{
				Width = P_0,
				Source = P_1,
				IsHitTestVisible = false,
				Visibility = Visibility.Collapsed,
				Stretch = Stretch.Uniform
			};
		}
	}
}

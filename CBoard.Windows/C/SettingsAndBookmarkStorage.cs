using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Core.Storage;
using Microsoft.Win32;
using b;

namespace C
{
	internal sealed class G(global::b.w settings, Action save, ICompanionLog log)
	{
		[CompilerGenerated]
		private global::b.w m_A = settings;

		[CompilerGenerated]
		private Action m_A = save;

		[CompilerGenerated]
		private ICompanionLog m_A = log;

		private static readonly HttpClient m_A = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(10L)
		};

		private bool m_A;

		[CompilerGenerated]
		private StoreLinks m_A;

		[CompilerGenerated]
		private Action? a;

		public StoreLinks Links
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = storeLinks;
			}
		}

		public event Action? Changed
		{
			[CompilerGenerated]
			add
			{
				Action action = a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref a, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref a, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public G(global::b.w settings, Action save, ICompanionLog log)
		{
			this.m_A = StoreLinks.Apply(StoreLinks.Default, this.m_A.MobileStoreLinks?.GetRawText());
			base._002Ector();
		}

		public async Task A()
		{
			if (this.m_A || !Uri.TryCreate(H.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apq(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apR()), UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps))
			{
				return;
			}
			this.m_A = true;
			try
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10L));
				using HttpResponseMessage httpResponseMessage = await G.m_A.GetAsync(result.AbsoluteUri.TrimEnd('/') + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asr(), HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token);
				httpResponseMessage.EnsureSuccessStatusCode();
				await httpResponseMessage.Content.LoadIntoBufferAsync(65536L, cancellationTokenSource.Token);
				StoreLinks links = Links;
				StoreLinks storeLinks = StoreLinks.Apply(links, await httpResponseMessage.Content.ReadAsStringAsync(cancellationTokenSource.Token));
				if (storeLinks == Links)
				{
					return;
				}
				Links = storeLinks;
				this.settings.MobileStoreLinks = JsonSerializer.SerializeToElement(storeLinks);
				this.save();
				a?.Invoke();
			}
			catch (Exception ex) when (((ex is HttpRequestException || ex is OperationCanceledException || ex is IOException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asS());
			}
			finally
			{
				this.m_A = false;
			}
		}
	}
	internal static class g
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<(string Key, string App, string Island), string> A;

			public static Func<KeyValuePair<string, (uint Light, uint Dark)>, bool> A;

			public static Func<KeyValuePair<string, (uint Light, uint Dark)>, (string Key, Color)> A;

			internal string A((string Key, string App, string Island) c)
			{
				return c.Key;
			}

			internal bool A(KeyValuePair<string, (uint Light, uint Dark)> p)
			{
				return p.Key.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amm(), StringComparison.Ordinal);
			}

			internal (string Key, Color) a(KeyValuePair<string, (uint Light, uint Dark)> p)
			{
				return (Key: p.Key, Color.FromArgb((byte)(p.Value.Dark >> 24), (byte)(p.Value.Dark >> 16), (byte)(p.Value.Dark >> 8), (byte)p.Value.Dark));
			}
		}

		private static readonly Dictionary<string, (uint Light, uint Dark)> m_A = new Dictionary<string, (uint, uint)>
		{
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCe()] = (4294178554u, 4279111959u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS()] = (uint.MaxValue, 4279770406u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amO()] = (4292995056u, 4278848786u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abY()] = (uint.MaxValue, 4294440949u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCi()] = (3221087882u, 3221087882u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amo()] = (4294286859u, 4294286859u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as()] = (4278918193u, 4294112762u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bZ()] = (4281549914u, 4291416799u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq()] = (4283062896u, 4288917698u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bw()] = (4284181376u, 4287470253u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba()] = (4293126384u, 4280692025u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bs()] = (4280571845u, 4282216424u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amP()] = (4279648154u, 4284188400u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br()] = (4280571845u, 4287607029u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BT()] = (4293127163u, 4280101445u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR()] = (4293586934u, 4280494646u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aT()] = (4292863728u, 4281021249u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bg()] = (4291022298u, 4282008404u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQ()] = (4294898631u, 4281542924u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aR()] = (4286067983u, 4294829706u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar()] = (4289995544u, 4294537318u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aq()] = (4294831338u, 4281998623u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bL()] = (4293261034u, 4279578655u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bz()] = (4280187450u, 4286505632u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBE()] = (4280252986u, 4284212612u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abH()] = (4287257106u, 4293510250u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amp()] = (4294964960u, 4281082896u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amQ()] = (4294041522u, 4283054870u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amq()] = (1376459825u, 2147483648u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amR()] = (168500273u, 4280692025u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amr()] = (4294441468u, 4280955456u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amS()] = (4293126384u, 4280297268u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()] = (uint.MaxValue, 4279308564u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()] = (4278918193u, 4294243573u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv()] = (4284181376u, 4288782762u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adu()] = (4294046968u, 352321535u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY()] = (4293323762u, 620756991u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC()] = (4293126384u, 402653183u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ams()] = (4280571845u, 4294243573u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aKk()] = (4287257106u, 4293510250u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amT()] = (uint.MaxValue, 4279308564u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amt()] = (691065176u, 691065176u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afA()] = (4279732794u, 4281389400u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amU()] = (620709178u, 620709178u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afa()] = (4291307550u, 4294928737u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amu()] = (4290920716u, 4294942474u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJa()] = (4280571845u, 4284189941u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiW()] = (4280571845u, 4286555893u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amV()] = (438589381u, 780117749u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amv()] = (438589381u, 696231669u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amW()] = (348661790u, 788481338u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amw()] = (452937018u, 452937018u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amX()] = (4291307550u, 4294919482u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amx()] = (4291816121u, 4280694573u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amY()] = (4290791274u, 4294419126u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cs()] = (4286555893u, 4286555893u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bC()] = (4281389400u, 4281389400u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amy()] = (4294538006u, 4294538006u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam()] = (4294919482u, 4294919482u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amZ()] = (4294956554u, 4294956554u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCb()] = (4294942474u, 4294942474u),
			[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adz()] = (4282216424u, 4282216424u)
		};

		private const string m_A = "CardShadowOpacity";

		private static readonly (string Key, string App, string Island)[] m_A = new(string, string, string)[7]
		{
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amz(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aS(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV()),
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNA(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@as(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adV()),
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ci(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bq(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adv()),
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNa(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ba(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afC()),
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNB(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BR(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFY()),
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNb(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Br(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ams()),
			(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNC(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ar(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aam())
		};

		private const int m_A = 20;

		internal static IReadOnlyCollection<string> Keys
		{
			get
			{
				List<string> list = new List<string>();
				list.AddRange(g.m_A.Keys);
				list.Add(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amM());
				list.AddRange(g.m_A.Select(((string Key, string App, string Island) tuple) => tuple.Key));
				return new F<string>(list);
			}
		}

		public static void A(ResourceDictionary P_0)
		{
			FontFamily fontFamily = new FontFamily(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aV()), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaX());
			TextElement.FontFamilyProperty.OverrideMetadata(typeof(Window), new FrameworkPropertyMetadata(fontFamily, FrameworkPropertyMetadataOptions.Inherits));
			Type[] array = new Type[2]
			{
				typeof(ToolTip),
				typeof(ContextMenu)
			};
			foreach (Type type in array)
			{
				Style style = new Style(type, P_0[type] as Style);
				style.Setters.Add(new Setter(Control.FontFamilyProperty, fontFamily));
				P_0[type] = style;
			}
		}

		public static void A(ResourceDictionary P_0, ResourceDictionary? palette, bool P_2)
		{
			if (palette != null)
			{
				(string, string, string)[] array = g.m_A;
				for (int num = 0; num < array.Length; num++)
				{
					(string, string, string) tuple = array[num];
					string item = tuple.Item1;
					string item2 = tuple.Item2;
					string item3 = tuple.Item3;
					P_0[item] = palette[P_2 ? item3 : item2];
				}
			}
		}

		internal static IEnumerable<(string Key, Color Color)> A()
		{
			return from keyValuePair in g.m_A
				where keyValuePair.Key.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amm(), StringComparison.Ordinal)
				select (Key: keyValuePair.Key, Color.FromArgb((byte)(keyValuePair.Value.Dark >> 24), (byte)(keyValuePair.Value.Dark >> 16), (byte)(keyValuePair.Value.Dark >> 8), (byte)keyValuePair.Value.Dark));
		}

		public static bool A(ThemePreference P_0)
		{
			return P_0 switch
			{
				ThemePreference.Dark => true, 
				ThemePreference.Light => false, 
				_ => a(), 
			};
		}

		public static void A(ResourceDictionary P_0, bool P_1, bool P_2 = true)
		{
			P_0[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amM()] = (P_1 ? 0.12 : 0.06);
			foreach (KeyValuePair<string, (uint, uint)> item3 in g.m_A)
			{
				item3.Deconstruct(out var key, out var value);
				(uint, uint) tuple = value;
				string text = key;
				uint item = tuple.Item1;
				uint item2 = tuple.Item2;
				uint num = ((text.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amm(), StringComparison.Ordinal) ? P_2 : P_1) ? item2 : item);
				Color color = Color.FromArgb((byte)(num >> 24), (byte)(num >> 16), (byte)(num >> 8), (byte)num);
				if (P_0[text] is SolidColorBrush { IsFrozen: false } solidColorBrush)
				{
					solidColorBrush.BeginAnimation(SolidColorBrush.ColorProperty, Motion.Enabled ? new ColorAnimation(color, TimeSpan.FromMilliseconds(350L)) : null);
					if (!Motion.Enabled)
					{
						solidColorBrush.Color = color;
					}
				}
				else
				{
					P_0[text] = new SolidColorBrush(color);
				}
			}
			A(P_0, P_0, false);
		}

		public static void A(Window P_0, bool P_1)
		{
			nint handle = new WindowInteropHelper(P_0).Handle;
			if (handle != IntPtr.Zero)
			{
				int num = (P_1 ? 1 : 0);
				A(handle, 20, ref num, 4);
			}
		}

		private static bool a()
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amN());
			return registryKey?.GetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amn()) is int num && num == 0;
		}

		[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
		private static extern int A(nint P_0, int P_1, ref int P_2, int P_3);
	}
}
namespace c
{
	internal sealed class G(string path, ICompanionLog log)
	{
		private sealed class A
		{
			[CompilerGenerated]
			private List<e>? A;

			[CompilerGenerated]
			private List<F>? A;

			public List<e>? Folders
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

			public List<F>? Bookmarks
			{
				[CompilerGenerated]
				get
				{
					return A;
				}
				[CompilerGenerated]
				set
				{
					A = value;
				}
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<F, string> A;

			public static Func<e, int> A;

			internal string A(F P_0)
			{
				return P_0.Path;
			}

			internal int A(e P_0)
			{
				return P_0.ColorIndex;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			internal bool A(F P_0)
			{
				return P_0.FolderId == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			internal bool A(F P_0)
			{
				return P_0.FolderId == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public string A;

			internal bool A(e P_0)
			{
				return P_0.Id != this.A;
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public string A;

			internal bool A(F P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public string A;

			public F A;

			internal bool A(F P_0)
			{
				return P_0.Id == this.A;
			}

			internal bool a(F P_0)
			{
				return string.Equals(P_0.Path, this.A.Path, StringComparison.OrdinalIgnoreCase);
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public string A;

			internal bool A(e P_0)
			{
				return P_0.Id == this.A;
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public string A;

			internal bool A(e P_0)
			{
				return P_0.Id == this.A;
			}

			internal F A(F P_0)
			{
				if (!(P_0.FolderId == this.A))
				{
					return P_0;
				}
				F obj = P_0.A();
				obj.FolderId = null;
				return obj;
			}
		}

		[CompilerGenerated]
		private string m_A = path;

		[CompilerGenerated]
		private ICompanionLog m_A = log;

		public const string a = "bookmarks.bin";

		private const string m_B = "bookmarks";

		public static readonly IReadOnlyList<string> A = new e<string>(new string[7]
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPt(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPU(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPu(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPV(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPv(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCR(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPW()
		});

		private List<e> m_A = new List<e>();

		private List<F> m_A = new List<F>();

		[CompilerGenerated]
		private Action? m_A;

		public IReadOnlyList<e> Folders => this.m_A;

		public IReadOnlyList<F> Bookmarks => this.m_A;

		public int Count => this.m_A.Count;

		public bool IsFull
		{
			get
			{
				int? maxBookmarks = global::C.e.MaxBookmarks;
				if (maxBookmarks.HasValue)
				{
					int valueOrDefault = maxBookmarks.GetValueOrDefault();
					return this.m_A.Count >= valueOrDefault;
				}
				return false;
			}
		}

		public bool FoldersFull
		{
			get
			{
				int? maxBookmarkFolders = global::C.e.MaxBookmarkFolders;
				if (maxBookmarkFolders.HasValue)
				{
					int valueOrDefault = maxBookmarkFolders.GetValueOrDefault();
					return this.m_A.Count >= valueOrDefault;
				}
				return false;
			}
		}

		public event Action? Changed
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

		public int A(string? P_0)
		{
			return this.m_A.Count((F f2) => f2.FolderId == P_0);
		}

		public IEnumerable<F> a(string? folderId)
		{
			return this.m_A.Where((F P_0) => P_0.FolderId == folderId);
		}

		public static string A(e P_0)
		{
			return G.A[P_0.ColorIndex % G.A.Count];
		}

		public void A()
		{
			try
			{
				if (File.Exists(this.path))
				{
					A a2 = JsonSerializer.Deserialize<A>(DpapiProtector.Unprotect(File.ReadAllBytes(this.path), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPS()));
					if (a2 != null)
					{
						this.m_A = a2.Folders ?? new List<e>();
						this.m_A = a2.Bookmarks ?? new List<F>();
					}
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException || ex is JsonException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPs(), ex);
			}
		}

		public f A(IEnumerable<string> P_0, string? folderId, DateTimeOffset P_2)
		{
			if (folderId != null && this.m_A.All((e e2) => e2.Id != folderId))
			{
				folderId = null;
			}
			HashSet<string> hashSet = new HashSet<string>(from f2 in a(folderId)
				select f2.Path, StringComparer.OrdinalIgnoreCase);
			List<F> list = new List<F>();
			int num = 0;
			foreach (string item in P_0)
			{
				bool flag = Directory.Exists(item);
				if ((!flag && !File.Exists(item)) || !hashSet.Add(item))
				{
					continue;
				}
				int? maxBookmarks = global::C.e.MaxBookmarks;
				if (maxBookmarks.HasValue)
				{
					int valueOrDefault = maxBookmarks.GetValueOrDefault();
					if (this.m_A.Count + list.Count >= valueOrDefault)
					{
						num++;
						continue;
					}
				}
				list.Add(new F(Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS()), item, flag, folderId, P_2));
			}
			if (list.Count > 0)
			{
				this.m_A.InsertRange(0, list);
				a();
			}
			return new f(list.Count, num);
		}

		public void B(string P_0)
		{
			if (this.m_A.RemoveAll((F f2) => f2.Id == P_0) > 0)
			{
				a();
			}
		}

		public void A(string P_0, string? folderId)
		{
			int num = this.m_A.FindIndex((F f2) => f2.Id == P_0);
			if (num >= 0 && !(this.m_A[num].FolderId == folderId))
			{
				F A = this.m_A[num];
				if (a(folderId).Any((F f2) => string.Equals(f2.Path, A.Path, StringComparison.OrdinalIgnoreCase)))
				{
					this.m_A.RemoveAt(num);
				}
				else
				{
					List<F> list = this.m_A;
					F obj = A.A();
					obj.FolderId = folderId;
					list[num] = obj;
				}
				a();
			}
		}

		public e? b(string P_0)
		{
			P_0 = P_0.Trim();
			if (P_0.Length == 0 || FoldersFull)
			{
				return null;
			}
			int colorIndex = ((this.m_A.Count != 0) ? (this.m_A.Max((e e3) => e3.ColorIndex) + 1) : 0);
			e e2 = new e(Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS()), P_0, colorIndex);
			this.m_A.Add(e2);
			a();
			return e2;
		}

		public void a(string P_0, string P_1)
		{
			P_1 = P_1.Trim();
			int num = this.m_A.FindIndex((e e2) => e2.Id == P_0);
			if (num >= 0 && P_1.Length > 0 && P_1 != this.m_A[num].Name)
			{
				List<e> list = this.m_A;
				e obj = this.m_A[num].A();
				obj.Name = P_1;
				list[num] = obj;
				a();
			}
		}

		public void C(string P_0)
		{
			if (this.m_A.RemoveAll((e e2) => e2.Id == P_0) == 0)
			{
				return;
			}
			this.m_A = this.m_A.Select(delegate(F f2)
			{
				if (f2.FolderId == P_0)
				{
					F obj = f2.A();
					obj.FolderId = null;
					return obj;
				}
				return f2;
			}).ToList();
			a();
		}

		private void a()
		{
			try
			{
				byte[] bytes = DpapiProtector.Protect(JsonSerializer.SerializeToUtf8Bytes(new A
				{
					Folders = this.m_A,
					Bookmarks = this.m_A
				}), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPS());
				Directory.CreateDirectory(Path.GetDirectoryName(this.path));
				string text = this.path + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP();
				File.WriteAllBytes(text, bytes);
				File.Move(text, this.path, overwrite: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
			{
				this.log.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPT(), ex);
			}
			this.m_A?.Invoke();
		}
	}
	[CompilerGenerated]
	internal sealed class g
	{
		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 3)]
		internal struct A
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 5)]
		internal struct a
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 7)]
		internal struct B
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 12)]
		internal struct b
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 16)]
		internal struct C
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 22)]
		internal struct c
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 24)]
		internal struct D
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
		internal struct d
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 48)]
		internal struct E
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 56)]
		internal struct e
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 64)]
		internal struct F
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 96)]
		internal struct f
		{
		}

		internal static readonly c A/* Not supported: data(2E 00 2C 00 3B 00 3A 00 21 00 3F 00 29 00 5D 00 7D 00 27 00 22 00) */;

		internal static readonly a A/* Not supported: data(57 45 42 50 00) */;

		internal static readonly a a/* Not supported: data(66 74 79 70 00) */;

		internal static readonly D A/* Not supported: data(00 00 00 00 00 00 24 C0 00 00 00 00 00 00 20 40 00 00 00 00 00 00 00 C0) */;

		internal static readonly d A/* Not supported: data(00 00 00 00 00 00 5A 40 00 00 00 00 00 C0 62 40 00 00 00 00 00 80 68 40 00 00 00 00 00 40 6E 40) */;

		internal static readonly long A/* Not supported: data(89 50 4E 47 0D 0A 1A 0A) */;

		internal static readonly b A/* Not supported: data(02 00 00 00 04 00 00 00 08 00 00 00) */;

		internal static readonly d a/* Not supported: data(00 00 00 00 00 00 F8 FF 00 00 00 00 00 00 F8 FF 00 00 00 00 00 00 F8 FF 00 00 00 00 00 00 F8 FF) */;

		internal static readonly B A/* Not supported: data(47 49 46 38 37 61 00) */;

		internal static readonly long a/* Not supported: data(D0 CF 11 E0 A1 B1 1A E1) */;

		internal static readonly A A/* Not supported: data(FF D8 FF) */;

		internal static readonly d B/* Not supported: data(00 00 00 00 00 00 E0 3F 9A 99 99 99 99 99 E9 3F 33 33 33 33 33 33 E3 3F 66 66 66 66 66 66 D6 3F) */;

		internal static readonly d b/* Not supported: data(00 00 00 00 00 00 3A C0 00 00 00 00 00 00 36 40 00 00 00 00 00 00 18 C0 00 00 00 00 00 00 3E 40) */;

		internal static readonly e A/* Not supported: data(00 00 00 00 00 00 00 00 9A 99 99 99 99 99 C9 3F 9A 99 99 99 99 99 D9 3F 33 33 33 33 33 33 E3 3F 9A 99 99 99 99 99 E9 3F CD CC CC CC CC CC EC 3F 00 00 00 00 00 00 F0 3F) */;

		internal static readonly b a/* Not supported: data(48 00 00 00 96 00 00 00 2C 01 00 00) */;

		internal static readonly C A/* Not supported: data(C8 00 00 00 FA 00 00 00 4A 01 00 00 F4 01 00 00) */;

		internal static readonly E A/* Not supported: data(00 00 00 00 00 00 2C 40 00 00 00 00 00 00 36 40 00 00 00 00 00 00 3E 40 00 00 00 00 00 00 46 40 00 00 00 00 00 00 4F 40 00 00 00 00 00 80 50 40) */;

		internal static readonly f A/* Not supported: data(00 00 00 00 00 00 14 40 00 00 00 00 00 00 22 40 00 00 00 00 00 00 2A 40 00 00 00 00 00 00 20 40 00 00 00 00 00 00 26 40 00 00 00 00 00 00 18 40 00 00 00 00 00 00 28 40 00 00 00 00 00 00 1C 40 00 00 00 00 00 00 24 40 00 00 00 00 00 00 10 40 00 00 00 00 00 00 22 40 00 00 00 00 00 00 18 40) */;

		internal static readonly B a/* Not supported: data(47 49 46 38 39 61 00) */;

		internal static readonly a B/* Not supported: data(52 49 46 46 00) */;

		internal static readonly D a/* Not supported: data(00 00 00 00 00 00 F0 3F 9A 99 99 99 99 99 E9 3F 33 33 33 33 33 33 E3 3F) */;

		internal static readonly a b/* Not supported: data(47 49 46 38 00) */;

		internal static readonly C a/* Not supported: data(00 00 00 00 FA 00 00 00 F4 01 00 00 78 00 00 00) */;

		internal static readonly b B/* Not supported: data(08 00 00 00 A2 00 00 00 56 03 00 00) */;

		internal static readonly d C/* Not supported: data(03 00 00 00 06 00 00 00 09 00 00 00 0C 00 00 00 01 00 00 00 04 00 00 00 02 00 00 00 08 00 00 00) */;

		internal static readonly F A/* Not supported: data(00 00 00 00 00 00 22 40 00 00 00 00 00 00 36 40 00 00 00 00 00 00 2C 40 00 00 00 00 00 00 3B 40 00 00 00 00 00 00 26 40 00 00 00 00 00 00 33 40 00 00 00 00 00 00 39 40 00 00 00 00 00 00 20 40) */;

		internal static readonly int A/* Not supported: data(50 4E 47 00) */;

		internal static ReadOnlySpan<a> A<A, a>(in A buffer, int P_1)
		{
			return MemoryMarshal.CreateReadOnlySpan(in Unsafe.As<A, a>(ref Unsafe.AsRef(in buffer)), P_1);
		}

		internal static ref a a<A, a>(ref A P_0, int P_1)
		{
			return ref Unsafe.Add(ref Unsafe.As<A, a>(ref P_0), P_1);
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using C;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Island;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Core.Storage;
using Velopack;
using b;
using c;

namespace CBoard.Windows.App;

public class App : Application, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static VelopackHook A;

		public static VelopackHook a;

		public static Func<char, bool> A;

		internal void A(SemanticVersion P_0)
		{
			App.a();
		}

		internal void a(SemanticVersion P_0)
		{
			B();
		}

		internal bool A(char P_0)
		{
			switch (P_0)
			{
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				return true;
			default:
				return false;
			}
		}
	}

	private global::C.f? m_A;

	private global::c.k? m_A;

	private global::c.E? m_A;

	private global::b.Y? m_A;

	private global::C.E? m_A;

	[CompilerGenerated]
	private ICompanionLog? m_A;

	private readonly List<string> m_A = new List<string>();

	private bool m_A;

	private const int m_A = -2003303418;

	private bool m_a;

	private bool m_B;

	internal ICompanionLog? Log
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		private set
		{
			this.m_A = companionLog;
		}
	}

	[STAThread]
	private static void A()
	{
		VelopackApp.Build().OnAfterInstallFastCallback(delegate
		{
			a();
		}).OnBeforeUninstallFastCallback(delegate
		{
			B();
		})
			.Run();
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}

	private static void a()
	{
		try
		{
			global::b.x.A().A(true);
		}
		catch (Exception)
		{
		}
	}

	private static void B()
	{
		try
		{
			global::b.x.A().A(false);
		}
		catch (Exception)
		{
		}
		try
		{
			global::C.c.A().B();
		}
		catch (Exception)
		{
		}
		foreach (AgentHookInstaller value in global::B.U.E().Values)
		{
			try
			{
				value.Uninstall();
			}
			catch (Exception)
			{
			}
		}
	}

	protected override async void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		EventManager.RegisterClassHandler(typeof(Window), UIElement.MouseDownEvent, new MouseButtonEventHandler(OnWindowBackgroundMouseDown));
		string[] array = global::C.c.A(e.Args);
		this.m_A = global::C.f.A(delegate
		{
			this.m_A?.l();
		}, A, array);
		if (this.m_A == null)
		{
			Shutdown();
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			A(text);
		}
		LocalFiles localFiles = LocalFiles.ForCurrentUser();
		global::b.w w = global::b.w.A(localFiles);
		this.m_A = new global::b.Y(localFiles, w.CrashReportingEnabled, global::b.Y.A(), null, w.UsageTrackingEnabled);
		this.m_A = new global::C.E(base.Dispatcher, this.m_A, () => this.m_A?.I() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ak());
		w.CrashReportingEnabled = this.m_A.PreferenceEnabled;
		w.UsageTrackingEnabled = this.m_A.UsageEnabled;
		base.DispatcherUnhandledException += OnDispatcherUnhandledException;
		global::b.y y = (global::b.y)(Log = new global::b.y(Path.Combine(localFiles.RootDirectory, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPw()), this.m_A));
		y.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akI());
		this.m_A = new global::c.E();
		LanCompanionService service = new LanCompanionService(new LanOptions(Environment.MachineName, b()), new LanAddressProvider(), new global::B.j(y), new DpapiLanPairingStore(localFiles, y), new FileDedupeStateStore(localFiles, y, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPX()), this.m_A, TimeProvider.System, y);
		global::C.g.A(base.Resources);
		global::C.g.A(base.Resources, global::C.g.A(w.Theme), !w.IslandLight);
		global::C.A.A(w.Language);
		global::B.U island = new global::B.U(global::B.U.E(), new global::C.w(localFiles.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPx()), y), new global::B.d(localFiles.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPY()), y), new global::c.G(localFiles.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPy()), y), new global::C.R(localFiles.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPZ()), y), y, base.Dispatcher);
		this.m_A = new global::c.k(service, w, global::b.x.A(), island, localFiles, y, base.Dispatcher, base.Shutdown, this.m_A);
		bool flag = ((ReadOnlySpan<string>)e.Args).Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aj(), (IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase);
		await this.m_A.N(flag || array.Length != 0);
		this.m_A.A(flag);
		lock (this.m_A)
		{
			this.m_A = true;
			foreach (string item in this.m_A)
			{
				this.m_A.f(item);
			}
			this.m_A.Clear();
		}
		if (LocalFiles.Profile != null)
		{
			return;
		}
		try
		{
			if (global::C.c.A().a())
			{
				y.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPz());
			}
		}
		catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? 1 : 0) != 0)
		{
			y.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.apA(), ex);
		}
	}

	private void A(string P_0)
	{
		lock (this.m_A)
		{
			if (this.m_A)
			{
				this.m_A.f(P_0);
			}
			else
			{
				this.m_A.Add(P_0);
			}
		}
	}

	internal static bool A(Exception P_0)
	{
		while (P_0 is TypeInitializationException)
		{
			Exception innerException = P_0.InnerException;
			if (innerException == null)
			{
				break;
			}
			P_0 = innerException;
		}
		if (P_0 is COMException)
		{
			if (P_0.HResult == -2003303418)
			{
				goto IL_0038;
			}
		}
		else if (P_0 is OutOfMemoryException)
		{
			goto IL_0038;
		}
		return false;
		IL_0038:
		return true;
	}

	private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		if (!A(e.Exception))
		{
			this.m_A?.OnDispatcherUnhandledException(sender, e);
			return;
		}
		e.Handled = true;
		if (!this.m_a)
		{
			this.m_a = true;
			this.m_A?.A(e.Exception, true);
			Shutdown();
		}
	}

	private static void OnWindowBackgroundMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is Window window && Keyboard.FocusedElement is TextBoxBase { IsMouseOver: false } textBoxBase && window.IsAncestorOf(textBoxBase))
		{
			FocusManager.SetFocusedElement(window, null);
			window.Focus();
		}
	}

	private static string b()
	{
		string text = Environment.MachineName.ToLowerInvariant();
		int length = text.Length;
		if (length <= 0 || length > 63 || !text.All(delegate(char P_0)
		{
			switch (P_0)
			{
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				return true;
			default:
				return false;
			}
		}))
		{
			return string.Empty;
		}
		return text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJ();
	}

	protected override void OnExit(ExitEventArgs e)
	{
		try
		{
			this.m_A?.Dispose();
			this.m_A?.Dispose();
			base.OnExit(e);
		}
		finally
		{
			this.m_A?.Dispose();
			this.m_A?.Dispose();
			if (this.m_a)
			{
				string processPath = Environment.ProcessPath;
				if (processPath != null)
				{
					try
					{
						Process.Start(processPath, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aj());
					}
					catch (Exception)
					{
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_B)
		{
			this.m_B = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aK(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void A(int P_0, object P_1)
	{
		this.m_B = true;
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}

	[CompilerGenerated]
	private void C()
	{
		this.m_A?.l();
	}

	[CompilerGenerated]
	private string c()
	{
		return this.m_A?.I() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ak();
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private void A(StartupEventArgs P_0)
	{
		base.OnStartup(P_0);
	}
}

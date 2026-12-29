using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Share;
using CBoard.Windows.Core.Companion;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Core.Storage;
using CBoard.Windows.Office.Pdf;
using CBoard.Windows.Office.Pdf.Annotations;
using a;

namespace A
{
	internal sealed class O : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			internal Bitmap A()
			{
				return O.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQN());
			}

			internal Bitmap a()
			{
				return O.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQn());
			}

			internal Bitmap B()
			{
				return O.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQO());
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public O A;

			public Func<bool> A;

			internal void A()
			{
				this.A.m_a?.Invoke();
			}

			internal void a()
			{
				this.A.m_A?.Invoke();
			}

			internal void B()
			{
				this.A.m_B?.Invoke();
			}

			internal void b()
			{
				this.A.b?.Invoke();
			}

			internal void C()
			{
				this.A.C?.Invoke();
			}

			internal void c()
			{
				this.A.m_A?.Invoke(!this.A.m_B.IsChecked);
			}

			internal void D()
			{
				this.A.c?.Invoke();
			}

			internal void d()
			{
				this.A.D?.Invoke();
			}

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				if (PresentationSource.FromVisual(this.A.m_A) is HwndSource hwndSource)
				{
					O.a(hwndSource.Handle);
				}
			}

			internal void A(object? _, MouseEventArgs P_1)
			{
				if (P_1.Button == MouseButtons.Left)
				{
					this.A.m_A?.Invoke();
				}
			}

			internal void a(object? _, MouseEventArgs P_1)
			{
				if (P_1.Button == MouseButtons.Right)
				{
					this.A.m_B.IsChecked = this.A();
					this.A.m_A.IsOpen = true;
				}
			}

			internal void A(object? _, EventArgs P_1)
			{
				if (this.A.m_a)
				{
					this.A.D?.Invoke();
				}
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public Action A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A();
			}
		}

		private readonly NotifyIcon m_A;

		private readonly System.Windows.Controls.ContextMenu m_A;

		private readonly System.Windows.Controls.MenuItem m_A;

		private readonly System.Windows.Controls.MenuItem m_a;

		private readonly System.Windows.Controls.MenuItem m_B;

		private readonly System.Windows.Controls.MenuItem b;

		private readonly System.Windows.Controls.MenuItem C;

		private readonly System.Windows.Controls.MenuItem c;

		private readonly System.Windows.Controls.MenuItem D;

		private bool m_A;

		private readonly System.Windows.Controls.MenuItem d;

		private readonly System.Windows.Controls.MenuItem E;

		private string? m_A;

		private bool m_a;

		private CompanionSnapshot? m_A;

		private Icon? m_A;

		private (System.Drawing.Color Status, bool Premium, bool Dark)? m_A;

		private bool m_B;

		private bool b;

		private static readonly Lazy<Bitmap> m_A = new Lazy<Bitmap>(() => A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQN()));

		private static readonly Lazy<Bitmap> m_a = new Lazy<Bitmap>(() => A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQn()));

		private static readonly Lazy<Bitmap> m_B = new Lazy<Bitmap>(() => A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQO()));

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action? m_a;

		[CompilerGenerated]
		private Action? m_B;

		[CompilerGenerated]
		private Action? b;

		[CompilerGenerated]
		private Action? C;

		[CompilerGenerated]
		private Action<bool>? m_A;

		[CompilerGenerated]
		private Action? c;

		[CompilerGenerated]
		private Action? D;

		public event Action? OpenRequested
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

		public event Action? ToolsRequested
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

		public event Action? RecordRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref b, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref b, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? PairRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref C, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref C, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action<bool>? AutostartToggled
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

		public event Action? ExitRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = c;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref c, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = c;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref c, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? UpdateRequested
		{
			[CompilerGenerated]
			add
			{
				Action action = D;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref D, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = D;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref D, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		private static Bitmap A(string P_0)
		{
			Stream stream = System.Windows.Application.GetResourceStream(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.db() + P_0)).Stream;
			using (stream)
			{
				return new Bitmap(stream);
			}
		}

		public O(Func<bool> isAutostartEnabled)
		{
			O A = this;
			this.m_A = new System.Windows.Controls.MenuItem
			{
				IsEnabled = false
			};
			this.C = O.A(global::a.A.Tools_Title, delegate
			{
				A.m_a?.Invoke();
			});
			this.b = O.A(global::a.A.Tray_Open, delegate
			{
				A.m_A?.Invoke();
			});
			this.b.FontWeight = FontWeights.Bold;
			this.c = O.A(global::a.A.Tray_Screenshot, delegate
			{
				A.m_B?.Invoke();
			});
			this.D = O.A(global::a.A.Tray_Record, delegate
			{
				A.b?.Invoke();
			});
			this.m_a = O.A(global::a.A.Tray_Pair, delegate
			{
				A.C?.Invoke();
			});
			this.m_B = O.A(global::a.A.Tray_StartWithWindows, delegate
			{
				A.m_A?.Invoke(!A.m_B.IsChecked);
			});
			d = O.A(global::a.A.Tray_Exit, delegate
			{
				A.c?.Invoke();
			});
			d.Tag = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bI();
			E = O.A(string.Empty, delegate
			{
				A.D?.Invoke();
			});
			E.Visibility = Visibility.Collapsed;
			this.m_A = new System.Windows.Controls.ContextMenu
			{
				Placement = PlacementMode.MousePoint
			};
			System.Windows.Controls.Control[] array = new System.Windows.Controls.Control[11]
			{
				this.m_A,
				E,
				new Separator(),
				this.C,
				this.b,
				this.c,
				this.D,
				this.m_a,
				this.m_B,
				new Separator(),
				d
			};
			foreach (System.Windows.Controls.Control newItem in array)
			{
				this.m_A.Items.Add(newItem);
			}
			this.m_A.Opened += delegate
			{
				if (PresentationSource.FromVisual(A.m_A) is HwndSource hwndSource)
				{
					a(hwndSource.Handle);
				}
			};
			this.m_A = new NotifyIcon
			{
				Visible = false
			};
			this.m_A.MouseClick += delegate(object? _, MouseEventArgs P_1)
			{
				if (P_1.Button == MouseButtons.Left)
				{
					A.m_A?.Invoke();
				}
			};
			this.m_A.MouseUp += delegate(object? _, MouseEventArgs P_1)
			{
				if (P_1.Button == MouseButtons.Right)
				{
					A.m_B.IsChecked = isAutostartEnabled();
					A.m_A.IsOpen = true;
				}
			};
			this.m_A.BalloonTipClicked += delegate
			{
				if (A.m_a)
				{
					A.D?.Invoke();
				}
			};
		}

		private static System.Windows.Controls.MenuItem A(string P_0, Action P_1)
		{
			System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Header = P_0;
			menuItem.Click += delegate
			{
				P_1();
			};
			return menuItem;
		}

		public void A()
		{
			this.m_A.Visible = true;
		}

		public void A(bool P_0)
		{
			this.m_A = P_0;
			this.D.Header = (P_0 ? global::a.A.Tray_StopRecording : global::a.A.Tray_Record);
		}

		public void a()
		{
			this.b.Header = global::a.A.Tray_Open;
			this.C.Header = global::a.A.Tools_Title;
			this.c.Header = global::a.A.Tray_Screenshot;
			A(this.m_A);
			this.m_B.Header = global::a.A.Tray_StartWithWindows;
			d.Header = global::a.A.Tray_Exit;
			a(this.m_A);
			CompanionSnapshot companionSnapshot = this.m_A;
			if ((object)companionSnapshot != null)
			{
				A(companionSnapshot, this.m_B, this.b);
			}
		}

		public void A(CompanionSnapshot P_0, bool P_1, bool P_2)
		{
			this.m_A = P_0;
			this.m_B = P_1;
			this.b = P_2;
			if (!global::C.H.A)
			{
				System.Windows.Controls.MenuItem menuItem = this.m_A;
				Visibility visibility = (this.m_a.Visibility = Visibility.Collapsed);
				menuItem.Visibility = visibility;
				this.m_A.Text = global::a.A.AppTitle;
				A(System.Drawing.Color.Transparent);
			}
			else
			{
				var (text, color) = A(P_0);
				this.m_A.Header = text;
				this.m_a.Header = ((P_0.Mode == CompanionMode.Paired) ? global::a.A.Tray_Repair : global::a.A.Tray_Pair);
				string text2 = global::a.A.AppTitle + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dC() + text;
				this.m_A.Text = ((text2.Length > 127) ? text2.Substring(0, 127) : text2);
				A(color);
			}
		}

		public void A(string P_0, string P_1)
		{
			this.m_a = false;
			this.m_A.ShowBalloonTip(4000, P_0, P_1, ToolTipIcon.None);
		}

		public void a(string? P_0)
		{
			this.m_A = P_0;
			E.Visibility = ((P_0 == null) ? Visibility.Collapsed : Visibility.Visible);
			E.Header = ((P_0 == null) ? string.Empty : global::a.A.A(global::a.A.Tray_Update, P_0));
		}

		public void B(string P_0)
		{
			A(global::a.A.Toast_UpdateTitle, global::a.A.A(global::a.A.Toast_UpdateBody, P_0));
			this.m_a = true;
		}

		public void Dispose()
		{
			this.m_A.Visible = false;
			this.m_A.Dispose();
			this.m_A?.Dispose();
		}

		public static (string Text, System.Drawing.Color Color) A(CompanionSnapshot P_0)
		{
			switch (P_0.Mode)
			{
			case CompanionMode.Pairing:
				return (Text: global::a.A.Status_Pairing, Color: System.Drawing.Color.FromArgb(36, 87, 197));
			case CompanionMode.Unpaired:
				if (P_0.Connection == ConnectionStatus.Revoked)
				{
					return (Text: global::a.A.Status_Revoked, Color: System.Drawing.Color.FromArgb(220, 38, 38));
				}
				return (Text: global::a.A.Status_NotPaired, Color: System.Drawing.Color.FromArgb(156, 163, 175));
			default:
				return P_0.Connection switch
				{
					ConnectionStatus.Connected => (Text: global::a.A.Status_Connected, Color: System.Drawing.Color.FromArgb(22, 163, 74)), 
					ConnectionStatus.Connecting => (Text: global::a.A.Status_Connecting, Color: System.Drawing.Color.FromArgb(217, 119, 6)), 
					ConnectionStatus.Reconnecting => (Text: global::a.A.Status_Reconnecting, Color: System.Drawing.Color.FromArgb(217, 119, 6)), 
					ConnectionStatus.Revoked => (Text: global::a.A.Status_Revoked, Color: System.Drawing.Color.FromArgb(220, 38, 38)), 
					_ => (Text: global::a.A.Status_Disconnected, Color: System.Drawing.Color.FromArgb(156, 163, 175)), 
				};
			}
		}

		private void A(System.Drawing.Color P_0)
		{
			(System.Drawing.Color, bool, bool)? tuple = this.m_A;
			bool flag = this.m_B;
			bool flag2 = this.b;
			bool hasValue = tuple.HasValue;
			if (hasValue)
			{
				if (!hasValue)
				{
					return;
				}
				(System.Drawing.Color, bool, bool) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 == P_0 && valueOrDefault.Item2 == flag && valueOrDefault.Item3 == flag2)
				{
					return;
				}
			}
			Icon? icon = this.m_A;
			this.m_A = A(P_0, this.m_B, this.b);
			this.m_A = (P_0, this.m_B, this.b);
			this.m_A.Icon = this.m_A;
			icon?.Dispose();
		}

		private static Icon A(System.Drawing.Color P_0, bool P_1, bool P_2)
		{
			using Bitmap bitmap = new Bitmap(32, 32);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.Clear(System.Drawing.Color.Transparent);
				Bitmap value = (P_1 ? O.m_a : (P_2 ? O.m_B : O.m_A)).Value;
				float num = 32f * (float)value.Height / (float)value.Width;
				graphics.DrawImage(value, new RectangleF(0f, (32f - num) / 2f, 32f, num));
				if (P_0.A > 0)
				{
					using SolidBrush brush = new SolidBrush(P_0);
					using System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.White, 2f);
					graphics.FillEllipse(brush, 19, 19, 12, 12);
					graphics.DrawEllipse(pen, 19, 19, 12, 12);
				}
			}
			nint hicon = bitmap.GetHicon();
			try
			{
				using Icon icon = Icon.FromHandle(hicon);
				return (Icon)icon.Clone();
			}
			finally
			{
				A(hicon);
			}
		}

		[DllImport("user32.dll", EntryPoint = "DestroyIcon")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0);

		[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool a(nint P_0);
	}
	internal static class o
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, bool> A;

			public static Func<char, bool> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string, bool> A;

			public static Func<string, bool> a;

			internal bool A(string P_0)
			{
				if (!Directory.Exists(P_0))
				{
					return o.a(P_0);
				}
				return true;
			}

			internal bool a(string P_0)
			{
				if (o.A(P_0))
				{
					return File.Exists(P_0);
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public char[] A;

			internal char A(char P_0)
			{
				if (!((ReadOnlySpan<char>)this.A).Contains(P_0))
				{
					return P_0;
				}
				return '_';
			}
		}

		private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dJ(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dj(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dK(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dk(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dL(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dl(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dM(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dm(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dN(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dn(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dO(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@do(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dP()
		};

		public static string? A(IEnumerable<string> P_0)
		{
			return P_0.FirstOrDefault(a);
		}

		public static string? a(IEnumerable<string> P_0)
		{
			return P_0.FirstOrDefault((string text) => Directory.Exists(text) || a(text));
		}

		public static string? B(IEnumerable<string> P_0)
		{
			return P_0.FirstOrDefault((string text) => A(text) && File.Exists(text));
		}

		public static bool A(string P_0)
		{
			return o.m_A.Contains(Path.GetExtension(P_0));
		}

		internal static bool a(string P_0)
		{
			if (!q.A(P_0) && !A(P_0))
			{
				return !Directory.Exists(P_0);
			}
			return false;
		}

		public static string? B(string P_0)
		{
			string text = new string(P_0.Where(char.IsAsciiDigit).ToArray());
			if (text.Length != 6)
			{
				return null;
			}
			return text;
		}

		public static async Task<(string? Path, ReceiveFailure Failure)> A(ShareClient P_0, string P_1, Action<SharedFile> P_2)
		{
			var (sharedFile, item) = await A(P_0, P_1);
			if ((object)sharedFile == null)
			{
				return (Path: null, Failure: item);
			}
			P_2(sharedFile);
			return await A(P_0, sharedFile);
		}

		public static async Task<(SharedFile? File, ReceiveFailure Failure)> A(ShareClient P_0, string P_1)
		{
			try
			{
				SharedFile sharedFile = await P_0.FindFileAsync(P_1, CancellationToken.None);
				return ((object)sharedFile != null) ? (File: sharedFile, Failure: ReceiveFailure.None) : (File: null, Failure: ReceiveFailure.NotFound);
			}
			catch (ShareException ex)
			{
				return (File: null, Failure: (ex.StatusCode == HttpStatusCode.TooManyRequests) ? ReceiveFailure.RateLimited : ReceiveFailure.Failed);
			}
		}

		public static async Task<(string? Path, ReceiveFailure Failure)> A(ShareClient P_0, SharedFile P_1)
		{
			string text2;
			FileStream fileStream;
			string text;
			try
			{
				text = A(A(), P_1.Name);
				text2 = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.df();
				fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return (Path: null, Failure: ReceiveFailure.SaveFailed);
			}
			ReceiveFailure receiveFailure = ReceiveFailure.None;
			await using (fileStream)
			{
				try
				{
					await P_0.DownloadAsync(P_1.Url, fileStream, CancellationToken.None);
				}
				catch (ShareException ex2)
				{
					receiveFailure = ((ex2.StatusCode == HttpStatusCode.NotFound) ? ReceiveFailure.NotFound : ReceiveFailure.Failed);
				}
				catch (IOException)
				{
					receiveFailure = ReceiveFailure.SaveFailed;
				}
			}
			try
			{
				if (receiveFailure == ReceiveFailure.None)
				{
					text = (File.Exists(text) ? A(Path.GetDirectoryName(text), P_1.Name) : text);
					File.Move(text2, text);
					MarkOfTheWeb.Apply(text, P_1.Url);
					return (Path: text, Failure: ReceiveFailure.None);
				}
				File.Delete(text2);
			}
			catch (Exception ex4) when (((ex4 is IOException || ex4 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return (Path: null, Failure: (receiveFailure == ReceiveFailure.None) ? ReceiveFailure.SaveFailed : receiveFailure);
			}
			return (Path: null, Failure: receiveFailure);
		}

		public static void b(string P_0)
		{
			try
			{
				Process.Start(new ProcessStartInfo(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dc(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dD() + P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dx())
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
			}
		}

		internal static string A()
		{
			if (A(new Guid(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dd()), 0u, IntPtr.Zero, out var ptr) == 0)
			{
				try
				{
					string text = Marshal.PtrToStringUni(ptr);
					if (text != null && text.Length > 0)
					{
						return text;
					}
				}
				finally
				{
					Marshal.FreeCoTaskMem(ptr);
				}
			}
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dE());
		}

		internal static string A(string P_0, string P_1)
		{
			char[] A = Path.GetInvalidFileNameChars();
			string text = new string((from c2 in DisplayNames.WithoutFormatCharacters(P_1)
				select (!((ReadOnlySpan<char>)A).Contains(c2)) ? c2 : '_').ToArray()).Trim().TrimEnd('.');
			if (text.Length == 0)
			{
				text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.de();
			}
			string text2 = Path.GetFileNameWithoutExtension(text);
			string extension = Path.GetExtension(text);
			if (C(text2))
			{
				text2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dF() + text2;
			}
			string text3 = Path.Combine(P_0, text2 + extension);
			int num = 1;
			while (File.Exists(text3) || File.Exists(text3 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.df()))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cj());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CK());
				defaultInterpolatedStringHandler.AppendFormatted(extension);
				text3 = Path.Combine(P_0, defaultInterpolatedStringHandler.ToStringAndClear());
				num++;
			}
			return text3;
		}

		private static bool C(string P_0)
		{
			string text = P_0.ToUpperInvariant();
			if ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dG()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dg()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dH()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dh())) || 1 == 0)
			{
				if (P_0.Length == 4 && (P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dI(), StringComparison.OrdinalIgnoreCase) || P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.di(), StringComparison.OrdinalIgnoreCase)))
				{
					return char.IsAsciiDigit(P_0[3]);
				}
				return false;
			}
			return true;
		}

		[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetKnownFolderPath")]
		private static extern int A([MarshalAs(UnmanagedType.LPStruct)] Guid P_0, uint P_1, nint P_2, out nint P_3);
	}
}
namespace a
{
	internal sealed class O(PageSlot page, IEnumerable<PdfMark> marks, double zoom) : FrameworkElement()
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF>, bool> A;

			internal bool A(IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> P_0)
			{
				b b2 = new b
				{
					A = P_0
				};
				return b2.A.All(b2.A);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public PageSlot A;

			public double A;

			public StreamGeometryContext A;

			public LineMark A;

			internal System.Windows.Point A(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return global::a.N.A(this.A, P_0, this.A);
			}

			internal void A(IEnumerable<CBoard.Windows.Office.Pdf.Annotations.PointF> P_0)
			{
				System.Windows.Point[] array = P_0.Select((CBoard.Windows.Office.Pdf.Annotations.PointF pointF) => global::a.N.A(this.A, pointF, this.A)).ToArray();
				this.A.BeginFigure(array[0], isFilled: false, isClosed: false);
				this.A.PolyLineTo(array.Skip(1).ToArray(), isStroked: true, isSmoothJoin: false);
			}

			internal CBoard.Windows.Office.Pdf.Annotations.PointF A(double P_0, ref B P_1)
			{
				return new CBoard.Windows.Office.Pdf.Annotations.PointF((float)((double)this.A.End.X - P_1.A * Math.Cos(P_0)), (float)((double)this.A.End.Y - P_1.A * Math.Sin(P_0)));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct B
		{
			public double A;
		}

		[CompilerGenerated]
		private sealed class b
		{
			public IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> A;

			internal bool A(CBoard.Windows.Office.Pdf.Annotations.PointF P_0)
			{
				return P_0 == this.A[0];
			}
		}

		[CompilerGenerated]
		private PageSlot m_A = page;

		[CompilerGenerated]
		private IEnumerable<PdfMark> m_A = marks;

		[CompilerGenerated]
		private double m_A = zoom;

		internal static readonly System.Windows.Media.FontFamily A = new System.Windows.Media.FontFamily(new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aV()), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaX());

		internal static SolidColorBrush A(System.Drawing.Color P_0)
		{
			return new SolidColorBrush(System.Windows.Media.Color.FromRgb(P_0.R, P_0.G, P_0.B));
		}

		internal static Rect A(PageSlot P_0, PdfMark P_1, double P_2)
		{
			RectF rectF = global::a.N.A(P_1);
			return new Rect(global::a.N.A(P_0, new CBoard.Windows.Office.Pdf.Annotations.PointF(rectF.X, rectF.Y), P_2), global::a.N.A(P_0, new CBoard.Windows.Office.Pdf.Annotations.PointF(rectF.X + rectF.Width, rectF.Y + rectF.Height), P_2));
		}

		internal static Geometry a(PageSlot P_0, PdfMark P_1, double P_2)
		{
			a a2 = new a();
			a2.A = P_0;
			a2.A = P_2;
			if ((P_1 is RectMark || P_1 is TextMark) ? true : false)
			{
				return new RectangleGeometry(A(a2.A, P_1, a2.A));
			}
			if (P_1 is EllipseMark)
			{
				return new EllipseGeometry(A(a2.A, P_1, a2.A));
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			a2.A = streamGeometry.Open();
			try
			{
				if (P_1 is InkMark inkMark)
				{
					foreach (IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> stroke in inkMark.Strokes)
					{
						a2.A(stroke);
					}
				}
				a2.A = P_1 as LineMark;
				if ((object)a2.A != null)
				{
					a2.A(new e<CBoard.Windows.Office.Pdf.Annotations.PointF>(new CBoard.Windows.Office.Pdf.Annotations.PointF[2]
					{
						a2.A.Start,
						a2.A.End
					}));
					if (a2.A.ArrowEnd && a2.A.Start != a2.A.End)
					{
						double num = Math.Atan2(a2.A.End.Y - a2.A.Start.Y, a2.A.End.X - a2.A.Start.X);
						B b2 = default(B);
						b2.A = Math.Max(6.0, a2.A.Width * 4.0);
						a2.A(new e<CBoard.Windows.Office.Pdf.Annotations.PointF>(new CBoard.Windows.Office.Pdf.Annotations.PointF[3]
						{
							a2.A(num - Math.PI / 6.0, ref b2),
							a2.A.End,
							a2.A(num + Math.PI / 6.0, ref b2)
						}));
					}
				}
				return streamGeometry;
			}
			finally
			{
				if (a2.A != null)
				{
					((IDisposable)a2.A).Dispose();
				}
			}
		}

		internal static bool A(PageSlot P_0, PdfMark P_1, System.Windows.Point P_2, double P_3)
		{
			Geometry geometry = a(P_0, P_1, P_3);
			bool flag = ((P_1 is RectMark || P_1 is EllipseMark || P_1 is TextMark) ? true : false);
			if (!flag || !geometry.FillContains(P_2))
			{
				return geometry.StrokeContains(new System.Windows.Media.Pen(System.Windows.Media.Brushes.Black, P_1.Width * P_3 / 0.75 + 8.0), P_2);
			}
			return true;
		}

		protected override void OnRender(DrawingContext dc)
		{
			foreach (PdfMark item in this.marks)
			{
				SolidColorBrush solidColorBrush = A(item.Color);
				dc.PushOpacity(item.Opacity);
				if (item is TextMark { Rect: var rect } textMark)
				{
					System.Windows.Point point = global::a.N.A(this.page, new CBoard.Windows.Office.Pdf.Annotations.PointF(rect.X, rect.Y + rect.Height), this.zoom);
					Vector vector = global::a.N.A(this.page, new CBoard.Windows.Office.Pdf.Annotations.PointF(rect.X + 1f, rect.Y + rect.Height), this.zoom) - point;
					Vector vector2 = global::a.N.A(this.page, new CBoard.Windows.Office.Pdf.Annotations.PointF(rect.X, rect.Y + rect.Height - 1f), this.zoom) - point;
					dc.PushTransform(new MatrixTransform(new System.Windows.Media.Matrix(vector.X, vector.Y, vector2.X, vector2.Y, point.X, point.Y)));
					dc.PushClip(new RectangleGeometry(new Rect(0.0, 0.0, rect.Width, rect.Height)));
					FormattedText formattedText = new FormattedText(textMark.Text, CultureInfo.CurrentCulture, System.Windows.FlowDirection.LeftToRight, new Typeface(global::a.O.A, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), textMark.FontSize, solidColorBrush, VisualTreeHelper.GetDpi(this).PixelsPerDip)
					{
						MaxTextWidth = Math.Max(0.01, rect.Width),
						MaxTextHeight = Math.Max(0.01, rect.Height)
					};
					dc.DrawText(formattedText, default(System.Windows.Point));
					dc.Pop();
					dc.Pop();
				}
				else
				{
					System.Windows.Media.Pen pen = new System.Windows.Media.Pen(solidColorBrush, item.Width * this.zoom / 0.75)
					{
						StartLineCap = PenLineCap.Round,
						EndLineCap = PenLineCap.Round,
						LineJoin = PenLineJoin.Round
					};
					dc.DrawGeometry(null, pen, a(this.page, item, this.zoom));
					if (item is InkMark inkMark)
					{
						foreach (IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> item2 in inkMark.Strokes.Where(delegate(IReadOnlyList<CBoard.Windows.Office.Pdf.Annotations.PointF> P_0)
						{
							b b2 = new b();
							b2.A = P_0;
							return b2.A.All(b2.A);
						}))
						{
							dc.DrawEllipse(solidColorBrush, null, global::a.N.A(this.page, item2[0], this.zoom), pen.Thickness / 2.0, pen.Thickness / 2.0);
						}
					}
				}
				dc.Pop();
			}
		}
	}
	internal sealed class o
	{
		[CompilerGenerated]
		private sealed class A
		{
			public int A;

			internal bool A(int P_0)
			{
				return P_0 >= this.A;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public int A;

			internal bool A(int P_0)
			{
				return P_0 < this.A;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public int A;

			public List<int> A;

			internal bool A(int P_0)
			{
				return P_0 != this.A;
			}

			internal int a(int P_0)
			{
				return this.A.IndexOf(P_0);
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public IReadOnlyList<Rect> A;

			public Rect A;

			internal bool A(int P_0)
			{
				return this.A[P_0].IntersectsWith(this.A);
			}
		}

		private readonly SortedSet<int> m_A = new SortedSet<int>();

		private int m_A = -1;

		internal int[] Pages => this.m_A.ToArray();

		internal bool A(int P_0)
		{
			return this.m_A.Contains(P_0);
		}

		internal void A()
		{
			this.m_A.Clear();
			this.m_A = -1;
		}

		internal void A(int P_0, bool P_1 = false, bool P_2 = false)
		{
			if (P_2 && this.m_A >= 0)
			{
				if (!P_1)
				{
					this.m_A.Clear();
				}
				this.m_A.UnionWith(Enumerable.Range(Math.Min(this.m_A, P_0), Math.Abs(P_0 - this.m_A) + 1));
			}
			else
			{
				if (!this.m_A.Remove(P_0))
				{
					this.m_A.Add(P_0);
				}
				this.m_A = P_0;
			}
		}

		internal static int[] A(IEnumerable<int> P_0, int P_1, int P_2, int P_3)
		{
			List<int> A = (from num in Enumerable.Range(0, P_3)
				where num != P_1
				select num).ToList();
			A.Insert(P_2 - ((P_1 < P_2) ? 1 : 0), P_1);
			return P_0.Select((int item) => A.IndexOf(item)).ToArray();
		}

		internal void A(IEnumerable<int> P_0, IEnumerable<int>? retained = null)
		{
			this.m_A.Clear();
			this.m_A.UnionWith(retained ?? Array.Empty<int>());
			this.m_A.UnionWith(P_0);
			this.m_A = ((this.m_A.Count == 0) ? (-1) : this.m_A.Min);
		}

		internal void A(Rect P_0, IReadOnlyList<Rect> P_1, IEnumerable<int>? retained = null)
		{
			A(from index in Enumerable.Range(0, P_1.Count)
				where P_1[index].IntersectsWith(P_0)
				select index, retained);
		}

		internal void a(int P_0)
		{
			A(Enumerable.Range(0, P_0));
		}

		internal void B(int P_0)
		{
			this.m_A.RemoveWhere((int num) => num >= P_0);
			if (this.m_A >= P_0)
			{
				this.m_A = -1;
			}
		}

		internal int A(int P_0, int P_1)
		{
			if (this.m_A.Count != 0)
			{
				if (P_0 >= 0)
				{
					if (this.m_A.Max != P_1 - 1)
					{
						return this.m_A.Max + 2;
					}
					return -1;
				}
				if (this.m_A.Min != 0)
				{
					return this.m_A.Min - 1;
				}
				return -1;
			}
			return -1;
		}

		internal void b(int P_0)
		{
			int start = P_0 - this.m_A.Count((int num) => num < P_0);
			A(Enumerable.Range(start, this.m_A.Count));
		}
	}
}

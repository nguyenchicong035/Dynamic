using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Office.Pdf;
using Windows.Graphics.Imaging;
using a;

namespace A
{
	internal static class X
	{
		public struct A
		{
			public int A;

			public int a;

			public nint A;

			public int B;

			public int b;
		}

		public struct a
		{
			[MarshalAs(UnmanagedType.Bool)]
			public bool A;

			public int A;

			public int a;

			public nint A;

			public nint a;
		}

		public struct B
		{
			public int A;

			public int a;

			public int B;

			public int b;

			public int C;

			public int c;

			public int D;

			public int d;

			public int E;

			public int e;
		}

		public delegate bool b(nint P_0, nint P_1, nint P_2, nint P_3);

		public const int A = 0;

		public const int a = 1;

		public const int B = 76;

		public const int b = 77;

		public const int C = 78;

		public const int c = 79;

		public static readonly nint A = new IntPtr(-1);

		public const uint A = 64u;

		public const uint a = 16u;

		public const uint B = 13369376u;

		public const uint b = 1073741824u;

		public const int D = 1;

		public const uint C = 3u;

		public const int d = 4;

		public static readonly nint a = new IntPtr(-4);

		[DllImport("user32.dll", EntryPoint = "RegisterHotKey")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1, uint P_2, uint P_3);

		[DllImport("user32.dll", EntryPoint = "UnregisterHotKey")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1);

		[DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
		public static extern int A(int P_0);

		[DllImport("user32.dll", EntryPoint = "SetWindowPos", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

		[DllImport("user32.dll", EntryPoint = "GetDC")]
		public static extern nint A(nint P_0);

		[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
		public static extern int A(nint P_0, nint P_1);

		[DllImport("gdi32.dll", EntryPoint = "BitBlt", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1, int P_2, int P_3, int P_4, nint P_5, int P_6, int P_7, uint P_8);

		[DllImport("gdi32.dll", EntryPoint = "StretchBlt", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1, int P_2, int P_3, int P_4, nint P_5, int P_6, int P_7, int P_8, int P_9, uint P_10);

		[DllImport("gdi32.dll", EntryPoint = "SetStretchBltMode")]
		public static extern int a(nint P_0, int P_1);

		[DllImport("gdi32.dll", EntryPoint = "SetBrushOrgEx")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1, int P_2, nint P_3);

		[DllImport("user32.dll", EntryPoint = "GetCursorInfo")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(ref A P_0);

		[DllImport("user32.dll", EntryPoint = "GetIconInfo")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, out a P_1);

		[DllImport("user32.dll", EntryPoint = "DrawIconEx")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, int P_1, int P_2, nint P_3, int P_4, int P_5, uint P_6, nint P_7, uint P_8);

		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool a(nint P_0);

		[DllImport("user32.dll", EntryPoint = "SetThreadDpiAwarenessContext")]
		public static extern nint B(nint P_0);

		[DllImport("user32.dll", EntryPoint = "EnumDisplayMonitors")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, nint P_1, b P_2, nint P_3);

		[DllImport("user32.dll", EntryPoint = "GetMonitorInfo")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool A(nint P_0, ref B P_1);
	}
	internal sealed class x : Window
	{
		[CompilerGenerated]
		private sealed class A
		{
			public Func<BitmapSource, bool> A;

			public x A;

			internal void A(object P_0, RoutedEventArgs P_1)
			{
				this.A(this.A.m_A);
			}

			internal void a(object P_0, RoutedEventArgs P_1)
			{
				this.A.Close();
			}

			internal void A(object P_0, MouseButtonEventArgs P_1)
			{
				if (P_1.ClickCount == 2)
				{
					this.A.Close();
				}
				else if (P_1.ButtonState == MouseButtonState.Pressed)
				{
					this.A.DragMove();
				}
			}

			internal void A(object P_0, KeyEventArgs P_1)
			{
				if (P_1.Key == Key.Escape)
				{
					this.A.Close();
				}
			}
		}

		private readonly BitmapSource m_A;

		public x(BitmapSource image, Point topLeft, Func<BitmapSource, bool> copy, Size? size = null)
		{
			x A = this;
			this.m_A = image;
			DpiScale dpi = VisualTreeHelper.GetDpi(this);
			base.WindowStyle = WindowStyle.None;
			base.ResizeMode = ResizeMode.NoResize;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.Topmost = true;
			base.SizeToContent = SizeToContent.WidthAndHeight;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			base.Left = topLeft.X - 1.0;
			base.Top = topLeft.Y - 1.0;
			base.Background = Brushes.Black;
			base.Title = a.A.AppTitle;
			base.Content = new Border
			{
				BorderBrush = new SolidColorBrush(Color.FromRgb(58, 111, 224)),
				BorderThickness = new Thickness(1.0),
				Child = new Image
				{
					Source = image,
					Stretch = Stretch.Fill,
					Width = (size?.Width ?? ((double)image.PixelWidth / dpi.DpiScaleX)),
					Height = (size?.Height ?? ((double)image.PixelHeight / dpi.DpiScaleY))
				}
			};
			ContextMenu contextMenu = new ContextMenu();
			MenuItem menuItem = new MenuItem
			{
				Header = a.A.Shot_Copy
			};
			menuItem.Click += delegate
			{
				copy(A.m_A);
			};
			MenuItem menuItem2 = new MenuItem
			{
				Header = a.A.Shot_PinClose
			};
			menuItem2.Click += delegate
			{
				A.Close();
			};
			contextMenu.Items.Add(menuItem);
			contextMenu.Items.Add(menuItem2);
			base.ContextMenu = contextMenu;
			base.MouseLeftButtonDown += delegate(object P_0, MouseButtonEventArgs P_1)
			{
				if (P_1.ClickCount == 2)
				{
					A.Close();
				}
				else if (P_1.ButtonState == MouseButtonState.Pressed)
				{
					A.DragMove();
				}
			};
			base.KeyDown += delegate(object P_0, KeyEventArgs P_1)
			{
				if (P_1.Key == Key.Escape)
				{
					A.Close();
				}
			};
		}
	}
}
namespace a
{
	internal static class X
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<string, bool> A;

			public static Func<BitmapCodecInformation, bool> A;

			internal bool A(BitmapCodecInformation P_0)
			{
				return P_0.FileExtensions.Any((string text) => text.Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(), StringComparison.OrdinalIgnoreCase));
			}

			internal bool A(string P_0)
			{
				return P_0.Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(), StringComparison.OrdinalIgnoreCase);
			}
		}

		internal static bool Readable
		{
			get
			{
				try
				{
					return Windows.Graphics.Imaging.BitmapDecoder.GetDecoderInformationEnumerator().Any((BitmapCodecInformation P_0) => P_0.FileExtensions.Any((string text) => text.Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(), StringComparison.OrdinalIgnoreCase)));
				}
				catch (COMException)
				{
					return true;
				}
			}
		}
	}
	internal static class x
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, (int Pages, int Signatures)?> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string, bool> A;

			public static Func<string, string> A;

			internal bool A(string P_0)
			{
				return Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase);
			}

			internal string a(string P_0)
			{
				return P_0;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string[] A;

			public Task<Dictionary<string, (int Pages, int Signatures)?>> A;

			internal Dictionary<string, (int Pages, int Signatures)?> A()
			{
				return this.A.ToDictionary<string, string, (int, int)?>(a.A.a, x.A, StringComparer.OrdinalIgnoreCase);
			}

			internal (int Pages, int Signatures)? A(string f)
			{
				return this.A.Result.GetValueOrDefault(f);
			}
		}

		internal static (int Pages, int Signatures)? A(string path)
		{
			try
			{
				using PdfiumDocument pdfiumDocument = PdfiumDocument.Open(path);
				return (pdfiumDocument.PageCount, pdfiumDocument.SignatureCount);
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
				return null;
			}
		}

		internal static Func<string, (int Pages, int Signatures)?>? A(IReadOnlyList<string> P_0, int P_1 = 60)
		{
			string[] A = P_0.Where((string path) => Path.GetExtension(path).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase)).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
			int num = A.Length;
			if ((num > 8 || num == 0) ? true : false)
			{
				return null;
			}
			Task<Dictionary<string, (int Pages, int Signatures)?>> A2 = Task.Run(() => A.ToDictionary<string, string, (int, int)?>(a.A.a, x.A, StringComparer.OrdinalIgnoreCase));
			if (!A2.Wait(P_1))
			{
				return null;
			}
			return (string key) => A2.Result.GetValueOrDefault(key);
		}
	}
}

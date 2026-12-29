using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Clipboard;
using CBoard.Windows.Core.Diagnostics;
using c;

namespace C;

internal sealed class Z : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<string, string> A;

		internal string A(string P_0)
		{
			return P_0.ToUpperInvariant();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public Z A;

		public byte[] A;

		public int A;

		public int a;

		public DateTimeOffset A;

		public string A;

		internal x A()
		{
			return this.A.A(this.A, this.A, a, this.A, this.A);
		}

		internal void A(Task<x> task)
		{
			x result = task.Result;
			if ((object)result != null)
			{
				y obj = this.A.m_A;
				x obj2 = result.A();
				obj2.Id = this.A.m_A.A();
				obj.A(obj2);
				this.A.m_A?.Invoke();
			}
		}
	}

	private const int m_A = 797;

	private static readonly nint m_A = new IntPtr(-3);

	private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(120L);

	private static readonly TimeSpan m_a = TimeSpan.FromMilliseconds(100L);

	private const int m_a = 6;

	private const int m_B = 12582912;

	private readonly y m_A;

	private readonly ICompanionLog m_A;

	private readonly TimeProvider m_A;

	private readonly DispatcherTimer m_A;

	private HwndSource? m_A;

	private int m_b;

	private DateTimeOffset m_A;

	[CompilerGenerated]
	private bool m_A;

	[CompilerGenerated]
	private Action? m_A;

	public bool Paused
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

	public bool IsRunning => this.m_A != null;

	public event Action? Captured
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

	public Z(Dispatcher dispatcher, y history, ICompanionLog log, TimeProvider time)
	{
		this.m_A = history;
		this.m_A = log;
		this.m_A = time;
		this.m_A = new DispatcherTimer(DispatcherPriority.Background, dispatcher);
		this.m_A.Tick += delegate
		{
			this.m_A.Stop();
			b();
		};
	}

	public void A()
	{
		if (this.m_A == null)
		{
			HwndSourceParameters parameters = new HwndSourceParameters(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPe());
			parameters.ParentWindow = Z.m_A;
			parameters.WindowStyle = 0;
			parameters.Width = 0;
			parameters.Height = 0;
			HwndSource hwndSource = new HwndSource(parameters);
			hwndSource.AddHook(A);
			if (!A(hwndSource.Handle))
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLI(), new Win32Exception(Marshal.GetLastWin32Error()));
				hwndSource.Dispose();
			}
			else
			{
				this.m_A = hwndSource;
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLi());
			}
		}
	}

	public void a()
	{
		this.m_A.Stop();
		HwndSource hwndSource = this.m_A;
		if (hwndSource != null)
		{
			this.m_A = null;
			a(hwndSource.Handle);
			hwndSource.Dispose();
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLJ());
		}
	}

	public void B()
	{
		this.m_A = this.m_A.GetUtcNow() + TimeSpan.FromMilliseconds(700L);
	}

	public void Dispose()
	{
		a();
	}

	private nint A(nint P_0, int P_1, nint P_2, nint P_3, ref bool P_4)
	{
		if (P_1 == 797)
		{
			this.m_b = 0;
			this.m_A.Interval = Z.m_A;
			this.m_A.Stop();
			this.m_A.Start();
		}
		return IntPtr.Zero;
	}

	private void b()
	{
		if (Paused || this.m_A.GetUtcNow() < this.m_A)
		{
			return;
		}
		z z2;
		try
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			z2 = ((dataObject == null) ? null : global::c.A.a(dataObject));
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
		{
			if (++this.m_b < 6)
			{
				this.m_A.Interval = Z.m_a;
				this.m_A.Start();
			}
			else
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLj(), ex);
			}
			return;
		}
		if ((object)z2 == null)
		{
			return;
		}
		string text = C();
		switch (z2.Kind)
		{
		case ClipboardKind.Text:
			this.m_A.A(new x
			{
				Id = this.m_A.A(),
				Kind = ClipboardKind.Text,
				Hash = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPF() + a(Encoding.UTF8.GetBytes(z2.Text)),
				CopiedAt = this.m_A.GetUtcNow(),
				SourceApp = text,
				Text = z2.Text
			});
			this.m_A?.Invoke();
			break;
		case ClipboardKind.Files:
			this.m_A.A(new x
			{
				Id = this.m_A.A(),
				Kind = ClipboardKind.Files,
				Hash = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPf() + string.Join('|', z2.Files.Select((string P_0) => P_0.ToUpperInvariant())),
				CopiedAt = this.m_A.GetUtcNow(),
				SourceApp = text,
				Files = z2.Files
			});
			this.m_A?.Invoke();
			break;
		case ClipboardKind.Image:
			A(z2.Bitmap, text);
			break;
		}
	}

	private void A(BitmapSource P_0, string? source)
	{
		int A;
		int a2;
		byte[] A2;
		try
		{
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(P_0, PixelFormats.Bgra32, null, 0.0);
			A = formatConvertedBitmap.PixelWidth;
			a2 = formatConvertedBitmap.PixelHeight;
			A2 = new byte[A * a2 * 4];
			formatConvertedBitmap.CopyPixels(A2, A * 4, 0);
		}
		catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is NotSupportedException || ex is ArgumentException || ex is ExternalException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLK(), ex);
			return;
		}
		DateTimeOffset A3 = this.m_A.GetUtcNow();
		Task.Run(() => this.A(A2, A, a2, A3, source)).ContinueWith(delegate(Task<x> task)
		{
			x result = task.Result;
			if ((object)result != null)
			{
				y obj = this.m_A;
				x obj2 = result.A();
				obj2.Id = this.m_A.A();
				obj.A(obj2);
				this.m_A?.Invoke();
			}
		}, CancellationToken.None, TaskContinuationOptions.OnlyOnRanToCompletion, TaskScheduler.FromCurrentSynchronizationContext());
	}

	private x? A(byte[] pixels, int P_1, int P_2, DateTimeOffset P_3, string? P_4)
	{
		try
		{
			A(pixels);
			string hash = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPG() + a(pixels);
			BitmapSource bitmapSource = BitmapSource.Create(P_1, P_2, 96.0, 96.0, PixelFormats.Bgra32, null, pixels, P_1 * 4);
			bitmapSource.Freeze();
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource));
			using MemoryStream memoryStream = new MemoryStream();
			pngBitmapEncoder.Save(memoryStream);
			if (memoryStream.Length > 12582912)
			{
				return null;
			}
			return new x
			{
				Id = 0L,
				Kind = ClipboardKind.Image,
				Hash = hash,
				CopiedAt = P_3,
				SourceApp = P_4,
				PngBytes = memoryStream.ToArray(),
				Thumbnail = W.B(bitmapSource),
				PixelWidth = P_1,
				PixelHeight = P_2
			};
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException || ex is OutOfMemoryException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLk(), ex);
			return null;
		}
	}

	private static void A(byte[] P_0)
	{
		for (int num = 3; num < P_0.Length; num += 4)
		{
			if (P_0[num] != 0)
			{
				return;
			}
		}
		for (int num2 = 3; num2 < P_0.Length; num2 += 4)
		{
			P_0[num2] = byte.MaxValue;
		}
	}

	private static string a(byte[] P_0)
	{
		return Convert.ToHexString(SHA256.HashData(P_0));
	}

	private static string? C()
	{
		try
		{
			nint num = c();
			if (num == IntPtr.Zero)
			{
				return null;
			}
			A(num, out var num2);
			if (num2 == 0 || num2 == Environment.ProcessId)
			{
				return null;
			}
			using Process process = Process.GetProcessById((int)num2);
			string processName = process.ProcessName;
			return (processName.Length == 0) ? null : (char.ToUpper(processName[0], CultureInfo.InvariantCulture) + processName.Substring(1));
		}
		catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	[DllImport("user32.dll", EntryPoint = "AddClipboardFormatListener", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool A(nint P_0);

	[DllImport("user32.dll", EntryPoint = "RemoveClipboardFormatListener", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool a(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetClipboardOwner")]
	private static extern nint c();

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint A(nint P_0, out uint P_1);

	[CompilerGenerated]
	private void A(object? _, EventArgs P_1)
	{
		this.m_A.Stop();
		b();
	}
}
internal sealed class z(ClipboardKind Kind, string? Text, IReadOnlyList<string>? Files, BitmapSource? Bitmap) : IEquatable<z>
{
	[CompilerGenerated]
	private readonly ClipboardKind m_A;

	[CompilerGenerated]
	private readonly string? m_A;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? m_A;

	[CompilerGenerated]
	private readonly BitmapSource? m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(z);
		}
	}

	public ClipboardKind Kind
	{
		[CompilerGenerated]
		get
		{
			return this.Kind;
		}
		[CompilerGenerated]
		init
		{
			this.Kind = clipboardKind;
		}
	}

	public string? Text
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

	public IReadOnlyList<string>? Files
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

	public BitmapSource? Bitmap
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

	public z(ClipboardKind Kind, string? Text, IReadOnlyList<string>? Files, BitmapSource? Bitmap)
	{
		this.m_A = Kind;
		this.m_A = Text;
		this.m_A = Files;
		this.m_A = Bitmap;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPg());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EM());
		P_0.Append(Kind.ToString());
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EO());
		P_0.Append((object?)Text);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dq());
		P_0.Append(Files);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPH());
		P_0.Append(Bitmap);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(z? P_0, z? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(z? P_0, z? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<ClipboardKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as z);
	}

	[CompilerGenerated]
	public bool Equals(z? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<ClipboardKind>.Default.Equals(this.Kind, other.Kind) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<BitmapSource>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public z A()
	{
		return new z(this);
	}

	[CompilerGenerated]
	private z(z original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out ClipboardKind P_0, out string? P_1, out IReadOnlyList<string>? Files, out BitmapSource? P_3)
	{
		P_0 = Kind;
		P_1 = Text;
		Files = this.Files;
		P_3 = Bitmap;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.App.Share;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Share;
using Microsoft.Win32;
using a;
using c;

namespace E;

internal sealed class K : global::A.V, IDisposable
{
	[CompilerGenerated]
	private sealed class A
	{
		public K A;

		public BitmapSource A;

		public Action<BitmapSource> A;

		internal CaptureOverlayWindow A(global::A.Y P_0)
		{
			return new CaptureOverlayWindow(P_0, this.A, this.A.m_A, null, this.A, this.A);
		}

		internal void A(object? _, EventArgs P_1)
		{
			this.A.m_A = null;
			this.A.m_A = null;
			this.A.m_A?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public BitmapSource A;

		internal (global::A.Q Image, UploadFailure Failure) A()
		{
			return global::A.q.A(this.A);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public byte[] A;

		public BitmapSource A;

		internal string A()
		{
			string fullName = Directory.CreateTempSubdirectory(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTu()).FullName;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQq());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQR());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
			string text = Path.Combine(fullName, defaultInterpolatedStringHandler.ToStringAndClear());
			File.WriteAllBytes(text, this.A ?? global::A.U.A(this.A, text));
			return text;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public K A;

		public global::A.x A;

		internal void A(object? _, EventArgs P_1)
		{
			this.A.m_A.Remove(this.A);
		}
	}

	private readonly global::A.w m_A = new global::A.w();

	private readonly ICompanionLog m_A;

	private readonly Func<string?> m_A;

	private readonly Action<string> m_A;

	private readonly Action<string, string> m_A;

	private readonly ShareClient? m_A;

	private readonly global::A.W m_A = new global::A.W();

	private readonly List<global::A.x> m_A = new List<global::A.x>();

	private CaptureOverlayWindow? m_A;

	[CompilerGenerated]
	private Action? m_A;

	private const long m_A = 8294400L;

	[CompilerGenerated]
	private Action<int, int>? m_A;

	private (BitmapSource Image, byte[] Png)? m_A;

	[CompilerGenerated]
	private Func<IReadOnlyList<global::A.v>>? m_A;

	[CompilerGenerated]
	private Action<string, IReadOnlyList<global::A.v>>? m_A;

	[CompilerGenerated]
	private Func<bool>? m_A;

	[CompilerGenerated]
	private Action? m_a;

	public bool IsOpen => this.m_A != null;

	public bool CanShare => this.m_A != null;

	public Func<IReadOnlyList<global::A.v>>? RecipientsSource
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

	public Action<string, IReadOnlyList<global::A.v>>? SendFile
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

	public Func<bool>? SignedInSource
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		set
		{
			this.m_A = func;
		}
	}

	public Action? SignInRequested
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
		[CompilerGenerated]
		set
		{
			this.m_a = action;
		}
	}

	public bool SignedIn => SignedInSource?.Invoke() ?? true;

	public event Action? Closed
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

	public event Action<int, int>? Copied
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = this.m_A;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, action3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = this.m_A;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public K(ICompanionLog log, Func<string?> readFolder, Action<string> rememberFolder, Action<string, string> notify, ShareClient? share = null)
	{
		this.m_A = share;
		this.m_A = log;
		this.m_A = readFolder;
		this.m_A = rememberFolder;
		this.m_A = notify;
		this.m_A.Pressed += delegate
		{
			B();
		};
	}

	public bool A(bool P_0, global::A.z P_1)
	{
		if (!P_0)
		{
			this.m_A.A();
			return true;
		}
		bool num = this.m_A.A(P_1);
		if (!num)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLq());
		}
		return num;
	}

	public bool B()
	{
		return a((BitmapSource?)null, (Action<BitmapSource>?)null);
	}

	public void A(BitmapSource P_0, Action<BitmapSource> P_1)
	{
		if (this.m_A == null)
		{
			a(P_0, P_1);
		}
	}

	private bool a(BitmapSource? P_0, Action<BitmapSource>? edited)
	{
		if (this.m_A != null)
		{
			return true;
		}
		IReadOnlyList<global::A.Y> readOnlyList;
		try
		{
			readOnlyList = global::A.Z.A();
		}
		catch (Exception ex) when (((ex is ExternalException || ex is InvalidOperationException || ex is ArgumentException || ex is OutOfMemoryException) ? 1 : 0) != 0)
		{
			this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLR(), ex);
			this.m_A(global::a.A.Shot_FailedTitle, global::a.A.Shot_CaptureFailed);
			return false;
		}
		IReadOnlyList<global::A.Y> readOnlyList3;
		if (P_0 != null)
		{
			IReadOnlyList<global::A.Y> readOnlyList2 = readOnlyList.Take(1).ToList();
			readOnlyList3 = readOnlyList2;
		}
		else
		{
			readOnlyList3 = readOnlyList;
		}
		CaptureOverlayWindow captureOverlayWindow = CaptureOverlayWindow.A(readOnlyList3, (global::A.Y snapshot) => new CaptureOverlayWindow(snapshot, this, this.m_A, null, P_0, edited));
		captureOverlayWindow.Closed += delegate
		{
			this.m_A = null;
			this.m_A = null;
			this.m_A?.Invoke();
		};
		this.m_A = captureOverlayWindow;
		return true;
	}

	public bool A(BitmapSource P_0)
	{
		DataObject dataObject = new DataObject();
		dataObject.SetImage(P_0);
		if ((long)P_0.PixelWidth * (long)P_0.PixelHeight <= 8294400)
		{
			byte[] array = global::A.U.A(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQp());
			this.m_A = (P_0, array);
			dataObject.SetData(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBS(), new MemoryStream(array));
		}
		if (!global::c.a.A(dataObject))
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLS());
			return false;
		}
		this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLr());
		this.m_A?.Invoke(P_0.PixelWidth, P_0.PixelHeight);
		return true;
	}

	public void a(BitmapSource P_0)
	{
		B(P_0);
	}

	private async Task B(BitmapSource P_0)
	{
		global::A.Q item = (await Task.Run(() => global::A.q.A(P_0))).Item1;
		if ((object)item == null)
		{
			this.m_A(global::a.A.Shot_LinkFailedTitle, global::a.A.A(global::a.A.Upload_TooLarge, global::C.e.ImageBytes / 1048576));
			return;
		}
		Uri uri;
		try
		{
			uri = await this.m_A.UploadAsync(item.Bytes, item.ContentType, CancellationToken.None);
		}
		catch (Exception ex) when (((ex is ShareException || ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTv(), ex);
			Action<string, string> action = this.m_A;
			string shot_LinkFailedTitle = global::a.A.Shot_LinkFailedTitle;
			if (!(ex is ShareException))
			{
				goto IL_0222;
			}
			string arg;
			if (!(ex.Message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EL()))
			{
				HttpStatusCode? statusCode = ((ShareException)ex).StatusCode;
				if (!statusCode.HasValue || statusCode != HttpStatusCode.TooManyRequests)
				{
					goto IL_0222;
				}
				arg = global::a.A.Shot_LinkRateLimited;
			}
			else
			{
				arg = global::a.A.A(global::a.A.Shot_LinkDailyLimit, global::C.e.ImagesPerDay);
			}
			goto IL_0229;
			IL_0222:
			arg = global::a.A.Shot_LinkFailed;
			goto IL_0229;
			IL_0229:
			action(shot_LinkFailedTitle, arg);
			return;
		}
		if (!global::c.a.A(uri.AbsoluteUri))
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTW());
			this.m_A(global::a.A.Shot_LinkFailedTitle, uri.AbsoluteUri);
		}
		else
		{
			this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTw());
			this.m_A(global::a.A.Shot_LinkCopiedTitle, uri.AbsoluteUri);
		}
	}

	public IReadOnlyList<global::A.v> A()
	{
		return RecipientsSource?.Invoke() ?? Array.Empty<global::A.v>();
	}

	public void a()
	{
		SignInRequested?.Invoke();
	}

	public void A(BitmapSource P_0, IReadOnlyList<global::A.v> P_1)
	{
		a(P_0, P_1);
	}

	private async Task a(BitmapSource P_0, IReadOnlyList<global::A.v> P_1)
	{
		Action<string, IReadOnlyList<global::A.v>> sendFile = SendFile;
		if (sendFile == null || P_1.Count == 0)
		{
			return;
		}
		(BitmapSource, byte[])? tuple = this.m_A;
		object obj;
		if (tuple.HasValue)
		{
			(BitmapSource, byte[]) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == P_0)
			{
				obj = valueOrDefault.Item2;
				goto IL_007d;
			}
		}
		obj = null;
		goto IL_007d;
		IL_007d:
		byte[] A = (byte[])obj;
		this.m_A = null;
		try
		{
			sendFile(await Task.Run(delegate
			{
				string fullName = Directory.CreateTempSubdirectory(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTu()).FullName;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQq());
				defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQR());
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
				string text = Path.Combine(fullName, defaultInterpolatedStringHandler.ToStringAndClear());
				File.WriteAllBytes(text, A ?? global::A.U.A(P_0, text));
				return text;
			}), P_1);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTV(), ex);
			this.m_A(global::a.A.Shot_FailedTitle, global::a.A.Upload_Failed);
		}
	}

	public SaveOutcome A(BitmapSource P_0, Window P_1)
	{
		SaveFileDialog obj = new SaveFileDialog
		{
			Title = global::a.A.Shot_SaveTitle,
			Filter = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQQ(),
			DefaultExt = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW(),
			AddExtension = true
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQq());
		defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQR());
		obj.FileName = defaultInterpolatedStringHandler.ToStringAndClear();
		obj.InitialDirectory = b();
		SaveFileDialog saveFileDialog = obj;
		if (saveFileDialog.ShowDialog(P_1) != true)
		{
			return SaveOutcome.Cancelled;
		}
		try
		{
			File.WriteAllBytes(saveFileDialog.FileName, global::A.U.A(P_0, saveFileDialog.FileName));
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException) ? 1 : 0) != 0)
		{
			this.m_A.Error(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLs(), ex);
			return SaveOutcome.Failed;
		}
		string directoryName = Path.GetDirectoryName(saveFileDialog.FileName);
		if (directoryName != null && directoryName.Length > 0)
		{
			this.m_A(directoryName);
		}
		this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLT());
		this.m_A(global::a.A.Shot_SavedTitle, Path.GetFileName(saveFileDialog.FileName));
		return SaveOutcome.Saved;
	}

	public void A(BitmapSource P_0, Point P_1, Size? P_2 = null)
	{
		global::A.x A = new global::A.x(P_0, P_1, this.A, P_2);
		A.Closed += delegate
		{
			this.m_A.Remove(A);
		};
		this.m_A.Add(A);
		A.Show();
		this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akM());
	}

	public void Dispose()
	{
		this.m_A?.Close();
		foreach (global::A.x item in this.m_A.ToList())
		{
			item.Close();
		}
		this.m_A.Dispose();
	}

	private string b()
	{
		string text = this.m_A();
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			return Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
		}
		return text;
	}

	[CompilerGenerated]
	private void C()
	{
		B();
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Office;
using CBoard.Windows.Office.Pdf;

namespace A
{
	internal sealed class P(long Bytes, int Files) : IEquatable<P>
	{
		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(P);
			}
		}

		public long Bytes
		{
			[CompilerGenerated]
			get
			{
				return this.Bytes;
			}
			[CompilerGenerated]
			init
			{
				this.Bytes = num;
			}
		}

		public int Files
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

		public P(long Bytes, int Files)
		{
			this.m_A = Bytes;
			this.m_A = Files;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dp());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dQ());
			P_0.Append(Bytes.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dq());
			P_0.Append(Files.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(P? P_0, P? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(P? P_0, P? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Bytes)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as P);
		}

		[CompilerGenerated]
		public bool Equals(P? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(this.Bytes, other.Bytes))
				{
					return EqualityComparer<int>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public P A()
		{
			return new P(this);
		}

		[CompilerGenerated]
		private P(P original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out long P_0, out int P_1)
		{
			P_0 = Bytes;
			P_1 = Files;
		}
	}
	internal static class p
	{
		[CompilerGenerated]
		private sealed class A
		{
			public string A;

			public long A;

			public IProgress<double> A;

			public CancellationToken A;

			public Func<FileSystemInfo, bool> A;

			internal string A()
			{
				return a(this.A, this.A, this.A, this.A, this.A);
			}
		}

		private static readonly EnumerationOptions m_A = new EnumerationOptions
		{
			AttributesToSkip = FileAttributes.None,
			IgnoreInaccessible = false
		};

		private static string TempRoot => Path.Combine(Path.GetTempPath(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dR());

		public static P A(string P_0, CancellationToken P_1 = default(CancellationToken))
		{
			long num = 0L;
			int num2 = 0;
			foreach (FileInfo item in A(P_0, P_1, null).OfType<FileInfo>())
			{
				num += item.Length;
				num2++;
			}
			return new P(num, num2);
		}

		private static IEnumerable<FileSystemInfo> A(string P_0, CancellationToken P_1, Func<FileSystemInfo, bool>? include = null)
		{
			Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
			stack.Push(new DirectoryInfo(P_0));
			while (stack.Count > 0)
			{
				foreach (FileSystemInfo item2 in stack.Pop().EnumerateFileSystemInfos(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQo(), p.m_A))
				{
					P_1.ThrowIfCancellationRequested();
					if (item2.Attributes.HasFlag(FileAttributes.ReparsePoint) && item2.LinkTarget != null)
					{
						continue;
					}
					if (include == null || include(item2))
					{
						if (item2 is DirectoryInfo item)
						{
							stack.Push(item);
						}
						yield return item2;
					}
				}
			}
		}

		public static string A(string P_0)
		{
			string fileName = Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(P_0)));
			if (fileName == null || fileName.Length <= 0)
			{
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dr();
			}
			return fileName;
		}

		public static Task<string> A(string P_0, long P_1, IProgress<double>? progress, CancellationToken P_3, Func<FileSystemInfo, bool>? include = null)
		{
			return Task.Run(() => a(P_0, P_1, progress, P_3, include), P_3);
		}

		private static string a(string P_0, long P_1, IProgress<double>? progress, CancellationToken P_3, Func<FileSystemInfo, bool>? include)
		{
			string text = Path.TrimEndingDirectorySeparator(Path.GetFullPath(P_0));
			string text2 = A(P_0);
			string text3 = Path.Combine(Directory.CreateDirectory(Path.Combine(TempRoot, Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS()))).FullName, text2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ds());
			try
			{
				using FileStream stream = new FileStream(text3, FileMode.CreateNew, FileAccess.Write);
				using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create);
				byte[] array = new byte[81920];
				long num = 0L;
				int num2 = -1;
				foreach (FileSystemInfo item in A(text, P_3, include))
				{
					if (!(item is FileInfo fileInfo))
					{
						zipArchive.CreateEntry(A(text, text2, item.FullName) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dT());
						continue;
					}
					ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry(A(text, text2, fileInfo.FullName), CompressionLevel.Fastest);
					int year = fileInfo.LastWriteTime.Year;
					if (year >= 1980 && year <= 2107)
					{
						zipArchiveEntry.LastWriteTime = fileInfo.LastWriteTime;
					}
					using FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using Stream stream2 = zipArchiveEntry.Open();
					int num3;
					while ((num3 = fileStream.Read(array)) > 0)
					{
						P_3.ThrowIfCancellationRequested();
						stream2.Write(array, 0, num3);
						num += num3;
						int num4 = (int)((P_1 == 0L) ? 100 : Math.Min(100L, num * 100 / P_1));
						if (num4 != num2)
						{
							num2 = num4;
							progress?.Report((double)num4 / 100.0);
						}
					}
				}
				return text3;
			}
			catch
			{
				a(text3);
				throw;
			}
		}

		private static string A(string P_0, string P_1, string P_2)
		{
			return P_1 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dT() + Path.GetRelativePath(P_0, P_2).Replace('\\', '/');
		}

		public static void a(string P_0)
		{
			string directoryName = Path.GetDirectoryName(P_0);
			if (directoryName == null || !string.Equals(Path.GetDirectoryName(directoryName), TempRoot, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			try
			{
				Directory.Delete(directoryName, recursive: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}
	}
}
namespace a
{
	internal static class P
	{
		internal static Size A(SizeF P_0)
		{
			double num = Math.Min(120.0 / (double)P_0.Width, 156.0 / (double)P_0.Height);
			return new Size((double)P_0.Width * num, (double)P_0.Height * num);
		}

		internal static PdfLeaveDialog A(bool P_0, bool P_1, bool P_2 = false)
		{
			if (P_0)
			{
				if (P_2)
				{
					if (!P_1)
					{
						return PdfLeaveDialog.Replace;
					}
					return PdfLeaveDialog.ReplaceSigned;
				}
				return PdfLeaveDialog.Unsaved;
			}
			return PdfLeaveDialog.None;
		}

		internal static string A(string P_0, IEnumerable<int> P_1)
		{
			int[] array = P_1.Distinct().Order().ToArray();
			List<string> list = new List<string>();
			for (int num = 0; num < array.Length; num++)
			{
				int num2 = array[num] + 1;
				for (; num + 1 < array.Length && array[num + 1] == array[num] + 1; num++)
				{
				}
				int num3 = array[num] + 1;
				object item;
				if (num2 != num3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bG());
					defaultInterpolatedStringHandler.AppendFormatted(num3);
					item = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					item = $"{num2}";
				}
				list.Add((string)item);
			}
			return Path.GetFileNameWithoutExtension(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aax() + string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CG(), list) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaY();
		}

		internal static SizeF A(PageSlot P_0, IReadOnlyList<SizeF> P_1)
		{
			SizeF result = ((P_0.Source == null) ? P_0.Size : P_1[P_0.SourceIndex]);
			int rotation = P_0.Rotation;
			if ((rotation != 90 && rotation != 270) || 1 == 0)
			{
				return result;
			}
			return new SizeF(result.Height, result.Width);
		}

		internal static PdfTextRect A(PdfTextRect P_0, SizeF P_1, int P_2)
		{
			return P_2 switch
			{
				90 => new PdfTextRect((double)P_1.Height - P_0.Y - P_0.Height, P_0.X, P_0.Height, P_0.Width), 
				180 => new PdfTextRect((double)P_1.Width - P_0.X - P_0.Width, (double)P_1.Height - P_0.Y - P_0.Height, P_0.Width, P_0.Height), 
				270 => new PdfTextRect(P_0.Y, (double)P_1.Width - P_0.X - P_0.Width, P_0.Height, P_0.Width), 
				_ => P_0, 
			};
		}

		internal static Point A(Point P_0, SizeF P_1, int P_2)
		{
			return P_2 switch
			{
				90 => new Point(P_0.Y, (double)P_1.Height - P_0.X), 
				180 => new Point((double)P_1.Width - P_0.X, (double)P_1.Height - P_0.Y), 
				270 => new Point((double)P_1.Width - P_0.Y, P_0.X), 
				_ => P_0, 
			};
		}
	}
	internal sealed class p : ToggleButton
	{
		private sealed class A(global::a.p owner) : ToggleButtonAutomationPeer(this.m_A), ISelectionItemProvider
		{
			[CompilerGenerated]
			private global::a.p m_A = owner;

			public bool IsSelected => this.owner.IsChecked == true;

			public IRawElementProviderSimple SelectionContainer => ProviderFromPeer(UIElementAutomationPeer.CreatePeerForElement(this.owner.SelectionOwner));

			protected override AutomationControlType GetAutomationControlTypeCore()
			{
				return AutomationControlType.ListItem;
			}

			protected override List<AutomationPeer> GetChildrenCore()
			{
				return new List<AutomationPeer>();
			}

			protected override bool IsOffscreenCore()
			{
				if (this.owner.Parent != null)
				{
					return base.IsOffscreenCore();
				}
				return true;
			}

			public override object? GetPattern(PatternInterface pattern)
			{
				return pattern switch
				{
					PatternInterface.Toggle => null, 
					PatternInterface.SelectionItem => this, 
					_ => base.GetPattern(pattern), 
				};
			}

			public void Select()
			{
				A(null);
				RaiseAutomationEvent(AutomationEvents.SelectionItemPatternOnElementSelected);
			}

			public void AddToSelection()
			{
				A(true);
			}

			public void RemoveFromSelection()
			{
				A(false);
			}

			private void A(bool? P_0)
			{
				if (!this.owner.IsEnabled)
				{
					throw new ElementNotEnabledException();
				}
				this.owner.ChangeSelection(P_0);
			}
		}

		[CompilerGenerated]
		private readonly PdfOrganizeCanvas m_A;

		[CompilerGenerated]
		private readonly Action<bool?> m_A;

		[CompilerGenerated]
		private readonly double m_A;

		internal PdfOrganizeCanvas SelectionOwner
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = pdfOrganizeCanvas;
			}
		}

		internal Action<bool?> ChangeSelection
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public double OutlineHeight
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

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new A(this);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				ChangeSelection(base.IsChecked != true);
				e.Handled = true;
			}
			else
			{
				base.OnKeyDown(e);
			}
		}

		protected override void OnKeyUp(KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				e.Handled = true;
			}
			else
			{
				base.OnKeyUp(e);
			}
		}

		protected override void OnChecked(RoutedEventArgs e)
		{
			base.OnChecked(e);
			A(true);
		}

		protected override void OnUnchecked(RoutedEventArgs e)
		{
			base.OnUnchecked(e);
			A(false);
		}

		private void A(bool P_0)
		{
			AutomationPeer automationPeer = UIElementAutomationPeer.FromElement(this);
			if (automationPeer != null)
			{
				automationPeer.RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, !P_0, P_0);
				automationPeer.RaiseAutomationEvent(P_0 ? AutomationEvents.SelectionItemPatternOnElementAddedToSelection : AutomationEvents.SelectionItemPatternOnElementRemovedFromSelection);
			}
		}
	}
}

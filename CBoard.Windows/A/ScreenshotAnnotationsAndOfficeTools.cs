using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using C;
using CBoard.Windows.App.Screenshot;
using CBoard.Windows.App.Share;
using CBoard.Windows.Core.Lan;
using CBoard.Windows.Office.Engines;
using CBoard.Windows.Office.Excel;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;

namespace A
{
	internal sealed class S : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static ConditionalWeakTable<LanFileOffer, S>.CreateValueCallback A;

			public static Func<Task, bool> A;

			internal S A(LanFileOffer P_0)
			{
				return new S(P_0);
			}

			internal bool A(Task P_0)
			{
				return !P_0.IsCompleted;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public IProgress<double> A;

			internal void A(double P_0)
			{
				this.A.Report(P_0);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public string A;

			public BitmapSource A;

			public string a;

			internal void A()
			{
				System.IO.File.WriteAllBytes(this.A, U.A(this.A, this.A));
				if (this.A != a)
				{
					System.IO.File.Delete(a);
				}
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public S A;

			public string A;

			internal void A(double P_0)
			{
				this.A.m_A?.Invoke(P_0);
			}

			internal string A(string P_0)
			{
				return System.IO.Path.Combine(this.A, System.IO.Path.GetFileName(P_0));
			}
		}

		public const long A = 20000000L;

		private readonly LanFileOffer m_A;

		private Task<string?>? m_A;

		private Task<(global::C.Y? Link, string? Failure)>? m_A;

		private DirectoryInfo? m_A;

		private bool m_A;

		private static readonly ConditionalWeakTable<LanFileOffer, S> m_A = new ConditionalWeakTable<LanFileOffer, S>();

		[CompilerGenerated]
		private Action<double>? m_A;

		[CompilerGenerated]
		private readonly ReceivedKind m_A;

		[CompilerGenerated]
		private string? m_A;

		[CompilerGenerated]
		private global::C.Y? m_A;

		public LanFileOffer Offer => this.m_A;

		public ReceivedKind Kind
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public LanFile File => this.m_A.Files[0];

		public bool AutoPreview
		{
			get
			{
				if (Kind == ReceivedKind.Picture)
				{
					return File.Size <= 20000000;
				}
				return false;
			}
		}

		public bool Fetching
		{
			get
			{
				Task<string> task = this.m_A;
				if (task != null)
				{
					return !task.IsCompleted;
				}
				return false;
			}
		}

		public string? Path
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = text;
			}
		}

		public global::C.Y? Link
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = y2;
			}
		}

		public bool Linking
		{
			get
			{
				Task<(global::C.Y, string)> task = this.m_A;
				if (task != null)
				{
					return !task.IsCompleted;
				}
				return false;
			}
		}

		public event Action<double>? FetchProgress
		{
			[CompilerGenerated]
			add
			{
				Action<double> action = this.m_A;
				Action<double> action2;
				do
				{
					action2 = action;
					Action<double> value2 = (Action<double>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<double> action = this.m_A;
				Action<double> action2;
				do
				{
					action2 = action;
					Action<double> value2 = (Action<double>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		private S(LanFileOffer offer)
		{
			this.m_A = offer;
			IReadOnlyList<LanFile> files = offer.Files;
			int num;
			if (files != null && files.Count == 1)
			{
				LanFile lanFile = files[0];
				num = (int)A(lanFile.Name);
			}
			else
			{
				num = 0;
			}
			this.m_A = (ReceivedKind)num;
		}

		public static S A(LanFileOffer P_0)
		{
			return S.m_A.GetValue(P_0, (LanFileOffer offer) => new S(offer));
		}

		public static ReceivedKind A(string P_0)
		{
			if (!q.A(P_0))
			{
				if (!o.A(P_0))
				{
					return ReceivedKind.Other;
				}
				return ReceivedKind.Video;
			}
			return ReceivedKind.Picture;
		}

		public Task<string?> A()
		{
			Task<string> task;
			if (!this.m_A)
			{
				task = this.m_A;
				if (task == null)
				{
					return this.m_A = a();
				}
			}
			else
			{
				task = Task.FromResult<string>(null);
			}
			return task;
		}

		public Task<(global::C.Y? Link, string? Failure)> A(Func<string, Task<(global::C.Y? Link, string? Failure)>> upload)
		{
			if (!Linking)
			{
				return this.m_A = a(upload);
			}
			return this.m_A;
		}

		public async Task<IReadOnlyList<string>?> A(IProgress<double> P_0)
		{
			if (this.m_A == null)
			{
				return await this.m_A.AcceptAsync(P_0);
			}
			FetchProgress += delegate(double value)
			{
				P_0.Report(value);
			};
			try
			{
				string text = await this.m_A;
				if (text == null)
				{
					return null;
				}
				Task<(global::C.Y, string)> task = this.m_A;
				if (task != null)
				{
					await task;
				}
				string text2 = o.A(o.A(), System.IO.Path.GetFileName(text));
				System.IO.File.Move(text, text2);
				Path = null;
				return new global::A.f<string>(text2);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return null;
			}
			finally
			{
				FetchProgress -= delegate(double value)
				{
					P_0.Report(value);
				};
			}
		}

		public async Task<bool> A(BitmapSource P_0)
		{
			string a2 = Path;
			if (a2 == null || Linking)
			{
				return false;
			}
			string text = System.IO.Path.GetExtension(a2).ToLowerInvariant();
			bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dr() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eb()) ? true : false);
			string A = (flag ? a2 : System.IO.Path.ChangeExtension(a2, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()));
			try
			{
				await Task.Run(delegate
				{
					System.IO.File.WriteAllBytes(A, U.A(P_0, A));
					if (A != a2)
					{
						System.IO.File.Delete(a2);
					}
				});
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return false;
			}
			Path = A;
			this.m_A = Task.FromResult(A);
			Link = null;
			this.m_A = null;
			return true;
		}

		public void Dispose()
		{
			if (this.m_A)
			{
				return;
			}
			this.m_A = true;
			S.m_A.Remove(this.m_A);
			Task[] array = (from P_0 in new Task[2] { this.m_A, this.m_A }.OfType<Task>()
				where !P_0.IsCompleted
				select P_0).ToArray();
			if (array.Length == 0)
			{
				B();
				return;
			}
			Task.WhenAll(array).ContinueWith(delegate
			{
				B();
			}, TaskScheduler.Default);
		}

		private async Task<(global::C.Y? Link, string? Failure)> a(Func<string, Task<(global::C.Y? Link, string? Failure)>> upload)
		{
			global::C.Y link = Link;
			if ((object)link != null && link.ExpiresAt > DateTimeOffset.UtcNow)
			{
				return (Link: link, Failure: null);
			}
			string text = await A();
			if (text == null)
			{
				return (Link: null, Failure: null);
			}
			(global::C.Y, string) result = await upload(text);
			Link = result.Item1 ?? Link;
			return result;
		}

		private async Task<string?> a()
		{
			try
			{
				this.m_A = Directory.CreateTempSubdirectory(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aQP());
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return null;
			}
			string A = this.m_A.FullName;
			IReadOnlyList<string> readOnlyList = await this.m_A.AcceptAsync(new Progress<double>(delegate(double P_0)
			{
				this.m_A?.Invoke(P_0);
			}), (string P_0) => System.IO.Path.Combine(A, System.IO.Path.GetFileName(P_0)));
			S obj = this;
			object path;
			if (readOnlyList != null && readOnlyList.Count == 1)
			{
				string text = readOnlyList[0];
				path = text;
			}
			else
			{
				path = null;
			}
			obj.Path = (string?)path;
			return Path;
		}

		private void B()
		{
			try
			{
				this.m_A?.Delete(recursive: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}

		[CompilerGenerated]
		private void A(Task P_0)
		{
			B();
		}
	}
	internal sealed class s(AnnotationKind Kind, Color Color, double Thickness, IReadOnlyList<Point> Points, string? Text = null, Brush? Mosaic = null) : IEquatable<s>
	{
		[CompilerGenerated]
		private readonly AnnotationKind m_A;

		[CompilerGenerated]
		private readonly Color m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<Point> m_A;

		[CompilerGenerated]
		private readonly string? m_A;

		[CompilerGenerated]
		private readonly Brush? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(s);
			}
		}

		public AnnotationKind Kind
		{
			[CompilerGenerated]
			get
			{
				return this.Kind;
			}
			[CompilerGenerated]
			init
			{
				this.Kind = annotationKind;
			}
		}

		public Color Color
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = color;
			}
		}

		public double Thickness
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

		public IReadOnlyList<Point> Points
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

		public Brush? Mosaic
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = brush;
			}
		}

		public bool Freehand
		{
			get
			{
				AnnotationKind kind = Kind;
				if (kind == AnnotationKind.Pen || kind == AnnotationKind.Marker || kind == AnnotationKind.MosaicBrush)
				{
					return true;
				}
				return false;
			}
		}

		public s(AnnotationKind Kind, Color Color, double Thickness, IReadOnlyList<Point> Points, string? Text = null, Brush? Mosaic = null)
		{
			this.m_A = Kind;
			this.m_A = Color;
			this.m_A = Thickness;
			this.m_A = Points;
			this.m_A = Text;
			this.m_A = Mosaic;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.El());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Em());
			P_0.Append(Color.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EN());
			P_0.Append(Thickness.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.En());
			P_0.Append(Points);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EO());
			P_0.Append((object?)Text);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Eo());
			P_0.Append(Mosaic);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EP());
			P_0.Append(Freehand.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(s? P_0, s? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(s? P_0, s? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<AnnotationKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<IReadOnlyList<Point>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Brush>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as s);
		}

		[CompilerGenerated]
		public bool Equals(s? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<AnnotationKind>.Default.Equals(this.Kind, other.Kind) && EqualityComparer<Color>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<IReadOnlyList<Point>>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<Brush>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public s A()
		{
			return new s(this);
		}

		[CompilerGenerated]
		private s(s original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out AnnotationKind P_0, out Color P_1, out double P_2, out IReadOnlyList<Point> Points, out string? P_4, out Brush? P_5)
		{
			P_0 = Kind;
			P_1 = Color;
			P_2 = Thickness;
			Points = this.Points;
			P_4 = Text;
			P_5 = Mosaic;
		}
	}
}
namespace a
{
	internal sealed class S(string path)
	{
		[CompilerGenerated]
		private readonly string A = path;

		[CompilerGenerated]
		private int A;

		[CompilerGenerated]
		private int a;

		[CompilerGenerated]
		private string? a;

		[CompilerGenerated]
		private bool A;

		[CompilerGenerated]
		private OfficeErrorKind? A;

		[CompilerGenerated]
		private bool a;

		[CompilerGenerated]
		private OfficeErrorKind? a;

		[CompilerGenerated]
		private ExcelPreviewFile? A;

		[CompilerGenerated]
		private global::B.b? A;

		[CompilerGenerated]
		private global::B.A? A;

		internal string Path
		{
			[CompilerGenerated]
			get
			{
				return this.path;
			}
		}

		internal int Pages
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = num;
			}
		}

		internal int Rotation
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			set
			{
				this.a = num;
			}
		}

		internal string? Password
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			set
			{
				this.a = text;
			}
		}

		internal bool HadSignatures
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = flag;
			}
		}

		internal OfficeErrorKind? Error
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = officeErrorKind;
			}
		}

		internal bool EncryptedPdfTooLarge
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			set
			{
				this.a = flag;
			}
		}

		internal OfficeErrorKind? PreviewError
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			set
			{
				a = officeErrorKind;
			}
		}

		internal ExcelPreviewFile? Workbook
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = excelPreviewFile;
			}
		}

		internal global::B.b? WordPage
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = b2;
			}
		}

		internal global::B.A? Picture
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = a2;
			}
		}
	}
	internal sealed class s(string toolId)
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<int, string> A;

			internal string A(int P_0)
			{
				return (P_0 + 1).ToString(CultureInfo.InvariantCulture);
			}
		}

		[CompilerGenerated]
		private string m_A = toolId;

		[CompilerGenerated]
		private readonly List<S> m_A = new List<S>();

		[CompilerGenerated]
		private readonly SortedSet<int> m_A = new SortedSet<int>();

		private int m_A;

		internal List<S> Inputs
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal SortedSet<int> Selected
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal string PagesText => string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), Selected.Select((int P_0) => (P_0 + 1).ToString(CultureInfo.InvariantCulture)));

		internal bool A(string P_0)
		{
			bool flag = !Directory.Exists(P_0);
			bool flag2;
			if (flag)
			{
				string text = this.toolId;
				flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA()) ? true : false);
				flag = (flag2 ? V.A(P_0) : ((this.toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()) ? (OfficeFormats.FamilyOf(Path.GetExtension(P_0)) == OfficeFamily.Excel) : ((this.toolId == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()) ? global::B.C.A(P_0) : Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase))));
			}
			bool flag3 = flag;
			if (flag3)
			{
				string text = this.toolId;
				if (text != null)
				{
					switch (text.Length)
					{
					case 15:
					{
						char c2 = text[0];
						if (c2 != 'c')
						{
							if (c2 != 'p' || !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI()))
							{
								break;
							}
						}
						else if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz()))
						{
							break;
						}
						goto IL_01a5;
					}
					case 11:
					{
						char c2 = text[0];
						if (c2 != 'm')
						{
							if (c2 != 'p' || !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO()))
							{
								break;
							}
						}
						else if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi()))
						{
							break;
						}
						goto IL_01a5;
					}
					case 9:
						if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo()))
						{
							break;
						}
						goto IL_01a5;
					case 10:
						if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()))
						{
							break;
						}
						goto IL_01a5;
					case 12:
						if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()))
						{
							break;
						}
						goto IL_01a5;
					case 16:
						{
							if (!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA()))
							{
								break;
							}
							goto IL_01a5;
						}
						IL_01a5:
						flag2 = true;
						goto IL_01ab;
					}
				}
				flag2 = false;
				goto IL_01ab;
			}
			goto IL_01c0;
			IL_01ab:
			flag3 = flag2 || Inputs.Count == 0;
			goto IL_01c0;
			IL_01c0:
			return flag3;
		}

		internal void A(int P_0, int P_1)
		{
			if (P_0 >= 0 && P_0 < Inputs.Count && P_1 >= 0 && P_1 < Inputs.Count && P_0 != P_1)
			{
				S item = Inputs[P_0];
				Inputs.RemoveAt(P_0);
				Inputs.Insert(P_1, item);
			}
		}

		internal void A(int P_0, bool P_1, bool P_2)
		{
			if (P_2)
			{
				if (!P_1)
				{
					Selected.Clear();
				}
				for (int num = Math.Min(this.m_A, P_0); num <= Math.Max(this.m_A, P_0); num++)
				{
					Selected.Add(num);
				}
			}
			else
			{
				if (!Selected.Add(P_0))
				{
					Selected.Remove(P_0);
				}
				this.m_A = P_0;
			}
		}

		internal static string A(string P_0, string P_1)
		{
			string text = P_0.TrimEnd(' ', '.');
			if (text.Length != 0 && !text.EndsWith(P_1, StringComparison.OrdinalIgnoreCase))
			{
				return text + P_1;
			}
			return text;
		}

		internal static int A(int P_0, SplitPdfMode P_1, string P_2, string P_3)
		{
			int result;
			return PdfSplitter.CountOutputs(P_0, new SplitPdfOptions
			{
				Mode = P_1,
				N = (int.TryParse(P_2, NumberStyles.None, CultureInfo.InvariantCulture, out result) ? result : 0),
				Ranges = P_3
			});
		}
	}
}

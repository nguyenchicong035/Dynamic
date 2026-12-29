using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Office.Jobs;

namespace B
{
	internal sealed class A(BitmapSource Thumbnail, int Width, int Height, bool Alpha, long Bytes) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly BitmapSource m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly long m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public BitmapSource Thumbnail
		{
			[CompilerGenerated]
			get
			{
				return this.Thumbnail;
			}
			[CompilerGenerated]
			init
			{
				this.Thumbnail = bitmapSource;
			}
		}

		public int Width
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

		public int Height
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

		public bool Alpha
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

		public long Bytes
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

		public A(BitmapSource Thumbnail, int Width, int Height, bool Alpha, long Bytes)
		{
			this.m_A = Thumbnail;
			this.m_A = Width;
			a = Height;
			this.m_A = Alpha;
			this.m_A = Bytes;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDZ());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDz());
			P_0.Append(Thumbnail);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adA());
			P_0.Append(Width.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ada());
			P_0.Append(Height.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adB());
			P_0.Append(Alpha.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adb());
			P_0.Append(Bytes.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.Thumbnail)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<BitmapSource>.Default.Equals(this.Thumbnail, other.Thumbnail) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<int>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<long>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out BitmapSource P_0, out int P_1, out int P_2, out bool P_3, out long P_4)
		{
			P_0 = Thumbnail;
			P_1 = Width;
			P_2 = Height;
			P_3 = Alpha;
			P_4 = Bytes;
		}
	}
	internal static class a
	{
		[CompilerGenerated]
		private sealed class A
		{
			public string A;

			public int A;

			internal global::B.A A()
			{
				try
				{
					using FileStream fileStream = File.OpenRead(this.A);
					BitmapFrame bitmapFrame = BitmapFrame.Create(fileStream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
					int num = 1;
					if (bitmapFrame.Metadata is BitmapMetadata bitmapMetadata)
					{
						string[] array = new string[2]
						{
							_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOR(),
							_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqI()
						};
						foreach (string query in array)
						{
							if (bitmapMetadata.ContainsQuery(query) && bitmapMetadata.GetQuery(query) is ushort num3)
							{
								num = num3;
								break;
							}
						}
					}
					fileStream.Position = 0L;
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					double num4 = Math.Min(1.0, 200.0 / (double)Math.Max(bitmapFrame.PixelWidth, bitmapFrame.PixelHeight));
					bitmapImage.DecodePixelWidth = Math.Max(1, (int)Math.Round((double)bitmapFrame.PixelWidth * num4));
					bitmapImage.DecodePixelHeight = Math.Max(1, (int)Math.Round((double)bitmapFrame.PixelHeight * num4));
					bitmapImage.StreamSource = fileStream;
					bitmapImage.EndInit();
					Matrix matrix = num switch
					{
						2 => new Matrix(-1.0, 0.0, 0.0, 1.0, 0.0, 0.0), 
						3 => new Matrix(-1.0, 0.0, 0.0, -1.0, 0.0, 0.0), 
						4 => new Matrix(1.0, 0.0, 0.0, -1.0, 0.0, 0.0), 
						5 => new Matrix(0.0, 1.0, 1.0, 0.0, 0.0, 0.0), 
						6 => new Matrix(0.0, 1.0, -1.0, 0.0, 0.0, 0.0), 
						7 => new Matrix(0.0, -1.0, -1.0, 0.0, 0.0, 0.0), 
						8 => new Matrix(0.0, -1.0, 1.0, 0.0, 0.0, 0.0), 
						_ => Matrix.Identity, 
					};
					matrix.Rotate(this.A);
					TransformedBitmap transformedBitmap = new TransformedBitmap(bitmapImage, new MatrixTransform(matrix));
					transformedBitmap.Freeze();
					bool flag = num >= 5 && num <= 8;
					return new global::B.A(Alpha: bitmapFrame.Format == PixelFormats.Bgra32 || bitmapFrame.Format == PixelFormats.Pbgra32 || bitmapFrame.Format == PixelFormats.Rgba64 || bitmapFrame.Format == PixelFormats.Prgba64 || bitmapFrame.Format == PixelFormats.Rgba128Float || bitmapFrame.Format == PixelFormats.Prgba128Float, Thumbnail: transformedBitmap, Width: flag ? bitmapFrame.PixelHeight : bitmapFrame.PixelWidth, Height: flag ? bitmapFrame.PixelWidth : bitmapFrame.PixelHeight, Bytes: fileStream.Length);
				}
				catch (Exception ex) when (((ex is NotSupportedException || ex is COMException || ex is FileFormatException || ex is ArgumentException) ? 1 : 0) != 0)
				{
					string text = Path.GetExtension(this.A).ToLowerInvariant();
					bool flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED()) ? true : false);
					bool flag3 = flag2;
					if (flag3)
					{
						bool flag4 = ex is NotSupportedException;
						if (!flag4)
						{
							int num2 = ex.HResult;
							bool flag5 = ((num2 == -2003292336 || num2 == -2003292277) ? true : false);
							flag4 = flag5;
						}
						bool flag6 = flag4;
						if (!flag6)
						{
							bool flag5;
							switch (ex.InnerException?.HResult)
							{
							case -2003292336:
							case -2003292277:
								flag5 = true;
								break;
							default:
								flag5 = false;
								break;
							}
							flag6 = flag5;
						}
						flag3 = flag6;
					}
					throw new OfficeException(flag3 ? OfficeErrorKind.EngineMissing : OfficeErrorKind.Damaged, this.A, ex);
				}
			}
		}

		internal static async Task<BitmapSource> A(string P_0, int P_1)
		{
			return (await a(P_0, P_1)).Thumbnail;
		}

		internal static Task<global::B.A> a(string P_0, int P_1 = 0)
		{
			return Task.Run(delegate
			{
				try
				{
					using FileStream fileStream = File.OpenRead(P_0);
					BitmapFrame bitmapFrame = BitmapFrame.Create(fileStream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
					int num = 1;
					if (bitmapFrame.Metadata is BitmapMetadata bitmapMetadata)
					{
						string[] array = new string[2]
						{
							_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aOR(),
							_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqI()
						};
						foreach (string query in array)
						{
							if (bitmapMetadata.ContainsQuery(query) && bitmapMetadata.GetQuery(query) is ushort num3)
							{
								num = num3;
								break;
							}
						}
					}
					fileStream.Position = 0L;
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					double num4 = Math.Min(1.0, 200.0 / (double)Math.Max(bitmapFrame.PixelWidth, bitmapFrame.PixelHeight));
					bitmapImage.DecodePixelWidth = Math.Max(1, (int)Math.Round((double)bitmapFrame.PixelWidth * num4));
					bitmapImage.DecodePixelHeight = Math.Max(1, (int)Math.Round((double)bitmapFrame.PixelHeight * num4));
					bitmapImage.StreamSource = fileStream;
					bitmapImage.EndInit();
					Matrix matrix = num switch
					{
						2 => new Matrix(-1.0, 0.0, 0.0, 1.0, 0.0, 0.0), 
						3 => new Matrix(-1.0, 0.0, 0.0, -1.0, 0.0, 0.0), 
						4 => new Matrix(1.0, 0.0, 0.0, -1.0, 0.0, 0.0), 
						5 => new Matrix(0.0, 1.0, 1.0, 0.0, 0.0, 0.0), 
						6 => new Matrix(0.0, 1.0, -1.0, 0.0, 0.0, 0.0), 
						7 => new Matrix(0.0, -1.0, -1.0, 0.0, 0.0, 0.0), 
						8 => new Matrix(0.0, -1.0, 1.0, 0.0, 0.0, 0.0), 
						_ => Matrix.Identity, 
					};
					matrix.Rotate(P_1);
					TransformedBitmap transformedBitmap = new TransformedBitmap(bitmapImage, new MatrixTransform(matrix));
					transformedBitmap.Freeze();
					bool flag = num >= 5 && num <= 8;
					return new global::B.A(Alpha: bitmapFrame.Format == PixelFormats.Bgra32 || bitmapFrame.Format == PixelFormats.Pbgra32 || bitmapFrame.Format == PixelFormats.Rgba64 || bitmapFrame.Format == PixelFormats.Prgba64 || bitmapFrame.Format == PixelFormats.Rgba128Float || bitmapFrame.Format == PixelFormats.Prgba128Float, Thumbnail: transformedBitmap, Width: flag ? bitmapFrame.PixelHeight : bitmapFrame.PixelWidth, Height: flag ? bitmapFrame.PixelWidth : bitmapFrame.PixelHeight, Bytes: fileStream.Length);
				}
				catch (Exception ex) when (((ex is NotSupportedException || ex is COMException || ex is FileFormatException || ex is ArgumentException) ? 1 : 0) != 0)
				{
					string text = Path.GetExtension(P_0).ToLowerInvariant();
					bool flag2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ED()) ? true : false);
					bool flag3 = flag2;
					if (flag3)
					{
						bool flag4 = ex is NotSupportedException;
						if (!flag4)
						{
							int num2 = ex.HResult;
							bool flag5 = ((num2 == -2003292336 || num2 == -2003292277) ? true : false);
							flag4 = flag5;
						}
						bool flag6 = flag4;
						if (!flag6)
						{
							bool flag5;
							switch (ex.InnerException?.HResult)
							{
							case -2003292336:
							case -2003292277:
								flag5 = true;
								break;
							default:
								flag5 = false;
								break;
							}
							flag6 = flag5;
						}
						flag3 = flag6;
					}
					throw new OfficeException(flag3 ? OfficeErrorKind.EngineMissing : OfficeErrorKind.Damaged, P_0, ex);
				}
			});
		}
	}
}
namespace b
{
	internal sealed class A(string Agent, string Name, string Note, IReadOnlyList<a> Gauges) : IEquatable<A>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly IReadOnlyList<a> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(A);
			}
		}

		public string Agent
		{
			[CompilerGenerated]
			get
			{
				return this.Agent;
			}
			[CompilerGenerated]
			init
			{
				this.Agent = text;
			}
		}

		public string Name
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

		public string Note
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

		public IReadOnlyList<a> Gauges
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

		public Visibility NoteVisibility
		{
			get
			{
				if (Note.Length <= 0)
				{
					return Visibility.Collapsed;
				}
				return Visibility.Visible;
			}
		}

		public A(string Agent, string Name, string Note, IReadOnlyList<a> Gauges)
		{
			this.m_A = Agent;
			a = Name;
			B = Note;
			this.m_A = Gauges;
			base._002Ector();
		}

		public override string ToString()
		{
			if (Note.Length <= 0)
			{
				return Name;
			}
			return Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI() + Note;
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahZ());
			P_0.Append((object?)Agent);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cE());
			P_0.Append((object?)Note);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahz());
			P_0.Append(Gauges);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIA());
			P_0.Append(NoteVisibility.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(A? P_0, A? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(A? P_0, A? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Agent)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<IReadOnlyList<global::b.a>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as A);
		}

		[CompilerGenerated]
		public bool Equals(A? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Agent, other.Agent) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<IReadOnlyList<global::b.a>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public A A()
		{
			return new A(this);
		}

		[CompilerGenerated]
		private A(A original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out IReadOnlyList<a> P_3)
		{
			P_0 = Agent;
			P_1 = Name;
			P_2 = Note;
			P_3 = Gauges;
		}
	}
	internal sealed class a(string Label, string Reset, string Percent, DoubleCollection Dash, Brush Ring, string Tip) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string m_a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly DoubleCollection m_A;

		[CompilerGenerated]
		private readonly Brush m_A;

		[CompilerGenerated]
		private readonly string b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return this.Label;
			}
			[CompilerGenerated]
			init
			{
				this.Label = text;
			}
		}

		public string Reset
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = text;
			}
		}

		public string Percent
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

		public DoubleCollection Dash
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = doubleCollection;
			}
		}

		public Brush Ring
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

		public string Tip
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

		public a(string Label, string Reset, string Percent, DoubleCollection Dash, Brush Ring, string Tip)
		{
			this.m_A = Label;
			m_a = Reset;
			B = Percent;
			this.m_A = Dash;
			this.m_A = Ring;
			b = Tip;
			base._002Ector();
		}

		public override string ToString()
		{
			return Tip;
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIa());
			P_0.Append((object?)Label);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIB());
			P_0.Append((object?)Reset);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAo());
			P_0.Append((object?)Percent);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIb());
			P_0.Append(Dash);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIC());
			P_0.Append(Ring);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHS());
			P_0.Append((object?)Tip);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(a? P_0, a? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(a? P_0, a? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Label)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<DoubleCollection>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Brush>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as a);
		}

		[CompilerGenerated]
		public bool Equals(a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Label, other.Label) && EqualityComparer<string>.Default.Equals(m_a, other.m_a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<DoubleCollection>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Brush>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public a A()
		{
			return new a(this);
		}

		[CompilerGenerated]
		private a(a original)
		{
			this.m_A = original.m_A;
			m_a = original.m_a;
			B = original.B;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out DoubleCollection P_3, out Brush P_4, out string P_5)
		{
			P_0 = Label;
			P_1 = Reset;
			P_2 = Percent;
			P_3 = Dash;
			P_4 = Ring;
			P_5 = Tip;
		}
	}
}

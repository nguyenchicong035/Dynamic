using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Share;
using CBoard.Windows.Core.Share;
using CBoard.Windows.Office.Pdf;

namespace A
{
	internal sealed class R(string Name, Uri? Url, UploadFailure Failure, bool Video = false) : IEquatable<R>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly Uri? m_A;

		[CompilerGenerated]
		private readonly UploadFailure m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(R);
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return this.Name;
			}
			[CompilerGenerated]
			init
			{
				this.Name = text;
			}
		}

		public Uri? Url
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = uri;
			}
		}

		public UploadFailure Failure
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = uploadFailure;
			}
		}

		public bool Video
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

		public R(string Name, Uri? Url, UploadFailure Failure, bool Video = false)
		{
			this.m_A = Name;
			this.m_A = Url;
			this.m_A = Failure;
			this.m_A = Video;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ei());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EJ());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ej());
			P_0.Append(Url);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EK());
			P_0.Append(Failure.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ek());
			P_0.Append(Video.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(R? P_0, R? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(R? P_0, R? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<UploadFailure>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as R);
		}

		[CompilerGenerated]
		public bool Equals(R? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<Uri>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<UploadFailure>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public R A()
		{
			return new R(this);
		}

		[CompilerGenerated]
		private R(R original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out Uri? Url, out UploadFailure P_2, out bool P_3)
		{
			P_0 = Name;
			Url = this.Url;
			P_2 = Failure;
			P_3 = Video;
		}
	}
	internal static class r
	{
		[CompilerGenerated]
		private sealed class A
		{
			public R[] A;

			public Func<byte[], string, Task<Uri>> A;

			public SemaphoreSlim A;

			public Action<int> A;

			public int A;
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			public int A;

			public string a;

			public Q A;

			public r.A A;

			internal (Q Image, UploadFailure Failure) A()
			{
				return q.a(this.A);
			}

			internal async Task a()
			{
				try
				{
					R[] array = this.A.A;
					int num = this.A;
					string name = this.a;
					array[num] = new R(name, await this.A.A(this.A.Bytes, this.A.ContentType), UploadFailure.None);
				}
				catch (ShareException ex)
				{
					this.A.A[this.A] = new R(this.a, null, r.A(ex));
				}
				catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is CryptographicException) ? 1 : 0) != 0)
				{
					this.A.A[this.A] = new R(this.a, null, UploadFailure.Failed);
				}
				finally
				{
					this.A.A.Release();
					this.A.A(Interlocked.Increment(ref this.A.A));
				}
			}
		}

		public const int A = 20;

		private const int m_a = 3;

		public static async Task<IReadOnlyList<R>> A(IReadOnlyList<string> P_0, Func<byte[], string, Task<Uri>> P_1, Action<int> P_2)
		{
			A a2 = new A();
			a2.A = P_1;
			a2.A = P_2;
			a2.A = new R[P_0.Count];
			for (int num = 20; num < P_0.Count; num++)
			{
				a2.A[num] = new R(Path.GetFileName(P_0[num]), null, UploadFailure.TooMany);
			}
			a2.A = new SemaphoreSlim(3);
			try
			{
				List<Task> list = new List<Task>();
				a2.A = 0;
				for (int num2 = 0; num2 < Math.Min(P_0.Count, 20); num2++)
				{
					a CS_0024_003C_003E8__locals16 = new a();
					CS_0024_003C_003E8__locals16.A = a2;
					await CS_0024_003C_003E8__locals16.A.A.WaitAsync();
					CS_0024_003C_003E8__locals16.A = num2;
					CS_0024_003C_003E8__locals16.A = P_0[num2];
					CS_0024_003C_003E8__locals16.a = Path.GetFileName(CS_0024_003C_003E8__locals16.A);
					UploadFailure failure;
					(CS_0024_003C_003E8__locals16.A, failure) = await Task.Run(() => q.a(CS_0024_003C_003E8__locals16.A));
					if ((object)CS_0024_003C_003E8__locals16.A == null)
					{
						CS_0024_003C_003E8__locals16.A.A[CS_0024_003C_003E8__locals16.A] = new R(CS_0024_003C_003E8__locals16.a, null, failure);
						CS_0024_003C_003E8__locals16.A.A.Release();
						CS_0024_003C_003E8__locals16.A.A(Interlocked.Increment(ref CS_0024_003C_003E8__locals16.A.A));
					}
					else
					{
						list.Add(CS_0024_003C_003E8__locals16.a());
					}
				}
				await Task.WhenAll(list);
				return a2.A;
			}
			finally
			{
				if (a2.A != null)
				{
					((IDisposable)a2.A).Dispose();
				}
			}
		}

		public static UploadFailure A(ShareException P_0)
		{
			return P_0.StatusCode switch
			{
				HttpStatusCode.TooManyRequests => (P_0.Message == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EL()) ? UploadFailure.DailyLimit : UploadFailure.RateLimited, 
				HttpStatusCode.RequestEntityTooLarge => UploadFailure.TooLarge, 
				HttpStatusCode.UnsupportedMediaType => UploadFailure.Unreadable, 
				HttpStatusCode.Forbidden => UploadFailure.PremiumOnly, 
				_ => UploadFailure.Failed, 
			};
		}
	}
}
namespace a
{
	internal readonly struct R : IEquatable<R>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly double a;

		public int Page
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

		public double X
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

		public double Y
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

		public R(int Page, double X, double Y)
		{
			this.m_A = Page;
			this.m_A = X;
			a = Y;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBA());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaZ());
			P_0.Append(Page.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBa());
			P_0.Append(X.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBB());
			P_0.Append(Y.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(R P_0, R P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(R P_0, R P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<int>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is R)
			{
				return Equals((R)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(R other)
		{
			if (EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<double>.Default.Equals(a, other.a);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out int P_0, out double P_1, out double P_2)
		{
			P_0 = Page;
			P_1 = X;
			P_2 = Y;
		}
	}
	internal sealed class r
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<SizeF, float> A;

			internal float A(SizeF P_0)
			{
				return P_0.Width;
			}
		}

		internal const double A = 24.0;

		private readonly Rect[] m_A;

		[CompilerGenerated]
		private readonly double a;

		[CompilerGenerated]
		private readonly double B;

		internal double Width
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
		}

		internal double Height
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
		}

		internal int Count => this.m_A.Length;

		internal Rect this[int P_0] => this.m_A[P_0];

		internal r(IReadOnlyList<SizeF> sizes, double zoom, double viewportWidth, double top = 24.0)
		{
			if (!double.IsFinite(zoom) || zoom <= 0.0)
			{
				throw new ArgumentOutOfRangeException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBb());
			}
			double num = zoom * 96.0 / 72.0;
			a = Math.Max(viewportWidth, (sizes.Count == 0) ? 0.0 : ((double)sizes.Max((SizeF P_0) => P_0.Width) * num + 48.0));
			this.m_A = new Rect[sizes.Count];
			double num2 = top;
			for (int num3 = 0; num3 < sizes.Count; num3++)
			{
				double num4 = (double)sizes[num3].Width * num;
				double num5 = (double)sizes[num3].Height * num;
				this.m_A[num3] = new Rect((Width - num4) / 2.0, num2, num4, num5);
				num2 += num5 + 24.0;
			}
			B = num2;
		}

		internal int A(double P_0)
		{
			int num = 0;
			int num2 = Count - 1;
			while (num < num2)
			{
				int num3 = (num + num2) / 2;
				if (this.m_A[num3].Bottom + 12.0 < P_0)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
			}
			return num;
		}

		internal (int First, int Last) A(double P_0, double P_1, int P_2 = 1)
		{
			if (Count == 0)
			{
				return (First: 0, Last: -1);
			}
			return (First: A(P_0), Last: Math.Min(Count - 1, A(P_0 + Math.Max(0.0, P_1)) + P_2));
		}

		internal R A(Point P_0)
		{
			int num = A(P_0.Y);
			Rect rect = this.m_A[num];
			return new R(num, (P_0.X - rect.X) / rect.Width, (P_0.Y - rect.Y) / rect.Height);
		}

		internal Point A(R P_0, Point P_1)
		{
			Rect rect = this.m_A[P_0.Page];
			return new Point(Math.Max(0.0, rect.X + rect.Width * P_0.X - P_1.X), Math.Max(0.0, rect.Y + rect.Height * P_0.Y - P_1.Y));
		}
	}
}

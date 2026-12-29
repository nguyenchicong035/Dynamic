using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Pdf;
using PDFiumCore;

namespace A;

internal sealed class F(int[] ByteRange, byte[] Contents, string SubFilter, string Reason, string Time) : IEquatable<F>
{
	[CompilerGenerated]
	private readonly int[] m_A;

	[CompilerGenerated]
	private readonly byte[] m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(F);
		}
	}

	public int[] ByteRange
	{
		[CompilerGenerated]
		get
		{
			return this.ByteRange;
		}
		[CompilerGenerated]
		init
		{
			this.ByteRange = array;
		}
	}

	public byte[] Contents
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = array;
		}
	}

	public string SubFilter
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

	public string Reason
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

	public string Time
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

	public F(int[] ByteRange, byte[] Contents, string SubFilter, string Reason, string Time)
	{
		this.m_A = ByteRange;
		this.m_A = Contents;
		this.m_A = SubFilter;
		a = Reason;
		B = Time;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dh());
		stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.B());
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
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DI());
		P_0.Append(ByteRange);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Di());
		P_0.Append(Contents);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.CR());
		P_0.Append((object?)SubFilter);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Cp());
		P_0.Append((object?)Reason);
		P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.DJ());
		P_0.Append((object?)Time);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(F? P_0, F? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(F? P_0, F? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int[]>.Default.GetHashCode(this.ByteRange)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as F);
	}

	[CompilerGenerated]
	public bool Equals(F? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int[]>.Default.Equals(this.ByteRange, other.ByteRange) && EqualityComparer<byte[]>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a))
			{
				return EqualityComparer<string>.Default.Equals(B, other.B);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public F A()
	{
		return new F(this);
	}

	[CompilerGenerated]
	private F(F original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
	}

	[CompilerGenerated]
	public void A(out int[] P_0, out byte[] P_1, out string P_2, out string P_3, out string P_4)
	{
		P_0 = ByteRange;
		P_1 = Contents;
		P_2 = SubFilter;
		P_3 = Reason;
		P_4 = Time;
	}
}
internal static class f
{
	[CompilerGenerated]
	private sealed class A
	{
		public int A;

		public int a;

		internal (int Width, int Height, byte[] Bgra) A(PdfiumDocument document)
		{
			RenderedPage renderedPage = document.Render(this.A, a);
			return (Width: renderedPage.Width, Height: renderedPage.Height, Bgra: renderedPage.Bgra);
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public int A;

		internal string A(PdfiumDocument document)
		{
			return document.GetText(this.A);
		}
	}

	internal static readonly object A = new object();

	private static bool m_A;

	internal static void A()
	{
		lock (f.A)
		{
			if (!f.m_A)
			{
				fpdfview.FPDF_InitLibrary();
				f.m_A = true;
			}
		}
	}

	internal static (int width, int height, byte[] bgra) A(string P_0, int P_1, int P_2)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(P_2, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Dc());
		return A(P_0, delegate(PdfiumDocument document)
		{
			RenderedPage renderedPage = document.Render(P_1, P_2);
			return (Width: renderedPage.Width, Height: renderedPage.Height, Bgra: renderedPage.Bgra);
		});
	}

	internal static string A(string P_0, int P_1)
	{
		return A(P_0, (PdfiumDocument document) => document.GetText(P_1));
	}

	private static T A<T>(string P_0, Func<PdfiumDocument, T> P_1)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(P_0, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Db());
		try
		{
			using PdfiumDocument arg = PdfiumDocument.Open(P_0);
			return P_1(arg);
		}
		catch (Exception ex) when (((ex is OfficeException || ex is IOException) ? 1 : 0) != 0)
		{
			throw new InvalidDataException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Do(), ex);
		}
	}
}

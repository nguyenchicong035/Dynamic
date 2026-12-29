using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Garden;

namespace C;

internal static class P
{
	private enum Look
	{
		Plain,
		Future,
		Locked
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct a
	{
		public double A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct B
	{
		public double A;
	}

	public const double A = 52.0;

	public const double a = 104.0;

	private static readonly Dictionary<string, BitmapSource> m_A = new Dictionary<string, BitmapSource>();

	private static readonly Dictionary<(string Sheet, Look Look, int Frame, int Frames), ImageSource> m_A = new Dictionary<(string, Look, int, int), ImageSource>();

	public static void A()
	{
		P.m_A.Clear();
		P.m_A.Clear();
	}

	public static ImageSource A(M P_0, string P_1)
	{
		switch (P_0.State)
		{
		case PlotState.Empty:
			return a();
		case PlotState.Stump:
			return A(P_1 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNz(), Look.Plain, 0, 1);
		case PlotState.Bloomed:
			return A(P_1 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anA(), Look.Plain, 5, 6);
		default:
			if (P_0.Wilt > 0)
			{
				int stage = P_0.Stage;
				if (stage >= 1 && stage <= 4)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
					defaultInterpolatedStringHandler.AppendFormatted(P_1);
					defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ana());
					defaultInterpolatedStringHandler.AppendFormatted(Math.Min(P_0.Wilt, 2));
					return A(defaultInterpolatedStringHandler.ToStringAndClear(), Look.Plain, P_0.Stage - 1, 4);
				}
			}
			return A(P_1 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anA(), Look.Plain, Math.Clamp(P_0.Stage, 0, 5), 6);
		}
	}

	public static ImageSource A(string P_0)
	{
		return A(P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anA(), Look.Plain, 5, 6);
	}

	public static ImageSource a(string P_0)
	{
		return A(P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anA(), Look.Locked, 5, 6);
	}

	public static ImageSource B(string P_0)
	{
		if (!P.m_A.TryGetValue((P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anB(), Look.Plain, 0, 1), out ImageSource value))
		{
			CroppedBitmap croppedBitmap = new CroppedBitmap((BitmapSource)A(P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNz(), Look.Plain, 0, 1), new Int32Rect(37, 264, 107, 100));
			croppedBitmap.Freeze();
			value = (P.m_A[(P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anB(), Look.Plain, 0, 1)] = croppedBitmap);
		}
		return value;
	}

	public static ImageSource a()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anb(), Look.Plain, 0, 1);
	}

	public static ImageSource B()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anb(), Look.Future, 0, 1);
	}

	public static ImageSource b(string P_0)
	{
		return A((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cl()) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anc() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anC(), Look.Plain, 0, 1);
	}

	public static ImageSource b()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anD(), Look.Plain, 0, 1);
	}

	public static ImageSource C()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.and(), Look.Plain, 0, 1);
	}

	public static ImageSource c()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anE(), Look.Plain, 0, 1);
	}

	public static ImageSource A(int P_0, bool P_1)
	{
		return A(P_1 ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anF() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ane(), Look.Plain, (P_0 > 1) ? ((P_0 < 5) ? 1 : 2) : 0, 3);
	}

	public static ImageSource D()
	{
		return A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anf(), Look.Plain, 0, 1);
	}

	private static ImageSource A(string P_0, Look P_1, int P_2, int P_3)
	{
		if (P.m_A.TryGetValue((P_0, P_1, P_2, P_3), out ImageSource value))
		{
			return value;
		}
		BitmapSource bitmapSource = C(P_0);
		BitmapSource bitmapSource2 = bitmapSource;
		if (P_3 > 1)
		{
			int num = bitmapSource.PixelWidth / P_3;
			bitmapSource2 = new CroppedBitmap(bitmapSource, new Int32Rect(P_2 * num, 0, num, bitmapSource.PixelHeight));
			bitmapSource2.Freeze();
		}
		value = P_1 switch
		{
			Look.Future => A(bitmapSource2, 0.75), 
			Look.Locked => A(bitmapSource2, 0.65), 
			_ => bitmapSource2, 
		};
		P.m_A[(P_0, P_1, P_2, P_3)] = value;
		return value;
	}

	private static BitmapSource C(string P_0)
	{
		string text = (P_0.Contains('.') ? P_0 : (P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()));
		if (!P.m_A.TryGetValue(text, out BitmapSource value))
		{
			value = (P.m_A[text] = c(text));
		}
		return value;
	}

	private static BitmapSource A(BitmapSource P_0, double P_1)
	{
		a a2 = default(a);
		a2.A = P_1;
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(P_0, PixelFormats.Bgra32, null, 0.0);
		int num = formatConvertedBitmap.PixelWidth * 4;
		byte[] array = new byte[num * formatConvertedBitmap.PixelHeight];
		formatConvertedBitmap.CopyPixels(array, num, 0);
		B b2 = default(B);
		for (int num2 = 0; num2 < array.Length; num2 += 4)
		{
			double num3 = (int)array[num2];
			double num4 = (int)array[num2 + 1];
			double num5 = (int)array[num2 + 2];
			b2.A = 0.2126 * num5 + 0.7152 * num4 + 0.0722 * num3;
			array[num2] = A(num3, ref a2, ref b2);
			array[num2 + 1] = A(num4, ref a2, ref b2);
			array[num2 + 2] = A(num5, ref a2, ref b2);
		}
		BitmapSource bitmapSource = BitmapSource.Create(formatConvertedBitmap.PixelWidth, formatConvertedBitmap.PixelHeight, P_0.DpiX, P_0.DpiY, PixelFormats.Bgra32, null, array, num);
		bitmapSource.Freeze();
		return bitmapSource;
	}

	private static BitmapSource c(string P_0)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.anG() + P_0);
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	[CompilerGenerated]
	internal static byte A(double P_0, ref a P_1, ref B P_2)
	{
		return (byte)Math.Clamp(Math.Round(P_2.A + P_1.A * (P_0 - P_2.A)), 0.0, 255.0);
	}
}
internal sealed class p
{
	[CompilerGenerated]
	private string A = m.A();

	[CompilerGenerated]
	private string a = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j();

	[CompilerGenerated]
	private DateOnly? A;

	[CompilerGenerated]
	private m? A;

	[CompilerGenerated]
	private string? B;

	[CompilerGenerated]
	private int A;

	[CompilerGenerated]
	private DateTimeOffset? A;

	[CompilerGenerated]
	private n? A;

	[CompilerGenerated]
	private int a;

	[CompilerGenerated]
	private int B;

	[CompilerGenerated]
	private string? b;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = text;
		}
	}

	public string Op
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

	public DateOnly? Day
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = dateOnly;
		}
	}

	public m? Cup
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = m2;
		}
	}

	public string? CupId
	{
		[CompilerGenerated]
		get
		{
			return this.B;
		}
		[CompilerGenerated]
		set
		{
			this.B = text;
		}
	}

	public int Seconds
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

	public DateTimeOffset? First
	{
		[CompilerGenerated]
		get
		{
			return this.A;
		}
		[CompilerGenerated]
		set
		{
			this.A = dateTimeOffset;
		}
	}

	public n? Settings
	{
		[CompilerGenerated]
		get
		{
			return A;
		}
		[CompilerGenerated]
		set
		{
			A = n2;
		}
	}

	public int GoalMl
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
		[CompilerGenerated]
		set
		{
			a = num;
		}
	}

	public int CupMl
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		set
		{
			B = num;
		}
	}

	public string? Species
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		set
		{
			b = text;
		}
	}
}

using System;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Pdf.Annotations;

public static class PageGeometry
{
	public static PointF FromView(SizeF pageSize, int rotation, PointF viewPoint)
	{
		A(pageSize, rotation, viewPoint);
		PointF pointF = viewPoint;
		var (num3, num4) = (PointF)(ref pointF);
		return A(rotation) switch
		{
			0 => new PointF(num3, pageSize.Height - num4), 
			90 => new PointF(num4, num3), 
			180 => new PointF(pageSize.Width - num3, num4), 
			_ => new PointF(pageSize.Width - num4, pageSize.Height - num3), 
		};
	}

	public static PointF ToView(SizeF pageSize, int rotation, PointF pagePoint)
	{
		A(pageSize, rotation, pagePoint);
		PointF pointF = pagePoint;
		var (num3, num4) = (PointF)(ref pointF);
		return A(rotation) switch
		{
			0 => new PointF(num3, pageSize.Height - num4), 
			90 => new PointF(num4, num3), 
			180 => new PointF(pageSize.Width - num3, num4), 
			_ => new PointF(pageSize.Height - num4, pageSize.Width - num3), 
		};
	}

	private static int A(int P_0)
	{
		return (P_0 % 360 + 360) % 360;
	}

	private static void A(SizeF P_0, int P_1, PointF P_2)
	{
		if (!float.IsFinite(P_0.Width) || !float.IsFinite(P_0.Height) || P_0.Width <= 0f || P_0.Height <= 0f)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dK());
		}
		if (P_1 % 90 != 0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dk());
		}
		if (!float.IsFinite(P_2.X) || !float.IsFinite(P_2.Y))
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dL());
		}
	}
}

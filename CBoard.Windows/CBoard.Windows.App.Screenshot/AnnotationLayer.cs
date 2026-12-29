using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using A;

namespace CBoard.Windows.App.Screenshot;

internal sealed class AnnotationLayer : FrameworkElement
{
	private IReadOnlyList<s> m_A = Array.Empty<s>();

	private s? m_A;

	private Drawing? m_A;

	private double m_A;

	public void A(IReadOnlyList<s> P_0)
	{
		this.m_A = P_0;
		this.m_A = null;
		InvalidateVisual();
	}

	public void A(s? P_0)
	{
		this.m_A = P_0;
		InvalidateVisual();
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		if (this.m_A == null || this.m_A != pixelsPerDip)
		{
			this.m_A = A(pixelsPerDip);
			this.m_A = pixelsPerDip;
		}
		drawingContext.DrawDrawing(this.m_A);
		if ((object)this.m_A != null)
		{
			t.A(drawingContext, this.m_A, pixelsPerDip);
		}
	}

	private DrawingGroup A(double P_0)
	{
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			foreach (s item in this.m_A)
			{
				t.A(drawingContext, item, P_0);
			}
		}
		drawingGroup.Freeze();
		return drawingGroup;
	}
}

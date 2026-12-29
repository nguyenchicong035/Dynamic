using System;

namespace CBoard.Windows.App.Recording;

[Flags]
internal enum FrameEdges
{
	None = 0,
	Left = 1,
	Top = 2,
	Right = 4,
	Bottom = 8
}

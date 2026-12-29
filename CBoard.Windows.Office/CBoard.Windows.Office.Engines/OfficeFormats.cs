using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Engines;

public static class OfficeFormats
{
	public static OfficeFamily? FamilyOf(string extension)
	{
		string text = extension.ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length != 4)
			{
				if (length == 5)
				{
					char c = text[4];
					if (c != 'b')
					{
						if (c != 'm')
						{
							if (c == 'x')
							{
								if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fL())
								{
									goto IL_01d8;
								}
								if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FE())
								{
									goto IL_01e1;
								}
								if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fl() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fM())
								{
									goto IL_01ea;
								}
							}
						}
						else
						{
							if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fm())
							{
								goto IL_01d8;
							}
							if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fN())
							{
								goto IL_01e1;
							}
						}
					}
					else if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fn())
					{
						goto IL_01e1;
					}
				}
			}
			else
			{
				switch (text[1])
				{
				case 'd':
					break;
				case 'r':
					goto IL_0145;
				case 'o':
					goto IL_015a;
				case 'x':
					goto IL_018f;
				case 'c':
					goto IL_019e;
				case 't':
					goto IL_01ad;
				case 'p':
					goto IL_01bc;
				default:
					goto IL_01f3;
				}
				if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fO() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fo())
				{
					goto IL_01d8;
				}
			}
		}
		goto IL_01f3;
		IL_019e:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fr())
		{
			goto IL_01e1;
		}
		goto IL_01f3;
		IL_01e1:
		return OfficeFamily.Excel;
		IL_015a:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fp())
		{
			goto IL_01d8;
		}
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fQ())
		{
			goto IL_01e1;
		}
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fq())
		{
			goto IL_01ea;
		}
		goto IL_01f3;
		IL_01ea:
		return OfficeFamily.PowerPoint;
		IL_01f3:
		return null;
		IL_01bc:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fs() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fT())
		{
			goto IL_01ea;
		}
		goto IL_01f3;
		IL_01d8:
		return OfficeFamily.Word;
		IL_0145:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fP())
		{
			goto IL_01d8;
		}
		goto IL_01f3;
		IL_01ad:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fS())
		{
			goto IL_01e1;
		}
		goto IL_01f3;
		IL_018f:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fR())
		{
			goto IL_01e1;
		}
		goto IL_01f3;
	}
}

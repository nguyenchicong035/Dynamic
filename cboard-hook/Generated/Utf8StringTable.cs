using System.Runtime.InteropServices;
using System.Text;

namespace _003CPrivateImplementationDetails_003E_007BDE61D37F_002DE228_002D423E_002DA611_002DE1AE0ADE1BFB_007D;

[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
internal class _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 164)]
	private struct _2
	{
	}

	internal static _2 _3/* Not supported: data(87 86 C9 CE CB C1 D8 CE CE C2 D5 C5 C3 E4 E6 EA FB E9 FC E6 F6 F0 F3 F6 ED F7 F5 F3 E3 F0 85 C5 EB F2 E4 E6 EF EB AC E4 E5 ED EF F3 E3 E3 A4 AD BA F8 F0 F8 EC EC A7 BD FC FC E4 B1 DC C4 DB DB C6 CB 86 86 CE 9C 89 9E 91 8A 8F 8F B9 8E 80 C9 DA 94 8A D9 9F 91 DC 98 84 96 9E 85 D6 83 9C 90 EA A2 BB A5 AF A1 A8 ED A6 AC A5 B2 E6 A9 AB B1 FA AF AA B8 BD B4 F5 B4 BC A5 B1 BD BF B3 F4 9F 79 64 66 13 0E 6C 6E 42 43 51 44 0F 71 4E 4A 41 55 4C 4B 17 5B 47 59 5E 50 5C 51 43 52 1A 5C 5A 65 60 32 29) */;

	internal static byte[] _4 = new byte[164]
	{
		135, 134, 201, 206, 203, 193, 216, 206, 206, 194,
		213, 197, 195, 228, 230, 234, 251, 233, 252, 230,
		246, 240, 243, 246, 237, 247, 245, 243, 227, 240,
		133, 197, 235, 242, 228, 230, 239, 235, 172, 228,
		229, 237, 239, 243, 227, 227, 164, 173, 186, 248,
		240, 248, 236, 236, 167, 189, 252, 252, 228, 177,
		220, 196, 219, 219, 198, 203, 134, 134, 206, 156,
		137, 158, 145, 138, 143, 143, 185, 142, 128, 201,
		218, 148, 138, 217, 159, 145, 220, 152, 132, 150,
		158, 133, 214, 131, 156, 144, 234, 162, 187, 165,
		175, 161, 168, 237, 166, 172, 165, 178, 230, 169,
		171, 177, 250, 175, 170, 184, 189, 180, 245, 180,
		188, 165, 177, 189, 191, 179, 244, 159, 121, 100,
		102, 19, 14, 108, 110, 66, 67, 81, 68, 15,
		113, 78, 74, 65, 85, 76, 75, 23, 91, 71,
		89, 94, 80, 92, 81, 67, 82, 26, 92, 90,
		101, 96, 50, 41
	};

	internal static string[] _5 = new string[9];

	private static string _6(int P_0, int P_1, int P_2)
	{
		string text = Encoding.UTF8.GetString(_4, P_1, P_2);
		_5[P_0] = text;
		return text;
	}

	public static string A()
	{
		return _5[0] ?? _6(0, 0, 7);
	}

	public static string a()
	{
		return _5[1] ?? _6(1, 7, 6);
	}

	public static string B()
	{
		return _5[2] ?? _6(2, 13, 17);
	}

	public static string b()
	{
		return _5[3] ?? _6(3, 30, 1);
	}

	public static string C()
	{
		return _5[4] ?? _6(4, 31, 17);
	}

	public static string c()
	{
		return _5[5] ?? _6(5, 48, 71);
	}

	public static string D()
	{
		return _5[6] ?? _6(6, 119, 14);
	}

	public static string d()
	{
		return _5[7] ?? _6(7, 133, 18);
	}

	public static string E()
	{
		return _5[8] ?? _6(8, 151, 13);
	}

	static _0DD820DB_002DBE84_002D498B_002D89B1_002D40DDDBFDB676()
	{
		for (int i = 0; i < _4.Length; i++)
		{
			_4[i] = (byte)(_4[i] ^ i ^ 0xAA);
		}
	}
}

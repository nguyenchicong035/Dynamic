using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.Office.Engines;

namespace A
{
	internal sealed class W
	{
		[CompilerGenerated]
		private Color A = Color.FromRgb(229, 57, 53);

		[CompilerGenerated]
		private double A = 4.0;

		public Color Color
		{
			[CompilerGenerated]
			get
			{
				return this.A;
			}
			[CompilerGenerated]
			set
			{
				this.A = color;
			}
		}

		public double Thickness
		{
			[CompilerGenerated]
			get
			{
				return A;
			}
			[CompilerGenerated]
			set
			{
				A = num;
			}
		}
	}
	internal sealed class w : IDisposable
	{
		private delegate nint A(int P_0, nint P_1, nint P_2);

		private const int m_A = 786;

		private const int m_a = 17218;

		private const int m_B = 13;

		private const int b = 256;

		private const int C = 257;

		private const int c = 260;

		private const int D = 261;

		private static readonly nint m_A = new IntPtr(-3);

		private readonly HwndSource m_A;

		private readonly Dispatcher m_A = Dispatcher.CurrentDispatcher;

		private readonly A m_A;

		private bool m_A;

		private nint m_a;

		private z m_A;

		[CompilerGenerated]
		private Action? m_A;

		public bool IsRegistered
		{
			get
			{
				if (!this.m_A)
				{
					return this.m_a != IntPtr.Zero;
				}
				return true;
			}
		}

		public event Action? Pressed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public w()
		{
			this.m_A = new HwndSource(new HwndSourceParameters(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EU())
			{
				ParentWindow = w.m_A,
				WindowStyle = 0
			});
			this.m_A.AddHook(OnMessage);
			this.m_A = OnKeyboard;
		}

		public bool A(z P_0)
		{
			A();
			this.m_A = X.A(this.m_A.Handle, 17218, P_0.Modifiers | 0x4000, P_0.VirtualKey);
			if (P_0.VirtualKey == 44)
			{
				this.m_A = P_0;
				this.m_a = A(13, this.m_A, A(null), 0u);
			}
			return IsRegistered;
		}

		public void A()
		{
			if (this.m_A)
			{
				X.A(this.m_A.Handle, 17218);
				this.m_A = false;
			}
			if (this.m_a != IntPtr.Zero)
			{
				A(this.m_a);
				this.m_a = IntPtr.Zero;
			}
		}

		public void Dispose()
		{
			A();
			this.m_A.RemoveHook(OnMessage);
			this.m_A.Dispose();
		}

		private nint OnMessage(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
		{
			if (msg == 786 && ((IntPtr)wParam).ToInt32() == 17218)
			{
				handled = true;
				this.m_A?.Invoke();
			}
			return IntPtr.Zero;
		}

		private nint OnKeyboard(int code, nint wParam, nint lParam)
		{
			long num = wParam;
			if (code >= 0 && Marshal.ReadInt32(lParam) == (int)this.m_A.VirtualKey && a() == this.m_A.Modifiers)
			{
				if ((num == 257 || num == 261) ? true : false)
				{
					this.m_A.BeginInvoke((Action)delegate
					{
						this.m_A?.Invoke();
					});
				}
				if (((ulong)(num - 256) <= 1uL || (ulong)(num - 260) <= 1uL) ? true : false)
				{
					return new IntPtr(1);
				}
			}
			return A(IntPtr.Zero, code, wParam, lParam);
		}

		private static uint a()
		{
			if (a(91) || a(92))
			{
				return uint.MaxValue;
			}
			return (uint)(a(17) ? 2 : 0) | (a(18) ? 1u : 0u) | (uint)(a(16) ? 4 : 0);
		}

		[DllImport("user32.dll", EntryPoint = "SetWindowsHookEx", SetLastError = true)]
		private static extern nint A(int P_0, A P_1, nint P_2, uint P_3);

		[DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool A(nint P_0);

		[DllImport("user32.dll", EntryPoint = "CallNextHookEx")]
		private static extern nint A(nint P_0, int P_1, nint P_2, nint P_3);

		[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
		private static extern short A(int P_0);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandle")]
		private static extern nint A(string? P_0);

		[CompilerGenerated]
		private void B()
		{
			this.m_A?.Invoke();
		}

		[CompilerGenerated]
		internal static bool a(int P_0)
		{
			return (A(P_0) & 0x8000) != 0;
		}
	}
}
namespace a
{
	internal sealed class W(string Hint, IReadOnlyList<v> Targets) : IEquatable<W>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<v> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(W);
			}
		}

		public string Hint
		{
			[CompilerGenerated]
			get
			{
				return this.Hint;
			}
			[CompilerGenerated]
			init
			{
				this.Hint = text;
			}
		}

		public IReadOnlyList<v> Targets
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

		public W(string Hint, IReadOnlyList<v> Targets)
		{
			this.m_A = Hint;
			this.m_A = Targets;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acv());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acW());
			P_0.Append((object?)Hint);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acw());
			P_0.Append(Targets);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(W? P_0, W? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(W? P_0, W? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Hint)) * -1521134295 + EqualityComparer<IReadOnlyList<v>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as W);
		}

		[CompilerGenerated]
		public bool Equals(W? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Hint, other.Hint))
				{
					return EqualityComparer<IReadOnlyList<v>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public W A()
		{
			return new W(this);
		}

		[CompilerGenerated]
		private W(W original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out IReadOnlyList<v> P_1)
		{
			P_0 = Hint;
			P_1 = Targets;
		}
	}
	internal static class w
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<string, long> A;

			public static Func<string, bool> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<OfficeFamily?, bool> A;

			public static Func<(int Pages, int Signatures)?, bool> A;

			public static Func<(int Pages, int Signatures)?, int> A;

			public static Func<OfficeFamily?, bool> a;

			public static Func<OfficeFamily?, bool> B;

			public static Func<OfficeFamily?, bool> b;

			internal bool A(OfficeFamily? P_0)
			{
				return !P_0.HasValue;
			}

			internal bool A((int Pages, int Signatures)? i)
			{
				return i.HasValue;
			}

			internal int a((int Pages, int Signatures)? i)
			{
				return i.Value.Pages;
			}

			internal bool a(OfficeFamily? P_0)
			{
				return P_0.HasValue;
			}

			internal bool B(OfficeFamily? P_0)
			{
				return P_0 == OfficeFamily.Excel;
			}

			internal bool b(OfficeFamily? P_0)
			{
				return P_0 == OfficeFamily.Excel;
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public Func<string, bool> A;

			public List<v> A;

			public IReadOnlyList<string> A;

			public Func<string, (int Pages, int Signatures)?> A;

			public Func<OfficeFamily, bool> A;

			internal OfficeFamily? A(string P_0)
			{
				if (!this.A(P_0))
				{
					return OfficeFormats.FamilyOf(Path.GetExtension(P_0));
				}
				return null;
			}

			internal bool a(string P_0)
			{
				if (!this.A(P_0))
				{
					return Path.GetExtension(P_0).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}

			internal bool B(string P_0)
			{
				if (!this.A(P_0))
				{
					return V.A(P_0);
				}
				return false;
			}

			internal void A(string P_0, string P_1, bool P_2 = false)
			{
				b b2 = new b
				{
					A = P_0
				};
				u u2 = V.All.Single(b2.A);
				List<v> list = this.A;
				string id = b2.A;
				string text = b2.A;
				string text2 = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()) ? global::a.A.Tools_Compress : ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz())) ? u2.Name : global::a.A.Tools_ConvertShort));
				string name = text2;
				text = b2.A;
				bool flag = ((text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ() || text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()) ? true : false);
				list.Add(new v(id, name, P_1, flag || (b2.A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA() && this.A.Count == 1), P_2));
			}

			internal (int Pages, int Signatures)? b(string P_0)
			{
				return this.A?.Invoke(P_0);
			}

			internal bool A(OfficeFamily? P_0)
			{
				return !this.A(P_0.Value);
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			internal bool A(u P_0)
			{
				return P_0.Id == this.A;
			}
		}

		internal static readonly string[][] A = new string[2][]
		{
			new string[8]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBN(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBO(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ()
			},
			new string[6]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abS(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBn(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX()
			}
		};

		internal const string A = "edit-picture";

		internal static W? A(IReadOnlyList<string> P_0, Func<OfficeFamily, bool> P_1, Func<string, bool> P_2, Func<string, (int Pages, int Signatures)?>? pdf = null, Func<string, long>? length = null, bool P_5 = false, bool P_6 = true)
		{
			B CS_0024_003C_003E8__locals51 = new B();
			CS_0024_003C_003E8__locals51.A = P_2;
			CS_0024_003C_003E8__locals51.A = P_0;
			CS_0024_003C_003E8__locals51.A = pdf;
			CS_0024_003C_003E8__locals51.A = P_1;
			if (length == null)
			{
				length = A;
			}
			if (CS_0024_003C_003E8__locals51.A.Count == 0)
			{
				return null;
			}
			OfficeFamily?[] source = CS_0024_003C_003E8__locals51.A.Select((string text5) => (!CS_0024_003C_003E8__locals51.A(text5)) ? OfficeFormats.FamilyOf(Path.GetExtension(text5)) : ((OfficeFamily?)null)).ToArray();
			int num = CS_0024_003C_003E8__locals51.A.Count((string text5) => !CS_0024_003C_003E8__locals51.A(text5) && Path.GetExtension(text5).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw(), StringComparison.OrdinalIgnoreCase));
			int num2 = CS_0024_003C_003E8__locals51.A.Count((string text5) => !CS_0024_003C_003E8__locals51.A(text5) && V.A(text5));
			if (source.All((OfficeFamily? officeFamily) => !officeFamily.HasValue) && num == 0 && num2 == 0)
			{
				return null;
			}
			CS_0024_003C_003E8__locals51.A = new List<v>();
			string hint = global::a.A.Tools_ToPdf;
			bool num3 = num == CS_0024_003C_003E8__locals51.A.Count;
			bool flag = num3 && CS_0024_003C_003E8__locals51.A.Count == 1;
			if (num3)
			{
				hint = (flag ? global::a.A.Tools_HintPdf : global::a.A.Tools_HintPdfs);
				(int, int)?[] array = CS_0024_003C_003E8__locals51.A.Select((string arg) => CS_0024_003C_003E8__locals51.A?.Invoke(arg)).ToArray();
				string text = Z.A(CS_0024_003C_003E8__locals51.A.Sum(length));
				if (flag)
				{
					(int, int)? tuple = array[0];
					string text2;
					if (tuple.HasValue)
					{
						int item = tuple.GetValueOrDefault().Item2;
						text2 = item switch
						{
							0 => global::a.A.Tools_SigNone, 
							1 => global::a.A.Tools_SigCountOne, 
							_ => global::a.A.A(global::a.A.Tools_SigCount, item), 
						};
					}
					else
					{
						text2 = global::a.A.Tools_AllForFile;
					}
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abr(), text2);
					string text3 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abQ();
					tuple = array[0];
					CS_0024_003C_003E8__locals51.A(text3, (!tuple.HasValue) ? global::a.A.Tools_PickOrder : global::a.A.A(tuple.GetValueOrDefault().Item1));
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX(), global::a.A.A(global::a.A.Tools_SubSizeNow, text));
				}
				else
				{
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBo(), array.All(((int Pages, int Signatures)? tuple2) => tuple2.HasValue) ? global::a.A.A(global::a.A.Tools_FilesPages, CS_0024_003C_003E8__locals51.A.Count, array.Sum(((int Pages, int Signatures)? tuple2) => tuple2.Value.Pages)) : global::a.A.Tools_PickOrder);
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBX(), global::a.A.A(global::a.A.Tools_SubFilesSize, CS_0024_003C_003E8__locals51.A.Count, text));
				}
			}
			else if (num > 0)
			{
				hint = global::a.A.Tools_AllTools;
			}
			else if (num2 == CS_0024_003C_003E8__locals51.A.Count)
			{
				string text4 = Z.A(CS_0024_003C_003E8__locals51.A.Sum(length));
				int num4;
				if (!P_6 && CS_0024_003C_003E8__locals51.A != null && CS_0024_003C_003E8__locals51.A.Count == 1)
				{
					string path = CS_0024_003C_003E8__locals51.A[0];
					num4 = (Path.GetExtension(path).Equals(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EE(), StringComparison.OrdinalIgnoreCase) ? 1 : 0);
				}
				else
				{
					num4 = 0;
				}
				bool flag2 = (byte)num4 != 0;
				if (CS_0024_003C_003E8__locals51.A.Count == 1)
				{
					hint = global::a.A.Tools_HintPicture;
					if (P_5)
					{
						CS_0024_003C_003E8__locals51.A.Add(new v(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.acX(), global::a.A.Drop_Edit, flag2 ? global::a.A.Tools_NeedsHeif : global::a.A.Drop_EditHint, Start: false, flag2));
					}
				}
				else
				{
					hint = global::a.A.Tools_HintPictures;
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBI(), global::a.A.A(global::a.A.Tools_SubPicturesPdf, CS_0024_003C_003E8__locals51.A.Count));
				}
				CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBz(), flag2 ? global::a.A.Tools_NeedsHeif : global::a.A.Tools_SubConvertPicture, flag2);
				CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.abA(), flag2 ? global::a.A.Tools_NeedsHeif : ((CS_0024_003C_003E8__locals51.A.Count == 1) ? global::a.A.A(global::a.A.Tools_SubSizeNow, text4) : global::a.A.A(global::a.A.Tools_SubPicturesSize, CS_0024_003C_003E8__locals51.A.Count, text4)), flag2);
				if (flag2)
				{
					CS_0024_003C_003E8__locals51.A.Add(new v(null, global::a.A.Tools_OpenInTools, global::a.A.Tools_OpenHeif, Start: false, Locked: false));
					return new W(hint, CS_0024_003C_003E8__locals51.A);
				}
			}
			else if (source.All((OfficeFamily? officeFamily) => officeFamily.HasValue))
			{
				bool flag3 = source.Any((OfficeFamily? officeFamily) => !CS_0024_003C_003E8__locals51.A(officeFamily.Value));
				CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCZ(), flag3 ? global::a.A.Tools_NeedsEngine : ((CS_0024_003C_003E8__locals51.A.Count > 1 && source.All((OfficeFamily? officeFamily) => officeFamily == OfficeFamily.Excel)) ? global::a.A.A(global::a.A.Tools_SubWorkbooks, CS_0024_003C_003E8__locals51.A.Count) : A(CS_0024_003C_003E8__locals51.A)), flag3);
				if (CS_0024_003C_003E8__locals51.A.Count > 1 && CS_0024_003C_003E8__locals51.A.All(global::B.C.A))
				{
					hint = global::a.A.Tools_HintMerge;
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBJ(), global::a.A.Tools_PickOrder);
				}
				if (CS_0024_003C_003E8__locals51.A.Count > 1 && source.All((OfficeFamily? officeFamily) => officeFamily == OfficeFamily.Excel))
				{
					hint = global::a.A.Tools_HintMerge;
					CS_0024_003C_003E8__locals51.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBi(), global::a.A.Tools_PickHow);
				}
			}
			else
			{
				hint = global::a.A.Tools_AllTools;
			}
			CS_0024_003C_003E8__locals51.A.Add(new v(null, global::a.A.Tools_OpenInTools, flag ? global::a.A.Tools_MorePdf : global::a.A.Tools_AllForFile, Start: false, Locked: false));
			return new W(hint, CS_0024_003C_003E8__locals51.A);
		}

		private static long A(string P_0)
		{
			try
			{
				return new FileInfo(P_0).Length;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) ? 1 : 0) != 0)
			{
				return 0L;
			}
		}

		private static string A(IReadOnlyList<string> P_0)
		{
			if (P_0.Count != 1)
			{
				return global::a.A.A(global::a.A.Tools_NextToOriginals, P_0.Count);
			}
			return global::a.A.A(global::a.A.Tools_NextToOriginal, Path.GetFileNameWithoutExtension(P_0[0]) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aBw());
		}
	}
}

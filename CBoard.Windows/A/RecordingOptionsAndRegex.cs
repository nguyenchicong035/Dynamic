using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Recording;
using Microsoft.Win32;
using NAudio.CoreAudioApi;

namespace A
{
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal sealed class H : Regex
	{
		private sealed class A : RegexRunnerFactory
		{
			private sealed class A : RegexRunner
			{
				protected override void Scan(ReadOnlySpan<char> inputSpan)
				{
					while (A(inputSpan) && !a(inputSpan) && runtextpos != inputSpan.Length)
					{
						runtextpos++;
						if (global::A.I.A)
						{
							CheckTimeout();
						}
					}
				}

				private bool A(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					if ((uint)num < (uint)P_0.Length)
					{
						int num2 = P_0.Slice(num).IndexOfAny(global::A.I.a);
						if (num2 >= 0)
						{
							runtextpos = num + num2;
							return true;
						}
					}
					runtextpos = P_0.Length;
					return false;
				}

				private bool a(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					int start = num;
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					int num2;
					for (num2 = 0; (uint)num2 < (uint)readOnlySpan.Length && char.IsWhiteSpace(readOnlySpan[num2]); num2++)
					{
					}
					if (num2 == 0)
					{
						return false;
					}
					readOnlySpan = readOnlySpan.Slice(num2);
					Capture(0, start, runtextpos = num + num2);
					return true;
				}
			}

			protected override RegexRunner CreateInstance()
			{
				return new A();
			}
		}

		internal static readonly global::A.H A = new global::A.H();

		private H()
		{
			pattern = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.f();
			roptions = RegexOptions.None;
			Regex.ValidateMatchTimeout(global::A.I.A);
			internalMatchTimeout = global::A.I.A;
			factory = new A();
			capsize = 1;
		}
	}
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
	internal sealed class h : Regex
	{
		private sealed class A : RegexRunnerFactory
		{
			private sealed class A : RegexRunner
			{
				protected override void Scan(ReadOnlySpan<char> inputSpan)
				{
					while (A(inputSpan) && !a(inputSpan) && runtextpos != inputSpan.Length)
					{
						runtextpos++;
						if (global::A.I.A)
						{
							CheckTimeout();
						}
					}
				}

				private bool A(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					if (num <= P_0.Length - 5)
					{
						ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
						int num2;
						for (num2 = 0; num2 < readOnlySpan.Length - 4; num2++)
						{
							int num3 = readOnlySpan.Slice(num2).IndexOf('[');
							if (num3 < 0)
							{
								break;
							}
							num2 += num3;
							if ((uint)(num2 + 1) >= (uint)readOnlySpan.Length)
							{
								break;
							}
							if (char.IsDigit(readOnlySpan[num2 + 1]))
							{
								runtextpos = num + num2;
								return true;
							}
						}
					}
					runtextpos = P_0.Length;
					return false;
				}

				private bool a(ReadOnlySpan<char> P_0)
				{
					int num = runtextpos;
					int start = num;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					int num8 = 0;
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					if (readOnlySpan.IsEmpty || readOnlySpan[0] != '[')
					{
						A(0);
						return false;
					}
					num++;
					readOnlySpan = P_0.Slice(num);
					num2 = num;
					int num9;
					for (num9 = 0; num9 < 3 && (uint)num9 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num9]); num9++)
					{
					}
					if (num9 == 0)
					{
						A(0);
						return false;
					}
					readOnlySpan = readOnlySpan.Slice(num9);
					num += num9;
					Capture(1, num2, num);
					if (readOnlySpan.IsEmpty || readOnlySpan[0] != ':')
					{
						A(0);
						return false;
					}
					num++;
					readOnlySpan = P_0.Slice(num);
					num3 = num;
					num5 = num;
					int num10;
					for (num10 = 0; num10 < 2 && (uint)num10 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num10]); num10++)
					{
					}
					if (num10 == 0)
					{
						A(0);
						return false;
					}
					readOnlySpan = readOnlySpan.Slice(num10);
					num += num10;
					num6 = num;
					num5++;
					while (true)
					{
						num4 = Crawlpos();
						num7 = 0;
						while (true)
						{
							global::A.I.A(ref runstack, ref num8, Crawlpos(), num);
							num7++;
							char c2;
							if (!readOnlySpan.IsEmpty && !((c2 = readOnlySpan[0]) != '.' && c2 != ':'))
							{
								num++;
								readOnlySpan = P_0.Slice(num);
								int num11;
								for (num11 = 0; num11 < 3 && (uint)num11 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num11]); num11++)
								{
								}
								if (num11 != 0)
								{
									readOnlySpan = readOnlySpan.Slice(num11);
									num += num11;
									if (num7 == 0)
									{
										continue;
									}
									goto IL_0244;
								}
							}
							goto IL_020a;
							IL_0244:
							Capture(2, num3, num);
							if (!readOnlySpan.IsEmpty && readOnlySpan[0] == ']')
							{
								Capture(0, start, runtextpos = num + 1);
								return true;
							}
							goto IL_020a;
							IL_020a:
							if (--num7 < 0)
							{
								break;
							}
							num = runstack[--num8];
							A(runstack[--num8]);
							readOnlySpan = P_0.Slice(num);
							goto IL_0244;
						}
						A(num4);
						if (global::A.I.A)
						{
							CheckTimeout();
						}
						if (num5 >= num6)
						{
							break;
						}
						num = --num6;
						readOnlySpan = P_0.Slice(num);
					}
					A(0);
					return false;
				}

				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[CompilerGenerated]
				private void A(int P_0)
				{
					while (Crawlpos() > P_0)
					{
						Uncapture();
					}
				}
			}

			protected override RegexRunner CreateInstance()
			{
				return new A();
			}
		}

		internal static readonly global::A.h A = new global::A.h();

		private h()
		{
			pattern = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.G();
			roptions = RegexOptions.None;
			Regex.ValidateMatchTimeout(global::A.I.A);
			internalMatchTimeout = global::A.I.A;
			factory = new A();
			capsize = 3;
		}
	}
}
namespace a
{
	internal sealed class H : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<g, bool> A;

			public static Func<g, bool> a;

			internal bool A(g P_0)
			{
				return P_0.IsDefault;
			}

			internal bool a(g P_0)
			{
				return P_0.IsDefault;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public g A;

			public int A;

			public H A;

			internal Task<F> A()
			{
				return F.A(this.A.Id);
			}

			internal bool a()
			{
				return this.A == this.A.m_A;
			}

			internal void A(F? P_0)
			{
				this.A.m_A = P_0;
			}

			internal void B()
			{
				this.A.MicState = MicState.Blocked;
				this.A.m_A?.Invoke();
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public int A;

			public H A;

			internal bool A()
			{
				return this.A == this.A.m_a;
			}

			internal void A(F? P_0)
			{
				this.A.m_a = P_0;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public string A;

			internal Task<F> A()
			{
				return F.a(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public string A;

			internal g A(MMDevice P_0)
			{
				return new g(P_0.ID, P_0.FriendlyName, P_0.ID == this.A);
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public string A;

			internal bool A(g P_0)
			{
				return P_0.Id == this.A;
			}
		}

		private const string m_A = "Software\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\microphone";

		private readonly SynchronizationContext? m_A = SynchronizationContext.Current;

		private float[] m_A = Array.Empty<float>();

		private volatile F? m_A;

		private volatile F? m_a;

		private int m_A;

		private int m_a;

		private bool m_A;

		private bool m_a;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<g> m_A;

		[CompilerGenerated]
		private readonly IReadOnlyList<g> m_a;

		[CompilerGenerated]
		private g? m_A;

		[CompilerGenerated]
		private g? m_a;

		[CompilerGenerated]
		private MicState m_A;

		[CompilerGenerated]
		private bool m_B;

		public IReadOnlyList<g> Mics
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		public IReadOnlyList<g> Speakers
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
		}

		public g? Mic
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = g2;
			}
		}

		public g? Speaker
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			private set
			{
				this.m_a = g2;
			}
		}

		public MicState MicState
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = micState;
			}
		}

		public bool MicWanted => this.m_A;

		public bool MicOn
		{
			get
			{
				if (this.m_A)
				{
					return MicState == MicState.Ok;
				}
				return false;
			}
		}

		public bool SystemOn
		{
			[CompilerGenerated]
			get
			{
				return this.m_B;
			}
			[CompilerGenerated]
			private set
			{
				this.m_B = flag;
			}
		}

		public event Action? Changed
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

		public H(bool mic, string? micId, bool system, string? speakerId)
		{
			this.m_A = A(DataFlow.Capture);
			this.m_a = A(DataFlow.Render);
			Mic = A(Mics, micId);
			Speaker = A(Speakers, speakerId);
			MicState = ((Mics.Count == 0) ? MicState.None : (c() ? MicState.Blocked : MicState.Ok));
			this.m_A = mic;
			SystemOn = system;
			b();
			C();
		}

		public void A(bool P_0)
		{
			if (MicState == MicState.Ok && P_0 != this.m_A)
			{
				this.m_A = P_0;
				b();
				this.m_A?.Invoke();
			}
		}

		public void a(bool P_0)
		{
			if (P_0 != SystemOn)
			{
				SystemOn = P_0;
				C();
				this.m_A?.Invoke();
			}
		}

		public void A(g P_0)
		{
			Mic = P_0;
			this.m_A = true;
			b();
			this.m_A?.Invoke();
		}

		public void a(g P_0)
		{
			Speaker = P_0;
			SystemOn = true;
			C();
			this.m_A?.Invoke();
		}

		public float A()
		{
			return this.m_A?.A() ?? 0f;
		}

		public float a()
		{
			return this.m_a?.A() ?? 0f;
		}

		public void A(Span<short> P_0)
		{
			if (this.m_A.Length != P_0.Length)
			{
				this.m_A = new float[P_0.Length];
			}
			Array.Clear(this.m_A);
			this.m_A?.A(this.m_A);
			this.m_a?.A(this.m_A);
			A(this.m_A, P_0);
		}

		public void B()
		{
			this.m_A?.a();
			this.m_a?.a();
		}

		public void Dispose()
		{
			this.m_a = true;
			this.m_A?.Dispose();
			this.m_a?.Dispose();
			this.m_A = (this.m_a = null);
		}

		internal static void A(ReadOnlySpan<float> P_0, Span<short> P_1)
		{
			for (int num = 0; num < P_1.Length; num++)
			{
				P_1[num] = (short)Math.Clamp(P_0[num] * 32767f, -32768f, 32767f);
			}
		}

		private void b()
		{
			this.m_A?.Dispose();
			this.m_A = null;
			int A = ++this.m_A;
			if (!MicOn)
			{
				return;
			}
			g A2 = Mic;
			if ((object)A2 != null)
			{
				this.A(() => F.A(A2.Id), () => A == this.m_A, delegate(F? P_0)
				{
					this.m_A = P_0;
				}, delegate
				{
					MicState = MicState.Blocked;
					this.m_A?.Invoke();
				});
			}
		}

		private void C()
		{
			this.m_a?.Dispose();
			this.m_a = null;
			int A = ++this.m_a;
			if (SystemOn)
			{
				string A2 = Speaker?.Id;
				this.A(() => F.a(A2), () => A == this.m_a, delegate(F? P_0)
				{
					this.m_a = P_0;
				}, null);
			}
		}

		private async Task A(Func<Task<F>> P_0, Func<bool> P_1, Action<F?> set, Action? blocked)
		{
			try
			{
				F f2 = await P_0();
				if (this.m_a || !P_1())
				{
					f2.Dispose();
					return;
				}
				f2.Failed += delegate
				{
					this.m_A?.Post(delegate
					{
						this.m_A?.Invoke();
					}, null);
				};
				set(f2);
			}
			catch (Exception ex) when (F.A(ex))
			{
				if (ex is UnauthorizedAccessException && blocked != null && !this.m_a && P_1())
				{
					blocked();
				}
			}
		}

		internal static IReadOnlyList<g> B(bool P_0)
		{
			return A(P_0 ? DataFlow.Capture : DataFlow.Render);
		}

		private static List<g> A(DataFlow P_0)
		{
			try
			{
				using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
				string A = (mMDeviceEnumerator.HasDefaultAudioEndpoint(P_0, Role.Console) ? mMDeviceEnumerator.GetDefaultAudioEndpoint(P_0, Role.Console).ID : null);
				return (from mMDevice in mMDeviceEnumerator.EnumerateAudioEndPoints(P_0, DeviceState.Active)
					select new g(mMDevice.ID, mMDevice.FriendlyName, mMDevice.ID == A) into g2
					orderby g2.IsDefault descending
					select g2).ToList();
			}
			catch (Exception ex) when (F.A(ex))
			{
				return new List<g>();
			}
		}

		internal static g? A(IReadOnlyList<g> devices, string? P_1)
		{
			return devices.FirstOrDefault((g g2) => g2.Id == P_1) ?? devices.FirstOrDefault((g g2) => g2.IsDefault) ?? devices.FirstOrDefault();
		}

		private static bool c()
		{
			if (!A(Registry.LocalMachine, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aab()) && !A(Registry.CurrentUser, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aab()))
			{
				return A(Registry.CurrentUser, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaC());
			}
			return true;
		}

		[CompilerGenerated]
		private void D()
		{
			this.m_A?.Post(delegate
			{
				this.m_A?.Invoke();
			}, null);
		}

		[CompilerGenerated]
		private void A(object? P_0)
		{
			this.m_A?.Invoke();
		}

		[CompilerGenerated]
		internal static bool A(RegistryKey P_0, string P_1)
		{
			using RegistryKey registryKey = P_0.OpenSubKey(P_1);
			return string.Equals(registryKey?.GetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aac()) as string, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaD(), StringComparison.OrdinalIgnoreCase);
		}
	}
	internal sealed class h(RecordingArea Area, int FramesPerSecond, bool IncludeCursor, string Folder, bool Microphone = false, string? MicrophoneDevice = null, bool SystemAudio = true, string? SpeakerDevice = null, bool HighlightCursor = false) : IEquatable<h>
	{
		[CompilerGenerated]
		private readonly RecordingArea m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly string? a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly bool b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(h);
			}
		}

		public RecordingArea Area
		{
			[CompilerGenerated]
			get
			{
				return this.Area;
			}
			[CompilerGenerated]
			init
			{
				this.Area = recordingArea;
			}
		}

		public int FramesPerSecond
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

		public bool IncludeCursor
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

		public string Folder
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

		public bool Microphone
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = flag;
			}
		}

		public string? MicrophoneDevice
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

		public bool SystemAudio
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = flag;
			}
		}

		public string? SpeakerDevice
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

		public bool HighlightCursor
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = flag;
			}
		}

		public h(RecordingArea Area, int FramesPerSecond, bool IncludeCursor, string Folder, bool Microphone = false, string? MicrophoneDevice = null, bool SystemAudio = true, string? SpeakerDevice = null, bool HighlightCursor = false)
		{
			this.m_A = Area;
			this.m_A = FramesPerSecond;
			this.m_A = IncludeCursor;
			this.m_A = Folder;
			this.a = Microphone;
			a = MicrophoneDevice;
			this.B = SystemAudio;
			B = SpeakerDevice;
			b = HighlightCursor;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aad());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaE());
			P_0.Append(Area.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aae());
			P_0.Append(FramesPerSecond.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaF());
			P_0.Append(IncludeCursor.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaf());
			P_0.Append((object?)Folder);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaG());
			P_0.Append(Microphone.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aag());
			P_0.Append((object?)MicrophoneDevice);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaH());
			P_0.Append(SystemAudio.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aah());
			P_0.Append((object?)SpeakerDevice);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaI());
			P_0.Append(HighlightCursor.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(h? P_0, h? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(h? P_0, h? P_1)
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
			return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<RecordingArea>.Default.GetHashCode(this.Area)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as h);
		}

		[CompilerGenerated]
		public bool Equals(h? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<RecordingArea>.Default.Equals(this.Area, other.Area) && EqualityComparer<int>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.B, other.B) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<bool>.Default.Equals(b, other.b);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public h A()
		{
			return new h(this);
		}

		[CompilerGenerated]
		private h(h original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			a = original.a;
			this.B = original.B;
			B = original.B;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out RecordingArea P_0, out int P_1, out bool P_2, out string Folder, out bool P_4, out string? P_5, out bool P_6, out string? P_7, out bool P_8)
		{
			P_0 = Area;
			P_1 = FramesPerSecond;
			P_2 = IncludeCursor;
			Folder = this.Folder;
			P_4 = Microphone;
			P_5 = MicrophoneDevice;
			P_6 = SystemAudio;
			P_7 = SpeakerDevice;
			P_8 = HighlightCursor;
		}
	}
}

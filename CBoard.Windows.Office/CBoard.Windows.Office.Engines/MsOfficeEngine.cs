using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;
using A;
using CBoard.Windows.Office.Jobs;
using CBoard.Windows.Office.Word;
using Microsoft.CSharp.RuntimeBinder;

namespace CBoard.Windows.Office.Engines;

public sealed class MsOfficeEngine : IConversionEngine, IDisposable
{
	private sealed class A
	{
		[CompilerGenerated]
		private static class A
		{
			public static CallSite<Action<CallSite, object, int>> A;

			public static CallSite<Action<CallSite, object>> A;
		}

		[CompilerGenerated]
		private Process? m_A;

		private bool m_A;

		[CompilerGenerated]
		private readonly OfficeFamily m_A;

		[CompilerGenerated]
		private readonly object m_A;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private bool m_a;

		internal OfficeFamily Family
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal object Instance
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal bool Owned => this.m_A != null;

		internal int ProcessId
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal bool Abandoned
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			set
			{
				this.m_a = flag;
			}
		}

		public A(OfficeFamily family, object instance, Process? process, int pid)
		{
			this.m_A = process;
			this.m_A = family;
			this.m_A = instance;
			this.m_A = pid;
			base._002Ector();
		}

		internal void A()
		{
			MsOfficeEngine.A(this.m_A);
		}

		internal void a()
		{
			if (this.m_A)
			{
				return;
			}
			this.m_A = true;
			using (new Timer(delegate
			{
				A();
			}, null, TimeSpan.FromSeconds(3L), Timeout.InfiniteTimeSpan))
			{
				try
				{
					if (!Owned || Abandoned)
					{
						return;
					}
					try
					{
						if (Family == OfficeFamily.Word)
						{
							if (MsOfficeEngine.A.A.A == null)
							{
								MsOfficeEngine.A.A.A = CallSite<Action<CallSite, object, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JK(), null, typeof(MsOfficeEngine.A), new CSharpArgumentInfo[2]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IK())
								}));
							}
							MsOfficeEngine.A.A.A.Target(MsOfficeEngine.A.A.A, Instance, 0);
						}
						else
						{
							if (MsOfficeEngine.A.A.A == null)
							{
								MsOfficeEngine.A.A.A = CallSite<Action<CallSite, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JK(), null, typeof(MsOfficeEngine.A), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
							}
							MsOfficeEngine.A.A.A.Target(MsOfficeEngine.A.A.A, Instance);
						}
					}
					catch (COMException)
					{
						A();
					}
				}
				finally
				{
					try
					{
						MsOfficeEngine.A(Instance);
					}
					catch (COMException)
					{
					}
					if (this.m_A != null)
					{
						try
						{
							if (!this.m_A.WaitForExit(3000))
							{
								A();
							}
						}
						catch (InvalidOperationException)
						{
						}
						if (this.m_A.HasExited)
						{
							OfficeRecovery.Processes?.A(this.m_A);
						}
						this.m_A.Dispose();
					}
				}
			}
		}

		[CompilerGenerated]
		private void A(object? P_0)
		{
			A();
		}
	}

	private sealed class a
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<int, IReadOnlySet<nint>> A;

			public static Func<OfficeFamily, HashSet<int>> A;
		}

		private readonly object m_A = new object();

		private Exception? m_A;

		private readonly k m_A = new k(k.A)
		{
			FileName = Path.GetFileName(input)
		};

		private OfficeDialogAction m_A;

		private OfficeFamily? m_A;

		private HashSet<int>? m_A;

		private Process? m_A;

		[CompilerGenerated]
		private string m_A;

		[CompilerGenerated]
		private readonly string m_a;

		[CompilerGenerated]
		private readonly PdfConvertOptions m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly B? m_A;

		[CompilerGenerated]
		private Timer? m_A;

		[CompilerGenerated]
		private readonly CancellationToken m_A;

		[CompilerGenerated]
		private CancellationTokenRegistration m_A;

		[CompilerGenerated]
		private MsOfficeEngine.A? m_A;

		[CompilerGenerated]
		private bool m_a;

		[CompilerGenerated]
		private readonly TaskCompletionSource m_A;

		[CompilerGenerated]
		private readonly TaskCompletionSource m_a;

		[CompilerGenerated]
		private Func<OfficeFamily, HashSet<int>> m_A;

		internal string Input
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = text;
			}
		}

		internal string Output
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
		}

		internal PdfConvertOptions Options
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal bool Ooxml
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal B? Merge
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = b;
			}
		}

		internal Timer? Timeout
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = timer;
			}
		}

		internal CancellationToken Token
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal CancellationTokenRegistration Cancellation
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = cancellationTokenRegistration;
			}
		}

		internal MsOfficeEngine.A? App
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = a;
			}
		}

		internal bool OutputReserved
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
			[CompilerGenerated]
			set
			{
				this.m_a = flag;
			}
		}

		internal bool Stopped
		{
			get
			{
				lock (this.m_A)
				{
					return this.m_A != null;
				}
			}
		}

		internal bool RetryRequested
		{
			get
			{
				lock (this.m_A)
				{
					return this.m_A == OfficeDialogAction.Retry;
				}
			}
		}

		internal TaskCompletionSource Completion
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal TaskCompletionSource Released
		{
			[CompilerGenerated]
			get
			{
				return this.m_a;
			}
		}

		internal Func<OfficeFamily, HashSet<int>> FindProcesses
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = func;
			}
		}

		public a(string input, string output, PdfConvertOptions options, bool ooxml, CancellationToken token)
		{
			this.m_A = input;
			this.m_a = output;
			this.m_A = options;
			this.m_A = ooxml;
			this.m_A = token;
			this.m_A = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			this.m_a = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			this.m_A = MsOfficeEngine.B;
			base._002Ector();
		}

		internal void A(string P_0, string P_1)
		{
			lock (this.m_A)
			{
				a();
				Input = P_0;
				this.m_A.FileName = Path.GetFileName(P_1);
				Timeout.Change(Options.Timeout, System.Threading.Timeout.InfiniteTimeSpan);
			}
		}

		internal void A()
		{
			lock (this.m_A)
			{
				a();
				using (new FileStream(Output, FileMode.CreateNew, FileAccess.Write, FileShare.None))
				{
				}
				OutputReserved = true;
			}
		}

		internal void A(MsOfficeEngine.A P_0)
		{
			lock (this.m_A)
			{
				App = P_0;
				this.m_A.A(P_0.ProcessId, P_0.Owned);
				C();
				if (this.m_A != null || this.m_A != OfficeDialogAction.None)
				{
					P_0.Abandoned = true;
					P_0.A();
				}
			}
		}

		internal void a()
		{
			lock (this.m_A)
			{
				if (this.m_A != null)
				{
					throw this.m_A;
				}
				if (this.m_A != OfficeDialogAction.None)
				{
					throw new OfficeException(OfficeErrorKind.Damaged, Input);
				}
			}
			Token.ThrowIfCancellationRequested();
		}

		internal void A(OfficeFamily P_0, HashSet<int> P_1)
		{
			lock (this.m_A)
			{
				this.m_A = P_0;
				this.m_A = P_1;
				if (P_0 == OfficeFamily.PowerPoint && P_1.Count == 1)
				{
					this.m_A.A(P_1.Single(), false);
				}
			}
		}

		internal void B()
		{
			lock (this.m_A)
			{
				if (this.m_A == null && Path.GetExtension(Input).Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), StringComparison.OrdinalIgnoreCase))
				{
					l.a();
				}
				if (App == null && this.m_A == null)
				{
					OfficeFamily? officeFamily = this.m_A;
					if (officeFamily.HasValue)
					{
						OfficeFamily valueOrDefault = officeFamily.GetValueOrDefault();
						HashSet<int> hashSet = this.m_A;
						if (hashSet != null && (valueOrDefault != OfficeFamily.PowerPoint || hashSet.Count == 0))
						{
							int[] array = FindProcesses(valueOrDefault).Except(hashSet).ToArray();
							if (array.Length == 1)
							{
								try
								{
									this.m_A = Process.GetProcessById(array[0]);
									_ = this.m_A.Handle;
									OfficeRecovery.A(this.m_A);
									this.m_A.A(array[0], true);
								}
								catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception) ? 1 : 0) != 0)
								{
									C();
								}
								catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
								{
									MsOfficeEngine.A(this.m_A);
									C();
									this.m_A = new OfficeException(OfficeErrors.Classify(ex2));
									Completion.TrySetException(this.m_A);
								}
							}
						}
					}
				}
				if (this.m_A != null)
				{
					MsOfficeEngine.A(this.m_A);
				}
				else
				{
					if (Completion.Task.IsCompleted || this.m_A != OfficeDialogAction.None)
					{
						return;
					}
					this.m_A = this.m_A.a();
					if (this.m_A == OfficeDialogAction.None)
					{
						return;
					}
					if (App != null)
					{
						App.Abandoned = true;
						App.A();
					}
					MsOfficeEngine.A(this.m_A);
					if (this.m_A == OfficeDialogAction.Fail)
					{
						this.m_A = new OfficeException(OfficeErrorKind.Damaged, Input);
						if (OutputReserved)
						{
							MsOfficeEngine.a(Output);
						}
						Completion.TrySetException(this.m_A);
					}
				}
			}
		}

		internal void b()
		{
			lock (this.m_A)
			{
				if (this.m_A != null)
				{
					throw this.m_A;
				}
				Token.ThrowIfCancellationRequested();
				if (OutputReserved)
				{
					MsOfficeEngine.a(Output);
				}
				OutputReserved = false;
				App = null;
				C();
				this.m_A.A();
				this.m_A = OfficeDialogAction.None;
			}
		}

		internal void C()
		{
			lock (this.m_A)
			{
				this.m_A?.Dispose();
				this.m_A = null;
				this.m_A = null;
				this.m_A = null;
			}
		}

		internal void A(bool P_0)
		{
			lock (this.m_A)
			{
				if (!Completion.Task.IsCompleted && this.m_A == null)
				{
					this.m_A = (P_0 ? ((Exception)new OfficeException(OfficeErrorKind.Timeout, Input)) : ((Exception)new OperationCanceledException(Token)));
					if (P_0)
					{
						OfficeTelemetry.Failure(((object)Merge != null) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eh() : (Path.GetExtension(Input).Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), StringComparison.OrdinalIgnoreCase) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eI() : _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ec()), OfficeErrorKind.Timeout);
					}
					if (App != null)
					{
						App.Abandoned = true;
						App.A();
					}
					MsOfficeEngine.A(this.m_A);
					if (OutputReserved)
					{
						MsOfficeEngine.a(Output);
					}
					Completion.TrySetException(this.m_A);
				}
			}
		}

		internal void c()
		{
			lock (this.m_A)
			{
				a();
				Completion.TrySetResult();
			}
		}

		internal void A(Exception P_0)
		{
			lock (this.m_A)
			{
				if (OutputReserved)
				{
					MsOfficeEngine.a(Output);
				}
				Completion.TrySetException(this.m_A ?? P_0);
			}
		}
	}

	private sealed class B(string[] Sources, string[] Copies, WordMergeMode Mode, Action<double> Progress) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly string[] m_A;

		[CompilerGenerated]
		private readonly string[] a;

		[CompilerGenerated]
		private readonly WordMergeMode m_A;

		[CompilerGenerated]
		private readonly Action<double> m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		public string[] Sources
		{
			[CompilerGenerated]
			get
			{
				return this.Sources;
			}
			[CompilerGenerated]
			init
			{
				this.Sources = array;
			}
		}

		public string[] Copies
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = array;
			}
		}

		public WordMergeMode Mode
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = wordMergeMode;
			}
		}

		public Action<double> Progress
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = action;
			}
		}

		public B(string[] Sources, string[] Copies, WordMergeMode Mode, Action<double> Progress)
		{
			this.m_A = Sources;
			a = Copies;
			this.m_A = Mode;
			this.m_A = Progress;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jk());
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
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JL());
			P_0.Append(Sources);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jl());
			P_0.Append(Copies);
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.JM());
			P_0.Append(Mode.ToString());
			P_0.Append(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Jm());
			P_0.Append(Progress);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(B? P_0, B? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(B? P_0, B? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.Sources)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<WordMergeMode>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<Action<double>>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as B);
		}

		[CompilerGenerated]
		public bool Equals(B? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string[]>.Default.Equals(this.Sources, other.Sources) && EqualityComparer<string[]>.Default.Equals(a, other.a) && EqualityComparer<WordMergeMode>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<Action<double>>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public B A()
		{
			return new B(this);
		}

		[CompilerGenerated]
		private B(B original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string[] P_0, out string[] P_1, out WordMergeMode P_2, out Action<double> P_3)
		{
			P_0 = Sources;
			P_1 = Copies;
			P_2 = Mode;
			P_3 = Progress;
		}
	}

	[CompilerGenerated]
	private static class b
	{
		public static Func<OfficeFamily, HashSet<int>> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class C
	{
		public static readonly C A = new C();

		public static Func<OfficeFamily, string, object> A;

		internal object A(OfficeFamily P_0, string P_1)
		{
			return Activator.CreateInstance(Type.GetTypeFromProgID(MsOfficeEngine.A(P_0)) ?? throw new OfficeException(OfficeErrorKind.EngineMissing, P_1)) ?? throw new OfficeException(OfficeErrorKind.EngineMissing, P_1);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public a A;

		internal void A()
		{
			this.A.A(false);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public a A;

		internal void A(object? P_0)
		{
			this.A.A(true);
		}

		internal void a(object? P_0)
		{
			this.A.B();
		}
	}

	[CompilerGenerated]
	private static class d
	{
		public static CallSite<Func<CallSite, object, object>> A;

		public static CallSite<Func<CallSite, object, int>> A;

		public static CallSite<Func<CallSite, object, object>> a;

		public static CallSite<Func<CallSite, object, bool>> A;

		public static CallSite<Func<CallSite, object, object>> B;

		public static CallSite<Func<CallSite, object, int>> a;

		public static CallSite<Func<CallSite, object, int, object>> A;

		public static CallSite<Func<CallSite, object, bool, object>> A;

		public static CallSite<Func<CallSite, object, int, object>> a;

		public static CallSite<Action<CallSite, object, int, string, bool>> A;

		public static CallSite<Action<CallSite, object>> A;

		public static CallSite<Action<CallSite, object, bool>> A;

		public static CallSite<Func<CallSite, object, int, object>> B;

		public static CallSite<Func<CallSite, object, int, object>> b;
	}

	[CompilerGenerated]
	private static class E
	{
		public static CallSite<Func<CallSite, object, object>> A;

		public static CallSite<Func<CallSite, object, object>> a;

		public static CallSite<Func<CallSite, object, object>> B;

		public static CallSite<Func<CallSite, object, string, bool, bool, bool, string, string, bool, string, string, bool, bool, bool, object>> A;

		public static CallSite<Func<CallSite, object, string, int, int, int, object>> A;

		public static CallSite<Func<CallSite, object, string, int, bool, string, string, bool, bool, bool, object>> A;

		public static CallSite<Action<CallSite, object, string, int, int, int, bool, bool, bool, bool, bool, bool, string, object[]>> A;

		public static CallSite<Func<CallSite, object, object>> b;
	}

	[CompilerGenerated]
	private static class e
	{
		public static CallSite<Func<CallSite, object, object>> A;

		public static CallSite<Func<CallSite, object, long>> A;

		public static CallSite<Func<CallSite, object, bool, object>> A;

		public static CallSite<Func<CallSite, object, bool, object>> a;
	}

	[CompilerGenerated]
	private static class F
	{
		public static CallSite<Action<CallSite, object, string, int, bool>> A;

		public static CallSite<Action<CallSite, object, string, int, bool, int, int, bool, bool>> A;

		public static CallSite<Action<CallSite, object, string, int, bool>> a;

		public static CallSite<Action<CallSite, Type, object, a>> A;

		public static CallSite<Action<CallSite, object, string, int>> A;

		public static CallSite<Action<CallSite, Type, object, a>> a;
	}

	[CompilerGenerated]
	private static class f
	{
		public static CallSite<Func<CallSite, object, int, object>> A;

		public static CallSite<Func<CallSite, object, int, object>> a;

		public static CallSite<Action<CallSite, object, string, int, bool>> A;

		public static CallSite<Func<CallSite, object, object>> A;

		public static CallSite<Func<CallSite, object, object>> a;

		public static CallSite<Func<CallSite, object, int>> A;

		public static CallSite<Func<CallSite, object, int, int, object>> A;

		public static CallSite<Action<CallSite, object, int>> A;

		public static CallSite<Func<CallSite, object, object>> B;

		public static CallSite<Func<CallSite, object, int>> a;

		public static CallSite<Func<CallSite, object, int, int, object>> a;

		public static CallSite<Action<CallSite, object, string, bool, bool, bool>> A;

		public static CallSite<Action<CallSite, object>> A;

		public static CallSite<Action<CallSite, object, bool>> A;
	}

	[CompilerGenerated]
	private static class G
	{
		public static CallSite<Func<CallSite, object, object>> A;

		public static CallSite<Func<CallSite, object, object>> a;

		public static CallSite<Func<CallSite, object, object>> B;

		public static CallSite<Func<CallSite, object, object>> b;

		public static CallSite<Func<CallSite, object, int>> A;

		public static CallSite<Func<CallSite, object, int, int, object>> A;

		public static CallSite<a<CallSite, object, string, int, int, int, int, int, int, object, int, string, bool, bool, bool, bool, bool>> A;
	}

	[CompilerGenerated]
	private static class g
	{
		public static CallSite<Func<CallSite, object, object>> A;

		public static CallSite<Func<CallSite, object, object>> a;

		public static CallSite<Func<CallSite, object, int>> A;

		public static CallSite<Func<CallSite, object, int, object>> A;

		public static CallSite<Func<CallSite, object, object>> B;

		public static CallSite<Func<CallSite, object, bool, object>> A;

		public static CallSite<Func<CallSite, object, int, object>> a;

		public static CallSite<Func<CallSite, object, bool, object>> a;

		public static CallSite<Func<CallSite, object, object>> b;

		public static CallSite<Action<CallSite, object, int, string, int, bool>> A;

		public static CallSite<Action<CallSite, object, int, string, int, bool>> a;
	}

	private const string m_A = "Ciiboard-9D28";

	private readonly object m_A = new object();

	private readonly BlockingCollection<a> m_A = new BlockingCollection<a>();

	private readonly Dictionary<OfficeFamily, A> m_A = new Dictionary<OfficeFamily, A>();

	private readonly Thread m_A;

	private a? m_A;

	private bool m_A;

	private readonly Func<OfficeFamily, string, object> m_A;

	private readonly Func<OfficeFamily, HashSet<int>> m_A;

	public string Name => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iS();

	private void A(a P_0)
	{
		string text = Path.GetExtension(P_0.Input).ToLowerInvariant();
		OfficeFamily officeFamily = A(P_0.Input) ?? throw new OfficeException(OfficeErrorKind.Unsupported, P_0.Input);
		if (text != null)
		{
			int length = text.Length;
			if (length != 4)
			{
				if (length == 5 && text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fn())
				{
					goto IL_012e;
				}
			}
			else
			{
				switch (text[3])
				{
				case 'c':
					break;
				case 't':
					goto IL_00ab;
				case 'f':
					goto IL_00da;
				case 's':
					goto IL_00e9;
				case 'p':
					goto IL_0112;
				default:
					goto IL_0133;
				}
				if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fO())
				{
					goto IL_012e;
				}
			}
		}
		goto IL_0133;
		IL_0133:
		bool flag = false;
		goto IL_0136;
		IL_00ab:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fo() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fp() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fs())
		{
			goto IL_012e;
		}
		goto IL_0133;
		IL_012e:
		flag = true;
		goto IL_0136;
		IL_0136:
		bool flag2 = flag;
		bool flag3 = text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB();
		if ((P_0.Ooxml && !flag2 && !flag3) || (!P_0.Ooxml && flag3))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_0.Input);
		}
		string text2 = ((!P_0.Ooxml) ? _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB() : (officeFamily switch
		{
			OfficeFamily.Word => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.I(), 
			OfficeFamily.Excel => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.FE(), 
			_ => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fl(), 
		}));
		string value = text2;
		if (!Path.GetExtension(P_0.Output).Equals(value, StringComparison.OrdinalIgnoreCase))
		{
			throw new OfficeException(OfficeErrorKind.Unsupported, P_0.Output);
		}
		P_0.A();
		using (new FileStream(P_0.Input, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			L.A(P_0.Input, officeFamily);
			P_0.a();
			A a = A(officeFamily, P_0);
			flag = officeFamily == OfficeFamily.Excel;
			if (flag)
			{
				bool flag4 = ((text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fr() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fS()) ? true : false);
				flag = flag4;
			}
			bool flag5 = flag;
			string text3 = null;
			try
			{
				string text4 = P_0.Input;
				char? c = null;
				if (flag5 || officeFamily == OfficeFamily.PowerPoint)
				{
					text3 = Directory.CreateTempSubdirectory(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IF()).FullName;
					text4 = Path.Combine(text3, flag5 ? (Path.GetFileNameWithoutExtension(text4) + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.If()) : Path.GetFileName(text4));
					if (flag5)
					{
						c = L.A(P_0.Input, text4);
					}
					else
					{
						File.Copy(P_0.Input, text4);
					}
				}
				HashSet<int> hashSet = (flag3 ? l.A() : null);
				try
				{
					A(a, P_0, text4, c);
					return;
				}
				finally
				{
					if (hashSet != null && (P_0.Stopped || a.Abandoned))
					{
						l.A(hashSet);
					}
				}
			}
			finally
			{
				if (text3 != null)
				{
					Directory.Delete(text3, recursive: true);
				}
			}
		}
		IL_00da:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fP())
		{
			goto IL_012e;
		}
		goto IL_0133;
		IL_0112:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fq())
		{
			goto IL_012e;
		}
		goto IL_0133;
		IL_00e9:
		if (text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fR() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fQ() || text == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.fT())
		{
			goto IL_012e;
		}
		goto IL_0133;
	}

	private static OfficeFamily? A(string P_0)
	{
		if (!Path.GetExtension(P_0).Equals(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.eB(), StringComparison.OrdinalIgnoreCase))
		{
			return OfficeFormats.FamilyOf(Path.GetExtension(P_0));
		}
		return OfficeFamily.Word;
	}

	private static void A(A P_0, a P_1, string P_2, char? P_3)
	{
		object instance = P_0.Instance;
		if (d.A == null)
		{
			d.A = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IG(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
		}
		int arg = (int)(dynamic)d.A.Target(d.A, instance);
		int num;
		if (P_0.Family != OfficeFamily.Excel)
		{
			if (d.B == null)
			{
				d.B = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ig(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			num = (int)(dynamic)d.B.Target(d.B, instance);
		}
		else
		{
			if (d.a == null)
			{
				d.a = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ig(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			num = (((bool)(dynamic)d.a.Target(d.a, instance)) ? 1 : 0);
		}
		int arg2 = num;
		try
		{
			if (d.A == null)
			{
				d.A = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IG(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			d.A.Target(d.A, instance, 3);
			if (P_0.Family == OfficeFamily.Excel)
			{
				if (d.A == null)
				{
					d.A = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ig(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				d.A.Target(d.A, instance, arg3: false);
			}
			else
			{
				if (d.a == null)
				{
					d.a = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ig(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				d.a.Target(d.a, instance, (P_0.Family == OfficeFamily.PowerPoint) ? 1 : 0);
			}
			P_1.a();
			object obj = null;
			try
			{
				obj = A(P_0, P_2, P_3);
				P_1.a();
				if (P_3.HasValue)
				{
					if (d.A == null)
					{
						d.A = CallSite<Action<CallSite, object, int, string, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IH(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[4]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ih()),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.II()),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ii())
						}));
					}
					d.A.Target(d.A, obj, 3, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), arg5: false);
				}
				A(P_0.Family, obj, P_1);
			}
			finally
			{
				if (obj != null)
				{
					try
					{
						if (P_0.Family == OfficeFamily.PowerPoint)
						{
							if (d.A == null)
							{
								d.A = CallSite<Action<CallSite, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ij(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
							}
							d.A.Target(d.A, obj);
						}
						else
						{
							if (d.A == null)
							{
								d.A = CallSite<Action<CallSite, object, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ij(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IK())
								}));
							}
							d.A.Target(d.A, obj, arg3: false);
						}
					}
					finally
					{
						A(obj);
					}
				}
			}
		}
		finally
		{
			if (!P_0.Owned)
			{
				try
				{
					if (d.B == null)
					{
						d.B = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IG(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
						}));
					}
					d.B.Target(d.B, instance, arg);
				}
				finally
				{
					if (d.b == null)
					{
						d.b = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ig(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
						}));
					}
					d.b.Target(d.b, instance, arg2);
				}
			}
		}
	}

	private static object A(A P_0, string P_1, char? P_2 = null)
	{
		object instance = P_0.Instance;
		object obj;
		switch (P_0.Family)
		{
		case OfficeFamily.Word:
			if (E.A == null)
			{
				E.A = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ik(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			obj = E.A.Target(E.A, instance);
			break;
		case OfficeFamily.Excel:
			if (E.a == null)
			{
				E.a = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IL(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			obj = E.a.Target(E.a, instance);
			break;
		default:
			if (E.B == null)
			{
				E.B = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Il(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			obj = E.B.Target(E.B, instance);
			break;
		}
		object obj2 = obj;
		try
		{
			if (P_0.Family == OfficeFamily.Word)
			{
				if (E.A == null)
				{
					E.A = CallSite<Func<CallSite, object, string, bool, bool, bool, string, string, bool, string, string, bool, bool, bool, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IM(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[13]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Im()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IN()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.In()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IO()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Io()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IP()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ip()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IQ()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iq()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IR()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ir()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IS())
					}));
				}
				obj = E.A.Target(E.A, obj2, P_1, arg4: false, arg5: true, arg6: false, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), arg9: false, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), arg12: false, arg13: false, arg14: true);
			}
			else if (P_0.Family == OfficeFamily.PowerPoint)
			{
				if (E.A == null)
				{
					E.A = CallSite<Func<CallSite, object, string, int, int, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Is(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[5]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Im()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.In()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IT()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.It())
					}));
				}
				obj = E.A.Target(E.A, obj2, P_1, -1, 0, 0);
			}
			else if (P_2.HasValue)
			{
				char valueOrDefault = P_2.GetValueOrDefault();
				if (E.A == null)
				{
					E.A = CallSite<Action<CallSite, object, string, int, int, int, bool, bool, bool, bool, bool, bool, string, object[]>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IX(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[13]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IU()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ix()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IY()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iy()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IZ()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iz()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iA()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ia()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iB()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ib()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iC()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ic())
					}));
				}
				E.A.Target(E.A, obj2, P_1, 65001, 1, 1, arg7: false, valueOrDefault == '\t', valueOrDefault == ';', valueOrDefault == ',', arg11: false, valueOrDefault == '|', _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iD(), L.A(P_1, valueOrDefault));
				if (E.b == null)
				{
					E.b = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.id(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				obj = E.b.Target(E.b, instance);
			}
			else
			{
				if (E.A == null)
				{
					E.A = CallSite<Func<CallSite, object, string, int, bool, string, string, bool, bool, bool, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Is(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[9]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IU()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iu()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.In()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IV()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iv()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IW()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ii()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iw())
					}));
				}
				obj = E.A.Target(E.A, obj2, P_1, 0, arg5: true, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IJ(), arg8: true, arg9: false, arg10: false);
			}
		}
		finally
		{
			A(obj2);
		}
		return obj;
	}

	private static void A(OfficeFamily P_0, dynamic document, a P_2)
	{
		switch (P_0)
		{
		case OfficeFamily.Word:
			if (P_2.Ooxml)
			{
				if (F.A == null)
				{
					F.A = CallSite<Action<CallSite, object, string, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iE(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[4]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Im()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ie()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IO())
					}));
				}
				F.A.Target(F.A, (object)document, P_2.Output, 16, arg5: false);
				break;
			}
			if (F.A == null)
			{
				F.A = CallSite<Action<CallSite, object, string, int, bool, int, int, bool, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iF(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[8]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@if()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iG()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ig()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iH()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ih()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iI()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ii())
				}));
			}
			F.A.Target(F.A, (object)document, P_2.Output, 17, arg5: false, 0, 1, arg8: true, arg9: true);
			break;
		case OfficeFamily.Excel:
			if (P_2.Ooxml)
			{
				if (F.a == null)
				{
					F.a = CallSite<Action<CallSite, object, string, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iJ(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[4]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IU()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ie()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Iw())
					}));
				}
				F.a.Target(F.a, (object)document, P_2.Output, 51, arg5: false);
			}
			else
			{
				if (F.A == null)
				{
					F.A = CallSite<Action<CallSite, Type, object, MsOfficeEngine.a>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ij(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[3]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				F.A.Target(F.A, typeof(MsOfficeEngine), (object)document, P_2);
			}
			break;
		case OfficeFamily.PowerPoint:
			if (P_2.Ooxml)
			{
				if (F.A == null)
				{
					F.A = CallSite<Action<CallSite, object, string, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iJ(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[3]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				F.A.Target(F.A, (object)document, P_2.Output, 24);
			}
			else
			{
				if (F.a == null)
				{
					F.a = CallSite<Action<CallSite, Type, object, MsOfficeEngine.a>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iK(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[3]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				F.a.Target(F.a, typeof(MsOfficeEngine), (object)document, P_2);
			}
			break;
		}
	}

	private static void A(dynamic presentation, a P_1)
	{
		object obj = null;
		object obj2 = null;
		object obj3 = null;
		try
		{
			if (G.A == null)
			{
				G.A = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ik(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			obj = G.A.Target(G.A, (object)presentation);
			if (G.a == null)
			{
				G.a = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iL(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			obj2 = G.a.Target(G.a, obj);
			if (G.A == null)
			{
				G.A = CallSite<Func<CallSite, object, int, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.il(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[3]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Func<CallSite, object, int, int, object> target = G.A.Target;
			CallSite<Func<CallSite, object, int, int, object>> arg = G.A;
			object arg2 = obj2;
			if (G.b == null)
			{
				G.b = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iM(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			Func<CallSite, object, object> target2 = G.b.Target;
			CallSite<Func<CallSite, object, object>> arg3 = G.b;
			if (G.B == null)
			{
				G.B = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.im(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			obj3 = target(arg, arg2, 1, (int)(dynamic)target2(arg3, G.B.Target(G.B, (object)presentation)));
			int num = P_1.Options.PowerPointLayout switch
			{
				PowerPointLayout.NotesPages => 5, 
				PowerPointLayout.Handouts => 4, 
				_ => 1, 
			};
			if (G.A == null)
			{
				G.A = CallSite<a<CallSite, object, string, int, int, int, int, int, int, object, int, string, bool, bool, bool, bool, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iF(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[16]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			G.A.Target(G.A, (object)presentation, P_1.Output, 2, 2, 0, 1, num, 0, obj3, 1, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.d(), false, true, true, true, false);
		}
		finally
		{
			A(obj3);
			A(obj2);
			A(obj);
		}
	}

	private static void a(dynamic workbook, a P_1)
	{
		dynamic val = null;
		object obj = null;
		try
		{
			if (P_1.Options.FitAllColumnsOnOnePage)
			{
				if (g.A == null)
				{
					g.A = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iN(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				val = g.A.Target(g.A, (object)workbook);
				if (g.a == null)
				{
					g.a = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iM(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				int num = (int)(dynamic)g.a.Target(g.a, (object)val);
				for (int i = 1; i <= num; i++)
				{
					object obj2 = null;
					object obj3 = null;
					try
					{
						obj2 = val[i];
						if (g.B == null)
						{
							g.B = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@in(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
						}
						obj3 = g.B.Target(g.B, obj2);
						if (g.A == null)
						{
							g.A = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iO(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
							}));
						}
						g.A.Target(g.A, obj3, arg3: false);
						if (g.a == null)
						{
							g.a = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.io(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
							}));
						}
						g.a.Target(g.a, obj3, 1);
						if (g.a == null)
						{
							g.a = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iP(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
							}));
						}
						g.a.Target(g.a, obj3, arg3: false);
					}
					catch (COMException)
					{
					}
					finally
					{
						A(obj3);
						A(obj2);
					}
					P_1.a();
				}
			}
			if (P_1.Options.ExcelScope == ExcelScope.ActiveSheet)
			{
				if (g.b == null)
				{
					g.b = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ip(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				obj = g.b.Target(g.b, (object)workbook);
				if (g.A == null)
				{
					g.A = CallSite<Action<CallSite, object, int, string, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iF(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[5]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iQ()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IU()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iq()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iR())
					}));
				}
				g.A.Target(g.A, obj, 0, P_1.Output, 0, arg6: false);
			}
			else
			{
				if (g.a == null)
				{
					g.a = CallSite<Action<CallSite, object, int, string, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iF(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[5]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iQ()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IU()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iq()),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iR())
					}));
				}
				g.a.Target(g.a, (object)workbook, 0, P_1.Output, 0, arg6: false);
			}
		}
		finally
		{
			A(obj);
			A((object?)val);
		}
	}

	public MsOfficeEngine()
		: this((OfficeFamily P_0, string P_1) => Activator.CreateInstance(Type.GetTypeFromProgID(A(P_0)) ?? throw new OfficeException(OfficeErrorKind.EngineMissing, P_1)) ?? throw new OfficeException(OfficeErrorKind.EngineMissing, P_1), B)
	{
	}

	internal MsOfficeEngine(Func<OfficeFamily, string, object> activate, Func<OfficeFamily, HashSet<int>> processIds)
	{
		this.m_A = activate;
		this.m_A = processIds;
		this.m_A = new Thread((ThreadStart)A)
		{
			IsBackground = true,
			Name = _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ir()
		};
		this.m_A.SetApartmentState(ApartmentState.STA);
		this.m_A.Start();
	}

	public bool CanConvert(string extension)
	{
		OfficeFamily? officeFamily = OfficeFormats.FamilyOf(extension);
		if (officeFamily.HasValue)
		{
			OfficeFamily valueOrDefault = officeFamily.GetValueOrDefault();
			return IsInstalled(valueOrDefault);
		}
		return false;
	}

	public static bool IsInstalled(OfficeFamily family)
	{
		return (object)Type.GetTypeFromProgID(A(family)) != null;
	}

	private static string A(OfficeFamily P_0)
	{
		return P_0.ToString() + _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.@is();
	}

	private static string a(OfficeFamily P_0)
	{
		return P_0 switch
		{
			OfficeFamily.Word => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iT(), 
			OfficeFamily.Excel => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.it(), 
			_ => _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iU(), 
		};
	}

	public Task ToPdfAsync(string input, string output, PdfConvertOptions options, CancellationToken token)
	{
		ArgumentNullException.ThrowIfNull(options, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		if (options.Timeout <= TimeSpan.Zero || options.Timeout.TotalMilliseconds > 4294967294.0)
		{
			throw new ArgumentOutOfRangeException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.dC());
		}
		return A(input, output, options, false, token);
	}

	public Task ToOoxmlAsync(string input, string output, CancellationToken token)
	{
		return A(input, output, new PdfConvertOptions(), true, token);
	}

	private Task A(string P_0, string P_1, PdfConvertOptions P_2, bool P_3, CancellationToken P_4)
	{
		P_0 = Path.GetFullPath(P_0);
		P_1 = Path.GetFullPath(P_1);
		a a = new a(P_0, P_1, P_2, P_3, P_4);
		return this.a(a);
	}

	private async Task a(a P_0)
	{
		Task task = B(P_0);
		try
		{
			await task.ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			await P_0.Released.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private Task B(a P_0)
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			P_0.FindProcesses = this.m_A;
			P_0.Cancellation = P_0.Token.Register(delegate
			{
				P_0.A(false);
			});
			this.m_A.Add(P_0);
		}
		return P_0.Completion.Task;
	}

	private void A()
	{
		try
		{
			while (!this.m_A.IsCompleted)
			{
				if (!this.m_A.TryTake(out a A, TimeSpan.FromSeconds(60L)))
				{
					a();
					continue;
				}
				lock (this.m_A)
				{
					this.m_A = A;
				}
				if (!A.Stopped)
				{
					OfficeFamily? officeFamily = MsOfficeEngine.A(A.Input);
					if (officeFamily.HasValue)
					{
						OfficeFamily valueOrDefault = officeFamily.GetValueOrDefault();
						if (this.m_A.TryGetValue(valueOrDefault, out A value))
						{
							A.A(value);
						}
					}
				}
				using Timer timeout = new Timer(delegate
				{
					A.A(true);
				}, null, A.Options.Timeout, Timeout.InfiniteTimeSpan);
				A.Timeout = timeout;
				using (new Timer(delegate
				{
					A.B();
				}, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(250L)))
				{
					try
					{
						while (true)
						{
							try
							{
								A.a();
								if ((object)A.Merge != null)
								{
									C(A);
								}
								else
								{
									this.A(A);
								}
								A.c();
							}
							catch when (A.RetryRequested && !A.Stopped)
							{
								b(A);
								A.b();
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						A.A(MsOfficeEngine.A(ex, A.Input));
					}
					finally
					{
						A.Cancellation.Dispose();
						if (A.Stopped && A.OutputReserved)
						{
							a(A.Output);
						}
						b(A);
						A.C();
						lock (this.m_A)
						{
							this.m_A = null;
						}
						A.Released.TrySetResult();
					}
				}
			}
		}
		finally
		{
			a();
			lock (this.m_A)
			{
				this.m_A.Dispose();
			}
		}
	}

	private void b(a P_0)
	{
		A app = P_0.App;
		if (app != null && app.Abandoned)
		{
			this.m_A.Remove(app.Family);
			app.a();
		}
	}

	private A A(OfficeFamily P_0, a P_1)
	{
		if (this.m_A.TryGetValue(P_0, out A value))
		{
			P_1.A(value);
			return value;
		}
		HashSet<int> hashSet = this.m_A(P_0);
		P_1.A(P_0, hashSet);
		object obj = null;
		Process process = null;
		A a = null;
		try
		{
			obj = this.m_A(P_0, P_1.Input);
			HashSet<int> hashSet2 = this.m_A(P_0);
			int num = 0;
			if (P_0 == OfficeFamily.Excel)
			{
				try
				{
					if (e.A == null)
					{
						e.A = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iu(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					A(new IntPtr((long)(dynamic)e.A.Target(e.A, obj)), out var num2);
					num = (int)num2;
				}
				catch (Exception ex) when (((ex is COMException || ex is RuntimeBinderException) ? 1 : 0) != 0)
				{
				}
			}
			else if (hashSet2.Count == 1)
			{
				num = hashSet2.Single();
			}
			if (num == 0)
			{
				int[] array = hashSet2.Except(hashSet).ToArray();
				if (array != null && array.Length == 1)
				{
					num = array[0];
				}
			}
			int num3;
			object obj2;
			if (num != 0 && !hashSet.Contains(num))
			{
				if (P_0 == OfficeFamily.PowerPoint)
				{
					num3 = ((hashSet.Count == 0) ? 1 : 0);
					if (num3 == 0)
					{
						goto IL_018b;
					}
				}
				else
				{
					num3 = 1;
				}
				obj2 = Process.GetProcessById(num);
				goto IL_0195;
			}
			num3 = 0;
			goto IL_018b;
			IL_018b:
			obj2 = null;
			goto IL_0195;
			IL_0195:
			process = (Process)obj2;
			_ = process?.Handle;
			if (process != null)
			{
				OfficeRecovery.A(process);
			}
			a = new A(P_0, obj, process, num);
			this.m_A.Add(P_0, a);
			P_1.A(a);
			if (num3 == 0 && P_0 != OfficeFamily.PowerPoint)
			{
				throw new OfficeException(OfficeErrorKind.EngineMissing, P_1.Input);
			}
			P_1.a();
			if (num3 != 0 && P_0 != OfficeFamily.PowerPoint)
			{
				if (e.A == null)
				{
					e.A = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IR(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				e.A.Target(e.A, obj, arg3: false);
			}
			if (P_0 == OfficeFamily.Excel)
			{
				if (e.a == null)
				{
					e.a = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iV(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				e.a.Target(e.a, obj, arg3: false);
			}
			return a;
		}
		catch
		{
			if (a != null)
			{
				this.m_A.Remove(P_0);
				a.a();
			}
			else
			{
				A(process);
				process?.Dispose();
				A(obj);
			}
			throw;
		}
	}

	private static HashSet<int> B(OfficeFamily P_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		Process[] processesByName = Process.GetProcessesByName(a(P_0));
		foreach (Process process in processesByName)
		{
			using (process)
			{
				hashSet.Add(process.Id);
			}
		}
		return hashSet;
	}

	private void a()
	{
		foreach (A value in this.m_A.Values)
		{
			value.a();
		}
		this.m_A.Clear();
	}

	private static Exception A(Exception P_0, string P_1)
	{
		if ((P_0 is OfficeException || P_0 is OperationCanceledException) ? true : false)
		{
			return P_0;
		}
		OfficeErrorKind kind = OfficeErrors.Classify(P_0);
		if (P_0 is COMException { HResult: var hResult })
		{
			OfficeErrorKind officeErrorKind;
			switch (hResult)
			{
			case -2146823016:
			case -2146822880:
				officeErrorKind = OfficeErrorKind.PasswordRequired;
				break;
			case -2147287008:
			case -2147024864:
			case -2147024863:
				officeErrorKind = OfficeErrorKind.FileLocked;
				break;
			case -2147221164:
			case -2146959355:
				officeErrorKind = OfficeErrorKind.EngineMissing;
				break;
			default:
				officeErrorKind = OfficeErrorKind.Damaged;
				break;
			}
			kind = officeErrorKind;
		}
		if ((P_0 is EndOfStreamException || P_0 is XmlException) ? true : false)
		{
			kind = OfficeErrorKind.Damaged;
		}
		return new OfficeException(kind, P_1, P_0);
	}

	private static void A(object? P_0)
	{
		if (P_0 != null && Marshal.IsComObject(P_0))
		{
			Marshal.FinalReleaseComObject(P_0);
		}
	}

	private static void A(Process? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		try
		{
			if (!P_0.HasExited)
			{
				P_0.Kill();
				OfficeTelemetry.A(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EN());
				P_0.WaitForExit(3000);
			}
			if (P_0.HasExited)
			{
				OfficeRecovery.Processes?.A(P_0);
			}
		}
		catch (InvalidOperationException)
		{
		}
		catch (Win32Exception)
		{
		}
	}

	private static void a(string P_0)
	{
		try
		{
			File.Delete(P_0);
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	public void Dispose()
	{
		lock (this.m_A)
		{
			if (this.m_A)
			{
				return;
			}
			this.m_A = true;
			this.m_A.CompleteAdding();
			this.m_A?.A(false);
			foreach (a item in (IEnumerable<a>)this.m_A)
			{
				item.A(false);
			}
		}
		this.m_A.Join(TimeSpan.FromSeconds(30L));
	}

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint A(nint P_0, out uint P_1);

	internal Task A(string[] P_0, string[] P_1, string P_2, WordMergeMode P_3, Action<double> P_4, CancellationToken P_5)
	{
		return a(new a(P_0[0], P_2, new PdfConvertOptions(), ooxml: true, P_5)
		{
			Merge = new B(P_0, P_1, P_3, P_4)
		});
	}

	private void C(a P_0)
	{
		B merge = P_0.Merge;
		P_0.A(merge.Sources[0], merge.Copies[0]);
		P_0.A();
		A a = A(OfficeFamily.Word, P_0);
		object instance = a.Instance;
		if (f.A == null)
		{
			f.A = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IG(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		f.A.Target(f.A, instance, 3);
		if (f.a == null)
		{
			f.a = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ig(), typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		f.a.Target(f.a, instance, 0);
		object obj = null;
		try
		{
			obj = A(a, merge.Copies[0]);
			P_0.a();
			if (f.A == null)
			{
				f.A = CallSite<Action<CallSite, object, string, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iE(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[4]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Im()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ie()),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IO())
				}));
			}
			f.A.Target(f.A, obj, P_0.Output, 16, arg5: false);
			merge.Progress(1.0 / (double)merge.Copies.Length);
			for (int i = 1; i < merge.Copies.Length; i++)
			{
				P_0.A(merge.Sources[i], merge.Copies[i]);
				object obj2 = null;
				object obj3 = null;
				try
				{
					if (f.A == null)
					{
						f.A = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iv(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					obj2 = f.A.Target(f.A, obj);
					if (f.a == null)
					{
						f.a = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iW(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					int num = (int)(dynamic)f.a.Target(f.a, obj2) - 1;
					if (f.A == null)
					{
						f.A = CallSite<Func<CallSite, object, int, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iw(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[3]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
						}));
					}
					obj3 = f.A.Target(f.A, obj, num, num);
					if (f.A == null)
					{
						f.A = CallSite<Action<CallSite, object, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iX(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iQ())
						}));
					}
					f.A.Target(f.A, obj3, (merge.Mode == WordMergeMode.PageBreak) ? 7 : 2);
					A(obj3);
					obj3 = null;
					if (f.B == null)
					{
						f.B = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iW(), typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					num = (int)(dynamic)f.B.Target(f.B, obj2) - 1;
					if (f.a == null)
					{
						f.a = CallSite<Func<CallSite, object, int, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iw(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[3]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
						}));
					}
					obj3 = f.a.Target(f.a, obj, num, num);
					if (f.A == null)
					{
						f.A = CallSite<Action<CallSite, object, string, bool, bool, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.ix(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[5]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Im()),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IN()),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iY()),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iy())
						}));
					}
					f.A.Target(f.A, obj3, merge.Copies[i], arg4: false, arg5: false, arg6: false);
					P_0.a();
					merge.Progress((double)(i + 1) / (double)merge.Copies.Length);
				}
				finally
				{
					A(obj3);
					A(obj2);
				}
			}
			if (f.A == null)
			{
				f.A = CallSite<Action<CallSite, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.iZ(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			f.A.Target(f.A, obj);
			P_0.a();
		}
		finally
		{
			if (obj != null)
			{
				try
				{
					if (f.A == null)
					{
						f.A = CallSite<Action<CallSite, object, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.Ij(), null, typeof(MsOfficeEngine), new CSharpArgumentInfo[2]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant | CSharpArgumentInfoFlags.NamedArgument, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.IK())
						}));
					}
					f.A.Target(f.A, obj, arg3: false);
				}
				finally
				{
					A(obj);
				}
			}
		}
		WordMerger.A(merge.Copies, P_0.Output, merge.Mode, P_0.a);
		P_0.a();
	}
}

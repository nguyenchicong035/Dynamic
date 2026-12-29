using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.Core.Handoff;
using b;

namespace C
{
	internal sealed class E : IDisposable
	{
		[CompilerGenerated]
		private sealed class A
		{
			public long A;

			public E A;

			internal void A()
			{
				this.A.A(this.A);
			}
		}

		private readonly Dispatcher m_A;

		private readonly global::b.Y m_A;

		private readonly Func<string> m_A;

		private readonly Process m_A = Process.GetCurrentProcess();

		private readonly D m_A = new D();

		private readonly object m_A = new object();

		private readonly Queue<double> m_A = new Queue<double>();

		private readonly CancellationTokenSource m_A = new CancellationTokenSource();

		private readonly Thread m_A;

		private readonly System.Threading.Timer m_A;

		private long m_A = Stopwatch.GetTimestamp();

		private long m_a = Stopwatch.GetTimestamp();

		private TimeSpan m_A;

		private bool m_A;

		private bool m_a;

		public E(Dispatcher dispatcher, global::b.Y reporting, Func<string> context)
		{
			this.m_A = dispatcher;
			this.m_A = reporting;
			this.m_A = context;
			this.m_A = this.m_A.TotalProcessorTime;
			this.m_A.ShutdownStarted += OnDispatcherShutdown;
			this.m_A = new System.Threading.Timer(A, null, TimeSpan.FromMinutes(1L), TimeSpan.FromMinutes(1L));
			this.m_A = new Thread((ThreadStart)A)
			{
				IsBackground = true,
				Name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMW()
			};
			this.m_A.Start();
		}

		private void A()
		{
			try
			{
				while (!this.m_A.Token.WaitHandle.WaitOne(200))
				{
					long A = Stopwatch.GetTimestamp();
					this.m_A.InvokeAsync(delegate
					{
						this.A(A);
					}, DispatcherPriority.Input, this.m_A.Token).Task.Wait(this.m_A.Token);
				}
			}
			catch (OperationCanceledException)
			{
			}
		}

		private void A(object? P_0)
		{
			lock (this.m_A)
			{
				if (!this.m_A && !this.m_A.IsCancellationRequested)
				{
					long timestamp = Stopwatch.GetTimestamp();
					TimeSpan totalProcessorTime = this.m_A.TotalProcessorTime;
					this.m_A.Enqueue((totalProcessorTime - this.m_A).TotalSeconds / Stopwatch.GetElapsedTime(this.m_a, timestamp).TotalSeconds * 100.0);
					this.m_A = totalProcessorTime;
					this.m_a = timestamp;
				}
			}
		}

		private void A(long P_0)
		{
			TimeSpan elapsedTime = Stopwatch.GetElapsedTime(P_0);
			lock (this.m_A)
			{
				if (!this.m_A && !this.m_A.IsCancellationRequested)
				{
					string text = null;
					this.m_A.A(elapsedTime, (!(elapsedTime > this.m_A.MaxLatency)) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j() : (text = this.m_A()));
					A(ref text);
					if (Stopwatch.GetElapsedTime(this.m_A) >= TimeSpan.FromHours(1))
					{
						B();
					}
				}
			}
		}

		private void A(ref string? P_0)
		{
			double result;
			while (this.m_A.TryDequeue(out result))
			{
				bool flag = this.m_A.CpuMinutes == 0 || result > this.m_A.MaxCpuMinute;
				this.m_A.A(result, flag ? (P_0 ?? (P_0 = this.m_A())) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			}
		}

		public void A(bool P_0)
		{
			this.m_A.VerifyAccess();
			if (!this.m_a)
			{
				this.m_a = true;
				List<KeyValuePair<string, object>> list = a();
				list.Add(new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMw(), (DateTime.UtcNow - this.m_A.StartTime.ToUniversalTime()).TotalMilliseconds));
				list.Add(new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMX(), P_0));
				this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMx(), list);
			}
		}

		private static List<KeyValuePair<string, object>> a()
		{
			int num = 3;
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<KeyValuePair<string, object>> span = CollectionsMarshal.AsSpan(list);
			span[0] = new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMY(), RenderCapability.Tier >> 16);
			span[1] = new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMy(), SystemParameters.IsRemoteSession);
			span[2] = new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMZ(), Environment.ProcessorCount);
			return list;
		}

		private void B()
		{
			double totalMinutes = Stopwatch.GetElapsedTime(this.m_A).TotalMinutes;
			d d2 = this.m_A.A();
			this.m_A = Stopwatch.GetTimestamp();
			List<KeyValuePair<string, object>> list = a();
			list.AddRange(new e<KeyValuePair<string, object>>(new KeyValuePair<string, object>[8]
			{
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMz(), d2.CpuAverage),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amA(), d2.MaxCpuMinute),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ama(), d2.MaxCpuContext),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amB(), d2.Stalls250),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amb(), d2.Stalls1000),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amC(), d2.MaxLatency.TotalMilliseconds),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amc(), d2.MaxLatencyContext),
				new KeyValuePair<string, object>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amD(), totalMinutes)
			}));
			this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amd(), list);
		}

		private void OnDispatcherShutdown(object? sender, EventArgs args)
		{
			this.m_A.Cancel();
		}

		public void Dispose()
		{
			this.m_A.VerifyAccess();
			lock (this.m_A)
			{
				if (this.m_A)
				{
					return;
				}
				this.m_A = true;
			}
			this.m_A.Cancel();
			this.m_A.Dispose();
			this.m_A.Join();
			this.m_A.ShutdownStarted -= OnDispatcherShutdown;
			lock (this.m_A)
			{
				string text = null;
				A(ref text);
				if (Stopwatch.GetElapsedTime(this.m_A) >= TimeSpan.FromMinutes(10L))
				{
					B();
				}
				this.m_A.Dispose();
			}
			this.m_A.Dispose();
		}
	}
	internal static class e
	{
		public const int A = 20;

		public const int a = 5;

		public const int B = 100;

		private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal)
		{
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.be(),
			_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aiG()
		};

		private static DateTimeOffset? m_A;

		private static bool m_A;

		[CompilerGenerated]
		private static Action? m_A;

		public const int b = 10;

		public static bool IsPremium => e.m_A > DateTimeOffset.UtcNow;

		public static int ImageBytes
		{
			get
			{
				if (!IsPremium)
				{
					return 5242880;
				}
				return 10485760;
			}
		}

		public static int ImagesPerDay
		{
			get
			{
				if (!IsPremium)
				{
					return 50;
				}
				return 100;
			}
		}

		public static long CloudFileBytes
		{
			get
			{
				if (!IsPremium)
				{
					return 500000000L;
				}
				return 2000000000L;
			}
		}

		public static long LanFileBytes
		{
			get
			{
				if (!IsPremium)
				{
					return 500000000L;
				}
				return 1099511627776L;
			}
		}

		public static int? MaxNotes
		{
			get
			{
				if (!IsPremium)
				{
					return 20;
				}
				return null;
			}
		}

		public static int? MaxBookmarkFolders
		{
			get
			{
				if (!IsPremium)
				{
					return 5;
				}
				return null;
			}
		}

		public static int? MaxBookmarks
		{
			get
			{
				if (!IsPremium)
				{
					return 100;
				}
				return null;
			}
		}

		public static event Action? Changed
		{
			[CompilerGenerated]
			add
			{
				Action action = e.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref e.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = e.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref e.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public static void A(DateTimeOffset? P_0)
		{
			e.m_A = P_0;
			if (e.m_A != IsPremium)
			{
				e.m_A = IsPremium;
				e.m_A?.Invoke();
			}
		}

		public static bool A(string P_0)
		{
			if (!IsPremium)
			{
				return e.m_A.Contains(P_0);
			}
			return true;
		}

		public static string A(long P_0)
		{
			if (P_0 < 1000000000)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted(P_0 / 1000000);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDF());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((double)P_0 / 1000000000.0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aDe());
			defaultInterpolatedStringHandler2.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amE());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
	}
}
namespace c
{
	internal sealed class E : IClipboardWriter, IDisposable
	{
		[CompilerGenerated]
		private sealed class A
		{
			public Dispatcher A;

			public ManualResetEventSlim A;

			internal void A()
			{
				this.A = Dispatcher.CurrentDispatcher;
				this.A.Set();
				Dispatcher.Run();
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public string A;

			public CancellationToken A;

			internal Task A()
			{
				return E.A(this.A, this.A);
			}
		}

		private static readonly TimeSpan[] m_A = new TimeSpan[5]
		{
			TimeSpan.Zero,
			TimeSpan.FromMilliseconds(100L),
			TimeSpan.FromMilliseconds(200L),
			TimeSpan.FromMilliseconds(300L),
			TimeSpan.FromMilliseconds(350L)
		};

		private readonly Dispatcher m_A;

		private readonly Thread m_A;

		public E()
		{
			ManualResetEventSlim A = new ManualResetEventSlim();
			try
			{
				Dispatcher A2 = null;
				this.m_A = new Thread((ThreadStart)delegate
				{
					A2 = Dispatcher.CurrentDispatcher;
					A.Set();
					Dispatcher.Run();
				})
				{
					IsBackground = true,
					Name = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPN()
				};
				this.m_A.SetApartmentState(ApartmentState.STA);
				this.m_A.Start();
				A.Wait();
				this.m_A = A2;
			}
			finally
			{
				if (A != null)
				{
					((IDisposable)A).Dispose();
				}
			}
		}

		public async Task WriteTextAsync(string text, CancellationToken cancellationToken)
		{
			await (await this.m_A.InvokeAsync(() => A(text, cancellationToken)).Task.ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
		}

		public void Dispose()
		{
			this.m_A.InvokeShutdown();
		}

		private static async Task A(string P_0, CancellationToken P_1)
		{
			ExternalException innerException = null;
			TimeSpan[] array = E.m_A;
			foreach (TimeSpan timeSpan in array)
			{
				if (timeSpan > TimeSpan.Zero)
				{
					await Task.Delay(timeSpan, P_1);
				}
				try
				{
					System.Windows.Forms.DataObject dataObject = new System.Windows.Forms.DataObject();
					dataObject.SetData(System.Windows.Forms.DataFormats.UnicodeText, P_0);
					System.Windows.Forms.Clipboard.SetDataObject(dataObject, copy: true, 0, 0);
					return;
				}
				catch (ExternalException ex)
				{
					innerException = ex;
				}
			}
			throw new ClipboardWriteException(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTh(), innerException);
		}
	}
	internal sealed class e(string Id, string Name, int ColorIndex) : IEquatable<e>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(e);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public string Name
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

		public int ColorIndex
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

		public e(string Id, string Name, int ColorIndex)
		{
			this.m_A = Id;
			a = Name;
			this.m_A = ColorIndex;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPn());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPO());
			P_0.Append(ColorIndex.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(e? P_0, e? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(e? P_0, e? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as e);
		}

		[CompilerGenerated]
		public bool Equals(e? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<int>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public e A()
		{
			return new e(this);
		}

		[CompilerGenerated]
		private e(e original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out int P_2)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = ColorIndex;
		}
	}
}

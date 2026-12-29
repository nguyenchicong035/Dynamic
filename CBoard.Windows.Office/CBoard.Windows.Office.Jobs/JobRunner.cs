using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B1C0027D0_002D355F_002D43F3_002DB22D_002D9B2B49AC5EA3_007D;

namespace CBoard.Windows.Office.Jobs;

public sealed class JobRunner : IDisposable
{
	private sealed class A(OfficeJob job) : IDisposable
	{
		private Task? m_A;

		[CompilerGenerated]
		private readonly OfficeJob m_A = job;

		[CompilerGenerated]
		private readonly CancellationTokenSource m_A = new CancellationTokenSource();

		[CompilerGenerated]
		private string? m_A;

		internal OfficeJob Job
		{
			[CompilerGenerated]
			get
			{
				return this.job;
			}
		}

		internal CancellationTokenSource Cancellation
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
		}

		internal string? WorkFolder
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = a;
			}
		}

		internal void A()
		{
			if (this.m_A == null)
			{
				this.m_A = Cancellation.CancelAsync();
			}
		}

		public void Dispose()
		{
			if (this.m_A == null)
			{
				Cancellation.Dispose();
				return;
			}
			this.m_A.ContinueWith(delegate(Task P_0)
			{
				_ = P_0.Exception;
				Cancellation.Dispose();
			}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}

		[CompilerGenerated]
		private void A(Task P_0)
		{
			_ = P_0.Exception;
			Cancellation.Dispose();
		}
	}

	[CompilerGenerated]
	private static class a
	{
		public static Func<string, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B A = new B();

		public static Func<IOfficeTool, string> A;

		public static Func<OfficeJob, OfficeJob> A;

		public static Func<OfficeJob, bool> A;

		public static Func<OfficeJob, bool> a;

		internal string A(IOfficeTool P_0)
		{
			return P_0.Id;
		}

		internal OfficeJob A(OfficeJob P_0)
		{
			return P_0.A();
		}

		internal bool a(OfficeJob P_0)
		{
			JobStatus status = P_0.Status;
			if ((uint)(status - 2) <= 2u)
			{
				return true;
			}
			return false;
		}

		internal bool B(OfficeJob P_0)
		{
			return P_0.Status == JobStatus.Waiting;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public Guid A;

		public string A;

		public string a;

		public object A;

		internal OfficeJob A(IReadOnlyList<string> P_0)
		{
			if (P_0 == null || P_0.Count == 0 || P_0.Any(string.IsNullOrWhiteSpace))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hH(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.El());
			}
			return new OfficeJob(this.A, this.A, P_0, a, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public JobRunner A;

		public OfficeJob A;

		internal void A()
		{
			this.A.m_A?.Invoke(this.A, this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public OfficeJob A;

		public JobRunner A;

		internal void A()
		{
			this.A.m_A?.Invoke(this.A, this.A.Id);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public Guid A;

		public Func<OfficeJob, bool> A;

		internal bool A(OfficeJob P_0)
		{
			if (P_0.BatchId == this.A)
			{
				if (P_0.Status != JobStatus.Waiting)
				{
					if (P_0 != null && P_0.Status == JobStatus.Failed)
					{
						OfficeErrorKind? error = P_0.Error;
						if (error.HasValue)
						{
							return error == OfficeErrorKind.DiskFull;
						}
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public Guid A;

		public Func<OfficeJob, bool> A;

		internal bool A(OfficeJob P_0)
		{
			if (P_0.BatchId == this.A)
			{
				return P_0.Status == JobStatus.Waiting;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Guid A;

		internal bool A(OfficeJob P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public JobRunner A;

		public OfficeJob A;

		internal void A(double P_0)
		{
			lock (this.A.m_A)
			{
				if (this.A.Status == JobStatus.Running && !double.IsNaN(P_0))
				{
					double num = Math.Clamp(P_0, this.A.Progress, 1.0);
					if (num != this.A.Progress)
					{
						this.A.Progress = num;
						this.A.B(this.A);
					}
				}
			}
		}

		internal void A()
		{
			this.A.m_a?.Invoke(this.A, this.A.BatchId);
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public JobRunner A;

		public OfficeJob A;

		internal void A()
		{
			this.A.m_A?.Invoke(this.A, this.A);
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public JobRunner A;

		public Action A;

		public SendOrPostCallback A;

		internal void A(Task P_0)
		{
			if (this.A.m_A == null)
			{
				this.A();
				return;
			}
			this.A.m_A.Post(delegate
			{
				this.A();
			}, null);
		}

		internal void A(object? P_0)
		{
			this.A();
		}
	}

	private readonly object m_A = new object();

	private readonly Dictionary<string, IOfficeTool> m_A;

	private readonly SynchronizationContext? m_A;

	private readonly List<OfficeJob> m_A = new List<OfficeJob>();

	private readonly LinkedList<OfficeJob> m_A = new LinkedList<OfficeJob>();

	private readonly HashSet<Guid> m_A = new HashSet<Guid>();

	private Task? m_A;

	private Task m_a = Task.CompletedTask;

	private A? m_A;

	private bool m_A;

	[CompilerGenerated]
	private EventHandler<OfficeJob>? m_A;

	[CompilerGenerated]
	private EventHandler<Guid>? m_A;

	[CompilerGenerated]
	private EventHandler<Guid>? m_a;

	public IReadOnlyList<OfficeJob> Jobs
	{
		get
		{
			lock (this.m_A)
			{
				return (from P_0 in this.m_A.AsEnumerable().Reverse()
					select P_0.A()).ToArray();
			}
		}
	}

	public event EventHandler<OfficeJob>? JobChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler<OfficeJob> eventHandler = this.m_A;
			EventHandler<OfficeJob> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<OfficeJob> value2 = (EventHandler<OfficeJob>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<OfficeJob> eventHandler = this.m_A;
			EventHandler<OfficeJob> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<OfficeJob> value2 = (EventHandler<OfficeJob>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<Guid>? JobRemoved
	{
		[CompilerGenerated]
		add
		{
			EventHandler<Guid> eventHandler = this.m_A;
			EventHandler<Guid> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<Guid> value2 = (EventHandler<Guid>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<Guid> eventHandler = this.m_A;
			EventHandler<Guid> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<Guid> value2 = (EventHandler<Guid>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<Guid>? BatchBlocked
	{
		[CompilerGenerated]
		add
		{
			EventHandler<Guid> eventHandler = this.m_a;
			EventHandler<Guid> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<Guid> value2 = (EventHandler<Guid>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_a, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<Guid> eventHandler = this.m_a;
			EventHandler<Guid> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<Guid> value2 = (EventHandler<Guid>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref this.m_a, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public JobRunner(IEnumerable<IOfficeTool> tools, SynchronizationContext? events = null)
	{
		this.m_A = tools.ToDictionary<IOfficeTool, string>((IOfficeTool P_0) => P_0.Id, StringComparer.Ordinal);
		this.m_A = events;
	}

	public Guid Enqueue(string toolId, IReadOnlyList<IReadOnlyList<string>> inputsPerJob, string? outputFolder, object? options = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(toolId, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EL());
		ArgumentNullException.ThrowIfNull(inputsPerJob, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.El());
		Guid A = Guid.NewGuid();
		OfficeJob[] array = inputsPerJob.Select(delegate(IReadOnlyList<string> P_0)
		{
			if (P_0 == null || P_0.Count == 0 || P_0.Any(string.IsNullOrWhiteSpace))
			{
				throw new ArgumentException(_78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.hH(), _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.El());
			}
			return new OfficeJob(A, toolId, P_0, outputFolder, options);
		}).ToArray();
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			OfficeJob[] array2 = array;
			foreach (OfficeJob officeJob in array2)
			{
				this.m_A.Add(officeJob);
				this.m_A.AddLast(officeJob);
				B(officeJob);
			}
			this.A();
		}
		return A;
	}

	public void Cancel(Guid jobId)
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			OfficeJob officeJob = A(jobId);
			JobStatus status = officeJob.Status;
			if ((uint)status <= 1u)
			{
				officeJob.Status = JobStatus.Cancelled;
				officeJob.Error = OfficeErrorKind.Cancelled;
				if (this.m_A?.Job == officeJob)
				{
					this.m_A.A();
				}
				else
				{
					a(officeJob);
				}
			}
		}
	}

	public void Retry(Guid jobId)
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			OfficeJob officeJob = A(jobId);
			JobStatus status = officeJob.Status;
			if ((uint)(status - 3) <= 1u)
			{
				officeJob = A(officeJob);
				this.m_A.AddLast(officeJob);
				B(officeJob);
				A();
			}
		}
	}

	public void Remove(Guid jobId)
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			OfficeJob A = this.A(jobId);
			if (A.Status != JobStatus.Running)
			{
				this.m_A.Remove(A);
				this.m_A.Remove(A);
				this.A(delegate
				{
					this.m_A?.Invoke(this, A.Id);
				});
			}
		}
	}

	public void ClearFinished()
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			OfficeJob[] array = this.m_A.Where(delegate(OfficeJob P_0)
			{
				JobStatus status = P_0.Status;
				return (uint)(status - 2) <= 2u;
			}).ToArray();
			foreach (OfficeJob A in array)
			{
				this.m_A.Remove(A);
				this.m_A.Remove(A);
				this.A(delegate
				{
					this.m_A?.Invoke(this, A.Id);
				});
			}
		}
	}

	public void ResumeBatch(Guid batchId, string newOutputFolder)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(newOutputFolder, _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.EM());
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			if (!this.m_A.Remove(batchId))
			{
				return;
			}
			OfficeJob[] array = this.m_A.Where(delegate(OfficeJob P_0)
			{
				if (P_0.BatchId == batchId)
				{
					if (P_0.Status != JobStatus.Waiting)
					{
						if (P_0 != null && P_0.Status == JobStatus.Failed)
						{
							OfficeErrorKind? error = P_0.Error;
							if (error.HasValue)
							{
								return error == OfficeErrorKind.DiskFull;
							}
						}
						return false;
					}
					return true;
				}
				return false;
			}).ToArray();
			foreach (OfficeJob officeJob in array)
			{
				officeJob.OutputFolder = newOutputFolder;
				if (officeJob.Status == JobStatus.Failed)
				{
					OfficeJob officeJob2 = A(officeJob);
					this.m_A.AddFirst(officeJob2);
					B(officeJob2);
				}
				else
				{
					B(officeJob);
				}
			}
			A();
		}
	}

	public void CancelBatch(Guid batchId)
	{
		lock (this.m_A)
		{
			ObjectDisposedException.ThrowIf(this.m_A, this);
			this.m_A.Remove(batchId);
			foreach (OfficeJob item in this.m_A.Where((OfficeJob P_0) => P_0.BatchId == batchId && P_0.Status == JobStatus.Waiting))
			{
				item.Status = JobStatus.Cancelled;
				item.Error = OfficeErrorKind.Cancelled;
				a(item);
			}
			A();
		}
	}

	private OfficeJob A(Guid P_0)
	{
		return this.m_A.First((OfficeJob officeJob) => officeJob.Id == P_0);
	}

	private OfficeJob A(OfficeJob P_0)
	{
		OfficeJob officeJob = P_0.A();
		officeJob.Status = JobStatus.Waiting;
		officeJob.Progress = 0.0;
		officeJob.Outputs = Array.Empty<string>();
		officeJob.OutputBytes = 0L;
		officeJob.Result = null;
		officeJob.Error = null;
		officeJob.EncryptedPdfTooLarge = false;
		officeJob.ErrorFile = null;
		officeJob.FinishedAt = null;
		this.m_A[this.m_A.IndexOf(P_0)] = officeJob;
		this.m_A.Remove(P_0);
		return officeJob;
	}

	private void A()
	{
		if (!this.m_A && this.m_A == null)
		{
			this.m_A = Task.Run((Func<Task?>)a);
		}
	}

	private async Task a()
	{
		while (true)
		{
			A a;
			lock (this.m_A)
			{
				LinkedListNode<OfficeJob> linkedListNode = this.m_A.First;
				while (linkedListNode != null && (linkedListNode.Value.Status != JobStatus.Waiting || this.m_A.Contains(linkedListNode.Value.BatchId)))
				{
					LinkedListNode<OfficeJob> linkedListNode2 = linkedListNode;
					linkedListNode = linkedListNode.Next;
					if (linkedListNode2.Value.Status != JobStatus.Waiting)
					{
						this.m_A.Remove(linkedListNode2);
					}
				}
				if (this.m_A || linkedListNode == null)
				{
					this.m_A = null;
					break;
				}
				OfficeJob value = linkedListNode.Value;
				this.m_A.Remove(linkedListNode);
				a = (this.m_A = new A(value));
				value.Status = JobStatus.Running;
				B(value);
			}
			await A(a).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task A(A P_0)
	{
		OfficeJob A = P_0.Job;
		List<string> list = new List<string>();
		JobContext jobContext = null;
		Exception ex = null;
		string text = A.Inputs[0];
		long num = 0L;
		try
		{
			P_0.WorkFolder = OfficeTemp.Create();
			jobContext = new JobContext(A.Inputs, P_0.WorkFolder, delegate(double num3)
			{
				lock (this.m_A)
				{
					if (A.Status == JobStatus.Running && !double.IsNaN(num3))
					{
						double num4 = Math.Clamp(num3, A.Progress, 1.0);
						if (num4 != A.Progress)
						{
							A.Progress = num4;
							B(A);
						}
					}
				}
			}, A.Options);
			if (!this.m_A.TryGetValue(A.ToolId, out IOfficeTool value))
			{
				throw new OfficeException(OfficeErrorKind.Unsupported);
			}
			P_0.Cancellation.Token.ThrowIfCancellationRequested();
			await value.RunAsync(jobContext, P_0.Cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
			JobContext.A[] array = jobContext.A();
			int hResult = default(int);
			foreach (JobContext.A a in array)
			{
				P_0.Cancellation.Token.ThrowIfCancellationRequested();
				text = a.SourceInput ?? A.Inputs[0];
				string text2 = A.OutputFolder ?? Path.GetDirectoryName(Path.GetFullPath(text));
				Directory.CreateDirectory(text2);
				if ((File.GetAttributes(a.Path) & FileAttributes.ReparsePoint) != FileAttributes.None)
				{
					throw new OfficeException(OfficeErrorKind.Unsupported, text);
				}
				num += new FileInfo(a.Path).Length;
				while (true)
				{
					P_0.Cancellation.Token.ThrowIfCancellationRequested();
					string text3 = OutputPath.Next(text2, Path.GetFileNameWithoutExtension(a.DesiredName), Path.GetExtension(a.DesiredName));
					try
					{
						File.Move(a.Path, text3, overwrite: false);
						list.Add(text3);
					}
					catch (IOException ex2) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						hResult = ex2.HResult;
						return ((hResult == -2147024816 || hResult == -2147024713) ? 1 : 0) != 0;
					}).Invoke())
					{
						continue;
					}
					break;
				}
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
		}
		finally
		{
			jobContext?.A();
			if (P_0.WorkFolder != null)
			{
				try
				{
					OfficeTemp.Delete(P_0.WorkFolder);
				}
				catch (Exception ex4)
				{
					if (ex == null)
					{
						ex = ex4;
					}
				}
			}
			lock (this.m_A)
			{
				if (A.Status == JobStatus.Cancelled || this.m_A)
				{
					ex = new OperationCanceledException();
				}
				if (ex != null)
				{
					foreach (string item in list)
					{
						try
						{
							File.Delete(item);
						}
						catch (Exception ex5) when (((ex5 is IOException || ex5 is UnauthorizedAccessException) ? 1 : 0) != 0)
						{
							ex = ex5;
						}
					}
					list.Clear();
				}
				this.m_A = null;
				P_0.Dispose();
				if (ex == null)
				{
					A.Status = JobStatus.Done;
					A.Progress = 1.0;
					A.Outputs = Array.AsReadOnly(list.ToArray());
					A.OutputBytes = num;
					A.Result = jobContext?.Result;
				}
				else
				{
					A.Error = OfficeErrors.Classify(ex);
					A.EncryptedPdfTooLarge = ex is OfficeException { Kind: OfficeErrorKind.Unsupported } && ex.Message == _78EE5DDF_002D951C_002D4981_002D99C4_002D7129C2142FF6.cQ();
					A.ErrorFile = (ex as OfficeException)?.FilePath ?? text;
					A.Status = ((A.Error == OfficeErrorKind.Cancelled) ? JobStatus.Cancelled : JobStatus.Failed);
				}
				if (this.m_A.Contains(A))
				{
					this.a(A);
					if (A.Error == OfficeErrorKind.DiskFull)
					{
						this.m_A.Add(A.BatchId);
						this.A(delegate
						{
							this.m_a?.Invoke(this, A.BatchId);
						});
					}
				}
			}
		}
	}

	private void a(OfficeJob P_0)
	{
		OfficeErrorKind? error = P_0.Error;
		if (error.HasValue)
		{
			OfficeErrorKind valueOrDefault = error.GetValueOrDefault();
			OfficeTelemetry.Failure(P_0.ToolId, valueOrDefault);
		}
		P_0.FinishedAt = DateTimeOffset.UtcNow;
		B(P_0);
	}

	private void B(OfficeJob P_0)
	{
		OfficeJob A = P_0.A();
		this.A(delegate
		{
			this.m_A?.Invoke(this, A);
		});
	}

	private void A(Action P_0)
	{
		this.m_a = this.m_a.ContinueWith(delegate
		{
			if (this.m_A == null)
			{
				P_0();
			}
			else
			{
				this.m_A.Post(delegate
				{
					P_0();
				}, null);
			}
		}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
	}

	public void Dispose()
	{
		Task task;
		lock (this.m_A)
		{
			if (this.m_A)
			{
				return;
			}
			this.m_A = true;
			foreach (OfficeJob item in this.m_A.Where((OfficeJob P_0) => P_0.Status == JobStatus.Waiting))
			{
				item.Status = JobStatus.Cancelled;
				item.Error = OfficeErrorKind.Cancelled;
				a(item);
			}
			this.m_A.Clear();
			if (this.m_A != null)
			{
				this.m_A.Job.Status = JobStatus.Cancelled;
				this.m_A.A();
			}
			task = this.m_A;
		}
		task?.Wait(TimeSpan.FromSeconds(5L));
		lock (this.m_A)
		{
			string text = this.m_A?.WorkFolder;
			if (text == null)
			{
				return;
			}
			try
			{
				OfficeTemp.Delete(text);
			}
			catch (IOException)
			{
			}
		}
	}
}

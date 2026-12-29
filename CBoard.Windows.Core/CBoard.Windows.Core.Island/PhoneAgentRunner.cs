using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;
using A;
using a;

namespace CBoard.Windows.Core.Island;

public sealed class PhoneAgentRunner(Action<string> log) : IPhoneAgentRunner, IAsyncDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<string, bool> A;

		internal bool A(string P_0)
		{
			return Find(P_0) != null;
		}
	}

	[CompilerGenerated]
	private Action<string> m_A = log;

	private P? m_A;

	private readonly SemaphoreSlim m_A = new SemaphoreSlim(1);

	private readonly TaskCompletionSource<string> m_A = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

	private string m_A = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();

	private string? m_a;

	private string? B;

	private readonly object m_A = new object();

	private bool m_A;

	private int m_A;

	private int m_a = 2;

	internal Func<object, Task>? A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action<int>? m_A;

	public event Action? TurnCompleted
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_A;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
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
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int>? Exited
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.m_A;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.m_A;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static string? Find(string agent)
	{
		if ((!(agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi()) && !(agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ())) || 1 == 0)
		{
			return null;
		}
		string[] array = (Environment.GetEnvironmentVariable(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oi()) ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY()).Split(Path.PathSeparator);
		foreach (string text in array)
		{
			string[] array2 = new string[2]
			{
				_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OJ(),
				_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jE()
			};
			foreach (string text2 in array2)
			{
				try
				{
					string text3 = Path.Combine(text.Trim().Trim('"'), agent + text2);
					if (Path.IsPathFullyQualified(text3) && File.Exists(text3))
					{
						return text3;
					}
				}
				catch (ArgumentException)
				{
				}
			}
		}
		return null;
	}

	public static IReadOnlyList<string> Installed()
	{
		return new string[2]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()
		}.Where((string P_0) => Find(P_0) != null).ToArray();
	}

	internal static IReadOnlyList<string> A(string P_0)
	{
		if (!(P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi()))
		{
			if (P_0 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ())
			{
				return new I<string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OM());
			}
			throw new ArgumentException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Om());
		}
		return new h<string>(new string[6]
		{
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oj(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OK(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ok(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OL(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ok(),
			_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ol()
		});
	}

	public async Task<string> StartAsync(string agent, string directory, string firstText, bool killOnClose, CancellationToken cancel)
	{
		this.m_A = agent;
		if (!killOnClose)
		{
			throw new InvalidOperationException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.PE());
		}
		if (this.A == null)
		{
			string text = Find(agent) ?? throw new FileNotFoundException();
			this.m_A = P.A(text, A(agent), directory);
			a();
		}
		if (!(agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ()))
		{
			await SendAsync(firstText).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await A().ConfigureAwait(continueOnCapturedContext: false);
		}
		string result = await this.m_A.Task.WaitAsync(cancel).ConfigureAwait(continueOnCapturedContext: false);
		if (agent == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ())
		{
			await SendAsync(firstText).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	internal Task A()
	{
		return A(new d<int, string, global::A.E<e<string, string>>>(1, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ON(), new global::A.E<e<string, string>>(new e<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.On(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ob()))));
	}

	private async Task a()
	{
		try
		{
			_ = 1;
			try
			{
				while (true)
				{
					string text = await this.m_A.Output.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false);
					if (text == null)
					{
						break;
					}
					await a(text).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception)
			{
				this.m_A.TrySetException(new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Pc()));
			}
		}
		finally
		{
			try
			{
				await this.m_A.Process.WaitForExitAsync().ConfigureAwait(continueOnCapturedContext: false);
				this.m_A.TrySetException(new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.PD()));
				this.m_A?.Invoke(this.m_A.Process.ExitCode);
			}
			catch (Exception)
			{
				this.m_A.TrySetException(new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Pd()));
			}
		}
	}

	internal async Task a(string P_0)
	{
		_ = 5;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return;
			}
			if (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bi(), out var value))
			{
				if (value.GetString() == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.go() && A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gw()) == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ou())
				{
					string text = A(rootElement, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.JQ());
					if (text != null)
					{
						this.m_A = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi();
						this.m_A.TrySetResult(text);
					}
				}
				if (value.GetString() == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oV())
				{
					this.m_A?.Invoke();
				}
				return;
			}
			this.m_A = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.BJ();
			if (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ov(), out var value2))
			{
				string text2 = value2.GetString() ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bY();
				JsonElement value4;
				JsonElement value5;
				if (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd(), out var value3))
				{
					if (text2.EndsWith(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oW(), StringComparison.Ordinal))
					{
						await A(new F<JsonElement, f<string>>(value3.Clone(), new f<string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ow()))).ConfigureAwait(continueOnCapturedContext: false);
						this.log(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oX());
					}
					else
					{
						await A(new G<JsonElement, g<int, string>>(value3.Clone(), new g<int, string>(-32601, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.ox()))).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				else if (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oY() && rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oy(), out value4) && value4.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jl(), out value5))
				{
					await A(value5).ConfigureAwait(continueOnCapturedContext: false);
				}
				else if (text2 == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oZ())
				{
					lock (this.m_A)
					{
						this.B = null;
						this.m_A = false;
					}
					this.m_A?.Invoke();
				}
				return;
			}
			if (!rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd(), out var value6) || !value6.TryGetInt32(out var value7))
			{
				return;
			}
			if (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.bK(), out var _))
			{
				if (value7 <= 2)
				{
					this.m_A.TrySetException(new IOException(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oz()));
				}
				else if (value7 == this.m_A)
				{
					lock (this.m_A)
					{
						this.B = null;
						this.m_A = false;
					}
					this.m_A?.Invoke();
				}
				return;
			}
			switch (value7)
			{
			case 1:
				await A(new global::A.H<string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.PA())).ConfigureAwait(continueOnCapturedContext: false);
				await A(new d<int, string, h<string, string, string>>(2, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Pa(), new h<string, string, string>(this.m_A?.Directory ?? _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.EF(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.PB(), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Pb()))).ConfigureAwait(continueOnCapturedContext: false);
				goto end_IL_0051;
			case 2:
			{
				if (!rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oV(), out var value9) || !value9.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.PC(), out var value10))
				{
					break;
				}
				string text3 = A(value10, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
				if (text3 == null)
				{
					break;
				}
				this.m_a = text3;
				this.m_A.TrySetResult(text3);
				goto end_IL_0051;
			}
			}
			if (rootElement.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.oV(), out var value11) && value11.TryGetProperty(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.jl(), out var value12))
			{
				await A(value12).ConfigureAwait(continueOnCapturedContext: false);
			}
			end_IL_0051:;
		}
		catch (JsonException)
		{
		}
		catch (InvalidOperationException)
		{
		}
	}

	private static string? A(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private async Task A(JsonElement P_0)
	{
		bool flag;
		lock (this.m_A)
		{
			this.B = A(P_0, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bd());
			flag = this.m_A && this.B != null;
			if (flag)
			{
				this.m_A = false;
			}
		}
		if (flag)
		{
			await InterruptAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public Task SendAsync(string text)
	{
		if (this.m_A == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi())
		{
			return A(new I<string, i<string, J<string, string>[]>>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf(), new i<string, J<string, string>[]>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.gf(), new J<string, string>[1]
			{
				new J<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), text)
			})));
		}
		this.m_A = Interlocked.Increment(ref this.m_a);
		lock (this.m_A)
		{
			this.B = null;
			this.m_A = false;
		}
		return A(new d<int, string, j<string, J<string, string>[]>>(this.m_A, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OO(), new j<string, J<string, string>[]>(this.m_a, new J<string, string>[1]
		{
			new J<string, string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.CH(), text)
		})));
	}

	public Task InterruptAsync()
	{
		if (this.m_A == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Bi())
		{
			return A(new K<string, string, k<string>>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Oo(), Guid.NewGuid().ToString(), new k<string>(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.Ha())));
		}
		string b;
		lock (this.m_A)
		{
			b = this.B;
			if (b == null)
			{
				this.m_A = true;
				return Task.CompletedTask;
			}
		}
		return A(new d<int, string, L<string, string>>(Interlocked.Increment(ref this.m_a), _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.OP(), new L<string, string>(this.m_a, b)));
	}

	private async Task A(object P_0)
	{
		await this.m_A.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			Func<object, Task> func = this.A;
			if (func != null)
			{
				await func(P_0).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			await this.m_A.Input.WriteLineAsync(JsonSerializer.Serialize(P_0)).ConfigureAwait(continueOnCapturedContext: false);
			await this.m_A.Input.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			this.m_A.Release();
		}
	}

	public async Task EndAsync()
	{
		if (this.m_A == null)
		{
			return;
		}
		try
		{
			this.m_A.Input.Close();
			await this.m_A.Process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(3L)).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is TimeoutException || ex is IOException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
		}
		finally
		{
			this.m_A.a();
		}
	}

	public ValueTask DisposeAsync()
	{
		this.m_A?.Dispose();
		return ValueTask.CompletedTask;
	}
}

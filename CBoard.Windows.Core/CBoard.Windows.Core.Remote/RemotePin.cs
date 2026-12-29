using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using _003CPrivateImplementationDetails_003E_007B21CCCEB4_002DC4DA_002D4984_002D95B4_002DE35B943FEBE5_007D;

namespace CBoard.Windows.Core.Remote;

public sealed class RemotePin
{
	[CompilerGenerated]
	private static class A
	{
		public static Func<char, bool> A;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class a
	{
		public static readonly a A = new a();

		public static Func<KeyValuePair<string, (string Sref, DateTimeOffset LastUse)>, string> A;

		public static Func<KeyValuePair<string, (string Sref, DateTimeOffset LastUse)>, string> a;

		internal string A(KeyValuePair<string, (string Sref, DateTimeOffset LastUse)> t)
		{
			return t.Key;
		}

		internal string a(KeyValuePair<string, (string Sref, DateTimeOffset LastUse)> t)
		{
			return t.Key;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		internal bool A(char P_0)
		{
			return P_0 == this.A[0];
		}

		internal bool A(int P_0)
		{
			return this.A[P_0] - this.A[P_0 - 1] == 1;
		}

		internal bool a(int P_0)
		{
			return this.A[P_0] - this.A[P_0 - 1] == -1;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public RemotePin A;

		public byte[] A;

		public byte[] a;

		public DateTimeOffset A;

		internal RemotePinState A(RemotePinState P_0)
		{
			RemotePinState remotePinState = new RemotePinState();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dq());
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mT());
			defaultInterpolatedStringHandler.AppendFormatted(this.A.m_a);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mT());
			defaultInterpolatedStringHandler.AppendFormatted(Convert.ToBase64String(this.A));
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mT());
			defaultInterpolatedStringHandler.AppendFormatted(Convert.ToBase64String(a));
			remotePinState.Hash = defaultInterpolatedStringHandler.ToStringAndClear();
			remotePinState.SetAt = this.A;
			return remotePinState;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public DateTimeOffset A;

		public PinCheck A;

		public Func<KeyValuePair<string, (string Sref, DateTimeOffset LastUse)>, bool> A;

		public Func<DateTimeOffset, bool> A;

		internal bool A(KeyValuePair<string, (string Sref, DateTimeOffset LastUse)> t)
		{
			return this.A - t.Value.LastUse >= TokenIdle;
		}

		internal RemotePinState A(RemotePinState P_0)
		{
			List<DateTimeOffset> list = P_0.Wrong.Where((DateTimeOffset dateTimeOffset) => this.A - dateTimeOffset < RemotePin.m_A).Append(this.A).ToList();
			int num = P_0.InARow + 1;
			if (list.Count >= 15)
			{
				this.A = new PinCheck(null, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dp(), null, null, Counted: true);
				RemotePinState remotePinState = P_0._003CClone_003E_0024();
				remotePinState.Wrong = list;
				remotePinState.InARow = 0;
				remotePinState.Disabled = true;
				return remotePinState;
			}
			if (num >= 5)
			{
				string error = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dQ();
				DateTimeOffset? until = this.A + LockFor;
				this.A = new PinCheck(null, error, null, until, Counted: true);
				RemotePinState remotePinState2 = P_0._003CClone_003E_0024();
				remotePinState2.Wrong = list;
				remotePinState2.InARow = 0;
				remotePinState2.LockedUntil = this.A + LockFor;
				return remotePinState2;
			}
			this.A = new PinCheck(null, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mt(), 5 - num, null, Counted: true);
			RemotePinState remotePinState3 = P_0._003CClone_003E_0024();
			remotePinState3.Wrong = list;
			remotePinState3.InARow = num;
			return remotePinState3;
		}

		internal bool A(DateTimeOffset P_0)
		{
			return this.A - P_0 < RemotePin.m_A;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public string A;

		public Func<KeyValuePair<string, (string Sref, DateTimeOffset LastUse)>, bool> A;

		internal bool A(KeyValuePair<string, (string Sref, DateTimeOffset LastUse)> t)
		{
			return t.Value.Sref == this.A;
		}
	}

	public const string WrongPin = "wrong_pin";

	public const string PinLocked = "pin_locked";

	public const string Disabled = "disabled";

	public const string TooEasy = "too_easy";

	public const string BadFormat = "bad_format";

	public const int InARowMax = 5;

	public const int DayMax = 15;

	public static readonly TimeSpan LockFor = TimeSpan.FromMinutes(15L);

	public static readonly TimeSpan TokenIdle = TimeSpan.FromMinutes(10L);

	private static readonly TimeSpan m_A = TimeSpan.FromHours(24);

	private const string m_A = "pbkdf2-sha256";

	private const int m_A = 600000;

	private readonly object m_A = new object();

	private readonly object m_a = new object();

	private readonly Action<RemotePinState> m_A;

	private readonly int m_a;

	private readonly Dictionary<string, (string Sref, DateTimeOffset LastUse)> m_A = new Dictionary<string, (string, DateTimeOffset)>(StringComparer.Ordinal);

	private RemotePinState m_A;

	public RemotePinState State
	{
		get
		{
			lock (this.m_A)
			{
				return this.m_A;
			}
		}
	}

	public bool IsSet => State.Hash.Length > 0;

	public RemotePin(RemotePinState state, Action<RemotePinState> save, int iterations = 600000)
	{
		this.m_A = state;
		this.m_A = save;
		this.m_a = iterations;
	}

	public static string? Refuse(string pin)
	{
		if (pin.Length != 6 || !pin.All(char.IsAsciiDigit))
		{
			return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.@do();
		}
		bool num = pin.All((char P_0) => P_0 == pin[0]);
		bool flag = Enumerable.Range(1, 5).All((int P_0) => pin[P_0] - pin[P_0 - 1] == 1);
		bool flag2 = Enumerable.Range(1, 5).All((int P_0) => pin[P_0] - pin[P_0 - 1] == -1);
		if (!(num || flag || flag2))
		{
			return null;
		}
		return _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dP();
	}

	public void Set(string pin, DateTimeOffset now)
	{
		string text = Refuse(pin);
		if (text != null)
		{
			throw new ArgumentException(text, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.cY());
		}
		byte[] A = RandomNumberGenerator.GetBytes(16);
		byte[] a = Rfc2898DeriveBytes.Pbkdf2(pin, A, this.m_a, HashAlgorithmName.SHA256, 32);
		this.A(delegate
		{
			RemotePinState remotePinState = new RemotePinState();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dq());
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mT());
			defaultInterpolatedStringHandler.AppendFormatted(this.m_a);
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mT());
			defaultInterpolatedStringHandler.AppendFormatted(Convert.ToBase64String(A));
			defaultInterpolatedStringHandler.AppendLiteral(_44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mT());
			defaultInterpolatedStringHandler.AppendFormatted(Convert.ToBase64String(a));
			remotePinState.Hash = defaultInterpolatedStringHandler.ToStringAndClear();
			remotePinState.SetAt = now;
			return remotePinState;
		}, true);
	}

	public PinCheck Check(string pin, string sref, DateTimeOffset now)
	{
		lock (this.m_a)
		{
			return A(pin, sref, now);
		}
	}

	private PinCheck A(string P_0, string P_1, DateTimeOffset P_2)
	{
		RemotePinState state = State;
		if (state.Disabled || state.Hash.Length == 0)
		{
			return new PinCheck(null, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dp());
		}
		if (state.LockedUntil > P_2)
		{
			string error = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dQ();
			DateTimeOffset? lockedUntil = state.LockedUntil;
			return new PinCheck(null, error, null, lockedUntil);
		}
		if (RemotePin.A(P_0, state.Hash))
		{
			lock (this.m_A)
			{
				foreach (string item in (from t in this.m_A
					where P_2 - t.Value.LastUse >= TokenIdle
					select t.Key).ToList())
				{
					this.m_A.Remove(item);
				}
				string text = RemotePin.A(RandomNumberGenerator.GetBytes(16));
				this.m_A[text] = (P_1, P_2);
				if (this.m_A.InARow != 0)
				{
					RemotePinState remotePinState = this.m_A._003CClone_003E_0024();
					remotePinState.InARow = 0;
					this.A(remotePinState);
				}
				return new PinCheck(text, null);
			}
		}
		PinCheck A = null;
		this.A(delegate(RemotePinState remotePinState2)
		{
			List<DateTimeOffset> list = remotePinState2.Wrong.Where((DateTimeOffset dateTimeOffset) => P_2 - dateTimeOffset < RemotePin.m_A).Append(P_2).ToList();
			int num = remotePinState2.InARow + 1;
			if (list.Count < 15)
			{
				if (num < 5)
				{
					A = new PinCheck(null, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.mt(), 5 - num, null, Counted: true);
					RemotePinState remotePinState3 = remotePinState2._003CClone_003E_0024();
					remotePinState3.Wrong = list;
					remotePinState3.InARow = num;
					return remotePinState3;
				}
				string error2 = _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dQ();
				DateTimeOffset? until = P_2 + LockFor;
				A = new PinCheck(null, error2, null, until, Counted: true);
				RemotePinState remotePinState4 = remotePinState2._003CClone_003E_0024();
				remotePinState4.Wrong = list;
				remotePinState4.InARow = 0;
				remotePinState4.LockedUntil = P_2 + LockFor;
				return remotePinState4;
			}
			A = new PinCheck(null, _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dp(), null, null, Counted: true);
			RemotePinState remotePinState5 = remotePinState2._003CClone_003E_0024();
			remotePinState5.Wrong = list;
			remotePinState5.InARow = 0;
			remotePinState5.Disabled = true;
			return remotePinState5;
		}, false);
		if (A.Error == _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dp())
		{
			DropAll();
		}
		return A;
	}

	public bool Validate(string token, string sref, DateTimeOffset now)
	{
		lock (this.m_A)
		{
			if (this.m_A.Disabled || !this.m_A.TryGetValue(token, out (string, DateTimeOffset) value) || value.Item1 != sref || now - value.Item2 >= TokenIdle)
			{
				return false;
			}
			this.m_A[token] = (sref, now);
			return true;
		}
	}

	public void Revoke(string sref)
	{
		lock (this.m_A)
		{
			foreach (string item in (from t in this.m_A
				where t.Value.Sref == sref
				select t.Key).ToList())
			{
				this.m_A.Remove(item);
			}
		}
	}

	public void DropAll()
	{
		lock (this.m_A)
		{
			this.m_A.Clear();
		}
	}

	private void A(Func<RemotePinState, RemotePinState> P_0, bool P_1)
	{
		lock (this.m_A)
		{
			A(P_0(this.m_A));
			if (P_1)
			{
				this.m_A.Clear();
			}
		}
	}

	private void A(RemotePinState P_0)
	{
		this.m_A = P_0;
		this.m_A(P_0);
	}

	private static bool A(string P_0, string P_1)
	{
		string[] array = P_1.Split('$');
		if (array.Length != 4 || array[0] != _44C7BB53_002DD18C_002D44B5_002DB53A_002DFE9514408060.dq() || !int.TryParse(array[1], out var result) || result < 1)
		{
			return false;
		}
		try
		{
			byte[] array2 = Convert.FromBase64String(array[3]);
			return CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(P_0, Convert.FromBase64String(array[2]), result, HashAlgorithmName.SHA256, array2.Length), array2);
		}
		catch (FormatException)
		{
			return false;
		}
	}

	private static string A(byte[] P_0)
	{
		return Convert.ToBase64String(P_0).TrimEnd('=').Replace('+', '-')
			.Replace('/', '_');
	}
}

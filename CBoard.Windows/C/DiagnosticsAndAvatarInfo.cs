using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Core.Storage;
using Sentry;

namespace C;

internal sealed class J
{
	[CompilerGenerated]
	private sealed class A
	{
		public string A;

		public string a;

		public IReadOnlyList<KeyValuePair<string, object>> A;

		public J A;

		internal void A(SentryLog P_0)
		{
			P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asU(), this.A);
			P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asu(), a);
			if (this.A != null)
			{
				foreach (KeyValuePair<string, object> item in this.A)
				{
					item.Deconstruct(out var key, out var value);
					string text = key;
					object obj = value;
					if (J.m_A.Contains(text))
					{
						if (obj is double value2)
						{
							object obj2 = ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMz()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amA())) ? ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amC()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMw())) ? obj : ((object)Math.Round(value2))) : ((object)Math.Round(value2, 1)));
							value = obj2;
						}
						else
						{
							value = obj;
						}
						object value3 = value;
						P_0.SetAttribute(text, value3);
					}
				}
			}
			this.A.m_A = P_0;
		}
	}

	internal const string A = "usage-device-id";

	private readonly object m_A = new object();

	private SentryLog? m_A;

	[CompilerGenerated]
	private readonly string? a;

	private static readonly HashSet<string> m_A = new HashSet<string>(StringComparer.Ordinal)
	{
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMz(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amA(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ama(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amB(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amb(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amC(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amc(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amD(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMw(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMX(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMY(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMy(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMZ()
	};

	private static readonly Dictionary<string, string> m_A = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akL()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNn(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akl()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNn(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLr()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNO(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLT()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNO(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akM()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNO(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLO()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNo(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLb()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNP(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.alp()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNP(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJK()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNp(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afU()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNp(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.afu()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNp(),
		[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akm()] = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNQ()
	};

	public string? DeviceId
	{
		[CompilerGenerated]
		get
		{
			return a;
		}
	}

	public J(LocalFiles files)
	{
		try
		{
			byte[] array = files.ReadAllBytesOrNull(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNI());
			if (array != null && Guid.TryParseExact(Encoding.UTF8.GetString(array), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS(), out var result) && result != Guid.Empty)
			{
				a = result.ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
				return;
			}
			string text = Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
			files.WriteAllBytesAtomic(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNI(), Encoding.UTF8.GetBytes(text));
			a = text;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}

	public void A()
	{
		A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNi(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.akI(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNJ());
	}

	public void A(string P_0)
	{
		if (J.m_A.TryGetValue(P_0, out string value))
		{
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNj(), P_0, value);
		}
	}

	public void A(string P_0, IReadOnlyList<KeyValuePair<string, object>> values)
	{
		if ((P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amd() || P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMx()) ? true : false)
		{
			A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNK(), P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNk(), values);
		}
	}

	private void A(string P_0, string P_1, string P_2, IReadOnlyList<KeyValuePair<string, object>>? values = null)
	{
		if (DeviceId == null)
		{
			return;
		}
		lock (this.m_A)
		{
			try
			{
				SentrySdk.Logger.LogInfo(delegate(SentryLog sentryLog)
				{
					sentryLog.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asU(), P_1);
					sentryLog.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asu(), P_2);
					if (values != null)
					{
						foreach (KeyValuePair<string, object> value4 in values)
						{
							value4.Deconstruct(out var key, out var value);
							string text = key;
							object obj = value;
							if (J.m_A.Contains(text))
							{
								if (obj is double value2)
								{
									object obj2 = ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMz()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amA())) ? ((!(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amC()) && !(text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMw())) ? obj : ((object)Math.Round(value2))) : ((object)Math.Round(value2, 1)));
									value = obj2;
								}
								else
								{
									value = obj;
								}
								object value3 = value;
								sentryLog.SetAttribute(text, value3);
							}
						}
					}
					this.m_A = sentryLog;
				}, P_0);
			}
			finally
			{
				this.m_A = null;
			}
		}
	}

	public SentryLog? A(SentryLog P_0)
	{
		if (P_0 != this.m_A || DeviceId == null)
		{
			return null;
		}
		P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNL(), DeviceId);
		P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNl(), DeviceId);
		P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNM(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNm(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		P_0.SetAttribute(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNN(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
		return P_0;
	}
}
internal sealed class j(string Name, string? Avatar, string Seed, string Tip, string Aria) : IEquatable<j>
{
	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string? a;

	[CompilerGenerated]
	private readonly string B;

	[CompilerGenerated]
	private readonly string b;

	[CompilerGenerated]
	private readonly string C;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(j);
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return this.Name;
		}
		[CompilerGenerated]
		init
		{
			this.Name = text;
		}
	}

	public string? Avatar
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

	public string Seed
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

	public string Tip
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		init
		{
			b = text;
		}
	}

	public string Aria
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		init
		{
			C = text;
		}
	}

	public j(string Name, string? Avatar, string Seed, string Tip, string Aria)
	{
		this.m_A = Name;
		a = Avatar;
		B = Seed;
		b = Tip;
		C = Aria;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNq());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EJ());
		P_0.Append((object?)Name);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
		P_0.Append((object?)Avatar);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNR());
		P_0.Append((object?)Seed);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aHS());
		P_0.Append((object?)Tip);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aNr());
		P_0.Append((object?)Aria);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(j? P_0, j? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(j? P_0, j? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(C);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as j);
	}

	[CompilerGenerated]
	public bool Equals(j? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B) && EqualityComparer<string>.Default.Equals(b, other.b))
			{
				return EqualityComparer<string>.Default.Equals(C, other.C);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public j A()
	{
		return new j(this);
	}

	[CompilerGenerated]
	private j(j original)
	{
		this.m_A = original.m_A;
		a = original.a;
		B = original.B;
		b = original.b;
		C = original.C;
	}

	[CompilerGenerated]
	public void A(out string P_0, out string? Avatar, out string P_2, out string P_3, out string P_4)
	{
		P_0 = Name;
		Avatar = this.Avatar;
		P_2 = Seed;
		P_3 = Tip;
		P_4 = Aria;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Clipboard;

namespace C;

internal sealed class Y(Uri Url, DateTimeOffset ExpiresAt) : IEquatable<Y>
{
	[CompilerGenerated]
	private readonly Uri m_A;

	[CompilerGenerated]
	private readonly DateTimeOffset m_A;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(Y);
		}
	}

	public Uri Url
	{
		[CompilerGenerated]
		get
		{
			return this.Url;
		}
		[CompilerGenerated]
		init
		{
			this.Url = uri;
		}
	}

	public DateTimeOffset ExpiresAt
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
		[CompilerGenerated]
		init
		{
			this.m_A = dateTimeOffset;
		}
	}

	public Y(Uri Url, DateTimeOffset ExpiresAt)
	{
		this.m_A = Url;
		this.m_A = ExpiresAt;
		base._002Ector();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPD());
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
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPd());
		P_0.Append(Url);
		P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPE());
		P_0.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Y? P_0, Y? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Y? P_0, Y? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(this.Url)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as Y);
	}

	[CompilerGenerated]
	public bool Equals(Y? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Uri>.Default.Equals(this.Url, other.Url))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Y A()
	{
		return new Y(this);
	}

	[CompilerGenerated]
	private Y(Y original)
	{
		this.m_A = original.m_A;
		this.m_A = original.m_A;
	}

	[CompilerGenerated]
	public void A(out Uri P_0, out DateTimeOffset P_1)
	{
		P_0 = Url;
		P_1 = ExpiresAt;
	}
}
internal sealed class y
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<x, bool> A;

		public static Func<x, bool> a;

		public static Func<x, bool> B;

		public static Func<x, bool> b;

		public static Func<X, string> A;

		public static Func<x, DateTimeOffset> A;

		public static Func<x, bool> C;

		public static Predicate<x> A;

		internal bool A(x P_0)
		{
			return P_0.Saved;
		}

		internal bool a(x P_0)
		{
			return P_0.Pinned;
		}

		internal bool B(x P_0)
		{
			return !P_0.Pinned;
		}

		internal bool b(x P_0)
		{
			return P_0.FolderId != null;
		}

		internal string A(X P_0)
		{
			return P_0.Id;
		}

		internal DateTimeOffset C(x P_0)
		{
			return P_0.CopiedAt;
		}

		internal bool c(x P_0)
		{
			return P_0.Pinned;
		}

		internal bool D(x P_0)
		{
			if (!P_0.Pinned && P_0.FolderId == null)
			{
				return !P_0.Saved;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public long A;

		internal bool A(x P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string A;

		internal bool A(x P_0)
		{
			return P_0.FolderId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public string A;

		internal bool A(x P_0)
		{
			return P_0.FolderId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public HashSet<string> A;

		internal bool A(X P_0)
		{
			if ((object)P_0 != null)
			{
				string id = P_0.Id;
				if (id != null && id.Length > 0)
				{
					string name = P_0.Name;
					if (name != null && name.Length > 0)
					{
						return this.A.Add(P_0.Id);
					}
				}
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public long A;

		public string A;

		internal bool A(x P_0)
		{
			return P_0.Id == this.A;
		}

		internal bool A(X P_0)
		{
			return P_0.Id != this.A;
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public long A;

		internal bool A(x P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public string A;

		internal bool A(x P_0)
		{
			return P_0.BundleId == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public x A;

		internal bool A(x P_0)
		{
			return P_0.Hash == this.A.Hash;
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public long A;

		internal bool A(x P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public long A;

		internal bool A(x P_0)
		{
			return P_0.Id == this.A;
		}
	}

	[CompilerGenerated]
	private sealed class f
	{
		public long A;

		internal bool A(x P_0)
		{
			return P_0.Id == this.A;
		}
	}

	public const int A = 40;

	public const int a = 20;

	public const int B = 8;

	public const int b = 100;

	public const int C = 100;

	private readonly List<x> m_A = new List<x>();

	private IReadOnlyList<X> m_A = Array.Empty<X>();

	private long m_A;

	[CompilerGenerated]
	private Action? m_A;

	[CompilerGenerated]
	private Action<x>? m_A;

	[CompilerGenerated]
	private Action<string>? m_A;

	public int SavedCount => this.m_A.Count((x P_0) => P_0.Saved);

	public int Count => this.m_A.Count;

	public IReadOnlyList<X> Folders => this.m_A;

	public IReadOnlyList<x> Items => this.m_A.Where((x P_0) => P_0.Pinned).Concat(this.m_A.Where((x P_0) => !P_0.Pinned)).ToList();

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

	public event Action<x>? SavedChanged
	{
		[CompilerGenerated]
		add
		{
			Action<x> action = this.m_A;
			Action<x> action2;
			do
			{
				action2 = action;
				Action<x> value2 = (Action<x>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<x> action = this.m_A;
			Action<x> action2;
			do
			{
				action2 = action;
				Action<x> value2 = (Action<x>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? SavedRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_A;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public x? A(long P_0)
	{
		return this.m_A.FirstOrDefault((x x2) => x2.Id == P_0);
	}

	public IReadOnlyList<x> A(string? folderId)
	{
		if (folderId != null)
		{
			return Items.Where((x P_0) => P_0.FolderId == folderId).ToList();
		}
		return Items;
	}

	public int a(string P_0)
	{
		return this.m_A.Count((x x2) => x2.FolderId == P_0);
	}

	public long A()
	{
		return ++this.m_A;
	}

	public void A(IEnumerable<X> P_0)
	{
		HashSet<string> A = new HashSet<string>(StringComparer.Ordinal);
		this.m_A = P_0.Where(delegate(X x2)
		{
			if ((object)x2 != null)
			{
				string id = x2.Id;
				if (id != null && id.Length > 0)
				{
					string name = x2.Name;
					if (name != null && name.Length > 0)
					{
						return A.Add(x2.Id);
					}
				}
			}
			return false;
		}).ToList();
		for (int num = 0; num < this.m_A.Count; num++)
		{
			string folderId = this.m_A[num].FolderId;
			if (folderId != null && !A.Contains(folderId))
			{
				List<x> list = this.m_A;
				int index = num;
				x obj = this.m_A[num].A();
				obj.FolderId = null;
				list[index] = obj;
				a(this.m_A[num]);
			}
		}
		b();
		this.m_A?.Invoke();
	}

	public bool A(long P_0, string? P_1)
	{
		int num = this.m_A.FindIndex((x x3) => x3.Id == P_0);
		if (num < 0 || (P_1 != null && this.m_A.All((X x3) => x3.Id != P_1)))
		{
			return false;
		}
		x x2 = this.m_A[num];
		if (x2.FolderId == P_1)
		{
			return false;
		}
		if (P_1 != null && x2.FolderId == null && this.m_A.Count((x x3) => x3.FolderId != null) >= 100)
		{
			return false;
		}
		List<x> list = this.m_A;
		x obj = x2.A();
		obj.FolderId = P_1;
		list[num] = obj;
		a(this.m_A[num]);
		b();
		this.m_A?.Invoke();
		return true;
	}

	public x? A(long? P_0, v content, DateTimeOffset P_2, string? P_3 = null)
	{
		if (content.IsEmpty)
		{
			return null;
		}
		int num;
		if (P_0.HasValue)
		{
			long A = P_0.GetValueOrDefault();
			num = this.m_A.FindIndex((x x4) => x4.Id == A);
		}
		else
		{
			num = -1;
		}
		int num2 = num;
		x x2 = ((num2 >= 0) ? this.m_A[num2] : null);
		if (((object)x2 == null || !x2.Saved) && SavedCount >= 100)
		{
			return null;
		}
		string text = x2?.BundleId ?? Guid.NewGuid().ToString(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dS());
		x x3 = new x
		{
			Id = (x2?.Id ?? this.A()),
			Kind = ClipboardKind.Bundle,
			Hash = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoy() + text,
			CopiedAt = P_2,
			SourceApp = (x2?.SourceApp ?? P_3),
			Text = content.Text,
			Files = content.Files.ToList(),
			Images = content.Images.ToList(),
			Thumbnail = content.Images.FirstOrDefault()?.Thumbnail,
			PixelWidth = (content.Images.FirstOrDefault()?.PixelWidth ?? 0),
			PixelHeight = (content.Images.FirstOrDefault()?.PixelHeight ?? 0),
			Pinned = (x2?.Pinned ?? false),
			FolderId = x2?.FolderId,
			BundleId = text
		};
		if (num2 >= 0)
		{
			this.m_A.RemoveAt(num2);
		}
		this.m_A.Insert(0, x3);
		this.m_A?.Invoke(x3);
		this.m_A?.Invoke();
		return x3;
	}

	public void A(IEnumerable<x> P_0)
	{
		HashSet<string> hashSet = this.m_A.Select((X x2) => x2.Id).ToHashSet<string>(StringComparer.Ordinal);
		bool flag = false;
		foreach (x item in P_0)
		{
			string A = item.BundleId;
			if (A != null && !this.m_A.Any((x x2) => x2.BundleId == A))
			{
				string folderId = item.FolderId;
				string folderId2 = ((folderId != null && hashSet.Contains(folderId)) ? folderId : null);
				List<x> list = this.m_A;
				x obj = item.A();
				obj.Id = this.A();
				obj.Kind = ClipboardKind.Bundle;
				obj.Hash = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aoy() + A;
				obj.FolderId = folderId2;
				list.Add(obj);
				flag = true;
			}
		}
		if (flag)
		{
			List<x> collection = this.m_A.OrderByDescending((x x2) => x2.CopiedAt).ToList();
			this.m_A.Clear();
			this.m_A.AddRange(collection);
			this.m_A?.Invoke();
		}
	}

	public void A(x P_0)
	{
		int num = this.m_A.FindIndex((x x3) => x3.Hash == P_0.Hash);
		if (num >= 0)
		{
			x x2 = this.m_A[num];
			this.m_A.RemoveAt(num);
			x obj = P_0.A();
			obj.Id = x2.Id;
			obj.Pinned = x2.Pinned;
			obj.FolderId = x2.FolderId;
			obj.Link = x2.Link;
			P_0 = obj;
		}
		this.m_A.Insert(0, P_0);
		b();
		this.m_A?.Invoke();
	}

	public void A(long P_0, Y P_1)
	{
		int num = this.m_A.FindIndex((x x2) => x2.Id == P_0);
		if (num >= 0)
		{
			List<x> list = this.m_A;
			x obj = this.m_A[num].A();
			obj.Link = P_1;
			list[num] = obj;
			a(this.m_A[num]);
		}
	}

	public void a(long P_0)
	{
		int num = this.m_A.FindIndex((x x3) => x3.Id == P_0);
		if (num >= 0)
		{
			x x2 = this.m_A[num];
			if (x2.Pinned || this.m_A.Count((x x3) => x3.Pinned) < 20)
			{
				List<x> list = this.m_A;
				x obj = x2.A();
				obj.Pinned = !x2.Pinned;
				list[num] = obj;
				a(this.m_A[num]);
				this.m_A?.Invoke();
			}
		}
	}

	public void B(long P_0)
	{
		int num = this.m_A.FindIndex((x x2) => x2.Id == P_0);
		if (num >= 0)
		{
			x obj = this.m_A[num];
			this.m_A.RemoveAt(num);
			string bundleId = obj.BundleId;
			if (bundleId != null)
			{
				this.m_A?.Invoke(bundleId);
			}
			this.m_A?.Invoke();
		}
	}

	public void a()
	{
		if (this.m_A.RemoveAll((x P_0) => !P_0.Pinned && P_0.FolderId == null && !P_0.Saved) > 0)
		{
			this.m_A?.Invoke();
		}
	}

	public void B()
	{
		if (this.m_A.Count > 0)
		{
			this.m_A.Clear();
			this.m_A?.Invoke();
		}
	}

	private void a(x P_0)
	{
		if (P_0.Saved)
		{
			this.m_A?.Invoke(P_0);
		}
	}

	private void b()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (num3 < this.m_A.Count)
		{
			x x2 = this.m_A[num3];
			if (x2.Pinned || x2.FolderId != null || x2.Saved)
			{
				num3++;
				continue;
			}
			num2++;
			if (x2.Kind == ClipboardKind.Image)
			{
				num++;
			}
			if (num2 > 40 || num > 8)
			{
				this.m_A.RemoveAt(num3);
				num2--;
				if (x2.Kind == ClipboardKind.Image)
				{
					num--;
				}
			}
			else
			{
				num3++;
			}
		}
	}
}

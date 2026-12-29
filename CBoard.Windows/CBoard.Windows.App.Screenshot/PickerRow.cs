using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using a;
using c;

namespace CBoard.Windows.App.Screenshot;

internal sealed class PickerRow : INotifyPropertyChanged
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		public static Func<string, bool> A;

		internal bool A(string P_0)
		{
			return P_0 != null;
		}
	}

	[CompilerGenerated]
	private Action<PickerRow> m_A;

	private bool m_A;

	[CompilerGenerated]
	private PropertyChangedEventHandler? m_A;

	[CompilerGenerated]
	private readonly global::A.v m_A;

	[CompilerGenerated]
	private readonly string m_A;

	[CompilerGenerated]
	private readonly string m_a;

	private static readonly Brush m_A = A(byte.MaxValue, 159, 10);

	private static readonly Brush m_a = A(161, 161, 170);

	[CompilerGenerated]
	private string B;

	[CompilerGenerated]
	private string b;

	[CompilerGenerated]
	private string C;

	public global::A.v To
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return this.m_A;
		}
	}

	public string Folded
	{
		[CompilerGenerated]
		get
		{
			return this.m_a;
		}
	}

	public bool ShowsScreen
	{
		get
		{
			if (To.Pc)
			{
				return To.Avatar == null;
			}
			return false;
		}
	}

	public bool ShowsPhone => To.Phone;

	public bool ShowsAvatar
	{
		get
		{
			if (!ShowsScreen)
			{
				return !ShowsPhone;
			}
			return false;
		}
	}

	public bool Enabled => !To.Off;

	public double Dim
	{
		get
		{
			if (!To.Off)
			{
				return 1.0;
			}
			return 0.4;
		}
	}

	public string? Side => To.Side;

	public bool ShowsSide => To.Side != null;

	public Brush SideInk
	{
		get
		{
			if (!To.Off)
			{
				return PickerRow.m_a;
			}
			return PickerRow.m_A;
		}
	}

	public string? Tip
	{
		get
		{
			if (!To.Off)
			{
				return null;
			}
			return global::a.A.Capture_PhoneFirst;
		}
	}

	public string Before
	{
		[CompilerGenerated]
		get
		{
			return B;
		}
		[CompilerGenerated]
		private set
		{
			B = text;
		}
	}

	public string Match
	{
		[CompilerGenerated]
		get
		{
			return b;
		}
		[CompilerGenerated]
		private set
		{
			b = text;
		}
	}

	public string After
	{
		[CompilerGenerated]
		get
		{
			return C;
		}
		[CompilerGenerated]
		private set
		{
			C = c;
		}
	}

	public bool Checked
	{
		get
		{
			return this.m_A;
		}
		set
		{
			if (this.m_A != flag)
			{
				this.m_A = flag;
				a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eA());
				a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ea());
				this.m_A(this);
			}
		}
	}

	public string Speech
	{
		get
		{
			if (!To.Phone)
			{
				return string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI(), new string[3]
				{
					To.Name,
					To.Pc ? global::a.A.Shot_RowLan : (To.Active ? global::a.A.Shot_RowOnline : null),
					this.m_A ? global::a.A.Shot_RowSelected : global::a.A.Shot_RowNotSelected
				}.Where((string P_0) => P_0 != null));
			}
			if (!To.Off)
			{
				string separator = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI();
				InlineArray3<string> buffer = default(InlineArray3<string>);
				c.g.a<InlineArray3<string>, string>(ref buffer, 0) = To.Name;
				ref string reference = ref c.g.a<InlineArray3<string>, string>(ref buffer, 1);
				string side = To.Side;
				reference = ((side != null) ? global::a.A.A(global::a.A.Capture_PhoneOn, side) : null);
				c.g.a<InlineArray3<string>, string>(ref buffer, 2) = (this.m_A ? global::a.A.Shot_RowSelected : global::a.A.Shot_RowNotSelected);
				return string.Join(separator, c.g.A<InlineArray3<string>, string>(in buffer, 3));
			}
			return global::a.A.Capture_PhoneOffName;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged
	{
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = this.m_A;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref this.m_A, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = this.m_A;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref this.m_A, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	public PickerRow(global::A.v to, Action<PickerRow> toggled)
	{
		this.m_A = toggled;
		this.m_A = to;
		this.m_A = (to.Phone ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EZ() : (to.Pc ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ey() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EY())) + to.Id;
		this.m_a = RecipientPicker.A(to.Phone ? (to.Name + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ez()) : to.Name);
		B = to.Name;
		b = string.Empty;
		C = string.Empty;
		base._002Ector();
	}

	private static Brush A(byte P_0, byte P_1, byte P_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(P_0, P_1, P_2));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	public void A(string P_0)
	{
		int num = ((P_0.Length > 0) ? Folded.IndexOf(P_0, StringComparison.Ordinal) : (-1));
		if (num >= 0)
		{
			string before = To.Name.Substring(0, num);
			string match = To.Name.Substring(num, P_0.Length);
			string after = To.Name.Substring(num + P_0.Length);
			Before = before;
			Match = match;
			After = after;
		}
		else
		{
			string after = To.Name;
			string match = string.Empty;
			string before = string.Empty;
			Before = after;
			Match = match;
			After = before;
		}
		a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eB());
		a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eb());
		a(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eC());
	}

	public void A(bool P_0)
	{
		this.m_A = P_0;
	}

	private void a([CallerMemberName] string? name = null)
	{
		this.m_A?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}

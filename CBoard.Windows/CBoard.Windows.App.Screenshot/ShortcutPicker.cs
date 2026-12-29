using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using a;

namespace CBoard.Windows.App.Screenshot;

internal sealed class ShortcutPicker : Button
{
	private global::A.z m_A = global::A.z.Default;

	private bool m_A;

	[CompilerGenerated]
	private Action<global::A.z>? m_A;

	[CompilerGenerated]
	private Action<bool>? m_A;

	public global::A.z Value
	{
		get
		{
			return this.m_A;
		}
		set
		{
			this.m_A = z;
			A();
		}
	}

	public event Action<global::A.z>? Committed
	{
		[CompilerGenerated]
		add
		{
			Action<global::A.z> action = this.m_A;
			Action<global::A.z> action2;
			do
			{
				action2 = action;
				Action<global::A.z> value2 = (Action<global::A.z>)Delegate.Combine(action2, b);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<global::A.z> action = this.m_A;
			Action<global::A.z> action2;
			do
			{
				action2 = action;
				Action<global::A.z> value2 = (Action<global::A.z>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool>? Rejected
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, b);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.m_A;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value3);
				action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ShortcutPicker()
	{
		base.Click += delegate
		{
			a();
		};
		base.LostKeyboardFocus += delegate
		{
			B();
		};
		A();
	}

	public void A()
	{
		base.Content = (this.m_A ? global::a.A.Screenshot_Recording : this.m_A.Label);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
		defaultInterpolatedStringHandler.AppendFormatted(global::a.A.Screenshot_Record);
		defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CF());
		defaultInterpolatedStringHandler.AppendFormatted<object>(base.Content);
		AutomationProperties.SetName(this, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		if (!this.m_A)
		{
			base.OnPreviewKeyDown(e);
			return;
		}
		e.Handled = true;
		A(e.Key switch
		{
			Key.System => e.SystemKey, 
			Key.ImeProcessed => e.ImeProcessedKey, 
			_ => e.Key, 
		});
	}

	protected override void OnPreviewKeyUp(KeyEventArgs e)
	{
		Key key = ((e.Key == Key.System) ? e.SystemKey : e.Key);
		if (this.m_A && key == Key.Snapshot)
		{
			e.Handled = true;
			A(key);
		}
		else
		{
			base.OnPreviewKeyUp(e);
		}
	}

	private void A(Key P_0)
	{
		if (P_0 == Key.Escape)
		{
			B();
			return;
		}
		global::A.z? z = global::A.z.A(P_0, Keyboard.Modifiers);
		if (z.HasValue)
		{
			global::A.z valueOrDefault = z.GetValueOrDefault();
			if (!valueOrDefault.IsValid)
			{
				this.m_A?.Invoke(obj: false);
				return;
			}
			B();
			Keyboard.ClearFocus();
			this.m_A?.Invoke(valueOrDefault);
		}
	}

	private void a()
	{
		this.m_A = true;
		A();
		Focus();
	}

	private void B()
	{
		if (this.m_A)
		{
			this.m_A = false;
			A();
			this.m_A?.Invoke(obj: true);
		}
	}

	[CompilerGenerated]
	private void A(object P_0, RoutedEventArgs P_1)
	{
		a();
	}

	[CompilerGenerated]
	private void A(object P_0, KeyboardFocusChangedEventArgs P_1)
	{
		B();
	}
}

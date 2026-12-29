using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using B;
using CBoard.Windows.App.Infrastructure;
using a;
using b;

namespace CBoard.Windows.App.Notes;

internal sealed class ReminderWindow : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class A
	{
		public ReminderWindow A;

		public DoubleAnimationUsingKeyFrames A;

		internal void A()
		{
			this.A.A.BeginAnimation(RotateTransform.AngleProperty, this.A);
		}

		internal void a()
		{
			this.A.A.BeginAnimation(RotateTransform.AngleProperty, null);
			this.A.A.Angle = 0.0;
		}
	}

	private readonly global::B.q m_A;

	private bool m_A;

	[CompilerGenerated]
	private Action<string>? m_A;

	[CompilerGenerated]
	private Action<string>? m_a;

	[CompilerGenerated]
	private Action<string>? m_B;

	[CompilerGenerated]
	private string? m_A;

	internal Canvas A;

	internal Border A;

	internal DropShadowEffect A;

	internal Grid A;

	internal RotateTransform A;

	internal TextBlock A;

	internal TextBlock a;

	internal UniformGrid A;

	internal Button A;

	internal Button a;

	private bool m_a;

	public string? NoteId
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

	public bool IsOpen => this.m_A.IsOpen;

	public bool IsClosing => this.m_A.IsClosing;

	public event Action<string>? OpenRequested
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

	public event Action<string>? Snoozed
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_a;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? Dismissed
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.m_B;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.m_B;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ReminderWindow(global::B.Q host)
	{
		InitializeComponent();
		this.m_A = new global::B.q(this, this.A, this.A, this.A, this.A, host, 62.0);
		this.m_A.Formed += C;
	}

	public void A(global::B.D P_0, string P_1)
	{
		a(P_0, P_1);
		if (!this.m_A.IsOpen)
		{
			this.m_A.A(false);
		}
	}

	public void a(global::B.D P_0, string P_1)
	{
		NoteId = P_0.Id;
		this.A.Text = P_0.Title;
		bool flag = P_0.DailyAt.HasValue;
		this.a.Text = global::a.A.A(flag ? global::a.A.Reminder_MetaDaily : global::a.A.Reminder_Meta, P_1);
		this.A.Content = global::a.A.Reminder_SnoozeButton;
		this.A.ToolTip = global::a.A.Reminder_SnoozeTip;
		this.a.Content = (flag ? global::a.A.Reminder_DoneToday : global::a.A.Reminder_Done);
	}

	public void A()
	{
		c();
		this.m_A.A();
	}

	public void a()
	{
		c();
		this.m_A.a();
	}

	public void B()
	{
		this.m_A.b();
	}

	public void b()
	{
		this.m_A = true;
		this.m_A.e();
		Close();
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		global::b.f.A(new WindowInteropHelper(this).Handle, false, false);
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (!this.m_A)
		{
			e.Cancel = true;
			A();
		}
		base.OnClosing(e);
	}

	private void C()
	{
		DoubleAnimationUsingKeyFrames A = Motion.Ambient(new DoubleAnimationUsingKeyFrames
		{
			Duration = TimeSpan.FromSeconds(2.2),
			RepeatBehavior = RepeatBehavior.Forever
		});
		(int, double)[] array = new(int, double)[10]
		{
			(0, 0.0),
			(60, -18.0),
			(120, 16.0),
			(180, -16.0),
			(240, 14.0),
			(300, -12.0),
			(360, 10.0),
			(420, -6.0),
			(480, 4.0),
			(560, 0.0)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, value) = array[i];
			A.KeyFrames.Add(new EasingDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(num)), new SineEase()));
		}
		Motion.WhileVisible(this.A, delegate
		{
			this.A.BeginAnimation(RotateTransform.AngleProperty, A);
		}, delegate
		{
			this.A.BeginAnimation(RotateTransform.AngleProperty, null);
			this.A.Angle = 0.0;
		});
	}

	private void c()
	{
		Motion.WhileVisible(this.A, null, null);
		this.A.BeginAnimation(RotateTransform.AngleProperty, null);
		this.A.Angle = 0.0;
	}

	private void OnOpenClick(object sender, MouseButtonEventArgs e)
	{
		string noteId = NoteId;
		if (noteId != null)
		{
			this.m_A?.Invoke(noteId);
		}
	}

	private void OnSnoozeClick(object sender, RoutedEventArgs e)
	{
		string noteId = NoteId;
		if (noteId != null)
		{
			this.m_a?.Invoke(noteId);
		}
	}

	private void OnDoneClick(object sender, RoutedEventArgs e)
	{
		string noteId = NoteId;
		if (noteId != null)
		{
			this.m_B?.Invoke(noteId);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	public void InitializeComponent()
	{
		if (!this.m_a)
		{
			this.m_a = true;
			Uri resourceLocator = new Uri(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEB(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.12.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void A(int P_0, object P_1)
	{
		switch (P_0)
		{
		case 1:
			this.A = (Canvas)P_1;
			break;
		case 2:
			this.A = (Border)P_1;
			break;
		case 3:
			this.A = (DropShadowEffect)P_1;
			break;
		case 4:
			this.A = (Grid)P_1;
			break;
		case 5:
			this.A = (RotateTransform)P_1;
			break;
		case 6:
			((StackPanel)P_1).MouseLeftButtonUp += OnOpenClick;
			break;
		case 7:
			this.A = (TextBlock)P_1;
			break;
		case 8:
			this.a = (TextBlock)P_1;
			break;
		case 9:
			this.A = (UniformGrid)P_1;
			break;
		case 10:
			this.A = (Button)P_1;
			this.A.Click += OnSnoozeClick;
			break;
		case 11:
			this.a = (Button)P_1;
			this.a.Click += OnDoneClick;
			break;
		default:
			this.m_a = true;
			break;
		}
	}

	void IComponentConnector.Connect(int P_0, object P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in A
		this.A(P_0, P_1);
	}
}
